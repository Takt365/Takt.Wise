// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.HelpDesk
// 文件名称：TaktMailTicketTemporaryI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMailTicketTemporary 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.HelpDesk;

/// <summary>
/// TaktMailTicketTemporary 实体国际化翻译种子（键前缀 entity.mailtickettemporary.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMailTicketTemporaryI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMailTicketTemporary 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mailtickettemporary 实体翻译...", tenantCode);

        foreach (var item in GetMailTicketTemporaryTranslations())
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

        TaktLogger.Information("TaktMailTicketTemporary 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMailTicketTemporary 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mailtickettemporary._self / entity.mailtickettemporary.{{field}}；ResourceGroup=HelpDesk；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMailTicketTemporaryTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mailtickettemporary._self
            new CultureLineSeedItem("entity.mailtickettemporary._self", "en-US", "Help Mail Password Temporary Information_us", "实体名称"),
            // entity.mailtickettemporary._self
            new CultureLineSeedItem("entity.mailtickettemporary._self", "ja-JP", "服务台邮件密码一次性链接信息_jp", "实体名称"),
            // entity.mailtickettemporary._self
            new CultureLineSeedItem("entity.mailtickettemporary._self", "zh-CN", "服务台邮件密码一次性链接信息", "实体名称"),
            // entity.mailtickettemporary._self
            new CultureLineSeedItem("entity.mailtickettemporary._self", "zh-HK", "服务台邮件密码一次性链接信息_hk", "实体名称"),

            // entity.mailtickettemporary.mailticketid
            new CultureLineSeedItem("entity.mailtickettemporary.mailticketid", "en-US", "邮件工单ID_us", "邮件工单ID（关联 TaktMailTicket）"),
            // entity.mailtickettemporary.mailticketid
            new CultureLineSeedItem("entity.mailtickettemporary.mailticketid", "ja-JP", "邮件工单ID_jp", "邮件工单ID（关联 TaktMailTicket）"),
            // entity.mailtickettemporary.mailticketid
            new CultureLineSeedItem("entity.mailtickettemporary.mailticketid", "zh-CN", "邮件工单ID", "邮件工单ID（关联 TaktMailTicket）"),
            // entity.mailtickettemporary.mailticketid
            new CultureLineSeedItem("entity.mailtickettemporary.mailticketid", "zh-HK", "郵件工單ID_hk", "邮件工单ID（关联 TaktMailTicket）"),

            // entity.mailtickettemporary.tokenlookup
            new CultureLineSeedItem("entity.mailtickettemporary.tokenlookup", "en-US", "令牌摘要_us", "令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）"),
            // entity.mailtickettemporary.tokenlookup
            new CultureLineSeedItem("entity.mailtickettemporary.tokenlookup", "ja-JP", "令牌摘要_jp", "令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）"),
            // entity.mailtickettemporary.tokenlookup
            new CultureLineSeedItem("entity.mailtickettemporary.tokenlookup", "zh-CN", "令牌摘要", "令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）"),
            // entity.mailtickettemporary.tokenlookup
            new CultureLineSeedItem("entity.mailtickettemporary.tokenlookup", "zh-HK", "令牌摘要_hk", "令牌查找摘要（令牌 SHA-256 十六进制，固定 64 位；库内不存令牌本身）"),

            // entity.mailtickettemporary.cipherpassword
            new CultureLineSeedItem("entity.mailtickettemporary.cipherpassword", "en-US", "密码密文_us", "新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）"),
            // entity.mailtickettemporary.cipherpassword
            new CultureLineSeedItem("entity.mailtickettemporary.cipherpassword", "ja-JP", "密码密文_jp", "新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）"),
            // entity.mailtickettemporary.cipherpassword
            new CultureLineSeedItem("entity.mailtickettemporary.cipherpassword", "zh-CN", "密码密文", "新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）"),
            // entity.mailtickettemporary.cipherpassword
            new CultureLineSeedItem("entity.mailtickettemporary.cipherpassword", "zh-HK", "密码密文_hk", "新密码密文（以令牌派生密钥 AES-GCM 加密后 Base64；仅凭库内数据无法还原；取回或作废后清空；Length=100，Base64 密文超过默认 40）"),

            // entity.mailtickettemporary.usedat
            new CultureLineSeedItem("entity.mailtickettemporary.usedat", "en-US", "取回时间_us", "取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）"),
            // entity.mailtickettemporary.usedat
            new CultureLineSeedItem("entity.mailtickettemporary.usedat", "ja-JP", "取回时间_jp", "取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）"),
            // entity.mailtickettemporary.usedat
            new CultureLineSeedItem("entity.mailtickettemporary.usedat", "zh-CN", "取回时间", "取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）"),
            // entity.mailtickettemporary.usedat
            new CultureLineSeedItem("entity.mailtickettemporary.usedat", "zh-HK", "取回时间_hk", "取回时间（为空表示尚未使用；链接无时间期限，仅在点击取回或被新链接取代后失效）"),

            // entity.mailtickettemporary.copiedat
            new CultureLineSeedItem("entity.mailtickettemporary.copiedat", "en-US", "复制确认时间_us", "复制确认时间（显示页自动复制成功后写入；同时完全作废链接）"),
            // entity.mailtickettemporary.copiedat
            new CultureLineSeedItem("entity.mailtickettemporary.copiedat", "ja-JP", "复制确认时间_jp", "复制确认时间（显示页自动复制成功后写入；同时完全作废链接）"),
            // entity.mailtickettemporary.copiedat
            new CultureLineSeedItem("entity.mailtickettemporary.copiedat", "zh-CN", "复制确认时间", "复制确认时间（显示页自动复制成功后写入；同时完全作废链接）"),
            // entity.mailtickettemporary.copiedat
            new CultureLineSeedItem("entity.mailtickettemporary.copiedat", "zh-HK", "复制确认时间_hk", "复制确认时间（显示页自动复制成功后写入；同时完全作废链接）"),

            // entity.mailtickettemporary.retrievestatus
            new CultureLineSeedItem("entity.mailtickettemporary.retrievestatus", "en-US", "获取结果_us", "获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）"),
            // entity.mailtickettemporary.retrievestatus
            new CultureLineSeedItem("entity.mailtickettemporary.retrievestatus", "ja-JP", "获取结果_jp", "获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）"),
            // entity.mailtickettemporary.retrievestatus
            new CultureLineSeedItem("entity.mailtickettemporary.retrievestatus", "zh-CN", "获取结果", "获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）"),
            // entity.mailtickettemporary.retrievestatus
            new CultureLineSeedItem("entity.mailtickettemporary.retrievestatus", "zh-HK", "获取结果_hk", "获取结果（0=未成功获取 2=已复制成功/完全失效；显示页自动复制，无「已显示未复制」失败态）"),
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
        cultureLine.ResourceGroup = "HelpDesk";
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
