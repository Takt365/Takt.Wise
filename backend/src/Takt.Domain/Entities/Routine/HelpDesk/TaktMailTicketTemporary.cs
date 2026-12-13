// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Routine.HelpDesk
// 文件名称：TaktMailTicketTemporary.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：服务台邮件密码一次性链接记录；邮件只发链接，用户点击后一次性取回新密码
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Routine.HelpDesk;

/// <summary>
/// 服务台邮件密码一次性链接实体
/// </summary>
[SugarTable("takt_routine_help_desk_mail_ticket_temporary", "邮件密码一次性链接表")]
[SugarIndex("ix_mail_ticket_temporary_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mail_ticket_temporary_lookup", nameof(TokenLookup), OrderByType.Asc, false)]
public class TaktMailTicketTemporary : TaktCompanyEntityBase
{
    /// <summary>
    /// 邮件工单ID（关联 TaktMailTicket）
    /// </summary>
    [SugarColumn(ColumnName = "mail_ticket_id", ColumnDescription = "邮件工单ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketId { get; set; }
    /// <summary>
    /// 令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）
    /// </summary>
    [SugarColumn(ColumnName = "token_lookup", ColumnDescription = "令牌摘要", ColumnDataType = "varchar", Length = 64, IsNullable = false)]
    public string TokenLookup { get; set; } = string.Empty;
    /// <summary>
    /// 新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）
    /// </summary>
    [SugarColumn(ColumnName = "cipher_password", ColumnDescription = "密码密文", ColumnDataType = "varchar", Length = 100, IsNullable = false)]
    public string CipherPassword { get; set; } = string.Empty;
    /// <summary>
    /// 取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）
    /// </summary>
    [SugarColumn(ColumnName = "used_at", ColumnDescription = "取回时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? UsedAt { get; set; }
    /// <summary>
    /// 复制确认时间（显示页自动复制成功后写入；同时完全作废链接）
    /// </summary>
    [SugarColumn(ColumnName = "copied_at", ColumnDescription = "复制确认时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? CopiedAt { get; set; }
    /// <summary>
    /// 获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）
    /// </summary>
    [SugarColumn(ColumnName = "retrieve_status", ColumnDescription = "获取结果", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int RetrieveStatus { get; set; } = 0;
}
