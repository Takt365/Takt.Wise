// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsPeriodSchemeDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：MpsPeriodScheme 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMpsPeriodScheme 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Mps;

// ========================================
// MpsPeriodScheme 响应 DTO
// ========================================

/// <summary>
/// MPS 周期方案（公司+工厂级）
/// 对应前端 TaktMpsPeriodSchemeDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMpsPeriodSchemeDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MpsPeriodSchemeID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsPeriodSchemeId { get; set; }

    /// <summary>
    /// 周期方案编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案名称
    /// </summary>
    public string PeriodSchemeName { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
    /// </summary>
    public int BucketType { get; set; } = 0;

    /// <summary>
    /// 展望期桶数（时间桶个数；默认 12）
    /// </summary>
    public int HorizonPeriods { get; set; } = 0;

    /// <summary>
    /// 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
    /// </summary>
    public int? HorizonDays { get; set; }

    /// <summary>
    /// 锚定方式（0=今天 1=计划周期开始日）
    /// </summary>
    public int AnchorType { get; set; } = 0;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 方案说明
    /// </summary>
    public string? SchemeDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int PeriodSchemeStatus { get; set; } = 0;

}

// ========================================
// MpsPeriodScheme 查询 DTO
// ========================================

/// <summary>
/// MpsPeriodScheme 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMpsPeriodSchemeQueryDto : TaktPagedQuery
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
    /// 周期方案编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案名称
    /// </summary>
    public string? PeriodSchemeName { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
    /// </summary>
    public int? BucketType { get; set; }

    /// <summary>
    /// 展望期桶数（时间桶个数；默认 12）
    /// </summary>
    public int? HorizonPeriods { get; set; }

    /// <summary>
    /// 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
    /// </summary>
    public int? HorizonDays { get; set; }

    /// <summary>
    /// 锚定方式（0=今天 1=计划周期开始日）
    /// </summary>
    public int? AnchorType { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 方案说明
    /// </summary>
    public string? SchemeDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? PeriodSchemeStatus { get; set; }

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
// 创建MpsPeriodScheme DTO
// ========================================

/// <summary>
/// 创建MpsPeriodScheme DTO
/// </summary>
public class TaktMpsPeriodSchemeCreateDto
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
    /// 周期方案编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [Required(ErrorMessage = "周期方案编码（租户+公司+工厂内业务唯一）不能为空")]
    public string PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案名称
    /// </summary>
    [Required(ErrorMessage = "周期方案名称不能为空")]
    public string PeriodSchemeName { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
    /// </summary>
    public int BucketType { get; set; } = 0;

    /// <summary>
    /// 展望期桶数（时间桶个数；默认 12）
    /// </summary>
    public int HorizonPeriods { get; set; } = 0;

    /// <summary>
    /// 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
    /// </summary>
    public int? HorizonDays { get; set; }

    /// <summary>
    /// 锚定方式（0=今天 1=计划周期开始日）
    /// </summary>
    public int AnchorType { get; set; } = 0;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 方案说明
    /// </summary>
    public string? SchemeDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int PeriodSchemeStatus { get; set; } = 0;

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
// 更新MpsPeriodScheme DTO
// ========================================

/// <summary>
/// 更新MpsPeriodScheme DTO
/// 继承 TaktMpsPeriodSchemeCreateDto，添加 MpsPeriodSchemeId 字段
/// </summary>
public class TaktMpsPeriodSchemeUpdateDto : TaktMpsPeriodSchemeCreateDto
{
    /// <summary>
    /// MpsPeriodSchemeID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsPeriodSchemeId { get; set; }

}

// ========================================
// MpsPeriodScheme 状态 DTO
// ========================================

/// <summary>
/// MpsPeriodScheme 状态更新 DTO
/// </summary>
public class TaktMpsPeriodSchemeStatusDto
{
    /// <summary>
    /// MpsPeriodSchemeID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsPeriodSchemeId { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [Required(ErrorMessage = "状态（字典 sys_normal_disable；0=禁用 1=启用）不能为空")]
    public int PeriodSchemeStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MpsPeriodScheme 导入模板行 DTO
/// </summary>
public class TaktMpsPeriodSchemeTemplateDto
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
    /// 周期方案编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案名称
    /// </summary>
    public string? PeriodSchemeName { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
    /// </summary>
    public int? BucketType { get; set; }

    /// <summary>
    /// 展望期桶数（时间桶个数；默认 12）
    /// </summary>
    public int? HorizonPeriods { get; set; }

    /// <summary>
    /// 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
    /// </summary>
    public int? HorizonDays { get; set; }

    /// <summary>
    /// 锚定方式（0=今天 1=计划周期开始日）
    /// </summary>
    public int? AnchorType { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 方案说明
    /// </summary>
    public string? SchemeDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? PeriodSchemeStatus { get; set; }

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
/// MpsPeriodScheme 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMpsPeriodSchemeImportDto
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
    /// 周期方案编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案名称
    /// </summary>
    public string? PeriodSchemeName { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
    /// </summary>
    public int? BucketType { get; set; }

    /// <summary>
    /// 展望期桶数（时间桶个数；默认 12）
    /// </summary>
    public int? HorizonPeriods { get; set; }

    /// <summary>
    /// 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
    /// </summary>
    public int? HorizonDays { get; set; }

    /// <summary>
    /// 锚定方式（0=今天 1=计划周期开始日）
    /// </summary>
    public int? AnchorType { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 方案说明
    /// </summary>
    public string? SchemeDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? PeriodSchemeStatus { get; set; }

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
/// MpsPeriodScheme 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMpsPeriodSchemeExportDto
{
    /// <summary>
    /// MpsPeriodSchemeID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsPeriodSchemeId { get; set; }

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
    /// 周期方案编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案名称
    /// </summary>
    public string PeriodSchemeName { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
    /// </summary>
    public int BucketType { get; set; } = 0;

    /// <summary>
    /// 展望期桶数（时间桶个数；默认 12）
    /// </summary>
    public int HorizonPeriods { get; set; } = 0;

    /// <summary>
    /// 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
    /// </summary>
    public int? HorizonDays { get; set; }

    /// <summary>
    /// 锚定方式（0=今天 1=计划周期开始日）
    /// </summary>
    public int AnchorType { get; set; } = 0;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 方案说明
    /// </summary>
    public string? SchemeDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int PeriodSchemeStatus { get; set; } = 0;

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
