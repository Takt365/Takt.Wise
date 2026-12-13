// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Identity
// 文件名称：ITaktUserPasswordAutoResetService.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：自动生成随机密码、邮件发送并写入：密码到期自动更新与用户找回密码共用
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities.HumanResource.Personnel;
using Takt.Domain.Entities.Identity;

namespace Takt.Application.Services.Identity;

/// <summary>
/// 密码自动重置服务
/// </summary>
public interface ITaktUserPasswordAutoResetService
{
    /// <summary>
    /// 生成满足策略的随机密码，先邮件发送给员工邮箱，发送成功后再写入用户密码并记录密码历史。
    /// 邮箱无效或发信失败时不修改密码，避免用户被锁在不知道新密码的状态。
    /// </summary>
    /// <param name="user">要重置的用户（内置用户由调用方排除）</param>
    /// <param name="employee">用户关联的员工（取邮箱、姓名、公司）</param>
    /// <param name="isExpired">true=密码到期自动更新；false=用户找回密码</param>
    /// <returns>已发送并写入新密码为 true；否则 false</returns>
    Task<bool> ResetAndSendAsync(TaktUser user, TaktEmployeeHeader employee, bool isExpired);
}
