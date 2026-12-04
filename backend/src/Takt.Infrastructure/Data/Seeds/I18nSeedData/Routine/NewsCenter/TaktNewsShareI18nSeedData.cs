// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.NewsCenter
// 文件名称：TaktNewsShareI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktNewsShare 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.NewsCenter;

/// <summary>
/// TaktNewsShare 实体国际化翻译种子（键前缀 entity.newsshare.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktNewsShareI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktNewsShare 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 newsshare 实体翻译...", tenantCode);

        foreach (var item in GetNewsShareTranslations())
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

        TaktLogger.Information("TaktNewsShare 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktNewsShare 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.newsshare._self / entity.newsshare.{{field}}；ResourceGroup=NewsCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetNewsShareTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.newsshare._self
            new CultureLineSeedItem("entity.newsshare._self", "en-US", "News Share Information_us", "实体名称"),
            // entity.newsshare._self
            new CultureLineSeedItem("entity.newsshare._self", "ja-JP", "新闻中心分享记录信息_jp", "实体名称"),
            // entity.newsshare._self
            new CultureLineSeedItem("entity.newsshare._self", "zh-CN", "新闻中心分享记录信息", "实体名称"),
            // entity.newsshare._self
            new CultureLineSeedItem("entity.newsshare._self", "zh-HK", "新闻中心分享记录信息_hk", "实体名称"),

            // entity.newsshare.newsheaderid
            new CultureLineSeedItem("entity.newsshare.newsheaderid", "en-US", "新闻ID_us", "新闻 ID（选项 TaktNewsHeader/options；DictValue=Id）"),
            // entity.newsshare.newsheaderid
            new CultureLineSeedItem("entity.newsshare.newsheaderid", "ja-JP", "新闻ID_jp", "新闻 ID（选项 TaktNewsHeader/options；DictValue=Id）"),
            // entity.newsshare.newsheaderid
            new CultureLineSeedItem("entity.newsshare.newsheaderid", "zh-CN", "新闻ID", "新闻 ID（选项 TaktNewsHeader/options；DictValue=Id）"),
            // entity.newsshare.newsheaderid
            new CultureLineSeedItem("entity.newsshare.newsheaderid", "zh-HK", "新闻ID_hk", "新闻 ID（选项 TaktNewsHeader/options；DictValue=Id）"),

            // entity.newsshare.linenumber
            new CultureLineSeedItem("entity.newsshare.linenumber", "en-US", "行号_us", "行号（固定步长=10）"),
            // entity.newsshare.linenumber
            new CultureLineSeedItem("entity.newsshare.linenumber", "ja-JP", "行号_jp", "行号（固定步长=10）"),
            // entity.newsshare.linenumber
            new CultureLineSeedItem("entity.newsshare.linenumber", "zh-CN", "行号", "行号（固定步长=10）"),
            // entity.newsshare.linenumber
            new CultureLineSeedItem("entity.newsshare.linenumber", "zh-HK", "行号_hk", "行号（固定步长=10）"),

            // entity.newsshare.userid
            new CultureLineSeedItem("entity.newsshare.userid", "en-US", "分享人ID_us", "分享人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newsshare.userid
            new CultureLineSeedItem("entity.newsshare.userid", "ja-JP", "分享人ID_jp", "分享人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newsshare.userid
            new CultureLineSeedItem("entity.newsshare.userid", "zh-CN", "分享人ID", "分享人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newsshare.userid
            new CultureLineSeedItem("entity.newsshare.userid", "zh-HK", "分享人ID_hk", "分享人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.newsshare.username
            new CultureLineSeedItem("entity.newsshare.username", "en-US", "分享人姓名_us", "分享人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newsshare.username
            new CultureLineSeedItem("entity.newsshare.username", "ja-JP", "分享人姓名_jp", "分享人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newsshare.username
            new CultureLineSeedItem("entity.newsshare.username", "zh-CN", "分享人姓名", "分享人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newsshare.username
            new CultureLineSeedItem("entity.newsshare.username", "zh-HK", "分享人姓名_hk", "分享人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.newsshare.sharechannel
            new CultureLineSeedItem("entity.newsshare.sharechannel", "en-US", "分享渠道_us", "分享渠道（如 wechat、link 等）"),
            // entity.newsshare.sharechannel
            new CultureLineSeedItem("entity.newsshare.sharechannel", "ja-JP", "分享渠道_jp", "分享渠道（如 wechat、link 等）"),
            // entity.newsshare.sharechannel
            new CultureLineSeedItem("entity.newsshare.sharechannel", "zh-CN", "分享渠道", "分享渠道（如 wechat、link 等）"),
            // entity.newsshare.sharechannel
            new CultureLineSeedItem("entity.newsshare.sharechannel", "zh-HK", "分享渠道_hk", "分享渠道（如 wechat、link 等）"),

            // entity.newsshare.sharetime
            new CultureLineSeedItem("entity.newsshare.sharetime", "en-US", "分享时间_us", "分享时间"),
            // entity.newsshare.sharetime
            new CultureLineSeedItem("entity.newsshare.sharetime", "ja-JP", "分享时间_jp", "分享时间"),
            // entity.newsshare.sharetime
            new CultureLineSeedItem("entity.newsshare.sharetime", "zh-CN", "分享时间", "分享时间"),
            // entity.newsshare.sharetime
            new CultureLineSeedItem("entity.newsshare.sharetime", "zh-HK", "分享时间_hk", "分享时间"),

            // entity.newsshare.isobsolete
            new CultureLineSeedItem("entity.newsshare.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.newsshare.isobsolete
            new CultureLineSeedItem("entity.newsshare.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.newsshare.isobsolete
            new CultureLineSeedItem("entity.newsshare.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.newsshare.isobsolete
            new CultureLineSeedItem("entity.newsshare.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.newsshare.newsheader
            new CultureLineSeedItem("entity.newsshare.newsheader", "en-US", "新闻_us", "新闻（主表）"),
            // entity.newsshare.newsheader
            new CultureLineSeedItem("entity.newsshare.newsheader", "ja-JP", "新闻_jp", "新闻（主表）"),
            // entity.newsshare.newsheader
            new CultureLineSeedItem("entity.newsshare.newsheader", "zh-CN", "新闻", "新闻（主表）"),
            // entity.newsshare.newsheader
            new CultureLineSeedItem("entity.newsshare.newsheader", "zh-HK", "新闻_hk", "新闻（主表）"),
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
        cultureLine.ResourceGroup = "NewsCenter";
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
