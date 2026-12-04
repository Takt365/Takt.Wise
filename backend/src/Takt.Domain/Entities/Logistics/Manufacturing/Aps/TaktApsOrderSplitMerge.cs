// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Aps
// 文件名称：TaktApsOrderSplitMerge.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS 订单拆分与合并记录（来源/结果订单、数量、动作时间与结果）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Aps;

/// <summary>
/// APS 订单拆分与合并（公司+工厂级；拆分/合并操作履历）
/// </summary>
[SugarTable("takt_logistics_manufacturing_aps_order_split_merge", "APS订单拆分与合并表")]
[SugarIndex("ix_aps_order_split_merge_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_aps_order_split_merge_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_aps_order_split_merge_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(SplitMergeCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_manufacturing_aps_order_split_merge_source", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SourceApsOrderCode), OrderByType.Asc, false)]
public class TaktApsOrderSplitMerge : TaktCompanyEntityBase
{
    /// <summary>
    /// 拆分合并编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [SugarColumn(ColumnName = "split_merge_code", ColumnDescription = "拆分合并编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string SplitMergeCode { get; set; } = string.Empty;

    /// <summary>
    /// 动作类型（0=拆分 1=合并）
    /// </summary>
    [SugarColumn(ColumnName = "action_type", ColumnDescription = "动作类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ActionType { get; set; } = 0;

    /// <summary>
    /// 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
    /// </summary>
    [SugarColumn(ColumnName = "source_aps_order_code", ColumnDescription = "来源APS订单编码", ColumnDataType = "nvarchar", Length = 12, IsNullable = false)]
    public string SourceApsOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
    /// </summary>
    [SugarColumn(ColumnName = "result_aps_order_code_group", ColumnDescription = "结果APS订单编码组", ColumnDataType = "nvarchar", Length = -1, IsNullable = true)]
    public string? ResultApsOrderCodeGroup { get; set; }

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    [SugarColumn(ColumnName = "work_center_code", ColumnDescription = "工作中心编码", ColumnDataType = "nvarchar", Length = 10, IsNullable = true)]
    public string? WorkCenterCode { get; set; }

    /// <summary>
    /// 来源数量
    /// </summary>
    [SugarColumn(ColumnName = "source_quantity", ColumnDescription = "来源数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal SourceQuantity { get; set; } = 0;

    /// <summary>
    /// 结果数量合计
    /// </summary>
    [SugarColumn(ColumnName = "result_quantity", ColumnDescription = "结果数量合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal ResultQuantity { get; set; } = 0;

    /// <summary>
    /// 动作时间
    /// </summary>
    [SugarColumn(ColumnName = "action_at", ColumnDescription = "动作时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime ActionAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "operator_employee_name", ColumnDescription = "操作人姓名", ColumnDataType = "nvarchar", Length = 80, IsNullable = true)]
    public string? OperatorEmployeeName { get; set; }

    /// <summary>
    /// 动作原因
    /// </summary>
    [SugarColumn(ColumnName = "action_reason", ColumnDescription = "动作原因", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? ActionReason { get; set; }

    /// <summary>
    /// 结果说明
    /// </summary>
    [SugarColumn(ColumnName = "result_message", ColumnDescription = "结果说明", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? ResultMessage { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [SugarColumn(ColumnName = "split_merge_status", ColumnDescription = "状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int SplitMergeStatus { get; set; } = 1;
}
