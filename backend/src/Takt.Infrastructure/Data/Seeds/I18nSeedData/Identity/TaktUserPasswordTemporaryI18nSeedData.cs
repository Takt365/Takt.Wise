// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Identity
// 文件名称：TaktUserPasswordTemporaryI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktUserPasswordTemporary 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Identity;

/// <summary>
/// TaktUserPasswordTemporary 实体国际化翻译种子（键前缀 entity.userpasswordtemporary.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktUserPasswordTemporaryI18nSeedData : ITaktSeedDataCoordinator
{
    /// <summary>
    /// 执行顺序（实体翻译种子，位于部门翻译之后）
    /// </summary>
    public int Order => 52;

    /// <summary>
    /// 初始化实体字段翻译种子
    /// </summary>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(IServiceProvider serviceProvider, string? tenantCode = null)
    {
        TaktLogger.Information("开始初始化 TaktUserPasswordTemporary 实体国际化翻译种子...");

        if (string.IsNullOrEmpty(tenantCode))
        {
            TaktLogger.Warning("租户编码为空，跳过实体国际化翻译种子初始化");
            return (0, 0);
        }

        var repository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCultureLine>>();
        var cultureHeaderRepository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCultureHeader>>();
        var cultureHeaderIdByCode = (await cultureHeaderRepository.GetListAsync(c => c.TenantCode == tenantCode))
            .ToDictionary(c => c.CultureCode, c => c.Id);
        int insertCount = 0;
        int updateCount = 0;

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 userpasswordtemporary 实体翻译...", tenantCode);

        foreach (var item in GetUserPasswordTemporaryTranslations())
        {
            if (!cultureHeaderIdByCode.TryGetValue(item.CultureCode, out var cultureHeaderId))
            {
                TaktLogger.Warning("未找到区域文化 {CultureCode}，跳过翻译 {I18nKey}", item.CultureCode, item.I18nKey);
                continue;
            }

            var (cultureLine, i, u) = await CreateOrUpdateCultureLineAsync(
                repository,
                tenantCode,
                cultureHeaderId,
                item);
            insertCount += i;
            updateCount += u;
        }

        TaktLogger.Information("TaktUserPasswordTemporary 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktUserPasswordTemporary 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.userpasswordtemporary._self / entity.userpasswordtemporary.{{field}}；ResourceGroup=Identity；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetUserPasswordTemporaryTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.userpasswordtemporary._self
            new CultureLineSeedItem("entity.userpasswordtemporary._self", "en-US", "User Password Temporary Information_us", "实体名称"),
            // entity.userpasswordtemporary._self
            new CultureLineSeedItem("entity.userpasswordtemporary._self", "ja-JP", "用户密码一次性链接信息_jp", "实体名称"),
            // entity.userpasswordtemporary._self
            new CultureLineSeedItem("entity.userpasswordtemporary._self", "zh-CN", "用户密码一次性链接信息", "实体名称"),
            // entity.userpasswordtemporary._self
            new CultureLineSeedItem("entity.userpasswordtemporary._self", "zh-HK", "用户密码一次性链接信息_hk", "实体名称"),

            // entity.userpasswordtemporary.userid
            new CultureLineSeedItem("entity.userpasswordtemporary.userid", "en-US", "用户ID_us", "用户ID（关联 TaktUser）"),
            // entity.userpasswordtemporary.userid
            new CultureLineSeedItem("entity.userpasswordtemporary.userid", "ja-JP", "用户ID_jp", "用户ID（关联 TaktUser）"),
            // entity.userpasswordtemporary.userid
            new CultureLineSeedItem("entity.userpasswordtemporary.userid", "zh-CN", "用户ID", "用户ID（关联 TaktUser）"),
            // entity.userpasswordtemporary.userid
            new CultureLineSeedItem("entity.userpasswordtemporary.userid", "zh-HK", "用户ID_hk", "用户ID（关联 TaktUser）"),

            // entity.userpasswordtemporary.tokenlookup
            new CultureLineSeedItem("entity.userpasswordtemporary.tokenlookup", "en-US", "令牌摘要_us", "令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）"),
            // entity.userpasswordtemporary.tokenlookup
            new CultureLineSeedItem("entity.userpasswordtemporary.tokenlookup", "ja-JP", "令牌摘要_jp", "令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）"),
            // entity.userpasswordtemporary.tokenlookup
            new CultureLineSeedItem("entity.userpasswordtemporary.tokenlookup", "zh-CN", "令牌摘要", "令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）"),
            // entity.userpasswordtemporary.tokenlookup
            new CultureLineSeedItem("entity.userpasswordtemporary.tokenlookup", "zh-HK", "令牌摘要_hk", "令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）"),

            // entity.userpasswordtemporary.cipherpassword
            new CultureLineSeedItem("entity.userpasswordtemporary.cipherpassword", "en-US", "密码密文_us", "当前密码密文（以令牌派生密钥 AES-GCM 加密后 Base64，供「获取密码」；使用或作废后清空；Length=100，Base64 密文超过默认 40）"),
            // entity.userpasswordtemporary.cipherpassword
            new CultureLineSeedItem("entity.userpasswordtemporary.cipherpassword", "ja-JP", "密码密文_jp", "当前密码密文（以令牌派生密钥 AES-GCM 加密后 Base64，供「获取密码」；使用或作废后清空；Length=100，Base64 密文超过默认 40）"),
            // entity.userpasswordtemporary.cipherpassword
            new CultureLineSeedItem("entity.userpasswordtemporary.cipherpassword", "zh-CN", "密码密文", "当前密码密文（以令牌派生密钥 AES-GCM 加密后 Base64，供「获取密码」；使用或作废后清空；Length=100，Base64 密文超过默认 40）"),
            // entity.userpasswordtemporary.cipherpassword
            new CultureLineSeedItem("entity.userpasswordtemporary.cipherpassword", "zh-HK", "密码密文_hk", "当前密码密文（以令牌派生密钥 AES-GCM 加密后 Base64，供「获取密码」；使用或作废后清空；Length=100，Base64 密文超过默认 40）"),

            // entity.userpasswordtemporary.changetype
            new CultureLineSeedItem("entity.userpasswordtemporary.changetype", "en-US", "链接用途_us", "链接用途（0=创建/导入初始 1=管理员重置 3=到期自动更新 4=找回密码；与 TaktUserPasswordHistory.ChangeType 取值一致，用户自设密码时作为历史来源）"),
            // entity.userpasswordtemporary.changetype
            new CultureLineSeedItem("entity.userpasswordtemporary.changetype", "ja-JP", "链接用途_jp", "链接用途（0=创建/导入初始 1=管理员重置 3=到期自动更新 4=找回密码；与 TaktUserPasswordHistory.ChangeType 取值一致，用户自设密码时作为历史来源）"),
            // entity.userpasswordtemporary.changetype
            new CultureLineSeedItem("entity.userpasswordtemporary.changetype", "zh-CN", "链接用途", "链接用途（0=创建/导入初始 1=管理员重置 3=到期自动更新 4=找回密码；与 TaktUserPasswordHistory.ChangeType 取值一致，用户自设密码时作为历史来源）"),
            // entity.userpasswordtemporary.changetype
            new CultureLineSeedItem("entity.userpasswordtemporary.changetype", "zh-HK", "链接用途_hk", "链接用途（0=创建/导入初始 1=管理员重置 3=到期自动更新 4=找回密码；与 TaktUserPasswordHistory.ChangeType 取值一致，用户自设密码时作为历史来源）"),

            // entity.userpasswordtemporary.usedat
            new CultureLineSeedItem("entity.userpasswordtemporary.usedat", "en-US", "使用时间_us", "使用时间（为空表示尚未使用；链接无时间期限，仅在点击使用（获取密码或自设密码）或被新链接取代后失效）"),
            // entity.userpasswordtemporary.usedat
            new CultureLineSeedItem("entity.userpasswordtemporary.usedat", "ja-JP", "使用时间_jp", "使用时间（为空表示尚未使用；链接无时间期限，仅在点击使用（获取密码或自设密码）或被新链接取代后失效）"),
            // entity.userpasswordtemporary.usedat
            new CultureLineSeedItem("entity.userpasswordtemporary.usedat", "zh-CN", "使用时间", "使用时间（为空表示尚未使用；链接无时间期限，仅在点击使用（获取密码或自设密码）或被新链接取代后失效）"),
            // entity.userpasswordtemporary.usedat
            new CultureLineSeedItem("entity.userpasswordtemporary.usedat", "zh-HK", "使用时间_hk", "使用时间（为空表示尚未使用；链接无时间期限，仅在点击使用（获取密码或自设密码）或被新链接取代后失效）"),
        };
    }

    /// <summary>
    /// 填充 TaktCultureLine 全部业务字段（含租户基类字段）
    /// </summary>
    private static void ApplyCultureLineFields(
        TaktCultureLine cultureLine,
        string tenantCode,
        long cultureHeaderId,
        CultureLineSeedItem item)
    {
        cultureLine.TenantCode = tenantCode;
        cultureLine.CultureHeaderId = cultureHeaderId;
        cultureLine.CultureCode = item.CultureCode;
        cultureLine.I18nKey = item.I18nKey;
        cultureLine.CultureLineText = item.CultureLineText;
        cultureLine.ResourceGroup = "Identity";
        cultureLine.ResourceType = "frontend";
        cultureLine.ContextNote = item.ContextNote;
        cultureLine.ExtField = null;
        cultureLine.Remark = null;
        cultureLine.IsDeleted = 0;
        cultureLine.DeletedBy = null;
        cultureLine.DeletedAt = null;
    }

    private static async Task<(TaktCultureLine CultureLine, int InsertCount, int UpdateCount)> CreateOrUpdateCultureLineAsync(
        ITaktTenantSeedRepository<TaktCultureLine> repository,
        string tenantCode,
        long cultureHeaderId,
        CultureLineSeedItem item)
    {
        var cultureLine = await repository.FirstAsync(t =>
            t.TenantCode == tenantCode &&
            t.I18nKey == item.I18nKey &&
            t.CultureCode == item.CultureCode);

        if (cultureLine == null)
        {
            cultureLine = new TaktCultureLine();
            ApplyCultureLineFields(cultureLine, tenantCode, cultureHeaderId, item);
            cultureLine = await repository.CreateAsync(cultureLine);
            return (cultureLine, 1, 0);
        }

        ApplyCultureLineFields(cultureLine, tenantCode, cultureHeaderId, item);
        await repository.UpdateAsync(cultureLine);
        return (cultureLine, 0, 1);
    }

    /// <summary>
    /// 翻译种子项（对应 TaktCultureLine 全部可写字段，CultureHeaderId 由 SeedAsync 解析）
    /// </summary>
    private sealed record CultureLineSeedItem(
        string I18nKey,
        string CultureCode,
        string CultureLineText,
        string? ContextNote);
}
