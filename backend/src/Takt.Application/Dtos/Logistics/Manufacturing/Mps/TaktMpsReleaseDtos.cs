// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsReleaseDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：MpsRelease 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMpsRelease 生成，请按需审阅）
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
// MpsRelease 响应 DTO
// ========================================

/// <summary>
/// MPS 下达（公司+工厂级；下达动作履历）
/// 对应前端 TaktMpsReleaseDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMpsReleaseDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MpsReleaseID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsReleaseId { get; set; }

    /// <summary>
    /// 下达编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string ReleaseCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 下达目标类型（0=MRP 1=计划订单）
    /// </summary>
    public int TargetType { get; set; } = 0;

    /// <summary>
    /// 下达时间
    /// </summary>
    public DateTime ReleasedAt { get; set; }

    /// <summary>
    /// 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? ReleasedByEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 下达行数
    /// </summary>
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=失败 1=成功）
    /// </summary>
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int ReleaseStatus { get; set; } = 0;

}

// ========================================
// MpsRelease 查询 DTO
// ========================================

/// <summary>
/// MpsRelease 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMpsReleaseQueryDto : TaktPagedQuery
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
    /// 下达编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? ReleaseCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 下达目标类型（0=MRP 1=计划订单）
    /// </summary>
    public int? TargetType { get; set; }

    /// <summary>
    /// 下达时间（范围查询-开始）
    /// </summary>
    public DateTime? ReleasedAtStart { get; set; }

    /// <summary>
    /// 下达时间（范围查询-结束）
    /// </summary>
    public DateTime? ReleasedAtEnd { get; set; }

    /// <summary>
    /// 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? ReleasedByEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 下达行数
    /// </summary>
    public int? LineCount { get; set; }

    /// <summary>
    /// 结果状态（0=失败 1=成功）
    /// </summary>
    public int? ResultStatus { get; set; }

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? ReleaseStatus { get; set; }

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
// 创建MpsRelease DTO
// ========================================

/// <summary>
/// 创建MpsRelease DTO
/// </summary>
public class TaktMpsReleaseCreateDto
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
    /// 下达编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [Required(ErrorMessage = "下达编码（租户+公司+工厂内业务唯一）不能为空")]
    public string ReleaseCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    [Required(ErrorMessage = "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）不能为空")]
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 下达目标类型（0=MRP 1=计划订单）
    /// </summary>
    public int TargetType { get; set; } = 0;

    /// <summary>
    /// 下达时间
    /// </summary>
    public DateTime ReleasedAt { get; set; }

    /// <summary>
    /// 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? ReleasedByEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 下达行数
    /// </summary>
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=失败 1=成功）
    /// </summary>
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int ReleaseStatus { get; set; } = 0;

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
// 更新MpsRelease DTO
// ========================================

/// <summary>
/// 更新MpsRelease DTO
/// 继承 TaktMpsReleaseCreateDto，添加 MpsReleaseId 字段
/// </summary>
public class TaktMpsReleaseUpdateDto : TaktMpsReleaseCreateDto
{
    /// <summary>
    /// MpsReleaseID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsReleaseId { get; set; }

}

// ========================================
// MpsRelease 状态 DTO
// ========================================

/// <summary>
/// MpsRelease 状态更新 DTO
/// </summary>
public class TaktMpsReleaseStatusDto
{
    /// <summary>
    /// MpsReleaseID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsReleaseId { get; set; }

    /// <summary>
    /// 结果状态（0=失败 1=成功）
    /// </summary>
    [Required(ErrorMessage = "结果状态（0=失败 1=成功）不能为空")]
    public int ResultStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MpsRelease 导入模板行 DTO
/// </summary>
public class TaktMpsReleaseTemplateDto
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
    /// 下达编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? ReleaseCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 下达目标类型（0=MRP 1=计划订单）
    /// </summary>
    public int? TargetType { get; set; }

    /// <summary>
    /// 下达时间
    /// </summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>
    /// 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? ReleasedByEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 下达行数
    /// </summary>
    public int? LineCount { get; set; }

    /// <summary>
    /// 结果状态（0=失败 1=成功）
    /// </summary>
    public int? ResultStatus { get; set; }

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? ReleaseStatus { get; set; }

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
/// MpsRelease 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMpsReleaseImportDto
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
    /// 下达编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? ReleaseCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 下达目标类型（0=MRP 1=计划订单）
    /// </summary>
    public int? TargetType { get; set; }

    /// <summary>
    /// 下达时间
    /// </summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>
    /// 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? ReleasedByEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 下达行数
    /// </summary>
    public int? LineCount { get; set; }

    /// <summary>
    /// 结果状态（0=失败 1=成功）
    /// </summary>
    public int? ResultStatus { get; set; }

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? ReleaseStatus { get; set; }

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
/// MpsRelease 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMpsReleaseExportDto
{
    /// <summary>
    /// MpsReleaseID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsReleaseId { get; set; }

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
    /// 下达编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string ReleaseCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 下达目标类型（0=MRP 1=计划订单）
    /// </summary>
    public int TargetType { get; set; } = 0;

    /// <summary>
    /// 下达时间
    /// </summary>
    public DateTime ReleasedAt { get; set; }

    /// <summary>
    /// 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? ReleasedByEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 下达行数
    /// </summary>
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=失败 1=成功）
    /// </summary>
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int ReleaseStatus { get; set; } = 0;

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
