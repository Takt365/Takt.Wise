// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.HelpDesk
// 文件名称：TaktHelpTicketCategoryAssignI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktHelpTicketCategoryAssign 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktHelpTicketCategoryAssign 实体国际化翻译种子（键前缀 entity.helpticketcategoryassign.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktHelpTicketCategoryAssignI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktHelpTicketCategoryAssign 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 helpticketcategoryassign 实体翻译...", tenantCode);

        foreach (var item in GetHelpTicketCategoryAssignTranslations())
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

        TaktLogger.Information("TaktHelpTicketCategoryAssign 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktHelpTicketCategoryAssign 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.helpticketcategoryassign._self / entity.helpticketcategoryassign.{{field}}；ResourceGroup=HelpDesk；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetHelpTicketCategoryAssignTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.helpticketcategoryassign._self
            new CultureLineSeedItem("entity.helpticketcategoryassign._self", "en-US", "Help Ticket Category Assign Information_us", "实体名称"),
            // entity.helpticketcategoryassign._self
            new CultureLineSeedItem("entity.helpticketcategoryassign._self", "ja-JP", "工单分类默认处理人信息_jp", "实体名称"),
            // entity.helpticketcategoryassign._self
            new CultureLineSeedItem("entity.helpticketcategoryassign._self", "zh-CN", "工单分类默认处理人信息", "实体名称"),
            // entity.helpticketcategoryassign._self
            new CultureLineSeedItem("entity.helpticketcategoryassign._self", "zh-HK", "工单分类默认处理人信息_hk", "实体名称"),

            // entity.helpticketcategoryassign.categorycode
            new CultureLineSeedItem("entity.helpticketcategoryassign.categorycode", "en-US", "分类编码_us", "分类编码（业务编码；与 TaktHelpTicketHeader.CategoryCode 一致）"),
            // entity.helpticketcategoryassign.categorycode
            new CultureLineSeedItem("entity.helpticketcategoryassign.categorycode", "ja-JP", "分类编码_jp", "分类编码（业务编码；与 TaktHelpTicketHeader.CategoryCode 一致）"),
            // entity.helpticketcategoryassign.categorycode
            new CultureLineSeedItem("entity.helpticketcategoryassign.categorycode", "zh-CN", "分类编码", "分类编码（业务编码；与 TaktHelpTicketHeader.CategoryCode 一致）"),
            // entity.helpticketcategoryassign.categorycode
            new CultureLineSeedItem("entity.helpticketcategoryassign.categorycode", "zh-HK", "分类编码_hk", "分类编码（业务编码；与 TaktHelpTicketHeader.CategoryCode 一致）"),

            // entity.helpticketcategoryassign.assigneeid
            new CultureLineSeedItem("entity.helpticketcategoryassign.assigneeid", "en-US", "默认处理人ID_us", "默认处理人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketcategoryassign.assigneeid
            new CultureLineSeedItem("entity.helpticketcategoryassign.assigneeid", "ja-JP", "默认处理人ID_jp", "默认处理人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketcategoryassign.assigneeid
            new CultureLineSeedItem("entity.helpticketcategoryassign.assigneeid", "zh-CN", "默认处理人ID", "默认处理人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketcategoryassign.assigneeid
            new CultureLineSeedItem("entity.helpticketcategoryassign.assigneeid", "zh-HK", "默认处理人ID_hk", "默认处理人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.helpticketcategoryassign.assigneename
            new CultureLineSeedItem("entity.helpticketcategoryassign.assigneename", "en-US", "默认处理人姓名_us", "默认处理人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketcategoryassign.assigneename
            new CultureLineSeedItem("entity.helpticketcategoryassign.assigneename", "ja-JP", "默认处理人姓名_jp", "默认处理人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketcategoryassign.assigneename
            new CultureLineSeedItem("entity.helpticketcategoryassign.assigneename", "zh-CN", "默认处理人姓名", "默认处理人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketcategoryassign.assigneename
            new CultureLineSeedItem("entity.helpticketcategoryassign.assigneename", "zh-HK", "默认处理人姓名_hk", "默认处理人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.helpticketcategoryassign.sortorder
            new CultureLineSeedItem("entity.helpticketcategoryassign.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.helpticketcategoryassign.sortorder
            new CultureLineSeedItem("entity.helpticketcategoryassign.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.helpticketcategoryassign.sortorder
            new CultureLineSeedItem("entity.helpticketcategoryassign.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.helpticketcategoryassign.sortorder
            new CultureLineSeedItem("entity.helpticketcategoryassign.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),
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
