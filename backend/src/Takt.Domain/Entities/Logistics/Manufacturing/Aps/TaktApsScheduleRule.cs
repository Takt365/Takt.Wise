// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleRule.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS 排程规则（优先级策略、平手打破、同工作中心偏好、日负载上限）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Aps;

/// <summary>
/// APS 排程规则（公司+工厂级；供参数设置与高级排程引用）
/// </summary>
[SugarTable("takt_logistics_manufacturing_aps_schedule_rule", "APS排程规则表")]
[SugarIndex("ix_aps_schedule_rule_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_aps_schedule_rule_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_aps_schedule_rule_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(ScheduleRuleCode), OrderByType.Asc, true)]
public class TaktApsScheduleRule : TaktCompanyEntityBase
{
    /// <summary>
    /// 排程规则编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [SugarColumn(ColumnName = "schedule_rule_code", ColumnDescription = "排程规则编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string ScheduleRuleCode { get; set; } = string.Empty;

    /// <summary>
    /// 排程规则名称
    /// </summary>
    [SugarColumn(ColumnName = "schedule_rule_name", ColumnDescription = "排程规则名称", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string ScheduleRuleName { get; set; } = string.Empty;

    /// <summary>
    /// 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
    /// </summary>
    [SugarColumn(ColumnName = "priority_strategy", ColumnDescription = "优先级策略", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int PriorityStrategy { get; set; } = 0;

    /// <summary>
    /// 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
    /// </summary>
    [SugarColumn(ColumnName = "tie_break_strategy", ColumnDescription = "平手打破策略", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int TieBreakStrategy { get; set; } = 0;

    /// <summary>
    /// 优先同工作中心（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "prefer_same_work_center", ColumnDescription = "优先同工作中心", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int PreferSameWorkCenter { get; set; } = 1;

    /// <summary>
    /// 日负载上限百分比（1～200；默认 100）
    /// </summary>
    [SugarColumn(ColumnName = "max_daily_load_percent", ColumnDescription = "日负载上限百分比", ColumnDataType = "decimal", Length = 10, DecimalDigits = 2, IsNullable = false, DefaultValue = "100")]
    public decimal MaxDailyLoadPercent { get; set; } = 100;

    /// <summary>
    /// 是否工厂默认（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_default", ColumnDescription = "是否工厂默认", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 规则说明
    /// </summary>
    [SugarColumn(ColumnName = "rule_description", ColumnDescription = "规则说明", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? RuleDescription { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [SugarColumn(ColumnName = "schedule_rule_status", ColumnDescription = "状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ScheduleRuleStatus { get; set; } = 1;
}
