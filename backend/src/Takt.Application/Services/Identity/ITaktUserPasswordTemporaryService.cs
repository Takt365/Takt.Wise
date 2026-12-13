// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Identity
// 文件名称：ITaktUserPasswordTemporaryService.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：用户密码一次性链接服务：邮件只发链接，用户点击后自设新密码或一次性获取系统生成的密码
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Identity;

namespace Takt.Application.Services.Identity;

/// <summary>
/// 用户密码一次性链接服务
/// </summary>
public interface ITaktUserPasswordTemporaryService
{
    /// <summary>
    /// 为用户创建一次性链接（同时作废该用户此前未使用的旧链接）
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="plainPassword">当前已生效或即将生效的明文密码（以令牌派生密钥加密保存，供「获取密码」）</param>
    /// <param name="changeType">链接用途（TaktPasswordChangeTypes；用户自设密码时作为历史来源）</param>
    /// <returns>链接记录ID与完整链接 URL</returns>
    Task<(long TemporaryId, string Url)> CreateTemporaryAsync(long userId, string plainPassword, int changeType);

    /// <summary>
    /// 作废链接（邮件发送失败时调用）
    /// </summary>
    /// <param name="temporaryId">链接记录ID</param>
    /// <returns>任务</returns>
    Task RevokeTemporaryAsync(long temporaryId);

    /// <summary>
    /// 凭令牌一次性获取密码（匿名；取回即作废）
    /// </summary>
    /// <param name="dto">令牌请求 DTO</param>
    /// <returns>登录名与密码</returns>
    Task<TaktUserPasswordTemporaryRetrieveResultDto> RetrieveAsync(TaktUserPasswordTemporaryRetrieveDto dto);

    /// <summary>
    /// 凭令牌设置自己的新密码（匿名；设置成功即作废）
    /// </summary>
    /// <param name="dto">令牌与新密码 DTO</param>
    /// <returns>登录名</returns>
    Task<TaktUserPasswordTemporarySetResultDto> SetPasswordAsync(TaktUserPasswordTemporarySetDto dto);
}
