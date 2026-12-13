// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.HelpDesk
// 文件名称：TaktMailTicketHistoryI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMailTicketHistory 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMailTicketHistory 实体国际化翻译种子（键前缀 entity.mailtickethistory.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMailTicketHistoryI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMailTicketHistory 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mailtickethistory 实体翻译...", tenantCode);

        foreach (var item in GetMailTicketHistoryTranslations())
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

        TaktLogger.Information("TaktMailTicketHistory 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMailTicketHistory 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mailtickethistory._self / entity.mailtickethistory.{{field}}；ResourceGroup=HelpDesk；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMailTicketHistoryTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mailtickethistory._self
            new CultureLineSeedItem("entity.mailtickethistory._self", "en-US", "Help Mail Password History Information_us", "实体名称"),
            // entity.mailtickethistory._self
            new CultureLineSeedItem("entity.mailtickethistory._self", "ja-JP", "服务台邮件密码历史信息_jp", "实体名称"),
            // entity.mailtickethistory._self
            new CultureLineSeedItem("entity.mailtickethistory._self", "zh-CN", "服务台邮件密码历史信息", "实体名称"),
            // entity.mailtickethistory._self
            new CultureLineSeedItem("entity.mailtickethistory._self", "zh-HK", "服务台邮件密码历史信息_hk", "实体名称"),

            // entity.mailtickethistory.mailticketid
            new CultureLineSeedItem("entity.mailtickethistory.mailticketid", "en-US", "邮件工单ID_us", "邮件工单ID（关联 TaktMailTicket）"),
            // entity.mailtickethistory.mailticketid
            new CultureLineSeedItem("entity.mailtickethistory.mailticketid", "ja-JP", "邮件工单ID_jp", "邮件工单ID（关联 TaktMailTicket）"),
            // entity.mailtickethistory.mailticketid
            new CultureLineSeedItem("entity.mailtickethistory.mailticketid", "zh-CN", "邮件工单ID", "邮件工单ID（关联 TaktMailTicket）"),
            // entity.mailtickethistory.mailticketid
            new CultureLineSeedItem("entity.mailtickethistory.mailticketid", "zh-HK", "郵件工單ID_hk", "邮件工单ID（关联 TaktMailTicket）"),

            // entity.mailtickethistory.emailaddr
            new CultureLineSeedItem("entity.mailtickethistory.emailaddr", "en-US", "邮件地址_us", "邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）"),
            // entity.mailtickethistory.emailaddr
            new CultureLineSeedItem("entity.mailtickethistory.emailaddr", "ja-JP", "邮件地址_jp", "邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）"),
            // entity.mailtickethistory.emailaddr
            new CultureLineSeedItem("entity.mailtickethistory.emailaddr", "zh-CN", "邮件地址", "邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）"),
            // entity.mailtickethistory.emailaddr
            new CultureLineSeedItem("entity.mailtickethistory.emailaddr", "zh-HK", "邮件地址_hk", "邮件地址（冗余：按 MailTicketId 取 TaktMailTicket.EmailAddr 写入；Length=100：与主表一致）"),

            // entity.mailtickethistory.emailpasswordhash
            new CultureLineSeedItem("entity.mailtickethistory.emailpasswordhash", "en-US", "邮件密码_us", "邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）"),
            // entity.mailtickethistory.emailpasswordhash
            new CultureLineSeedItem("entity.mailtickethistory.emailpasswordhash", "ja-JP", "邮件密码_jp", "邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）"),
            // entity.mailtickethistory.emailpasswordhash
            new CultureLineSeedItem("entity.mailtickethistory.emailpasswordhash", "zh-CN", "邮件密码", "邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）"),
            // entity.mailtickethistory.emailpasswordhash
            new CultureLineSeedItem("entity.mailtickethistory.emailpasswordhash", "zh-HK", "郵件密碼_hk", "邮件密码（历史快照；与 TaktMailTicket.EmailPasswordHash 同一存储方式，仅存密文，禁止明文落库；设置时间即基类 CreatedAt；Length=255）"),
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
