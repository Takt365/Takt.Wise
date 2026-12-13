// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Bom
// 文件名称：TaktBomCalculateService.cs
// 创建时间：2026-08-14
// 创建人：Takt365(Cursor AI)
// 功能描述：BOM 计算应用服务（计算成本 / 重算成本 / 计算平均成本 / 回填采购价）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Entities.Logistics.Procurement;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Bom;

/// <summary>
/// BOM 计算服务（计算成本 / 重算成本 / 计算平均成本；与成本分析分离）
/// </summary>
public class TaktBomCalculateService : TaktServiceBase, ITaktBomCalculateService
{
    /// <summary>
    /// 明细年表基表名（按年分表时拼接年份）
    /// </summary>
    private const string BomItemYearShardBaseTable = "takt_logistics_manufacturing_bom_material_cost_line";
    /// <summary>
    /// 与 TaktCompanyEntityBase.ExtField nvarchar(4000) 对齐
    /// </summary>
    private const int BomMaterialCostHeaderExtFieldMaxLength = 4000;
    /// <summary>
    /// 旧成本 JSON 键格式：核算日，如 2026/6/30
    /// </summary>
    private const string OldCostDateFormat = "yyyy/M/d";
    /// <summary>
    /// BOM 成本明细仓储
    /// </summary>
    private readonly ITaktCompanyRepository<TaktBomMaterialCostLine> _bomMaterialCostLineRepository;
    /// <summary>
    /// BOM 成本汇总仓储
    /// </summary>
    private readonly ITaktCompanyRepository<TaktBomMaterialCostHeader> _bomMaterialCostHeaderRepository;
    /// <summary>
    /// 公司仓储（RelatedPlant）
    /// </summary>
    private readonly ITaktTenantRepository<TaktCompany> _companyRepository;
    /// <summary>
    /// 采购价格主表仓储
    /// </summary>
    private readonly ITaktCompanyRepository<TaktPurchaseConditionHeader> _purchaseConditionHeaderRepository;
    /// <summary>
    /// 采购价格条件行仓储
    /// </summary>
    private readonly ITaktCompanyRepository<TaktPurchaseConditionLine> _purchaseConditionLineRepository;
    /// <summary>
    /// 采购阶梯数量仓储
    /// </summary>
    private readonly ITaktCompanyRepository<TaktPurchaseConditionScaleQuantity> _purchaseConditionScaleQuantityRepository;
    /// <summary>
    /// 采购阶梯价格仓储
    /// </summary>
    private readonly ITaktCompanyRepository<TaktPurchaseConditionScaleValue> _purchaseConditionScaleValueRepository;
    /// <summary>
    /// 配置（公司代码与工厂代码同序映射）
    /// </summary>
    private readonly IConfiguration _configuration;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="bomMaterialCostLineRepository">BOM 成本明细仓储</param>
    /// <param name="bomMaterialCostHeaderRepository">BOM 成本汇总仓储</param>
    /// <param name="companyRepository">公司仓储（RelatedPlant）</param>
    /// <param name="purchaseConditionHeaderRepository">采购价格主表仓储</param>
    /// <param name="purchaseConditionLineRepository">采购价格条件行仓储</param>
    /// <param name="purchaseConditionScaleQuantityRepository">采购阶梯数量仓储</param>
    /// <param name="purchaseConditionScaleValueRepository">采购阶梯价格仓储</param>
    /// <param name="configuration">配置（公司代码与工厂代码同序映射）</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktBomCalculateService(
        ITaktCompanyRepository<TaktBomMaterialCostLine> bomMaterialCostLineRepository,
        ITaktCompanyRepository<TaktBomMaterialCostHeader> bomMaterialCostHeaderRepository,
        ITaktTenantRepository<TaktCompany> companyRepository,
        ITaktCompanyRepository<TaktPurchaseConditionHeader> purchaseConditionHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseConditionLine> purchaseConditionLineRepository,
        ITaktCompanyRepository<TaktPurchaseConditionScaleQuantity> purchaseConditionScaleQuantityRepository,
        ITaktCompanyRepository<TaktPurchaseConditionScaleValue> purchaseConditionScaleValueRepository,
        IConfiguration configuration,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _bomMaterialCostLineRepository = bomMaterialCostLineRepository;
        _bomMaterialCostHeaderRepository = bomMaterialCostHeaderRepository;
        _companyRepository = companyRepository;
        _purchaseConditionHeaderRepository = purchaseConditionHeaderRepository;
        _purchaseConditionLineRepository = purchaseConditionLineRepository;
        _purchaseConditionScaleQuantityRepository = purchaseConditionScaleQuantityRepository;
        _purchaseConditionScaleValueRepository = purchaseConditionScaleValueRepository;
        _configuration = configuration;
    }

    /// <summary>
    /// 规范化计算查询为单个核算月（供后台任务与入口共用）
    /// </summary>
    /// <param name="queryDto">计算/重算查询（须含核算日起止；起止须同月）</param>
    /// <returns>规范化查询与核算月份标签</returns>
    public static TaktBomCalculatePreparedQueryDto PrepareBomCalculateQuery(TaktBomCalculateQueryDto queryDto)
    {
        queryDto ??= new TaktBomCalculateQueryDto();
        var normalized = new TaktBomCalculateQueryDto
        {
            PlantCode = queryDto.PlantCode,
            MaterialType = queryDto.MaterialType,
            ModelCode = queryDto.ModelCode,
            ProductCode = queryDto.ProductCode,
            ProductCodes = queryDto.ProductCodes,
            CostingDateStart = queryDto.CostingDateStart,
            CostingDateEnd = queryDto.CostingDateEnd,
            ProcessRecordCount = queryDto.ProcessRecordCount,
        };
        if (!normalized.CostingDateStart.HasValue || !normalized.CostingDateEnd.HasValue)
        {
            throw new TaktBusinessException("请选择核算月份后再计算");
        }
        var startMonth = new DateTime(
            normalized.CostingDateStart.Value.Year,
            normalized.CostingDateStart.Value.Month,
            1);
        var endMonth = new DateTime(
            normalized.CostingDateEnd.Value.Year,
            normalized.CostingDateEnd.Value.Month,
            1);
        if (startMonth != endMonth)
        {
            throw new TaktBusinessException("计算仅支持单个核算月份，请缩小日期范围");
        }
        var lastDay = DateTime.DaysInMonth(startMonth.Year, startMonth.Month);
        normalized.CostingDateStart = startMonth;
        normalized.CostingDateEnd = new DateTime(startMonth.Year, startMonth.Month, lastDay, 23, 59, 59, 999);
        return new TaktBomCalculatePreparedQueryDto
        {
            Query = normalized,
            ProcessedMonth = $"{startMonth.Year:D4}-{startMonth.Month:D2}",
        };
    }

    /// <summary>
    /// 查询栏工厂选项：当前公司 RelatedPlant ∩ 成本主表 PlantCode
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetBomCalculatePlantOptionsAsync(string? plantCode = null, string? keyword = null)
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
        var costPlants = await _bomMaterialCostHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.PlantCode == relatedPlant);
        if (costPlants.Count == 0)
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
    /// 计算成本：明细按工厂+产品+核算月合计写入主表（有则更新；明细有而主表无则回填新建；按查询所选物料类型，空=全部类型），再刷新机种月均
    /// </summary>
    /// <param name="queryDto">工厂/物料类型/机种可选；须单个核算月</param>
    /// <returns>合计统计</returns>
    public Task<TaktBomCalculateCostResultDto> SumBomCalculateCostAsync(TaktBomCalculateQueryDto queryDto)
    {
        return ExecuteBomCalculateCostAsync(queryDto, forceRecalculate: false);
    }

    /// <summary>
    /// 重算成本：将主表旧产品月计算追加到 ExtField JSON（核算日 yyyy/M/d → 计算值）后按明细重写（有则更新；明细有而主表无则回填新建；按查询所选物料类型，空=全部类型），再刷新机种月均
    /// </summary>
    /// <param name="queryDto">工厂/物料类型/机种可选；须单个核算月</param>
    /// <returns>重算统计</returns>
    public Task<TaktBomCalculateCostResultDto> RecalculateBomCalculateCostAsync(TaktBomCalculateQueryDto queryDto)
    {
        return ExecuteBomCalculateCostAsync(queryDto, forceRecalculate: true);
    }

    /// <summary>
    /// 计算最近采购成本：与产品月计算同一快照口径，行金额=组件数量×(净价÷采购价格单位)，写入主表 LatestPurchaseCost
    /// </summary>
    /// <param name="queryDto">工厂/物料类型/机种可选；须单个核算月</param>
    /// <returns>合计统计</returns>
    public Task<TaktBomCalculateCostResultDto> SumBomCalculateLatestPurchaseCostAsync(
        TaktBomCalculateQueryDto queryDto)
    {
        return ExecuteBomCalculateCostAsync(
            queryDto,
            forceRecalculate: false,
            writeLatestPurchaseCost: true);
    }

    /// <summary>
    /// 计算标准成本：与产品月计算同一快照口径，行金额=组件数量×(标准价格÷标准价格单位)，写入主表 StandardCost
    /// </summary>
    /// <param name="queryDto">工厂/物料类型/机种可选；须单个核算月</param>
    /// <returns>合计统计</returns>
    public Task<TaktBomCalculateCostResultDto> SumBomCalculateStandardCostAsync(
        TaktBomCalculateQueryDto queryDto)
    {
        return ExecuteBomCalculateCostAsync(
            queryDto,
            forceRecalculate: false,
            writeStandardCost: true);
    }

    /// <summary>
    /// 按组件编码+核算日回填 BOM 明细采购组织（主表工厂编码）、采购组、供应商、净价、采购货币、采购价格单位
    /// </summary>
    /// <param name="queryDto">工厂/物料类型/机种可选；须单个核算月</param>
    /// <returns>回填统计</returns>
    public async Task<TaktBomCalculatePurchaseConditionHeaderBackfillResultDto> BackfillBomCalculatePurchaseConditionHeaderAsync(
        TaktBomCalculateQueryDto queryDto)
    {
        EnsureThreeLayerContext();
        ArgumentNullException.ThrowIfNull(queryDto);
        if (queryDto.ProcessRecordCount < 0)
        {
            throw new TaktBusinessException("处理记录数不能为负数（0 表示全部）");
        }
        var prepared = PrepareBomCalculateQuery(queryDto);
        await ApplyModelCodeProductScopeAsync(prepared.Query);
        var itemRows = await LoadItemsForCalculateQueryAsync(prepared.Query);
        var scopedRows = await FilterBomCalculateItemRowsForPurchaseBackfillAsync(
            itemRows,
            prepared.Query);
        var yearTable = await ResolveBomItemPhysicalTableAsync(prepared.Query.CostingDateStart!.Value.Year);
        var lookup = await LoadPurchaseConditionHeaderLookupAsync(scopedRows);
        var updated = 0;
        var skippedNoPrice = 0;
        var unchanged = 0;
        foreach (var row in scopedRows)
        {
            if (string.IsNullOrWhiteSpace(row.ComponentCode))
            {
                skippedNoPrice = checked(skippedNoPrice + 1);
                continue;
            }
            var headers = lookup.FindHeaders(row.ComponentCode);
            var header = TaktBomCalculatePurchaseConditionHeaderHelper.ResolveNearestHeader(headers, row.CostingDate);
            if (header == null)
            {
                skippedNoPrice = checked(skippedNoPrice + 1);
                continue;
            }
            var item = TaktBomCalculatePurchaseConditionHeaderHelper.ResolveActiveItem(lookup.FindItems(header.Id));
            if (item == null)
            {
                skippedNoPrice = checked(skippedNoPrice + 1);
                continue;
            }
            var netPrice = TaktBomCalculatePurchaseConditionHeaderHelper.ResolveNetPrice(
                item,
                lookup.FindQuantityScales(item.Id),
                lookup.FindValueScales(item.Id),
                row.ComponentQuantity);
            if (!TaktBomCalculatePurchaseConditionHeaderHelper.ApplyPurchaseFields(row, header, item, netPrice))
            {
                unchanged = checked(unchanged + 1);
                continue;
            }
            await _bomMaterialCostLineRepository.UpdateAsync(row, yearTable);
            updated = checked(updated + 1);
        }
        return new TaktBomCalculatePurchaseConditionHeaderBackfillResultDto
        {
            ScannedRowCount = scopedRows.Count,
            UpdatedRowCount = updated,
            SkippedNoPriceCount = skippedNoPrice,
            UnchangedRowCount = unchanged,
            ProcessedMonth = prepared.ProcessedMonth,
        };
    }

    /// <summary>
    /// Quartz 计算成本：判定日所在自然月，只查当前公司对应工厂（2300→C100，2400→H100）
    /// </summary>
    /// <param name="asOfDate">判定日；默认今天</param>
    /// <returns>合计统计；当月无明细时仍返回统计（扫描 0）</returns>
    public async Task<TaktBomCalculateCostResultDto?> RunScheduledBomCalculateSumAsync(DateTime? asOfDate = null)
    {
        return await ExecuteBomCalculateCostAsync(
            BuildScheduledCurrentMonthQuery(asOfDate),
            forceRecalculate: false);
    }

    /// <summary>
    /// Quartz 采购价格合计：判定日所在自然月，只查当前公司对应工厂（2300→C100，2400→H100）
    /// </summary>
    /// <param name="asOfDate">判定日；默认今天</param>
    /// <returns>合计统计；当月无明细时仍返回统计（扫描 0）</returns>
    public async Task<TaktBomCalculateCostResultDto?> RunScheduledBomCalculateLatestPurchaseCostAsync(DateTime? asOfDate = null)
    {
        return await ExecuteBomCalculateCostAsync(
            BuildScheduledCurrentMonthQuery(asOfDate),
            forceRecalculate: false,
            writeLatestPurchaseCost: true);
    }

    /// <summary>
    /// Quartz 标准成本：判定日所在自然月，只查当前公司对应工厂（2300→C100，2400→H100）
    /// </summary>
    /// <param name="asOfDate">判定日；默认今天</param>
    /// <returns>合计统计；当月无明细时仍返回统计（扫描 0）</returns>
    public async Task<TaktBomCalculateCostResultDto?> RunScheduledBomCalculateStandardCostAsync(DateTime? asOfDate = null)
    {
        return await ExecuteBomCalculateCostAsync(
            BuildScheduledCurrentMonthQuery(asOfDate),
            forceRecalculate: false,
            writeStandardCost: true);
    }

    /// <summary>
    /// Quartz 采购价格重算：判定日所在自然月，只查当前公司对应工厂（2300→C100，2400→H100）
    /// </summary>
    /// <param name="asOfDate">判定日；默认今天</param>
    /// <returns>重算统计；当月无明细时仍返回统计（扫描 0）</returns>
    public async Task<TaktBomCalculateCostResultDto?> RunScheduledBomCalculateLatestPurchaseCostRecalculateAsync(DateTime? asOfDate = null)
    {
        return await ExecuteBomCalculateCostAsync(
            BuildScheduledCurrentMonthQuery(asOfDate),
            forceRecalculate: true,
            writeLatestPurchaseCost: true);
    }

    /// <summary>
    /// Quartz 标准成本重算：判定日所在自然月，只查当前公司对应工厂（2300→C100，2400→H100）
    /// </summary>
    /// <param name="asOfDate">判定日；默认今天</param>
    /// <returns>重算统计；当月无明细时仍返回统计（扫描 0）</returns>
    public async Task<TaktBomCalculateCostResultDto?> RunScheduledBomCalculateStandardCostRecalculateAsync(DateTime? asOfDate = null)
    {
        return await ExecuteBomCalculateCostAsync(
            BuildScheduledCurrentMonthQuery(asOfDate),
            forceRecalculate: true,
            writeStandardCost: true);
    }

    /// <summary>
    /// Quartz 重算成本：判定日所在自然月，只查当前公司对应工厂（2300→C100，2400→H100）
    /// </summary>
    /// <param name="asOfDate">判定日；默认今天</param>
    /// <returns>重算统计</returns>
    public async Task<TaktBomCalculateCostResultDto?> RunScheduledBomCalculateRecalculateAsync(DateTime? asOfDate = null)
    {
        return await ExecuteBomCalculateCostAsync(
            BuildScheduledCurrentMonthQuery(asOfDate),
            forceRecalculate: true);
    }

    /// <summary>
    /// 计算平均成本：按主表已有机种/物料类型分组重算机种月均（空机种/空类型由 QT_SYNC_BOM_HEADER_BK 回填，此处不写）
    /// （固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才落库并写 ExtField；忽略查询栏 MaterialType）
    /// </summary>
    /// <param name="queryDto">工厂 + 会计期间；机种可选；MaterialType 忽略</param>
    /// <returns>平均结果</returns>
    public Task<TaktBomCalculateAverageResultDto> CalculateBomCalculateAverageAsync(
        TaktBomCalculateAverageQueryDto queryDto)
    {
        return CalculateBomCalculateAverageCoreAsync(queryDto, forceRecalculate: false);
    }

    /// <summary>
    /// 计算或重算机种月均。重算时已有月均与月均为 0 的行都写回。
    /// </summary>
    /// <param name="queryDto">工厂 + 会计期间；机种可选</param>
    /// <param name="forceRecalculate">true=无论原月均是否已有值都重算落库</param>
    /// <returns>平均结果</returns>
    private async Task<TaktBomCalculateAverageResultDto> CalculateBomCalculateAverageCoreAsync(
        TaktBomCalculateAverageQueryDto queryDto,
        bool forceRecalculate)
    {
        EnsureThreeLayerContext();
        ArgumentNullException.ThrowIfNull(queryDto);
        ArgumentException.ThrowIfNullOrWhiteSpace(queryDto.PlantCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(queryDto.PeriodCode);
        var plant = queryDto.PlantCode.Trim();
        var periodKey = queryDto.PeriodCode.Trim();
        var modelFilters = ParseModelCodes(null, queryDto.ModelCode);
        // 平均成本固定扫该工厂+期间下全部 MaterialType（ROH/HALB/FERT/空类型等），不按查询栏类型过滤
        var headerExp = Expressionable.Create<TaktBomMaterialCostHeader>();
        headerExp = headerExp.And(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.PlantCode == plant
            && x.PeriodCode == periodKey);
        if (modelFilters.Count == 1)
        {
            var model = modelFilters[0];
            headerExp = headerExp.And(x => x.ModelCode == model);
        }
        else if (modelFilters.Count > 1)
        {
            var models = modelFilters.ToList();
            headerExp = headerExp.And(x => models.Contains(x.ModelCode));
        }
        var headers = await _bomMaterialCostHeaderRepository.GetListAsync(headerExp.ToExpression(), includeSoftDeleted: true);
        if (modelFilters.Count > 1)
        {
            var modelSet = new HashSet<string>(modelFilters, StringComparer.OrdinalIgnoreCase);
            headers = headers
                .Where(h => !string.IsNullOrWhiteSpace(h.ModelCode)
                    && modelSet.Contains(h.ModelCode.Trim()))
                .ToList();
        }
        var modelCodeUpdated = 0;
        var materialTypeUpdated = 0;
        var groups = headers
            .Where(h => !string.IsNullOrWhiteSpace(h.ModelCode))
            .GroupBy(h => BuildModelAverageGroupKey(h.MaterialType, h.ModelCode), StringComparer.OrdinalIgnoreCase)
            .Where(g => !string.IsNullOrWhiteSpace(g.Key))
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var averageUpdated = 0;
        var groupsWithProductCost = 0;
        var groupsWithoutProductCost = 0;
        var positiveProductCostRows = headers.Count(h =>
            TaktBomMaterialCostLineModelEnrichmentHelper.ResolveProductAmountForModelAverage(h) > 0m);
        foreach (var grp in groups)
        {
            var list = grp.ToList();
            if (list.Exists(h =>
                TaktBomMaterialCostLineModelEnrichmentHelper.ResolveProductAmountForModelAverage(h) > 0m))
            {
                groupsWithProductCost = checked(groupsWithProductCost + 1);
            }
            else
            {
                groupsWithoutProductCost = checked(groupsWithoutProductCost + 1);
            }
            averageUpdated = checked(averageUpdated + await ApplyModelMonthlyAverageAndSaveAsync(list, forceRecalculate));
        }
        return new TaktBomCalculateAverageResultDto
        {
            ScannedRowCount = headers.Count,
            ModelCodeUpdatedCount = modelCodeUpdated,
            MaterialTypeUpdatedCount = materialTypeUpdated,
            AverageUpdatedCount = averageUpdated,
            ModelGroupCount = groups.Count,
            PositiveProductCostRowCount = positiveProductCostRows,
            GroupsWithProductCostCount = groupsWithProductCost,
            GroupsWithoutProductCostCount = groupsWithoutProductCost,
            PeriodCode = periodKey,
            ProcessedPlants = plant,
        };
    }

    /// <summary>
    /// Quartz 计算平均成本：判定日所在自然月，只查当前公司对应工厂
    /// </summary>
    /// <param name="asOfDate">判定日；默认今天</param>
    /// <returns>该工厂汇总；当月无主表行时返回 null</returns>
    public Task<TaktBomCalculateAverageResultDto?> RunScheduledBomCalculateAverageAsync(DateTime? asOfDate = null)
    {
        return RunScheduledBomCalculateAverageCoreAsync(asOfDate, forceRecalculate: false);
    }

    /// <summary>
    /// Quartz 重算机种平均成本：已有月均和月均为 0 的行都按当前产品金额重算并写回，旧值记入 ExtField
    /// </summary>
    /// <param name="asOfDate">判定日；默认今天</param>
    /// <returns>该工厂汇总；当月无主表行时返回 null</returns>
    public Task<TaktBomCalculateAverageResultDto?> RunScheduledBomCalculateAverageRecalculateAsync(DateTime? asOfDate = null)
    {
        return RunScheduledBomCalculateAverageCoreAsync(asOfDate, forceRecalculate: true);
    }

    /// <summary>
    /// Quartz 机种月均：判定日所在自然月，只查当前公司对应工厂
    /// </summary>
    /// <param name="asOfDate">判定日；默认今天</param>
    /// <param name="forceRecalculate">true=已有月均和月均为 0 都重算落库</param>
    /// <returns>该工厂汇总；当月无主表行时返回 null</returns>
    private async Task<TaktBomCalculateAverageResultDto?> RunScheduledBomCalculateAverageCoreAsync(
        DateTime? asOfDate,
        bool forceRecalculate)
    {
        EnsureThreeLayerContext();
        var plant = ResolveCurrentCompanyPlantCode();
        var asOf = TaktBomMaterialCostLineCostHelper.NormalizeCostingDate(asOfDate ?? DateTime.Today);
        var periodKey = TaktBomMaterialCostLineCostHelper.ToPeriodKey(asOf);
        var periodHeaders = await _bomMaterialCostHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.PlantCode == plant
                && x.PeriodCode == periodKey,
            includeSoftDeleted: true);
        if (periodHeaders.Count == 0)
        {
            return null;
        }
        var result = await CalculateBomCalculateAverageCoreAsync(
            new TaktBomCalculateAverageQueryDto
            {
                PlantCode = plant,
                PeriodCode = periodKey,
            },
            forceRecalculate);
        result.ProcessedPlants = plant;
        return result;
    }

    /// <summary>
    /// 计算/重算成本或最近采购成本核心（按查询所选物料类型过滤，空=全部类型；产品月计算路径再刷新机种月均）
    /// </summary>
    /// <param name="queryDto">计算/重算查询（工厂/物料类型/机种可选；须单个核算月）</param>
    /// <param name="forceRecalculate">为 true 时重置已同步组；产品月计算路径同时把旧值归档到 ExtField</param>
    /// <param name="writeLatestPurchaseCost">为 true 时只写最近采购成本，不改产品月计算、不刷新机种月均</param>
    /// <param name="writeStandardCost">为 true 时只写标准成本，不改产品月计算、不刷新机种月均</param>
    /// <returns>统计</returns>
    private async Task<TaktBomCalculateCostResultDto> ExecuteBomCalculateCostAsync(
        TaktBomCalculateQueryDto queryDto,
        bool forceRecalculate,
        bool writeLatestPurchaseCost = false,
        bool writeStandardCost = false)
    {
        EnsureThreeLayerContext();
        ArgumentNullException.ThrowIfNull(queryDto);
        if (queryDto.ProcessRecordCount < 0)
        {
            throw new TaktBusinessException("处理记录数不能为负数（0 表示全部）");
        }
        var prepared = PrepareBomCalculateQuery(queryDto);
        await ApplyModelCodeProductScopeAsync(prepared.Query);
        var periodKey = prepared.ProcessedMonth;
        var modelFilterSet = new HashSet<string>(
            ParseModelCodes(null, prepared.Query.ModelCode),
            StringComparer.OrdinalIgnoreCase);
        var filterMaterialType = string.IsNullOrWhiteSpace(prepared.Query.MaterialType)
            ? null
            : prepared.Query.MaterialType.Trim();
        var processRecordCount = prepared.Query.ProcessRecordCount;
        var itemRows = await LoadItemsForCalculateQueryAsync(prepared.Query);
        TaktLogger.Information(
            "[BomMaterialCostHeader] 明细已加载 Target={Target} Period={Period} Plant={Plant} Rows={Rows} Tenant={Tenant} Company={Company}",
            ResolveLogTargetDatabase(),
            periodKey,
            prepared.Query.PlantCode ?? string.Empty,
            itemRows.Count,
            CurrentTenantCode,
            CurrentCompanyCode);
        var groupedKeys = itemRows
            .Where(r => !string.IsNullOrWhiteSpace(r.PlantCode) && !string.IsNullOrWhiteSpace(r.ProductCode))
            .GroupBy(
                r =>
                {
                    var plant = r.PlantCode!.Trim();
                    var product = r.ProductCode!.Trim();
                    var period = TaktBomMaterialCostLineCostHelper.ToPeriodKey(r.CostingDate);
                    return $"{plant}|{product}|{period}";
                },
                StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var latest = g.OrderByDescending(x => x.CostingDate).First();
                return (
                    PlantCode: latest.PlantCode!.Trim(),
                    ProductCode: latest.ProductCode!.Trim(),
                    CostingDate: latest.CostingDate,
                    Period: TaktBomMaterialCostLineCostHelper.ToPeriodKey(latest.CostingDate));
            })
            .Where(k => string.Equals(k.Period, periodKey, StringComparison.Ordinal))
            .OrderBy(k => k.PlantCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(k => k.ProductCode, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var plantCodes = groupedKeys
            .Select(k => k.PlantCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var headerScope = await LoadBomHeaderScopeLookupAsync(periodKey, plantCodes);
        var syncKeys = new List<(string PlantCode, string ProductCode, DateTime CostingDate)>();
        var skippedCount = 0;
        foreach (var key in groupedKeys)
        {
            var (headerType, headerModel) = ResolveBomHeaderScope(headerScope, key.PlantCode, key.ProductCode);
            if (!MatchesSelecmedMaterialType(headerType, filterMaterialType))
            {
                skippedCount = checked(skippedCount + 1);
                continue;
            }
            if (modelFilterSet.Count > 0)
            {
                if (string.IsNullOrWhiteSpace(headerModel) || !modelFilterSet.Contains(headerModel))
                {
                    skippedCount = checked(skippedCount + 1);
                    continue;
                }
            }
            syncKeys.Add((key.PlantCode, key.ProductCode, key.CostingDate));
        }
        var totalMatchedGroupCount = syncKeys.Count;
        if (processRecordCount > 0 && syncKeys.Count > processRecordCount)
        {
            syncKeys = syncKeys.Take(processRecordCount).ToList();
        }
        if (syncKeys.Count > 0)
        {
            if (writeStandardCost)
            {
                await SyncStandardCostFromItemsBatchAsync(
                    syncKeys,
                    Array.Empty<TaktModelDestination>(),
                    Array.Empty<TaktMaterialPlant>(),
                    Array.Empty<TaktGeneralMaterial>(),
                    filterMaterialType);
            }
            else if (writeLatestPurchaseCost)
            {
                await SyncLatestPurchaseCostFromItemsBatchAsync(
                    syncKeys,
                    Array.Empty<TaktModelDestination>(),
                    Array.Empty<TaktMaterialPlant>(),
                    Array.Empty<TaktGeneralMaterial>(),
                    filterMaterialType);
            }
            else
            {
                await SyncBomMaterialCostHeaderFromItemsBatchAsync(
                    syncKeys,
                    Array.Empty<TaktModelDestination>(),
                    Array.Empty<TaktMaterialPlant>(),
                    Array.Empty<TaktGeneralMaterial>(),
                    archiveOldCost: forceRecalculate,
                    filterMaterialType);
            }
        }
        return new TaktBomCalculateCostResultDto
        {
            ScannedRowCount = itemRows.Count,
            RefreshedGroupCount = syncKeys.Count,
            SkippedGroupCount = skippedCount + Math.Max(0, totalMatchedGroupCount - syncKeys.Count),
            ResetGroupCount = forceRecalculate ? syncKeys.Count : 0,
            ProcessedMonthCount = 1,
            ProcessedMonth = prepared.ProcessedMonth,
            ProcessedPlants = plantCodes.Count > 0
                ? string.Join(",", plantCodes)
                : prepared.Query.PlantCode?.Trim() ?? string.Empty,
        };
    }

    /// <summary>
    /// Quartz：构造判定日所在自然月的计算查询（工厂=当前公司映射工厂，不带物料类型）
    /// </summary>
    /// <param name="asOfDate">判定日；空则今天</param>
    /// <returns>查询</returns>
    private TaktBomCalculateQueryDto BuildScheduledCurrentMonthQuery(DateTime? asOfDate)
    {
        EnsureThreeLayerContext();
        var plant = ResolveCurrentCompanyPlantCode();
        var asOf = TaktBomMaterialCostLineCostHelper.NormalizeCostingDate(asOfDate ?? DateTime.Today);
        var costingStart = new DateTime(asOf.Year, asOf.Month, 1);
        var costingEnd = new DateTime(
            asOf.Year,
            asOf.Month,
            DateTime.DaysInMonth(asOf.Year, asOf.Month),
            23,
            59,
            59,
            999);
        return new TaktBomCalculateQueryDto
        {
            PlantCode = plant,
            CostingDateStart = costingStart,
            CostingDateEnd = costingEnd,
            ProcessRecordCount = 0,
        };
    }

    /// <summary>
    /// 当前公司对应工厂（Database:CompanyCodes 与 PlantCodes 同序；2300→C100，2400→H100）
    /// </summary>
    /// <returns>工厂代码</returns>
    private string ResolveCurrentCompanyPlantCode()
    {
        var companyCode = CurrentCompanyCode?.Trim() ?? string.Empty;
        if (companyCode.Length == 0)
        {
            throw new TaktBusinessException("当前公司代码为空，无法解析工厂");
        }
        try
        {
            return _configuration.RequireDatabase().GetPlantCodeForCompanyCode(companyCode);
        }
        catch (InvalidOperationException ex)
        {
            throw new TaktBusinessException(ex.Message);
        }
    }

    /// <summary>
    /// 仅选机种未选产品时，把该工厂该机种下产品编码写入 ProductCodes
    /// </summary>
    /// <param name="queryDto">查询</param>
    /// <returns>任务</returns>
    private async Task ApplyModelCodeProductScopeAsync(TaktBomCalculateQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        if (string.IsNullOrWhiteSpace(queryDto.ModelCode)
            || !string.IsNullOrWhiteSpace(queryDto.ProductCode)
            || (queryDto.ProductCodes != null && queryDto.ProductCodes.Count > 0))
        {
            return;
        }
        var plantCode = queryDto.PlantCode?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(plantCode))
        {
            return;
        }
        var modelCodes = ParseModelCodes(null, queryDto.ModelCode);
        if (modelCodes.Count == 0)
        {
            return;
        }
        var productCodes = await LoadModelProductCodesAsync(plantCode, modelCodes);
        queryDto.ProductCodes = productCodes.Count > 0
            ? productCodes
            : new List<string> { "__no_model_product__" };
    }

    /// <summary>
    /// 按工厂+机种（可多选）从主表取产品编码列表
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="modelCodes">机种列表</param>
    /// <returns>产品编码</returns>
    private async Task<List<string>> LoadModelProductCodesAsync(
        string plantCode,
        IReadOnlyList<string> modelCodes)
    {
        if (modelCodes.Count == 0)
        {
            return new List<string>();
        }
        List<TaktBomMaterialCostHeader> headers;
        if (modelCodes.Count == 1)
        {
            var modelCode = modelCodes[0];
            headers = await _bomMaterialCostHeaderRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plantCode
                    && x.ModelCode == modelCode,
                includeSoftDeleted: true);
        }
        else
        {
            var models = modelCodes.ToList();
            headers = await _bomMaterialCostHeaderRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plantCode
                    && models.Contains(x.ModelCode),
                includeSoftDeleted: true);
            var modelSet = new HashSet<string>(modelCodes, StringComparer.OrdinalIgnoreCase);
            headers = headers
                .Where(h => !string.IsNullOrWhiteSpace(h.ModelCode)
                    && modelSet.Contains(h.ModelCode.Trim()))
                .ToList();
        }
        return headers
            .Where(h => !string.IsNullOrWhiteSpace(h.ProductCode))
            .Select(h => h.ProductCode.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// 按核算月加载明细（可按工厂/产品过滤；明细无软删业务）
    /// </summary>
    /// <param name="query">查询</param>
    /// <returns>明细行</returns>
    private async Task<List<TaktBomMaterialCostLine>> LoadItemsForCalculateQueryAsync(TaktBomCalculateQueryDto query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var start = query.CostingDateStart
            ?? throw new TaktBusinessException("请选择核算月份后再计算");
        var end = query.CostingDateEnd
            ?? throw new TaktBusinessException("请选择核算月份后再计算");
        var yearTable = await ResolveBomItemPhysicalTableAsync(start.Year);
        var exp = Expressionable.Create<TaktBomMaterialCostLine>();
        exp = exp.And(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.CostingDate >= start
            && x.CostingDate <= end);
        if (!string.IsNullOrWhiteSpace(query.PlantCode))
        {
            var plant = query.PlantCode.Trim();
            exp = exp.And(x => x.PlantCode == plant);
        }
        if (!string.IsNullOrWhiteSpace(query.ProductCode))
        {
            var product = query.ProductCode.Trim();
            exp = exp.And(x => x.ProductCode == product);
        }
        else if (query.ProductCodes != null && query.ProductCodes.Count > 0)
        {
            var codes = query.ProductCodes
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (codes.Count > 0)
            {
                exp = exp.And(x => codes.Contains(x.ProductCode));
            }
        }
        // 明细无软删业务（IsDeleted 恒为 0）；读隔离默认即可
        return await _bomMaterialCostLineRepository.GetListAsync(exp.ToExpression(), yearTable);
    }

    /// <summary>
    /// 按工厂+产品+核算月批量同步主表（同工厂同月仅加载一次明细与主表缓存；机种月均去重后刷新）
    /// </summary>
    /// <param name="keys">待同步键</param>
    /// <param name="destinations">型号目的地</param>
    /// <param name="materialPlants">工厂物料</param>
    /// <param name="generalMaterials">通用物料</param>
    /// <param name="archiveOldCost">为 true 时将旧产品月计算写入 ExtField</param>
    /// <param name="filterMaterialType">所选物料类型；空=不按类型改写</param>
    /// <returns>任务</returns>
    private async Task SyncBomMaterialCostHeaderFromItemsBatchAsync(
        IEnumerable<(string PlantCode, string ProductCode, DateTime CostingDate)> keys,
        IReadOnlyList<TaktModelDestination>? destinations,
        IReadOnlyList<TaktMaterialPlant>? materialPlants,
        IReadOnlyList<TaktGeneralMaterial>? generalMaterials,
        bool archiveOldCost,
        string? filterMaterialType)
    {
        ArgumentNullException.ThrowIfNull(keys);
        var distinct = keys
            .Where(k => !string.IsNullOrWhiteSpace(k.PlantCode) && !string.IsNullOrWhiteSpace(k.ProductCode))
            .Select(k => (
                PlantCode: k.PlantCode.Trim(),
                ProductCode: k.ProductCode.Trim(),
                Period: TaktBomMaterialCostLineCostHelper.ToPeriodKey(k.CostingDate),
                CostingDate: k.CostingDate))
            .GroupBy(k => $"{k.PlantCode}|{k.ProductCode}|{k.Period}", StringComparer.OrdinalIgnoreCase)
            .Select(g => g.OrderByDescending(x => x.CostingDate).First())
            .ToList();
        var destList = destinations ?? Array.Empty<TaktModelDestination>();
        var generalList = generalMaterials ?? Array.Empty<TaktGeneralMaterial>();
        foreach (var plantPeriodGroup in distinct.GroupBy(
                     k => $"{k.PlantCode}|{k.Period}",
                     StringComparer.OrdinalIgnoreCase))
        {
            var sample = plantPeriodGroup.First();
            var plant = sample.PlantCode;
            var periodKey = sample.Period;
            var (monthStart, monthEnd) = TaktBomMaterialCostLineCostHelper.ResolvePeriodDateRange(periodKey);
            var yearTable = await ResolveBomItemPhysicalTableAsync(monthStart.Year);
            var monthItems = await _bomMaterialCostLineRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plant
                    && x.CostingDate >= monthStart
                    && x.CostingDate <= monthEnd
                    && x.ProductCode != null,
                yearTable);
            var headerCache = await _bomMaterialCostHeaderRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plant
                    && x.PeriodCode == periodKey
                    && x.ProductCode != null,
                includeSoftDeleted: true);
            var averageKeys = new HashSet<(string MaterialType, string ModelCode)>();
            var done = 0;
            var total = plantPeriodGroup.Count();
            TaktLogger.Information(
                "[BomMaterialCostHeader] 合计批次开始 Target={Target} Plant={Plant} Period={Period} Products={Products} ItemRows={ItemRows} Headers={Headers}",
                ResolveLogTargetDatabase(),
                plant,
                periodKey,
                total,
                monthItems.Count,
                headerCache.Count);
            foreach (var key in plantPeriodGroup)
            {
                var product = TaktStringHelper.NormalizeSapNumericMaterialCode(key.ProductCode);
                if (string.IsNullOrWhiteSpace(product))
                {
                    product = key.ProductCode;
                }
                var productItems = monthItems
                    .Where(x => TaktBomMaterialCostLineCostHelper.ProductCodeMatches(x.ProductCode, product))
                    .ToList();
                var avgKey = await SyncBomMaterialCostHeaderFromItemsAsync(
                    plant,
                    product,
                    key.CostingDate,
                    destList,
                    materialPlants,
                    generalList,
                    archiveOldCost,
                    filterMaterialType,
                    productItems,
                    headerCache,
                    skipAverageRefresh: true);
                if (avgKey.HasValue)
                {
                    averageKeys.Add(avgKey.Value);
                }
                done = checked(done + 1);
                if (done == 1 || done == total || done % 50 == 0)
                {
                    TaktLogger.Information(
                        "[BomMaterialCostHeader] 合计进度 Target={Target} Plant={Plant} Period={Period} Done={Done}/{Total}",
                        ResolveLogTargetDatabase(),
                        plant,
                        periodKey,
                        done,
                        total);
                }
            }
            foreach (var (materialType, modelCode) in averageKeys)
            {
                await RefreshModelMonthlyAverageForPeriodAsync(plant, materialType, modelCode, periodKey);
            }
            TaktLogger.Information(
                "[BomMaterialCostHeader] 合计批次完成 Target={Target} Plant={Plant} Period={Period} Products={Products} ModelAvgGroups={AvgGroups}",
                ResolveLogTargetDatabase(),
                plant,
                periodKey,
                total,
                averageKeys.Count);
        }
    }

    /// <summary>
    /// 按工厂+产品+核算月批量写入最近采购成本
    /// </summary>
    /// <param name="keys">待同步键</param>
    /// <param name="destinations">型号目的地</param>
    /// <param name="materialPlants">工厂物料</param>
    /// <param name="generalMaterials">通用物料</param>
    /// <param name="filterMaterialType">所选物料类型；空=不按类型改写</param>
    /// <returns>任务</returns>
    private async Task SyncLatestPurchaseCostFromItemsBatchAsync(
        IEnumerable<(string PlantCode, string ProductCode, DateTime CostingDate)> keys,
        IReadOnlyList<TaktModelDestination>? destinations,
        IReadOnlyList<TaktMaterialPlant>? materialPlants,
        IReadOnlyList<TaktGeneralMaterial>? generalMaterials,
        string? filterMaterialType)
    {
        ArgumentNullException.ThrowIfNull(keys);
        var distinct = keys
            .Where(k => !string.IsNullOrWhiteSpace(k.PlantCode) && !string.IsNullOrWhiteSpace(k.ProductCode))
            .Select(k => (
                PlantCode: k.PlantCode.Trim(),
                ProductCode: k.ProductCode.Trim(),
                Period: TaktBomMaterialCostLineCostHelper.ToPeriodKey(k.CostingDate),
                CostingDate: k.CostingDate))
            .GroupBy(k => $"{k.PlantCode}|{k.ProductCode}|{k.Period}", StringComparer.OrdinalIgnoreCase)
            .Select(g => g.OrderByDescending(x => x.CostingDate).First())
            .ToList();
        var destList = destinations ?? Array.Empty<TaktModelDestination>();
        var generalList = generalMaterials ?? Array.Empty<TaktGeneralMaterial>();
        foreach (var plantPeriodGroup in distinct.GroupBy(
                     k => $"{k.PlantCode}|{k.Period}",
                     StringComparer.OrdinalIgnoreCase))
        {
            var sample = plantPeriodGroup.First();
            var plant = sample.PlantCode;
            var periodKey = sample.Period;
            var (monthStart, monthEnd) = TaktBomMaterialCostLineCostHelper.ResolvePeriodDateRange(periodKey);
            var yearTable = await ResolveBomItemPhysicalTableAsync(monthStart.Year);
            var monthItems = await _bomMaterialCostLineRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plant
                    && x.CostingDate >= monthStart
                    && x.CostingDate <= monthEnd
                    && x.ProductCode != null,
                yearTable);
            var headerCache = await _bomMaterialCostHeaderRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plant
                    && x.PeriodCode == periodKey
                    && x.ProductCode != null,
                includeSoftDeleted: true);
            foreach (var key in plantPeriodGroup)
            {
                var product = TaktStringHelper.NormalizeSapNumericMaterialCode(key.ProductCode);
                if (string.IsNullOrWhiteSpace(product))
                {
                    product = key.ProductCode;
                }
                var productItems = monthItems
                    .Where(x => TaktBomMaterialCostLineCostHelper.ProductCodeMatches(x.ProductCode, product))
                    .ToList();
                await SyncLatestPurchaseCostFromItemsAsync(
                    plant,
                    product,
                    key.CostingDate,
                    destList,
                    materialPlants,
                    generalList,
                    filterMaterialType,
                    productItems,
                    headerCache);
            }
        }
    }

    /// <summary>
    /// 按工厂+产品+核算月把明细最近采购成本写入主表（不改产品月计算、不刷新机种月均）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="productCode">产品</param>
    /// <param name="costingDate">核算日</param>
    /// <param name="destinations">型号目的地</param>
    /// <param name="materialPlants">工厂物料</param>
    /// <param name="generalMaterials">通用物料</param>
    /// <param name="filterMaterialType">所选物料类型；空则用解析结果，解析不到再保留已有值</param>
    /// <param name="preloadedProductItems">已按产品筛好的明细；空则按产品变体查库</param>
    /// <param name="headerCache">同工厂同月主表缓存；空则按产品查库</param>
    /// <returns>任务</returns>
    private async Task SyncLatestPurchaseCostFromItemsAsync(
        string plantCode,
        string productCode,
        DateTime costingDate,
        IReadOnlyList<TaktModelDestination> destinations,
        IReadOnlyList<TaktMaterialPlant>? materialPlants,
        IReadOnlyList<TaktGeneralMaterial>? generalMaterials,
        string? filterMaterialType,
        IReadOnlyList<TaktBomMaterialCostLine>? preloadedProductItems = null,
        List<TaktBomMaterialCostHeader>? headerCache = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plantCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(productCode);
        ArgumentNullException.ThrowIfNull(destinations);
        var plant = plantCode.Trim();
        var product = TaktStringHelper.NormalizeSapNumericMaterialCode(productCode.Trim());
        if (string.IsNullOrWhiteSpace(product))
        {
            product = productCode.Trim();
        }
        var periodKey = TaktBomMaterialCostLineCostHelper.ToPeriodKey(costingDate);
        List<TaktBomMaterialCostLine> productItems;
        if (preloadedProductItems != null)
        {
            productItems = preloadedProductItems.ToList();
        }
        else
        {
            var (monthStart, monthEnd) = TaktBomMaterialCostLineCostHelper.ResolvePeriodDateRange(periodKey);
            var yearTable = await ResolveBomItemPhysicalTableAsync(monthStart.Year);
            var variants = TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(product).ToList();
            var monthItems = variants.Count == 0
                ? new List<TaktBomMaterialCostLine>()
                : await _bomMaterialCostLineRepository.GetListAsync(
                    x => x.TenantCode == CurrentTenantCode
                        && x.CompanyCode == CurrentCompanyCode
                        && x.PlantCode == plant
                        && x.CostingDate >= monthStart
                        && x.CostingDate <= monthEnd
                        && x.ProductCode != null
                        && variants.Contains(x.ProductCode),
                    yearTable);
            productItems = monthItems
                .Where(x => TaktBomMaterialCostLineCostHelper.ProductCodeMatches(x.ProductCode, product))
                .ToList();
        }
        // 主表匹配键：工厂+产品+核算日（有明细时取期间最后核算日）
        var matchCostingDate = costingDate;
        if (productItems.Count > 0)
        {
            matchCostingDate = TaktBomMaterialCostLineCostHelper.ResolveLatestCostingDate(
                productItems, plant, product, periodKey) ?? costingDate;
        }
        var existing = headerCache != null
            ? FindHeaderInCache(headerCache, plant, product, matchCostingDate)
            : await FindHeaderByProductCostingDateAsync(plant, product, matchCostingDate);
        var modelCode = existing != null && !string.IsNullOrWhiteSpace(existing.ModelCode)
            ? existing.ModelCode.Trim()
            : string.Empty;
        var materialType = existing != null && !string.IsNullOrWhiteSpace(existing.MaterialType)
            ? existing.MaterialType.Trim()
            : string.Empty;
        if (string.IsNullOrWhiteSpace(materialType) && !string.IsNullOrWhiteSpace(filterMaterialType))
        {
            materialType = filterMaterialType.Trim() ?? string.Empty;
        }
        if (productItems.Count == 0)
        {
            if (existing == null)
            {
                return;
            }
            var oldLpc = existing.LatestPurchaseCost;
            existing.LatestPurchaseCost = 0;
            if (!string.IsNullOrWhiteSpace(modelCode))
            {
                existing.ModelCode = modelCode;
            }
            if (!string.IsNullOrWhiteSpace(materialType))
            {
                existing.MaterialType = materialType;
            }
            existing.ExtField = AppendLatestPurchaseOperationHistory(
                existing.ExtField,
                oldLpc,
                0m,
                periodKey,
                plant,
                product,
                existing.ModelCode);
            await _bomMaterialCostHeaderRepository.UpdateAsync(existing);
            return;
        }
        var snapshot = TaktBomMaterialCostLineCostHelper.ResolvePeriodSnapshot(
            productItems, plant, product, periodKey);
        var latestCostingDate = matchCostingDate;
        var latestPurchaseCost = TaktBomMaterialCostLineCostHelper.SumSnapshotPurchaseCost(snapshot);
        var productDescription = snapshot.FirstOrDefault()?.ProductDescription
            ?? productItems.OrderByDescending(x => x.CostingDate).First().ProductDescription
            ?? string.Empty;
        var purchaseCurrency = TaktBomMaterialCostLineCostHelper
            .FilterBomMaterialCostLineRows(
                TaktBomMaterialCostLineCostHelper.ExcludePcbSectHierarchyRows(snapshot))
            .Select(x => x.PurchaseCurrencyCode)
            .FirstOrDefault(c => !string.IsNullOrWhiteSpace(c))
            ?? string.Empty;
        // 明细有而主表无：回填新建主表行
        if (existing == null)
        {
            existing = new TaktBomMaterialCostHeader
            {
                PlantCode = plant,
                ModelCode = modelCode,
                MaterialType = materialType,
                ProductCode = product,
                ProductDescription = productDescription,
                ProductMonthlyCost = 0,
                ProductMonthlyCalculation = 0,
                LatestPurchaseCost = latestPurchaseCost,
                ModelMonthlyAverageCost = 0,
                CurrencyCode = purchaseCurrency,
                PeriodCode = periodKey,
                CostingDate = latestCostingDate.Date,
            };
            existing.ExtField = AppendLatestPurchaseOperationHistory(
                null,
                0m,
                latestPurchaseCost,
                periodKey,
                plant,
                product,
                modelCode);
            existing = await _bomMaterialCostHeaderRepository.CreateAsync(existing);
            headerCache?.Add(existing);
            return;
        }
        if (string.IsNullOrWhiteSpace(existing.ModelCode) && !string.IsNullOrWhiteSpace(modelCode))
        {
            existing.ModelCode = modelCode;
        }
        if (string.IsNullOrWhiteSpace(existing.MaterialType) && !string.IsNullOrWhiteSpace(materialType))
        {
            existing.MaterialType = materialType;
        }
        existing.ProductCode = product;
        if (!string.IsNullOrWhiteSpace(productDescription))
        {
            existing.ProductDescription = productDescription;
        }
        var oldLatest = existing.LatestPurchaseCost;
        existing.LatestPurchaseCost = latestPurchaseCost;
        existing.PeriodCode = periodKey;
        existing.CostingDate = latestCostingDate.Date;
        existing.ExtField = AppendLatestPurchaseOperationHistory(
            existing.ExtField,
            oldLatest,
            latestPurchaseCost,
            periodKey,
            plant,
            product,
            existing.ModelCode);
        await _bomMaterialCostHeaderRepository.UpdateAsync(existing);
    }

    /// <summary>
    /// 按工厂+产品+核算月批量写入标准成本
    /// </summary>
    /// <param name="keys">待同步键</param>
    /// <param name="destinations">型号目的地</param>
    /// <param name="materialPlants">工厂物料</param>
    /// <param name="generalMaterials">通用物料</param>
    /// <param name="filterMaterialType">所选物料类型；空=不按类型改写</param>
    /// <returns>任务</returns>
    private async Task SyncStandardCostFromItemsBatchAsync(
        IEnumerable<(string PlantCode, string ProductCode, DateTime CostingDate)> keys,
        IReadOnlyList<TaktModelDestination>? destinations,
        IReadOnlyList<TaktMaterialPlant>? materialPlants,
        IReadOnlyList<TaktGeneralMaterial>? generalMaterials,
        string? filterMaterialType)
    {
        ArgumentNullException.ThrowIfNull(keys);
        var distinct = keys
            .Where(k => !string.IsNullOrWhiteSpace(k.PlantCode) && !string.IsNullOrWhiteSpace(k.ProductCode))
            .Select(k => (
                PlantCode: k.PlantCode.Trim(),
                ProductCode: k.ProductCode.Trim(),
                Period: TaktBomMaterialCostLineCostHelper.ToPeriodKey(k.CostingDate),
                CostingDate: k.CostingDate))
            .GroupBy(k => $"{k.PlantCode}|{k.ProductCode}|{k.Period}", StringComparer.OrdinalIgnoreCase)
            .Select(g => g.OrderByDescending(x => x.CostingDate).First())
            .ToList();
        var destList = destinations ?? Array.Empty<TaktModelDestination>();
        foreach (var plantPeriodGroup in distinct.GroupBy(
                     k => $"{k.PlantCode}|{k.Period}",
                     StringComparer.OrdinalIgnoreCase))
        {
            var sample = plantPeriodGroup.First();
            var plant = sample.PlantCode;
            var periodKey = sample.Period;
            var (monthStart, monthEnd) = TaktBomMaterialCostLineCostHelper.ResolvePeriodDateRange(periodKey);
            var yearTable = await ResolveBomItemPhysicalTableAsync(monthStart.Year);
            var monthItems = await _bomMaterialCostLineRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plant
                    && x.CostingDate >= monthStart
                    && x.CostingDate <= monthEnd
                    && x.ProductCode != null,
                yearTable);
            var headerCache = await _bomMaterialCostHeaderRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plant
                    && x.PeriodCode == periodKey
                    && x.ProductCode != null,
                includeSoftDeleted: true);
            foreach (var key in plantPeriodGroup)
            {
                var product = TaktStringHelper.NormalizeSapNumericMaterialCode(key.ProductCode);
                if (string.IsNullOrWhiteSpace(product))
                {
                    product = key.ProductCode;
                }
                var productItems = monthItems
                    .Where(x => TaktBomMaterialCostLineCostHelper.ProductCodeMatches(x.ProductCode, product))
                    .ToList();
                await SyncStandardCostFromItemsAsync(
                    plant,
                    product,
                    key.CostingDate,
                    destList,
                    materialPlants,
                    generalMaterials,
                    filterMaterialType,
                    productItems,
                    headerCache);
            }
        }
    }

    /// <summary>
    /// 按工厂+产品+核算月把明细标准成本写入主表（不改产品月计算、不刷新机种月均）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="productCode">产品</param>
    /// <param name="costingDate">核算日</param>
    /// <param name="destinations">型号目的地</param>
    /// <param name="materialPlants">工厂物料</param>
    /// <param name="generalMaterials">通用物料</param>
    /// <param name="filterMaterialType">所选物料类型；空则用解析结果，解析不到再保留已有值</param>
    /// <param name="preloadedProductItems">已按产品筛好的明细；空则按产品变体查库</param>
    /// <param name="headerCache">同工厂同月主表缓存；空则按产品查库</param>
    /// <returns>任务</returns>
    private async Task SyncStandardCostFromItemsAsync(
        string plantCode,
        string productCode,
        DateTime costingDate,
        IReadOnlyList<TaktModelDestination> destinations,
        IReadOnlyList<TaktMaterialPlant>? materialPlants,
        IReadOnlyList<TaktGeneralMaterial>? generalMaterials,
        string? filterMaterialType,
        IReadOnlyList<TaktBomMaterialCostLine>? preloadedProductItems = null,
        List<TaktBomMaterialCostHeader>? headerCache = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plantCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(productCode);
        ArgumentNullException.ThrowIfNull(destinations);
        var plant = plantCode.Trim();
        var product = TaktStringHelper.NormalizeSapNumericMaterialCode(productCode.Trim());
        if (string.IsNullOrWhiteSpace(product))
        {
            product = productCode.Trim();
        }
        var periodKey = TaktBomMaterialCostLineCostHelper.ToPeriodKey(costingDate);
        List<TaktBomMaterialCostLine> productItems;
        if (preloadedProductItems != null)
        {
            productItems = preloadedProductItems.ToList();
        }
        else
        {
            var (monthStart, monthEnd) = TaktBomMaterialCostLineCostHelper.ResolvePeriodDateRange(periodKey);
            var yearTable = await ResolveBomItemPhysicalTableAsync(monthStart.Year);
            var variants = TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(product).ToList();
            var monthItems = variants.Count == 0
                ? new List<TaktBomMaterialCostLine>()
                : await _bomMaterialCostLineRepository.GetListAsync(
                    x => x.TenantCode == CurrentTenantCode
                        && x.CompanyCode == CurrentCompanyCode
                        && x.PlantCode == plant
                        && x.CostingDate >= monthStart
                        && x.CostingDate <= monthEnd
                        && x.ProductCode != null
                        && variants.Contains(x.ProductCode),
                    yearTable);
            productItems = monthItems
                .Where(x => TaktBomMaterialCostLineCostHelper.ProductCodeMatches(x.ProductCode, product))
                .ToList();
        }
        var matchCostingDate = costingDate;
        if (productItems.Count > 0)
        {
            matchCostingDate = TaktBomMaterialCostLineCostHelper.ResolveLatestCostingDate(
                productItems, plant, product, periodKey) ?? costingDate;
        }
        var existing = headerCache != null
            ? FindHeaderInCache(headerCache, plant, product, matchCostingDate)
            : await FindHeaderByProductCostingDateAsync(plant, product, matchCostingDate);
        var modelCode = existing != null && !string.IsNullOrWhiteSpace(existing.ModelCode)
            ? existing.ModelCode.Trim()
            : string.Empty;
        var materialType = existing != null && !string.IsNullOrWhiteSpace(existing.MaterialType)
            ? existing.MaterialType.Trim()
            : string.Empty;
        if (string.IsNullOrWhiteSpace(materialType) && !string.IsNullOrWhiteSpace(filterMaterialType))
        {
            materialType = filterMaterialType.Trim() ?? string.Empty;
        }
        if (productItems.Count == 0)
        {
            if (existing == null)
            {
                return;
            }
            var oldCost = existing.StandardCost;
            existing.StandardCost = 0;
            existing.ExtField = AppendStandardCostOperationHistory(
                existing.ExtField,
                oldCost,
                0m,
                periodKey,
                plant,
                product,
                existing.ModelCode);
            await _bomMaterialCostHeaderRepository.UpdateAsync(existing);
            return;
        }
        var snapshot = TaktBomMaterialCostLineCostHelper.ResolvePeriodSnapshot(
            productItems, plant, product, periodKey);
        var standardCost = TaktBomMaterialCostLineCostHelper.SumSnapshotStandardCost(snapshot);
        var productDescription = snapshot.FirstOrDefault()?.ProductDescription
            ?? productItems.OrderByDescending(x => x.CostingDate).First().ProductDescription
            ?? string.Empty;
        if (existing == null)
        {
            existing = new TaktBomMaterialCostHeader
            {
                PlantCode = plant,
                ModelCode = modelCode,
                MaterialType = materialType,
                ProductCode = product,
                ProductDescription = productDescription,
                ProductMonthlyCost = 0,
                ProductMonthlyCalculation = 0,
                LatestPurchaseCost = 0,
                StandardCost = standardCost,
                ModelMonthlyAverageCost = 0,
                CurrencyCode = string.Empty,
                PeriodCode = periodKey,
                CostingDate = matchCostingDate.Date,
            };
            existing.ExtField = AppendStandardCostOperationHistory(
                null,
                0m,
                standardCost,
                periodKey,
                plant,
                product,
                modelCode);
            existing = await _bomMaterialCostHeaderRepository.CreateAsync(existing);
            headerCache?.Add(existing);
            return;
        }
        if (string.IsNullOrWhiteSpace(existing.ModelCode) && !string.IsNullOrWhiteSpace(modelCode))
        {
            existing.ModelCode = modelCode;
        }
        if (string.IsNullOrWhiteSpace(existing.MaterialType) && !string.IsNullOrWhiteSpace(materialType))
        {
            existing.MaterialType = materialType;
        }
        existing.ProductCode = product;
        if (!string.IsNullOrWhiteSpace(productDescription))
        {
            existing.ProductDescription = productDescription;
        }
        var oldStandard = existing.StandardCost;
        existing.StandardCost = standardCost;
        existing.PeriodCode = periodKey;
        existing.CostingDate = matchCostingDate.Date;
        existing.ExtField = AppendStandardCostOperationHistory(
            existing.ExtField,
            oldStandard,
            standardCost,
            periodKey,
            plant,
            product,
            existing.ModelCode);
        await _bomMaterialCostHeaderRepository.UpdateAsync(existing);
    }

    /// <summary>
    /// 按工厂+产品+核算月把明细合计写入主表一行（有则更新；明细有而主表无则回填新建）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="productCode">产品</param>
    /// <param name="costingDate">核算日</param>
    /// <param name="destinations">型号目的地</param>
    /// <param name="materialPlants">工厂物料</param>
    /// <param name="generalMaterials">通用物料</param>
    /// <param name="archiveOldCost">为 true 时将旧产品月计算写入 ExtField</param>
    /// <param name="filterMaterialType">所选物料类型；空则用解析结果，解析不到再保留已有值</param>
    /// <param name="preloadedProductItems">已按产品筛好的明细；空则按产品变体查库</param>
    /// <param name="headerCache">同工厂同月主表缓存（批量路径）；空则按产品查库</param>
    /// <param name="skipAverageRefresh">为 true 时不刷新机种月均（由批量末尾去重刷新）</param>
    /// <returns>需刷新机种月均的 (物料类型, 机种)；无需则 null</returns>
    private async Task<(string MaterialType, string ModelCode)?> SyncBomMaterialCostHeaderFromItemsAsync(
        string plantCode,
        string productCode,
        DateTime costingDate,
        IReadOnlyList<TaktModelDestination> destinations,
        IReadOnlyList<TaktMaterialPlant>? materialPlants,
        IReadOnlyList<TaktGeneralMaterial>? generalMaterials,
        bool archiveOldCost,
        string? filterMaterialType,
        IReadOnlyList<TaktBomMaterialCostLine>? preloadedProductItems = null,
        List<TaktBomMaterialCostHeader>? headerCache = null,
        bool skipAverageRefresh = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plantCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(productCode);
        ArgumentNullException.ThrowIfNull(destinations);
        var plant = plantCode.Trim();
        var product = TaktStringHelper.NormalizeSapNumericMaterialCode(productCode.Trim());
        if (string.IsNullOrWhiteSpace(product))
        {
            product = productCode.Trim();
        }
        var periodKey = TaktBomMaterialCostLineCostHelper.ToPeriodKey(costingDate);
        List<TaktBomMaterialCostLine> productItems;
        if (preloadedProductItems != null)
        {
            productItems = preloadedProductItems.ToList();
        }
        else
        {
            var (monthStart, monthEnd) = TaktBomMaterialCostLineCostHelper.ResolvePeriodDateRange(periodKey);
            var yearTable = await ResolveBomItemPhysicalTableAsync(monthStart.Year);
            var variants = TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(product).ToList();
            var monthItems = variants.Count == 0
                ? new List<TaktBomMaterialCostLine>()
                : await _bomMaterialCostLineRepository.GetListAsync(
                    x => x.TenantCode == CurrentTenantCode
                        && x.CompanyCode == CurrentCompanyCode
                        && x.PlantCode == plant
                        && x.CostingDate >= monthStart
                        && x.CostingDate <= monthEnd
                        && x.ProductCode != null
                        && variants.Contains(x.ProductCode),
                    yearTable);
            productItems = monthItems
                .Where(x => TaktBomMaterialCostLineCostHelper.ProductCodeMatches(x.ProductCode, product))
                .ToList();
        }
        // 主表匹配键：工厂+产品+核算日（有明细时取期间最后核算日）
        var matchCostingDate = costingDate;
        if (productItems.Count > 0)
        {
            matchCostingDate = TaktBomMaterialCostLineCostHelper.ResolveLatestCostingDate(
                productItems, plant, product, periodKey) ?? costingDate;
        }
        var existing = headerCache != null
            ? FindHeaderInCache(headerCache, plant, product, matchCostingDate)
            : await FindHeaderByProductCostingDateAsync(plant, product, matchCostingDate);
        var modelCode = existing != null && !string.IsNullOrWhiteSpace(existing.ModelCode)
            ? existing.ModelCode.Trim()
            : string.Empty;
        var materialType = existing != null && !string.IsNullOrWhiteSpace(existing.MaterialType)
            ? existing.MaterialType.Trim()
            : string.Empty;
        if (string.IsNullOrWhiteSpace(materialType) && !string.IsNullOrWhiteSpace(filterMaterialType))
        {
            materialType = filterMaterialType.Trim();
        }
        if (productItems.Count == 0)
        {
            if (existing == null)
            {
                return null;
            }
            var oldZero = existing.ProductMonthlyCalculation;
            if (archiveOldCost)
            {
                ArchiveOldProductMonthlyCost(existing);
            }
            existing.ProductMonthlyCalculation = 0;
            existing.ModelMonthlyAverageCost = 0;
            existing.CostingDate = matchCostingDate.Date;
            existing.PeriodCode = periodKey;
            if (!string.IsNullOrWhiteSpace(modelCode))
            {
                existing.ModelCode = modelCode;
            }
            existing.MaterialType = materialType;
            existing.ExtField = AppendProductCostOperationHistory(
                existing.ExtField,
                archiveOldCost,
                oldZero,
                0m,
                periodKey,
                plant,
                product,
                existing.ModelCode);
            await _bomMaterialCostHeaderRepository.UpdateAsync(existing);
            var zeroType = existing.MaterialType?.Trim() ?? string.Empty;
            var zeroModel = existing.ModelCode?.Trim() ?? string.Empty;
            if (!skipAverageRefresh)
            {
                await RefreshModelMonthlyAverageForPeriodAsync(plant, zeroType, zeroModel, periodKey);
                return null;
            }
            return string.IsNullOrWhiteSpace(zeroType) || string.IsNullOrWhiteSpace(zeroModel)
                ? null
                : (zeroType, zeroModel);
        }
        var snapshot = TaktBomMaterialCostLineCostHelper.ResolvePeriodSnapshot(
            productItems, plant, product, periodKey);
        var latestCostingDate = matchCostingDate;
        var productMonthlyCost = TaktBomMaterialCostLineCostHelper.SumSnapshotCost(snapshot);
        var currency = snapshot
            .Select(TaktBomMaterialCostLineCostHelper.ResolveCurrency)
            .FirstOrDefault(c => !string.IsNullOrWhiteSpace(c))
            ?? productItems
                .Select(x => x.MovingPriceCurrencyCode)
                .FirstOrDefault(c => !string.IsNullOrWhiteSpace(c))
            ?? string.Empty;
        var productDescription = snapshot.FirstOrDefault()?.ProductDescription
            ?? productItems.OrderByDescending(x => x.CostingDate).First().ProductDescription
            ?? string.Empty;
        // 明细有而主表无：回填新建主表行（补齐机种/物料类型后写入产品月计算）
        if (existing == null)
        {
            existing = new TaktBomMaterialCostHeader
            {
                PlantCode = plant,
                ModelCode = modelCode,
                MaterialType = materialType,
                ProductCode = product,
                ProductDescription = productDescription,
                ProductMonthlyCost = 0,
                ProductMonthlyCalculation = productMonthlyCost,
                ModelMonthlyAverageCost = 0,
                CurrencyCode = currency,
                PeriodCode = periodKey,
                CostingDate = latestCostingDate.Date,
            };
            existing.ExtField = AppendProductCostOperationHistory(
                null,
                archiveOldCost,
                0m,
                productMonthlyCost,
                periodKey,
                plant,
                product,
                modelCode);
            existing = await _bomMaterialCostHeaderRepository.CreateAsync(existing);
            headerCache?.Add(existing);
        }
        else
        {
            var oldCalc = existing.ProductMonthlyCalculation;
            if (archiveOldCost)
            {
                ArchiveOldProductMonthlyCost(existing);
            }
            existing.ModelCode = string.IsNullOrWhiteSpace(existing.ModelCode)
                ? (modelCode ?? string.Empty)
                : existing.ModelCode;
            if (string.IsNullOrWhiteSpace(existing.MaterialType) && !string.IsNullOrWhiteSpace(materialType))
            {
                existing.MaterialType = materialType;
            }
            existing.ProductCode = product;
            existing.ProductDescription = productDescription;
            existing.ProductMonthlyCalculation = productMonthlyCost;
            existing.CurrencyCode = currency;
            existing.PeriodCode = periodKey;
            existing.CostingDate = latestCostingDate.Date;
            existing.ExtField = AppendProductCostOperationHistory(
                existing.ExtField,
                archiveOldCost,
                oldCalc,
                productMonthlyCost,
                periodKey,
                plant,
                product,
                existing.ModelCode);
            await _bomMaterialCostHeaderRepository.UpdateAsync(existing);
        }
        var effectiveModel = string.IsNullOrWhiteSpace(existing.ModelCode)
            ? (modelCode ?? string.Empty)
            : existing.ModelCode.Trim();
        var effectiveType = string.IsNullOrWhiteSpace(existing.MaterialType)
            ? (materialType ?? string.Empty)
            : existing.MaterialType.Trim();
        if (!skipAverageRefresh)
        {
            await RefreshModelMonthlyAverageForPeriodAsync(plant, effectiveType, effectiveModel, periodKey);
            return null;
        }
        return string.IsNullOrWhiteSpace(effectiveType) || string.IsNullOrWhiteSpace(effectiveModel)
            ? null
            : (effectiveType, effectiveModel);
    }

    /// <summary>
    /// 在主表缓存中按工厂+产品+核算日查找（与业务唯一键一致；ModelCode 不参与匹配）
    /// </summary>
    private static TaktBomMaterialCostHeader? FindHeaderInCache(
        List<TaktBomMaterialCostHeader> headers,
        string plantCode,
        string productCode,
        DateTime costingDate)
    {
        ArgumentNullException.ThrowIfNull(headers);
        var day = costingDate.Date;
        return headers.FirstOrDefault(x =>
            string.Equals((x.PlantCode ?? string.Empty).Trim(), plantCode, StringComparison.OrdinalIgnoreCase)
            && x.CostingDate.Date == day
            && TaktBomMaterialCostLineCostHelper.ProductCodeMatches(x.ProductCode, productCode));
    }

    /// <summary>
    /// 按工厂+产品+核算日查找主表行（与业务唯一键一致）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="productCode">产品</param>
    /// <param name="costingDate">核算日</param>
    /// <returns>主表行；没有则 null</returns>
    private async Task<TaktBomMaterialCostHeader?> FindHeaderByProductCostingDateAsync(
        string plantCode,
        string productCode,
        DateTime costingDate)
    {
        var variants = TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(productCode).ToList();
        if (variants.Count == 0)
        {
            return null;
        }
        var dayStart = costingDate.Date;
        var dayEnd = dayStart.AddDays(1);
        var list = await _bomMaterialCostHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.PlantCode == plantCode
                && x.CostingDate >= dayStart
                && x.CostingDate < dayEnd
                && x.ProductCode != null
                && variants.Contains(x.ProductCode),
            includeSoftDeleted: true);
        return list.FirstOrDefault(x =>
            TaktBomMaterialCostLineCostHelper.ProductCodeMatches(x.ProductCode, productCode));
    }

    /// <summary>
    /// 刷新同工厂+物料类型+机种+核算月的机种月均
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="materialType">物料类型</param>
    /// <param name="modelCode">机种</param>
    /// <param name="periodKey">核算月</param>
    /// <returns>更新行数</returns>
    private async Task<int> RefreshModelMonthlyAverageForPeriodAsync(
        string plantCode,
        string materialType,
        string modelCode,
        string periodKey)
    {
        if (string.IsNullOrWhiteSpace(modelCode) || string.IsNullOrWhiteSpace(materialType))
        {
            return 0;
        }
        var mt = materialType.Trim();
        var model = modelCode.Trim();
        var plant = plantCode.Trim();
        var headers = await _bomMaterialCostHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.PlantCode == plant
                && x.PeriodCode == periodKey,
            includeSoftDeleted: true);
        var matched = headers
            .Where(h =>
                string.Equals((h.ModelCode ?? string.Empty).Trim(), model, StringComparison.OrdinalIgnoreCase)
                && MaterialTypeMatchesModelAverageGroup(h.MaterialType, mt))
            .ToList();
        return await ApplyModelMonthlyAverageAndSaveAsync(matched);
    }

    /// <summary>
    /// 按产品金额算术平均写入机种月均并保存。
    /// 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算。
    /// 计算：仅新值≠旧值才落库。重算：已有月均和月均为 0 都落库，旧值写入 ExtField。
    /// </summary>
    /// <param name="headers">同组主表行</param>
    /// <param name="forceRecalculate">true=已有值和 0 都重算写回</param>
    /// <returns>实际更新行数</returns>
    private async Task<int> ApplyModelMonthlyAverageAndSaveAsync(
        List<TaktBomMaterialCostHeader> headers,
        bool forceRecalculate = false)
    {
        ArgumentNullException.ThrowIfNull(headers);
        if (headers.Count == 0)
        {
            return 0;
        }
        // 按产品去重；核算月&lt;2026-06 用产品月成本，≥2026-06 用产品月计算 → 算术平均
        var average = TaktBomMaterialCostLineModelEnrichmentHelper.ComputeModelMonthlyAverageFromHeaders(headers);
        var updated = 0;
        var now = DateTime.Now;
        var operatorUserId = CurrentUserId ?? 0L;
        foreach (var header in headers)
        {
            var current = TaktBomMaterialCostLineCostHelper.RoundCost(header.ModelMonthlyAverageCost);
            // 计算路径：新旧相等则跳过。重算路径：已有月均和月均为 0 都写回。
            if (!forceRecalculate && current == average)
            {
                continue;
            }
            var nextExt = AppendModelAvgOperationHistory(
                header.ExtField,
                current,
                average,
                header.PeriodCode,
                header.PlantCode,
                header.ProductCode,
                header.ModelCode,
                header.MaterialType);
            // 全量写回：不要求 IsDeleted=0（软删主表同样更新机种月均）
            var rows = await _bomMaterialCostHeaderRepository.UpdateAsync(
                x => x.Id == header.Id,
                x => new TaktBomMaterialCostHeader
                {
                    ModelMonthlyAverageCost = average,
                    ExtField = nextExt,
                    UpdatedAt = now,
                    UpdatedBy = operatorUserId,
                });
            if (rows <= 0)
            {
                continue;
            }
            header.ModelMonthlyAverageCost = average;
            header.ExtField = nextExt;
            updated = checked(updated + 1);
        }
        return updated;
    }

    /// <summary>
    /// 是否匹配查询栏所选物料类型（空筛选=全部类型）
    /// </summary>
    /// <param name="resolvedType">从通用物料/工厂物料解析出的类型</param>
    /// <param name="filterType">查询所选类型；空则不过滤</param>
    /// <returns>是否纳入本次计算</returns>
    private static bool MatchesSelecmedMaterialType(string? resolvedType, string? filterType)
    {
        if (string.IsNullOrWhiteSpace(filterType))
        {
            return true;
        }
        return string.Equals(
            resolvedType?.Trim(),
            filterType.Trim(),
            StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 机种月均分组键（物料类型|机种；类型空时用 FERT 仅用于分组，不改变筛选）
    /// </summary>
    /// <param name="materialType">物料类型</param>
    /// <param name="modelCode">机种</param>
    /// <returns>分组键；机种空则空串</returns>
    private static string BuildModelAverageGroupKey(string? materialType, string? modelCode)
    {
        var model = modelCode?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(model))
        {
            return string.Empty;
        }
        var mt = string.IsNullOrWhiteSpace(materialType)
            ? TaktBomMaterialCostLineCostHelper.FertMaterialTypeCode
            : materialType.Trim();
        return $"{mt}|{model}";
    }

    /// <summary>
    /// 空物料类型是否与分组期望类型视为同组（仅空值对齐 FERT 分组，不把筛选锁成 FERT）
    /// </summary>
    /// <param name="stored">主表已存类型</param>
    /// <param name="expected">分组期望类型</param>
    /// <returns>是否同组</returns>
    private static bool MaterialTypeMatchesModelAverageGroup(string? stored, string expected)
    {
        var actual = stored?.Trim() ?? string.Empty;
        if (string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        return string.IsNullOrEmpty(actual)
            && string.Equals(
                expected,
                TaktBomMaterialCostLineCostHelper.FertMaterialTypeCode,
                StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 解析机种多选（ModelCode 支持逗号/分号分隔，与零价格对齐）
    /// </summary>
    /// <param name="multiCodes">多选串（当前计算 DTO 无独立字段时传 null）</param>
    /// <param name="singleCode">ModelCode（可含逗号）</param>
    /// <returns>去重机种列表</returns>
    private static List<string> ParseModelCodes(string? multiCodes, string? singleCode)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void AddRaw(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return;
            }
            foreach (var part in raw.Split(
                         new[] { ',', ';' },
                         StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (!string.IsNullOrWhiteSpace(part))
                {
                    set.Add(part);
                }
            }
        }
        AddRaw(multiCodes);
        AddRaw(singleCode);
        return set.OrderBy(c => c, StringComparer.Ordinal).ToList();
    }

    /// <summary>
    /// 按期间+工厂加载主表已有机种/物料类型（供筛选；不回填）
    /// </summary>
    /// <param name="periodKey">核算月 yyyy-MM</param>
    /// <param name="plantCodes">工厂</param>
    /// <returns>键为工厂|产品</returns>
    private async Task<Dictionary<string, (string MaterialType, string ModelCode)>> LoadBomHeaderScopeLookupAsync(
        string periodKey,
        IReadOnlyCollection<string> plantCodes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(periodKey);
        ArgumentNullException.ThrowIfNull(plantCodes);
        var plants = plantCodes
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var map = new Dictionary<string, (string MaterialType, string ModelCode, DateTime CostingDate)>(
            StringComparer.OrdinalIgnoreCase);
        if (plants.Count == 0)
        {
            return new Dictionary<string, (string MaterialType, string ModelCode)>(StringComparer.OrdinalIgnoreCase);
        }
        var headers = await _bomMaterialCostHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.PeriodCode == periodKey
                && plants.Contains(x.PlantCode),
            includeSoftDeleted: true);
        foreach (var header in headers)
        {
            var plant = header.PlantCode?.Trim() ?? string.Empty;
            var product = TaktStringHelper.NormalizeSapNumericMaterialCode(header.ProductCode?.Trim() ?? string.Empty);
            if (string.IsNullOrWhiteSpace(product))
            {
                product = header.ProductCode?.Trim() ?? string.Empty;
            }
            if (string.IsNullOrWhiteSpace(plant) || string.IsNullOrWhiteSpace(product))
            {
                continue;
            }
            var key = $"{plant}|{product}";
            if (!map.TryGetValue(key, out var previous) || header.CostingDate > previous.CostingDate)
            {
                map[key] = (
                    header.MaterialType?.Trim() ?? string.Empty,
                    header.ModelCode?.Trim() ?? string.Empty,
                    header.CostingDate);
            }
        }
        return map.ToDictionary(
            p => p.Key,
            p => (p.Value.MaterialType, p.Value.ModelCode),
            StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 取主表已有物料类型/机种（无主表行为空）
    /// </summary>
    /// <param name="lookup">LoadBomHeaderScopeLookupAsync 结果</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="productCode">产品</param>
    /// <returns>物料类型、机种</returns>
    private static (string MaterialType, string ModelCode) ResolveBomHeaderScope(
        IReadOnlyDictionary<string, (string MaterialType, string ModelCode)> lookup,
        string plantCode,
        string? productCode)
    {
        ArgumentNullException.ThrowIfNull(lookup);
        var plant = plantCode?.Trim() ?? string.Empty;
        var product = TaktStringHelper.NormalizeSapNumericMaterialCode(productCode?.Trim() ?? string.Empty);
        if (string.IsNullOrWhiteSpace(product))
        {
            product = productCode?.Trim() ?? string.Empty;
        }
        if (string.IsNullOrWhiteSpace(plant) || string.IsNullOrWhiteSpace(product))
        {
            return (string.Empty, string.Empty);
        }
        var key = $"{plant}|{product}";
        return lookup.TryGetValue(key, out var hit) ? hit : (string.Empty, string.Empty);
    }

    /// <summary>
    /// 按所选物料类型/机种/处理上限过滤待回填明细（与计算成本同一产品范围）
    /// </summary>
    /// <param name="itemRows">核算月明细</param>
    /// <param name="query">规范化查询</param>
    /// <returns>待回填行</returns>
    private async Task<List<TaktBomMaterialCostLine>> FilterBomCalculateItemRowsForPurchaseBackfillAsync(
        List<TaktBomMaterialCostLine> itemRows,
        TaktBomCalculateQueryDto query)
    {
        ArgumentNullException.ThrowIfNull(itemRows);
        ArgumentNullException.ThrowIfNull(query);
        var modelFilterSet = new HashSet<string>(
            ParseModelCodes(null, query.ModelCode),
            StringComparer.OrdinalIgnoreCase);
        var filterMaterialType = string.IsNullOrWhiteSpace(query.MaterialType)
            ? null
            : query.MaterialType.Trim();
        var processRecordCount = query.ProcessRecordCount;
        var productCodes = itemRows
            .Select(r => r.ProductCode)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var plantCodes = itemRows
            .Select(r => r.PlantCode?.Trim() ?? string.Empty)
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var periodKey = TaktBomMaterialCostLineCostHelper.ToPeriodKey(
            query.CostingDateStart ?? DateTime.Today);
        var headerScope = await LoadBomHeaderScopeLookupAsync(periodKey, plantCodes);
        var allowedProducts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var product in productCodes)
        {
            var plant = itemRows
                .First(r => TaktBomMaterialCostLineCostHelper.ProductCodeMatches(r.ProductCode, product))
                .PlantCode?.Trim() ?? string.Empty;
            var (headerType, headerModel) = ResolveBomHeaderScope(headerScope, plant, product);
            if (!MatchesSelecmedMaterialType(headerType, filterMaterialType))
            {
                continue;
            }
            if (modelFilterSet.Count > 0)
            {
                if (string.IsNullOrWhiteSpace(headerModel) || !modelFilterSet.Contains(headerModel))
                {
                    continue;
                }
            }
            allowedProducts.Add(product);
        }
        var grouped = itemRows
            .Where(r =>
                !string.IsNullOrWhiteSpace(r.PlantCode)
                && !string.IsNullOrWhiteSpace(r.ProductCode)
                && allowedProducts.Contains(r.ProductCode)
                && TaktBomMaterialCostLineCostHelper.QualifiesForBomPriceBackfill(r))
            .GroupBy(
                r => $"{r.PlantCode!.Trim()}|{r.ProductCode!.Trim()}",
                StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (processRecordCount > 0 && grouped.Count > processRecordCount)
        {
            grouped = grouped.Take(processRecordCount).ToList();
        }
        return grouped.SelectMany(g => g).ToList();
    }

    /// <summary>
    /// 按组件编码批量加载采购价格主表、条件行与等级（不按工厂过滤；选价按核算日对照 ValidFrom）
    /// </summary>
    /// <param name="itemRows">待回填明细</param>
    /// <returns>查找表</returns>
    private async Task<BomCalculatePurchaseConditionHeaderLookup> LoadPurchaseConditionHeaderLookupAsync(
        IReadOnlyList<TaktBomMaterialCostLine> itemRows)
    {
        ArgumentNullException.ThrowIfNull(itemRows);
        var lookup = new BomCalculatePurchaseConditionHeaderLookup();
        var materialCodes = itemRows
            .SelectMany(r => TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(r.ComponentCode))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (materialCodes.Count == 0)
        {
            return lookup;
        }
        const int chunkSize = 200;
        var headers = new List<TaktPurchaseConditionHeader>();
        for (var i = 0; i < materialCodes.Count; i += chunkSize)
        {
            var chunk = materialCodes.Skip(i).Take(chunkSize).ToList();
            var part = await _purchaseConditionHeaderRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && chunk.Contains(x.MaterialCode));
            if (part.Count > 0)
            {
                headers.AddRange(part);
            }
        }
        lookup.AddHeaders(headers);
        var headerIds = headers.Select(h => h.Id).Distinct().ToList();
        if (headerIds.Count == 0)
        {
            return lookup;
        }
        var items = new List<TaktPurchaseConditionLine>();
        for (var i = 0; i < headerIds.Count; i += chunkSize)
        {
            var chunk = headerIds.Skip(i).Take(chunkSize).ToList();
            var part = await _purchaseConditionLineRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && chunk.Contains(x.PurchaseConditionHeaderId)
                    && x.IsObsolete == 0);
            if (part.Count > 0)
            {
                items.AddRange(part);
            }
        }
        lookup.AddItems(items);
        var itemIds = items.Select(it => it.Id).Distinct().ToList();
        if (itemIds.Count == 0)
        {
            return lookup;
        }
        for (var i = 0; i < itemIds.Count; i += chunkSize)
        {
            var chunk = itemIds.Skip(i).Take(chunkSize).ToList();
            var qtyPart = await _purchaseConditionScaleQuantityRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && chunk.Contains(x.PurchaseConditionLineId)
                    && x.IsObsolete == 0);
            lookup.AddQuantityScales(qtyPart);
            var valuePart = await _purchaseConditionScaleValueRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && chunk.Contains(x.PurchaseConditionLineId)
                    && x.IsObsolete == 0);
            lookup.AddValueScales(valuePart);
        }
        return lookup;
    }

    /// <summary>
    /// 采购价格内存查找（按物料 / 主表 Id / 条件行 Id）
    /// </summary>
    private sealed class BomCalculatePurchaseConditionHeaderLookup
    {
        /// <summary>
        /// 物料编码 → 主表
        /// </summary>
        private readonly Dictionary<string, List<TaktPurchaseConditionHeader>> _headersByMaterial = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>
        /// 主表 Id → 条件行
        /// </summary>
        private readonly Dictionary<long, List<TaktPurchaseConditionLine>> _itemsByHeaderId = new();
        /// <summary>
        /// 条件行 Id → 数量等级
        /// </summary>
        private readonly Dictionary<long, List<TaktPurchaseConditionScaleQuantity>> _quantityByItemId = new();
        /// <summary>
        /// 条件行 Id → 价值等级
        /// </summary>
        private readonly Dictionary<long, List<TaktPurchaseConditionScaleValue>> _valueByItemId = new();

        /// <summary>
        /// 登记主表（同一物料的 10/18 位编码都可命中）
        /// </summary>
        /// <param name="headers">主表</param>
        public void AddHeaders(IReadOnlyList<TaktPurchaseConditionHeader> headers)
        {
            ArgumentNullException.ThrowIfNull(headers);
            foreach (var header in headers)
            {
                foreach (var code in TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(header.MaterialCode))
                {
                    if (!_headersByMaterial.TryGetValue(code, out var list))
                    {
                        list = new List<TaktPurchaseConditionHeader>();
                        _headersByMaterial[code] = list;
                    }
                    if (!list.Exists(h => h.Id == header.Id))
                    {
                        list.Add(header);
                    }
                }
            }
        }

        /// <summary>
        /// 登记条件行
        /// </summary>
        /// <param name="items">条件行</param>
        public void AddItems(IReadOnlyList<TaktPurchaseConditionLine> items)
        {
            ArgumentNullException.ThrowIfNull(items);
            foreach (var item in items)
            {
                if (!_itemsByHeaderId.TryGetValue(item.PurchaseConditionHeaderId, out var list))
                {
                    list = new List<TaktPurchaseConditionLine>();
                    _itemsByHeaderId[item.PurchaseConditionHeaderId] = list;
                }
                list.Add(item);
            }
        }

        /// <summary>
        /// 登记数量等级
        /// </summary>
        /// <param name="rows">数量等级</param>
        public void AddQuantityScales(IReadOnlyList<TaktPurchaseConditionScaleQuantity> rows)
        {
            ArgumentNullException.ThrowIfNull(rows);
            foreach (var row in rows)
            {
                if (!_quantityByItemId.TryGetValue(row.PurchaseConditionLineId, out var list))
                {
                    list = new List<TaktPurchaseConditionScaleQuantity>();
                    _quantityByItemId[row.PurchaseConditionLineId] = list;
                }
                list.Add(row);
            }
        }

        /// <summary>
        /// 登记价值等级
        /// </summary>
        /// <param name="rows">价值等级</param>
        public void AddValueScales(IReadOnlyList<TaktPurchaseConditionScaleValue> rows)
        {
            ArgumentNullException.ThrowIfNull(rows);
            foreach (var row in rows)
            {
                if (!_valueByItemId.TryGetValue(row.PurchaseConditionLineId, out var list))
                {
                    list = new List<TaktPurchaseConditionScaleValue>();
                    _valueByItemId[row.PurchaseConditionLineId] = list;
                }
                list.Add(row);
            }
        }

        /// <summary>
        /// 按组件编码取主表（物料键；含 10/18 位互认）
        /// </summary>
        /// <param name="componentCode">组件编码</param>
        /// <returns>主表列表</returns>
        public IReadOnlyList<TaktPurchaseConditionHeader> FindHeaders(string componentCode)
        {
            var seen = new HashSet<long>();
            var result = new List<TaktPurchaseConditionHeader>();
            foreach (var code in TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(componentCode))
            {
                if (!_headersByMaterial.TryGetValue(code, out var list))
                {
                    continue;
                }
                foreach (var header in list)
                {
                    if (seen.Add(header.Id))
                    {
                        result.Add(header);
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 按主表 Id 取条件行
        /// </summary>
        /// <param name="headerId">主表 Id</param>
        /// <returns>条件行</returns>
        public IReadOnlyList<TaktPurchaseConditionLine> FindItems(long headerId)
        {
            return _itemsByHeaderId.TryGetValue(headerId, out var list)
                ? list
                : Array.Empty<TaktPurchaseConditionLine>();
        }

        /// <summary>
        /// 按条件行 Id 取数量等级
        /// </summary>
        /// <param name="itemId">条件行 Id</param>
        /// <returns>数量等级</returns>
        public IReadOnlyList<TaktPurchaseConditionScaleQuantity> FindQuantityScales(long itemId)
        {
            return _quantityByItemId.TryGetValue(itemId, out var list)
                ? list
                : Array.Empty<TaktPurchaseConditionScaleQuantity>();
        }

        /// <summary>
        /// 按条件行 Id 取价值等级
        /// </summary>
        /// <param name="itemId">条件行 Id</param>
        /// <returns>价值等级</returns>
        public IReadOnlyList<TaktPurchaseConditionScaleValue> FindValueScales(long itemId)
        {
            return _valueByItemId.TryGetValue(itemId, out var list)
                ? list
                : Array.Empty<TaktPurchaseConditionScaleValue>();
        }
    }

    /// <summary>
    /// 本次 Quartz 选中的目标库；页面直接计算时为空
    /// </summary>
    /// <returns>目标库名</returns>
    private static string ResolveLogTargetDatabase()
    {
        return TaktQuartzRunScope.TargetDatabase ?? string.Empty;
    }

    /// <summary>
    /// 追加合计/重算履历到 ExtField._bk.sum 或 _bk.recalc（仅追加）
    /// </summary>
    /// <param name="extField">原扩展字段</param>
    /// <param name="isRecalc">是否重算</param>
    /// <param name="oldCalc">旧产品月计算</param>
    /// <param name="newCalc">新产品月计算</param>
    /// <param name="periodKey">核算月</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="productCode">产品</param>
    /// <param name="modelCode">机种</param>
    /// <returns>合并后 ExtField</returns>
    private static string? AppendProductCostOperationHistory(
        string? extField,
        bool isRecalc,
        decimal oldCalc,
        decimal newCalc,
        string periodKey,
        string plantCode,
        string productCode,
        string? modelCode)
    {
        var scope = isRecalc
            ? TaktBomExtFieldBackfillHistoryHelper.ScopeRecalc
            : TaktBomExtFieldBackfillHistoryHelper.ScopeSum;
        var entry = new JsonObject
        {
            ["at"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
            ["period_code"] = periodKey?.Trim() ?? string.Empty,
            ["plant_code"] = plantCode?.Trim() ?? string.Empty,
            ["product_code"] = productCode?.Trim() ?? string.Empty,
            ["model_code"] = modelCode?.Trim() ?? string.Empty,
            ["old_product_monthly_calculation"] = TaktBomMaterialCostLineCostHelper.RoundCost(oldCalc),
            ["new_product_monthly_calculation"] = TaktBomMaterialCostLineCostHelper.RoundCost(newCalc),
        };
        return TaktBomExtFieldBackfillHistoryHelper.Append(extField, scope, entry);
    }

    /// <summary>
    /// 追加机种月均履历到 ExtField._bk.model_avg（仅追加；含计算前/后机种月成本）
    /// </summary>
    private static string? AppendModelAvgOperationHistory(
        string? extField,
        decimal oldAvg,
        decimal newAvg,
        string? periodKey,
        string? plantCode,
        string? productCode,
        string? modelCode,
        string? materialType = null)
    {
        var entry = new JsonObject
        {
            ["at"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
            ["period_code"] = periodKey?.Trim() ?? string.Empty,
            ["plant_code"] = plantCode?.Trim() ?? string.Empty,
            ["product_code"] = productCode?.Trim() ?? string.Empty,
            ["model_code"] = modelCode?.Trim() ?? string.Empty,
            ["material_type"] = materialType?.Trim() ?? string.Empty,
            ["old_model_monthly_average_cost"] = TaktBomMaterialCostLineCostHelper.RoundCost(oldAvg),
            ["new_model_monthly_average_cost"] = TaktBomMaterialCostLineCostHelper.RoundCost(newAvg),
        };
        return TaktBomExtFieldBackfillHistoryHelper.Append(
            extField,
            TaktBomExtFieldBackfillHistoryHelper.ScopeModelAvg,
            entry);
    }

    /// <summary>
    /// 追加最近采购成本履历到 ExtField._bk.lpc（仅追加）
    /// </summary>
    private static string? AppendLatestPurchaseOperationHistory(
        string? extField,
        decimal oldCost,
        decimal newCost,
        string periodKey,
        string plantCode,
        string productCode,
        string? modelCode)
    {
        var entry = new JsonObject
        {
            ["at"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
            ["period_code"] = periodKey?.Trim() ?? string.Empty,
            ["plant_code"] = plantCode?.Trim() ?? string.Empty,
            ["product_code"] = productCode?.Trim() ?? string.Empty,
            ["model_code"] = modelCode?.Trim() ?? string.Empty,
            ["old_latest_purchase_cost"] = TaktBomMaterialCostLineCostHelper.RoundCost(oldCost),
            ["new_latest_purchase_cost"] = TaktBomMaterialCostLineCostHelper.RoundCost(newCost),
        };
        return TaktBomExtFieldBackfillHistoryHelper.Append(
            extField,
            TaktBomExtFieldBackfillHistoryHelper.ScopeLatestPurchase,
            entry);
    }

    /// <summary>
    /// 追加标准成本履历到 ExtField._bk.std_cost（仅追加）
    /// </summary>
    private static string? AppendStandardCostOperationHistory(
        string? extField,
        decimal oldCost,
        decimal newCost,
        string periodKey,
        string plantCode,
        string productCode,
        string? modelCode)
    {
        var entry = new JsonObject
        {
            ["at"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
            ["period_code"] = periodKey?.Trim() ?? string.Empty,
            ["plant_code"] = plantCode?.Trim() ?? string.Empty,
            ["product_code"] = productCode?.Trim() ?? string.Empty,
            ["model_code"] = modelCode?.Trim() ?? string.Empty,
            ["old_standard_cost"] = TaktBomMaterialCostLineCostHelper.RoundCost(oldCost),
            ["new_standard_cost"] = TaktBomMaterialCostLineCostHelper.RoundCost(newCost),
        };
        return TaktBomExtFieldBackfillHistoryHelper.Append(
            extField,
            TaktBomExtFieldBackfillHistoryHelper.ScopeStandardCost,
            entry);
    }

    /// <summary>
    /// 重算前把当前产品月计算写入 ExtField JSON（键=旧核算日 yyyy/M/d，值=旧计算）
    /// </summary>
    /// <param name="existing">已有主表行</param>
    private static void ArchiveOldProductMonthlyCost(TaktBomMaterialCostHeader existing)
    {
        ArgumentNullException.ThrowIfNull(existing);
        existing.ExtField = AppendOldCostToExtField(
            existing.ExtField,
            existing.CostingDate,
            existing.ProductMonthlyCalculation);
    }

    /// <summary>
    /// 追加一条旧成本到 ExtField JSON 对象；超过 nvarchar(4000) 时丢弃最早核算日（保留 _bk）
    /// </summary>
    /// <param name="extField">当前扩展字段</param>
    /// <param name="oldCostingDate">旧核算日期</param>
    /// <param name="oldCost">旧产品月计算</param>
    /// <returns>序列化后的 JSON</returns>
    private static string AppendOldCostToExtField(string? extField, DateTime oldCostingDate, decimal oldCost)
    {
        var obj = ParseExtFieldObject(extField);
        var previous = extField?.Trim() ?? string.Empty;
        var key = oldCostingDate.ToString(OldCostDateFormat, CultureInfo.InvariantCulture);
        obj[key] = JsonValue.Create(decimal.Round(oldCost, 5, MidpointRounding.AwayFromZero));
        var json = obj.ToJsonString();
        while (json.Length > BomMaterialCostHeaderExtFieldMaxLength && obj.Count > 1)
        {
            var oldestKey = obj
                .Select(p => p.Key)
                .Where(k => !string.Equals(
                    k,
                    TaktBomExtFieldBackfillHistoryHelper.ExtFieldBackfillRootKey,
                    StringComparison.Ordinal))
                .OrderBy(ParseOldCostDateKey)
                .FirstOrDefault();
            if (string.IsNullOrEmpty(oldestKey))
            {
                break;
            }
            obj.Remove(oldestKey);
            json = obj.ToJsonString();
        }
        if (json.Length > BomMaterialCostHeaderExtFieldMaxLength)
        {
            return previous;
        }
        return json;
    }

    /// <summary>
    /// 将 ExtField 解析为 JSON 对象；空或非法时返回空对象
    /// </summary>
    /// <param name="extField">扩展字段</param>
    /// <returns>JSON 对象</returns>
    private static JsonObject ParseExtFieldObject(string? extField)
    {
        if (string.IsNullOrWhiteSpace(extField))
        {
            return new JsonObject();
        }
        try
        {
            return JsonNode.Parse(extField) as JsonObject ?? new JsonObject();
        }
        catch (System.Text.Json.JsonException)
        {
            return new JsonObject();
        }
    }

    /// <summary>
    /// 解析旧成本 JSON 键为日期；无法解析则排到最早（优先丢弃非法键）
    /// </summary>
    /// <param name="key">JSON 键</param>
    /// <returns>日期</returns>
    private static DateTime ParseOldCostDateKey(string key)
    {
        if (DateTime.TryParseExact(
                key,
                OldCostDateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsed))
        {
            return parsed;
        }
        return DateTime.MinValue;
    }

    /// <summary>
    /// 明细年表物理名
    /// </summary>
    /// <param name="year">年</param>
    /// <returns>表名</returns>
    private static string BuildBomItemYearTable(int year) =>
        TaktYearShardTableHelper.BuildYearTableName(BomItemYearShardBaseTable, year);

    /// <summary>
    /// 解析当年明细物理表；不存在则 null（走基表）
    /// </summary>
    /// <param name="year">年</param>
    /// <returns>物理表名或 null</returns>
    private async Task<string?> ResolveBomItemPhysicalTableAsync(int year)
    {
        var table = BuildBomItemYearTable(year);
        return await _bomMaterialCostLineRepository.PhysicalTableExistsAsync(table) ? table : null;
    }
}
