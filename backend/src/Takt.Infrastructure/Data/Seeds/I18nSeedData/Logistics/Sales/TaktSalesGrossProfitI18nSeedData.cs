// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesGrossProfitI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesGrossProfit 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales;

/// <summary>
/// TaktSalesGrossProfit 实体国际化翻译种子（键前缀 entity.salesgrossprofit.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesGrossProfitI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesGrossProfit 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesgrossprofit 实体翻译...", tenantCode);

        foreach (var item in GetSalesGrossProfitTranslations())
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

        TaktLogger.Information("TaktSalesGrossProfit 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesGrossProfit 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesgrossprofit._self / entity.salesgrossprofit.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesGrossProfitTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesgrossprofit._self
            new CultureLineSeedItem("entity.salesgrossprofit._self", "en-US", "Sales Gross Profit Information_us", "实体名称"),
            // entity.salesgrossprofit._self
            new CultureLineSeedItem("entity.salesgrossprofit._self", "ja-JP", "销售毛利表信息_jp", "实体名称"),
            // entity.salesgrossprofit._self
            new CultureLineSeedItem("entity.salesgrossprofit._self", "zh-CN", "销售毛利表信息", "实体名称"),
            // entity.salesgrossprofit._self
            new CultureLineSeedItem("entity.salesgrossprofit._self", "zh-HK", "销售毛利表信息_hk", "实体名称"),

            // entity.salesgrossprofit.periodcode
            new CultureLineSeedItem("entity.salesgrossprofit.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）"),
            // entity.salesgrossprofit.periodcode
            new CultureLineSeedItem("entity.salesgrossprofit.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）"),
            // entity.salesgrossprofit.periodcode
            new CultureLineSeedItem("entity.salesgrossprofit.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）"),
            // entity.salesgrossprofit.periodcode
            new CultureLineSeedItem("entity.salesgrossprofit.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）"),

            // entity.salesgrossprofit.materialcode
            new CultureLineSeedItem("entity.salesgrossprofit.materialcode", "en-US", "成品物料_us", "成品物料（本厂物料编码）"),
            // entity.salesgrossprofit.materialcode
            new CultureLineSeedItem("entity.salesgrossprofit.materialcode", "ja-JP", "成品物料_jp", "成品物料（本厂物料编码）"),
            // entity.salesgrossprofit.materialcode
            new CultureLineSeedItem("entity.salesgrossprofit.materialcode", "zh-CN", "成品物料", "成品物料（本厂物料编码）"),
            // entity.salesgrossprofit.materialcode
            new CultureLineSeedItem("entity.salesgrossprofit.materialcode", "zh-HK", "成品物料_hk", "成品物料（本厂物料编码）"),

            // entity.salesgrossprofit.materialdescription
            new CultureLineSeedItem("entity.salesgrossprofit.materialdescription", "en-US", "物料描述_us", "物料描述"),
            // entity.salesgrossprofit.materialdescription
            new CultureLineSeedItem("entity.salesgrossprofit.materialdescription", "ja-JP", "物料描述_jp", "物料描述"),
            // entity.salesgrossprofit.materialdescription
            new CultureLineSeedItem("entity.salesgrossprofit.materialdescription", "zh-CN", "物料描述", "物料描述"),
            // entity.salesgrossprofit.materialdescription
            new CultureLineSeedItem("entity.salesgrossprofit.materialdescription", "zh-HK", "物料描述_hk", "物料描述"),

            // entity.salesgrossprofit.modelcode
            new CultureLineSeedItem("entity.salesgrossprofit.modelcode", "en-US", "机种编码_us", "机种编码"),
            // entity.salesgrossprofit.modelcode
            new CultureLineSeedItem("entity.salesgrossprofit.modelcode", "ja-JP", "机种编码_jp", "机种编码"),
            // entity.salesgrossprofit.modelcode
            new CultureLineSeedItem("entity.salesgrossprofit.modelcode", "zh-CN", "机种编码", "机种编码"),
            // entity.salesgrossprofit.modelcode
            new CultureLineSeedItem("entity.salesgrossprofit.modelcode", "zh-HK", "机种编码_hk", "机种编码"),

            // entity.salesgrossprofit.materialtype
            new CultureLineSeedItem("entity.salesgrossprofit.materialtype", "en-US", "物料类型_us", "物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）"),
            // entity.salesgrossprofit.materialtype
            new CultureLineSeedItem("entity.salesgrossprofit.materialtype", "ja-JP", "物料类型_jp", "物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）"),
            // entity.salesgrossprofit.materialtype
            new CultureLineSeedItem("entity.salesgrossprofit.materialtype", "zh-CN", "物料类型", "物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）"),
            // entity.salesgrossprofit.materialtype
            new CultureLineSeedItem("entity.salesgrossprofit.materialtype", "zh-HK", "物料类型_hk", "物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）"),

            // entity.salesgrossprofit.discontinuedstatus
            new CultureLineSeedItem("entity.salesgrossprofit.discontinuedstatus", "en-US", "停产状态_us", "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）"),
            // entity.salesgrossprofit.discontinuedstatus
            new CultureLineSeedItem("entity.salesgrossprofit.discontinuedstatus", "ja-JP", "停产状态_jp", "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）"),
            // entity.salesgrossprofit.discontinuedstatus
            new CultureLineSeedItem("entity.salesgrossprofit.discontinuedstatus", "zh-CN", "停产状态", "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）"),
            // entity.salesgrossprofit.discontinuedstatus
            new CultureLineSeedItem("entity.salesgrossprofit.discontinuedstatus", "zh-HK", "停产状态_hk", "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）"),

            // entity.salesgrossprofit.originalfobamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalfobamount", "en-US", "原币FOB_us", "原币 FOB"),
            // entity.salesgrossprofit.originalfobamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalfobamount", "ja-JP", "原币FOB_jp", "原币 FOB"),
            // entity.salesgrossprofit.originalfobamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalfobamount", "zh-CN", "原币FOB", "原币 FOB"),
            // entity.salesgrossprofit.originalfobamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalfobamount", "zh-HK", "原币FOB_hk", "原币 FOB"),

            // entity.salesgrossprofit.originalcurrencycode
            new CultureLineSeedItem("entity.salesgrossprofit.originalcurrencycode", "en-US", "原币_us", "原币（字典 accounting_financial_currency_code；DictValue=USD 等）"),
            // entity.salesgrossprofit.originalcurrencycode
            new CultureLineSeedItem("entity.salesgrossprofit.originalcurrencycode", "ja-JP", "原币_jp", "原币（字典 accounting_financial_currency_code；DictValue=USD 等）"),
            // entity.salesgrossprofit.originalcurrencycode
            new CultureLineSeedItem("entity.salesgrossprofit.originalcurrencycode", "zh-CN", "原币", "原币（字典 accounting_financial_currency_code；DictValue=USD 等）"),
            // entity.salesgrossprofit.originalcurrencycode
            new CultureLineSeedItem("entity.salesgrossprofit.originalcurrencycode", "zh-HK", "原币_hk", "原币（字典 accounting_financial_currency_code；DictValue=USD 等）"),

            // entity.salesgrossprofit.localfobamount
            new CultureLineSeedItem("entity.salesgrossprofit.localfobamount", "en-US", "本位FOB_us", "本位 FOB"),
            // entity.salesgrossprofit.localfobamount
            new CultureLineSeedItem("entity.salesgrossprofit.localfobamount", "ja-JP", "本位FOB_jp", "本位 FOB"),
            // entity.salesgrossprofit.localfobamount
            new CultureLineSeedItem("entity.salesgrossprofit.localfobamount", "zh-CN", "本位FOB", "本位 FOB"),
            // entity.salesgrossprofit.localfobamount
            new CultureLineSeedItem("entity.salesgrossprofit.localfobamount", "zh-HK", "本位FOB_hk", "本位 FOB"),

            // entity.salesgrossprofit.localcurrencycode
            new CultureLineSeedItem("entity.salesgrossprofit.localcurrencycode", "en-US", "本币_us", "本币（字典 accounting_financial_currency_code；DictValue=CNY 等）"),
            // entity.salesgrossprofit.localcurrencycode
            new CultureLineSeedItem("entity.salesgrossprofit.localcurrencycode", "ja-JP", "本币_jp", "本币（字典 accounting_financial_currency_code；DictValue=CNY 等）"),
            // entity.salesgrossprofit.localcurrencycode
            new CultureLineSeedItem("entity.salesgrossprofit.localcurrencycode", "zh-CN", "本币", "本币（字典 accounting_financial_currency_code；DictValue=CNY 等）"),
            // entity.salesgrossprofit.localcurrencycode
            new CultureLineSeedItem("entity.salesgrossprofit.localcurrencycode", "zh-HK", "本币_hk", "本币（字典 accounting_financial_currency_code；DictValue=CNY 等）"),

            // entity.salesgrossprofit.localmovingprice
            new CultureLineSeedItem("entity.salesgrossprofit.localmovingprice", "en-US", "本位移动价格_us", "本位移动价格"),
            // entity.salesgrossprofit.localmovingprice
            new CultureLineSeedItem("entity.salesgrossprofit.localmovingprice", "ja-JP", "本位移动价格_jp", "本位移动价格"),
            // entity.salesgrossprofit.localmovingprice
            new CultureLineSeedItem("entity.salesgrossprofit.localmovingprice", "zh-CN", "本位移动价格", "本位移动价格"),
            // entity.salesgrossprofit.localmovingprice
            new CultureLineSeedItem("entity.salesgrossprofit.localmovingprice", "zh-HK", "本位移动价格_hk", "本位移动价格"),

            // entity.salesgrossprofit.priceunit
            new CultureLineSeedItem("entity.salesgrossprofit.priceunit", "en-US", "价格单位_us", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.salesgrossprofit.priceunit
            new CultureLineSeedItem("entity.salesgrossprofit.priceunit", "ja-JP", "价格单位_jp", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.salesgrossprofit.priceunit
            new CultureLineSeedItem("entity.salesgrossprofit.priceunit", "zh-CN", "价格单位", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.salesgrossprofit.priceunit
            new CultureLineSeedItem("entity.salesgrossprofit.priceunit", "zh-HK", "价格单位_hk", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),

            // entity.salesgrossprofit.exchangerate
            new CultureLineSeedItem("entity.salesgrossprofit.exchangerate", "en-US", "汇率_us", "汇率（1 单位原币 = ExchangeRate 单位本币）"),
            // entity.salesgrossprofit.exchangerate
            new CultureLineSeedItem("entity.salesgrossprofit.exchangerate", "ja-JP", "汇率_jp", "汇率（1 单位原币 = ExchangeRate 单位本币）"),
            // entity.salesgrossprofit.exchangerate
            new CultureLineSeedItem("entity.salesgrossprofit.exchangerate", "zh-CN", "汇率", "汇率（1 单位原币 = ExchangeRate 单位本币）"),
            // entity.salesgrossprofit.exchangerate
            new CultureLineSeedItem("entity.salesgrossprofit.exchangerate", "zh-HK", "汇率_hk", "汇率（1 单位原币 = ExchangeRate 单位本币）"),

            // entity.salesgrossprofit.localgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.localgrossprofitamount", "en-US", "本币毛利额_us", "本币毛利额"),
            // entity.salesgrossprofit.localgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.localgrossprofitamount", "ja-JP", "本币毛利额_jp", "本币毛利额"),
            // entity.salesgrossprofit.localgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.localgrossprofitamount", "zh-CN", "本币毛利额", "本币毛利额"),
            // entity.salesgrossprofit.localgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.localgrossprofitamount", "zh-HK", "本币毛利额_hk", "本币毛利额"),

            // entity.salesgrossprofit.localgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.localgrossprofitrate", "en-US", "本币毛利率_us", "本币毛利率（百分数；12.50000 表示 12.5%）"),
            // entity.salesgrossprofit.localgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.localgrossprofitrate", "ja-JP", "本币毛利率_jp", "本币毛利率（百分数；12.50000 表示 12.5%）"),
            // entity.salesgrossprofit.localgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.localgrossprofitrate", "zh-CN", "本币毛利率", "本币毛利率（百分数；12.50000 表示 12.5%）"),
            // entity.salesgrossprofit.localgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.localgrossprofitrate", "zh-HK", "本币毛利率_hk", "本币毛利率（百分数；12.50000 表示 12.5%）"),

            // entity.salesgrossprofit.originalfoblocalamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalfoblocalamount", "en-US", "原币FOB(本币)_us", "原币 FOB 折本币"),
            // entity.salesgrossprofit.originalfoblocalamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalfoblocalamount", "ja-JP", "原币FOB(本币)_jp", "原币 FOB 折本币"),
            // entity.salesgrossprofit.originalfoblocalamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalfoblocalamount", "zh-CN", "原币FOB(本币)", "原币 FOB 折本币"),
            // entity.salesgrossprofit.originalfoblocalamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalfoblocalamount", "zh-HK", "原币FOB(本币)_hk", "原币 FOB 折本币"),

            // entity.salesgrossprofit.originalgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalgrossprofitamount", "en-US", "原币毛利额_us", "原币毛利额"),
            // entity.salesgrossprofit.originalgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalgrossprofitamount", "ja-JP", "原币毛利额_jp", "原币毛利额"),
            // entity.salesgrossprofit.originalgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalgrossprofitamount", "zh-CN", "原币毛利额", "原币毛利额"),
            // entity.salesgrossprofit.originalgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.originalgrossprofitamount", "zh-HK", "原币毛利额_hk", "原币毛利额"),

            // entity.salesgrossprofit.originalgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.originalgrossprofitrate", "en-US", "原币毛利率_us", "原币毛利率（百分数；12.50000 表示 12.5%）"),
            // entity.salesgrossprofit.originalgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.originalgrossprofitrate", "ja-JP", "原币毛利率_jp", "原币毛利率（百分数；12.50000 表示 12.5%）"),
            // entity.salesgrossprofit.originalgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.originalgrossprofitrate", "zh-CN", "原币毛利率", "原币毛利率（百分数；12.50000 表示 12.5%）"),
            // entity.salesgrossprofit.originalgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.originalgrossprofitrate", "zh-HK", "原币毛利率_hk", "原币毛利率（百分数；12.50000 表示 12.5%）"),

            // entity.salesgrossprofit.combinedgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.combinedgrossprofitamount", "en-US", "本币+原币毛利额_us", "本币与原币毛利额合计"),
            // entity.salesgrossprofit.combinedgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.combinedgrossprofitamount", "ja-JP", "本币+原币毛利额_jp", "本币与原币毛利额合计"),
            // entity.salesgrossprofit.combinedgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.combinedgrossprofitamount", "zh-CN", "本币+原币毛利额", "本币与原币毛利额合计"),
            // entity.salesgrossprofit.combinedgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.combinedgrossprofitamount", "zh-HK", "本币+原币毛利额_hk", "本币与原币毛利额合计"),

            // entity.salesgrossprofit.combinedgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.combinedgrossprofitrate", "en-US", "本币+原币毛利率_us", "本币与原币毛利率（百分数；12.50000 表示 12.5%）"),
            // entity.salesgrossprofit.combinedgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.combinedgrossprofitrate", "ja-JP", "本币+原币毛利率_jp", "本币与原币毛利率（百分数；12.50000 表示 12.5%）"),
            // entity.salesgrossprofit.combinedgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.combinedgrossprofitrate", "zh-CN", "本币+原币毛利率", "本币与原币毛利率（百分数；12.50000 表示 12.5%）"),
            // entity.salesgrossprofit.combinedgrossprofitrate
            new CultureLineSeedItem("entity.salesgrossprofit.combinedgrossprofitrate", "zh-HK", "本币+原币毛利率_hk", "本币与原币毛利率（百分数；12.50000 表示 12.5%）"),

            // entity.salesgrossprofit.previousgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.previousgrossprofitamount", "en-US", "前回毛利额_us", "前回毛利额"),
            // entity.salesgrossprofit.previousgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.previousgrossprofitamount", "ja-JP", "前回毛利额_jp", "前回毛利额"),
            // entity.salesgrossprofit.previousgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.previousgrossprofitamount", "zh-CN", "前回毛利额", "前回毛利额"),
            // entity.salesgrossprofit.previousgrossprofitamount
            new CultureLineSeedItem("entity.salesgrossprofit.previousgrossprofitamount", "zh-HK", "前回毛利额_hk", "前回毛利额"),

            // entity.salesgrossprofit.periodchangeamount
            new CultureLineSeedItem("entity.salesgrossprofit.periodchangeamount", "en-US", "环比增减_us", "环比增减（本币+原币毛利额相对前回毛利额）"),
            // entity.salesgrossprofit.periodchangeamount
            new CultureLineSeedItem("entity.salesgrossprofit.periodchangeamount", "ja-JP", "环比增减_jp", "环比增减（本币+原币毛利额相对前回毛利额）"),
            // entity.salesgrossprofit.periodchangeamount
            new CultureLineSeedItem("entity.salesgrossprofit.periodchangeamount", "zh-CN", "环比增减", "环比增减（本币+原币毛利额相对前回毛利额）"),
            // entity.salesgrossprofit.periodchangeamount
            new CultureLineSeedItem("entity.salesgrossprofit.periodchangeamount", "zh-HK", "环比增减_hk", "环比增减（本币+原币毛利额相对前回毛利额）"),

            // entity.salesgrossprofit.bomcost
            new CultureLineSeedItem("entity.salesgrossprofit.bomcost", "en-US", "BOM成本_us", "BOM 成本"),
            // entity.salesgrossprofit.bomcost
            new CultureLineSeedItem("entity.salesgrossprofit.bomcost", "ja-JP", "BOM成本_jp", "BOM 成本"),
            // entity.salesgrossprofit.bomcost
            new CultureLineSeedItem("entity.salesgrossprofit.bomcost", "zh-CN", "BOM成本", "BOM 成本"),
            // entity.salesgrossprofit.bomcost
            new CultureLineSeedItem("entity.salesgrossprofit.bomcost", "zh-HK", "BOM成本_hk", "BOM 成本"),

            // entity.salesgrossprofit.currentmonthfcquantity
            new CultureLineSeedItem("entity.salesgrossprofit.currentmonthfcquantity", "en-US", "本月FC台数_us", "本月 FC 台数（预测台数）"),
            // entity.salesgrossprofit.currentmonthfcquantity
            new CultureLineSeedItem("entity.salesgrossprofit.currentmonthfcquantity", "ja-JP", "本月FC台数_jp", "本月 FC 台数（预测台数）"),
            // entity.salesgrossprofit.currentmonthfcquantity
            new CultureLineSeedItem("entity.salesgrossprofit.currentmonthfcquantity", "zh-CN", "本月FC台数", "本月 FC 台数（预测台数）"),
            // entity.salesgrossprofit.currentmonthfcquantity
            new CultureLineSeedItem("entity.salesgrossprofit.currentmonthfcquantity", "zh-HK", "本月FC台数_hk", "本月 FC 台数（预测台数）"),

            // entity.salesgrossprofit.remainingfcquantity
            new CultureLineSeedItem("entity.salesgrossprofit.remainingfcquantity", "en-US", "剩余FC台数_us", "剩余 FC 台数（预测台数）"),
            // entity.salesgrossprofit.remainingfcquantity
            new CultureLineSeedItem("entity.salesgrossprofit.remainingfcquantity", "ja-JP", "剩余FC台数_jp", "剩余 FC 台数（预测台数）"),
            // entity.salesgrossprofit.remainingfcquantity
            new CultureLineSeedItem("entity.salesgrossprofit.remainingfcquantity", "zh-CN", "剩余FC台数", "剩余 FC 台数（预测台数）"),
            // entity.salesgrossprofit.remainingfcquantity
            new CultureLineSeedItem("entity.salesgrossprofit.remainingfcquantity", "zh-HK", "剩余FC台数_hk", "剩余 FC 台数（预测台数）"),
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
        cultureLine.ResourceGroup = "Sales";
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
