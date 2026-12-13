// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Aps
// 文件名称：TaktWorkCenterLineDtos.cs
// 创建时间：2026-11-26
// 创建人：Takt365(Auto Generated)
// 功能描述：WorkCenterLine 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktWorkCenterLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Aps;

// ========================================
// WorkCenterLine 响应 DTO
// ========================================

/// <summary>
/// 工作中心资源（设备/人员/模具装备等）
/// 对应前端 TaktWorkCenterLineDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktWorkCenterLineDto : TaktCompanyDtoBase
{
    /// <summary>
    /// WorkCenterLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterLineId { get; set; }

    /// <summary>
    /// 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterHeaderId { get; set; }

    /// <summary>
    /// 工作中心 名称（填充字段）
    /// </summary>
    public string? WorkCenterHeaderName { get; set; }

    /// <summary>
    /// 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
    /// </summary>
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string ResourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源名称
    /// </summary>
    public string ResourceName { get; set; } = string.Empty;

    /// <summary>
    /// 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
    /// </summary>
    public int ResourceType { get; set; } = 0;

    /// <summary>
    /// 并行能力（可同时加工任务数）
    /// </summary>
    public int ParallelCapacity { get; set; } = 0;

    /// <summary>
    /// 效率系数（1.0=标准）
    /// </summary>
    public decimal EfficiencyRate { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int ResourceStatus { get; set; } = 0;

}

// ========================================
// WorkCenterLine 查询 DTO
// ========================================

/// <summary>
/// WorkCenterLine 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktWorkCenterLineQueryDto : TaktPagedQuery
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
    /// 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? WorkCenterHeaderId { get; set; }

    /// <summary>
    /// 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string? ResourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源名称
    /// </summary>
    public string? ResourceName { get; set; } = string.Empty;

    /// <summary>
    /// 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
    /// </summary>
    public int? ResourceType { get; set; }

    /// <summary>
    /// 并行能力（可同时加工任务数）
    /// </summary>
    public int? ParallelCapacity { get; set; }

    /// <summary>
    /// 效率系数（1.0=标准）
    /// </summary>
    public decimal? EfficiencyRate { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int? ResourceStatus { get; set; }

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
// 创建WorkCenterLine DTO
// ========================================

/// <summary>
/// 创建WorkCenterLine DTO
/// </summary>
public class TaktWorkCenterLineCreateDto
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
    /// 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterHeaderId { get; set; }

    /// <summary>
    /// 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
    /// </summary>
    [Required(ErrorMessage = "工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）不能为空")]
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    [Required(ErrorMessage = "资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）不能为空")]
    public string ResourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 资源名称
    /// </summary>
    [Required(ErrorMessage = "资源名称不能为空")]
    public string ResourceName { get; set; } = string.Empty;

    /// <summary>
    /// 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
    /// </summary>
    public int ResourceType { get; set; } = 0;

    /// <summary>
    /// 并行能力（可同时加工任务数）
    /// </summary>
    public int ParallelCapacity { get; set; } = 0;

    /// <summary>
    /// 效率系数（1.0=标准）
    /// </summary>
    public decimal EfficiencyRate { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int ResourceStatus { get; set; } = 0;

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
// 更新WorkCenterLine DTO
// ========================================

/// <summary>
/// 更新WorkCenterLine DTO
/// 继承 TaktWorkCenterLineCreateDto，添加 WorkCenterLineId 字段
/// </summary>
public class TaktWorkCenterLineUpdateDto : TaktWorkCenterLineCreateDto
{
    /// <summary>
    /// WorkCenterLineID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterLineId { get; set; }

}

// ========================================
// WorkCenterLine 状态 DTO
// ========================================

/// <summary>
/// WorkCenterLine 状态更新 DTO
/// </summary>
public class TaktWorkCenterLineStatusDto
{
    /// <summary>
    /// WorkCenterLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterLineId { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    [Required(ErrorMessage = "状态（字典 sys_normal_disable；1=启用，0=禁用）不能为空")]
    public int ResourceStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// WorkCenterLine 导入模板行 DTO
/// </summary>
public class TaktWorkCenterLineTemplateDto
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
    /// 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? WorkCenterHeaderId { get; set; }

    /// <summary>
    /// 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string? ResourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源名称
    /// </summary>
    public string? ResourceName { get; set; } = string.Empty;

    /// <summary>
    /// 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
    /// </summary>
    public int? ResourceType { get; set; }

    /// <summary>
    /// 并行能力（可同时加工任务数）
    /// </summary>
    public int? ParallelCapacity { get; set; }

    /// <summary>
    /// 效率系数（1.0=标准）
    /// </summary>
    public decimal? EfficiencyRate { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int? ResourceStatus { get; set; }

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
/// WorkCenterLine 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktWorkCenterLineImportDto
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
    /// 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? WorkCenterHeaderId { get; set; }

    /// <summary>
    /// 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string? ResourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源名称
    /// </summary>
    public string? ResourceName { get; set; } = string.Empty;

    /// <summary>
    /// 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
    /// </summary>
    public int? ResourceType { get; set; }

    /// <summary>
    /// 并行能力（可同时加工任务数）
    /// </summary>
    public int? ParallelCapacity { get; set; }

    /// <summary>
    /// 效率系数（1.0=标准）
    /// </summary>
    public decimal? EfficiencyRate { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int? ResourceStatus { get; set; }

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
/// WorkCenterLine 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktWorkCenterLineExportDto
{
    /// <summary>
    /// WorkCenterLineID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterLineId { get; set; }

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
    /// 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterHeaderId { get; set; }

    /// <summary>
    /// 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
    /// </summary>
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string ResourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 资源名称
    /// </summary>
    public string ResourceName { get; set; } = string.Empty;

    /// <summary>
    /// 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
    /// </summary>
    public int ResourceType { get; set; } = 0;

    /// <summary>
    /// 并行能力（可同时加工任务数）
    /// </summary>
    public int ParallelCapacity { get; set; } = 0;

    /// <summary>
    /// 效率系数（1.0=标准）
    /// </summary>
    public decimal EfficiencyRate { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int ResourceStatus { get; set; } = 0;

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
