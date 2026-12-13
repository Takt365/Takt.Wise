// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpParameterDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：MrpParameter 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMrpParameter 生成，请按需审阅）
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
// MrpParameter 响应 DTO
// ========================================

/// <summary>
/// MRP 参数设置（公司+工厂级；供运算向导默认加载）
/// 对应前端 TaktMrpParameterDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMrpParameterDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MrpParameterID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpParameterId { get; set; }

    /// <summary>
    /// 参数编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数名称
    /// </summary>
    public string ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）
    /// </summary>
    public int BomType { get; set; } = 0;

    /// <summary>
    /// BOM 最大展开层级（1～30；默认 20）
    /// </summary>
    public int MaxBomLevel { get; set; } = 0;

    /// <summary>
    /// 计入开放采购订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IncludeOpenPurchaseOrders { get; set; } = 0;

    /// <summary>
    /// 计入计划订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IncludePlannedOrders { get; set; } = 0;

    /// <summary>
    /// 考虑安全库存（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int ConsiderSafetyStock { get; set; } = 0;

    /// <summary>
    /// 批量规则类型（0=按需订货 1=固定批量 2=周期批量）
    /// </summary>
    public int LotSizingType { get; set; } = 0;

    /// <summary>
    /// 固定批量（LotSizingType=1 时有效）
    /// </summary>
    public decimal? FixedLotSize { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）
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
// MrpParameter 查询 DTO
// ========================================

/// <summary>
/// MrpParameter 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMrpParameterQueryDto : TaktPagedQuery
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
    /// BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）
    /// </summary>
    public int? BomType { get; set; }

    /// <summary>
    /// BOM 最大展开层级（1～30；默认 20）
    /// </summary>
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 考虑安全库存（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? ConsiderSafetyStock { get; set; }

    /// <summary>
    /// 批量规则类型（0=按需订货 1=固定批量 2=周期批量）
    /// </summary>
    public int? LotSizingType { get; set; }

    /// <summary>
    /// 固定批量（LotSizingType=1 时有效）
    /// </summary>
    public decimal? FixedLotSize { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）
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
// 创建MrpParameter DTO
// ========================================

/// <summary>
/// 创建MrpParameter DTO
/// </summary>
public class TaktMrpParameterCreateDto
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
    /// BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）
    /// </summary>
    public int BomType { get; set; } = 0;

    /// <summary>
    /// BOM 最大展开层级（1～30；默认 20）
    /// </summary>
    public int MaxBomLevel { get; set; } = 0;

    /// <summary>
    /// 计入开放采购订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IncludeOpenPurchaseOrders { get; set; } = 0;

    /// <summary>
    /// 计入计划订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IncludePlannedOrders { get; set; } = 0;

    /// <summary>
    /// 考虑安全库存（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int ConsiderSafetyStock { get; set; } = 0;

    /// <summary>
    /// 批量规则类型（0=按需订货 1=固定批量 2=周期批量）
    /// </summary>
    public int LotSizingType { get; set; } = 0;

    /// <summary>
    /// 固定批量（LotSizingType=1 时有效）
    /// </summary>
    public decimal? FixedLotSize { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）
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
// 更新MrpParameter DTO
// ========================================

/// <summary>
/// 更新MrpParameter DTO
/// 继承 TaktMrpParameterCreateDto，添加 MrpParameterId 字段
/// </summary>
public class TaktMrpParameterUpdateDto : TaktMrpParameterCreateDto
{
    /// <summary>
    /// MrpParameterID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpParameterId { get; set; }

}

// ========================================
// MrpParameter 状态 DTO
// ========================================

/// <summary>
/// MrpParameter 状态更新 DTO
/// </summary>
public class TaktMrpParameterStatusDto
{
    /// <summary>
    /// MrpParameterID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpParameterId { get; set; }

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
/// MrpParameter 导入模板行 DTO
/// </summary>
public class TaktMrpParameterTemplateDto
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
    /// BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）
    /// </summary>
    public int? BomType { get; set; }

    /// <summary>
    /// BOM 最大展开层级（1～30；默认 20）
    /// </summary>
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 考虑安全库存（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? ConsiderSafetyStock { get; set; }

    /// <summary>
    /// 批量规则类型（0=按需订货 1=固定批量 2=周期批量）
    /// </summary>
    public int? LotSizingType { get; set; }

    /// <summary>
    /// 固定批量（LotSizingType=1 时有效）
    /// </summary>
    public decimal? FixedLotSize { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）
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
/// MrpParameter 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMrpParameterImportDto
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
    /// BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）
    /// </summary>
    public int? BomType { get; set; }

    /// <summary>
    /// BOM 最大展开层级（1～30；默认 20）
    /// </summary>
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 考虑安全库存（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? ConsiderSafetyStock { get; set; }

    /// <summary>
    /// 批量规则类型（0=按需订货 1=固定批量 2=周期批量）
    /// </summary>
    public int? LotSizingType { get; set; }

    /// <summary>
    /// 固定批量（LotSizingType=1 时有效）
    /// </summary>
    public decimal? FixedLotSize { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）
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
/// MrpParameter 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMrpParameterExportDto
{
    /// <summary>
    /// MrpParameterID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpParameterId { get; set; }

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
    /// BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）
    /// </summary>
    public int BomType { get; set; } = 0;

    /// <summary>
    /// BOM 最大展开层级（1～30；默认 20）
    /// </summary>
    public int MaxBomLevel { get; set; } = 0;

    /// <summary>
    /// 计入开放采购订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IncludeOpenPurchaseOrders { get; set; } = 0;

    /// <summary>
    /// 计入计划订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IncludePlannedOrders { get; set; } = 0;

    /// <summary>
    /// 考虑安全库存（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int ConsiderSafetyStock { get; set; } = 0;

    /// <summary>
    /// 批量规则类型（0=按需订货 1=固定批量 2=周期批量）
    /// </summary>
    public int LotSizingType { get; set; } = 0;

    /// <summary>
    /// 固定批量（LotSizingType=1 时有效）
    /// </summary>
    public decimal? FixedLotSize { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）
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
