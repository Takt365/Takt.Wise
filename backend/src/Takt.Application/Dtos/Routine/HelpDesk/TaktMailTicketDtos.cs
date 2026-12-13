// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Routine.HelpDesk
// 文件名称：TaktMailTicketDtos.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Auto Generated)
// 功能描述：MailTicket 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMailTicket 生成，请按需审阅）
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
// MailTicket 响应 DTO
// ========================================

/// <summary>
/// 服务台邮件密码实体
/// 对应前端 TaktMailTicketDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMailTicketDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MailTicketID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketId { get; set; }

    /// <summary>
    /// 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
    /// </summary>
    public string EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 密码过期天数（0=永不过期；默认 180 天）
    /// </summary>
    public int EmailExpireDays { get; set; } = 180;

    /// <summary>
    /// 密码生效时间（新密码开始使用的时间；每次设置或修改密码时写入，手工新增/修改/导入为当前时间，批量重置为所选生效时间；密码到期日=本时间+EmailExpireDays）
    /// </summary>
    public DateTime? EmailEffectiveAt { get; set; }

}

// ========================================
// MailTicket 查询 DTO
// ========================================

/// <summary>
/// MailTicket 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMailTicketQueryDto : TaktPagedQuery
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
    /// 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
    /// </summary>
    public string? EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 密码过期天数（0=永不过期；默认 180 天）
    /// </summary>
    public int? EmailExpireDays { get; set; }

    /// <summary>
    /// 密码生效时间（范围查询-开始）
    /// </summary>
    public DateTime? EmailEffectiveAtStart { get; set; }

    /// <summary>
    /// 密码生效时间（范围查询-结束）
    /// </summary>
    public DateTime? EmailEffectiveAtEnd { get; set; }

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
// 创建MailTicket DTO
// ========================================

/// <summary>
/// 创建MailTicket DTO
/// </summary>
public class TaktMailTicketCreateDto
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
    /// 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
    /// </summary>
    [Required(ErrorMessage = "邮箱地址不能为空")]
    public string EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱密码明文（可手工输入或由生成接口按密码规则生成；服务层按 PasswordPolicy 校验复杂度后哈希入库，响应不返回。新增必填，更新时留空表示不修改密码）
    /// </summary>
    public string EmailPassword { get; set; } = string.Empty;

    /// <summary>
    /// 密码过期天数（0=永不过期；默认 180 天）
    /// </summary>
    public int EmailExpireDays { get; set; } = 180;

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
// 更新MailTicket DTO
// ========================================

/// <summary>
/// 更新MailTicket DTO
/// 继承 TaktMailTicketCreateDto，添加 MailTicketId 字段
/// </summary>
public class TaktMailTicketUpdateDto : TaktMailTicketCreateDto
{
    /// <summary>
    /// MailTicketID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketId { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MailTicket 导入模板行 DTO
/// </summary>
public class TaktMailTicketTemplateDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
    /// </summary>
    public string? EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱密码明文（导入时按 PasswordPolicy 校验复杂度，服务层哈希入库；不落明文）
    /// </summary>
    public string? EmailPassword { get; set; } = string.Empty;

    /// <summary>
    /// 密码过期天数（0=永不过期；默认 180 天）
    /// </summary>
    public int? EmailExpireDays { get; set; }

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
/// MailTicket 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMailTicketImportDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
    /// </summary>
    public string? EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱密码明文（导入时按 PasswordPolicy 校验复杂度，服务层哈希入库；不落明文）
    /// </summary>
    public string? EmailPassword { get; set; } = string.Empty;

    /// <summary>
    /// 密码过期天数（0=永不过期；默认 180 天）
    /// </summary>
    public int? EmailExpireDays { get; set; }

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
/// MailTicket 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMailTicketExportDto
{
    /// <summary>
    /// MailTicketID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketId { get; set; }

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
    /// 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
    /// </summary>
    public string EmailAddr { get; set; } = string.Empty;

    /// <summary>
    /// 密码过期天数（0=永不过期；默认 180 天）
    /// </summary>
    public int EmailExpireDays { get; set; } = 180;

    /// <summary>
    /// 密码生效时间（新密码开始使用的时间；每次设置或修改密码时写入，手工新增/修改/导入为当前时间，批量重置为所选生效时间；密码到期日=本时间+EmailExpireDays）
    /// </summary>
    public DateTime? EmailEffectiveAt { get; set; }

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

