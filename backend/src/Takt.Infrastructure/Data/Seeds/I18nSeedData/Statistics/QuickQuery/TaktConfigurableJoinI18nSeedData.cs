// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Statistics.QuickQuery
// 文件名称：TaktConfigurableJoinI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktConfigurableJoin 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktConfigurableJoin 实体国际化翻译种子（键前缀 entity.configurablejoin.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktConfigurableJoinI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktConfigurableJoin 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 configurablejoin 实体翻译...", tenantCode);

        foreach (var item in GetConfigurableJoinTranslations())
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

        TaktLogger.Information("TaktConfigurableJoin 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktConfigurableJoin 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.configurablejoin._self / entity.configurablejoin.{{field}}；ResourceGroup=QuickQuery；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetConfigurableJoinTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.configurablejoin._self
            new CultureLineSeedItem("entity.configurablejoin._self", "en-US", "Configurable Join Information_us", "实体名称"),
            // entity.configurablejoin._self
            new CultureLineSeedItem("entity.configurablejoin._self", "ja-JP", "定制报表多表关联定义信息_jp", "实体名称"),
            // entity.configurablejoin._self
            new CultureLineSeedItem("entity.configurablejoin._self", "zh-CN", "定制报表多表关联定义信息", "实体名称"),
            // entity.configurablejoin._self
            new CultureLineSeedItem("entity.configurablejoin._self", "zh-HK", "定制报表多表关联定义信息_hk", "实体名称"),

            // entity.configurablejoin.configurableid
            new CultureLineSeedItem("entity.configurablejoin.configurableid", "en-US", "定制报表主表ID_us", "关联定制报表主表 ID（选项 TaktConfigurables/options；DictValue=Id）"),
            // entity.configurablejoin.configurableid
            new CultureLineSeedItem("entity.configurablejoin.configurableid", "ja-JP", "定制报表主表ID_jp", "关联定制报表主表 ID（选项 TaktConfigurables/options；DictValue=Id）"),
            // entity.configurablejoin.configurableid
            new CultureLineSeedItem("entity.configurablejoin.configurableid", "zh-CN", "定制报表主表ID", "关联定制报表主表 ID（选项 TaktConfigurables/options；DictValue=Id）"),
            // entity.configurablejoin.configurableid
            new CultureLineSeedItem("entity.configurablejoin.configurableid", "zh-HK", "定制报表主表ID_hk", "关联定制报表主表 ID（选项 TaktConfigurables/options；DictValue=Id）"),

            // entity.configurablejoin.jointype
            new CultureLineSeedItem("entity.configurablejoin.jointype", "en-US", "关联类型_us", "关联类型（字典 sys_configurable_join_type；1=内连接 2=左连接 3=右连接 4=全连接）"),
            // entity.configurablejoin.jointype
            new CultureLineSeedItem("entity.configurablejoin.jointype", "ja-JP", "关联类型_jp", "关联类型（字典 sys_configurable_join_type；1=内连接 2=左连接 3=右连接 4=全连接）"),
            // entity.configurablejoin.jointype
            new CultureLineSeedItem("entity.configurablejoin.jointype", "zh-CN", "关联类型", "关联类型（字典 sys_configurable_join_type；1=内连接 2=左连接 3=右连接 4=全连接）"),
            // entity.configurablejoin.jointype
            new CultureLineSeedItem("entity.configurablejoin.jointype", "zh-HK", "关联类型_hk", "关联类型（字典 sys_configurable_join_type；1=内连接 2=左连接 3=右连接 4=全连接）"),

            // entity.configurablejoin.leftsourcealias
            new CultureLineSeedItem("entity.configurablejoin.leftsourcealias", "en-US", "左表别名_us", "左表数据源别名"),
            // entity.configurablejoin.leftsourcealias
            new CultureLineSeedItem("entity.configurablejoin.leftsourcealias", "ja-JP", "左表别名_jp", "左表数据源别名"),
            // entity.configurablejoin.leftsourcealias
            new CultureLineSeedItem("entity.configurablejoin.leftsourcealias", "zh-CN", "左表别名", "左表数据源别名"),
            // entity.configurablejoin.leftsourcealias
            new CultureLineSeedItem("entity.configurablejoin.leftsourcealias", "zh-HK", "左表别名_hk", "左表数据源别名"),

            // entity.configurablejoin.leftcolumnname
            new CultureLineSeedItem("entity.configurablejoin.leftcolumnname", "en-US", "左表关联列_us", "左表关联列名"),
            // entity.configurablejoin.leftcolumnname
            new CultureLineSeedItem("entity.configurablejoin.leftcolumnname", "ja-JP", "左表关联列_jp", "左表关联列名"),
            // entity.configurablejoin.leftcolumnname
            new CultureLineSeedItem("entity.configurablejoin.leftcolumnname", "zh-CN", "左表关联列", "左表关联列名"),
            // entity.configurablejoin.leftcolumnname
            new CultureLineSeedItem("entity.configurablejoin.leftcolumnname", "zh-HK", "左表关联列_hk", "左表关联列名"),

            // entity.configurablejoin.rightsourcealias
            new CultureLineSeedItem("entity.configurablejoin.rightsourcealias", "en-US", "右表别名_us", "右表数据源别名"),
            // entity.configurablejoin.rightsourcealias
            new CultureLineSeedItem("entity.configurablejoin.rightsourcealias", "ja-JP", "右表别名_jp", "右表数据源别名"),
            // entity.configurablejoin.rightsourcealias
            new CultureLineSeedItem("entity.configurablejoin.rightsourcealias", "zh-CN", "右表别名", "右表数据源别名"),
            // entity.configurablejoin.rightsourcealias
            new CultureLineSeedItem("entity.configurablejoin.rightsourcealias", "zh-HK", "右表别名_hk", "右表数据源别名"),

            // entity.configurablejoin.rightcolumnname
            new CultureLineSeedItem("entity.configurablejoin.rightcolumnname", "en-US", "右表关联列_us", "右表关联列名"),
            // entity.configurablejoin.rightcolumnname
            new CultureLineSeedItem("entity.configurablejoin.rightcolumnname", "ja-JP", "右表关联列_jp", "右表关联列名"),
            // entity.configurablejoin.rightcolumnname
            new CultureLineSeedItem("entity.configurablejoin.rightcolumnname", "zh-CN", "右表关联列", "右表关联列名"),
            // entity.configurablejoin.rightcolumnname
            new CultureLineSeedItem("entity.configurablejoin.rightcolumnname", "zh-HK", "右表关联列_hk", "右表关联列名"),

            // entity.configurablejoin.sortorder
            new CultureLineSeedItem("entity.configurablejoin.sortorder", "en-US", "排序号_us", "排序号（回填）（JOIN 应用顺序）"),
            // entity.configurablejoin.sortorder
            new CultureLineSeedItem("entity.configurablejoin.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（JOIN 应用顺序）"),
            // entity.configurablejoin.sortorder
            new CultureLineSeedItem("entity.configurablejoin.sortorder", "zh-CN", "排序号", "排序号（回填）（JOIN 应用顺序）"),
            // entity.configurablejoin.sortorder
            new CultureLineSeedItem("entity.configurablejoin.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（JOIN 应用顺序）"),

            // entity.configurablejoin.configurable
            new CultureLineSeedItem("entity.configurablejoin.configurable", "en-US", "关联的定制报表主表_us", "关联的定制报表主表"),
            // entity.configurablejoin.configurable
            new CultureLineSeedItem("entity.configurablejoin.configurable", "ja-JP", "关联的定制报表主表_jp", "关联的定制报表主表"),
            // entity.configurablejoin.configurable
            new CultureLineSeedItem("entity.configurablejoin.configurable", "zh-CN", "关联的定制报表主表", "关联的定制报表主表"),
            // entity.configurablejoin.configurable
            new CultureLineSeedItem("entity.configurablejoin.configurable", "zh-HK", "关联的定制报表主表_hk", "关联的定制报表主表"),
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
