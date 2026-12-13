// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Identity
// 文件名称：TaktUserPasswordTemporary.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：用户密码一次性链接记录；邮件只发链接，用户点击后设置自己的新密码或一次性获取系统生成的密码
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Domain.Entities.Identity;

/// <summary>
/// 用户密码一次性链接实体
/// 库内只存令牌摘要与以令牌派生密钥加密的密文，不存令牌与明文；组合 4：无关联工厂、无语言（TaktTenantCoreEntityBase）
/// </summary>
[SugarTable("takt_identity_user_password_temporary", "用户密码一次性链接表")]
[SugarIndex("ix_user_password_temporary_tenant", nameof(TenantCode), OrderByType.Asc, false)]
[SugarIndex("ix_user_password_temporary_lookup", nameof(TokenLookup), OrderByType.Asc, false)]
public class TaktUserPasswordTemporary : TaktTenantCoreEntityBase
{
    /// <summary>
    /// 用户ID（关联 TaktUser）
    /// </summary>
    [SugarColumn(ColumnName = "user_id", ColumnDescription = "用户ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long UserId { get; set; }
    /// <summary>
    /// 令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）
    /// </summary>
    [SugarColumn(ColumnName = "token_lookup", ColumnDescription = "令牌摘要", ColumnDataType = "varchar", Length = 64, IsNullable = false)]
    public string TokenLookup { get; set; } = string.Empty;
    /// <summary>
    /// 当前密码密文（以令牌派生密钥 AES-GCM 加密后 Base64，供「获取密码」；使用或作废后清空；Length=100，Base64 密文超过默认 40）
    /// </summary>
    [SugarColumn(ColumnName = "cipher_password", ColumnDescription = "密码密文", ColumnDataType = "varchar", Length = 100, IsNullable = false)]
    public string CipherPassword { get; set; } = string.Empty;
    /// <summary>
    /// 链接用途（0=创建/导入初始 1=管理员重置 3=到期自动更新 4=找回密码；与 TaktUserPasswordHistory.ChangeType 取值一致，用户自设密码时作为历史来源）
    /// </summary>
    [SugarColumn(ColumnName = "change_type", ColumnDescription = "链接用途", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ChangeType { get; set; } = 0;
    /// <summary>
    /// 使用时间（为空表示尚未使用；链接无时间期限，仅在点击使用（获取密码或自设密码）或被新链接取代后失效）
    /// </summary>
    [SugarColumn(ColumnName = "used_at", ColumnDescription = "使用时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? UsedAt { get; set; }
}
