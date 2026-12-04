// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost
// 文件名称：TaktQualityAssuranceFirstArticleI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktQualityAssuranceFirstArticle 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost;

/// <summary>
/// TaktQualityAssuranceFirstArticle 实体国际化翻译种子（键前缀 entity.qualityassurancefirstarticle.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktQualityAssuranceFirstArticleI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktQualityAssuranceFirstArticle 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 qualityassurancefirstarticle 实体翻译...", tenantCode);

        foreach (var item in GetQualityAssuranceFirstArticleTranslations())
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

        TaktLogger.Information("TaktQualityAssuranceFirstArticle 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktQualityAssuranceFirstArticle 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.qualityassurancefirstarticle._self / entity.qualityassurancefirstarticle.{{field}}；ResourceGroup=Cost；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetQualityAssuranceFirstArticleTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.qualityassurancefirstarticle._self
            new CultureLineSeedItem("entity.qualityassurancefirstarticle._self", "en-US", "Quality Assurance First Article Information_us", "实体名称"),
            // entity.qualityassurancefirstarticle._self
            new CultureLineSeedItem("entity.qualityassurancefirstarticle._self", "ja-JP", "品质业务明细 - 初期检定・定期检定费用信息_jp", "实体名称"),
            // entity.qualityassurancefirstarticle._self
            new CultureLineSeedItem("entity.qualityassurancefirstarticle._self", "zh-CN", "品质业务明细 - 初期检定・定期检定费用信息", "实体名称"),
            // entity.qualityassurancefirstarticle._self
            new CultureLineSeedItem("entity.qualityassurancefirstarticle._self", "zh-HK", "品质业务明细 - 初期检定・定期检定费用信息_hk", "实体名称"),

            // entity.qualityassurancefirstarticle.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualityassuranceheaderid", "en-US", "品质业务主表ID_us", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),
            // entity.qualityassurancefirstarticle.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualityassuranceheaderid", "ja-JP", "品质业务主表ID_jp", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),
            // entity.qualityassurancefirstarticle.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualityassuranceheaderid", "zh-CN", "品质业务主表ID", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),
            // entity.qualityassurancefirstarticle.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualityassuranceheaderid", "zh-HK", "品质业务主表ID_hk", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),

            // entity.qualityassurancefirstarticle.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualityassurancecode", "en-US", "品质业务编码_us", "品质业务编码（冗余字段,便于查询）"),
            // entity.qualityassurancefirstarticle.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualityassurancecode", "ja-JP", "品质业务编码_jp", "品质业务编码（冗余字段,便于查询）"),
            // entity.qualityassurancefirstarticle.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualityassurancecode", "zh-CN", "品质业务编码", "品质业务编码（冗余字段,便于查询）"),
            // entity.qualityassurancefirstarticle.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualityassurancecode", "zh-HK", "品质业务编码_hk", "品质业务编码（冗余字段,便于查询）"),

            // entity.qualityassurancefirstarticle.linenumber
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.qualityassurancefirstarticle.linenumber
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.qualityassurancefirstarticle.linenumber
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.qualityassurancefirstarticle.linenumber
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.qualityassurancefirstarticle.qualificationcost
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualificationcost", "en-US", "初期检定定期检定业务费用_us", "初期检定・定期检定业务费用(元)"),
            // entity.qualityassurancefirstarticle.qualificationcost
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualificationcost", "ja-JP", "初期检定定期检定业务费用_jp", "初期检定・定期检定业务费用(元)"),
            // entity.qualityassurancefirstarticle.qualificationcost
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualificationcost", "zh-CN", "初期检定定期检定业务费用", "初期检定・定期检定业务费用(元)"),
            // entity.qualityassurancefirstarticle.qualificationcost
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualificationcost", "zh-HK", "初期检定定期检定业务费用_hk", "初期检定・定期检定业务费用(元)"),

            // entity.qualityassurancefirstarticle.worktimeminutes
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.worktimeminutes", "en-US", "检定作业时间_us", "检定作业时间(分钟)"),
            // entity.qualityassurancefirstarticle.worktimeminutes
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.worktimeminutes", "ja-JP", "检定作业时间_jp", "检定作业时间(分钟)"),
            // entity.qualityassurancefirstarticle.worktimeminutes
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.worktimeminutes", "zh-CN", "检定作业时间", "检定作业时间(分钟)"),
            // entity.qualityassurancefirstarticle.worktimeminutes
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.worktimeminutes", "zh-HK", "检定作业时间_hk", "检定作业时间(分钟)"),

            // entity.qualityassurancefirstarticle.otherexpenses
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.otherexpenses", "en-US", "检定其他费用_us", "检定其他费用(元)"),
            // entity.qualityassurancefirstarticle.otherexpenses
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.otherexpenses", "ja-JP", "检定其他费用_jp", "检定其他费用(元)"),
            // entity.qualityassurancefirstarticle.otherexpenses
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.otherexpenses", "zh-CN", "检定其他费用", "检定其他费用(元)"),
            // entity.qualityassurancefirstarticle.otherexpenses
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.otherexpenses", "zh-HK", "检定其他费用_hk", "检定其他费用(元)"),

            // entity.qualityassurancefirstarticle.qualificationnote
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualificationnote", "en-US", "检定备注_us", "检定备注"),
            // entity.qualityassurancefirstarticle.qualificationnote
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualificationnote", "ja-JP", "检定备注_jp", "检定备注"),
            // entity.qualityassurancefirstarticle.qualificationnote
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualificationnote", "zh-CN", "检定备注", "检定备注"),
            // entity.qualityassurancefirstarticle.qualificationnote
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.qualificationnote", "zh-HK", "检定备注_hk", "检定备注"),

            // entity.qualityassurancefirstarticle.isobsolete
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityassurancefirstarticle.isobsolete
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityassurancefirstarticle.isobsolete
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityassurancefirstarticle.isobsolete
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.qualityassurancefirstarticle.operation
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.operation", "en-US", "品质业务主表_us", "品质业务主表(导航属性)"),
            // entity.qualityassurancefirstarticle.operation
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.operation", "ja-JP", "品质业务主表_jp", "品质业务主表(导航属性)"),
            // entity.qualityassurancefirstarticle.operation
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.operation", "zh-CN", "品质业务主表", "品质业务主表(导航属性)"),
            // entity.qualityassurancefirstarticle.operation
            new CultureLineSeedItem("entity.qualityassurancefirstarticle.operation", "zh-HK", "品质业务主表_hk", "品质业务主表(导航属性)"),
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
        cultureLine.ResourceGroup = "Cost";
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
