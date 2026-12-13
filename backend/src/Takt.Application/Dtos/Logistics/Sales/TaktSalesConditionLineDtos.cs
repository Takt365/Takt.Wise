// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesConditionLineDtos.cs
// 创建时间：2026-09-21
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesConditionLine 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSalesConditionLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Sales;

// ========================================
// SalesConditionLine 响应 DTO
// ========================================

/// <summary>
/// Takt销售条件行实体（定价记录条件行；主子表：TaktSalesConditionHeader → Lines；本表一对多 → ScaleQuantities / ScaleValues）
/// 对应前端 TaktSalesConditionLineDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSalesConditionLineDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SalesConditionLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesConditionLineId { get; set; }

    /// <summary>
    /// 销售价格 ID（主子表关系；选项 TaktSalesConditionHeaders/options，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesConditionHeaderId { get; set; }

    /// <summary>
    /// 销售价格 名称（填充字段）
    /// </summary>
    public string? SalesConditionName { get; set; }

    /// <summary>
    /// 定价条件编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string SalesConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价序号（项号/序号，固定步长=10）
    /// </summary>
    public int SalesConditionSeq { get; set; } = 0;

    /// <summary>
    /// 条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）
    /// </summary>
    public string PriceType { get; set; } = string.Empty;

    /// <summary>
    /// 等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）
    /// </summary>
    public string? ScaleType { get; set; } = string.Empty;

    /// <summary>
    /// 等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）
    /// </summary>
    public string? ScaleBasis { get; set; } = string.Empty;

    /// <summary>
    /// 等级数量
    /// </summary>
    public decimal ScaleQuantity { get; set; }

    /// <summary>
    /// 等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）
    /// </summary>
    public string? ScaleUnit { get; set; } = string.Empty;

    /// <summary>
    /// 等级值
    /// </summary>
    public decimal ScaleValue { get; set; }

    /// <summary>
    /// 等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
    /// </summary>
    public string? ScaleCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）
    /// </summary>
    public string CalculationType { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 未税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal UntaxedPrice { get; set; }

    /// <summary>
    /// 含税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal TaxIncludedPrice { get; set; }

    /// <summary>
    /// 税费（冗余；含税−未税，打印用）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）
    /// </summary>
    public string ConditionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int PriceUnit { get; set; } = 0;

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 最小起订量（计量单位数量，整数）
    /// </summary>
    public int MinOrderQuantity { get; set; } = 0;

    /// <summary>
    /// 舍入值（基本单位数量，用于数量舍入，整数）
    /// </summary>
    public int RoundingValue { get; set; } = 0;

    /// <summary>
    /// 计划交货时间（天数，整数）
    /// </summary>
    public int PlannedDeliveryTimeDays { get; set; } = 0;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 数量等级行列表（主子表关系）
    /// （子表：TaktSalesConditionScaleQuantity）
    /// </summary>
    public List<TaktSalesConditionScaleQuantityDto>? ScaleQuantities { get; set; }

    /// <summary>
    /// 价值等级行列表（主子表关系）
    /// （子表：TaktSalesConditionScaleValue）
    /// </summary>
    public List<TaktSalesConditionScaleValueDto>? ScaleValues { get; set; }

}

// ========================================
// SalesConditionLine 查询 DTO
// ========================================

/// <summary>
/// SalesConditionLine 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSalesConditionLineQueryDto : TaktPagedQuery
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
    /// 销售价格 ID（主子表关系；选项 TaktSalesConditionHeaders/options，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesConditionHeaderId { get; set; }

    /// <summary>
    /// 定价条件编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string? SalesConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价序号（项号/序号，固定步长=10）
    /// </summary>
    public int? SalesConditionSeq { get; set; }

    /// <summary>
    /// 条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）
    /// </summary>
    public string? PriceType { get; set; } = string.Empty;

    /// <summary>
    /// 等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）
    /// </summary>
    public string? ScaleType { get; set; } = string.Empty;

    /// <summary>
    /// 等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）
    /// </summary>
    public string? ScaleBasis { get; set; } = string.Empty;

    /// <summary>
    /// 等级数量
    /// </summary>
    public decimal? ScaleQuantity { get; set; }

    /// <summary>
    /// 等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）
    /// </summary>
    public string? ScaleUnit { get; set; } = string.Empty;

    /// <summary>
    /// 等级值
    /// </summary>
    public decimal? ScaleValue { get; set; }

    /// <summary>
    /// 等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
    /// </summary>
    public string? ScaleCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）
    /// </summary>
    public string? CalculationType { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// 未税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal? UntaxedPrice { get; set; }

    /// <summary>
    /// 含税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal? TaxIncludedPrice { get; set; }

    /// <summary>
    /// 税费（冗余；含税−未税，打印用）
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）
    /// </summary>
    public string? ConditionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? PriceUnit { get; set; }

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 最小起订量（计量单位数量，整数）
    /// </summary>
    public int? MinOrderQuantity { get; set; }

    /// <summary>
    /// 舍入值（基本单位数量，用于数量舍入，整数）
    /// </summary>
    public int? RoundingValue { get; set; }

    /// <summary>
    /// 计划交货时间（天数，整数）
    /// </summary>
    public int? PlannedDeliveryTimeDays { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
// 创建SalesConditionLine DTO
// ========================================

/// <summary>
/// 创建SalesConditionLine DTO
/// </summary>
public class TaktSalesConditionLineCreateDto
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
    /// 销售价格 ID（主子表关系；选项 TaktSalesConditionHeaders/options，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesConditionHeaderId { get; set; }

    /// <summary>
    /// 定价条件编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string SalesConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价序号（项号/序号，固定步长=10）
    /// </summary>
    public int SalesConditionSeq { get; set; } = 0;

    /// <summary>
    /// 条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）
    /// </summary>
    [Required(ErrorMessage = "条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）不能为空")]
    public string PriceType { get; set; } = string.Empty;

    /// <summary>
    /// 等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）
    /// </summary>
    public string? ScaleType { get; set; } = string.Empty;

    /// <summary>
    /// 等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）
    /// </summary>
    public string? ScaleBasis { get; set; } = string.Empty;

    /// <summary>
    /// 等级数量
    /// </summary>
    public decimal ScaleQuantity { get; set; }

    /// <summary>
    /// 等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）
    /// </summary>
    public string? ScaleUnit { get; set; } = string.Empty;

    /// <summary>
    /// 等级值
    /// </summary>
    public decimal ScaleValue { get; set; }

    /// <summary>
    /// 等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
    /// </summary>
    public string? ScaleCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）
    /// </summary>
    [Required(ErrorMessage = "计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）不能为空")]
    public string CalculationType { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 未税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal UntaxedPrice { get; set; }

    /// <summary>
    /// 含税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal TaxIncludedPrice { get; set; }

    /// <summary>
    /// 税费（冗余；含税−未税，打印用）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）
    /// </summary>
    [Required(ErrorMessage = "条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）不能为空")]
    public string ConditionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int PriceUnit { get; set; } = 0;

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    [Required(ErrorMessage = "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）不能为空")]
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 最小起订量（计量单位数量，整数）
    /// </summary>
    public int MinOrderQuantity { get; set; } = 0;

    /// <summary>
    /// 舍入值（基本单位数量，用于数量舍入，整数）
    /// </summary>
    public int RoundingValue { get; set; } = 0;

    /// <summary>
    /// 计划交货时间（天数，整数）
    /// </summary>
    public int PlannedDeliveryTimeDays { get; set; } = 0;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 数量等级行列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesConditionScaleQuantityCreateDto>? ScaleQuantities { get; set; }

    /// <summary>
    /// 价值等级行列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesConditionScaleValueCreateDto>? ScaleValues { get; set; }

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
// 更新SalesConditionLine DTO
// ========================================

/// <summary>
/// 更新SalesConditionLine DTO
/// 继承 TaktSalesConditionLineCreateDto，添加 SalesConditionLineId 字段
/// </summary>
public class TaktSalesConditionLineUpdateDto : TaktSalesConditionLineCreateDto
{
    /// <summary>
    /// SalesConditionLineID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesConditionLineId { get; set; }

    /// <summary>
    /// 数量等级行列表（主子表关系）（子表，级联保存）
    /// </summary>
    public new List<TaktSalesConditionScaleQuantityUpdateDto>? ScaleQuantities { get; set; }

    /// <summary>
    /// 价值等级行列表（主子表关系）（子表，级联保存）
    /// </summary>
    public new List<TaktSalesConditionScaleValueUpdateDto>? ScaleValues { get; set; }

}

// ========================================
// SalesConditionLine 作废 DTO
// ========================================

/// <summary>
/// SalesConditionLine 作废/撤销作废 DTO
/// </summary>
public class TaktSalesConditionLineObsoleteDto
{
    /// <summary>
    /// SalesConditionLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesConditionLineId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SalesConditionLine 导入模板行 DTO
/// </summary>
public class TaktSalesConditionLineTemplateDto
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
    /// 销售价格 ID（主子表关系；选项 TaktSalesConditionHeaders/options，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesConditionHeaderId { get; set; }

    /// <summary>
    /// 定价条件编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string? SalesConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价序号（项号/序号，固定步长=10）
    /// </summary>
    public int? SalesConditionSeq { get; set; }

    /// <summary>
    /// 条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）
    /// </summary>
    public string? PriceType { get; set; } = string.Empty;

    /// <summary>
    /// 等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）
    /// </summary>
    public string? ScaleType { get; set; } = string.Empty;

    /// <summary>
    /// 等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）
    /// </summary>
    public string? ScaleBasis { get; set; } = string.Empty;

    /// <summary>
    /// 等级数量
    /// </summary>
    public decimal? ScaleQuantity { get; set; }

    /// <summary>
    /// 等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）
    /// </summary>
    public string? ScaleUnit { get; set; } = string.Empty;

    /// <summary>
    /// 等级值
    /// </summary>
    public decimal? ScaleValue { get; set; }

    /// <summary>
    /// 等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
    /// </summary>
    public string? ScaleCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）
    /// </summary>
    public string? CalculationType { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// 未税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal? UntaxedPrice { get; set; }

    /// <summary>
    /// 含税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal? TaxIncludedPrice { get; set; }

    /// <summary>
    /// 税费（冗余；含税−未税，打印用）
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）
    /// </summary>
    public string? ConditionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? PriceUnit { get; set; }

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 最小起订量（计量单位数量，整数）
    /// </summary>
    public int? MinOrderQuantity { get; set; }

    /// <summary>
    /// 舍入值（基本单位数量，用于数量舍入，整数）
    /// </summary>
    public int? RoundingValue { get; set; }

    /// <summary>
    /// 计划交货时间（天数，整数）
    /// </summary>
    public int? PlannedDeliveryTimeDays { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 数量等级行列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesConditionScaleQuantityCreateDto>? ScaleQuantities { get; set; }

    /// <summary>
    /// 价值等级行列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesConditionScaleValueCreateDto>? ScaleValues { get; set; }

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
/// SalesConditionLine 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSalesConditionLineImportDto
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
    /// 销售价格 ID（主子表关系；选项 TaktSalesConditionHeaders/options，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesConditionHeaderId { get; set; }

    /// <summary>
    /// 定价条件编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string? SalesConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价序号（项号/序号，固定步长=10）
    /// </summary>
    public int? SalesConditionSeq { get; set; }

    /// <summary>
    /// 条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）
    /// </summary>
    public string? PriceType { get; set; } = string.Empty;

    /// <summary>
    /// 等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）
    /// </summary>
    public string? ScaleType { get; set; } = string.Empty;

    /// <summary>
    /// 等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）
    /// </summary>
    public string? ScaleBasis { get; set; } = string.Empty;

    /// <summary>
    /// 等级数量
    /// </summary>
    public decimal? ScaleQuantity { get; set; }

    /// <summary>
    /// 等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）
    /// </summary>
    public string? ScaleUnit { get; set; } = string.Empty;

    /// <summary>
    /// 等级值
    /// </summary>
    public decimal? ScaleValue { get; set; }

    /// <summary>
    /// 等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
    /// </summary>
    public string? ScaleCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）
    /// </summary>
    public string? CalculationType { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// 未税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal? UntaxedPrice { get; set; }

    /// <summary>
    /// 含税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal? TaxIncludedPrice { get; set; }

    /// <summary>
    /// 税费（冗余；含税−未税，打印用）
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）
    /// </summary>
    public string? ConditionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? PriceUnit { get; set; }

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 最小起订量（计量单位数量，整数）
    /// </summary>
    public int? MinOrderQuantity { get; set; }

    /// <summary>
    /// 舍入值（基本单位数量，用于数量舍入，整数）
    /// </summary>
    public int? RoundingValue { get; set; }

    /// <summary>
    /// 计划交货时间（天数，整数）
    /// </summary>
    public int? PlannedDeliveryTimeDays { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 数量等级行列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesConditionScaleQuantityCreateDto>? ScaleQuantities { get; set; }

    /// <summary>
    /// 价值等级行列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesConditionScaleValueCreateDto>? ScaleValues { get; set; }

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
/// SalesConditionLine 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSalesConditionLineExportDto
{
    /// <summary>
    /// SalesConditionLineID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesConditionLineId { get; set; }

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
    /// 销售价格 ID（主子表关系；选项 TaktSalesConditionHeaders/options，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesConditionHeaderId { get; set; }

    /// <summary>
    /// 定价条件编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string SalesConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价序号（项号/序号，固定步长=10）
    /// </summary>
    public int SalesConditionSeq { get; set; } = 0;

    /// <summary>
    /// 条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）
    /// </summary>
    public string PriceType { get; set; } = string.Empty;

    /// <summary>
    /// 等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）
    /// </summary>
    public string? ScaleType { get; set; } = string.Empty;

    /// <summary>
    /// 等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）
    /// </summary>
    public string? ScaleBasis { get; set; } = string.Empty;

    /// <summary>
    /// 等级数量
    /// </summary>
    public decimal ScaleQuantity { get; set; }

    /// <summary>
    /// 等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）
    /// </summary>
    public string? ScaleUnit { get; set; } = string.Empty;

    /// <summary>
    /// 等级值
    /// </summary>
    public decimal ScaleValue { get; set; }

    /// <summary>
    /// 等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
    /// </summary>
    public string? ScaleCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）
    /// </summary>
    public string CalculationType { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 未税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal UntaxedPrice { get; set; }

    /// <summary>
    /// 含税价格（冗余；可由 Price 与税码推算后回写）
    /// </summary>
    public decimal TaxIncludedPrice { get; set; }

    /// <summary>
    /// 税费（冗余；含税−未税，打印用）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）
    /// </summary>
    public string ConditionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int PriceUnit { get; set; } = 0;

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 最小起订量（计量单位数量，整数）
    /// </summary>
    public int MinOrderQuantity { get; set; } = 0;

    /// <summary>
    /// 舍入值（基本单位数量，用于数量舍入，整数）
    /// </summary>
    public int RoundingValue { get; set; } = 0;

    /// <summary>
    /// 计划交货时间（天数，整数）
    /// </summary>
    public int PlannedDeliveryTimeDays { get; set; } = 0;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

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
