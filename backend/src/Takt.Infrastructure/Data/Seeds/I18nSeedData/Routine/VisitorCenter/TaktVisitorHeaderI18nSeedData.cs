// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.VisitorCenter
// 文件名称：TaktVisitorHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktVisitorHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.VisitorCenter;

/// <summary>
/// TaktVisitorHeader 实体国际化翻译种子（键前缀 entity.visitorheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktVisitorHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktVisitorHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 visitorheader 实体翻译...", tenantCode);

        foreach (var item in GetVisitorHeaderTranslations())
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

        TaktLogger.Information("TaktVisitorHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktVisitorHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.visitorheader._self / entity.visitorheader.{{field}}；ResourceGroup=VisitorCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetVisitorHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.visitorheader._self
            new CultureLineSeedItem("entity.visitorheader._self", "en-US", "Visitor Header Information_us", "实体名称"),
            // entity.visitorheader._self
            new CultureLineSeedItem("entity.visitorheader._self", "ja-JP", "来访接待主信息_jp", "实体名称"),
            // entity.visitorheader._self
            new CultureLineSeedItem("entity.visitorheader._self", "zh-CN", "来访接待主信息", "实体名称"),
            // entity.visitorheader._self
            new CultureLineSeedItem("entity.visitorheader._self", "zh-HK", "来访接待主信息_hk", "实体名称"),

            // entity.visitorheader.visitorcompanyname
            new CultureLineSeedItem("entity.visitorheader.visitorcompanyname", "en-US", "来访公司名称_us", "来访公司名称"),
            // entity.visitorheader.visitorcompanyname
            new CultureLineSeedItem("entity.visitorheader.visitorcompanyname", "ja-JP", "来访公司名称_jp", "来访公司名称"),
            // entity.visitorheader.visitorcompanyname
            new CultureLineSeedItem("entity.visitorheader.visitorcompanyname", "zh-CN", "来访公司名称", "来访公司名称"),
            // entity.visitorheader.visitorcompanyname
            new CultureLineSeedItem("entity.visitorheader.visitorcompanyname", "zh-HK", "来访公司名称_hk", "来访公司名称"),

            // entity.visitorheader.visitstarttime
            new CultureLineSeedItem("entity.visitorheader.visitstarttime", "en-US", "参访开始时间_us", "参访开始时间"),
            // entity.visitorheader.visitstarttime
            new CultureLineSeedItem("entity.visitorheader.visitstarttime", "ja-JP", "参访开始时间_jp", "参访开始时间"),
            // entity.visitorheader.visitstarttime
            new CultureLineSeedItem("entity.visitorheader.visitstarttime", "zh-CN", "参访开始时间", "参访开始时间"),
            // entity.visitorheader.visitstarttime
            new CultureLineSeedItem("entity.visitorheader.visitstarttime", "zh-HK", "参访开始时间_hk", "参访开始时间"),

            // entity.visitorheader.visitendtime
            new CultureLineSeedItem("entity.visitorheader.visitendtime", "en-US", "参访结束时间_us", "参访结束时间"),
            // entity.visitorheader.visitendtime
            new CultureLineSeedItem("entity.visitorheader.visitendtime", "ja-JP", "参访结束时间_jp", "参访结束时间"),
            // entity.visitorheader.visitendtime
            new CultureLineSeedItem("entity.visitorheader.visitendtime", "zh-CN", "参访结束时间", "参访结束时间"),
            // entity.visitorheader.visitendtime
            new CultureLineSeedItem("entity.visitorheader.visitendtime", "zh-HK", "参访结束时间_hk", "参访结束时间"),

            // entity.visitorheader.lines
            new CultureLineSeedItem("entity.visitorheader.lines", "en-US", "来访人员列表_us", "来访人员列表"),
            // entity.visitorheader.lines
            new CultureLineSeedItem("entity.visitorheader.lines", "ja-JP", "来访人员列表_jp", "来访人员列表"),
            // entity.visitorheader.lines
            new CultureLineSeedItem("entity.visitorheader.lines", "zh-CN", "来访人员列表", "来访人员列表"),
            // entity.visitorheader.lines
            new CultureLineSeedItem("entity.visitorheader.lines", "zh-HK", "来访人员列表_hk", "来访人员列表"),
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
        cultureLine.ResourceGroup = "VisitorCenter";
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
