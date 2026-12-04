// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseInquiryLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPurchaseInquiryLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPurchaseInquiryLine 实体国际化翻译种子（键前缀 entity.purchaseinquiryline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseInquiryLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseInquiryLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseinquiryline 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseInquiryLineTranslations())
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

        TaktLogger.Information("TaktPurchaseInquiryLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseInquiryLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseinquiryline._self / entity.purchaseinquiryline.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseInquiryLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseinquiryline._self
            new CultureLineSeedItem("entity.purchaseinquiryline._self", "en-US", "Purchase Inquiry Line Information_us", "实体名称"),
            // entity.purchaseinquiryline._self
            new CultureLineSeedItem("entity.purchaseinquiryline._self", "ja-JP", "采购询价明细信息_jp", "实体名称"),
            // entity.purchaseinquiryline._self
            new CultureLineSeedItem("entity.purchaseinquiryline._self", "zh-CN", "采购询价明细信息", "实体名称"),
            // entity.purchaseinquiryline._self
            new CultureLineSeedItem("entity.purchaseinquiryline._self", "zh-HK", "采购询价明细信息_hk", "实体名称"),

            // entity.purchaseinquiryline.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseinquiryheaderid", "en-US", "采购询价ID_us", "采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),
            // entity.purchaseinquiryline.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseinquiryheaderid", "ja-JP", "采购询价ID_jp", "采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),
            // entity.purchaseinquiryline.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseinquiryheaderid", "zh-CN", "采购询价ID", "采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),
            // entity.purchaseinquiryline.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseinquiryheaderid", "zh-HK", "采购询价ID_hk", "采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),

            // entity.purchaseinquiryline.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseinquirycode", "en-US", "采购询价编码_us", "采购询价编码（冗余，便于查询）"),
            // entity.purchaseinquiryline.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseinquirycode", "ja-JP", "采购询价编码_jp", "采购询价编码（冗余，便于查询）"),
            // entity.purchaseinquiryline.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseinquirycode", "zh-CN", "采购询价编码", "采购询价编码（冗余，便于查询）"),
            // entity.purchaseinquiryline.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseinquirycode", "zh-HK", "采购询价编码_hk", "采购询价编码（冗余，便于查询）"),

            // entity.purchaseinquiryline.linenumber
            new CultureLineSeedItem("entity.purchaseinquiryline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.purchaseinquiryline.linenumber
            new CultureLineSeedItem("entity.purchaseinquiryline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.purchaseinquiryline.linenumber
            new CultureLineSeedItem("entity.purchaseinquiryline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.purchaseinquiryline.linenumber
            new CultureLineSeedItem("entity.purchaseinquiryline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.purchaseinquiryline.allocationcategory
            new CultureLineSeedItem("entity.purchaseinquiryline.allocationcategory", "en-US", "分配类别_us", "分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）"),
            // entity.purchaseinquiryline.allocationcategory
            new CultureLineSeedItem("entity.purchaseinquiryline.allocationcategory", "ja-JP", "分配类别_jp", "分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）"),
            // entity.purchaseinquiryline.allocationcategory
            new CultureLineSeedItem("entity.purchaseinquiryline.allocationcategory", "zh-CN", "分配类别", "分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）"),
            // entity.purchaseinquiryline.allocationcategory
            new CultureLineSeedItem("entity.purchaseinquiryline.allocationcategory", "zh-HK", "分配类别_hk", "分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）"),

            // entity.purchaseinquiryline.materialcode
            new CultureLineSeedItem("entity.purchaseinquiryline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseinquiryline.materialcode
            new CultureLineSeedItem("entity.purchaseinquiryline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseinquiryline.materialcode
            new CultureLineSeedItem("entity.purchaseinquiryline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseinquiryline.materialcode
            new CultureLineSeedItem("entity.purchaseinquiryline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.purchaseinquiryline.materialdescription
            new CultureLineSeedItem("entity.purchaseinquiryline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseinquiryline.materialdescription
            new CultureLineSeedItem("entity.purchaseinquiryline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseinquiryline.materialdescription
            new CultureLineSeedItem("entity.purchaseinquiryline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseinquiryline.materialdescription
            new CultureLineSeedItem("entity.purchaseinquiryline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.purchaseinquiryline.materialspecification
            new CultureLineSeedItem("entity.purchaseinquiryline.materialspecification", "en-US", "物料规格_us", "物料规格（回填：随物料）"),
            // entity.purchaseinquiryline.materialspecification
            new CultureLineSeedItem("entity.purchaseinquiryline.materialspecification", "ja-JP", "物料规格_jp", "物料规格（回填：随物料）"),
            // entity.purchaseinquiryline.materialspecification
            new CultureLineSeedItem("entity.purchaseinquiryline.materialspecification", "zh-CN", "物料规格", "物料规格（回填：随物料）"),
            // entity.purchaseinquiryline.materialspecification
            new CultureLineSeedItem("entity.purchaseinquiryline.materialspecification", "zh-HK", "物料规格_hk", "物料规格（回填：随物料）"),

            // entity.purchaseinquiryline.inquiryunit
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryunit", "en-US", "询价单位_us", "询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseinquiryline.inquiryunit
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryunit", "ja-JP", "询价单位_jp", "询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseinquiryline.inquiryunit
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryunit", "zh-CN", "询价单位", "询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseinquiryline.inquiryunit
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryunit", "zh-HK", "询价单位_hk", "询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.purchaseinquiryline.inquiryquantity
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryquantity", "en-US", "询价数量_us", "询价数量（基本单位数量，decimal(18,5)）"),
            // entity.purchaseinquiryline.inquiryquantity
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryquantity", "ja-JP", "询价数量_jp", "询价数量（基本单位数量，decimal(18,5)）"),
            // entity.purchaseinquiryline.inquiryquantity
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryquantity", "zh-CN", "询价数量", "询价数量（基本单位数量，decimal(18,5)）"),
            // entity.purchaseinquiryline.inquiryquantity
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryquantity", "zh-HK", "询价数量_hk", "询价数量（基本单位数量，decimal(18,5)）"),

            // entity.purchaseinquiryline.purchaseperunit
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseperunit", "en-US", "价格单位_us", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),
            // entity.purchaseinquiryline.purchaseperunit
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseperunit", "ja-JP", "价格单位_jp", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),
            // entity.purchaseinquiryline.purchaseperunit
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseperunit", "zh-CN", "价格单位", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),
            // entity.purchaseinquiryline.purchaseperunit
            new CultureLineSeedItem("entity.purchaseinquiryline.purchaseperunit", "zh-HK", "价格单位_hk", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),

            // entity.purchaseinquiryline.quotedunitprice
            new CultureLineSeedItem("entity.purchaseinquiryline.quotedunitprice", "en-US", "报价单价_us", "报价单价"),
            // entity.purchaseinquiryline.quotedunitprice
            new CultureLineSeedItem("entity.purchaseinquiryline.quotedunitprice", "ja-JP", "报价单价_jp", "报价单价"),
            // entity.purchaseinquiryline.quotedunitprice
            new CultureLineSeedItem("entity.purchaseinquiryline.quotedunitprice", "zh-CN", "报价单价", "报价单价"),
            // entity.purchaseinquiryline.quotedunitprice
            new CultureLineSeedItem("entity.purchaseinquiryline.quotedunitprice", "zh-HK", "报价单价_hk", "报价单价"),

            // entity.purchaseinquiryline.taxcode
            new CultureLineSeedItem("entity.purchaseinquiryline.taxcode", "en-US", "税码_us", "税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinquiryline.taxcode
            new CultureLineSeedItem("entity.purchaseinquiryline.taxcode", "ja-JP", "税码_jp", "税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinquiryline.taxcode
            new CultureLineSeedItem("entity.purchaseinquiryline.taxcode", "zh-CN", "税码", "税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinquiryline.taxcode
            new CultureLineSeedItem("entity.purchaseinquiryline.taxcode", "zh-HK", "税码_hk", "税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.purchaseinquiryline.taxincludedamount
            new CultureLineSeedItem("entity.purchaseinquiryline.taxincludedamount", "en-US", "含税金额_us", "含税金额"),
            // entity.purchaseinquiryline.taxincludedamount
            new CultureLineSeedItem("entity.purchaseinquiryline.taxincludedamount", "ja-JP", "含税金额_jp", "含税金额"),
            // entity.purchaseinquiryline.taxincludedamount
            new CultureLineSeedItem("entity.purchaseinquiryline.taxincludedamount", "zh-CN", "含税金额", "含税金额"),
            // entity.purchaseinquiryline.taxincludedamount
            new CultureLineSeedItem("entity.purchaseinquiryline.taxincludedamount", "zh-HK", "含税金额_hk", "含税金额"),

            // entity.purchaseinquiryline.untaxedamount
            new CultureLineSeedItem("entity.purchaseinquiryline.untaxedamount", "en-US", "未税金额_us", "未税金额"),
            // entity.purchaseinquiryline.untaxedamount
            new CultureLineSeedItem("entity.purchaseinquiryline.untaxedamount", "ja-JP", "未税金额_jp", "未税金额"),
            // entity.purchaseinquiryline.untaxedamount
            new CultureLineSeedItem("entity.purchaseinquiryline.untaxedamount", "zh-CN", "未税金额", "未税金额"),
            // entity.purchaseinquiryline.untaxedamount
            new CultureLineSeedItem("entity.purchaseinquiryline.untaxedamount", "zh-HK", "未税金额_hk", "未税金额"),

            // entity.purchaseinquiryline.taxamount
            new CultureLineSeedItem("entity.purchaseinquiryline.taxamount", "en-US", "税费_us", "税费"),
            // entity.purchaseinquiryline.taxamount
            new CultureLineSeedItem("entity.purchaseinquiryline.taxamount", "ja-JP", "税费_jp", "税费"),
            // entity.purchaseinquiryline.taxamount
            new CultureLineSeedItem("entity.purchaseinquiryline.taxamount", "zh-CN", "税费", "税费"),
            // entity.purchaseinquiryline.taxamount
            new CultureLineSeedItem("entity.purchaseinquiryline.taxamount", "zh-HK", "税费_hk", "税费"),

            // entity.purchaseinquiryline.inquiryamount
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryamount", "en-US", "询价金额_us", "询价金额"),
            // entity.purchaseinquiryline.inquiryamount
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryamount", "ja-JP", "询价金额_jp", "询价金额"),
            // entity.purchaseinquiryline.inquiryamount
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryamount", "zh-CN", "询价金额", "询价金额"),
            // entity.purchaseinquiryline.inquiryamount
            new CultureLineSeedItem("entity.purchaseinquiryline.inquiryamount", "zh-HK", "询价金额_hk", "询价金额"),

            // entity.purchaseinquiryline.pricingdate
            new CultureLineSeedItem("entity.purchaseinquiryline.pricingdate", "en-US", "价格日期_us", "价格日期"),
            // entity.purchaseinquiryline.pricingdate
            new CultureLineSeedItem("entity.purchaseinquiryline.pricingdate", "ja-JP", "价格日期_jp", "价格日期"),
            // entity.purchaseinquiryline.pricingdate
            new CultureLineSeedItem("entity.purchaseinquiryline.pricingdate", "zh-CN", "价格日期", "价格日期"),
            // entity.purchaseinquiryline.pricingdate
            new CultureLineSeedItem("entity.purchaseinquiryline.pricingdate", "zh-HK", "价格日期_hk", "价格日期"),

            // entity.purchaseinquiryline.grossweight
            new CultureLineSeedItem("entity.purchaseinquiryline.grossweight", "en-US", "毛重_us", "毛重"),
            // entity.purchaseinquiryline.grossweight
            new CultureLineSeedItem("entity.purchaseinquiryline.grossweight", "ja-JP", "毛重_jp", "毛重"),
            // entity.purchaseinquiryline.grossweight
            new CultureLineSeedItem("entity.purchaseinquiryline.grossweight", "zh-CN", "毛重", "毛重"),
            // entity.purchaseinquiryline.grossweight
            new CultureLineSeedItem("entity.purchaseinquiryline.grossweight", "zh-HK", "毛重_hk", "毛重"),

            // entity.purchaseinquiryline.netweight
            new CultureLineSeedItem("entity.purchaseinquiryline.netweight", "en-US", "净重_us", "净重"),
            // entity.purchaseinquiryline.netweight
            new CultureLineSeedItem("entity.purchaseinquiryline.netweight", "ja-JP", "净重_jp", "净重"),
            // entity.purchaseinquiryline.netweight
            new CultureLineSeedItem("entity.purchaseinquiryline.netweight", "zh-CN", "净重", "净重"),
            // entity.purchaseinquiryline.netweight
            new CultureLineSeedItem("entity.purchaseinquiryline.netweight", "zh-HK", "净重_hk", "净重"),

            // entity.purchaseinquiryline.weightunit
            new CultureLineSeedItem("entity.purchaseinquiryline.weightunit", "en-US", "重量单位_us", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.purchaseinquiryline.weightunit
            new CultureLineSeedItem("entity.purchaseinquiryline.weightunit", "ja-JP", "重量单位_jp", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.purchaseinquiryline.weightunit
            new CultureLineSeedItem("entity.purchaseinquiryline.weightunit", "zh-CN", "重量单位", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.purchaseinquiryline.weightunit
            new CultureLineSeedItem("entity.purchaseinquiryline.weightunit", "zh-HK", "重量单位_hk", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),

            // entity.purchaseinquiryline.volume
            new CultureLineSeedItem("entity.purchaseinquiryline.volume", "en-US", "体积_us", "体积"),
            // entity.purchaseinquiryline.volume
            new CultureLineSeedItem("entity.purchaseinquiryline.volume", "ja-JP", "体积_jp", "体积"),
            // entity.purchaseinquiryline.volume
            new CultureLineSeedItem("entity.purchaseinquiryline.volume", "zh-CN", "体积", "体积"),
            // entity.purchaseinquiryline.volume
            new CultureLineSeedItem("entity.purchaseinquiryline.volume", "zh-HK", "体积_hk", "体积"),

            // entity.purchaseinquiryline.volumeunit
            new CultureLineSeedItem("entity.purchaseinquiryline.volumeunit", "en-US", "体积单位_us", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.purchaseinquiryline.volumeunit
            new CultureLineSeedItem("entity.purchaseinquiryline.volumeunit", "ja-JP", "体积单位_jp", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.purchaseinquiryline.volumeunit
            new CultureLineSeedItem("entity.purchaseinquiryline.volumeunit", "zh-CN", "体积单位", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.purchaseinquiryline.volumeunit
            new CultureLineSeedItem("entity.purchaseinquiryline.volumeunit", "zh-HK", "体积单位_hk", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),

            // entity.purchaseinquiryline.profitcentercode
            new CultureLineSeedItem("entity.purchaseinquiryline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.purchaseinquiryline.profitcentercode
            new CultureLineSeedItem("entity.purchaseinquiryline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.purchaseinquiryline.profitcentercode
            new CultureLineSeedItem("entity.purchaseinquiryline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.purchaseinquiryline.profitcentercode
            new CultureLineSeedItem("entity.purchaseinquiryline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),

            // entity.purchaseinquiryline.isobsolete
            new CultureLineSeedItem("entity.purchaseinquiryline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseinquiryline.isobsolete
            new CultureLineSeedItem("entity.purchaseinquiryline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseinquiryline.isobsolete
            new CultureLineSeedItem("entity.purchaseinquiryline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseinquiryline.isobsolete
            new CultureLineSeedItem("entity.purchaseinquiryline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
