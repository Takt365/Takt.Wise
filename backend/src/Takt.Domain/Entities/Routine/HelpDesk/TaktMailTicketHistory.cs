// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Routine.HelpDesk
// 文件名称：TaktMailTicketHistory.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：服务台邮件密码修改历史，每次设置或修改邮件密码记录一条
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Routine.HelpDesk;

/// <summary>
/// 服务台邮件密码历史实体
/// </summary>
[SugarTable("takt_routine_help_desk_mail_ticket_history", "邮件密码历史表")]
[SugarIndex("ix_mail_ticket_history_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mail_ticket_history_mail", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(MailTicketId), OrderByType.Asc, nameof(CreatedAt), OrderByType.Desc, false)]
public class TaktMailTicketHistory : TaktCompanyEntityBase
{
    /// <summary>
    /// 邮件工单ID（关联 TaktMailTicket）
    /// </summary>
    [SugarColumn(ColumnName = "mail_ticket_id", ColumnDescription = "邮件工单ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketId { get; set; }
    /// <summary>
    /// 邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）
    /// </summary>
    [SugarColumn(ColumnName = "email_addr", ColumnDescription = "邮件地址", ColumnDataType = "varchar", Length = 100, IsNullable = false)]
    public string EmailAddr { get; set; } = string.Empty;
    /// <summary>
    /// 邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）
    /// </summary>
    [SugarColumn(ColumnName = "email_password_hash", ColumnDescription = "邮件密码", ColumnDataType = "varchar", Length = 255, IsNullable = false)]
    public string EmailPasswordHash { get; set; } = string.Empty;
}
