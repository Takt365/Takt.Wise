// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Aps
// 文件名称：TaktPlannedOrder.cs
// 创建时间：2026-06-22
// 创建人：Takt365(Cursor AI)
// 功能描述：计划订单，MRP 运算产出的自制件计划订单，供 APS 排程
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Aps;

/// <summary>
/// 计划订单（MRP 自制件净需求固化为可排程计划订单，下推 APS）
/// </summary>
[SugarTable("takt_logistics_manufacturing_aps_planned_order", "APS计划订单表")]
[SugarIndex("ix_planned_order_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_planned_order_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_aps_planned_order_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(PlannedOrderCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_manufacturing_aps_planned_order_mrp_item", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(MaterialRequirementsPlanningLineId), OrderByType.Asc, false)]
public class TaktPlannedOrder : TaktCompanyEntityBase
{

    /// <summary>
    /// 计划订单编码（前端表单选择编码规则后自动通过 TaktNumbering 计划订单编码规则生成并展示，非手输；单据类型菜单：计划订单）
    /// </summary>
    [SugarColumn(ColumnName = "planned_order_code", ColumnDescription = "计划订单编码", ColumnDataType = "nvarchar", Length = 12, IsNullable = false)]
    public string PlannedOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MRP 头表 ID
    /// </summary>
    [SugarColumn(ColumnName = "material_requirements_planning_header_id", ColumnDescription = "来源MRP头表ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// 来源 MRP 编码（冗余）
    /// </summary>
    [SugarColumn(ColumnName = "material_requirements_planning_code", ColumnDescription = "来源MRP编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? MaterialRequirementsPlanningCode { get; set; }

    /// <summary>
    /// 来源 MRP 明细行 ID
    /// </summary>
    [SugarColumn(ColumnName = "material_requirements_planning_line_id", ColumnDescription = "来源MRP明细行ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningLineId { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划批次（释放 APS 后带入，正式工单写入 ProdBatch）
    /// </summary>
    [SugarColumn(ColumnName = "planned_batch", ColumnDescription = "计划批次", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? PlannedBatch { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    [SugarColumn(ColumnName = "planned_quantity", ColumnDescription = "计划数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PlannedQuantity { get; set; } = 0;

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    [SugarColumn(ColumnName = "unit_of_measure", ColumnDescription = "计量单位", ColumnDataType = "nvarchar", Length = 40, IsNullable = false, DefaultValue = "PC")]
    public string UnitOfMeasure { get; set; } = "PC";

    /// <summary>
    /// 计划开始时间
    /// </summary>
    [SugarColumn(ColumnName = "planned_start_time", ColumnDescription = "计划开始时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PlannedStartTime { get; set; }

    /// <summary>
    /// 计划结束时间
    /// </summary>
    [SugarColumn(ColumnName = "planned_end_time", ColumnDescription = "计划结束时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PlannedEndTime { get; set; }

    /// <summary>
    /// 工艺路线编码（选项 TaktRoutingHeaders/options；DictValue=RoutingCode）
    /// </summary>
    [SugarColumn(ColumnName = "routing_code", ColumnDescription = "工艺路线编码", ColumnDataType = "nvarchar", Length = 8, IsNullable = true)]
    public string? RoutingCode { get; set; }

    /// <summary>
    /// 计划生产时间（天数，整数）
    /// </summary>
    [SugarColumn(ColumnName = "planned_production_time", ColumnDescription = "计划生产时间", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int PlannedProductionTime { get; set; } = 0;
    /// <summary>
    /// 最小起订量（基本单位数量，整数）
    /// </summary>
    [SugarColumn(ColumnName = "min_order_quantity", ColumnDescription = "最小起订量", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int MinOrderQuantity { get; set; } = 0;
    /// <summary>
    /// 计划订单状态（字典 planned_order_status；0=计划，1=确认，2=已释放，3=已关闭）
    /// </summary>
    [SugarColumn(ColumnName = "order_status", ColumnDescription = "计划订单状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int OrderStatus { get; set; } = 0;
}
