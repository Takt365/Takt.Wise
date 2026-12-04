// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom
// 文件名称：TaktRoutingLineArgumentI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktRoutingLineArgument 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom;

/// <summary>
/// TaktRoutingLineArgument 实体国际化翻译种子（键前缀 entity.routinglineargument.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktRoutingLineArgumentI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktRoutingLineArgument 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 routinglineargument 实体翻译...", tenantCode);

        foreach (var item in GetRoutingLineArgumentTranslations())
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

        TaktLogger.Information("TaktRoutingLineArgument 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktRoutingLineArgument 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.routinglineargument._self / entity.routinglineargument.{{field}}；ResourceGroup=Bom；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetRoutingLineArgumentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.routinglineargument._self
            new CultureLineSeedItem("entity.routinglineargument._self", "en-US", "Routing Line Argument Information_us", "实体名称"),
            // entity.routinglineargument._self
            new CultureLineSeedItem("entity.routinglineargument._self", "ja-JP", "工艺路线工序参数定义信息_jp", "实体名称"),
            // entity.routinglineargument._self
            new CultureLineSeedItem("entity.routinglineargument._self", "zh-CN", "工艺路线工序参数定义信息", "实体名称"),
            // entity.routinglineargument._self
            new CultureLineSeedItem("entity.routinglineargument._self", "zh-HK", "工艺路线工序参数定义信息_hk", "实体名称"),

            // entity.routinglineargument.routinglineid
            new CultureLineSeedItem("entity.routinglineargument.routinglineid", "en-US", "工序ID_us", "工艺路线明细 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.routinglineargument.routinglineid
            new CultureLineSeedItem("entity.routinglineargument.routinglineid", "ja-JP", "工序ID_jp", "工艺路线明细 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.routinglineargument.routinglineid
            new CultureLineSeedItem("entity.routinglineargument.routinglineid", "zh-CN", "工序ID", "工艺路线明细 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.routinglineargument.routinglineid
            new CultureLineSeedItem("entity.routinglineargument.routinglineid", "zh-HK", "工序ID_hk", "工艺路线明细 ID（选项 TaktRoutingLines/options；DictValue=Id）"),

            // entity.routinglineargument.paramcode
            new CultureLineSeedItem("entity.routinglineargument.paramcode", "en-US", "参数编码_us", "参数编码"),
            // entity.routinglineargument.paramcode
            new CultureLineSeedItem("entity.routinglineargument.paramcode", "ja-JP", "参数编码_jp", "参数编码"),
            // entity.routinglineargument.paramcode
            new CultureLineSeedItem("entity.routinglineargument.paramcode", "zh-CN", "参数编码", "参数编码"),
            // entity.routinglineargument.paramcode
            new CultureLineSeedItem("entity.routinglineargument.paramcode", "zh-HK", "参数编码_hk", "参数编码"),

            // entity.routinglineargument.paramname
            new CultureLineSeedItem("entity.routinglineargument.paramname", "en-US", "参数名称_us", "参数名称"),
            // entity.routinglineargument.paramname
            new CultureLineSeedItem("entity.routinglineargument.paramname", "ja-JP", "参数名称_jp", "参数名称"),
            // entity.routinglineargument.paramname
            new CultureLineSeedItem("entity.routinglineargument.paramname", "zh-CN", "参数名称", "参数名称"),
            // entity.routinglineargument.paramname
            new CultureLineSeedItem("entity.routinglineargument.paramname", "zh-HK", "参数名称_hk", "参数名称"),

            // entity.routinglineargument.paramunit
            new CultureLineSeedItem("entity.routinglineargument.paramunit", "en-US", "单位_us", "单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.routinglineargument.paramunit
            new CultureLineSeedItem("entity.routinglineargument.paramunit", "ja-JP", "单位_jp", "单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.routinglineargument.paramunit
            new CultureLineSeedItem("entity.routinglineargument.paramunit", "zh-CN", "单位", "单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.routinglineargument.paramunit
            new CultureLineSeedItem("entity.routinglineargument.paramunit", "zh-HK", "单位_hk", "单位（字典 logistics_materials_unit_of_measure_code）"),

            // entity.routinglineargument.standardvalue
            new CultureLineSeedItem("entity.routinglineargument.standardvalue", "en-US", "标准值_us", "标准值"),
            // entity.routinglineargument.standardvalue
            new CultureLineSeedItem("entity.routinglineargument.standardvalue", "ja-JP", "标准值_jp", "标准值"),
            // entity.routinglineargument.standardvalue
            new CultureLineSeedItem("entity.routinglineargument.standardvalue", "zh-CN", "标准值", "标准值"),
            // entity.routinglineargument.standardvalue
            new CultureLineSeedItem("entity.routinglineargument.standardvalue", "zh-HK", "标准值_hk", "标准值"),

            // entity.routinglineargument.lowerlimit
            new CultureLineSeedItem("entity.routinglineargument.lowerlimit", "en-US", "下限_us", "下限"),
            // entity.routinglineargument.lowerlimit
            new CultureLineSeedItem("entity.routinglineargument.lowerlimit", "ja-JP", "下限_jp", "下限"),
            // entity.routinglineargument.lowerlimit
            new CultureLineSeedItem("entity.routinglineargument.lowerlimit", "zh-CN", "下限", "下限"),
            // entity.routinglineargument.lowerlimit
            new CultureLineSeedItem("entity.routinglineargument.lowerlimit", "zh-HK", "下限_hk", "下限"),

            // entity.routinglineargument.upperlimit
            new CultureLineSeedItem("entity.routinglineargument.upperlimit", "en-US", "上限_us", "上限"),
            // entity.routinglineargument.upperlimit
            new CultureLineSeedItem("entity.routinglineargument.upperlimit", "ja-JP", "上限_jp", "上限"),
            // entity.routinglineargument.upperlimit
            new CultureLineSeedItem("entity.routinglineargument.upperlimit", "zh-CN", "上限", "上限"),
            // entity.routinglineargument.upperlimit
            new CultureLineSeedItem("entity.routinglineargument.upperlimit", "zh-HK", "上限_hk", "上限"),

            // entity.routinglineargument.sortorder
            new CultureLineSeedItem("entity.routinglineargument.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.routinglineargument.sortorder
            new CultureLineSeedItem("entity.routinglineargument.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.routinglineargument.sortorder
            new CultureLineSeedItem("entity.routinglineargument.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.routinglineargument.sortorder
            new CultureLineSeedItem("entity.routinglineargument.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.routinglineargument.routingline
            new CultureLineSeedItem("entity.routinglineargument.routingline", "en-US", "工序_us", "工序"),
            // entity.routinglineargument.routingline
            new CultureLineSeedItem("entity.routinglineargument.routingline", "ja-JP", "工序_jp", "工序"),
            // entity.routinglineargument.routingline
            new CultureLineSeedItem("entity.routinglineargument.routingline", "zh-CN", "工序", "工序"),
            // entity.routinglineargument.routingline
            new CultureLineSeedItem("entity.routinglineargument.routingline", "zh-HK", "工序_hk", "工序"),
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
        cultureLine.ResourceGroup = "Bom";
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
