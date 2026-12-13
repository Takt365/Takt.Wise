// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRoughCutCapacityDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：MpsRoughCutCapacity 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMpsRoughCutCapacity 生成，请按需审阅）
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
// MpsRoughCutCapacity 响应 DTO
// ========================================

/// <summary>
/// MPS 粗能力计划（公司+工厂级；RCCP 结果行）
/// 对应前端 TaktMpsRoughCutCapacityDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMpsRoughCutCapacityDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MpsRoughCutCapacityID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsRoughCutCapacityId { get; set; }

    /// <summary>
    /// 粗能力编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string RoughCutCapacityCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime BucketEnd { get; set; }

    /// <summary>
    /// 需求分钟
    /// </summary>
    public decimal RequiredMinutes { get; set; }

    /// <summary>
    /// 可用分钟
    /// </summary>
    public decimal AvailableMinutes { get; set; }

    /// <summary>
    /// 负载率百分比（需求/可用×100）
    /// </summary>
    public decimal LoadPercent { get; set; }

    /// <summary>
    /// 是否过载（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsOverload { get; set; } = 0;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int RoughCutCapacityStatus { get; set; } = 0;

}

// ========================================
// MpsRoughCutCapacity 查询 DTO
// ========================================

/// <summary>
/// MpsRoughCutCapacity 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMpsRoughCutCapacityQueryDto : TaktPagedQuery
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
    /// 粗能力编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? RoughCutCapacityCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始（范围查询-开始）
    /// </summary>
    public DateTime? BucketStartStart { get; set; }

    /// <summary>
    /// 时间桶开始（范围查询-结束）
    /// </summary>
    public DateTime? BucketStartEnd { get; set; }

    /// <summary>
    /// 时间桶结束（范围查询-开始）
    /// </summary>
    public DateTime? BucketEndStart { get; set; }

    /// <summary>
    /// 时间桶结束（范围查询-结束）
    /// </summary>
    public DateTime? BucketEndEnd { get; set; }

    /// <summary>
    /// 需求分钟
    /// </summary>
    public decimal? RequiredMinutes { get; set; }

    /// <summary>
    /// 可用分钟
    /// </summary>
    public decimal? AvailableMinutes { get; set; }

    /// <summary>
    /// 负载率百分比（需求/可用×100）
    /// </summary>
    public decimal? LoadPercent { get; set; }

    /// <summary>
    /// 是否过载（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsOverload { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? RoughCutCapacityStatus { get; set; }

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
// 创建MpsRoughCutCapacity DTO
// ========================================

/// <summary>
/// 创建MpsRoughCutCapacity DTO
/// </summary>
public class TaktMpsRoughCutCapacityCreateDto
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
    /// 粗能力编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [Required(ErrorMessage = "粗能力编码（租户+公司+工厂内业务唯一）不能为空")]
    public string RoughCutCapacityCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    [Required(ErrorMessage = "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）不能为空")]
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    [Required(ErrorMessage = "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）不能为空")]
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime BucketEnd { get; set; }

    /// <summary>
    /// 需求分钟
    /// </summary>
    public decimal RequiredMinutes { get; set; }

    /// <summary>
    /// 可用分钟
    /// </summary>
    public decimal AvailableMinutes { get; set; }

    /// <summary>
    /// 负载率百分比（需求/可用×100）
    /// </summary>
    public decimal LoadPercent { get; set; }

    /// <summary>
    /// 是否过载（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsOverload { get; set; } = 0;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int RoughCutCapacityStatus { get; set; } = 0;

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
// 更新MpsRoughCutCapacity DTO
// ========================================

/// <summary>
/// 更新MpsRoughCutCapacity DTO
/// 继承 TaktMpsRoughCutCapacityCreateDto，添加 MpsRoughCutCapacityId 字段
/// </summary>
public class TaktMpsRoughCutCapacityUpdateDto : TaktMpsRoughCutCapacityCreateDto
{
    /// <summary>
    /// MpsRoughCutCapacityID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsRoughCutCapacityId { get; set; }

}

// ========================================
// MpsRoughCutCapacity 状态 DTO
// ========================================

/// <summary>
/// MpsRoughCutCapacity 状态更新 DTO
/// </summary>
public class TaktMpsRoughCutCapacityStatusDto
{
    /// <summary>
    /// MpsRoughCutCapacityID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsRoughCutCapacityId { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [Required(ErrorMessage = "状态（字典 sys_normal_disable；0=禁用 1=启用）不能为空")]
    public int RoughCutCapacityStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MpsRoughCutCapacity 导入模板行 DTO
/// </summary>
public class TaktMpsRoughCutCapacityTemplateDto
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
    /// 粗能力编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? RoughCutCapacityCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime? BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime? BucketEnd { get; set; }

    /// <summary>
    /// 需求分钟
    /// </summary>
    public decimal? RequiredMinutes { get; set; }

    /// <summary>
    /// 可用分钟
    /// </summary>
    public decimal? AvailableMinutes { get; set; }

    /// <summary>
    /// 负载率百分比（需求/可用×100）
    /// </summary>
    public decimal? LoadPercent { get; set; }

    /// <summary>
    /// 是否过载（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsOverload { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? RoughCutCapacityStatus { get; set; }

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
/// MpsRoughCutCapacity 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMpsRoughCutCapacityImportDto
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
    /// 粗能力编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? RoughCutCapacityCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime? BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime? BucketEnd { get; set; }

    /// <summary>
    /// 需求分钟
    /// </summary>
    public decimal? RequiredMinutes { get; set; }

    /// <summary>
    /// 可用分钟
    /// </summary>
    public decimal? AvailableMinutes { get; set; }

    /// <summary>
    /// 负载率百分比（需求/可用×100）
    /// </summary>
    public decimal? LoadPercent { get; set; }

    /// <summary>
    /// 是否过载（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsOverload { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? RoughCutCapacityStatus { get; set; }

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
/// MpsRoughCutCapacity 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMpsRoughCutCapacityExportDto
{
    /// <summary>
    /// MpsRoughCutCapacityID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsRoughCutCapacityId { get; set; }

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
    /// 粗能力编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string RoughCutCapacityCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime BucketEnd { get; set; }

    /// <summary>
    /// 需求分钟
    /// </summary>
    public decimal RequiredMinutes { get; set; }

    /// <summary>
    /// 可用分钟
    /// </summary>
    public decimal AvailableMinutes { get; set; }

    /// <summary>
    /// 负载率百分比（需求/可用×100）
    /// </summary>
    public decimal LoadPercent { get; set; }

    /// <summary>
    /// 是否过载（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsOverload { get; set; } = 0;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int RoughCutCapacityStatus { get; set; } = 0;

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
