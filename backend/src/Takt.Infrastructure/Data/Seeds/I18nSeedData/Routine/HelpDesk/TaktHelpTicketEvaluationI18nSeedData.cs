// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.HelpDesk
// 文件名称：TaktHelpTicketEvaluationI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktHelpTicketEvaluation 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktHelpTicketEvaluation 实体国际化翻译种子（键前缀 entity.helpticketevaluation.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktHelpTicketEvaluationI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktHelpTicketEvaluation 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 helpticketevaluation 实体翻译...", tenantCode);

        foreach (var item in GetHelpTicketEvaluationTranslations())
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

        TaktLogger.Information("TaktHelpTicketEvaluation 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktHelpTicketEvaluation 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.helpticketevaluation._self / entity.helpticketevaluation.{{field}}；ResourceGroup=HelpDesk；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetHelpTicketEvaluationTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.helpticketevaluation._self
            new CultureLineSeedItem("entity.helpticketevaluation._self", "en-US", "Help Ticket Evaluation Information_us", "实体名称"),
            // entity.helpticketevaluation._self
            new CultureLineSeedItem("entity.helpticketevaluation._self", "ja-JP", "工单服务评价信息_jp", "实体名称"),
            // entity.helpticketevaluation._self
            new CultureLineSeedItem("entity.helpticketevaluation._self", "zh-CN", "工单服务评价信息", "实体名称"),
            // entity.helpticketevaluation._self
            new CultureLineSeedItem("entity.helpticketevaluation._self", "zh-HK", "工单服务评价信息_hk", "实体名称"),

            // entity.helpticketevaluation.helpticketheaderid
            new CultureLineSeedItem("entity.helpticketevaluation.helpticketheaderid", "en-US", "工单ID_us", "工单 ID（选项 TaktHelpTicketHeaders/options；DictValue=Id）"),
            // entity.helpticketevaluation.helpticketheaderid
            new CultureLineSeedItem("entity.helpticketevaluation.helpticketheaderid", "ja-JP", "工单ID_jp", "工单 ID（选项 TaktHelpTicketHeaders/options；DictValue=Id）"),
            // entity.helpticketevaluation.helpticketheaderid
            new CultureLineSeedItem("entity.helpticketevaluation.helpticketheaderid", "zh-CN", "工单ID", "工单 ID（选项 TaktHelpTicketHeaders/options；DictValue=Id）"),
            // entity.helpticketevaluation.helpticketheaderid
            new CultureLineSeedItem("entity.helpticketevaluation.helpticketheaderid", "zh-HK", "工单ID_hk", "工单 ID（选项 TaktHelpTicketHeaders/options；DictValue=Id）"),

            // entity.helpticketevaluation.score
            new CultureLineSeedItem("entity.helpticketevaluation.score", "en-US", "综合评分_us", "综合评分"),
            // entity.helpticketevaluation.score
            new CultureLineSeedItem("entity.helpticketevaluation.score", "ja-JP", "综合评分_jp", "综合评分"),
            // entity.helpticketevaluation.score
            new CultureLineSeedItem("entity.helpticketevaluation.score", "zh-CN", "综合评分", "综合评分"),
            // entity.helpticketevaluation.score
            new CultureLineSeedItem("entity.helpticketevaluation.score", "zh-HK", "综合评分_hk", "综合评分"),

            // entity.helpticketevaluation.comment
            new CultureLineSeedItem("entity.helpticketevaluation.comment", "en-US", "评价内容_us", "评价内容"),
            // entity.helpticketevaluation.comment
            new CultureLineSeedItem("entity.helpticketevaluation.comment", "ja-JP", "评价内容_jp", "评价内容"),
            // entity.helpticketevaluation.comment
            new CultureLineSeedItem("entity.helpticketevaluation.comment", "zh-CN", "评价内容", "评价内容"),
            // entity.helpticketevaluation.comment
            new CultureLineSeedItem("entity.helpticketevaluation.comment", "zh-HK", "评价内容_hk", "评价内容"),

            // entity.helpticketevaluation.evaluatorid
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatorid", "en-US", "评价人ID_us", "评价人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketevaluation.evaluatorid
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatorid", "ja-JP", "评价人ID_jp", "评价人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketevaluation.evaluatorid
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatorid", "zh-CN", "评价人ID", "评价人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketevaluation.evaluatorid
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatorid", "zh-HK", "评价人ID_hk", "评价人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.helpticketevaluation.evaluatorname
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatorname", "en-US", "评价人姓名_us", "评价人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketevaluation.evaluatorname
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatorname", "ja-JP", "评价人姓名_jp", "评价人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketevaluation.evaluatorname
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatorname", "zh-CN", "评价人姓名", "评价人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketevaluation.evaluatorname
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatorname", "zh-HK", "评价人姓名_hk", "评价人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.helpticketevaluation.evaluatedat
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatedat", "en-US", "评价时间_us", "评价时间"),
            // entity.helpticketevaluation.evaluatedat
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatedat", "ja-JP", "评价时间_jp", "评价时间"),
            // entity.helpticketevaluation.evaluatedat
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatedat", "zh-CN", "评价时间", "评价时间"),
            // entity.helpticketevaluation.evaluatedat
            new CultureLineSeedItem("entity.helpticketevaluation.evaluatedat", "zh-HK", "评价时间_hk", "评价时间"),

            // entity.helpticketevaluation.helpticketheader
            new CultureLineSeedItem("entity.helpticketevaluation.helpticketheader", "en-US", "工单_us", "工单（主表）"),
            // entity.helpticketevaluation.helpticketheader
            new CultureLineSeedItem("entity.helpticketevaluation.helpticketheader", "ja-JP", "工单_jp", "工单（主表）"),
            // entity.helpticketevaluation.helpticketheader
            new CultureLineSeedItem("entity.helpticketevaluation.helpticketheader", "zh-CN", "工单", "工单（主表）"),
            // entity.helpticketevaluation.helpticketheader
            new CultureLineSeedItem("entity.helpticketevaluation.helpticketheader", "zh-HK", "工单_hk", "工单（主表）"),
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
