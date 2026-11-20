// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastLine.cs
// 创建时间：2026-06-15
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测明细（财年×月×版本；同一月最多 20 个版本，每版本一行）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mds;

/// <summary>
/// Takt销售预测明细（一行 = 主表物料在某财年某月的一个版本；版本号 1～20；产品/类别/利润中心/机种/物料在主表）
/// </summary>
[SugarTable("takt_logistics_manufacturing_mds_sales_forecast_line", "销售预测明细表")]
[SugarIndex("ix_sales_plan_item_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_sales_plan_item_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_item_version_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesForecastHeaderId), OrderByType.Asc, nameof(FiscalYear), OrderByType.Asc, nameof(PlanMonth), OrderByType.Asc, nameof(VersionNo), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_item_plan_code", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesForecastCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_item_fiscal_year", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(FiscalYear), OrderByType.Asc, false)]
public class TaktSalesForecastLine : TaktCompanyEntityBase
{
    /// <summary>
    /// 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [SugarColumn(ColumnName = "sales_plan_id", ColumnDescription = "销售预测ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    [SugarColumn(ColumnName = "sales_plan_code", ColumnDescription = "销售预测编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）
    /// </summary>
    [SugarColumn(ColumnName = "fiscal_year", ColumnDescription = "财年", ColumnDataType = "nvarchar", Length = 6, IsNullable = false)]
    public string FiscalYear { get; set; } = string.Empty;

    /// <summary>
    /// 计划月份（1～12）
    /// </summary>
    [SugarColumn(ColumnName = "plan_month", ColumnDescription = "计划月份", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int PlanMonth { get; set; } = 1;

    /// <summary>
    /// 版本号（同一财年同一月 1～20；每个版本一行，挂在销售预测主表下）
    /// </summary>
    [SugarColumn(ColumnName = "version_no", ColumnDescription = "版本号", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int VersionNo { get; set; } = 1;

    /// <summary>
    /// 计划数量（本版本）
    /// </summary>
    [SugarColumn(ColumnName = "plan_quantity", ColumnDescription = "计划数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PlanQuantity { get; set; } = 0;

    /// <summary>
    /// 计划增减（本版本数量 − 同月上一版本数量；版本 1 相对 0；服务层写入，禁止手改）
    /// </summary>
    [SugarColumn(ColumnName = "plan_quantity_delta", ColumnDescription = "计划增减", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PlanQuantityDelta { get; set; } = 0;

    /// <summary>
    /// 已转生产/销售数量（基本单位数量）
    /// </summary>
    [SugarColumn(ColumnName = "converted_quantity", ColumnDescription = "已转生产销售数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal ConvertedQuantity { get; set; } = 0;

    /// <summary>
    /// 预计单价
    /// </summary>
    [SugarColumn(ColumnName = "estimated_unit_price", ColumnDescription = "预计单价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal EstimatedUnitPrice { get; set; } = 0;

    /// <summary>
    /// 预计金额
    /// </summary>
    [SugarColumn(ColumnName = "estimated_amount", ColumnDescription = "预计金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal EstimatedAmount { get; set; } = 0;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    [SugarColumn(ColumnName = "is_obsolete", ColumnDescription = "是否作废", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsObsolete { get; set; } = 0;
}
