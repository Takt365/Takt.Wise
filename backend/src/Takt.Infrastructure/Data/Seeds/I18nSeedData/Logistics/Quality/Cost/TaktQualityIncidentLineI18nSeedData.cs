// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost
// 文件名称：TaktQualityIncidentLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktQualityIncidentLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktQualityIncidentLine 实体国际化翻译种子（键前缀 entity.qualityincidentline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktQualityIncidentLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktQualityIncidentLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 qualityincidentline 实体翻译...", tenantCode);

        foreach (var item in GetQualityIncidentLineTranslations())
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

        TaktLogger.Information("TaktQualityIncidentLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktQualityIncidentLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.qualityincidentline._self / entity.qualityincidentline.{{field}}；ResourceGroup=Cost；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetQualityIncidentLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.qualityincidentline._self
            new CultureLineSeedItem("entity.qualityincidentline._self", "en-US", "Quality Incident Line Information_us", "实体名称"),
            // entity.qualityincidentline._self
            new CultureLineSeedItem("entity.qualityincidentline._self", "ja-JP", "品质事故明细 - 废弃零件明细行信息_jp", "实体名称"),
            // entity.qualityincidentline._self
            new CultureLineSeedItem("entity.qualityincidentline._self", "zh-CN", "品质事故明细 - 废弃零件明细行信息", "实体名称"),
            // entity.qualityincidentline._self
            new CultureLineSeedItem("entity.qualityincidentline._self", "zh-HK", "品质事故明细 - 废弃零件明细行信息_hk", "实体名称"),

            // entity.qualityincidentline.qualityincidentheaderid
            new CultureLineSeedItem("entity.qualityincidentline.qualityincidentheaderid", "en-US", "品质事故主表ID_us", "品质事故主表 ID（选项 TaktQualityIncidentHeaders/options；DictValue=Id）"),
            // entity.qualityincidentline.qualityincidentheaderid
            new CultureLineSeedItem("entity.qualityincidentline.qualityincidentheaderid", "ja-JP", "品质事故主表ID_jp", "品质事故主表 ID（选项 TaktQualityIncidentHeaders/options；DictValue=Id）"),
            // entity.qualityincidentline.qualityincidentheaderid
            new CultureLineSeedItem("entity.qualityincidentline.qualityincidentheaderid", "zh-CN", "品质事故主表ID", "品质事故主表 ID（选项 TaktQualityIncidentHeaders/options；DictValue=Id）"),
            // entity.qualityincidentline.qualityincidentheaderid
            new CultureLineSeedItem("entity.qualityincidentline.qualityincidentheaderid", "zh-HK", "品质事故主表ID_hk", "品质事故主表 ID（选项 TaktQualityIncidentHeaders/options；DictValue=Id）"),

            // entity.qualityincidentline.qualityincidentcode
            new CultureLineSeedItem("entity.qualityincidentline.qualityincidentcode", "en-US", "品质事故编码_us", "品质事故编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.qualityincidentline.qualityincidentcode
            new CultureLineSeedItem("entity.qualityincidentline.qualityincidentcode", "ja-JP", "品质事故编码_jp", "品质事故编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.qualityincidentline.qualityincidentcode
            new CultureLineSeedItem("entity.qualityincidentline.qualityincidentcode", "zh-CN", "品质事故编码", "品质事故编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.qualityincidentline.qualityincidentcode
            new CultureLineSeedItem("entity.qualityincidentline.qualityincidentcode", "zh-HK", "品质事故编码_hk", "品质事故编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.qualityincidentline.linenumber
            new CultureLineSeedItem("entity.qualityincidentline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.qualityincidentline.linenumber
            new CultureLineSeedItem("entity.qualityincidentline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.qualityincidentline.linenumber
            new CultureLineSeedItem("entity.qualityincidentline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.qualityincidentline.linenumber
            new CultureLineSeedItem("entity.qualityincidentline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.qualityincidentline.materialcode
            new CultureLineSeedItem("entity.qualityincidentline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.qualityincidentline.materialcode
            new CultureLineSeedItem("entity.qualityincidentline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.qualityincidentline.materialcode
            new CultureLineSeedItem("entity.qualityincidentline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.qualityincidentline.materialcode
            new CultureLineSeedItem("entity.qualityincidentline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.qualityincidentline.materialdescription
            new CultureLineSeedItem("entity.qualityincidentline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.qualityincidentline.materialdescription
            new CultureLineSeedItem("entity.qualityincidentline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.qualityincidentline.materialdescription
            new CultureLineSeedItem("entity.qualityincidentline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.qualityincidentline.materialdescription
            new CultureLineSeedItem("entity.qualityincidentline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.qualityincidentline.scrapcost
            new CultureLineSeedItem("entity.qualityincidentline.scrapcost", "en-US", "废弃费用_us", "废弃费用(元)"),
            // entity.qualityincidentline.scrapcost
            new CultureLineSeedItem("entity.qualityincidentline.scrapcost", "ja-JP", "废弃费用_jp", "废弃费用(元)"),
            // entity.qualityincidentline.scrapcost
            new CultureLineSeedItem("entity.qualityincidentline.scrapcost", "zh-CN", "废弃费用", "废弃费用(元)"),
            // entity.qualityincidentline.scrapcost
            new CultureLineSeedItem("entity.qualityincidentline.scrapcost", "zh-HK", "废弃费用_hk", "废弃费用(元)"),

            // entity.qualityincidentline.scrapsize
            new CultureLineSeedItem("entity.qualityincidentline.scrapsize", "en-US", "废弃数量_us", "废弃数量"),
            // entity.qualityincidentline.scrapsize
            new CultureLineSeedItem("entity.qualityincidentline.scrapsize", "ja-JP", "废弃数量_jp", "废弃数量"),
            // entity.qualityincidentline.scrapsize
            new CultureLineSeedItem("entity.qualityincidentline.scrapsize", "zh-CN", "废弃数量", "废弃数量"),
            // entity.qualityincidentline.scrapsize
            new CultureLineSeedItem("entity.qualityincidentline.scrapsize", "zh-HK", "废弃数量_hk", "废弃数量"),

            // entity.qualityincidentline.partprice
            new CultureLineSeedItem("entity.qualityincidentline.partprice", "en-US", "零件单价_us", "零件单价(元)"),
            // entity.qualityincidentline.partprice
            new CultureLineSeedItem("entity.qualityincidentline.partprice", "ja-JP", "零件单价_jp", "零件单价(元)"),
            // entity.qualityincidentline.partprice
            new CultureLineSeedItem("entity.qualityincidentline.partprice", "zh-CN", "零件单价", "零件单价(元)"),
            // entity.qualityincidentline.partprice
            new CultureLineSeedItem("entity.qualityincidentline.partprice", "zh-HK", "零件单价_hk", "零件单价(元)"),

            // entity.qualityincidentline.scrapreasoncost
            new CultureLineSeedItem("entity.qualityincidentline.scrapreasoncost", "en-US", "废弃处理费用_us", "废弃处理费用(元)"),
            // entity.qualityincidentline.scrapreasoncost
            new CultureLineSeedItem("entity.qualityincidentline.scrapreasoncost", "ja-JP", "废弃处理费用_jp", "废弃处理费用(元)"),
            // entity.qualityincidentline.scrapreasoncost
            new CultureLineSeedItem("entity.qualityincidentline.scrapreasoncost", "zh-CN", "废弃处理费用", "废弃处理费用(元)"),
            // entity.qualityincidentline.scrapreasoncost
            new CultureLineSeedItem("entity.qualityincidentline.scrapreasoncost", "zh-HK", "废弃处理费用_hk", "废弃处理费用(元)"),

            // entity.qualityincidentline.freightcharges
            new CultureLineSeedItem("entity.qualityincidentline.freightcharges", "en-US", "运费_us", "运费(元)"),
            // entity.qualityincidentline.freightcharges
            new CultureLineSeedItem("entity.qualityincidentline.freightcharges", "ja-JP", "运费_jp", "运费(元)"),
            // entity.qualityincidentline.freightcharges
            new CultureLineSeedItem("entity.qualityincidentline.freightcharges", "zh-CN", "运费", "运费(元)"),
            // entity.qualityincidentline.freightcharges
            new CultureLineSeedItem("entity.qualityincidentline.freightcharges", "zh-HK", "运费_hk", "运费(元)"),

            // entity.qualityincidentline.otherexpenses
            new CultureLineSeedItem("entity.qualityincidentline.otherexpenses", "en-US", "其他费用_us", "其他费用(元)"),
            // entity.qualityincidentline.otherexpenses
            new CultureLineSeedItem("entity.qualityincidentline.otherexpenses", "ja-JP", "其他费用_jp", "其他费用(元)"),
            // entity.qualityincidentline.otherexpenses
            new CultureLineSeedItem("entity.qualityincidentline.otherexpenses", "zh-CN", "其他费用", "其他费用(元)"),
            // entity.qualityincidentline.otherexpenses
            new CultureLineSeedItem("entity.qualityincidentline.otherexpenses", "zh-HK", "其他费用_hk", "其他费用(元)"),

            // entity.qualityincidentline.reasonworktimeminutes
            new CultureLineSeedItem("entity.qualityincidentline.reasonworktimeminutes", "en-US", "处理作业时间_us", "处理作业时间(分钟)"),
            // entity.qualityincidentline.reasonworktimeminutes
            new CultureLineSeedItem("entity.qualityincidentline.reasonworktimeminutes", "ja-JP", "处理作业时间_jp", "处理作业时间(分钟)"),
            // entity.qualityincidentline.reasonworktimeminutes
            new CultureLineSeedItem("entity.qualityincidentline.reasonworktimeminutes", "zh-CN", "处理作业时间", "处理作业时间(分钟)"),
            // entity.qualityincidentline.reasonworktimeminutes
            new CultureLineSeedItem("entity.qualityincidentline.reasonworktimeminutes", "zh-HK", "处理作业时间_hk", "处理作业时间(分钟)"),

            // entity.qualityincidentline.tax
            new CultureLineSeedItem("entity.qualityincidentline.tax", "en-US", "关税_us", "关税(元)"),
            // entity.qualityincidentline.tax
            new CultureLineSeedItem("entity.qualityincidentline.tax", "ja-JP", "关税_jp", "关税(元)"),
            // entity.qualityincidentline.tax
            new CultureLineSeedItem("entity.qualityincidentline.tax", "zh-CN", "关税", "关税(元)"),
            // entity.qualityincidentline.tax
            new CultureLineSeedItem("entity.qualityincidentline.tax", "zh-HK", "关税_hk", "关税(元)"),

            // entity.qualityincidentline.reasonotherexpenses
            new CultureLineSeedItem("entity.qualityincidentline.reasonotherexpenses", "en-US", "处理发生其他费用_us", "处理发生其他费用(元)"),
            // entity.qualityincidentline.reasonotherexpenses
            new CultureLineSeedItem("entity.qualityincidentline.reasonotherexpenses", "ja-JP", "处理发生其他费用_jp", "处理发生其他费用(元)"),
            // entity.qualityincidentline.reasonotherexpenses
            new CultureLineSeedItem("entity.qualityincidentline.reasonotherexpenses", "zh-CN", "处理发生其他费用", "处理发生其他费用(元)"),
            // entity.qualityincidentline.reasonotherexpenses
            new CultureLineSeedItem("entity.qualityincidentline.reasonotherexpenses", "zh-HK", "处理发生其他费用_hk", "处理发生其他费用(元)"),

            // entity.qualityincidentline.scrapnote
            new CultureLineSeedItem("entity.qualityincidentline.scrapnote", "en-US", "废弃备注_us", "废弃备注"),
            // entity.qualityincidentline.scrapnote
            new CultureLineSeedItem("entity.qualityincidentline.scrapnote", "ja-JP", "废弃备注_jp", "废弃备注"),
            // entity.qualityincidentline.scrapnote
            new CultureLineSeedItem("entity.qualityincidentline.scrapnote", "zh-CN", "废弃备注", "废弃备注"),
            // entity.qualityincidentline.scrapnote
            new CultureLineSeedItem("entity.qualityincidentline.scrapnote", "zh-HK", "废弃备注_hk", "废弃备注"),

            // entity.qualityincidentline.isobsolete
            new CultureLineSeedItem("entity.qualityincidentline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityincidentline.isobsolete
            new CultureLineSeedItem("entity.qualityincidentline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityincidentline.isobsolete
            new CultureLineSeedItem("entity.qualityincidentline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityincidentline.isobsolete
            new CultureLineSeedItem("entity.qualityincidentline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.qualityincidentline.incident
            new CultureLineSeedItem("entity.qualityincidentline.incident", "en-US", "品质事故主表_us", "品质事故主表(导航属性)"),
            // entity.qualityincidentline.incident
            new CultureLineSeedItem("entity.qualityincidentline.incident", "ja-JP", "品质事故主表_jp", "品质事故主表(导航属性)"),
            // entity.qualityincidentline.incident
            new CultureLineSeedItem("entity.qualityincidentline.incident", "zh-CN", "品质事故主表", "品质事故主表(导航属性)"),
            // entity.qualityincidentline.incident
            new CultureLineSeedItem("entity.qualityincidentline.incident", "zh-HK", "品质事故主表_hk", "品质事故主表(导航属性)"),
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
