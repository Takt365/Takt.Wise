// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Helpers
// 文件名称：TaktPasswordUserContext.cs
// 创建时间：2026-12-11
// 创建人：Takt365(Cursor AI)
// 功能描述：密码策略校验的账号上下文（用于「禁用用户名 / 禁用用户标识」规则）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Shared.Helpers;

/// <summary>
/// 密码策略校验的账号上下文
/// </summary>
/// <param name="UserName">用户名（如登录名、邮箱账号部分）；为空表示不检查</param>
/// <param name="UserId">用户标识（如完整邮箱地址、用户编号）；为空表示不检查</param>
public sealed record TaktPasswordUserContext(string? UserName, string? UserId = null);
