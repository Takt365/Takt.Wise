#nullable enable
// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Sales
// 文件名称：TaktSalesQuotationTooling.cs
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价模具装备明细（Header→Product→Tooling；一产品可多模具装备；汇总单件模具装备费）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Sales;

/// <summary>
/// 销售报价模具装备明细（手维护；重算时保留；UnitToolingCost 汇总写入 Product.ToolingCost）
/// </summary>
[SugarTable("takt_logistics_sales_quotation_tooling", "销售报价模具装备明细表")]
[SugarIndex("ix_sales_quotation_tooling_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_tooling_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_tooling_header", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesQuotationHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_tooling_product", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesQuotationProductId), OrderByType.Asc, false)]
[SugarIndex(
    "ix_sales_quotation_tooling_unique",
    nameof(TenantCode), OrderByType.Asc,
    nameof(CompanyCode), OrderByType.Asc,
    nameof(SalesQuotationProductId), OrderByType.Asc,
    nameof(LineNumber), OrderByType.Asc,
    true)]
public class TaktSalesQuotationTooling : TaktCompanyEntityBase
{
    /// <summary>
    /// 销售报价主表 Id
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_header_id", ColumnDescription = "销售报价ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价成品/半成品行 Id
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_product_id", ColumnDescription = "销售报价产品ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

    /// <summary>
    /// 销售报价编码（冗余）
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_code", ColumnDescription = "销售报价编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（步长 10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 模具装备编码
    /// </summary>
    [SugarColumn(ColumnName = "tooling_code", ColumnDescription = "模具装备编码", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string ToolingCode { get; set; } = string.Empty;

    /// <summary>
    /// 模具装备描述
    /// </summary>
    [SugarColumn(ColumnName = "tooling_description", ColumnDescription = "模具装备描述", ColumnDataType = "nvarchar", Length = 70, IsNullable = true)]
    public string? ToolingDescription { get; set; }

    /// <summary>
    /// 模具装备数量（套/件）
    /// </summary>
    [SugarColumn(ColumnName = "tooling_quantity", ColumnDescription = "模具装备数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ToolingQuantity { get; set; } = 0;

    /// <summary>
    /// 模具装备单价
    /// </summary>
    [SugarColumn(ColumnName = "tooling_unit_price", ColumnDescription = "模具装备单价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ToolingUnitPrice { get; set; } = 0;

    /// <summary>
    /// 模具装备金额（= 模具装备数量 × 模具装备单价）
    /// </summary>
    [SugarColumn(ColumnName = "tooling_amount", ColumnDescription = "模具装备金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ToolingAmount { get; set; } = 0;

    /// <summary>
    /// 分摊产量（预计产量；&gt;0 时单件模具装备费=模具装备金额÷分摊产量；否则用 UnitToolingCost 手填）
    /// </summary>
    [SugarColumn(ColumnName = "amortization_quantity", ColumnDescription = "分摊产量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal AmortizationQuantity { get; set; } = 0;

    /// <summary>
    /// 单件模具装备费（分摊后计入成品成本；汇总写入 Product.ToolingCost）
    /// </summary>
    [SugarColumn(ColumnName = "unit_tooling_cost", ColumnDescription = "单件模具装备费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal UnitToolingCost { get; set; } = 0;

    /// <summary>
    /// 核算日期（快照：来源 BOM 成本行核算日；必填；默认当天）
    /// </summary>
    [SugarColumn(ColumnName = "costing_date", ColumnDescription = "核算日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime CostingDate { get; set; } = DateTime.Today;

    /// <summary>
    /// 销售报价主表
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(SalesQuotationHeaderId))]
    public TaktSalesQuotationHeader? SalesQuotationHeader { get; set; }

    /// <summary>
    /// 销售报价成品/半成品行
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(SalesQuotationProductId))]
    public TaktSalesQuotationProduct? SalesQuotationProduct { get; set; }
}
