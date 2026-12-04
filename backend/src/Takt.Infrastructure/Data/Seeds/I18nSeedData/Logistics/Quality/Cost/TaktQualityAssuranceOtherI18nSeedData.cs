// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost
// 文件名称：TaktQualityAssuranceOtherI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktQualityAssuranceOther 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktQualityAssuranceOther 实体国际化翻译种子（键前缀 entity.qualityassuranceother.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktQualityAssuranceOtherI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktQualityAssuranceOther 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 qualityassuranceother 实体翻译...", tenantCode);

        foreach (var item in GetQualityAssuranceOtherTranslations())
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

        TaktLogger.Information("TaktQualityAssuranceOther 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktQualityAssuranceOther 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.qualityassuranceother._self / entity.qualityassuranceother.{{field}}；ResourceGroup=Cost；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetQualityAssuranceOtherTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.qualityassuranceother._self
            new CultureLineSeedItem("entity.qualityassuranceother._self", "en-US", "Quality Assurance Other Information_us", "实体名称"),
            // entity.qualityassuranceother._self
            new CultureLineSeedItem("entity.qualityassuranceother._self", "ja-JP", "品质业务明细 - 其他通常业务费用信息_jp", "实体名称"),
            // entity.qualityassuranceother._self
            new CultureLineSeedItem("entity.qualityassuranceother._self", "zh-CN", "品质业务明细 - 其他通常业务费用信息", "实体名称"),
            // entity.qualityassuranceother._self
            new CultureLineSeedItem("entity.qualityassuranceother._self", "zh-HK", "品质业务明细 - 其他通常业务费用信息_hk", "实体名称"),

            // entity.qualityassuranceother.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassuranceother.qualityassuranceheaderid", "en-US", "品质业务主表ID_us", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),
            // entity.qualityassuranceother.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassuranceother.qualityassuranceheaderid", "ja-JP", "品质业务主表ID_jp", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),
            // entity.qualityassuranceother.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassuranceother.qualityassuranceheaderid", "zh-CN", "品质业务主表ID", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),
            // entity.qualityassuranceother.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassuranceother.qualityassuranceheaderid", "zh-HK", "品质业务主表ID_hk", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),

            // entity.qualityassuranceother.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassuranceother.qualityassurancecode", "en-US", "品质业务编码_us", "品质业务编码（冗余字段,便于查询）"),
            // entity.qualityassuranceother.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassuranceother.qualityassurancecode", "ja-JP", "品质业务编码_jp", "品质业务编码（冗余字段,便于查询）"),
            // entity.qualityassuranceother.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassuranceother.qualityassurancecode", "zh-CN", "品质业务编码", "品质业务编码（冗余字段,便于查询）"),
            // entity.qualityassuranceother.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassuranceother.qualityassurancecode", "zh-HK", "品质业务编码_hk", "品质业务编码（冗余字段,便于查询）"),

            // entity.qualityassuranceother.linenumber
            new CultureLineSeedItem("entity.qualityassuranceother.linenumber", "en-US", "项号_us", "项号（如10, 20, 30，步长严格为10）"),
            // entity.qualityassuranceother.linenumber
            new CultureLineSeedItem("entity.qualityassuranceother.linenumber", "ja-JP", "项号_jp", "项号（如10, 20, 30，步长严格为10）"),
            // entity.qualityassuranceother.linenumber
            new CultureLineSeedItem("entity.qualityassuranceother.linenumber", "zh-CN", "项号", "项号（如10, 20, 30，步长严格为10）"),
            // entity.qualityassuranceother.linenumber
            new CultureLineSeedItem("entity.qualityassuranceother.linenumber", "zh-HK", "项号_hk", "项号（如10, 20, 30，步长严格为10）"),

            // entity.qualityassuranceother.operationscost
            new CultureLineSeedItem("entity.qualityassuranceother.operationscost", "en-US", "其他通常业务费用_us", "其他通常业务费用(元)"),
            // entity.qualityassuranceother.operationscost
            new CultureLineSeedItem("entity.qualityassuranceother.operationscost", "ja-JP", "其他通常业务费用_jp", "其他通常业务费用(元)"),
            // entity.qualityassuranceother.operationscost
            new CultureLineSeedItem("entity.qualityassuranceother.operationscost", "zh-CN", "其他通常业务费用", "其他通常业务费用(元)"),
            // entity.qualityassuranceother.operationscost
            new CultureLineSeedItem("entity.qualityassuranceother.operationscost", "zh-HK", "其他通常业务费用_hk", "其他通常业务费用(元)"),

            // entity.qualityassuranceother.worktimeminutes
            new CultureLineSeedItem("entity.qualityassuranceother.worktimeminutes", "en-US", "通常业务作业时间_us", "通常业务作业时间(分钟)"),
            // entity.qualityassuranceother.worktimeminutes
            new CultureLineSeedItem("entity.qualityassuranceother.worktimeminutes", "ja-JP", "通常业务作业时间_jp", "通常业务作业时间(分钟)"),
            // entity.qualityassuranceother.worktimeminutes
            new CultureLineSeedItem("entity.qualityassuranceother.worktimeminutes", "zh-CN", "通常业务作业时间", "通常业务作业时间(分钟)"),
            // entity.qualityassuranceother.worktimeminutes
            new CultureLineSeedItem("entity.qualityassuranceother.worktimeminutes", "zh-HK", "通常业务作业时间_hk", "通常业务作业时间(分钟)"),

            // entity.qualityassuranceother.otherexpenses
            new CultureLineSeedItem("entity.qualityassuranceother.otherexpenses", "en-US", "通常业务其他费用_us", "通常业务其他费用(元)"),
            // entity.qualityassuranceother.otherexpenses
            new CultureLineSeedItem("entity.qualityassuranceother.otherexpenses", "ja-JP", "通常业务其他费用_jp", "通常业务其他费用(元)"),
            // entity.qualityassuranceother.otherexpenses
            new CultureLineSeedItem("entity.qualityassuranceother.otherexpenses", "zh-CN", "通常业务其他费用", "通常业务其他费用(元)"),
            // entity.qualityassuranceother.otherexpenses
            new CultureLineSeedItem("entity.qualityassuranceother.otherexpenses", "zh-HK", "通常业务其他费用_hk", "通常业务其他费用(元)"),

            // entity.qualityassuranceother.othernote
            new CultureLineSeedItem("entity.qualityassuranceother.othernote", "en-US", "通常业务其他备注_us", "通常业务其他备注"),
            // entity.qualityassuranceother.othernote
            new CultureLineSeedItem("entity.qualityassuranceother.othernote", "ja-JP", "通常业务其他备注_jp", "通常业务其他备注"),
            // entity.qualityassuranceother.othernote
            new CultureLineSeedItem("entity.qualityassuranceother.othernote", "zh-CN", "通常业务其他备注", "通常业务其他备注"),
            // entity.qualityassuranceother.othernote
            new CultureLineSeedItem("entity.qualityassuranceother.othernote", "zh-HK", "通常业务其他备注_hk", "通常业务其他备注"),

            // entity.qualityassuranceother.isobsolete
            new CultureLineSeedItem("entity.qualityassuranceother.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityassuranceother.isobsolete
            new CultureLineSeedItem("entity.qualityassuranceother.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityassuranceother.isobsolete
            new CultureLineSeedItem("entity.qualityassuranceother.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityassuranceother.isobsolete
            new CultureLineSeedItem("entity.qualityassuranceother.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.qualityassuranceother.operation
            new CultureLineSeedItem("entity.qualityassuranceother.operation", "en-US", "品质业务主表_us", "品质业务主表(导航属性)"),
            // entity.qualityassuranceother.operation
            new CultureLineSeedItem("entity.qualityassuranceother.operation", "ja-JP", "品质业务主表_jp", "品质业务主表(导航属性)"),
            // entity.qualityassuranceother.operation
            new CultureLineSeedItem("entity.qualityassuranceother.operation", "zh-CN", "品质业务主表", "品质业务主表(导航属性)"),
            // entity.qualityassuranceother.operation
            new CultureLineSeedItem("entity.qualityassuranceother.operation", "zh-HK", "品质业务主表_hk", "品质业务主表(导航属性)"),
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
