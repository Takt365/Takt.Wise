// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpParameter.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP 参数设置（工厂级运算默认值：BOM 类型/层级、在途抵扣、安全库存、批量规则、默认周期方案）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mrp;

/// <summary>
/// MRP 参数设置（公司+工厂级；供运算向导默认加载）
/// </summary>
[SugarTable("takt_logistics_manufacturing_mrp_parameter", "MRP参数设置表")]
[SugarIndex("ix_mrp_parameter_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mrp_parameter_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mrp_parameter_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(ParameterCode), OrderByType.Asc, true)]
public class TaktMrpParameter : TaktCompanyEntityBase
{
    /// <summary>
    /// 参数编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [SugarColumn(ColumnName = "parameter_code", ColumnDescription = "参数编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string ParameterCode { get; set; } = string.Empty;

    /// <summary>
    /// 参数名称
    /// </summary>
    [SugarColumn(ColumnName = "parameter_name", ColumnDescription = "参数名称", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string ParameterName { get; set; } = string.Empty;

    /// <summary>
    /// BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）
    /// </summary>
    [SugarColumn(ColumnName = "bom_type", ColumnDescription = "BOM类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "2")]
    public int BomType { get; set; } = 2;

    /// <summary>
    /// BOM 最大展开层级（1～30；默认 20）
    /// </summary>
    [SugarColumn(ColumnName = "max_bom_level", ColumnDescription = "最大展开层级", ColumnDataType = "int", IsNullable = false, DefaultValue = "20")]
    public int MaxBomLevel { get; set; } = 20;

    /// <summary>
    /// 计入开放采购订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "include_open_purchase_orders", ColumnDescription = "计入开放采购订单", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int IncludeOpenPurchaseOrders { get; set; } = 1;

    /// <summary>
    /// 计入计划订单（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "include_planned_orders", ColumnDescription = "计入计划订单", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int IncludePlannedOrders { get; set; } = 1;

    /// <summary>
    /// 考虑安全库存（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "consider_safety_stock", ColumnDescription = "考虑安全库存", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ConsiderSafetyStock { get; set; } = 0;

    /// <summary>
    /// 批量规则类型（0=按需订货 1=固定批量 2=周期批量）
    /// </summary>
    [SugarColumn(ColumnName = "lot_sizing_type", ColumnDescription = "批量规则类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LotSizingType { get; set; } = 0;

    /// <summary>
    /// 固定批量（LotSizingType=1 时有效）
    /// </summary>
    [SugarColumn(ColumnName = "fixed_lot_size", ColumnDescription = "固定批量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = true)]
    public decimal? FixedLotSize { get; set; }

    /// <summary>
    /// 默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    [SugarColumn(ColumnName = "period_scheme_code", ColumnDescription = "默认周期方案编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? PeriodSchemeCode { get; set; }

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
    /// </summary>
    [SugarColumn(ColumnName = "is_default", ColumnDescription = "是否工厂默认", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 参数说明
    /// </summary>
    [SugarColumn(ColumnName = "parameter_description", ColumnDescription = "参数说明", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [SugarColumn(ColumnName = "parameter_status", ColumnDescription = "状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ParameterStatus { get; set; } = 1;
}
