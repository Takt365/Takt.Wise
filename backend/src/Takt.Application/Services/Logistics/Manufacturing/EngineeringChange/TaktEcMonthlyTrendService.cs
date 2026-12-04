// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcMonthlyTrendService.cs
// 创建时间：2026-07-18
// 创建人：Takt365(Cursor AI)
// 功能描述：设变推移转置分析（部门执行表 ⨝ EcTe，按发行日期 EcIssueDate 与统计同源；设变号×部门×月份执行行件数；实施推移仅 IsImplemented=1 按部门汇总）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;

namespace Takt.Application.Services.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// 设变推移转置分析服务（数据源与设变统计一致：各部门执行表 + 技术主表发行日期）
/// </summary>
public class TaktEcMonthlyTrendService : TaktServiceBase, ITaktEcMonthlyTrendService
{
    private readonly ISqlSugarClient _db;
    private readonly ITaktCompanyRepository<TaktEcTe> _ecTeRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="db">SqlSugar 客户端</param>
    /// <param name="ecTeRepository">设变技术课仓储</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktEcMonthlyTrendService(
        ISqlSugarClient db,
        ITaktCompanyRepository<TaktEcTe> ecTeRepository,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _db = db;
        _ecTeRepository = ecTeRepository;
    }

    /// <summary>
    /// 推移查询栏：工厂去重选项（设变主表 PlantCode）
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetEcMonthlyTrendPlantOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _ecTeRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.PlantCode != null
                && x.PlantCode != string.Empty);
        return list
            .GroupBy(e => e.PlantCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new TaktSelectOption
            {
                DictValue = g.Key,
                DictLabel = g.Key,
            })
            .ToList();
    }

    /// <summary>
    /// 推移查询栏：按工厂去重部门（级联第 2 级；来自各部门执行表）
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetEcMonthlyTrendDeptOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var plant = plantCode?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(plant))
        {
            return new List<TaktSelectOption>();
        }
        var deptCodes = await LoadDistinctDeptCodesAsync(plant);
        return deptCodes
            .OrderBy(c => c, StringComparer.Ordinal)
            .Select(c => new TaktSelectOption
            {
                DictValue = c,
                DictLabel = c,
                I18nKey = TaktNamingHelper.OrgDeptResourceKey(c),
            })
            .ToList();
    }

    /// <summary>
    /// 推移查询栏：按工厂+部门去重设变单号（级联第 3 级；部门可空；来自各部门执行表）
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="deptCode">部门编码（可空）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetEcMonthlyTrendEcCodeOptionsAsync(string? plantCode = null, string? keyword = null, string? deptCode = null)
    {
        EnsureThreeLayerContext();
        var plant = plantCode?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(plant))
        {
            return new List<TaktSelectOption>();
        }
        var ecCodes = await LoadDistinctEcCodesAsync(plant, deptCode);
        var kw = keyword?.Trim();
        if (!string.IsNullOrEmpty(kw))
        {
            ecCodes = ecCodes
                .Where(c => c.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        return ecCodes
            .OrderBy(c => c, StringComparer.Ordinal)
            .Select(c => new TaktSelectOption
            {
                DictValue = c,
                DictLabel = c,
            })
            .ToList();
    }

    /// <summary>
    /// 获取设变推移转置分析（分页）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>转置分析结果</returns>
    public async Task<TaktEcMonthlyTrendResultDto> GetEcMonthlyTrendAnalysisAsync(
        TaktEcMonthlyTrendQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        var pageIndex = TaktPagedClamp.NormalizePageIndex(queryDto.PageIndex);
        var pageSize = TaktPagedClamp.NormalizePageSize(queryDto.PageSize);
        var skip = TaktPagedClamp.ComputeSkip(pageIndex, pageSize);
        var built = await BuildEcMonthlyTrendAnalysisAsync(queryDto);
        var pageRows = built.OrderedRows.Skip(skip).Take(pageSize).ToList();
        return new TaktEcMonthlyTrendResultDto
        {
            Paged = TaktPagedResult<TaktEcMonthlyTrendDto>.Create(
                pageRows, built.OrderedRows.Count, pageIndex, pageSize),
            PeriodOrder = built.PeriodOrder,
            RowCount = built.OrderedRows.Count,
            BasePeriod = pageRows.FirstOrDefault()?.BasePeriod ?? built.BasePeriod,
            ComparePeriod = built.ComparePeriod,
            UpCount = built.UpCount,
            DownCount = built.DownCount,
            FlatCount = built.FlatCount,
            NoneCount = built.NoneCount,
        };
    }

    /// <summary>
    /// 导出设变推移转置分析 Excel
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">导出文件名</param>
    /// <returns>文件名与内容</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportEcMonthlyTrendAnalysisAsync(
        TaktEcMonthlyTrendQueryDto query,
        string? sheetName = null,
        string? fileName = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        var built = await BuildEcMonthlyTrendAnalysisAsync(query);
        var columnKeys = new List<string> { "plantCode", "ecCode", "deptCode" };
        var columnLabels = new List<string> { "工厂代码", "设变单号", "部门编码" };
        foreach (var period in built.PeriodOrder)
        {
            columnKeys.Add($"period_{period}");
            columnLabels.Add($"{period}件数");
        }
        columnKeys.AddRange(new[] { "basePeriod", "comparePeriod", "varianceAmount", "variancePercent", "trend" });
        columnLabels.AddRange(new[] { "基准月", "对比月", "环比差额", "环比%", "涨跌" });
        var exportRows = built.OrderedRows.Select(row =>
        {
            var dict = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["plantCode"] = row.PlantCode,
                ["ecCode"] = row.EcCode,
                ["deptCode"] = row.DeptCode,
                ["basePeriod"] = row.BasePeriod,
                ["comparePeriod"] = row.ComparePeriod,
                ["varianceAmount"] = row.VarianceAmount,
                ["variancePercent"] = row.VariancePercent.HasValue
                    ? Math.Round(row.VariancePercent.Value, 4, MidpointRounding.AwayFromZero)
                    : null,
                ["trend"] = row.Trend,
            };
            foreach (var period in built.PeriodOrder)
            {
                dict[$"period_{period}"] = row.PeriodValues.TryGetValue(period, out var count) ? count : 0;
            }
            return (IReadOnlyDictionary<string, object?>)dict;
        }).ToList();
        return await TaktExcelHelper.ExportDictionaryRowsAsync(
            exportRows,
            columnKeys,
            columnLabels,
            sheetName ?? "设变推移表",
            fileName ?? TaktNamingHelper.PlantPrefixedTrendExportBase(query.PlantCode, "设变推移"));
    }

    /// <summary>
    /// 获取月实施推移转置分析（分页）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>转置分析结果</returns>
    public async Task<TaktEcImplementationMonthlyTrendResultDto> GetEcImplementationMonthlyTrendAnalysisAsync(
        TaktEcImplementationMonthlyTrendQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        var pageIndex = TaktPagedClamp.NormalizePageIndex(queryDto.PageIndex);
        var pageSize = TaktPagedClamp.NormalizePageSize(queryDto.PageSize);
        var skip = TaktPagedClamp.ComputeSkip(pageIndex, pageSize);
        var built = await BuildEcImplementationMonthlyTrendAnalysisAsync(queryDto);
        var pageRows = built.OrderedRows.Skip(skip).Take(pageSize).ToList();
        return new TaktEcImplementationMonthlyTrendResultDto
        {
            Paged = TaktPagedResult<TaktEcImplementationMonthlyTrendDto>.Create(
                pageRows, built.OrderedRows.Count, pageIndex, pageSize),
            PeriodOrder = built.PeriodOrder,
            RowCount = built.OrderedRows.Count,
            BasePeriod = pageRows.FirstOrDefault()?.BasePeriod ?? built.BasePeriod,
            ComparePeriod = built.ComparePeriod,
            UpCount = built.UpCount,
            DownCount = built.DownCount,
            FlatCount = built.FlatCount,
            NoneCount = built.NoneCount,
        };
    }

    /// <summary>
    /// 导出月实施推移转置分析 Excel
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">导出文件名</param>
    /// <returns>文件名与内容</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportEcImplementationMonthlyTrendAnalysisAsync(
        TaktEcImplementationMonthlyTrendQueryDto query,
        string? sheetName = null,
        string? fileName = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        var built = await BuildEcImplementationMonthlyTrendAnalysisAsync(query);
        var columnKeys = new List<string> { "plantCode", "deptCode" };
        var columnLabels = new List<string> { "工厂代码", "部门编码" };
        foreach (var period in built.PeriodOrder)
        {
            columnKeys.Add($"period_{period}");
            columnLabels.Add($"{period}件数");
        }
        columnKeys.AddRange(new[] { "basePeriod", "comparePeriod", "varianceAmount", "variancePercent", "trend" });
        columnLabels.AddRange(new[] { "基准月", "对比月", "环比差额", "环比%", "涨跌" });
        var exportRows = built.OrderedRows.Select(row =>
        {
            var dict = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["plantCode"] = row.PlantCode,
                ["deptCode"] = row.DeptCode,
                ["basePeriod"] = row.BasePeriod,
                ["comparePeriod"] = row.ComparePeriod,
                ["varianceAmount"] = row.VarianceAmount,
                ["variancePercent"] = row.VariancePercent.HasValue
                    ? Math.Round(row.VariancePercent.Value, 4, MidpointRounding.AwayFromZero)
                    : null,
                ["trend"] = row.Trend,
            };
            foreach (var period in built.PeriodOrder)
            {
                dict[$"period_{period}"] = row.PeriodValues.TryGetValue(period, out var count) ? count : 0;
            }
            return (IReadOnlyDictionary<string, object?>)dict;
        }).ToList();
        return await TaktExcelHelper.ExportDictionaryRowsAsync(
            exportRows,
            columnKeys,
            columnLabels,
            sheetName ?? "月实施推移表",
            fileName ?? TaktNamingHelper.PlantPrefixedTrendExportBase(query.PlantCode, "月实施推移"));
    }

    /// <summary>
    /// 构建设变推移转置分析全量结果（设变号×部门；期间=发行日期）
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>内存构建结果</returns>
    private async Task<EcMonthlyTrendAnalysisBuilt> BuildEcMonthlyTrendAnalysisAsync(
        TaktEcMonthlyTrendQueryDto queryDto)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queryDto.PlantCode);
        EnsureThreeLayerContext();
        var plantCode = queryDto.PlantCode.Trim();
        var periodOrder = ResolvePeriodOrder(
            queryDto.PeriodDateStart,
            queryDto.PeriodDateEnd,
            out var rangeStart,
            out var rangeEnd);
        if (periodOrder.Count == 0)
        {
            return EcMonthlyTrendAnalysisBuilt.Empty();
        }
        var focusPeriod = ResolveFocusPeriod(queryDto.FocusPeriod, periodOrder);
        var rangeEndExclusive = rangeEnd.AddMonths(1);
        var snapshots = await LoadDeptExecTrendSnapshotsAsync(
            plantCode,
            rangeStart,
            rangeEndExclusive,
            queryDto.DeptCode,
            queryDto.EcCode,
            queryDto.EcImplScope,
            queryDto.ChangeStatus,
            queryDto.EcStatus,
            implementedOnly: false);
        if (snapshots.Count == 0)
        {
            return EcMonthlyTrendAnalysisBuilt.Empty();
        }
        var periodSet = new HashSet<string>(periodOrder, StringComparer.Ordinal);
        var allRows = snapshots
            .GroupBy(
                t => new EcMonthlyTrendRowKey(t.PlantCode, t.EcCode, t.DeptCode),
                EcMonthlyTrendRowKeyComparer.Instance)
            .Select(g => BuildEcMonthlyTrendRow(g.Key, g.ToList(), periodSet, focusPeriod))
            .ToList();
        var filtered = FilterTrendRows(allRows, queryDto.TrendFilter);
        var ordered = OrderTrendRows(filtered);
        return new EcMonthlyTrendAnalysisBuilt
        {
            OrderedRows = ordered,
            PeriodOrder = periodOrder,
            BasePeriod = allRows.FirstOrDefault()?.BasePeriod,
            ComparePeriod = focusPeriod,
            UpCount = allRows.Count(r => r.Trend == "up"),
            DownCount = allRows.Count(r => r.Trend == "down"),
            FlatCount = allRows.Count(r => r.Trend == "flat"),
            NoneCount = allRows.Count(r => r.Trend == "none"),
        };
    }

    /// <summary>
    /// 构建月实施推移转置分析全量结果（按部门汇总；仅已实施行；期间=发行日期）
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>内存构建结果</returns>
    private async Task<EcImplementationMonthlyTrendAnalysisBuilt> BuildEcImplementationMonthlyTrendAnalysisAsync(
        TaktEcImplementationMonthlyTrendQueryDto queryDto)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queryDto.PlantCode);
        EnsureThreeLayerContext();
        var plantCode = queryDto.PlantCode.Trim();
        var periodOrder = ResolvePeriodOrder(
            queryDto.PeriodDateStart,
            queryDto.PeriodDateEnd,
            out var rangeStart,
            out var rangeEnd);
        if (periodOrder.Count == 0)
        {
            return EcImplementationMonthlyTrendAnalysisBuilt.Empty();
        }
        var focusPeriod = ResolveFocusPeriod(queryDto.FocusPeriod, periodOrder);
        var rangeEndExclusive = rangeEnd.AddMonths(1);
        var snapshots = await LoadDeptExecTrendSnapshotsAsync(
            plantCode,
            rangeStart,
            rangeEndExclusive,
            queryDto.DeptCode,
            ecCodeFilter: null,
            ecImplScope: null,
            changeStatus: null,
            ecStatus: null,
            implementedOnly: true);
        if (snapshots.Count == 0)
        {
            return EcImplementationMonthlyTrendAnalysisBuilt.Empty();
        }
        var periodSet = new HashSet<string>(periodOrder, StringComparer.Ordinal);
        var allRows = snapshots
            .GroupBy(
                t => new EcImplementationMonthlyTrendRowKey(t.PlantCode, t.DeptCode),
                EcImplementationMonthlyTrendRowKeyComparer.Instance)
            .Select(g => BuildEcImplementationMonthlyTrendRow(
                g.Key,
                g.Select(s => new EcImplementationTaskSnapshot(s.PlantCode, s.DeptCode, s.EventAt)).ToList(),
                periodSet,
                focusPeriod))
            .ToList();
        var filtered = FilterImplementationTrendRows(allRows, queryDto.TrendFilter);
        var ordered = OrderImplementationTrendRows(filtered);
        return new EcImplementationMonthlyTrendAnalysisBuilt
        {
            OrderedRows = ordered,
            PeriodOrder = periodOrder,
            BasePeriod = allRows.FirstOrDefault()?.BasePeriod,
            ComparePeriod = focusPeriod,
            UpCount = allRows.Count(r => r.Trend == "up"),
            DownCount = allRows.Count(r => r.Trend == "down"),
            FlatCount = allRows.Count(r => r.Trend == "flat"),
            NoneCount = allRows.Count(r => r.Trend == "none"),
        };
    }

    /// <summary>
    /// 从 9 课部门执行表加载推移快照（InnerJoin EcTe，期间=EcIssueDate，与设变统计同源）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="rangeStart">期间起（月初）</param>
    /// <param name="rangeEndExclusive">期间止（不含）</param>
    /// <param name="deptCodeFilter">部门编码</param>
    /// <param name="ecCodeFilter">设变单号（模糊）</param>
    /// <param name="ecImplScope">实施范围</param>
    /// <param name="changeStatus">变更状态</param>
    /// <param name="ecStatus">设变状态</param>
    /// <param name="implementedOnly">仅已实施行</param>
    /// <returns>快照列表</returns>
    private async Task<List<EcDeptExecTrendSnapshot>> LoadDeptExecTrendSnapshotsAsync(
        string plantCode,
        DateTime rangeStart,
        DateTime rangeEndExclusive,
        string? deptCodeFilter,
        string? ecCodeFilter,
        int? ecImplScope,
        int? changeStatus,
        int? ecStatus,
        bool implementedOnly)
    {
        var snapshots = new List<EcDeptExecTrendSnapshot>();
        await AppendDeptExecTrendSnapshotsAsync<TaktEcPur>(snapshots, plantCode, rangeStart, rangeEndExclusive, deptCodeFilter, ecCodeFilter, ecImplScope, changeStatus, ecStatus, implementedOnly);
        await AppendDeptExecTrendSnapshotsAsync<TaktEcPc>(snapshots, plantCode, rangeStart, rangeEndExclusive, deptCodeFilter, ecCodeFilter, ecImplScope, changeStatus, ecStatus, implementedOnly);
        await AppendDeptExecTrendSnapshotsAsync<TaktEcIqc>(snapshots, plantCode, rangeStart, rangeEndExclusive, deptCodeFilter, ecCodeFilter, ecImplScope, changeStatus, ecStatus, implementedOnly);
        await AppendDeptExecTrendSnapshotsAsync<TaktEcMc>(snapshots, plantCode, rangeStart, rangeEndExclusive, deptCodeFilter, ecCodeFilter, ecImplScope, changeStatus, ecStatus, implementedOnly);
        await AppendDeptExecTrendSnapshotsAsync<TaktEcMtl>(snapshots, plantCode, rangeStart, rangeEndExclusive, deptCodeFilter, ecCodeFilter, ecImplScope, changeStatus, ecStatus, implementedOnly);
        await AppendDeptExecTrendSnapshotsAsync<TaktEcMfg2>(snapshots, plantCode, rangeStart, rangeEndExclusive, deptCodeFilter, ecCodeFilter, ecImplScope, changeStatus, ecStatus, implementedOnly);
        await AppendDeptExecTrendSnapshotsAsync<TaktEcMfg1>(snapshots, plantCode, rangeStart, rangeEndExclusive, deptCodeFilter, ecCodeFilter, ecImplScope, changeStatus, ecStatus, implementedOnly);
        await AppendDeptExecTrendSnapshotsAsync<TaktEcQc>(snapshots, plantCode, rangeStart, rangeEndExclusive, deptCodeFilter, ecCodeFilter, ecImplScope, changeStatus, ecStatus, implementedOnly);
        await AppendDeptExecTrendSnapshotsAsync<TaktEcMe>(snapshots, plantCode, rangeStart, rangeEndExclusive, deptCodeFilter, ecCodeFilter, ecImplScope, changeStatus, ecStatus, implementedOnly);
        return snapshots
            .Where(s => !string.IsNullOrWhiteSpace(s.EcCode) && !string.IsNullOrWhiteSpace(s.DeptCode))
            .ToList();
    }

    /// <summary>
    /// 追加单课部门执行表推移快照
    /// </summary>
    /// <typeparam name="T">执行部门实体</typeparam>
    /// <param name="target">目标列表</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="rangeStart">期间起</param>
    /// <param name="rangeEndExclusive">期间止（不含）</param>
    /// <param name="deptCodeFilter">部门编码</param>
    /// <param name="ecCodeFilter">设变单号</param>
    /// <param name="ecImplScope">实施范围</param>
    /// <param name="changeStatus">变更状态</param>
    /// <param name="ecStatus">设变状态</param>
    /// <param name="implementedOnly">仅已实施</param>
    private async Task AppendDeptExecTrendSnapshotsAsync<T>(
        List<EcDeptExecTrendSnapshot> target,
        string plantCode,
        DateTime rangeStart,
        DateTime rangeEndExclusive,
        string? deptCodeFilter,
        string? ecCodeFilter,
        int? ecImplScope,
        int? changeStatus,
        int? ecStatus,
        bool implementedOnly)
        where T : TaktCompanyEntityBase, ITaktEcDeptExecEntity, new()
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var query = _db.Queryable<T>()
            .InnerJoin<TaktEcTe>((x, g) =>
                x.TenantCode == g.TenantCode
                && x.CompanyCode == g.CompanyCode
                && x.PlantCode == g.PlantCode
                && x.EcCode == g.EcCode)
            .Where((x, g) =>
                x.TenantCode == tenant
                && x.CompanyCode == company
                && x.PlantCode == plantCode
                && x.IsDeleted == 0
                && x.IsObsolete == 0
                && g.IsDeleted == 0
                && g.EcIssueDate >= rangeStart
                && g.EcIssueDate < rangeEndExclusive);
        if (implementedOnly)
        {
            query = query.Where((x, g) => x.IsImplemented == 1);
        }
        if (!string.IsNullOrWhiteSpace(deptCodeFilter))
        {
            var deptCode = deptCodeFilter.Trim();
            query = query.Where((x, g) => x.DeptCode == deptCode);
        }
        if (!string.IsNullOrWhiteSpace(ecCodeFilter))
        {
            var ecCode = ecCodeFilter.Trim();
            query = query.Where((x, g) => x.EcCode.Contains(ecCode));
        }
        if (ecImplScope.HasValue)
        {
            var scope = ecImplScope.Value;
            query = query.Where((x, g) => g.EcImplScope == scope);
        }
        if (changeStatus.HasValue)
        {
            var status = changeStatus.Value;
            query = query.Where((x, g) => g.ChangeStatus == status);
        }
        if (ecStatus.HasValue)
        {
            var status = ecStatus.Value;
            query = query.Where((x, g) => g.EcStatus == status);
        }
        var rows = await query
            .Select((x, g) => new EcDeptExecTrendSnapshot
            {
                PlantCode = g.PlantCode,
                EcCode = x.EcCode,
                DeptCode = x.DeptCode,
                EventAt = g.EcIssueDate,
            })
            .ToListAsync();
        foreach (var row in rows)
        {
            row.PlantCode = row.PlantCode?.Trim() ?? string.Empty;
            row.EcCode = row.EcCode?.Trim() ?? string.Empty;
            row.DeptCode = row.DeptCode?.Trim() ?? string.Empty;
            target.Add(row);
        }
    }

    /// <summary>
    /// 按工厂加载去重部门编码（九课执行表）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <returns>部门编码</returns>
    private async Task<List<string>> LoadDistinctDeptCodesAsync(string plantCode)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await CollectDistinctDeptCodesAsync<TaktEcPur>(set, plantCode);
        await CollectDistinctDeptCodesAsync<TaktEcPc>(set, plantCode);
        await CollectDistinctDeptCodesAsync<TaktEcIqc>(set, plantCode);
        await CollectDistinctDeptCodesAsync<TaktEcMc>(set, plantCode);
        await CollectDistinctDeptCodesAsync<TaktEcMtl>(set, plantCode);
        await CollectDistinctDeptCodesAsync<TaktEcMfg2>(set, plantCode);
        await CollectDistinctDeptCodesAsync<TaktEcMfg1>(set, plantCode);
        await CollectDistinctDeptCodesAsync<TaktEcQc>(set, plantCode);
        await CollectDistinctDeptCodesAsync<TaktEcMe>(set, plantCode);
        return set.Where(c => !string.IsNullOrWhiteSpace(c)).ToList();
    }

    /// <summary>
    /// 收集单课去重部门编码
    /// </summary>
    /// <typeparam name="T">执行部门实体</typeparam>
    /// <param name="target">目标集合</param>
    /// <param name="plantCode">工厂</param>
    private async Task CollectDistinctDeptCodesAsync<T>(HashSet<string> target, string plantCode)
        where T : TaktCompanyEntityBase, ITaktEcDeptExecEntity, new()
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var codes = await _db.Queryable<T>()
            .Where(x =>
                x.TenantCode == tenant
                && x.CompanyCode == company
                && x.PlantCode == plantCode
                && x.IsDeleted == 0
                && x.IsObsolete == 0
                && x.DeptCode != null
                && x.DeptCode != string.Empty)
            .GroupBy(x => x.DeptCode)
            .Select(x => x.DeptCode)
            .ToListAsync();
        foreach (var code in codes)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                target.Add(code.Trim());
            }
        }
    }

    /// <summary>
    /// 按工厂（+可选部门）加载去重设变单号（九课执行表）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="deptCode">部门（可空）</param>
    /// <returns>设变单号</returns>
    private async Task<List<string>> LoadDistinctEcCodesAsync(string plantCode, string? deptCode)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await CollectDistinctEcCodesAsync<TaktEcPur>(set, plantCode, deptCode);
        await CollectDistinctEcCodesAsync<TaktEcPc>(set, plantCode, deptCode);
        await CollectDistinctEcCodesAsync<TaktEcIqc>(set, plantCode, deptCode);
        await CollectDistinctEcCodesAsync<TaktEcMc>(set, plantCode, deptCode);
        await CollectDistinctEcCodesAsync<TaktEcMtl>(set, plantCode, deptCode);
        await CollectDistinctEcCodesAsync<TaktEcMfg2>(set, plantCode, deptCode);
        await CollectDistinctEcCodesAsync<TaktEcMfg1>(set, plantCode, deptCode);
        await CollectDistinctEcCodesAsync<TaktEcQc>(set, plantCode, deptCode);
        await CollectDistinctEcCodesAsync<TaktEcMe>(set, plantCode, deptCode);
        return set.Where(c => !string.IsNullOrWhiteSpace(c)).ToList();
    }

    /// <summary>
    /// 收集单课去重设变单号
    /// </summary>
    /// <typeparam name="T">执行部门实体</typeparam>
    /// <param name="target">目标集合</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="deptCode">部门（可空）</param>
    private async Task CollectDistinctEcCodesAsync<T>(HashSet<string> target, string plantCode, string? deptCode)
        where T : TaktCompanyEntityBase, ITaktEcDeptExecEntity, new()
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var trimmedDept = deptCode?.Trim();
        var query = _db.Queryable<T>()
            .Where(x =>
                x.TenantCode == tenant
                && x.CompanyCode == company
                && x.PlantCode == plantCode
                && x.IsDeleted == 0
                && x.IsObsolete == 0
                && x.EcCode != null
                && x.EcCode != string.Empty);
        if (!string.IsNullOrWhiteSpace(trimmedDept))
        {
            query = query.Where(x => x.DeptCode == trimmedDept);
        }
        var codes = await query.GroupBy(x => x.EcCode).Select(x => x.EcCode).ToListAsync();
        foreach (var code in codes)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                target.Add(code.Trim());
            }
        }
    }

    /// <summary>
    /// 构建单行设变推移（设变号×部门）
    /// </summary>
    /// <param name="key">行键</param>
    /// <param name="groupRows">同键执行行快照</param>
    /// <param name="periodSet">展示期间集合</param>
    /// <param name="focusPeriod">关注期间</param>
    /// <returns>转置行</returns>
    private static TaktEcMonthlyTrendDto BuildEcMonthlyTrendRow(
        EcMonthlyTrendRowKey key,
        IReadOnlyList<EcDeptExecTrendSnapshot> groupRows,
        IReadOnlySet<string> periodSet,
        string? focusPeriod)
    {
        var row = new TaktEcMonthlyTrendDto
        {
            PlantCode = key.PlantCode,
            EcCode = key.EcCode,
            DeptCode = key.DeptCode,
            Trend = "none",
        };
        foreach (var period in groupRows
                     .Select(r => new DateTime(r.EventAt.Year, r.EventAt.Month, 1).ToString("yyyy-MM"))
                     .Where(periodSet.Contains)
                     .GroupBy(p => p, StringComparer.Ordinal))
        {
            row.PeriodValues[period.Key] = period.Count();
        }
        ApplyFocusTrend(row, focusPeriod);
        return row;
    }

    /// <summary>
    /// 构建单行月实施推移
    /// </summary>
    /// <param name="key">行键</param>
    /// <param name="groupRows">同键已实施快照</param>
    /// <param name="periodSet">展示期间集合</param>
    /// <param name="focusPeriod">关注期间</param>
    /// <returns>转置行</returns>
    private static TaktEcImplementationMonthlyTrendDto BuildEcImplementationMonthlyTrendRow(
        EcImplementationMonthlyTrendRowKey key,
        IReadOnlyList<EcImplementationTaskSnapshot> groupRows,
        IReadOnlySet<string> periodSet,
        string? focusPeriod)
    {
        var row = new TaktEcImplementationMonthlyTrendDto
        {
            PlantCode = key.PlantCode,
            DeptCode = key.DeptCode,
            Trend = "none",
        };
        foreach (var period in groupRows
                     .Select(r => new DateTime(r.CompletedAt.Year, r.CompletedAt.Month, 1).ToString("yyyy-MM"))
                     .Where(periodSet.Contains)
                     .GroupBy(p => p, StringComparer.Ordinal))
        {
            row.PeriodValues[period.Key] = period.Count();
        }
        ApplyImplementationFocusTrend(row, focusPeriod);
        return row;
    }

    /// <summary>
    /// 按关注月计算环比涨跌（基于件数）
    /// </summary>
    /// <param name="row">转置行</param>
    /// <param name="focusPeriod">关注期间 yyyy-MM</param>
    private static void ApplyFocusTrend(TaktEcMonthlyTrendDto row, string? focusPeriod)
    {
        if (string.IsNullOrWhiteSpace(focusPeriod))
        {
            return;
        }
        var comparePeriod = focusPeriod.Trim();
        if (!DateTime.TryParseExact(
                comparePeriod + "-01",
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var compareMonth))
        {
            return;
        }
        var basePeriod = compareMonth.AddMonths(-1).ToString("yyyy-MM");
        row.BasePeriod = basePeriod;
        row.ComparePeriod = comparePeriod;
        row.PeriodValues.TryGetValue(basePeriod, out var baseCount);
        row.PeriodValues.TryGetValue(comparePeriod, out var compareCount);
        row.VarianceAmount = compareCount - baseCount;
        if (baseCount != 0)
        {
            row.VariancePercent = Math.Round(
                (decimal)row.VarianceAmount.Value / baseCount,
                4,
                MidpointRounding.AwayFromZero);
        }
        if (compareCount > baseCount)
        {
            row.Trend = "up";
        }
        else if (compareCount < baseCount)
        {
            row.Trend = "down";
        }
        else
        {
            row.Trend = "flat";
        }
    }

    /// <summary>
    /// 按关注月计算环比涨跌（实施推移）
    /// </summary>
    /// <param name="row">转置行</param>
    /// <param name="focusPeriod">关注期间 yyyy-MM</param>
    private static void ApplyImplementationFocusTrend(
        TaktEcImplementationMonthlyTrendDto row,
        string? focusPeriod)
    {
        if (string.IsNullOrWhiteSpace(focusPeriod))
        {
            return;
        }
        var comparePeriod = focusPeriod.Trim();
        if (!DateTime.TryParseExact(
                comparePeriod + "-01",
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var compareMonth))
        {
            return;
        }
        var basePeriod = compareMonth.AddMonths(-1).ToString("yyyy-MM");
        row.BasePeriod = basePeriod;
        row.ComparePeriod = comparePeriod;
        row.PeriodValues.TryGetValue(basePeriod, out var baseCount);
        row.PeriodValues.TryGetValue(comparePeriod, out var compareCount);
        row.VarianceAmount = compareCount - baseCount;
        if (baseCount != 0)
        {
            row.VariancePercent = Math.Round(
                (decimal)row.VarianceAmount.Value / baseCount,
                4,
                MidpointRounding.AwayFromZero);
        }
        if (compareCount > baseCount)
        {
            row.Trend = "up";
        }
        else if (compareCount < baseCount)
        {
            row.Trend = "down";
        }
        else
        {
            row.Trend = "flat";
        }
    }

    /// <summary>
    /// 涨跌筛选
    /// </summary>
    /// <param name="rows">全量行</param>
    /// <param name="trendFilter">筛选码</param>
    /// <returns>筛选后行</returns>
    private static List<TaktEcMonthlyTrendDto> FilterTrendRows(
        IReadOnlyList<TaktEcMonthlyTrendDto> rows,
        string? trendFilter)
    {
        if (string.IsNullOrWhiteSpace(trendFilter))
        {
            return rows.ToList();
        }
        var filter = trendFilter.Trim().ToLowerInvariant();
        if (filter == "changed")
        {
            return rows.Where(r => r.Trend is "up" or "down").ToList();
        }
        return rows.Where(r => string.Equals(r.Trend, filter, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    /// <summary>
    /// 实施推移涨跌筛选
    /// </summary>
    /// <param name="rows">全量行</param>
    /// <param name="trendFilter">筛选码</param>
    /// <returns>筛选后行</returns>
    private static List<TaktEcImplementationMonthlyTrendDto> FilterImplementationTrendRows(
        IReadOnlyList<TaktEcImplementationMonthlyTrendDto> rows,
        string? trendFilter)
    {
        if (string.IsNullOrWhiteSpace(trendFilter))
        {
            return rows.ToList();
        }
        var filter = trendFilter.Trim().ToLowerInvariant();
        if (filter == "changed")
        {
            return rows.Where(r => r.Trend is "up" or "down").ToList();
        }
        return rows.Where(r => string.Equals(r.Trend, filter, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    /// <summary>
    /// 涨跌优先排序（设变号×部门）
    /// </summary>
    /// <param name="rows">行集合</param>
    /// <returns>排序后行</returns>
    private static List<TaktEcMonthlyTrendDto> OrderTrendRows(
        IReadOnlyList<TaktEcMonthlyTrendDto> rows)
    {
        static int TrendRank(string? trend) => trend switch
        {
            "up" => 0,
            "down" => 1,
            "flat" => 2,
            _ => 3,
        };
        return rows
            .OrderBy(r => TrendRank(r.Trend))
            .ThenByDescending(r => Math.Abs(r.VarianceAmount ?? 0))
            .ThenBy(r => r.EcCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.DeptCode, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// 实施推移涨跌优先排序
    /// </summary>
    /// <param name="rows">行集合</param>
    /// <returns>排序后行</returns>
    private static List<TaktEcImplementationMonthlyTrendDto> OrderImplementationTrendRows(
        IReadOnlyList<TaktEcImplementationMonthlyTrendDto> rows)
    {
        static int TrendRank(string? trend) => trend switch
        {
            "up" => 0,
            "down" => 1,
            "flat" => 2,
            _ => 3,
        };
        return rows
            .OrderBy(r => TrendRank(r.Trend))
            .ThenByDescending(r => Math.Abs(r.VarianceAmount ?? 0))
            .ThenBy(r => r.DeptCode, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// 解析期间列顺序
    /// </summary>
    /// <param name="periodDateStart">期间起</param>
    /// <param name="periodDateEnd">期间止</param>
    /// <param name="rangeStart">区间起</param>
    /// <param name="rangeEnd">区间止（月初）</param>
    /// <returns>期间列顺序</returns>
    private static List<string> ResolvePeriodOrder(
        DateTime? periodDateStart,
        DateTime? periodDateEnd,
        out DateTime rangeStart,
        out DateTime rangeEnd)
    {
        var (periodStart, periodEnd) = NormalizePeriodBounds(periodDateStart, periodDateEnd);
        if (periodStart.HasValue || periodEnd.HasValue)
        {
            var startMonth = periodStart ?? periodEnd!.Value;
            var endMonth = periodEnd ?? periodStart!.Value;
            if (startMonth > endMonth)
            {
                (startMonth, endMonth) = (endMonth, startMonth);
            }
            var monthCount = ((endMonth.Year - startMonth.Year) * 12) + endMonth.Month - startMonth.Month + 1;
            if (monthCount > TaktPriceTrendAnalysisHelper.MaxTrendMonths)
            {
                throw new ArgumentException($"分析区间不得超过 {TaktPriceTrendAnalysisHelper.MaxTrendMonths} 个月");
            }
            rangeStart = startMonth;
            rangeEnd = endMonth;
            return BuildConsecutivePeriodOrder(startMonth, endMonth);
        }
        var (resolvedStart, resolvedEnd) = TaktPriceTrendAnalysisHelper.ResolveTrendDateRange(null, null);
        rangeStart = new DateTime(resolvedStart.Year, resolvedStart.Month, 1);
        rangeEnd = new DateTime(resolvedEnd.Year, resolvedEnd.Month, 1);
        return BuildConsecutivePeriodOrder(rangeStart, rangeEnd);
    }

    /// <summary>
    /// 归一化期间起止到月初
    /// </summary>
    /// <param name="periodDateStart">期间起</param>
    /// <param name="periodDateEnd">期间止</param>
    /// <returns>月初起止</returns>
    private static (DateTime? Start, DateTime? End) NormalizePeriodBounds(
        DateTime? periodDateStart,
        DateTime? periodDateEnd)
    {
        DateTime? start = periodDateStart.HasValue
            ? new DateTime(periodDateStart.Value.Year, periodDateStart.Value.Month, 1)
            : null;
        DateTime? end = periodDateEnd.HasValue
            ? new DateTime(periodDateEnd.Value.Year, periodDateEnd.Value.Month, 1)
            : null;
        if (start.HasValue && end.HasValue && start > end)
        {
            (start, end) = (end, start);
        }
        return (start, end);
    }

    /// <summary>
    /// 构建连续 yyyy-MM 期间列
    /// </summary>
    /// <param name="periodStart">期间起（月初）</param>
    /// <param name="periodEnd">期间止（月初）</param>
    /// <returns>期间列顺序</returns>
    private static List<string> BuildConsecutivePeriodOrder(DateTime periodStart, DateTime periodEnd)
    {
        var order = new List<string>();
        for (var cursor = periodStart; cursor <= periodEnd; cursor = cursor.AddMonths(1))
        {
            order.Add(cursor.ToString("yyyy-MM"));
        }
        return order;
    }

    /// <summary>
    /// 解析关注期间
    /// </summary>
    /// <param name="focusPeriod">关注期间</param>
    /// <param name="periodOrder">期间列</param>
    /// <returns>关注期间 yyyy-MM</returns>
    private static string? ResolveFocusPeriod(string? focusPeriod, IReadOnlyList<string> periodOrder)
    {
        if (!string.IsNullOrWhiteSpace(focusPeriod))
        {
            return focusPeriod.Trim();
        }
        return periodOrder.Count > 0 ? periodOrder[^1] : null;
    }

    /// <summary>
    /// 设变推移行键（工厂+设变号+部门）
    /// </summary>
    /// <param name="PlantCode">工厂代码</param>
    /// <param name="EcCode">设变单号</param>
    /// <param name="DeptCode">部门编码</param>
    private sealed record EcMonthlyTrendRowKey(string PlantCode, string EcCode, string DeptCode);

    /// <summary>
    /// 设变推移行键比较器
    /// </summary>
    private sealed class EcMonthlyTrendRowKeyComparer : IEqualityComparer<EcMonthlyTrendRowKey>
    {
        /// <summary>
        /// 单例
        /// </summary>
        public static EcMonthlyTrendRowKeyComparer Instance { get; } = new();

        /// <summary>
        /// 判断两行键是否相等
        /// </summary>
        /// <param name="x">左值</param>
        /// <param name="y">右值</param>
        /// <returns>是否相等</returns>
        public bool Equals(EcMonthlyTrendRowKey? x, EcMonthlyTrendRowKey? y)
        {
            if (x is null || y is null)
            {
                return ReferenceEquals(x, y);
            }
            return string.Equals(x.PlantCode, y.PlantCode, StringComparison.OrdinalIgnoreCase)
                && string.Equals(x.EcCode, y.EcCode, StringComparison.OrdinalIgnoreCase)
                && string.Equals(x.DeptCode, y.DeptCode, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 计算行键哈希
        /// </summary>
        /// <param name="obj">行键</param>
        /// <returns>哈希码</returns>
        public int GetHashCode(EcMonthlyTrendRowKey obj) =>
            HashCode.Combine(
                obj.PlantCode.ToUpperInvariant(),
                obj.EcCode.ToUpperInvariant(),
                obj.DeptCode.ToUpperInvariant());
    }

    /// <summary>
    /// 部门执行行推移快照（事件日=EcIssueDate；供 SqlSugar Select 投影）
    /// </summary>
    private sealed class EcDeptExecTrendSnapshot
    {
        /// <summary>
        /// 工厂代码
        /// </summary>
        public string PlantCode { get; set; } = string.Empty;

        /// <summary>
        /// 设变单号
        /// </summary>
        public string EcCode { get; set; } = string.Empty;

        /// <summary>
        /// 部门编码
        /// </summary>
        public string DeptCode { get; set; } = string.Empty;

        /// <summary>
        /// 事件日（发行日期）
        /// </summary>
        public DateTime EventAt { get; set; }
    }

    /// <summary>
    /// 设变推移分析构建结果
    /// </summary>
    private sealed class EcMonthlyTrendAnalysisBuilt
    {
        /// <summary>
        /// 排序后全量行
        /// </summary>
        public List<TaktEcMonthlyTrendDto> OrderedRows { get; init; } = new();

        /// <summary>
        /// 期间列顺序
        /// </summary>
        public List<string> PeriodOrder { get; init; } = new();

        /// <summary>
        /// 环比基准期间
        /// </summary>
        public string? BasePeriod { get; init; }

        /// <summary>
        /// 环比对比期间
        /// </summary>
        public string? ComparePeriod { get; init; }

        /// <summary>
        /// 上涨行数
        /// </summary>
        public int UpCount { get; init; }

        /// <summary>
        /// 下跌行数
        /// </summary>
        public int DownCount { get; init; }

        /// <summary>
        /// 持平行数
        /// </summary>
        public int FlatCount { get; init; }

        /// <summary>
        /// 无法比较行数
        /// </summary>
        public int NoneCount { get; init; }

        /// <summary>
        /// 空结果
        /// </summary>
        /// <returns>空构建结果</returns>
        public static EcMonthlyTrendAnalysisBuilt Empty() => new();
    }

    /// <summary>
    /// 月实施推移行键
    /// </summary>
    /// <param name="PlantCode">工厂代码</param>
    /// <param name="DeptCode">部门编码</param>
    private sealed record EcImplementationMonthlyTrendRowKey(string PlantCode, string DeptCode);

    /// <summary>
    /// 月实施推移行键比较器
    /// </summary>
    private sealed class EcImplementationMonthlyTrendRowKeyComparer : IEqualityComparer<EcImplementationMonthlyTrendRowKey>
    {
        /// <summary>
        /// 单例
        /// </summary>
        public static EcImplementationMonthlyTrendRowKeyComparer Instance { get; } = new();

        /// <summary>
        /// 判断两行键是否相等
        /// </summary>
        /// <param name="x">左值</param>
        /// <param name="y">右值</param>
        /// <returns>是否相等</returns>
        public bool Equals(EcImplementationMonthlyTrendRowKey? x, EcImplementationMonthlyTrendRowKey? y)
        {
            if (x is null || y is null)
            {
                return ReferenceEquals(x, y);
            }
            return string.Equals(x.PlantCode, y.PlantCode, StringComparison.OrdinalIgnoreCase)
                && string.Equals(x.DeptCode, y.DeptCode, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 计算行键哈希
        /// </summary>
        /// <param name="obj">行键</param>
        /// <returns>哈希码</returns>
        public int GetHashCode(EcImplementationMonthlyTrendRowKey obj) =>
            HashCode.Combine(obj.PlantCode.ToUpperInvariant(), obj.DeptCode.ToUpperInvariant());
    }

    /// <summary>
    /// 月实施推移快照（CompletedAt 存发行日期，兼容原桶算法）
    /// </summary>
    /// <param name="PlantCode">工厂代码</param>
    /// <param name="DeptCode">部门编码</param>
    /// <param name="CompletedAt">事件日</param>
    private sealed record EcImplementationTaskSnapshot(string PlantCode, string DeptCode, DateTime CompletedAt);

    /// <summary>
    /// 月实施推移分析构建结果
    /// </summary>
    private sealed class EcImplementationMonthlyTrendAnalysisBuilt
    {
        /// <summary>
        /// 排序后全量行
        /// </summary>
        public List<TaktEcImplementationMonthlyTrendDto> OrderedRows { get; init; } = new();

        /// <summary>
        /// 期间列顺序
        /// </summary>
        public List<string> PeriodOrder { get; init; } = new();

        /// <summary>
        /// 环比基准期间
        /// </summary>
        public string? BasePeriod { get; init; }

        /// <summary>
        /// 环比对比期间
        /// </summary>
        public string? ComparePeriod { get; init; }

        /// <summary>
        /// 上涨行数
        /// </summary>
        public int UpCount { get; init; }

        /// <summary>
        /// 下跌行数
        /// </summary>
        public int DownCount { get; init; }

        /// <summary>
        /// 持平行数
        /// </summary>
        public int FlatCount { get; init; }

        /// <summary>
        /// 无法比较行数
        /// </summary>
        public int NoneCount { get; init; }

        /// <summary>
        /// 空结果
        /// </summary>
        /// <returns>空构建结果</returns>
        public static EcImplementationMonthlyTrendAnalysisBuilt Empty() => new();
    }
}
