// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost
// 文件名称：TaktQualityAssuranceReliabilityI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktQualityAssuranceReliability 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktQualityAssuranceReliability 实体国际化翻译种子（键前缀 entity.qualityassurancereliability.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktQualityAssuranceReliabilityI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktQualityAssuranceReliability 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 qualityassurancereliability 实体翻译...", tenantCode);

        foreach (var item in GetQualityAssuranceReliabilityTranslations())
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

        TaktLogger.Information("TaktQualityAssuranceReliability 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktQualityAssuranceReliability 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.qualityassurancereliability._self / entity.qualityassurancereliability.{{field}}；ResourceGroup=Cost；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetQualityAssuranceReliabilityTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.qualityassurancereliability._self
            new CultureLineSeedItem("entity.qualityassurancereliability._self", "en-US", "Quality Assurance Reliability Information_us", "实体名称"),
            // entity.qualityassurancereliability._self
            new CultureLineSeedItem("entity.qualityassurancereliability._self", "ja-JP", "品质业务明细 - 信赖性评价/ORT费用信息_jp", "实体名称"),
            // entity.qualityassurancereliability._self
            new CultureLineSeedItem("entity.qualityassurancereliability._self", "zh-CN", "品质业务明细 - 信赖性评价/ORT费用信息", "实体名称"),
            // entity.qualityassurancereliability._self
            new CultureLineSeedItem("entity.qualityassurancereliability._self", "zh-HK", "品质业务明细 - 信赖性评价/ORT费用信息_hk", "实体名称"),

            // entity.qualityassurancereliability.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassurancereliability.qualityassuranceheaderid", "en-US", "品质业务主表ID_us", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),
            // entity.qualityassurancereliability.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassurancereliability.qualityassuranceheaderid", "ja-JP", "品质业务主表ID_jp", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),
            // entity.qualityassurancereliability.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassurancereliability.qualityassuranceheaderid", "zh-CN", "品质业务主表ID", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),
            // entity.qualityassurancereliability.qualityassuranceheaderid
            new CultureLineSeedItem("entity.qualityassurancereliability.qualityassuranceheaderid", "zh-HK", "品质业务主表ID_hk", "品质业务主表 ID（选项 TaktQualityAssuranceHeaders/options；DictValue=Id）"),

            // entity.qualityassurancereliability.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassurancereliability.qualityassurancecode", "en-US", "品质业务编码_us", "品质业务编码（冗余字段,便于查询）"),
            // entity.qualityassurancereliability.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassurancereliability.qualityassurancecode", "ja-JP", "品质业务编码_jp", "品质业务编码（冗余字段,便于查询）"),
            // entity.qualityassurancereliability.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassurancereliability.qualityassurancecode", "zh-CN", "品质业务编码", "品质业务编码（冗余字段,便于查询）"),
            // entity.qualityassurancereliability.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassurancereliability.qualityassurancecode", "zh-HK", "品质业务编码_hk", "品质业务编码（冗余字段,便于查询）"),

            // entity.qualityassurancereliability.linenumber
            new CultureLineSeedItem("entity.qualityassurancereliability.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.qualityassurancereliability.linenumber
            new CultureLineSeedItem("entity.qualityassurancereliability.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.qualityassurancereliability.linenumber
            new CultureLineSeedItem("entity.qualityassurancereliability.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.qualityassurancereliability.linenumber
            new CultureLineSeedItem("entity.qualityassurancereliability.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.qualityassurancereliability.testcost
            new CultureLineSeedItem("entity.qualityassurancereliability.testcost", "en-US", "信赖性评价ORT业务费用_us", "信赖性评价・ORT业务费用(元)"),
            // entity.qualityassurancereliability.testcost
            new CultureLineSeedItem("entity.qualityassurancereliability.testcost", "ja-JP", "信赖性评价ORT业务费用_jp", "信赖性评价・ORT业务费用(元)"),
            // entity.qualityassurancereliability.testcost
            new CultureLineSeedItem("entity.qualityassurancereliability.testcost", "zh-CN", "信赖性评价ORT业务费用", "信赖性评价・ORT业务费用(元)"),
            // entity.qualityassurancereliability.testcost
            new CultureLineSeedItem("entity.qualityassurancereliability.testcost", "zh-HK", "信赖性评价ORT业务费用_hk", "信赖性评价・ORT业务费用(元)"),

            // entity.qualityassurancereliability.worktimeminutes
            new CultureLineSeedItem("entity.qualityassurancereliability.worktimeminutes", "en-US", "评价作业时间_us", "评价作业时间(分钟)"),
            // entity.qualityassurancereliability.worktimeminutes
            new CultureLineSeedItem("entity.qualityassurancereliability.worktimeminutes", "ja-JP", "评价作业时间_jp", "评价作业时间(分钟)"),
            // entity.qualityassurancereliability.worktimeminutes
            new CultureLineSeedItem("entity.qualityassurancereliability.worktimeminutes", "zh-CN", "评价作业时间", "评价作业时间(分钟)"),
            // entity.qualityassurancereliability.worktimeminutes
            new CultureLineSeedItem("entity.qualityassurancereliability.worktimeminutes", "zh-HK", "评价作业时间_hk", "评价作业时间(分钟)"),

            // entity.qualityassurancereliability.otherexpenses
            new CultureLineSeedItem("entity.qualityassurancereliability.otherexpenses", "en-US", "评价其他费用_us", "评价其他费用(元)"),
            // entity.qualityassurancereliability.otherexpenses
            new CultureLineSeedItem("entity.qualityassurancereliability.otherexpenses", "ja-JP", "评价其他费用_jp", "评价其他费用(元)"),
            // entity.qualityassurancereliability.otherexpenses
            new CultureLineSeedItem("entity.qualityassurancereliability.otherexpenses", "zh-CN", "评价其他费用", "评价其他费用(元)"),
            // entity.qualityassurancereliability.otherexpenses
            new CultureLineSeedItem("entity.qualityassurancereliability.otherexpenses", "zh-HK", "评价其他费用_hk", "评价其他费用(元)"),

            // entity.qualityassurancereliability.reliabilitynote
            new CultureLineSeedItem("entity.qualityassurancereliability.reliabilitynote", "en-US", "信赖性评价备注_us", "信赖性评价备注"),
            // entity.qualityassurancereliability.reliabilitynote
            new CultureLineSeedItem("entity.qualityassurancereliability.reliabilitynote", "ja-JP", "信赖性评价备注_jp", "信赖性评价备注"),
            // entity.qualityassurancereliability.reliabilitynote
            new CultureLineSeedItem("entity.qualityassurancereliability.reliabilitynote", "zh-CN", "信赖性评价备注", "信赖性评价备注"),
            // entity.qualityassurancereliability.reliabilitynote
            new CultureLineSeedItem("entity.qualityassurancereliability.reliabilitynote", "zh-HK", "信赖性评价备注_hk", "信赖性评价备注"),

            // entity.qualityassurancereliability.isobsolete
            new CultureLineSeedItem("entity.qualityassurancereliability.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityassurancereliability.isobsolete
            new CultureLineSeedItem("entity.qualityassurancereliability.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityassurancereliability.isobsolete
            new CultureLineSeedItem("entity.qualityassurancereliability.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityassurancereliability.isobsolete
            new CultureLineSeedItem("entity.qualityassurancereliability.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.qualityassurancereliability.operation
            new CultureLineSeedItem("entity.qualityassurancereliability.operation", "en-US", "品质业务主表_us", "品质业务主表(导航属性)"),
            // entity.qualityassurancereliability.operation
            new CultureLineSeedItem("entity.qualityassurancereliability.operation", "ja-JP", "品质业务主表_jp", "品质业务主表(导航属性)"),
            // entity.qualityassurancereliability.operation
            new CultureLineSeedItem("entity.qualityassurancereliability.operation", "zh-CN", "品质业务主表", "品质业务主表(导航属性)"),
            // entity.qualityassurancereliability.operation
            new CultureLineSeedItem("entity.qualityassurancereliability.operation", "zh-HK", "品质业务主表_hk", "品质业务主表(导航属性)"),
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
