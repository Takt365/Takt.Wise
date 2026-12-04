// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.HelpDesk
// 文件名称：TaktHelpTicketReplyI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktHelpTicketReply 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktHelpTicketReply 实体国际化翻译种子（键前缀 entity.helpticketreply.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktHelpTicketReplyI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktHelpTicketReply 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 helpticketreply 实体翻译...", tenantCode);

        foreach (var item in GetHelpTicketReplyTranslations())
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

        TaktLogger.Information("TaktHelpTicketReply 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktHelpTicketReply 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.helpticketreply._self / entity.helpticketreply.{{field}}；ResourceGroup=HelpDesk；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetHelpTicketReplyTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.helpticketreply._self
            new CultureLineSeedItem("entity.helpticketreply._self", "en-US", "Help Ticket Reply Information_us", "实体名称"),
            // entity.helpticketreply._self
            new CultureLineSeedItem("entity.helpticketreply._self", "ja-JP", "工单回复信息_jp", "实体名称"),
            // entity.helpticketreply._self
            new CultureLineSeedItem("entity.helpticketreply._self", "zh-CN", "工单回复信息", "实体名称"),
            // entity.helpticketreply._self
            new CultureLineSeedItem("entity.helpticketreply._self", "zh-HK", "工单回复信息_hk", "实体名称"),

            // entity.helpticketreply.helpticketheaderid
            new CultureLineSeedItem("entity.helpticketreply.helpticketheaderid", "en-US", "工单ID_us", "工单 ID（选项 TaktHelpTicketHeaders/options；DictValue=Id）"),
            // entity.helpticketreply.helpticketheaderid
            new CultureLineSeedItem("entity.helpticketreply.helpticketheaderid", "ja-JP", "工单ID_jp", "工单 ID（选项 TaktHelpTicketHeaders/options；DictValue=Id）"),
            // entity.helpticketreply.helpticketheaderid
            new CultureLineSeedItem("entity.helpticketreply.helpticketheaderid", "zh-CN", "工单ID", "工单 ID（选项 TaktHelpTicketHeaders/options；DictValue=Id）"),
            // entity.helpticketreply.helpticketheaderid
            new CultureLineSeedItem("entity.helpticketreply.helpticketheaderid", "zh-HK", "工单ID_hk", "工单 ID（选项 TaktHelpTicketHeaders/options；DictValue=Id）"),

            // entity.helpticketreply.authortype
            new CultureLineSeedItem("entity.helpticketreply.authortype", "en-US", "作者类型_us", "作者类型（字典 routine_help_desk_ticket_reply_author_type；0=客服 1=用户 2=系统）"),
            // entity.helpticketreply.authortype
            new CultureLineSeedItem("entity.helpticketreply.authortype", "ja-JP", "作者类型_jp", "作者类型（字典 routine_help_desk_ticket_reply_author_type；0=客服 1=用户 2=系统）"),
            // entity.helpticketreply.authortype
            new CultureLineSeedItem("entity.helpticketreply.authortype", "zh-CN", "作者类型", "作者类型（字典 routine_help_desk_ticket_reply_author_type；0=客服 1=用户 2=系统）"),
            // entity.helpticketreply.authortype
            new CultureLineSeedItem("entity.helpticketreply.authortype", "zh-HK", "作者类型_hk", "作者类型（字典 routine_help_desk_ticket_reply_author_type；0=客服 1=用户 2=系统）"),

            // entity.helpticketreply.authorid
            new CultureLineSeedItem("entity.helpticketreply.authorid", "en-US", "作者用户ID_us", "作者 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketreply.authorid
            new CultureLineSeedItem("entity.helpticketreply.authorid", "ja-JP", "作者用户ID_jp", "作者 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketreply.authorid
            new CultureLineSeedItem("entity.helpticketreply.authorid", "zh-CN", "作者用户ID", "作者 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketreply.authorid
            new CultureLineSeedItem("entity.helpticketreply.authorid", "zh-HK", "作者用户ID_hk", "作者 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.helpticketreply.authorname
            new CultureLineSeedItem("entity.helpticketreply.authorname", "en-US", "作者姓名_us", "作者姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketreply.authorname
            new CultureLineSeedItem("entity.helpticketreply.authorname", "ja-JP", "作者姓名_jp", "作者姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketreply.authorname
            new CultureLineSeedItem("entity.helpticketreply.authorname", "zh-CN", "作者姓名", "作者姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketreply.authorname
            new CultureLineSeedItem("entity.helpticketreply.authorname", "zh-HK", "作者姓名_hk", "作者姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.helpticketreply.ticketreplycontent
            new CultureLineSeedItem("entity.helpticketreply.ticketreplycontent", "en-US", "回复内容_us", "回复内容"),
            // entity.helpticketreply.ticketreplycontent
            new CultureLineSeedItem("entity.helpticketreply.ticketreplycontent", "ja-JP", "回复内容_jp", "回复内容"),
            // entity.helpticketreply.ticketreplycontent
            new CultureLineSeedItem("entity.helpticketreply.ticketreplycontent", "zh-CN", "回复内容", "回复内容"),
            // entity.helpticketreply.ticketreplycontent
            new CultureLineSeedItem("entity.helpticketreply.ticketreplycontent", "zh-HK", "回复内容_hk", "回复内容"),

            // entity.helpticketreply.attachments
            new CultureLineSeedItem("entity.helpticketreply.attachments", "en-US", "附件JSON_us", "附件（JSON 列表形式，由 TaktFile 统一上传到服务器）"),
            // entity.helpticketreply.attachments
            new CultureLineSeedItem("entity.helpticketreply.attachments", "ja-JP", "附件JSON_jp", "附件（JSON 列表形式，由 TaktFile 统一上传到服务器）"),
            // entity.helpticketreply.attachments
            new CultureLineSeedItem("entity.helpticketreply.attachments", "zh-CN", "附件JSON", "附件（JSON 列表形式，由 TaktFile 统一上传到服务器）"),
            // entity.helpticketreply.attachments
            new CultureLineSeedItem("entity.helpticketreply.attachments", "zh-HK", "附件JSON_hk", "附件（JSON 列表形式，由 TaktFile 统一上传到服务器）"),

            // entity.helpticketreply.isinternal
            new CultureLineSeedItem("entity.helpticketreply.isinternal", "en-US", "是否内部备注_us", "是否内部备注（字典 sys_yes_no；0=否 1=是；仅客服可见）"),
            // entity.helpticketreply.isinternal
            new CultureLineSeedItem("entity.helpticketreply.isinternal", "ja-JP", "是否内部备注_jp", "是否内部备注（字典 sys_yes_no；0=否 1=是；仅客服可见）"),
            // entity.helpticketreply.isinternal
            new CultureLineSeedItem("entity.helpticketreply.isinternal", "zh-CN", "是否内部备注", "是否内部备注（字典 sys_yes_no；0=否 1=是；仅客服可见）"),
            // entity.helpticketreply.isinternal
            new CultureLineSeedItem("entity.helpticketreply.isinternal", "zh-HK", "是否内部备注_hk", "是否内部备注（字典 sys_yes_no；0=否 1=是；仅客服可见）"),

            // entity.helpticketreply.helpticketheader
            new CultureLineSeedItem("entity.helpticketreply.helpticketheader", "en-US", "工单_us", "工单（主表）"),
            // entity.helpticketreply.helpticketheader
            new CultureLineSeedItem("entity.helpticketreply.helpticketheader", "ja-JP", "工单_jp", "工单（主表）"),
            // entity.helpticketreply.helpticketheader
            new CultureLineSeedItem("entity.helpticketreply.helpticketheader", "zh-CN", "工单", "工单（主表）"),
            // entity.helpticketreply.helpticketheader
            new CultureLineSeedItem("entity.helpticketreply.helpticketheader", "zh-HK", "工单_hk", "工单（主表）"),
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
