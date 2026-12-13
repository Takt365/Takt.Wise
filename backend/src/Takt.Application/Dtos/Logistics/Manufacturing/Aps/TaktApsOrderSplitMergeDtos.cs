// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Aps
// 文件名称：TaktApsOrderSplitMergeDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：ApsOrderSplitMerge 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktApsOrderSplitMerge 生成，请按需审阅）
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
// ApsOrderSplitMerge 响应 DTO
// ========================================

/// <summary>
/// APS 订单拆分与合并（公司+工厂级；拆分/合并操作履历）
/// 对应前端 TaktApsOrderSplitMergeDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktApsOrderSplitMergeDto : TaktCompanyDtoBase
{
    /// <summary>
    /// ApsOrderSplitMergeID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsOrderSplitMergeId { get; set; }

    /// <summary>
    /// 拆分合并编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string SplitMergeCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=拆分 1=合并）
    /// </summary>
    public int ActionType { get; set; } = 0;

    /// <summary>
    /// 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
    /// </summary>
    public string SourceApsOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
    /// </summary>
    public string? ResultApsOrderCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源数量
    /// </summary>
    public decimal SourceQuantity { get; set; }

    /// <summary>
    /// 结果数量合计
    /// </summary>
    public decimal ResultQuantity { get; set; }

    /// <summary>
    /// 动作时间
    /// </summary>
    public DateTime ActionAt { get; set; }

    /// <summary>
    /// 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? OperatorEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 动作原因
    /// </summary>
    public string? ActionReason { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int SplitMergeStatus { get; set; } = 0;

}

// ========================================
// ApsOrderSplitMerge 查询 DTO
// ========================================

/// <summary>
/// ApsOrderSplitMerge 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktApsOrderSplitMergeQueryDto : TaktPagedQuery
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
    /// 拆分合并编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? SplitMergeCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=拆分 1=合并）
    /// </summary>
    public int? ActionType { get; set; }

    /// <summary>
    /// 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
    /// </summary>
    public string? SourceApsOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
    /// </summary>
    public string? ResultApsOrderCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源数量
    /// </summary>
    public decimal? SourceQuantity { get; set; }

    /// <summary>
    /// 结果数量合计
    /// </summary>
    public decimal? ResultQuantity { get; set; }

    /// <summary>
    /// 动作时间（范围查询-开始）
    /// </summary>
    public DateTime? ActionAtStart { get; set; }

    /// <summary>
    /// 动作时间（范围查询-结束）
    /// </summary>
    public DateTime? ActionAtEnd { get; set; }

    /// <summary>
    /// 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? OperatorEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 动作原因
    /// </summary>
    public string? ActionReason { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? SplitMergeStatus { get; set; }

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
// 创建ApsOrderSplitMerge DTO
// ========================================

/// <summary>
/// 创建ApsOrderSplitMerge DTO
/// </summary>
public class TaktApsOrderSplitMergeCreateDto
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
    /// 拆分合并编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [Required(ErrorMessage = "拆分合并编码（租户+公司+工厂内业务唯一）不能为空")]
    public string SplitMergeCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=拆分 1=合并）
    /// </summary>
    public int ActionType { get; set; } = 0;

    /// <summary>
    /// 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
    /// </summary>
    [Required(ErrorMessage = "来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）不能为空")]
    public string SourceApsOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
    /// </summary>
    public string? ResultApsOrderCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源数量
    /// </summary>
    public decimal SourceQuantity { get; set; }

    /// <summary>
    /// 结果数量合计
    /// </summary>
    public decimal ResultQuantity { get; set; }

    /// <summary>
    /// 动作时间
    /// </summary>
    public DateTime ActionAt { get; set; }

    /// <summary>
    /// 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? OperatorEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 动作原因
    /// </summary>
    public string? ActionReason { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int SplitMergeStatus { get; set; } = 0;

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
// 更新ApsOrderSplitMerge DTO
// ========================================

/// <summary>
/// 更新ApsOrderSplitMerge DTO
/// 继承 TaktApsOrderSplitMergeCreateDto，添加 ApsOrderSplitMergeId 字段
/// </summary>
public class TaktApsOrderSplitMergeUpdateDto : TaktApsOrderSplitMergeCreateDto
{
    /// <summary>
    /// ApsOrderSplitMergeID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsOrderSplitMergeId { get; set; }

}

// ========================================
// ApsOrderSplitMerge 状态 DTO
// ========================================

/// <summary>
/// ApsOrderSplitMerge 状态更新 DTO
/// </summary>
public class TaktApsOrderSplitMergeStatusDto
{
    /// <summary>
    /// ApsOrderSplitMergeID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsOrderSplitMergeId { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [Required(ErrorMessage = "状态（字典 sys_normal_disable；0=禁用 1=启用）不能为空")]
    public int SplitMergeStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// ApsOrderSplitMerge 导入模板行 DTO
/// </summary>
public class TaktApsOrderSplitMergeTemplateDto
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
    /// 拆分合并编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? SplitMergeCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=拆分 1=合并）
    /// </summary>
    public int? ActionType { get; set; }

    /// <summary>
    /// 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
    /// </summary>
    public string? SourceApsOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
    /// </summary>
    public string? ResultApsOrderCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源数量
    /// </summary>
    public decimal? SourceQuantity { get; set; }

    /// <summary>
    /// 结果数量合计
    /// </summary>
    public decimal? ResultQuantity { get; set; }

    /// <summary>
    /// 动作时间
    /// </summary>
    public DateTime? ActionAt { get; set; }

    /// <summary>
    /// 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? OperatorEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 动作原因
    /// </summary>
    public string? ActionReason { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? SplitMergeStatus { get; set; }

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
/// ApsOrderSplitMerge 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktApsOrderSplitMergeImportDto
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
    /// 拆分合并编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? SplitMergeCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=拆分 1=合并）
    /// </summary>
    public int? ActionType { get; set; }

    /// <summary>
    /// 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
    /// </summary>
    public string? SourceApsOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
    /// </summary>
    public string? ResultApsOrderCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源数量
    /// </summary>
    public decimal? SourceQuantity { get; set; }

    /// <summary>
    /// 结果数量合计
    /// </summary>
    public decimal? ResultQuantity { get; set; }

    /// <summary>
    /// 动作时间
    /// </summary>
    public DateTime? ActionAt { get; set; }

    /// <summary>
    /// 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? OperatorEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 动作原因
    /// </summary>
    public string? ActionReason { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? SplitMergeStatus { get; set; }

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
/// ApsOrderSplitMerge 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktApsOrderSplitMergeExportDto
{
    /// <summary>
    /// ApsOrderSplitMergeID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsOrderSplitMergeId { get; set; }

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
    /// 拆分合并编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string SplitMergeCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=拆分 1=合并）
    /// </summary>
    public int ActionType { get; set; } = 0;

    /// <summary>
    /// 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
    /// </summary>
    public string SourceApsOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
    /// </summary>
    public string? ResultApsOrderCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源数量
    /// </summary>
    public decimal SourceQuantity { get; set; }

    /// <summary>
    /// 结果数量合计
    /// </summary>
    public decimal ResultQuantity { get; set; }

    /// <summary>
    /// 动作时间
    /// </summary>
    public DateTime ActionAt { get; set; }

    /// <summary>
    /// 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? OperatorEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 动作原因
    /// </summary>
    public string? ActionReason { get; set; } = string.Empty;

    /// <summary>
    /// 结果说明
    /// </summary>
    public string? ResultMessage { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int SplitMergeStatus { get; set; } = 0;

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
