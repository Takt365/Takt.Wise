// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Routine.DocumentCenter
// 文件名称：TaktDocumentRevisionDtos.cs
// 创建时间：2026-11-09
// 创建人：Takt365(Auto Generated)
// 功能描述：DocumentRevision 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktDocumentRevision 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Routine.DocumentCenter;

// ========================================
// DocumentRevision 响应 DTO
// ========================================

/// <summary>
/// 文管文档修订历史（TaktDocumentHeader 子表；可选关联 TaktDocumentVersion）
/// 对应前端 TaktDocumentRevisionDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktDocumentRevisionDto : TaktCompanyDtoBase
{
    /// <summary>
    /// DocumentRevisionID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DocumentRevisionId { get; set; }

    /// <summary>
    /// 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DocumentHeaderId { get; set; }

    /// <summary>
    /// 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
    /// </summary>
    public string? DocumentHeaderName { get; set; }

    /// <summary>
    /// 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentVersionId { get; set; }

    /// <summary>
    /// 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
    /// </summary>
    public string? DocumentVersionName { get; set; }

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
    /// </summary>
    public int RevisionAction { get; set; } = 0;

    /// <summary>
    /// 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
    /// </summary>
    public int VersionNo { get; set; } = 0;

    /// <summary>
    /// 修订前内容（快照：编辑前 DocumentContent；新建时为空）
    /// </summary>
    public string? OldContent { get; set; }

    /// <summary>
    /// 修订后内容（快照：编辑后 DocumentContent）
    /// </summary>
    public string? NewContent { get; set; }
/// <summary>
    /// 修订说明
    /// </summary>
    public string? RevisionNote { get; set; } = string.Empty;

    /// <summary>
    /// 变更摘要（字段级变更说明或 JSON；Length=2000）
    /// </summary>
    public string? ChangeSummary { get; set; } = string.Empty;

    /// <summary>
    /// 修订人（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RevisedBy { get; set; }

    /// <summary>
    /// 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
    /// </summary>
    public string? RevisedByName { get; set; } = string.Empty;

    /// <summary>
    /// 修订时间
    /// </summary>
    public DateTime RevisedAt { get; set; }

    /// <summary>
    /// 文档（主表）
    /// （主表：TaktDocumentHeader）
    /// </summary>
    public TaktDocumentHeaderDto? DocumentHeader { get; set; }

    /// <summary>
    /// 关联版本
    /// （主表：TaktDocumentVersion）
    /// </summary>
    public TaktDocumentVersionDto? DocumentVersion { get; set; }

}

// ========================================
// DocumentRevision 查询 DTO
// ========================================

/// <summary>
/// DocumentRevision 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktDocumentRevisionQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 租户编码
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentHeaderId { get; set; }

    /// <summary>
    /// 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentVersionId { get; set; }

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
    /// </summary>
    public int? RevisionAction { get; set; }

    /// <summary>
    /// 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
    /// </summary>
    public int? VersionNo { get; set; }

    /// <summary>
    /// 修订前内容（快照：编辑前 DocumentContent；新建时为空）
    /// </summary>
    public string? OldContent { get; set; }

    /// <summary>
    /// 修订后内容（快照：编辑后 DocumentContent）
    /// </summary>
    public string? NewContent { get; set; }
/// <summary>
    /// 修订说明
    /// </summary>
    public string? RevisionNote { get; set; } = string.Empty;

    /// <summary>
    /// 变更摘要（字段级变更说明或 JSON；Length=2000）
    /// </summary>
    public string? ChangeSummary { get; set; } = string.Empty;

    /// <summary>
    /// 修订人（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? RevisedBy { get; set; }

    /// <summary>
    /// 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
    /// </summary>
    public string? RevisedByName { get; set; } = string.Empty;

    /// <summary>
    /// 修订时间（范围查询-开始）
    /// </summary>
    public DateTime? RevisedAtStart { get; set; }

    /// <summary>
    /// 修订时间（范围查询-结束）
    /// </summary>
    public DateTime? RevisedAtEnd { get; set; }

    /// <summary>
    /// 创建时间（范围查询-开始）
    /// </summary>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间（范围查询-结束）
    /// </summary>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注（模糊查询）
    /// </summary>
    public string? Remark { get; set; }
}

// ========================================
// 创建DocumentRevision DTO
// ========================================

/// <summary>
/// 创建DocumentRevision DTO
/// </summary>
public class TaktDocumentRevisionCreateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DocumentHeaderId { get; set; }

    /// <summary>
    /// 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentVersionId { get; set; }

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
    /// </summary>
    public int RevisionAction { get; set; } = 0;

    /// <summary>
    /// 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
    /// </summary>
    public int VersionNo { get; set; } = 0;

    /// <summary>
    /// 修订前内容（快照：编辑前 DocumentContent；新建时为空）
    /// </summary>
    public string? OldContent { get; set; }

    /// <summary>
    /// 修订后内容（快照：编辑后 DocumentContent）
    /// </summary>
    public string? NewContent { get; set; }
/// <summary>
    /// 修订说明
    /// </summary>
    public string? RevisionNote { get; set; } = string.Empty;

    /// <summary>
    /// 变更摘要（字段级变更说明或 JSON；Length=2000）
    /// </summary>
    public string? ChangeSummary { get; set; } = string.Empty;

    /// <summary>
    /// 修订人（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RevisedBy { get; set; }

    /// <summary>
    /// 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
    /// </summary>
    public string? RevisedByName { get; set; } = string.Empty;

    /// <summary>
    /// 修订时间
    /// </summary>
    public DateTime RevisedAt { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

}

// ========================================
// 更新DocumentRevision DTO
// ========================================

/// <summary>
/// 更新DocumentRevision DTO
/// 继承 TaktDocumentRevisionCreateDto，添加 DocumentRevisionId 字段
/// </summary>
public class TaktDocumentRevisionUpdateDto : TaktDocumentRevisionCreateDto
{
    /// <summary>
    /// DocumentRevisionID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DocumentRevisionId { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// DocumentRevision 导入模板行 DTO
/// </summary>
public class TaktDocumentRevisionTemplateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentHeaderId { get; set; }

    /// <summary>
    /// 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentVersionId { get; set; }

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
    /// </summary>
    public int? RevisionAction { get; set; }

    /// <summary>
    /// 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
    /// </summary>
    public int? VersionNo { get; set; }

    /// <summary>
    /// 修订前内容（快照：编辑前 DocumentContent；新建时为空）
    /// </summary>
    public string? OldContent { get; set; }

    /// <summary>
    /// 修订后内容（快照：编辑后 DocumentContent）
    /// </summary>
    public string? NewContent { get; set; }
/// <summary>
    /// 修订说明
    /// </summary>
    public string? RevisionNote { get; set; } = string.Empty;

    /// <summary>
    /// 变更摘要（字段级变更说明或 JSON；Length=2000）
    /// </summary>
    public string? ChangeSummary { get; set; } = string.Empty;

    /// <summary>
    /// 修订人（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? RevisedBy { get; set; }

    /// <summary>
    /// 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
    /// </summary>
    public string? RevisedByName { get; set; } = string.Empty;

    /// <summary>
    /// 修订时间
    /// </summary>
    public DateTime? RevisedAt { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

/// <summary>
/// DocumentRevision 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktDocumentRevisionImportDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentHeaderId { get; set; }

    /// <summary>
    /// 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentVersionId { get; set; }

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
    /// </summary>
    public int? RevisionAction { get; set; }

    /// <summary>
    /// 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
    /// </summary>
    public int? VersionNo { get; set; }

    /// <summary>
    /// 修订前内容（快照：编辑前 DocumentContent；新建时为空）
    /// </summary>
    public string? OldContent { get; set; }

    /// <summary>
    /// 修订后内容（快照：编辑后 DocumentContent）
    /// </summary>
    public string? NewContent { get; set; }
/// <summary>
    /// 修订说明
    /// </summary>
    public string? RevisionNote { get; set; } = string.Empty;

    /// <summary>
    /// 变更摘要（字段级变更说明或 JSON；Length=2000）
    /// </summary>
    public string? ChangeSummary { get; set; } = string.Empty;

    /// <summary>
    /// 修订人（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? RevisedBy { get; set; }

    /// <summary>
    /// 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
    /// </summary>
    public string? RevisedByName { get; set; } = string.Empty;

    /// <summary>
    /// 修订时间
    /// </summary>
    public DateTime? RevisedAt { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

// ========================================
// 导出 DTO
// ========================================

/// <summary>
/// DocumentRevision 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktDocumentRevisionExportDto
{
    /// <summary>
    /// DocumentRevisionID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DocumentRevisionId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DocumentHeaderId { get; set; }

    /// <summary>
    /// 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DocumentVersionId { get; set; }

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
    /// </summary>
    public int RevisionAction { get; set; } = 0;

    /// <summary>
    /// 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
    /// </summary>
    public int VersionNo { get; set; } = 0;

    /// <summary>
    /// 修订前内容（快照：编辑前 DocumentContent；新建时为空）
    /// </summary>
    public string? OldContent { get; set; }

    /// <summary>
    /// 修订后内容（快照：编辑后 DocumentContent）
    /// </summary>
    public string? NewContent { get; set; }
/// <summary>
    /// 修订说明
    /// </summary>
    public string? RevisionNote { get; set; } = string.Empty;

    /// <summary>
    /// 变更摘要（字段级变更说明或 JSON；Length=2000）
    /// </summary>
    public string? ChangeSummary { get; set; } = string.Empty;

    /// <summary>
    /// 修订人（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RevisedBy { get; set; }

    /// <summary>
    /// 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
    /// </summary>
    public string? RevisedByName { get; set; } = string.Empty;

    /// <summary>
    /// 修订时间
    /// </summary>
    public DateTime RevisedAt { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
