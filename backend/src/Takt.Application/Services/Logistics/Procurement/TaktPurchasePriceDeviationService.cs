// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：TaktPurchasePriceDeviationService.cs
// 创建时间：2026-09-20
// 创建人：Takt365(Cursor AI)
// 功能描述：采购价偏离（PO/MIRO 折算单价相对同生效周期适用价，按数量取档）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Text;
using Takt.Application.Dtos.Logistics.Procurement;
using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Procurement;

/// <summary>
/// 采购价偏离 分析服务（读采购订单/采购发票 + 采购价格及等级；与 CRUD 分离）
/// </summary>
public class TaktPurchasePriceDeviationService : TaktServiceBase, ITaktPurchasePriceDeviationService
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
    /// 订单 Id IN 查询分片大小
    /// </summary>
    private const int OrderIdChunkSize = 500;

    private readonly ITaktCompanyRepository<TaktPurchaseOrderHeader> _purchaseOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseOrderLine> _purchaseOrderLineRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseConditionHeader> _purchaseConditionHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseConditionLine> _purchaseConditionLineRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseConditionScaleQuantity> _scaleQuantityRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseConditionScaleValue> _scaleValueRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseInvoiceHeader> _purchaseInvoiceHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseInvoiceLine> _purchaseInvoiceLineRepository;
    private readonly ITaktCompanyRepository<TaktMaterialPlant> _materialPlantRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="purchaseOrderHeaderRepository">采购订单仓储</param>
    /// <param name="purchaseOrderLineRepository">采购订单明细仓储</param>
    /// <param name="purchaseConditionHeaderRepository">采购价格仓储</param>
    /// <param name="purchaseConditionLineRepository">采购条件行仓储</param>
    /// <param name="scaleQuantityRepository">数量等级仓储</param>
    /// <param name="scaleValueRepository">价值等级仓储</param>
    /// <param name="purchaseInvoiceHeaderRepository">采购发票主表仓储</param>
    /// <param name="purchaseInvoiceLineRepository">采购发票明细仓储</param>
    /// <param name="materialPlantRepository">工厂物料仓储</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktPurchasePriceDeviationService(
        ITaktCompanyRepository<TaktPurchaseOrderHeader> purchaseOrderHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseOrderLine> purchaseOrderLineRepository,
        ITaktCompanyRepository<TaktPurchaseConditionHeader> purchaseConditionHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseConditionLine> purchaseConditionLineRepository,
        ITaktCompanyRepository<TaktPurchaseConditionScaleQuantity> scaleQuantityRepository,
        ITaktCompanyRepository<TaktPurchaseConditionScaleValue> scaleValueRepository,
        ITaktCompanyRepository<TaktPurchaseInvoiceHeader> purchaseInvoiceHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseInvoiceLine> purchaseInvoiceLineRepository,
        ITaktCompanyRepository<TaktMaterialPlant> materialPlantRepository,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _purchaseOrderHeaderRepository = purchaseOrderHeaderRepository;
        _purchaseOrderLineRepository = purchaseOrderLineRepository;
        _purchaseConditionHeaderRepository = purchaseConditionHeaderRepository;
        _purchaseConditionLineRepository = purchaseConditionLineRepository;
        _scaleQuantityRepository = scaleQuantityRepository;
        _scaleValueRepository = scaleValueRepository;
        _purchaseInvoiceHeaderRepository = purchaseInvoiceHeaderRepository;
        _purchaseInvoiceLineRepository = purchaseInvoiceLineRepository;
        _materialPlantRepository = materialPlantRepository;
    }

    /// <summary>
    /// 查询栏工厂选项（采购订单本表 PlantCode 去重）
    /// </summary>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="keyword">关键字（可选）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetPurchasePriceDeviationPlantOptionsAsync(
        string? plantCode = null,
        string? keyword = null)
    {
        var list = await _purchaseOrderHeaderRepository.GetListAsync(x => true);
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
    /// 查询栏供应商选项（工厂 + 订单期间，订单本表去重）
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">关键字（可选）</param>
    /// <param name="periodDateStart">订单期间起（当月首日）</param>
    /// <param name="periodDateEnd">订单期间止（当月首日）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetPurchasePriceDeviationSupplierOptionsAsync(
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
        var list = await _purchaseOrderHeaderRepository.GetListAsync(x =>
            x.PlantCode == plant
            && x.OrderDate >= rangeStart
            && x.OrderDate <= rangeEnd
            && x.SupplierCode != null
            && x.SupplierCode != string.Empty);
        IEnumerable<TaktPurchaseOrderHeader> filtered = list;
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            filtered = list.Where(x =>
                x.SupplierCode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                || x.SupplierName1.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }
        return filtered
            .GroupBy(x => x.SupplierCode, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Take(MaxPartnerOptions)
            .Select(g =>
            {
                var first = g.First();
                return new TaktSelectOption
                {
                    DictLabel = string.IsNullOrWhiteSpace(first.SupplierName1)
                        ? g.Key
                        : $"{g.Key} {first.SupplierName1}",
                    DictValue = g.Key,
                };
            })
            .ToList();
    }

    /// <summary>
    /// 查询栏物料选项（工厂 + 订单期间 + 可选供应商；订单明细去重；远程搜索上限）
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">关键字（可选）</param>
    /// <param name="supplierCode">供应商（可选）</param>
    /// <param name="periodDateStart">订单期间起（当月首日）</param>
    /// <param name="periodDateEnd">订单期间止（当月首日）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetPurchasePriceDeviationMaterialOptionsAsync(
        string? plantCode = null,
        string? keyword = null,
        string? supplierCode = null,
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
        var orders = await _purchaseOrderHeaderRepository.GetListAsync(x =>
            x.PlantCode == plant
            && x.OrderDate >= rangeStart
            && x.OrderDate <= rangeEnd);
        if (!string.IsNullOrWhiteSpace(supplierCode))
        {
            var supplier = supplierCode.Trim();
            orders = orders
                .Where(x => string.Equals(x.SupplierCode, supplier, StringComparison.OrdinalIgnoreCase))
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
            var items = await _purchaseOrderLineRepository.GetListAsync(
                x => chunkIds.Contains(x.PurchaseOrderHeaderId)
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
        var plantDescriptions = await LoadPlantMaterialDescriptionsAsync(plant, map.Keys);
        foreach (var code in map.Keys.ToList())
        {
            map[code] = ResolveDisplayedMaterialDescription(code, map[code], plantDescriptions);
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
    /// PO 价偏离 PCR 分析（分页）
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>偏离结果</returns>
    public async Task<TaktPurchasePriceDeviationResultDto> GetPurchasePriceDeviationAnalysisAsync(
        TaktPurchasePriceDeviationQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        var pageIndex = TaktPagedClamp.NormalizePageIndex(queryDto.PageIndex);
        var pageSize = TaktPagedClamp.NormalizePageSize(queryDto.PageSize);
        var skip = TaktPagedClamp.ComputeSkip(pageIndex, pageSize);
        var built = await BuildPurchasePriceDeviationRowsAsync(queryDto);
        var pageRows = built.Rows.Skip(skip).Take(pageSize).ToList();
        return new TaktPurchasePriceDeviationResultDto
        {
            Paged = TaktPagedResult<TaktPurchasePriceDeviationDto>.Create(
                pageRows, built.Rows.Count, pageIndex, pageSize),
            DeviationCount = built.Rows.Count,
            NoPirCount = built.NoPirCount,
            PriceAbsentCount = built.PriceAbsentCount,
        };
    }

    /// <summary>
    /// 导出 PO 价偏离 PCR 清单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportPurchasePriceDeviationAnalysisAsync(
        TaktPurchasePriceDeviationQueryDto query,
        string? sheetName = null,
        string? fileName = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        var built = await BuildPurchasePriceDeviationRowsAsync(query);
        var columnKeys = new[]
        {
            "plantCode", "purchaseOrderCode", "lineNumber", "orderDate",
            "supplierCode", "supplierName", "materialCode", "materialDescription",
            "orderQuantity", "poUnitPrice", "pirPricesText", "pirPurchaseConditionCodes", "pirValidPeriod",
            "deviationAmount", "deviationPercent",
        };
        var columnLabels = new[]
        {
            "工厂", "采购订单", "行号", "订单日期",
            "供应商编码", "供应商名称", "物料编码", "物料描述",
            "数量", "PO单价", "PCR价格", "PCR条件", "PCR生效周期",
            "价差", "价差比%",
        };
        var exportRows = built.Rows.Select(row => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["plantCode"] = row.PlantCode,
            ["purchaseOrderCode"] = row.PurchaseOrderCode,
            ["lineNumber"] = row.LineNumber,
            ["orderDate"] = row.OrderDate.Date,
            ["supplierCode"] = row.SupplierCode,
            ["supplierName"] = row.SupplierName,
            ["materialCode"] = row.MaterialCode,
            ["materialDescription"] = row.MaterialDescription,
            ["orderQuantity"] = row.OrderQuantity,
            ["poUnitPrice"] = row.PoUnitPrice,
            ["pirValidPeriod"] = row.PirValidPeriod,
            ["pirPurchaseConditionCodes"] = row.PirPurchaseConditionCodes,
            ["pirPricesText"] = row.ClosestPirNormalizedUnitPrice,
            ["deviationAmount"] = row.DeviationAmount,
            ["deviationPercent"] = row.DeviationPercent.HasValue
                ? Math.Round(row.DeviationPercent.Value * 100m, 4, MidpointRounding.AwayFromZero)
                : null,
        }).ToList();
        return await TaktExcelHelper.ExportDictionaryRowsAsync(
            exportRows,
            columnKeys,
            columnLabels,
            sheetName ?? "采购价偏离",
            fileName ?? TaktNamingHelper.PlantPrefixedTrendExportBase(query.PlantCode, "采购价偏离"),
            columnWidths: new Dictionary<string, double>(StringComparer.Ordinal)
            {
                ["plantCode"] = 10d,
                ["purchaseOrderCode"] = 14d,
                ["materialCode"] = 14d,
                ["poUnitPrice"] = 12d,
                ["pirPurchaseConditionCodes"] = 16d,
                ["pirPricesText"] = 14d,
                ["deviationAmount"] = 12d,
                ["deviationPercent"] = 12d,
            });
    }

    /// <summary>
    /// 构建命中行（仅当订单日已生效条件的折算单价与采购单价不一致时输出）
    /// </summary>
    /// <param name="queryDto">查询</param>
    /// <returns>命中行与汇总</returns>
    private async Task<(List<TaktPurchasePriceDeviationDto> Rows, int NoPirCount, int PriceAbsentCount)> BuildPurchasePriceDeviationRowsAsync(
        TaktPurchasePriceDeviationQueryDto queryDto)
    {
        if (string.IsNullOrWhiteSpace(queryDto.PlantCode))
        {
            ThrowBusinessException("请选择工厂代码");
        }
        var plant = queryDto.PlantCode.Trim();
        var (rangeStart, rangeEnd) = TaktPriceTrendAnalysisHelper.ResolveTrendDateRange(
            queryDto.PeriodDateStart,
            queryDto.PeriodDateEnd);
        EnsureSupplierAndMaterialWhenPeriodExceedsOneMonth(rangeStart, rangeEnd, queryDto.SupplierCode, queryDto.MaterialCode);

        var orders = await _purchaseOrderHeaderRepository.GetListAsync(x =>
            x.PlantCode == plant
            && x.OrderDate >= rangeStart
            && x.OrderDate <= rangeEnd);
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
        {
            var supplier = queryDto.SupplierCode.Trim();
            orders = orders
                .Where(x => string.Equals(x.SupplierCode, supplier, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (orders.Count == 0)
        {
            return (new List<TaktPurchasePriceDeviationDto>(), 0, 0);
        }

        var orderById = orders.ToDictionary(x => x.Id);
        var orderIds = orderById.Keys.ToList();
        var items = await LoadInChunksAsync(
            orderIds,
            chunk => _purchaseOrderLineRepository.GetListAsync(
                x => chunk.Contains(x.PurchaseOrderHeaderId) && x.IsObsolete == 0));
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
            return (new List<TaktPurchasePriceDeviationDto>(), 0, 0);
        }
        var plantMaterialDescriptions = await LoadPlantMaterialDescriptionsAsync(
            plant,
            items.Select(x => x.MaterialCode ?? string.Empty));

        var prices = await _purchaseConditionHeaderRepository.GetListAsync(x => x.PlantCode == plant);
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
            chunk => _purchaseConditionLineRepository.GetListAsync(
                x => chunk.Contains(x.PurchaseConditionHeaderId) && x.IsObsolete == 0));
        var priceItemIds = priceItems.Select(x => x.Id).ToList();
        var scaleQuantities = await LoadInChunksAsync(
            priceItemIds,
            chunk => _scaleQuantityRepository.GetListAsync(
                x => chunk.Contains(x.PurchaseConditionLineId) && x.IsObsolete == 0));
        var scaleValues = await LoadInChunksAsync(
            priceItemIds,
            chunk => _scaleValueRepository.GetListAsync(
                x => chunk.Contains(x.PurchaseConditionLineId) && x.IsObsolete == 0));

        var priceItemsByPriceId = priceItems
            .GroupBy(x => x.PurchaseConditionHeaderId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.PurchaseConditionSeq).ToList());
        var scaleQtyByItemId = scaleQuantities
            .GroupBy(x => x.PurchaseConditionLineId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.PurchaseScaleSeq).ToList());
        var scaleValByItemId = scaleValues
            .GroupBy(x => x.PurchaseConditionLineId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.PurchaseScaleSeq).ToList());

        var pricesBySupplierMaterial = prices
            .GroupBy(
                x => $"{x.SupplierCode}\u001f{x.MaterialCode}",
                StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        var rows = new List<TaktPurchasePriceDeviationDto>();

        foreach (var item in items)
        {
            if (!orderById.TryGetValue(item.PurchaseOrderHeaderId, out var order))
            {
                continue;
            }
            if (string.IsNullOrWhiteSpace(item.MaterialCode))
            {
                continue;
            }
            var orderDate = order.OrderDate.Date;
            var poNorm = TaktPriceTrendAnalysisHelper.NormalizeUnitPrice(item.PurchaseUnitPrice, item.PurchasePerUnit);
            var effectiveCondition = ResolvePirsInPeriod(
                order,
                item.MaterialCode,
                orderDate,
                pricesBySupplierMaterial);
            var applicablePrice = CollectApplicablePeriodPrices(
                effectiveCondition,
                item.OrderQuantity,
                priceItemsByPriceId,
                scaleQtyByItemId,
                scaleValByItemId).FirstOrDefault();

            if (applicablePrice == null
                || Math.Abs(applicablePrice.NormalizedUnitPrice - poNorm) <= UnitPriceEpsilon)
            {
                continue;
            }

            var periodPrices = new List<TaktPurchasePricePeriodPriceDto> { applicablePrice };
            var matchReason = "price_absent";
            decimal? closest = applicablePrice?.NormalizedUnitPrice;
            decimal? deviation = null;
            decimal? deviationPercent = null;
            var trend = "none";
            if (closest.HasValue)
            {
                deviation = Math.Round(poNorm - closest.Value, 5, MidpointRounding.AwayFromZero);
                if (Math.Abs(closest.Value) > UnitPriceEpsilon)
                {
                    deviationPercent = Math.Round(
                        (poNorm - closest.Value) / closest.Value,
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

            DateTime? pirFrom = effectiveCondition.Count == 0
                ? null
                : effectiveCondition[0].ValidFrom.Date;
            DateTime? pirTo = effectiveCondition.Count == 0
                ? null
                : effectiveCondition[0].ValidTo.Date;
            var pirValidPeriod = pirFrom.HasValue && pirTo.HasValue
                ? $"{pirFrom.Value:yyyy-MM-dd}~{pirTo.Value:yyyy-MM-dd}"
                : string.Empty;

            rows.Add(new TaktPurchasePriceDeviationDto
            {
                PlantCode = order.PlantCode,
                PurchaseOrderCode = order.PurchaseOrderCode,
                LineNumber = item.LineNumber,
                OrderDate = orderDate,
                PricingDate = orderDate,
                SupplierCode = order.SupplierCode,
                SupplierName = order.SupplierName1,
                MaterialCode = item.MaterialCode!,
                MaterialDescription = ResolveDisplayedMaterialDescription(
                    item.MaterialCode!,
                    item.MaterialDescription,
                    plantMaterialDescriptions),
                CurrencyCode = order.CurrencyCode,
                OrderQuantity = item.OrderQuantity,
                PoUnitPrice = item.PurchaseUnitPrice,
                PoPerUnit = item.PurchasePerUnit,
                PoNormalizedUnitPrice = poNorm,
                PurchaseConditionCode = item.PricingConditionCode,
                MatchReason = matchReason,
                PirPriceCount = periodPrices.Count,
                PirPricesInPeriod = periodPrices,
                PirPricesText = FormatPeriodPricesText(periodPrices),
                PirPurchaseConditionCodes = effectiveCondition.Count == 0
                    ? string.Empty
                    : effectiveCondition[0].PurchaseConditionCode,
                PirValidFrom = pirFrom,
                PirValidTo = pirTo,
                PirValidPeriod = pirValidPeriod,
                ClosestPirNormalizedUnitPrice = closest,
                DeviationAmount = deviation,
                DeviationPercent = deviationPercent,
                DeviationTrend = trend,
            });
        }

        rows = rows
            .OrderBy(x => x.MatchReason, StringComparer.Ordinal)
            .ThenByDescending(x => Math.Abs(x.DeviationAmount ?? 0m))
            .ThenBy(x => x.PurchaseOrderCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.LineNumber)
            .ToList();

        rows = ApplyTrendFilter(rows, queryDto.TrendFilter);
        var filteredNoPir = rows.Count(x => string.Equals(x.MatchReason, "no_pir", StringComparison.Ordinal));
        var filteredAbsent = rows.Count(x => string.Equals(x.MatchReason, "price_absent", StringComparison.Ordinal));
        return (rows, filteredNoPir, filteredAbsent);
    }

    /// <summary>
    /// 按涨跌方向筛选（空=全部；changed=up|down；up；down）
    /// </summary>
    private static List<TaktPurchasePriceDeviationDto> ApplyTrendFilter(
        List<TaktPurchasePriceDeviationDto> rows,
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
                .Where(x =>
                    string.Equals(x.DeviationTrend, "up", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(x.DeviationTrend, "down", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (string.Equals(filter, "up", StringComparison.OrdinalIgnoreCase)
            || string.Equals(filter, "down", StringComparison.OrdinalIgnoreCase))
        {
            return rows
                .Where(x => string.Equals(x.DeviationTrend, filter, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x =>
                    string.Equals(filter, "up", StringComparison.OrdinalIgnoreCase)
                        ? (x.DeviationAmount ?? 0m)
                        : -(x.DeviationAmount ?? 0m))
                .ThenBy(x => x.PurchaseOrderCode, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.LineNumber)
                .ToList();
        }
        return rows;
    }

    /// <summary>
    /// 按订单日取已生效的一条采购条件：同一供应商+物料中，订单日落在 ValidFrom～ValidTo 内的最晚一笔。
    /// 一笔订单行只对这一笔，不把同月其他条件拼在一起。
    /// </summary>
    private static List<TaktPurchaseConditionHeader> ResolvePirsInPeriod(
        TaktPurchaseOrderHeader order,
        string materialCode,
        DateTime orderDate,
        IReadOnlyDictionary<string, List<TaktPurchaseConditionHeader>> pricesBySupplierMaterial)
    {
        pricesBySupplierMaterial.TryGetValue(
            $"{order.SupplierCode}\u001f{materialCode}",
            out var bySupplierMaterial);
        return ResolveEffectiveOnDay(bySupplierMaterial, orderDate);
    }

    /// <summary>
    /// 按 500 个 Id 分片查询，避免 SQL Server 2100 参数上限把整次分析打成失败
    /// </summary>
    /// <typeparam name="TEntity">实体</typeparam>
    /// <param name="ids">主键或外键</param>
    /// <param name="load">单片查询</param>
    /// <returns>合并结果</returns>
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

    /// <summary>
    /// 取这一笔已生效条件按数量解析出的那一个折算单价
    /// </summary>
    private static List<TaktPurchasePricePeriodPriceDto> CollectApplicablePeriodPrices(
        IReadOnlyList<TaktPurchaseConditionHeader> pirs,
        decimal orderQuantity,
        IReadOnlyDictionary<long, List<TaktPurchaseConditionLine>> priceItemsByPriceId,
        IReadOnlyDictionary<long, List<TaktPurchaseConditionScaleQuantity>> scaleQtyByItemId,
        IReadOnlyDictionary<long, List<TaktPurchaseConditionScaleValue>> scaleValByItemId)
    {
        var emptyQty = (IReadOnlyList<TaktPurchaseConditionScaleQuantity>)Array.Empty<TaktPurchaseConditionScaleQuantity>();
        var emptyVal = (IReadOnlyList<TaktPurchaseConditionScaleValue>)Array.Empty<TaktPurchaseConditionScaleValue>();
        var result = new List<TaktPurchasePricePeriodPriceDto>();
        foreach (var pir in pirs)
        {
            if (!priceItemsByPriceId.TryGetValue(pir.Id, out var pirItems) || pirItems.Count == 0)
            {
                continue;
            }
            var pirItem = TaktBomCalculatePurchaseConditionHeaderHelper.ResolveActiveItem(pirItems);
            if (pirItem == null)
            {
                continue;
            }
            var qtyRows = scaleQtyByItemId.TryGetValue(pirItem.Id, out var qtyScales)
                ? (IReadOnlyList<TaktPurchaseConditionScaleQuantity>)qtyScales
                : emptyQty;
            var valRows = scaleValByItemId.TryGetValue(pirItem.Id, out var valScales)
                ? (IReadOnlyList<TaktPurchaseConditionScaleValue>)valScales
                : emptyVal;
            var rawPrice = TaktBomCalculatePurchaseConditionHeaderHelper.ResolveNetPrice(
                pirItem,
                qtyRows,
                valRows,
                orderQuantity);
            var unit = pirItem.PriceUnit <= 0 ? 1 : pirItem.PriceUnit;
            var (priceSource, scaleQty, scaleVal, scaleSeq) = ResolveApplicablePriceSource(
                pirItem,
                qtyRows,
                valRows,
                orderQuantity);
            result.Add(new TaktPurchasePricePeriodPriceDto
            {
                PurchaseConditionCode = pir.PurchaseConditionCode,
                PriceType = pir.PriceType,
                ValidFrom = pir.ValidFrom.Date,
                ValidTo = pir.ValidTo.Date,
                PriceSource = priceSource,
                PurchaseConditionSeq = pirItem.PurchaseConditionSeq,
                PurchaseScaleSeq = scaleSeq,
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
    /// 标注适用价来源（条件行 / 数量等级 / 价值等级）
    /// </summary>
    private static (string Source, decimal? ScaleQuantity, decimal? ScaleValue, int? ScaleSeq) ResolveApplicablePriceSource(
        TaktPurchaseConditionLine item,
        IReadOnlyList<TaktPurchaseConditionScaleQuantity> quantityScales,
        IReadOnlyList<TaktPurchaseConditionScaleValue> valueScales,
        decimal orderQuantity)
    {
        var basis = item.ScaleBasis?.Trim() ?? string.Empty;
        var preferQuantity = string.Equals(
                basis,
                TaktBomCalculatePurchaseConditionHeaderHelper.QuantityScaleBasis,
                StringComparison.OrdinalIgnoreCase)
            || (!string.Equals(
                    basis,
                    TaktBomCalculatePurchaseConditionHeaderHelper.ValueScaleBasis,
                    StringComparison.OrdinalIgnoreCase)
                && quantityScales.Count > 0);
        if (preferQuantity && quantityScales.Count > 0)
        {
            var matched = quantityScales
                .Where(s => s.ScaleQuantity <= orderQuantity)
                .OrderByDescending(s => s.ScaleQuantity)
                .FirstOrDefault()
                ?? quantityScales.OrderBy(s => s.ScaleQuantity).First();
            return ("scaleQuantity", matched.ScaleQuantity, null, matched.PurchaseScaleSeq);
        }
        if (valueScales.Count > 0)
        {
            var matched = valueScales
                .Where(s => s.ScaleValue <= orderQuantity)
                .OrderByDescending(s => s.ScaleValue)
                .FirstOrDefault()
                ?? valueScales.OrderBy(s => s.ScaleValue).First();
            return ("scaleValue", null, matched.ScaleValue, matched.PurchaseScaleSeq);
        }
        return ("item", null, null, null);
    }

    /// <summary>
    /// 周期适用价目展示文案
    /// </summary>
    /// <param name="prices">价目点</param>
    /// <returns>文案</returns>
    private static string FormatPeriodPricesText(IReadOnlyList<TaktPurchasePricePeriodPriceDto> prices)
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
            builder.Append(CultureInfo.InvariantCulture, $"{p.PurchaseConditionCode} {p.ValidFrom:yyyy-MM-dd}~{p.ValidTo:yyyy-MM-dd} {source} {p.NormalizedUnitPrice:0.00000}");
        }
        return builder.ToString();
    }

    /// <summary>
    /// 查询栏工厂选项（物料凭证行 PlantCode 去重）
    /// </summary>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="keyword">关键字（可选）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMiroPricePcrDeviationPlantOptionsAsync(
        string? plantCode = null,
        string? keyword = null)
    {
        var list = await _purchaseInvoiceLineRepository.GetListAsync(x => x.IsObsolete == 0);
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
    /// 查询栏供应商选项（工厂 + 过账期间，凭证行去重）
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">关键字（可选）</param>
    /// <param name="periodDateStart">过账期间起（当月首日）</param>
    /// <param name="periodDateEnd">过账期间止（当月首日）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMiroPricePcrDeviationSupplierOptionsAsync(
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
        var headers = await _purchaseInvoiceHeaderRepository.GetListAsync(x =>
            x.PostingDate >= rangeStart && x.PostingDate <= rangeEnd
            && x.SupplierCode != string.Empty);
        if (headers.Count == 0)
        {
            return new List<TaktSelectOption>();
        }
        var headerById = headers.ToDictionary(x => x.Id);
        var headerIds = headerById.Keys.ToList();
        var items = await LoadInChunksAsync(
            headerIds,
            chunk => _purchaseInvoiceLineRepository.GetListAsync(
                x => chunk.Contains(x.PurchaseInvoiceHeaderId)
                    && x.IsObsolete == 0
                    && x.PlantCode == plant));
        IEnumerable<TaktPurchaseInvoiceHeader> matchedHeaders = items
            .Where(x => headerById.ContainsKey(x.PurchaseInvoiceHeaderId))
            .Select(x => headerById[x.PurchaseInvoiceHeaderId]);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            matchedHeaders = matchedHeaders.Where(x =>
                x.SupplierCode.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }
        return matchedHeaders
            .GroupBy(x => x.SupplierCode, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Take(MaxPartnerOptions)
            .Select(g => new TaktSelectOption
            {
                DictLabel = g.Key,
                DictValue = g.Key,
            })
            .ToList();
    }

    /// <summary>
    /// 查询栏物料选项（工厂 + 过账期间 + 可选供应商；凭证行去重）
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">关键字（可选）</param>
    /// <param name="supplierCode">供应商（可选）</param>
    /// <param name="periodDateStart">过账期间起（当月首日）</param>
    /// <param name="periodDateEnd">过账期间止（当月首日）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMiroPricePcrDeviationMaterialOptionsAsync(
        string? plantCode = null,
        string? keyword = null,
        string? supplierCode = null,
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
        var headers = await _purchaseInvoiceHeaderRepository.GetListAsync(x =>
            x.PostingDate >= rangeStart && x.PostingDate <= rangeEnd);
        if (!string.IsNullOrWhiteSpace(supplierCode))
        {
            var supplier = supplierCode.Trim();
            headers = headers
                .Where(x => string.Equals(x.SupplierCode, supplier, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (headers.Count == 0)
        {
            return new List<TaktSelectOption>();
        }
        var headerIds = headers.Select(x => x.Id).ToList();
        var kw = keyword?.Trim() ?? string.Empty;
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var offset = 0; offset < headerIds.Count; offset = checked(offset + OrderIdChunkSize))
        {
            var take = Math.Min(OrderIdChunkSize, headerIds.Count - offset);
            var chunkIds = headerIds.GetRange(offset, take);
            var items = await _purchaseInvoiceLineRepository.GetListAsync(
                x => chunkIds.Contains(x.PurchaseInvoiceHeaderId)
                    && x.IsObsolete == 0
                    && x.PlantCode == plant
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
                    && !code.Contains(kw, StringComparison.OrdinalIgnoreCase))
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
        var plantDescriptions = await LoadPlantMaterialDescriptionsAsync(plant, map.Keys);
        foreach (var code in map.Keys.ToList())
        {
            map[code] = ResolveDisplayedMaterialDescription(code, map[code], plantDescriptions);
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
    /// MIRO 价偏离 PCR 分析（分页）
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>偏离结果</returns>
    public async Task<TaktMiroPricePcrDeviationResultDto> GetMiroPricePcrDeviationAnalysisAsync(
        TaktMiroPricePcrDeviationQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        var pageIndex = TaktPagedClamp.NormalizePageIndex(queryDto.PageIndex);
        var pageSize = TaktPagedClamp.NormalizePageSize(queryDto.PageSize);
        var skip = TaktPagedClamp.ComputeSkip(pageIndex, pageSize);
        var built = await BuildMiroDeviationRowsAsync(queryDto);
        var pageRows = built.Rows.Skip(skip).Take(pageSize).ToList();
        return new TaktMiroPricePcrDeviationResultDto
        {
            Paged = TaktPagedResult<TaktMiroPricePcrDeviationDto>.Create(
                pageRows, built.Rows.Count, pageIndex, pageSize),
            DeviationCount = built.Rows.Count,
            NoPirCount = built.NoPirCount,
            PriceAbsentCount = built.PriceAbsentCount,
        };
    }

    /// <summary>
    /// 导出 MIRO 价偏离 PCR 清单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMiroPricePcrDeviationAnalysisAsync(
        TaktMiroPricePcrDeviationQueryDto query,
        string? sheetName = null,
        string? fileName = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        var built = await BuildMiroDeviationRowsAsync(query);
        var columnKeys = new[]
        {
            "plantCode", "materialDocumentCode", "lineNumber", "postingDate",
            "supplierCode", "supplierName", "materialCode", "materialDescription",
            "quantity", "miroUnitPrice", "pirPricesText", "pirPurchaseConditionCodes", "pirValidPeriod",
            "deviationAmount", "deviationPercent",
        };
        var columnLabels = new[]
        {
            "工厂", "物料凭证", "行号", "过账日期",
            "供应商编码", "供应商名称", "物料编码", "物料描述",
            "数量", "MIRO单价", "PCR价格", "PCR条件", "PCR生效周期",
            "价差", "价差比%",
        };
        var exportRows = built.Rows.Select(row => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["plantCode"] = row.PlantCode,
            ["materialDocumentCode"] = row.MaterialDocumentCode,
            ["lineNumber"] = row.LineNumber,
            ["postingDate"] = row.PostingDate.Date,
            ["supplierCode"] = row.SupplierCode,
            ["supplierName"] = row.SupplierName,
            ["materialCode"] = row.MaterialCode,
            ["materialDescription"] = row.MaterialDescription,
            ["quantity"] = row.Quantity,
            ["miroUnitPrice"] = row.MiroUnitPrice,
            ["pirValidPeriod"] = row.PirValidPeriod,
            ["pirPurchaseConditionCodes"] = row.PirPurchaseConditionCodes,
            ["pirPricesText"] = row.ClosestPirNormalizedUnitPrice,
            ["deviationAmount"] = row.DeviationAmount,
            ["deviationPercent"] = row.DeviationPercent.HasValue
                ? Math.Round(row.DeviationPercent.Value * 100m, 4, MidpointRounding.AwayFromZero)
                : null,
        }).ToList();
        return await TaktExcelHelper.ExportDictionaryRowsAsync(
            exportRows,
            columnKeys,
            columnLabels,
            sheetName ?? "MIRO价偏离",
            fileName ?? TaktNamingHelper.PlantPrefixedTrendExportBase(query.PlantCode, "MIRO价偏离"),
            columnWidths: new Dictionary<string, double>(StringComparer.Ordinal)
            {
                ["plantCode"] = 10d,
                ["materialDocumentCode"] = 14d,
                ["materialCode"] = 14d,
                ["miroUnitPrice"] = 12d,
                ["pirPurchaseConditionCodes"] = 16d,
                ["pirPricesText"] = 14d,
                ["deviationAmount"] = 12d,
                ["deviationPercent"] = 12d,
            });
    }

    /// <summary>
    /// 构建 MIRO 命中行（仅当过账日已生效条件的折算单价与发票单价不一致时输出）
    /// </summary>
    /// <param name="queryDto">查询</param>
    /// <returns>命中行与汇总</returns>
    private async Task<(List<TaktMiroPricePcrDeviationDto> Rows, int NoPirCount, int PriceAbsentCount)> BuildMiroDeviationRowsAsync(
        TaktMiroPricePcrDeviationQueryDto queryDto)
    {
        if (string.IsNullOrWhiteSpace(queryDto.PlantCode))
        {
            ThrowBusinessException("请选择工厂代码");
        }
        var plant = queryDto.PlantCode.Trim();
        var (rangeStart, rangeEnd) = TaktPriceTrendAnalysisHelper.ResolveTrendDateRange(
            queryDto.PeriodDateStart,
            queryDto.PeriodDateEnd);
        EnsureSupplierAndMaterialWhenPeriodExceedsOneMonth(rangeStart, rangeEnd, queryDto.SupplierCode, queryDto.MaterialCode);

        var headers = await _purchaseInvoiceHeaderRepository.GetListAsync(x =>
            x.PostingDate >= rangeStart && x.PostingDate <= rangeEnd);
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
        {
            var supplier = queryDto.SupplierCode.Trim();
            headers = headers
                .Where(x => string.Equals(x.SupplierCode, supplier, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (headers.Count == 0)
        {
            return (new List<TaktMiroPricePcrDeviationDto>(), 0, 0);
        }
        var headerById = headers.ToDictionary(x => x.Id);
        var headerIds = headerById.Keys.ToList();
        var items = await LoadInChunksAsync(
            headerIds,
            chunk => _purchaseInvoiceLineRepository.GetListAsync(
                x => chunk.Contains(x.PurchaseInvoiceHeaderId)
                    && x.IsObsolete == 0
                    && x.PlantCode == plant));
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
            return (new List<TaktMiroPricePcrDeviationDto>(), 0, 0);
        }
        var plantMaterialDescriptions = await LoadPlantMaterialDescriptionsAsync(
            plant,
            items.Select(x => x.MaterialCode ?? string.Empty));

        var prices = await _purchaseConditionHeaderRepository.GetListAsync(x => x.PlantCode == plant);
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
            chunk => _purchaseConditionLineRepository.GetListAsync(
                x => chunk.Contains(x.PurchaseConditionHeaderId) && x.IsObsolete == 0));
        var priceItemIds = priceItems.Select(x => x.Id).ToList();
        var scaleQuantities = await LoadInChunksAsync(
            priceItemIds,
            chunk => _scaleQuantityRepository.GetListAsync(
                x => chunk.Contains(x.PurchaseConditionLineId) && x.IsObsolete == 0));
        var scaleValues = await LoadInChunksAsync(
            priceItemIds,
            chunk => _scaleValueRepository.GetListAsync(
                x => chunk.Contains(x.PurchaseConditionLineId) && x.IsObsolete == 0));

        var priceItemsByPriceId = priceItems
            .GroupBy(x => x.PurchaseConditionHeaderId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.PurchaseConditionSeq).ToList());
        var scaleQtyByItemId = scaleQuantities
            .GroupBy(x => x.PurchaseConditionLineId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.PurchaseScaleSeq).ToList());
        var scaleValByItemId = scaleValues
            .GroupBy(x => x.PurchaseConditionLineId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.PurchaseScaleSeq).ToList());
        var pricesBySupplierMaterial = prices
            .GroupBy(
                x => $"{x.SupplierCode}\u001f{x.MaterialCode}",
                StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        var rows = new List<TaktMiroPricePcrDeviationDto>();
        foreach (var item in items)
        {
            if (!headerById.TryGetValue(item.PurchaseInvoiceHeaderId, out var header))
            {
                continue;
            }
            if (string.IsNullOrWhiteSpace(item.MaterialCode) || string.IsNullOrWhiteSpace(header.SupplierCode))
            {
                continue;
            }
            var qtyAbs = Math.Abs(item.Quantity ?? 0m);
            if (qtyAbs <= UnitPriceEpsilon)
            {
                continue;
            }
            var amountAbs = Math.Abs(item.Amount ?? 0m);
            var miroUnit = Math.Round(amountAbs / qtyAbs, 5, MidpointRounding.AwayFromZero);
            var postingDate = header.PostingDate.Date;
            var effectiveCondition = ResolveMiroPcrsInPeriod(
                header.SupplierCode,
                item.MaterialCode,
                postingDate,
                pricesBySupplierMaterial);
            var applicablePrice = CollectApplicablePeriodPrices(
                effectiveCondition,
                qtyAbs,
                priceItemsByPriceId,
                scaleQtyByItemId,
                scaleValByItemId).FirstOrDefault();

            if (applicablePrice == null
                || Math.Abs(applicablePrice.NormalizedUnitPrice - miroUnit) <= UnitPriceEpsilon)
            {
                continue;
            }

            var periodPrices = new List<TaktPurchasePricePeriodPriceDto> { applicablePrice };
            var matchReason = "price_absent";
            decimal? closest = applicablePrice?.NormalizedUnitPrice;
            decimal? deviation = null;
            decimal? deviationPercent = null;
            var trend = "none";
            if (closest.HasValue)
            {
                deviation = Math.Round(miroUnit - closest.Value, 5, MidpointRounding.AwayFromZero);
                if (Math.Abs(closest.Value) > UnitPriceEpsilon)
                {
                    deviationPercent = Math.Round(
                        (miroUnit - closest.Value) / closest.Value,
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

            DateTime? pirFrom = effectiveCondition.Count == 0
                ? null
                : effectiveCondition[0].ValidFrom.Date;
            DateTime? pirTo = effectiveCondition.Count == 0
                ? null
                : effectiveCondition[0].ValidTo.Date;
            var pirValidPeriod = pirFrom.HasValue && pirTo.HasValue
                ? $"{pirFrom.Value:yyyy-MM-dd}~{pirTo.Value:yyyy-MM-dd}"
                : string.Empty;

            rows.Add(new TaktMiroPricePcrDeviationDto
            {
                PlantCode = item.PlantCode,
                MaterialDocumentCode = string.IsNullOrWhiteSpace(item.PurchaseInvoiceCode)
                    ? header.PurchaseInvoiceCode
                    : item.PurchaseInvoiceCode,
                LineNumber = item.LineNumber,
                PostingDate = postingDate,
                SupplierCode = header.SupplierCode,
                SupplierName = string.Empty,
                MaterialCode = item.MaterialCode,
                MaterialDescription = ResolveDisplayedMaterialDescription(
                    item.MaterialCode!,
                    item.MaterialDescription,
                    plantMaterialDescriptions),
                CurrencyCode = header.CurrencyCode ?? string.Empty,
                Quantity = qtyAbs,
                MiroUnitPrice = miroUnit,
                PurchaseOrderCode = item.PurchaseOrderCode,
                MatchReason = matchReason,
                PirPriceCount = periodPrices.Count,
                PirPricesInPeriod = periodPrices,
                PirPricesText = FormatPeriodPricesText(periodPrices),
                PirPurchaseConditionCodes = effectiveCondition.Count == 0
                    ? string.Empty
                    : effectiveCondition[0].PurchaseConditionCode,
                PirValidFrom = pirFrom,
                PirValidTo = pirTo,
                PirValidPeriod = pirValidPeriod,
                ClosestPirNormalizedUnitPrice = closest,
                DeviationAmount = deviation,
                DeviationPercent = deviationPercent,
                DeviationTrend = trend,
            });
        }

        rows = rows
            .OrderBy(x => x.MatchReason, StringComparer.Ordinal)
            .ThenByDescending(x => Math.Abs(x.DeviationAmount ?? 0m))
            .ThenBy(x => x.MaterialDocumentCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.LineNumber)
            .ToList();
        rows = ApplyMiroTrendFilter(rows, queryDto.TrendFilter);
        var filteredNoPir = rows.Count(x => string.Equals(x.MatchReason, "no_pir", StringComparison.Ordinal));
        var filteredAbsent = rows.Count(x => string.Equals(x.MatchReason, "price_absent", StringComparison.Ordinal));
        return (rows, filteredNoPir, filteredAbsent);
    }

    /// <summary>
    /// 按过账日取已生效的一条 PCR：同一供应商+物料中，过账日落在 ValidFrom～ValidTo 内的最晚一笔。
    /// 晚于过账日的条件不用。每张发票按自己的过账日取值，同月多笔发票各自对应各自的条件。
    /// </summary>
    private static List<TaktPurchaseConditionHeader> ResolveMiroPcrsInPeriod(
        string supplierCode,
        string materialCode,
        DateTime postingDate,
        IReadOnlyDictionary<string, List<TaktPurchaseConditionHeader>> pricesBySupplierMaterial)
    {
        var key = $"{supplierCode}\u001f{materialCode}";
        if (!pricesBySupplierMaterial.TryGetValue(key, out var bySupplierMaterial))
        {
            return new List<TaktPurchaseConditionHeader>();
        }
        return ResolveEffectiveOnDay(bySupplierMaterial, postingDate);
    }

    /// <summary>
    /// 取该日已生效的一条采购条件（单据日落在 ValidFrom～ValidTo 内，取 ValidFrom 最晚的一笔；同日 PB00 优先）
    /// </summary>
    /// <param name="source">候选采购条件；空则无生效价</param>
    /// <param name="day">订单日或发票过账日</param>
    /// <returns>0 或 1 条</returns>
    private static List<TaktPurchaseConditionHeader> ResolveEffectiveOnDay(
        IEnumerable<TaktPurchaseConditionHeader>? source,
        DateTime day)
    {
        if (source == null)
        {
            return new List<TaktPurchaseConditionHeader>();
        }
        var picked = source
            .Where(p => p.ValidFrom.Date <= day && p.ValidTo.Date >= day)
            .OrderByDescending(p => p.ValidFrom)
            .ThenBy(p => string.Equals(
                p.PriceType,
                TaktBomCalculatePurchaseConditionHeaderHelper.GrossPriceType,
                StringComparison.OrdinalIgnoreCase)
                ? 0
                : 1)
            .ThenByDescending(p => p.Id)
            .FirstOrDefault();
        if (picked == null)
        {
            return new List<TaktPurchaseConditionHeader>();
        }
        return new List<TaktPurchaseConditionHeader> { picked };
    }

    /// <summary>
    /// MIRO 涨跌筛选
    /// </summary>
    private static List<TaktMiroPricePcrDeviationDto> ApplyMiroTrendFilter(
        List<TaktMiroPricePcrDeviationDto> rows,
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
                .Where(x =>
                    string.Equals(x.DeviationTrend, "up", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(x.DeviationTrend, "down", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (string.Equals(filter, "up", StringComparison.OrdinalIgnoreCase)
            || string.Equals(filter, "down", StringComparison.OrdinalIgnoreCase))
        {
            return rows
                .Where(x => string.Equals(x.DeviationTrend, filter, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x =>
                    string.Equals(filter, "up", StringComparison.OrdinalIgnoreCase)
                        ? (x.DeviationAmount ?? 0m)
                        : -(x.DeviationAmount ?? 0m))
                .ThenBy(x => x.MaterialDocumentCode, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.LineNumber)
                .ToList();
        }
        return rows;
    }

    /// <summary>
    /// 单据行描述为空或与物料编码相同时，改用工厂物料描述。工厂描述同样与编码相同时留空，避免两列显示成同一串编码。
    /// </summary>
    /// <param name="materialCode">物料编码</param>
    /// <param name="documentDescription">采购订单行上的物料描述；发票行没有该字段时传空</param>
    /// <param name="plantDescriptions">工厂物料描述</param>
    /// <returns>用于展示的物料描述</returns>
    private static string ResolveDisplayedMaterialDescription(
        string materialCode,
        string? documentDescription,
        IReadOnlyDictionary<string, string> plantDescriptions)
    {
        var code = materialCode.Trim();
        var fromDocument = documentDescription?.Trim() ?? string.Empty;
        if (IsDistinctMaterialDescription(code, fromDocument))
        {
            return fromDocument;
        }
        if (plantDescriptions.TryGetValue(code, out var plantDescription)
            && IsDistinctMaterialDescription(code, plantDescription))
        {
            return plantDescription.Trim();
        }
        return string.Empty;
    }

    /// <summary>
    /// 描述是否为可展示文本（非空，且不是物料编码本身）
    /// </summary>
    /// <param name="materialCode">物料编码</param>
    /// <param name="description">候选描述</param>
    /// <returns>可展示时为 true</returns>
    private static bool IsDistinctMaterialDescription(string materialCode, string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return false;
        }
        return !string.Equals(description.Trim(), materialCode, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 按工厂 + 物料编码取工厂物料描述
    /// </summary>
    /// <param name="plant">工厂代码</param>
    /// <param name="materialCodes">物料编码</param>
    /// <returns>物料编码 → 物料描述</returns>
    private async Task<Dictionary<string, string>> LoadPlantMaterialDescriptionsAsync(
        string plant,
        IEnumerable<string> materialCodes)
    {
        var codes = materialCodes
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var offset = 0; offset < codes.Count; offset = checked(offset + OrderIdChunkSize))
        {
            var take = Math.Min(OrderIdChunkSize, codes.Count - offset);
            var chunk = codes.GetRange(offset, take);
            var rows = await _materialPlantRepository.GetListAsync(x =>
                x.PlantCode == plant && chunk.Contains(x.MaterialCode));
            foreach (var row in rows)
            {
                var code = row.MaterialCode?.Trim();
                if (string.IsNullOrEmpty(code) || map.ContainsKey(code))
                {
                    continue;
                }
                map[code] = row.MaterialDescription?.Trim() ?? string.Empty;
            }
        }
        return map;
    }

    /// <summary>
    /// 期间跨月超过 1 个月时，供应商和物料都必填
    /// </summary>
    /// <param name="rangeStart">区间起</param>
    /// <param name="rangeEnd">区间止</param>
    /// <param name="supplierCode">供应商</param>
    /// <param name="materialCode">物料</param>
    private void EnsureSupplierAndMaterialWhenPeriodExceedsOneMonth(
        DateTime rangeStart,
        DateTime rangeEnd,
        string? supplierCode,
        string? materialCode)
    {
        var monthCount = ((rangeEnd.Year - rangeStart.Year) * 12) + rangeEnd.Month - rangeStart.Month + 1;
        if (monthCount <= 1)
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(supplierCode) || string.IsNullOrWhiteSpace(materialCode))
        {
            ThrowBusinessException("期间超过一个月时，请选择供应商和物料");
        }
    }
}
