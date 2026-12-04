// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation
// 文件名称：TaktCultureHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCultureHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation;

/// <summary>
/// TaktCultureHeader 实体国际化翻译种子（键前缀 entity.cultureheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCultureHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCultureHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 cultureheader 实体翻译...", tenantCode);

        foreach (var item in GetCultureHeaderTranslations())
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

        TaktLogger.Information("TaktCultureHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCultureHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.cultureheader._self / entity.cultureheader.{{field}}；ResourceGroup=Foundation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCultureHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.cultureheader._self
            new CultureLineSeedItem("entity.cultureheader._self", "en-US", "Culture Header Information_us", "实体名称"),
            // entity.cultureheader._self
            new CultureLineSeedItem("entity.cultureheader._self", "ja-JP", "区域文化信息_jp", "实体名称"),
            // entity.cultureheader._self
            new CultureLineSeedItem("entity.cultureheader._self", "zh-CN", "区域文化信息", "实体名称"),
            // entity.cultureheader._self
            new CultureLineSeedItem("entity.cultureheader._self", "zh-HK", "区域文化信息_hk", "实体名称"),

            // entity.cultureheader.culturecode
            new CultureLineSeedItem("entity.cultureheader.culturecode", "en-US", "区域文化_us", "区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）"),
            // entity.cultureheader.culturecode
            new CultureLineSeedItem("entity.cultureheader.culturecode", "ja-JP", "区域文化_jp", "区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）"),
            // entity.cultureheader.culturecode
            new CultureLineSeedItem("entity.cultureheader.culturecode", "zh-CN", "区域文化", "区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）"),
            // entity.cultureheader.culturecode
            new CultureLineSeedItem("entity.cultureheader.culturecode", "zh-HK", "区域文化_hk", "区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）"),

            // entity.cultureheader.nativename
            new CultureLineSeedItem("entity.cultureheader.nativename", "en-US", "本地化名称_us", "本地化名称（用该语言显示的自身名称，如：中文、English；nvarchar Length=40）"),
            // entity.cultureheader.nativename
            new CultureLineSeedItem("entity.cultureheader.nativename", "ja-JP", "本地化名称_jp", "本地化名称（用该语言显示的自身名称，如：中文、English；nvarchar Length=40）"),
            // entity.cultureheader.nativename
            new CultureLineSeedItem("entity.cultureheader.nativename", "zh-CN", "本地化名称", "本地化名称（用该语言显示的自身名称，如：中文、English；nvarchar Length=40）"),
            // entity.cultureheader.nativename
            new CultureLineSeedItem("entity.cultureheader.nativename", "zh-HK", "本地化名称_hk", "本地化名称（用该语言显示的自身名称，如：中文、English；nvarchar Length=40）"),

            // entity.cultureheader.icon
            new CultureLineSeedItem("entity.cultureheader.icon", "en-US", "语言图标_us", "语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）"),
            // entity.cultureheader.icon
            new CultureLineSeedItem("entity.cultureheader.icon", "ja-JP", "语言图标_jp", "语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）"),
            // entity.cultureheader.icon
            new CultureLineSeedItem("entity.cultureheader.icon", "zh-CN", "语言图标", "语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）"),
            // entity.cultureheader.icon
            new CultureLineSeedItem("entity.cultureheader.icon", "zh-HK", "语言图标_hk", "语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）"),

            // entity.cultureheader.isdefault
            new CultureLineSeedItem("entity.cultureheader.isdefault", "en-US", "默认语言_us", "默认语言（字典 sys_yes_no；1=是 0=否）"),
            // entity.cultureheader.isdefault
            new CultureLineSeedItem("entity.cultureheader.isdefault", "ja-JP", "默认语言_jp", "默认语言（字典 sys_yes_no；1=是 0=否）"),
            // entity.cultureheader.isdefault
            new CultureLineSeedItem("entity.cultureheader.isdefault", "zh-CN", "默认语言", "默认语言（字典 sys_yes_no；1=是 0=否）"),
            // entity.cultureheader.isdefault
            new CultureLineSeedItem("entity.cultureheader.isdefault", "zh-HK", "默认语言_hk", "默认语言（字典 sys_yes_no；1=是 0=否）"),

            // entity.cultureheader.sortorder
            new CultureLineSeedItem("entity.cultureheader.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.cultureheader.sortorder
            new CultureLineSeedItem("entity.cultureheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.cultureheader.sortorder
            new CultureLineSeedItem("entity.cultureheader.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.cultureheader.sortorder
            new CultureLineSeedItem("entity.cultureheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.cultureheader.lines
            new CultureLineSeedItem("entity.cultureheader.lines", "en-US", "翻译列表_us", "翻译列表（一对多关联）"),
            // entity.cultureheader.lines
            new CultureLineSeedItem("entity.cultureheader.lines", "ja-JP", "翻译列表_jp", "翻译列表（一对多关联）"),
            // entity.cultureheader.lines
            new CultureLineSeedItem("entity.cultureheader.lines", "zh-CN", "翻译列表", "翻译列表（一对多关联）"),
            // entity.cultureheader.lines
            new CultureLineSeedItem("entity.cultureheader.lines", "zh-HK", "翻译列表_hk", "翻译列表（一对多关联）"),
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
        cultureLine.ResourceGroup = "Foundation";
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
