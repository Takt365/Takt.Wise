// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Foundation
// 文件名称：TaktPublishAudienceNotifyService.cs
// 创建时间：2026-03-12
// 创建人：Takt365(Cursor AI)
// 功能描述：按发布范围或显式用户列表落库 TaktMessage 并推送（公告/新闻/文管/会议通用）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Foundation;
using Takt.Domain.Entities.HumanResource.Organization;
using Takt.Domain.Entities.Identity;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;

namespace Takt.Application.Services.Foundation;

/// <summary>
/// 发布受众站内消息通知实现
/// </summary>
public class TaktPublishAudienceNotifyService : TaktServiceBase, ITaktPublishAudienceNotifyService
{
    private const int MaxRecipients = 500;
    private readonly ITaktMessageService _messageService;
    private readonly ITaktTenantRepository<TaktUser> _userRepository;
    private readonly ITaktCompanyRepository<TaktDept> _deptRepository;
    private readonly ITaktCompanyRepository<TaktEmployeeDept> _employeeDeptRepository;
    private readonly ITaktPermissionService _permissionService;

    /// <summary>
    /// 初始化发布受众通知服务
    /// </summary>
    public TaktPublishAudienceNotifyService(
        ITaktMessageService messageService,
        ITaktTenantRepository<TaktUser> userRepository,
        ITaktCompanyRepository<TaktDept> deptRepository,
        ITaktCompanyRepository<TaktEmployeeDept> employeeDeptRepository,
        ITaktPermissionService permissionService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _messageService = messageService;
        _userRepository = userRepository;
        _deptRepository = deptRepository;
        _employeeDeptRepository = employeeDeptRepository;
        _permissionService = permissionService;
    }

    /// <summary>
    /// 按受众解析接收人，逐人落库并推送；失败不阻断业务
    /// </summary>
    /// <param name="request">通知请求</param>
    /// <returns>异步任务</returns>
    public async Task NotifyAudienceAsync(TaktPublishAudienceNotifyRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.MessageTitle) || string.IsNullOrWhiteSpace(request.MessageContent))
        {
            return;
        }
        try
        {
            EnsureThreeLayerContext();
            var recipientIds = await ResolveRecipientUserIdsAsync(request);
            if (recipientIds.Count == 0)
            {
                LogWarning("发布受众站内信跳过：无有效接收人");
                return;
            }
            if (recipientIds.Count > MaxRecipients)
            {
                recipientIds = recipientIds.Take(MaxRecipients).ToList();
                LogWarning($"发布受众站内信接收人超过 {MaxRecipients}，已截断");
            }
            var fromUserId = CurrentUserId is > 0 ? CurrentUserId.Value : 0L;
            var fromUserName = !string.IsNullOrWhiteSpace(CurrentUserName) ? CurrentUserName! : "system";
            var title = TaktStringHelper.Truncate(request.MessageTitle.Trim(), 200);
            var content = request.MessageContent.Trim();
            var messageType = string.IsNullOrWhiteSpace(request.MessageType) ? "system" : request.MessageType.Trim();
            var messageGroup = string.IsNullOrWhiteSpace(request.MessageGroup) ? "reminder" : request.MessageGroup.Trim();
            var plantCode = request.PlantCode ?? string.Empty;
            foreach (var toUserId in recipientIds)
            {
                if (fromUserId > 0 && toUserId == fromUserId)
                {
                    continue;
                }
                await TryPersistAndPushAsync(
                    fromUserId,
                    fromUserName,
                    toUserId,
                    title,
                    content,
                    messageType,
                    messageGroup,
                    request.MessageExtData,
                    plantCode);
            }
        }
        catch (Exception ex)
        {
            LogWarning($"发布受众站内信失败（已忽略）: {ex.Message}");
        }
    }

    /// <summary>
    /// 解析接收用户 ID
    /// </summary>
    private async Task<List<long>> ResolveRecipientUserIdsAsync(TaktPublishAudienceNotifyRequest request)
    {
        if (request.UserIds != null && request.UserIds.Count > 0)
        {
            var candidates = request.UserIds.Where(id => id > 0).Distinct().ToList();
            return await FilterCompanyAccessibleAsync(candidates);
        }
        return request.TargetScope switch
        {
            1 => await ResolveByDepartmentsAsync(request.TargetDepartments),
            2 => await ResolveByUserNamesAsync(request.TargetUsers),
            _ => await ResolveAllCompanyUsersAsync()
        };
    }

    /// <summary>
    /// 当前公司全部可访问用户
    /// </summary>
    private async Task<List<long>> ResolveAllCompanyUsersAsync()
    {
        var users = await _userRepository.GetListAsync(u =>
            u.TenantCode == CurrentTenantCode && u.UserStatus == 1);
        var ids = new List<long>();
        foreach (var user in users)
        {
            if (user.Id <= 0)
            {
                continue;
            }
            if (await _permissionService.HasCompanyAccessAsync(user.Id, CurrentTenantCode, CurrentCompanyCode))
            {
                ids.Add(user.Id);
            }
        }
        return ids.Distinct().ToList();
    }

    /// <summary>
    /// 按部门编码解析用户
    /// </summary>
    private async Task<List<long>> ResolveByDepartmentsAsync(string? targetDepartments)
    {
        var codes = SplitCsv(targetDepartments);
        if (codes.Count == 0)
        {
            return new List<long>();
        }
        var depts = await _deptRepository.GetListAsync(d =>
            d.TenantCode == CurrentTenantCode
            && d.CompanyCode == CurrentCompanyCode
            && codes.Contains(d.DeptCode));
        var deptIds = depts.Select(d => d.Id).Distinct().ToList();
        if (deptIds.Count == 0)
        {
            return new List<long>();
        }
        var empDepts = await _employeeDeptRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && deptIds.Contains(x.DeptId));
        var employeeIds = empDepts.Select(x => x.EmployeeHeaderId).Distinct().ToList();
        if (employeeIds.Count == 0)
        {
            return new List<long>();
        }
        var users = await _userRepository.GetListAsync(u =>
            u.TenantCode == CurrentTenantCode
            && u.UserStatus == 1
            && employeeIds.Contains(u.EmployeeHeaderId));
        return await FilterCompanyAccessibleAsync(users.Select(u => u.Id).ToList());
    }

    /// <summary>
    /// 按登录名解析用户
    /// </summary>
    private async Task<List<long>> ResolveByUserNamesAsync(string? targetUsers)
    {
        var names = SplitCsv(targetUsers);
        if (names.Count == 0)
        {
            return new List<long>();
        }
        var nameSet = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);
        var users = await _userRepository.GetListAsync(u =>
            u.TenantCode == CurrentTenantCode && u.UserStatus == 1);
        var ids = users
            .Where(u => !string.IsNullOrWhiteSpace(u.UserName) && nameSet.Contains(u.UserName))
            .Select(u => u.Id)
            .ToList();
        return await FilterCompanyAccessibleAsync(ids);
    }

    /// <summary>
    /// 过滤有当前公司访问权的用户
    /// </summary>
    private async Task<List<long>> FilterCompanyAccessibleAsync(IReadOnlyList<long> candidates)
    {
        var result = new List<long>();
        foreach (var userId in candidates.Where(id => id > 0).Distinct())
        {
            if (await _permissionService.HasCompanyAccessAsync(userId, CurrentTenantCode, CurrentCompanyCode))
            {
                result.Add(userId);
            }
        }
        return result;
    }

    /// <summary>
    /// 落库并推送单条消息
    /// </summary>
    private async Task TryPersistAndPushAsync(
        long fromUserId,
        string fromUserName,
        long toUserId,
        string title,
        string content,
        string messageType,
        string messageGroup,
        string? extData,
        string plantCode)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(toUserId);
            var toUserName = user?.UserName ?? toUserId.ToString();
            var created = await _messageService.CreateMessageAsync(new TaktMessageCreateDto
            {
                FromUserId = fromUserId,
                FromUserName = fromUserName,
                ToUserId = toUserId,
                ToUserName = toUserName,
                MessageTitle = title,
                MessageContent = content,
                MessageType = messageType,
                MessageGroup = messageGroup,
                SendTime = DateTime.Now,
                MessageExtData = extData,
                PlantCode = plantCode
            });
            try
            {
                await _messageService.SendMessageByIdAsync(created.MessageId);
            }
            catch (Exception pushEx)
            {
                LogWarning(
                    $"发布受众站内信推送失败（已落库）: MessageId={created.MessageId}, ToUserId={toUserId}, Error={pushEx.Message}");
            }
        }
        catch (Exception ex)
        {
            LogWarning($"发布受众站内信落库失败: ToUserId={toUserId}, Error={ex.Message}");
        }
    }

    /// <summary>
    /// 逗号分隔字符串切分
    /// </summary>
    private static List<string> SplitCsv(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return new List<string>();
        }
        return raw
            .Split(new[] { ',', ';', '，', '；' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
