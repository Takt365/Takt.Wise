// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.NewsCenter
// 文件名称：TaktNewsHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktNewsHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktNewsHeader 实体国际化翻译种子（键前缀 entity.newsheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktNewsHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktNewsHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 newsheader 实体翻译...", tenantCode);

        foreach (var item in GetNewsHeaderTranslations())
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

        TaktLogger.Information("TaktNewsHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktNewsHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.newsheader._self / entity.newsheader.{{field}}；ResourceGroup=NewsCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetNewsHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.newsheader._self
            new CultureLineSeedItem("entity.newsheader._self", "en-US", "News Header Information_us", "实体名称"),
            // entity.newsheader._self
            new CultureLineSeedItem("entity.newsheader._self", "ja-JP", "新闻中心主信息_jp", "实体名称"),
            // entity.newsheader._self
            new CultureLineSeedItem("entity.newsheader._self", "zh-CN", "新闻中心主信息", "实体名称"),
            // entity.newsheader._self
            new CultureLineSeedItem("entity.newsheader._self", "zh-HK", "新闻中心主信息_hk", "实体名称"),

            // entity.newsheader.newscode
            new CultureLineSeedItem("entity.newsheader.newscode", "en-US", "新闻编码_us", "新闻编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 新闻编码规则生成并展示，非手输；单据类型菜单：新闻中心）"),
            // entity.newsheader.newscode
            new CultureLineSeedItem("entity.newsheader.newscode", "ja-JP", "新闻编码_jp", "新闻编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 新闻编码规则生成并展示，非手输；单据类型菜单：新闻中心）"),
            // entity.newsheader.newscode
            new CultureLineSeedItem("entity.newsheader.newscode", "zh-CN", "新闻编码", "新闻编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 新闻编码规则生成并展示，非手输；单据类型菜单：新闻中心）"),
            // entity.newsheader.newscode
            new CultureLineSeedItem("entity.newsheader.newscode", "zh-HK", "新闻编码_hk", "新闻编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 新闻编码规则生成并展示，非手输；单据类型菜单：新闻中心）"),

            // entity.newsheader.newscategory
            new CultureLineSeedItem("entity.newsheader.newscategory", "en-US", "新闻分类_us", "新闻分类（字典 sys_news_type；0=公司新闻 1=行业动态 2=技术分享 3=产品发布 4=活动资讯 5=其他）"),
            // entity.newsheader.newscategory
            new CultureLineSeedItem("entity.newsheader.newscategory", "ja-JP", "新闻分类_jp", "新闻分类（字典 sys_news_type；0=公司新闻 1=行业动态 2=技术分享 3=产品发布 4=活动资讯 5=其他）"),
            // entity.newsheader.newscategory
            new CultureLineSeedItem("entity.newsheader.newscategory", "zh-CN", "新闻分类", "新闻分类（字典 sys_news_type；0=公司新闻 1=行业动态 2=技术分享 3=产品发布 4=活动资讯 5=其他）"),
            // entity.newsheader.newscategory
            new CultureLineSeedItem("entity.newsheader.newscategory", "zh-HK", "新闻分类_hk", "新闻分类（字典 sys_news_type；0=公司新闻 1=行业动态 2=技术分享 3=产品发布 4=活动资讯 5=其他）"),

            // entity.newsheader.newstitle
            new CultureLineSeedItem("entity.newsheader.newstitle", "en-US", "新闻标题_us", "新闻标题"),
            // entity.newsheader.newstitle
            new CultureLineSeedItem("entity.newsheader.newstitle", "ja-JP", "新闻标题_jp", "新闻标题"),
            // entity.newsheader.newstitle
            new CultureLineSeedItem("entity.newsheader.newstitle", "zh-CN", "新闻标题", "新闻标题"),
            // entity.newsheader.newstitle
            new CultureLineSeedItem("entity.newsheader.newstitle", "zh-HK", "新闻标题_hk", "新闻标题"),

            // entity.newsheader.newssummary
            new CultureLineSeedItem("entity.newsheader.newssummary", "en-US", "新闻摘要_us", "新闻摘要（用于列表展示）"),
            // entity.newsheader.newssummary
            new CultureLineSeedItem("entity.newsheader.newssummary", "ja-JP", "新闻摘要_jp", "新闻摘要（用于列表展示）"),
            // entity.newsheader.newssummary
            new CultureLineSeedItem("entity.newsheader.newssummary", "zh-CN", "新闻摘要", "新闻摘要（用于列表展示）"),
            // entity.newsheader.newssummary
            new CultureLineSeedItem("entity.newsheader.newssummary", "zh-HK", "新闻摘要_hk", "新闻摘要（用于列表展示）"),

            // entity.newsheader.newstags
            new CultureLineSeedItem("entity.newsheader.newstags", "en-US", "标签_us", "标签（逗号分隔或 JSON 数组存储）"),
            // entity.newsheader.newstags
            new CultureLineSeedItem("entity.newsheader.newstags", "ja-JP", "标签_jp", "标签（逗号分隔或 JSON 数组存储）"),
            // entity.newsheader.newstags
            new CultureLineSeedItem("entity.newsheader.newstags", "zh-CN", "标签", "标签（逗号分隔或 JSON 数组存储）"),
            // entity.newsheader.newstags
            new CultureLineSeedItem("entity.newsheader.newstags", "zh-HK", "标签_hk", "标签（逗号分隔或 JSON 数组存储）"),

            // entity.newsheader.newscontent
            new CultureLineSeedItem("entity.newsheader.newscontent", "en-US", "新闻内容_us", "新闻内容（富文本 HTML；插图随正文存储，无独立附件）"),
            // entity.newsheader.newscontent
            new CultureLineSeedItem("entity.newsheader.newscontent", "ja-JP", "新闻内容_jp", "新闻内容（富文本 HTML；插图随正文存储，无独立附件）"),
            // entity.newsheader.newscontent
            new CultureLineSeedItem("entity.newsheader.newscontent", "zh-CN", "新闻内容", "新闻内容（富文本 HTML；插图随正文存储，无独立附件）"),
            // entity.newsheader.newscontent
            new CultureLineSeedItem("entity.newsheader.newscontent", "zh-HK", "新闻内容_hk", "新闻内容（富文本 HTML；插图随正文存储，无独立附件）"),

            // entity.newsheader.newscoverimage
            new CultureLineSeedItem("entity.newsheader.newscoverimage", "en-US", "新闻封面图片URL_us", "新闻封面图片 URL"),
            // entity.newsheader.newscoverimage
            new CultureLineSeedItem("entity.newsheader.newscoverimage", "ja-JP", "新闻封面图片URL_jp", "新闻封面图片 URL"),
            // entity.newsheader.newscoverimage
            new CultureLineSeedItem("entity.newsheader.newscoverimage", "zh-CN", "新闻封面图片URL", "新闻封面图片 URL"),
            // entity.newsheader.newscoverimage
            new CultureLineSeedItem("entity.newsheader.newscoverimage", "zh-HK", "新闻封面图片URL_hk", "新闻封面图片 URL"),

            // entity.newsheader.newsistop
            new CultureLineSeedItem("entity.newsheader.newsistop", "en-US", "置顶_us", "置顶（字典 sys_yes_no；0=否 1=是）"),
            // entity.newsheader.newsistop
            new CultureLineSeedItem("entity.newsheader.newsistop", "ja-JP", "置顶_jp", "置顶（字典 sys_yes_no；0=否 1=是）"),
            // entity.newsheader.newsistop
            new CultureLineSeedItem("entity.newsheader.newsistop", "zh-CN", "置顶", "置顶（字典 sys_yes_no；0=否 1=是）"),
            // entity.newsheader.newsistop
            new CultureLineSeedItem("entity.newsheader.newsistop", "zh-HK", "置顶_hk", "置顶（字典 sys_yes_no；0=否 1=是）"),

            // entity.newsheader.newsisrecommended
            new CultureLineSeedItem("entity.newsheader.newsisrecommended", "en-US", "推荐_us", "推荐（字典 sys_yes_no；0=否 1=是）"),
            // entity.newsheader.newsisrecommended
            new CultureLineSeedItem("entity.newsheader.newsisrecommended", "ja-JP", "推荐_jp", "推荐（字典 sys_yes_no；0=否 1=是）"),
            // entity.newsheader.newsisrecommended
            new CultureLineSeedItem("entity.newsheader.newsisrecommended", "zh-CN", "推荐", "推荐（字典 sys_yes_no；0=否 1=是）"),
            // entity.newsheader.newsisrecommended
            new CultureLineSeedItem("entity.newsheader.newsisrecommended", "zh-HK", "推荐_hk", "推荐（字典 sys_yes_no；0=否 1=是）"),

            // entity.newsheader.newseffectivetime
            new CultureLineSeedItem("entity.newsheader.newseffectivetime", "en-US", "生效时间_us", "生效时间"),
            // entity.newsheader.newseffectivetime
            new CultureLineSeedItem("entity.newsheader.newseffectivetime", "ja-JP", "生效时间_jp", "生效时间"),
            // entity.newsheader.newseffectivetime
            new CultureLineSeedItem("entity.newsheader.newseffectivetime", "zh-CN", "生效时间", "生效时间"),
            // entity.newsheader.newseffectivetime
            new CultureLineSeedItem("entity.newsheader.newseffectivetime", "zh-HK", "生效时间_hk", "生效时间"),

            // entity.newsheader.newsexpiretime
            new CultureLineSeedItem("entity.newsheader.newsexpiretime", "en-US", "失效时间_us", "失效时间"),
            // entity.newsheader.newsexpiretime
            new CultureLineSeedItem("entity.newsheader.newsexpiretime", "ja-JP", "失效时间_jp", "失效时间"),
            // entity.newsheader.newsexpiretime
            new CultureLineSeedItem("entity.newsheader.newsexpiretime", "zh-CN", "失效时间", "失效时间"),
            // entity.newsheader.newsexpiretime
            new CultureLineSeedItem("entity.newsheader.newsexpiretime", "zh-HK", "失效时间_hk", "失效时间"),

            // entity.newsheader.newsreadcount
            new CultureLineSeedItem("entity.newsheader.newsreadcount", "en-US", "阅读次数_us", "阅读次数"),
            // entity.newsheader.newsreadcount
            new CultureLineSeedItem("entity.newsheader.newsreadcount", "ja-JP", "阅读次数_jp", "阅读次数"),
            // entity.newsheader.newsreadcount
            new CultureLineSeedItem("entity.newsheader.newsreadcount", "zh-CN", "阅读次数", "阅读次数"),
            // entity.newsheader.newsreadcount
            new CultureLineSeedItem("entity.newsheader.newsreadcount", "zh-HK", "阅读次数_hk", "阅读次数"),

            // entity.newsheader.newslikecount
            new CultureLineSeedItem("entity.newsheader.newslikecount", "en-US", "点赞次数_us", "点赞次数"),
            // entity.newsheader.newslikecount
            new CultureLineSeedItem("entity.newsheader.newslikecount", "ja-JP", "点赞次数_jp", "点赞次数"),
            // entity.newsheader.newslikecount
            new CultureLineSeedItem("entity.newsheader.newslikecount", "zh-CN", "点赞次数", "点赞次数"),
            // entity.newsheader.newslikecount
            new CultureLineSeedItem("entity.newsheader.newslikecount", "zh-HK", "点赞次数_hk", "点赞次数"),

            // entity.newsheader.newscommentcount
            new CultureLineSeedItem("entity.newsheader.newscommentcount", "en-US", "评论次数_us", "评论次数"),
            // entity.newsheader.newscommentcount
            new CultureLineSeedItem("entity.newsheader.newscommentcount", "ja-JP", "评论次数_jp", "评论次数"),
            // entity.newsheader.newscommentcount
            new CultureLineSeedItem("entity.newsheader.newscommentcount", "zh-CN", "评论次数", "评论次数"),
            // entity.newsheader.newscommentcount
            new CultureLineSeedItem("entity.newsheader.newscommentcount", "zh-HK", "评论次数_hk", "评论次数"),

            // entity.newsheader.newsfavoritecount
            new CultureLineSeedItem("entity.newsheader.newsfavoritecount", "en-US", "收藏次数_us", "收藏次数"),
            // entity.newsheader.newsfavoritecount
            new CultureLineSeedItem("entity.newsheader.newsfavoritecount", "ja-JP", "收藏次数_jp", "收藏次数"),
            // entity.newsheader.newsfavoritecount
            new CultureLineSeedItem("entity.newsheader.newsfavoritecount", "zh-CN", "收藏次数", "收藏次数"),
            // entity.newsheader.newsfavoritecount
            new CultureLineSeedItem("entity.newsheader.newsfavoritecount", "zh-HK", "收藏次数_hk", "收藏次数"),

            // entity.newsheader.newssharecount
            new CultureLineSeedItem("entity.newsheader.newssharecount", "en-US", "分享次数_us", "分享次数"),
            // entity.newsheader.newssharecount
            new CultureLineSeedItem("entity.newsheader.newssharecount", "ja-JP", "分享次数_jp", "分享次数"),
            // entity.newsheader.newssharecount
            new CultureLineSeedItem("entity.newsheader.newssharecount", "zh-CN", "分享次数", "分享次数"),
            // entity.newsheader.newssharecount
            new CultureLineSeedItem("entity.newsheader.newssharecount", "zh-HK", "分享次数_hk", "分享次数"),

            // entity.newsheader.deptid
            new CultureLineSeedItem("entity.newsheader.deptid", "en-US", "发布部门ID_us", "发布部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.newsheader.deptid
            new CultureLineSeedItem("entity.newsheader.deptid", "ja-JP", "发布部门ID_jp", "发布部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.newsheader.deptid
            new CultureLineSeedItem("entity.newsheader.deptid", "zh-CN", "发布部门ID", "发布部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.newsheader.deptid
            new CultureLineSeedItem("entity.newsheader.deptid", "zh-HK", "发布部门ID_hk", "发布部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.newsheader.deptname
            new CultureLineSeedItem("entity.newsheader.deptname", "en-US", "发布部门名称_us", "发布部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newsheader.deptname
            new CultureLineSeedItem("entity.newsheader.deptname", "ja-JP", "发布部门名称_jp", "发布部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newsheader.deptname
            new CultureLineSeedItem("entity.newsheader.deptname", "zh-CN", "发布部门名称", "发布部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newsheader.deptname
            new CultureLineSeedItem("entity.newsheader.deptname", "zh-HK", "发布部门名称_hk", "发布部门名称（冗余：按对应 Id 取主数据名称联动）"),

            // entity.newsheader.publisherid
            new CultureLineSeedItem("entity.newsheader.publisherid", "en-US", "发布人ID_us", "发布人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newsheader.publisherid
            new CultureLineSeedItem("entity.newsheader.publisherid", "ja-JP", "发布人ID_jp", "发布人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newsheader.publisherid
            new CultureLineSeedItem("entity.newsheader.publisherid", "zh-CN", "发布人ID", "发布人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.newsheader.publisherid
            new CultureLineSeedItem("entity.newsheader.publisherid", "zh-HK", "发布人ID_hk", "发布人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.newsheader.publishername
            new CultureLineSeedItem("entity.newsheader.publishername", "en-US", "发布人姓名_us", "发布人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newsheader.publishername
            new CultureLineSeedItem("entity.newsheader.publishername", "ja-JP", "发布人姓名_jp", "发布人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newsheader.publishername
            new CultureLineSeedItem("entity.newsheader.publishername", "zh-CN", "发布人姓名", "发布人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.newsheader.publishername
            new CultureLineSeedItem("entity.newsheader.publishername", "zh-HK", "发布人姓名_hk", "发布人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.newsheader.newspublishtime
            new CultureLineSeedItem("entity.newsheader.newspublishtime", "en-US", "发布时间_us", "发布时间"),
            // entity.newsheader.newspublishtime
            new CultureLineSeedItem("entity.newsheader.newspublishtime", "ja-JP", "发布时间_jp", "发布时间"),
            // entity.newsheader.newspublishtime
            new CultureLineSeedItem("entity.newsheader.newspublishtime", "zh-CN", "发布时间", "发布时间"),
            // entity.newsheader.newspublishtime
            new CultureLineSeedItem("entity.newsheader.newspublishtime", "zh-HK", "发布时间_hk", "发布时间"),

            // entity.newsheader.targetscope
            new CultureLineSeedItem("entity.newsheader.targetscope", "en-US", "目标范围_us", "目标范围（字典 sys_publish_scope；0=全部 1=指定部门 2=指定用户）"),
            // entity.newsheader.targetscope
            new CultureLineSeedItem("entity.newsheader.targetscope", "ja-JP", "目标范围_jp", "目标范围（字典 sys_publish_scope；0=全部 1=指定部门 2=指定用户）"),
            // entity.newsheader.targetscope
            new CultureLineSeedItem("entity.newsheader.targetscope", "zh-CN", "目标范围", "目标范围（字典 sys_publish_scope；0=全部 1=指定部门 2=指定用户）"),
            // entity.newsheader.targetscope
            new CultureLineSeedItem("entity.newsheader.targetscope", "zh-HK", "目标范围_hk", "目标范围（字典 sys_publish_scope；0=全部 1=指定部门 2=指定用户）"),

            // entity.newsheader.targetdepartments
            new CultureLineSeedItem("entity.newsheader.targetdepartments", "en-US", "目标部门编码_us", "目标部门编码（多个用逗号分隔；TargetScope=1 时使用）"),
            // entity.newsheader.targetdepartments
            new CultureLineSeedItem("entity.newsheader.targetdepartments", "ja-JP", "目标部门编码_jp", "目标部门编码（多个用逗号分隔；TargetScope=1 时使用）"),
            // entity.newsheader.targetdepartments
            new CultureLineSeedItem("entity.newsheader.targetdepartments", "zh-CN", "目标部门编码", "目标部门编码（多个用逗号分隔；TargetScope=1 时使用）"),
            // entity.newsheader.targetdepartments
            new CultureLineSeedItem("entity.newsheader.targetdepartments", "zh-HK", "目标部门编码_hk", "目标部门编码（多个用逗号分隔；TargetScope=1 时使用）"),

            // entity.newsheader.targetusers
            new CultureLineSeedItem("entity.newsheader.targetusers", "en-US", "目标用户名_us", "目标用户名（多个用逗号分隔；TargetScope=2 时使用；关联 TaktUser.UserName）"),
            // entity.newsheader.targetusers
            new CultureLineSeedItem("entity.newsheader.targetusers", "ja-JP", "目标用户名_jp", "目标用户名（多个用逗号分隔；TargetScope=2 时使用；关联 TaktUser.UserName）"),
            // entity.newsheader.targetusers
            new CultureLineSeedItem("entity.newsheader.targetusers", "zh-CN", "目标用户名", "目标用户名（多个用逗号分隔；TargetScope=2 时使用；关联 TaktUser.UserName）"),
            // entity.newsheader.targetusers
            new CultureLineSeedItem("entity.newsheader.targetusers", "zh-HK", "目标用户名_hk", "目标用户名（多个用逗号分隔；TargetScope=2 时使用；关联 TaktUser.UserName）"),

            // entity.newsheader.sortorder
            new CultureLineSeedItem("entity.newsheader.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.newsheader.sortorder
            new CultureLineSeedItem("entity.newsheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.newsheader.sortorder
            new CultureLineSeedItem("entity.newsheader.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.newsheader.sortorder
            new CultureLineSeedItem("entity.newsheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.newsheader.newsstatus
            new CultureLineSeedItem("entity.newsheader.newsstatus", "en-US", "新闻状态_us", "新闻状态（字典 sys_publish_status；0=草稿 1=已发布 2=已撤回 3=已过期）"),
            // entity.newsheader.newsstatus
            new CultureLineSeedItem("entity.newsheader.newsstatus", "ja-JP", "新闻状态_jp", "新闻状态（字典 sys_publish_status；0=草稿 1=已发布 2=已撤回 3=已过期）"),
            // entity.newsheader.newsstatus
            new CultureLineSeedItem("entity.newsheader.newsstatus", "zh-CN", "新闻状态", "新闻状态（字典 sys_publish_status；0=草稿 1=已发布 2=已撤回 3=已过期）"),
            // entity.newsheader.newsstatus
            new CultureLineSeedItem("entity.newsheader.newsstatus", "zh-HK", "新闻状态_hk", "新闻状态（字典 sys_publish_status；0=草稿 1=已发布 2=已撤回 3=已过期）"),

            // entity.newsheader.comments
            new CultureLineSeedItem("entity.newsheader.comments", "en-US", "新闻评论列表_us", "新闻评论列表（主子表关系）"),
            // entity.newsheader.comments
            new CultureLineSeedItem("entity.newsheader.comments", "ja-JP", "新闻评论列表_jp", "新闻评论列表（主子表关系）"),
            // entity.newsheader.comments
            new CultureLineSeedItem("entity.newsheader.comments", "zh-CN", "新闻评论列表", "新闻评论列表（主子表关系）"),
            // entity.newsheader.comments
            new CultureLineSeedItem("entity.newsheader.comments", "zh-HK", "新闻评论列表_hk", "新闻评论列表（主子表关系）"),

            // entity.newsheader.likes
            new CultureLineSeedItem("entity.newsheader.likes", "en-US", "新闻点赞记录列表_us", "新闻点赞记录列表（主子表关系）"),
            // entity.newsheader.likes
            new CultureLineSeedItem("entity.newsheader.likes", "ja-JP", "新闻点赞记录列表_jp", "新闻点赞记录列表（主子表关系）"),
            // entity.newsheader.likes
            new CultureLineSeedItem("entity.newsheader.likes", "zh-CN", "新闻点赞记录列表", "新闻点赞记录列表（主子表关系）"),
            // entity.newsheader.likes
            new CultureLineSeedItem("entity.newsheader.likes", "zh-HK", "新闻点赞记录列表_hk", "新闻点赞记录列表（主子表关系）"),

            // entity.newsheader.reads
            new CultureLineSeedItem("entity.newsheader.reads", "en-US", "新闻阅读记录列表_us", "新闻阅读记录列表（主子表关系）"),
            // entity.newsheader.reads
            new CultureLineSeedItem("entity.newsheader.reads", "ja-JP", "新闻阅读记录列表_jp", "新闻阅读记录列表（主子表关系）"),
            // entity.newsheader.reads
            new CultureLineSeedItem("entity.newsheader.reads", "zh-CN", "新闻阅读记录列表", "新闻阅读记录列表（主子表关系）"),
            // entity.newsheader.reads
            new CultureLineSeedItem("entity.newsheader.reads", "zh-HK", "新闻阅读记录列表_hk", "新闻阅读记录列表（主子表关系）"),

            // entity.newsheader.favorites
            new CultureLineSeedItem("entity.newsheader.favorites", "en-US", "新闻收藏记录列表_us", "新闻收藏记录列表（主子表关系）"),
            // entity.newsheader.favorites
            new CultureLineSeedItem("entity.newsheader.favorites", "ja-JP", "新闻收藏记录列表_jp", "新闻收藏记录列表（主子表关系）"),
            // entity.newsheader.favorites
            new CultureLineSeedItem("entity.newsheader.favorites", "zh-CN", "新闻收藏记录列表", "新闻收藏记录列表（主子表关系）"),
            // entity.newsheader.favorites
            new CultureLineSeedItem("entity.newsheader.favorites", "zh-HK", "新闻收藏记录列表_hk", "新闻收藏记录列表（主子表关系）"),

            // entity.newsheader.shares
            new CultureLineSeedItem("entity.newsheader.shares", "en-US", "新闻分享记录列表_us", "新闻分享记录列表（主子表关系）"),
            // entity.newsheader.shares
            new CultureLineSeedItem("entity.newsheader.shares", "ja-JP", "新闻分享记录列表_jp", "新闻分享记录列表（主子表关系）"),
            // entity.newsheader.shares
            new CultureLineSeedItem("entity.newsheader.shares", "zh-CN", "新闻分享记录列表", "新闻分享记录列表（主子表关系）"),
            // entity.newsheader.shares
            new CultureLineSeedItem("entity.newsheader.shares", "zh-HK", "新闻分享记录列表_hk", "新闻分享记录列表（主子表关系）"),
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
