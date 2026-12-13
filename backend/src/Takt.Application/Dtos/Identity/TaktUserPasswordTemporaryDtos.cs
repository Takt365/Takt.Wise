// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Identity
// 文件名称：TaktUserPasswordTemporaryDtos.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：用户密码一次性链接 DTO：凭邮件链接令牌获取密码、自设新密码（匿名）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Application.Dtos.Identity;

/// <summary>
/// 凭一次性链接令牌获取密码请求 DTO（匿名）
/// </summary>
public class TaktUserPasswordTemporaryRetrieveDto
{
    /// <summary>
    /// 链接令牌（64 位十六进制）
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// 租户编码（来自邮件链接参数；匿名请求据此定位数据）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 登录名（身份验证：须与链接所属账号一致，不一致不予获取、链接不失效）
    /// </summary>
    public string UserName { get; set; } = string.Empty;
}

/// <summary>
/// 凭一次性链接令牌获取密码结果 DTO
/// </summary>
public class TaktUserPasswordTemporaryRetrieveResultDto
{
    /// <summary>
    /// 登录名
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 密码明文（仅本次返回，链接随即失效）
    /// </summary>
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// 凭一次性链接令牌设置自己的新密码请求 DTO（匿名）
/// </summary>
public class TaktUserPasswordTemporarySetDto
{
    /// <summary>
    /// 链接令牌（64 位十六进制）
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// 租户编码（来自邮件链接参数）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 登录名（身份验证：须与链接所属账号一致，不一致不予设置、链接不失效）
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 新密码
    /// </summary>
    public string NewPassword { get; set; } = string.Empty;

    /// <summary>
    /// 确认新密码
    /// </summary>
    public string ConfirmPassword { get; set; } = string.Empty;
}

/// <summary>
/// 凭一次性链接令牌设置新密码结果 DTO
/// </summary>
public class TaktUserPasswordTemporarySetResultDto
{
    /// <summary>
    /// 登录名
    /// </summary>
    public string UserName { get; set; } = string.Empty;
}
