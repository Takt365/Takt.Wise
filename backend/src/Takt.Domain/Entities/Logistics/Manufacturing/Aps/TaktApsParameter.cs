// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Aps
// 文件名称：TaktApsParameter.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS 参数设置（工厂级排程默认：展望期、过载、换型、默认排程规则、正向/逆向）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Aps;

/// <summary>
/// APS 参数设置（公司+工厂级；供高级排程默认加载）
/// </summary>
[SugarTable("takt_logistics_manufacturing_aps_parameter", "APS参数设置表")]
[SugarIndex("ix_aps_parameter_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_aps_parameter_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_aps_parameter_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(ParameterCode), OrderByType.Asc, true)]
public class TaktApsParameter : TaktCompanyEntityBase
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
    /// 默认展望天数（1～365；默认 14）
    /// </summary>
    [SugarColumn(ColumnName = "default_horizon_days", ColumnDescription = "默认展望天数", ColumnDataType = "int", IsNullable = false, DefaultValue = "14")]
    public int DefaultHorizonDays { get; set; } = 14;

    /// <summary>
    /// 允许资源过载（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "allow_overload", ColumnDescription = "允许资源过载", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int AllowOverload { get; set; } = 0;

    /// <summary>
    /// 考虑换型时间（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "consider_changeover", ColumnDescription = "考虑换型时间", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ConsiderChangeover { get; set; } = 1;

    /// <summary>
    /// 正向排程（字典 sys_yes_no；1=正向 0=逆向）
    /// </summary>
    [SugarColumn(ColumnName = "forward_scheduling", ColumnDescription = "正向排程", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ForwardScheduling { get; set; } = 1;

    /// <summary>
    /// 单订单最大拆分数（1～99；默认 10）
    /// </summary>
    [SugarColumn(ColumnName = "max_split_count", ColumnDescription = "单订单最大拆分数", ColumnDataType = "int", IsNullable = false, DefaultValue = "10")]
    public int MaxSplitCount { get; set; } = 10;

    /// <summary>
    /// 默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）
    /// </summary>
    [SugarColumn(ColumnName = "schedule_rule_code", ColumnDescription = "默认排程规则编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? ScheduleRuleCode { get; set; }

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
