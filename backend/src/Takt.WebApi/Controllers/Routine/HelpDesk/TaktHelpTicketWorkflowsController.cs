// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Routine.HelpDesk
// 文件名称：TaktHelpTicketWorkflowsController.cs
// 创建时间：2026-06-10
// 创建人：Takt365(Cursor AI)
// 功能描述：服务台工单 ITSM 工作流 / 门户控制器（手工维护，generate-all 勿覆盖）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Application.Services.Routine.HelpDesk;
using Takt.Shared.Constants;
using Takt.Shared.Models;

namespace Takt.WebApi.Controllers.Routine.HelpDesk;

/// <summary>
/// 服务台工单 ITSM 工作流 / 门户控制器
/// </summary>
[ApiModule(2, "日常事务")]
[Route("api/[controller]", Name = "工单工作流")]
public class TaktHelpTicketWorkflowsController : TaktControllerBase
{
    private readonly ITaktHelpTicketWorkflowService _workflowService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="workflowService">工单工作流服务</param>
    public TaktHelpTicketWorkflowsController(ITaktHelpTicketWorkflowService workflowService)
    {
        _workflowService = workflowService;
    }

    /// <summary>
    /// 获取当前用户提交的工单列表（分页）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("routine:help:desk:my:ticket:list", "我的工单列表")]
    [HttpGet("my-tickets")]
    public async Task<IActionResult> GetMyTicketListAsync([FromQuery] TaktHelpTicketHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _workflowService.GetMyTicketListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取当前用户提交的工单详情
    /// </summary>
    /// <param name="id">工单 ID</param>
    /// <returns>工单 DTO</returns>
    [TaktPermission("routine:help:desk:my:ticket:list", "我的工单详情")]
    [HttpGet("my-tickets/{id:long}")]
    public async Task<IActionResult> GetMyTicketByIdAsync(long id)
    {
        try
        {
            var result = await _workflowService.GetMyTicketByIdAsync(id);
            if (result == null)
            {
                return NotFound("工单不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取当前用户工单的回复列表（分页，不含内部备注）
    /// </summary>
    /// <param name="id">工单 ID</param>
    /// <param name="queryDto">分页查询</param>
    /// <returns>分页结果</returns>
    [TaktPermission("routine:help:desk:my:ticket:list", "我的工单回复列表")]
    [HttpGet("my-tickets/{id:long}/replies")]
    public async Task<IActionResult> GetMyTicketReplyListAsync(long id, [FromQuery] TaktPagedQuery queryDto)
    {
        try
        {
            var replyQuery = new TaktHelpTicketReplyQueryDto
            {
                HelpTicketHeaderId = id,
                PageIndex = queryDto.PageIndex,
                PageSize = queryDto.PageSize,
                KeyWords = queryDto.KeyWords,
                IncludeInternal = false,
            };
            var result = await _workflowService.GetTicketReplyListAsync(replyQuery);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 门户用户回复自己的工单
    /// </summary>
    /// <param name="id">工单 ID</param>
    /// <param name="dto">回复 DTO</param>
    /// <returns>回复 DTO</returns>
    [TaktPermission("routine:help:desk:my:ticket:list", "我的工单回复")]
    [HttpPost("my-tickets/{id:long}/reply")]
    public async Task<IActionResult> ReplyMyTicketAsync(long id, [FromBody] TaktHelpTicketSessionReplyCreateDto dto)
    {
        try
        {
            dto.HelpTicketHeaderId = id;
            dto.IsInternal = 0;
            var result = await _workflowService.ReplyTicketAsync(dto);
            return Success(result, "回复成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 门户用户提交工单
    /// </summary>
    /// <param name="dto">提交 DTO</param>
    /// <returns>工单 DTO</returns>
    [TaktPermission("routine:help:desk:my:ticket:list", "提交工单")]
    [HttpPost("submit")]
    public async Task<IActionResult> SubmitTicketAsync([FromBody] TaktHelpTicketSubmitDto dto)
    {
        try
        {
            var result = await _workflowService.SubmitTicketAsync(dto);
            return Success(result, "提交成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 邮件/API 渠道建单
    /// </summary>
    /// <param name="dto">渠道建单 DTO</param>
    /// <returns>工单 DTO</returns>
    [TaktPermission("routine:help:desk:ticket:create", "渠道建单")]
    [HttpPost("channel")]
    public async Task<IActionResult> CreateTicketFromChannelAsync([FromBody] TaktHelpTicketCreateFromChannelDto dto)
    {
        try
        {
            var result = await _workflowService.CreateTicketFromChannelAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 指派或领取工单
    /// </summary>
    /// <param name="dto">指派 DTO</param>
    /// <returns>工单 DTO</returns>
    [TaktPermission("routine:help:desk:ticket:update", "指派工单")]
    [HttpPost("assign")]
    public async Task<IActionResult> AssignTicketAsync([FromBody] TaktHelpTicketAssignDto dto)
    {
        try
        {
            var result = await _workflowService.AssignTicketAsync(dto);
            return Success(result, "指派成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 开始处理工单
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>工单 DTO</returns>
    [TaktPermission("routine:help:desk:ticket:update", "开始处理工单")]
    [HttpPost("start")]
    public async Task<IActionResult> StartTicketProgressAsync([FromBody] TaktHelpTicketWorkflowActionDto dto)
    {
        try
        {
            var result = await _workflowService.StartTicketProgressAsync(dto);
            return Success(result, "操作成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 等待用户回复
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>工单 DTO</returns>
    [TaktPermission("routine:help:desk:ticket:update", "等待用户回复")]
    [HttpPost("wait")]
    public async Task<IActionResult> WaitForRequesterAsync([FromBody] TaktHelpTicketWorkflowActionDto dto)
    {
        try
        {
            var result = await _workflowService.WaitForRequesterAsync(dto);
            return Success(result, "操作成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 标记工单已解决
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>工单 DTO</returns>
    [TaktPermission("routine:help:desk:ticket:update", "解决工单")]
    [HttpPost("resolve")]
    public async Task<IActionResult> ResolveTicketAsync([FromBody] TaktHelpTicketWorkflowActionDto dto)
    {
        try
        {
            var result = await _workflowService.ResolveTicketAsync(dto);
            return Success(result, "操作成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 用户确认关闭工单
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>工单 DTO</returns>
    [TaktPermission("routine:help:desk:my:ticket:list", "确认关闭工单")]
    [HttpPost("confirm-close")]
    public async Task<IActionResult> ConfirmCloseTicketAsync([FromBody] TaktHelpTicketWorkflowActionDto dto)
    {
        try
        {
            var result = await _workflowService.ConfirmCloseTicketAsync(dto);
            return Success(result, "关闭成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 重新打开工单
    /// </summary>
    /// <param name="dto">动作 DTO</param>
    /// <returns>工单 DTO</returns>
    [TaktPermission("routine:help:desk:ticket:update", "重新打开工单")]
    [HttpPost("reopen")]
    public async Task<IActionResult> ReopenTicketAsync([FromBody] TaktHelpTicketWorkflowActionDto dto)
    {
        try
        {
            var result = await _workflowService.ReopenTicketAsync(dto);
            return Success(result, "操作成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 添加工单回复（会话）
    /// </summary>
    /// <param name="dto">回复 DTO</param>
    /// <returns>回复 DTO</returns>
    [TaktPermission("routine:help:desk:ticket:update", "工单回复")]
    [HttpPost("reply")]
    public async Task<IActionResult> ReplyTicketAsync([FromBody] TaktHelpTicketSessionReplyCreateDto dto)
    {
        try
        {
            var result = await _workflowService.ReplyTicketAsync(dto);
            return Success(result, "回复成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取工单回复列表（分页）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("routine:help:desk:ticket:query", "工单回复列表")]
    [HttpGet("replies")]
    public async Task<IActionResult> GetTicketReplyListAsync([FromQuery] TaktHelpTicketReplyQueryDto queryDto)
    {
        try
        {
            var result = await _workflowService.GetTicketReplyListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
