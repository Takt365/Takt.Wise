// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastChange.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测变更履历（谁变更、理由、可能影响；审批通过后才回写数量）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mds;

/// <summary>
/// 销售预测变更履历。一条记录是一次数量变更：变更人、理由、可能影响不可空。
/// 审批通过前不改明细数量；驳回、撤回、终止只留在履历中。
/// </summary>
[SugarTable(TableName, "销售预测变更履历")]
[SugarIndex("ix_sales_forecast_change_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_sales_forecast_change_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_sales_forecast_change_header", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesForecastHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mds_sales_forecast_change_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesForecastLineId), OrderByType.Asc, nameof(ChangeVersion), OrderByType.Asc, true)]
public class TaktSalesForecastChange : TaktApprovalEntityBase
{
    /// <summary>
    /// 物理表名（流程表单 RelatedTableName 与此一致）
    /// </summary>
    public const string TableName = "takt_logistics_manufacturing_mds_sales_forecast_change";

    /// <summary>
    /// 流程键（已发布方案 ProcessKey）
    /// </summary>
    public const string ProcessKeyName = "SalesForecastChange";

    /// <summary>
    /// 销售预测主表 ID
    /// </summary>
    [SugarColumn(ColumnName = "sales_plan_id", ColumnDescription = "销售预测ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测明细 ID
    /// </summary>
    [SugarColumn(ColumnName = "sales_forecast_line_id", ColumnDescription = "销售预测明细ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastLineId { get; set; }

    /// <summary>
    /// 销售预测编码（冗余：按主表 SalesForecastCode）
    /// </summary>
    [SugarColumn(ColumnName = "sales_plan_code", ColumnDescription = "销售预测编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 变更前计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划）
    /// </summary>
    [SugarColumn(ColumnName = "previous_plan_version_code", ColumnDescription = "变更前计划版本", ColumnDataType = "varchar", Length = 3, IsNullable = false, DefaultValue = "")]
    public string PreviousPlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 变更后计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划。与主表当前版本不同，作为本次变更的版本控制）
    /// </summary>
    [SugarColumn(ColumnName = "plan_version_code", ColumnDescription = "变更后计划版本", ColumnDataType = "varchar", Length = 3, IsNullable = false)]
    public string PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：明细物料描述）
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false, DefaultValue = "")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 变更版本（同一明细从 1 递增；1 为初次建立，其后为审批变更）
    /// </summary>
    [SugarColumn(ColumnName = "change_version", ColumnDescription = "变更版本", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ChangeVersion { get; set; } = 1;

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
    /// 预测增减（变更后数量减变更前数量）
    /// </summary>
    [SugarColumn(ColumnName = "plan_quantity_delta", ColumnDescription = "预测增减", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PlanQuantityDelta { get; set; }

    /// <summary>
    /// 变更理由（必填；须为说明原因的文字，Length=200）
    /// </summary>
    [SugarColumn(ColumnName = "change_reason", ColumnDescription = "变更理由", ColumnDataType = "nvarchar", Length = 200, IsNullable = false)]
    public string ChangeReason { get; set; } = string.Empty;

    /// <summary>
    /// 可能影响（必填；须说明对计划、采购或生产的影响，与变更理由不能相同；Length=500）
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
