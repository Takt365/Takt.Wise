// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Sales
// 文件名称：TaktSalesQuotationHeader.cs
// 创建时间：2026-06-06
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价实体，定义销售报价领域模型
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Sales;

/// <summary>
/// Takt销售报价实体
/// </summary>
[SugarTable("takt_logistics_sales_quotation_header", "销售报价表")]
[SugarIndex("ix_sales_quotation_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_sales_quotation_code_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(SalesQuotationCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_sales_quotation_plant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_sales_quotation_customer_code", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(CustomerCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_sales_quotation_quotation_date", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(QuotationDate), OrderByType.Desc, false)]
[SugarIndex("ix_takt_logistics_sales_quotation_quotation_status", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(QuotationStatus), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_sales_quotation_approval_status", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ApprovalStatus), OrderByType.Asc, false)]
public class TaktSalesQuotationHeader : TaktApprovalEntityBase
{
    /// <summary>
    /// 销售报价编码（租户+公司+工厂内唯一；前缀 45 + 8 位序号；创建时由规则 LG-SLS-QUO 生成，非手输）
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_code", ColumnDescription = "销售报价编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string SalesQuotationCode { get; set; } = string.Empty;
    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    [SugarColumn(ColumnName = "customer_code", ColumnDescription = "客户编码", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string CustomerCode { get; set; } = string.Empty;
    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    [SugarColumn(ColumnName = "customer_name1", ColumnDescription = "客户名称1", ColumnDataType = "nvarchar", Length = 140, IsNullable = false)]
    public string CustomerName1 { get; set; } = string.Empty;
    /// <summary>
    /// 报价日期
    /// </summary>
    [SugarColumn(ColumnName = "quotation_date", ColumnDescription = "报价日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime QuotationDate { get; set; } = DateTime.Now;
    /// <summary>
    /// 有效起始日（空则创建时取报价日期）
    /// </summary>
    [SugarColumn(ColumnName = "valid_from", ColumnDescription = "有效起始日", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? ValidFrom { get; set; }
    /// <summary>
    /// 有效截至日（空则创建时取报价日期加一个月再减一天）
    /// </summary>
    [SugarColumn(ColumnName = "valid_to", ColumnDescription = "有效截至日", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? ValidTo { get; set; }
    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    [SugarColumn(ColumnName = "planned_delivery_time", ColumnDescription = "计划交货时间", ColumnDataType = "int", IsNullable = false, DefaultValue = "30")]
    public int PlannedDeliveryTime { get; set; } = 30;
    /// <summary>
    /// 最小起订量（基本单位数量，整数）
    /// </summary>
    [SugarColumn(ColumnName = "min_order_quantity", ColumnDescription = "最小起订量", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int MinOrderQuantity { get; set; } = 0;
    /// <summary>
    /// 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
    /// </summary>
    [SugarColumn(ColumnName = "sales_group", ColumnDescription = "销售组", ColumnDataType = "nvarchar", Length = 3, IsNullable = true)]
    public string? SalesGroup { get; set; }
    /// <summary>
    /// 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_type", ColumnDescription = "销售报价类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int SalesQuotationType { get; set; } = 0;
    /// <summary>
    /// 定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=V；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
    /// </summary>
    [SugarColumn(ColumnName = "pricing_procedure", ColumnDescription = "定价过程", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? PricingProcedure { get; set; }
    /// <summary>
    /// 定价条件编码（前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：销售报价）
    /// </summary>
    [SugarColumn(ColumnName = "pricing_condition_code", ColumnDescription = "定价条件编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? PricingConditionCode { get; set; }
    /// <summary>
    /// 报价总数量（基本单位数量）
    /// </summary>
    [SugarColumn(ColumnName = "total_quantity", ColumnDescription = "报价总数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal TotalQuantity { get; set; } = 0;
    /// <summary>
    /// 折扣金额
    /// </summary>
    [SugarColumn(ColumnName = "discount_amount", ColumnDescription = "折扣金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal DiscountAmount { get; set; } = 0;
    /// <summary>
    /// 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
    /// </summary>
    [SugarColumn(ColumnName = "currency_code", ColumnDescription = "结算币种", ColumnDataType = "nvarchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string CurrencyCode { get; set; } = "CNY";
    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    [SugarColumn(ColumnName = "tax_code", ColumnDescription = "税码", ColumnDataType = "nvarchar", Length = 4, IsNullable = true)]
    public string? TaxCode { get; set; }
    /// <summary>
    /// 税率（百分比整数；一单一税率；默认 0；由税码 TaxCode 回填，如 J2→13）
    /// </summary>
    [SugarColumn(ColumnName = "tax_rate", ColumnDescription = "税率", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int TaxRate { get; set; } = 0;
    /// <summary>
    /// 税费
    /// </summary>
    [SugarColumn(ColumnName = "tax_amount", ColumnDescription = "税费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TaxAmount { get; set; } = 0;
    /// <summary>
    /// 移动材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件移动材料成本）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_amount_moving", ColumnDescription = "移动材料金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationAmountMoving { get; set; } = 0;
    /// <summary>
    /// 标准材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件标准材料成本）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_amount_standard", ColumnDescription = "标准材料金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationAmountStandard { get; set; } = 0;
    /// <summary>
    /// 采购材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件采购材料成本）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_amount_purchase", ColumnDescription = "采购材料金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal QuotationAmountPurchase { get; set; } = 0;
    /// <summary>
    /// 移动报价总金额（重算回填：各成品按移动报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）
    /// </summary>
    [SugarColumn(ColumnName = "total_amount_moving", ColumnDescription = "移动报价总金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalAmountMoving { get; set; } = 0;
    /// <summary>
    /// 移动报价实付金额（重算回填：移动报价总金额 − 主表折扣金额 + 该套税费）
    /// </summary>
    [SugarColumn(ColumnName = "actual_amount_moving", ColumnDescription = "移动报价实付金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ActualAmountMoving { get; set; } = 0;
    /// <summary>
    /// 标准报价总金额（重算回填：各成品按标准报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）
    /// </summary>
    [SugarColumn(ColumnName = "total_amount_standard", ColumnDescription = "标准报价总金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalAmountStandard { get; set; } = 0;
    /// <summary>
    /// 标准报价实付金额（重算回填：标准报价总金额 − 主表折扣金额 + 该套税费）
    /// </summary>
    [SugarColumn(ColumnName = "actual_amount_standard", ColumnDescription = "标准报价实付金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ActualAmountStandard { get; set; } = 0;
    /// <summary>
    /// 采购报价总金额（重算回填：各成品按采购报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）
    /// </summary>
    [SugarColumn(ColumnName = "total_amount_purchase", ColumnDescription = "采购报价总金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalAmountPurchase { get; set; } = 0;
    /// <summary>
    /// 采购报价实付金额（重算回填：采购报价总金额 − 主表折扣金额 + 该套税费）
    /// </summary>
    [SugarColumn(ColumnName = "actual_amount_purchase", ColumnDescription = "采购报价实付金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ActualAmountPurchase { get; set; } = 0;
    /// <summary>
    /// 工时费率（元/小时；手输快照，BOM 驱动算价用）
    /// </summary>
    [SugarColumn(ColumnName = "labor_hour_rate", ColumnDescription = "工时费率", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal LaborHourRate { get; set; } = 0;
    /// <summary>
    /// 制造费率（元/小时；手输快照，BOM 驱动算价用）
    /// </summary>
    [SugarColumn(ColumnName = "manufacturing_hour_rate", ColumnDescription = "制造费率", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal ManufacturingHourRate { get; set; } = 0;
    /// <summary>
    /// 核算日期（匹配 BOM 成本行；空则用报价日期）
    /// </summary>
    [SugarColumn(ColumnName = "costing_date", ColumnDescription = "核算日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? CostingDate { get; set; }
    /// <summary>
    /// 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后按来源报价回填，一张报价可对应多张订单）
    /// </summary>
    [SugarColumn(ColumnName = "has_sales_order", ColumnDescription = "是否有销售订单", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int HasSalesOrder { get; set; } = 0;
    /// <summary>
    /// 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
    /// </summary>
    [SugarColumn(ColumnName = "quotation_status", ColumnDescription = "报价状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int QuotationStatus { get; set; } = 0;

    // ========================================
    // 导航属性区域
    // ========================================

    /// <summary>
    /// 销售报价成品/半成品行列表（Header→Product）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktSalesQuotationProduct.SalesQuotationHeaderId))]
    public List<TaktSalesQuotationProduct>? Products { get; set; }

    /// <summary>
    /// 销售报价 BOM 构成组件快照列表（Header→Product→Component）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktSalesQuotationComponent.SalesQuotationHeaderId))]
    public List<TaktSalesQuotationComponent>? Components { get; set; }

    /// <summary>
    /// 销售报价工序快照列表（Header→Product→Operation）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktSalesQuotationOperation.SalesQuotationHeaderId))]
    public List<TaktSalesQuotationOperation>? Operations { get; set; }

    /// <summary>
    /// 销售报价模具明细列表（Header→Product→Mold）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktSalesQuotationMold.SalesQuotationHeaderId))]
    public List<TaktSalesQuotationMold>? Molds { get; set; }
}
