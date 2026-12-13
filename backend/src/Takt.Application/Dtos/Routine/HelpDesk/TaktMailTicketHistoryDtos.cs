// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Routine.HelpDesk
// 文件名称：TaktMailTicketHistoryDtos.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：MailTicketHistory 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMailTicketHistory 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Routine.HelpDesk;

// ========================================
// MailTicketHistory 响应 DTO
// ========================================

/// <summary>
/// 服务台邮件密码历史实体
/// 对应前端 TaktMailTicketHistoryDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMailTicketHistoryDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MailTicketHistoryID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketHistoryId { get; set; }

    /// <summary>
    /// 邮件工单ID（关联 TaktMailTicket）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketId { get; set; }

    /// <summary>
    /// 邮件工单名称（填充字段）
    /// </summary>
    public string? MailTicketName { get; set; }

    /// <summary>
    /// 邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）
    /// </summary>
    public string EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）
    /// </summary>
    public string EmailPasswordHash { get; set; } = string.Empty;

}

// ========================================
// MailTicketHistory 查询 DTO
// ========================================

/// <summary>
/// MailTicketHistory 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMailTicketHistoryQueryDto : TaktPagedQuery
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
    /// 邮件工单ID（关联 TaktMailTicket）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MailTicketId { get; set; }

    /// <summary>
    /// 邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）
    /// </summary>
    public string? EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）
    /// </summary>
    public string? EmailPasswordHash { get; set; } = string.Empty;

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
// 创建MailTicketHistory DTO
// ========================================

/// <summary>
/// 创建MailTicketHistory DTO
/// </summary>
public class TaktMailTicketHistoryCreateDto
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
    /// 邮件工单ID（关联 TaktMailTicket）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketId { get; set; }

    /// <summary>
    /// 邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）
    /// </summary>
    [Required(ErrorMessage = "邮件地址不能为空")]
    public string EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）
    /// </summary>
    public string EmailPasswordHash { get; set; } = string.Empty;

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
// 更新MailTicketHistory DTO
// ========================================

/// <summary>
/// 更新MailTicketHistory DTO
/// 继承 TaktMailTicketHistoryCreateDto，添加 MailTicketHistoryId 字段
/// </summary>
public class TaktMailTicketHistoryUpdateDto : TaktMailTicketHistoryCreateDto
{
    /// <summary>
    /// MailTicketHistoryID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketHistoryId { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MailTicketHistory 导入模板行 DTO
/// </summary>
public class TaktMailTicketHistoryTemplateDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 邮件工单ID（关联 TaktMailTicket）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MailTicketId { get; set; }

    /// <summary>
    /// 邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）
    /// </summary>
    public string? EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）
    /// </summary>
    public string? EmailPasswordHash { get; set; } = string.Empty;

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
/// MailTicketHistory 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMailTicketHistoryImportDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 邮件工单ID（关联 TaktMailTicket）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MailTicketId { get; set; }

    /// <summary>
    /// 邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）
    /// </summary>
    public string? EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）
    /// </summary>
    public string? EmailPasswordHash { get; set; } = string.Empty;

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
/// MailTicketHistory 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMailTicketHistoryExportDto
{
    /// <summary>
    /// MailTicketHistoryID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketHistoryId { get; set; }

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
    /// 邮件工单ID（关联 TaktMailTicket）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketId { get; set; }

    /// <summary>
    /// 邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）
    /// </summary>
    public string EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）
    /// </summary>
    public string EmailPasswordHash { get; set; } = string.Empty;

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
