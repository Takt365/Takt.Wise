// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Routine.HelpDesk
// 文件名称：TaktMailTicket.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：服务台邮件工单专用——邮箱账号密码台账（地址、哈希、过期天数、生效时间）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Routine.HelpDesk;

/// <summary>
/// 服务台邮件工单专用：邮箱账号密码台账（非登录用户密码；供邮件密码类工单重置/通知）
/// </summary>
[SugarTable("takt_routine_help_desk_mail_ticket", "邮件工单表")]
[SugarIndex("ix_mail_ticket_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mail_ticket_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_mail_ticket_email", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(EmailAddr), OrderByType.Asc, false)]
public class TaktMailTicket : TaktCompanyEntityBase
{
    /// <summary>
    /// 邮件地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
    /// </summary>
    [SugarColumn(ColumnName = "email_addr", ColumnDescription = "邮件地址", ColumnDataType = "varchar", Length = 100, IsNullable = false)]
    public string EmailAddr { get; set; } = string.Empty;
    /// <summary>
    /// 邮件密码（仅存服务层哈希后的密文，禁止明文落库；Length=255：与用户密码哈希列一致）
    /// </summary>
    [SugarColumn(ColumnName = "email_password_hash", ColumnDescription = "邮件密码", ColumnDataType = "varchar", Length = 255, IsNullable = false)]
    public string EmailPasswordHash { get; set; } = string.Empty;
    /// <summary>
    /// 邮件密码过期天数（0=永不过期；默认 180 天）
    /// </summary>
    [SugarColumn(ColumnName = "email_expire_days", ColumnDescription = "过期天数", ColumnDataType = "int", IsNullable = false, DefaultValue = "180")]
    public int EmailExpireDays { get; set; } = 180;
    /// <summary>
    /// 邮件密码生效时间（新密码开始使用的时间；每次设置或修改密码时写入，手工新增/修改/导入为当前时间，批量重置为重置弹窗所选生效时间；密码到期日=本时间+EmailExpireDays）
    /// </summary>
    [SugarColumn(ColumnName = "email_effective_at", ColumnDescription = "生效时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? EmailEffectiveAt { get; set; }
}
