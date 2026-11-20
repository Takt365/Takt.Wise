#nullable enable
// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocContent.cs
// 创建时间：2026-06-15
// 创建人：Takt365(Cursor AI)
// 功能描述：SOP 多语言正文（zh-CN/en-US/ja-JP/zh-HK），含工步树
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Sop;

/// <summary>
/// SOP 多语言正文实体（主子：TaktSopDocRevision → Contents；本表一对多 → Steps）
/// </summary>
[SugarTable("takt_logistics_manufacturing_sop_doc_content", "SOP多语言正文表")]
[SugarIndex("ix_sop_doc_content_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_sop_doc_content_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_sop_doc_content_code_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SopDocRevisionId), OrderByType.Asc, nameof(CultureCode), OrderByType.Asc, true)]
public class TaktSopDocContent : TaktCompanyEntityBase
{
    /// <summary>
    /// 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "sop_doc_revision_id", ColumnDescription = "版本ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocRevisionId { get; set; }

    /// <summary>
    /// SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "sop_doc_header_id", ColumnDescription = "SOP主档ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocHeaderId { get; set; }

    /// <summary>
    /// 正文标题
    /// </summary>
    [SugarColumn(ColumnName = "content_title", ColumnDescription = "正文标题", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? ContentTitle { get; set; }

    /// <summary>
    /// 版本
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(SopDocRevisionId))]
    public TaktSopDocRevision? Revision { get; set; }

    /// <summary>
    /// 工步列表
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktSopDocStep.SopDocContentId))]
    public List<TaktSopDocStep>? Steps { get; set; }
}
