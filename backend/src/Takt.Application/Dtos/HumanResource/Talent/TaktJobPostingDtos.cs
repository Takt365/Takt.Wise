// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.HumanResource.Talent
// 文件名称：TaktJobPostingDtos.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：JobPosting 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktJobPosting 生成，请按需审阅）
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
// JobPosting 响应 DTO
// ========================================

/// <summary>
/// 职位发布（业务发布单，非审批单；状态见 posting_status）
/// 对应前端 TaktJobPostingDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktJobPostingDto : TaktCompanyDtoBase
{
    /// <summary>
    /// JobPostingID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long JobPostingId { get; set; }

    /// <summary>
    /// 用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long StaffingRequisitionId { get; set; }

    /// <summary>
    /// 用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）
    /// </summary>
    public string? StaffingRequisitionName { get; set; }

    /// <summary>
    /// 发布编码（租户+公司内唯一）
    /// </summary>
    public string PostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 职位标题
    /// </summary>
    public string JobPostingTitle { get; set; } = string.Empty;

    /// <summary>
    /// 职位发布日期
    /// </summary>
    public DateTime PublishDate { get; set; }

    /// <summary>
    /// 招聘开放日期
    /// </summary>
    public DateTime OpenDate { get; set; }

    /// <summary>
    /// 招聘关闭日期
    /// </summary>
    public DateTime? CloseDate { get; set; }

    /// <summary>
    /// 发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）
    /// </summary>
    public int PublishChannel { get; set; } = 0;

    /// <summary>
    /// 发布说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）
    /// </summary>
    public int PostingStatus { get; set; } = 0;

    /// <summary>
    /// 用人需求
    /// （主表：TaktStaffingRequisition）
    /// </summary>
    public TaktStaffingRequisitionDto? StaffingRequisition { get; set; }

    /// <summary>
    /// 正式录用
    /// （子表：TaktTalentHiring）
    /// </summary>
    public List<TaktTalentHiringDto>? TalentHirings { get; set; }

}

// ========================================
// JobPosting 查询 DTO
// ========================================

/// <summary>
/// JobPosting 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktJobPostingQueryDto : TaktPagedQuery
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
    /// 用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? StaffingRequisitionId { get; set; }

    /// <summary>
    /// 发布编码（租户+公司内唯一）
    /// </summary>
    public string? PostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 职位标题
    /// </summary>
    public string? JobPostingTitle { get; set; } = string.Empty;

    /// <summary>
    /// 职位发布日期（范围查询-开始）
    /// </summary>
    public DateTime? PublishDateStart { get; set; }

    /// <summary>
    /// 职位发布日期（范围查询-结束）
    /// </summary>
    public DateTime? PublishDateEnd { get; set; }

    /// <summary>
    /// 招聘开放日期（范围查询-开始）
    /// </summary>
    public DateTime? OpenDateStart { get; set; }

    /// <summary>
    /// 招聘开放日期（范围查询-结束）
    /// </summary>
    public DateTime? OpenDateEnd { get; set; }

    /// <summary>
    /// 招聘关闭日期（范围查询-开始）
    /// </summary>
    public DateTime? CloseDateStart { get; set; }

    /// <summary>
    /// 招聘关闭日期（范围查询-结束）
    /// </summary>
    public DateTime? CloseDateEnd { get; set; }

    /// <summary>
    /// 发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）
    /// </summary>
    public int? PublishChannel { get; set; }

    /// <summary>
    /// 发布说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）
    /// </summary>
    public int? PostingStatus { get; set; }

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
// 创建JobPosting DTO
// ========================================

/// <summary>
/// 创建JobPosting DTO
/// </summary>
public class TaktJobPostingCreateDto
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
    /// 用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long StaffingRequisitionId { get; set; }

    /// <summary>
    /// 发布编码（租户+公司内唯一）
    /// </summary>
    [Required(ErrorMessage = "发布编码（租户+公司内唯一）不能为空")]
    public string PostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 职位标题
    /// </summary>
    [Required(ErrorMessage = "职位标题不能为空")]
    public string JobPostingTitle { get; set; } = string.Empty;

    /// <summary>
    /// 职位发布日期
    /// </summary>
    public DateTime PublishDate { get; set; }

    /// <summary>
    /// 招聘开放日期
    /// </summary>
    public DateTime OpenDate { get; set; }

    /// <summary>
    /// 招聘关闭日期
    /// </summary>
    public DateTime? CloseDate { get; set; }

    /// <summary>
    /// 发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）
    /// </summary>
    public int PublishChannel { get; set; } = 0;

    /// <summary>
    /// 发布说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）
    /// </summary>
    public int PostingStatus { get; set; } = 0;

    /// <summary>
    /// 正式录用（子表，级联保存）
    /// </summary>
    public List<TaktTalentHiringCreateDto>? TalentHirings { get; set; }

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
// 更新JobPosting DTO
// ========================================

/// <summary>
/// 更新JobPosting DTO
/// 继承 TaktJobPostingCreateDto，添加 JobPostingId 字段
/// </summary>
public class TaktJobPostingUpdateDto : TaktJobPostingCreateDto
{
    /// <summary>
    /// JobPostingID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long JobPostingId { get; set; }

    /// <summary>
    /// 正式录用（子表，级联保存）
    /// </summary>
    public new List<TaktTalentHiringUpdateDto>? TalentHirings { get; set; }

}

// ========================================
// JobPosting 状态 DTO
// ========================================

/// <summary>
/// JobPosting 状态更新 DTO
/// </summary>
public class TaktJobPostingStatusDto
{
    /// <summary>
    /// JobPostingID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long JobPostingId { get; set; }

    /// <summary>
    /// 发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）
    /// </summary>
    [Required(ErrorMessage = "发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）不能为空")]
    public int PostingStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// JobPosting 导入模板行 DTO
/// </summary>
public class TaktJobPostingTemplateDto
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
    /// 用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? StaffingRequisitionId { get; set; }

    /// <summary>
    /// 发布编码（租户+公司内唯一）
    /// </summary>
    public string? PostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 职位标题
    /// </summary>
    public string? JobPostingTitle { get; set; } = string.Empty;

    /// <summary>
    /// 职位发布日期
    /// </summary>
    public DateTime? PublishDate { get; set; }

    /// <summary>
    /// 招聘开放日期
    /// </summary>
    public DateTime? OpenDate { get; set; }

    /// <summary>
    /// 招聘关闭日期
    /// </summary>
    public DateTime? CloseDate { get; set; }

    /// <summary>
    /// 发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）
    /// </summary>
    public int? PublishChannel { get; set; }

    /// <summary>
    /// 发布说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）
    /// </summary>
    public int? PostingStatus { get; set; }

    /// <summary>
    /// 正式录用（子表，级联保存）
    /// </summary>
    public List<TaktTalentHiringCreateDto>? TalentHirings { get; set; }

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
/// JobPosting 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktJobPostingImportDto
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
    /// 用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? StaffingRequisitionId { get; set; }

    /// <summary>
    /// 发布编码（租户+公司内唯一）
    /// </summary>
    public string? PostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 职位标题
    /// </summary>
    public string? JobPostingTitle { get; set; } = string.Empty;

    /// <summary>
    /// 职位发布日期
    /// </summary>
    public DateTime? PublishDate { get; set; }

    /// <summary>
    /// 招聘开放日期
    /// </summary>
    public DateTime? OpenDate { get; set; }

    /// <summary>
    /// 招聘关闭日期
    /// </summary>
    public DateTime? CloseDate { get; set; }

    /// <summary>
    /// 发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）
    /// </summary>
    public int? PublishChannel { get; set; }

    /// <summary>
    /// 发布说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）
    /// </summary>
    public int? PostingStatus { get; set; }

    /// <summary>
    /// 正式录用（子表，级联保存）
    /// </summary>
    public List<TaktTalentHiringCreateDto>? TalentHirings { get; set; }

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
/// JobPosting 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktJobPostingExportDto
{
    /// <summary>
    /// JobPostingID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long JobPostingId { get; set; }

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
    /// 用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long StaffingRequisitionId { get; set; }

    /// <summary>
    /// 发布编码（租户+公司内唯一）
    /// </summary>
    public string PostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 职位标题
    /// </summary>
    public string JobPostingTitle { get; set; } = string.Empty;

    /// <summary>
    /// 职位发布日期
    /// </summary>
    public DateTime PublishDate { get; set; }

    /// <summary>
    /// 招聘开放日期
    /// </summary>
    public DateTime OpenDate { get; set; }

    /// <summary>
    /// 招聘关闭日期
    /// </summary>
    public DateTime? CloseDate { get; set; }

    /// <summary>
    /// 发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）
    /// </summary>
    public int PublishChannel { get; set; } = 0;

    /// <summary>
    /// 发布说明
    /// </summary>
    public string? Reason { get; set; } = string.Empty;

    /// <summary>
    /// 发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）
    /// </summary>
    public int PostingStatus { get; set; } = 0;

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
