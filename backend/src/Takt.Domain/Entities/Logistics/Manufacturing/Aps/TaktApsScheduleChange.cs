// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleChange.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：APS排程变更履历（调整、插单、移除；审批通过后才回写并升版本）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Aps;

/// <summary>
/// APS 排程变更履历。一条记录是一次调整、插单或移除。
/// 紧急插单也走本履历。审批通过前不改明细、不升版本。
/// </summary>
[SugarTable(TableName, "APS排程变更履历")]
[SugarIndex("ix_aps_schedule_change_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_aps_schedule_change_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_aps_schedule_change_header", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ApsScheduleHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_aps_schedule_change_version", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ApsScheduleHeaderId), OrderByType.Asc, nameof(ScheduleVersionNo), OrderByType.Asc, false)]
public class TaktApsScheduleChange : TaktApprovalEntityBase
{
    /// <summary>
    /// 调整已有明细的数量、时间或优先级
    /// </summary>
    public const int ChangeKindAdjust = 1;

    /// <summary>
    /// 插单（含紧急插单；审批通过后才新增明细）
    /// </summary>
    public const int ChangeKindInsert = 2;

    /// <summary>
    /// 移除明细（审批通过后才作废）
    /// </summary>
    public const int ChangeKindRemove = 3;

    /// <summary>
    /// 紧急插单的排程类型
    /// </summary>
    public const int RushScheduleType = 2;

    /// <summary>
    /// 物理表名（流程表单 RelatedTableName 与此一致）
    /// </summary>
    public const string TableName = "takt_logistics_manufacturing_aps_schedule_change";

    /// <summary>
    /// 流程键（已发布方案 ProcessKey）
    /// </summary>
    public const string ProcessKeyName = "ApsScheduleChange";

    /// <summary>
    /// APS 排程 ID
    /// </summary>
    [SugarColumn(ColumnName = "aps_schedule_header_id", ColumnDescription = "APS排程ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleHeaderId { get; set; }

    /// <summary>
    /// APS 排程明细 ID（插单在审批通过前为 0）
    /// </summary>
    [SugarColumn(ColumnName = "aps_schedule_line_id", ColumnDescription = "APS排程明细ID", ColumnDataType = "bigint", IsNullable = false, DefaultValue = "0")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleLineId { get; set; }

    /// <summary>
    /// 排程编码（冗余：与主表排程编码一致，Length=50）
    /// </summary>
    [SugarColumn(ColumnName = "aps_schedule_code", ColumnDescription = "排程编码", ColumnDataType = "nvarchar", Length = 50, IsNullable = false)]
    public string ApsScheduleCode { get; set; } = string.Empty;

    /// <summary>
    /// 变更类型（1=调整 2=插单 3=移除）
    /// </summary>
    [SugarColumn(ColumnName = "change_kind", ColumnDescription = "变更类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ChangeKind { get; set; } = ChangeKindAdjust;

    /// <summary>
    /// 变更前版本号
    /// </summary>
    [SugarColumn(ColumnName = "previous_version_no", ColumnDescription = "变更前版本号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int PreviousVersionNo { get; set; }

    /// <summary>
    /// 变更后版本号（审批通过后写入主表）
    /// </summary>
    [SugarColumn(ColumnName = "schedule_version_no", ColumnDescription = "变更后版本号", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ScheduleVersionNo { get; set; } = 1;

    /// <summary>
    /// 生产工单编码
    /// </summary>
    [SugarColumn(ColumnName = "work_order_code", ColumnDescription = "生产工单编码", ColumnDataType = "nvarchar", Length = 12, IsNullable = false, DefaultValue = "")]
    public string WorkOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码（与排程明细产品编码一致，Length=50）
    /// </summary>
    [SugarColumn(ColumnName = "product_code", ColumnDescription = "产品编码", ColumnDataType = "nvarchar", Length = 50, IsNullable = false, DefaultValue = "")]
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称（与排程明细产品名称一致，Length=200）
    /// </summary>
    [SugarColumn(ColumnName = "product_name", ColumnDescription = "产品名称", ColumnDataType = "nvarchar", Length = 200, IsNullable = false, DefaultValue = "")]
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// 工序编码
    /// </summary>
    [SugarColumn(ColumnName = "process_code", ColumnDescription = "工序编码", ColumnDataType = "nvarchar", Length = 4, IsNullable = false, DefaultValue = "")]
    public string ProcessCode { get; set; } = string.Empty;

    /// <summary>
    /// 工序名称
    /// </summary>
    [SugarColumn(ColumnName = "process_name", ColumnDescription = "工序名称", ColumnDataType = "nvarchar", Length = 70, IsNullable = false, DefaultValue = "")]
    public string ProcessName { get; set; } = string.Empty;

    /// <summary>
    /// 变更前数量
    /// </summary>
    [SugarColumn(ColumnName = "previous_quantity", ColumnDescription = "变更前数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PreviousQuantity { get; set; }

    /// <summary>
    /// 变更后数量
    /// </summary>
    [SugarColumn(ColumnName = "plan_quantity", ColumnDescription = "变更后数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 变更前计划开始时间
    /// </summary>
    [SugarColumn(ColumnName = "previous_plan_start_time", ColumnDescription = "变更前计划开始时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PreviousPlanStartTime { get; set; }

    /// <summary>
    /// 变更后计划开始时间
    /// </summary>
    [SugarColumn(ColumnName = "plan_start_time", ColumnDescription = "变更后计划开始时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PlanStartTime { get; set; }

    /// <summary>
    /// 变更前计划结束时间
    /// </summary>
    [SugarColumn(ColumnName = "previous_plan_end_time", ColumnDescription = "变更前计划结束时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PreviousPlanEndTime { get; set; }

    /// <summary>
    /// 变更后计划结束时间
    /// </summary>
    [SugarColumn(ColumnName = "plan_end_time", ColumnDescription = "变更后计划结束时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PlanEndTime { get; set; }

    /// <summary>
    /// 变更前优先级（0=普通 1=紧急 2=特急）
    /// </summary>
    [SugarColumn(ColumnName = "previous_priority", ColumnDescription = "变更前优先级", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int PreviousPriority { get; set; }

    /// <summary>
    /// 变更后优先级（0=普通 1=紧急 2=特急）
    /// </summary>
    [SugarColumn(ColumnName = "priority", ColumnDescription = "变更后优先级", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int Priority { get; set; }

    /// <summary>
    /// 变更理由（必填；须为说明原因的文字，Length=200）
    /// </summary>
    [SugarColumn(ColumnName = "change_reason", ColumnDescription = "变更理由", ColumnDataType = "nvarchar", Length = 200, IsNullable = false)]
    public string ChangeReason { get; set; } = string.Empty;

    /// <summary>
    /// 可能影响（必填；须说明对交期、产能或在制的影响，与变更理由不能相同；Length=500）
    /// </summary>
    [SugarColumn(ColumnName = "impact_description", ColumnDescription = "可能影响", ColumnDataType = "nvarchar", Length = 500, IsNullable = false)]
    public string ImpactDescription { get; set; } = string.Empty;

    /// <summary>
    /// 变更人（当前登录用户）
    /// </summary>
    [SugarColumn(ColumnName = "changed_by", ColumnDescription = "变更人ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ChangedBy { get; set; }

    /// <summary>
    /// 变更人姓名（冗余：当前登录用户名；校验 2～80）
    /// </summary>
    [SugarColumn(ColumnName = "changed_by_name", ColumnDescription = "变更人姓名", ColumnDataType = "nvarchar", Length = 80, IsNullable = false)]
    public string ChangedByName { get; set; } = string.Empty;
}
