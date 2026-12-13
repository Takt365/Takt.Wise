// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Identity
// 文件名称：ITaktUserAccountMailService.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：账号邮件：创建成功发送开通信，密码更新成功发送新密码通知
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Application.Services.Identity;

/// <summary>
/// 账号开通与密码更新邮件
/// </summary>
public interface ITaktUserAccountMailService
{
    /// <summary>
    /// 账号写入成功后发送开通信。邮箱无效或发信失败时只记录日志，不抛出。
    /// </summary>
    /// <param name="userName">登录名</param>
    /// <param name="passwordTemporaryUrl">一次性链接（邮件只含链接，不含密码）</param>
    /// <param name="recipientEmail">员工邮箱</param>
    /// <param name="displayName">员工姓名</param>
    /// <param name="companyCode">员工所属公司代码</param>
    /// <returns>任务</returns>
    Task NotifyAccountCreatedAsync(
        string userName,
        string passwordTemporaryUrl,
        string? recipientEmail,
        string? displayName,
        string? companyCode);

    /// <summary>
    /// 密码更新成功后发送通知。邮箱无效或发信失败时只记录日志，不抛出。
    /// 管理员重置：邮件只含一次性链接；本人修改：仅发安全通知（不含链接）。
    /// </summary>
    /// <param name="userName">登录名</param>
    /// <param name="passwordTemporaryUrl">一次性链接（本人修改时不使用）</param>
    /// <param name="recipientEmail">员工邮箱</param>
    /// <param name="displayName">员工姓名</param>
    /// <param name="companyCode">员工所属公司代码</param>
    /// <param name="byAdministrator">true=管理员重置；false=用户本人修改</param>
    /// <returns>任务</returns>
    Task NotifyPasswordUpdatedAsync(
        string userName,
        string passwordTemporaryUrl,
        string? recipientEmail,
        string? displayName,
        string? companyCode,
        bool byAdministrator);

    /// <summary>
    /// 发送自动更新/找回密码邮件（只含一次性链接）。返回是否发送成功，调用方据此决定是否写入新密码。
    /// </summary>
    /// <param name="userName">登录名</param>
    /// <param name="passwordTemporaryUrl">一次性链接</param>
    /// <param name="isExpired">true=密码到期自动更新；false=用户找回密码</param>
    /// <param name="recipientEmail">员工邮箱</param>
    /// <param name="displayName">员工姓名</param>
    /// <param name="companyCode">员工所属公司代码</param>
    /// <returns>已成功发送为 true；邮箱无效或发信失败为 false</returns>
    Task<bool> SendPasswordAutoResetAsync(
        string userName,
        string passwordTemporaryUrl,
        bool isExpired,
        string? recipientEmail,
        string? displayName,
        string? companyCode);

    /// <summary>
    /// 发送密码到期提前提醒（不含密码）。邮箱无效或发信失败时只记录日志，不抛出。
    /// </summary>
    /// <param name="userName">登录名</param>
    /// <param name="daysRemaining">距到期天数（提前提醒为 7）</param>
    /// <param name="expireDate">密码到期日</param>
    /// <param name="recipientEmail">员工邮箱</param>
    /// <param name="displayName">员工姓名</param>
    /// <param name="companyCode">员工所属公司代码</param>
    /// <returns>任务</returns>
    Task NotifyPasswordExpiringAsync(
        string userName,
        int daysRemaining,
        DateTime expireDate,
        string? recipientEmail,
        string? displayName,
        string? companyCode);

    /// <summary>
    /// 发送服务台邮件账号「邮件密码更新通知」：称呼为「部门 姓名 岗位」，正文只含一次性获取链接，不含密码。
    /// 返回是否发送成功，调用方据此决定是否写入新密码。
    /// </summary>
    /// <param name="mailAddress">邮箱地址（同时作为收件人）</param>
    /// <param name="retrieveUrl">一次性获取密码链接</param>
    /// <param name="effectiveAt">新密码生效时间（邮件内提示「请在该时间起使用新密码登录」）</param>
    /// <param name="displayName">员工姓名（取自员工档案；为空则用邮箱地址）</param>
    /// <param name="deptName">部门名称（多个用顿号分隔；可为空）</param>
    /// <param name="postName">岗位名称（多个用顿号分隔；可为空）</param>
    /// <param name="companyCode">公司代码（用于邮件标题中的公司名称）</param>
    /// <returns>已成功发送为 true；邮箱无效或发信失败为 false</returns>
    Task<bool> SendMailboxPasswordResetAsync(
        string mailAddress,
        string retrieveUrl,
        DateTime effectiveAt,
        string? displayName,
        string? deptName,
        string? postName,
        string? companyCode);
}
