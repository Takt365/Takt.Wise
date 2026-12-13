// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Helpers
// 文件名称：TaktPasswordPolicyHelper.cs
// 创建时间：2026-07-07
// 创建人：Takt365(Cursor AI)
// 功能描述：密码策略校验（读取 PasswordPolicy 配置；密码强度规则：长度、重复/相异/字母/数字字符数、禁用/必需/限制/开头字符、用户名/用户标识禁用、字典禁用、四类取三、连续序列）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Shared.Options;

namespace Takt.Shared.Helpers;

/// <summary>
/// 密码策略校验工具（无状态）
/// </summary>
public static class TaktPasswordPolicyHelper
{
    /// <summary>
    /// 明文密码最大长度上限（与登录传输解密后一致；配置 MaxLength 不得超过该值）
    /// </summary>
    public const int DefaultMaxLength = 128;

    /// <summary>
    /// 用户名/用户标识参与「密码不得包含」检查的最小长度（过短的值误报率高，忽略）
    /// </summary>
    private const int MinAccountTokenLength = 3;

    /// <summary>
    /// 字典术语参与匹配的最小长度
    /// </summary>
    private const int MinDictionaryWordLength = 4;

    /// <summary>
    /// 内置常见弱口令字典（小写；密码归一化后包含任一术语即视为弱口令）
    /// </summary>
    private static readonly string[] BuiltInDictionaryWords =
    [
        "password", "passwd", "passw0rd", "qwerty", "qwertyuiop", "asdfgh", "zxcvbn", "admin", "administrator",
        "welcome", "letmein", "iloveyou", "monkey", "dragon", "football", "baseball", "master", "secret",
        "changeme", "default", "guest", "takt", "teac", "abc123", "abcd1234", "123456", "654321", "000000",
        "111111", "1q2w3e", "1qaz2wsx", "zaq12wsx", "qazwsx"
    ];

    /// <summary>
    /// 校验明文密码是否满足策略
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="options">密码策略配置</param>
    /// <param name="i18nKey">失败时返回的翻译键</param>
    /// <param name="user">账号上下文（用于禁用用户名/用户标识；为空不检查）</param>
    /// <returns>满足策略为 true</returns>
    public static bool TryValidate(string? password, TaktPasswordPolicyOptions options, out string i18nKey, TaktPasswordUserContext? user = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        var violations = Check(password, options, user);
        if (violations.Count == 0)
        {
            i18nKey = TaktValidationI18nKeys.ValidationPasswordWeak;
            return true;
        }

        i18nKey = violations[0] == "required" ? TaktValidationI18nKeys.Required : TaktValidationI18nKeys.ValidationPasswordWeak;
        return false;
    }

    /// <summary>
    /// 逐条检查密码强度规则，返回所有违反的规则码（空列表表示满足策略）
    /// 规则码：required、minLength、maxLength、maxRepeated、minDistinct、minLetters、minDigits、forbiddenChars、requiredChars、
    /// allowedChars、startsWith、digit、lowercase、uppercase、special、categories、maxSpecial、sequential、userName、userId、dictionary
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="options">密码策略配置</param>
    /// <param name="user">账号上下文（用于禁用用户名/用户标识；为空不检查）</param>
    /// <returns>违反的规则码列表</returns>
    public static IReadOnlyList<string> Check(string? password, TaktPasswordPolicyOptions options, TaktPasswordUserContext? user = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        var violations = new List<string>();
        if (string.IsNullOrWhiteSpace(password))
        {
            violations.Add("required");
            return violations;
        }

        if (password.Length < Math.Max(6, options.MinLength))
        {
            violations.Add("minLength");
        }

        if (password.Length > Math.Min(DefaultMaxLength, Math.Max(options.MaxLength, options.MinLength)))
        {
            violations.Add("maxLength");
        }

        var letters = password.Count(char.IsAsciiLetter);
        var digits = password.Count(char.IsAsciiDigit);
        var lowers = password.Count(char.IsAsciiLetterLower);
        var uppers = password.Count(char.IsAsciiLetterUpper);
        var specials = password.Length - letters - digits;
        if (options.MaxRepeatedCharacters > 0 && MaxRepeatRun(password) > options.MaxRepeatedCharacters)
        {
            violations.Add("maxRepeated");
        }

        if (options.MinDistinctCharacters > 0 && password.Distinct().Count() < options.MinDistinctCharacters)
        {
            violations.Add("minDistinct");
        }

        if (options.MinLetterCharacters > 0 && letters < options.MinLetterCharacters)
        {
            violations.Add("minLetters");
        }

        if (options.MinDigitCharacters > 0 && digits < options.MinDigitCharacters)
        {
            violations.Add("minDigits");
        }

        if (!string.IsNullOrEmpty(options.ForbiddenCharacters) && password.IndexOfAny(options.ForbiddenCharacters.ToCharArray()) >= 0)
        {
            violations.Add("forbiddenChars");
        }

        if (!string.IsNullOrEmpty(options.RequiredCharacters) && options.RequiredCharacters.Any(c => !password.Contains(c)))
        {
            violations.Add("requiredChars");
        }

        if (!string.IsNullOrEmpty(options.AllowedCharacters) && password.Any(c => !options.AllowedCharacters.Contains(c)))
        {
            violations.Add("allowedChars");
        }

        if (!string.IsNullOrEmpty(options.MustStartWith) && !password.StartsWith(options.MustStartWith, StringComparison.Ordinal))
        {
            violations.Add("startsWith");
        }

        if (options.RequireDigit && digits == 0)
        {
            violations.Add("digit");
        }

        if (options.RequireLowercase && lowers == 0)
        {
            violations.Add("lowercase");
        }

        if (options.RequireUppercase && uppers == 0)
        {
            violations.Add("uppercase");
        }

        if (options.RequireSpecialCharacter && specials == 0)
        {
            violations.Add("special");
        }

        var categories = (lowers > 0 ? 1 : 0) + (uppers > 0 ? 1 : 0) + (digits > 0 ? 1 : 0) + (specials > 0 ? 1 : 0);
        if (options.MinCategoryCount > 0 && categories < Math.Min(4, options.MinCategoryCount))
        {
            violations.Add("categories");
        }

        if (options.MaxSpecialCharacters > 0 && specials > options.MaxSpecialCharacters)
        {
            violations.Add("maxSpecial");
        }

        if (options.ForbidSequentialCharacters && HasSequentialRun(password))
        {
            violations.Add("sequential");
        }

        if (user != null)
        {
            if (ContainsAccountToken(password, user.UserName, options.ForbidUserName, options.ForbidUserNameIgnoreCase))
            {
                violations.Add("userName");
            }

            if (ContainsAccountToken(password, user.UserId, options.ForbidUserId, options.ForbidUserIdIgnoreCase))
            {
                violations.Add("userId");
            }
        }

        if (options.ForbidInDictionary && ContainsDictionaryWord(password, options.DictionaryWords))
        {
            violations.Add("dictionary");
        }

        return violations;
    }

    /// <summary>
    /// 判断相邻两个字符是否「重复或连续」：同为字母（忽略大小写）或同为数字，且码值相差不超过 1（如 aa、Aa、AB、ba、11、12、21）；
    /// 供密码生成器逐位避让，比校验规则（连续 3 位序列、重复上限）更严格
    /// </summary>
    /// <param name="a">前一个字符</param>
    /// <param name="b">后一个字符</param>
    /// <returns>重复或连续为 true</returns>
    public static bool IsRepeatedOrSequential(char a, char b)
    {
        var sameLetter = char.IsAsciiLetter(a) && char.IsAsciiLetter(b);
        var sameDigit = char.IsAsciiDigit(a) && char.IsAsciiDigit(b);
        if (!sameLetter && !sameDigit)
        {
            return false;
        }

        return Math.Abs(char.ToLowerInvariant(a) - char.ToLowerInvariant(b)) <= 1;
    }

    /// <summary>
    /// 计算同一字符连续出现的最大次数（区分大小写）
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <returns>最大连续重复次数</returns>
    private static int MaxRepeatRun(string password)
    {
        var max = 1;
        var run = 1;
        for (var i = 1; i < password.Length; i++)
        {
            run = password[i] == password[i - 1] ? run + 1 : 1;
            max = Math.Max(max, run);
        }

        return max;
    }

    /// <summary>
    /// 判断是否存在连续 3 位及以上的字母/数字顺序或倒序序列（abc、CBA、123、321，字母忽略大小写）
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <returns>存在为 true</returns>
    private static bool HasSequentialRun(string password)
    {
        for (var i = 2; i < password.Length; i++)
        {
            var a = char.ToLowerInvariant(password[i - 2]);
            var b = char.ToLowerInvariant(password[i - 1]);
            var c = char.ToLowerInvariant(password[i]);
            var sameKind = (char.IsAsciiLetter(a) && char.IsAsciiLetter(b) && char.IsAsciiLetter(c))
                || (char.IsAsciiDigit(a) && char.IsAsciiDigit(b) && char.IsAsciiDigit(c));
            if (sameKind && ((b - a == 1 && c - b == 1) || (a - b == 1 && b - c == 1)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 判断密码是否包含账号信息（用户名/用户标识）
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="token">用户名或用户标识</param>
    /// <param name="caseSensitive">是否启用区分大小写比较</param>
    /// <param name="ignoreCase">是否启用不区分大小写比较</param>
    /// <returns>包含为 true</returns>
    private static bool ContainsAccountToken(string password, string? token, bool caseSensitive, bool ignoreCase)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Trim().Length < MinAccountTokenLength || (!caseSensitive && !ignoreCase))
        {
            return false;
        }

        var value = token.Trim();
        if (ignoreCase)
        {
            return password.Contains(value, StringComparison.OrdinalIgnoreCase);
        }

        return password.Contains(value, StringComparison.Ordinal);
    }

    /// <summary>
    /// 判断密码（小写并做常见字符替换后）是否包含字典术语（内置常见弱口令 + 自定义术语）
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="customWords">自定义字典术语</param>
    /// <returns>包含为 true</returns>
    private static bool ContainsDictionaryWord(string password, IEnumerable<string>? customWords)
    {
        var lower = password.ToLowerInvariant();
        var normalized = NormalizeLeet(lower);
        var words = customWords == null ? BuiltInDictionaryWords : BuiltInDictionaryWords.Concat(customWords);
        foreach (var raw in words)
        {
            var word = raw?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(word) || word.Length < MinDictionaryWordLength)
            {
                continue;
            }

            if (lower.Contains(word, StringComparison.Ordinal) || normalized.Contains(word, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 常见字符替换还原（0→o、1→i、3→e、4→a、5→s、7→t、@→a、$→s、!→i），用于识别 p@ssw0rd 一类变形弱口令
    /// </summary>
    /// <param name="lower">小写密码</param>
    /// <returns>还原后的字符串</returns>
    private static string NormalizeLeet(string lower)
    {
        return string.Create(lower.Length, lower, static (span, src) =>
        {
            for (var i = 0; i < src.Length; i++)
            {
                span[i] = src[i] switch
                {
                    '0' => 'o',
                    '1' => 'i',
                    '3' => 'e',
                    '4' => 'a',
                    '5' => 's',
                    '7' => 't',
                    '@' => 'a',
                    '$' => 's',
                    '!' => 'i',
                    _ => src[i],
                };
            }
        });
    }
}
