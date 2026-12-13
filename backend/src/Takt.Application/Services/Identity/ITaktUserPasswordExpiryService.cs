// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Identity
// 文件名称：ITaktUserPasswordExpiryService.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：密码到期提醒：按 PasswordExpireDays 在到期前 7 天与到期当天各发一次邮件
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Application.Services.Identity;

/// <summary>
/// 密码到期提醒服务
/// </summary>
public interface ITaktUserPasswordExpiryService
{
    /// <summary>
    /// 扫描当前租户下启用且设置了密码过期天数的用户，处理所属公司为指定公司的员工。
    /// 到期日 = 密码修改时间的日期 + PasswordExpireDays；距到期 7 天发提醒邮件；到期当天及已逾期的用户自动生成新密码并邮件发送。
    /// 密码修改时间为空的旧账号首次扫描时写入当前时间并从此起算。
    /// </summary>
    /// <param name="companyCode">公司代码（仅处理员工所属公司与之相同的用户，避免多公司任务重复发送）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>执行摘要</returns>
    Task<string> SendPasswordExpiryRemindersAsync(string companyCode, CancellationToken cancellationToken = default);
}
