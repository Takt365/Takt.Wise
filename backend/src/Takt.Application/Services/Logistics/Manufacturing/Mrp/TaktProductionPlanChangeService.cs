// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mrp
// 文件名称：TaktProductionPlanChangeService.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：生产计划变更履历（理由与影响必填；审批通过后回写并升版本）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Takt.Application.Dtos.Logistics.Manufacturing.Mrp;
using Takt.Application.Services.Workflow.FlowEngine.Business;
using Takt.Domain.Entities.Logistics.Manufacturing.Mrp;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;

namespace Takt.Application.Services.Logistics.Manufacturing.Mrp;

/// <summary>
/// 生产计划变更履历。调整、插单、移除必须留下变更人、理由、可能影响，并走已发布流程。
/// </summary>
public class TaktProductionPlanChangeService : TaktServiceBase, ITaktProductionPlanChangeService, ITaktApprovalFlowCompletedContributor
{
    private const int ReasonMinLength = 4;
    private const int ReasonMaxLength = 200;
    private const int ImpactMaxLength = 500;
    private const int PageSizeMax = 100;
    private static readonly Regex HasLetter = new(@"\p{L}", RegexOptions.Compiled);

    private readonly ITaktApprovalRepository<TaktProductionPlanChange> _changeRepository;
    private readonly ITaktApprovalRepository<TaktProductionPlanHeader> _headerRepository;
    private readonly ITaktCompanyRepository<TaktProductionPlanLine> _lineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly Lazy<TaktApprovalFlowSubmitService> _approvalFlowSubmitService;

    /// <summary>
    /// 审批数据源表名
    /// </summary>
    public string RelatedTableName => TaktProductionPlanChange.TableName;

    /// <summary>
    /// 初始化变更履历服务
    /// </summary>
    /// <param name="changeRepository">变更履历仓储</param>
    /// <param name="headerRepository">生产计划仓储</param>
    /// <param name="lineRepository">生产计划明细仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="approvalFlowSubmitService">按表提交审批。延迟解析，避免与流程引擎互相构造</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktProductionPlanChangeService(
        ITaktApprovalRepository<TaktProductionPlanChange> changeRepository,
        ITaktApprovalRepository<TaktProductionPlanHeader> headerRepository,
        ITaktCompanyRepository<TaktProductionPlanLine> lineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        Lazy<TaktApprovalFlowSubmitService> approvalFlowSubmitService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _changeRepository = changeRepository;
        _headerRepository = headerRepository;
        _lineRepository = lineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _approvalFlowSubmitService = approvalFlowSubmitService;
    }

    /// <summary>
    /// 分页查询变更履历
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktProductionPlanChangeDto>> GetProductionPlanChangeListAsync(TaktProductionPlanChangeQueryDto queryDto)
    {
        queryDto ??= new TaktProductionPlanChangeQueryDto();
        var pageIndex = Math.Max(1, queryDto.PageIndex);
        var pageSize = Math.Min(PageSizeMax, Math.Max(1, queryDto.PageSize));
        if (queryDto.ProductionPlanHeaderId is not > 0 && queryDto.ProductionPlanLineId is not > 0)
        {
            return TaktPagedResult<TaktProductionPlanChangeDto>.Create([], 0, pageIndex, pageSize);
        }
        var (data, total) = await _changeRepository.GetPagedAsync(pageIndex, pageSize, QueryExpression(queryDto));
        return TaktPagedResult<TaktProductionPlanChangeDto>.Create(
            data.Adapt<List<TaktProductionPlanChangeDto>>(),
            total,
            pageIndex,
            pageSize);
    }

    /// <summary>
    /// 提交数量或日期调整并发起审批
    /// </summary>
    /// <param name="dto">变更内容</param>
    /// <returns>履历</returns>
    public async Task<TaktProductionPlanChangeDto> CreateProductionPlanChangeAsync(TaktProductionPlanChangeCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var line = await RequireActiveLineAsync(dto.ProductionPlanLineId);
        var header = await RequireHeaderAsync(line.ProductionPlanHeaderId);
        EnsureDateOrder(dto.PlannedStartDate, dto.PlannedEndDate);
        if (dto.PlanQuantity == line.PlanQuantity
            && dto.PlannedStartDate == line.PlannedStartDate
            && dto.PlannedEndDate == line.PlannedEndDate)
        {
            throw new TaktBusinessException("变更后的数量和计划日期与当前相同");
        }
        var prepared = await PrepareAsync(header, dto.ChangeReason, dto.ImpactDescription);
        var entity = NewChange(header, prepared, TaktProductionPlanChange.ChangeKindAdjust);
        entity.ProductionPlanLineId = line.Id;
        entity.MaterialCode = line.MaterialCode;
        entity.MaterialDescription = line.MaterialDescription ?? string.Empty;
        entity.PreviousQuantity = line.PlanQuantity;
        entity.PlanQuantity = dto.PlanQuantity;
        entity.PlanQuantityDelta = dto.PlanQuantity - line.PlanQuantity;
        entity.PreviousPlannedStartDate = line.PlannedStartDate;
        entity.PlannedStartDate = dto.PlannedStartDate;
        entity.PreviousPlannedEndDate = line.PlannedEndDate;
        entity.PlannedEndDate = dto.PlannedEndDate;
        return await SubmitAsync(entity);
    }

    /// <summary>
    /// 提交插单并发起审批
    /// </summary>
    /// <param name="dto">插单内容</param>
    /// <returns>履历</returns>
    public async Task<TaktProductionPlanChangeDto> CreateProductionPlanInsertAsync(TaktProductionPlanInsertCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var header = await RequireHeaderAsync(dto.ProductionPlanHeaderId);
        var materialCode = RequireCode(dto.MaterialCode, "物料编码", 20);
        var materialDescription = RequireCode(dto.MaterialDescription, "物料描述", 40);
        if (dto.PlanQuantity <= 0)
        {
            throw new TaktBusinessException("插单数量必须大于 0");
        }
        EnsureDateOrder(dto.PlannedStartDate, dto.PlannedEndDate);
        var prepared = await PrepareAsync(header, dto.ChangeReason, dto.ImpactDescription);
        var entity = NewChange(header, prepared, TaktProductionPlanChange.ChangeKindInsert);
        entity.MaterialCode = materialCode;
        entity.MaterialDescription = materialDescription;
        entity.PlanQuantity = dto.PlanQuantity;
        entity.PlanQuantityDelta = dto.PlanQuantity;
        entity.PlannedStartDate = dto.PlannedStartDate;
        entity.PlannedEndDate = dto.PlannedEndDate;
        return await SubmitAsync(entity);
    }

    /// <summary>
    /// 提交移除并发起审批
    /// </summary>
    /// <param name="dto">移除内容</param>
    /// <returns>履历</returns>
    public async Task<TaktProductionPlanChangeDto> CreateProductionPlanRemoveAsync(TaktProductionPlanRemoveCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var line = await RequireActiveLineAsync(dto.ProductionPlanLineId);
        var header = await RequireHeaderAsync(line.ProductionPlanHeaderId);
        var prepared = await PrepareAsync(header, dto.ChangeReason, dto.ImpactDescription);
        var entity = NewChange(header, prepared, TaktProductionPlanChange.ChangeKindRemove);
        entity.ProductionPlanLineId = line.Id;
        entity.MaterialCode = line.MaterialCode;
        entity.MaterialDescription = line.MaterialDescription ?? string.Empty;
        entity.PreviousQuantity = line.PlanQuantity;
        entity.PlanQuantity = line.PlanQuantity;
        entity.PreviousPlannedStartDate = line.PlannedStartDate;
        entity.PlannedStartDate = line.PlannedStartDate;
        entity.PreviousPlannedEndDate = line.PlannedEndDate;
        entity.PlannedEndDate = line.PlannedEndDate;
        return await SubmitAsync(entity);
    }

    /// <summary>
    /// 写入初次建立的基准履历（已通过，不发起审批）
    /// </summary>
    /// <param name="line">已持久化的明细</param>
    /// <returns>任务</returns>
    public async Task RecordProductionPlanBaselineAsync(TaktProductionPlanLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.Id <= 0)
        {
            return;
        }
        var exists = await _changeRepository.FirstAsync(x =>
            x.ProductionPlanLineId == line.Id && x.PlanVersionNo == 1 && x.ChangeKind == TaktProductionPlanChange.ChangeKindAdjust);
        if (exists != null)
        {
            return;
        }
        var header = await _headerRepository.GetByIdAsync(line.ProductionPlanHeaderId);
        if (header == null)
        {
            return;
        }
        var (userId, userName) = RequireChanger();
        var entity = new TaktProductionPlanChange
        {
            ProductionPlanHeaderId = header.Id,
            ProductionPlanLineId = line.Id,
            ProductionPlanCode = header.ProductionPlanCode,
            ChangeKind = TaktProductionPlanChange.ChangeKindAdjust,
            PreviousVersionNo = 0,
            PlanVersionNo = 1,
            MaterialCode = line.MaterialCode,
            MaterialDescription = line.MaterialDescription ?? string.Empty,
            PlanQuantity = line.PlanQuantity,
            PlanQuantityDelta = line.PlanQuantity,
            PlannedStartDate = line.PlannedStartDate,
            PlannedEndDate = line.PlannedEndDate,
            ChangeReason = "初次建立该物料的计划数量",
            ImpactDescription = "作为当前计划版本的基准，此后调整、插单和移除须另行审批",
            ChangedBy = userId,
            ChangedByName = userName,
            ApprovalStatus = (int)TaktApprovalStatus.Approved,
            PlantCode = header.PlantCode,
            CultureCode = header.CultureCode,
            TenantCode = header.TenantCode,
            CompanyCode = header.CompanyCode
        };
        await _changeRepository.CreateAsync(entity);
        if (header.PlanVersionNo < 1)
        {
            header.PlanVersionNo = 1;
            await _headerRepository.UpdateAsync(header);
        }
    }

    /// <summary>
    /// 审批通过后回写明细并提升计划版本号
    /// </summary>
    /// <param name="context">回写上下文</param>
    /// <returns>任务</returns>
    public async Task OnApprovalFlowCompletedAsync(TaktApprovalFlowCompletedContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var change = await _changeRepository.GetByIdAsync(context.EntityId);
        if (change == null || change.TenantCode != context.TenantCode || change.CompanyCode != context.CompanyCode)
        {
            return;
        }
        var header = await _headerRepository.GetByIdAsync(change.ProductionPlanHeaderId);
        if (header == null)
        {
            return;
        }
        if (change.ChangeKind == TaktProductionPlanChange.ChangeKindInsert)
        {
            await ApplyInsertAsync(change, header);
            return;
        }
        var line = await _lineRepository.GetByIdAsync(change.ProductionPlanLineId);
        if (line == null)
        {
            return;
        }
        if (change.ChangeKind == TaktProductionPlanChange.ChangeKindRemove)
        {
            if (line.IsObsolete != 1)
            {
                line.IsObsolete = 1;
                await _lineRepository.UpdateAsync(line);
            }
        }
        else if (line.PlanQuantity != change.PlanQuantity
            || line.PlannedStartDate != change.PlannedStartDate
            || line.PlannedEndDate != change.PlannedEndDate)
        {
            line.PlanQuantity = change.PlanQuantity;
            line.PlannedStartDate = change.PlannedStartDate;
            line.PlannedEndDate = change.PlannedEndDate;
            await _lineRepository.UpdateAsync(line);
        }
        await RaiseVersionAsync(header, change.PlanVersionNo);
    }

    /// <summary>
    /// 审批通过后新增插单明细
    /// </summary>
    /// <param name="change">变更履历</param>
    /// <param name="header">生产计划</param>
    /// <returns>任务</returns>
    private async Task ApplyInsertAsync(TaktProductionPlanChange change, TaktProductionPlanHeader header)
    {
        if (change.ProductionPlanLineId > 0)
        {
            await RaiseVersionAsync(header, change.PlanVersionNo);
            return;
        }
        var maxLine = await _lineRepository.GetMaxIntAsync(
            x => x.TenantCode == header.TenantCode && x.CompanyCode == header.CompanyCode && x.ProductionPlanHeaderId == header.Id,
            x => x.LineNumber);
        var businessCode = string.IsNullOrWhiteSpace(header.ProductionPlanCode) ? header.Id.ToString() : header.ProductionPlanCode;
        var line = new TaktProductionPlanLine
        {
            ProductionPlanHeaderId = header.Id,
            ProductionPlanCode = header.ProductionPlanCode,
            SalesForecastHeaderId = header.SalesForecastHeaderId,
            SalesForecastCode = header.SalesForecastCode,
            LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine),
            MaterialCode = change.MaterialCode,
            MaterialDescription = change.MaterialDescription,
            PlanUnit = "PC",
            PlanQuantity = change.PlanQuantity,
            PlannedStartDate = change.PlannedStartDate,
            PlannedEndDate = change.PlannedEndDate,
            IsObsolete = 0,
            PlantCode = header.PlantCode,
            CultureCode = header.CultureCode,
            TenantCode = header.TenantCode,
            CompanyCode = header.CompanyCode
        };
        line = await _lineRepository.CreateAsync(line);
        change.ProductionPlanLineId = line.Id;
        await _changeRepository.UpdateAsync(change);
        await RaiseVersionAsync(header, change.PlanVersionNo);
    }

    /// <summary>
    /// 版本号只升不降
    /// </summary>
    /// <param name="header">生产计划</param>
    /// <param name="versionNo">变更后版本号</param>
    /// <returns>任务</returns>
    private async Task RaiseVersionAsync(TaktProductionPlanHeader header, int versionNo)
    {
        if (header.PlanVersionNo >= versionNo)
        {
            return;
        }
        header.PlanVersionNo = versionNo;
        await _headerRepository.UpdateAsync(header);
    }

    /// <summary>
    /// 构建查询
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>表达式</returns>
    private static Expression<Func<TaktProductionPlanChange, bool>> QueryExpression(TaktProductionPlanChangeQueryDto queryDto)
    {
        var exp = Expressionable.Create<TaktProductionPlanChange>();
        if (queryDto.ProductionPlanHeaderId is > 0)
        {
            var headerId = queryDto.ProductionPlanHeaderId.Value;
            exp = exp.And(x => x.ProductionPlanHeaderId == headerId);
        }
        if (queryDto.ProductionPlanLineId is > 0)
        {
            var lineId = queryDto.ProductionPlanLineId.Value;
            exp = exp.And(x => x.ProductionPlanLineId == lineId);
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
        {
            var materialCode = queryDto.MaterialCode.Trim();
            exp = exp.And(x => x.MaterialCode == materialCode);
        }
        return exp.ToExpression();
    }

    /// <summary>
    /// 校验主表并取下一版本
    /// </summary>
    /// <param name="header">生产计划</param>
    /// <param name="reason">变更理由</param>
    /// <param name="impact">可能影响</param>
    /// <returns>提交所需的人、理由和版本</returns>
    private async Task<(long UserId, string UserName, string Reason, string Impact, int PreviousVersion, int NextVersion)> PrepareAsync(
        TaktProductionPlanHeader header,
        string? reason,
        string? impact)
    {
        var statement = RequireStatements(reason, impact);
        await EnsureNoOpenChangeAsync(header.Id);
        var current = header.PlanVersionNo < 1 ? 1 : header.PlanVersionNo;
        return (statement.UserId, statement.UserName, statement.Reason, statement.Impact, current, current + 1);
    }

    /// <summary>
    /// 组装待提交履历
    /// </summary>
    /// <param name="header">生产计划</param>
    /// <param name="prepared">提交上下文</param>
    /// <param name="changeKind">变更类型</param>
    /// <returns>未持久化的履历</returns>
    private static TaktProductionPlanChange NewChange(
        TaktProductionPlanHeader header,
        (long UserId, string UserName, string Reason, string Impact, int PreviousVersion, int NextVersion) prepared,
        int changeKind)
    {
        return new TaktProductionPlanChange
        {
            ProductionPlanHeaderId = header.Id,
            ProductionPlanCode = header.ProductionPlanCode,
            ChangeKind = changeKind,
            PreviousVersionNo = prepared.PreviousVersion,
            PlanVersionNo = prepared.NextVersion,
            ChangeReason = prepared.Reason,
            ImpactDescription = prepared.Impact,
            ChangedBy = prepared.UserId,
            ChangedByName = prepared.UserName,
            ApprovalStatus = (int)TaktApprovalStatus.Pending,
            PlantCode = header.PlantCode,
            CultureCode = header.CultureCode,
            TenantCode = header.TenantCode,
            CompanyCode = header.CompanyCode
        };
    }

    /// <summary>
    /// 落库并发起审批。流程不存在时删掉待审行。
    /// </summary>
    /// <param name="entity">变更履历</param>
    /// <returns>已提交的履历</returns>
    private async Task<TaktProductionPlanChangeDto> SubmitAsync(TaktProductionPlanChange entity)
    {
        entity = await _changeRepository.CreateAsync(entity);
        try
        {
            await _approvalFlowSubmitService.Value.SubmitForApprovalByTableAsync(
                TaktProductionPlanChange.TableName,
                entity.Id,
                TaktProductionPlanChange.ProcessKeyName);
        }
        catch
        {
            await _changeRepository.DeleteAsync(entity.Id);
            throw;
        }
        var saved = await _changeRepository.GetByIdAsync(entity.Id) ?? entity;
        return saved.Adapt<TaktProductionPlanChangeDto>();
    }

    /// <summary>
    /// 有效明细
    /// </summary>
    /// <param name="lineId">明细 ID</param>
    /// <returns>明细</returns>
    private async Task<TaktProductionPlanLine> RequireActiveLineAsync(long lineId)
    {
        var line = await _lineRepository.GetByIdAsync(lineId);
        if (line == null || line.IsObsolete == 1)
        {
            throw new TaktBusinessException("生产计划明细不存在");
        }
        return line;
    }

    /// <summary>
    /// 生产计划主表
    /// </summary>
    /// <param name="headerId">主表 ID</param>
    /// <returns>主表</returns>
    private async Task<TaktProductionPlanHeader> RequireHeaderAsync(long headerId)
    {
        var header = await _headerRepository.GetByIdAsync(headerId);
        if (header == null)
        {
            throw new TaktBusinessException("生产计划不存在");
        }
        return header;
    }

    /// <summary>
    /// 同一主表只允许一张未结束的变更
    /// </summary>
    /// <param name="headerId">主表 ID</param>
    /// <returns>任务</returns>
    private async Task EnsureNoOpenChangeAsync(long headerId)
    {
        var pending = (int)TaktApprovalStatus.Pending;
        var running = (int)TaktApprovalStatus.InProgress;
        var open = await _changeRepository.FirstAsync(x =>
            x.ProductionPlanHeaderId == headerId
            && (x.ApprovalStatus == pending || x.ApprovalStatus == running));
        if (open != null)
        {
            throw new TaktBusinessException("该生产计划已有审批中的变更");
        }
    }

    /// <summary>
    /// 完工日期不能早于开工日期
    /// </summary>
    /// <param name="start">开工日期</param>
    /// <param name="end">完工日期</param>
    private static void EnsureDateOrder(DateTime? start, DateTime? end)
    {
        if (start.HasValue && end.HasValue && end.Value < start.Value)
        {
            throw new TaktBusinessException("计划完工日期不能早于计划开工日期");
        }
    }

    /// <summary>
    /// 编码类字段去空白并限制长度
    /// </summary>
    /// <param name="value">原文</param>
    /// <param name="label">字段名</param>
    /// <param name="maxLength">最大长度</param>
    /// <returns>去空白后的文本</returns>
    private static string RequireCode(string? value, string label, int maxLength)
    {
        var text = (value ?? string.Empty).Trim();
        if (text.Length == 0 || text.Length > maxLength)
        {
            throw new TaktBusinessException($"{label}不能为空，且不超过 {maxLength} 个字符");
        }
        return text;
    }

    /// <summary>
    /// 当前登录人、理由和影响
    /// </summary>
    /// <param name="reason">变更理由</param>
    /// <param name="impact">可能影响</param>
    /// <returns>用户与两段说明</returns>
    private (long UserId, string UserName, string Reason, string Impact) RequireStatements(string? reason, string? impact)
    {
        var (userId, userName) = RequireChanger();
        var reasonText = RequireStatement(reason, "变更理由", ReasonMaxLength);
        var impactText = RequireStatement(impact, "可能影响", ImpactMaxLength);
        if (string.Equals(reasonText, impactText, StringComparison.Ordinal))
        {
            throw new TaktBusinessException("可能影响不能与变更理由相同");
        }
        return (userId, userName, reasonText, impactText);
    }

    /// <summary>
    /// 当前登录人
    /// </summary>
    /// <returns>用户 ID 与姓名</returns>
    private (long UserId, string UserName) RequireChanger()
    {
        var userId = GetCurrentUserIdForApproval();
        var name = (CurrentUserName ?? string.Empty).Trim();
        if (name.Length < 2)
        {
            name = userId.ToString(CultureInfo.InvariantCulture);
        }
        if (name.Length > 80)
        {
            name = name[..80];
        }
        return (userId, name);
    }

    /// <summary>
    /// 理由与影响必须是说明性文字
    /// </summary>
    /// <param name="value">原文</param>
    /// <param name="label">字段名</param>
    /// <param name="maxLength">最大长度</param>
    /// <returns>去空白后的文本</returns>
    private static string RequireStatement(string? value, string label, int maxLength)
    {
        var text = (value ?? string.Empty).Trim();
        if (text.Length < ReasonMinLength || text.Length > maxLength || !HasLetter.IsMatch(text))
        {
            throw new TaktBusinessException($"{label}须用文字说明，至少 {ReasonMinLength} 个字");
        }
        return text;
    }
}
