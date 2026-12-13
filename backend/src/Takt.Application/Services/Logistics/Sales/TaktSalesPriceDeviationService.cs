// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：TaktSalesPriceDeviationService.cs
// 创建时间：2026-09-20
// 创建人：Takt365(Cursor AI)
// 功能描述：销售价在同生效周期 SCR（条件行/数量等级/价值等级）中不存在的清单
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Text;
using Takt.Application.Dtos.Logistics.Sales;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售价偏离 分析服务（读销售订单/销售开票 + 销售条件及等级；与 CRUD 分离）
/// </summary>
public class TaktSalesPriceDeviationService : TaktServiceBase, ITaktSalesPriceDeviationService
{
    /// <summary>
    /// 折算单价比较容差
    /// </summary>
    private const decimal UnitPriceEpsilon = 0.00001m;

    /// <summary>
    /// 物料下拉最大返回条数（与前端大数据阈值对齐；配合 remote-search）
    /// </summary>
    private const int MaxMaterialOptions = 500;

    /// <summary>
    /// 供应商/客户下拉最大返回条数
    /// </summary>
    private const int MaxPartnerOptions = 500;

    /// <summary>
    /// 销售条件毛价类型（同日多笔时优先）
    /// </summary>
    private const string GrossPriceType = "PR00";

    /// <summary>
    /// 数量等级基础
    /// </summary>
    private const string QuantityScaleBasis = "C";

    /// <summary>
    /// 价值等级基础
    /// </summary>
    private const string ValueScaleBasis = "B";

    /// <summary>
    /// 订单 Id IN 查询分片大小
    /// </summary>
    private const int OrderIdChunkSize = 500;

    private readonly ITaktCompanyRepository<TaktSalesOrderHeader> _salesOrderRepository;
    private readonly ITaktCompanyRepository<TaktSalesBillingHeader> _salesBillingHeaderRepository;
    private readonly ITaktCompanyRepository<TaktSalesBillingLine> _salesBillingLineRepository;
    private readonly ITaktCompanyRepository<TaktSalesOrderLine> _salesOrderLineRepository;
    private readonly ITaktCompanyRepository<TaktSalesConditionHeader> _salesConditionRepository;
    private readonly ITaktCompanyRepository<TaktSalesConditionLine> _salesConditionLineRepository;
    private readonly ITaktCompanyRepository<TaktSalesConditionScaleQuantity> _scaleQuantityRepository;
    private readonly ITaktCompanyRepository<TaktSalesConditionScaleValue> _scaleValueRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesOrderRepository">销售订单仓储</param>
    /// <param name="salesBillingHeaderRepository">销售开票仓储</param>
    /// <param name="salesBillingLineRepository">销售开票明细仓储</param>
    /// <param name="salesOrderLineRepository">销售订单明细仓储</param>
    /// <param name="salesConditionRepository">销售条件仓储</param>
    /// <param name="salesConditionLineRepository">销售条件行仓储</param>
    /// <param name="scaleQuantityRepository">数量等级仓储</param>
    /// <param name="scaleValueRepository">价值等级仓储</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSalesPriceDeviationService(
        ITaktCompanyRepository<TaktSalesOrderHeader> salesOrderRepository,
        ITaktCompanyRepository<TaktSalesBillingHeader> salesBillingHeaderRepository,
        ITaktCompanyRepository<TaktSalesBillingLine> salesBillingLineRepository,
        ITaktCompanyRepository<TaktSalesOrderLine> salesOrderLineRepository,
        ITaktCompanyRepository<TaktSalesConditionHeader> salesConditionRepository,
        ITaktCompanyRepository<TaktSalesConditionLine> salesConditionLineRepository,
        ITaktCompanyRepository<TaktSalesConditionScaleQuantity> scaleQuantityRepository,
        ITaktCompanyRepository<TaktSalesConditionScaleValue> scaleValueRepository,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _salesOrderRepository = salesOrderRepository;
        _salesBillingHeaderRepository = salesBillingHeaderRepository;
        _salesBillingLineRepository = salesBillingLineRepository;
        _salesOrderLineRepository = salesOrderLineRepository;
        _salesConditionRepository = salesConditionRepository;
        _salesConditionLineRepository = salesConditionLineRepository;
        _scaleQuantityRepository = scaleQuantityRepository;
        _scaleValueRepository = scaleValueRepository;
    }

    /// <summary>
    /// 查询栏工厂选项（销售订单本表 PlantCode 去重）
    /// </summary>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="keyword">关键字（可选）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesPriceDeviationPlantOptionsAsync(
        string? plantCode = null,
        string? keyword = null)
    {
        var list = await _salesOrderRepository.GetListAsync(x => true);
        var codes = list
            .Select(x => x.PlantCode)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (!string.IsNullOrWhiteSpace(plantCode))
        {
            codes = codes
                .Where(c => string.Equals(c, plantCode.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            codes = codes
                .Where(c => c.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        return codes
            .Select(c => new TaktSelectOption { DictLabel = c, DictValue = c })
            .ToList();
    }

    /// <summary>
    /// 查询栏客户选项（工厂 + 订单期间，订单本表去重）
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">关键字（可选）</param>
    /// <param name="periodDateStart">订单期间起（当月首日）</param>
    /// <param name="periodDateEnd">订单期间止（当月首日）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesPriceDeviationCustomerOptionsAsync(
        string? plantCode = null,
        string? keyword = null,
        DateTime? periodDateStart = null,
        DateTime? periodDateEnd = null)
    {
        if (string.IsNullOrWhiteSpace(plantCode) || periodDateStart == null || periodDateEnd == null)
        {
            return new List<TaktSelectOption>();
        }
        var plant = plantCode.Trim();
        var (rangeStart, rangeEnd) = TaktPriceTrendAnalysisHelper.ResolveTrendDateRange(
            periodDateStart, periodDateEnd);
        var list = await _salesOrderRepository.GetListAsync(x =>
            x.PlantCode == plant
            && x.OrderDate >= rangeStart
            && x.OrderDate <= rangeEnd
            && x.CustomerCode != null
            && x.CustomerCode != string.Empty);
        IEnumerable<TaktSalesOrderHeader> filtered = list;
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            filtered = list.Where(x =>
                x.CustomerCode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                || x.CustomerName1.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }
        return filtered
            .GroupBy(x => x.CustomerCode, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Take(MaxPartnerOptions)
            .Select(g =>
            {
                var first = g.First();
                return new TaktSelectOption
                {
                    DictLabel = string.IsNullOrWhiteSpace(first.CustomerName1)
                        ? g.Key
                        : $"{g.Key} {first.CustomerName1}",
                    DictValue = g.Key,
                };
            })
            .ToList();
    }

    /// <summary>
    /// 查询栏物料选项（工厂 + 订单期间 + 可选客户；订单明细去重；远程搜索上限）
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">关键字（可选）</param>
    /// <param name="customerCode">客户（可选）</param>
    /// <param name="periodDateStart">订单期间起（当月首日）</param>
    /// <param name="periodDateEnd">订单期间止（当月首日）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesPriceDeviationMaterialOptionsAsync(
        string? plantCode = null,
        string? keyword = null,
        string? customerCode = null,
        DateTime? periodDateStart = null,
        DateTime? periodDateEnd = null)
    {
        if (string.IsNullOrWhiteSpace(plantCode) || periodDateStart == null || periodDateEnd == null)
        {
            return new List<TaktSelectOption>();
        }
        var plant = plantCode.Trim();
        var (rangeStart, rangeEnd) = TaktPriceTrendAnalysisHelper.ResolveTrendDateRange(
            periodDateStart, periodDateEnd);
        var orders = await _salesOrderRepository.GetListAsync(x =>
            x.PlantCode == plant
            && x.OrderDate >= rangeStart
            && x.OrderDate <= rangeEnd);
        if (!string.IsNullOrWhiteSpace(customerCode))
        {
            var customer = customerCode.Trim();
            orders = orders
                .Where(x => string.Equals(x.CustomerCode, customer, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (orders.Count == 0)
        {
            return new List<TaktSelectOption>();
        }
        var kw = keyword?.Trim() ?? string.Empty;
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var orderIds = orders.Select(x => x.Id).ToList();
        for (var offset = 0; offset < orderIds.Count; offset = checked(offset + OrderIdChunkSize))
        {
            var take = Math.Min(OrderIdChunkSize, orderIds.Count - offset);
            var chunkIds = orderIds.GetRange(offset, take);
            var items = await _salesOrderLineRepository.GetListAsync(
                x => chunkIds.Contains(x.SalesOrderHeaderId)
                    && x.IsObsolete == 0
                    && x.MaterialCode != null
                    && x.MaterialCode != string.Empty);
            foreach (var item in items)
            {
                var code = item.MaterialCode!.Trim();
                if (string.IsNullOrEmpty(code))
                {
                    continue;
                }
                if (!string.IsNullOrEmpty(kw)
                    && !code.Contains(kw, StringComparison.OrdinalIgnoreCase)
                    && !(item.MaterialDescription?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false))
                {
                    continue;
                }
                if (!map.ContainsKey(code))
                {
                    map[code] = item.MaterialDescription?.Trim() ?? string.Empty;
                }
                if (map.Count >= MaxMaterialOptions)
                {
                    break;
                }
            }
            if (map.Count >= MaxMaterialOptions)
            {
                break;
            }
        }
        return map
            .OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
            .Take(MaxMaterialOptions)
            .Select(kv => new TaktSelectOption
            {
                DictLabel = string.IsNullOrWhiteSpace(kv.Value) ? kv.Key : $"{kv.Key} {kv.Value}",
                DictValue = kv.Key,
            })
            .ToList();
    }

    /// <summary>
    /// 销售价偏离 分析（分页）
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>偏离结果</returns>
    public async Task<TaktSalesPriceDeviationResultDto> GetSalesPriceDeviationAnalysisAsync(
        TaktSalesPriceDeviationQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        var pageIndex = TaktPagedClamp.NormalizePageIndex(queryDto.PageIndex);
        var pageSize = TaktPagedClamp.NormalizePageSize(queryDto.PageSize);
        var skip = TaktPagedClamp.ComputeSkip(pageIndex, pageSize);
        var built = await BuildSalesPriceDeviationRowsAsync(queryDto);
        var pageRows = built.Rows.Skip(skip).Take(pageSize).ToList();
        return new TaktSalesPriceDeviationResultDto
        {
            Paged = TaktPagedResult<TaktSalesPriceDeviationDto>.Create(
                pageRows, built.Rows.Count, pageIndex, pageSize),
            DeviationCount = built.Rows.Count,
            NoScrCount = built.NoScrCount,
            PriceAbsentCount = built.PriceAbsentCount,
        };
    }

    /// <summary>
    /// 导出销售价偏离 清单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSalesPriceDeviationAnalysisAsync(
        TaktSalesPriceDeviationQueryDto query,
        string? sheetName = null,
        string? fileName = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        var built = await BuildSalesPriceDeviationRowsAsync(query);
        var columnKeys = new[]
        {
            "plantCode", "salesOrderCode", "lineNumber", "orderDate", "pricingDate",
            "customerCode", "customerName", "materialCode", "materialDescription", "currencyCode",
            "orderQuantity", "soUnitPrice", "soPerUnit", "soNormalizedUnitPrice",
            "matchReason", "scrPricesText", "scrSalesConditionCodes", "scrValidPeriod",
            "deviationAmount", "deviationTrend",
        };
        var columnLabels = new[]
        {
            "工厂", "销售订单", "行号", "订单日期", "价格日期",
            "客户编码", "客户名称", "物料编码", "物料描述", "币种",
            "订购数量", "SO单价", "SO价格单位", "SO折算单价",
            "原因", "SCR价格", "SCR条件", "SCR生效周期",
            "偏离金额", "偏离方向",
        };
        var exportRows = built.Rows.Select(row => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["plantCode"] = row.PlantCode,
            ["salesOrderCode"] = row.SalesOrderCode,
            ["lineNumber"] = row.LineNumber,
            ["orderDate"] = row.OrderDate.Date,
            ["pricingDate"] = row.PricingDate.Date,
            ["customerCode"] = row.CustomerCode,
            ["customerName"] = row.CustomerName,
            ["materialCode"] = row.MaterialCode,
            ["materialDescription"] = row.MaterialDescription,
            ["currencyCode"] = row.CurrencyCode,
            ["orderQuantity"] = row.OrderQuantity,
            ["soUnitPrice"] = row.SoUnitPrice,
            ["soPerUnit"] = row.SoPerUnit,
            ["soNormalizedUnitPrice"] = row.SoNormalizedUnitPrice,
            ["matchReason"] = row.MatchReason switch
            {
                "no_scr" => "同周期无SCR",
                "price_absent" => "单价不在价目中",
                _ => row.MatchReason,
            },
            ["scrValidPeriod"] = row.ScrValidPeriod,
            ["scrSalesConditionCodes"] = row.ScrSalesConditionCodes,
            ["scrPricesText"] = row.ClosestScrNormalizedUnitPrice,
            ["deviationAmount"] = row.DeviationAmount,
            ["deviationTrend"] = row.DeviationTrend switch
            {
                "up" => "偏高",
                "down" => "偏低",
                _ => "—",
            },
        }).ToList();
        return await TaktExcelHelper.ExportDictionaryRowsAsync(
            exportRows,
            columnKeys,
            columnLabels,
            sheetName ?? "销售价偏离",
            fileName ?? TaktNamingHelper.PlantPrefixedTrendExportBase(query.PlantCode, "销售价偏离"),
            columnWidths: new Dictionary<string, double>(StringComparer.Ordinal)
            {
                ["plantCode"] = 10d,
                ["salesOrderCode"] = 14d,
                ["materialCode"] = 14d,
                ["soNormalizedUnitPrice"] = 12d,
                ["scrPricesText"] = 14d,
                ["deviationAmount"] = 12d,
            });
    }

    /// <summary>
    /// 构建命中行（订单日落在所选期间的销售单价，一笔订单行对一笔当日已生效条件）
    /// </summary>
    /// <param name="queryDto">查询</param>
    /// <returns>命中行与汇总</returns>
    private async Task<(List<TaktSalesPriceDeviationDto> Rows, int NoScrCount, int PriceAbsentCount)> BuildSalesPriceDeviationRowsAsync(
        TaktSalesPriceDeviationQueryDto queryDto)
    {
        if (string.IsNullOrWhiteSpace(queryDto.PlantCode))
        {
            ThrowBusinessException("请选择工厂代码");
        }
        var plant = queryDto.PlantCode.Trim();
        var (rangeStart, rangeEnd) = TaktPriceTrendAnalysisHelper.ResolveTrendDateRange(
            queryDto.PeriodDateStart,
            queryDto.PeriodDateEnd);
        EnsureCustomerAndMaterialWhenPeriodExceedsOneMonth(rangeStart, rangeEnd, queryDto.CustomerCode, queryDto.MaterialCode);

        var orders = await _salesOrderRepository.GetListAsync(x =>
            x.PlantCode == plant
            && x.OrderDate >= rangeStart
            && x.OrderDate <= rangeEnd);
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerCode))
        {
            var supplier = queryDto.CustomerCode.Trim();
            orders = orders
                .Where(x => string.Equals(x.CustomerCode, supplier, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (orders.Count == 0)
        {
            return (new List<TaktSalesPriceDeviationDto>(), 0, 0);
        }

        var orderById = orders.ToDictionary(x => x.Id);
        var orderIds = orderById.Keys.ToList();
        var items = await LoadInChunksAsync(
            orderIds,
            chunk => _salesOrderLineRepository.GetListAsync(
                x => chunk.Contains(x.SalesOrderHeaderId) && x.IsObsolete == 0));
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
        {
            var material = queryDto.MaterialCode.Trim();
            items = items
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x.MaterialCode)
                    && x.MaterialCode.Contains(material, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (items.Count == 0)
        {
            return (new List<TaktSalesPriceDeviationDto>(), 0, 0);
        }

        var prices = await _salesConditionRepository.GetListAsync(x => x.PlantCode == plant);
        if (!string.IsNullOrWhiteSpace(queryDto.PriceType))
        {
            var priceType = queryDto.PriceType.Trim();
            prices = prices
                .Where(x => string.Equals(x.PriceType, priceType, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        var priceById = prices.ToDictionary(x => x.Id);
        var priceIds = priceById.Keys.ToList();
        var priceItems = await LoadInChunksAsync(
            priceIds,
            chunk => _salesConditionLineRepository.GetListAsync(
                x => chunk.Contains(x.SalesConditionHeaderId) && x.IsObsolete == 0));
        var priceItemIds = priceItems.Select(x => x.Id).ToList();
        var scaleQuantities = await LoadInChunksAsync(
            priceItemIds,
            chunk => _scaleQuantityRepository.GetListAsync(
                x => chunk.Contains(x.SalesConditionLineId) && x.IsObsolete == 0));
        var scaleValues = await LoadInChunksAsync(
            priceItemIds,
            chunk => _scaleValueRepository.GetListAsync(
                x => chunk.Contains(x.SalesConditionLineId) && x.IsObsolete == 0));

        var priceItemsByPriceId = priceItems
            .GroupBy(x => x.SalesConditionHeaderId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.SalesConditionSeq).ToList());
        var scaleQtyByItemId = scaleQuantities
            .GroupBy(x => x.SalesConditionLineId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.SalesScaleSeq).ToList());
        var scaleValByItemId = scaleValues
            .GroupBy(x => x.SalesConditionLineId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.SalesScaleSeq).ToList());

        var pricesByCustomerMaterial = prices
            .GroupBy(
                x => $"{x.CustomerCode}\u001f{x.MaterialCode}",
                StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        var rows = new List<TaktSalesPriceDeviationDto>();

        foreach (var item in items)
        {
            if (!orderById.TryGetValue(item.SalesOrderHeaderId, out var order))
            {
                continue;
            }
            if (string.IsNullOrWhiteSpace(item.MaterialCode))
            {
                continue;
            }
            var orderDate = order.OrderDate.Date;
            var soNorm = TaktPriceTrendAnalysisHelper.NormalizeUnitPrice(item.SalesUnitPrice, item.SalesPerUnit);
            var effectiveCondition = ResolveEffectiveOnDay(
                pricesByCustomerMaterial.TryGetValue($"{order.CustomerCode}\u001f{item.MaterialCode}", out var byCustomerMaterial)
                    ? byCustomerMaterial
                    : null,
                orderDate);
            var applicablePrice = CollectApplicablePeriodPrices(
                effectiveCondition,
                item.OrderQuantity,
                priceItemsByPriceId,
                scaleQtyByItemId,
                scaleValByItemId).FirstOrDefault();
            if (applicablePrice == null
                || Math.Abs(applicablePrice.NormalizedUnitPrice - soNorm) <= UnitPriceEpsilon)
            {
                continue;
            }
            var periodPrices = new List<TaktSalesPricePeriodPriceDto> { applicablePrice };
            var matchReason = "price_absent";
            decimal? closest = applicablePrice?.NormalizedUnitPrice;
            decimal? deviation = null;
            decimal? deviationPercent = null;
            var trend = "none";
            if (closest.HasValue)
            {
                deviation = Math.Round(soNorm - closest.Value, 5, MidpointRounding.AwayFromZero);
                if (Math.Abs(closest.Value) > UnitPriceEpsilon)
                {
                    deviationPercent = Math.Round(
                        (soNorm - closest.Value) / closest.Value,
                        6,
                        MidpointRounding.AwayFromZero);
                }
                if (deviation > UnitPriceEpsilon)
                {
                    trend = "up";
                }
                else if (deviation < -UnitPriceEpsilon)
                {
                    trend = "down";
                }
            }
            DateTime? scrFrom = effectiveCondition.Count == 0 ? null : effectiveCondition[0].ValidFrom.Date;
            DateTime? scrTo = effectiveCondition.Count == 0 ? null : effectiveCondition[0].ValidTo.Date;
            rows.Add(new TaktSalesPriceDeviationDto
            {
                PlantCode = order.PlantCode,
                SalesOrderCode = order.SalesOrderCode,
                LineNumber = item.LineNumber,
                OrderDate = orderDate,
                PricingDate = orderDate,
                CustomerCode = order.CustomerCode,
                CustomerName = order.CustomerName1,
                MaterialCode = item.MaterialCode!,
                MaterialDescription = item.MaterialDescription?.Trim() ?? string.Empty,
                CurrencyCode = order.CurrencyCode,
                OrderQuantity = item.OrderQuantity,
                SoUnitPrice = item.SalesUnitPrice,
                SoPerUnit = item.SalesPerUnit,
                SoNormalizedUnitPrice = soNorm,
                MatchReason = matchReason,
                ScrPriceCount = periodPrices.Count,
                ScrPricesInPeriod = periodPrices,
                ScrPricesText = FormatPeriodPricesText(periodPrices),
                ScrSalesConditionCodes = effectiveCondition.Count == 0
                    ? string.Empty
                    : effectiveCondition[0].SalesConditionCode,
                ScrValidFrom = scrFrom,
                ScrValidTo = scrTo,
                ScrValidPeriod = scrFrom.HasValue && scrTo.HasValue
                    ? $"{scrFrom.Value:yyyy-MM-dd}~{scrTo.Value:yyyy-MM-dd}"
                    : string.Empty,
                ClosestScrNormalizedUnitPrice = closest,
                DeviationAmount = deviation,
                DeviationPercent = deviationPercent,
                DeviationTrend = trend,
            });
        }

        rows = rows
            .OrderBy(x => x.MatchReason, StringComparer.Ordinal)
            .ThenByDescending(x => Math.Abs(x.DeviationAmount ?? 0m))
            .ThenBy(x => x.SalesOrderCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.LineNumber)
            .ToList();
        rows = ApplyTrendFilter(rows, queryDto.TrendFilter);
        var filteredNoScr = rows.Count(x => string.Equals(x.MatchReason, "no_scr", StringComparison.Ordinal));
        var filteredAbsent = rows.Count(x => string.Equals(x.MatchReason, "price_absent", StringComparison.Ordinal));
        return (rows, filteredNoScr, filteredAbsent);
    }

    /// <summary>
    /// 取该日已生效的一条销售条件（单据日落在 ValidFrom～ValidTo 内，取 ValidFrom 最晚的一笔；同日 PR00 优先）
    /// </summary>
    /// <param name="source">候选销售条件；空则无生效价</param>
    /// <param name="day">订单日或开票日</param>
    /// <returns>0 或 1 条</returns>
    private static List<TaktSalesConditionHeader> ResolveEffectiveOnDay(
        IEnumerable<TaktSalesConditionHeader>? source,
        DateTime day)
    {
        if (source == null)
        {
            return new List<TaktSalesConditionHeader>();
        }
        var picked = source
            .Where(p => p.ValidFrom.Date <= day && p.ValidTo.Date >= day)
            .OrderByDescending(p => p.ValidFrom)
            .ThenBy(p => string.Equals(p.PriceType, GrossPriceType, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenByDescending(p => p.Id)
            .FirstOrDefault();
        if (picked == null)
        {
            return new List<TaktSalesConditionHeader>();
        }
        return new List<TaktSalesConditionHeader> { picked };
    }

    /// <summary>
    /// 取这一笔已生效条件按数量解析出的那一个折算单价
    /// </summary>
    private static List<TaktSalesPricePeriodPriceDto> CollectApplicablePeriodPrices(
        IReadOnlyList<TaktSalesConditionHeader> conditions,
        decimal quantity,
        IReadOnlyDictionary<long, List<TaktSalesConditionLine>> priceItemsByPriceId,
        IReadOnlyDictionary<long, List<TaktSalesConditionScaleQuantity>> scaleQtyByItemId,
        IReadOnlyDictionary<long, List<TaktSalesConditionScaleValue>> scaleValByItemId)
    {
        var result = new List<TaktSalesPricePeriodPriceDto>();
        foreach (var condition in conditions)
        {
            if (!priceItemsByPriceId.TryGetValue(condition.Id, out var lines) || lines.Count == 0)
            {
                continue;
            }
            var line = lines
                .Where(i => i.IsObsolete == 0)
                .OrderBy(i => string.Equals(i.PriceType, GrossPriceType, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(i => i.SalesConditionSeq)
                .ThenBy(i => i.Id)
                .FirstOrDefault();
            if (line == null)
            {
                continue;
            }
            var qtyRows = scaleQtyByItemId.TryGetValue(line.Id, out var qtyScales)
                ? qtyScales
                : new List<TaktSalesConditionScaleQuantity>();
            var valRows = scaleValByItemId.TryGetValue(line.Id, out var valScales)
                ? valScales
                : new List<TaktSalesConditionScaleValue>();
            var basis = line.ScaleBasis?.Trim() ?? string.Empty;
            var preferQuantity = string.Equals(basis, QuantityScaleBasis, StringComparison.OrdinalIgnoreCase)
                || (!string.Equals(basis, ValueScaleBasis, StringComparison.OrdinalIgnoreCase) && qtyRows.Count > 0);
            string priceSource;
            decimal rawPrice;
            decimal? scaleQty = null;
            decimal? scaleVal = null;
            int? scaleSeq = null;
            if (preferQuantity && qtyRows.Count > 0)
            {
                var matched = qtyRows
                    .Where(s => s.ScaleQuantity <= quantity)
                    .OrderByDescending(s => s.ScaleQuantity)
                    .FirstOrDefault()
                    ?? qtyRows.OrderBy(s => s.ScaleQuantity).First();
                rawPrice = matched.Price;
                priceSource = "scaleQuantity";
                scaleQty = matched.ScaleQuantity;
                scaleSeq = matched.SalesScaleSeq;
            }
            else if (valRows.Count > 0)
            {
                var matched = valRows
                    .Where(s => s.ScaleValue <= quantity)
                    .OrderByDescending(s => s.ScaleValue)
                    .FirstOrDefault()
                    ?? valRows.OrderBy(s => s.ScaleValue).First();
                rawPrice = matched.Price;
                priceSource = "scaleValue";
                scaleVal = matched.ScaleValue;
                scaleSeq = matched.SalesScaleSeq;
            }
            else
            {
                rawPrice = line.Price;
                priceSource = "item";
            }
            var unit = line.PriceUnit <= 0 ? 1 : line.PriceUnit;
            result.Add(new TaktSalesPricePeriodPriceDto
            {
                SalesConditionCode = condition.SalesConditionCode,
                PriceType = condition.PriceType,
                ValidFrom = condition.ValidFrom.Date,
                ValidTo = condition.ValidTo.Date,
                PriceSource = priceSource,
                SalesConditionSeq = line.SalesConditionSeq,
                SalesScaleSeq = scaleSeq,
                ScaleQuantity = scaleQty,
                ScaleValue = scaleVal,
                Price = rawPrice,
                PriceUnit = unit,
                NormalizedUnitPrice = TaktPriceTrendAnalysisHelper.NormalizeUnitPrice(rawPrice, unit),
            });
        }
        return result;
    }

    /// <summary>
    /// 周期价目展示文案
    /// </summary>
    /// <param name="prices">价目点</param>
    /// <returns>文案</returns>
    private static string FormatPeriodPricesText(IReadOnlyList<TaktSalesPricePeriodPriceDto> prices)
    {
        if (prices.Count == 0)
        {
            return string.Empty;
        }
        var builder = new StringBuilder();
        for (var i = 0; i < prices.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(" | ");
            }
            var p = prices[i];
            var source = p.PriceSource switch
            {
                "scaleQuantity" => $"量≥{p.ScaleQuantity:0.####}",
                "scaleValue" => $"值≥{p.ScaleValue:0.####}",
                _ => "条件行",
            };
            builder.Append(CultureInfo.InvariantCulture, $"{p.SalesConditionCode} {p.ValidFrom:yyyy-MM-dd}~{p.ValidTo:yyyy-MM-dd} {source} {p.NormalizedUnitPrice:0.00000}");
        }
        return builder.ToString();
    }

    /// <summary>
    /// billing 价偏离客户选项（工厂 + 开票期间）
    /// </summary>
    public async Task<List<TaktSelectOption>> GetSalesBillingPriceDeviationCustomerOptionsAsync(
        string? plantCode = null,
        string? keyword = null,
        DateTime? periodDateStart = null,
        DateTime? periodDateEnd = null)
    {
        if (string.IsNullOrWhiteSpace(plantCode) || periodDateStart == null || periodDateEnd == null)
        {
            return new List<TaktSelectOption>();
        }
        var plant = plantCode.Trim();
        var (rangeStart, rangeEnd) = TaktPriceTrendAnalysisHelper.ResolveTrendDateRange(periodDateStart, periodDateEnd);
        var headers = await _salesBillingHeaderRepository.GetListAsync(x =>
            x.BillingDate >= rangeStart && x.BillingDate <= rangeEnd && x.CustomerCode != string.Empty);
        if (headers.Count == 0)
        {
            return new List<TaktSelectOption>();
        }
        var headerById = headers.ToDictionary(x => x.Id);
        var items = await LoadInChunksAsync(
            headerById.Keys.ToList(),
            chunk => _salesBillingLineRepository.GetListAsync(
                x => chunk.Contains(x.SalesBillingHeaderId) && x.IsObsolete == 0 && x.PlantCode == plant));
        IEnumerable<TaktSalesBillingHeader> matched = items
            .Where(x => headerById.ContainsKey(x.SalesBillingHeaderId))
            .Select(x => headerById[x.SalesBillingHeaderId]);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            matched = matched.Where(x => x.CustomerCode.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }
        return matched
            .GroupBy(x => x.CustomerCode, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Take(MaxPartnerOptions)
            .Select(g => new TaktSelectOption { DictLabel = g.Key, DictValue = g.Key })
            .ToList();
    }

    /// <summary>
    /// billing 价偏离物料选项（工厂 + 开票期间 + 可选客户）
    /// </summary>
    public async Task<List<TaktSelectOption>> GetSalesBillingPriceDeviationMaterialOptionsAsync(
        string? plantCode = null,
        string? keyword = null,
        string? customerCode = null,
        DateTime? periodDateStart = null,
        DateTime? periodDateEnd = null)
    {
        if (string.IsNullOrWhiteSpace(plantCode) || periodDateStart == null || periodDateEnd == null)
        {
            return new List<TaktSelectOption>();
        }
        var plant = plantCode.Trim();
        var (rangeStart, rangeEnd) = TaktPriceTrendAnalysisHelper.ResolveTrendDateRange(periodDateStart, periodDateEnd);
        var headers = await _salesBillingHeaderRepository.GetListAsync(x =>
            x.BillingDate >= rangeStart && x.BillingDate <= rangeEnd);
        if (!string.IsNullOrWhiteSpace(customerCode))
        {
            var customer = customerCode.Trim();
            headers = headers
                .Where(x => string.Equals(x.CustomerCode, customer, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (headers.Count == 0)
        {
            return new List<TaktSelectOption>();
        }
        var headerIds = headers.Select(x => x.Id).ToList();
        var items = await LoadInChunksAsync(
            headerIds,
            chunk => _salesBillingLineRepository.GetListAsync(
                x => chunk.Contains(x.SalesBillingHeaderId)
                    && x.IsObsolete == 0
                    && x.PlantCode == plant
                    && x.MaterialCode != string.Empty));
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            items = items
                .Where(x => x.MaterialCode.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        return items
            .GroupBy(x => x.MaterialCode, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Take(MaxMaterialOptions)
            .Select(g => new TaktSelectOption
            {
                DictLabel = string.IsNullOrWhiteSpace(g.First().MaterialDescription) ? g.Key : $"{g.Key} {g.First().MaterialDescription}",
                DictValue = g.Key,
            })
            .ToList();
    }

    /// <summary>
    /// billing 价偏离分析（分页）
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>偏离结果</returns>
    public async Task<TaktSalesBillingPriceDeviationResultDto> GetSalesBillingPriceDeviationAnalysisAsync(
        TaktSalesBillingPriceDeviationQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        var pageIndex = TaktPagedClamp.NormalizePageIndex(queryDto.PageIndex);
        var pageSize = TaktPagedClamp.NormalizePageSize(queryDto.PageSize);
        var skip = TaktPagedClamp.ComputeSkip(pageIndex, pageSize);
        var built = await BuildSalesBillingPriceDeviationRowsAsync(queryDto);
        var pageRows = built.Rows.Skip(skip).Take(pageSize).ToList();
        return new TaktSalesBillingPriceDeviationResultDto
        {
            Paged = TaktPagedResult<TaktSalesBillingPriceDeviationDto>.Create(pageRows, built.Rows.Count, pageIndex, pageSize),
            DeviationCount = built.Rows.Count,
            NoScrCount = built.NoScrCount,
            PriceAbsentCount = built.PriceAbsentCount,
        };
    }

    /// <summary>
    /// 导出 billing 价偏离清单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSalesBillingPriceDeviationAnalysisAsync(
        TaktSalesBillingPriceDeviationQueryDto query,
        string? sheetName = null,
        string? fileName = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        var built = await BuildSalesBillingPriceDeviationRowsAsync(query);
        var columnKeys = new[]
        {
            "plantCode", "billingDocumentCode", "lineNumber", "billingDate",
            "customerCode", "materialCode", "materialDescription", "quantity", "billingUnitPrice",
            "scrPricesText", "scrSalesConditionCodes", "scrValidPeriod",
            "deviationAmount", "deviationPercent", "deviationTrend",
        };
        var columnLabels = new[]
        {
            "工厂", "开票凭证", "行号", "开票日期",
            "客户", "物料编码", "物料描述", "数量", "开票单价",
            "SCR价格", "SCR条件", "SCR生效周期",
            "价差", "价差比", "方向",
        };
        var exportRows = built.Rows.Select(row => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["plantCode"] = row.PlantCode,
            ["billingDocumentCode"] = row.BillingDocumentCode,
            ["lineNumber"] = row.LineNumber,
            ["billingDate"] = row.BillingDate.Date,
            ["customerCode"] = row.CustomerCode,
            ["materialCode"] = row.MaterialCode,
            ["materialDescription"] = row.MaterialDescription,
            ["quantity"] = row.Quantity,
            ["billingUnitPrice"] = row.BillingUnitPrice,
            ["scrValidPeriod"] = row.ScrValidPeriod,
            ["scrSalesConditionCodes"] = row.ScrSalesConditionCodes,
            ["scrPricesText"] = row.ClosestScrNormalizedUnitPrice,
            ["deviationAmount"] = row.DeviationAmount,
            ["deviationPercent"] = row.DeviationPercent,
            ["deviationTrend"] = row.DeviationTrend,
        }).ToList();
        return await TaktExcelHelper.ExportDictionaryRowsAsync(
            exportRows,
            columnKeys,
            columnLabels,
            sheetName ?? "billing价偏离",
            fileName ?? TaktNamingHelper.PlantPrefixedTrendExportBase(query.PlantCode, "billing价偏离"));
    }

    /// <summary>
    /// 构建 billing 命中行（一笔开票行对一笔开票日已生效条件）
    /// </summary>
    private async Task<(List<TaktSalesBillingPriceDeviationDto> Rows, int NoScrCount, int PriceAbsentCount)> BuildSalesBillingPriceDeviationRowsAsync(
        TaktSalesBillingPriceDeviationQueryDto queryDto)
    {
        if (string.IsNullOrWhiteSpace(queryDto.PlantCode))
        {
            ThrowBusinessException("请选择工厂代码");
        }
        var plant = queryDto.PlantCode.Trim();
        var (rangeStart, rangeEnd) = TaktPriceTrendAnalysisHelper.ResolveTrendDateRange(
            queryDto.PeriodDateStart,
            queryDto.PeriodDateEnd);
        EnsureCustomerAndMaterialWhenPeriodExceedsOneMonth(rangeStart, rangeEnd, queryDto.CustomerCode, queryDto.MaterialCode);
        var headers = await _salesBillingHeaderRepository.GetListAsync(x =>
            x.BillingDate >= rangeStart && x.BillingDate <= rangeEnd);
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerCode))
        {
            var customer = queryDto.CustomerCode.Trim();
            headers = headers
                .Where(x => string.Equals(x.CustomerCode, customer, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (headers.Count == 0)
        {
            return (new List<TaktSalesBillingPriceDeviationDto>(), 0, 0);
        }
        var headerById = headers.ToDictionary(x => x.Id);
        var items = await LoadInChunksAsync(
            headerById.Keys.ToList(),
            chunk => _salesBillingLineRepository.GetListAsync(
                x => chunk.Contains(x.SalesBillingHeaderId) && x.IsObsolete == 0 && x.PlantCode == plant));
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
        {
            var material = queryDto.MaterialCode.Trim();
            items = items
                .Where(x => !string.IsNullOrWhiteSpace(x.MaterialCode)
                    && x.MaterialCode.Contains(material, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (items.Count == 0)
        {
            return (new List<TaktSalesBillingPriceDeviationDto>(), 0, 0);
        }
        var prices = await _salesConditionRepository.GetListAsync(x => x.PlantCode == plant);
        if (!string.IsNullOrWhiteSpace(queryDto.PriceType))
        {
            var priceType = queryDto.PriceType.Trim();
            prices = prices.Where(x => string.Equals(x.PriceType, priceType, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        var priceIds = prices.Select(x => x.Id).ToList();
        var priceItems = await LoadInChunksAsync(
            priceIds,
            chunk => _salesConditionLineRepository.GetListAsync(
                x => chunk.Contains(x.SalesConditionHeaderId) && x.IsObsolete == 0));
        var priceItemIds = priceItems.Select(x => x.Id).ToList();
        var scaleQuantities = await LoadInChunksAsync(
            priceItemIds,
            chunk => _scaleQuantityRepository.GetListAsync(
                x => chunk.Contains(x.SalesConditionLineId) && x.IsObsolete == 0));
        var scaleValues = await LoadInChunksAsync(
            priceItemIds,
            chunk => _scaleValueRepository.GetListAsync(
                x => chunk.Contains(x.SalesConditionLineId) && x.IsObsolete == 0));
        var priceItemsByPriceId = priceItems
            .GroupBy(x => x.SalesConditionHeaderId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.SalesConditionSeq).ToList());
        var scaleQtyByItemId = scaleQuantities
            .GroupBy(x => x.SalesConditionLineId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.SalesScaleSeq).ToList());
        var scaleValByItemId = scaleValues
            .GroupBy(x => x.SalesConditionLineId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.SalesScaleSeq).ToList());
        var pricesByCustomerMaterial = prices
            .GroupBy(x => $"{x.CustomerCode}\u001f{x.MaterialCode}", StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);
        var rows = new List<TaktSalesBillingPriceDeviationDto>();
        foreach (var item in items)
        {
            if (!headerById.TryGetValue(item.SalesBillingHeaderId, out var header))
            {
                continue;
            }
            if (string.IsNullOrWhiteSpace(item.MaterialCode) || string.IsNullOrWhiteSpace(header.CustomerCode))
            {
                continue;
            }
            var qtyAbs = Math.Abs(item.BillingQuantity ?? 0m);
            if (qtyAbs <= UnitPriceEpsilon)
            {
                continue;
            }
            var amountAbs = Math.Abs(item.NetAmount ?? 0m);
            var billingUnit = Math.Round(amountAbs / qtyAbs, 5, MidpointRounding.AwayFromZero);
            var billingDate = header.BillingDate.Date;
            var effectiveCondition = ResolveEffectiveOnDay(
                pricesByCustomerMaterial.TryGetValue($"{header.CustomerCode}\u001f{item.MaterialCode}", out var byCustomerMaterial)
                    ? byCustomerMaterial
                    : null,
                billingDate);
            var applicablePrice = CollectApplicablePeriodPrices(
                effectiveCondition,
                qtyAbs,
                priceItemsByPriceId,
                scaleQtyByItemId,
                scaleValByItemId).FirstOrDefault();
            if (applicablePrice == null
                || Math.Abs(applicablePrice.NormalizedUnitPrice - billingUnit) <= UnitPriceEpsilon)
            {
                continue;
            }
            var periodPrices = new List<TaktSalesPricePeriodPriceDto> { applicablePrice };
            var matchReason = "price_absent";
            decimal? closest = applicablePrice?.NormalizedUnitPrice;
            decimal? deviation = null;
            decimal? deviationPercent = null;
            var trend = "none";
            if (closest.HasValue)
            {
                deviation = Math.Round(billingUnit - closest.Value, 5, MidpointRounding.AwayFromZero);
                if (Math.Abs(closest.Value) > UnitPriceEpsilon)
                {
                    deviationPercent = Math.Round((billingUnit - closest.Value) / closest.Value, 6, MidpointRounding.AwayFromZero);
                }
                if (deviation > UnitPriceEpsilon)
                {
                    trend = "up";
                }
                else if (deviation < -UnitPriceEpsilon)
                {
                    trend = "down";
                }
            }
            DateTime? scrFrom = effectiveCondition.Count == 0 ? null : effectiveCondition[0].ValidFrom.Date;
            DateTime? scrTo = effectiveCondition.Count == 0 ? null : effectiveCondition[0].ValidTo.Date;
            rows.Add(new TaktSalesBillingPriceDeviationDto
            {
                PlantCode = item.PlantCode,
                BillingDocumentCode = string.IsNullOrWhiteSpace(item.BillingDocumentCode)
                    ? header.BillingDocumentCode
                    : item.BillingDocumentCode,
                LineNumber = item.LineNumber,
                BillingDate = billingDate,
                CustomerCode = header.CustomerCode,
                MaterialCode = item.MaterialCode,
                MaterialDescription = item.MaterialDescription?.Trim() ?? string.Empty,
                CurrencyCode = header.CurrencyCode ?? string.Empty,
                Quantity = qtyAbs,
                BillingUnitPrice = billingUnit,
                SalesDocumentCode = item.SalesDocumentCode,
                MatchReason = matchReason,
                ScrPriceCount = periodPrices.Count,
                ScrPricesInPeriod = periodPrices,
                ScrPricesText = FormatPeriodPricesText(periodPrices),
                ScrSalesConditionCodes = effectiveCondition.Count == 0 ? string.Empty : effectiveCondition[0].SalesConditionCode,
                ScrValidFrom = scrFrom,
                ScrValidTo = scrTo,
                ScrValidPeriod = scrFrom.HasValue && scrTo.HasValue ? $"{scrFrom.Value:yyyy-MM-dd}~{scrTo.Value:yyyy-MM-dd}" : string.Empty,
                ClosestScrNormalizedUnitPrice = closest,
                DeviationAmount = deviation,
                DeviationPercent = deviationPercent,
                DeviationTrend = trend,
            });
        }
        rows = rows
            .OrderBy(x => x.MatchReason, StringComparer.Ordinal)
            .ThenByDescending(x => Math.Abs(x.DeviationAmount ?? 0m))
            .ThenBy(x => x.BillingDocumentCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.LineNumber)
            .ToList();
        rows = ApplyBillingTrendFilter(rows, queryDto.TrendFilter);
        return (
            rows,
            rows.Count(x => string.Equals(x.MatchReason, "no_scr", StringComparison.Ordinal)),
            rows.Count(x => string.Equals(x.MatchReason, "price_absent", StringComparison.Ordinal)));
    }

    /// <summary>
    /// 按涨跌方向筛选销售订单偏离行
    /// </summary>
    private static List<TaktSalesPriceDeviationDto> ApplyTrendFilter(
        List<TaktSalesPriceDeviationDto> rows,
        string? trendFilter)
    {
        var filter = trendFilter?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(filter))
        {
            return rows;
        }
        if (string.Equals(filter, "changed", StringComparison.OrdinalIgnoreCase))
        {
            return rows
                .Where(x => string.Equals(x.DeviationTrend, "up", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(x.DeviationTrend, "down", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (string.Equals(filter, "up", StringComparison.OrdinalIgnoreCase)
            || string.Equals(filter, "down", StringComparison.OrdinalIgnoreCase))
        {
            return rows
                .Where(x => string.Equals(x.DeviationTrend, filter, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        return rows;
    }

    /// <summary>
    /// 按涨跌方向筛选 billing 偏离行
    /// </summary>
    private static List<TaktSalesBillingPriceDeviationDto> ApplyBillingTrendFilter(
        List<TaktSalesBillingPriceDeviationDto> rows,
        string? trendFilter)
    {
        var filter = trendFilter?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(filter))
        {
            return rows;
        }
        if (string.Equals(filter, "changed", StringComparison.OrdinalIgnoreCase))
        {
            return rows
                .Where(x => string.Equals(x.DeviationTrend, "up", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(x.DeviationTrend, "down", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (string.Equals(filter, "up", StringComparison.OrdinalIgnoreCase)
            || string.Equals(filter, "down", StringComparison.OrdinalIgnoreCase))
        {
            return rows
                .Where(x => string.Equals(x.DeviationTrend, filter, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        return rows;
    }

    /// <summary>
    /// 期间跨月超过 1 个月时，客户和物料都必填
    /// </summary>
    private void EnsureCustomerAndMaterialWhenPeriodExceedsOneMonth(
        DateTime rangeStart,
        DateTime rangeEnd,
        string? customerCode,
        string? materialCode)
    {
        var monthCount = ((rangeEnd.Year - rangeStart.Year) * 12) + rangeEnd.Month - rangeStart.Month + 1;
        if (monthCount <= 1)
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(customerCode) || string.IsNullOrWhiteSpace(materialCode))
        {
            ThrowBusinessException("期间超过一个月时，请选择客户和物料");
        }
    }

    /// <summary>
    /// 按 500 个 Id 分片查询
    /// </summary>
    private static async Task<List<TEntity>> LoadInChunksAsync<TEntity>(
        IReadOnlyList<long> ids,
        Func<List<long>, Task<List<TEntity>>> load)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(ids);
        ArgumentNullException.ThrowIfNull(load);
        var result = new List<TEntity>();
        if (ids.Count == 0)
        {
            return result;
        }
        for (var offset = 0; offset < ids.Count; offset = checked(offset + OrderIdChunkSize))
        {
            var take = Math.Min(OrderIdChunkSize, ids.Count - offset);
            var chunk = new List<long>(take);
            for (var i = 0; i < take; i++)
            {
                chunk.Add(ids[offset + i]);
            }
            var part = await load(chunk);
            if (part.Count > 0)
            {
                result.AddRange(part);
            }
        }
        return result;
    }
}
