// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Constants
// 文件名称：TaktPasswordChangeTypes.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：用户密码历史 ChangeType 取值（实体列为 int）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Shared.Constants;

/// <summary>
/// 密码设置来源取值
/// </summary>
public static class TaktPasswordChangeTypes
{
    /// <summary>
    /// 创建或导入账号时的初始密码
    /// </summary>
    public const int Initial = 0;

    /// <summary>
    /// 管理员重置
    /// </summary>
    public const int AdminReset = 1;

    /// <summary>
    /// 用户本人修改（受「1 个月内只能修改一次」限制）
    /// </summary>
    public const int SelfChange = 2;

    /// <summary>
    /// 密码到期自动更新
    /// </summary>
    public const int ExpiredAutoReset = 3;

    /// <summary>
    /// 用户找回密码
    /// </summary>
    public const int ForgotReset = 4;
}
