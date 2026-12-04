// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocContentI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopDocContent 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop;

/// <summary>
/// TaktSopDocContent 实体国际化翻译种子（键前缀 entity.sopdoccontent.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopDocContentI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopDocContent 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopdoccontent 实体翻译...", tenantCode);

        foreach (var item in GetSopDocContentTranslations())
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

        TaktLogger.Information("TaktSopDocContent 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopDocContent 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopdoccontent._self / entity.sopdoccontent.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopDocContentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopdoccontent._self
            new CultureLineSeedItem("entity.sopdoccontent._self", "en-US", "Sop Doc Content Information_us", "实体名称"),
            // entity.sopdoccontent._self
            new CultureLineSeedItem("entity.sopdoccontent._self", "ja-JP", "SOP 多语言正文信息_jp", "实体名称"),
            // entity.sopdoccontent._self
            new CultureLineSeedItem("entity.sopdoccontent._self", "zh-CN", "SOP 多语言正文信息", "实体名称"),
            // entity.sopdoccontent._self
            new CultureLineSeedItem("entity.sopdoccontent._self", "zh-HK", "SOP 多语言正文信息_hk", "实体名称"),

            // entity.sopdoccontent.sopdocrevisionid
            new CultureLineSeedItem("entity.sopdoccontent.sopdocrevisionid", "en-US", "版本ID_us", "版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopdoccontent.sopdocrevisionid
            new CultureLineSeedItem("entity.sopdoccontent.sopdocrevisionid", "ja-JP", "版本ID_jp", "版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopdoccontent.sopdocrevisionid
            new CultureLineSeedItem("entity.sopdoccontent.sopdocrevisionid", "zh-CN", "版本ID", "版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopdoccontent.sopdocrevisionid
            new CultureLineSeedItem("entity.sopdoccontent.sopdocrevisionid", "zh-HK", "版本ID_hk", "版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),

            // entity.sopdoccontent.sopdocheaderid
            new CultureLineSeedItem("entity.sopdoccontent.sopdocheaderid", "en-US", "SOP主档ID_us", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopdoccontent.sopdocheaderid
            new CultureLineSeedItem("entity.sopdoccontent.sopdocheaderid", "ja-JP", "SOP主档ID_jp", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopdoccontent.sopdocheaderid
            new CultureLineSeedItem("entity.sopdoccontent.sopdocheaderid", "zh-CN", "SOP主档ID", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopdoccontent.sopdocheaderid
            new CultureLineSeedItem("entity.sopdoccontent.sopdocheaderid", "zh-HK", "SOP主档ID_hk", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),

            // entity.sopdoccontent.contenttitle
            new CultureLineSeedItem("entity.sopdoccontent.contenttitle", "en-US", "正文标题_us", "正文标题"),
            // entity.sopdoccontent.contenttitle
            new CultureLineSeedItem("entity.sopdoccontent.contenttitle", "ja-JP", "正文标题_jp", "正文标题"),
            // entity.sopdoccontent.contenttitle
            new CultureLineSeedItem("entity.sopdoccontent.contenttitle", "zh-CN", "正文标题", "正文标题"),
            // entity.sopdoccontent.contenttitle
            new CultureLineSeedItem("entity.sopdoccontent.contenttitle", "zh-HK", "正文标题_hk", "正文标题"),

            // entity.sopdoccontent.revision
            new CultureLineSeedItem("entity.sopdoccontent.revision", "en-US", "版本_us", "版本"),
            // entity.sopdoccontent.revision
            new CultureLineSeedItem("entity.sopdoccontent.revision", "ja-JP", "版本_jp", "版本"),
            // entity.sopdoccontent.revision
            new CultureLineSeedItem("entity.sopdoccontent.revision", "zh-CN", "版本", "版本"),
            // entity.sopdoccontent.revision
            new CultureLineSeedItem("entity.sopdoccontent.revision", "zh-HK", "版本_hk", "版本"),

            // entity.sopdoccontent.steps
            new CultureLineSeedItem("entity.sopdoccontent.steps", "en-US", "工步列表_us", "工步列表"),
            // entity.sopdoccontent.steps
            new CultureLineSeedItem("entity.sopdoccontent.steps", "ja-JP", "工步列表_jp", "工步列表"),
            // entity.sopdoccontent.steps
            new CultureLineSeedItem("entity.sopdoccontent.steps", "zh-CN", "工步列表", "工步列表"),
            // entity.sopdoccontent.steps
            new CultureLineSeedItem("entity.sopdoccontent.steps", "zh-HK", "工步列表_hk", "工步列表"),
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
        cultureLine.ResourceGroup = "Sop";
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
