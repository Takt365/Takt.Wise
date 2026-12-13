// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Helpers
// 文件名称：TaktTemporarySecretHelper.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：临时链接密钥工具：生成高熵令牌，并以令牌派生密钥对密码做 AES-256-GCM 加解密；库内只存令牌摘要与密文，无服务端密钥
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Security.Cryptography;
using System.Text;

namespace Takt.Shared.Helpers;

/// <summary>
/// 临时链接密钥工具类（纯静态、无状态）
/// 令牌仅出现在邮件链接中；库内存「令牌摘要」用于查找、「以令牌派生密钥加密的密文」用于一次性取回，仅凭库内数据无法还原明文
/// </summary>
public static class TaktTemporarySecretHelper
{
    /// <summary>令牌字节数（256 位）</summary>
    private const int TokenByteLength = 32;

    /// <summary>AES-GCM nonce 字节数</summary>
    private const int NonceByteLength = 12;

    /// <summary>AES-GCM 认证标签字节数</summary>
    private const int TagByteLength = 16;

    /// <summary>
    /// 生成高熵随机令牌
    /// </summary>
    /// <returns>64 位小写十六进制令牌</returns>
    public static string GenerateToken()
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(TokenByteLength)).ToLowerInvariant();
    }

    /// <summary>
    /// 计算令牌查找摘要（与加密密钥派生域隔离）
    /// </summary>
    /// <param name="token">令牌</param>
    /// <returns>64 位小写十六进制摘要</returns>
    /// <exception cref="ArgumentException">token 为空</exception>
    public static string ComputeLookup(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes("lookup:" + token));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    /// <summary>
    /// 以令牌派生密钥加密明文
    /// </summary>
    /// <param name="plainText">明文</param>
    /// <param name="token">令牌</param>
    /// <returns>Base64（nonce + tag + 密文）</returns>
    /// <exception cref="ArgumentException">plainText 或 token 为空</exception>
    public static string Encrypt(string plainText, string token)
    {
        ArgumentException.ThrowIfNullOrEmpty(plainText);
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        var plain = Encoding.UTF8.GetBytes(plainText);
        var nonce = RandomNumberGenerator.GetBytes(NonceByteLength);
        var cipher = new byte[plain.Length];
        var tag = new byte[TagByteLength];
        using var aes = new AesGcm(DeriveKey(token), TagByteLength);
        aes.Encrypt(nonce, plain, cipher, tag);
        var payload = new byte[NonceByteLength + TagByteLength + cipher.Length];
        Buffer.BlockCopy(nonce, 0, payload, 0, NonceByteLength);
        Buffer.BlockCopy(tag, 0, payload, NonceByteLength, TagByteLength);
        Buffer.BlockCopy(cipher, 0, payload, NonceByteLength + TagByteLength, cipher.Length);
        return Convert.ToBase64String(payload);
    }

    /// <summary>
    /// 以令牌派生密钥解密
    /// </summary>
    /// <param name="cipherBase64">Encrypt 产出的 Base64 密文</param>
    /// <param name="token">令牌</param>
    /// <returns>明文</returns>
    /// <exception cref="ArgumentException">cipherBase64 或 token 为空</exception>
    /// <exception cref="FormatException">密文不是合法 Base64</exception>
    /// <exception cref="CryptographicException">密文长度非法、被篡改或令牌不匹配</exception>
    public static string Decrypt(string cipherBase64, string token)
    {
        ArgumentException.ThrowIfNullOrEmpty(cipherBase64);
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        var payload = Convert.FromBase64String(cipherBase64);
        if (payload.Length <= NonceByteLength + TagByteLength)
        {
            throw new CryptographicException("密文长度非法");
        }

        var nonce = payload.AsSpan(0, NonceByteLength);
        var tag = payload.AsSpan(NonceByteLength, TagByteLength);
        var cipher = payload.AsSpan(NonceByteLength + TagByteLength);
        var plain = new byte[cipher.Length];
        using var aes = new AesGcm(DeriveKey(token), TagByteLength);
        aes.Decrypt(nonce, cipher, tag, plain);
        return Encoding.UTF8.GetString(plain);
    }

    /// <summary>
    /// 由令牌派生 256 位 AES 密钥（与查找摘要域隔离）
    /// </summary>
    /// <param name="token">令牌</param>
    /// <returns>32 字节密钥</returns>
    private static byte[] DeriveKey(string token)
    {
        return SHA256.HashData(Encoding.UTF8.GetBytes("key:" + token));
    }
}
