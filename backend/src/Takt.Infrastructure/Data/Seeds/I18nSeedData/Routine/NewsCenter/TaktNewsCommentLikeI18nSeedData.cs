// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.NewsCenter
// 文件名称：TaktNewsCommentLikeI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktNewsCommentLike 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktNewsCommentLike 实体国际化翻译种子（键前缀 entity.newscommentlike.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktNewsCommentLikeI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktNewsCommentLike 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 newscommentlike 实体翻译...", tenantCode);

        foreach (var item in GetNewsCommentLikeTranslations())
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

        TaktLogger.Information("TaktNewsCommentLike 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktNewsCommentLike 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.newscommentlike._self / entity.newscommentlike.{{field}}；ResourceGroup=NewsCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetNewsCommentLikeTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.newscommentlike._self
            new CultureLineSeedItem("entity.newscommentlike._self", "en-US", "News Comment Like Information_us", "实体名称"),
            // entity.newscommentlike._self
            new CultureLineSeedItem("entity.newscommentlike._self", "ja-JP", "新闻中心评论点赞记录信息_jp", "实体名称"),
            // entity.newscommentlike._self
            new CultureLineSeedItem("entity.newscommentlike._self", "zh-CN", "新闻中心评论点赞记录信息", "实体名称"),
            // entity.newscommentlike._self
            new CultureLineSeedItem("entity.newscommentlike._self", "zh-HK", "新闻中心评论点赞记录信息_hk", "实体名称"),

            // entity.newscommentlike.commentid
            new CultureLineSeedItem("entity.newscommentlike.commentid", "en-US", "评论ID_us", "评论 ID（选项 TaktNewsComments/options；DictValue=Id）"),
            // entity.newscommentlike.commentid
            new CultureLineSeedItem("entity.newscommentlike.commentid", "ja-JP", "评论ID_jp", "评论 ID（选项 TaktNewsComments/options；DictValue=Id）"),
            // entity.newscommentlike.commentid
            new CultureLineSeedItem("entity.newscommentlike.commentid", "zh-CN", "评论ID", "评论 ID（选项 TaktNewsComments/options；DictValue=Id）"),
            // entity.newscommentlike.commentid
            new CultureLineSeedItem("entity.newscommentlike.commentid", "zh-HK", "评论ID_hk", "评论 ID（选项 TaktNewsComments/options；DictValue=Id）"),

            // entity.newscommentlike.linenumber
            new CultureLineSeedItem("entity.newscommentlike.linenumber", "en-US", "行号_us", "行号（固定步长=10）"),
            // entity.newscommentlike.linenumber
            new CultureLineSeedItem("entity.newscommentlike.linenumber", "ja-JP", "行号_jp", "行号（固定步长=10）"),
            // entity.newscommentlike.linenumber
            new CultureLineSeedItem("entity.newscommentlike.linenumber", "zh-CN", "行号", "行号（固定步长=10）"),
            // entity.newscommentlike.linenumber
            new CultureLineSeedItem("entity.newscommentlike.linenumber", "zh-HK", "行号_hk", "行号（固定步长=10）"),

            // entity.newscommentlike.userid
            new CultureLineSeedItem("entity.newscommentlike.userid", "en-US", "用户ID_us", "用户 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newscommentlike.userid
            new CultureLineSeedItem("entity.newscommentlike.userid", "ja-JP", "用户ID_jp", "用户 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newscommentlike.userid
            new CultureLineSeedItem("entity.newscommentlike.userid", "zh-CN", "用户ID", "用户 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newscommentlike.userid
            new CultureLineSeedItem("entity.newscommentlike.userid", "zh-HK", "用户ID_hk", "用户 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.newscommentlike.username
            new CultureLineSeedItem("entity.newscommentlike.username", "en-US", "用户姓名_us", "用户姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscommentlike.username
            new CultureLineSeedItem("entity.newscommentlike.username", "ja-JP", "用户姓名_jp", "用户姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscommentlike.username
            new CultureLineSeedItem("entity.newscommentlike.username", "zh-CN", "用户姓名", "用户姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscommentlike.username
            new CultureLineSeedItem("entity.newscommentlike.username", "zh-HK", "用户姓名_hk", "用户姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.newscommentlike.liketime
            new CultureLineSeedItem("entity.newscommentlike.liketime", "en-US", "点赞时间_us", "点赞时间"),
            // entity.newscommentlike.liketime
            new CultureLineSeedItem("entity.newscommentlike.liketime", "ja-JP", "点赞时间_jp", "点赞时间"),
            // entity.newscommentlike.liketime
            new CultureLineSeedItem("entity.newscommentlike.liketime", "zh-CN", "点赞时间", "点赞时间"),
            // entity.newscommentlike.liketime
            new CultureLineSeedItem("entity.newscommentlike.liketime", "zh-HK", "点赞时间_hk", "点赞时间"),

            // entity.newscommentlike.isobsolete
            new CultureLineSeedItem("entity.newscommentlike.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.newscommentlike.isobsolete
            new CultureLineSeedItem("entity.newscommentlike.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.newscommentlike.isobsolete
            new CultureLineSeedItem("entity.newscommentlike.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.newscommentlike.isobsolete
            new CultureLineSeedItem("entity.newscommentlike.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.newscommentlike.comment
            new CultureLineSeedItem("entity.newscommentlike.comment", "en-US", "评论_us", "评论（主表）"),
            // entity.newscommentlike.comment
            new CultureLineSeedItem("entity.newscommentlike.comment", "ja-JP", "评论_jp", "评论（主表）"),
            // entity.newscommentlike.comment
            new CultureLineSeedItem("entity.newscommentlike.comment", "zh-CN", "评论", "评论（主表）"),
            // entity.newscommentlike.comment
            new CultureLineSeedItem("entity.newscommentlike.comment", "zh-HK", "评论_hk", "评论（主表）"),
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
