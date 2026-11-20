#nullable enable
// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Sales
// 文件名称：TaktSalesQuotationOperation.cs
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价工序快照（Header→Product→Operation；来源 Routing 或标准工时）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Sales;

/// <summary>
/// 销售报价工序快照（由重算写入；优先工艺路线明细，否则标准工时）
/// </summary>
[SugarTable("takt_logistics_sales_quotation_operation", "销售报价工序表")]
[SugarIndex("ix_sales_quotation_operation_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_operation_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_operation_header", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesQuotationHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_operation_product", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesQuotationProductId), OrderByType.Asc, false)]
[SugarIndex(
    "ix_sales_quotation_operation_unique",
    nameof(TenantCode), OrderByType.Asc,
    nameof(CompanyCode), OrderByType.Asc,
    nameof(SalesQuotationProductId), OrderByType.Asc,
    nameof(LineNumber), OrderByType.Asc,
    true)]
public class TaktSalesQuotationOperation : TaktCompanyEntityBase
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
    /// 工艺路线编码（快照；无路由时为空）
    /// </summary>
    [SugarColumn(ColumnName = "routing_code", ColumnDescription = "工艺路线编码", ColumnDataType = "nvarchar", Length = 8, IsNullable = true)]
    public string? RoutingCode { get; set; }

    /// <summary>
    /// 工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    [SugarColumn(ColumnName = "work_center", ColumnDescription = "工作中心", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string WorkCenter { get; set; } = string.Empty;

    /// <summary>
    /// 工序描述
    /// </summary>
    [SugarColumn(ColumnName = "operation_desc", ColumnDescription = "工序描述", ColumnDataType = "nvarchar", Length = 100, IsNullable = true)]
    public string? OperationDesc { get; set; }

    /// <summary>
    /// 标准工时（分钟）
    /// </summary>
    [SugarColumn(ColumnName = "standard_minutes", ColumnDescription = "标准工时", ColumnDataType = "decimal", Length = 10, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal StandardMinutes { get; set; } = 0;

    /// <summary>
    /// 标准点数
    /// </summary>
    [SugarColumn(ColumnName = "standard_shorts", ColumnDescription = "标准点数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int StandardShorts { get; set; } = 0;

    /// <summary>
    /// 转换后标准工时（分钟）
    /// </summary>
    [SugarColumn(ColumnName = "converted_minutes", ColumnDescription = "转换工时", ColumnDataType = "decimal", Length = 10, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ConvertedMinutes { get; set; } = 0;

    /// <summary>
    /// 人工费（本工序；分钟小时 × Header.LaborHourRate）
    /// </summary>
    [SugarColumn(ColumnName = "labor_cost", ColumnDescription = "人工费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal LaborCost { get; set; } = 0;

    /// <summary>
    /// 制造费（本工序；分钟小时 × Header.ManufacturingHourRate）
    /// </summary>
    [SugarColumn(ColumnName = "manufacturing_cost", ColumnDescription = "制造费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ManufacturingCost { get; set; } = 0;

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
