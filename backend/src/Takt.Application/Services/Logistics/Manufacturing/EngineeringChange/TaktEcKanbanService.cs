// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcKanbanService.cs
// 创建时间：2026-06-22
// 创建人：Takt365(Cursor AI)
// 功能描述：设变看板应用服务实现
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.EngineeringChange;
using Takt.Domain.Entities;
using Takt.Domain.Entities.Logistics.Manufacturing.EngineeringChange;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Constants;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Services.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// 设变看板应用服务
/// </summary>
public class TaktEcKanbanService : TaktServiceBase, ITaktEcKanbanService
{
    /// <summary>
    /// 每个部门最多带回的执行行。查询停在这个上限，不随明细行数增长
    /// </summary>
    private const int KanbanDeptLineCap = 300;

    private readonly ITaktCompanyRepository<TaktEcTe> _ecTeRepository;
    private readonly ISqlSugarClient _db;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="ecTeRepository">设变技术课主表仓储</param>
    /// <param name="db">SqlSugar 客户端</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktEcKanbanService(
        ITaktCompanyRepository<TaktEcTe> ecTeRepository,
        ISqlSugarClient db,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _ecTeRepository = ecTeRepository;
        _db = db;
    }

    /// <summary>
    /// 获取设变看板列表（分页）。SqlSugar 执行表 InnerJoin 主表，CountAsync + Skip/Take；仅页内主表 BuildRows
    /// </summary>
    /// <param name="queryDto">查询 DTO（PageIndex/PageSize/PanelKey + 录入起止）</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktEcKanbanDto>> GetEcKanbanListAsync(TaktEcKanbanQueryDto queryDto)
    {
        EnsureThreeLayerContext();
        ArgumentNullException.ThrowIfNull(queryDto);
        var pageIndex = TaktPagedClamp.NormalizePageIndex(queryDto.PageIndex);
        var pageSize = TaktPagedClamp.NormalizePageSize(queryDto.PageSize);
        var panelKey = NormalizeKanbanPanelKey(queryDto.PanelKey);
        if (!HasKanbanListScope(queryDto))
        {
            return TaktPagedResult<TaktEcKanbanDto>.Create([], 0, pageIndex, pageSize);
        }
        // 与敏感词/系统属性一致：谓词 → Count → Skip/Take → 本页键 1:1 映射；禁止 BuildRows 后再内存过滤丢行
        var skip = TaktPagedClamp.ComputeSkip(pageIndex, pageSize);
        var (pageKeys, total) = await QueryKanbanDisplayPageAsync(queryDto, panelKey, skip, pageSize);
        if (pageKeys.Count == 0)
        {
            return TaktPagedResult<TaktEcKanbanDto>.Create([], total, pageIndex, pageSize);
        }
        var page = panelKey is "pur" or "iqc" or "mc" or "mtl"
            ? await MapDeptPanelPageByExecIdsAsync(pageKeys, panelKey)
            : await MapProductionPanelPageByExecIdsAsync(pageKeys);
        FillIdentityFromPcLines(page);
        return TaktPagedResult<TaktEcKanbanDto>.Create(page, total, pageIndex, pageSize);
    }

    /// <summary>
    /// 列表是否具备查询范围（须录入起止）
    /// </summary>
    /// <param name="queryDto">查询</param>
    /// <returns>可查则为 true</returns>
    private static bool HasKanbanListScope(TaktEcKanbanQueryDto queryDto)
    {
        return queryDto.EcEntryDateStart.HasValue && queryDto.EcEntryDateEnd.HasValue;
    }

    /// <summary>
    /// 看板列表页签键规范化
    /// </summary>
    /// <param name="panelKey">原始页签</param>
    /// <returns>production / pur / iqc / mc / mtl</returns>
    private static string NormalizeKanbanPanelKey(string? panelKey)
    {
        var key = (panelKey ?? string.Empty).Trim().ToLowerInvariant();
        return key switch
        {
            "pur" or "iqc" or "mc" or "mtl" => key,
            _ => "production",
        };
    }

    /// <summary>
    /// Join 分页行（执行行主键 + 主表；须 set，供 SqlSugar Select 投影）
    /// </summary>
    private sealed class KanbanJoinPageRow
    {
        /// <summary>主表 Id</summary>
        public long MasterId { get; set; }
        /// <summary>设变单号</summary>
        public string EcCode { get; set; } = string.Empty;
        /// <summary>执行行主键</summary>
        public long ExecId { get; set; }
        /// <summary>执行行号</summary>
        public int LineNumber { get; set; }
        /// <summary>录入日期（排序用；与列表筛选期间一致）</summary>
        public DateTime? EcEntryDate { get; set; }
        /// <summary>发行日期（次排序）</summary>
        public DateTime? EcIssueDate { get; set; }
    }

    /// <summary>
    /// 执行表 InnerJoin 主表后 Count + Skip/Take（对齐 TaktEcStatService：直接 Join，禁止嵌套 masters 子查询 / ntext CAST）
    /// </summary>
    /// <param name="queryDto">查询</param>
    /// <param name="panelKey">页签</param>
    /// <param name="skip">跳过</param>
    /// <param name="take">本页条数</param>
    /// <returns>本页键与总行数</returns>
    private async Task<(List<KanbanJoinPageRow> Rows, int Total)> QueryKanbanDisplayPageAsync(
        TaktEcKanbanQueryDto queryDto,
        string panelKey,
        int skip,
        int take)
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        return panelKey switch
        {
            "pur" => await QueryPurDisplayPageAsync(queryDto, planned, skip, take),
            "iqc" => await QueryIqcDisplayPageAsync(queryDto, planned, skip, take),
            "mc" => await QueryMcDisplayPageAsync(queryDto, planned, skip, take),
            "mtl" => await QueryMtlDisplayPageAsync(queryDto, planned, skip, take),
            _ => await QueryPcDisplayPageAsync(queryDto, planned, skip, take),
        };
    }

    /// <summary>
    /// 生管脊柱 Join 分页（本表 ExecContent 排除 EOL/HALB/ROH，禁止查明细）
    /// </summary>
    private Task<(List<KanbanJoinPageRow> Rows, int Total)> QueryPcDisplayPageAsync(
        TaktEcKanbanQueryDto queryDto, string planned, int skip, int take)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        // Join 首别名必须为 x（与 ReadKanbanJoinPageAsync OrderBy / TaktEcStatService 一致）
        var query = _db.Queryable<TaktEcPc>()
            .InnerJoin<TaktEcTe>((x, te) =>
                x.TenantCode == te.TenantCode
                && x.CompanyCode == te.CompanyCode
                && x.PlantCode == te.PlantCode
                && x.EcCode == te.EcCode)
            .Where((x, te) =>
                x.TenantCode == tenant
                && x.CompanyCode == company
                && x.IsDeleted == 0
                && x.IsObsolete == 0
                && te.IsDeleted == 0)
            .Where((x, te) =>
                x.DiscontinuedStatus == null
                || x.DiscontinuedStatus == ""
                || x.DiscontinuedStatus == planned);
        query = ApplyKanbanExecContentExclude(query);
        query = ApplyKanbanTeFilters(query, queryDto);
        return ReadKanbanJoinPageAsync(query, skip, take);
    }

    /// <summary>采购 Join 分页</summary>
    private Task<(List<KanbanJoinPageRow> Rows, int Total)> QueryPurDisplayPageAsync(
        TaktEcKanbanQueryDto queryDto, string planned, int skip, int take)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var query = _db.Queryable<TaktEcPur>()
            .InnerJoin<TaktEcTe>((x, te) =>
                x.TenantCode == te.TenantCode
                && x.CompanyCode == te.CompanyCode
                && x.PlantCode == te.PlantCode
                && x.EcCode == te.EcCode)
            .Where((x, te) =>
                x.TenantCode == tenant
                && x.CompanyCode == company
                && x.IsDeleted == 0
                && x.IsObsolete == 0
                && te.IsDeleted == 0)
            .Where((x, te) =>
                x.DiscontinuedStatus == null
                || x.DiscontinuedStatus == ""
                || x.DiscontinuedStatus == planned);
        query = ApplyKanbanExecContentExclude(query);
        query = ApplyKanbanTeFilters(query, queryDto);
        return ReadKanbanJoinPageAsync(query, skip, take);
    }

    /// <summary>受检 Join 分页</summary>
    private Task<(List<KanbanJoinPageRow> Rows, int Total)> QueryIqcDisplayPageAsync(
        TaktEcKanbanQueryDto queryDto, string planned, int skip, int take)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var query = _db.Queryable<TaktEcIqc>()
            .InnerJoin<TaktEcTe>((x, te) =>
                x.TenantCode == te.TenantCode
                && x.CompanyCode == te.CompanyCode
                && x.PlantCode == te.PlantCode
                && x.EcCode == te.EcCode)
            .Where((x, te) =>
                x.TenantCode == tenant
                && x.CompanyCode == company
                && x.IsDeleted == 0
                && x.IsObsolete == 0
                && te.IsDeleted == 0)
            .Where((x, te) =>
                x.DiscontinuedStatus == null
                || x.DiscontinuedStatus == ""
                || x.DiscontinuedStatus == planned);
        query = ApplyKanbanExecContentExclude(query);
        query = ApplyKanbanTeFilters(query, queryDto);
        return ReadKanbanJoinPageAsync(query, skip, take);
    }

    /// <summary>部管 Join 分页</summary>
    private Task<(List<KanbanJoinPageRow> Rows, int Total)> QueryMcDisplayPageAsync(
        TaktEcKanbanQueryDto queryDto, string planned, int skip, int take)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var query = _db.Queryable<TaktEcMc>()
            .InnerJoin<TaktEcTe>((x, te) =>
                x.TenantCode == te.TenantCode
                && x.CompanyCode == te.CompanyCode
                && x.PlantCode == te.PlantCode
                && x.EcCode == te.EcCode)
            .Where((x, te) =>
                x.TenantCode == tenant
                && x.CompanyCode == company
                && x.IsDeleted == 0
                && x.IsObsolete == 0
                && te.IsDeleted == 0)
            .Where((x, te) =>
                x.DiscontinuedStatus == null
                || x.DiscontinuedStatus == ""
                || x.DiscontinuedStatus == planned);
        query = ApplyKanbanExecContentExclude(query);
        query = ApplyKanbanTeFilters(query, queryDto);
        return ReadKanbanJoinPageAsync(query, skip, take);
    }

    /// <summary>物料 Join 分页</summary>
    private Task<(List<KanbanJoinPageRow> Rows, int Total)> QueryMtlDisplayPageAsync(
        TaktEcKanbanQueryDto queryDto, string planned, int skip, int take)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var query = _db.Queryable<TaktEcMtl>()
            .InnerJoin<TaktEcTe>((x, te) =>
                x.TenantCode == te.TenantCode
                && x.CompanyCode == te.CompanyCode
                && x.PlantCode == te.PlantCode
                && x.EcCode == te.EcCode)
            .Where((x, te) =>
                x.TenantCode == tenant
                && x.CompanyCode == company
                && x.IsDeleted == 0
                && x.IsObsolete == 0
                && te.IsDeleted == 0)
            .Where((x, te) =>
                x.DiscontinuedStatus == null
                || x.DiscontinuedStatus == ""
                || x.DiscontinuedStatus == planned);
        query = ApplyKanbanExecContentExclude(query);
        query = ApplyKanbanTeFilters(query, queryDto);
        return ReadKanbanJoinPageAsync(query, skip, take);
    }

    /// <summary>
    /// Join 上排除 ExecContent 含 EOL / HALB/ROH（本表 nvarchar，禁止查明细）
    /// </summary>
    /// <typeparam name="TExec">执行实体</typeparam>
    /// <param name="query">已 Join 查询</param>
    /// <returns>叠加后查询</returns>
    private static ISugarQueryable<TExec, TaktEcTe> ApplyKanbanExecContentExclude<TExec>(
        ISugarQueryable<TExec, TaktEcTe> query)
        where TExec : class, ITaktEcDeptExecEntity, new()
    {
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return query.Where((x, te) =>
            x.ExecContent == null
            || x.ExecContent == ""
            || (!x.ExecContent.Contains(eol)
                && !x.ExecContent.Contains(halbRoh)
                && !x.ExecContent.Contains("HALB")
                && !x.ExecContent.Contains("ROH")));
    }

    /// <summary>
    /// 叠加看板主表筛选（录入期间/关键字/实施范围等；与 ListExpression 同源，作用在 Join 的 te）
    /// </summary>
    /// <typeparam name="TExec">执行实体</typeparam>
    /// <param name="query">已 Join 查询</param>
    /// <param name="queryDto">查询</param>
    /// <returns>叠加后查询</returns>
    private static ISugarQueryable<TExec, TaktEcTe> ApplyKanbanTeFilters<TExec>(
        ISugarQueryable<TExec, TaktEcTe> query,
        TaktEcKanbanQueryDto queryDto)
        where TExec : class, new()
    {
        var allDestination = TaktEcScopeConstants.AllDestination;
        var materialControl = TaktEcScopeConstants.MaterialControl;
        query = query.Where((x, te) =>
            te.EcImplScope == allDestination || te.EcImplScope == materialControl);
        if (queryDto.EcEntryDateStart.HasValue)
        {
            var start = queryDto.EcEntryDateStart.Value.Date;
            query = query.Where((x, te) => te.EcEntryDate >= start);
        }
        if (queryDto.EcEntryDateEnd.HasValue)
        {
            var endExclusive = queryDto.EcEntryDateEnd.Value.Date.AddDays(1);
            query = query.Where((x, te) => te.EcEntryDate < endExclusive);
        }
        if (!string.IsNullOrWhiteSpace(queryDto.EcCode))
        {
            var ecCode = queryDto.EcCode;
            query = query.Where((x, te) => te.EcCode != null && te.EcCode.Contains(ecCode));
        }
        if (!string.IsNullOrWhiteSpace(queryDto.KeyWords))
        {
            var keywords = queryDto.KeyWords;
            query = query.Where((x, te) =>
                (te.EcCode != null && te.EcCode.Contains(keywords))
                || (te.EcTitle != null && te.EcTitle.Contains(keywords))
                || (te.EcLeader != null && te.EcLeader.Contains(keywords)));
        }
        if (queryDto.ChangeStatus.HasValue)
        {
            var changeStatus = queryDto.ChangeStatus.Value;
            query = query.Where((x, te) => te.ChangeStatus == changeStatus);
        }
        if (queryDto.EcStatus.HasValue)
        {
            var ecStatus = queryDto.EcStatus.Value;
            query = query.Where((x, te) => te.EcStatus == ecStatus);
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CultureCode))
        {
            var cultureCode = queryDto.CultureCode;
            query = query.Where((x, te) => te.CultureCode != null && te.CultureCode.Contains(cultureCode));
        }
        return query;
    }

    /// <summary>
    /// Join 查询统一 Count + 本页 Id + 投影（对齐 TaktEcStatService.ReadPageAsync；禁止 MergeTable / Select 后按投影属性 OrderBy）
    /// </summary>
    /// <typeparam name="TExec">执行实体</typeparam>
    /// <param name="query">已过滤 Join</param>
    /// <param name="skip">跳过</param>
    /// <param name="take">本页</param>
    /// <returns>本页与总数</returns>
    private static async Task<(List<KanbanJoinPageRow> Rows, int Total)> ReadKanbanJoinPageAsync<TExec>(
        ISugarQueryable<TExec, TaktEcTe> query,
        int skip,
        int take)
        where TExec : class, ITaktEcDeptExecEntity, new()
    {
        var total = await query.CountAsync();
        if (take <= 0 || total == 0 || skip >= total)
        {
            return ([], total);
        }
        // Join 上不能 Select 后再按投影属性 OrderBy（无效列名）；也不能 Skip 后再 Select。先取本页 ExecId，再投影。
        var pageIds = await query
            .OrderBy((x, te) => te.EcEntryDate, OrderByType.Desc)
            .OrderBy((x, te) => te.EcIssueDate, OrderByType.Desc)
            .OrderBy((x, te) => te.EcCode, OrderByType.Asc)
            .OrderBy((x, te) => x.LineNumber, OrderByType.Asc)
            .OrderBy((x, te) => x.Id, OrderByType.Asc)
            .Select((x, te) => x.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
        if (pageIds.Count == 0)
        {
            return ([], total);
        }
        var rows = await query
            .Where((x, te) => pageIds.Contains(x.Id))
            .Select((x, te) => new KanbanJoinPageRow
            {
                MasterId = te.Id,
                EcCode = te.EcCode ?? string.Empty,
                ExecId = x.Id,
                LineNumber = x.LineNumber,
                EcEntryDate = te.EcEntryDate,
                EcIssueDate = te.EcIssueDate,
            })
            .ToListAsync();
        var orderIndex = pageIds
            .Select((id, index) => (id, index))
            .ToDictionary(t => t.id, t => t.index);
        rows = rows
            .OrderBy(row => orderIndex.GetValueOrDefault(row.ExecId, int.MaxValue))
            .ToList();
        return (rows, total);
    }

    /// <summary>
    /// 采购/受检/部管/物料页：按本页 ExecId 拉行并 1:1 映射（对齐 GetVocabularyListAsync；禁止再按 FERT 根组丢行）
    /// </summary>
    /// <param name="pageKeys">本页 Join 键</param>
    /// <param name="panelKey">页签</param>
    /// <returns>与 pageKeys 同序同长的 DTO</returns>
    private async Task<List<TaktEcKanbanDto>> MapDeptPanelPageByExecIdsAsync(
        IReadOnlyList<KanbanJoinPageRow> pageKeys,
        string panelKey)
    {
        var masterIds = pageKeys.Select(x => x.MasterId).Where(x => x > 0).Distinct().ToList();
        var codes = pageKeys.Select(x => x.EcCode).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var execIds = pageKeys.Select(x => x.ExecId).Where(x => x > 0).Distinct().ToList();
        List<TaktEcTe> masters;
        if (masterIds.Count > 0 && codes.Count > 0)
        {
            masters = await _db.Queryable<TaktEcTe>()
                .Where(x => masterIds.Contains(x.Id) || codes.Contains(x.EcCode!))
                .ToListAsync();
        }
        else if (masterIds.Count > 0)
        {
            masters = await _db.Queryable<TaktEcTe>()
                .Where(x => masterIds.Contains(x.Id))
                .ToListAsync();
        }
        else if (codes.Count > 0)
        {
            masters = await _db.Queryable<TaktEcTe>()
                .Where(x => codes.Contains(x.EcCode!))
                .ToListAsync();
        }
        else
        {
            masters = [];
        }
        var teById = masters.ToDictionary(x => x.Id);
        var teByCode = masters
            .Where(x => !string.IsNullOrWhiteSpace(x.EcCode))
            .GroupBy(x => x.EcCode!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        return panelKey switch
        {
            "pur" => MapPurPage(pageKeys, teById, teByCode, await QueryPurFullByIdsAsync(execIds)),
            "iqc" => MapIqcPage(pageKeys, teById, teByCode, await QueryIqcFullByIdsAsync(execIds)),
            "mc" => MapMcPage(pageKeys, teById, teByCode, await QueryMcFullByIdsAsync(execIds)),
            _ => MapMtlPage(pageKeys, teById, teByCode, await QueryMtlFullByIdsAsync(execIds)),
        };
    }

    /// <summary>
    /// 按 MasterId / EcCode 解析主表（禁止因投影字段错位丢行）
    /// </summary>
    private static TaktEcTe? ResolveTeForPageKey(
        KanbanJoinPageRow key,
        IReadOnlyDictionary<long, TaktEcTe> teById,
        IReadOnlyDictionary<string, TaktEcTe> teByCode)
    {
        if (key.MasterId > 0 && teById.TryGetValue(key.MasterId, out var byId))
        {
            return byId;
        }
        if (!string.IsNullOrWhiteSpace(key.EcCode) && teByCode.TryGetValue(key.EcCode, out var byCode))
        {
            return byCode;
        }
        return null;
    }

    /// <summary>
    /// 生管脊柱页：本页 PC ExecId 1:1 映射并对齐制一/制二/品管/制技（不做脊柱 FERT 二次丢弃）
    /// </summary>
    /// <param name="pageKeys">本页 Join 键</param>
    /// <returns>与 pageKeys 同序同长的 DTO</returns>
    private async Task<List<TaktEcKanbanDto>> MapProductionPanelPageByExecIdsAsync(
        IReadOnlyList<KanbanJoinPageRow> pageKeys)
    {
        var masterIds = pageKeys.Select(x => x.MasterId).Distinct().ToList();
        var execIds = pageKeys.Select(x => x.ExecId).Distinct().ToList();
        var codes = pageKeys.Select(x => x.EcCode).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var masters = await _db.Queryable<TaktEcTe>()
            .Where(x => masterIds.Contains(x.Id))
            .ToListAsync();
        var teById = masters.ToDictionary(x => x.Id);
        var detailsByCode = await LoadKanbanDetailsByCodeAsync(codes);
        var pcById = (await QueryPcRawsByIdsAsync(execIds)).ToDictionary(x => x.Id);
        var mfg2ByCode = GroupExec(await QueryMfg2RawsAsync(codes, _db));
        var mfg1ByCode = GroupExec(await QueryMfg1RawsAsync(codes, _db));
        var qcByCode = GroupExec(await QueryQcRawsAsync(codes, _db));
        var meByCode = GroupExec(await QueryMeRawsAsync(codes, _db));
        var page = new List<TaktEcKanbanDto>(pageKeys.Count);
        foreach (var key in pageKeys)
        {
            if (!teById.TryGetValue(key.MasterId, out var master) || !pcById.TryGetValue(key.ExecId, out var pc))
            {
                continue;
            }
            detailsByCode.TryGetValue(key.EcCode ?? string.Empty, out var details);
            details ??= [];
            page.Add(MapProductionOneRow(
                master,
                pc,
                details,
                Lookup(mfg2ByCode, key.EcCode),
                Lookup(mfg1ByCode, key.EcCode),
                Lookup(qcByCode, key.EcCode),
                Lookup(meByCode, key.EcCode)));
        }
        return page;
    }

    /// <summary>
    /// 单条生管执行行 → 看板生产页签 DTO（强制纳入本页键，禁止 IsKanbanPcSpineRow 丢弃）
    /// </summary>
    private static TaktEcKanbanDto MapProductionOneRow(
        TaktEcTe master,
        KanbanExecRaw pc,
        IReadOnlyList<TaktEcDetail> details,
        IReadOnlyList<KanbanExecRaw> mfg2s,
        IReadOnlyList<KanbanExecRaw> mfg1s,
        IReadOnlyList<KanbanExecRaw> qcs,
        IReadOnlyList<KanbanExecRaw> mes)
    {
        var scope = master.EcControlScope;
        var pcDetails = DetailsForPcRow(details, pc, scope);
        var mfg2Index = IndexByGrain(mfg2s);
        var mfg1Index = IndexByGrain(mfg1s);
        var qcIndex = IndexByGrain(qcs);
        var meIndex = IndexByGrain(mes);
        var pcLine = ToPcDeptLine(pc);
        var mfg2Line = PickDirect(pcDetails, TaktEcDeptCodes.Mfg2, scope, mfg2Index, mfg2s, 0);
        var mfg1Line = PickDirect(pcDetails, TaktEcDeptCodes.Mfg1, scope, mfg1Index, mfg1s, 0);
        var qcLine = PickDirect(pcDetails, TaktEcDeptCodes.Qc, scope, qcIndex, qcs, 0);
        var meLine = AggregateDeptForPc(pc, pcDetails, TaktEcDeptCodes.Me, scope, mes, meIndex);
        return new TaktEcKanbanDto
        {
            EcTeId = master.Id,
            EcIssueDate = master.EcIssueDate,
            EcLeader = master.EcLeader ?? string.Empty,
            EcCode = master.EcCode ?? string.Empty,
            EcEntryDate = master.EcEntryDate,
            PcLines = [pcLine],
            Mfg2Lines = [mfg2Line],
            Mfg1Lines = [mfg1Line],
            QcLines = [qcLine],
            MeLines = [meLine],
            PcImplemented = [pcLine.IsImplemented],
            Mfg2Implemented = [mfg2Line.IsImplemented],
            Mfg1Implemented = [mfg1Line.IsImplemented],
            QcImplemented = [qcLine.IsImplemented],
            MeImplemented = [meLine.IsImplemented],
        };
    }

    /// <summary>采购本页 1:1</summary>
    private static List<TaktEcKanbanDto> MapPurPage(
        IReadOnlyList<KanbanJoinPageRow> pageKeys,
        IReadOnlyDictionary<long, TaktEcTe> teById,
        IReadOnlyDictionary<string, TaktEcTe> teByCode,
        IReadOnlyList<KanbanPurFullRaw> rows)
    {
        var byId = rows.ToDictionary(x => x.Id);
        var page = new List<TaktEcKanbanDto>(pageKeys.Count);
        foreach (var key in pageKeys)
        {
            var te = ResolveTeForPageKey(key, teById, teByCode);
            if (te == null || !byId.TryGetValue(key.ExecId, out var raw))
            {
                continue;
            }
            var detail = ToPurDetailLine(raw);
            var line = ToAsStoredDeptLine(FlattenPurFullToExecOne(raw));
            page.Add(new TaktEcKanbanDto
            {
                EcTeId = te.Id,
                EcIssueDate = te.EcIssueDate,
                EcLeader = te.EcLeader ?? string.Empty,
                EcCode = te.EcCode ?? string.Empty,
                EcEntryDate = te.EcEntryDate,
                PurDetailLines = [detail],
                PurLines = [line],
                PurImplemented = [detail.IsImplemented == 1 ? 1 : 0],
            });
        }
        return page;
    }

    /// <summary>受检本页 1:1</summary>
    private static List<TaktEcKanbanDto> MapIqcPage(
        IReadOnlyList<KanbanJoinPageRow> pageKeys,
        IReadOnlyDictionary<long, TaktEcTe> teById,
        IReadOnlyDictionary<string, TaktEcTe> teByCode,
        IReadOnlyList<KanbanIqcFullRaw> rows)
    {
        var byId = rows.ToDictionary(x => x.Id);
        var page = new List<TaktEcKanbanDto>(pageKeys.Count);
        foreach (var key in pageKeys)
        {
            var te = ResolveTeForPageKey(key, teById, teByCode);
            if (te == null || !byId.TryGetValue(key.ExecId, out var raw))
            {
                continue;
            }
            var detail = ToIqcDetailLine(raw);
            var line = ToAsStoredDeptLine(FlattenIqcFullToExecOne(raw));
            page.Add(new TaktEcKanbanDto
            {
                EcTeId = te.Id,
                EcIssueDate = te.EcIssueDate,
                EcLeader = te.EcLeader ?? string.Empty,
                EcCode = te.EcCode ?? string.Empty,
                EcEntryDate = te.EcEntryDate,
                IqcDetailLines = [detail],
                IqcLines = [line],
                IqcImplemented = [detail.IsImplemented == 1 ? 1 : 0],
            });
        }
        return page;
    }

    /// <summary>部管本页 1:1</summary>
    private static List<TaktEcKanbanDto> MapMcPage(
        IReadOnlyList<KanbanJoinPageRow> pageKeys,
        IReadOnlyDictionary<long, TaktEcTe> teById,
        IReadOnlyDictionary<string, TaktEcTe> teByCode,
        IReadOnlyList<KanbanMcFullRaw> rows)
    {
        var byId = rows.ToDictionary(x => x.Id);
        var page = new List<TaktEcKanbanDto>(pageKeys.Count);
        foreach (var key in pageKeys)
        {
            var te = ResolveTeForPageKey(key, teById, teByCode);
            if (te == null || !byId.TryGetValue(key.ExecId, out var raw))
            {
                continue;
            }
            var detail = ToMcDetailLine(raw);
            var line = ToAsStoredDeptLine(FlattenMcFullToExecOne(raw));
            page.Add(new TaktEcKanbanDto
            {
                EcTeId = te.Id,
                EcIssueDate = te.EcIssueDate,
                EcLeader = te.EcLeader ?? string.Empty,
                EcCode = te.EcCode ?? string.Empty,
                EcEntryDate = te.EcEntryDate,
                McDetailLines = [detail],
                McLines = [line],
                McImplemented = [detail.IsImplemented == 1 ? 1 : 0],
            });
        }
        return page;
    }

    /// <summary>物料本页 1:1</summary>
    private static List<TaktEcKanbanDto> MapMtlPage(
        IReadOnlyList<KanbanJoinPageRow> pageKeys,
        IReadOnlyDictionary<long, TaktEcTe> teById,
        IReadOnlyDictionary<string, TaktEcTe> teByCode,
        IReadOnlyList<KanbanMtlFullRaw> rows)
    {
        var byId = rows.ToDictionary(x => x.Id);
        var page = new List<TaktEcKanbanDto>(pageKeys.Count);
        foreach (var key in pageKeys)
        {
            var te = ResolveTeForPageKey(key, teById, teByCode);
            if (te == null || !byId.TryGetValue(key.ExecId, out var raw))
            {
                continue;
            }
            var detail = ToMtlDetailLine(raw);
            var line = ToAsStoredDeptLine(FlattenMtlFullToExecOne(raw));
            page.Add(new TaktEcKanbanDto
            {
                EcTeId = te.Id,
                EcIssueDate = te.EcIssueDate,
                EcLeader = te.EcLeader ?? string.Empty,
                EcCode = te.EcCode ?? string.Empty,
                EcEntryDate = te.EcEntryDate,
                MtlDetailLines = [detail],
                MtlLines = [line],
                MtlImplemented = [detail.IsImplemented == 1 ? 1 : 0],
            });
        }
        return page;
    }

    /// <summary>采购完整行 → 单条 ExecRaw</summary>
    private static KanbanExecRaw FlattenPurFullToExecOne(KanbanPurFullRaw x) => new()
    {
        Id = x.Id,
        EcCode = x.EcCode,
        EcGrainKey = x.EcGrainKey,
        EcModelCodeGroup = x.EcModelCodeGroup,
        EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
        LineNumber = x.LineNumber,
        IsImplemented = x.IsImplemented,
        StageDate = x.InboundDate,
        ProdBatch = string.Empty,
        DiscontinuedStatus = x.DiscontinuedStatus,
        ExecContent = x.ExecContent,
    };

    /// <summary>受检完整行 → 单条 ExecRaw</summary>
    private static KanbanExecRaw FlattenIqcFullToExecOne(KanbanIqcFullRaw x) => new()
    {
        Id = x.Id,
        EcCode = x.EcCode,
        EcGrainKey = x.EcGrainKey,
        EcModelCodeGroup = x.EcModelCodeGroup,
        EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
        LineNumber = x.LineNumber,
        IsImplemented = x.IsImplemented,
        StageDate = x.InspectionDate,
        ProdBatch = null,
        DiscontinuedStatus = x.DiscontinuedStatus,
        ExecContent = x.ExecContent,
    };

    /// <summary>部管完整行 → 单条 ExecRaw</summary>
    private static KanbanExecRaw FlattenMcFullToExecOne(KanbanMcFullRaw x) => new()
    {
        Id = x.Id,
        EcCode = x.EcCode,
        EcGrainKey = x.EcGrainKey,
        EcModelCodeGroup = x.EcModelCodeGroup,
        EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
        LineNumber = x.LineNumber,
        IsImplemented = x.IsImplemented,
        StageDate = x.OutboundDate,
        ProdBatch = x.OutboundBatch,
        DiscontinuedStatus = x.DiscontinuedStatus,
        ExecContent = x.ExecContent,
    };

    /// <summary>物料完整行 → 单条 ExecRaw</summary>
    private static KanbanExecRaw FlattenMtlFullToExecOne(KanbanMtlFullRaw x) => new()
    {
        Id = x.Id,
        EcCode = x.EcCode,
        EcGrainKey = x.EcGrainKey,
        EcModelCodeGroup = x.EcModelCodeGroup,
        EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
        LineNumber = x.LineNumber,
        IsImplemented = x.IsImplemented,
        StageDate = x.OutboundDate,
        ProdBatch = x.OutboundBatch,
        DiscontinuedStatus = x.DiscontinuedStatus,
        ExecContent = x.ExecContent,
    };

    /// <summary>采购完整行 → DTO（无二次 FERT 过滤）</summary>
    private static TaktEcKanbanPurLineDto ToPurDetailLine(KanbanPurFullRaw x) => new()
    {
        EcPurId = x.Id,
        LineNumber = x.LineNumber,
        DiscontinuedStatus = x.DiscontinuedStatus,
        EcCode = x.EcCode,
        EcModelCodeGroup = x.EcModelCodeGroup,
        EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
        EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup,
        EcNewPurchaseType = x.EcNewPurchaseType,
        IsImplemented = x.IsImplemented,
        ExecContent = x.ExecContent,
        EcOldPartBalance = x.EcOldPartBalance,
        InboundDate = x.InboundDate,
        DeptCode = x.DeptCode,
        DeptName = x.DeptName,
        EcImplScope = x.EcImplScope,
        EcControlScope = x.EcControlScope,
        EcGrainKey = x.EcGrainKey,
        IsObsolete = x.IsObsolete,
    };

    /// <summary>受检完整行 → DTO（无二次 FERT 过滤）</summary>
    private static TaktEcKanbanIqcLineDto ToIqcDetailLine(KanbanIqcFullRaw x) => new()
    {
        EcIqcId = x.Id,
        LineNumber = x.LineNumber,
        DiscontinuedStatus = x.DiscontinuedStatus,
        EcCode = x.EcCode,
        EcModelCodeGroup = x.EcModelCodeGroup,
        EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup,
        EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
        EcNewRequiresInspection = x.EcNewRequiresInspection,
        IsImplemented = x.IsImplemented,
        ExecContent = x.ExecContent,
        InspectionDate = x.InspectionDate,
        DeptCode = x.DeptCode,
        DeptName = x.DeptName,
        EcImplScope = x.EcImplScope,
        EcControlScope = x.EcControlScope,
        EcGrainKey = x.EcGrainKey,
        IsObsolete = x.IsObsolete,
    };

    /// <summary>部管完整行 → DTO（无二次 FERT 过滤）</summary>
    private static TaktEcKanbanMcLineDto ToMcDetailLine(KanbanMcFullRaw x) => new()
    {
        EcMcId = x.Id,
        LineNumber = x.LineNumber,
        EcCode = x.EcCode,
        DiscontinuedStatus = x.DiscontinuedStatus,
        EcModelCodeGroup = x.EcModelCodeGroup,
        EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
        EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup,
        EcNewPurchaseType = x.EcNewPurchaseType,
        EcNewWarehouse = x.EcNewWarehouse,
        IsImplemented = x.IsImplemented,
        ScheduledDate = x.ScheduledDate,
        ScheduledBatch = x.ScheduledBatch,
        ExecContent = x.ExecContent,
        OutboundBatch = x.OutboundBatch,
        OutboundDate = x.OutboundDate,
        DeptCode = x.DeptCode,
        DeptName = x.DeptName,
        EcImplScope = x.EcImplScope,
        EcControlScope = x.EcControlScope,
        EcGrainKey = x.EcGrainKey,
        IsObsolete = x.IsObsolete,
    };

    /// <summary>物料完整行 → DTO（无二次 FERT 过滤）</summary>
    private static TaktEcKanbanMtlLineDto ToMtlDetailLine(KanbanMtlFullRaw x) => new()
    {
        EcMtlId = x.Id,
        LineNumber = x.LineNumber,
        EcCode = x.EcCode,
        DiscontinuedStatus = x.DiscontinuedStatus,
        EcModelCodeGroup = x.EcModelCodeGroup,
        EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
        EcParentMaterialCode = x.EcParentMaterialCode,
        EcParentMaterialDescription = x.EcParentMaterialDescription,
        EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup,
        EcNewPurchaseType = x.EcNewPurchaseType,
        EcNewWarehouse = x.EcNewWarehouse,
        IsImplemented = x.IsImplemented,
        ScheduledDate = x.ScheduledDate,
        ScheduledBatch = x.ScheduledBatch,
        ExecContent = x.ExecContent,
        OutboundBatch = x.OutboundBatch,
        OutboundDate = x.OutboundDate,
        DeptCode = x.DeptCode,
        DeptName = x.DeptName,
        EcImplScope = x.EcImplScope,
        EcControlScope = x.EcControlScope,
        EcGrainKey = x.EcGrainKey,
        IsObsolete = x.IsObsolete,
    };

    /// <summary>
    /// 按设变号批量加载明细（投影列，供脊柱/部门过滤）
    /// </summary>
    /// <param name="codes">设变单号</param>
    /// <returns>设变号 → 明细</returns>
    private async Task<Dictionary<string, IReadOnlyList<TaktEcDetail>>> LoadKanbanDetailsByCodeAsync(
        IReadOnlyList<string> codes)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var details = await _db.Queryable<TaktEcDetail>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .Select(x => new TaktEcDetail
            {
                EcCode = x.EcCode,
                EcModelCode = x.EcModelCode,
                EcRootMaterialCode = x.EcRootMaterialCode,
                EcNewMaterialCode = x.EcNewMaterialCode,
                EcNewPurchaseType = x.EcNewPurchaseType,
                EcNewRequiresInspection = x.EcNewRequiresInspection,
                EcRootMaterialType = x.EcRootMaterialType,
                DiscontinuedStatus = x.DiscontinuedStatus,
                EcImplScope = x.EcImplScope,
            })
            .ToListAsync();
        return details
            .GroupBy(x => x.EcCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<TaktEcDetail>)g.ToList(), StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 根据设变主表 ID 获取看板行
    /// </summary>
    /// <param name="ecTeId">设变主表 ID</param>
    /// <returns>看板 DTO</returns>
    public async Task<TaktEcKanbanDto?> GetEcKanbanByEcIdAsync(long ecTeId)
    {
        EnsureThreeLayerContext();
        var ec = await _ecTeRepository.GetByIdAsync(ecTeId);
        if (ec == null || ec.TenantCode != CurrentTenantCode || ec.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var rows = await BuildRowsAsync([ec]);
        var row = rows.FirstOrDefault();
        if (row != null)
        {
            FillIdentityFromPcLines([row]);
        }
        return row;
    }

    /// <summary>
    /// 导出设变看板
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportEcKanbanAsync(
        TaktEcKanbanQueryDto? query = null,
        string? sheetName = null,
        string? fileName = null)
    {
        EnsureThreeLayerContext();
        var masters = await _ecTeRepository.GetListAsync(ListExpression(query ?? new TaktEcKanbanQueryDto()));
        var rows = await BuildRowsAsync(masters);
        rows = rows
            .OrderByDescending(x => x.EcIssueDate)
            .ThenBy(x => x.EcCode, StringComparer.Ordinal)
            .ToList();
        FillIdentityFromPcLines(rows);
        return await TaktExcelHelper.ExportAsync(
            rows.SelectMany(ExpandExportLines).ToList(),
            sheetName ?? "设变看板",
            fileName ?? "设变看板导出.xlsx");
    }

    /// <summary>
    /// 获取设变看板统计。部门执行：计划物料且 ExecContent 不含 EOL/HALB/ROH；明细仍计 FERT+计划物料行数
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>看板统计</returns>
    public async Task<TaktEcKanbanBoardStatDto> GetEcKanbanBoardStatAsync(TaktEcKanbanQueryDto queryDto)
    {
        EnsureThreeLayerContext();
        var baseQuery = queryDto ?? new TaktEcKanbanQueryDto();
        var notStarted = await CountByStatusAsync(baseQuery, TaktEcImplementationStatusConstants.NotStarted);
        var inProgress = await CountByStatusAsync(baseQuery, TaktEcImplementationStatusConstants.InProgress);
        var officially = await CountByStatusAsync(baseQuery, TaktEcImplementationStatusConstants.OfficiallyCompleted);
        var fully = await CountByStatusAsync(baseQuery, TaktEcImplementationStatusConstants.FullyCompleted);
        // 旭日图：内围主表、中围明细、外围各部门执行行 —— 均限定在当前查询主表设变号内
        var masterCodes = await LoadBoardMasterEcCodesAsync(baseQuery);
        var detailTotal = await CountFertPlannedDetailRowsByEcCodesAsync(masterCodes);
        var depts = new List<TaktEcKanbanDeptStatDto>
        {
            await CountDeptBoardByCodesAsync<TaktEcPc>(TaktEcDeptCodes.Pc, masterCodes),
            await CountDeptBoardByCodesAsync<TaktEcMfg2>(TaktEcDeptCodes.Mfg2, masterCodes),
            await CountDeptBoardByCodesAsync<TaktEcMfg1>(TaktEcDeptCodes.Mfg1, masterCodes),
            await CountDeptBoardByCodesAsync<TaktEcQc>(TaktEcDeptCodes.Qc, masterCodes),
            await CountDeptBoardByCodesAsync<TaktEcPur>(TaktEcDeptCodes.Pur, masterCodes),
            await CountDeptBoardByCodesAsync<TaktEcIqc>(TaktEcDeptCodes.Iqc, masterCodes),
            await CountDeptBoardByCodesAsync<TaktEcMc>(TaktEcDeptCodes.Mc, masterCodes),
            await CountDeptBoardByCodesAsync<TaktEcMtl>(TaktEcDeptCodes.Mtl, masterCodes),
        };
        return new TaktEcKanbanBoardStatDto
        {
            EcTotal = notStarted + inProgress + officially + fully,
            DetailTotal = detailTotal,
            NotStarted = notStarted,
            InProgress = inProgress,
            OfficiallyCompleted = officially,
            FullyCompleted = fully,
            Depts = depts,
            Months = await CountMonthsAsync(baseQuery),
        };
    }

    /// <summary>
    /// 当前查询条件下的主表设变单号（不含实施状态过滤，与 EcTotal 同源）
    /// </summary>
    /// <param name="queryDto">查询</param>
    /// <returns>去重后的设变单号</returns>
    private async Task<List<string>> LoadBoardMasterEcCodesAsync(TaktEcKanbanQueryDto queryDto)
    {
        var dto = new TaktEcKanbanQueryDto
        {
            KeyWords = queryDto.KeyWords,
            EcCode = queryDto.EcCode,
            ChangeStatus = queryDto.ChangeStatus,
            EcStatus = queryDto.EcStatus,
            CultureCode = queryDto.CultureCode,
            EcEntryDateStart = queryDto.EcEntryDateStart,
            EcEntryDateEnd = queryDto.EcEntryDateEnd,
        };
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var codes = await _db.Queryable<TaktEcTe>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && x.IsDeleted == 0)
            .Where(ListExpression(dto))
            .Select(x => x.EcCode)
            .ToListAsync();
        return codes
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// 明细行数：仅 FERT 根物料且停产状态为计划物料（空或 Z0）
    /// </summary>
    /// <param name="ecCodes">设变单号</param>
    /// <returns>行数</returns>
    private async Task<int> CountFertPlannedDetailRowsByEcCodesAsync(IReadOnlyList<string> ecCodes)
    {
        if (ecCodes.Count == 0)
        {
            return 0;
        }
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var fert = TaktEcMfg1Constants.FertMaterialType;
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        return await _db.Queryable<TaktEcDetail>()
            .Where(x => x.TenantCode == tenant
                && x.CompanyCode == company
                && ecCodes.Contains(x.EcCode)
                && x.IsDeleted == 0
                && x.IsObsolete == 0
                && x.EcRootMaterialType == fert
                && (x.DiscontinuedStatus == null
                    || x.DiscontinuedStatus == ""
                    || x.DiscontinuedStatus == planned))
            .CountAsync();
    }

    /// <summary>
    /// 部门统计：计划物料且 ExecContent 不含 EOL/HALB/ROH；行级已实施/未实施 + 设变单级未开始/实施中/完成
    /// </summary>
    /// <typeparam name="TEntity">部门执行实体</typeparam>
    /// <param name="deptCode">部门编码</param>
    /// <param name="ecCodes">当前查询主表设变号</param>
    /// <returns>部门统计</returns>
    private async Task<TaktEcKanbanDeptStatDto> CountDeptBoardByCodesAsync<TEntity>(
        string deptCode,
        IReadOnlyList<string> ecCodes)
        where TEntity : TaktCompanyEntityBase, ITaktEcDeptExecEntity, new()
    {
        if (ecCodes.Count == 0)
        {
            return new TaktEcKanbanDeptStatDto { DeptCode = deptCode };
        }
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var entities = await _db.Queryable<TEntity>()
            .Where(x => x.TenantCode == tenant
                && x.CompanyCode == company
                && ecCodes.Contains(x.EcCode)
                && x.IsDeleted == 0
                && x.IsObsolete == 0)
            .ToListAsync();
        var rows = entities
            .Select(ProjectDeptExecForKanbanStat)
            .Where(x => IsKanbanPlannedMaterial(x.DiscontinuedStatus)
                && !TaktEcScopeConstants.IsExcludedAutoMarkerExecContent(x.ExecContent))
            .ToList();
        var implemented = rows.Count(x => x.IsImplemented == 1);
        var notImplemented = rows.Count - implemented;
        var byEc = rows
            .Where(x => !string.IsNullOrWhiteSpace(x.EcCode))
            .GroupBy(x => x.EcCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);
        var ecNotStarted = 0;
        var ecInProgress = 0;
        var ecCompleted = 0;
        foreach (var code in ecCodes)
        {
            if (!byEc.TryGetValue(code, out var list) || list.Count == 0)
            {
                ecNotStarted++;
                continue;
            }
            // 本部门明细全部已实施才算完成
            if (list.Any(x => x.IsImplemented != 1))
            {
                ecInProgress++;
            }
            else
            {
                ecCompleted++;
            }
        }
        return new TaktEcKanbanDeptStatDto
        {
            DeptCode = deptCode,
            Implemented = implemented,
            NotImplemented = notImplemented,
            EcNotStarted = ecNotStarted,
            EcInProgress = ecInProgress,
            EcCompleted = ecCompleted,
        };
    }

    /// <summary>
    /// 部门执行实体投影为看板统计行字段
    /// </summary>
    /// <param name="entity">执行实体</param>
    /// <returns>统计用字段</returns>
    private static (string EcCode, int IsImplemented, string DiscontinuedStatus, string? ExecContent)
        ProjectDeptExecForKanbanStat(ITaktEcDeptExecEntity entity)
    {
        return entity switch
        {
            TaktEcPc e => (e.EcCode, e.IsImplemented, e.DiscontinuedStatus ?? string.Empty, e.ExecContent),
            TaktEcMfg2 e => (e.EcCode, e.IsImplemented, e.DiscontinuedStatus ?? string.Empty, e.ExecContent),
            TaktEcMfg1 e => (e.EcCode, e.IsImplemented, e.DiscontinuedStatus ?? string.Empty, e.ExecContent),
            TaktEcQc e => (e.EcCode, e.IsImplemented, e.DiscontinuedStatus ?? string.Empty, e.ExecContent),
            TaktEcPur e => (e.EcCode, e.IsImplemented, e.DiscontinuedStatus ?? string.Empty, e.ExecContent),
            TaktEcIqc e => (e.EcCode, e.IsImplemented, e.DiscontinuedStatus ?? string.Empty, e.ExecContent),
            TaktEcMc e => (e.EcCode, e.IsImplemented, e.DiscontinuedStatus ?? string.Empty, e.ExecContent),
            TaktEcMtl e => (e.EcCode, e.IsImplemented, e.DiscontinuedStatus ?? string.Empty, e.ExecContent),
            TaktEcMe e => (e.EcCode, e.IsImplemented, e.DiscontinuedStatus ?? string.Empty, e.ExecContent),
            _ => (entity.EcCode, entity.IsImplemented, string.Empty, entity.ExecContent),
        };
    }

    /// <summary>
    /// 按实施状态统计主表行数
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <param name="status">实施路径状态</param>
    /// <returns>行数</returns>
    private async Task<int> CountByStatusAsync(TaktEcKanbanQueryDto queryDto, int status)
    {
        var dto = new TaktEcKanbanQueryDto
        {
            KeyWords = queryDto.KeyWords,
            EcCode = queryDto.EcCode,
            ChangeStatus = queryDto.ChangeStatus,
            EcStatus = queryDto.EcStatus,
            CultureCode = queryDto.CultureCode,
            EcEntryDateStart = queryDto.EcEntryDateStart,
            EcEntryDateEnd = queryDto.EcEntryDateEnd,
            ImplementationStatus = status,
        };
        return await _ecTeRepository.CountAsync(ListExpression(dto));
    }

    /// <summary>
    /// 录入期间内按月统计设变单数（跨度不限；硬上限 600 月防死循环）
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>按月序列</returns>
    private async Task<List<TaktEcKanbanMonthStatDto>> CountMonthsAsync(TaktEcKanbanQueryDto queryDto)
    {
        var months = new List<TaktEcKanbanMonthStatDto>();
        if (!queryDto.EcEntryDateStart.HasValue || !queryDto.EcEntryDateEnd.HasValue)
        {
            return months;
        }
        var cursor = new DateTime(queryDto.EcEntryDateStart.Value.Year, queryDto.EcEntryDateStart.Value.Month, 1);
        var endMonth = new DateTime(queryDto.EcEntryDateEnd.Value.Year, queryDto.EcEntryDateEnd.Value.Month, 1);
        const int maxMonths = 600;
        var guard = 0;
        while (cursor <= endMonth && guard < maxMonths)
        {
            var monthStart = cursor;
            var monthEnd = cursor.AddMonths(1).AddDays(-1);
            if (monthEnd > queryDto.EcEntryDateEnd.Value.Date)
            {
                monthEnd = queryDto.EcEntryDateEnd.Value.Date;
            }
            var dto = new TaktEcKanbanQueryDto
            {
                KeyWords = queryDto.KeyWords,
                EcCode = queryDto.EcCode,
                ChangeStatus = queryDto.ChangeStatus,
                EcStatus = queryDto.EcStatus,
                CultureCode = queryDto.CultureCode,
                EcEntryDateStart = monthStart,
                EcEntryDateEnd = monthEnd,
            };
            months.Add(new TaktEcKanbanMonthStatDto
            {
                YearMonth = cursor.ToString("yyyy-MM"),
                EcCount = await _ecTeRepository.CountAsync(ListExpression(dto)),
            });
            cursor = cursor.AddMonths(1);
            guard = checked(guard + 1);
        }
        return months;
    }

    /// <summary>
    /// 为一页设变主表组装看板行。panelKey 非空时只查该页签所需部门表；导出/详情传 null 拉全量
    /// </summary>
    /// <param name="masters">当前页或导出范围内的主表</param>
    /// <param name="panelKey">列表页签；null=全部门（导出/详情）</param>
    /// <returns>转置行</returns>
    private async Task<List<TaktEcKanbanDto>> BuildRowsAsync(
        IReadOnlyList<TaktEcTe> masters,
        string? panelKey = null)
    {
        if (masters.Count == 0)
        {
            return [];
        }
        var codes = masters
            .Select(x => x.EcCode)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var detailsByCode = await LoadKanbanDetailsByCodeAsync(codes);
        var loadAll = string.IsNullOrWhiteSpace(panelKey);
        var panel = loadAll ? null : NormalizeKanbanPanelKey(panelKey);
        var needPc = loadAll || panel == "production";
        var needPur = loadAll || panel == "pur";
        var needIqc = loadAll || panel == "iqc";
        var needMc = loadAll || panel == "mc";
        var needMtl = loadAll || panel == "mtl";
        var needMfg2 = loadAll || panel == "production";
        var needMfg1 = loadAll || panel == "production";
        var needQc = loadAll || panel == "production";
        var needMe = loadAll || panel == "production";
        var emptyExec = new Dictionary<string, List<KanbanExecRaw>>(StringComparer.OrdinalIgnoreCase);
        var emptyPur = new Dictionary<string, List<KanbanPurFullRaw>>(StringComparer.OrdinalIgnoreCase);
        var emptyIqc = new Dictionary<string, List<KanbanIqcFullRaw>>(StringComparer.OrdinalIgnoreCase);
        var emptyMc = new Dictionary<string, List<KanbanMcFullRaw>>(StringComparer.OrdinalIgnoreCase);
        var emptyMtl = new Dictionary<string, List<KanbanMtlFullRaw>>(StringComparer.OrdinalIgnoreCase);
        var pcTask = needPc
            ? RunOnDbCopyAsync(db => QueryPcRawsAsync(codes, db))
            : Task.FromResult(new List<KanbanExecRaw>());
        var purTask = needPur
            ? RunOnDbCopyAsync(db => QueryPurFullAsync(codes, db))
            : Task.FromResult(new List<KanbanPurFullRaw>());
        var iqcTask = needIqc
            ? RunOnDbCopyAsync(db => QueryIqcFullAsync(codes, db))
            : Task.FromResult(new List<KanbanIqcFullRaw>());
        var mcTask = needMc
            ? RunOnDbCopyAsync(db => QueryMcFullAsync(codes, db))
            : Task.FromResult(new List<KanbanMcFullRaw>());
        var mtlTask = needMtl
            ? RunOnDbCopyAsync(db => QueryMtlFullAsync(codes, db))
            : Task.FromResult(new List<KanbanMtlFullRaw>());
        var mfg2Task = needMfg2
            ? RunOnDbCopyAsync(db => QueryMfg2RawsAsync(codes, db))
            : Task.FromResult(new List<KanbanExecRaw>());
        var mfg1Task = needMfg1
            ? RunOnDbCopyAsync(db => QueryMfg1RawsAsync(codes, db))
            : Task.FromResult(new List<KanbanExecRaw>());
        var qcTask = needQc
            ? RunOnDbCopyAsync(db => QueryQcRawsAsync(codes, db))
            : Task.FromResult(new List<KanbanExecRaw>());
        var meTask = needMe
            ? RunOnDbCopyAsync(db => QueryMeRawsAsync(codes, db))
            : Task.FromResult(new List<KanbanExecRaw>());
        await Task.WhenAll(pcTask, purTask, iqcTask, mcTask, mtlTask, mfg2Task, mfg1Task, qcTask, meTask);
        var pcByCode = needPc ? GroupExec(await pcTask) : emptyExec;
        var purFullByCode = needPur ? GroupPurFull(await purTask) : emptyPur;
        var purByCode = needPur ? GroupExec(FlattenPurFullToExec(purFullByCode)) : emptyExec;
        var iqcFullByCode = needIqc ? GroupIqcFull(await iqcTask) : emptyIqc;
        var iqcByCode = needIqc ? GroupExec(FlattenIqcFullToExec(iqcFullByCode)) : emptyExec;
        var mcFullByCode = needMc ? GroupMcFull(await mcTask) : emptyMc;
        var mcByCode = needMc ? GroupExec(FlattenMcFullToExec(mcFullByCode)) : emptyExec;
        var mtlFullByCode = needMtl ? GroupMtlFull(await mtlTask) : emptyMtl;
        var mtlByCode = needMtl ? GroupExec(FlattenMtlFullToExec(mtlFullByCode)) : emptyExec;
        var mfg2ByCode = needMfg2 ? GroupExec(await mfg2Task) : emptyExec;
        var mfg1ByCode = needMfg1 ? GroupExec(await mfg1Task) : emptyExec;
        var qcByCode = needQc ? GroupExec(await qcTask) : emptyExec;
        var meByCode = needMe ? GroupExec(await meTask) : emptyExec;
        var rows = new List<TaktEcKanbanDto>(masters.Count);
        foreach (var master in masters)
        {
            detailsByCode.TryGetValue(master.EcCode ?? string.Empty, out var codeDetails);
            codeDetails ??= [];
            if (panel is "pur" or "iqc" or "mc" or "mtl")
            {
                rows.Add(BuildDeptPanelRow(master, codeDetails, panel, purFullByCode, iqcFullByCode, mcFullByCode, mtlFullByCode, purByCode, iqcByCode, mcByCode, mtlByCode));
                continue;
            }
            pcByCode.TryGetValue(master.EcCode ?? string.Empty, out var pcs);
            pcs ??= [];
            var purFull = LookupPurFull(purFullByCode, master.EcCode);
            var iqcFull = LookupIqcFull(iqcFullByCode, master.EcCode);
            var mcFull = LookupMcFull(mcFullByCode, master.EcCode);
            var mtlFull = LookupMtlFull(mtlFullByCode, master.EcCode);
            var aligned = AlignDeptsToPc(
                master.EcControlScope,
                codeDetails,
                pcs,
                Lookup(purByCode, master.EcCode),
                Lookup(iqcByCode, master.EcCode),
                Lookup(mcByCode, master.EcCode),
                Lookup(mtlByCode, master.EcCode),
                Lookup(mfg2ByCode, master.EcCode),
                Lookup(mfg1ByCode, master.EcCode),
                Lookup(qcByCode, master.EcCode),
                Lookup(meByCode, master.EcCode));
            rows.Add(new TaktEcKanbanDto
            {
                EcTeId = master.Id,
                EcIssueDate = master.EcIssueDate,
                EcLeader = master.EcLeader ?? string.Empty,
                EcCode = master.EcCode ?? string.Empty,
                EcEntryDate = master.EcEntryDate,
                PcLines = aligned.Pc,
                PurLines = aligned.Pur,
                PurDetailLines = needPur ? ToPurDetailLines(purFull) : [],
                IqcDetailLines = needIqc ? ToIqcDetailLines(iqcFull) : [],
                McDetailLines = needMc ? ToMcDetailLines(mcFull) : [],
                MtlDetailLines = needMtl ? ToMtlDetailLines(mtlFull) : [],
                IqcLines = aligned.Iqc,
                McLines = aligned.Mc,
                MtlLines = aligned.Mtl,
                Mfg2Lines = aligned.Mfg2,
                Mfg1Lines = aligned.Mfg1,
                QcLines = aligned.Qc,
                MeLines = aligned.Me,
                PcImplemented = ToFlags(aligned.Pc),
                PurImplemented = ToFlags(aligned.Pur),
                IqcImplemented = ToFlags(aligned.Iqc),
                McImplemented = ToFlags(aligned.Mc),
                MtlImplemented = ToFlags(aligned.Mtl),
                Mfg2Implemented = ToFlags(aligned.Mfg2),
                Mfg1Implemented = ToFlags(aligned.Mfg1),
                QcImplemented = ToFlags(aligned.Qc),
                MeImplemented = ToFlags(aligned.Me),
            });
        }
        return rows;
    }

    /// <summary>
    /// 采购/受检/部管/物料页签：只填本部门行，不走生管脊柱对齐
    /// </summary>
    private static TaktEcKanbanDto BuildDeptPanelRow(
        TaktEcTe master,
        IReadOnlyList<TaktEcDetail> codeDetails,
        string panel,
        IReadOnlyDictionary<string, List<KanbanPurFullRaw>> purFullByCode,
        IReadOnlyDictionary<string, List<KanbanIqcFullRaw>> iqcFullByCode,
        IReadOnlyDictionary<string, List<KanbanMcFullRaw>> mcFullByCode,
        IReadOnlyDictionary<string, List<KanbanMtlFullRaw>> mtlFullByCode,
        IReadOnlyDictionary<string, List<KanbanExecRaw>> purByCode,
        IReadOnlyDictionary<string, List<KanbanExecRaw>> iqcByCode,
        IReadOnlyDictionary<string, List<KanbanExecRaw>> mcByCode,
        IReadOnlyDictionary<string, List<KanbanExecRaw>> mtlByCode)
    {
        var dto = new TaktEcKanbanDto
        {
            EcTeId = master.Id,
            EcIssueDate = master.EcIssueDate,
            EcLeader = master.EcLeader ?? string.Empty,
            EcCode = master.EcCode ?? string.Empty,
            EcEntryDate = master.EcEntryDate,
        };
        if (panel == "pur")
        {
            var purFull = LookupPurFull(purFullByCode, master.EcCode);
            dto.PurDetailLines = ToPurDetailLines(purFull);
            dto.PurLines = ToAsStoredDeptLines(Lookup(purByCode, master.EcCode));
            dto.PurImplemented = ToFlags(dto.PurLines);
            return dto;
        }
        if (panel == "iqc")
        {
            var iqcFull = LookupIqcFull(iqcFullByCode, master.EcCode);
            dto.IqcDetailLines = ToIqcDetailLines(iqcFull);
            dto.IqcLines = ToAsStoredDeptLines(Lookup(iqcByCode, master.EcCode));
            dto.IqcImplemented = ToFlags(dto.IqcLines);
            return dto;
        }
        if (panel == "mc")
        {
            var mcFull = LookupMcFull(mcFullByCode, master.EcCode);
            dto.McDetailLines = ToMcDetailLines(mcFull);
            dto.McLines = ToAsStoredDeptLines(Lookup(mcByCode, master.EcCode));
            dto.McImplemented = ToFlags(dto.McLines);
            return dto;
        }
        var mtlFull = LookupMtlFull(mtlFullByCode, master.EcCode);
        dto.MtlDetailLines = ToMtlDetailLines(mtlFull);
        dto.MtlLines = ToAsStoredDeptLines(Lookup(mtlByCode, master.EcCode));
        dto.MtlImplemented = ToFlags(dto.MtlLines);
        return dto;
    }

    /// <summary>
    /// 主表兼容字段机种/成品：取第一行生管明细原样（展开行以 PcLines 各行字段为准，禁止整单明细拼组）
    /// </summary>
    /// <param name="rows">看板行</param>
    private static void FillIdentityFromPcLines(IReadOnlyList<TaktEcKanbanDto> rows)
    {
        foreach (var row in rows)
        {
            var first = row.PcLines.FirstOrDefault();
            row.EcModelCode = first?.EcModelCode ?? string.Empty;
            row.EcRootMaterialCode = first?.EcRootMaterialCode ?? string.Empty;
        }
    }

    /// <summary>
    /// 看板执行行原始数据（含去重键，供按生管对齐）
    /// </summary>
    private sealed class KanbanExecRaw
    {
        /// <summary>主键</summary>
        public long Id { get; init; }
        /// <summary>设变单号</summary>
        public string EcCode { get; init; } = string.Empty;
        /// <summary>执行去重键（ntext，查询须 SqlFunc.ToString）</summary>
        public string EcGrainKey { get; init; } = string.Empty;
        /// <summary>机种编码组（生管；ntext）</summary>
        public string EcModelCodeGroup { get; init; } = string.Empty;
        /// <summary>根物料编码组（生管；ntext；按成品时常为单码）</summary>
        public string EcRootMaterialCodeGroup { get; init; } = string.Empty;
        /// <summary>行号</summary>
        public int LineNumber { get; init; }
        /// <summary>是否实施（制技为是否更新 SOP）</summary>
        public int IsImplemented { get; init; }
        /// <summary>阶段日期</summary>
        public DateTime? StageDate { get; init; }
        /// <summary>批次/单号</summary>
        public string? ProdBatch { get; init; }
        /// <summary>停产状态（空或 Z0=计划物料）</summary>
        public string DiscontinuedStatus { get; init; } = string.Empty;
        /// <summary>执行内容（含 EOL / HALB/ROH 标识时排除）</summary>
        public string? ExecContent { get; init; }
    }

    /// <summary>
    /// 对齐后的各部门执行行：生管/制二/制一/品管/制技长度=生管行数；采购/受检/部管/物料为本部门库表行
    /// </summary>
    private sealed class KanbanAlignedDepts
    {
        public List<TaktEcKanbanDeptLineDto> Pc { get; init; } = [];
        public List<TaktEcKanbanDeptLineDto> Pur { get; set; } = [];
        public List<TaktEcKanbanDeptLineDto> Iqc { get; set; } = [];
        public List<TaktEcKanbanDeptLineDto> Mc { get; set; } = [];
        public List<TaktEcKanbanDeptLineDto> Mtl { get; set; } = [];
        public List<TaktEcKanbanDeptLineDto> Mfg2 { get; init; } = [];
        public List<TaktEcKanbanDeptLineDto> Mfg1 { get; init; } = [];
        public List<TaktEcKanbanDeptLineDto> Qc { get; init; } = [];
        public List<TaktEcKanbanDeptLineDto> Me { get; init; } = [];
    }

    /// <summary>
    /// 按设变单号分组执行行
    /// </summary>
    /// <param name="rows">原始行</param>
    /// <returns>设变单号 → 行列表</returns>
    private static Dictionary<string, List<KanbanExecRaw>> GroupExec(IReadOnlyList<KanbanExecRaw> rows)
    {
        return rows
            .GroupBy(x => x.EcCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.LineNumber).ThenBy(x => x.EcGrainKey, StringComparer.Ordinal).ToList(), StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 取设变号下的执行行
    /// </summary>
    /// <param name="map">分组</param>
    /// <param name="ecCode">设变单号</param>
    /// <returns>行列表</returns>
    private static IReadOnlyList<KanbanExecRaw> Lookup(IReadOnlyDictionary<string, List<KanbanExecRaw>> map, string? ecCode)
    {
        if (string.IsNullOrWhiteSpace(ecCode) || !map.TryGetValue(ecCode, out var list))
        {
            return [];
        }
        return list;
    }

    /// <summary>
    /// 以生管行为脊柱对齐制一/制二/品管/制技（脊柱：计划物料且 ExecContent 不含 EOL/HALB/ROH）；采购/受检/部管/物料按本部门库表行过滤后回填（独立页签）
    /// </summary>
    /// <param name="masterControlScope">技术主表控制范围</param>
    /// <param name="details">该设变明细</param>
    /// <param name="pcs">生管行（已按行号排序）</param>
    /// <param name="purs">采购行</param>
    /// <param name="iqcs">受检行</param>
    /// <param name="mcs">部管行</param>
    /// <param name="mtls">物料行</param>
    /// <param name="mfg2s">制二行</param>
    /// <param name="mfg1s">制一行</param>
    /// <param name="qcs">品管行</param>
    /// <param name="mes">制技行</param>
    /// <returns>对齐后的各部门行</returns>
    private static KanbanAlignedDepts AlignDeptsToPc(
        int masterControlScope,
        IReadOnlyList<TaktEcDetail> details,
        IReadOnlyList<KanbanExecRaw> pcs,
        IReadOnlyList<KanbanExecRaw> purs,
        IReadOnlyList<KanbanExecRaw> iqcs,
        IReadOnlyList<KanbanExecRaw> mcs,
        IReadOnlyList<KanbanExecRaw> mtls,
        IReadOnlyList<KanbanExecRaw> mfg2s,
        IReadOnlyList<KanbanExecRaw> mfg1s,
        IReadOnlyList<KanbanExecRaw> qcs,
        IReadOnlyList<KanbanExecRaw> mes)
    {
        // 采购等与生管粒度不同：计划物料且 ExecContent 不含 EOL/HALB/ROH
        var purLines = ToAsStoredDeptLines(purs);
        var iqcLines = ToAsStoredDeptLines(iqcs);
        var mcLines = ToAsStoredDeptLines(mcs);
        var mtlLines = ToAsStoredDeptLines(mtls);
        // 批次标签脊柱：计划物料且 ExecContent 不含 EOL/HALB/ROH
        var spine = pcs
            .Where(IsKanbanPcSpineRow)
            .Take(KanbanDeptLineCap)
            .ToList();
        if (spine.Count == 0)
        {
            return new KanbanAlignedDepts
            {
                Pc = [EmptyDeptLine()],
                Pur = purLines.Count > 0 ? purLines : [EmptyDeptLine()],
                Iqc = iqcLines.Count > 0 ? iqcLines : [EmptyDeptLine()],
                Mc = mcLines.Count > 0 ? mcLines : [EmptyDeptLine()],
                Mtl = mtlLines.Count > 0 ? mtlLines : [EmptyDeptLine()],
                Mfg2 = [EmptyDeptLine()],
                Mfg1 = [EmptyDeptLine()],
                Qc = [EmptyDeptLine()],
                Me = [EmptyDeptLine()],
            };
        }
        var mfg2Index = IndexByGrain(mfg2s);
        var mfg1Index = IndexByGrain(mfg1s);
        var qcIndex = IndexByGrain(qcs);
        var meIndex = IndexByGrain(mes);
        var result = new KanbanAlignedDepts
        {
            Pc = new List<TaktEcKanbanDeptLineDto>(spine.Count),
            Pur = purLines,
            Iqc = iqcLines,
            Mc = mcLines,
            Mtl = mtlLines,
            Mfg2 = new List<TaktEcKanbanDeptLineDto>(spine.Count),
            Mfg1 = new List<TaktEcKanbanDeptLineDto>(spine.Count),
            Qc = new List<TaktEcKanbanDeptLineDto>(spine.Count),
            Me = new List<TaktEcKanbanDeptLineDto>(spine.Count),
        };
        for (var i = 0; i < spine.Count; i++)
        {
            var pc = spine[i];
            // 设变信息机种/成品：生管该行是什么就展示什么（全仕向+按成品=单机种+单成品）
            result.Pc.Add(ToPcDeptLine(pc));
            // 制一/制二/品管与生管同粒，走明细去重键或同行号
            var pcDetails = DetailsForPcRow(details, pc, masterControlScope);
            result.Mfg2.Add(PickDirect(pcDetails, TaktEcDeptCodes.Mfg2, masterControlScope, mfg2Index, mfg2s, i));
            result.Mfg1.Add(PickDirect(pcDetails, TaktEcDeptCodes.Mfg1, masterControlScope, mfg1Index, mfg1s, i));
            result.Qc.Add(PickDirect(pcDetails, TaktEcDeptCodes.Qc, masterControlScope, qcIndex, qcs, i));
            // 制技仍按命中行聚合勾叉
            result.Me.Add(AggregateDeptForPc(pc, pcDetails, TaktEcDeptCodes.Me, masterControlScope, mes, meIndex));
        }
        return result;
    }

    /// <summary>
    /// 部门执行行按库表顺序映射（采购/受检/部管/物料：计划物料且 ExecContent 不含 EOL/HALB/ROH）
    /// </summary>
    /// <param name="rows">同设变部门执行行</param>
    /// <returns>看板行</returns>
    private static List<TaktEcKanbanDeptLineDto> ToAsStoredDeptLines(IReadOnlyList<KanbanExecRaw> rows)
    {
        return rows
            .Where(x => IsKanbanPlannedMaterial(x.DiscontinuedStatus)
                && !TaktEcScopeConstants.IsExcludedAutoMarkerExecContent(x.ExecContent))
            .OrderBy(x => x.LineNumber)
            .ThenBy(x => x.Id)
            .Take(KanbanDeptLineCap)
            .Select(ToAsStoredDeptLine)
            .ToList();
    }

    /// <summary>
    /// 单条部门执行行 → 看板格（含机种/成品组展示）
    /// </summary>
    /// <param name="raw">原始行</param>
    /// <returns>DTO</returns>
    private static TaktEcKanbanDeptLineDto ToAsStoredDeptLine(KanbanExecRaw raw)
    {
        var line = ToDeptLine(raw);
        line.EcModelCode = DisplayPcGroupAsStored(raw.EcModelCodeGroup);
        line.EcRootMaterialCode = DisplayPcGroupAsStored(raw.EcRootMaterialCodeGroup);
        line.LineCount = 1;
        line.ImplementedCount = raw.IsImplemented == 1 ? 1 : 0;
        line.NotImplementedCount = raw.IsImplemented == 1 ? 0 : 1;
        return line;
    }

    /// <summary>
    /// 归属某一生管执行行的明细：仅按该行 EcGrainKey（与生管落行去重键一致）；不对机种/成品组做拆解
    /// </summary>
    /// <param name="details">该设变全部明细</param>
    /// <param name="pc">生管执行行</param>
    /// <param name="masterControlScope">主表控制范围</param>
    /// <returns>该生管行覆盖的明细</returns>
    private static List<TaktEcDetail> DetailsForPcRow(
        IReadOnlyList<TaktEcDetail> details,
        KanbanExecRaw pc,
        int masterControlScope)
    {
        if (string.IsNullOrWhiteSpace(pc.EcGrainKey))
        {
            return [];
        }
        return details
            .Where(d => string.Equals(
                TaktEcScopeRowGrain.BuildExecGrainKey(d, TaktEcDeptCodes.Pc, masterControlScope),
                pc.EcGrainKey,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// 是否计划物料停产状态（空或 Z0；非 EOL）
    /// </summary>
    /// <param name="discontinuedStatus">停产状态</param>
    /// <returns>计划物料则为 true</returns>
    private static bool IsKanbanPlannedMaterial(string? discontinuedStatus)
    {
        return !TaktEcScopeConstants.IsEolDiscontinued(discontinuedStatus);
    }

    /// <summary>
    /// 批次/脊柱：计划物料且 ExecContent 不含 EOL/HALB/ROH（本表标识，禁止再查明细）
    /// </summary>
    /// <param name="pc">生管执行行</param>
    /// <returns>可进入脊柱则为 true</returns>
    private static bool IsKanbanPcSpineRow(KanbanExecRaw pc)
    {
        return IsKanbanPlannedMaterial(pc.DiscontinuedStatus)
            && !TaktEcScopeConstants.IsExcludedAutoMarkerExecContent(pc.ExecContent);
    }

    /// <summary>
    /// 生管表字段原样展示：分号仅换成顿号，不删码、不取首码、不从 GrainKey 拆
    /// </summary>
    /// <param name="group">生管 EcModelCodeGroup / EcRootMaterialCodeGroup</param>
    /// <returns>展示文本</returns>
    private static string DisplayPcGroupAsStored(string? group)
    {
        if (string.IsNullOrWhiteSpace(group))
        {
            return string.Empty;
        }
        return string.Join(
            "、",
            group.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(x => x.Length > 0));
    }

    /// <summary>
    /// 去重键 → 执行行列表
    /// </summary>
    /// <param name="rows">执行行</param>
    /// <returns>索引</returns>
    private static Dictionary<string, List<KanbanExecRaw>> IndexByGrain(IReadOnlyList<KanbanExecRaw> rows)
    {
        var map = new Dictionary<string, List<KanbanExecRaw>>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows)
        {
            var key = row.EcGrainKey ?? string.Empty;
            if (!map.TryGetValue(key, out var list))
            {
                list = [];
                map[key] = list;
            }
            list.Add(row);
        }
        return map;
    }

    /// <summary>
    /// 制一/制二/品管：与生管同行数直接关联；优先明细去重键，否则同行号下标
    /// </summary>
    /// <param name="pcDetails">归属该生管行的明细</param>
    /// <param name="deptCode">部门编码</param>
    /// <param name="masterControlScope">主表控制范围</param>
    /// <param name="byGrain">去重键索引</param>
    /// <param name="ordered">按行号排序的全量行</param>
    /// <param name="pcIndex">生管行下标</param>
    /// <returns>对齐后的一格</returns>
    private static TaktEcKanbanDeptLineDto PickDirect(
        IReadOnlyList<TaktEcDetail> pcDetails,
        string deptCode,
        int masterControlScope,
        IReadOnlyDictionary<string, List<KanbanExecRaw>> byGrain,
        IReadOnlyList<KanbanExecRaw> ordered,
        int pcIndex)
    {
        var matched = MatchByDetailGrains(pcDetails, deptCode, masterControlScope, byGrain);
        if (matched.Count > 0)
        {
            return AggregateLines(matched);
        }
        if (pcIndex >= 0 && pcIndex < ordered.Count)
        {
            return ToDeptLine(ordered[pcIndex]);
        }
        return EmptyDeptLine();
    }

    /// <summary>
    /// 制技等：反向 ∪ 明细键命中后按全部实施才为是聚合勾叉
    /// </summary>
    /// <param name="pc">生管脊柱行</param>
    /// <param name="pcDetails">归属该生管行的明细</param>
    /// <param name="deptCode">部门编码</param>
    /// <param name="masterControlScope">主表控制范围</param>
    /// <param name="deptRows">同设变部门执行行</param>
    /// <param name="byGrain">去重键索引</param>
    /// <returns>聚合格</returns>
    private static TaktEcKanbanDeptLineDto AggregateDeptForPc(
        KanbanExecRaw pc,
        IReadOnlyList<TaktEcDetail> pcDetails,
        string deptCode,
        int masterControlScope,
        IReadOnlyList<KanbanExecRaw> deptRows,
        IReadOnlyDictionary<string, List<KanbanExecRaw>> byGrain)
    {
        return AggregateLines(CollectDeptRowsForPc(pc, pcDetails, deptCode, masterControlScope, deptRows, byGrain));
    }

    /// <summary>
    /// 生管行下部门执行行：成品组反向命中 ∪ 明细去重键命中（同 Id 去重）
    /// </summary>
    /// <param name="pc">生管行</param>
    /// <param name="pcDetails">生管行明细</param>
    /// <param name="deptCode">部门</param>
    /// <param name="masterControlScope">主表控制范围</param>
    /// <param name="deptRows">部门全量行</param>
    /// <param name="byGrain">去重键索引</param>
    /// <returns>命中行</returns>
    private static List<KanbanExecRaw> CollectDeptRowsForPc(
        KanbanExecRaw pc,
        IReadOnlyList<TaktEcDetail> pcDetails,
        string deptCode,
        int masterControlScope,
        IReadOnlyList<KanbanExecRaw> deptRows,
        IReadOnlyDictionary<string, List<KanbanExecRaw>> byGrain)
    {
        var matched = new List<KanbanExecRaw>();
        var seen = new HashSet<long>();
        void AddRange(IEnumerable<KanbanExecRaw> rows)
        {
            foreach (var row in rows)
            {
                if (seen.Add(row.Id))
                {
                    matched.Add(row);
                }
            }
        }
        AddRange(MatchByPcGroups(pc, deptRows));
        AddRange(MatchByDetailGrains(pcDetails, deptCode, masterControlScope, byGrain));
        return matched;
    }

    /// <summary>
    /// 生管成品/机种反向命中部门执行行（同设变；成品组含生管成品，或机种组含生管机种）
    /// </summary>
    /// <param name="pc">生管行</param>
    /// <param name="deptRows">部门行</param>
    /// <returns>命中行</returns>
    private static List<KanbanExecRaw> MatchByPcGroups(
        KanbanExecRaw pc,
        IReadOnlyList<KanbanExecRaw> deptRows)
    {
        var pcRoots = SplitGroupCodes(pc.EcRootMaterialCodeGroup);
        var pcModels = SplitGroupCodes(pc.EcModelCodeGroup);
        if (pcRoots.Count == 0 && pcModels.Count == 0)
        {
            return [];
        }
        var matched = new List<KanbanExecRaw>();
        foreach (var row in deptRows)
        {
            if (!string.Equals(row.EcCode, pc.EcCode, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            if (DeptRowCoversPc(row, pcModels, pcRoots))
            {
                matched.Add(row);
            }
        }
        return matched;
    }

    /// <summary>
    /// 部门行是否覆盖该生管行：优先成品组含生管成品；否则机种组含生管机种（部管/物料按机种）
    /// </summary>
    /// <param name="dept">部门执行行</param>
    /// <param name="pcModels">生管机种码</param>
    /// <param name="pcRoots">生管成品码</param>
    /// <returns>覆盖则为 true</returns>
    private static bool DeptRowCoversPc(
        KanbanExecRaw dept,
        IReadOnlyList<string> pcModels,
        IReadOnlyList<string> pcRoots)
    {
        if (pcRoots.Count > 0)
        {
            var rootHit = pcRoots.Any(root =>
                TaktEcRootMaterialCodeGroup.ContainsCode(dept.EcRootMaterialCodeGroup, root));
            if (rootHit)
            {
                if (pcModels.Count > 0 && !string.IsNullOrWhiteSpace(dept.EcModelCodeGroup))
                {
                    return pcModels.Any(model =>
                        TaktEcRootMaterialCodeGroup.ContainsCode(dept.EcModelCodeGroup, model));
                }
                return true;
            }
        }
        if (pcModels.Count == 0)
        {
            return false;
        }
        return pcModels.Any(model =>
            TaktEcRootMaterialCodeGroup.ContainsCode(dept.EcModelCodeGroup, model));
    }

    /// <summary>
    /// 分号编码组拆成码列表
    /// </summary>
    /// <param name="group">分号分隔组</param>
    /// <returns>码列表</returns>
    private static List<string> SplitGroupCodes(string? group)
    {
        if (string.IsNullOrWhiteSpace(group))
        {
            return [];
        }
        return group
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(x => x.Length > 0)
            .ToList();
    }

    /// <summary>
    /// 按生管行覆盖的明细，解析目标部门去重键并收集执行行（同键去重）
    /// </summary>
    /// <param name="pcDetails">生管行明细</param>
    /// <param name="deptCode">目标部门</param>
    /// <param name="masterControlScope">主表控制范围</param>
    /// <param name="byGrain">去重键索引</param>
    /// <returns>匹配到的执行行</returns>
    private static List<KanbanExecRaw> MatchByDetailGrains(
        IReadOnlyList<TaktEcDetail> pcDetails,
        string deptCode,
        int masterControlScope,
        IReadOnlyDictionary<string, List<KanbanExecRaw>> byGrain)
    {
        var matched = new List<KanbanExecRaw>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var detail in pcDetails)
        {
            if (!TaktEcScopeRowGrain.IsEligible(detail, deptCode, detail.EcImplScope, null))
            {
                continue;
            }
            var grain = TaktEcScopeRowGrain.BuildExecGrainKey(detail, deptCode, masterControlScope);
            if (!byGrain.TryGetValue(grain, out var list))
            {
                continue;
            }
            foreach (var row in list)
            {
                if (seen.Add(row.Id.ToString()))
                {
                    matched.Add(row);
                }
            }
        }
        return matched;
    }

    /// <summary>
    /// 多执行行合成一格（勾叉）：全部实施才为是；未全部实施不回填日期/批次
    /// </summary>
    /// <param name="matched">匹配行</param>
    /// <returns>聚合 DTO</returns>
    private static TaktEcKanbanDeptLineDto AggregateLines(IReadOnlyList<KanbanExecRaw> matched)
    {
        if (matched.Count == 0)
        {
            return EmptyDeptLine();
        }
        if (!matched.All(x => x.IsImplemented == 1))
        {
            return new TaktEcKanbanDeptLineDto
            {
                IsImplemented = 0,
                StageDate = null,
                DateDisplayText = string.Empty,
                ProdBatch = string.Empty,
            };
        }
        var dates = matched
            .Where(x => x.StageDate.HasValue)
            .Select(x => x.StageDate!.Value.Date)
            .Distinct()
            .OrderBy(x => x)
            .ToList();
        var batches = matched
            .Select(x => x.ProdBatch?.Trim())
            .Where(x => !string.IsNullOrEmpty(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .Cast<string>()
            .ToList();
        return new TaktEcKanbanDeptLineDto
        {
            IsImplemented = 1,
            StageDate = dates.Count == 1 ? dates[0] : null,
            DateDisplayText = string.Join("、", dates.Select(x => x.ToString("yyyyMMdd"))),
            ProdBatch = string.Join("、", batches),
        };
    }

    /// <summary>
    /// 生管行 → 看板格：机种/成品 = 生管明细表 EcModelCodeGroup / EcRootMaterialCodeGroup 原样
    /// </summary>
    /// <param name="pc">生管原始行</param>
    /// <returns>DTO</returns>
    private static TaktEcKanbanDeptLineDto ToPcDeptLine(KanbanExecRaw pc)
    {
        var line = ToDeptLine(pc);
        line.EcExecId = pc.Id;
        line.EcModelCode = DisplayPcGroupAsStored(pc.EcModelCodeGroup);
        line.EcRootMaterialCode = DisplayPcGroupAsStored(pc.EcRootMaterialCodeGroup);
        return line;
    }

    /// <summary>
    /// 原始行 → 看板部门格（非生管不填机种/成品）
    /// </summary>
    /// <param name="raw">原始行</param>
    /// <returns>DTO</returns>
    private static TaktEcKanbanDeptLineDto ToDeptLine(KanbanExecRaw raw)
    {
        var date = raw.StageDate?.Date;
        return new TaktEcKanbanDeptLineDto
        {
            IsImplemented = raw.IsImplemented == 1 ? 1 : 0,
            StageDate = date,
            DateDisplayText = date?.ToString("yyyyMMdd") ?? string.Empty,
            ProdBatch = string.IsNullOrWhiteSpace(raw.ProdBatch) ? string.Empty : raw.ProdBatch.Trim(),
        };
    }

    /// <summary>
    /// 无对应执行行
    /// </summary>
    /// <returns>空格</returns>
    private static TaktEcKanbanDeptLineDto EmptyDeptLine()
    {
        return new TaktEcKanbanDeptLineDto
        {
            IsImplemented = -1,
            StageDate = null,
            DateDisplayText = string.Empty,
            ProdBatch = string.Empty,
        };
    }

    /// <summary>
    /// 从执行行提取实施标记（含 -1）
    /// </summary>
    /// <param name="lines">执行行</param>
    /// <returns>标记列表</returns>
    private static List<int> ToFlags(IReadOnlyList<TaktEcKanbanDeptLineDto> lines)
    {
        return lines.Select(x => x.IsImplemented).ToList();
    }

    /// <summary>
    /// 在独立 SqlSugar 连接上执行查询，供 BuildRowsAsync 并行拉取部门表
    /// </summary>
    /// <typeparam name="T">结果类型</typeparam>
    /// <param name="work">使用 CopyNew 客户端的查询</param>
    /// <returns>查询结果</returns>
    private async Task<T> RunOnDbCopyAsync<T>(Func<ISqlSugarClient, Task<T>> work)
    {
        ArgumentNullException.ThrowIfNull(work);
        var copy = _db.CopyNew();
        try
        {
            return await work(copy);
        }
        finally
        {
            (copy as IDisposable)?.Dispose();
        }
    }

    /// <summary>
    /// 生管原始行
    /// </summary>
    /// <param name="codes">设变单号</param>
    /// <param name="db">SqlSugar 客户端（并行时用 CopyNew）</param>
    /// <returns>原始行</returns>
    private async Task<List<KanbanExecRaw>> QueryPcRawsAsync(IReadOnlyList<string> codes, ISqlSugarClient db)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await db.Queryable<TaktEcPc>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .OrderBy(x => x.LineNumber)
            .Select(x => new
            {
                x.Id,
                x.EcCode,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                x.LineNumber,
                x.IsImplemented,
                x.ScheduledDate,
                x.ScheduledBatch,
                x.DiscontinuedStatus,
                x.ExecContent,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanExecRaw
        {
            Id = x.Id,
            EcCode = x.EcCode,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            LineNumber = x.LineNumber,
            IsImplemented = x.IsImplemented,
            StageDate = x.ScheduledDate,
            ProdBatch = x.ScheduledBatch,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            ExecContent = x.ExecContent,
        }).ToList();
    }

    /// <summary>
    /// 采购完整业务行（看板采购页签 + 精简 PurLines）
    /// </summary>
    private sealed class KanbanPurFullRaw
    {
        public long Id { get; init; }
        public int LineNumber { get; init; }
        public string DiscontinuedStatus { get; init; } = string.Empty;
        public string EcCode { get; init; } = string.Empty;
        public string EcModelCodeGroup { get; init; } = string.Empty;
        public string EcRootMaterialCodeGroup { get; init; } = string.Empty;
        public string EcNewMaterialCodeGroup { get; init; } = string.Empty;
        public string EcNewPurchaseType { get; init; } = string.Empty;
        public int IsImplemented { get; init; }
        public string? ExecContent { get; init; }
        public string? EcOldPartBalance { get; init; }
        public DateTime? InboundDate { get; init; }
        public string DeptCode { get; init; } = string.Empty;
        public string DeptName { get; init; } = string.Empty;
        public int EcImplScope { get; init; }
        public int EcControlScope { get; init; }
        public string EcGrainKey { get; init; } = string.Empty;
        public int IsObsolete { get; init; }
    }

    /// <summary>
    /// 采购完整行按设变单号分组
    /// </summary>
    /// <param name="rows">完整行</param>
    /// <returns>分组</returns>
    private static Dictionary<string, List<KanbanPurFullRaw>> GroupPurFull(IReadOnlyList<KanbanPurFullRaw> rows)
    {
        return rows
            .GroupBy(x => x.EcCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(x => x.LineNumber).ThenBy(x => x.Id).ToList(),
                StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 取设变号下采购完整行
    /// </summary>
    /// <param name="map">分组</param>
    /// <param name="ecCode">设变单号</param>
    /// <returns>行列表</returns>
    private static IReadOnlyList<KanbanPurFullRaw> LookupPurFull(
        IReadOnlyDictionary<string, List<KanbanPurFullRaw>> map,
        string? ecCode)
    {
        if (string.IsNullOrWhiteSpace(ecCode) || !map.TryGetValue(ecCode, out var list))
        {
            return [];
        }
        return list;
    }

    /// <summary>
    /// 采购完整行 → 对齐用精简执行行
    /// </summary>
    /// <param name="map">分组</param>
    /// <returns>精简行</returns>
    private static List<KanbanExecRaw> FlattenPurFullToExec(IReadOnlyDictionary<string, List<KanbanPurFullRaw>> map)
    {
        return map.Values
            .SelectMany(list => list)
            .Select(x => new KanbanExecRaw
            {
                Id = x.Id,
                EcCode = x.EcCode,
                EcGrainKey = x.EcGrainKey,
                EcModelCodeGroup = x.EcModelCodeGroup,
                EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
                LineNumber = x.LineNumber,
                IsImplemented = x.IsImplemented,
                StageDate = x.InboundDate,
                ProdBatch = string.Empty,
                DiscontinuedStatus = x.DiscontinuedStatus,
                ExecContent = x.ExecContent,
            })
            .ToList();
    }

    /// <summary>
    /// 采购完整行 → 看板采购页签 DTO（计划物料且 ExecContent 不含 EOL/HALB/ROH）
    /// </summary>
    /// <param name="rows">完整行</param>
    /// <returns>DTO 列表</returns>
    private static List<TaktEcKanbanPurLineDto> ToPurDetailLines(IReadOnlyList<KanbanPurFullRaw> rows)
    {
        return rows
            .Where(x => IsKanbanPlannedMaterial(x.DiscontinuedStatus)
                && !TaktEcScopeConstants.IsExcludedAutoMarkerExecContent(x.ExecContent))
            .Take(KanbanDeptLineCap)
            .Select(x => new TaktEcKanbanPurLineDto
            {
                EcPurId = x.Id,
                LineNumber = x.LineNumber,
                DiscontinuedStatus = x.DiscontinuedStatus,
                EcCode = x.EcCode,
                EcModelCodeGroup = x.EcModelCodeGroup,
                EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
                EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup,
                EcNewPurchaseType = x.EcNewPurchaseType,
                IsImplemented = x.IsImplemented,
                ExecContent = x.ExecContent,
                EcOldPartBalance = x.EcOldPartBalance,
                InboundDate = x.InboundDate,
                DeptCode = x.DeptCode,
                DeptName = x.DeptName,
                EcImplScope = x.EcImplScope,
                EcControlScope = x.EcControlScope,
                EcGrainKey = x.EcGrainKey,
                IsObsolete = x.IsObsolete,
            })
            .ToList();
    }

    /// <summary>
    /// 采购完整业务行查询（TaktEcPur 原样）
    /// </summary>
    /// <param name="codes">设变单号</param>
    /// <param name="db">SqlSugar 客户端（并行时用 CopyNew）</param>
    /// <returns>完整行</returns>
    private async Task<List<KanbanPurFullRaw>> QueryPurFullAsync(IReadOnlyList<string> codes, ISqlSugarClient db)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await db.Queryable<TaktEcPur>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .OrderBy(x => x.LineNumber)
            .Select(x => new
            {
                x.Id,
                x.LineNumber,
                x.DiscontinuedStatus,
                x.EcCode,
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                EcNewMaterialCodeGroup = SqlFunc.ToString(x.EcNewMaterialCodeGroup),
                x.EcNewPurchaseType,
                x.IsImplemented,
                x.ExecContent,
                x.EcOldPartBalance,
                x.InboundDate,
                x.DeptCode,
                x.DeptName,
                x.EcImplScope,
                x.EcControlScope,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.IsObsolete,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanPurFullRaw
        {
            Id = x.Id,
            LineNumber = x.LineNumber,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            EcCode = x.EcCode ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup ?? string.Empty,
            EcNewPurchaseType = x.EcNewPurchaseType ?? string.Empty,
            IsImplemented = x.IsImplemented,
            ExecContent = x.ExecContent,
            EcOldPartBalance = x.EcOldPartBalance,
            InboundDate = x.InboundDate,
            DeptCode = x.DeptCode ?? string.Empty,
            DeptName = x.DeptName ?? string.Empty,
            EcImplScope = x.EcImplScope,
            EcControlScope = x.EcControlScope,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            IsObsolete = x.IsObsolete,
        }).ToList();
    }

    /// <summary>受检完整业务行</summary>
    private sealed class KanbanIqcFullRaw
    {
        public long Id { get; init; }
        public int LineNumber { get; init; }
        public string DiscontinuedStatus { get; init; } = string.Empty;
        public string EcCode { get; init; } = string.Empty;
        public string EcModelCodeGroup { get; init; } = string.Empty;
        public string EcNewMaterialCodeGroup { get; init; } = string.Empty;
        public string EcRootMaterialCodeGroup { get; init; } = string.Empty;
        public int EcNewRequiresInspection { get; init; }
        public int IsImplemented { get; init; }
        public string? ExecContent { get; init; }
        public DateTime? InspectionDate { get; init; }
        public string DeptCode { get; init; } = string.Empty;
        public string DeptName { get; init; } = string.Empty;
        public int EcImplScope { get; init; }
        public int EcControlScope { get; init; }
        public string EcGrainKey { get; init; } = string.Empty;
        public int IsObsolete { get; init; }
    }

    /// <summary>部管完整业务行</summary>
    private sealed class KanbanMcFullRaw
    {
        public long Id { get; init; }
        public int LineNumber { get; init; }
        public string EcCode { get; init; } = string.Empty;
        public string DiscontinuedStatus { get; init; } = string.Empty;
        public string EcModelCodeGroup { get; init; } = string.Empty;
        public string EcRootMaterialCodeGroup { get; init; } = string.Empty;
        public string EcNewMaterialCodeGroup { get; init; } = string.Empty;
                public string EcNewPurchaseType { get; init; } = string.Empty;
        public string EcNewWarehouse { get; init; } = string.Empty;
        public int IsImplemented { get; init; }
        public DateTime? ScheduledDate { get; init; }
        public string? ScheduledBatch { get; init; }
        public string? ExecContent { get; init; }
        public string? OutboundBatch { get; init; }
        public DateTime? OutboundDate { get; init; }
        public string DeptCode { get; init; } = string.Empty;
        public string DeptName { get; init; } = string.Empty;
        public int EcImplScope { get; init; }
        public int EcControlScope { get; init; }
        public string EcGrainKey { get; init; } = string.Empty;
        public int IsObsolete { get; init; }
    }

    /// <summary>物料完整业务行</summary>
    private sealed class KanbanMtlFullRaw
    {
        public long Id { get; init; }
        public int LineNumber { get; init; }
        public string EcCode { get; init; } = string.Empty;
        public string DiscontinuedStatus { get; init; } = string.Empty;
        public string EcModelCodeGroup { get; init; } = string.Empty;
        public string EcRootMaterialCodeGroup { get; init; } = string.Empty;
        public string EcParentMaterialCode { get; init; } = string.Empty;
        public string EcParentMaterialDescription { get; init; } = string.Empty;
        public string EcNewMaterialCodeGroup { get; init; } = string.Empty;
                public string EcNewPurchaseType { get; init; } = string.Empty;
        public string EcNewWarehouse { get; init; } = string.Empty;
        public int IsImplemented { get; init; }
        public DateTime? ScheduledDate { get; init; }
        public string? ScheduledBatch { get; init; }
        public string? ExecContent { get; init; }
        public string? OutboundBatch { get; init; }
        public DateTime? OutboundDate { get; init; }
        public string DeptCode { get; init; } = string.Empty;
        public string DeptName { get; init; } = string.Empty;
        public int EcImplScope { get; init; }
        public int EcControlScope { get; init; }
        public string EcGrainKey { get; init; } = string.Empty;
        public int IsObsolete { get; init; }
    }

    private static Dictionary<string, List<KanbanIqcFullRaw>> GroupIqcFull(IReadOnlyList<KanbanIqcFullRaw> rows) =>
        rows.GroupBy(x => x.EcCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.LineNumber).ThenBy(x => x.Id).ToList(), StringComparer.OrdinalIgnoreCase);

    private static Dictionary<string, List<KanbanMcFullRaw>> GroupMcFull(IReadOnlyList<KanbanMcFullRaw> rows) =>
        rows.GroupBy(x => x.EcCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.LineNumber).ThenBy(x => x.Id).ToList(), StringComparer.OrdinalIgnoreCase);

    private static Dictionary<string, List<KanbanMtlFullRaw>> GroupMtlFull(IReadOnlyList<KanbanMtlFullRaw> rows) =>
        rows.GroupBy(x => x.EcCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.LineNumber).ThenBy(x => x.Id).ToList(), StringComparer.OrdinalIgnoreCase);

    private static IReadOnlyList<KanbanIqcFullRaw> LookupIqcFull(IReadOnlyDictionary<string, List<KanbanIqcFullRaw>> map, string? ecCode) =>
        string.IsNullOrWhiteSpace(ecCode) || !map.TryGetValue(ecCode, out var list) ? [] : list;

    private static IReadOnlyList<KanbanMcFullRaw> LookupMcFull(IReadOnlyDictionary<string, List<KanbanMcFullRaw>> map, string? ecCode) =>
        string.IsNullOrWhiteSpace(ecCode) || !map.TryGetValue(ecCode, out var list) ? [] : list;

    private static IReadOnlyList<KanbanMtlFullRaw> LookupMtlFull(IReadOnlyDictionary<string, List<KanbanMtlFullRaw>> map, string? ecCode) =>
        string.IsNullOrWhiteSpace(ecCode) || !map.TryGetValue(ecCode, out var list) ? [] : list;

    private static List<KanbanExecRaw> FlattenIqcFullToExec(IReadOnlyDictionary<string, List<KanbanIqcFullRaw>> map) =>
        map.Values.SelectMany(list => list).Select(x => new KanbanExecRaw
        {
            Id = x.Id,
            EcCode = x.EcCode,
            EcGrainKey = x.EcGrainKey,
            EcModelCodeGroup = x.EcModelCodeGroup,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
            LineNumber = x.LineNumber,
            IsImplemented = x.IsImplemented,
            StageDate = x.InspectionDate,
            ProdBatch = null,
            DiscontinuedStatus = x.DiscontinuedStatus,
            ExecContent = x.ExecContent,
        }).ToList();

    private static List<KanbanExecRaw> FlattenMcFullToExec(IReadOnlyDictionary<string, List<KanbanMcFullRaw>> map) =>
        map.Values.SelectMany(list => list).Select(x => new KanbanExecRaw
        {
            Id = x.Id,
            EcCode = x.EcCode,
            EcGrainKey = x.EcGrainKey,
            EcModelCodeGroup = x.EcModelCodeGroup,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
            LineNumber = x.LineNumber,
            IsImplemented = x.IsImplemented,
            StageDate = x.OutboundDate,
            ProdBatch = x.OutboundBatch,
            DiscontinuedStatus = x.DiscontinuedStatus,
            ExecContent = x.ExecContent,
        }).ToList();

    private static List<KanbanExecRaw> FlattenMtlFullToExec(IReadOnlyDictionary<string, List<KanbanMtlFullRaw>> map) =>
        map.Values.SelectMany(list => list).Select(x => new KanbanExecRaw
        {
            Id = x.Id,
            EcCode = x.EcCode,
            EcGrainKey = x.EcGrainKey,
            EcModelCodeGroup = x.EcModelCodeGroup,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
            LineNumber = x.LineNumber,
            IsImplemented = x.IsImplemented,
            StageDate = x.OutboundDate,
            ProdBatch = x.OutboundBatch,
            DiscontinuedStatus = x.DiscontinuedStatus,
            ExecContent = x.ExecContent,
        }).ToList();

    /// <summary>
    /// 受检完整行 → 看板受检页签 DTO（计划物料且 ExecContent 不含 EOL/HALB/ROH）
    /// </summary>
    private static List<TaktEcKanbanIqcLineDto> ToIqcDetailLines(IReadOnlyList<KanbanIqcFullRaw> rows) =>
        rows
            .Where(x => IsKanbanPlannedMaterial(x.DiscontinuedStatus)
                && !TaktEcScopeConstants.IsExcludedAutoMarkerExecContent(x.ExecContent))
            .Take(KanbanDeptLineCap)
            .Select(x => new TaktEcKanbanIqcLineDto
            {
                EcIqcId = x.Id,
                LineNumber = x.LineNumber,
                DiscontinuedStatus = x.DiscontinuedStatus,
                EcCode = x.EcCode,
                EcModelCodeGroup = x.EcModelCodeGroup,
                EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup,
                EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
                EcNewRequiresInspection = x.EcNewRequiresInspection,
                IsImplemented = x.IsImplemented,
                ExecContent = x.ExecContent,
                InspectionDate = x.InspectionDate,
                DeptCode = x.DeptCode,
                DeptName = x.DeptName,
                EcImplScope = x.EcImplScope,
                EcControlScope = x.EcControlScope,
                EcGrainKey = x.EcGrainKey,
                IsObsolete = x.IsObsolete,
            }).ToList();

    /// <summary>
    /// 部管完整行 → 看板部管页签 DTO（计划物料且 ExecContent 不含 EOL/HALB/ROH）
    /// </summary>
    private static List<TaktEcKanbanMcLineDto> ToMcDetailLines(IReadOnlyList<KanbanMcFullRaw> rows) =>
        rows
            .Where(x => IsKanbanPlannedMaterial(x.DiscontinuedStatus)
                && !TaktEcScopeConstants.IsExcludedAutoMarkerExecContent(x.ExecContent))
            .Take(KanbanDeptLineCap)
            .Select(x => new TaktEcKanbanMcLineDto
            {
                EcMcId = x.Id,
                LineNumber = x.LineNumber,
                EcCode = x.EcCode,
                DiscontinuedStatus = x.DiscontinuedStatus,
                EcModelCodeGroup = x.EcModelCodeGroup,
                EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
                EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup,
                EcNewPurchaseType = x.EcNewPurchaseType,
                EcNewWarehouse = x.EcNewWarehouse,
                IsImplemented = x.IsImplemented,
                ScheduledDate = x.ScheduledDate,
                ScheduledBatch = x.ScheduledBatch,
                ExecContent = x.ExecContent,
                OutboundBatch = x.OutboundBatch,
                OutboundDate = x.OutboundDate,
                DeptCode = x.DeptCode,
                DeptName = x.DeptName,
                EcImplScope = x.EcImplScope,
                EcControlScope = x.EcControlScope,
                EcGrainKey = x.EcGrainKey,
                IsObsolete = x.IsObsolete,
            }).ToList();

    /// <summary>
    /// 物料完整行 → 看板物料页签 DTO（计划物料且 ExecContent 不含 EOL/HALB/ROH）
    /// </summary>
    private static List<TaktEcKanbanMtlLineDto> ToMtlDetailLines(IReadOnlyList<KanbanMtlFullRaw> rows) =>
        rows
            .Where(x => IsKanbanPlannedMaterial(x.DiscontinuedStatus)
                && !TaktEcScopeConstants.IsExcludedAutoMarkerExecContent(x.ExecContent))
            .Take(KanbanDeptLineCap)
            .Select(x => new TaktEcKanbanMtlLineDto
            {
                EcMtlId = x.Id,
                LineNumber = x.LineNumber,
                EcCode = x.EcCode,
                DiscontinuedStatus = x.DiscontinuedStatus,
                EcModelCodeGroup = x.EcModelCodeGroup,
                EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup,
                EcParentMaterialCode = x.EcParentMaterialCode,
                EcParentMaterialDescription = x.EcParentMaterialDescription,
                EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup,
                EcNewPurchaseType = x.EcNewPurchaseType,
                EcNewWarehouse = x.EcNewWarehouse,
                IsImplemented = x.IsImplemented,
                ScheduledDate = x.ScheduledDate,
                ScheduledBatch = x.ScheduledBatch,
                ExecContent = x.ExecContent,
                OutboundBatch = x.OutboundBatch,
                OutboundDate = x.OutboundDate,
                DeptCode = x.DeptCode,
                DeptName = x.DeptName,
                EcImplScope = x.EcImplScope,
                EcControlScope = x.EcControlScope,
                EcGrainKey = x.EcGrainKey,
                IsObsolete = x.IsObsolete,
            }).ToList();

    /// <summary>受检完整业务行查询</summary>
    /// <param name="codes">设变单号</param>
    /// <param name="db">SqlSugar 客户端（并行时用 CopyNew）</param>
    /// <returns>完整行</returns>
    private async Task<List<KanbanIqcFullRaw>> QueryIqcFullAsync(IReadOnlyList<string> codes, ISqlSugarClient db)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await db.Queryable<TaktEcIqc>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .OrderBy(x => x.LineNumber)
            .Select(x => new
            {
                x.Id,
                x.LineNumber,
                x.DiscontinuedStatus,
                x.EcCode,
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcNewMaterialCodeGroup = SqlFunc.ToString(x.EcNewMaterialCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                x.EcNewRequiresInspection,
                x.IsImplemented,
                x.ExecContent,
                x.InspectionDate,
                x.DeptCode,
                x.DeptName,
                x.EcImplScope,
                x.EcControlScope,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.IsObsolete,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanIqcFullRaw
        {
            Id = x.Id,
            LineNumber = x.LineNumber,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            EcCode = x.EcCode ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            EcNewRequiresInspection = x.EcNewRequiresInspection,
            IsImplemented = x.IsImplemented,
            ExecContent = x.ExecContent,
            InspectionDate = x.InspectionDate,
            DeptCode = x.DeptCode ?? string.Empty,
            DeptName = x.DeptName ?? string.Empty,
            EcImplScope = x.EcImplScope,
            EcControlScope = x.EcControlScope,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            IsObsolete = x.IsObsolete,
        }).ToList();
    }

    /// <summary>部管完整业务行查询</summary>
    /// <param name="codes">设变单号</param>
    /// <param name="db">SqlSugar 客户端（并行时用 CopyNew）</param>
    /// <returns>完整行</returns>
    private async Task<List<KanbanMcFullRaw>> QueryMcFullAsync(IReadOnlyList<string> codes, ISqlSugarClient db)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await db.Queryable<TaktEcMc>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .OrderBy(x => x.LineNumber)
            .Select(x => new
            {
                x.Id,
                x.LineNumber,
                x.EcCode,
                x.DiscontinuedStatus,
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                EcNewMaterialCodeGroup = SqlFunc.ToString(x.EcNewMaterialCodeGroup),
                                x.EcNewPurchaseType,
                x.EcNewWarehouse,
                x.IsImplemented,
                x.ScheduledDate,
                x.ScheduledBatch,
                x.ExecContent,
                x.OutboundBatch,
                x.OutboundDate,
                x.DeptCode,
                x.DeptName,
                x.EcImplScope,
                x.EcControlScope,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.IsObsolete,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanMcFullRaw
        {
            Id = x.Id,
            LineNumber = x.LineNumber,
            EcCode = x.EcCode ?? string.Empty,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup ?? string.Empty,
                        EcNewPurchaseType = x.EcNewPurchaseType ?? string.Empty,
            EcNewWarehouse = x.EcNewWarehouse ?? string.Empty,
            IsImplemented = x.IsImplemented,
            ScheduledDate = x.ScheduledDate,
            ScheduledBatch = x.ScheduledBatch,
            ExecContent = x.ExecContent,
            OutboundBatch = x.OutboundBatch,
            OutboundDate = x.OutboundDate,
            DeptCode = x.DeptCode ?? string.Empty,
            DeptName = x.DeptName ?? string.Empty,
            EcImplScope = x.EcImplScope,
            EcControlScope = x.EcControlScope,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            IsObsolete = x.IsObsolete,
        }).ToList();
    }

    /// <summary>物料完整业务行查询</summary>
    /// <param name="codes">设变单号</param>
    /// <param name="db">SqlSugar 客户端（并行时用 CopyNew）</param>
    /// <returns>完整行</returns>
    private async Task<List<KanbanMtlFullRaw>> QueryMtlFullAsync(IReadOnlyList<string> codes, ISqlSugarClient db)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await db.Queryable<TaktEcMtl>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .OrderBy(x => x.LineNumber)
            .Select(x => new
            {
                x.Id,
                x.LineNumber,
                x.EcCode,
                x.DiscontinuedStatus,
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                x.EcParentMaterialCode,
                x.EcParentMaterialDescription,
                EcNewMaterialCodeGroup = SqlFunc.ToString(x.EcNewMaterialCodeGroup),
                                x.EcNewPurchaseType,
                x.EcNewWarehouse,
                x.IsImplemented,
                x.ScheduledDate,
                x.ScheduledBatch,
                x.ExecContent,
                x.OutboundBatch,
                x.OutboundDate,
                x.DeptCode,
                x.DeptName,
                x.EcImplScope,
                x.EcControlScope,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.IsObsolete,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanMtlFullRaw
        {
            Id = x.Id,
            LineNumber = x.LineNumber,
            EcCode = x.EcCode ?? string.Empty,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            EcParentMaterialCode = x.EcParentMaterialCode ?? string.Empty,
            EcParentMaterialDescription = x.EcParentMaterialDescription ?? string.Empty,
            EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup ?? string.Empty,
                        EcNewPurchaseType = x.EcNewPurchaseType ?? string.Empty,
            EcNewWarehouse = x.EcNewWarehouse ?? string.Empty,
            IsImplemented = x.IsImplemented,
            ScheduledDate = x.ScheduledDate,
            ScheduledBatch = x.ScheduledBatch,
            ExecContent = x.ExecContent,
            OutboundBatch = x.OutboundBatch,
            OutboundDate = x.OutboundDate,
            DeptCode = x.DeptCode ?? string.Empty,
            DeptName = x.DeptName ?? string.Empty,
            EcImplScope = x.EcImplScope,
            EcControlScope = x.EcControlScope,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            IsObsolete = x.IsObsolete,
        }).ToList();
    }

    /// <summary>
    /// 按主键批量拉生管原始行（列表页 1:1 映射，禁止按 EcCode 拉全量子行）
    /// </summary>
    /// <param name="ids">执行行主键</param>
    /// <returns>原始行</returns>
    private async Task<List<KanbanExecRaw>> QueryPcRawsByIdsAsync(IReadOnlyList<long> ids)
    {
        if (ids.Count == 0)
        {
            return [];
        }
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await _db.Queryable<TaktEcPc>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && ids.Contains(x.Id) && x.IsDeleted == 0)
            .Select(x => new
            {
                x.Id,
                x.EcCode,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                x.LineNumber,
                x.IsImplemented,
                x.ScheduledDate,
                x.ScheduledBatch,
                x.DiscontinuedStatus,
                x.ExecContent,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanExecRaw
        {
            Id = x.Id,
            EcCode = x.EcCode,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            LineNumber = x.LineNumber,
            IsImplemented = x.IsImplemented,
            StageDate = x.ScheduledDate,
            ProdBatch = x.ScheduledBatch,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            ExecContent = x.ExecContent,
        }).ToList();
    }

    /// <summary>
    /// 按主键批量拉采购完整行（本页 ExecId）
    /// </summary>
    /// <param name="ids">执行行主键</param>
    /// <returns>完整行</returns>
    private async Task<List<KanbanPurFullRaw>> QueryPurFullByIdsAsync(IReadOnlyList<long> ids)
    {
        if (ids.Count == 0)
        {
            return [];
        }
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await _db.Queryable<TaktEcPur>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && ids.Contains(x.Id) && x.IsDeleted == 0)
            .Select(x => new
            {
                x.Id,
                x.LineNumber,
                x.DiscontinuedStatus,
                x.EcCode,
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                EcNewMaterialCodeGroup = SqlFunc.ToString(x.EcNewMaterialCodeGroup),
                x.EcNewPurchaseType,
                x.IsImplemented,
                x.ExecContent,
                x.EcOldPartBalance,
                x.InboundDate,
                x.DeptCode,
                x.DeptName,
                x.EcImplScope,
                x.EcControlScope,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.IsObsolete,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanPurFullRaw
        {
            Id = x.Id,
            LineNumber = x.LineNumber,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            EcCode = x.EcCode ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup ?? string.Empty,
            EcNewPurchaseType = x.EcNewPurchaseType ?? string.Empty,
            IsImplemented = x.IsImplemented,
            ExecContent = x.ExecContent,
            EcOldPartBalance = x.EcOldPartBalance,
            InboundDate = x.InboundDate,
            DeptCode = x.DeptCode ?? string.Empty,
            DeptName = x.DeptName ?? string.Empty,
            EcImplScope = x.EcImplScope,
            EcControlScope = x.EcControlScope,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            IsObsolete = x.IsObsolete,
        }).ToList();
    }

    /// <summary>
    /// 按主键批量拉受检完整行（本页 ExecId）
    /// </summary>
    /// <param name="ids">执行行主键</param>
    /// <returns>完整行</returns>
    private async Task<List<KanbanIqcFullRaw>> QueryIqcFullByIdsAsync(IReadOnlyList<long> ids)
    {
        if (ids.Count == 0)
        {
            return [];
        }
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await _db.Queryable<TaktEcIqc>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && ids.Contains(x.Id) && x.IsDeleted == 0)
            .Select(x => new
            {
                x.Id,
                x.LineNumber,
                x.DiscontinuedStatus,
                x.EcCode,
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcNewMaterialCodeGroup = SqlFunc.ToString(x.EcNewMaterialCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                x.EcNewRequiresInspection,
                x.IsImplemented,
                x.ExecContent,
                x.InspectionDate,
                x.DeptCode,
                x.DeptName,
                x.EcImplScope,
                x.EcControlScope,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.IsObsolete,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanIqcFullRaw
        {
            Id = x.Id,
            LineNumber = x.LineNumber,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            EcCode = x.EcCode ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            EcNewRequiresInspection = x.EcNewRequiresInspection,
            IsImplemented = x.IsImplemented,
            ExecContent = x.ExecContent,
            InspectionDate = x.InspectionDate,
            DeptCode = x.DeptCode ?? string.Empty,
            DeptName = x.DeptName ?? string.Empty,
            EcImplScope = x.EcImplScope,
            EcControlScope = x.EcControlScope,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            IsObsolete = x.IsObsolete,
        }).ToList();
    }

    /// <summary>
    /// 按主键批量拉部管完整行（本页 ExecId）
    /// </summary>
    /// <param name="ids">执行行主键</param>
    /// <returns>完整行</returns>
    private async Task<List<KanbanMcFullRaw>> QueryMcFullByIdsAsync(IReadOnlyList<long> ids)
    {
        if (ids.Count == 0)
        {
            return [];
        }
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await _db.Queryable<TaktEcMc>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && ids.Contains(x.Id) && x.IsDeleted == 0)
            .Select(x => new
            {
                x.Id,
                x.LineNumber,
                x.EcCode,
                x.DiscontinuedStatus,
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                EcNewMaterialCodeGroup = SqlFunc.ToString(x.EcNewMaterialCodeGroup),
                x.EcNewPurchaseType,
                x.EcNewWarehouse,
                x.IsImplemented,
                x.ScheduledDate,
                x.ScheduledBatch,
                x.ExecContent,
                x.OutboundBatch,
                x.OutboundDate,
                x.DeptCode,
                x.DeptName,
                x.EcImplScope,
                x.EcControlScope,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.IsObsolete,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanMcFullRaw
        {
            Id = x.Id,
            LineNumber = x.LineNumber,
            EcCode = x.EcCode ?? string.Empty,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup ?? string.Empty,
            EcNewPurchaseType = x.EcNewPurchaseType ?? string.Empty,
            EcNewWarehouse = x.EcNewWarehouse ?? string.Empty,
            IsImplemented = x.IsImplemented,
            ScheduledDate = x.ScheduledDate,
            ScheduledBatch = x.ScheduledBatch,
            ExecContent = x.ExecContent,
            OutboundBatch = x.OutboundBatch,
            OutboundDate = x.OutboundDate,
            DeptCode = x.DeptCode ?? string.Empty,
            DeptName = x.DeptName ?? string.Empty,
            EcImplScope = x.EcImplScope,
            EcControlScope = x.EcControlScope,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            IsObsolete = x.IsObsolete,
        }).ToList();
    }

    /// <summary>
    /// 按主键批量拉物料完整行（本页 ExecId）
    /// </summary>
    /// <param name="ids">执行行主键</param>
    /// <returns>完整行</returns>
    private async Task<List<KanbanMtlFullRaw>> QueryMtlFullByIdsAsync(IReadOnlyList<long> ids)
    {
        if (ids.Count == 0)
        {
            return [];
        }
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await _db.Queryable<TaktEcMtl>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && ids.Contains(x.Id) && x.IsDeleted == 0)
            .Select(x => new
            {
                x.Id,
                x.LineNumber,
                x.EcCode,
                x.DiscontinuedStatus,
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                x.EcParentMaterialCode,
                x.EcParentMaterialDescription,
                EcNewMaterialCodeGroup = SqlFunc.ToString(x.EcNewMaterialCodeGroup),
                x.EcNewPurchaseType,
                x.EcNewWarehouse,
                x.IsImplemented,
                x.ScheduledDate,
                x.ScheduledBatch,
                x.ExecContent,
                x.OutboundBatch,
                x.OutboundDate,
                x.DeptCode,
                x.DeptName,
                x.EcImplScope,
                x.EcControlScope,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.IsObsolete,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanMtlFullRaw
        {
            Id = x.Id,
            LineNumber = x.LineNumber,
            EcCode = x.EcCode ?? string.Empty,
            DiscontinuedStatus = x.DiscontinuedStatus ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            EcParentMaterialCode = x.EcParentMaterialCode ?? string.Empty,
            EcParentMaterialDescription = x.EcParentMaterialDescription ?? string.Empty,
            EcNewMaterialCodeGroup = x.EcNewMaterialCodeGroup ?? string.Empty,
            EcNewPurchaseType = x.EcNewPurchaseType ?? string.Empty,
            EcNewWarehouse = x.EcNewWarehouse ?? string.Empty,
            IsImplemented = x.IsImplemented,
            ScheduledDate = x.ScheduledDate,
            ScheduledBatch = x.ScheduledBatch,
            ExecContent = x.ExecContent,
            OutboundBatch = x.OutboundBatch,
            OutboundDate = x.OutboundDate,
            DeptCode = x.DeptCode ?? string.Empty,
            DeptName = x.DeptName ?? string.Empty,
            EcImplScope = x.EcImplScope,
            EcControlScope = x.EcControlScope,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            IsObsolete = x.IsObsolete,
        }).ToList();
    }

    /// <summary>
    /// 制二原始行
    /// </summary>
    /// <param name="codes">设变单号</param>
    /// <param name="db">SqlSugar 客户端（并行时用 CopyNew）</param>
    /// <returns>原始行</returns>
    private async Task<List<KanbanExecRaw>> QueryMfg2RawsAsync(IReadOnlyList<string> codes, ISqlSugarClient db)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await db.Queryable<TaktEcMfg2>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .OrderBy(x => x.LineNumber)
            .Select(x => new
            {
                x.Id,
                x.EcCode,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.LineNumber,
                x.IsImplemented,
                x.ProductionDate,
                x.ProductionBatch,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanExecRaw
        {
            Id = x.Id,
            EcCode = x.EcCode,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            LineNumber = x.LineNumber,
            IsImplemented = x.IsImplemented,
            StageDate = x.ProductionDate,
            ProdBatch = x.ProductionBatch,
        }).ToList();
    }

    /// <summary>
    /// 制一原始行
    /// </summary>
    /// <param name="codes">设变单号</param>
    /// <param name="db">SqlSugar 客户端（并行时用 CopyNew）</param>
    /// <returns>原始行</returns>
    private async Task<List<KanbanExecRaw>> QueryMfg1RawsAsync(IReadOnlyList<string> codes, ISqlSugarClient db)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await db.Queryable<TaktEcMfg1>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .OrderBy(x => x.LineNumber)
            .Select(x => new
            {
                x.Id,
                x.EcCode,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.LineNumber,
                x.IsImplemented,
                x.ProductionDate,
                x.ProductionBatch,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanExecRaw
        {
            Id = x.Id,
            EcCode = x.EcCode,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            LineNumber = x.LineNumber,
            IsImplemented = x.IsImplemented,
            StageDate = x.ProductionDate,
            ProdBatch = x.ProductionBatch,
        }).ToList();
    }

    /// <summary>
    /// 品管原始行
    /// </summary>
    /// <param name="codes">设变单号</param>
    /// <param name="db">SqlSugar 客户端（并行时用 CopyNew）</param>
    /// <returns>原始行</returns>
    private async Task<List<KanbanExecRaw>> QueryQcRawsAsync(IReadOnlyList<string> codes, ISqlSugarClient db)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await db.Queryable<TaktEcQc>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .OrderBy(x => x.LineNumber)
            .Select(x => new
            {
                x.Id,
                x.EcCode,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                x.LineNumber,
                x.IsImplemented,
                x.InspectionDate,
                x.InspectionBatch,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanExecRaw
        {
            Id = x.Id,
            EcCode = x.EcCode,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            LineNumber = x.LineNumber,
            IsImplemented = x.IsImplemented,
            StageDate = x.InspectionDate,
            ProdBatch = x.InspectionBatch,
        }).ToList();
    }

    /// <summary>
    /// 制技原始行
    /// </summary>
    /// <param name="codes">设变单号</param>
    /// <param name="db">SqlSugar 客户端（并行时用 CopyNew）</param>
    /// <returns>原始行</returns>
    private async Task<List<KanbanExecRaw>> QueryMeRawsAsync(IReadOnlyList<string> codes, ISqlSugarClient db)
    {
        var tenant = CurrentTenantCode;
        var company = CurrentCompanyCode;
        var rows = await db.Queryable<TaktEcMe>()
            .Where(x => x.TenantCode == tenant && x.CompanyCode == company && codes.Contains(x.EcCode) && x.IsDeleted == 0 && x.IsObsolete == 0)
            .OrderBy(x => x.LineNumber)
            .Select(x => new
            {
                x.Id,
                x.EcCode,
                EcGrainKey = SqlFunc.ToString(x.EcGrainKey),
                EcModelCodeGroup = SqlFunc.ToString(x.EcModelCodeGroup),
                EcRootMaterialCodeGroup = SqlFunc.ToString(x.EcRootMaterialCodeGroup),
                x.LineNumber,
                x.IsSopUpdated,
                x.SopDate,
            })
            .ToListAsync();
        return rows.Select(x => new KanbanExecRaw
        {
            Id = x.Id,
            EcCode = x.EcCode,
            EcGrainKey = x.EcGrainKey ?? string.Empty,
            EcModelCodeGroup = x.EcModelCodeGroup ?? string.Empty,
            EcRootMaterialCodeGroup = x.EcRootMaterialCodeGroup ?? string.Empty,
            LineNumber = x.LineNumber,
            IsImplemented = x.IsSopUpdated,
            StageDate = x.SopDate,
            ProdBatch = null,
        }).ToList();
    }

    /// <summary>
    /// 按生管行数展开导出。某一行已实施时该格为勾
    /// </summary>
    /// <param name="row">转置行</param>
    /// <returns>导出行</returns>
    private static IEnumerable<TaktEcKanbanExportDto> ExpandExportLines(TaktEcKanbanDto row)
    {
        var lineCount = Math.Max(1, row.PcLines?.Count ?? row.PcImplemented?.Count ?? 0);
        for (var index = 0; index < lineCount; index++)
        {
            var pc = index < (row.PcLines?.Count ?? 0) ? row.PcLines![index] : null;
            yield return new TaktEcKanbanExportDto
            {
                EcIssueDate = row.EcIssueDate.ToString("yyyy-MM-dd"),
                EcLeader = row.EcLeader,
                EcCode = row.EcCode,
                EcModelCode = pc?.EcModelCode ?? row.EcModelCode,
                EcRootMaterialCode = pc?.EcRootMaterialCode ?? row.EcRootMaterialCode,
                EcEntryDate = row.EcEntryDate.ToString("yyyy-MM-dd"),
                PcImplemented = FlagText(row.PcImplemented, index),
                PurImplemented = FlagText(row.PurImplemented, index),
                IqcImplemented = FlagText(row.IqcImplemented, index),
                McImplemented = FlagText(row.McImplemented, index),
                MtlImplemented = FlagText(row.MtlImplemented, index),
                Mfg2Implemented = FlagText(row.Mfg2Implemented, index),
                Mfg1Implemented = FlagText(row.Mfg1Implemented, index),
                QcImplemented = FlagText(row.QcImplemented, index),
                MeImplemented = FlagText(row.MeImplemented, index),
            };
        }
    }

    /// <summary>
    /// 指定明细行已实施时返回勾
    /// </summary>
    /// <param name="flags">该部门的实施标记</param>
    /// <param name="index">行序号</param>
    /// <returns>勾或空</returns>
    private static string FlagText(IReadOnlyList<int>? flags, int index)
    {
        if (flags == null || index < 0 || index >= flags.Count || flags[index] != 1)
        {
            return string.Empty;
        }
        return "√";
    }

    /// <summary>
    /// 列表与导出的主表条件。实施状态在主表分页时用执行表是否存在来过滤，不把明细装进内存
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>表达式</returns>
    private static Expression<Func<TaktEcTe, bool>> ListExpression(TaktEcKanbanQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktEcTe>();
        exp.And(QueryExpression(queryDto));
        AppendImplementationStatus(exp, queryDto?.ImplementationStatus);
        return exp.ToExpression();
    }

    /// <summary>
    /// 按实施状态追加执行表条件。有未实施执行行视为进行中；全部已实施视为完成；没有任何执行行视为未开始
    /// </summary>
    /// <param name="exp">主表条件</param>
    /// <param name="status">实施状态</param>
    private static void AppendImplementationStatus(Expressionable<TaktEcTe> exp, int? status)
    {
        if (status == TaktEcImplementationStatusConstants.InProgress)
        {
            exp.And(x =>
                SqlFunc.Subqueryable<TaktEcPc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                || SqlFunc.Subqueryable<TaktEcPur>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                || SqlFunc.Subqueryable<TaktEcIqc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                || SqlFunc.Subqueryable<TaktEcMc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                || SqlFunc.Subqueryable<TaktEcMtl>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                || SqlFunc.Subqueryable<TaktEcMfg2>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                || SqlFunc.Subqueryable<TaktEcMfg1>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                || SqlFunc.Subqueryable<TaktEcQc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                || SqlFunc.Subqueryable<TaktEcMe>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsSopUpdated != 1).Any());
            return;
        }
        if (status == TaktEcImplementationStatusConstants.FullyCompleted
            || status == TaktEcImplementationStatusConstants.OfficiallyCompleted)
        {
            exp.And(x =>
                (SqlFunc.Subqueryable<TaktEcPc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                    || SqlFunc.Subqueryable<TaktEcPur>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                    || SqlFunc.Subqueryable<TaktEcIqc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                    || SqlFunc.Subqueryable<TaktEcMc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                    || SqlFunc.Subqueryable<TaktEcMtl>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                    || SqlFunc.Subqueryable<TaktEcMfg2>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                    || SqlFunc.Subqueryable<TaktEcMfg1>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                    || SqlFunc.Subqueryable<TaktEcQc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                    || SqlFunc.Subqueryable<TaktEcMe>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any())
                && !SqlFunc.Subqueryable<TaktEcPc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                && !SqlFunc.Subqueryable<TaktEcPur>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                && !SqlFunc.Subqueryable<TaktEcIqc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                && !SqlFunc.Subqueryable<TaktEcMc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                && !SqlFunc.Subqueryable<TaktEcMtl>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                && !SqlFunc.Subqueryable<TaktEcMfg2>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                && !SqlFunc.Subqueryable<TaktEcMfg1>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                && !SqlFunc.Subqueryable<TaktEcQc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsImplemented != 1).Any()
                && !SqlFunc.Subqueryable<TaktEcMe>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0 && s.IsSopUpdated != 1).Any());
            return;
        }
        if (status == TaktEcImplementationStatusConstants.NotStarted)
        {
            exp.And(x =>
                !SqlFunc.Subqueryable<TaktEcPc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                && !SqlFunc.Subqueryable<TaktEcPur>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                && !SqlFunc.Subqueryable<TaktEcIqc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                && !SqlFunc.Subqueryable<TaktEcMc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                && !SqlFunc.Subqueryable<TaktEcMtl>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                && !SqlFunc.Subqueryable<TaktEcMfg2>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                && !SqlFunc.Subqueryable<TaktEcMfg1>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                && !SqlFunc.Subqueryable<TaktEcQc>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any()
                && !SqlFunc.Subqueryable<TaktEcMe>().Where(s => s.TenantCode == x.TenantCode && s.CompanyCode == x.CompanyCode && s.PlantCode == x.PlantCode && s.EcCode == x.EcCode && s.IsDeleted == 0 && s.IsObsolete == 0).Any());
        }
    }

    /// <summary>
    /// 构建看板查询表达式
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>表达式</returns>
    private static Expression<Func<TaktEcTe, bool>> QueryExpression(TaktEcKanbanQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktEcTe>();
        if (!string.IsNullOrEmpty(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords;
            exp = exp.And(x =>
                (x.EcCode != null && x.EcCode.Contains(keywords))
                || (x.EcTitle != null && x.EcTitle.Contains(keywords))
                || (x.EcLeader != null && x.EcLeader.Contains(keywords)));
        }
        if (!string.IsNullOrEmpty(queryDto?.EcCode))
        {
            exp = exp.And(x => x.EcCode != null && x.EcCode.Contains(queryDto.EcCode));
        }
        if (queryDto?.ChangeStatus.HasValue == true)
        {
            exp = exp.And(x => x.ChangeStatus == queryDto.ChangeStatus);
        }
        if (queryDto?.EcStatus.HasValue == true)
        {
            exp = exp.And(x => x.EcStatus == queryDto.EcStatus);
        }

        if (!string.IsNullOrEmpty(queryDto?.CultureCode))
        {
            exp = exp.And(x => x.CultureCode != null && x.CultureCode.Contains(queryDto.CultureCode));
        }

        if (queryDto?.EcEntryDateStart.HasValue == true)
        {
            var start = queryDto.EcEntryDateStart.Value.Date;
            exp = exp.And(x => x.EcEntryDate >= start);
        }

        // 结束日含当天全日（避免仅比较到 00:00:00 漏掉同日录入）
        if (queryDto?.EcEntryDateEnd.HasValue == true)
        {
            var endExclusive = queryDto.EcEntryDateEnd.Value.Date.AddDays(1);
            exp = exp.And(x => x.EcEntryDate < endExclusive);
        }

        // 看板仅展示全仕向 / 部管；内部、技术不进入看板
        exp = exp.And(x =>
            x.EcImplScope == TaktEcScopeConstants.AllDestination
            || x.EcImplScope == TaktEcScopeConstants.MaterialControl);
        return exp.ToExpression();
    }
}
