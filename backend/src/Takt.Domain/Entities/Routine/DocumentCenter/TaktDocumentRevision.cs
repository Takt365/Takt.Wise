// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Routine.DocumentCenter
// 文件名称：TaktDocumentRevision.cs
// 创建时间：2026-11-09
// 创建人：Takt365(Cursor AI)
// 功能描述：文管文档修订历史（每次编辑 DocumentHeader 自动落库；核心为新旧文档内容快照）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Routine.DocumentCenter;

/// <summary>
/// 文管文档修订历史（TaktDocumentHeader 子表；编辑主表时自动写入；核心字段 OldContent/NewContent）
/// </summary>
[SugarTable("takt_routine_document_revision", "文管文档修订历史表")]
[SugarIndex("ix_document_revision_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_document_revision_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_document_revision_document_header_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(DocumentHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_document_revision_document_version_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(DocumentVersionId), OrderByType.Asc, false)]
[SugarIndex("ix_document_revision_revised_at", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(RevisedAt), OrderByType.Desc, false)]
public class TaktDocumentRevision : TaktCompanyEntityBase
{
    /// <summary>
    /// 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "document_header_id", ColumnDescription = "文档ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DocumentHeaderId { get; set; }
    /// <summary>
    /// 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
    /// </summary>
    [SugarColumn(ColumnName = "document_version_id", ColumnDescription = "文档版本ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentVersionId { get; set; }
    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false, DefaultValue = "10")]
    public int LineNumber { get; set; } = 10;
    /// <summary>
    /// 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
    /// </summary>
    [SugarColumn(ColumnName = "revision_action", ColumnDescription = "修订动作", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int RevisionAction { get; set; } = 1;
    /// <summary>
    /// 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
    /// </summary>
    [SugarColumn(ColumnName = "version_no", ColumnDescription = "修订后版本号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int VersionNo { get; set; } = 0;
    /// <summary>
    /// 修订前内容（快照：编辑前 TaktDocumentHeader.DocumentContent；新建时为空）
    /// </summary>
    [SugarColumn(ColumnName = "old_content", ColumnDescription = "修订前内容", ColumnDataType = "ntext", IsNullable = true)]
    public string? OldContent { get; set; }
    /// <summary>
    /// 修订后内容（快照：编辑后 TaktDocumentHeader.DocumentContent）
    /// </summary>
    [SugarColumn(ColumnName = "new_content", ColumnDescription = "修订后内容", ColumnDataType = "ntext", IsNullable = true)]
    public string? NewContent { get; set; }
    /// <summary>
    /// 修订说明
    /// </summary>
    [SugarColumn(ColumnName = "revision_note", ColumnDescription = "修订说明", ColumnDataType = "nvarchar", Length = 500, IsNullable = true)]
    public string? RevisionNote { get; set; }
    /// <summary>
    /// 变更摘要（次要：字段级短说明；正文差异以 OldContent/NewContent 为准；Length=2000）
    /// </summary>
    [SugarColumn(ColumnName = "change_summary", ColumnDescription = "变更摘要", ColumnDataType = "nvarchar", Length = 2000, IsNullable = true)]
    public string? ChangeSummary { get; set; }
    /// <summary>
    /// 修订人（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "revised_by", ColumnDescription = "修订人ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RevisedBy { get; set; }
    /// <summary>
    /// 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
    /// </summary>
    [SugarColumn(ColumnName = "revised_by_name", ColumnDescription = "修订人姓名", ColumnDataType = "nvarchar", Length = 80, IsNullable = true)]
    public string? RevisedByName { get; set; }
    /// <summary>
    /// 修订时间
    /// </summary>
    [SugarColumn(ColumnName = "revised_at", ColumnDescription = "修订时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime RevisedAt { get; set; } = DateTime.Now;

    // ========================================
    // 导航属性区域
    // ========================================

    /// <summary>
    /// 文档（主表）
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(DocumentHeaderId))]
    public TaktDocumentHeader? DocumentHeader { get; set; }

    /// <summary>
    /// 关联版本
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(DocumentVersionId))]
    public TaktDocumentVersion? DocumentVersion { get; set; }
}
