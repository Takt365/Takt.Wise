// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesQuotationProductDtos.cs
// 创建时间：2026-09-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesQuotationProduct 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSalesQuotationProduct 生成，请按需审阅）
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
// SalesQuotationProduct 响应 DTO
// ========================================

/// <summary>
/// Takt销售报价明细实体
/// 对应前端 TaktSalesQuotationProductDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSalesQuotationProductDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SalesQuotationProductID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

    /// <summary>
    /// 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
    /// </summary>
    public string? SalesQuotationName { get; set; }

    /// <summary>
    /// 销售报价编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 机种（按物料编码取 TaktModelDestination.ModelCode；同一物料多个机种时在行上选择）
    /// </summary>
    public string? ModelCode { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 海关编码（HS Code；报关必填）
    /// </summary>
    public string HsCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string SalesUnit { get; set; } = string.Empty;

    /// <summary>
    /// 报价数量（基本单位数量）
    /// </summary>
    public decimal QuotationQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int SalesPerUnit { get; set; } = 0;

    /// <summary>
    /// 报价单价（取移动价建议单价）
    /// </summary>
    public decimal QuotationUnitPrice { get; set; }

    /// <summary>移动报价单价</summary>
    public decimal QuotationUnitPriceMoving { get; set; }

    /// <summary>标准报价单价</summary>
    public decimal QuotationUnitPriceStandard { get; set; }

    /// <summary>采购报价单价</summary>
    public decimal QuotationUnitPricePurchase { get; set; }

    /// <summary>
    /// 标准工时合计（分钟）
    /// </summary>
    public decimal StdMinutes { get; set; }

    /// <summary>
    /// 标准点数合计
    /// </summary>
    public int StdShorts { get; set; }

    /// <summary>移动材料费</summary>
    public decimal MaterialCostMoving { get; set; }

    /// <summary>标准材料费</summary>
    public decimal MaterialCostStandard { get; set; }

    /// <summary>采购材料费</summary>
    public decimal MaterialCostPurchase { get; set; }

    /// <summary>
    /// 人工费（单件）
    /// </summary>
    public decimal LaborCost { get; set; }

    /// <summary>
    /// 制造费（单件）
    /// </summary>
    public decimal ManufacturingCost { get; set; }

    /// <summary>
    /// 包装费（单件）
    /// </summary>
    public decimal PackagingCost { get; set; }

    /// <summary>
    /// 运输费（单件）
    /// </summary>
    public decimal TransportationCost { get; set; }

    /// <summary>
    /// 报关费（单件）
    /// </summary>
    public decimal CustomsCost { get; set; }

    /// <summary>
    /// 模具费（单件）
    /// </summary>
    public decimal MoldCost { get; set; }

    /// <summary>
    /// 开发费（单件）
    /// </summary>
    public decimal DevelopmentCost { get; set; }

    /// <summary>
    /// 管理费（单件）
    /// </summary>
    public decimal ManagementCost { get; set; }

    /// <summary>
    /// 风险费（单件）
    /// </summary>
    public decimal RiskCost { get; set; }

    /// <summary>移动单件成本</summary>
    public decimal UnitCostMoving { get; set; }

    /// <summary>标准单件成本</summary>
    public decimal UnitCostStandard { get; set; }

    /// <summary>采购单件成本</summary>
    public decimal UnitCostPurchase { get; set; }

    /// <summary>
    /// 利润率（冗余：自成本测算主表；0-100）
    /// </summary>
    public decimal ProfitRate { get; set; }

    /// <summary>移动利润额</summary>
    public decimal ProfitAmountMoving { get; set; }

    /// <summary>标准利润额</summary>
    public decimal ProfitAmountStandard { get; set; }

    /// <summary>采购利润额</summary>
    public decimal ProfitAmountPurchase { get; set; }

    /// <summary>移动建议单价</summary>
    public decimal SuggestedUnitPriceMoving { get; set; }

    /// <summary>标准建议单价</summary>
    public decimal SuggestedUnitPriceStandard { get; set; }

    /// <summary>采购建议单价</summary>
    public decimal SuggestedUnitPricePurchase { get; set; }

    /// <summary>
    /// 实际命中的 BOM 核算日
    /// </summary>
    public DateTime? CostingDate { get; set; }

    /// <summary>
    /// 是否手工覆盖单价（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsPriceOverridden { get; set; }

    /// <summary>
    /// 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
    /// </summary>
    public decimal DiscountRate { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>移动报价金额</summary>
    public decimal QuotationAmountMoving { get; set; }

    /// <summary>标准报价金额</summary>
    public decimal QuotationAmountStandard { get; set; }

    /// <summary>采购报价金额</summary>
    public decimal QuotationAmountPurchase { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 销售报价主表
    /// （主表：TaktSalesQuotationHeader）
    /// </summary>
    public TaktSalesQuotationHeaderDto? SalesQuotationHeader { get; set; }

}

// ========================================
// SalesQuotationProduct 查询 DTO
// ========================================

/// <summary>
/// SalesQuotationProduct 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSalesQuotationProductQueryDto : TaktPagedQuery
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
    /// 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string? SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 海关编码（HS Code；报关必填）
    /// </summary>
    public string HsCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? SalesUnit { get; set; } = string.Empty;

    /// <summary>
    /// 报价数量（基本单位数量）
    /// </summary>
    public decimal? QuotationQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? SalesPerUnit { get; set; }

    /// <summary>
    /// 报价单价
    /// </summary>
    public decimal? QuotationUnitPrice { get; set; }

    /// <summary>
    /// 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
    /// </summary>
    public decimal? DiscountRate { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal? DiscountAmount { get; set; }

    /// <summary>
    /// 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal? TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal? UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>移动报价金额</summary>
    public decimal? QuotationAmountMoving { get; set; }

    /// <summary>标准报价金额</summary>
    public decimal? QuotationAmountStandard { get; set; }

    /// <summary>采购报价金额</summary>
    public decimal? QuotationAmountPurchase { get; set; }

    /// <summary>
    /// 价格日期（范围查询-开始）
    /// </summary>
    public DateTime? PricingDateStart { get; set; }

    /// <summary>
    /// 价格日期（范围查询-结束）
    /// </summary>
    public DateTime? PricingDateEnd { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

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
// 创建SalesQuotationProduct DTO
// ========================================

/// <summary>
/// 创建SalesQuotationProduct DTO
/// </summary>
public class TaktSalesQuotationProductCreateDto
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
    /// 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 机种（按物料编码取 TaktModelDestination.ModelCode；同一物料多个机种时在行上选择）
    /// </summary>
    public string? ModelCode { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [Required(ErrorMessage = "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    [Required(ErrorMessage = "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）不能为空")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 海关编码（HS Code；报关必填）
    /// </summary>
    [Required(ErrorMessage = "海关编码不能为空")]
    public string HsCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    [Required(ErrorMessage = "销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）不能为空")]
    public string SalesUnit { get; set; } = string.Empty;

    /// <summary>
    /// 报价数量（基本单位数量）
    /// </summary>
    public decimal QuotationQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int SalesPerUnit { get; set; } = 0;

    /// <summary>
    /// 报价单价（取移动价建议单价）
    /// </summary>
    public decimal QuotationUnitPrice { get; set; }

    /// <summary>移动报价单价</summary>
    public decimal QuotationUnitPriceMoving { get; set; }

    /// <summary>标准报价单价</summary>
    public decimal QuotationUnitPriceStandard { get; set; }

    /// <summary>采购报价单价</summary>
    public decimal QuotationUnitPricePurchase { get; set; }

    /// <summary>
    /// 标准工时合计（分钟）
    /// </summary>
    public decimal StdMinutes { get; set; }

    /// <summary>
    /// 标准点数合计
    /// </summary>
    public int StdShorts { get; set; }

    /// <summary>移动材料费</summary>
    public decimal MaterialCostMoving { get; set; }

    /// <summary>标准材料费</summary>
    public decimal MaterialCostStandard { get; set; }

    /// <summary>采购材料费</summary>
    public decimal MaterialCostPurchase { get; set; }

    /// <summary>
    /// 人工费（单件）
    /// </summary>
    public decimal LaborCost { get; set; }

    /// <summary>
    /// 制造费（单件）
    /// </summary>
    public decimal ManufacturingCost { get; set; }

    /// <summary>
    /// 包装费（单件）
    /// </summary>
    public decimal PackagingCost { get; set; }

    /// <summary>
    /// 运输费（单件）
    /// </summary>
    public decimal TransportationCost { get; set; }

    /// <summary>
    /// 报关费（单件）
    /// </summary>
    public decimal CustomsCost { get; set; }

    /// <summary>
    /// 模具费（单件）
    /// </summary>
    public decimal MoldCost { get; set; }

    /// <summary>
    /// 开发费（单件）
    /// </summary>
    public decimal DevelopmentCost { get; set; }

    /// <summary>
    /// 管理费（单件）
    /// </summary>
    public decimal ManagementCost { get; set; }

    /// <summary>
    /// 风险费（单件）
    /// </summary>
    public decimal RiskCost { get; set; }

    /// <summary>移动单件成本</summary>
    public decimal UnitCostMoving { get; set; }

    /// <summary>标准单件成本</summary>
    public decimal UnitCostStandard { get; set; }

    /// <summary>采购单件成本</summary>
    public decimal UnitCostPurchase { get; set; }

    /// <summary>
    /// 利润率（冗余：自成本测算主表；0-100）
    /// </summary>
    public decimal ProfitRate { get; set; }

    /// <summary>移动利润额</summary>
    public decimal ProfitAmountMoving { get; set; }

    /// <summary>标准利润额</summary>
    public decimal ProfitAmountStandard { get; set; }

    /// <summary>采购利润额</summary>
    public decimal ProfitAmountPurchase { get; set; }

    /// <summary>移动建议单价</summary>
    public decimal SuggestedUnitPriceMoving { get; set; }

    /// <summary>标准建议单价</summary>
    public decimal SuggestedUnitPriceStandard { get; set; }

    /// <summary>采购建议单价</summary>
    public decimal SuggestedUnitPricePurchase { get; set; }

    /// <summary>
    /// 实际命中的 BOM 核算日
    /// </summary>
    public DateTime? CostingDate { get; set; }

    /// <summary>
    /// 是否手工覆盖单价（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsPriceOverridden { get; set; }

    /// <summary>
    /// 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
    /// </summary>
    public decimal DiscountRate { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>移动报价金额</summary>
    public decimal QuotationAmountMoving { get; set; }

    /// <summary>标准报价金额</summary>
    public decimal QuotationAmountStandard { get; set; }

    /// <summary>采购报价金额</summary>
    public decimal QuotationAmountPurchase { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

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

}

// ========================================
// 更新SalesQuotationProduct DTO
// ========================================

/// <summary>
/// 更新SalesQuotationProduct DTO
/// 继承 TaktSalesQuotationProductCreateDto，添加 SalesQuotationProductId 字段
/// </summary>
public class TaktSalesQuotationProductUpdateDto : TaktSalesQuotationProductCreateDto
{
    /// <summary>
    /// SalesQuotationProductID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

}

// ========================================
// SalesQuotationProduct 作废 DTO
// ========================================

/// <summary>
/// SalesQuotationProduct 作废/撤销作废 DTO
/// </summary>
public class TaktSalesQuotationProductObsoleteDto
{
    /// <summary>
    /// SalesQuotationProductID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SalesQuotationProduct 导入模板行 DTO
/// </summary>
public class TaktSalesQuotationProductTemplateDto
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
    /// 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string? SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 海关编码（HS Code；报关必填）
    /// </summary>
    public string HsCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? SalesUnit { get; set; } = string.Empty;

    /// <summary>
    /// 报价数量（基本单位数量）
    /// </summary>
    public decimal? QuotationQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? SalesPerUnit { get; set; }

    /// <summary>
    /// 报价单价
    /// </summary>
    public decimal? QuotationUnitPrice { get; set; }

    /// <summary>
    /// 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
    /// </summary>
    public decimal? DiscountRate { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal? DiscountAmount { get; set; }

    /// <summary>
    /// 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal? TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal? UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>移动报价金额</summary>
    public decimal? QuotationAmountMoving { get; set; }

    /// <summary>标准报价金额</summary>
    public decimal? QuotationAmountStandard { get; set; }

    /// <summary>采购报价金额</summary>
    public decimal? QuotationAmountPurchase { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

}

/// <summary>
/// SalesQuotationProduct 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSalesQuotationProductImportDto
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
    /// 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string? SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 海关编码（HS Code；报关必填）
    /// </summary>
    public string HsCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? SalesUnit { get; set; } = string.Empty;

    /// <summary>
    /// 报价数量（基本单位数量）
    /// </summary>
    public decimal? QuotationQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? SalesPerUnit { get; set; }

    /// <summary>
    /// 报价单价
    /// </summary>
    public decimal? QuotationUnitPrice { get; set; }

    /// <summary>
    /// 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
    /// </summary>
    public decimal? DiscountRate { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal? DiscountAmount { get; set; }

    /// <summary>
    /// 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal? TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal? UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>移动报价金额</summary>
    public decimal? QuotationAmountMoving { get; set; }

    /// <summary>标准报价金额</summary>
    public decimal? QuotationAmountStandard { get; set; }

    /// <summary>采购报价金额</summary>
    public decimal? QuotationAmountPurchase { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
// 导出 DTO
// ========================================

/// <summary>
/// SalesQuotationProduct 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSalesQuotationProductExportDto
{
    /// <summary>
    /// SalesQuotationProductID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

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
    /// 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 机种（按物料编码取 TaktModelDestination.ModelCode；同一物料多个机种时在行上选择）
    /// </summary>
    public string? ModelCode { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 海关编码（HS Code；报关必填）
    /// </summary>
    public string HsCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string SalesUnit { get; set; } = string.Empty;

    /// <summary>
    /// 报价数量（基本单位数量）
    /// </summary>
    public decimal QuotationQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int SalesPerUnit { get; set; } = 0;

    /// <summary>
    /// 报价单价（取移动价建议单价）
    /// </summary>
    public decimal QuotationUnitPrice { get; set; }

    /// <summary>移动报价单价</summary>
    public decimal QuotationUnitPriceMoving { get; set; }

    /// <summary>标准报价单价</summary>
    public decimal QuotationUnitPriceStandard { get; set; }

    /// <summary>采购报价单价</summary>
    public decimal QuotationUnitPricePurchase { get; set; }

    /// <summary>
    /// 标准工时合计（分钟）
    /// </summary>
    public decimal StdMinutes { get; set; }

    /// <summary>
    /// 标准点数合计
    /// </summary>
    public int StdShorts { get; set; }

    /// <summary>移动材料费</summary>
    public decimal MaterialCostMoving { get; set; }

    /// <summary>标准材料费</summary>
    public decimal MaterialCostStandard { get; set; }

    /// <summary>采购材料费</summary>
    public decimal MaterialCostPurchase { get; set; }

    /// <summary>
    /// 人工费（单件）
    /// </summary>
    public decimal LaborCost { get; set; }

    /// <summary>
    /// 制造费（单件）
    /// </summary>
    public decimal ManufacturingCost { get; set; }

    /// <summary>
    /// 包装费（单件）
    /// </summary>
    public decimal PackagingCost { get; set; }

    /// <summary>
    /// 运输费（单件）
    /// </summary>
    public decimal TransportationCost { get; set; }

    /// <summary>
    /// 报关费（单件）
    /// </summary>
    public decimal CustomsCost { get; set; }

    /// <summary>
    /// 模具费（单件）
    /// </summary>
    public decimal MoldCost { get; set; }

    /// <summary>
    /// 开发费（单件）
    /// </summary>
    public decimal DevelopmentCost { get; set; }

    /// <summary>
    /// 管理费（单件）
    /// </summary>
    public decimal ManagementCost { get; set; }

    /// <summary>
    /// 风险费（单件）
    /// </summary>
    public decimal RiskCost { get; set; }

    /// <summary>移动单件成本</summary>
    public decimal UnitCostMoving { get; set; }

    /// <summary>标准单件成本</summary>
    public decimal UnitCostStandard { get; set; }

    /// <summary>采购单件成本</summary>
    public decimal UnitCostPurchase { get; set; }

    /// <summary>
    /// 利润率（冗余：自成本测算主表；0-100）
    /// </summary>
    public decimal ProfitRate { get; set; }

    /// <summary>移动利润额</summary>
    public decimal ProfitAmountMoving { get; set; }

    /// <summary>标准利润额</summary>
    public decimal ProfitAmountStandard { get; set; }

    /// <summary>采购利润额</summary>
    public decimal ProfitAmountPurchase { get; set; }

    /// <summary>移动建议单价</summary>
    public decimal SuggestedUnitPriceMoving { get; set; }

    /// <summary>标准建议单价</summary>
    public decimal SuggestedUnitPriceStandard { get; set; }

    /// <summary>采购建议单价</summary>
    public decimal SuggestedUnitPricePurchase { get; set; }

    /// <summary>
    /// 实际命中的 BOM 核算日
    /// </summary>
    public DateTime? CostingDate { get; set; }

    /// <summary>
    /// 是否手工覆盖单价（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsPriceOverridden { get; set; }

    /// <summary>
    /// 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
    /// </summary>
    public decimal DiscountRate { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>移动报价金额</summary>
    public decimal QuotationAmountMoving { get; set; }

    /// <summary>标准报价金额</summary>
    public decimal QuotationAmountStandard { get; set; }

    /// <summary>采购报价金额</summary>
    public decimal QuotationAmountPurchase { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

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
