// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.HumanResource.Talent
// 文件名称：TaktTalentHiringDtos.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：TalentHiring 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktTalentHiring 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.HumanResource.Talent;

// ========================================
// TalentHiring 响应 DTO
// ========================================

/// <summary>
/// 正式录用（审批单；审批态见基类 ApprovalStatus，字典 sys_approval_status）
/// 对应前端 TaktTalentHiringDto
/// 继承 TaktApprovalDtoBase
/// </summary>
public class TaktTalentHiringDto : TaktApprovalDtoBase
{
    /// <summary>
    /// TalentHiringID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long TalentHiringId { get; set; }

    /// <summary>
    /// 职位发布（选项 TaktJobPostings/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long JobPostingId { get; set; }

    /// <summary>
    /// 职位发布（选项 TaktJobPostings/options；DictValue=Id）
    /// </summary>
    public string? JobPostingName { get; set; }

    /// <summary>
    /// 正式录用编码（租户+公司内业务编码）
    /// </summary>
    public string HiringCode { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用日期
    /// </summary>
    public DateTime HireDate { get; set; }

    /// <summary>
    /// 关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EmployeeHeaderId { get; set; }

    /// <summary>
    /// 关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）
    /// </summary>
    public string? EmployeeName { get; set; }

    /// <summary>
    /// 录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DeptId { get; set; }

    /// <summary>
    /// 录用部门名称
    /// </summary>
    public string DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 录用岗位（选项 TaktPosts/options，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PostId { get; set; }

    /// <summary>
    /// 录用岗位名称
    /// </summary>
    public string? PostName { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 职位发布
    /// （主表：TaktJobPosting）
    /// </summary>
    public TaktJobPostingDto? JobPosting { get; set; }

    /// <summary>
    /// 入职待办
    /// （子表：TaktEmployeeOnboarding）
    /// </summary>
    public List<TaktEmployeeOnboardingDto>? EmployeeOnboardings { get; set; }

}

// ========================================
// TalentHiring 查询 DTO
// ========================================

/// <summary>
/// TalentHiring 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktTalentHiringQueryDto : TaktPagedQuery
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
    /// 职位发布（选项 TaktJobPostings/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? JobPostingId { get; set; }

    /// <summary>
    /// 正式录用编码（租户+公司内业务编码）
    /// </summary>
    public string? HiringCode { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用日期（范围查询-开始）
    /// </summary>
    public DateTime? HireDateStart { get; set; }

    /// <summary>
    /// 正式录用日期（范围查询-结束）
    /// </summary>
    public DateTime? HireDateEnd { get; set; }

    /// <summary>
    /// 关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EmployeeHeaderId { get; set; }

    /// <summary>
    /// 录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DeptId { get; set; }

    /// <summary>
    /// 录用部门名称
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 录用岗位（选项 TaktPosts/options，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PostId { get; set; }

    /// <summary>
    /// 录用岗位名称
    /// </summary>
    public string? PostName { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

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
// 创建TalentHiring DTO
// ========================================

/// <summary>
/// 创建TalentHiring DTO
/// </summary>
public class TaktTalentHiringCreateDto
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
    /// 职位发布（选项 TaktJobPostings/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long JobPostingId { get; set; }

    /// <summary>
    /// 正式录用编码（租户+公司内业务编码）
    /// </summary>
    [Required(ErrorMessage = "正式录用编码（租户+公司内业务编码）不能为空")]
    public string HiringCode { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用日期
    /// </summary>
    public DateTime HireDate { get; set; }

    /// <summary>
    /// 关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EmployeeHeaderId { get; set; }

    /// <summary>
    /// 录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DeptId { get; set; }

    /// <summary>
    /// 录用部门名称
    /// </summary>
    public string DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 录用岗位（选项 TaktPosts/options，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PostId { get; set; }

    /// <summary>
    /// 录用岗位名称
    /// </summary>
    public string? PostName { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 入职待办（子表，级联保存）
    /// </summary>
    public List<TaktEmployeeOnboardingCreateDto>? EmployeeOnboardings { get; set; }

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
// 更新TalentHiring DTO
// ========================================

/// <summary>
/// 更新TalentHiring DTO
/// 继承 TaktTalentHiringCreateDto，添加 TalentHiringId 字段
/// </summary>
public class TaktTalentHiringUpdateDto : TaktTalentHiringCreateDto
{
    /// <summary>
    /// TalentHiringID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long TalentHiringId { get; set; }

    /// <summary>
    /// 入职待办（子表，级联保存）
    /// </summary>
    public new List<TaktEmployeeOnboardingUpdateDto>? EmployeeOnboardings { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// TalentHiring 导入模板行 DTO
/// </summary>
public class TaktTalentHiringTemplateDto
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
    /// 职位发布（选项 TaktJobPostings/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? JobPostingId { get; set; }

    /// <summary>
    /// 正式录用编码（租户+公司内业务编码）
    /// </summary>
    public string? HiringCode { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用日期
    /// </summary>
    public DateTime? HireDate { get; set; }

    /// <summary>
    /// 关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EmployeeHeaderId { get; set; }

    /// <summary>
    /// 录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DeptId { get; set; }

    /// <summary>
    /// 录用部门名称
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 录用岗位（选项 TaktPosts/options，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PostId { get; set; }

    /// <summary>
    /// 录用岗位名称
    /// </summary>
    public string? PostName { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 入职待办（子表，级联保存）
    /// </summary>
    public List<TaktEmployeeOnboardingCreateDto>? EmployeeOnboardings { get; set; }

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
/// TalentHiring 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktTalentHiringImportDto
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
    /// 职位发布（选项 TaktJobPostings/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? JobPostingId { get; set; }

    /// <summary>
    /// 正式录用编码（租户+公司内业务编码）
    /// </summary>
    public string? HiringCode { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用日期
    /// </summary>
    public DateTime? HireDate { get; set; }

    /// <summary>
    /// 关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EmployeeHeaderId { get; set; }

    /// <summary>
    /// 录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DeptId { get; set; }

    /// <summary>
    /// 录用部门名称
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 录用岗位（选项 TaktPosts/options，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PostId { get; set; }

    /// <summary>
    /// 录用岗位名称
    /// </summary>
    public string? PostName { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 入职待办（子表，级联保存）
    /// </summary>
    public List<TaktEmployeeOnboardingCreateDto>? EmployeeOnboardings { get; set; }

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
/// TalentHiring 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktTalentHiringExportDto
{
    /// <summary>
    /// TalentHiringID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long TalentHiringId { get; set; }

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
    /// 职位发布（选项 TaktJobPostings/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long JobPostingId { get; set; }

    /// <summary>
    /// 正式录用编码（租户+公司内业务编码）
    /// </summary>
    public string HiringCode { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用日期
    /// </summary>
    public DateTime HireDate { get; set; }

    /// <summary>
    /// 关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EmployeeHeaderId { get; set; }

    /// <summary>
    /// 录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long DeptId { get; set; }

    /// <summary>
    /// 录用部门名称
    /// </summary>
    public string DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 录用岗位（选项 TaktPosts/options，可空，DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PostId { get; set; }

    /// <summary>
    /// 录用岗位名称
    /// </summary>
    public string? PostName { get; set; } = string.Empty;

    /// <summary>
    /// 正式录用说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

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
