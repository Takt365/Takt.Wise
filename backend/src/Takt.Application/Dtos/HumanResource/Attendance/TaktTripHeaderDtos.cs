// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.HumanResource.Attendance
// 文件名称：TaktTripHeaderDtos.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：TripHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktTripHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.HumanResource.Attendance;

// ========================================
// TripHeader 响应 DTO
// ========================================

/// <summary>
/// 出差申请主表（一次申请可包含多名出差人员）
/// 对应前端 TaktTripHeaderDto
/// 继承 TaktApprovalDtoBase
/// </summary>
public class TaktTripHeaderDto : TaktApprovalDtoBase
{
    /// <summary>
    /// TripHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long TripHeaderId { get; set; }

    /// <summary>
    /// 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
    /// </summary>
    public string TripCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DeptId { get; set; }

    /// <summary>
    /// 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
    /// </summary>
    public int TripType { get; set; } = 0;

    /// <summary>
    /// 出差目的地
    /// </summary>
    public string Destination { get; set; } = string.Empty;

    /// <summary>
    /// 开始日期
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 计划出差天数
    /// </summary>
    public decimal PlannedDays { get; set; }

    /// <summary>
    /// 出差总人数
    /// </summary>
    public int TotalEmployees { get; set; } = 0;

    /// <summary>
    /// 出差事由
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long HandlingBy { get; set; }

    /// <summary>
    /// 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? HandlingByName { get; set; } = string.Empty;

    /// <summary>
    /// 经办时间
    /// </summary>
    public DateTime? HandlingAt { get; set; }

    /// <summary>
    /// 经办备注
    /// </summary>
    public string? HandlingComment { get; set; } = string.Empty;

    /// <summary>
    /// 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    public int TripStatus { get; set; } = 0;

    /// <summary>
    /// 出差人员明细列表
    /// （子表：TaktTripLine）
    /// </summary>
    public List<TaktTripLineDto>? Lines { get; set; }

}

// ========================================
// TripHeader 查询 DTO
// ========================================

/// <summary>
/// TripHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktTripHeaderQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 租户编码
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
    /// </summary>
    public string? TripCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DeptId { get; set; }

    /// <summary>
    /// 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
    /// </summary>
    public int? TripType { get; set; }

    /// <summary>
    /// 出差目的地
    /// </summary>
    public string? Destination { get; set; } = string.Empty;

    /// <summary>
    /// 开始日期（范围查询-开始）
    /// </summary>
    public DateTime? StartDateStart { get; set; }

    /// <summary>
    /// 开始日期（范围查询-结束）
    /// </summary>
    public DateTime? StartDateEnd { get; set; }

    /// <summary>
    /// 结束日期（范围查询-开始）
    /// </summary>
    public DateTime? EndDateStart { get; set; }

    /// <summary>
    /// 结束日期（范围查询-结束）
    /// </summary>
    public DateTime? EndDateEnd { get; set; }

    /// <summary>
    /// 计划出差天数
    /// </summary>
    public decimal? PlannedDays { get; set; }

    /// <summary>
    /// 出差总人数
    /// </summary>
    public int? TotalEmployees { get; set; }

    /// <summary>
    /// 出差事由
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? HandlingBy { get; set; }

    /// <summary>
    /// 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? HandlingByName { get; set; } = string.Empty;

    /// <summary>
    /// 经办时间（范围查询-开始）
    /// </summary>
    public DateTime? HandlingAtStart { get; set; }

    /// <summary>
    /// 经办时间（范围查询-结束）
    /// </summary>
    public DateTime? HandlingAtEnd { get; set; }

    /// <summary>
    /// 经办备注
    /// </summary>
    public string? HandlingComment { get; set; } = string.Empty;

    /// <summary>
    /// 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    public int? TripStatus { get; set; }

    /// <summary>
    /// 审批状态（字典 sys_approval_status；与 TaktApprovalEntityBase.ApprovalStatus 一致）
    /// </summary>
    public TaktApprovalStatus? ApprovalStatus { get; set; }

    /// <summary>
    /// 发起人ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? InitiatorId { get; set; }

    /// <summary>
    /// 发起时间（范围查询-开始）
    /// </summary>
    public DateTime? InitiatedAtStart { get; set; }

    /// <summary>
    /// 发起时间（范围查询-结束）
    /// </summary>
    public DateTime? InitiatedAtEnd { get; set; }

    /// <summary>
    /// 最终审批人ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ApprovedBy { get; set; }

    /// <summary>
    /// 最终审批时间（范围查询-开始）
    /// </summary>
    public DateTime? ApprovedAtStart { get; set; }

    /// <summary>
    /// 最终审批时间（范围查询-结束）
    /// </summary>
    public DateTime? ApprovedAtEnd { get; set; }

    /// <summary>
    /// 流程实例 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? FlowInstanceId { get; set; }

    /// <summary>
    /// 创建时间（范围查询-开始）
    /// </summary>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间（范围查询-结束）
    /// </summary>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注（模糊查询）
    /// </summary>
    public string? Remark { get; set; }
}

// ========================================
// 创建TripHeader DTO
// ========================================

/// <summary>
/// 创建TripHeader DTO
/// </summary>
public class TaktTripHeaderCreateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
    /// </summary>
    [Required(ErrorMessage = "出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）不能为空")]
    public string TripCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DeptId { get; set; }

    /// <summary>
    /// 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
    /// </summary>
    public int TripType { get; set; } = 0;

    /// <summary>
    /// 出差目的地
    /// </summary>
    [Required(ErrorMessage = "出差目的地不能为空")]
    public string Destination { get; set; } = string.Empty;

    /// <summary>
    /// 开始日期
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 计划出差天数
    /// </summary>
    public decimal PlannedDays { get; set; }

    /// <summary>
    /// 出差总人数
    /// </summary>
    public int TotalEmployees { get; set; } = 0;

    /// <summary>
    /// 出差事由
    /// </summary>
    [Required(ErrorMessage = "出差事由不能为空")]
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long HandlingBy { get; set; }

    /// <summary>
    /// 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? HandlingByName { get; set; } = string.Empty;

    /// <summary>
    /// 经办时间
    /// </summary>
    public DateTime? HandlingAt { get; set; }

    /// <summary>
    /// 经办备注
    /// </summary>
    public string? HandlingComment { get; set; } = string.Empty;

    /// <summary>
    /// 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    public int TripStatus { get; set; } = 0;

    /// <summary>
    /// 出差人员明细列表（子表，级联保存）
    /// </summary>
    public List<TaktTripLineCreateDto>? Lines { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

}

// ========================================
// 更新TripHeader DTO
// ========================================

/// <summary>
/// 更新TripHeader DTO
/// 继承 TaktTripHeaderCreateDto，添加 TripHeaderId 字段
/// </summary>
public class TaktTripHeaderUpdateDto : TaktTripHeaderCreateDto
{
    /// <summary>
    /// TripHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long TripHeaderId { get; set; }

    /// <summary>
    /// 出差人员明细列表（子表，级联保存）
    /// </summary>
    public new List<TaktTripLineUpdateDto>? Lines { get; set; }

}

// ========================================
// TripHeader 状态 DTO
// ========================================

/// <summary>
/// TripHeader 状态更新 DTO
/// </summary>
public class TaktTripHeaderStatusDto
{
    /// <summary>
    /// TripHeaderID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long TripHeaderId { get; set; }

    /// <summary>
    /// 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    [Required(ErrorMessage = "出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）不能为空")]
    public int TripStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// TripHeader 导入模板行 DTO
/// </summary>
public class TaktTripHeaderTemplateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
    /// </summary>
    public string? TripCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DeptId { get; set; }

    /// <summary>
    /// 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
    /// </summary>
    public int? TripType { get; set; }

    /// <summary>
    /// 出差目的地
    /// </summary>
    public string? Destination { get; set; } = string.Empty;

    /// <summary>
    /// 开始日期
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 计划出差天数
    /// </summary>
    public decimal? PlannedDays { get; set; }

    /// <summary>
    /// 出差总人数
    /// </summary>
    public int? TotalEmployees { get; set; }

    /// <summary>
    /// 出差事由
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? HandlingBy { get; set; }

    /// <summary>
    /// 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? HandlingByName { get; set; } = string.Empty;

    /// <summary>
    /// 经办时间
    /// </summary>
    public DateTime? HandlingAt { get; set; }

    /// <summary>
    /// 经办备注
    /// </summary>
    public string? HandlingComment { get; set; } = string.Empty;

    /// <summary>
    /// 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    public int? TripStatus { get; set; }

    /// <summary>
    /// 出差人员明细列表（子表，级联保存）
    /// </summary>
    public List<TaktTripLineCreateDto>? Lines { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

/// <summary>
/// TripHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktTripHeaderImportDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
    /// </summary>
    public string? TripCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DeptId { get; set; }

    /// <summary>
    /// 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
    /// </summary>
    public int? TripType { get; set; }

    /// <summary>
    /// 出差目的地
    /// </summary>
    public string? Destination { get; set; } = string.Empty;

    /// <summary>
    /// 开始日期
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 计划出差天数
    /// </summary>
    public decimal? PlannedDays { get; set; }

    /// <summary>
    /// 出差总人数
    /// </summary>
    public int? TotalEmployees { get; set; }

    /// <summary>
    /// 出差事由
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? HandlingBy { get; set; }

    /// <summary>
    /// 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? HandlingByName { get; set; } = string.Empty;

    /// <summary>
    /// 经办时间
    /// </summary>
    public DateTime? HandlingAt { get; set; }

    /// <summary>
    /// 经办备注
    /// </summary>
    public string? HandlingComment { get; set; } = string.Empty;

    /// <summary>
    /// 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    public int? TripStatus { get; set; }

    /// <summary>
    /// 出差人员明细列表（子表，级联保存）
    /// </summary>
    public List<TaktTripLineCreateDto>? Lines { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

// ========================================
// 导出 DTO
// ========================================

/// <summary>
/// TripHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktTripHeaderExportDto
{
    /// <summary>
    /// TripHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long TripHeaderId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
    /// </summary>
    public string TripCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DeptId { get; set; }

    /// <summary>
    /// 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
    /// </summary>
    public int TripType { get; set; } = 0;

    /// <summary>
    /// 出差目的地
    /// </summary>
    public string Destination { get; set; } = string.Empty;

    /// <summary>
    /// 开始日期
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 计划出差天数
    /// </summary>
    public decimal PlannedDays { get; set; }

    /// <summary>
    /// 出差总人数
    /// </summary>
    public int TotalEmployees { get; set; } = 0;

    /// <summary>
    /// 出差事由
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long HandlingBy { get; set; }

    /// <summary>
    /// 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    public string? HandlingByName { get; set; } = string.Empty;

    /// <summary>
    /// 经办时间
    /// </summary>
    public DateTime? HandlingAt { get; set; }

    /// <summary>
    /// 经办备注
    /// </summary>
    public string? HandlingComment { get; set; } = string.Empty;

    /// <summary>
    /// 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    public int TripStatus { get; set; } = 0;

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
