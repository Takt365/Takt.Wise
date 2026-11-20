// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesBillingLineI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesBillingLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSalesBillingLine 实体国际化翻译种子（键前缀 entity.salesbillingline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesBillingLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesBillingLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesbillingline 实体翻译...", tenantCode);

        foreach (var item in GetSalesBillingLineTranslations())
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

        TaktLogger.Information("TaktSalesBillingLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesBillingLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesbillingline._self / entity.salesbillingline.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesBillingLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesbillingline._self
            new CultureLineSeedItem("entity.salesbillingline._self", "en-US", "Sales Billing Line Information_us", "实体名称"),
            // entity.salesbillingline._self
            new CultureLineSeedItem("entity.salesbillingline._self", "ja-JP", "Takt销售开票明细信息_jp", "实体名称"),
            // entity.salesbillingline._self
            new CultureLineSeedItem("entity.salesbillingline._self", "zh-CN", "Takt销售开票明细信息", "实体名称"),
            // entity.salesbillingline._self
            new CultureLineSeedItem("entity.salesbillingline._self", "zh-HK", "Takt销售开票明细信息_hk", "实体名称"),

            // entity.salesbillingline.salesbillingheaderid
            new CultureLineSeedItem("entity.salesbillingline.salesbillingheaderid", "en-US", "销售开票ID_us", "销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）"),
            // entity.salesbillingline.salesbillingheaderid
            new CultureLineSeedItem("entity.salesbillingline.salesbillingheaderid", "ja-JP", "销售开票ID_jp", "销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）"),
            // entity.salesbillingline.salesbillingheaderid
            new CultureLineSeedItem("entity.salesbillingline.salesbillingheaderid", "zh-CN", "销售开票ID", "销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）"),
            // entity.salesbillingline.salesbillingheaderid
            new CultureLineSeedItem("entity.salesbillingline.salesbillingheaderid", "zh-HK", "销售开票ID_hk", "销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）"),

            // entity.salesbillingline.billingdocumentcode
            new CultureLineSeedItem("entity.salesbillingline.billingdocumentcode", "en-US", "开票凭证_us", "开票凭证（冗余：按对应 Id 取主数据名称联动）"),
            // entity.salesbillingline.billingdocumentcode
            new CultureLineSeedItem("entity.salesbillingline.billingdocumentcode", "ja-JP", "开票凭证_jp", "开票凭证（冗余：按对应 Id 取主数据名称联动）"),
            // entity.salesbillingline.billingdocumentcode
            new CultureLineSeedItem("entity.salesbillingline.billingdocumentcode", "zh-CN", "开票凭证", "开票凭证（冗余：按对应 Id 取主数据名称联动）"),
            // entity.salesbillingline.billingdocumentcode
            new CultureLineSeedItem("entity.salesbillingline.billingdocumentcode", "zh-HK", "开票凭证_hk", "开票凭证（冗余：按对应 Id 取主数据名称联动）"),

            // entity.salesbillingline.linenumber
            new CultureLineSeedItem("entity.salesbillingline.linenumber", "en-US", "项目_us", "项目（开票凭证项目；行号步长生成器用 int，固定步长=10）"),
            // entity.salesbillingline.linenumber
            new CultureLineSeedItem("entity.salesbillingline.linenumber", "ja-JP", "项目_jp", "项目（开票凭证项目；行号步长生成器用 int，固定步长=10）"),
            // entity.salesbillingline.linenumber
            new CultureLineSeedItem("entity.salesbillingline.linenumber", "zh-CN", "项目", "项目（开票凭证项目；行号步长生成器用 int，固定步长=10）"),
            // entity.salesbillingline.linenumber
            new CultureLineSeedItem("entity.salesbillingline.linenumber", "zh-HK", "项目_hk", "项目（开票凭证项目；行号步长生成器用 int，固定步长=10）"),

            // entity.salesbillingline.billingquantity
            new CultureLineSeedItem("entity.salesbillingline.billingquantity", "en-US", "已出发票数量_us", "已出发票数量"),
            // entity.salesbillingline.billingquantity
            new CultureLineSeedItem("entity.salesbillingline.billingquantity", "ja-JP", "已出发票数量_jp", "已出发票数量"),
            // entity.salesbillingline.billingquantity
            new CultureLineSeedItem("entity.salesbillingline.billingquantity", "zh-CN", "已出发票数量", "已出发票数量"),
            // entity.salesbillingline.billingquantity
            new CultureLineSeedItem("entity.salesbillingline.billingquantity", "zh-HK", "已出发票数量_hk", "已出发票数量"),

            // entity.salesbillingline.salesunit
            new CultureLineSeedItem("entity.salesbillingline.salesunit", "en-US", "销售单位_us", "销售单位"),
            // entity.salesbillingline.salesunit
            new CultureLineSeedItem("entity.salesbillingline.salesunit", "ja-JP", "销售单位_jp", "销售单位"),
            // entity.salesbillingline.salesunit
            new CultureLineSeedItem("entity.salesbillingline.salesunit", "zh-CN", "销售单位", "销售单位"),
            // entity.salesbillingline.salesunit
            new CultureLineSeedItem("entity.salesbillingline.salesunit", "zh-HK", "销售单位_hk", "销售单位"),

            // entity.salesbillingline.baseunit
            new CultureLineSeedItem("entity.salesbillingline.baseunit", "en-US", "基本计量单位_us", "基本计量单位"),
            // entity.salesbillingline.baseunit
            new CultureLineSeedItem("entity.salesbillingline.baseunit", "ja-JP", "基本计量单位_jp", "基本计量单位"),
            // entity.salesbillingline.baseunit
            new CultureLineSeedItem("entity.salesbillingline.baseunit", "zh-CN", "基本计量单位", "基本计量单位"),
            // entity.salesbillingline.baseunit
            new CultureLineSeedItem("entity.salesbillingline.baseunit", "zh-HK", "基本计量单位_hk", "基本计量单位"),

            // entity.salesbillingline.scalequantity
            new CultureLineSeedItem("entity.salesbillingline.scalequantity", "en-US", "等级数量_us", "等级数量"),
            // entity.salesbillingline.scalequantity
            new CultureLineSeedItem("entity.salesbillingline.scalequantity", "ja-JP", "等级数量_jp", "等级数量"),
            // entity.salesbillingline.scalequantity
            new CultureLineSeedItem("entity.salesbillingline.scalequantity", "zh-CN", "等级数量", "等级数量"),
            // entity.salesbillingline.scalequantity
            new CultureLineSeedItem("entity.salesbillingline.scalequantity", "zh-HK", "等级数量_hk", "等级数量"),

            // entity.salesbillingline.billingquantitysku
            new CultureLineSeedItem("entity.salesbillingline.billingquantitysku", "en-US", "库存单位开票数量_us", "库存单位开票数量"),
            // entity.salesbillingline.billingquantitysku
            new CultureLineSeedItem("entity.salesbillingline.billingquantitysku", "ja-JP", "库存单位开票数量_jp", "库存单位开票数量"),
            // entity.salesbillingline.billingquantitysku
            new CultureLineSeedItem("entity.salesbillingline.billingquantitysku", "zh-CN", "库存单位开票数量", "库存单位开票数量"),
            // entity.salesbillingline.billingquantitysku
            new CultureLineSeedItem("entity.salesbillingline.billingquantitysku", "zh-HK", "库存单位开票数量_hk", "库存单位开票数量"),

            // entity.salesbillingline.netweight
            new CultureLineSeedItem("entity.salesbillingline.netweight", "en-US", "净重量_us", "净重量"),
            // entity.salesbillingline.netweight
            new CultureLineSeedItem("entity.salesbillingline.netweight", "ja-JP", "净重量_jp", "净重量"),
            // entity.salesbillingline.netweight
            new CultureLineSeedItem("entity.salesbillingline.netweight", "zh-CN", "净重量", "净重量"),
            // entity.salesbillingline.netweight
            new CultureLineSeedItem("entity.salesbillingline.netweight", "zh-HK", "净重量_hk", "净重量"),

            // entity.salesbillingline.grossweight
            new CultureLineSeedItem("entity.salesbillingline.grossweight", "en-US", "毛重_us", "毛重"),
            // entity.salesbillingline.grossweight
            new CultureLineSeedItem("entity.salesbillingline.grossweight", "ja-JP", "毛重_jp", "毛重"),
            // entity.salesbillingline.grossweight
            new CultureLineSeedItem("entity.salesbillingline.grossweight", "zh-CN", "毛重", "毛重"),
            // entity.salesbillingline.grossweight
            new CultureLineSeedItem("entity.salesbillingline.grossweight", "zh-HK", "毛重_hk", "毛重"),

            // entity.salesbillingline.weightunit
            new CultureLineSeedItem("entity.salesbillingline.weightunit", "en-US", "重量单位_us", "重量单位"),
            // entity.salesbillingline.weightunit
            new CultureLineSeedItem("entity.salesbillingline.weightunit", "ja-JP", "重量单位_jp", "重量单位"),
            // entity.salesbillingline.weightunit
            new CultureLineSeedItem("entity.salesbillingline.weightunit", "zh-CN", "重量单位", "重量单位"),
            // entity.salesbillingline.weightunit
            new CultureLineSeedItem("entity.salesbillingline.weightunit", "zh-HK", "重量单位_hk", "重量单位"),

            // entity.salesbillingline.businessareacode
            new CultureLineSeedItem("entity.salesbillingline.businessareacode", "en-US", "业务范围_us", "业务范围"),
            // entity.salesbillingline.businessareacode
            new CultureLineSeedItem("entity.salesbillingline.businessareacode", "ja-JP", "业务范围_jp", "业务范围"),
            // entity.salesbillingline.businessareacode
            new CultureLineSeedItem("entity.salesbillingline.businessareacode", "zh-CN", "业务范围", "业务范围"),
            // entity.salesbillingline.businessareacode
            new CultureLineSeedItem("entity.salesbillingline.businessareacode", "zh-HK", "业务范围_hk", "业务范围"),

            // entity.salesbillingline.pricingdate
            new CultureLineSeedItem("entity.salesbillingline.pricingdate", "en-US", "定价日期_us", "定价日期"),
            // entity.salesbillingline.pricingdate
            new CultureLineSeedItem("entity.salesbillingline.pricingdate", "ja-JP", "定价日期_jp", "定价日期"),
            // entity.salesbillingline.pricingdate
            new CultureLineSeedItem("entity.salesbillingline.pricingdate", "zh-CN", "定价日期", "定价日期"),
            // entity.salesbillingline.pricingdate
            new CultureLineSeedItem("entity.salesbillingline.pricingdate", "zh-HK", "定价日期_hk", "定价日期"),

            // entity.salesbillingline.servicerendereddate
            new CultureLineSeedItem("entity.salesbillingline.servicerendereddate", "en-US", "提供服务日期_us", "提供服务日期"),
            // entity.salesbillingline.servicerendereddate
            new CultureLineSeedItem("entity.salesbillingline.servicerendereddate", "ja-JP", "提供服务日期_jp", "提供服务日期"),
            // entity.salesbillingline.servicerendereddate
            new CultureLineSeedItem("entity.salesbillingline.servicerendereddate", "zh-CN", "提供服务日期", "提供服务日期"),
            // entity.salesbillingline.servicerendereddate
            new CultureLineSeedItem("entity.salesbillingline.servicerendereddate", "zh-HK", "提供服务日期_hk", "提供服务日期"),

            // entity.salesbillingline.pricingexchangerate
            new CultureLineSeedItem("entity.salesbillingline.pricingexchangerate", "en-US", "汇率_us", "汇率"),
            // entity.salesbillingline.pricingexchangerate
            new CultureLineSeedItem("entity.salesbillingline.pricingexchangerate", "ja-JP", "汇率_jp", "汇率"),
            // entity.salesbillingline.pricingexchangerate
            new CultureLineSeedItem("entity.salesbillingline.pricingexchangerate", "zh-CN", "汇率", "汇率"),
            // entity.salesbillingline.pricingexchangerate
            new CultureLineSeedItem("entity.salesbillingline.pricingexchangerate", "zh-HK", "汇率_hk", "汇率"),

            // entity.salesbillingline.netamount
            new CultureLineSeedItem("entity.salesbillingline.netamount", "en-US", "净价值_us", "净价值"),
            // entity.salesbillingline.netamount
            new CultureLineSeedItem("entity.salesbillingline.netamount", "ja-JP", "净价值_jp", "净价值"),
            // entity.salesbillingline.netamount
            new CultureLineSeedItem("entity.salesbillingline.netamount", "zh-CN", "净价值", "净价值"),
            // entity.salesbillingline.netamount
            new CultureLineSeedItem("entity.salesbillingline.netamount", "zh-HK", "净价值_hk", "净价值"),

            // entity.salesbillingline.referencedocumentcode
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentcode", "en-US", "参考凭证_us", "参考凭证"),
            // entity.salesbillingline.referencedocumentcode
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentcode", "ja-JP", "参考凭证_jp", "参考凭证"),
            // entity.salesbillingline.referencedocumentcode
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentcode", "zh-CN", "参考凭证", "参考凭证"),
            // entity.salesbillingline.referencedocumentcode
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentcode", "zh-HK", "参考凭证_hk", "参考凭证"),

            // entity.salesbillingline.referencedocumentitem
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentitem", "en-US", "参考项目_us", "参考项目"),
            // entity.salesbillingline.referencedocumentitem
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentitem", "ja-JP", "参考项目_jp", "参考项目"),
            // entity.salesbillingline.referencedocumentitem
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentitem", "zh-CN", "参考项目", "参考项目"),
            // entity.salesbillingline.referencedocumentitem
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentitem", "zh-HK", "参考项目_hk", "参考项目"),

            // entity.salesbillingline.referencedocumentcategory
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentcategory", "en-US", "先前凭证类别_us", "先前凭证类别"),
            // entity.salesbillingline.referencedocumentcategory
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentcategory", "ja-JP", "先前凭证类别_jp", "先前凭证类别"),
            // entity.salesbillingline.referencedocumentcategory
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentcategory", "zh-CN", "先前凭证类别", "先前凭证类别"),
            // entity.salesbillingline.referencedocumentcategory
            new CultureLineSeedItem("entity.salesbillingline.referencedocumentcategory", "zh-HK", "先前凭证类别_hk", "先前凭证类别"),

            // entity.salesbillingline.salesdocumentcode
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentcode", "en-US", "销售凭证_us", "销售凭证"),
            // entity.salesbillingline.salesdocumentcode
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentcode", "ja-JP", "销售凭证_jp", "销售凭证"),
            // entity.salesbillingline.salesdocumentcode
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentcode", "zh-CN", "销售凭证", "销售凭证"),
            // entity.salesbillingline.salesdocumentcode
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentcode", "zh-HK", "销售凭证_hk", "销售凭证"),

            // entity.salesbillingline.salesdocumentitem
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentitem", "en-US", "销售凭证项目_us", "销售凭证项目"),
            // entity.salesbillingline.salesdocumentitem
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentitem", "ja-JP", "销售凭证项目_jp", "销售凭证项目"),
            // entity.salesbillingline.salesdocumentitem
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentitem", "zh-CN", "销售凭证项目", "销售凭证项目"),
            // entity.salesbillingline.salesdocumentitem
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentitem", "zh-HK", "销售凭证项目_hk", "销售凭证项目"),

            // entity.salesbillingline.salesdocumentreferenceflag
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentreferenceflag", "en-US", "销售凭证参考_us", "销售凭证参考"),
            // entity.salesbillingline.salesdocumentreferenceflag
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentreferenceflag", "ja-JP", "销售凭证参考_jp", "销售凭证参考"),
            // entity.salesbillingline.salesdocumentreferenceflag
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentreferenceflag", "zh-CN", "销售凭证参考", "销售凭证参考"),
            // entity.salesbillingline.salesdocumentreferenceflag
            new CultureLineSeedItem("entity.salesbillingline.salesdocumentreferenceflag", "zh-HK", "销售凭证参考_hk", "销售凭证参考"),

            // entity.salesbillingline.materialcode
            new CultureLineSeedItem("entity.salesbillingline.materialcode", "en-US", "物料_us", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.salesbillingline.materialcode
            new CultureLineSeedItem("entity.salesbillingline.materialcode", "ja-JP", "物料_jp", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.salesbillingline.materialcode
            new CultureLineSeedItem("entity.salesbillingline.materialcode", "zh-CN", "物料", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.salesbillingline.materialcode
            new CultureLineSeedItem("entity.salesbillingline.materialcode", "zh-HK", "物料_hk", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.salesbillingline.materialdescription
            new CultureLineSeedItem("entity.salesbillingline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesbillingline.materialdescription
            new CultureLineSeedItem("entity.salesbillingline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesbillingline.materialdescription
            new CultureLineSeedItem("entity.salesbillingline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesbillingline.materialdescription
            new CultureLineSeedItem("entity.salesbillingline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.salesbillingline.pricingreferencematerialcode
            new CultureLineSeedItem("entity.salesbillingline.pricingreferencematerialcode", "en-US", "定价参考物料_us", "定价参考物料"),
            // entity.salesbillingline.pricingreferencematerialcode
            new CultureLineSeedItem("entity.salesbillingline.pricingreferencematerialcode", "ja-JP", "定价参考物料_jp", "定价参考物料"),
            // entity.salesbillingline.pricingreferencematerialcode
            new CultureLineSeedItem("entity.salesbillingline.pricingreferencematerialcode", "zh-CN", "定价参考物料", "定价参考物料"),
            // entity.salesbillingline.pricingreferencematerialcode
            new CultureLineSeedItem("entity.salesbillingline.pricingreferencematerialcode", "zh-HK", "定价参考物料_hk", "定价参考物料"),

            // entity.salesbillingline.prodbatch
            new CultureLineSeedItem("entity.salesbillingline.prodbatch", "en-US", "批次_us", "批次"),
            // entity.salesbillingline.prodbatch
            new CultureLineSeedItem("entity.salesbillingline.prodbatch", "ja-JP", "批次_jp", "批次"),
            // entity.salesbillingline.prodbatch
            new CultureLineSeedItem("entity.salesbillingline.prodbatch", "zh-CN", "批次", "批次"),
            // entity.salesbillingline.prodbatch
            new CultureLineSeedItem("entity.salesbillingline.prodbatch", "zh-HK", "批次_hk", "批次"),

            // entity.salesbillingline.materialgroup
            new CultureLineSeedItem("entity.salesbillingline.materialgroup", "en-US", "物料组_us", "物料组"),
            // entity.salesbillingline.materialgroup
            new CultureLineSeedItem("entity.salesbillingline.materialgroup", "ja-JP", "物料组_jp", "物料组"),
            // entity.salesbillingline.materialgroup
            new CultureLineSeedItem("entity.salesbillingline.materialgroup", "zh-CN", "物料组", "物料组"),
            // entity.salesbillingline.materialgroup
            new CultureLineSeedItem("entity.salesbillingline.materialgroup", "zh-HK", "物料组_hk", "物料组"),

            // entity.salesbillingline.salesitemcategory
            new CultureLineSeedItem("entity.salesbillingline.salesitemcategory", "en-US", "项目类别_us", "项目类别"),
            // entity.salesbillingline.salesitemcategory
            new CultureLineSeedItem("entity.salesbillingline.salesitemcategory", "ja-JP", "项目类别_jp", "项目类别"),
            // entity.salesbillingline.salesitemcategory
            new CultureLineSeedItem("entity.salesbillingline.salesitemcategory", "zh-CN", "项目类别", "项目类别"),
            // entity.salesbillingline.salesitemcategory
            new CultureLineSeedItem("entity.salesbillingline.salesitemcategory", "zh-HK", "项目类别_hk", "项目类别"),

            // entity.salesbillingline.producthierarchy
            new CultureLineSeedItem("entity.salesbillingline.producthierarchy", "en-US", "产品层次_us", "产品层次（最长 18，故 Length=18）"),
            // entity.salesbillingline.producthierarchy
            new CultureLineSeedItem("entity.salesbillingline.producthierarchy", "ja-JP", "产品层次_jp", "产品层次（最长 18，故 Length=18）"),
            // entity.salesbillingline.producthierarchy
            new CultureLineSeedItem("entity.salesbillingline.producthierarchy", "zh-CN", "产品层次", "产品层次（最长 18，故 Length=18）"),
            // entity.salesbillingline.producthierarchy
            new CultureLineSeedItem("entity.salesbillingline.producthierarchy", "zh-HK", "产品层次_hk", "产品层次（最长 18，故 Length=18）"),

            // entity.salesbillingline.shippingpoint
            new CultureLineSeedItem("entity.salesbillingline.shippingpoint", "en-US", "装运点/接收点_us", "装运点/接收点"),
            // entity.salesbillingline.shippingpoint
            new CultureLineSeedItem("entity.salesbillingline.shippingpoint", "ja-JP", "装运点/接收点_jp", "装运点/接收点"),
            // entity.salesbillingline.shippingpoint
            new CultureLineSeedItem("entity.salesbillingline.shippingpoint", "zh-CN", "装运点/接收点", "装运点/接收点"),
            // entity.salesbillingline.shippingpoint
            new CultureLineSeedItem("entity.salesbillingline.shippingpoint", "zh-HK", "装运点/接收点_hk", "装运点/接收点"),

            // entity.salesbillingline.division
            new CultureLineSeedItem("entity.salesbillingline.division", "en-US", "产品组_us", "产品组"),
            // entity.salesbillingline.division
            new CultureLineSeedItem("entity.salesbillingline.division", "ja-JP", "产品组_jp", "产品组"),
            // entity.salesbillingline.division
            new CultureLineSeedItem("entity.salesbillingline.division", "zh-CN", "产品组", "产品组"),
            // entity.salesbillingline.division
            new CultureLineSeedItem("entity.salesbillingline.division", "zh-HK", "产品组_hk", "产品组"),

            // entity.salesbillingline.partneritem
            new CultureLineSeedItem("entity.salesbillingline.partneritem", "en-US", "合作伙伴项目_us", "合作伙伴项目"),
            // entity.salesbillingline.partneritem
            new CultureLineSeedItem("entity.salesbillingline.partneritem", "ja-JP", "合作伙伴项目_jp", "合作伙伴项目"),
            // entity.salesbillingline.partneritem
            new CultureLineSeedItem("entity.salesbillingline.partneritem", "zh-CN", "合作伙伴项目", "合作伙伴项目"),
            // entity.salesbillingline.partneritem
            new CultureLineSeedItem("entity.salesbillingline.partneritem", "zh-HK", "合作伙伴项目_hk", "合作伙伴项目"),

            // entity.salesbillingline.departurecountry
            new CultureLineSeedItem("entity.salesbillingline.departurecountry", "en-US", "国家_us", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingline.departurecountry
            new CultureLineSeedItem("entity.salesbillingline.departurecountry", "ja-JP", "国家_jp", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingline.departurecountry
            new CultureLineSeedItem("entity.salesbillingline.departurecountry", "zh-CN", "国家", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingline.departurecountry
            new CultureLineSeedItem("entity.salesbillingline.departurecountry", "zh-HK", "国家_hk", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.salesbillingline.plantregion
            new CultureLineSeedItem("entity.salesbillingline.plantregion", "en-US", "交货工厂地区_us", "交货工厂地区"),
            // entity.salesbillingline.plantregion
            new CultureLineSeedItem("entity.salesbillingline.plantregion", "ja-JP", "交货工厂地区_jp", "交货工厂地区"),
            // entity.salesbillingline.plantregion
            new CultureLineSeedItem("entity.salesbillingline.plantregion", "zh-CN", "交货工厂地区", "交货工厂地区"),
            // entity.salesbillingline.plantregion
            new CultureLineSeedItem("entity.salesbillingline.plantregion", "zh-HK", "交货工厂地区_hk", "交货工厂地区"),

            // entity.salesbillingline.pricingflag
            new CultureLineSeedItem("entity.salesbillingline.pricingflag", "en-US", "定价_us", "定价"),
            // entity.salesbillingline.pricingflag
            new CultureLineSeedItem("entity.salesbillingline.pricingflag", "ja-JP", "定价_jp", "定价"),
            // entity.salesbillingline.pricingflag
            new CultureLineSeedItem("entity.salesbillingline.pricingflag", "zh-CN", "定价", "定价"),
            // entity.salesbillingline.pricingflag
            new CultureLineSeedItem("entity.salesbillingline.pricingflag", "zh-HK", "定价_hk", "定价"),

            // entity.salesbillingline.warehousecode
            new CultureLineSeedItem("entity.salesbillingline.warehousecode", "en-US", "库存地点_us", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),
            // entity.salesbillingline.warehousecode
            new CultureLineSeedItem("entity.salesbillingline.warehousecode", "ja-JP", "库存地点_jp", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),
            // entity.salesbillingline.warehousecode
            new CultureLineSeedItem("entity.salesbillingline.warehousecode", "zh-CN", "库存地点", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),
            // entity.salesbillingline.warehousecode
            new CultureLineSeedItem("entity.salesbillingline.warehousecode", "zh-HK", "库存地点_hk", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),

            // entity.salesbillingline.costamount
            new CultureLineSeedItem("entity.salesbillingline.costamount", "en-US", "成本_us", "成本"),
            // entity.salesbillingline.costamount
            new CultureLineSeedItem("entity.salesbillingline.costamount", "ja-JP", "成本_jp", "成本"),
            // entity.salesbillingline.costamount
            new CultureLineSeedItem("entity.salesbillingline.costamount", "zh-CN", "成本", "成本"),
            // entity.salesbillingline.costamount
            new CultureLineSeedItem("entity.salesbillingline.costamount", "zh-HK", "成本_hk", "成本"),

            // entity.salesbillingline.subtotal1
            new CultureLineSeedItem("entity.salesbillingline.subtotal1", "en-US", "小计1_us", "小计1"),
            // entity.salesbillingline.subtotal1
            new CultureLineSeedItem("entity.salesbillingline.subtotal1", "ja-JP", "小计1_jp", "小计1"),
            // entity.salesbillingline.subtotal1
            new CultureLineSeedItem("entity.salesbillingline.subtotal1", "zh-CN", "小计1", "小计1"),
            // entity.salesbillingline.subtotal1
            new CultureLineSeedItem("entity.salesbillingline.subtotal1", "zh-HK", "小计1_hk", "小计1"),

            // entity.salesbillingline.subtotal2
            new CultureLineSeedItem("entity.salesbillingline.subtotal2", "en-US", "小计2_us", "小计2"),
            // entity.salesbillingline.subtotal2
            new CultureLineSeedItem("entity.salesbillingline.subtotal2", "ja-JP", "小计2_jp", "小计2"),
            // entity.salesbillingline.subtotal2
            new CultureLineSeedItem("entity.salesbillingline.subtotal2", "zh-CN", "小计2", "小计2"),
            // entity.salesbillingline.subtotal2
            new CultureLineSeedItem("entity.salesbillingline.subtotal2", "zh-HK", "小计2_hk", "小计2"),

            // entity.salesbillingline.subtotal3
            new CultureLineSeedItem("entity.salesbillingline.subtotal3", "en-US", "小计3_us", "小计3"),
            // entity.salesbillingline.subtotal3
            new CultureLineSeedItem("entity.salesbillingline.subtotal3", "ja-JP", "小计3_jp", "小计3"),
            // entity.salesbillingline.subtotal3
            new CultureLineSeedItem("entity.salesbillingline.subtotal3", "zh-CN", "小计3", "小计3"),
            // entity.salesbillingline.subtotal3
            new CultureLineSeedItem("entity.salesbillingline.subtotal3", "zh-HK", "小计3_hk", "小计3"),

            // entity.salesbillingline.subtotal4
            new CultureLineSeedItem("entity.salesbillingline.subtotal4", "en-US", "小计4_us", "小计4"),
            // entity.salesbillingline.subtotal4
            new CultureLineSeedItem("entity.salesbillingline.subtotal4", "ja-JP", "小计4_jp", "小计4"),
            // entity.salesbillingline.subtotal4
            new CultureLineSeedItem("entity.salesbillingline.subtotal4", "zh-CN", "小计4", "小计4"),
            // entity.salesbillingline.subtotal4
            new CultureLineSeedItem("entity.salesbillingline.subtotal4", "zh-HK", "小计4_hk", "小计4"),

            // entity.salesbillingline.subtotal5
            new CultureLineSeedItem("entity.salesbillingline.subtotal5", "en-US", "小计5_us", "小计5"),
            // entity.salesbillingline.subtotal5
            new CultureLineSeedItem("entity.salesbillingline.subtotal5", "ja-JP", "小计5_jp", "小计5"),
            // entity.salesbillingline.subtotal5
            new CultureLineSeedItem("entity.salesbillingline.subtotal5", "zh-CN", "小计5", "小计5"),
            // entity.salesbillingline.subtotal5
            new CultureLineSeedItem("entity.salesbillingline.subtotal5", "zh-HK", "小计5_hk", "小计5"),

            // entity.salesbillingline.subtotal6
            new CultureLineSeedItem("entity.salesbillingline.subtotal6", "en-US", "小计6_us", "小计6"),
            // entity.salesbillingline.subtotal6
            new CultureLineSeedItem("entity.salesbillingline.subtotal6", "ja-JP", "小计6_jp", "小计6"),
            // entity.salesbillingline.subtotal6
            new CultureLineSeedItem("entity.salesbillingline.subtotal6", "zh-CN", "小计6", "小计6"),
            // entity.salesbillingline.subtotal6
            new CultureLineSeedItem("entity.salesbillingline.subtotal6", "zh-HK", "小计6_hk", "小计6"),

            // entity.salesbillingline.statisticsexchangerate
            new CultureLineSeedItem("entity.salesbillingline.statisticsexchangerate", "en-US", "汇率统计_us", "汇率统计"),
            // entity.salesbillingline.statisticsexchangerate
            new CultureLineSeedItem("entity.salesbillingline.statisticsexchangerate", "ja-JP", "汇率统计_jp", "汇率统计"),
            // entity.salesbillingline.statisticsexchangerate
            new CultureLineSeedItem("entity.salesbillingline.statisticsexchangerate", "zh-CN", "汇率统计", "汇率统计"),
            // entity.salesbillingline.statisticsexchangerate
            new CultureLineSeedItem("entity.salesbillingline.statisticsexchangerate", "zh-HK", "汇率统计_hk", "汇率统计"),

            // entity.salesbillingline.profitcentercode
            new CultureLineSeedItem("entity.salesbillingline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesbillingline.profitcentercode
            new CultureLineSeedItem("entity.salesbillingline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesbillingline.profitcentercode
            new CultureLineSeedItem("entity.salesbillingline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesbillingline.profitcentercode
            new CultureLineSeedItem("entity.salesbillingline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),

            // entity.salesbillingline.creditprice
            new CultureLineSeedItem("entity.salesbillingline.creditprice", "en-US", "信贷价格_us", "信贷价格"),
            // entity.salesbillingline.creditprice
            new CultureLineSeedItem("entity.salesbillingline.creditprice", "ja-JP", "信贷价格_jp", "信贷价格"),
            // entity.salesbillingline.creditprice
            new CultureLineSeedItem("entity.salesbillingline.creditprice", "zh-CN", "信贷价格", "信贷价格"),
            // entity.salesbillingline.creditprice
            new CultureLineSeedItem("entity.salesbillingline.creditprice", "zh-HK", "信贷价格_hk", "信贷价格"),

            // entity.salesbillingline.customergroupsalesorder
            new CultureLineSeedItem("entity.salesbillingline.customergroupsalesorder", "en-US", "客户组销售订单_us", "客户组销售订单"),
            // entity.salesbillingline.customergroupsalesorder
            new CultureLineSeedItem("entity.salesbillingline.customergroupsalesorder", "ja-JP", "客户组销售订单_jp", "客户组销售订单"),
            // entity.salesbillingline.customergroupsalesorder
            new CultureLineSeedItem("entity.salesbillingline.customergroupsalesorder", "zh-CN", "客户组销售订单", "客户组销售订单"),
            // entity.salesbillingline.customergroupsalesorder
            new CultureLineSeedItem("entity.salesbillingline.customergroupsalesorder", "zh-HK", "客户组销售订单_hk", "客户组销售订单"),

            // entity.salesbillingline.destinationcountryorder
            new CultureLineSeedItem("entity.salesbillingline.destinationcountryorder", "en-US", "订单目的地国家_us", "订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingline.destinationcountryorder
            new CultureLineSeedItem("entity.salesbillingline.destinationcountryorder", "ja-JP", "订单目的地国家_jp", "订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingline.destinationcountryorder
            new CultureLineSeedItem("entity.salesbillingline.destinationcountryorder", "zh-CN", "订单目的地国家", "订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingline.destinationcountryorder
            new CultureLineSeedItem("entity.salesbillingline.destinationcountryorder", "zh-HK", "订单目的地国家_hk", "订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.salesbillingline.regionorder
            new CultureLineSeedItem("entity.salesbillingline.regionorder", "en-US", "地区订单_us", "地区订单"),
            // entity.salesbillingline.regionorder
            new CultureLineSeedItem("entity.salesbillingline.regionorder", "ja-JP", "地区订单_jp", "地区订单"),
            // entity.salesbillingline.regionorder
            new CultureLineSeedItem("entity.salesbillingline.regionorder", "zh-CN", "地区订单", "地区订单"),
            // entity.salesbillingline.regionorder
            new CultureLineSeedItem("entity.salesbillingline.regionorder", "zh-HK", "地区订单_hk", "地区订单"),

            // entity.salesbillingline.salesorganizationorder
            new CultureLineSeedItem("entity.salesbillingline.salesorganizationorder", "en-US", "订单的销售机构_us", "订单的销售机构"),
            // entity.salesbillingline.salesorganizationorder
            new CultureLineSeedItem("entity.salesbillingline.salesorganizationorder", "ja-JP", "订单的销售机构_jp", "订单的销售机构"),
            // entity.salesbillingline.salesorganizationorder
            new CultureLineSeedItem("entity.salesbillingline.salesorganizationorder", "zh-CN", "订单的销售机构", "订单的销售机构"),
            // entity.salesbillingline.salesorganizationorder
            new CultureLineSeedItem("entity.salesbillingline.salesorganizationorder", "zh-HK", "订单的销售机构_hk", "订单的销售机构"),

            // entity.salesbillingline.distributionchannelorder
            new CultureLineSeedItem("entity.salesbillingline.distributionchannelorder", "en-US", "订单分销渠道_us", "订单分销渠道"),
            // entity.salesbillingline.distributionchannelorder
            new CultureLineSeedItem("entity.salesbillingline.distributionchannelorder", "ja-JP", "订单分销渠道_jp", "订单分销渠道"),
            // entity.salesbillingline.distributionchannelorder
            new CultureLineSeedItem("entity.salesbillingline.distributionchannelorder", "zh-CN", "订单分销渠道", "订单分销渠道"),
            // entity.salesbillingline.distributionchannelorder
            new CultureLineSeedItem("entity.salesbillingline.distributionchannelorder", "zh-HK", "订单分销渠道_hk", "订单分销渠道"),

            // entity.salesbillingline.documentcategory
            new CultureLineSeedItem("entity.salesbillingline.documentcategory", "en-US", "SD 凭证类别_us", "SD 凭证类别"),
            // entity.salesbillingline.documentcategory
            new CultureLineSeedItem("entity.salesbillingline.documentcategory", "ja-JP", "SD 凭证类别_jp", "SD 凭证类别"),
            // entity.salesbillingline.documentcategory
            new CultureLineSeedItem("entity.salesbillingline.documentcategory", "zh-CN", "SD 凭证类别", "SD 凭证类别"),
            // entity.salesbillingline.documentcategory
            new CultureLineSeedItem("entity.salesbillingline.documentcategory", "zh-HK", "SD 凭证类别_hk", "SD 凭证类别"),

            // entity.salesbillingline.taxamount
            new CultureLineSeedItem("entity.salesbillingline.taxamount", "en-US", "税额_us", "税额"),
            // entity.salesbillingline.taxamount
            new CultureLineSeedItem("entity.salesbillingline.taxamount", "ja-JP", "税额_jp", "税额"),
            // entity.salesbillingline.taxamount
            new CultureLineSeedItem("entity.salesbillingline.taxamount", "zh-CN", "税额", "税额"),
            // entity.salesbillingline.taxamount
            new CultureLineSeedItem("entity.salesbillingline.taxamount", "zh-HK", "税额_hk", "税额"),

            // entity.salesbillingline.grossamount
            new CultureLineSeedItem("entity.salesbillingline.grossamount", "en-US", "总值_us", "总值"),
            // entity.salesbillingline.grossamount
            new CultureLineSeedItem("entity.salesbillingline.grossamount", "ja-JP", "总值_jp", "总值"),
            // entity.salesbillingline.grossamount
            new CultureLineSeedItem("entity.salesbillingline.grossamount", "zh-CN", "总值", "总值"),
            // entity.salesbillingline.grossamount
            new CultureLineSeedItem("entity.salesbillingline.grossamount", "zh-HK", "总值_hk", "总值"),

            // entity.salesbillingline.exchangeratedate
            new CultureLineSeedItem("entity.salesbillingline.exchangeratedate", "en-US", "换算日期_us", "换算日期"),
            // entity.salesbillingline.exchangeratedate
            new CultureLineSeedItem("entity.salesbillingline.exchangeratedate", "ja-JP", "换算日期_jp", "换算日期"),
            // entity.salesbillingline.exchangeratedate
            new CultureLineSeedItem("entity.salesbillingline.exchangeratedate", "zh-CN", "换算日期", "换算日期"),
            // entity.salesbillingline.exchangeratedate
            new CultureLineSeedItem("entity.salesbillingline.exchangeratedate", "zh-HK", "换算日期_hk", "换算日期"),

            // entity.salesbillingline.isobsolete
            new CultureLineSeedItem("entity.salesbillingline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesbillingline.isobsolete
            new CultureLineSeedItem("entity.salesbillingline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesbillingline.isobsolete
            new CultureLineSeedItem("entity.salesbillingline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesbillingline.isobsolete
            new CultureLineSeedItem("entity.salesbillingline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.salesbillingline.salesbillingheader
            new CultureLineSeedItem("entity.salesbillingline.salesbillingheader", "en-US", "销售开票主表_us", "销售开票主表"),
            // entity.salesbillingline.salesbillingheader
            new CultureLineSeedItem("entity.salesbillingline.salesbillingheader", "ja-JP", "销售开票主表_jp", "销售开票主表"),
            // entity.salesbillingline.salesbillingheader
            new CultureLineSeedItem("entity.salesbillingline.salesbillingheader", "zh-CN", "销售开票主表", "销售开票主表"),
            // entity.salesbillingline.salesbillingheader
            new CultureLineSeedItem("entity.salesbillingline.salesbillingheader", "zh-HK", "销售开票主表_hk", "销售开票主表"),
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
