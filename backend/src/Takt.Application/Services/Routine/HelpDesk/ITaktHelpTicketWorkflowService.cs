// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Routine.HelpDesk
// 文件名称：ITaktHelpTicketWorkflowService.cs
// 创建时间：2026-06-10
// 创建人：Takt365(Cursor AI)
// 功能描述：服务台工单 ITSM 工作流 / 门户专用服务接口（手工维护，generate-all 勿覆盖）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Shared.Models;

namespace Takt.Application.Services.Routine.HelpDesk;

/// <summary>
/// 服务台工单 ITSM 工作流 / 门户服务接口
/// </summary>
public interface ITaktHelpTicketWorkflowService
{
    /// <summary>
    /// 获取当前用户提交的工单列表（分页）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktHelpTicketHeaderDto>> GetMyTicketListAsync(TaktHelpTicketHeaderQueryDto queryDto);

    /// <summary>
    /// 获取当前用户提交的工单详情
    /// </summary>
    /// <param name="id">工单 ID</param>
    /// <returns>DTO</returns>
    Task<TaktHelpTicketHeaderDto?> GetMyTicketByIdAsync(long id);

    /// <summary>
    /// 门户用户提交工单
    /// </summary>
    /// <param name="dto">提交 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktHelpTicketHeaderDto> SubmitTicketAsync(TaktHelpTicketSubmitDto dto);

    /// <summary>
    /// 邮件/API 渠道建单
    /// </summary>
    /// <param name="dto">渠道建单 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktHelpTicketHeaderDto> CreateTicketFromChannelAsync(TaktHelpTicketCreateFromChannelDto dto);

    /// <summary>
    /// 指派或领取工单
    /// </summary>
    /// <param name="dto">指派 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktHelpTicketHeaderDto> AssignTicketAsync(TaktHelpTicketAssignDto dto);

    /// <summary>
    /// 开始处理工单
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktHelpTicketHeaderDto> StartTicketProgressAsync(TaktHelpTicketWorkflowActionDto dto);

    /// <summary>
    /// 等待用户回复
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktHelpTicketHeaderDto> WaitForRequesterAsync(TaktHelpTicketWorkflowActionDto dto);

    /// <summary>
    /// 标记工单已解决
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktHelpTicketHeaderDto> ResolveTicketAsync(TaktHelpTicketWorkflowActionDto dto);

    /// <summary>
    /// 用户确认关闭工单
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktHelpTicketHeaderDto> ConfirmCloseTicketAsync(TaktHelpTicketWorkflowActionDto dto);

    /// <summary>
    /// 重新打开工单
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktHelpTicketHeaderDto> ReopenTicketAsync(TaktHelpTicketWorkflowActionDto dto);

    /// <summary>
    /// 添加工单回复（会话）
    /// </summary>
    /// <param name="dto">回复 DTO</param>
    /// <returns>回复 DTO</returns>
    Task<TaktHelpTicketReplyDto> ReplyTicketAsync(TaktHelpTicketSessionReplyCreateDto dto);

    /// <summary>
    /// 获取工单回复列表（分页）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktHelpTicketReplyDto>> GetTicketReplyListAsync(TaktHelpTicketReplyQueryDto queryDto);
}
