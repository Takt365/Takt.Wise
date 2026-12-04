// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpSupplyDemandTrace.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP 供需追溯（运算快照：需求来源×供应来源 pegging；由 MRP 运算写入，页面只读查询/导出）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mrp;

/// <summary>
/// MRP 供需追溯行（运算产出只读快照）
/// </summary>
[SugarTable("takt_logistics_manufacturing_mrp_supply_demand_trace", "MRP供需追溯表")]
[SugarIndex("ix_mrp_supply_demand_trace_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mrp_supply_demand_trace_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mrp_supply_demand_trace_mrp", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(MaterialRequirementsPlanningHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mrp_supply_demand_trace_material", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(MaterialCode), OrderByType.Asc, false)]
public class TaktMrpSupplyDemandTrace : TaktCompanyEntityBase
{
    /// <summary>
    /// 追溯编码（同次运算内可重复业务码；展示用）
    /// </summary>
    [SugarColumn(ColumnName = "trace_code", ColumnDescription = "追溯编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string TraceCode { get; set; } = string.Empty;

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
    /// MRP 明细行 ID（可空：汇总供应行）
    /// </summary>
    [SugarColumn(ColumnName = "material_requirements_planning_line_id", ColumnDescription = "MRP明细行ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningLineId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余）
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 父项物料编码
    /// </summary>
    [SugarColumn(ColumnName = "parent_material_code", ColumnDescription = "父项物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? ParentMaterialCode { get; set; }

    /// <summary>
    /// BOM 层级
    /// </summary>
    [SugarColumn(ColumnName = "bom_level", ColumnDescription = "BOM层级", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int BomLevel { get; set; } = 1;

    /// <summary>
    /// 需求日期
    /// </summary>
    [SugarColumn(ColumnName = "requirement_date", ColumnDescription = "需求日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime RequirementDate { get; set; }

    /// <summary>
    /// 计划批次
    /// </summary>
    [SugarColumn(ColumnName = "planned_batch", ColumnDescription = "计划批次", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? PlannedBatch { get; set; }

    /// <summary>
    /// 需求类型（0=MPS独立需求 1=BOM相关需求）
    /// </summary>
    [SugarColumn(ColumnName = "demand_type", ColumnDescription = "需求类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int DemandType { get; set; } = 0;

    /// <summary>
    /// 需求来源编码（MPS 编码或父项物料）
    /// </summary>
    [SugarColumn(ColumnName = "demand_source_code", ColumnDescription = "需求来源编码", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? DemandSourceCode { get; set; }

    /// <summary>
    /// 需求数量
    /// </summary>
    [SugarColumn(ColumnName = "demand_quantity", ColumnDescription = "需求数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal DemandQuantity { get; set; } = 0;

    /// <summary>
    /// 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
    /// </summary>
    [SugarColumn(ColumnName = "supply_type", ColumnDescription = "供应类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int SupplyType { get; set; } = 0;

    /// <summary>
    /// 供应来源编码（库存/PO/计划订单等标识）
    /// </summary>
    [SugarColumn(ColumnName = "supply_source_code", ColumnDescription = "供应来源编码", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? SupplySourceCode { get; set; }

    /// <summary>
    /// 供应数量
    /// </summary>
    [SugarColumn(ColumnName = "supply_quantity", ColumnDescription = "供应数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal SupplyQuantity { get; set; } = 0;

    /// <summary>
    /// 对冲数量（pegging）
    /// </summary>
    [SugarColumn(ColumnName = "pegging_quantity", ColumnDescription = "对冲数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PeggingQuantity { get; set; } = 0;

    /// <summary>
    /// 毛需求（快照）
    /// </summary>
    [SugarColumn(ColumnName = "gross_requirement", ColumnDescription = "毛需求数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal GrossRequirement { get; set; } = 0;

    /// <summary>
    /// 现有库存（快照）
    /// </summary>
    [SugarColumn(ColumnName = "on_hand_quantity", ColumnDescription = "现有库存数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal OnHandQuantity { get; set; } = 0;

    /// <summary>
    /// 计划接收（快照）
    /// </summary>
    [SugarColumn(ColumnName = "scheduled_receipts", ColumnDescription = "计划接收数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal ScheduledReceipts { get; set; } = 0;

    /// <summary>
    /// 净需求（快照）
    /// </summary>
    [SugarColumn(ColumnName = "net_requirement", ColumnDescription = "净需求数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal NetRequirement { get; set; } = 0;

    /// <summary>
    /// 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
    /// </summary>
    [SugarColumn(ColumnName = "procurement_type", ColumnDescription = "采购供应类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ProcurementType { get; set; } = 0;
}
