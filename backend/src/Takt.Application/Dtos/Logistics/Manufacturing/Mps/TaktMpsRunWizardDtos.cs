// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRunWizardDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：MpsRunWizard 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMpsRunWizard 生成，请按需审阅）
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
// MpsRunWizard 响应 DTO
// ========================================

/// <summary>
/// MPS 运算向导会话（公司+工厂级；一次 MDS→MPS 运算的参数与结果快照）
/// 对应前端 TaktMpsRunWizardDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMpsRunWizardDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MpsRunWizardID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsRunWizardId { get; set; }

    /// <summary>
    /// 运算会话编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string RunWizardCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
    /// </summary>
    public string? MdsCode { get; set; } = string.Empty;

    /// <summary>
    /// 生成/目标 MPS 编码
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划周期开始
    /// </summary>
    public DateTime? PlanPeriodStart { get; set; }

    /// <summary>
    /// 计划周期结束
    /// </summary>
    public DateTime? PlanPeriodEnd { get; set; }

    /// <summary>
    /// 运算时间
    /// </summary>
    public DateTime RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=草稿 1=运算中 2=成功 3=失败）
    /// </summary>
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 明细行数
    /// </summary>
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int RunWizardStatus { get; set; } = 0;

}

// ========================================
// MpsRunWizard 查询 DTO
// ========================================

/// <summary>
/// MpsRunWizard 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMpsRunWizardQueryDto : TaktPagedQuery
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
    /// 运算会话编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? RunWizardCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
    /// </summary>
    public string? MdsCode { get; set; } = string.Empty;

    /// <summary>
    /// 生成/目标 MPS 编码
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划周期开始（范围查询-开始）
    /// </summary>
    public DateTime? PlanPeriodStartStart { get; set; }

    /// <summary>
    /// 计划周期开始（范围查询-结束）
    /// </summary>
    public DateTime? PlanPeriodStartEnd { get; set; }

    /// <summary>
    /// 计划周期结束（范围查询-开始）
    /// </summary>
    public DateTime? PlanPeriodEndStart { get; set; }

    /// <summary>
    /// 计划周期结束（范围查询-结束）
    /// </summary>
    public DateTime? PlanPeriodEndEnd { get; set; }

    /// <summary>
    /// 运算时间（范围查询-开始）
    /// </summary>
    public DateTime? RunAtStart { get; set; }

    /// <summary>
    /// 运算时间（范围查询-结束）
    /// </summary>
    public DateTime? RunAtEnd { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int? ElapsedMs { get; set; }

    /// <summary>
    /// 结果状态（0=草稿 1=运算中 2=成功 3=失败）
    /// </summary>
    public int? ResultStatus { get; set; }

    /// <summary>
    /// 明细行数
    /// </summary>
    public int? LineCount { get; set; }

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? RunWizardStatus { get; set; }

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
// 创建MpsRunWizard DTO
// ========================================

/// <summary>
/// 创建MpsRunWizard DTO
/// </summary>
public class TaktMpsRunWizardCreateDto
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
    /// 运算会话编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [Required(ErrorMessage = "运算会话编码（租户+公司+工厂内业务唯一）不能为空")]
    public string RunWizardCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
    /// </summary>
    public string? MdsCode { get; set; } = string.Empty;

    /// <summary>
    /// 生成/目标 MPS 编码
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划周期开始
    /// </summary>
    public DateTime? PlanPeriodStart { get; set; }

    /// <summary>
    /// 计划周期结束
    /// </summary>
    public DateTime? PlanPeriodEnd { get; set; }

    /// <summary>
    /// 运算时间
    /// </summary>
    public DateTime RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=草稿 1=运算中 2=成功 3=失败）
    /// </summary>
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 明细行数
    /// </summary>
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int RunWizardStatus { get; set; } = 0;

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
// 更新MpsRunWizard DTO
// ========================================

/// <summary>
/// 更新MpsRunWizard DTO
/// 继承 TaktMpsRunWizardCreateDto，添加 MpsRunWizardId 字段
/// </summary>
public class TaktMpsRunWizardUpdateDto : TaktMpsRunWizardCreateDto
{
    /// <summary>
    /// MpsRunWizardID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsRunWizardId { get; set; }

}

// ========================================
// MpsRunWizard 状态 DTO
// ========================================

/// <summary>
/// MpsRunWizard 状态更新 DTO
/// </summary>
public class TaktMpsRunWizardStatusDto
{
    /// <summary>
    /// MpsRunWizardID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsRunWizardId { get; set; }

    /// <summary>
    /// 结果状态（0=草稿 1=运算中 2=成功 3=失败）
    /// </summary>
    [Required(ErrorMessage = "结果状态（0=草稿 1=运算中 2=成功 3=失败）不能为空")]
    public int ResultStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MpsRunWizard 导入模板行 DTO
/// </summary>
public class TaktMpsRunWizardTemplateDto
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
    /// 运算会话编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? RunWizardCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
    /// </summary>
    public string? MdsCode { get; set; } = string.Empty;

    /// <summary>
    /// 生成/目标 MPS 编码
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划周期开始
    /// </summary>
    public DateTime? PlanPeriodStart { get; set; }

    /// <summary>
    /// 计划周期结束
    /// </summary>
    public DateTime? PlanPeriodEnd { get; set; }

    /// <summary>
    /// 运算时间
    /// </summary>
    public DateTime? RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int? ElapsedMs { get; set; }

    /// <summary>
    /// 结果状态（0=草稿 1=运算中 2=成功 3=失败）
    /// </summary>
    public int? ResultStatus { get; set; }

    /// <summary>
    /// 明细行数
    /// </summary>
    public int? LineCount { get; set; }

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? RunWizardStatus { get; set; }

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
/// MpsRunWizard 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMpsRunWizardImportDto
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
    /// 运算会话编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? RunWizardCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
    /// </summary>
    public string? MdsCode { get; set; } = string.Empty;

    /// <summary>
    /// 生成/目标 MPS 编码
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划周期开始
    /// </summary>
    public DateTime? PlanPeriodStart { get; set; }

    /// <summary>
    /// 计划周期结束
    /// </summary>
    public DateTime? PlanPeriodEnd { get; set; }

    /// <summary>
    /// 运算时间
    /// </summary>
    public DateTime? RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int? ElapsedMs { get; set; }

    /// <summary>
    /// 结果状态（0=草稿 1=运算中 2=成功 3=失败）
    /// </summary>
    public int? ResultStatus { get; set; }

    /// <summary>
    /// 明细行数
    /// </summary>
    public int? LineCount { get; set; }

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? RunWizardStatus { get; set; }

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
/// MpsRunWizard 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMpsRunWizardExportDto
{
    /// <summary>
    /// MpsRunWizardID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsRunWizardId { get; set; }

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
    /// 运算会话编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string RunWizardCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
    /// </summary>
    public string? MdsCode { get; set; } = string.Empty;

    /// <summary>
    /// 生成/目标 MPS 编码
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划周期开始
    /// </summary>
    public DateTime? PlanPeriodStart { get; set; }

    /// <summary>
    /// 计划周期结束
    /// </summary>
    public DateTime? PlanPeriodEnd { get; set; }

    /// <summary>
    /// 运算时间
    /// </summary>
    public DateTime RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=草稿 1=运算中 2=成功 3=失败）
    /// </summary>
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 明细行数
    /// </summary>
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int RunWizardStatus { get; set; } = 0;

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
