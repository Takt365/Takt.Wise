// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsParameter.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS 参数设置（工厂级默认：时间桶、展望期、ATP、粗能力、默认周期方案）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mps;

/// <summary>
/// MPS 参数设置（公司+工厂级；供运算向导与计划维护默认加载）
/// </summary>
[SugarTable("takt_logistics_manufacturing_mps_parameter", "MPS参数设置表")]
[SugarIndex("ix_mps_parameter_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mps_parameter_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mps_parameter_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(ParameterCode), OrderByType.Asc, true)]
public class TaktMpsParameter : TaktCompanyEntityBase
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
    /// 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
    /// </summary>
    [SugarColumn(ColumnName = "default_bucket_type", ColumnDescription = "默认时间桶粒度", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int DefaultBucketType { get; set; } = 1;

    /// <summary>
    /// 默认展望期桶数（1～120；默认 12）
    /// </summary>
    [SugarColumn(ColumnName = "default_horizon_periods", ColumnDescription = "默认展望期桶数", ColumnDataType = "int", IsNullable = false, DefaultValue = "12")]
    public int DefaultHorizonPeriods { get; set; } = 12;

    /// <summary>
    /// 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "consider_atp", ColumnDescription = "计算可承诺量ATP", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ConsiderAtp { get; set; } = 1;

    /// <summary>
    /// 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "consider_rough_cut_capacity", ColumnDescription = "执行粗能力校验", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ConsiderRoughCutCapacity { get; set; } = 1;

    /// <summary>
    /// 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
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
