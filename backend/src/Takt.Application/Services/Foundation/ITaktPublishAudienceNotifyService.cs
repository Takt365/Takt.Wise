// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Foundation
// 文件名称：ITaktPublishAudienceNotifyService.cs
// 创建时间：2026-03-12
// 创建人：Takt365(Cursor AI)
// 功能描述：按发布范围（全部/部门/用户）或显式用户列表落库 TaktMessage 并推送（通用；公告/新闻/文管/会议共用）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Application.Services.Foundation;

/// <summary>
/// 发布受众站内消息通知（fail-soft；不走人工「全员发送」权限限制）
/// </summary>
public interface ITaktPublishAudienceNotifyService
{
    /// <summary>
    /// 按受众解析接收人，逐人落库 TaktMessage 并尝试 SignalR 推送；内部吞掉异常
    /// </summary>
    /// <param name="request">通知请求</param>
    /// <returns>异步任务</returns>
    Task NotifyAudienceAsync(TaktPublishAudienceNotifyRequest request);
}

/// <summary>
/// 发布受众站内消息请求
/// </summary>
public sealed class TaktPublishAudienceNotifyRequest
{
    /// <summary>
    /// 发布范围（字典 sys_publish_scope；0=全部 1=指定部门 2=指定用户）；有 UserIds 时忽略
    /// </summary>
    public int TargetScope { get; set; }

    /// <summary>
    /// 目标部门编码（逗号分隔；TargetScope=1）
    /// </summary>
    public string? TargetDepartments { get; set; }

    /// <summary>
    /// 目标用户名（逗号分隔；TargetScope=2；关联 TaktUser.UserName）
    /// </summary>
    public string? TargetUsers { get; set; }

    /// <summary>
    /// 显式接收用户 ID（会议参会人等；优先于 TargetScope）
    /// </summary>
    public IReadOnlyCollection<long>? UserIds { get; set; }

    /// <summary>
    /// 消息标题
    /// </summary>
    public string MessageTitle { get; set; } = string.Empty;

    /// <summary>
    /// 消息正文
    /// </summary>
    public string MessageContent { get; set; } = string.Empty;

    /// <summary>
    /// 消息类型（默认 system）
    /// </summary>
    public string MessageType { get; set; } = "system";

    /// <summary>
    /// 消息分组（默认 reminder）
    /// </summary>
    public string MessageGroup { get; set; } = "reminder";

    /// <summary>
    /// 扩展 JSON（业务 Id / 路由等）
    /// </summary>
    public string? MessageExtData { get; set; }

    /// <summary>
    /// 工厂代码（可空；空则仓储按公司注入）
    /// </summary>
    public string? PlantCode { get; set; }
}
