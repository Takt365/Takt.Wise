// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpHistoryDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：MrpHistory 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMrpHistory 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Mrp;

// ========================================
// MrpHistory 响应 DTO
// ========================================

/// <summary>
/// MRP 历史记录（运算/发布审计；页面只读查询与导出）
/// 对应前端 TaktMrpHistoryDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMrpHistoryDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MrpHistoryID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpHistoryId { get; set; }

    /// <summary>
    /// 历史编码（同次运算唯一业务码）
    /// </summary>
    public string HistoryCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 头表 名称（填充字段）
    /// </summary>
    public string? MaterialRequirementsPlanningHeaderName { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MPS 编码（冗余）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=运算 1=发布）
    /// </summary>
    public int ActionType { get; set; } = 0;

    /// <summary>
    /// 运算开始时间
    /// </summary>
    public DateTime RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
    /// </summary>
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 明细行数
    /// </summary>
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// BOM 类型（快照）
    /// </summary>
    public int? BomType { get; set; }

    /// <summary>
    /// 最大展开层级（快照）
    /// </summary>
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 参数编码（运算时采用的参数，可空）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（快照，可空）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

}

// ========================================
// MrpHistory 查询 DTO
// ========================================

/// <summary>
/// MrpHistory 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMrpHistoryQueryDto : TaktPagedQuery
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
    /// 历史编码（同次运算唯一业务码）
    /// </summary>
    public string? HistoryCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string? MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MPS 编码（冗余）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=运算 1=发布）
    /// </summary>
    public int? ActionType { get; set; }

    /// <summary>
    /// 运算开始时间（范围查询-开始）
    /// </summary>
    public DateTime? RunAtStart { get; set; }

    /// <summary>
    /// 运算开始时间（范围查询-结束）
    /// </summary>
    public DateTime? RunAtEnd { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int? ElapsedMs { get; set; }

    /// <summary>
    /// 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
    /// </summary>
    public int? ResultStatus { get; set; }

    /// <summary>
    /// 明细行数
    /// </summary>
    public int? LineCount { get; set; }

    /// <summary>
    /// BOM 类型（快照）
    /// </summary>
    public int? BomType { get; set; }

    /// <summary>
    /// 最大展开层级（快照）
    /// </summary>
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 参数编码（运算时采用的参数，可空）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（快照，可空）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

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
// 创建MrpHistory DTO
// ========================================

/// <summary>
/// 创建MrpHistory DTO
/// </summary>
public class TaktMrpHistoryCreateDto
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
    /// 历史编码（同次运算唯一业务码）
    /// </summary>
    [Required(ErrorMessage = "历史编码（同次运算唯一业务码）不能为空")]
    public string HistoryCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    [Required(ErrorMessage = "MRP 编码（冗余）不能为空")]
    public string MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MPS 编码（冗余）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=运算 1=发布）
    /// </summary>
    public int ActionType { get; set; } = 0;

    /// <summary>
    /// 运算开始时间
    /// </summary>
    public DateTime RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
    /// </summary>
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 明细行数
    /// </summary>
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// BOM 类型（快照）
    /// </summary>
    public int? BomType { get; set; }

    /// <summary>
    /// 最大展开层级（快照）
    /// </summary>
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 参数编码（运算时采用的参数，可空）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（快照，可空）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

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
// 更新MrpHistory DTO
// ========================================

/// <summary>
/// 更新MrpHistory DTO
/// 继承 TaktMrpHistoryCreateDto，添加 MrpHistoryId 字段
/// </summary>
public class TaktMrpHistoryUpdateDto : TaktMrpHistoryCreateDto
{
    /// <summary>
    /// MrpHistoryID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpHistoryId { get; set; }

}

// ========================================
// MrpHistory 状态 DTO
// ========================================

/// <summary>
/// MrpHistory 状态更新 DTO
/// </summary>
public class TaktMrpHistoryStatusDto
{
    /// <summary>
    /// MrpHistoryID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpHistoryId { get; set; }

    /// <summary>
    /// 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
    /// </summary>
    [Required(ErrorMessage = "结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）不能为空")]
    public int ResultStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MrpHistory 导入模板行 DTO
/// </summary>
public class TaktMrpHistoryTemplateDto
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
    /// 历史编码（同次运算唯一业务码）
    /// </summary>
    public string? HistoryCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string? MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MPS 编码（冗余）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=运算 1=发布）
    /// </summary>
    public int? ActionType { get; set; }

    /// <summary>
    /// 运算开始时间
    /// </summary>
    public DateTime? RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int? ElapsedMs { get; set; }

    /// <summary>
    /// 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
    /// </summary>
    public int? ResultStatus { get; set; }

    /// <summary>
    /// 明细行数
    /// </summary>
    public int? LineCount { get; set; }

    /// <summary>
    /// BOM 类型（快照）
    /// </summary>
    public int? BomType { get; set; }

    /// <summary>
    /// 最大展开层级（快照）
    /// </summary>
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 参数编码（运算时采用的参数，可空）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（快照，可空）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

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
/// MrpHistory 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMrpHistoryImportDto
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
    /// 历史编码（同次运算唯一业务码）
    /// </summary>
    public string? HistoryCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string? MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MPS 编码（冗余）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=运算 1=发布）
    /// </summary>
    public int? ActionType { get; set; }

    /// <summary>
    /// 运算开始时间
    /// </summary>
    public DateTime? RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int? ElapsedMs { get; set; }

    /// <summary>
    /// 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
    /// </summary>
    public int? ResultStatus { get; set; }

    /// <summary>
    /// 明细行数
    /// </summary>
    public int? LineCount { get; set; }

    /// <summary>
    /// BOM 类型（快照）
    /// </summary>
    public int? BomType { get; set; }

    /// <summary>
    /// 最大展开层级（快照）
    /// </summary>
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 参数编码（运算时采用的参数，可空）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（快照，可空）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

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
/// MrpHistory 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMrpHistoryExportDto
{
    /// <summary>
    /// MrpHistoryID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpHistoryId { get; set; }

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
    /// 历史编码（同次运算唯一业务码）
    /// </summary>
    public string HistoryCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MPS 编码（冗余）
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=运算 1=发布）
    /// </summary>
    public int ActionType { get; set; } = 0;

    /// <summary>
    /// 运算开始时间
    /// </summary>
    public DateTime RunAt { get; set; }

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
    /// </summary>
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 明细行数
    /// </summary>
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// BOM 类型（快照）
    /// </summary>
    public int? BomType { get; set; }

    /// <summary>
    /// 最大展开层级（快照）
    /// </summary>
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（快照；字典 sys_yes_no）
    /// </summary>
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 参数编码（运算时采用的参数，可空）
    /// </summary>
    public string? ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案编码（快照，可空）
    /// </summary>
    public string? PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    public string? ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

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
