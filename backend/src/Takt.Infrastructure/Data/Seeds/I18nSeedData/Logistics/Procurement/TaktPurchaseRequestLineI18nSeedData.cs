// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseRequestLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPurchaseRequestLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPurchaseRequestLine 实体国际化翻译种子（键前缀 entity.purchaserequestline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseRequestLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseRequestLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaserequestline 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseRequestLineTranslations())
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

        TaktLogger.Information("TaktPurchaseRequestLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseRequestLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaserequestline._self / entity.purchaserequestline.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseRequestLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaserequestline._self
            new CultureLineSeedItem("entity.purchaserequestline._self", "en-US", "Purchase Request Line Information_us", "实体名称"),
            // entity.purchaserequestline._self
            new CultureLineSeedItem("entity.purchaserequestline._self", "ja-JP", "采购申请明细信息_jp", "实体名称"),
            // entity.purchaserequestline._self
            new CultureLineSeedItem("entity.purchaserequestline._self", "zh-CN", "采购申请明细信息", "实体名称"),
            // entity.purchaserequestline._self
            new CultureLineSeedItem("entity.purchaserequestline._self", "zh-HK", "采购申请明细信息_hk", "实体名称"),

            // entity.purchaserequestline.purchaserequestheaderid
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestheaderid", "en-US", "采购申请ID_us", "采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）"),
            // entity.purchaserequestline.purchaserequestheaderid
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestheaderid", "ja-JP", "采购申请ID_jp", "采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）"),
            // entity.purchaserequestline.purchaserequestheaderid
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestheaderid", "zh-CN", "采购申请ID", "采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）"),
            // entity.purchaserequestline.purchaserequestheaderid
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestheaderid", "zh-HK", "采购申请ID_hk", "采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）"),

            // entity.purchaserequestline.purchaserequestcode
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestcode", "en-US", "采购申请编码_us", "采购申请编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaserequestline.purchaserequestcode
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestcode", "ja-JP", "采购申请编码_jp", "采购申请编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaserequestline.purchaserequestcode
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestcode", "zh-CN", "采购申请编码", "采购申请编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaserequestline.purchaserequestcode
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestcode", "zh-HK", "采购申请编码_hk", "采购申请编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.purchaserequestline.linenumber
            new CultureLineSeedItem("entity.purchaserequestline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.purchaserequestline.linenumber
            new CultureLineSeedItem("entity.purchaserequestline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.purchaserequestline.linenumber
            new CultureLineSeedItem("entity.purchaserequestline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.purchaserequestline.linenumber
            new CultureLineSeedItem("entity.purchaserequestline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.purchaserequestline.allocationcategory
            new CultureLineSeedItem("entity.purchaserequestline.allocationcategory", "en-US", "分配类别_us", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）"),
            // entity.purchaserequestline.allocationcategory
            new CultureLineSeedItem("entity.purchaserequestline.allocationcategory", "ja-JP", "分配类别_jp", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）"),
            // entity.purchaserequestline.allocationcategory
            new CultureLineSeedItem("entity.purchaserequestline.allocationcategory", "zh-CN", "分配类别", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）"),
            // entity.purchaserequestline.allocationcategory
            new CultureLineSeedItem("entity.purchaserequestline.allocationcategory", "zh-HK", "分配类别_hk", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）"),

            // entity.purchaserequestline.materialcode
            new CultureLineSeedItem("entity.purchaserequestline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaserequestline.materialcode
            new CultureLineSeedItem("entity.purchaserequestline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaserequestline.materialcode
            new CultureLineSeedItem("entity.purchaserequestline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaserequestline.materialcode
            new CultureLineSeedItem("entity.purchaserequestline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.purchaserequestline.materialdescription
            new CultureLineSeedItem("entity.purchaserequestline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaserequestline.materialdescription
            new CultureLineSeedItem("entity.purchaserequestline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaserequestline.materialdescription
            new CultureLineSeedItem("entity.purchaserequestline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaserequestline.materialdescription
            new CultureLineSeedItem("entity.purchaserequestline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.purchaserequestline.materialspecification
            new CultureLineSeedItem("entity.purchaserequestline.materialspecification", "en-US", "物料规格_us", "物料规格（回填：随物料）"),
            // entity.purchaserequestline.materialspecification
            new CultureLineSeedItem("entity.purchaserequestline.materialspecification", "ja-JP", "物料规格_jp", "物料规格（回填：随物料）"),
            // entity.purchaserequestline.materialspecification
            new CultureLineSeedItem("entity.purchaserequestline.materialspecification", "zh-CN", "物料规格", "物料规格（回填：随物料）"),
            // entity.purchaserequestline.materialspecification
            new CultureLineSeedItem("entity.purchaserequestline.materialspecification", "zh-HK", "物料规格_hk", "物料规格（回填：随物料）"),

            // entity.purchaserequestline.requestunit
            new CultureLineSeedItem("entity.purchaserequestline.requestunit", "en-US", "申请单位_us", "申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaserequestline.requestunit
            new CultureLineSeedItem("entity.purchaserequestline.requestunit", "ja-JP", "申请单位_jp", "申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaserequestline.requestunit
            new CultureLineSeedItem("entity.purchaserequestline.requestunit", "zh-CN", "申请单位", "申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaserequestline.requestunit
            new CultureLineSeedItem("entity.purchaserequestline.requestunit", "zh-HK", "申请单位_hk", "申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.purchaserequestline.requestquantity
            new CultureLineSeedItem("entity.purchaserequestline.requestquantity", "en-US", "申请数量_us", "申请数量（基本单位数量）"),
            // entity.purchaserequestline.requestquantity
            new CultureLineSeedItem("entity.purchaserequestline.requestquantity", "ja-JP", "申请数量_jp", "申请数量（基本单位数量）"),
            // entity.purchaserequestline.requestquantity
            new CultureLineSeedItem("entity.purchaserequestline.requestquantity", "zh-CN", "申请数量", "申请数量（基本单位数量）"),
            // entity.purchaserequestline.requestquantity
            new CultureLineSeedItem("entity.purchaserequestline.requestquantity", "zh-HK", "申请数量_hk", "申请数量（基本单位数量）"),

            // entity.purchaserequestline.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseinquirycode", "en-US", "来源采购询价编码_us", "来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）"),
            // entity.purchaserequestline.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseinquirycode", "ja-JP", "来源采购询价编码_jp", "来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）"),
            // entity.purchaserequestline.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseinquirycode", "zh-CN", "来源采购询价编码", "来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）"),
            // entity.purchaserequestline.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseinquirycode", "zh-HK", "来源采购询价编码_hk", "来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）"),

            // entity.purchaserequestline.purchaseinquirylinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseinquirylinenumber", "en-US", "来源采购询价行号_us", "来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）"),
            // entity.purchaserequestline.purchaseinquirylinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseinquirylinenumber", "ja-JP", "来源采购询价行号_jp", "来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）"),
            // entity.purchaserequestline.purchaseinquirylinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseinquirylinenumber", "zh-CN", "来源采购询价行号", "来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）"),
            // entity.purchaserequestline.purchaseinquirylinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseinquirylinenumber", "zh-HK", "来源采购询价行号_hk", "来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）"),

            // entity.purchaserequestline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseconditioncode", "en-US", "来源采购条件编码_us", "来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）"),
            // entity.purchaserequestline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseconditioncode", "ja-JP", "来源采购条件编码_jp", "来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）"),
            // entity.purchaserequestline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseconditioncode", "zh-CN", "来源采购条件编码", "来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）"),
            // entity.purchaserequestline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseconditioncode", "zh-HK", "来源采购条件编码_hk", "来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）"),

            // entity.purchaserequestline.purchaseconditionlinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseconditionlinenumber", "en-US", "来源采购条件行号_us", "来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）"),
            // entity.purchaserequestline.purchaseconditionlinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseconditionlinenumber", "ja-JP", "来源采购条件行号_jp", "来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）"),
            // entity.purchaserequestline.purchaseconditionlinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseconditionlinenumber", "zh-CN", "来源采购条件行号", "来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）"),
            // entity.purchaserequestline.purchaseconditionlinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseconditionlinenumber", "zh-HK", "来源采购条件行号_hk", "来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）"),

            // entity.purchaserequestline.purchaseplancode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseplancode", "en-US", "来源采购计划编码_us", "来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）"),
            // entity.purchaserequestline.purchaseplancode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseplancode", "ja-JP", "来源采购计划编码_jp", "来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）"),
            // entity.purchaserequestline.purchaseplancode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseplancode", "zh-CN", "来源采购计划编码", "来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）"),
            // entity.purchaserequestline.purchaseplancode
            new CultureLineSeedItem("entity.purchaserequestline.purchaseplancode", "zh-HK", "来源采购计划编码_hk", "来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）"),

            // entity.purchaserequestline.purchaseplanlinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseplanlinenumber", "en-US", "来源采购计划行号_us", "来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）"),
            // entity.purchaserequestline.purchaseplanlinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseplanlinenumber", "ja-JP", "来源采购计划行号_jp", "来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）"),
            // entity.purchaserequestline.purchaseplanlinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseplanlinenumber", "zh-CN", "来源采购计划行号", "来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）"),
            // entity.purchaserequestline.purchaseplanlinenumber
            new CultureLineSeedItem("entity.purchaserequestline.purchaseplanlinenumber", "zh-HK", "来源采购计划行号_hk", "来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）"),

            // entity.purchaserequestline.convertedquantity
            new CultureLineSeedItem("entity.purchaserequestline.convertedquantity", "en-US", "已转订单数量_us", "已转订单数量（基本单位数量）"),
            // entity.purchaserequestline.convertedquantity
            new CultureLineSeedItem("entity.purchaserequestline.convertedquantity", "ja-JP", "已转订单数量_jp", "已转订单数量（基本单位数量）"),
            // entity.purchaserequestline.convertedquantity
            new CultureLineSeedItem("entity.purchaserequestline.convertedquantity", "zh-CN", "已转订单数量", "已转订单数量（基本单位数量）"),
            // entity.purchaserequestline.convertedquantity
            new CultureLineSeedItem("entity.purchaserequestline.convertedquantity", "zh-HK", "已转订单数量_hk", "已转订单数量（基本单位数量）"),

            // entity.purchaserequestline.purchaseperunit
            new CultureLineSeedItem("entity.purchaserequestline.purchaseperunit", "en-US", "价格单位_us", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),
            // entity.purchaserequestline.purchaseperunit
            new CultureLineSeedItem("entity.purchaserequestline.purchaseperunit", "ja-JP", "价格单位_jp", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),
            // entity.purchaserequestline.purchaseperunit
            new CultureLineSeedItem("entity.purchaserequestline.purchaseperunit", "zh-CN", "价格单位", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),
            // entity.purchaserequestline.purchaseperunit
            new CultureLineSeedItem("entity.purchaserequestline.purchaseperunit", "zh-HK", "价格单位_hk", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),

            // entity.purchaserequestline.purchaserequestunitprice
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestunitprice", "en-US", "请购单价_us", "请购单价"),
            // entity.purchaserequestline.purchaserequestunitprice
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestunitprice", "ja-JP", "请购单价_jp", "请购单价"),
            // entity.purchaserequestline.purchaserequestunitprice
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestunitprice", "zh-CN", "请购单价", "请购单价"),
            // entity.purchaserequestline.purchaserequestunitprice
            new CultureLineSeedItem("entity.purchaserequestline.purchaserequestunitprice", "zh-HK", "请购单价_hk", "请购单价"),

            // entity.purchaserequestline.taxcode
            new CultureLineSeedItem("entity.purchaserequestline.taxcode", "en-US", "税码_us", "税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaserequestline.taxcode
            new CultureLineSeedItem("entity.purchaserequestline.taxcode", "ja-JP", "税码_jp", "税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaserequestline.taxcode
            new CultureLineSeedItem("entity.purchaserequestline.taxcode", "zh-CN", "税码", "税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaserequestline.taxcode
            new CultureLineSeedItem("entity.purchaserequestline.taxcode", "zh-HK", "税码_hk", "税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.purchaserequestline.taxincludedamount
            new CultureLineSeedItem("entity.purchaserequestline.taxincludedamount", "en-US", "含税金额_us", "含税金额"),
            // entity.purchaserequestline.taxincludedamount
            new CultureLineSeedItem("entity.purchaserequestline.taxincludedamount", "ja-JP", "含税金额_jp", "含税金额"),
            // entity.purchaserequestline.taxincludedamount
            new CultureLineSeedItem("entity.purchaserequestline.taxincludedamount", "zh-CN", "含税金额", "含税金额"),
            // entity.purchaserequestline.taxincludedamount
            new CultureLineSeedItem("entity.purchaserequestline.taxincludedamount", "zh-HK", "含税金额_hk", "含税金额"),

            // entity.purchaserequestline.untaxedamount
            new CultureLineSeedItem("entity.purchaserequestline.untaxedamount", "en-US", "未税金额_us", "未税金额"),
            // entity.purchaserequestline.untaxedamount
            new CultureLineSeedItem("entity.purchaserequestline.untaxedamount", "ja-JP", "未税金额_jp", "未税金额"),
            // entity.purchaserequestline.untaxedamount
            new CultureLineSeedItem("entity.purchaserequestline.untaxedamount", "zh-CN", "未税金额", "未税金额"),
            // entity.purchaserequestline.untaxedamount
            new CultureLineSeedItem("entity.purchaserequestline.untaxedamount", "zh-HK", "未税金额_hk", "未税金额"),

            // entity.purchaserequestline.taxamount
            new CultureLineSeedItem("entity.purchaserequestline.taxamount", "en-US", "税费_us", "税费"),
            // entity.purchaserequestline.taxamount
            new CultureLineSeedItem("entity.purchaserequestline.taxamount", "ja-JP", "税费_jp", "税费"),
            // entity.purchaserequestline.taxamount
            new CultureLineSeedItem("entity.purchaserequestline.taxamount", "zh-CN", "税费", "税费"),
            // entity.purchaserequestline.taxamount
            new CultureLineSeedItem("entity.purchaserequestline.taxamount", "zh-HK", "税费_hk", "税费"),

            // entity.purchaserequestline.requestamount
            new CultureLineSeedItem("entity.purchaserequestline.requestamount", "en-US", "请购金额_us", "请购金额"),
            // entity.purchaserequestline.requestamount
            new CultureLineSeedItem("entity.purchaserequestline.requestamount", "ja-JP", "请购金额_jp", "请购金额"),
            // entity.purchaserequestline.requestamount
            new CultureLineSeedItem("entity.purchaserequestline.requestamount", "zh-CN", "请购金额", "请购金额"),
            // entity.purchaserequestline.requestamount
            new CultureLineSeedItem("entity.purchaserequestline.requestamount", "zh-HK", "请购金额_hk", "请购金额"),

            // entity.purchaserequestline.pricingdate
            new CultureLineSeedItem("entity.purchaserequestline.pricingdate", "en-US", "价格日期_us", "价格日期"),
            // entity.purchaserequestline.pricingdate
            new CultureLineSeedItem("entity.purchaserequestline.pricingdate", "ja-JP", "价格日期_jp", "价格日期"),
            // entity.purchaserequestline.pricingdate
            new CultureLineSeedItem("entity.purchaserequestline.pricingdate", "zh-CN", "价格日期", "价格日期"),
            // entity.purchaserequestline.pricingdate
            new CultureLineSeedItem("entity.purchaserequestline.pricingdate", "zh-HK", "价格日期_hk", "价格日期"),

            // entity.purchaserequestline.grossweight
            new CultureLineSeedItem("entity.purchaserequestline.grossweight", "en-US", "毛重_us", "毛重"),
            // entity.purchaserequestline.grossweight
            new CultureLineSeedItem("entity.purchaserequestline.grossweight", "ja-JP", "毛重_jp", "毛重"),
            // entity.purchaserequestline.grossweight
            new CultureLineSeedItem("entity.purchaserequestline.grossweight", "zh-CN", "毛重", "毛重"),
            // entity.purchaserequestline.grossweight
            new CultureLineSeedItem("entity.purchaserequestline.grossweight", "zh-HK", "毛重_hk", "毛重"),

            // entity.purchaserequestline.netweight
            new CultureLineSeedItem("entity.purchaserequestline.netweight", "en-US", "净重_us", "净重"),
            // entity.purchaserequestline.netweight
            new CultureLineSeedItem("entity.purchaserequestline.netweight", "ja-JP", "净重_jp", "净重"),
            // entity.purchaserequestline.netweight
            new CultureLineSeedItem("entity.purchaserequestline.netweight", "zh-CN", "净重", "净重"),
            // entity.purchaserequestline.netweight
            new CultureLineSeedItem("entity.purchaserequestline.netweight", "zh-HK", "净重_hk", "净重"),

            // entity.purchaserequestline.weightunit
            new CultureLineSeedItem("entity.purchaserequestline.weightunit", "en-US", "重量单位_us", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.purchaserequestline.weightunit
            new CultureLineSeedItem("entity.purchaserequestline.weightunit", "ja-JP", "重量单位_jp", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.purchaserequestline.weightunit
            new CultureLineSeedItem("entity.purchaserequestline.weightunit", "zh-CN", "重量单位", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.purchaserequestline.weightunit
            new CultureLineSeedItem("entity.purchaserequestline.weightunit", "zh-HK", "重量单位_hk", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),

            // entity.purchaserequestline.volume
            new CultureLineSeedItem("entity.purchaserequestline.volume", "en-US", "体积_us", "体积"),
            // entity.purchaserequestline.volume
            new CultureLineSeedItem("entity.purchaserequestline.volume", "ja-JP", "体积_jp", "体积"),
            // entity.purchaserequestline.volume
            new CultureLineSeedItem("entity.purchaserequestline.volume", "zh-CN", "体积", "体积"),
            // entity.purchaserequestline.volume
            new CultureLineSeedItem("entity.purchaserequestline.volume", "zh-HK", "体积_hk", "体积"),

            // entity.purchaserequestline.volumeunit
            new CultureLineSeedItem("entity.purchaserequestline.volumeunit", "en-US", "体积单位_us", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.purchaserequestline.volumeunit
            new CultureLineSeedItem("entity.purchaserequestline.volumeunit", "ja-JP", "体积单位_jp", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.purchaserequestline.volumeunit
            new CultureLineSeedItem("entity.purchaserequestline.volumeunit", "zh-CN", "体积单位", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.purchaserequestline.volumeunit
            new CultureLineSeedItem("entity.purchaserequestline.volumeunit", "zh-HK", "体积单位_hk", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),

            // entity.purchaserequestline.profitcentercode
            new CultureLineSeedItem("entity.purchaserequestline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.purchaserequestline.profitcentercode
            new CultureLineSeedItem("entity.purchaserequestline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.purchaserequestline.profitcentercode
            new CultureLineSeedItem("entity.purchaserequestline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.purchaserequestline.profitcentercode
            new CultureLineSeedItem("entity.purchaserequestline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),

            // entity.purchaserequestline.isobsolete
            new CultureLineSeedItem("entity.purchaserequestline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaserequestline.isobsolete
            new CultureLineSeedItem("entity.purchaserequestline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaserequestline.isobsolete
            new CultureLineSeedItem("entity.purchaserequestline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaserequestline.isobsolete
            new CultureLineSeedItem("entity.purchaserequestline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
