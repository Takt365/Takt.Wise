// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseConditionLineI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseConditionLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement;

/// <summary>
/// TaktPurchaseConditionLine 实体国际化翻译种子（键前缀 entity.purchaseconditionline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseConditionLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseConditionLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseconditionline 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseConditionLineTranslations())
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

        TaktLogger.Information("TaktPurchaseConditionLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseConditionLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseconditionline._self / entity.purchaseconditionline.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseConditionLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseconditionline._self
            new CultureLineSeedItem("entity.purchaseconditionline._self", "en-US", "Purchase Condition Line Information_us", "实体名称"),
            // entity.purchaseconditionline._self
            new CultureLineSeedItem("entity.purchaseconditionline._self", "ja-JP", "Takt采购条件行信息_jp", "实体名称"),
            // entity.purchaseconditionline._self
            new CultureLineSeedItem("entity.purchaseconditionline._self", "zh-CN", "Takt采购条件行信息", "实体名称"),
            // entity.purchaseconditionline._self
            new CultureLineSeedItem("entity.purchaseconditionline._self", "zh-HK", "Takt采购条件行信息_hk", "实体名称"),

            // entity.purchaseconditionline.purchaseconditionheaderid
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionheaderid", "en-US", "采购价格ID_us", "采购价格 ID（主子表关系；选项 TaktPurchaseConditionHeaders/options，DictValue=Id）"),
            // entity.purchaseconditionline.purchaseconditionheaderid
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionheaderid", "ja-JP", "采购价格ID_jp", "采购价格 ID（主子表关系；选项 TaktPurchaseConditionHeaders/options，DictValue=Id）"),
            // entity.purchaseconditionline.purchaseconditionheaderid
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionheaderid", "zh-CN", "采购价格ID", "采购价格 ID（主子表关系；选项 TaktPurchaseConditionHeaders/options，DictValue=Id）"),
            // entity.purchaseconditionline.purchaseconditionheaderid
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionheaderid", "zh-HK", "采购价格ID_hk", "采购价格 ID（主子表关系；选项 TaktPurchaseConditionHeaders/options，DictValue=Id）"),

            // entity.purchaseconditionline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditioncode", "en-US", "定价条件编码_us", "定价条件编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseconditionline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditioncode", "ja-JP", "定价条件编码_jp", "定价条件编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseconditionline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditioncode", "zh-CN", "定价条件编码", "定价条件编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseconditionline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditioncode", "zh-HK", "定价条件编码_hk", "定价条件编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.purchaseconditionline.purchaseconditionseq
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionseq", "en-US", "定价序号_us", "定价序号（项号/序号，固定步长=10）"),
            // entity.purchaseconditionline.purchaseconditionseq
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionseq", "ja-JP", "定价序号_jp", "定价序号（项号/序号，固定步长=10）"),
            // entity.purchaseconditionline.purchaseconditionseq
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionseq", "zh-CN", "定价序号", "定价序号（项号/序号，固定步长=10）"),
            // entity.purchaseconditionline.purchaseconditionseq
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionseq", "zh-HK", "定价序号_hk", "定价序号（项号/序号，固定步长=10）"),

            // entity.purchaseconditionline.pricetype
            new CultureLineSeedItem("entity.purchaseconditionline.pricetype", "en-US", "条件类型_us", "条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）"),
            // entity.purchaseconditionline.pricetype
            new CultureLineSeedItem("entity.purchaseconditionline.pricetype", "ja-JP", "条件类型_jp", "条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）"),
            // entity.purchaseconditionline.pricetype
            new CultureLineSeedItem("entity.purchaseconditionline.pricetype", "zh-CN", "条件类型", "条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）"),
            // entity.purchaseconditionline.pricetype
            new CultureLineSeedItem("entity.purchaseconditionline.pricetype", "zh-HK", "条件类型_hk", "条件类型（冗余；字典 logistics_procurement_price_type；与主表 PriceType 一致，PB00/PR00/MWST/MWRK/NLXV）"),

            // entity.purchaseconditionline.scaletype
            new CultureLineSeedItem("entity.purchaseconditionline.scaletype", "en-US", "等级类型_us", "等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）"),
            // entity.purchaseconditionline.scaletype
            new CultureLineSeedItem("entity.purchaseconditionline.scaletype", "ja-JP", "等级类型_jp", "等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）"),
            // entity.purchaseconditionline.scaletype
            new CultureLineSeedItem("entity.purchaseconditionline.scaletype", "zh-CN", "等级类型", "等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）"),
            // entity.purchaseconditionline.scaletype
            new CultureLineSeedItem("entity.purchaseconditionline.scaletype", "zh-HK", "等级类型_hk", "等级类型（字典 logistics_procurement_scale；A=基础等级，B=到等级，C=未使用，D=累进间隔等级）"),

            // entity.purchaseconditionline.scalebasis
            new CultureLineSeedItem("entity.purchaseconditionline.scalebasis", "en-US", "等级基础_us", "等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）"),
            // entity.purchaseconditionline.scalebasis
            new CultureLineSeedItem("entity.purchaseconditionline.scalebasis", "ja-JP", "等级基础_jp", "等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）"),
            // entity.purchaseconditionline.scalebasis
            new CultureLineSeedItem("entity.purchaseconditionline.scalebasis", "zh-CN", "等级基础", "等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）"),
            // entity.purchaseconditionline.scalebasis
            new CultureLineSeedItem("entity.purchaseconditionline.scalebasis", "zh-HK", "等级基础_hk", "等级基础（字典 logistics_procurement_scale_basis；B=价值等级，C=数量规模，…）"),

            // entity.purchaseconditionline.scalequantity
            new CultureLineSeedItem("entity.purchaseconditionline.scalequantity", "en-US", "等级数量_us", "等级数量"),
            // entity.purchaseconditionline.scalequantity
            new CultureLineSeedItem("entity.purchaseconditionline.scalequantity", "ja-JP", "等级数量_jp", "等级数量"),
            // entity.purchaseconditionline.scalequantity
            new CultureLineSeedItem("entity.purchaseconditionline.scalequantity", "zh-CN", "等级数量", "等级数量"),
            // entity.purchaseconditionline.scalequantity
            new CultureLineSeedItem("entity.purchaseconditionline.scalequantity", "zh-HK", "等级数量_hk", "等级数量"),

            // entity.purchaseconditionline.scaleunit
            new CultureLineSeedItem("entity.purchaseconditionline.scaleunit", "en-US", "等级单位_us", "等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),
            // entity.purchaseconditionline.scaleunit
            new CultureLineSeedItem("entity.purchaseconditionline.scaleunit", "ja-JP", "等级单位_jp", "等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),
            // entity.purchaseconditionline.scaleunit
            new CultureLineSeedItem("entity.purchaseconditionline.scaleunit", "zh-CN", "等级单位", "等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),
            // entity.purchaseconditionline.scaleunit
            new CultureLineSeedItem("entity.purchaseconditionline.scaleunit", "zh-HK", "等级单位_hk", "等级单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),

            // entity.purchaseconditionline.scalevalue
            new CultureLineSeedItem("entity.purchaseconditionline.scalevalue", "en-US", "等级值_us", "等级值"),
            // entity.purchaseconditionline.scalevalue
            new CultureLineSeedItem("entity.purchaseconditionline.scalevalue", "ja-JP", "等级值_jp", "等级值"),
            // entity.purchaseconditionline.scalevalue
            new CultureLineSeedItem("entity.purchaseconditionline.scalevalue", "zh-CN", "等级值", "等级值"),
            // entity.purchaseconditionline.scalevalue
            new CultureLineSeedItem("entity.purchaseconditionline.scalevalue", "zh-HK", "等级值_hk", "等级值"),

            // entity.purchaseconditionline.scalecurrencycode
            new CultureLineSeedItem("entity.purchaseconditionline.scalecurrencycode", "en-US", "等级货币_us", "等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),
            // entity.purchaseconditionline.scalecurrencycode
            new CultureLineSeedItem("entity.purchaseconditionline.scalecurrencycode", "ja-JP", "等级货币_jp", "等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),
            // entity.purchaseconditionline.scalecurrencycode
            new CultureLineSeedItem("entity.purchaseconditionline.scalecurrencycode", "zh-CN", "等级货币", "等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),
            // entity.purchaseconditionline.scalecurrencycode
            new CultureLineSeedItem("entity.purchaseconditionline.scalecurrencycode", "zh-HK", "等级货币_hk", "等级货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),

            // entity.purchaseconditionline.calculationtype
            new CultureLineSeedItem("entity.purchaseconditionline.calculationtype", "en-US", "计算类型_us", "计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）"),
            // entity.purchaseconditionline.calculationtype
            new CultureLineSeedItem("entity.purchaseconditionline.calculationtype", "ja-JP", "计算类型_jp", "计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）"),
            // entity.purchaseconditionline.calculationtype
            new CultureLineSeedItem("entity.purchaseconditionline.calculationtype", "zh-CN", "计算类型", "计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）"),
            // entity.purchaseconditionline.calculationtype
            new CultureLineSeedItem("entity.purchaseconditionline.calculationtype", "zh-HK", "计算类型_hk", "计算类型（字典 logistics_procurement_calculation_type；默认 A=百分数）"),

            // entity.purchaseconditionline.price
            new CultureLineSeedItem("entity.purchaseconditionline.price", "en-US", "价格_us", "价格"),
            // entity.purchaseconditionline.price
            new CultureLineSeedItem("entity.purchaseconditionline.price", "ja-JP", "价格_jp", "价格"),
            // entity.purchaseconditionline.price
            new CultureLineSeedItem("entity.purchaseconditionline.price", "zh-CN", "价格", "价格"),
            // entity.purchaseconditionline.price
            new CultureLineSeedItem("entity.purchaseconditionline.price", "zh-HK", "价格_hk", "价格"),

            // entity.purchaseconditionline.untaxedprice
            new CultureLineSeedItem("entity.purchaseconditionline.untaxedprice", "en-US", "未税价格_us", "未税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionline.untaxedprice
            new CultureLineSeedItem("entity.purchaseconditionline.untaxedprice", "ja-JP", "未税价格_jp", "未税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionline.untaxedprice
            new CultureLineSeedItem("entity.purchaseconditionline.untaxedprice", "zh-CN", "未税价格", "未税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionline.untaxedprice
            new CultureLineSeedItem("entity.purchaseconditionline.untaxedprice", "zh-HK", "未税价格_hk", "未税价格（冗余；可由 Price 与税码推算后回写）"),

            // entity.purchaseconditionline.taxincludedprice
            new CultureLineSeedItem("entity.purchaseconditionline.taxincludedprice", "en-US", "含税价格_us", "含税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionline.taxincludedprice
            new CultureLineSeedItem("entity.purchaseconditionline.taxincludedprice", "ja-JP", "含税价格_jp", "含税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionline.taxincludedprice
            new CultureLineSeedItem("entity.purchaseconditionline.taxincludedprice", "zh-CN", "含税价格", "含税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionline.taxincludedprice
            new CultureLineSeedItem("entity.purchaseconditionline.taxincludedprice", "zh-HK", "含税价格_hk", "含税价格（冗余；可由 Price 与税码推算后回写）"),

            // entity.purchaseconditionline.taxamount
            new CultureLineSeedItem("entity.purchaseconditionline.taxamount", "en-US", "税费_us", "税费（冗余；含税−未税，打印用）"),
            // entity.purchaseconditionline.taxamount
            new CultureLineSeedItem("entity.purchaseconditionline.taxamount", "ja-JP", "税费_jp", "税费（冗余；含税−未税，打印用）"),
            // entity.purchaseconditionline.taxamount
            new CultureLineSeedItem("entity.purchaseconditionline.taxamount", "zh-CN", "税费", "税费（冗余；含税−未税，打印用）"),
            // entity.purchaseconditionline.taxamount
            new CultureLineSeedItem("entity.purchaseconditionline.taxamount", "zh-HK", "税费_hk", "税费（冗余；含税−未税，打印用）"),

            // entity.purchaseconditionline.conditioncurrencycode
            new CultureLineSeedItem("entity.purchaseconditionline.conditioncurrencycode", "en-US", "条件货币_us", "条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）"),
            // entity.purchaseconditionline.conditioncurrencycode
            new CultureLineSeedItem("entity.purchaseconditionline.conditioncurrencycode", "ja-JP", "条件货币_jp", "条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）"),
            // entity.purchaseconditionline.conditioncurrencycode
            new CultureLineSeedItem("entity.purchaseconditionline.conditioncurrencycode", "zh-CN", "条件货币", "条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）"),
            // entity.purchaseconditionline.conditioncurrencycode
            new CultureLineSeedItem("entity.purchaseconditionline.conditioncurrencycode", "zh-HK", "条件货币_hk", "条件货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；默认 CNY）"),

            // entity.purchaseconditionline.priceunit
            new CultureLineSeedItem("entity.purchaseconditionline.priceunit", "en-US", "定价单位_us", "定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.purchaseconditionline.priceunit
            new CultureLineSeedItem("entity.purchaseconditionline.priceunit", "ja-JP", "定价单位_jp", "定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.purchaseconditionline.priceunit
            new CultureLineSeedItem("entity.purchaseconditionline.priceunit", "zh-CN", "定价单位", "定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.purchaseconditionline.priceunit
            new CultureLineSeedItem("entity.purchaseconditionline.priceunit", "zh-HK", "定价单位_hk", "定价单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),

            // entity.purchaseconditionline.unitofmeasure
            new CultureLineSeedItem("entity.purchaseconditionline.unitofmeasure", "en-US", "计量单位_us", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseconditionline.unitofmeasure
            new CultureLineSeedItem("entity.purchaseconditionline.unitofmeasure", "ja-JP", "计量单位_jp", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseconditionline.unitofmeasure
            new CultureLineSeedItem("entity.purchaseconditionline.unitofmeasure", "zh-CN", "计量单位", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseconditionline.unitofmeasure
            new CultureLineSeedItem("entity.purchaseconditionline.unitofmeasure", "zh-HK", "计量单位_hk", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.purchaseconditionline.minorderquantity
            new CultureLineSeedItem("entity.purchaseconditionline.minorderquantity", "en-US", "最小起订量_us", "最小起订量（计量单位数量，整数）"),
            // entity.purchaseconditionline.minorderquantity
            new CultureLineSeedItem("entity.purchaseconditionline.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（计量单位数量，整数）"),
            // entity.purchaseconditionline.minorderquantity
            new CultureLineSeedItem("entity.purchaseconditionline.minorderquantity", "zh-CN", "最小起订量", "最小起订量（计量单位数量，整数）"),
            // entity.purchaseconditionline.minorderquantity
            new CultureLineSeedItem("entity.purchaseconditionline.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（计量单位数量，整数）"),

            // entity.purchaseconditionline.roundingvalue
            new CultureLineSeedItem("entity.purchaseconditionline.roundingvalue", "en-US", "舍入值_us", "舍入值（基本单位数量，用于数量舍入，整数）"),
            // entity.purchaseconditionline.roundingvalue
            new CultureLineSeedItem("entity.purchaseconditionline.roundingvalue", "ja-JP", "舍入值_jp", "舍入值（基本单位数量，用于数量舍入，整数）"),
            // entity.purchaseconditionline.roundingvalue
            new CultureLineSeedItem("entity.purchaseconditionline.roundingvalue", "zh-CN", "舍入值", "舍入值（基本单位数量，用于数量舍入，整数）"),
            // entity.purchaseconditionline.roundingvalue
            new CultureLineSeedItem("entity.purchaseconditionline.roundingvalue", "zh-HK", "舍入值_hk", "舍入值（基本单位数量，用于数量舍入，整数）"),

            // entity.purchaseconditionline.planneddeliverytimedays
            new CultureLineSeedItem("entity.purchaseconditionline.planneddeliverytimedays", "en-US", "计划交货时间_us", "计划交货时间（天数，整数）"),
            // entity.purchaseconditionline.planneddeliverytimedays
            new CultureLineSeedItem("entity.purchaseconditionline.planneddeliverytimedays", "ja-JP", "计划交货时间_jp", "计划交货时间（天数，整数）"),
            // entity.purchaseconditionline.planneddeliverytimedays
            new CultureLineSeedItem("entity.purchaseconditionline.planneddeliverytimedays", "zh-CN", "计划交货时间", "计划交货时间（天数，整数）"),
            // entity.purchaseconditionline.planneddeliverytimedays
            new CultureLineSeedItem("entity.purchaseconditionline.planneddeliverytimedays", "zh-HK", "计划交货时间_hk", "计划交货时间（天数，整数）"),

            // entity.purchaseconditionline.isobsolete
            new CultureLineSeedItem("entity.purchaseconditionline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseconditionline.isobsolete
            new CultureLineSeedItem("entity.purchaseconditionline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseconditionline.isobsolete
            new CultureLineSeedItem("entity.purchaseconditionline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseconditionline.isobsolete
            new CultureLineSeedItem("entity.purchaseconditionline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.purchaseconditionline.purchaseconditionheader
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionheader", "en-US", "所属采购条件_us", "所属采购条件（多对一）"),
            // entity.purchaseconditionline.purchaseconditionheader
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionheader", "ja-JP", "所属采购条件_jp", "所属采购条件（多对一）"),
            // entity.purchaseconditionline.purchaseconditionheader
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionheader", "zh-CN", "所属采购条件", "所属采购条件（多对一）"),
            // entity.purchaseconditionline.purchaseconditionheader
            new CultureLineSeedItem("entity.purchaseconditionline.purchaseconditionheader", "zh-HK", "所属采购条件_hk", "所属采购条件（多对一）"),

            // entity.purchaseconditionline.scalequantities
            new CultureLineSeedItem("entity.purchaseconditionline.scalequantities", "en-US", "数量等级行列表_us", "数量等级行列表（一对多：本行 → ScaleQuantities）"),
            // entity.purchaseconditionline.scalequantities
            new CultureLineSeedItem("entity.purchaseconditionline.scalequantities", "ja-JP", "数量等级行列表_jp", "数量等级行列表（一对多：本行 → ScaleQuantities）"),
            // entity.purchaseconditionline.scalequantities
            new CultureLineSeedItem("entity.purchaseconditionline.scalequantities", "zh-CN", "数量等级行列表", "数量等级行列表（一对多：本行 → ScaleQuantities）"),
            // entity.purchaseconditionline.scalequantities
            new CultureLineSeedItem("entity.purchaseconditionline.scalequantities", "zh-HK", "数量等级行列表_hk", "数量等级行列表（一对多：本行 → ScaleQuantities）"),

            // entity.purchaseconditionline.scalevalues
            new CultureLineSeedItem("entity.purchaseconditionline.scalevalues", "en-US", "价值等级行列表_us", "价值等级行列表（一对多：本行 → ScaleValues）"),
            // entity.purchaseconditionline.scalevalues
            new CultureLineSeedItem("entity.purchaseconditionline.scalevalues", "ja-JP", "价值等级行列表_jp", "价值等级行列表（一对多：本行 → ScaleValues）"),
            // entity.purchaseconditionline.scalevalues
            new CultureLineSeedItem("entity.purchaseconditionline.scalevalues", "zh-CN", "价值等级行列表", "价值等级行列表（一对多：本行 → ScaleValues）"),
            // entity.purchaseconditionline.scalevalues
            new CultureLineSeedItem("entity.purchaseconditionline.scalevalues", "zh-HK", "价值等级行列表_hk", "价值等级行列表（一对多：本行 → ScaleValues）"),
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
        cultureLine.ResourceGroup = "Procurement";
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
