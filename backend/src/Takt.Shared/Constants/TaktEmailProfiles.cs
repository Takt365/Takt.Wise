// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Constants
// 文件名称：TaktEmailProfiles.cs
// 创建时间：2026-12-11
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件配置场景名（对应 appsettings Email 下的子节）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Shared.Constants;

/// <summary>
/// 邮件配置场景名；General 为通用配置，其余场景仅需写与通用配置不同的项（未写的项继承 General）
/// </summary>
public static class TaktEmailProfiles
{
    /// <summary>
    /// 通用配置（完整的 SMTP、限额、模板目录；其余场景的继承基准）
    /// </summary>
    public const string General = "General";

    /// <summary>
    /// 密码更新（邮件密码更新、账号密码到期提醒等密码类通知）
    /// </summary>
    public const string PasswordUpdate = "PasswordUpdate";

    /// <summary>
    /// 工作流（审批待办、流转通知等流程类邮件）
    /// </summary>
    public const string Workflow = "Workflow";

    /// <summary>
    /// 设变通知（设变实施顺序通知、BOM 有效起始日前后提醒）
    /// </summary>
    public const string EngineeringChange = "EngineeringChange";

    /// <summary>
    /// 会议通知（会议通知、会议提醒）
    /// </summary>
    public const string Meeting = "Meeting";
}
