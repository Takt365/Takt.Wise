// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpPeriodScheme.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP 周期方案（时间桶粒度、展望期、锚定方式；供参数设置与运算向导引用）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mrp;

/// <summary>
/// MRP 周期方案（公司+工厂级）
/// </summary>
[SugarTable("takt_logistics_manufacturing_mrp_period_scheme", "MRP周期方案表")]
[SugarIndex("ix_mrp_period_scheme_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mrp_period_scheme_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mrp_period_scheme_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(PeriodSchemeCode), OrderByType.Asc, true)]
public class TaktMrpPeriodScheme : TaktCompanyEntityBase
{
    /// <summary>
    /// 周期方案编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [SugarColumn(ColumnName = "period_scheme_code", ColumnDescription = "周期方案编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string PeriodSchemeCode { get; set; } = string.Empty;

    /// <summary>
    /// 周期方案名称
    /// </summary>
    [SugarColumn(ColumnName = "period_scheme_name", ColumnDescription = "周期方案名称", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string PeriodSchemeName { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
    /// </summary>
    [SugarColumn(ColumnName = "bucket_type", ColumnDescription = "时间桶粒度", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int BucketType { get; set; } = 1;

    /// <summary>
    /// 展望期桶数（时间桶个数；默认 12）
    /// </summary>
    [SugarColumn(ColumnName = "horizon_periods", ColumnDescription = "展望期桶数", ColumnDataType = "int", IsNullable = false, DefaultValue = "12")]
    public int HorizonPeriods { get; set; } = 12;

    /// <summary>
    /// 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
    /// </summary>
    [SugarColumn(ColumnName = "horizon_days", ColumnDescription = "展望天数", ColumnDataType = "int", IsNullable = true)]
    public int? HorizonDays { get; set; }

    /// <summary>
    /// 锚定方式（0=今天 1=计划周期开始日）
    /// </summary>
    [SugarColumn(ColumnName = "anchor_type", ColumnDescription = "锚定方式", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int AnchorType { get; set; } = 1;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_default", ColumnDescription = "是否工厂默认", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 方案说明
    /// </summary>
    [SugarColumn(ColumnName = "scheme_description", ColumnDescription = "方案说明", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? SchemeDescription { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [SugarColumn(ColumnName = "period_scheme_status", ColumnDescription = "状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int PeriodSchemeStatus { get; set; } = 1;
}
