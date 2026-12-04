// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleChangeService.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：APS排程变更履历（理由与影响必填；审批通过后回写并升版本）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Takt.Application.Services.Workflow.FlowEngine.Business;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;

namespace Takt.Application.Services.Logistics.Manufacturing.Aps;

/// <summary>
/// APS 排程变更履历。调整、插单、移除必须留下变更人、理由、可能影响，并走已发布流程。
/// </summary>
public class TaktApsScheduleChangeService : TaktServiceBase, ITaktApsScheduleChangeService, ITaktApprovalFlowCompletedContributor
{
    private const int ReasonMinLength = 4;
    private const int ReasonMaxLength = 200;
    private const int ImpactMaxLength = 500;
    private const int PageSizeMax = 100;
    private static readonly Regex HasLetter = new(@"\p{L}", RegexOptions.Compiled);

    private readonly ITaktApprovalRepository<TaktApsScheduleChange> _changeRepository;
    private readonly ITaktCompanyRepository<TaktApsScheduleHeader> _headerRepository;
    private readonly ITaktCompanyRepository<TaktApsScheduleLine> _lineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly Lazy<TaktApprovalFlowSubmitService> _approvalFlowSubmitService;

    /// <summary>
    /// 审批数据源表名
    /// </summary>
    public string RelatedTableName => TaktApsScheduleChange.TableName;

    /// <summary>
    /// 初始化变更履历服务
    /// </summary>
    /// <param name="changeRepository">变更履历仓储</param>
    /// <param name="headerRepository">APS排程主仓储</param>
    /// <param name="lineRepository">APS排程明细仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="approvalFlowSubmitService">按表提交审批</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktApsScheduleChangeService(
        ITaktApprovalRepository<TaktApsScheduleChange> changeRepository,
        ITaktCompanyRepository<TaktApsScheduleHeader> headerRepository,
        ITaktCompanyRepository<TaktApsScheduleLine> lineRepository,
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
    public async Task<TaktPagedResult<TaktApsScheduleChangeDto>> GetApsScheduleChangeListAsync(TaktApsScheduleChangeQueryDto queryDto)
    {
        queryDto ??= new TaktApsScheduleChangeQueryDto();
        var pageIndex = Math.Max(1, queryDto.PageIndex);
        var pageSize = Math.Min(PageSizeMax, Math.Max(1, queryDto.PageSize));
        if (queryDto.ApsScheduleHeaderId is not > 0 && queryDto.ApsScheduleLineId is not > 0)
        {
            return TaktPagedResult<TaktApsScheduleChangeDto>.Create([], 0, pageIndex, pageSize);
        }
        var (data, total) = await _changeRepository.GetPagedAsync(pageIndex, pageSize, QueryExpression(queryDto));
        return TaktPagedResult<TaktApsScheduleChangeDto>.Create(
            data.Adapt<List<TaktApsScheduleChangeDto>>(),
            total,
            pageIndex,
            pageSize);
    }

    /// <summary>
    /// 提交数量、时间或优先级调整并发起审批
    /// </summary>
    /// <param name="dto">变更内容</param>
    /// <returns>履历</returns>
    public async Task<TaktApsScheduleChangeDto> CreateApsScheduleChangeAsync(TaktApsScheduleChangeCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        EnsurePriority(dto.Priority);
        EnsureTimeOrder(dto.PlanStartTime, dto.PlanEndTime);
        var line = await RequireActiveLineAsync(dto.ApsScheduleLineId);
        var header = await RequireHeaderAsync(line.ApsScheduleHeaderId);
        if (dto.PlanQuantity == line.PlanQuantity
            && dto.PlanStartTime == line.PlanStartTime
            && dto.PlanEndTime == line.PlanEndTime
            && dto.Priority == line.Priority)
        {
            throw new TaktBusinessException("变更后的数量、时间和优先级与当前相同");
        }
        var prepared = await PrepareAsync(header, dto.ChangeReason, dto.ImpactDescription);
        var entity = NewChange(header, prepared, TaktApsScheduleChange.ChangeKindAdjust);
        CopyLineIdentity(entity, line);
        entity.PreviousQuantity = line.PlanQuantity;
        entity.PlanQuantity = dto.PlanQuantity;
        entity.PreviousPlanStartTime = line.PlanStartTime;
        entity.PlanStartTime = dto.PlanStartTime;
        entity.PreviousPlanEndTime = line.PlanEndTime;
        entity.PlanEndTime = dto.PlanEndTime;
        entity.PreviousPriority = line.Priority;
        entity.Priority = dto.Priority;
        return await SubmitAsync(entity);
    }

    /// <summary>
    /// 提交插单并发起审批
    /// </summary>
    /// <param name="dto">插单内容</param>
    /// <returns>履历</returns>
    public async Task<TaktApsScheduleChangeDto> CreateApsScheduleInsertAsync(TaktApsScheduleInsertCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var header = await RequireHeaderAsync(dto.ApsScheduleHeaderId);
        EnsurePriority(dto.Priority);
        EnsureTimeOrder(dto.PlanStartTime, dto.PlanEndTime);
        if (dto.PlanQuantity <= 0)
        {
            throw new TaktBusinessException("插单数量必须大于 0");
        }
        var prepared = await PrepareAsync(header, dto.ChangeReason, dto.ImpactDescription);
        var entity = NewChange(header, prepared, TaktApsScheduleChange.ChangeKindInsert);
        entity.WorkOrderCode = RequireCode(dto.WorkOrderCode, "生产工单编码", 12);
        entity.ProductCode = RequireCode(dto.ProductCode, "产品编码", 50);
        entity.ProductName = RequireCode(dto.ProductName, "产品名称", 200);
        entity.ProcessCode = RequireCode(dto.ProcessCode, "工序编码", 4);
        entity.ProcessName = RequireCode(dto.ProcessName, "工序名称", 70);
        entity.PlanQuantity = dto.PlanQuantity;
        entity.PlanStartTime = dto.PlanStartTime;
        entity.PlanEndTime = dto.PlanEndTime;
        entity.Priority = dto.Priority;
        return await SubmitAsync(entity);
    }

    /// <summary>
    /// 提交移除并发起审批
    /// </summary>
    /// <param name="dto">移除内容</param>
    /// <returns>履历</returns>
    public async Task<TaktApsScheduleChangeDto> CreateApsScheduleRemoveAsync(TaktApsScheduleRemoveCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var line = await RequireActiveLineAsync(dto.ApsScheduleLineId);
        var header = await RequireHeaderAsync(line.ApsScheduleHeaderId);
        var prepared = await PrepareAsync(header, dto.ChangeReason, dto.ImpactDescription);
        var entity = NewChange(header, prepared, TaktApsScheduleChange.ChangeKindRemove);
        CopyLineIdentity(entity, line);
        entity.PreviousQuantity = line.PlanQuantity;
        entity.PlanQuantity = line.PlanQuantity;
        entity.PreviousPlanStartTime = line.PlanStartTime;
        entity.PlanStartTime = line.PlanStartTime;
        entity.PreviousPlanEndTime = line.PlanEndTime;
        entity.PlanEndTime = line.PlanEndTime;
        entity.PreviousPriority = line.Priority;
        entity.Priority = line.Priority;
        return await SubmitAsync(entity);
    }

    /// <summary>
    /// 写入初次建立的基准履历（已通过，不发起审批）
    /// </summary>
    /// <param name="line">已持久化的明细</param>
    /// <returns>任务</returns>
    public async Task RecordApsScheduleBaselineAsync(TaktApsScheduleLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.Id <= 0)
        {
            return;
        }
        var header = await _headerRepository.GetByIdAsync(line.ApsScheduleHeaderId);
        if (header == null || header.ScheduleType == TaktApsScheduleChange.RushScheduleType)
        {
            return;
        }
        var exists = await _changeRepository.FirstAsync(x =>
            x.ApsScheduleLineId == line.Id && x.ScheduleVersionNo == 1 && x.ChangeKind == TaktApsScheduleChange.ChangeKindAdjust);
        if (exists != null)
        {
            return;
        }
        var (userId, userName) = RequireChanger();
        var entity = new TaktApsScheduleChange
        {
            ApsScheduleHeaderId = header.Id,
            ApsScheduleLineId = line.Id,
            ApsScheduleCode = header.ScheduleCode,
            ChangeKind = TaktApsScheduleChange.ChangeKindAdjust,
            PreviousVersionNo = 0,
            ScheduleVersionNo = 1,
            WorkOrderCode = line.WorkOrderCode,
            ProductCode = line.ProductCode,
            ProductName = line.ProductName,
            ProcessCode = line.ProcessCode,
            ProcessName = line.ProcessName,
            PlanQuantity = line.PlanQuantity,
            PlanStartTime = line.PlanStartTime,
            PlanEndTime = line.PlanEndTime,
            Priority = line.Priority,
            ChangeReason = "初次建立该工序的排程",
            ImpactDescription = "作为当前排程版本的基准，此后调整、插单和移除须另行审批",
            ChangedBy = userId,
            ChangedByName = userName,
            ApprovalStatus = (int)TaktApprovalStatus.Approved,
            PlantCode = header.PlantCode,
            CultureCode = header.CultureCode,
            TenantCode = header.TenantCode,
            CompanyCode = header.CompanyCode
        };
        await _changeRepository.CreateAsync(entity);
        if (header.ScheduleVersionNo < 1)
        {
            header.ScheduleVersionNo = 1;
            await _headerRepository.UpdateAsync(header);
        }
    }

    /// <summary>
    /// 审批通过后回写明细并提升排程版本号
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
        var header = await _headerRepository.GetByIdAsync(change.ApsScheduleHeaderId);
        if (header == null)
        {
            return;
        }
        if (change.ChangeKind == TaktApsScheduleChange.ChangeKindInsert)
        {
            await ApplyInsertAsync(change, header);
            return;
        }
        var line = await _lineRepository.GetByIdAsync(change.ApsScheduleLineId);
        if (line == null)
        {
            return;
        }
        if (change.ChangeKind == TaktApsScheduleChange.ChangeKindRemove)
        {
            if (line.IsObsolete != 1)
            {
                line.IsObsolete = 1;
                await _lineRepository.UpdateAsync(line);
            }
        }
        else if (line.PlanQuantity != change.PlanQuantity
            || line.PlanStartTime != change.PlanStartTime
            || line.PlanEndTime != change.PlanEndTime
            || line.Priority != change.Priority)
        {
            line.PlanQuantity = change.PlanQuantity;
            if (change.PlanStartTime.HasValue)
            {
                line.PlanStartTime = change.PlanStartTime.Value;
            }
            if (change.PlanEndTime.HasValue)
            {
                line.PlanEndTime = change.PlanEndTime.Value;
            }
            line.Priority = change.Priority;
            await _lineRepository.UpdateAsync(line);
        }
        await RaiseVersionAsync(header, change.ScheduleVersionNo);
    }

    /// <summary>
    /// 审批通过后新增插单明细
    /// </summary>
    /// <param name="change">变更履历</param>
    /// <param name="header">排程主表</param>
    /// <returns>任务</returns>
    private async Task ApplyInsertAsync(TaktApsScheduleChange change, TaktApsScheduleHeader header)
    {
        if (change.ApsScheduleLineId > 0)
        {
            await RaiseVersionAsync(header, change.ScheduleVersionNo);
            return;
        }
        if (!change.PlanStartTime.HasValue || !change.PlanEndTime.HasValue)
        {
            return;
        }
        var maxLine = await _lineRepository.GetMaxIntAsync(
            x => x.TenantCode == header.TenantCode && x.CompanyCode == header.CompanyCode && x.ApsScheduleHeaderId == header.Id,
            x => x.LineNumber);
        var businessCode = string.IsNullOrWhiteSpace(header.ScheduleCode) ? header.Id.ToString() : header.ScheduleCode;
        var line = new TaktApsScheduleLine
        {
            ApsScheduleHeaderId = header.Id,
            ApsScheduleCode = header.ScheduleCode,
            LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine),
            WorkOrderCode = change.WorkOrderCode,
            ProductCode = change.ProductCode,
            ProductName = change.ProductName,
            ProcessCode = change.ProcessCode,
            ProcessName = change.ProcessName,
            PlanQuantity = change.PlanQuantity,
            PlanStartTime = change.PlanStartTime.Value,
            PlanEndTime = change.PlanEndTime.Value,
            Priority = change.Priority,
            IsObsolete = 0,
            PlantCode = header.PlantCode,
            CultureCode = header.CultureCode,
            TenantCode = header.TenantCode,
            CompanyCode = header.CompanyCode
        };
        line = await _lineRepository.CreateAsync(line);
        change.ApsScheduleLineId = line.Id;
        await _changeRepository.UpdateAsync(change);
        await RaiseVersionAsync(header, change.ScheduleVersionNo);
    }

    /// <summary>
    /// 版本号只升不降
    /// </summary>
    /// <param name="header">排程主表</param>
    /// <param name="versionNo">变更后版本号</param>
    /// <returns>任务</returns>
    private async Task RaiseVersionAsync(TaktApsScheduleHeader header, int versionNo)
    {
        if (header.ScheduleVersionNo >= versionNo)
        {
            return;
        }
        header.ScheduleVersionNo = versionNo;
        await _headerRepository.UpdateAsync(header);
    }

    /// <summary>
    /// 把明细身份抄到履历
    /// </summary>
    /// <param name="entity">变更履历</param>
    /// <param name="line">排程明细</param>
    private static void CopyLineIdentity(TaktApsScheduleChange entity, TaktApsScheduleLine line)
    {
        entity.ApsScheduleLineId = line.Id;
        entity.WorkOrderCode = line.WorkOrderCode;
        entity.ProductCode = line.ProductCode;
        entity.ProductName = line.ProductName;
        entity.ProcessCode = line.ProcessCode;
        entity.ProcessName = line.ProcessName;
    }

    /// <summary>
    /// 构建查询
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>表达式</returns>
    private static Expression<Func<TaktApsScheduleChange, bool>> QueryExpression(TaktApsScheduleChangeQueryDto queryDto)
    {
        var exp = Expressionable.Create<TaktApsScheduleChange>();
        if (queryDto.ApsScheduleHeaderId is > 0)
        {
            var headerId = queryDto.ApsScheduleHeaderId.Value;
            exp = exp.And(x => x.ApsScheduleHeaderId == headerId);
        }
        if (queryDto.ApsScheduleLineId is > 0)
        {
            var lineId = queryDto.ApsScheduleLineId.Value;
            exp = exp.And(x => x.ApsScheduleLineId == lineId);
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WorkOrderCode))
        {
            var workOrderCode = queryDto.WorkOrderCode.Trim();
            exp = exp.And(x => x.WorkOrderCode == workOrderCode);
        }
        return exp.ToExpression();
    }

    /// <summary>
    /// 校验主表并取下一版本
    /// </summary>
    /// <param name="header">排程主表</param>
    /// <param name="reason">变更理由</param>
    /// <param name="impact">可能影响</param>
    /// <returns>提交所需的人、理由和版本</returns>
    private async Task<(long UserId, string UserName, string Reason, string Impact, int PreviousVersion, int NextVersion)> PrepareAsync(
        TaktApsScheduleHeader header,
        string? reason,
        string? impact)
    {
        var statement = RequireStatements(reason, impact);
        await EnsureNoOpenChangeAsync(header.Id);
        var current = header.ScheduleVersionNo < 1 ? 1 : header.ScheduleVersionNo;
        return (statement.UserId, statement.UserName, statement.Reason, statement.Impact, current, current + 1);
    }

    /// <summary>
    /// 组装待提交履历
    /// </summary>
    /// <param name="header">排程主表</param>
    /// <param name="prepared">提交上下文</param>
    /// <param name="changeKind">变更类型</param>
    /// <returns>未持久化的履历</returns>
    private static TaktApsScheduleChange NewChange(
        TaktApsScheduleHeader header,
        (long UserId, string UserName, string Reason, string Impact, int PreviousVersion, int NextVersion) prepared,
        int changeKind)
    {
        return new TaktApsScheduleChange
        {
            ApsScheduleHeaderId = header.Id,
            ApsScheduleCode = header.ScheduleCode,
            ChangeKind = changeKind,
            PreviousVersionNo = prepared.PreviousVersion,
            ScheduleVersionNo = prepared.NextVersion,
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
    private async Task<TaktApsScheduleChangeDto> SubmitAsync(TaktApsScheduleChange entity)
    {
        entity = await _changeRepository.CreateAsync(entity);
        try
        {
            await _approvalFlowSubmitService.Value.SubmitForApprovalByTableAsync(
                TaktApsScheduleChange.TableName,
                entity.Id,
                TaktApsScheduleChange.ProcessKeyName);
        }
        catch
        {
            await _changeRepository.DeleteAsync(entity.Id);
            throw;
        }
        var saved = await _changeRepository.GetByIdAsync(entity.Id) ?? entity;
        return saved.Adapt<TaktApsScheduleChangeDto>();
    }

    /// <summary>
    /// 有效明细
    /// </summary>
    /// <param name="lineId">明细 ID</param>
    /// <returns>明细</returns>
    private async Task<TaktApsScheduleLine> RequireActiveLineAsync(long lineId)
    {
        var line = await _lineRepository.GetByIdAsync(lineId);
        if (line == null || line.IsObsolete == 1)
        {
            throw new TaktBusinessException("APS排程明细不存在");
        }
        return line;
    }

    /// <summary>
    /// 排程主表
    /// </summary>
    /// <param name="headerId">主表 ID</param>
    /// <returns>主表</returns>
    private async Task<TaktApsScheduleHeader> RequireHeaderAsync(long headerId)
    {
        var header = await _headerRepository.GetByIdAsync(headerId);
        if (header == null)
        {
            throw new TaktBusinessException("APS排程不存在");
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
            x.ApsScheduleHeaderId == headerId
            && (x.ApprovalStatus == pending || x.ApprovalStatus == running));
        if (open != null)
        {
            throw new TaktBusinessException("该排程已有审批中的变更");
        }
    }

    /// <summary>
    /// 优先级只允许 0、1、2
    /// </summary>
    /// <param name="priority">优先级</param>
    private static void EnsurePriority(int priority)
    {
        if (priority is < 0 or > 2)
        {
            throw new TaktBusinessException("优先级只允许普通、紧急、特急");
        }
    }

    /// <summary>
    /// 计划结束时间必须晚于开始时间
    /// </summary>
    /// <param name="start">开始时间</param>
    /// <param name="end">结束时间</param>
    private static void EnsureTimeOrder(DateTime start, DateTime end)
    {
        if (end <= start)
        {
            throw new TaktBusinessException("计划结束时间必须晚于计划开始时间");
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
