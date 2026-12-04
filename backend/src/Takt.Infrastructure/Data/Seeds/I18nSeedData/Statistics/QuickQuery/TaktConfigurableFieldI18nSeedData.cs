// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Statistics.QuickQuery
// 文件名称：TaktConfigurableFieldI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktConfigurableField 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Statistics.QuickQuery;

/// <summary>
/// TaktConfigurableField 实体国际化翻译种子（键前缀 entity.configurablefield.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktConfigurableFieldI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktConfigurableField 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 configurablefield 实体翻译...", tenantCode);

        foreach (var item in GetConfigurableFieldTranslations())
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

        TaktLogger.Information("TaktConfigurableField 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktConfigurableField 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.configurablefield._self / entity.configurablefield.{{field}}；ResourceGroup=QuickQuery；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetConfigurableFieldTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.configurablefield._self
            new CultureLineSeedItem("entity.configurablefield._self", "en-US", "Configurable Field Information_us", "实体名称"),
            // entity.configurablefield._self
            new CultureLineSeedItem("entity.configurablefield._self", "ja-JP", "定制报表输出字段定义信息_jp", "实体名称"),
            // entity.configurablefield._self
            new CultureLineSeedItem("entity.configurablefield._self", "zh-CN", "定制报表输出字段定义信息", "实体名称"),
            // entity.configurablefield._self
            new CultureLineSeedItem("entity.configurablefield._self", "zh-HK", "定制报表输出字段定义信息_hk", "实体名称"),

            // entity.configurablefield.configurableid
            new CultureLineSeedItem("entity.configurablefield.configurableid", "en-US", "定制报表主表ID_us", "关联定制报表主表 ID（选项 TaktConfigurables/options；DictValue=Id）"),
            // entity.configurablefield.configurableid
            new CultureLineSeedItem("entity.configurablefield.configurableid", "ja-JP", "定制报表主表ID_jp", "关联定制报表主表 ID（选项 TaktConfigurables/options；DictValue=Id）"),
            // entity.configurablefield.configurableid
            new CultureLineSeedItem("entity.configurablefield.configurableid", "zh-CN", "定制报表主表ID", "关联定制报表主表 ID（选项 TaktConfigurables/options；DictValue=Id）"),
            // entity.configurablefield.configurableid
            new CultureLineSeedItem("entity.configurablefield.configurableid", "zh-HK", "定制报表主表ID_hk", "关联定制报表主表 ID（选项 TaktConfigurables/options；DictValue=Id）"),

            // entity.configurablefield.sourcealias
            new CultureLineSeedItem("entity.configurablefield.sourcealias", "en-US", "数据源别名_us", "数据源别名"),
            // entity.configurablefield.sourcealias
            new CultureLineSeedItem("entity.configurablefield.sourcealias", "ja-JP", "数据源别名_jp", "数据源别名"),
            // entity.configurablefield.sourcealias
            new CultureLineSeedItem("entity.configurablefield.sourcealias", "zh-CN", "数据源别名", "数据源别名"),
            // entity.configurablefield.sourcealias
            new CultureLineSeedItem("entity.configurablefield.sourcealias", "zh-HK", "数据源别名_hk", "数据源别名"),

            // entity.configurablefield.columnname
            new CultureLineSeedItem("entity.configurablefield.columnname", "en-US", "列名_us", "列名"),
            // entity.configurablefield.columnname
            new CultureLineSeedItem("entity.configurablefield.columnname", "ja-JP", "列名_jp", "列名"),
            // entity.configurablefield.columnname
            new CultureLineSeedItem("entity.configurablefield.columnname", "zh-CN", "列名", "列名"),
            // entity.configurablefield.columnname
            new CultureLineSeedItem("entity.configurablefield.columnname", "zh-HK", "列名_hk", "列名"),

            // entity.configurablefield.displayname
            new CultureLineSeedItem("entity.configurablefield.displayname", "en-US", "显示名称_us", "显示名称（表头/Excel 列标题）"),
            // entity.configurablefield.displayname
            new CultureLineSeedItem("entity.configurablefield.displayname", "ja-JP", "显示名称_jp", "显示名称（表头/Excel 列标题）"),
            // entity.configurablefield.displayname
            new CultureLineSeedItem("entity.configurablefield.displayname", "zh-CN", "显示名称", "显示名称（表头/Excel 列标题）"),
            // entity.configurablefield.displayname
            new CultureLineSeedItem("entity.configurablefield.displayname", "zh-HK", "显示名称_hk", "显示名称（表头/Excel 列标题）"),

            // entity.configurablefield.outputalias
            new CultureLineSeedItem("entity.configurablefield.outputalias", "en-US", "输出别名_us", "输出别名（SELECT AS，为空时使用 display_name）"),
            // entity.configurablefield.outputalias
            new CultureLineSeedItem("entity.configurablefield.outputalias", "ja-JP", "输出别名_jp", "输出别名（SELECT AS，为空时使用 display_name）"),
            // entity.configurablefield.outputalias
            new CultureLineSeedItem("entity.configurablefield.outputalias", "zh-CN", "输出别名", "输出别名（SELECT AS，为空时使用 display_name）"),
            // entity.configurablefield.outputalias
            new CultureLineSeedItem("entity.configurablefield.outputalias", "zh-HK", "输出别名_hk", "输出别名（SELECT AS，为空时使用 display_name）"),

            // entity.configurablefield.aggregatefunc
            new CultureLineSeedItem("entity.configurablefield.aggregatefunc", "en-US", "聚合函数_us", "聚合函数（字典 sys_configurable_aggregate_func；0=无 1=COUNT 2=SUM 3=AVG 4=MIN 5=MAX）"),
            // entity.configurablefield.aggregatefunc
            new CultureLineSeedItem("entity.configurablefield.aggregatefunc", "ja-JP", "聚合函数_jp", "聚合函数（字典 sys_configurable_aggregate_func；0=无 1=COUNT 2=SUM 3=AVG 4=MIN 5=MAX）"),
            // entity.configurablefield.aggregatefunc
            new CultureLineSeedItem("entity.configurablefield.aggregatefunc", "zh-CN", "聚合函数", "聚合函数（字典 sys_configurable_aggregate_func；0=无 1=COUNT 2=SUM 3=AVG 4=MIN 5=MAX）"),
            // entity.configurablefield.aggregatefunc
            new CultureLineSeedItem("entity.configurablefield.aggregatefunc", "zh-HK", "聚合函数_hk", "聚合函数（字典 sys_configurable_aggregate_func；0=无 1=COUNT 2=SUM 3=AVG 4=MIN 5=MAX）"),

            // entity.configurablefield.isvisible
            new CultureLineSeedItem("entity.configurablefield.isvisible", "en-US", "是否输出_us", "是否输出（字典 sys_yes_no；0=否 1=是）"),
            // entity.configurablefield.isvisible
            new CultureLineSeedItem("entity.configurablefield.isvisible", "ja-JP", "是否输出_jp", "是否输出（字典 sys_yes_no；0=否 1=是）"),
            // entity.configurablefield.isvisible
            new CultureLineSeedItem("entity.configurablefield.isvisible", "zh-CN", "是否输出", "是否输出（字典 sys_yes_no；0=否 1=是）"),
            // entity.configurablefield.isvisible
            new CultureLineSeedItem("entity.configurablefield.isvisible", "zh-HK", "是否输出_hk", "是否输出（字典 sys_yes_no；0=否 1=是）"),

            // entity.configurablefield.sortorder
            new CultureLineSeedItem("entity.configurablefield.sortorder", "en-US", "排序号_us", "排序号（回填）（SELECT 列顺序）"),
            // entity.configurablefield.sortorder
            new CultureLineSeedItem("entity.configurablefield.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（SELECT 列顺序）"),
            // entity.configurablefield.sortorder
            new CultureLineSeedItem("entity.configurablefield.sortorder", "zh-CN", "排序号", "排序号（回填）（SELECT 列顺序）"),
            // entity.configurablefield.sortorder
            new CultureLineSeedItem("entity.configurablefield.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（SELECT 列顺序）"),

            // entity.configurablefield.configurable
            new CultureLineSeedItem("entity.configurablefield.configurable", "en-US", "关联的定制报表主表_us", "关联的定制报表主表"),
            // entity.configurablefield.configurable
            new CultureLineSeedItem("entity.configurablefield.configurable", "ja-JP", "关联的定制报表主表_jp", "关联的定制报表主表"),
            // entity.configurablefield.configurable
            new CultureLineSeedItem("entity.configurablefield.configurable", "zh-CN", "关联的定制报表主表", "关联的定制报表主表"),
            // entity.configurablefield.configurable
            new CultureLineSeedItem("entity.configurablefield.configurable", "zh-HK", "关联的定制报表主表_hk", "关联的定制报表主表"),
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
        cultureLine.ResourceGroup = "QuickQuery";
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
