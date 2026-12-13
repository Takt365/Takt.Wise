// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleRuleDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：ApsScheduleRule 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktApsScheduleRule 生成，请按需审阅）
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
// ApsScheduleRule 响应 DTO
// ========================================

/// <summary>
/// APS 排程规则（公司+工厂级；供参数设置与高级排程引用）
/// 对应前端 TaktApsScheduleRuleDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktApsScheduleRuleDto : TaktCompanyDtoBase
{
    /// <summary>
    /// ApsScheduleRuleID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleRuleId { get; set; }

    /// <summary>
    /// 排程规则编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string ScheduleRuleCode { get; set; } = string.Empty;

    /// <summary>
    /// 排程规则名称
    /// </summary>
    public string ScheduleRuleName { get; set; } = string.Empty;

    /// <summary>
    /// 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
    /// </summary>
    public int PriorityStrategy { get; set; } = 0;

    /// <summary>
    /// 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
    /// </summary>
    public int TieBreakStrategy { get; set; } = 0;

    /// <summary>
    /// 优先同工作中心（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int PreferSameWorkCenter { get; set; } = 0;

    /// <summary>
    /// 日负载上限百分比（1～200；默认 100）
    /// </summary>
    public decimal MaxDailyLoadPercent { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 规则说明
    /// </summary>
    public string? RuleDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int ScheduleRuleStatus { get; set; } = 0;

}

// ========================================
// ApsScheduleRule 查询 DTO
// ========================================

/// <summary>
/// ApsScheduleRule 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktApsScheduleRuleQueryDto : TaktPagedQuery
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
    /// 排程规则编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? ScheduleRuleCode { get; set; } = string.Empty;

    /// <summary>
    /// 排程规则名称
    /// </summary>
    public string? ScheduleRuleName { get; set; } = string.Empty;

    /// <summary>
    /// 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
    /// </summary>
    public int? PriorityStrategy { get; set; }

    /// <summary>
    /// 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
    /// </summary>
    public int? TieBreakStrategy { get; set; }

    /// <summary>
    /// 优先同工作中心（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? PreferSameWorkCenter { get; set; }

    /// <summary>
    /// 日负载上限百分比（1～200；默认 100）
    /// </summary>
    public decimal? MaxDailyLoadPercent { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 规则说明
    /// </summary>
    public string? RuleDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? ScheduleRuleStatus { get; set; }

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
// 创建ApsScheduleRule DTO
// ========================================

/// <summary>
/// 创建ApsScheduleRule DTO
/// </summary>
public class TaktApsScheduleRuleCreateDto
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
    /// 排程规则编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [Required(ErrorMessage = "排程规则编码（租户+公司+工厂内业务唯一）不能为空")]
    public string ScheduleRuleCode { get; set; } = string.Empty;

    /// <summary>
    /// 排程规则名称
    /// </summary>
    [Required(ErrorMessage = "排程规则名称不能为空")]
    public string ScheduleRuleName { get; set; } = string.Empty;

    /// <summary>
    /// 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
    /// </summary>
    public int PriorityStrategy { get; set; } = 0;

    /// <summary>
    /// 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
    /// </summary>
    public int TieBreakStrategy { get; set; } = 0;

    /// <summary>
    /// 优先同工作中心（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int PreferSameWorkCenter { get; set; } = 0;

    /// <summary>
    /// 日负载上限百分比（1～200；默认 100）
    /// </summary>
    public decimal MaxDailyLoadPercent { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 规则说明
    /// </summary>
    public string? RuleDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int ScheduleRuleStatus { get; set; } = 0;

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
// 更新ApsScheduleRule DTO
// ========================================

/// <summary>
/// 更新ApsScheduleRule DTO
/// 继承 TaktApsScheduleRuleCreateDto，添加 ApsScheduleRuleId 字段
/// </summary>
public class TaktApsScheduleRuleUpdateDto : TaktApsScheduleRuleCreateDto
{
    /// <summary>
    /// ApsScheduleRuleID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleRuleId { get; set; }

}

// ========================================
// ApsScheduleRule 状态 DTO
// ========================================

/// <summary>
/// ApsScheduleRule 状态更新 DTO
/// </summary>
public class TaktApsScheduleRuleStatusDto
{
    /// <summary>
    /// ApsScheduleRuleID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleRuleId { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [Required(ErrorMessage = "状态（字典 sys_normal_disable；0=禁用 1=启用）不能为空")]
    public int ScheduleRuleStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// ApsScheduleRule 导入模板行 DTO
/// </summary>
public class TaktApsScheduleRuleTemplateDto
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
    /// 排程规则编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? ScheduleRuleCode { get; set; } = string.Empty;

    /// <summary>
    /// 排程规则名称
    /// </summary>
    public string? ScheduleRuleName { get; set; } = string.Empty;

    /// <summary>
    /// 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
    /// </summary>
    public int? PriorityStrategy { get; set; }

    /// <summary>
    /// 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
    /// </summary>
    public int? TieBreakStrategy { get; set; }

    /// <summary>
    /// 优先同工作中心（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? PreferSameWorkCenter { get; set; }

    /// <summary>
    /// 日负载上限百分比（1～200；默认 100）
    /// </summary>
    public decimal? MaxDailyLoadPercent { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 规则说明
    /// </summary>
    public string? RuleDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? ScheduleRuleStatus { get; set; }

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
/// ApsScheduleRule 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktApsScheduleRuleImportDto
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
    /// 排程规则编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? ScheduleRuleCode { get; set; } = string.Empty;

    /// <summary>
    /// 排程规则名称
    /// </summary>
    public string? ScheduleRuleName { get; set; } = string.Empty;

    /// <summary>
    /// 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
    /// </summary>
    public int? PriorityStrategy { get; set; }

    /// <summary>
    /// 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
    /// </summary>
    public int? TieBreakStrategy { get; set; }

    /// <summary>
    /// 优先同工作中心（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? PreferSameWorkCenter { get; set; }

    /// <summary>
    /// 日负载上限百分比（1～200；默认 100）
    /// </summary>
    public decimal? MaxDailyLoadPercent { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 规则说明
    /// </summary>
    public string? RuleDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? ScheduleRuleStatus { get; set; }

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
/// ApsScheduleRule 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktApsScheduleRuleExportDto
{
    /// <summary>
    /// ApsScheduleRuleID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleRuleId { get; set; }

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
    /// 排程规则编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string ScheduleRuleCode { get; set; } = string.Empty;

    /// <summary>
    /// 排程规则名称
    /// </summary>
    public string ScheduleRuleName { get; set; } = string.Empty;

    /// <summary>
    /// 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
    /// </summary>
    public int PriorityStrategy { get; set; } = 0;

    /// <summary>
    /// 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
    /// </summary>
    public int TieBreakStrategy { get; set; } = 0;

    /// <summary>
    /// 优先同工作中心（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int PreferSameWorkCenter { get; set; } = 0;

    /// <summary>
    /// 日负载上限百分比（1～200；默认 100）
    /// </summary>
    public decimal MaxDailyLoadPercent { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 规则说明
    /// </summary>
    public string? RuleDescription { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int ScheduleRuleStatus { get; set; } = 0;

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
