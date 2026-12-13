// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Options
// 文件名称：TaktPasswordPolicyOptions.cs
// 创建时间：2025-01-20
// 创建人：Takt365(Cursor AI)
// 功能描述：密码策略配置选项（密码强度规则：长度、重复/相异/字母/数字字符数、禁用/必需/限制/开头字符、用户名/用户标识禁用、字典禁用、四类取三）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Shared.Options;

/// <summary>
/// 密码策略配置选项
/// </summary>
public class TaktPasswordPolicyOptions
{
    public const string SectionName = "PasswordPolicy";

    /// <summary>
    /// 默认密码（用于初始化用户账号）
    /// </summary>
    public string DefaultPassword { get; set; } = string.Empty;

    /// <summary>
    /// 最小长度：密码至少包含的字符数
    /// </summary>
    public int MinLength { get; set; } = 8;

    /// <summary>
    /// 最大长度：密码最多包含的字符数
    /// </summary>
    public int MaxLength { get; set; } = 20;

    /// <summary>
    /// 最多重复字符数：同一字符连续出现的最大次数（如 2 表示不允许 PPP）；0 表示不限制
    /// </summary>
    public int MaxRepeatedCharacters { get; set; } = 2;

    /// <summary>
    /// 最少相异字符数：密码至少包含的不同字符个数；0 表示不限制
    /// </summary>
    public int MinDistinctCharacters { get; set; } = 6;

    /// <summary>
    /// 最少字母字符数；0 表示不限制
    /// </summary>
    public int MinLetterCharacters { get; set; } = 4;

    /// <summary>
    /// 最少数字字符数；0 表示不限制
    /// </summary>
    public int MinDigitCharacters { get; set; } = 2;

    /// <summary>
    /// 不允许使用的字符（直接连写，不加分隔符，如 _-|{}&amp;*）；空表示不限制
    /// </summary>
    public string ForbiddenCharacters { get; set; } = string.Empty;

    /// <summary>
    /// 必需的字符（密码须包含其中每一个字符，直接连写，如 abc）；空表示不限制
    /// </summary>
    public string RequiredCharacters { get; set; } = string.Empty;

    /// <summary>
    /// 限制为字符（密码只能由这些字符组成，直接连写）；空表示不限制
    /// </summary>
    public string AllowedCharacters { get; set; } = string.Empty;

    /// <summary>
    /// 以字符开头（密码必须以该字符序列开头）；空表示不限制
    /// </summary>
    public string MustStartWith { get; set; } = string.Empty;

    /// <summary>
    /// 是否要求包含数字
    /// </summary>
    public bool RequireDigit { get; set; } = true;

    /// <summary>
    /// 是否要求包含小写字母
    /// </summary>
    public bool RequireLowercase { get; set; } = true;

    /// <summary>
    /// 是否要求包含大写字母
    /// </summary>
    public bool RequireUppercase { get; set; } = true;

    /// <summary>
    /// 是否要求包含特殊字符
    /// </summary>
    public bool RequireSpecialCharacter { get; set; } = true;

    /// <summary>
    /// 密码必须包含大写、小写、数字、特殊字符四类中的至少几类（兼容 Microsoft AD「四类取三」规则）；0 表示不限制
    /// </summary>
    public int MinCategoryCount { get; set; } = 3;

    /// <summary>
    /// 密码中特殊字符（非字母数字）最多个数；0 表示不限制
    /// </summary>
    public int MaxSpecialCharacters { get; set; } = 2;

    /// <summary>
    /// 是否禁止连续 3 位及以上的字母/数字顺序或倒序序列（如 abc、CBA、123、321）
    /// </summary>
    public bool ForbidSequentialCharacters { get; set; } = true;

    /// <summary>
    /// 禁用用户名（区分大小写）：密码不得包含用户名
    /// </summary>
    public bool ForbidUserName { get; set; } = false;

    /// <summary>
    /// 禁用用户名（不区分大小写）：密码不得包含用户名的任何大小写变体
    /// </summary>
    public bool ForbidUserNameIgnoreCase { get; set; } = true;

    /// <summary>
    /// 禁用用户标识（区分大小写）：密码不得包含用户标识（如邮箱地址）
    /// </summary>
    public bool ForbidUserId { get; set; } = false;

    /// <summary>
    /// 禁用用户标识（不区分大小写）：密码不得包含用户标识的任何大小写变体
    /// </summary>
    public bool ForbidUserIdIgnoreCase { get; set; } = true;

    /// <summary>
    /// 在字典中禁用：密码（忽略大小写及 p@ssw0rd 一类常见字符替换）包含字典术语时拒绝；字典为内置常见弱口令加 DictionaryWords
    /// </summary>
    public bool ForbidInDictionary { get; set; } = true;

    /// <summary>
    /// 自定义字典术语（附加到内置常见弱口令字典；术语不区分大小写）
    /// </summary>
    public string[] DictionaryWords { get; set; } = [];

    /// <summary>
    /// 禁止重复使用相同密码的月数（同一用户该时间窗内设置过的密码不可再次使用；0 表示不限制）
    /// </summary>
    public int ReuseForbiddenMonths { get; set; } = 3;

    /// <summary>
    /// 用户本人修改密码的限制月数（该时间窗内只能本人修改一次；管理员重置、到期自动更新、找回密码不计入；0 表示不限制）
    /// </summary>
    public int SelfChangeLimitMonths { get; set; } = 1;

    /// <summary>
    /// 登录密码 RSA 传输加密（前端密文 → 后端解密 → PBKDF2 验密）
    /// </summary>
    public TaktPasswordTransportOptions Transport { get; set; } = new();

    /// <summary>
    /// 邮件密码（服务台邮箱账号密码）的固定长度；其余规则沿用本策略
    /// </summary>
    public int MailPasswordLength { get; set; } = 8;

    /// <summary>
    /// 复制本策略并将长度限定为指定范围（用于邮件密码等长度固定的场景；其余规则不变）
    /// </summary>
    /// <param name="minLength">最小长度</param>
    /// <param name="maxLength">最大长度</param>
    /// <returns>新的策略实例</returns>
    public TaktPasswordPolicyOptions WithLength(int minLength, int maxLength)
    {
        var copy = (TaktPasswordPolicyOptions)MemberwiseClone();
        copy.MinLength = minLength;
        copy.MaxLength = maxLength;
        return copy;
    }

    /// <summary>
    /// 验证配置是否有效
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(DefaultPassword))
        {
            throw new InvalidOperationException($"{SectionName}:DefaultPassword 未配置");
        }

        if (MinLength < 6)
        {
            throw new InvalidOperationException($"{SectionName}:MinLength 至少为 6 位");
        }

        if (MaxLength < MinLength)
        {
            throw new InvalidOperationException($"{SectionName}:MaxLength 不得小于 MinLength");
        }

        Transport.Validate();
    }
}
