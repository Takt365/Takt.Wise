// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Helpers
// 文件名称：TaktPasswordGeneratorHelper.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：按 PasswordPolicy 生成随机密码（密码到期自动更新、找回密码、邮件密码生成使用）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Security.Cryptography;
using Takt.Shared.Options;

namespace Takt.Shared.Helpers;

/// <summary>
/// 随机密码生成工具（无状态；每次调用结果随机，使用加密安全随机数）
/// </summary>
public static class TaktPasswordGeneratorHelper
{
    /// <summary>
    /// 自动生成密码的默认长度（策略 MinLength 更大时取策略值，且不超过 MaxLength）
    /// </summary>
    public const int DefaultLength = 12;

    // 去掉易混淆字符（0/O、1/l/I）
    private const string Digits = "23456789";
    private const string Lowers = "abcdefghijkmnopqrstuvwxyz";
    private const string Uppers = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Specials = "!@#$%^&*-_=+";

    /// <summary>
    /// 生成满足密码策略的随机密码：同时满足长度、四类字符、重复/相异/字母/数字字符数、禁用/必需/限制/开头字符、
    /// 连续序列、特殊字符上限及字典禁用；相邻位避开重复与连续字符
    /// </summary>
    /// <param name="options">密码策略配置</param>
    /// <param name="user">账号上下文（用于避开用户名/用户标识；为空不处理）</param>
    /// <returns>明文随机密码</returns>
    /// <exception cref="ArgumentNullException">options 为 null</exception>
    /// <exception cref="InvalidOperationException">多次生成仍不满足策略</exception>
    public static string Generate(TaktPasswordPolicyOptions options, TaktPasswordUserContext? user = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        var prefix = options.MustStartWith ?? string.Empty;
        var required = options.RequiredCharacters ?? string.Empty;
        var length = Math.Min(Math.Min(TaktPasswordPolicyHelper.DefaultMaxLength, Math.Max(options.MinLength, options.MaxLength)), Math.Max(DefaultLength, options.MinLength));
        length = Math.Max(length, prefix.Length + required.Length + 4);
        var maxSpecial = options.MaxSpecialCharacters > 0 ? options.MaxSpecialCharacters : Math.Max(2, length / 4);
        // 字符集按「限制为字符 / 不允许使用的字符」过滤
        string[] sets = [Filter(Digits, options), Filter(Lowers, options), Filter(Uppers, options), Filter(Specials, options)];
        var candidates = new List<int>(4);
        for (var attempt = 0; attempt < 300; attempt++)
        {
            var chars = new char[length];
            for (var i = 0; i < prefix.Length; i++)
            {
                chars[i] = prefix[i];
            }

            var specialCount = chars.Take(prefix.Length).Count(c => !char.IsAsciiLetterOrDigit(c));
            for (var i = prefix.Length; i < length; i++)
            {
                candidates.Clear();
                for (var c = 0; c < 4; c++)
                {
                    if (sets[c].Length == 0 || (c == 3 && specialCount >= maxSpecial))
                    {
                        continue;
                    }

                    candidates.Add(c);
                }

                if (candidates.Count == 0)
                {
                    throw new InvalidOperationException("密码策略的字符限制导致无可用字符，无法生成随机密码");
                }

                var chosen = candidates[RandomNumberGenerator.GetInt32(candidates.Count)];
                if (chosen == 3)
                {
                    specialCount++;
                }

                var previousChar = i > 0 ? chars[i - 1] : '\0';
                var pool = options.ForbidSequentialCharacters && i > 0
                    ? sets[chosen].Where(ch => !TaktPasswordPolicyHelper.IsRepeatedOrSequential(previousChar, ch)).ToArray()
                    : sets[chosen].ToArray();
                if (pool.Length == 0)
                {
                    pool = sets[chosen].ToArray();
                }

                chars[i] = pool[RandomNumberGenerator.GetInt32(pool.Length)];
            }

            // 必需字符：随机落在非前缀位置
            foreach (var ch in required)
            {
                chars[prefix.Length + RandomNumberGenerator.GetInt32(length - prefix.Length)] = ch;
            }

            var password = new string(chars);
            if (TaktPasswordPolicyHelper.Check(password, options, user).Count == 0)
            {
                return password;
            }
        }

        throw new InvalidOperationException("无法生成满足密码策略的随机密码");
    }

    /// <summary>
    /// 按策略「限制为字符」与「不允许使用的字符」过滤字符集
    /// </summary>
    /// <param name="set">字符集</param>
    /// <param name="options">密码策略配置</param>
    /// <returns>过滤后的字符集</returns>
    private static string Filter(string set, TaktPasswordPolicyOptions options)
    {
        var allowed = options.AllowedCharacters ?? string.Empty;
        var forbidden = options.ForbiddenCharacters ?? string.Empty;
        return new string(set.Where(c => (allowed.Length == 0 || allowed.Contains(c)) && !forbidden.Contains(c)).ToArray());
    }
}
