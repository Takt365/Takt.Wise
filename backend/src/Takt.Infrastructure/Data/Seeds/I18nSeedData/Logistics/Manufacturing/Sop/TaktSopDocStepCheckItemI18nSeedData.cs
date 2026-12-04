// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocStepCheckItemI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopDocStepCheckItem 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSopDocStepCheckItem 实体国际化翻译种子（键前缀 entity.sopdocstepcheckitem.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopDocStepCheckItemI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopDocStepCheckItem 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopdocstepcheckitem 实体翻译...", tenantCode);

        foreach (var item in GetSopDocStepCheckItemTranslations())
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

        TaktLogger.Information("TaktSopDocStepCheckItem 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopDocStepCheckItem 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopdocstepcheckitem._self / entity.sopdocstepcheckitem.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopDocStepCheckItemTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopdocstepcheckitem._self
            new CultureLineSeedItem("entity.sopdocstepcheckitem._self", "en-US", "Sop Doc Step Check Item Information_us", "实体名称"),
            // entity.sopdocstepcheckitem._self
            new CultureLineSeedItem("entity.sopdocstepcheckitem._self", "ja-JP", "SOP 工步检验项目信息_jp", "实体名称"),
            // entity.sopdocstepcheckitem._self
            new CultureLineSeedItem("entity.sopdocstepcheckitem._self", "zh-CN", "SOP 工步检验项目信息", "实体名称"),
            // entity.sopdocstepcheckitem._self
            new CultureLineSeedItem("entity.sopdocstepcheckitem._self", "zh-HK", "SOP 工步检验项目信息_hk", "实体名称"),

            // entity.sopdocstepcheckitem.sopdocstepid
            new CultureLineSeedItem("entity.sopdocstepcheckitem.sopdocstepid", "en-US", "工步ID_us", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopdocstepcheckitem.sopdocstepid
            new CultureLineSeedItem("entity.sopdocstepcheckitem.sopdocstepid", "ja-JP", "工步ID_jp", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopdocstepcheckitem.sopdocstepid
            new CultureLineSeedItem("entity.sopdocstepcheckitem.sopdocstepid", "zh-CN", "工步ID", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopdocstepcheckitem.sopdocstepid
            new CultureLineSeedItem("entity.sopdocstepcheckitem.sopdocstepid", "zh-HK", "工步ID_hk", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),

            // entity.sopdocstepcheckitem.checkitemname
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkitemname", "en-US", "检验项目名称_us", "检验项目名称"),
            // entity.sopdocstepcheckitem.checkitemname
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkitemname", "ja-JP", "检验项目名称_jp", "检验项目名称"),
            // entity.sopdocstepcheckitem.checkitemname
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkitemname", "zh-CN", "检验项目名称", "检验项目名称"),
            // entity.sopdocstepcheckitem.checkitemname
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkitemname", "zh-HK", "检验项目名称_hk", "检验项目名称"),

            // entity.sopdocstepcheckitem.checkmethod
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkmethod", "en-US", "检验方法_us", "检验方法"),
            // entity.sopdocstepcheckitem.checkmethod
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkmethod", "ja-JP", "检验方法_jp", "检验方法"),
            // entity.sopdocstepcheckitem.checkmethod
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkmethod", "zh-CN", "检验方法", "检验方法"),
            // entity.sopdocstepcheckitem.checkmethod
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkmethod", "zh-HK", "检验方法_hk", "检验方法"),

            // entity.sopdocstepcheckitem.checkstandard
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkstandard", "en-US", "检验标准_us", "检验标准"),
            // entity.sopdocstepcheckitem.checkstandard
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkstandard", "ja-JP", "检验标准_jp", "检验标准"),
            // entity.sopdocstepcheckitem.checkstandard
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkstandard", "zh-CN", "检验标准", "检验标准"),
            // entity.sopdocstepcheckitem.checkstandard
            new CultureLineSeedItem("entity.sopdocstepcheckitem.checkstandard", "zh-HK", "检验标准_hk", "检验标准"),

            // entity.sopdocstepcheckitem.isrequired
            new CultureLineSeedItem("entity.sopdocstepcheckitem.isrequired", "en-US", "是否必检_us", "是否必检（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocstepcheckitem.isrequired
            new CultureLineSeedItem("entity.sopdocstepcheckitem.isrequired", "ja-JP", "是否必检_jp", "是否必检（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocstepcheckitem.isrequired
            new CultureLineSeedItem("entity.sopdocstepcheckitem.isrequired", "zh-CN", "是否必检", "是否必检（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocstepcheckitem.isrequired
            new CultureLineSeedItem("entity.sopdocstepcheckitem.isrequired", "zh-HK", "是否必检_hk", "是否必检（字典 sys_yes_no；0=否，1=是）"),

            // entity.sopdocstepcheckitem.sortorder
            new CultureLineSeedItem("entity.sopdocstepcheckitem.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.sopdocstepcheckitem.sortorder
            new CultureLineSeedItem("entity.sopdocstepcheckitem.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.sopdocstepcheckitem.sortorder
            new CultureLineSeedItem("entity.sopdocstepcheckitem.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.sopdocstepcheckitem.sortorder
            new CultureLineSeedItem("entity.sopdocstepcheckitem.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.sopdocstepcheckitem.step
            new CultureLineSeedItem("entity.sopdocstepcheckitem.step", "en-US", "工步_us", "工步"),
            // entity.sopdocstepcheckitem.step
            new CultureLineSeedItem("entity.sopdocstepcheckitem.step", "ja-JP", "工步_jp", "工步"),
            // entity.sopdocstepcheckitem.step
            new CultureLineSeedItem("entity.sopdocstepcheckitem.step", "zh-CN", "工步", "工步"),
            // entity.sopdocstepcheckitem.step
            new CultureLineSeedItem("entity.sopdocstepcheckitem.step", "zh-HK", "工步_hk", "工步"),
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
