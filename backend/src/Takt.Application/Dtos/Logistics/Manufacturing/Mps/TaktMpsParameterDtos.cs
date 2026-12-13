// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsParameterDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：MpsParameter 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMpsParameter 生成，请按需审阅）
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
// MpsParameter 响应 DTO
// ========================================

/// <summary>
/// MPS 参数设置（公司+工厂级；供运算向导与计划维护默认加载）
/// 对应前端 TaktMpsParameterDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMpsParameterDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MpsParameterID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsParameterId { get; set; }

    /// <summary>
    /// 参数编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数名称
    /// </summary>
    public string ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
    /// </summary>
    public int DefaultBucketType { get; set; } = 0;

    /// <summary>
    /// 默认展望期桶数（1～120；默认 12）
    /// </summary>
    public int DefaultHorizonPeriods { get; set; } = 0;

    /// <summary>
    /// 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int ConsiderAtp { get; set; } = 0;

    /// <summary>
    /// 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int ConsiderRoughCutCapacity { get; set; } = 0;

    /// <summary>
    /// 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 参数说明
    /// </summary>
    public string? ParameterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int ParameterStatus { get; set; } = 0;

}

// ========================================
// MpsParameter 查询 DTO
// ========================================

/// <summary>
/// MpsParameter 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMpsParameterQueryDto : TaktPagedQuery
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
    /// 参数编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数名称
    /// </summary>
    public string? ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
    /// </summary>
    public int? DefaultBucketType { get; set; }

    /// <summary>
    /// 默认展望期桶数（1～120；默认 12）
    /// </summary>
    public int? DefaultHorizonPeriods { get; set; }

    /// <summary>
    /// 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? ConsiderAtp { get; set; }

    /// <summary>
    /// 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? ConsiderRoughCutCapacity { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 参数说明
    /// </summary>
    public string? ParameterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? ParameterStatus { get; set; }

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
// 创建MpsParameter DTO
// ========================================

/// <summary>
/// 创建MpsParameter DTO
/// </summary>
public class TaktMpsParameterCreateDto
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
    /// 参数编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [Required(ErrorMessage = "参数编码（租户+公司+工厂内业务唯一）不能为空")]
    public string ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数名称
    /// </summary>
    [Required(ErrorMessage = "参数名称不能为空")]
    public string ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
    /// </summary>
    public int DefaultBucketType { get; set; } = 0;

    /// <summary>
    /// 默认展望期桶数（1～120；默认 12）
    /// </summary>
    public int DefaultHorizonPeriods { get; set; } = 0;

    /// <summary>
    /// 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int ConsiderAtp { get; set; } = 0;

    /// <summary>
    /// 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int ConsiderRoughCutCapacity { get; set; } = 0;

    /// <summary>
    /// 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 参数说明
    /// </summary>
    public string? ParameterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int ParameterStatus { get; set; } = 0;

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
// 更新MpsParameter DTO
// ========================================

/// <summary>
/// 更新MpsParameter DTO
/// 继承 TaktMpsParameterCreateDto，添加 MpsParameterId 字段
/// </summary>
public class TaktMpsParameterUpdateDto : TaktMpsParameterCreateDto
{
    /// <summary>
    /// MpsParameterID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsParameterId { get; set; }

}

// ========================================
// MpsParameter 状态 DTO
// ========================================

/// <summary>
/// MpsParameter 状态更新 DTO
/// </summary>
public class TaktMpsParameterStatusDto
{
    /// <summary>
    /// MpsParameterID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsParameterId { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [Required(ErrorMessage = "状态（字典 sys_normal_disable；0=禁用 1=启用）不能为空")]
    public int ParameterStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MpsParameter 导入模板行 DTO
/// </summary>
public class TaktMpsParameterTemplateDto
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
    /// 参数编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数名称
    /// </summary>
    public string? ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
    /// </summary>
    public int? DefaultBucketType { get; set; }

    /// <summary>
    /// 默认展望期桶数（1～120；默认 12）
    /// </summary>
    public int? DefaultHorizonPeriods { get; set; }

    /// <summary>
    /// 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? ConsiderAtp { get; set; }

    /// <summary>
    /// 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? ConsiderRoughCutCapacity { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 参数说明
    /// </summary>
    public string? ParameterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? ParameterStatus { get; set; }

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
/// MpsParameter 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMpsParameterImportDto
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
    /// 参数编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数名称
    /// </summary>
    public string? ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
    /// </summary>
    public int? DefaultBucketType { get; set; }

    /// <summary>
    /// 默认展望期桶数（1～120；默认 12）
    /// </summary>
    public int? DefaultHorizonPeriods { get; set; }

    /// <summary>
    /// 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? ConsiderAtp { get; set; }

    /// <summary>
    /// 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? ConsiderRoughCutCapacity { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 参数说明
    /// </summary>
    public string? ParameterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? ParameterStatus { get; set; }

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
/// MpsParameter 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMpsParameterExportDto
{
    /// <summary>
    /// MpsParameterID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsParameterId { get; set; }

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
    /// 参数编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数名称
    /// </summary>
    public string ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
    /// </summary>
    public int DefaultBucketType { get; set; } = 0;

    /// <summary>
    /// 默认展望期桶数（1～120；默认 12）
    /// </summary>
    public int DefaultHorizonPeriods { get; set; } = 0;

    /// <summary>
    /// 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int ConsiderAtp { get; set; } = 0;

    /// <summary>
    /// 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int ConsiderRoughCutCapacity { get; set; } = 0;

    /// <summary>
    /// 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 参数说明
    /// </summary>
    public string? ParameterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int ParameterStatus { get; set; } = 0;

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
