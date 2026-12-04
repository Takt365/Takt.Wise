// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.NewsCenter
// 文件名称：TaktNewsCommentI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktNewsComment 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktNewsComment 实体国际化翻译种子（键前缀 entity.newscomment.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktNewsCommentI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktNewsComment 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 newscomment 实体翻译...", tenantCode);

        foreach (var item in GetNewsCommentTranslations())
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

        TaktLogger.Information("TaktNewsComment 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktNewsComment 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.newscomment._self / entity.newscomment.{{field}}；ResourceGroup=NewsCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetNewsCommentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.newscomment._self
            new CultureLineSeedItem("entity.newscomment._self", "en-US", "News Comment Information_us", "实体名称"),
            // entity.newscomment._self
            new CultureLineSeedItem("entity.newscomment._self", "ja-JP", "新闻中心评论信息_jp", "实体名称"),
            // entity.newscomment._self
            new CultureLineSeedItem("entity.newscomment._self", "zh-CN", "新闻中心评论信息", "实体名称"),
            // entity.newscomment._self
            new CultureLineSeedItem("entity.newscomment._self", "zh-HK", "新闻中心评论信息_hk", "实体名称"),

            // entity.newscomment.newsheaderid
            new CultureLineSeedItem("entity.newscomment.newsheaderid", "en-US", "新闻ID_us", "新闻 ID（选项 TaktNewsHeader/options；DictValue=Id）"),
            // entity.newscomment.newsheaderid
            new CultureLineSeedItem("entity.newscomment.newsheaderid", "ja-JP", "新闻ID_jp", "新闻 ID（选项 TaktNewsHeader/options；DictValue=Id）"),
            // entity.newscomment.newsheaderid
            new CultureLineSeedItem("entity.newscomment.newsheaderid", "zh-CN", "新闻ID", "新闻 ID（选项 TaktNewsHeader/options；DictValue=Id）"),
            // entity.newscomment.newsheaderid
            new CultureLineSeedItem("entity.newscomment.newsheaderid", "zh-HK", "新闻ID_hk", "新闻 ID（选项 TaktNewsHeader/options；DictValue=Id）"),

            // entity.newscomment.linenumber
            new CultureLineSeedItem("entity.newscomment.linenumber", "en-US", "行号_us", "行号（固定步长=10）"),
            // entity.newscomment.linenumber
            new CultureLineSeedItem("entity.newscomment.linenumber", "ja-JP", "行号_jp", "行号（固定步长=10）"),
            // entity.newscomment.linenumber
            new CultureLineSeedItem("entity.newscomment.linenumber", "zh-CN", "行号", "行号（固定步长=10）"),
            // entity.newscomment.linenumber
            new CultureLineSeedItem("entity.newscomment.linenumber", "zh-HK", "行号_hk", "行号（固定步长=10）"),

            // entity.newscomment.parentid
            new CultureLineSeedItem("entity.newscomment.parentid", "en-US", "父评论ID_us", "父评论 ID（选项 TaktNewsComments/options；0 表示顶级评论，DictValue=Id）"),
            // entity.newscomment.parentid
            new CultureLineSeedItem("entity.newscomment.parentid", "ja-JP", "父评论ID_jp", "父评论 ID（选项 TaktNewsComments/options；0 表示顶级评论，DictValue=Id）"),
            // entity.newscomment.parentid
            new CultureLineSeedItem("entity.newscomment.parentid", "zh-CN", "父评论ID", "父评论 ID（选项 TaktNewsComments/options；0 表示顶级评论，DictValue=Id）"),
            // entity.newscomment.parentid
            new CultureLineSeedItem("entity.newscomment.parentid", "zh-HK", "父评论ID_hk", "父评论 ID（选项 TaktNewsComments/options；0 表示顶级评论，DictValue=Id）"),

            // entity.newscomment.userid
            new CultureLineSeedItem("entity.newscomment.userid", "en-US", "评论人ID_us", "评论人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newscomment.userid
            new CultureLineSeedItem("entity.newscomment.userid", "ja-JP", "评论人ID_jp", "评论人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newscomment.userid
            new CultureLineSeedItem("entity.newscomment.userid", "zh-CN", "评论人ID", "评论人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newscomment.userid
            new CultureLineSeedItem("entity.newscomment.userid", "zh-HK", "评论人ID_hk", "评论人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.newscomment.username
            new CultureLineSeedItem("entity.newscomment.username", "en-US", "评论人姓名_us", "评论人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscomment.username
            new CultureLineSeedItem("entity.newscomment.username", "ja-JP", "评论人姓名_jp", "评论人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscomment.username
            new CultureLineSeedItem("entity.newscomment.username", "zh-CN", "评论人姓名", "评论人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscomment.username
            new CultureLineSeedItem("entity.newscomment.username", "zh-HK", "评论人姓名_hk", "评论人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.newscomment.useravatar
            new CultureLineSeedItem("entity.newscomment.useravatar", "en-US", "评论人头像URL_us", "评论人头像 URL（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscomment.useravatar
            new CultureLineSeedItem("entity.newscomment.useravatar", "ja-JP", "评论人头像URL_jp", "评论人头像 URL（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscomment.useravatar
            new CultureLineSeedItem("entity.newscomment.useravatar", "zh-CN", "评论人头像URL", "评论人头像 URL（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscomment.useravatar
            new CultureLineSeedItem("entity.newscomment.useravatar", "zh-HK", "评论人头像URL_hk", "评论人头像 URL（冗余：按对应 Id 取主数据名称联动）"),

            // entity.newscomment.replytouserid
            new CultureLineSeedItem("entity.newscomment.replytouserid", "en-US", "被回复人ID_us", "被回复人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newscomment.replytouserid
            new CultureLineSeedItem("entity.newscomment.replytouserid", "ja-JP", "被回复人ID_jp", "被回复人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newscomment.replytouserid
            new CultureLineSeedItem("entity.newscomment.replytouserid", "zh-CN", "被回复人ID", "被回复人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newscomment.replytouserid
            new CultureLineSeedItem("entity.newscomment.replytouserid", "zh-HK", "被回复人ID_hk", "被回复人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.newscomment.replytousername
            new CultureLineSeedItem("entity.newscomment.replytousername", "en-US", "被回复人姓名_us", "被回复人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscomment.replytousername
            new CultureLineSeedItem("entity.newscomment.replytousername", "ja-JP", "被回复人姓名_jp", "被回复人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscomment.replytousername
            new CultureLineSeedItem("entity.newscomment.replytousername", "zh-CN", "被回复人姓名", "被回复人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newscomment.replytousername
            new CultureLineSeedItem("entity.newscomment.replytousername", "zh-HK", "被回复人姓名_hk", "被回复人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.newscomment.commentcontent
            new CultureLineSeedItem("entity.newscomment.commentcontent", "en-US", "评论内容_us", "评论内容"),
            // entity.newscomment.commentcontent
            new CultureLineSeedItem("entity.newscomment.commentcontent", "ja-JP", "评论内容_jp", "评论内容"),
            // entity.newscomment.commentcontent
            new CultureLineSeedItem("entity.newscomment.commentcontent", "zh-CN", "评论内容", "评论内容"),
            // entity.newscomment.commentcontent
            new CultureLineSeedItem("entity.newscomment.commentcontent", "zh-HK", "评论内容_hk", "评论内容"),

            // entity.newscomment.commenttime
            new CultureLineSeedItem("entity.newscomment.commenttime", "en-US", "评论时间_us", "评论时间"),
            // entity.newscomment.commenttime
            new CultureLineSeedItem("entity.newscomment.commenttime", "ja-JP", "评论时间_jp", "评论时间"),
            // entity.newscomment.commenttime
            new CultureLineSeedItem("entity.newscomment.commenttime", "zh-CN", "评论时间", "评论时间"),
            // entity.newscomment.commenttime
            new CultureLineSeedItem("entity.newscomment.commenttime", "zh-HK", "评论时间_hk", "评论时间"),

            // entity.newscomment.likecount
            new CultureLineSeedItem("entity.newscomment.likecount", "en-US", "点赞次数_us", "点赞次数"),
            // entity.newscomment.likecount
            new CultureLineSeedItem("entity.newscomment.likecount", "ja-JP", "点赞次数_jp", "点赞次数"),
            // entity.newscomment.likecount
            new CultureLineSeedItem("entity.newscomment.likecount", "zh-CN", "点赞次数", "点赞次数"),
            // entity.newscomment.likecount
            new CultureLineSeedItem("entity.newscomment.likecount", "zh-HK", "点赞次数_hk", "点赞次数"),

            // entity.newscomment.replycount
            new CultureLineSeedItem("entity.newscomment.replycount", "en-US", "回复次数_us", "回复次数（子评论数量）"),
            // entity.newscomment.replycount
            new CultureLineSeedItem("entity.newscomment.replycount", "ja-JP", "回复次数_jp", "回复次数（子评论数量）"),
            // entity.newscomment.replycount
            new CultureLineSeedItem("entity.newscomment.replycount", "zh-CN", "回复次数", "回复次数（子评论数量）"),
            // entity.newscomment.replycount
            new CultureLineSeedItem("entity.newscomment.replycount", "zh-HK", "回复次数_hk", "回复次数（子评论数量）"),

            // entity.newscomment.commentlevel
            new CultureLineSeedItem("entity.newscomment.commentlevel", "en-US", "评论层级_us", "评论层级（0=顶级，最多 3 级）"),
            // entity.newscomment.commentlevel
            new CultureLineSeedItem("entity.newscomment.commentlevel", "ja-JP", "评论层级_jp", "评论层级（0=顶级，最多 3 级）"),
            // entity.newscomment.commentlevel
            new CultureLineSeedItem("entity.newscomment.commentlevel", "zh-CN", "评论层级", "评论层级（0=顶级，最多 3 级）"),
            // entity.newscomment.commentlevel
            new CultureLineSeedItem("entity.newscomment.commentlevel", "zh-HK", "评论层级_hk", "评论层级（0=顶级，最多 3 级）"),

            // entity.newscomment.commentstatus
            new CultureLineSeedItem("entity.newscomment.commentstatus", "en-US", "评论状态_us", "评论展示状态（字典 routine_news_center_comment_status；0=待展示 1=已展示 2=已隐藏）"),
            // entity.newscomment.commentstatus
            new CultureLineSeedItem("entity.newscomment.commentstatus", "ja-JP", "评论状态_jp", "评论展示状态（字典 routine_news_center_comment_status；0=待展示 1=已展示 2=已隐藏）"),
            // entity.newscomment.commentstatus
            new CultureLineSeedItem("entity.newscomment.commentstatus", "zh-CN", "评论状态", "评论展示状态（字典 routine_news_center_comment_status；0=待展示 1=已展示 2=已隐藏）"),
            // entity.newscomment.commentstatus
            new CultureLineSeedItem("entity.newscomment.commentstatus", "zh-HK", "评论状态_hk", "评论展示状态（字典 routine_news_center_comment_status；0=待展示 1=已展示 2=已隐藏）"),

            // entity.newscomment.isobsolete
            new CultureLineSeedItem("entity.newscomment.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.newscomment.isobsolete
            new CultureLineSeedItem("entity.newscomment.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.newscomment.isobsolete
            new CultureLineSeedItem("entity.newscomment.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.newscomment.isobsolete
            new CultureLineSeedItem("entity.newscomment.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.newscomment.newsheader
            new CultureLineSeedItem("entity.newscomment.newsheader", "en-US", "新闻_us", "新闻（主表）"),
            // entity.newscomment.newsheader
            new CultureLineSeedItem("entity.newscomment.newsheader", "ja-JP", "新闻_jp", "新闻（主表）"),
            // entity.newscomment.newsheader
            new CultureLineSeedItem("entity.newscomment.newsheader", "zh-CN", "新闻", "新闻（主表）"),
            // entity.newscomment.newsheader
            new CultureLineSeedItem("entity.newscomment.newsheader", "zh-HK", "新闻_hk", "新闻（主表）"),

            // entity.newscomment.likes
            new CultureLineSeedItem("entity.newscomment.likes", "en-US", "评论点赞记录列表_us", "评论点赞记录列表（主子表关系）"),
            // entity.newscomment.likes
            new CultureLineSeedItem("entity.newscomment.likes", "ja-JP", "评论点赞记录列表_jp", "评论点赞记录列表（主子表关系）"),
            // entity.newscomment.likes
            new CultureLineSeedItem("entity.newscomment.likes", "zh-CN", "评论点赞记录列表", "评论点赞记录列表（主子表关系）"),
            // entity.newscomment.likes
            new CultureLineSeedItem("entity.newscomment.likes", "zh-HK", "评论点赞记录列表_hk", "评论点赞记录列表（主子表关系）"),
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
