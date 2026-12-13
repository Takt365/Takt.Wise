// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocContentDtos.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：SopDocContent 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSopDocContent 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Sop;

// ========================================
// SopDocContent 响应 DTO
// ========================================

/// <summary>
/// SOP 多语言正文实体
/// 对应前端 TaktSopDocContentDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSopDocContentDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SopContentID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocContentId { get; set; }

    /// <summary>
    /// 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocRevisionId { get; set; }

    /// <summary>
    /// 版本 名称（填充字段）
    /// </summary>
    public string? RevisionName { get; set; }

    /// <summary>
    /// SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocHeaderId { get; set; }

    /// <summary>
    /// SOP 主档 名称（填充字段）
    /// </summary>
    public string? SopName { get; set; }

    /// <summary>
    /// 正文标题
    /// </summary>
    public string? ContentTitle { get; set; } = string.Empty;

    /// <summary>
    /// 版本
    /// （主表：TaktSopDocRevision）
    /// </summary>
    public TaktSopDocRevisionDto? Revision { get; set; }

    /// <summary>
    /// 工步列表
    /// （子表：TaktSopDocStep）
    /// </summary>
    public List<TaktSopDocStepDto>? Steps { get; set; }

}

// ========================================
// SopDocContent 查询 DTO
// ========================================

/// <summary>
/// SopDocContent 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSopDocContentQueryDto : TaktPagedQuery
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
    /// 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SopDocRevisionId { get; set; }

    /// <summary>
    /// SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SopDocHeaderId { get; set; }

    /// <summary>
    /// 正文标题
    /// </summary>
    public string? ContentTitle { get; set; } = string.Empty;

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
// 创建SopDocContent DTO
// ========================================

/// <summary>
/// 创建SopDocContent DTO
/// </summary>
public class TaktSopDocContentCreateDto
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
    /// 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocRevisionId { get; set; }

    /// <summary>
    /// SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocHeaderId { get; set; }

    /// <summary>
    /// 正文标题
    /// </summary>
    public string? ContentTitle { get; set; } = string.Empty;

    /// <summary>
    /// 工步列表（子表，级联保存）
    /// </summary>
    public List<TaktSopDocStepCreateDto>? Steps { get; set; }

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
// 更新SopDocContent DTO
// ========================================

/// <summary>
/// 更新SopDocContent DTO
/// 继承 TaktSopDocContentCreateDto，添加 SopDocContentId 字段
/// </summary>
public class TaktSopDocContentUpdateDto : TaktSopDocContentCreateDto
{
    /// <summary>
    /// SopContentID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocContentId { get; set; }

    /// <summary>
    /// 工步列表（子表，级联保存）
    /// </summary>
    public new List<TaktSopDocStepUpdateDto>? Steps { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SopDocContent 导入模板行 DTO
/// </summary>
public class TaktSopDocContentTemplateDto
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
    /// 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SopDocRevisionId { get; set; }

    /// <summary>
    /// SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SopDocHeaderId { get; set; }

    /// <summary>
    /// 正文标题
    /// </summary>
    public string? ContentTitle { get; set; } = string.Empty;

    /// <summary>
    /// 工步列表（子表，级联保存）
    /// </summary>
    public List<TaktSopDocStepCreateDto>? Steps { get; set; }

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
/// SopDocContent 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSopDocContentImportDto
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
    /// 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SopDocRevisionId { get; set; }

    /// <summary>
    /// SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SopDocHeaderId { get; set; }

    /// <summary>
    /// 正文标题
    /// </summary>
    public string? ContentTitle { get; set; } = string.Empty;

    /// <summary>
    /// 工步列表（子表，级联保存）
    /// </summary>
    public List<TaktSopDocStepCreateDto>? Steps { get; set; }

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
/// SopDocContent 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSopDocContentExportDto
{
    /// <summary>
    /// SopContentID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocContentId { get; set; }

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
    /// 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocRevisionId { get; set; }

    /// <summary>
    /// SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocHeaderId { get; set; }

    /// <summary>
    /// 正文标题
    /// </summary>
    public string? ContentTitle { get; set; } = string.Empty;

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
