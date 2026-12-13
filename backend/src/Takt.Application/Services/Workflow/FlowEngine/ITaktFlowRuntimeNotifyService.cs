// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Workflow.FlowEngine
// 文件名称：ITaktFlowRuntimeNotifyService.cs
// 创建时间：2026-03-12
// 创建人：Takt365(Cursor AI)
// 功能描述：流程运行时站内消息落库 + 邮件推送（失败不阻断引擎主流程）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities.Workflow;

namespace Takt.Application.Services.Workflow.FlowEngine;

/// <summary>
/// 流程运行时通知（TaktMessage 落库 + Email:Workflow 邮件）
/// </summary>
public interface ITaktFlowRuntimeNotifyService
{
    /// <summary>
    /// 按引擎动作通知相关用户（站内信 + 邮件）；内部吞掉异常
    /// </summary>
    /// <param name="instance">流程实例（须为最新）</param>
    /// <param name="actionType">动作：start/complete/reject/withdraw/transfer/addsign/…</param>
    /// <param name="additionalUsers">额外接收人（如转办目标、撤回前待办人）</param>
    /// <returns>异步任务</returns>
    Task NotifyRuntimeAsync(
        TaktFlowInstance instance,
        string actionType,
        IReadOnlyCollection<TaktWorkflowSignalRUserTarget>? additionalUsers = null);
}
