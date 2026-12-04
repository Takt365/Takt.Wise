// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials
// 文件名称：TaktMaterialValuationI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMaterialValuation 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials;

/// <summary>
/// TaktMaterialValuation 实体国际化翻译种子（键前缀 entity.materialvaluation.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMaterialValuationI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMaterialValuation 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 materialvaluation 实体翻译...", tenantCode);

        foreach (var item in GetMaterialValuationTranslations())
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

        TaktLogger.Information("TaktMaterialValuation 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMaterialValuation 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.materialvaluation._self / entity.materialvaluation.{{field}}；ResourceGroup=Materials；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMaterialValuationTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.materialvaluation._self
            new CultureLineSeedItem("entity.materialvaluation._self", "en-US", "Material Valuation Information_us", "实体名称"),
            // entity.materialvaluation._self
            new CultureLineSeedItem("entity.materialvaluation._self", "ja-JP", "物料评估信息_jp", "实体名称"),
            // entity.materialvaluation._self
            new CultureLineSeedItem("entity.materialvaluation._self", "zh-CN", "物料评估信息", "实体名称"),
            // entity.materialvaluation._self
            new CultureLineSeedItem("entity.materialvaluation._self", "zh-HK", "物料评估信息_hk", "实体名称"),

            // entity.materialvaluation.periodcode
            new CultureLineSeedItem("entity.materialvaluation.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；Length=7）"),
            // entity.materialvaluation.periodcode
            new CultureLineSeedItem("entity.materialvaluation.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；Length=7）"),
            // entity.materialvaluation.periodcode
            new CultureLineSeedItem("entity.materialvaluation.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；Length=7）"),
            // entity.materialvaluation.periodcode
            new CultureLineSeedItem("entity.materialvaluation.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；Length=7）"),

            // entity.materialvaluation.materialcode
            new CultureLineSeedItem("entity.materialvaluation.materialcode", "en-US", "物料_us", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.materialvaluation.materialcode
            new CultureLineSeedItem("entity.materialvaluation.materialcode", "ja-JP", "物料_jp", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.materialvaluation.materialcode
            new CultureLineSeedItem("entity.materialvaluation.materialcode", "zh-CN", "物料", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.materialvaluation.materialcode
            new CultureLineSeedItem("entity.materialvaluation.materialcode", "zh-HK", "物料_hk", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.materialvaluation.materialdescription
            new CultureLineSeedItem("entity.materialvaluation.materialdescription", "en-US", "物料描述_us", "物料描述（Length=40）"),
            // entity.materialvaluation.materialdescription
            new CultureLineSeedItem("entity.materialvaluation.materialdescription", "ja-JP", "物料描述_jp", "物料描述（Length=40）"),
            // entity.materialvaluation.materialdescription
            new CultureLineSeedItem("entity.materialvaluation.materialdescription", "zh-CN", "物料描述", "物料描述（Length=40）"),
            // entity.materialvaluation.materialdescription
            new CultureLineSeedItem("entity.materialvaluation.materialdescription", "zh-HK", "物料描述_hk", "物料描述（Length=40）"),

            // entity.materialvaluation.totalstock
            new CultureLineSeedItem("entity.materialvaluation.totalstock", "en-US", "总库存_us", "总库存（基本单位，4 位小数）"),
            // entity.materialvaluation.totalstock
            new CultureLineSeedItem("entity.materialvaluation.totalstock", "ja-JP", "总库存_jp", "总库存（基本单位，4 位小数）"),
            // entity.materialvaluation.totalstock
            new CultureLineSeedItem("entity.materialvaluation.totalstock", "zh-CN", "总库存", "总库存（基本单位，4 位小数）"),
            // entity.materialvaluation.totalstock
            new CultureLineSeedItem("entity.materialvaluation.totalstock", "zh-HK", "总库存_hk", "总库存（基本单位，4 位小数）"),

            // entity.materialvaluation.totalvalue
            new CultureLineSeedItem("entity.materialvaluation.totalvalue", "en-US", "总价值_us", "总价值（2 位小数）"),
            // entity.materialvaluation.totalvalue
            new CultureLineSeedItem("entity.materialvaluation.totalvalue", "ja-JP", "总价值_jp", "总价值（2 位小数）"),
            // entity.materialvaluation.totalvalue
            new CultureLineSeedItem("entity.materialvaluation.totalvalue", "zh-CN", "总价值", "总价值（2 位小数）"),
            // entity.materialvaluation.totalvalue
            new CultureLineSeedItem("entity.materialvaluation.totalvalue", "zh-HK", "总价值_hk", "总价值（2 位小数）"),

            // entity.materialvaluation.pricecontrol
            new CultureLineSeedItem("entity.materialvaluation.pricecontrol", "en-US", "价格控制_us", "价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）"),
            // entity.materialvaluation.pricecontrol
            new CultureLineSeedItem("entity.materialvaluation.pricecontrol", "ja-JP", "价格控制_jp", "价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）"),
            // entity.materialvaluation.pricecontrol
            new CultureLineSeedItem("entity.materialvaluation.pricecontrol", "zh-CN", "价格控制", "价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）"),
            // entity.materialvaluation.pricecontrol
            new CultureLineSeedItem("entity.materialvaluation.pricecontrol", "zh-HK", "价格控制_hk", "价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）"),

            // entity.materialvaluation.movingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.movingaverageprice", "en-US", "移动平均价_us", "移动平均价（decimal，5 位小数；相对价格单位）"),
            // entity.materialvaluation.movingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.movingaverageprice", "ja-JP", "移动平均价_jp", "移动平均价（decimal，5 位小数；相对价格单位）"),
            // entity.materialvaluation.movingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.movingaverageprice", "zh-CN", "移动平均价", "移动平均价（decimal，5 位小数；相对价格单位）"),
            // entity.materialvaluation.movingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.movingaverageprice", "zh-HK", "移动平均价_hk", "移动平均价（decimal，5 位小数；相对价格单位）"),

            // entity.materialvaluation.standardprice
            new CultureLineSeedItem("entity.materialvaluation.standardprice", "en-US", "标准价格_us", "标准价格（decimal，5 位小数；相对价格单位）"),
            // entity.materialvaluation.standardprice
            new CultureLineSeedItem("entity.materialvaluation.standardprice", "ja-JP", "标准价格_jp", "标准价格（decimal，5 位小数；相对价格单位）"),
            // entity.materialvaluation.standardprice
            new CultureLineSeedItem("entity.materialvaluation.standardprice", "zh-CN", "标准价格", "标准价格（decimal，5 位小数；相对价格单位）"),
            // entity.materialvaluation.standardprice
            new CultureLineSeedItem("entity.materialvaluation.standardprice", "zh-HK", "标准价格_hk", "标准价格（decimal，5 位小数；相对价格单位）"),

            // entity.materialvaluation.priceunit
            new CultureLineSeedItem("entity.materialvaluation.priceunit", "en-US", "价格单位_us", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.materialvaluation.priceunit
            new CultureLineSeedItem("entity.materialvaluation.priceunit", "ja-JP", "价格单位_jp", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.materialvaluation.priceunit
            new CultureLineSeedItem("entity.materialvaluation.priceunit", "zh-CN", "价格单位", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.materialvaluation.priceunit
            new CultureLineSeedItem("entity.materialvaluation.priceunit", "zh-HK", "价格单位_hk", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),

            // entity.materialvaluation.currencycode
            new CultureLineSeedItem("entity.materialvaluation.currencycode", "en-US", "币种_us", "币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.materialvaluation.currencycode
            new CultureLineSeedItem("entity.materialvaluation.currencycode", "ja-JP", "币种_jp", "币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.materialvaluation.currencycode
            new CultureLineSeedItem("entity.materialvaluation.currencycode", "zh-CN", "币种", "币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.materialvaluation.currencycode
            new CultureLineSeedItem("entity.materialvaluation.currencycode", "zh-HK", "币种_hk", "币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.materialvaluation.valuationcategory
            new CultureLineSeedItem("entity.materialvaluation.valuationcategory", "en-US", "评估类别_us", "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.materialvaluation.valuationcategory
            new CultureLineSeedItem("entity.materialvaluation.valuationcategory", "ja-JP", "评估类别_jp", "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.materialvaluation.valuationcategory
            new CultureLineSeedItem("entity.materialvaluation.valuationcategory", "zh-CN", "评估类别", "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.materialvaluation.valuationcategory
            new CultureLineSeedItem("entity.materialvaluation.valuationcategory", "zh-HK", "评估类别_hk", "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),

            // entity.materialvaluation.priorperiodtotalstock
            new CultureLineSeedItem("entity.materialvaluation.priorperiodtotalstock", "en-US", "前期总库存_us", "前期总库存（基本单位，4 位小数）"),
            // entity.materialvaluation.priorperiodtotalstock
            new CultureLineSeedItem("entity.materialvaluation.priorperiodtotalstock", "ja-JP", "前期总库存_jp", "前期总库存（基本单位，4 位小数）"),
            // entity.materialvaluation.priorperiodtotalstock
            new CultureLineSeedItem("entity.materialvaluation.priorperiodtotalstock", "zh-CN", "前期总库存", "前期总库存（基本单位，4 位小数）"),
            // entity.materialvaluation.priorperiodtotalstock
            new CultureLineSeedItem("entity.materialvaluation.priorperiodtotalstock", "zh-HK", "前期总库存_hk", "前期总库存（基本单位，4 位小数）"),

            // entity.materialvaluation.priorperiodtotalvalue
            new CultureLineSeedItem("entity.materialvaluation.priorperiodtotalvalue", "en-US", "前期总值_us", "前期总值（2 位小数）"),
            // entity.materialvaluation.priorperiodtotalvalue
            new CultureLineSeedItem("entity.materialvaluation.priorperiodtotalvalue", "ja-JP", "前期总值_jp", "前期总值（2 位小数）"),
            // entity.materialvaluation.priorperiodtotalvalue
            new CultureLineSeedItem("entity.materialvaluation.priorperiodtotalvalue", "zh-CN", "前期总值", "前期总值（2 位小数）"),
            // entity.materialvaluation.priorperiodtotalvalue
            new CultureLineSeedItem("entity.materialvaluation.priorperiodtotalvalue", "zh-HK", "前期总值_hk", "前期总值（2 位小数）"),

            // entity.materialvaluation.priorperiodpricecontrol
            new CultureLineSeedItem("entity.materialvaluation.priorperiodpricecontrol", "en-US", "前期间价格控制_us", "前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）"),
            // entity.materialvaluation.priorperiodpricecontrol
            new CultureLineSeedItem("entity.materialvaluation.priorperiodpricecontrol", "ja-JP", "前期间价格控制_jp", "前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）"),
            // entity.materialvaluation.priorperiodpricecontrol
            new CultureLineSeedItem("entity.materialvaluation.priorperiodpricecontrol", "zh-CN", "前期间价格控制", "前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）"),
            // entity.materialvaluation.priorperiodpricecontrol
            new CultureLineSeedItem("entity.materialvaluation.priorperiodpricecontrol", "zh-HK", "前期间价格控制_hk", "前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）"),

            // entity.materialvaluation.priorperiodmovingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.priorperiodmovingaverageprice", "en-US", "前期移动平均价_us", "前期移动平均价（decimal，5 位小数；相对前期价格单位）"),
            // entity.materialvaluation.priorperiodmovingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.priorperiodmovingaverageprice", "ja-JP", "前期移动平均价_jp", "前期移动平均价（decimal，5 位小数；相对前期价格单位）"),
            // entity.materialvaluation.priorperiodmovingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.priorperiodmovingaverageprice", "zh-CN", "前期移动平均价", "前期移动平均价（decimal，5 位小数；相对前期价格单位）"),
            // entity.materialvaluation.priorperiodmovingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.priorperiodmovingaverageprice", "zh-HK", "前期移动平均价_hk", "前期移动平均价（decimal，5 位小数；相对前期价格单位）"),

            // entity.materialvaluation.priorperiodstandardprice
            new CultureLineSeedItem("entity.materialvaluation.priorperiodstandardprice", "en-US", "前期标准价格_us", "前期标准价格（decimal，5 位小数；相对前期价格单位）"),
            // entity.materialvaluation.priorperiodstandardprice
            new CultureLineSeedItem("entity.materialvaluation.priorperiodstandardprice", "ja-JP", "前期标准价格_jp", "前期标准价格（decimal，5 位小数；相对前期价格单位）"),
            // entity.materialvaluation.priorperiodstandardprice
            new CultureLineSeedItem("entity.materialvaluation.priorperiodstandardprice", "zh-CN", "前期标准价格", "前期标准价格（decimal，5 位小数；相对前期价格单位）"),
            // entity.materialvaluation.priorperiodstandardprice
            new CultureLineSeedItem("entity.materialvaluation.priorperiodstandardprice", "zh-HK", "前期标准价格_hk", "前期标准价格（decimal，5 位小数；相对前期价格单位）"),

            // entity.materialvaluation.priorperiodpriceunit
            new CultureLineSeedItem("entity.materialvaluation.priorperiodpriceunit", "en-US", "前期价格单位_us", "前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）"),
            // entity.materialvaluation.priorperiodpriceunit
            new CultureLineSeedItem("entity.materialvaluation.priorperiodpriceunit", "ja-JP", "前期价格单位_jp", "前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）"),
            // entity.materialvaluation.priorperiodpriceunit
            new CultureLineSeedItem("entity.materialvaluation.priorperiodpriceunit", "zh-CN", "前期价格单位", "前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）"),
            // entity.materialvaluation.priorperiodpriceunit
            new CultureLineSeedItem("entity.materialvaluation.priorperiodpriceunit", "zh-HK", "前期价格单位_hk", "前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）"),

            // entity.materialvaluation.priorperiodvaluationcategory
            new CultureLineSeedItem("entity.materialvaluation.priorperiodvaluationcategory", "en-US", "前期评估类别_us", "前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.materialvaluation.priorperiodvaluationcategory
            new CultureLineSeedItem("entity.materialvaluation.priorperiodvaluationcategory", "ja-JP", "前期评估类别_jp", "前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.materialvaluation.priorperiodvaluationcategory
            new CultureLineSeedItem("entity.materialvaluation.priorperiodvaluationcategory", "zh-CN", "前期评估类别", "前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.materialvaluation.priorperiodvaluationcategory
            new CultureLineSeedItem("entity.materialvaluation.priorperiodvaluationcategory", "zh-HK", "前期评估类别_hk", "前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),

            // entity.materialvaluation.prioryeartotalstock
            new CultureLineSeedItem("entity.materialvaluation.prioryeartotalstock", "en-US", "上年总库存_us", "上年总库存（基本单位，4 位小数）"),
            // entity.materialvaluation.prioryeartotalstock
            new CultureLineSeedItem("entity.materialvaluation.prioryeartotalstock", "ja-JP", "上年总库存_jp", "上年总库存（基本单位，4 位小数）"),
            // entity.materialvaluation.prioryeartotalstock
            new CultureLineSeedItem("entity.materialvaluation.prioryeartotalstock", "zh-CN", "上年总库存", "上年总库存（基本单位，4 位小数）"),
            // entity.materialvaluation.prioryeartotalstock
            new CultureLineSeedItem("entity.materialvaluation.prioryeartotalstock", "zh-HK", "上年总库存_hk", "上年总库存（基本单位，4 位小数）"),

            // entity.materialvaluation.prioryeartotalvalue
            new CultureLineSeedItem("entity.materialvaluation.prioryeartotalvalue", "en-US", "上年总值_us", "上年总值（2 位小数）"),
            // entity.materialvaluation.prioryeartotalvalue
            new CultureLineSeedItem("entity.materialvaluation.prioryeartotalvalue", "ja-JP", "上年总值_jp", "上年总值（2 位小数）"),
            // entity.materialvaluation.prioryeartotalvalue
            new CultureLineSeedItem("entity.materialvaluation.prioryeartotalvalue", "zh-CN", "上年总值", "上年总值（2 位小数）"),
            // entity.materialvaluation.prioryeartotalvalue
            new CultureLineSeedItem("entity.materialvaluation.prioryeartotalvalue", "zh-HK", "上年总值_hk", "上年总值（2 位小数）"),

            // entity.materialvaluation.prioryearpricecontrol
            new CultureLineSeedItem("entity.materialvaluation.prioryearpricecontrol", "en-US", "上年价格控制_us", "上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）"),
            // entity.materialvaluation.prioryearpricecontrol
            new CultureLineSeedItem("entity.materialvaluation.prioryearpricecontrol", "ja-JP", "上年价格控制_jp", "上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）"),
            // entity.materialvaluation.prioryearpricecontrol
            new CultureLineSeedItem("entity.materialvaluation.prioryearpricecontrol", "zh-CN", "上年价格控制", "上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）"),
            // entity.materialvaluation.prioryearpricecontrol
            new CultureLineSeedItem("entity.materialvaluation.prioryearpricecontrol", "zh-HK", "上年价格控制_hk", "上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）"),

            // entity.materialvaluation.prioryearmovingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.prioryearmovingaverageprice", "en-US", "上年移动平均价_us", "上年移动平均价（decimal，5 位小数；相对上年价格单位）"),
            // entity.materialvaluation.prioryearmovingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.prioryearmovingaverageprice", "ja-JP", "上年移动平均价_jp", "上年移动平均价（decimal，5 位小数；相对上年价格单位）"),
            // entity.materialvaluation.prioryearmovingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.prioryearmovingaverageprice", "zh-CN", "上年移动平均价", "上年移动平均价（decimal，5 位小数；相对上年价格单位）"),
            // entity.materialvaluation.prioryearmovingaverageprice
            new CultureLineSeedItem("entity.materialvaluation.prioryearmovingaverageprice", "zh-HK", "上年移动平均价_hk", "上年移动平均价（decimal，5 位小数；相对上年价格单位）"),

            // entity.materialvaluation.prioryearstandardprice
            new CultureLineSeedItem("entity.materialvaluation.prioryearstandardprice", "en-US", "上年标准价格_us", "上年标准价格（decimal，5 位小数；相对上年价格单位）"),
            // entity.materialvaluation.prioryearstandardprice
            new CultureLineSeedItem("entity.materialvaluation.prioryearstandardprice", "ja-JP", "上年标准价格_jp", "上年标准价格（decimal，5 位小数；相对上年价格单位）"),
            // entity.materialvaluation.prioryearstandardprice
            new CultureLineSeedItem("entity.materialvaluation.prioryearstandardprice", "zh-CN", "上年标准价格", "上年标准价格（decimal，5 位小数；相对上年价格单位）"),
            // entity.materialvaluation.prioryearstandardprice
            new CultureLineSeedItem("entity.materialvaluation.prioryearstandardprice", "zh-HK", "上年标准价格_hk", "上年标准价格（decimal，5 位小数；相对上年价格单位）"),

            // entity.materialvaluation.prioryearpriceunit
            new CultureLineSeedItem("entity.materialvaluation.prioryearpriceunit", "en-US", "上年价格单位_us", "上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）"),
            // entity.materialvaluation.prioryearpriceunit
            new CultureLineSeedItem("entity.materialvaluation.prioryearpriceunit", "ja-JP", "上年价格单位_jp", "上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）"),
            // entity.materialvaluation.prioryearpriceunit
            new CultureLineSeedItem("entity.materialvaluation.prioryearpriceunit", "zh-CN", "上年价格单位", "上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）"),
            // entity.materialvaluation.prioryearpriceunit
            new CultureLineSeedItem("entity.materialvaluation.prioryearpriceunit", "zh-HK", "上年价格单位_hk", "上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）"),

            // entity.materialvaluation.prioryearvaluationcategory
            new CultureLineSeedItem("entity.materialvaluation.prioryearvaluationcategory", "en-US", "上年评估类别_us", "上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.materialvaluation.prioryearvaluationcategory
            new CultureLineSeedItem("entity.materialvaluation.prioryearvaluationcategory", "ja-JP", "上年评估类别_jp", "上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.materialvaluation.prioryearvaluationcategory
            new CultureLineSeedItem("entity.materialvaluation.prioryearvaluationcategory", "zh-CN", "上年评估类别", "上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.materialvaluation.prioryearvaluationcategory
            new CultureLineSeedItem("entity.materialvaluation.prioryearvaluationcategory", "zh-HK", "上年评估类别_hk", "上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),

            // entity.materialvaluation.lastpricechangedate
            new CultureLineSeedItem("entity.materialvaluation.lastpricechangedate", "en-US", "最近价格更改日期_us", "最近价格更改日期"),
            // entity.materialvaluation.lastpricechangedate
            new CultureLineSeedItem("entity.materialvaluation.lastpricechangedate", "ja-JP", "最近价格更改日期_jp", "最近价格更改日期"),
            // entity.materialvaluation.lastpricechangedate
            new CultureLineSeedItem("entity.materialvaluation.lastpricechangedate", "zh-CN", "最近价格更改日期", "最近价格更改日期"),
            // entity.materialvaluation.lastpricechangedate
            new CultureLineSeedItem("entity.materialvaluation.lastpricechangedate", "zh-HK", "最近价格更改日期_hk", "最近价格更改日期"),

            // entity.materialvaluation.productcostingcode
            new CultureLineSeedItem("entity.materialvaluation.productcostingcode", "en-US", "产品成本核算号_us", "产品成本核算号（Length=40）"),
            // entity.materialvaluation.productcostingcode
            new CultureLineSeedItem("entity.materialvaluation.productcostingcode", "ja-JP", "产品成本核算号_jp", "产品成本核算号（Length=40）"),
            // entity.materialvaluation.productcostingcode
            new CultureLineSeedItem("entity.materialvaluation.productcostingcode", "zh-CN", "产品成本核算号", "产品成本核算号（Length=40）"),
            // entity.materialvaluation.productcostingcode
            new CultureLineSeedItem("entity.materialvaluation.productcostingcode", "zh-HK", "产品成本核算号_hk", "产品成本核算号（Length=40）"),

            // entity.materialvaluation.costestimatecode
            new CultureLineSeedItem("entity.materialvaluation.costestimatecode", "en-US", "成本估算编号_us", "成本估算编号（Length=40）"),
            // entity.materialvaluation.costestimatecode
            new CultureLineSeedItem("entity.materialvaluation.costestimatecode", "ja-JP", "成本估算编号_jp", "成本估算编号（Length=40）"),
            // entity.materialvaluation.costestimatecode
            new CultureLineSeedItem("entity.materialvaluation.costestimatecode", "zh-CN", "成本估算编号", "成本估算编号（Length=40）"),
            // entity.materialvaluation.costestimatecode
            new CultureLineSeedItem("entity.materialvaluation.costestimatecode", "zh-HK", "成本估算编号_hk", "成本估算编号（Length=40）"),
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
        cultureLine.ResourceGroup = "Materials";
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
