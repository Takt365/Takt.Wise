// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Workflow.FlowEngine
// 文件名称：TaktFlowRuntimeNotifyService.cs
// 创建时间：2026-03-12
// 创建人：Takt365(Cursor AI)
// 功能描述：流程运行时站内消息落库与 Workflow 邮件推送（fail-soft）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Configuration;
using Takt.Application.Dtos.Foundation;
using Takt.Application.Services.Foundation;
using Takt.Domain.Entities.HumanResource.Personnel;
using Takt.Domain.Entities.Identity;
using Takt.Domain.Entities.Workflow;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Constants;
using Takt.Shared.Enums;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Application.Services.Workflow.FlowEngine;

/// <summary>
/// 流程运行时通知：TaktMessage 落库推送 + ProcessNotify 邮件（Email:Workflow）
/// </summary>
public class TaktFlowRuntimeNotifyService : TaktServiceBase, ITaktFlowRuntimeNotifyService
{
    private readonly ITaktCompanyRepository<TaktFlowTask> _flowTaskRepository;
    private readonly ITaktTenantRepository<TaktUser> _userRepository;
    private readonly ITaktCompanyRepository<TaktEmployeeHeader> _employeeRepository;
    private readonly ITaktMessageService _messageService;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// 初始化流程运行时通知服务
    /// </summary>
    public TaktFlowRuntimeNotifyService(
        ITaktCompanyRepository<TaktFlowTask> flowTaskRepository,
        ITaktTenantRepository<TaktUser> userRepository,
        ITaktCompanyRepository<TaktEmployeeHeader> employeeRepository,
        ITaktMessageService messageService,
        IConfiguration configuration,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _flowTaskRepository = flowTaskRepository;
        _userRepository = userRepository;
        _employeeRepository = employeeRepository;
        _messageService = messageService;
        _configuration = configuration;
    }

    /// <summary>
    /// 按引擎动作通知相关用户（站内信 + 邮件）；内部吞掉异常
    /// </summary>
    /// <param name="instance">流程实例</param>
    /// <param name="actionType">动作类型</param>
    /// <param name="additionalUsers">额外接收人</param>
    /// <returns>异步任务</returns>
    public async Task NotifyRuntimeAsync(
        TaktFlowInstance instance,
        string actionType,
        IReadOnlyCollection<TaktWorkflowSignalRUserTarget>? additionalUsers = null)
    {
        ArgumentNullException.ThrowIfNull(instance);
        if (string.IsNullOrWhiteSpace(actionType))
        {
            return;
        }
        try
        {
            var recipientIds = await ResolveRecipientUserIdsAsync(instance, actionType, additionalUsers);
            if (recipientIds.Count == 0)
            {
                return;
            }
            var (title, content, actionHint) = BuildCopy(instance, actionType);
            var extData = System.Text.Json.JsonSerializer.Serialize(new
            {
                flowInstanceId = instance.Id.ToString(),
                instanceCode = instance.InstanceCode,
                processKey = instance.ProcessKey,
                actionType,
                currentActivityId = instance.CurrentActivityId,
                currentActivityName = instance.CurrentActivityName
            });
            var fromUserId = CurrentUserId is > 0 ? CurrentUserId.Value : instance.StartUserId;
            var fromUserName = !string.IsNullOrWhiteSpace(CurrentUserName)
                ? CurrentUserName!
                : (instance.StartUserName ?? "system");
            var userMeta = await ResolveUserMetaAsync(instance.TenantCode, instance.CompanyCode, recipientIds);
            var templatesPath = ResolveTemplatesPath();
            foreach (var toUserId in recipientIds)
            {
                userMeta.TryGetValue(toUserId, out var meta);
                var toUserName = meta.UserName;
                if (string.IsNullOrWhiteSpace(toUserName))
                {
                    toUserName = toUserId.ToString();
                }
                await TryPersistAndPushMessageAsync(
                    instance,
                    fromUserId,
                    fromUserName,
                    toUserId,
                    toUserName,
                    title,
                    content,
                    extData);
                if (!string.IsNullOrWhiteSpace(meta.Email))
                {
                    await TrySendProcessEmailAsync(
                        instance,
                        meta.Email!,
                        title,
                        content,
                        actionHint,
                        templatesPath);
                }
            }
        }
        catch (Exception ex)
        {
            LogWarning(
                $"流程运行时通知失败（已忽略）: InstanceId={instance.Id}, Action={actionType}, Error={ex.Message}");
        }
    }

    /// <summary>
    /// 解析接收人：待办办理人 + 发起人（终态/驳回/撤回/终止）+ 额外用户
    /// </summary>
    private async Task<List<long>> ResolveRecipientUserIdsAsync(
        TaktFlowInstance instance,
        string actionType,
        IReadOnlyCollection<TaktWorkflowSignalRUserTarget>? additionalUsers)
    {
        var set = new HashSet<long>();
        var action = actionType.Trim().ToLowerInvariant();
        var terminal = instance.InstanceStatus is
            (int)TaktFlowInstanceStatus.Completed
            or (int)TaktFlowInstanceStatus.Rejected
            or (int)TaktFlowInstanceStatus.Terminated;
        if (action is "start" or "complete" or "addsign" or "reducesign" or "resume" or "undo" or "transfer")
        {
            if (!terminal)
            {
                var pending = await _flowTaskRepository.GetListAsync(x =>
                    x.InstanceId == instance.Id
                    && x.TaskStatus == (int)TaktFlowTaskStatus.Pending
                    && x.AssigneeUserId > 0);
                foreach (var task in pending)
                {
                    set.Add(task.AssigneeUserId);
                }
            }
        }
        // 发起人：驳回/撤回/终止/挂起/终态完成需知悉；提交 start 仅通知待办人
        if (action is "reject" or "withdraw" or "terminate" or "suspend"
            || (action == "complete" && terminal))
        {
            if (instance.StartUserId > 0)
            {
                set.Add(instance.StartUserId);
            }
        }
        if (additionalUsers != null)
        {
            foreach (var u in additionalUsers)
            {
                if (u.UserId > 0)
                {
                    set.Add(u.UserId);
                }
            }
        }
        // 不向当前操作者自己发通知（通用，与业务类型无关）
        if (CurrentUserId is > 0)
        {
            set.Remove(CurrentUserId.Value);
        }
        return set.ToList();
    }

    /// <summary>
    /// 站内消息落库并尝试推送
    /// </summary>
    private async Task TryPersistAndPushMessageAsync(
        TaktFlowInstance instance,
        long fromUserId,
        string fromUserName,
        long toUserId,
        string toUserName,
        string title,
        string content,
        string extData)
    {
        try
        {
            var created = await _messageService.CreateMessageAsync(new TaktMessageCreateDto
            {
                FromUserId = fromUserId,
                FromUserName = fromUserName,
                ToUserId = toUserId,
                ToUserName = toUserName,
                MessageTitle = title,
                MessageContent = content,
                MessageType = "system",
                MessageGroup = "reminder",
                SendTime = DateTime.Now,
                MessageExtData = extData,
                PlantCode = instance.PlantCode ?? string.Empty
            });
            try
            {
                await _messageService.SendMessageByIdAsync(created.MessageId);
            }
            catch (Exception pushEx)
            {
                LogWarning(
                    $"流程站内信推送失败（已落库）: MessageId={created.MessageId}, ToUserId={toUserId}, Error={pushEx.Message}");
            }
        }
        catch (Exception ex)
        {
            LogWarning(
                $"流程站内信落库失败: InstanceId={instance.Id}, ToUserId={toUserId}, Error={ex.Message}");
        }
    }

    /// <summary>
    /// 发送 ProcessNotify 邮件
    /// </summary>
    private async Task TrySendProcessEmailAsync(
        TaktFlowInstance instance,
        string email,
        string title,
        string content,
        string actionHint,
        string? templatesPath)
    {
        try
        {
            var variables = new Dictionary<string, string?>
            {
                ["Title"] = title,
                ["Greeting"] = "您好：",
                ["LabelProcessName"] = "流程名称：",
                ["ProcessName"] = instance.ProcessName ?? instance.ProcessKey,
                ["LabelApplicant"] = "申请人：",
                ["Applicant"] = instance.StartUserName ?? string.Empty,
                ["LabelApplyTime"] = "申请时间：",
                ["ApplyTime"] = (instance.StartTime ?? DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss"),
                ["LabelCurrentNode"] = "当前节点：",
                ["CurrentNode"] = instance.CurrentActivityName ?? "-",
                ["Content"] = content,
                ["LabelActionHint"] = "操作提示：",
                ["ActionHint"] = actionHint,
                ["LabelDate"] = "日期：",
                ["Date"] = DateTime.Now.ToString("yyyy-MM-dd"),
                ["Footer"] = "本邮件由 TaktWise 工作流自动发送，请勿直接回复。",
                ["Copyright"] = "© TaktWise"
            };
            var body = await TaktEmailTemplateHelper.GetFilledBodyAsync(
                TaktEmailTemplateNames.ProcessNotify,
                variables,
                templatesPath);
            await TaktMailHelper.SendEmailAsync(
                _configuration,
                email,
                title,
                body,
                isHtml: false,
                profile: TaktEmailProfiles.Workflow);
        }
        catch (Exception ex)
        {
            LogWarning(
                $"流程邮件发送失败: InstanceId={instance.Id}, Email={email}, Error={ex.Message}");
        }
    }

    /// <summary>
    /// 文案：标题 / 正文 / 操作提示
    /// </summary>
    private static (string Title, string Content, string ActionHint) BuildCopy(
        TaktFlowInstance instance,
        string actionType)
    {
        var processTitle = string.IsNullOrWhiteSpace(instance.ProcessTitle)
            ? (instance.ProcessName ?? instance.ProcessKey)
            : instance.ProcessTitle;
        var code = instance.InstanceCode;
        var node = instance.CurrentActivityName ?? "-";
        var action = actionType.Trim().ToLowerInvariant();
        return action switch
        {
            "start" => (
                $"【待办】{processTitle}",
                $"流程「{processTitle}」（{code}）已提交，请处理节点「{node}」。",
                "请登录系统「工作流 → 我的待办」办理。"),
            "complete" when instance.InstanceStatus == (int)TaktFlowInstanceStatus.Completed => (
                $"【已通过】{processTitle}",
                $"流程「{processTitle}」（{code}）已审批通过。",
                "可在「我的流程」查看详情。"),
            "complete" => (
                $"【待办】{processTitle}",
                $"流程「{processTitle}」（{code}）已流转至「{node}」，请办理。",
                "请登录系统「工作流 → 我的待办」办理。"),
            "reject" => (
                $"【已驳回】{processTitle}",
                $"流程「{processTitle}」（{code}）已被驳回。",
                "请查看意见后修改并重新提交。"),
            "withdraw" => (
                $"【已撤回】{processTitle}",
                $"流程「{processTitle}」（{code}）已由发起人撤回为草稿。",
                "原待办已取消。"),
            "transfer" => (
                $"【转办】{processTitle}",
                $"流程「{processTitle}」（{code}）有待办已转交给您，当前节点「{node}」。",
                "请登录系统「工作流 → 我的待办」办理。"),
            "addsign" => (
                $"【加签】{processTitle}",
                $"流程「{processTitle}」（{code}）有加签待办，当前节点「{node}」。",
                "请登录系统「工作流 → 我的待办」办理。"),
            "reducesign" => (
                $"【减签】{processTitle}",
                $"流程「{processTitle}」（{code}）已减签，请继续关注待办。",
                "请登录系统查看最新待办。"),
            "suspend" => (
                $"【已挂起】{processTitle}",
                $"流程「{processTitle}」（{code}）已挂起。",
                "恢复前暂不可办理。"),
            "resume" => (
                $"【已恢复】{processTitle}",
                $"流程「{processTitle}」（{code}）已恢复，当前节点「{node}」。",
                "请登录系统「工作流 → 我的待办」办理。"),
            "terminate" => (
                $"【已终止】{processTitle}",
                $"流程「{processTitle}」（{code}）已强制终止。",
                "可在「我的流程」查看详情。"),
            "undo" => (
                $"【撤销审批】{processTitle}",
                $"流程「{processTitle}」（{code}）有审批被撤销，请重新办理「{node}」。",
                "请登录系统「工作流 → 我的待办」办理。"),
            _ => (
                $"【流程通知】{processTitle}",
                $"流程「{processTitle}」（{code}）状态变更：{actionType}。",
                "请登录系统查看。")
        };
    }

    /// <summary>
    /// 按用户解析登录名与员工邮箱
    /// </summary>
    private async Task<Dictionary<long, (string UserName, string? Email)>> ResolveUserMetaAsync(
        string tenantCode,
        string companyCode,
        IReadOnlyCollection<long> userIds)
    {
        var map = new Dictionary<long, (string UserName, string? Email)>();
        if (userIds.Count == 0)
        {
            return map;
        }
        var idList = userIds.Distinct().ToList();
        var users = await _userRepository.GetListAsync(u =>
            u.TenantCode == tenantCode && idList.Contains(u.Id));
        var employeeIds = users
            .Where(u => u.EmployeeHeaderId > 0)
            .Select(u => u.EmployeeHeaderId)
            .Distinct()
            .ToList();
        var emailByEmployeeId = new Dictionary<long, string>();
        if (employeeIds.Count > 0)
        {
            var employees = await _employeeRepository.GetListAsync(e =>
                e.TenantCode == tenantCode
                && e.CompanyCode == companyCode
                && employeeIds.Contains(e.Id));
            emailByEmployeeId = employees
                .Where(e => !string.IsNullOrWhiteSpace(e.Email) && TaktRegexHelper.IsValidEmail(e.Email!))
                .ToDictionary(e => e.Id, e => e.Email!.Trim());
        }
        foreach (var user in users)
        {
            string? email = null;
            if (user.EmployeeHeaderId > 0)
            {
                emailByEmployeeId.TryGetValue(user.EmployeeHeaderId, out email);
            }
            map[user.Id] = (user.UserName ?? string.Empty, email);
        }
        return map;
    }

    /// <summary>
    /// 解析邮件模板目录
    /// </summary>
    private string? ResolveTemplatesPath()
    {
        var path = _configuration[$"Email:{TaktEmailProfiles.General}:TemplatesPath"]
            ?? _configuration["Email:TemplatesPath"];
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }
        return path.Trim();
    }
}
