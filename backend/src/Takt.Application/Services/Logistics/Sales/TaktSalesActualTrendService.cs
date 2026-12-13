// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：TaktSalesActualTrendService.cs
// 创建时间：2026-09-19
// 创建人：Takt365(Cursor AI)
// 功能描述：销售实绩推移分析服务实现（销售开票）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Takt.Application.Dtos.Logistics.Procurement;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Logistics.Sales;
using Takt.Application.Services.Logistics.Procurement;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;
using Takt.Shared.Validation;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售实绩推移分析服务（读销售开票行；与销售开票 CRUD 分离）
/// </summary>
public class TaktSalesActualTrendService : TaktServiceBase, ITaktSalesActualTrendService
{
    /// <summary>
    /// 按编码分批查询，避免超长 IN 列表
    /// </summary>
    private const int MaterialNameLookupBatchSize = 500;

    private readonly ITaktCompanyRepository<TaktSalesBillingHeader> _invoiceRepository;
    private readonly ITaktCompanyRepository<TaktSalesBillingLine> _itemRepository;
    private readonly ITaktCompanyRepository<TaktCustomer> _customerRepository;
    private readonly ITaktTenantRepository<TaktCompany> _companyRepository;
    private readonly ITaktSalesActualTrendAnalysisBuilder _analysisBuilder;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="invoiceRepository">销售开票主表仓储</param>
    /// <param name="itemRepository">销售开票行仓储</param>
    /// <param name="customerRepository">客户仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="analysisBuilder">推移分析构建器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSalesActualTrendService(
        ITaktCompanyRepository<TaktSalesBillingHeader> invoiceRepository,
        ITaktCompanyRepository<TaktSalesBillingLine> itemRepository,
        ITaktCompanyRepository<TaktCustomer> customerRepository,
        ITaktTenantRepository<TaktCompany> companyRepository,
        ITaktSalesActualTrendAnalysisBuilder analysisBuilder,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _invoiceRepository = invoiceRepository;
        _itemRepository = itemRepository;
        _customerRepository = customerRepository;
        _companyRepository = companyRepository;
        _analysisBuilder = analysisBuilder;
    }

    /// <summary>
    /// 推移查询栏工厂选项：仅当前公司 RelatedPlant，且须存在于销售开票物料凭证行 PlantCode
    /// </summary>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="keyword">搜索关键字（可选）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesActualTrendPlantOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var companies = await _companyRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode);
        var relatedPlant = companies
            .Select(c => c.RelatedPlant?.Trim() ?? string.Empty)
            .FirstOrDefault(p => !string.IsNullOrEmpty(p))
            ?? string.Empty;
        if (string.IsNullOrEmpty(relatedPlant))
        {
            return new List<TaktSelectOption>();
        }
        var items = await _itemRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.PlantCode == relatedPlant
                && x.IsObsolete == 0
                && x.MaterialCode != null
                && x.MaterialCode != string.Empty);
        if (items.Count == 0)
        {
            return new List<TaktSelectOption>();
        }
        return new List<TaktSelectOption>
        {
            new()
            {
                DictValue = relatedPlant,
                DictLabel = relatedPlant,
            },
        };
    }

    /// <summary>
    /// 推移查询栏：按工厂去重客户
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">搜索关键字（可选）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesActualTrendCustomerOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var plant = plantCode?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(plant))
        {
            return new List<TaktSelectOption>();
        }
        var items = await LoadPlantInvoiceItemsAsync(plant);
        if (items.Count == 0)
        {
            return new List<TaktSelectOption>();
        }
        var invoiceIds = items.Select(i => i.SalesBillingHeaderId).Distinct().ToList();
        var codes = await LoadCustomerCodesFromInvoicesAsync(invoiceIds);
        if (codes.Count == 0)
        {
            return new List<TaktSelectOption>();
        }
        var plantCustomerCodes = await LoadPlantScopedCustomerCodesAsync(plant, codes);
        var scopedCodes = plantCustomerCodes.Count > 0
            ? codes.Where(plantCustomerCodes.Contains).ToList()
            : codes;
        if (scopedCodes.Count == 0)
        {
            scopedCodes = codes;
        }
        var nameLookup = await LoadCustomerNameLookupAsync(plant, scopedCodes);
        return scopedCodes
            .Select(c =>
            {
                nameLookup.TryGetValue(c, out var name);
                var label = string.IsNullOrWhiteSpace(name) ? c : $"{c} - {name}";
                return new TaktSelectOption
                {
                    DictValue = c,
                    DictLabel = label,
                };
            })
            .ToList();
    }

    /// <summary>
    /// 推移查询栏：按工厂去重物料（客户可选）
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">搜索关键字（可选）</param>
    /// <param name="customerCode">客户编码（可选）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesActualTrendMaterialOptionsAsync(string? plantCode = null, string? keyword = null, string? customerCode = null)
    {
        EnsureThreeLayerContext();
        var plant = plantCode?.Trim() ?? string.Empty;
        var supplier = customerCode?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(plant))
        {
            return new List<TaktSelectOption>();
        }
        var items = await LoadPlantInvoiceItemsAsync(plant);
        if (!string.IsNullOrEmpty(supplier))
        {
            var invoiceIds = items.Select(i => i.SalesBillingHeaderId).Distinct().ToList();
            var customerInvoiceIds = await FilterInvoiceIdsByCustomerAsync(invoiceIds, supplier);
            items = items.Where(i => customerInvoiceIds.Contains(i.SalesBillingHeaderId)).ToList();
        }
        return items
            .Where(e => !string.IsNullOrWhiteSpace(e.MaterialCode))
            .GroupBy(e => e.MaterialCode!.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new TaktSelectOption
            {
                DictValue = g.Key,
                DictLabel = g.Key,
            })
            .ToList();
    }

    /// <summary>
    /// 销售实绩推移转置分析（工厂×物料；列=期间各月；金额浮动=单价差×当月数量）
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>转置分析结果</returns>
    public async Task<TaktPurchasePriceTrendResultDto> GetSalesActualTrendAnalysisAsync(
        TaktPurchasePriceTrendQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        var pageIndex = TaktPagedClamp.NormalizePageIndex(queryDto.PageIndex);
        var pageSize = TaktPagedClamp.NormalizePageSize(queryDto.PageSize);
        var skip = TaktPagedClamp.ComputeSkip(pageIndex, pageSize);
        var built = await _analysisBuilder.BuildAsync(queryDto);
        var pageRows = built.OrderedRows.Skip(skip).Take(pageSize).ToList();
        return new TaktPurchasePriceTrendResultDto
        {
            Paged = TaktPagedResult<TaktPurchasePriceTrendDto>.Create(
                pageRows, built.OrderedRows.Count, pageIndex, pageSize),
            PeriodOrder = built.PeriodOrder,
            MaterialCount = built.OrderedRows.Count,
            BasePeriod = built.BasePeriod,
            ComparePeriod = built.ComparePeriod,
            UpCount = built.UpCount,
            DownCount = built.DownCount,
            FlatCount = built.FlatCount,
            NoneCount = built.NoneCount,
            MonthSummaries = built.MonthSummaries,
            TotalAmount = built.TotalAmount,
            TotalUpAmount = built.TotalUpAmount,
            TotalDownAmount = built.TotalDownAmount,
        };
    }

    /// <summary>
    /// 导出销售实绩推移转置分析（全量）
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSalesActualTrendAnalysisAsync(
        TaktPurchasePriceTrendQueryDto query,
        string? sheetName = null,
        string? fileName = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentException.ThrowIfNullOrWhiteSpace(query.PlantCode);
        var built = await _analysisBuilder.BuildAsync(query);
        var plantRows = TaktPurchasePriceTrendExportHelper.WhereSelecmedPlant(built.OrderedRows, query.PlantCode);
        var summaries = built.MonthSummaries ?? new List<TaktPurchasePriceTrendMonthSummaryDto>();
        var detailRows = TaktPurchasePriceTrendExportHelper.BuildHistoryDetailExpandedSheetRows(plantRows);
        var trendRows = TaktPurchasePriceTrendExportHelper.BuildHistoryTrendSheetRows(
            summaries,
            built.TotalAmount,
            built.TotalUpAmount,
            built.TotalDownAmount);
        var allDetailKeys = new[]
        {
            "plantCode", "materialCode", "materialDescription", "supplierCode", "supplierName", "currencyCode", "unit",
            "amount", "unitPrice", "quantity", "month", "adjacent", "trend", "varianceAmount",
        };
        var allDetailLabels = new[]
        {
            "工厂代码", "物料编码", "物料描述", "客户编码", "客户名称", "币种", "单位",
            "金额", "单价", "数量", "月份", "单价涨跌%", "期间涨跌", "期间单价影响金额",
        };
        var (detailKeys, detailLabels) = ResolveDetailExportColumns(
            query.DetailColumnKeys,
            allDetailKeys,
            allDetailLabels);
        var detailWidths = new Dictionary<string, double>(StringComparer.Ordinal)
        {
            ["amount"] = 14d,
            ["unitPrice"] = 14d,
            ["quantity"] = 12d,
            ["month"] = 12d,
            ["adjacent"] = 16d,
        };
        var trendKeys = new[] { "month", "amount", "impact" };
        return await TaktExcelHelper.ExportDictionarySheetsAsync(
            new List<TaktExcelDictionarySheet>
            {
                new()
                {
                    SheetName = "明细",
                    Rows = detailRows,
                    ColumnKeys = detailKeys,
                    ColumnLabels = detailLabels,
                    ColumnWidths = detailWidths,
                },
                new()
                {
                    SheetName = "推移表",
                    Rows = trendRows,
                    ColumnKeys = trendKeys,
                    ColumnLabels = new[] { "月份", "销售份额（万元）", "涨跌金额（万元，单价差×数量）" },
                    ColumnWidths = new Dictionary<string, double>(StringComparer.Ordinal)
                    {
                        ["month"] = 12d,
                        ["amount"] = 16d,
                        ["impact"] = 28d,
                    },
                },
            },
            fileName ?? TaktNamingHelper.PlantPrefixedTrendExportBase(query.PlantCode, "销售实绩推移"));
    }

    /// <summary>
    /// 销售开票金额统计（数据看板；按开票日期）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>销售开票统计</returns>
    public async Task<TaktSalesBillingStatDto> GetSalesActualTrendBillingStatAsync(TaktSalesBillingStatQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        EnsureThreeLayerContext();
        var (start, end, statMonth) = TaktStatMonthRangeHelper.ResolveMonthRange(
            queryDto.PostingDateStart,
            queryDto.PostingDateEnd);
        var yearMonth = !string.IsNullOrWhiteSpace(queryDto.YearMonth)
            ? queryDto.YearMonth
            : start.ToString("yyyyMM");
        var tenantCode = CurrentTenantCode;
        var companyCode = CurrentCompanyCode;
        Expression<Func<TaktSalesBillingHeader, bool>> predicate = x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.BillingDate >= start
            && x.BillingDate <= end;
        var monthInvoiceCount = await _invoiceRepository.CountAsync(predicate);
        var monthSalesAmount = await _invoiceRepository.SumAsync(x => x.NetAmount, predicate);
        var compareStart = start.AddYears(-1);
        var compareEnd = end.AddYears(-1);
        if (!string.IsNullOrWhiteSpace(queryDto.CompareYearMonth)
            && queryDto.CompareYearMonth.Length == 6
            && int.TryParse(queryDto.CompareYearMonth[..4], out var compareYear)
            && int.TryParse(queryDto.CompareYearMonth[4..], out var compareMonth)
            && compareMonth is >= 1 and <= 12)
        {
            compareStart = new DateTime(compareYear, compareMonth, 1);
            compareEnd = compareStart.AddMonths(1).AddTicks(-1);
        }
        Expression<Func<TaktSalesBillingHeader, bool>> comparePredicate = x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.BillingDate >= compareStart
            && x.BillingDate <= compareEnd;
        var compareInvoiceCount = await _invoiceRepository.CountAsync(comparePredicate);
        var compareSalesAmount = await _invoiceRepository.SumAsync(x => x.NetAmount, comparePredicate);
        return new TaktSalesBillingStatDto
        {
            StatMonth = statMonth,
            YearMonth = yearMonth,
            MonthInvoiceCount = monthInvoiceCount,
            MonthSalesAmount = monthSalesAmount,
            CompareInvoiceCount = compareInvoiceCount,
            CompareSalesAmount = compareSalesAmount,
            InvoiceCountYoYPercent = TaktYoYStatHelper.CalculateYoYPercent(monthInvoiceCount, compareInvoiceCount),
            SalesAmountYoYPercent = TaktYoYStatHelper.CalculateYoYPercent(monthSalesAmount, compareSalesAmount),
        };
    }

    /// <summary>
    /// 加载本厂销售开票行（PlantCode）
    /// </summary>
    /// <param name="plant">工厂</param>
    /// <returns>行列表</returns>
    private async Task<List<TaktSalesBillingLine>> LoadPlantInvoiceItemsAsync(string plant)
    {
        var list = await _itemRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.PlantCode == plant
                && x.IsObsolete == 0
                && x.MaterialCode != null
                && x.MaterialCode != string.Empty);
        return list;
    }

    /// <summary>
    /// 从发票头加载客户编码去重列表
    /// </summary>
    /// <param name="invoiceIds">发票 Id</param>
    /// <returns>客户编码</returns>
    private async Task<List<string>> LoadCustomerCodesFromInvoicesAsync(IReadOnlyList<long> invoiceIds)
    {
        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (invoiceIds.Count == 0)
        {
            return new List<string>();
        }
        for (var offset = 0; offset < invoiceIds.Count; offset = checked(offset + MaterialNameLookupBatchSize))
        {
            var batch = invoiceIds.Skip(offset).Take(MaterialNameLookupBatchSize).ToList();
            var invoices = await _invoiceRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && batch.Contains(x.Id)
                    && x.CustomerCode != null
                    && x.CustomerCode != string.Empty);
            foreach (var code in invoices.Select(i => i.CustomerCode.Trim()).Where(c => !string.IsNullOrEmpty(c)))
            {
                codes.Add(code);
            }
        }
        return codes.OrderBy(c => c, StringComparer.Ordinal).ToList();
    }

    /// <summary>
    /// 按客户过滤发票 Id
    /// </summary>
    /// <param name="invoiceIds">候选发票</param>
    /// <param name="customerCode">客户</param>
    /// <returns>匹配的发票 Id</returns>
    private async Task<HashSet<long>> FilterInvoiceIdsByCustomerAsync(IReadOnlyList<long> invoiceIds, string customerCode)
    {
        var result = new HashSet<long>();
        if (invoiceIds.Count == 0)
        {
            return result;
        }
        var supplier = customerCode.Trim();
        for (var offset = 0; offset < invoiceIds.Count; offset = checked(offset + MaterialNameLookupBatchSize))
        {
            var batch = invoiceIds.Skip(offset).Take(MaterialNameLookupBatchSize).ToList();
            var invoices = await _invoiceRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && batch.Contains(x.Id)
                    && x.CustomerCode == supplier);
            foreach (var id in invoices.Select(i => i.Id))
            {
                result.Add(id);
            }
        }
        return result;
    }

    /// <summary>
    /// 按前端可见列键裁剪明细导出列（保持 allKeys 顺序；空或全无效则导出全部）
    /// </summary>
    /// <param name="detailColumnKeys">逗号分隔列键</param>
    /// <param name="allKeys">全部列键</param>
    /// <param name="allLabels">全部列标题</param>
    /// <returns>导出列键与标题</returns>
    private static (string[] Keys, string[] Labels) ResolveDetailExportColumns(
        string? detailColumnKeys,
        IReadOnlyList<string> allKeys,
        IReadOnlyList<string> allLabels)
    {
        if (allKeys.Count != allLabels.Count)
        {
            throw new ArgumentException("明细导出列键与标题数量不一致");
        }
        var selecmed = (detailColumnKeys ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(k => !string.IsNullOrWhiteSpace(k))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        // 兼容旧列键 points → 金额/单价/数量/月份/涨跌；旧 customerCode → supplierCode
        if (selecmed.Exists(k => string.Equals(k, "points", StringComparison.OrdinalIgnoreCase)))
        {
            selecmed.RemoveAll(k => string.Equals(k, "points", StringComparison.OrdinalIgnoreCase));
            selecmed.AddRange(new[] { "amount", "unitPrice", "quantity", "month", "adjacent" });
            selecmed = selecmed.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }
        if (selecmed.Exists(k => string.Equals(k, "customerCode", StringComparison.OrdinalIgnoreCase)))
        {
            selecmed.RemoveAll(k => string.Equals(k, "customerCode", StringComparison.OrdinalIgnoreCase));
            selecmed.Add("supplierCode");
            selecmed = selecmed.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }
        if (selecmed.Exists(k => string.Equals(k, "customerName", StringComparison.OrdinalIgnoreCase)))
        {
            selecmed.RemoveAll(k => string.Equals(k, "customerName", StringComparison.OrdinalIgnoreCase));
            selecmed.Add("supplierName");
            selecmed = selecmed.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }
        if (selecmed.Count > 0
            && allKeys.Contains("plantCode", StringComparer.OrdinalIgnoreCase)
            && !selecmed.Exists(k => string.Equals(k, "plantCode", StringComparison.OrdinalIgnoreCase)))
        {
            selecmed.Insert(0, "plantCode");
        }
        var selecmedSet = selecmed.ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (selecmedSet.Count == 0)
        {
            return (allKeys.ToArray(), allLabels.ToArray());
        }
        var keys = new List<string>(allKeys.Count);
        var labels = new List<string>(allLabels.Count);
        for (var i = 0; i < allKeys.Count; i++)
        {
            if (!selecmedSet.Contains(allKeys[i]))
            {
                continue;
            }
            keys.Add(allKeys[i]);
            labels.Add(allLabels[i]);
        }
        if (keys.Count == 0)
        {
            return (allKeys.ToArray(), allLabels.ToArray());
        }
        return (keys.ToArray(), labels.ToArray());
    }

    /// <summary>
    /// 加载指定工厂下存在于客户主数据的编码集合
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="customerCodes">候选客户编码</param>
    /// <returns>该工厂主数据中存在的编码</returns>
    private async Task<HashSet<string>> LoadPlantScopedCustomerCodesAsync(
        string plantCode,
        IReadOnlyList<string> customerCodes)
    {
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(plantCode) || customerCodes.Count == 0)
        {
            return result;
        }
        var plant = plantCode.Trim();
        var codes = customerCodes.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        for (var offset = 0; offset < codes.Count; offset = checked(offset + MaterialNameLookupBatchSize))
        {
            var batch = codes.Skip(offset).Take(MaterialNameLookupBatchSize).ToList();
            var suppliers = await _customerRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plant
                    && batch.Contains(x.CustomerCode));
            foreach (var code in suppliers
                .Select(s => s.CustomerCode?.Trim())
                .Where(c => !string.IsNullOrWhiteSpace(c))!)
            {
                result.Add(code!);
            }
        }
        return result;
    }

    /// <summary>
    /// 加载客户名称字典
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="customerCodes">客户编码</param>
    /// <returns>编码→名称</returns>
    private async Task<Dictionary<string, string>> LoadCustomerNameLookupAsync(
        string plantCode,
        IReadOnlyList<string> customerCodes)
    {
        if (customerCodes.Count == 0)
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
        var plant = plantCode?.Trim() ?? string.Empty;
        var codes = customerCodes.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var offset = 0; offset < codes.Count; offset = checked(offset + MaterialNameLookupBatchSize))
        {
            var batch = codes.Skip(offset).Take(MaterialNameLookupBatchSize).ToList();
            var suppliers = string.IsNullOrEmpty(plant)
                ? await _customerRepository.GetListAsync(
                    x => x.TenantCode == CurrentTenantCode
                        && x.CompanyCode == CurrentCompanyCode
                        && batch.Contains(x.CustomerCode))
                : await _customerRepository.GetListAsync(
                    x => x.TenantCode == CurrentTenantCode
                        && x.CompanyCode == CurrentCompanyCode
                        && x.PlantCode == plant
                        && batch.Contains(x.CustomerCode));
            if (suppliers.Count == 0 && !string.IsNullOrEmpty(plant))
            {
                suppliers = await _customerRepository.GetListAsync(
                    x => x.TenantCode == CurrentTenantCode
                        && x.CompanyCode == CurrentCompanyCode
                        && batch.Contains(x.CustomerCode));
            }
            foreach (var group in suppliers
                .Where(s => !string.IsNullOrWhiteSpace(s.CustomerCode))
                .GroupBy(s => s.CustomerCode.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                if (map.ContainsKey(group.Key))
                {
                    continue;
                }
                map[group.Key] = group.Select(x => x.CustomerName1)
                    .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n))?.Trim() ?? string.Empty;
            }
        }
        return map;
    }
}
