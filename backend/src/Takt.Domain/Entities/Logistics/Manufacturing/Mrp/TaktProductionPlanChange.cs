// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mrp
// 文件名称：TaktProductionPlanChange.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：生产计划变更履历（调整、插单、移除；审批通过后才回写并升版本）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mrp;

/// <summary>
/// 生产计划变更履历。一条记录是一次调整、插单或移除。
/// 审批通过前不改明细、不升版本；驳回、撤回、终止只留在履历中。
/// </summary>
[SugarTable(TableName, "生产计划变更履历")]
[SugarIndex("ix_production_plan_change_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_production_plan_change_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_production_plan_change_header", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ProductionPlanHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_production_plan_change_version", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ProductionPlanHeaderId), OrderByType.Asc, nameof(PlanVersionNo), OrderByType.Asc, false)]
public class TaktProductionPlanChange : TaktApprovalEntityBase
{
    /// <summary>
    /// 调整已有明细的数量或计划日期
    /// </summary>
    public const int ChangeKindAdjust = 1;

    /// <summary>
    /// 插单（审批通过后才新增明细）
    /// </summary>
    public const int ChangeKindInsert = 2;

    /// <summary>
    /// 移除明细（审批通过后才作废）
    /// </summary>
    public const int ChangeKindRemove = 3;

    /// <summary>
    /// 物理表名（流程表单 RelatedTableName 与此一致）
    /// </summary>
    public const string TableName = "takt_logistics_manufacturing_mrp_production_plan_change";

    /// <summary>
    /// 流程键（已发布方案 ProcessKey）
    /// </summary>
    public const string ProcessKeyName = "ProductionPlanChange";

    /// <summary>
    /// 生产计划 ID
    /// </summary>
    [SugarColumn(ColumnName = "production_plan_header_id", ColumnDescription = "生产计划ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProductionPlanHeaderId { get; set; }

    /// <summary>
    /// 生产计划明细 ID（插单在审批通过前为 0）
    /// </summary>
    [SugarColumn(ColumnName = "production_plan_line_id", ColumnDescription = "生产计划明细ID", ColumnDataType = "bigint", IsNullable = false, DefaultValue = "0")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProductionPlanLineId { get; set; }

    /// <summary>
    /// 生产计划编码（冗余：与主表生产计划编码一致）
    /// </summary>
    [SugarColumn(ColumnName = "production_plan_code", ColumnDescription = "生产计划编码", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string ProductionPlanCode { get; set; } = string.Empty;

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
    [SugarColumn(ColumnName = "plan_version_no", ColumnDescription = "变更后版本号", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int PlanVersionNo { get; set; } = 1;

    /// <summary>
    /// 物料编码
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false, DefaultValue = "")]
    public string MaterialDescription { get; set; } = string.Empty;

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
    /// 数量增减（变更后数量减变更前数量）
    /// </summary>
    [SugarColumn(ColumnName = "plan_quantity_delta", ColumnDescription = "数量增减", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PlanQuantityDelta { get; set; }

    /// <summary>
    /// 变更前计划开工日期
    /// </summary>
    [SugarColumn(ColumnName = "previous_planned_start_date", ColumnDescription = "变更前计划开工日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PreviousPlannedStartDate { get; set; }

    /// <summary>
    /// 变更后计划开工日期
    /// </summary>
    [SugarColumn(ColumnName = "planned_start_date", ColumnDescription = "变更后计划开工日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PlannedStartDate { get; set; }

    /// <summary>
    /// 变更前计划完工日期
    /// </summary>
    [SugarColumn(ColumnName = "previous_planned_end_date", ColumnDescription = "变更前计划完工日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PreviousPlannedEndDate { get; set; }

    /// <summary>
    /// 变更后计划完工日期
    /// </summary>
    [SugarColumn(ColumnName = "planned_end_date", ColumnDescription = "变更后计划完工日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PlannedEndDate { get; set; }

    /// <summary>
    /// 变更理由（必填；须为说明原因的文字，Length=200）
    /// </summary>
    [SugarColumn(ColumnName = "change_reason", ColumnDescription = "变更理由", ColumnDataType = "nvarchar", Length = 200, IsNullable = false)]
    public string ChangeReason { get; set; } = string.Empty;

    /// <summary>
    /// 可能影响（必填；须说明对计划、物料或排程的影响，与变更理由不能相同；Length=500）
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
