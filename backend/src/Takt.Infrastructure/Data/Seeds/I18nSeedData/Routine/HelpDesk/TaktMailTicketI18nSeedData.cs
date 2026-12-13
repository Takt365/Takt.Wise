// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.HelpDesk
// 文件名称：TaktMailTicketI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMailTicket 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMailTicket 实体国际化翻译种子（键前缀 entity.mailticket.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMailTicketI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMailTicket 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mailticket 实体翻译...", tenantCode);

        foreach (var item in GetMailTicketTranslations())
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

        TaktLogger.Information("TaktMailTicket 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMailTicket 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mailticket._self / entity.mailticket.{{field}}；ResourceGroup=HelpDesk；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMailTicketTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mailticket._self
            new CultureLineSeedItem("entity.mailticket._self", "en-US", "Mail Ticket_us", "实体名称"),
            // entity.mailticket._self
            new CultureLineSeedItem("entity.mailticket._self", "ja-JP", "メール工票_jp", "实体名称"),
            // entity.mailticket._self
            new CultureLineSeedItem("entity.mailticket._self", "zh-CN", "邮件工单", "实体名称"),
            // entity.mailticket._self
            new CultureLineSeedItem("entity.mailticket._self", "zh-HK", "郵件工單_hk", "实体名称"),

            // entity.mailticket.emailaddr
            new CultureLineSeedItem("entity.mailticket.emailaddr", "en-US", "邮件地址_us", "邮件地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）"),
            // entity.mailticket.emailaddr
            new CultureLineSeedItem("entity.mailticket.emailaddr", "ja-JP", "邮件地址_jp", "邮件地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）"),
            // entity.mailticket.emailaddr
            new CultureLineSeedItem("entity.mailticket.emailaddr", "zh-CN", "邮件地址", "邮件地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）"),
            // entity.mailticket.emailaddr
            new CultureLineSeedItem("entity.mailticket.emailaddr", "zh-HK", "邮件地址_hk", "邮件地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）"),

            // entity.mailticket.emailpasswordhash（ColumnDescription=邮件密码；哈希细节仅 ContextNote）
            new CultureLineSeedItem("entity.mailticket.emailpasswordhash", "en-US", "邮件密码_us", "邮件密码（仅存服务层哈希后的密文，禁止明文落库；Length=255：与用户密码哈希列一致）"),
            // entity.mailticket.emailpasswordhash
            new CultureLineSeedItem("entity.mailticket.emailpasswordhash", "ja-JP", "邮件密码_jp", "邮件密码（仅存服务层哈希后的密文，禁止明文落库；Length=255：与用户密码哈希列一致）"),
            // entity.mailticket.emailpasswordhash
            new CultureLineSeedItem("entity.mailticket.emailpasswordhash", "zh-CN", "邮件密码", "邮件密码（仅存服务层哈希后的密文，禁止明文落库；Length=255：与用户密码哈希列一致）"),
            // entity.mailticket.emailpasswordhash
            new CultureLineSeedItem("entity.mailticket.emailpasswordhash", "zh-HK", "郵件密碼_hk", "邮件密码（仅存服务层哈希后的密文，禁止明文落库；Length=255：与用户密码哈希列一致）"),

            // entity.mailticket.emailexpiredays
            new CultureLineSeedItem("entity.mailticket.emailexpiredays", "en-US", "过期天数_us", "邮件密码过期天数（0=永不过期；默认 180 天）"),
            // entity.mailticket.emailexpiredays
            new CultureLineSeedItem("entity.mailticket.emailexpiredays", "ja-JP", "过期天数_jp", "邮件密码过期天数（0=永不过期；默认 180 天）"),
            // entity.mailticket.emailexpiredays
            new CultureLineSeedItem("entity.mailticket.emailexpiredays", "zh-CN", "过期天数", "邮件密码过期天数（0=永不过期；默认 180 天）"),
            // entity.mailticket.emailexpiredays
            new CultureLineSeedItem("entity.mailticket.emailexpiredays", "zh-HK", "过期天数_hk", "邮件密码过期天数（0=永不过期；默认 180 天）"),

            // entity.mailticket.emaileffectiveat
            new CultureLineSeedItem("entity.mailticket.emaileffectiveat", "en-US", "生效时间_us", "邮件密码生效时间（新密码开始使用的时间；每次设置或修改密码时写入，手工新增/修改/导入为当前时间，批量重置为重置弹窗所选生效时间；密码到期日=本时间+EmailExpireDays）"),
            // entity.mailticket.emaileffectiveat
            new CultureLineSeedItem("entity.mailticket.emaileffectiveat", "ja-JP", "生效时间_jp", "邮件密码生效时间（新密码开始使用的时间；每次设置或修改密码时写入，手工新增/修改/导入为当前时间，批量重置为重置弹窗所选生效时间；密码到期日=本时间+EmailExpireDays）"),
            // entity.mailticket.emaileffectiveat
            new CultureLineSeedItem("entity.mailticket.emaileffectiveat", "zh-CN", "生效时间", "邮件密码生效时间（新密码开始使用的时间；每次设置或修改密码时写入，手工新增/修改/导入为当前时间，批量重置为重置弹窗所选生效时间；密码到期日=本时间+EmailExpireDays）"),
            // entity.mailticket.emaileffectiveat
            new CultureLineSeedItem("entity.mailticket.emaileffectiveat", "zh-HK", "生效时间_hk", "邮件密码生效时间（新密码开始使用的时间；每次设置或修改密码时写入，手工新增/修改/导入为当前时间，批量重置为重置弹窗所选生效时间；密码到期日=本时间+EmailExpireDays）"),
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
