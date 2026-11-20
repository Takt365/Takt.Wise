// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Sales
// 文件名称：TaktSalesQuotationProduct.cs
// 创建时间：2026-06-06
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价成品/半成品行（Header→Product→Component）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Sales;

/// <summary>
/// 销售报价成品/半成品行（对应 BOM 头产品；构成件见 TaktSalesQuotationComponent）
/// </summary>
[SugarTable("takt_logistics_sales_quotation_product", "销售报价产品表")]
[SugarIndex("ix_sales_quotation_product_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_product_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_sales_quotation_product_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesQuotationHeaderId), OrderByType.Asc, nameof(LineNumber), OrderByType.Asc, true)]
public class TaktSalesQuotationProduct : TaktCompanyEntityBase
{
    /// <summary>
    /// 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_header_id", ColumnDescription = "销售报价ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_code", ColumnDescription = "销售报价编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 机种（选项 TaktBomMaterialCosts/model-options；DictValue=ModelCode；产品选项 TaktBomMaterialCosts/product-options，须传该机种；上月无成本头时改取该机种最新核算月）
    /// </summary>
    [SugarColumn(ColumnName = "model_code", ColumnDescription = "机种", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? ModelCode { get; set; }

    /// <summary>
    /// 成品/半成品物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode；按报价工厂过滤）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    [SugarColumn(ColumnName = "material_specification", ColumnDescription = "物料规格", ColumnDataType = "nvarchar", Length = 70, IsNullable = true)]
    public string? MaterialSpecification { get; set; }

    /// <summary>
    /// 海关编码（HS Code；与 TaktPackagingMaterial.HsCode 同长；报关必填）
    /// </summary>
    [SugarColumn(ColumnName = "hs_code", ColumnDescription = "海关编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string HsCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    [SugarColumn(ColumnName = "sales_unit", ColumnDescription = "销售单位", ColumnDataType = "nvarchar", Length = 5, IsNullable = false, DefaultValue = "PC")]
    public string SalesUnit { get; set; } = "PC";

    /// <summary>
    /// 报价数量（基本单位数量；新增默认 1）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_quantity", ColumnDescription = "报价数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "1")]
    public decimal QuotationQuantity { get; set; } = 1;

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 0；重算时 ≤0 按 1 换算）
    /// </summary>
    [SugarColumn(ColumnName = "sales_per_unit", ColumnDescription = "价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int SalesPerUnit { get; set; } = 0;

    /// <summary>
    /// 报价单价（取移动建议单价；IsPriceOverridden=1 时保留手工值；对应组件移动平均价）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_unit_price", ColumnDescription = "报价单价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationUnitPrice { get; set; } = 0;

    /// <summary>
    /// 移动报价单价（= 移动建议单价；重算回填；对应组件移动平均价）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_unit_price_moving", ColumnDescription = "移动报价单价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationUnitPriceMoving { get; set; } = 0;

    /// <summary>
    /// 标准报价单价（= 标准建议单价；重算回填；对应组件标准价格）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_unit_price_standard", ColumnDescription = "标准报价单价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationUnitPriceStandard { get; set; } = 0;

    /// <summary>
    /// 采购报价单价（= 采购建议单价；重算回填；对应组件采购价格）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_unit_price_purchase", ColumnDescription = "采购报价单价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationUnitPricePurchase { get; set; } = 0;

    /// <summary>
    /// 标准工时合计（分钟；按成品 MaterialCode 汇总 TaktStandardOperationTime.ConvertedMinutes）
    /// </summary>
    [SugarColumn(ColumnName = "std_minutes", ColumnDescription = "标准工时", ColumnDataType = "decimal", Length = 10, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal StdMinutes { get; set; } = 0;

    /// <summary>
    /// 标准点数合计（按成品 MaterialCode 汇总 TaktStandardOperationTime.StandardShorts；与 StdMinutes 成对）
    /// </summary>
    [SugarColumn(ColumnName = "std_shorts", ColumnDescription = "标准点数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int StdShorts { get; set; } = 0;

    /// <summary>
    /// 移动材料费（单件；BOM 组件按移动平均价汇总，含损耗）
    /// </summary>
    [SugarColumn(ColumnName = "material_cost_moving", ColumnDescription = "移动材料费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal MaterialCostMoving { get; set; } = 0;

    /// <summary>
    /// 标准材料费（单件；BOM 组件按标准价格汇总，含损耗）
    /// </summary>
    [SugarColumn(ColumnName = "material_cost_standard", ColumnDescription = "标准材料费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal MaterialCostStandard { get; set; } = 0;

    /// <summary>
    /// 采购材料费（单件；BOM 组件按采购价格汇总，含损耗）
    /// </summary>
    [SugarColumn(ColumnName = "material_cost_purchase", ColumnDescription = "采购材料费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal MaterialCostPurchase { get; set; } = 0;

    /// <summary>
    /// 人工费（单件；标准工时小时 × Header.LaborHourRate）
    /// </summary>
    [SugarColumn(ColumnName = "labor_cost", ColumnDescription = "人工费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal LaborCost { get; set; } = 0;

    /// <summary>
    /// 制造费（单件；标准工时小时 × Header.ManufacturingHourRate）
    /// </summary>
    [SugarColumn(ColumnName = "manufacturing_cost", ColumnDescription = "制造费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ManufacturingCost { get; set; } = 0;

    /// <summary>
    /// 包装费（单件；手输；重算 BOM/工时时保留）
    /// </summary>
    [SugarColumn(ColumnName = "packaging_cost", ColumnDescription = "包装费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal PackagingCost { get; set; } = 0;

    /// <summary>
    /// 运输费（单件；手输；重算 BOM/工时时保留）
    /// </summary>
    [SugarColumn(ColumnName = "transportation_cost", ColumnDescription = "运输费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal TransportationCost { get; set; } = 0;

    /// <summary>
    /// 报关费（单件；手输；重算 BOM/工时时保留）
    /// </summary>
    [SugarColumn(ColumnName = "customs_cost", ColumnDescription = "报关费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal CustomsCost { get; set; } = 0;

    /// <summary>
    /// 模具费（单件；冗余：自 TaktSalesQuotationMold.UnitMoldCost 汇总；重算保留明细后回填）
    /// </summary>
    [SugarColumn(ColumnName = "mold_cost", ColumnDescription = "模具费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal MoldCost { get; set; } = 0;

    /// <summary>
    /// 开发费（单件；手输；重算 BOM/工时时保留）
    /// </summary>
    [SugarColumn(ColumnName = "development_cost", ColumnDescription = "开发费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal DevelopmentCost { get; set; } = 0;

    /// <summary>
    /// 管理费（单件；手输；重算 BOM/工时时保留）
    /// </summary>
    [SugarColumn(ColumnName = "management_cost", ColumnDescription = "管理费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ManagementCost { get; set; } = 0;

    /// <summary>
    /// 风险费（单件；手输；重算 BOM/工时时保留）
    /// </summary>
    [SugarColumn(ColumnName = "risk_cost", ColumnDescription = "风险费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal RiskCost { get; set; } = 0;

    /// <summary>
    /// 移动单件成本（单件；移动材料费与人工、制造及各项费用合计）
    /// </summary>
    [SugarColumn(ColumnName = "unit_cost_moving", ColumnDescription = "移动单件成本", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal UnitCostMoving { get; set; } = 0;

    /// <summary>
    /// 标准单件成本（单件；标准材料费与人工、制造及各项费用合计）
    /// </summary>
    [SugarColumn(ColumnName = "unit_cost_standard", ColumnDescription = "标准单件成本", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal UnitCostStandard { get; set; } = 0;

    /// <summary>
    /// 采购单件成本（单件；采购材料费与人工、制造及各项费用合计）
    /// </summary>
    [SugarColumn(ColumnName = "unit_cost_purchase", ColumnDescription = "采购单件成本", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal UnitCostPurchase { get; set; } = 0;

    /// <summary>
    /// 利润率（百分比；0-100；手输后重算保留；三套单价共用；汇总落在本表）
    /// </summary>
    [SugarColumn(ColumnName = "profit_rate", ColumnDescription = "利润率", ColumnDataType = "decimal", Length = 5, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ProfitRate { get; set; } = 0;

    /// <summary>
    /// 移动利润额（单件；移动单件成本 × 利润率 / 100）
    /// </summary>
    [SugarColumn(ColumnName = "profit_amount_moving", ColumnDescription = "移动利润额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ProfitAmountMoving { get; set; } = 0;

    /// <summary>
    /// 标准利润额（单件；标准单件成本 × 利润率 / 100）
    /// </summary>
    [SugarColumn(ColumnName = "profit_amount_standard", ColumnDescription = "标准利润额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ProfitAmountStandard { get; set; } = 0;

    /// <summary>
    /// 采购利润额（单件；采购单件成本 × 利润率 / 100）
    /// </summary>
    [SugarColumn(ColumnName = "profit_amount_purchase", ColumnDescription = "采购利润额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ProfitAmountPurchase { get; set; } = 0;

    /// <summary>
    /// 移动建议单价（单件；移动单件成本 + 移动利润额）
    /// </summary>
    [SugarColumn(ColumnName = "suggested_unit_price_moving", ColumnDescription = "移动建议单价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal SuggestedUnitPriceMoving { get; set; } = 0;

    /// <summary>
    /// 标准建议单价（单件；标准单件成本 + 标准利润额）
    /// </summary>
    [SugarColumn(ColumnName = "suggested_unit_price_standard", ColumnDescription = "标准建议单价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal SuggestedUnitPriceStandard { get; set; } = 0;

    /// <summary>
    /// 采购建议单价（单件；采购单件成本 + 采购利润额）
    /// </summary>
    [SugarColumn(ColumnName = "suggested_unit_price_purchase", ColumnDescription = "采购建议单价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal SuggestedUnitPricePurchase { get; set; } = 0;

    /// <summary>
    /// 实际命中的 BOM 核算日
    /// </summary>
    [SugarColumn(ColumnName = "costing_date", ColumnDescription = "核算日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? CostingDate { get; set; }

    /// <summary>
    /// 是否手工覆盖单价（字典 sys_yes_no；0=否 1=是；为 1 时重算不覆盖 QuotationUnitPrice）
    /// </summary>
    [SugarColumn(ColumnName = "is_price_overridden", ColumnDescription = "单价已覆盖", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsPriceOverridden { get; set; } = 0;

    /// <summary>
    /// 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
    /// </summary>
    [SugarColumn(ColumnName = "discount_rate", ColumnDescription = "折扣率", ColumnDataType = "decimal", Length = 5, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal DiscountRate { get; set; } = 0;

    /// <summary>
    /// 折扣金额
    /// </summary>
    [SugarColumn(ColumnName = "discount_amount", ColumnDescription = "折扣金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal DiscountAmount { get; set; } = 0;

    /// <summary>
    /// 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    [SugarColumn(ColumnName = "tax_code", ColumnDescription = "税码", ColumnDataType = "nvarchar", Length = 4, IsNullable = true)]
    public string? TaxCode { get; set; }

    /// <summary>
    /// 含税金额
    /// </summary>
    [SugarColumn(ColumnName = "tax_included_amount", ColumnDescription = "含税金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal TaxIncludedAmount { get; set; } = 0;

    /// <summary>
    /// 未税金额
    /// </summary>
    [SugarColumn(ColumnName = "untaxed_amount", ColumnDescription = "未税金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal UntaxedAmount { get; set; } = 0;

    /// <summary>
    /// 税费
    /// </summary>
    [SugarColumn(ColumnName = "tax_amount", ColumnDescription = "税费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal TaxAmount { get; set; } = 0;

    /// <summary>
    /// 移动报价金额（数量 × 移动报价单价 / 价格单位 − 行折扣）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_amount_moving", ColumnDescription = "移动报价金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationAmountMoving { get; set; } = 0;

    /// <summary>
    /// 标准报价金额（数量 × 标准报价单价 / 价格单位 − 行折扣）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_amount_standard", ColumnDescription = "标准报价金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationAmountStandard { get; set; } = 0;

    /// <summary>
    /// 采购报价金额（数量 × 采购报价单价 / 价格单位 − 行折扣）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_amount_purchase", ColumnDescription = "采购报价金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationAmountPurchase { get; set; } = 0;

    /// <summary>
    /// 价格日期
    /// </summary>
    [SugarColumn(ColumnName = "pricing_date", ColumnDescription = "价格日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    [SugarColumn(ColumnName = "gross_weight", ColumnDescription = "毛重", ColumnDataType = "decimal", Length = 18, DecimalDigits = 10, IsNullable = true, DefaultValue = "0")]
    public decimal? GrossWeight { get; set; } = 0m;

    /// <summary>
    /// 净重
    /// </summary>
    [SugarColumn(ColumnName = "net_weight", ColumnDescription = "净重", ColumnDataType = "decimal", Length = 18, DecimalDigits = 10, IsNullable = true, DefaultValue = "0")]
    public decimal? NetWeight { get; set; } = 0m;

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    [SugarColumn(ColumnName = "weight_unit", ColumnDescription = "重量单位", ColumnDataType = "nvarchar", Length = 3, IsNullable = true)]
    public string? WeightUnit { get; set; }

    /// <summary>
    /// 体积
    /// </summary>
    [SugarColumn(ColumnName = "volume", ColumnDescription = "体积", ColumnDataType = "decimal", Length = 18, DecimalDigits = 10, IsNullable = true, DefaultValue = "0")]
    public decimal? Volume { get; set; } = 0m;

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    [SugarColumn(ColumnName = "volume_unit", ColumnDescription = "体积单位", ColumnDataType = "nvarchar", Length = 3, IsNullable = true)]
    public string? VolumeUnit { get; set; }

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_code", ColumnDescription = "利润中心", ColumnDataType = "nvarchar", Length = 4, IsNullable = true)]
    public string? ProfitCenterCode { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    [SugarColumn(ColumnName = "is_obsolete", ColumnDescription = "是否作废", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsObsolete { get; set; } = 0;

    // ========================================
    // 导航属性区域
    // ========================================

    /// <summary>
    /// 销售报价主表
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(SalesQuotationHeaderId))]
    public TaktSalesQuotationHeader? SalesQuotationHeader { get; set; }

    /// <summary>
    /// BOM 构成组件快照（仅材料组件）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktSalesQuotationComponent.SalesQuotationProductId))]
    public List<TaktSalesQuotationComponent>? Components { get; set; }

    /// <summary>
    /// 工序快照
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktSalesQuotationOperation.SalesQuotationProductId))]
    public List<TaktSalesQuotationOperation>? Operations { get; set; }

    /// <summary>
    /// 模具明细（一手维护；可多行）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktSalesQuotationMold.SalesQuotationProductId))]
    public List<TaktSalesQuotationMold>? Molds { get; set; }
}
