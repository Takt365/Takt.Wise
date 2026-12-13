// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Routine.HelpDesk
// 文件名称：TaktHelpTicketWorkflowService.cs
// 创建时间：2026-06-10
// 创建人：Takt365(Cursor AI)
// 功能描述：服务台工单 ITSM 工作流 / 门户服务（手工维护，generate-all 勿覆盖）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Domain.Entities.Routine.HelpDesk;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Constants;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Services.Routine.HelpDesk;

/// <summary>
/// 服务台工单 ITSM 工作流 / 门户服务
/// </summary>
public class TaktHelpTicketWorkflowService : TaktServiceBase, ITaktHelpTicketWorkflowService
{
    private readonly ITaktCompanyRepository<TaktHelpTicketHeader> _ticketRepository;
    private readonly ITaktCompanyRepository<TaktHelpTicketReply> _ticketReplyRepository;
    private readonly ITaktCompanyRepository<TaktHelpTicketCategoryAssign> _categoryAssignRepository;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly ITaktHelpTicketHeaderService _helpTicketHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="ticketRepository">工单仓储</param>
    /// <param name="ticketReplyRepository">工单回复仓储</param>
    /// <param name="categoryAssignRepository">分类默认处理人仓储</param>
    /// <param name="numberingGenerator">业务编号生成器</param>
    /// <param name="helpTicketHeaderService">工单 CRUD 服务</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktHelpTicketWorkflowService(
        ITaktCompanyRepository<TaktHelpTicketHeader> ticketRepository,
        ITaktCompanyRepository<TaktHelpTicketReply> ticketReplyRepository,
        ITaktCompanyRepository<TaktHelpTicketCategoryAssign> categoryAssignRepository,
        ITaktNumberingGenerator numberingGenerator,
        ITaktHelpTicketHeaderService helpTicketHeaderService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _ticketRepository = ticketRepository;
        _ticketReplyRepository = ticketReplyRepository;
        _categoryAssignRepository = categoryAssignRepository;
        _numberingGenerator = numberingGenerator;
        _helpTicketHeaderService = helpTicketHeaderService;
    }

    /// <summary>
    /// 获取当前用户提交的工单列表（分页）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktHelpTicketHeaderDto>> GetMyTicketListAsync(TaktHelpTicketHeaderQueryDto queryDto)
    {
        EnsureThreeLayerContext();
        if (!CurrentUserId.HasValue || CurrentUserId.Value <= 0)
        {
            ThrowBusinessException("无法确定当前用户");
        }
        queryDto.SubmitterId = CurrentUserId.Value;
        return await _helpTicketHeaderService.GetTicketListAsync(queryDto);
    }

    /// <summary>
    /// 获取当前用户提交的工单详情
    /// </summary>
    /// <param name="id">工单 ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktHelpTicketHeaderDto?> GetMyTicketByIdAsync(long id)
    {
        EnsureThreeLayerContext();
        if (!CurrentUserId.HasValue || CurrentUserId.Value <= 0)
        {
            ThrowBusinessException("无法确定当前用户");
        }
        var entity = await GetTicketEntityAsync(id);
        if (entity == null || entity.SubmitterId != CurrentUserId.Value)
        {
            return null;
        }
        return entity.Adapt<TaktHelpTicketHeaderDto>();
    }

    /// <summary>
    /// 门户用户提交工单
    /// </summary>
    /// <param name="dto">提交 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktHelpTicketHeaderDto> SubmitTicketAsync(TaktHelpTicketSubmitDto dto)
    {
        EnsureThreeLayerContext();
        if (!CurrentUserId.HasValue || CurrentUserId.Value <= 0)
        {
            ThrowBusinessException("无法确定当前用户");
        }
        var createDto = await BuildCreateDtoAsync(
            dto,
            ticketSource: 0,
            submitterId: CurrentUserId.Value,
            submitterName: CurrentUserName,
            remark: dto.Remark);
        var created = await _helpTicketHeaderService.CreateTicketAsync(createDto);
        var entity = await GetTicketEntityOrThrowAsync(created.HelpTicketHeaderId);
        await TryAutoAssignAsync(entity);
        return await _helpTicketHeaderService.GetTicketByIdAsync(entity.Id) ?? created;
    }

    /// <summary>
    /// 邮件/API 渠道建单
    /// </summary>
    /// <param name="dto">渠道建单 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktHelpTicketHeaderDto> CreateTicketFromChannelAsync(TaktHelpTicketCreateFromChannelDto dto)
    {
        EnsureThreeLayerContext();
        long submitterId;
        string? submitterName;
        if (dto.SubmitterId.HasValue && dto.SubmitterId.Value > 0)
        {
            submitterId = dto.SubmitterId.Value;
            submitterName = dto.SubmitterName;
        }
        else if (CurrentUserId.HasValue && CurrentUserId.Value > 0)
        {
            submitterId = CurrentUserId.Value;
            submitterName = CurrentUserName;
        }
        else
        {
            ThrowBusinessException("渠道建单须指定提交人或登录用户");
            return null!;
        }
        var remark = dto.Remark;
        if (!string.IsNullOrWhiteSpace(dto.ExternalMessageId))
        {
            remark = string.IsNullOrWhiteSpace(remark)
                ? $"ExternalId={dto.ExternalMessageId}"
                : $"{remark}; ExternalId={dto.ExternalMessageId}";
        }
        var createDto = await BuildCreateDtoAsync(dto, dto.TicketSource, submitterId, submitterName, remark);
        var created = await _helpTicketHeaderService.CreateTicketAsync(createDto);
        var entity = await GetTicketEntityOrThrowAsync(created.HelpTicketHeaderId);
        await TryAutoAssignAsync(entity);
        return await _helpTicketHeaderService.GetTicketByIdAsync(entity.Id) ?? created;
    }

    /// <summary>
    /// 指派或领取工单
    /// </summary>
    /// <param name="dto">指派 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktHelpTicketHeaderDto> AssignTicketAsync(TaktHelpTicketAssignDto dto)
    {
        var entity = await GetTicketEntityOrThrowAsync(dto.HelpTicketHeaderId);
        var current = GetNormalizedStatus(entity);
        if (!TaktHelpTicketHeaderWorkflowHelper.CanPickOrAssign(current))
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketStatusTransitionInvalid);
        }
        var assigneeId = dto.AssigneeId ?? CurrentUserId;
        if (!assigneeId.HasValue || assigneeId.Value <= 0)
        {
            ThrowBusinessException("须指定处理人或登录后领取");
        }
        entity.AssigneeId = assigneeId;
        entity.AssigneeName = dto.AssigneeName ?? CurrentUserName;
        var target = dto.StartImmediately
            ? TaktHelpTicketHeaderConstants.InProgress
            : TaktHelpTicketHeaderConstants.Assigned;
        await TransitionTicketStatusAsync(entity, current, target);
        return await _helpTicketHeaderService.GetTicketByIdAsync(entity.Id)
            ?? throw new TaktBusinessException("工单不存在");
    }

    /// <summary>
    /// 开始处理工单
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktHelpTicketHeaderDto> StartTicketProgressAsync(TaktHelpTicketWorkflowActionDto dto)
    {
        var entity = await GetTicketEntityOrThrowAsync(dto.HelpTicketHeaderId);
        EnsureAssigneeOrAgent(entity);
        var current = GetNormalizedStatus(entity);
        if (!TaktHelpTicketHeaderWorkflowHelper.CanStartProgress(current))
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketStatusTransitionInvalid);
        }
        await TransitionTicketStatusAsync(entity, current, TaktHelpTicketHeaderConstants.InProgress);
        return await _helpTicketHeaderService.GetTicketByIdAsync(entity.Id)
            ?? throw new TaktBusinessException("工单不存在");
    }

    /// <summary>
    /// 等待用户回复
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktHelpTicketHeaderDto> WaitForRequesterAsync(TaktHelpTicketWorkflowActionDto dto)
    {
        var entity = await GetTicketEntityOrThrowAsync(dto.HelpTicketHeaderId);
        EnsureAssigneeOrAgent(entity);
        var current = GetNormalizedStatus(entity);
        if (!TaktHelpTicketHeaderWorkflowHelper.CanWaitForRequester(current))
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketStatusTransitionInvalid);
        }
        await TransitionTicketStatusAsync(entity, current, TaktHelpTicketHeaderConstants.PendingConfirm);
        return await _helpTicketHeaderService.GetTicketByIdAsync(entity.Id)
            ?? throw new TaktBusinessException("工单不存在");
    }

    /// <summary>
    /// 标记工单已解决
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktHelpTicketHeaderDto> ResolveTicketAsync(TaktHelpTicketWorkflowActionDto dto)
    {
        var entity = await GetTicketEntityOrThrowAsync(dto.HelpTicketHeaderId);
        EnsureAssigneeOrAgent(entity);
        var current = GetNormalizedStatus(entity);
        if (!TaktHelpTicketHeaderWorkflowHelper.CanResolve(current))
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketStatusTransitionInvalid);
        }
        entity.ResolvedAt = DateTime.Now;
        await TransitionTicketStatusAsync(entity, current, TaktHelpTicketHeaderConstants.Completed);
        return await _helpTicketHeaderService.GetTicketByIdAsync(entity.Id)
            ?? throw new TaktBusinessException("工单不存在");
    }

    /// <summary>
    /// 用户确认关闭工单
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktHelpTicketHeaderDto> ConfirmCloseTicketAsync(TaktHelpTicketWorkflowActionDto dto)
    {
        var entity = await GetTicketEntityOrThrowAsync(dto.HelpTicketHeaderId);
        EnsureSubmitter(entity);
        var current = GetNormalizedStatus(entity);
        if (!TaktHelpTicketHeaderWorkflowHelper.CanConfirmClose(current))
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketStatusTransitionInvalid);
        }
        entity.ClosedAt = DateTime.Now;
        await TransitionTicketStatusAsync(entity, current, TaktHelpTicketHeaderConstants.Closed);
        return await _helpTicketHeaderService.GetTicketByIdAsync(entity.Id)
            ?? throw new TaktBusinessException("工单不存在");
    }

    /// <summary>
    /// 重新打开工单
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktHelpTicketHeaderDto> ReopenTicketAsync(TaktHelpTicketWorkflowActionDto dto)
    {
        var entity = await GetTicketEntityOrThrowAsync(dto.HelpTicketHeaderId);
        var current = GetNormalizedStatus(entity);
        if (!TaktHelpTicketHeaderWorkflowHelper.CanReopen(current))
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketStatusTransitionInvalid);
        }
        if (current == TaktHelpTicketHeaderConstants.Completed)
        {
            EnsureSubmitter(entity);
        }
        entity.ResolvedAt = null;
        entity.ClosedAt = null;
        await TransitionTicketStatusAsync(entity, current, TaktHelpTicketHeaderConstants.Reopened);
        return await _helpTicketHeaderService.GetTicketByIdAsync(entity.Id)
            ?? throw new TaktBusinessException("工单不存在");
    }

    /// <summary>
    /// 添加工单回复（会话）
    /// </summary>
    /// <param name="dto">回复 DTO</param>
    /// <returns>回复 DTO</returns>
    public async Task<TaktHelpTicketReplyDto> ReplyTicketAsync(TaktHelpTicketSessionReplyCreateDto dto)
    {
        EnsureThreeLayerContext();
        var content = !string.IsNullOrWhiteSpace(dto.TicketContent)
            ? dto.TicketContent
            : dto.Content;
        if (string.IsNullOrWhiteSpace(content))
        {
            ThrowBusinessException("回复内容不能为空");
        }
        var entity = await GetTicketEntityOrThrowAsync(dto.HelpTicketHeaderId);
        var status = GetNormalizedStatus(entity);
        if (status == TaktHelpTicketHeaderConstants.Closed)
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketClosedReadonly);
        }
        var isSubmitter = CurrentUserId.HasValue && entity.SubmitterId == CurrentUserId.Value;
        var isAssignee = entity.AssigneeId.HasValue && CurrentUserId.HasValue && entity.AssigneeId == CurrentUserId.Value;
        var isInternal = dto.IsInternal == 1;
        if (isInternal)
        {
            if (!isAssignee)
            {
                ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketAssigneeOnly);
            }
        }
        else if (!isSubmitter && !isAssignee)
        {
            ThrowBusinessException("仅提交人或处理人可回复");
        }
        var authorType = isSubmitter && !isAssignee ? 1 : 0;
        if (isInternal)
        {
            authorType = 0;
        }
        var reply = new TaktHelpTicketReply
        {
            HelpTicketHeaderId = entity.Id,
            AuthorType = authorType,
            AuthorId = CurrentUserId ?? 0,
            AuthorName = CurrentUserName,
            TicketReplyContent = content.Trim(),
            Attachments = dto.Attachments,
            IsInternal = isInternal ? 1 : 0,
        };
        reply = await _ticketReplyRepository.CreateAsync(reply);
        if (authorType == 0 && !entity.FirstResponseAt.HasValue)
        {
            entity.FirstResponseAt = DateTime.Now;
            await _ticketRepository.UpdateAsync(entity);
        }
        if (TaktHelpTicketHeaderWorkflowHelper.ShouldResumeAfterReply(status, authorType))
        {
            await TransitionTicketStatusAsync(entity, status, TaktHelpTicketHeaderConstants.InProgress);
        }
        return reply.Adapt<TaktHelpTicketReplyDto>();
    }

    /// <summary>
    /// 获取工单回复列表（分页）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktHelpTicketReplyDto>> GetTicketReplyListAsync(TaktHelpTicketReplyQueryDto queryDto)
    {
        EnsureThreeLayerContext();
        if (!queryDto.HelpTicketHeaderId.HasValue || queryDto.HelpTicketHeaderId.Value <= 0)
        {
            ThrowBusinessException("工单ID无效");
        }
        var ticketEntity = await GetTicketEntityOrThrowAsync(queryDto.HelpTicketHeaderId.Value);
        EnsureTicketParticipant(ticketEntity);
        queryDto.PageIndex = TaktPagedClamp.NormalizePageIndex(queryDto.PageIndex);
        queryDto.PageSize = TaktPagedClamp.NormalizePageSize(queryDto.PageSize);
        var ticketId = queryDto.HelpTicketHeaderId.Value;
        Expression<Func<TaktHelpTicketReply, bool>> predicate = x =>
            x.HelpTicketHeaderId == ticketId
            && x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode;
        if (!queryDto.IncludeInternal)
        {
            predicate = x =>
                x.HelpTicketHeaderId == ticketId
                && x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.IsInternal == 0;
        }
        var (data, total) = await _ticketReplyRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktHelpTicketReplyDto>.Create(
            data.Adapt<List<TaktHelpTicketReplyDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 组装创建 DTO
    /// </summary>
    private async Task<TaktHelpTicketHeaderCreateDto> BuildCreateDtoAsync(
        TaktHelpTicketSubmitDto dto,
        int ticketSource,
        long submitterId,
        string? submitterName,
        string? remark)
    {
        return new TaktHelpTicketHeaderCreateDto
        {
            TenantCode = CurrentTenantCode,
            CompanyCode = CurrentCompanyCode,
            TicketCode = await GenerateTicketCodeAsync(),
            TicketTitle = dto.TicketTitle,
            TicketContent = dto.TicketContent,
            attachments = dto.attachments,
            Urgency = dto.Urgency,
            Impact = dto.Impact,
            Priority = TaktHelpTicketHeaderPriorityHelper.ResolvePriority(dto.Urgency, dto.Impact),
            CategoryCode = dto.CategoryCode,
            EquipCode = dto.EquipCode,
            EquipmentId = dto.EquipmentId,
            KnowledgeId = dto.KnowledgeId,
            TicketSource = ticketSource,
            SubmitterId = submitterId,
            SubmitterName = submitterName,
            TicketStatus = TaktHelpTicketHeaderConstants.New,
            Remark = remark,
        };
    }

    /// <summary>
    /// 获取工单实体（租户/公司隔离）
    /// </summary>
    private async Task<TaktHelpTicketHeader?> GetTicketEntityAsync(long id)
    {
        var entity = await _ticketRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity;
    }

    /// <summary>
    /// 获取工单或抛错
    /// </summary>
    private async Task<TaktHelpTicketHeader> GetTicketEntityOrThrowAsync(long id)
    {
        var entity = await GetTicketEntityAsync(id);
        if (entity == null)
        {
            ThrowValidationLocalized(TaktValidationI18nKeys.NotFound, "entity.helpticketheader._self");
        }
        return entity!;
    }

    /// <summary>
    /// 读取并规范化状态
    /// </summary>
    private static int GetNormalizedStatus(TaktHelpTicketHeader entity)
    {
        return TaktHelpTicketHeaderWorkflowHelper.NormalizeLegacyStatus(entity.TicketStatus);
    }

    /// <summary>
    /// 执行状态流转并写库
    /// </summary>
    private async Task TransitionTicketStatusAsync(TaktHelpTicketHeader entity, int current, int target)
    {
        if (!TaktHelpTicketHeaderWorkflowHelper.CanTransition(current, target))
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketStatusTransitionInvalid);
        }
        entity.TicketStatus = target;
        await _ticketRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 按分类默认处理人自动指派
    /// </summary>
    private async Task TryAutoAssignAsync(TaktHelpTicketHeader entity)
    {
        if (string.IsNullOrWhiteSpace(entity.CategoryCode))
        {
            return;
        }
        var assigns = await _categoryAssignRepository.GetListAsync(x =>
            x.CategoryCode == entity.CategoryCode
            && x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode);
        var assign = assigns.OrderBy(x => x.SortOrder).FirstOrDefault();
        if (assign == null)
        {
            return;
        }
        entity.AssigneeId = assign.AssigneeId;
        entity.AssigneeName = assign.AssigneeName;
        entity.TicketStatus = TaktHelpTicketHeaderConstants.Assigned;
        await _ticketRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 生成工单编码
    /// </summary>
    private async Task<string> GenerateTicketCodeAsync()
    {
        EnsureThreeLayerContext();
        try
        {
            var existingRows = await _ticketRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
            var outcome = await _numberingGenerator.GenerateNextAsync(
                TaktHelpTicketHeaderWorkflowHelper.TicketNumberRuleCode,
                existingRows.Select(x => (string?)x.TicketCode).ToList());
            if (!string.IsNullOrWhiteSpace(outcome.BusinessCode))
            {
                return outcome.BusinessCode;
            }
        }
        catch
        {
            // 规则缺失时走兜底
        }
        return $"TK{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";
    }

    /// <summary>
    /// 校验当前用户为提交人或处理人
    /// </summary>
    private void EnsureTicketParticipant(TaktHelpTicketHeader entity)
    {
        if (!CurrentUserId.HasValue)
        {
            ThrowBusinessException("无法确定当前用户");
        }
        var isSubmitter = entity.SubmitterId == CurrentUserId.Value;
        var isAssignee = entity.AssigneeId.HasValue && entity.AssigneeId == CurrentUserId.Value;
        if (!isSubmitter && !isAssignee)
        {
            ThrowBusinessException("仅提交人或处理人可访问");
        }
    }

    /// <summary>
    /// 校验当前用户为提交人
    /// </summary>
    private void EnsureSubmitter(TaktHelpTicketHeader entity)
    {
        if (!CurrentUserId.HasValue || entity.SubmitterId != CurrentUserId.Value)
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketSubmitterOnly);
        }
    }

    /// <summary>
    /// 校验当前用户为处理人（客服）
    /// </summary>
    private void EnsureAssigneeOrAgent(TaktHelpTicketHeader entity)
    {
        if (!entity.AssigneeId.HasValue || !CurrentUserId.HasValue || entity.AssigneeId != CurrentUserId.Value)
        {
            ThrowBusinessExceptionLocalized(TaktValidationI18nKeys.TicketAssigneeOnly);
        }
    }
}
