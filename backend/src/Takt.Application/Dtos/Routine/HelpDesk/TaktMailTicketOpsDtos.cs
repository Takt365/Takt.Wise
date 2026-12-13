// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Routine.HelpDesk
// 文件名称：TaktMailTicketOpsDtos.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件工单扩展能力 DTO（手工维护；禁止 generate-dtos 覆盖）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Application.Dtos.Routine.HelpDesk;

// ========================================
// 一次性链接获取密码 DTO
// ========================================

/// <summary>
/// 凭一次性链接令牌获取邮件密码请求 DTO（匿名）
/// </summary>
public class TaktMailTicketRetrieveDto
{
    /// <summary>
    /// 链接令牌（64 位十六进制）
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// 租户编码（来自邮件链接参数；匿名请求据此定位数据）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司编码（来自邮件链接参数）
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱地址（身份验证：须与链接所属邮件账号一致，不一致不予获取、链接不失效）
    /// </summary>
    public string Email { get; set; } = string.Empty;
}

/// <summary>
/// 一次性链接获取邮件密码结果 DTO
/// </summary>
public class TaktMailTicketRetrieveResultDto
{
    /// <summary>
    /// 邮箱地址
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 新密码明文（仅本次返回，链接随即失效）
    /// </summary>
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// 确认已复制密码请求 DTO（匿名；用于将获取历史从失败更新为成功）
/// </summary>
public class TaktMailTicketCopyConfirmDto
{
    /// <summary>
    /// 链接令牌（64 位十六进制）
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// 租户编码（来自邮件链接参数）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司编码（来自邮件链接参数）
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;
}

// ========================================
// 密码策略与自动生成 DTO
// ========================================

/// <summary>
/// 邮件密码复杂度策略 DTO（来自 PasswordPolicy 配置，供前端按同一规则实时校验）
/// </summary>
public class TaktMailTicketPolicyDto
{
    /// <summary>
    /// 最小密码长度
    /// </summary>
    public int MinLength { get; set; }

    /// <summary>
    /// 最大密码长度
    /// </summary>
    public int MaxLength { get; set; }

    /// <summary>
    /// 是否要求包含数字
    /// </summary>
    public bool RequireDigit { get; set; }

    /// <summary>
    /// 是否要求包含小写字母
    /// </summary>
    public bool RequireLowercase { get; set; }

    /// <summary>
    /// 是否要求包含大写字母
    /// </summary>
    public bool RequireUppercase { get; set; }

    /// <summary>
    /// 是否要求包含特殊字符（非字母数字）
    /// </summary>
    public bool RequireSpecialCharacter { get; set; }

    /// <summary>
    /// 特殊字符最多个数（0 表示不限制）
    /// </summary>
    public int MaxSpecialCharacters { get; set; }

    /// <summary>
    /// 是否禁止连续 3 位及以上的字母/数字顺序或倒序序列（如 abc、CBA、123、321）
    /// </summary>
    public bool ForbidSequentialCharacters { get; set; }

    /// <summary>
    /// 最多重复字符数（同一字符连续出现上限；0 表示不限制）
    /// </summary>
    public int MaxRepeatedCharacters { get; set; }

    /// <summary>
    /// 最少相异字符数（0 表示不限制）
    /// </summary>
    public int MinDistinctCharacters { get; set; }

    /// <summary>
    /// 最少字母字符数（0 表示不限制）
    /// </summary>
    public int MinLetterCharacters { get; set; }

    /// <summary>
    /// 最少数字字符数（0 表示不限制）
    /// </summary>
    public int MinDigitCharacters { get; set; }

    /// <summary>
    /// 不允许使用的字符（空表示不限制）
    /// </summary>
    public string ForbiddenCharacters { get; set; } = string.Empty;

    /// <summary>
    /// 必需的字符（空表示不限制）
    /// </summary>
    public string RequiredCharacters { get; set; } = string.Empty;

    /// <summary>
    /// 限制为字符（密码只能由这些字符组成；空表示不限制）
    /// </summary>
    public string AllowedCharacters { get; set; } = string.Empty;

    /// <summary>
    /// 以字符开头（空表示不限制）
    /// </summary>
    public string MustStartWith { get; set; } = string.Empty;

    /// <summary>
    /// 四类字符（大写、小写、数字、特殊）至少包含几类（0 表示不限制）
    /// </summary>
    public int MinCategoryCount { get; set; }

    /// <summary>
    /// 是否禁用用户名（邮箱账号部分）
    /// </summary>
    public bool ForbidUserName { get; set; }

    /// <summary>
    /// 是否禁用用户标识（完整邮箱地址）
    /// </summary>
    public bool ForbidUserId { get; set; }

    /// <summary>
    /// 是否在字典中禁用（常见弱口令及自定义术语）
    /// </summary>
    public bool ForbidInDictionary { get; set; }
}

/// <summary>
/// 密码强度检查请求 DTO
/// </summary>
public class TaktMailTicketCheckDto
{
    /// <summary>
    /// 待检查的明文密码
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱地址（用于禁用用户名/用户标识检查）
    /// </summary>
    public string? Email { get; set; }
}

/// <summary>
/// 密码强度检查结果 DTO
/// </summary>
public class TaktMailTicketCheckResultDto
{
    /// <summary>
    /// 违反的规则码列表（空表示满足全部规则）
    /// </summary>
    public List<string> Violations { get; set; } = new();
}

/// <summary>
/// 按密码规则自动生成的密码结果 DTO
/// </summary>
public class TaktMailTicketGenerateResultDto
{
    /// <summary>
    /// 生成的明文密码（仅本次返回，不落库）
    /// </summary>
    public string Password { get; set; } = string.Empty;
}

// ========================================
// 重置全部邮件密码结果 DTO
// ========================================

/// <summary>
/// 重置全部邮件密码请求 DTO
/// </summary>
public class TaktMailTicketResetDto
{
    /// <summary>
    /// 新密码生效时间（须晚于当前时间；邮件内提示「请在该时间起使用新密码登录」）
    /// </summary>
    public DateTime EffectiveAt { get; set; }
}

/// <summary>
/// 重置全部邮件密码结果 DTO
/// </summary>
public class TaktMailTicketResetResultDto
{
    /// <summary>
    /// 本次处理的邮件账号总数
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 密码已更新并成功发送邮件的数量
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// 失败数量（邮件发送失败的账号密码不变更）
    /// </summary>
    public int FailCount { get; set; }

    /// <summary>
    /// 失败明细（邮箱地址 + 原因）
    /// </summary>
    public List<string> Errors { get; set; } = new();

    /// <summary>
    /// 重置清单 Excel 文件名（含时间戳；无账号可处理时为空）
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// 重置清单 Excel 内容（JSON 为 Base64；清单不含密码，仅含处理结果）
    /// </summary>
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
}

/// <summary>
/// 重置全部邮件密码清单行 DTO（凭证记录；Excel 列顺序即属性声明顺序，表头取各属性 XML 摘要，须保持简短）
/// </summary>
public class TaktMailTicketResetItemDto
{
    /// <summary>
    /// 工厂代码
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门
    /// </summary>
    public string DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 人员
    /// </summary>
    public string EmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// 岗位
    /// </summary>
    public string PostName { get; set; } = string.Empty;

    /// <summary>
    /// 邮件
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 生效时间
    /// </summary>
    public DateTime EffectiveAt { get; set; }

    /// <summary>
    /// 处理结果
    /// </summary>
    public string ResultText { get; set; } = string.Empty;

    /// <summary>
    /// 失败原因
    /// </summary>
    public string FailReason { get; set; } = string.Empty;

    /// <summary>
    /// 处理时间
    /// </summary>
    public DateTime ProcessedAt { get; set; }
}
