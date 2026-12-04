// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Aps
// 文件名称：TaktApsResourceLoad.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS 资源负载（工作中心×日期的可用/已排分钟与负载率快照）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Aps;

/// <summary>
/// APS 资源负载（公司+工厂级；工作中心日负载快照，供查询与导出）
/// </summary>
[SugarTable("takt_logistics_manufacturing_aps_resource_load", "APS资源负载表")]
[SugarIndex("ix_aps_resource_load_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_aps_resource_load_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_aps_resource_load_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(ResourceLoadCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_manufacturing_aps_resource_load_wc_date", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(WorkCenterCode), OrderByType.Asc, nameof(LoadDate), OrderByType.Asc, false)]
public class TaktApsResourceLoad : TaktCompanyEntityBase
{
    /// <summary>
    /// 资源负载编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [SugarColumn(ColumnName = "resource_load_code", ColumnDescription = "资源负载编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string ResourceLoadCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    [SugarColumn(ColumnName = "work_center_code", ColumnDescription = "工作中心编码", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 负载日期
    /// </summary>
    [SugarColumn(ColumnName = "load_date", ColumnDescription = "负载日期", ColumnDataType = "date", IsNullable = false)]
    public DateTime LoadDate { get; set; }

    /// <summary>
    /// 可用分钟
    /// </summary>
    [SugarColumn(ColumnName = "available_minutes", ColumnDescription = "可用分钟", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal AvailableMinutes { get; set; } = 0;

    /// <summary>
    /// 已排分钟
    /// </summary>
    [SugarColumn(ColumnName = "planned_minutes", ColumnDescription = "已排分钟", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal PlannedMinutes { get; set; } = 0;

    /// <summary>
    /// 负载率百分比（已排/可用×100；可用为 0 时为 0）
    /// </summary>
    [SugarColumn(ColumnName = "load_percent", ColumnDescription = "负载率百分比", ColumnDataType = "decimal", Length = 10, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal LoadPercent { get; set; } = 0;

    /// <summary>
    /// 关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 同长 Length=50）
    /// </summary>
    [SugarColumn(ColumnName = "schedule_code", ColumnDescription = "关联排程编码", ColumnDataType = "nvarchar", Length = 50, IsNullable = true)]
    public string? ScheduleCode { get; set; }

    /// <summary>
    /// 是否过载（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_overload", ColumnDescription = "是否过载", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsOverload { get; set; } = 0;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [SugarColumn(ColumnName = "resource_load_status", ColumnDescription = "状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ResourceLoadStatus { get; set; } = 1;
}
