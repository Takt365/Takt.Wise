// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRelease.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS 下达记录（向 MRP/计划订单下达的履历）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mps;

/// <summary>
/// MPS 下达（公司+工厂级；下达动作履历）
/// </summary>
[SugarTable("takt_logistics_manufacturing_mps_release", "MPS下达表")]
[SugarIndex("ix_mps_release_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mps_release_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mps_release_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(ReleaseCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_manufacturing_mps_release_mps", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(MpsCode), OrderByType.Asc, nameof(ReleasedAt), OrderByType.Desc, false)]
public class TaktMpsRelease : TaktCompanyEntityBase
{
    /// <summary>
    /// 下达编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [SugarColumn(ColumnName = "release_code", ColumnDescription = "下达编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string ReleaseCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    [SugarColumn(ColumnName = "mps_code", ColumnDescription = "MPS编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 下达目标类型（0=MRP 1=计划订单）
    /// </summary>
    [SugarColumn(ColumnName = "target_type", ColumnDescription = "下达目标类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int TargetType { get; set; } = 0;

    /// <summary>
    /// 下达时间
    /// </summary>
    [SugarColumn(ColumnName = "released_at", ColumnDescription = "下达时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime ReleasedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "released_by_employee_name", ColumnDescription = "下达人姓名", ColumnDataType = "nvarchar", Length = 80, IsNullable = true)]
    public string? ReleasedByEmployeeName { get; set; }

    /// <summary>
    /// 下达行数
    /// </summary>
    [SugarColumn(ColumnName = "line_count", ColumnDescription = "下达行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=失败 1=成功）
    /// </summary>
    [SugarColumn(ColumnName = "result_status", ColumnDescription = "结果状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ResultStatus { get; set; } = 1;

    /// <summary>
    /// 结果说明
    /// </summary>
    [SugarColumn(ColumnName = "result_message", ColumnDescription = "结果说明", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? ResultMessage { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [SugarColumn(ColumnName = "release_status", ColumnDescription = "状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ReleaseStatus { get; set; } = 1;
}
