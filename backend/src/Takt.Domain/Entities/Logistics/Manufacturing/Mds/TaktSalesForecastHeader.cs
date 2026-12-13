// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastHeader.cs
// 创建时间：2026-06-15
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测主表（一份计划版本的一个财年一个月；本位货币、采购供应商；明细为物料）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mds;

/// <summary>
/// 销售预测主表（公司级）。一张主表对应一个计划版本、一个财年、一个计划月份。
/// 本位货币与采购供应商在主表。产品类别、利润中心、机种、物料在明细。
/// </summary>
[SugarTable("takt_logistics_manufacturing_mds_sales_forecast_header", "销售预测表")]
[SugarIndex("ix_sales_plan_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_sales_plan_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(SalesForecastCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_version_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(SupplierCode), OrderByType.Asc, nameof(PlanVersionCode), OrderByType.Asc, nameof(FiscalYear), OrderByType.Asc, nameof(PlanMonth), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_fiscal_year", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(FiscalYear), OrderByType.Asc, nameof(PlanMonth), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_flow_instance_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(FlowInstanceId), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_plan_date", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlanDate), OrderByType.Desc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_receive_date", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ReceiveDate), OrderByType.Desc, false)]
public class TaktSalesForecastHeader : TaktApprovalEntityBase
{
    /// <summary>
    /// 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
    /// </summary>
    [SugarColumn(ColumnName = "sales_plan_code", ColumnDescription = "销售预测编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划编制日期（与接收日期分离）
    /// </summary>
    [SugarColumn(ColumnName = "plan_date", ColumnDescription = "计划编制日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime PlanDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 接收日期（收到该版销售预测的日期）
    /// </summary>
    [SugarColumn(ColumnName = "receive_date", ColumnDescription = "接收日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime ReceiveDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 财年（如 FY2027。与计划月份一起标识本张主表）
    /// </summary>
    [SugarColumn(ColumnName = "fiscal_year", ColumnDescription = "财年", ColumnDataType = "nvarchar", Length = 6, IsNullable = false)]
    public string FiscalYear { get; set; } = string.Empty;

    /// <summary>
    /// 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
    /// </summary>
    [SugarColumn(ColumnName = "plan_month", ColumnDescription = "计划月份", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int PlanMonth { get; set; } = 1;

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    [SugarColumn(ColumnName = "currency_code", ColumnDescription = "本位货币", ColumnDataType = "nvarchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string CurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
    /// </summary>
    [SugarColumn(ColumnName = "supplier_code", ColumnDescription = "供应商编码", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    [SugarColumn(ColumnName = "supplier_name1", ColumnDescription = "供应商名称", ColumnDataType = "nvarchar", Length = 140, IsNullable = false)]
    public string SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
    /// </summary>
    [SugarColumn(ColumnName = "plan_version_code", ColumnDescription = "计划版本编码", ColumnDataType = "varchar", Length = 3, IsNullable = false)]
    public string PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
    /// </summary>
    [SugarColumn(ColumnName = "plan_version_name", ColumnDescription = "计划版本名称", ColumnDataType = "nvarchar", Length = 40, IsNullable = false, DefaultValue = "")]
    public string PlanVersionName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品
    /// </summary>
    [SugarColumn(ColumnName = "sales_product", ColumnDescription = "产品", ColumnDataType = "nvarchar", Length = 7, IsNullable = false, DefaultValue = "Product")]
    public string SalesProduct { get; set; } = "Product";

    /// <summary>
    /// 计划说明
    /// </summary>
    [SugarColumn(ColumnName = "plan_description", ColumnDescription = "计划说明", ColumnDataType = "nvarchar", Length = 1000, IsNullable = true)]
    public string? PlanDescription { get; set; }

    /// <summary>
    /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
    /// </summary>
    [SugarColumn(ColumnName = "plan_status", ColumnDescription = "计划状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int PlanStatus { get; set; } = 1;

    /// <summary>
    /// 销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktSalesForecastLine.SalesForecastHeaderId))]
    public List<TaktSalesForecastLine>? Lines { get; set; }
}
