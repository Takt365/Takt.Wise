// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpHistory.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP 历史记录（每次运算/发布的审计快照：参数、行数、耗时、结果状态）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mrp;

/// <summary>
/// MRP 历史记录（运算/发布审计；页面只读查询与导出）
/// </summary>
[SugarTable("takt_logistics_manufacturing_mrp_history", "MRP历史记录表")]
[SugarIndex("ix_mrp_history_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mrp_history_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mrp_history_mrp", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(MaterialRequirementsPlanningHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mrp_history_run_at", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(RunAt), OrderByType.Desc, false)]
public class TaktMrpHistory : TaktCompanyEntityBase
{
    /// <summary>
    /// 历史编码（同次运算唯一业务码）
    /// </summary>
    [SugarColumn(ColumnName = "history_code", ColumnDescription = "历史编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string HistoryCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [SugarColumn(ColumnName = "material_requirements_planning_header_id", ColumnDescription = "MRP头表ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    [SugarColumn(ColumnName = "material_requirements_planning_code", ColumnDescription = "MRP编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MPS 编码（冗余）
    /// </summary>
    [SugarColumn(ColumnName = "mps_code", ColumnDescription = "来源MPS编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? MpsCode { get; set; }

    /// <summary>
    /// 动作类型（0=运算 1=发布）
    /// </summary>
    [SugarColumn(ColumnName = "action_type", ColumnDescription = "动作类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ActionType { get; set; } = 0;

    /// <summary>
    /// 运算开始时间
    /// </summary>
    [SugarColumn(ColumnName = "run_at", ColumnDescription = "运算时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime RunAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    [SugarColumn(ColumnName = "elapsed_ms", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
    /// </summary>
    [SugarColumn(ColumnName = "result_status", ColumnDescription = "结果状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ResultStatus { get; set; } = 1;

    /// <summary>
    /// 明细行数
    /// </summary>
    [SugarColumn(ColumnName = "line_count", ColumnDescription = "明细行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// BOM 类型（快照）
    /// </summary>
    [SugarColumn(ColumnName = "bom_type", ColumnDescription = "BOM类型", ColumnDataType = "int", IsNullable = true)]
    public int? BomType { get; set; }

    /// <summary>
    /// 最大展开层级（快照）
    /// </summary>
    [SugarColumn(ColumnName = "max_bom_level", ColumnDescription = "最大展开层级", ColumnDataType = "int", IsNullable = true)]
    public int? MaxBomLevel { get; set; }

    /// <summary>
    /// 计入开放采购订单（快照；字典 sys_yes_no）
    /// </summary>
    [SugarColumn(ColumnName = "include_open_purchase_orders", ColumnDescription = "计入开放采购订单", ColumnDataType = "int", IsNullable = true)]
    public int? IncludeOpenPurchaseOrders { get; set; }

    /// <summary>
    /// 计入计划订单（快照；字典 sys_yes_no）
    /// </summary>
    [SugarColumn(ColumnName = "include_planned_orders", ColumnDescription = "计入计划订单", ColumnDataType = "int", IsNullable = true)]
    public int? IncludePlannedOrders { get; set; }

    /// <summary>
    /// 参数编码（运算时采用的参数，可空）
    /// </summary>
    [SugarColumn(ColumnName = "parameter_code", ColumnDescription = "参数编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? ParameterCode { get; set; }

    /// <summary>
    /// 周期方案编码（快照，可空）
    /// </summary>
    [SugarColumn(ColumnName = "period_scheme_code", ColumnDescription = "周期方案编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? PeriodSchemeCode { get; set; }

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    [SugarColumn(ColumnName = "error_message", ColumnDescription = "错误信息", ColumnDataType = "nvarchar", Length = 500, IsNullable = true)]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 结果说明
    /// </summary>
    [SugarColumn(ColumnName = "result_message", ColumnDescription = "结果说明", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? ResultMessage { get; set; }
}
