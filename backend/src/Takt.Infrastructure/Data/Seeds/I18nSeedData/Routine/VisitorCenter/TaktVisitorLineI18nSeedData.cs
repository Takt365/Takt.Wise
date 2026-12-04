// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.VisitorCenter
// 文件名称：TaktVisitorLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktVisitorLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktVisitorLine 实体国际化翻译种子（键前缀 entity.visitorline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktVisitorLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktVisitorLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 visitorline 实体翻译...", tenantCode);

        foreach (var item in GetVisitorLineTranslations())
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

        TaktLogger.Information("TaktVisitorLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktVisitorLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.visitorline._self / entity.visitorline.{{field}}；ResourceGroup=VisitorCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetVisitorLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.visitorline._self
            new CultureLineSeedItem("entity.visitorline._self", "en-US", "Visitor Line Information_us", "实体名称"),
            // entity.visitorline._self
            new CultureLineSeedItem("entity.visitorline._self", "ja-JP", "来访人员子信息_jp", "实体名称"),
            // entity.visitorline._self
            new CultureLineSeedItem("entity.visitorline._self", "zh-CN", "来访人员子信息", "实体名称"),
            // entity.visitorline._self
            new CultureLineSeedItem("entity.visitorline._self", "zh-HK", "来访人员子信息_hk", "实体名称"),

            // entity.visitorline.visitorheaderid
            new CultureLineSeedItem("entity.visitorline.visitorheaderid", "en-US", "来访记录ID_us", "来访记录 ID（选项 TaktVisitorHeaders/options；DictValue=Id）"),
            // entity.visitorline.visitorheaderid
            new CultureLineSeedItem("entity.visitorline.visitorheaderid", "ja-JP", "来访记录ID_jp", "来访记录 ID（选项 TaktVisitorHeaders/options；DictValue=Id）"),
            // entity.visitorline.visitorheaderid
            new CultureLineSeedItem("entity.visitorline.visitorheaderid", "zh-CN", "来访记录ID", "来访记录 ID（选项 TaktVisitorHeaders/options；DictValue=Id）"),
            // entity.visitorline.visitorheaderid
            new CultureLineSeedItem("entity.visitorline.visitorheaderid", "zh-HK", "来访记录ID_hk", "来访记录 ID（选项 TaktVisitorHeaders/options；DictValue=Id）"),

            // entity.visitorline.linenumber
            new CultureLineSeedItem("entity.visitorline.linenumber", "en-US", "行号_us", "行号（固定步长=10）"),
            // entity.visitorline.linenumber
            new CultureLineSeedItem("entity.visitorline.linenumber", "ja-JP", "行号_jp", "行号（固定步长=10）"),
            // entity.visitorline.linenumber
            new CultureLineSeedItem("entity.visitorline.linenumber", "zh-CN", "行号", "行号（固定步长=10）"),
            // entity.visitorline.linenumber
            new CultureLineSeedItem("entity.visitorline.linenumber", "zh-HK", "行号_hk", "行号（固定步长=10）"),

            // entity.visitorline.department
            new CultureLineSeedItem("entity.visitorline.department", "en-US", "部门_us", "部门"),
            // entity.visitorline.department
            new CultureLineSeedItem("entity.visitorline.department", "ja-JP", "部门_jp", "部门"),
            // entity.visitorline.department
            new CultureLineSeedItem("entity.visitorline.department", "zh-CN", "部门", "部门"),
            // entity.visitorline.department
            new CultureLineSeedItem("entity.visitorline.department", "zh-HK", "部门_hk", "部门"),

            // entity.visitorline.jobtitle
            new CultureLineSeedItem("entity.visitorline.jobtitle", "en-US", "职称_us", "职称"),
            // entity.visitorline.jobtitle
            new CultureLineSeedItem("entity.visitorline.jobtitle", "ja-JP", "职称_jp", "职称"),
            // entity.visitorline.jobtitle
            new CultureLineSeedItem("entity.visitorline.jobtitle", "zh-CN", "职称", "职称"),
            // entity.visitorline.jobtitle
            new CultureLineSeedItem("entity.visitorline.jobtitle", "zh-HK", "职称_hk", "职称"),

            // entity.visitorline.companionname
            new CultureLineSeedItem("entity.visitorline.companionname", "en-US", "来访人员姓名_us", "来访人员姓名"),
            // entity.visitorline.companionname
            new CultureLineSeedItem("entity.visitorline.companionname", "ja-JP", "来访人员姓名_jp", "来访人员姓名"),
            // entity.visitorline.companionname
            new CultureLineSeedItem("entity.visitorline.companionname", "zh-CN", "来访人员姓名", "来访人员姓名"),
            // entity.visitorline.companionname
            new CultureLineSeedItem("entity.visitorline.companionname", "zh-HK", "来访人员姓名_hk", "来访人员姓名"),

            // entity.visitorline.isobsolete
            new CultureLineSeedItem("entity.visitorline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.visitorline.isobsolete
            new CultureLineSeedItem("entity.visitorline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.visitorline.isobsolete
            new CultureLineSeedItem("entity.visitorline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.visitorline.isobsolete
            new CultureLineSeedItem("entity.visitorline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.visitorline.visitorheader
            new CultureLineSeedItem("entity.visitorline.visitorheader", "en-US", "来访记录_us", "来访记录（主表）"),
            // entity.visitorline.visitorheader
            new CultureLineSeedItem("entity.visitorline.visitorheader", "ja-JP", "来访记录_jp", "来访记录（主表）"),
            // entity.visitorline.visitorheader
            new CultureLineSeedItem("entity.visitorline.visitorheader", "zh-CN", "来访记录", "来访记录（主表）"),
            // entity.visitorline.visitorheader
            new CultureLineSeedItem("entity.visitorline.visitorheader", "zh-HK", "来访记录_hk", "来访记录（主表）"),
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
