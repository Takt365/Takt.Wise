// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Routine.HelpDesk
// 文件名称：TaktMailTicketTemporaryDtos.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：MailTicketTemporary 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMailTicketTemporary 生成，请按需审阅）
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
// MailTicketTemporary 响应 DTO
// ========================================

/// <summary>
/// 服务台邮件密码一次性链接实体
/// 对应前端 TaktMailTicketTemporaryDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMailTicketTemporaryDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MailTicketTemporaryID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketTemporaryId { get; set; }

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
    /// 令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）
    /// </summary>
    public string TokenLookup { get; set; } = string.Empty;

    /// <summary>
    /// 新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）
    /// </summary>
    public string CipherPassword { get; set; } = string.Empty;

    /// <summary>
    /// 取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）
    /// </summary>
    public DateTime? UsedAt { get; set; }

    /// <summary>
    /// 复制确认时间（显示页自动复制成功后写入；同时完全作废链接）
    /// </summary>
    public DateTime? CopiedAt { get; set; }

    /// <summary>
    /// 获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）
    /// </summary>
    public int RetrieveStatus { get; set; } = 0;

}

// ========================================
// MailTicketTemporary 查询 DTO
// ========================================

/// <summary>
/// MailTicketTemporary 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMailTicketTemporaryQueryDto : TaktPagedQuery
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
    /// 令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）
    /// </summary>
    public string? TokenLookup { get; set; } = string.Empty;

    /// <summary>
    /// 新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）
    /// </summary>
    public string? CipherPassword { get; set; } = string.Empty;

    /// <summary>
    /// 取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）（范围查询-开始）
    /// </summary>
    public DateTime? UsedAtStart { get; set; }

    /// <summary>
    /// 取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）（范围查询-结束）
    /// </summary>
    public DateTime? UsedAtEnd { get; set; }

    /// <summary>
    /// 复制确认时间（显示页自动复制成功后写入；同时完全作废链接）（范围查询-开始）
    /// </summary>
    public DateTime? CopiedAtStart { get; set; }

    /// <summary>
    /// 复制确认时间（显示页自动复制成功后写入；同时完全作废链接）（范围查询-结束）
    /// </summary>
    public DateTime? CopiedAtEnd { get; set; }

    /// <summary>
    /// 获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）
    /// </summary>
    public int? RetrieveStatus { get; set; }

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
// 创建MailTicketTemporary DTO
// ========================================

/// <summary>
/// 创建MailTicketTemporary DTO
/// </summary>
public class TaktMailTicketTemporaryCreateDto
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
    /// 令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）
    /// </summary>
    [Required(ErrorMessage = "令牌摘要不能为空")]
    public string TokenLookup { get; set; } = string.Empty;

    /// <summary>
    /// 新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）
    /// </summary>
    [Required(ErrorMessage = "密码密文不能为空")]
    public string CipherPassword { get; set; } = string.Empty;

    /// <summary>
    /// 取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）
    /// </summary>
    public DateTime? UsedAt { get; set; }

    /// <summary>
    /// 复制确认时间（显示页自动复制成功后写入；同时完全作废链接）
    /// </summary>
    public DateTime? CopiedAt { get; set; }

    /// <summary>
    /// 获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）
    /// </summary>
    public int RetrieveStatus { get; set; } = 0;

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
// 更新MailTicketTemporary DTO
// ========================================

/// <summary>
/// 更新MailTicketTemporary DTO
/// 继承 TaktMailTicketTemporaryCreateDto，添加 MailTicketTemporaryId 字段
/// </summary>
public class TaktMailTicketTemporaryUpdateDto : TaktMailTicketTemporaryCreateDto
{
    /// <summary>
    /// MailTicketTemporaryID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketTemporaryId { get; set; }

}

// ========================================
// MailTicketTemporary 状态 DTO
// ========================================

/// <summary>
/// MailTicketTemporary 状态更新 DTO
/// </summary>
public class TaktMailTicketTemporaryStatusDto
{
    /// <summary>
    /// MailTicketTemporaryID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketTemporaryId { get; set; }

    /// <summary>
    /// 获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）
    /// </summary>
    [Required(ErrorMessage = "获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）不能为空")]
    public int RetrieveStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MailTicketTemporary 导入模板行 DTO
/// </summary>
public class TaktMailTicketTemporaryTemplateDto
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
    /// 令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）
    /// </summary>
    public string? TokenLookup { get; set; } = string.Empty;

    /// <summary>
    /// 新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）
    /// </summary>
    public string? CipherPassword { get; set; } = string.Empty;

    /// <summary>
    /// 取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）
    /// </summary>
    public DateTime? UsedAt { get; set; }

    /// <summary>
    /// 复制确认时间（显示页自动复制成功后写入；同时完全作废链接）
    /// </summary>
    public DateTime? CopiedAt { get; set; }

    /// <summary>
    /// 获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）
    /// </summary>
    public int? RetrieveStatus { get; set; }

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
/// MailTicketTemporary 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMailTicketTemporaryImportDto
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
    /// 令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）
    /// </summary>
    public string? TokenLookup { get; set; } = string.Empty;

    /// <summary>
    /// 新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）
    /// </summary>
    public string? CipherPassword { get; set; } = string.Empty;

    /// <summary>
    /// 取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）
    /// </summary>
    public DateTime? UsedAt { get; set; }

    /// <summary>
    /// 复制确认时间（显示页自动复制成功后写入；同时完全作废链接）
    /// </summary>
    public DateTime? CopiedAt { get; set; }

    /// <summary>
    /// 获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）
    /// </summary>
    public int? RetrieveStatus { get; set; }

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
/// MailTicketTemporary 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMailTicketTemporaryExportDto
{
    /// <summary>
    /// MailTicketTemporaryID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MailTicketTemporaryId { get; set; }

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
    /// 令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）
    /// </summary>
    public string TokenLookup { get; set; } = string.Empty;

    /// <summary>
    /// 新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）
    /// </summary>
    public string CipherPassword { get; set; } = string.Empty;

    /// <summary>
    /// 取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）
    /// </summary>
    public DateTime? UsedAt { get; set; }

    /// <summary>
    /// 复制确认时间（显示页自动复制成功后写入；同时完全作废链接）
    /// </summary>
    public DateTime? CopiedAt { get; set; }

    /// <summary>
    /// 获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）
    /// </summary>
    public int RetrieveStatus { get; set; } = 0;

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
