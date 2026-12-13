// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Quality.Complaint
// 文件名称：TaktCustomerComplaintHeaderDtos.cs
// 创建时间：2026-09-04
// 创建人：Takt365(Auto Generated)
// 功能描述：CustomerComplaintHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktCustomerComplaintHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Quality.Complaint;

// ========================================
// CustomerComplaintHeader 响应 DTO
// ========================================

/// <summary>
/// 客诉主表实体
/// 对应前端 TaktCustomerComplaintHeaderDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktCustomerComplaintHeaderDto : TaktCompanyDtoBase
{
    /// <summary>
    /// CustomerComplaintHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long CustomerComplaintHeaderId { get; set; }

    /// <summary>
    /// 客诉单号（组合唯一索引）
    /// </summary>
    public string CustomerComplaintCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
    /// </summary>
    public string CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 投诉日期
    /// </summary>
    public DateTime ComplaintDate { get; set; }

    /// <summary>
    /// 投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）
    /// </summary>
    public int ComplaintMethod { get; set; } = 0;

    /// <summary>
    /// 投诉类型（字典 logistics_quality_complaint_type）
    /// </summary>
    public int ComplaintType { get; set; } = 0;

    /// <summary>
    /// 投诉等级（字典 logistics_quality_complaint_level）
    /// </summary>
    public int ComplaintLevel { get; set; } = 0;

    /// <summary>
    /// 责任部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ResponsibleDeptId { get; set; }

    /// <summary>
    /// 责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? ResponsibleDeptName { get; set; } = string.Empty;

    /// <summary>
    /// 责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）
    /// </summary>
    public string? ResponsibleGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）
    /// </summary>
    public string? ResponsibleGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 要求回复日期
    /// </summary>
    public DateTime? RequiredReplyDate { get; set; }

    /// <summary>
    /// 实际回复日期
    /// </summary>
    public DateTime? ActualReplyDate { get; set; }

    /// <summary>
    /// 客诉描述
    /// </summary>
    public string ComplaintDescription { get; set; } = string.Empty;

    /// <summary>
    /// 处理结果/回复内容
    /// </summary>
    public string? HandlingResult { get; set; } = string.Empty;

    /// <summary>
    /// 客户满意度（字典 logistics_quality_customer_satisfaction）
    /// </summary>
    public int? CustomerSatisfaction { get; set; }

    /// <summary>
    /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器）
    /// </summary>
    public string? Attachments { get; set; } = string.Empty;

    /// <summary>
    /// 排序号（回填）（越小越靠前）
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 客诉状态（字典 logistics_quality_complaint_status）
    /// </summary>
    public int ComplaintStatus { get; set; } = 0;

    /// <summary>
    /// 客诉明细列表（主子表关系）
    /// （子表：TaktCustomerComplaintLine）
    /// </summary>
    public List<TaktCustomerComplaintLineDto>? Items { get; set; }

}

// ========================================
// CustomerComplaintHeader 查询 DTO
// ========================================

/// <summary>
/// CustomerComplaintHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktCustomerComplaintHeaderQueryDto : TaktPagedQuery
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
    /// 客诉单号（组合唯一索引）
    /// </summary>
    public string? CustomerComplaintCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 投诉日期（范围查询-开始）
    /// </summary>
    public DateTime? ComplaintDateStart { get; set; }

    /// <summary>
    /// 投诉日期（范围查询-结束）
    /// </summary>
    public DateTime? ComplaintDateEnd { get; set; }

    /// <summary>
    /// 投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）
    /// </summary>
    public int? ComplaintMethod { get; set; }

    /// <summary>
    /// 投诉类型（字典 logistics_quality_complaint_type）
    /// </summary>
    public int? ComplaintType { get; set; }

    /// <summary>
    /// 投诉等级（字典 logistics_quality_complaint_level）
    /// </summary>
    public int? ComplaintLevel { get; set; }

    /// <summary>
    /// 责任部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ResponsibleDeptId { get; set; }

    /// <summary>
    /// 责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? ResponsibleDeptName { get; set; } = string.Empty;

    /// <summary>
    /// 责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）
    /// </summary>
    public string? ResponsibleGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）
    /// </summary>
    public string? ResponsibleGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 要求回复日期（范围查询-开始）
    /// </summary>
    public DateTime? RequiredReplyDateStart { get; set; }

    /// <summary>
    /// 要求回复日期（范围查询-结束）
    /// </summary>
    public DateTime? RequiredReplyDateEnd { get; set; }

    /// <summary>
    /// 实际回复日期（范围查询-开始）
    /// </summary>
    public DateTime? ActualReplyDateStart { get; set; }

    /// <summary>
    /// 实际回复日期（范围查询-结束）
    /// </summary>
    public DateTime? ActualReplyDateEnd { get; set; }

    /// <summary>
    /// 客诉描述
    /// </summary>
    public string? ComplaintDescription { get; set; } = string.Empty;

    /// <summary>
    /// 处理结果/回复内容
    /// </summary>
    public string? HandlingResult { get; set; } = string.Empty;

    /// <summary>
    /// 客户满意度（字典 logistics_quality_customer_satisfaction）
    /// </summary>
    public int? CustomerSatisfaction { get; set; }

    /// <summary>
    /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器）
    /// </summary>
    public string? Attachments { get; set; } = string.Empty;

    /// <summary>
    /// 排序号（回填）（越小越靠前）
    /// </summary>
    public int? SortOrder { get; set; }

    /// <summary>
    /// 客诉状态（字典 logistics_quality_complaint_status）
    /// </summary>
    public int? ComplaintStatus { get; set; }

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
// 创建CustomerComplaintHeader DTO
// ========================================

/// <summary>
/// 创建CustomerComplaintHeader DTO
/// </summary>
public class TaktCustomerComplaintHeaderCreateDto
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
    /// 客诉单号（组合唯一索引）
    /// </summary>
    [Required(ErrorMessage = "客诉单号（组合唯一索引）不能为空")]
    public string CustomerComplaintCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    [Required(ErrorMessage = "客户编码不能为空")]
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
    /// </summary>
    [Required(ErrorMessage = "客户名称1不能为空")]
    public string CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 投诉日期
    /// </summary>
    public DateTime ComplaintDate { get; set; }

    /// <summary>
    /// 投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）
    /// </summary>
    public int ComplaintMethod { get; set; } = 0;

    /// <summary>
    /// 投诉类型（字典 logistics_quality_complaint_type）
    /// </summary>
    public int ComplaintType { get; set; } = 0;

    /// <summary>
    /// 投诉等级（字典 logistics_quality_complaint_level）
    /// </summary>
    public int ComplaintLevel { get; set; } = 0;

    /// <summary>
    /// 责任部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ResponsibleDeptId { get; set; }

    /// <summary>
    /// 责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? ResponsibleDeptName { get; set; } = string.Empty;

    /// <summary>
    /// 责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）
    /// </summary>
    public string? ResponsibleGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）
    /// </summary>
    public string? ResponsibleGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 要求回复日期
    /// </summary>
    public DateTime? RequiredReplyDate { get; set; }

    /// <summary>
    /// 实际回复日期
    /// </summary>
    public DateTime? ActualReplyDate { get; set; }

    /// <summary>
    /// 客诉描述
    /// </summary>
    [Required(ErrorMessage = "客诉描述不能为空")]
    public string ComplaintDescription { get; set; } = string.Empty;

    /// <summary>
    /// 处理结果/回复内容
    /// </summary>
    public string? HandlingResult { get; set; } = string.Empty;

    /// <summary>
    /// 客户满意度（字典 logistics_quality_customer_satisfaction）
    /// </summary>
    public int? CustomerSatisfaction { get; set; }

    /// <summary>
    /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器）
    /// </summary>
    public string? Attachments { get; set; } = string.Empty;

    /// <summary>
    /// 客诉状态（字典 logistics_quality_complaint_status）
    /// </summary>
    public int ComplaintStatus { get; set; } = 0;

    /// <summary>
    /// 客诉明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktCustomerComplaintLineCreateDto>? Items { get; set; }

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
// 更新CustomerComplaintHeader DTO
// ========================================

/// <summary>
/// 更新CustomerComplaintHeader DTO
/// 继承 TaktCustomerComplaintHeaderCreateDto，添加 CustomerComplaintHeaderId 字段
/// </summary>
public class TaktCustomerComplaintHeaderUpdateDto : TaktCustomerComplaintHeaderCreateDto
{
    /// <summary>
    /// CustomerComplaintHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long CustomerComplaintHeaderId { get; set; }

    /// <summary>
    /// 客诉明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public new List<TaktCustomerComplaintLineUpdateDto>? Items { get; set; }

}

// ========================================
// CustomerComplaintHeader 状态 DTO
// ========================================

/// <summary>
/// CustomerComplaintHeader 状态更新 DTO
/// </summary>
public class TaktCustomerComplaintHeaderStatusDto
{
    /// <summary>
    /// CustomerComplaintHeaderID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long CustomerComplaintHeaderId { get; set; }

    /// <summary>
    /// 客诉状态（字典 logistics_quality_complaint_status）
    /// </summary>
    [Required(ErrorMessage = "客诉状态（字典 logistics_quality_complaint_status）不能为空")]
    public int ComplaintStatus { get; set; } = 0;
}

// ========================================
// CustomerComplaintHeader 排序 DTO
// ========================================

/// <summary>
/// CustomerComplaintHeader 排序更新 DTO
/// </summary>
public class TaktCustomerComplaintHeaderSortDto
{
    /// <summary>
    /// CustomerComplaintHeaderID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long CustomerComplaintHeaderId { get; set; }

    /// <summary>
    /// 排序号（回填）（越小越靠前）
    /// </summary>
    [Required(ErrorMessage = "排序号（回填）（越小越靠前）不能为空")]
    public int SortOrder { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// CustomerComplaintHeader 导入模板行 DTO
/// </summary>
public class TaktCustomerComplaintHeaderTemplateDto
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
    /// 客诉单号（组合唯一索引）
    /// </summary>
    public string? CustomerComplaintCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 投诉日期
    /// </summary>
    public DateTime? ComplaintDate { get; set; }

    /// <summary>
    /// 投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）
    /// </summary>
    public int? ComplaintMethod { get; set; }

    /// <summary>
    /// 投诉类型（字典 logistics_quality_complaint_type）
    /// </summary>
    public int? ComplaintType { get; set; }

    /// <summary>
    /// 投诉等级（字典 logistics_quality_complaint_level）
    /// </summary>
    public int? ComplaintLevel { get; set; }

    /// <summary>
    /// 责任部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ResponsibleDeptId { get; set; }

    /// <summary>
    /// 责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? ResponsibleDeptName { get; set; } = string.Empty;

    /// <summary>
    /// 责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）
    /// </summary>
    public string? ResponsibleGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）
    /// </summary>
    public string? ResponsibleGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 要求回复日期
    /// </summary>
    public DateTime? RequiredReplyDate { get; set; }

    /// <summary>
    /// 实际回复日期
    /// </summary>
    public DateTime? ActualReplyDate { get; set; }

    /// <summary>
    /// 客诉描述
    /// </summary>
    public string? ComplaintDescription { get; set; } = string.Empty;

    /// <summary>
    /// 处理结果/回复内容
    /// </summary>
    public string? HandlingResult { get; set; } = string.Empty;

    /// <summary>
    /// 客户满意度（字典 logistics_quality_customer_satisfaction）
    /// </summary>
    public int? CustomerSatisfaction { get; set; }

    /// <summary>
    /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器）
    /// </summary>
    public string? Attachments { get; set; } = string.Empty;

    /// <summary>
    /// 客诉状态（字典 logistics_quality_complaint_status）
    /// </summary>
    public int? ComplaintStatus { get; set; }

    /// <summary>
    /// 客诉明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktCustomerComplaintLineCreateDto>? Items { get; set; }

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
/// CustomerComplaintHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktCustomerComplaintHeaderImportDto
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
    /// 客诉单号（组合唯一索引）
    /// </summary>
    public string? CustomerComplaintCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 投诉日期
    /// </summary>
    public DateTime? ComplaintDate { get; set; }

    /// <summary>
    /// 投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）
    /// </summary>
    public int? ComplaintMethod { get; set; }

    /// <summary>
    /// 投诉类型（字典 logistics_quality_complaint_type）
    /// </summary>
    public int? ComplaintType { get; set; }

    /// <summary>
    /// 投诉等级（字典 logistics_quality_complaint_level）
    /// </summary>
    public int? ComplaintLevel { get; set; }

    /// <summary>
    /// 责任部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ResponsibleDeptId { get; set; }

    /// <summary>
    /// 责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? ResponsibleDeptName { get; set; } = string.Empty;

    /// <summary>
    /// 责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）
    /// </summary>
    public string? ResponsibleGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）
    /// </summary>
    public string? ResponsibleGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 要求回复日期
    /// </summary>
    public DateTime? RequiredReplyDate { get; set; }

    /// <summary>
    /// 实际回复日期
    /// </summary>
    public DateTime? ActualReplyDate { get; set; }

    /// <summary>
    /// 客诉描述
    /// </summary>
    public string? ComplaintDescription { get; set; } = string.Empty;

    /// <summary>
    /// 处理结果/回复内容
    /// </summary>
    public string? HandlingResult { get; set; } = string.Empty;

    /// <summary>
    /// 客户满意度（字典 logistics_quality_customer_satisfaction）
    /// </summary>
    public int? CustomerSatisfaction { get; set; }

    /// <summary>
    /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器）
    /// </summary>
    public string? Attachments { get; set; } = string.Empty;

    /// <summary>
    /// 客诉状态（字典 logistics_quality_complaint_status）
    /// </summary>
    public int? ComplaintStatus { get; set; }

    /// <summary>
    /// 客诉明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktCustomerComplaintLineCreateDto>? Items { get; set; }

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
/// CustomerComplaintHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktCustomerComplaintHeaderExportDto
{
    /// <summary>
    /// CustomerComplaintHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long CustomerComplaintHeaderId { get; set; }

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
    /// 客诉单号（组合唯一索引）
    /// </summary>
    public string CustomerComplaintCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    public string CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 投诉日期
    /// </summary>
    public DateTime ComplaintDate { get; set; }

    /// <summary>
    /// 投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）
    /// </summary>
    public int ComplaintMethod { get; set; } = 0;

    /// <summary>
    /// 投诉类型（字典 logistics_quality_complaint_type）
    /// </summary>
    public int ComplaintType { get; set; } = 0;

    /// <summary>
    /// 投诉等级（字典 logistics_quality_complaint_level）
    /// </summary>
    public int ComplaintLevel { get; set; } = 0;

    /// <summary>
    /// 责任部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ResponsibleDeptId { get; set; }

    /// <summary>
    /// 责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? ResponsibleDeptName { get; set; } = string.Empty;

    /// <summary>
    /// 责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）
    /// </summary>
    public string? ResponsibleGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）
    /// </summary>
    public string? ResponsibleGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 要求回复日期
    /// </summary>
    public DateTime? RequiredReplyDate { get; set; }

    /// <summary>
    /// 实际回复日期
    /// </summary>
    public DateTime? ActualReplyDate { get; set; }

    /// <summary>
    /// 客诉描述
    /// </summary>
    public string ComplaintDescription { get; set; } = string.Empty;

    /// <summary>
    /// 处理结果/回复内容
    /// </summary>
    public string? HandlingResult { get; set; } = string.Empty;

    /// <summary>
    /// 客户满意度（字典 logistics_quality_customer_satisfaction）
    /// </summary>
    public int? CustomerSatisfaction { get; set; }

    /// <summary>
    /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器）
    /// </summary>
    public string? Attachments { get; set; } = string.Empty;

    /// <summary>
    /// 排序号（回填）（越小越靠前）
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 客诉状态（字典 logistics_quality_complaint_status）
    /// </summary>
    public int ComplaintStatus { get; set; } = 0;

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
