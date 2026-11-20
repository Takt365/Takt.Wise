// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.HumanResource.Attendance
// 文件名称：TaktTripHeader.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：出差申请主表（可含多人明细 TaktTripLine；可与工作流扩展对接）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities;

namespace Takt.Domain.Entities.HumanResource.Attendance;

/// <summary>
/// 出差申请主表（一次申请可包含多名出差人员）
/// </summary>
[SugarTable("takt_human_resource_attendance_trip_header", "出差信息表")]
[SugarIndex("ix_trip_header_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_trip_header_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_human_resource_attendance_trip_header_code_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(TripCode), OrderByType.Asc, true)]
[SugarIndex("ix_trip_header_dept_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(DeptId), OrderByType.Asc, false)]
[SugarIndex("ix_trip_header_start_date", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(StartDate), OrderByType.Asc, false)]
[SugarIndex("ix_trip_header_trip_type", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(TripType), OrderByType.Asc, false)]
[SugarIndex("ix_trip_header_trip_status", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(TripStatus), OrderByType.Asc, false)]
[SugarIndex("ix_trip_header_flow_instance_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(FlowInstanceId), OrderByType.Asc, false)]
public class TaktTripHeader : TaktApprovalEntityBase
{
    /// <summary>
    /// 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
    /// </summary>
    [SugarColumn(ColumnName = "trip_code", ColumnDescription = "出差单号", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string TripCode { get; set; } = string.Empty;
    /// <summary>
    /// 部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "dept_id", ColumnDescription = "部门ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DeptId { get; set; }
    /// <summary>
    /// 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    [SugarColumn(ColumnName = "dept_name", ColumnDescription = "部门名称", ColumnDataType = "nvarchar", Length = 100, IsNullable = true)]
    public string? DeptName { get; set; }
    /// <summary>
    /// 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
    /// </summary>
    [SugarColumn(ColumnName = "trip_type", ColumnDescription = "出差类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int TripType { get; set; } = 0;
    /// <summary>
    /// 出差目的地
    /// </summary>
    [SugarColumn(ColumnName = "destination", ColumnDescription = "出差目的地", ColumnDataType = "nvarchar", Length = 100, IsNullable = false)]
    public string Destination { get; set; } = string.Empty;
    /// <summary>
    /// 开始日期
    /// </summary>
    [SugarColumn(ColumnName = "start_date", ColumnDescription = "开始日期", ColumnDataType = "date", IsNullable = false)]
    public DateTime StartDate { get; set; }
    /// <summary>
    /// 结束日期
    /// </summary>
    [SugarColumn(ColumnName = "end_date", ColumnDescription = "结束日期", ColumnDataType = "date", IsNullable = false)]
    public DateTime EndDate { get; set; }
    /// <summary>
    /// 计划出差天数
    /// </summary>
    [SugarColumn(ColumnName = "planned_days", ColumnDescription = "计划出差天数", ColumnDataType = "decimal", Length = 8, DecimalDigits = 1, IsNullable = false, DefaultValue = "0")]
    public decimal PlannedDays { get; set; } = 0m;
    /// <summary>
    /// 出差总人数
    /// </summary>
    [SugarColumn(ColumnName = "total_employees", ColumnDescription = "出差总人数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int TotalEmployees { get; set; } = 0;
    /// <summary>
    /// 出差事由
    /// </summary>
    [SugarColumn(ColumnName = "reason", ColumnDescription = "出差事由", ColumnDataType = "nvarchar", Length = 500, IsNullable = false)]
    public string Reason { get; set; } = string.Empty;
    /// <summary>
    /// 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "handling_by", ColumnDescription = "经办人ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long HandlingBy { get; set; }
    /// <summary>
    /// 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "handling_by_name", ColumnDescription = "经办人名称", ColumnDataType = "nvarchar", Length = 80, IsNullable = true)]
    public string? HandlingByName { get; set; }
    /// <summary>
    /// 经办时间
    /// </summary>
    [SugarColumn(ColumnName = "handling_at", ColumnDescription = "经办时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? HandlingAt { get; set; }
    /// <summary>
    /// 经办备注
    /// </summary>
    [SugarColumn(ColumnName = "handling_comment", ColumnDescription = "经办备注", ColumnDataType = "nvarchar", Length = 500, IsNullable = true)]
    public string? HandlingComment { get; set; }
    /// <summary>
    /// 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    [SugarColumn(ColumnName = "trip_status", ColumnDescription = "出差状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int TripStatus { get; set; } = 0;

    // ========================================
    // 导航属性区域
    // ========================================
    /// <summary>
    /// 出差人员明细列表
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktTripLine.TripHeaderId))]
    public List<TaktTripLine>? Lines { get; set; }
}
