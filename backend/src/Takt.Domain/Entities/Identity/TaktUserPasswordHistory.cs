// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Identity
// 文件名称：TaktUserPasswordHistory.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：用户密码修改历史，每次创建账号、重置或修改密码记录一条，用于禁止近期重复使用相同密码
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Domain.Entities.Identity;

/// <summary>
/// 用户密码修改历史实体
/// 仅保存密码哈希，不保存明文；组合 4：无关联工厂、无语言（TaktTenantCoreEntityBase）
/// </summary>
[SugarTable("takt_identity_user_password_history", "用户密码历史表")]
[SugarIndex("ix_user_password_history_tenant", nameof(TenantCode), OrderByType.Asc, false)]
[SugarIndex("ix_user_password_history_user", nameof(TenantCode), OrderByType.Asc, nameof(UserId), OrderByType.Asc, nameof(CreatedAt), OrderByType.Desc, false)]
public class TaktUserPasswordHistory : TaktTenantCoreEntityBase
{
    /// <summary>
    /// 用户ID（关联 TaktUser）
    /// </summary>
    [SugarColumn(ColumnName = "user_id", ColumnDescription = "用户ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long UserId { get; set; }
    /// <summary>
    /// 密码哈希值（与 TaktUser.PasswordHash 同一算法，不保存明文；设置时间即基类 CreatedAt）
    /// </summary>
    [SugarColumn(ColumnName = "password_hash", ColumnDescription = "密码哈希", ColumnDataType = "varchar", Length = 255, IsNullable = false)]
    public string PasswordHash { get; set; } = string.Empty;
    /// <summary>
    /// 密码设置来源（0=创建/导入初始 1=管理员重置 2=本人修改 3=到期自动更新 4=找回密码；本人修改按此值限制每月一次）
    /// </summary>
    [SugarColumn(ColumnName = "change_type", ColumnDescription = "设置来源", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ChangeType { get; set; } = 0;
}
