// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseOrderLineI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseOrderLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPurchaseOrderLine 实体国际化翻译种子（键前缀 entity.purchaseorderline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseOrderLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseOrderLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseorderline 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseOrderLineTranslations())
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

        TaktLogger.Information("TaktPurchaseOrderLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseOrderLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseorderline._self / entity.purchaseorderline.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseOrderLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseorderline._self
            new CultureLineSeedItem("entity.purchaseorderline._self", "en-US", "Purchase Order Line Information_us", "实体名称"),
            // entity.purchaseorderline._self
            new CultureLineSeedItem("entity.purchaseorderline._self", "ja-JP", "Takt采购订单明细信息_jp", "实体名称"),
            // entity.purchaseorderline._self
            new CultureLineSeedItem("entity.purchaseorderline._self", "zh-CN", "Takt采购订单明细信息", "实体名称"),
            // entity.purchaseorderline._self
            new CultureLineSeedItem("entity.purchaseorderline._self", "zh-HK", "Takt采购订单明细信息_hk", "实体名称"),

            // entity.purchaseorderline.purchaseorderheaderid
            new CultureLineSeedItem("entity.purchaseorderline.purchaseorderheaderid", "en-US", "采购订单ID_us", "采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）"),
            // entity.purchaseorderline.purchaseorderheaderid
            new CultureLineSeedItem("entity.purchaseorderline.purchaseorderheaderid", "ja-JP", "采购订单ID_jp", "采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）"),
            // entity.purchaseorderline.purchaseorderheaderid
            new CultureLineSeedItem("entity.purchaseorderline.purchaseorderheaderid", "zh-CN", "采购订单ID", "采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）"),
            // entity.purchaseorderline.purchaseorderheaderid
            new CultureLineSeedItem("entity.purchaseorderline.purchaseorderheaderid", "zh-HK", "采购订单ID_hk", "采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）"),

            // entity.purchaseorderline.purchaseordercode
            new CultureLineSeedItem("entity.purchaseorderline.purchaseordercode", "en-US", "采购订单编码_us", "采购订单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseorderline.purchaseordercode
            new CultureLineSeedItem("entity.purchaseorderline.purchaseordercode", "ja-JP", "采购订单编码_jp", "采购订单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseorderline.purchaseordercode
            new CultureLineSeedItem("entity.purchaseorderline.purchaseordercode", "zh-CN", "采购订单编码", "采购订单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseorderline.purchaseordercode
            new CultureLineSeedItem("entity.purchaseorderline.purchaseordercode", "zh-HK", "采购订单编码_hk", "采购订单编码（冗余：按对应 Id 取主数据名称联动）"),


            // entity.purchaseorderline.purchaserequestheaderid
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestheaderid", "en-US", "来源采购申请ID_us", "来源采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）"),
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestheaderid", "ja-JP", "来源采购申请ID_jp", "来源采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）"),
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestheaderid", "zh-CN", "来源采购申请ID", "来源采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）"),
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestheaderid", "zh-HK", "来源采购申请ID_hk", "来源采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）"),
            // entity.purchaseorderline.purchaserequestcode
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestcode", "en-US", "来源采购申请编码_us", "来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）"),
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestcode", "ja-JP", "来源采购申请编码_jp", "来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）"),
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestcode", "zh-CN", "来源采购申请编码", "来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）"),
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestcode", "zh-HK", "来源采购申请编码_hk", "来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）"),
            // entity.purchaseorderline.requiredarrivaldate
            new CultureLineSeedItem("entity.purchaseorderline.requiredarrivaldate", "en-US", "要求到货日期_us", "要求到货日期"),
            new CultureLineSeedItem("entity.purchaseorderline.requiredarrivaldate", "ja-JP", "要求到货日期_jp", "要求到货日期"),
            new CultureLineSeedItem("entity.purchaseorderline.requiredarrivaldate", "zh-CN", "要求到货日期", "要求到货日期"),
            new CultureLineSeedItem("entity.purchaseorderline.requiredarrivaldate", "zh-HK", "要求到货日期_hk", "要求到货日期"),
            // entity.purchaseorderline.actualarrivaldate
            new CultureLineSeedItem("entity.purchaseorderline.actualarrivaldate", "en-US", "实际到货日期_us", "实际到货日期"),
            new CultureLineSeedItem("entity.purchaseorderline.actualarrivaldate", "ja-JP", "实际到货日期_jp", "实际到货日期"),
            new CultureLineSeedItem("entity.purchaseorderline.actualarrivaldate", "zh-CN", "实际到货日期", "实际到货日期"),
            new CultureLineSeedItem("entity.purchaseorderline.actualarrivaldate", "zh-HK", "实际到货日期_hk", "实际到货日期"),
            // entity.purchaseorderline.planneddeliverytime
            new CultureLineSeedItem("entity.purchaseorderline.planneddeliverytime", "en-US", "计划交货时间_us", "计划交货时间（天数，整数；默认 30）"),
            new CultureLineSeedItem("entity.purchaseorderline.planneddeliverytime", "ja-JP", "计划交货时间_jp", "计划交货时间（天数，整数；默认 30）"),
            new CultureLineSeedItem("entity.purchaseorderline.planneddeliverytime", "zh-CN", "计划交货时间", "计划交货时间（天数，整数；默认 30）"),
            new CultureLineSeedItem("entity.purchaseorderline.planneddeliverytime", "zh-HK", "计划交货时间_hk", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaseorderline.minorderquantity
            new CultureLineSeedItem("entity.purchaseorderline.minorderquantity", "en-US", "最小起订量_us", "最小起订量（基本单位数量）"),
            new CultureLineSeedItem("entity.purchaseorderline.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（基本单位数量）"),
            new CultureLineSeedItem("entity.purchaseorderline.minorderquantity", "zh-CN", "最小起订量", "最小起订量（基本单位数量）"),
            new CultureLineSeedItem("entity.purchaseorderline.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（基本单位数量）"),
            // entity.purchaseorderline.receivedamount
            new CultureLineSeedItem("entity.purchaseorderline.receivedamount", "en-US", "已入库金额_us", "已入库金额（精确到分）"),
            new CultureLineSeedItem("entity.purchaseorderline.receivedamount", "ja-JP", "已入库金额_jp", "已入库金额（精确到分）"),
            new CultureLineSeedItem("entity.purchaseorderline.receivedamount", "zh-CN", "已入库金额", "已入库金额（精确到分）"),
            new CultureLineSeedItem("entity.purchaseorderline.receivedamount", "zh-HK", "已入库金额_hk", "已入库金额（精确到分）"),
            // entity.purchaseorderline.paidamount
            new CultureLineSeedItem("entity.purchaseorderline.paidamount", "en-US", "已付款金额_us", "已付款金额（精确到分）"),
            new CultureLineSeedItem("entity.purchaseorderline.paidamount", "ja-JP", "已付款金额_jp", "已付款金额（精确到分）"),
            new CultureLineSeedItem("entity.purchaseorderline.paidamount", "zh-CN", "已付款金额", "已付款金额（精确到分）"),
            new CultureLineSeedItem("entity.purchaseorderline.paidamount", "zh-HK", "已付款金额_hk", "已付款金额（精确到分）"),

            // entity.purchaseorderline.linenumber
            new CultureLineSeedItem("entity.purchaseorderline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.purchaseorderline.linenumber
            new CultureLineSeedItem("entity.purchaseorderline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.purchaseorderline.linenumber
            new CultureLineSeedItem("entity.purchaseorderline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.purchaseorderline.linenumber
            new CultureLineSeedItem("entity.purchaseorderline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.purchaseorderline.requestcode
            new CultureLineSeedItem("entity.purchaseorderline.requestcode", "ja-JP", "来源请购编码_jp", "来源请购编码"),
            // entity.purchaseorderline.requestcode
            new CultureLineSeedItem("entity.purchaseorderline.requestcode", "zh-HK", "来源请购编码_hk", "来源请购编码"),

            // entity.purchaseorderline.purchaserequestlinenumber
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestlinenumber", "en-US", "来源采购申请行号_us", "来源采购申请行号"),
            // entity.purchaseorderline.purchaserequestlinenumber
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestlinenumber", "ja-JP", "来源采购申请行号_jp", "来源采购申请行号"),
            // entity.purchaseorderline.purchaserequestlinenumber
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestlinenumber", "zh-CN", "来源采购申请行号", "来源采购申请行号"),
            // entity.purchaseorderline.purchaserequestlinenumber
            new CultureLineSeedItem("entity.purchaseorderline.purchaserequestlinenumber", "zh-HK", "来源采购申请行号_hk", "来源采购申请行号"),

            // entity.purchaseorderline.materialcode
            new CultureLineSeedItem("entity.purchaseorderline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseorderline.materialcode
            new CultureLineSeedItem("entity.purchaseorderline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseorderline.materialcode
            new CultureLineSeedItem("entity.purchaseorderline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseorderline.materialcode
            new CultureLineSeedItem("entity.purchaseorderline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.purchaseorderline.materialdescription
            new CultureLineSeedItem("entity.purchaseorderline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseorderline.materialdescription
            new CultureLineSeedItem("entity.purchaseorderline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseorderline.materialdescription
            new CultureLineSeedItem("entity.purchaseorderline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseorderline.materialdescription
            new CultureLineSeedItem("entity.purchaseorderline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.purchaseorderline.materialspecification
            new CultureLineSeedItem("entity.purchaseorderline.materialspecification", "en-US", "物料规格_us", "物料规格（回填：随物料）"),
            // entity.purchaseorderline.materialspecification
            new CultureLineSeedItem("entity.purchaseorderline.materialspecification", "ja-JP", "物料规格_jp", "物料规格（回填：随物料）"),
            // entity.purchaseorderline.materialspecification
            new CultureLineSeedItem("entity.purchaseorderline.materialspecification", "zh-CN", "物料规格", "物料规格（回填：随物料）"),
            // entity.purchaseorderline.materialspecification
            new CultureLineSeedItem("entity.purchaseorderline.materialspecification", "zh-HK", "物料规格_hk", "物料规格（回填：随物料）"),

            // entity.purchaseorderline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseorderline.purchaseconditioncode", "en-US", "采购条件编码_us", "采购条件编码"),
            // entity.purchaseorderline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseorderline.purchaseconditioncode", "ja-JP", "采购条件编码_jp", "采购条件编码"),
            // entity.purchaseorderline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseorderline.purchaseconditioncode", "zh-CN", "采购条件编码", "采购条件编码"),
            // entity.purchaseorderline.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseorderline.purchaseconditioncode", "zh-HK", "采购条件编码_hk", "采购条件编码"),

            // entity.purchaseorderline.purchaseconditionlinenumber
            new CultureLineSeedItem("entity.purchaseorderline.purchaseconditionlinenumber", "en-US", "采购条件行号_us", "采购条件行号"),
            // entity.purchaseorderline.purchaseconditionlinenumber
            new CultureLineSeedItem("entity.purchaseorderline.purchaseconditionlinenumber", "ja-JP", "采购条件行号_jp", "采购条件行号"),
            // entity.purchaseorderline.purchaseconditionlinenumber
            new CultureLineSeedItem("entity.purchaseorderline.purchaseconditionlinenumber", "zh-CN", "采购条件行号", "采购条件行号"),
            // entity.purchaseorderline.purchaseconditionlinenumber
            new CultureLineSeedItem("entity.purchaseorderline.purchaseconditionlinenumber", "zh-HK", "采购条件行号_hk", "采购条件行号"),

            // entity.purchaseorderline.suppliermaterialcode
            new CultureLineSeedItem("entity.purchaseorderline.suppliermaterialcode", "en-US", "供应商物料编码_us", "供应商物料编码"),
            // entity.purchaseorderline.suppliermaterialcode
            new CultureLineSeedItem("entity.purchaseorderline.suppliermaterialcode", "ja-JP", "供应商物料编码_jp", "供应商物料编码"),
            // entity.purchaseorderline.suppliermaterialcode
            new CultureLineSeedItem("entity.purchaseorderline.suppliermaterialcode", "zh-CN", "供应商物料编码", "供应商物料编码"),
            // entity.purchaseorderline.suppliermaterialcode
            new CultureLineSeedItem("entity.purchaseorderline.suppliermaterialcode", "zh-HK", "供应商物料编码_hk", "供应商物料编码"),

            // entity.purchaseorderline.purchaseunit
            new CultureLineSeedItem("entity.purchaseorderline.purchaseunit", "en-US", "采购单位_us", "采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseorderline.purchaseunit
            new CultureLineSeedItem("entity.purchaseorderline.purchaseunit", "ja-JP", "采购单位_jp", "采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseorderline.purchaseunit
            new CultureLineSeedItem("entity.purchaseorderline.purchaseunit", "zh-CN", "采购单位", "采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseorderline.purchaseunit
            new CultureLineSeedItem("entity.purchaseorderline.purchaseunit", "zh-HK", "采购单位_hk", "采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.purchaseorderline.orderquantity
            new CultureLineSeedItem("entity.purchaseorderline.orderquantity", "en-US", "订购数量_us", "订购数量（基本单位数量）"),
            // entity.purchaseorderline.orderquantity
            new CultureLineSeedItem("entity.purchaseorderline.orderquantity", "ja-JP", "订购数量_jp", "订购数量（基本单位数量）"),
            // entity.purchaseorderline.orderquantity
            new CultureLineSeedItem("entity.purchaseorderline.orderquantity", "zh-CN", "订购数量", "订购数量（基本单位数量）"),
            // entity.purchaseorderline.orderquantity
            new CultureLineSeedItem("entity.purchaseorderline.orderquantity", "zh-HK", "订购数量_hk", "订购数量（基本单位数量）"),

            // entity.purchaseorderline.pricingconditioncode
            new CultureLineSeedItem("entity.purchaseorderline.pricingconditioncode", "en-US", "定价条件编码_us", "定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）"),
            new CultureLineSeedItem("entity.purchaseorderline.pricingconditioncode", "ja-JP", "定价条件编码_jp", "定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）"),
            new CultureLineSeedItem("entity.purchaseorderline.pricingconditioncode", "zh-CN", "定价条件编码", "定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）"),
            new CultureLineSeedItem("entity.purchaseorderline.pricingconditioncode", "zh-HK", "定价条件编码_hk", "定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）"),

            // entity.purchaseorderline.pricingconditionlinenumber
            new CultureLineSeedItem("entity.purchaseorderline.pricingconditionlinenumber", "en-US", "定价条件行号_us", "定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）"),
            new CultureLineSeedItem("entity.purchaseorderline.pricingconditionlinenumber", "ja-JP", "定价条件行号_jp", "定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）"),
            new CultureLineSeedItem("entity.purchaseorderline.pricingconditionlinenumber", "zh-CN", "定价条件行号", "定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）"),
            new CultureLineSeedItem("entity.purchaseorderline.pricingconditionlinenumber", "zh-HK", "定价条件行号_hk", "定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）"),

            // entity.purchaseorderline.receivedquantity
            new CultureLineSeedItem("entity.purchaseorderline.receivedquantity", "en-US", "已入库数量_us", "已入库数量（基本单位数量）"),
            // entity.purchaseorderline.receivedquantity
            new CultureLineSeedItem("entity.purchaseorderline.receivedquantity", "ja-JP", "已入库数量_jp", "已入库数量（基本单位数量）"),
            // entity.purchaseorderline.receivedquantity
            new CultureLineSeedItem("entity.purchaseorderline.receivedquantity", "zh-CN", "已入库数量", "已入库数量（基本单位数量）"),
            // entity.purchaseorderline.receivedquantity
            new CultureLineSeedItem("entity.purchaseorderline.receivedquantity", "zh-HK", "已入库数量_hk", "已入库数量（基本单位数量）"),

            // entity.purchaseorderline.purchaseperunit
            new CultureLineSeedItem("entity.purchaseorderline.purchaseperunit", "en-US", "价格单位_us", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),
            // entity.purchaseorderline.purchaseperunit
            new CultureLineSeedItem("entity.purchaseorderline.purchaseperunit", "ja-JP", "价格单位_jp", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),
            // entity.purchaseorderline.purchaseperunit
            new CultureLineSeedItem("entity.purchaseorderline.purchaseperunit", "zh-CN", "价格单位", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),
            // entity.purchaseorderline.purchaseperunit
            new CultureLineSeedItem("entity.purchaseorderline.purchaseperunit", "zh-HK", "价格单位_hk", "价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）"),

            // entity.purchaseorderline.purchaseunitprice
            new CultureLineSeedItem("entity.purchaseorderline.purchaseunitprice", "en-US", "采购单价_us", "采购单价"),
            // entity.purchaseorderline.purchaseunitprice
            new CultureLineSeedItem("entity.purchaseorderline.purchaseunitprice", "ja-JP", "采购单价_jp", "采购单价"),
            // entity.purchaseorderline.purchaseunitprice
            new CultureLineSeedItem("entity.purchaseorderline.purchaseunitprice", "zh-CN", "采购单价", "采购单价"),
            // entity.purchaseorderline.purchaseunitprice
            new CultureLineSeedItem("entity.purchaseorderline.purchaseunitprice", "zh-HK", "采购单价_hk", "采购单价"),

            // entity.purchaseorderline.discountrate
            new CultureLineSeedItem("entity.purchaseorderline.discountrate", "en-US", "折扣率_us", "折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）"),
            // entity.purchaseorderline.discountrate
            new CultureLineSeedItem("entity.purchaseorderline.discountrate", "ja-JP", "折扣率_jp", "折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）"),
            // entity.purchaseorderline.discountrate
            new CultureLineSeedItem("entity.purchaseorderline.discountrate", "zh-CN", "折扣率", "折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）"),
            // entity.purchaseorderline.discountrate
            new CultureLineSeedItem("entity.purchaseorderline.discountrate", "zh-HK", "折扣率_hk", "折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）"),

            // entity.purchaseorderline.discountamount
            new CultureLineSeedItem("entity.purchaseorderline.discountamount", "en-US", "折扣金额_us", "折扣金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderline.discountamount
            new CultureLineSeedItem("entity.purchaseorderline.discountamount", "ja-JP", "折扣金额_jp", "折扣金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderline.discountamount
            new CultureLineSeedItem("entity.purchaseorderline.discountamount", "zh-CN", "折扣金额", "折扣金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderline.discountamount
            new CultureLineSeedItem("entity.purchaseorderline.discountamount", "zh-HK", "折扣金额_hk", "折扣金额（精确到分，存储为整数，单位为分）"),

            // entity.purchaseorderline.taxcode
            new CultureLineSeedItem("entity.purchaseorderline.taxcode", "en-US", "税码_us", "税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseorderline.taxcode
            new CultureLineSeedItem("entity.purchaseorderline.taxcode", "ja-JP", "税码_jp", "税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseorderline.taxcode
            new CultureLineSeedItem("entity.purchaseorderline.taxcode", "zh-CN", "税码", "税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseorderline.taxcode
            new CultureLineSeedItem("entity.purchaseorderline.taxcode", "zh-HK", "税码_hk", "税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.purchaseorderline.taxincludedamount
            new CultureLineSeedItem("entity.purchaseorderline.taxincludedamount", "en-US", "含税金额_us", "含税金额"),
            // entity.purchaseorderline.taxincludedamount
            new CultureLineSeedItem("entity.purchaseorderline.taxincludedamount", "ja-JP", "含税金额_jp", "含税金额"),
            // entity.purchaseorderline.taxincludedamount
            new CultureLineSeedItem("entity.purchaseorderline.taxincludedamount", "zh-CN", "含税金额", "含税金额"),
            // entity.purchaseorderline.taxincludedamount
            new CultureLineSeedItem("entity.purchaseorderline.taxincludedamount", "zh-HK", "含税金额_hk", "含税金额"),

            // entity.purchaseorderline.untaxedamount
            new CultureLineSeedItem("entity.purchaseorderline.untaxedamount", "en-US", "未税金额_us", "未税金额"),
            // entity.purchaseorderline.untaxedamount
            new CultureLineSeedItem("entity.purchaseorderline.untaxedamount", "ja-JP", "未税金额_jp", "未税金额"),
            // entity.purchaseorderline.untaxedamount
            new CultureLineSeedItem("entity.purchaseorderline.untaxedamount", "zh-CN", "未税金额", "未税金额"),
            // entity.purchaseorderline.untaxedamount
            new CultureLineSeedItem("entity.purchaseorderline.untaxedamount", "zh-HK", "未税金额_hk", "未税金额"),

            // entity.purchaseorderline.taxamount
            new CultureLineSeedItem("entity.purchaseorderline.taxamount", "en-US", "税费_us", "税费"),
            // entity.purchaseorderline.taxamount
            new CultureLineSeedItem("entity.purchaseorderline.taxamount", "ja-JP", "税费_jp", "税费"),
            // entity.purchaseorderline.taxamount
            new CultureLineSeedItem("entity.purchaseorderline.taxamount", "zh-CN", "税费", "税费"),
            // entity.purchaseorderline.taxamount
            new CultureLineSeedItem("entity.purchaseorderline.taxamount", "zh-HK", "税费_hk", "税费"),

            // entity.purchaseorderline.purchaseamount
            new CultureLineSeedItem("entity.purchaseorderline.purchaseamount", "en-US", "采购金额_us", "采购金额"),
            // entity.purchaseorderline.purchaseamount
            new CultureLineSeedItem("entity.purchaseorderline.purchaseamount", "ja-JP", "采购金额_jp", "采购金额"),
            // entity.purchaseorderline.purchaseamount
            new CultureLineSeedItem("entity.purchaseorderline.purchaseamount", "zh-CN", "采购金额", "采购金额"),
            // entity.purchaseorderline.purchaseamount
            new CultureLineSeedItem("entity.purchaseorderline.purchaseamount", "zh-HK", "采购金额_hk", "采购金额"),

            // entity.purchaseorderline.pricingdate
            new CultureLineSeedItem("entity.purchaseorderline.pricingdate", "en-US", "价格日期_us", "价格日期"),
            // entity.purchaseorderline.pricingdate
            new CultureLineSeedItem("entity.purchaseorderline.pricingdate", "ja-JP", "价格日期_jp", "价格日期"),
            // entity.purchaseorderline.pricingdate
            new CultureLineSeedItem("entity.purchaseorderline.pricingdate", "zh-CN", "价格日期", "价格日期"),
            // entity.purchaseorderline.pricingdate
            new CultureLineSeedItem("entity.purchaseorderline.pricingdate", "zh-HK", "价格日期_hk", "价格日期"),

            // entity.purchaseorderline.grossweight
            new CultureLineSeedItem("entity.purchaseorderline.grossweight", "en-US", "毛重_us", "毛重"),
            // entity.purchaseorderline.grossweight
            new CultureLineSeedItem("entity.purchaseorderline.grossweight", "ja-JP", "毛重_jp", "毛重"),
            // entity.purchaseorderline.grossweight
            new CultureLineSeedItem("entity.purchaseorderline.grossweight", "zh-CN", "毛重", "毛重"),
            // entity.purchaseorderline.grossweight
            new CultureLineSeedItem("entity.purchaseorderline.grossweight", "zh-HK", "毛重_hk", "毛重"),

            // entity.purchaseorderline.netweight
            new CultureLineSeedItem("entity.purchaseorderline.netweight", "en-US", "净重_us", "净重"),
            // entity.purchaseorderline.netweight
            new CultureLineSeedItem("entity.purchaseorderline.netweight", "ja-JP", "净重_jp", "净重"),
            // entity.purchaseorderline.netweight
            new CultureLineSeedItem("entity.purchaseorderline.netweight", "zh-CN", "净重", "净重"),
            // entity.purchaseorderline.netweight
            new CultureLineSeedItem("entity.purchaseorderline.netweight", "zh-HK", "净重_hk", "净重"),

            // entity.purchaseorderline.weightunit
            new CultureLineSeedItem("entity.purchaseorderline.weightunit", "en-US", "重量单位_us", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.purchaseorderline.weightunit
            new CultureLineSeedItem("entity.purchaseorderline.weightunit", "ja-JP", "重量单位_jp", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.purchaseorderline.weightunit
            new CultureLineSeedItem("entity.purchaseorderline.weightunit", "zh-CN", "重量单位", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.purchaseorderline.weightunit
            new CultureLineSeedItem("entity.purchaseorderline.weightunit", "zh-HK", "重量单位_hk", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),

            // entity.purchaseorderline.volume
            new CultureLineSeedItem("entity.purchaseorderline.volume", "en-US", "体积_us", "体积"),
            // entity.purchaseorderline.volume
            new CultureLineSeedItem("entity.purchaseorderline.volume", "ja-JP", "体积_jp", "体积"),
            // entity.purchaseorderline.volume
            new CultureLineSeedItem("entity.purchaseorderline.volume", "zh-CN", "体积", "体积"),
            // entity.purchaseorderline.volume
            new CultureLineSeedItem("entity.purchaseorderline.volume", "zh-HK", "体积_hk", "体积"),

            // entity.purchaseorderline.volumeunit
            new CultureLineSeedItem("entity.purchaseorderline.volumeunit", "en-US", "体积单位_us", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.purchaseorderline.volumeunit
            new CultureLineSeedItem("entity.purchaseorderline.volumeunit", "ja-JP", "体积单位_jp", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.purchaseorderline.volumeunit
            new CultureLineSeedItem("entity.purchaseorderline.volumeunit", "zh-CN", "体积单位", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.purchaseorderline.volumeunit
            new CultureLineSeedItem("entity.purchaseorderline.volumeunit", "zh-HK", "体积单位_hk", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),

            // entity.purchaseorderline.profitcentercode
            new CultureLineSeedItem("entity.purchaseorderline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.purchaseorderline.profitcentercode
            new CultureLineSeedItem("entity.purchaseorderline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.purchaseorderline.profitcentercode
            new CultureLineSeedItem("entity.purchaseorderline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.purchaseorderline.profitcentercode
            new CultureLineSeedItem("entity.purchaseorderline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),

            // entity.purchaseorderline.deliverystatus
            new CultureLineSeedItem("entity.purchaseorderline.deliverystatus", "en-US", "行交货状态_us", "行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）"),
            // entity.purchaseorderline.deliverystatus
            new CultureLineSeedItem("entity.purchaseorderline.deliverystatus", "ja-JP", "行交货状态_jp", "行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）"),
            // entity.purchaseorderline.deliverystatus
            new CultureLineSeedItem("entity.purchaseorderline.deliverystatus", "zh-CN", "行交货状态", "行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）"),
            // entity.purchaseorderline.deliverystatus
            new CultureLineSeedItem("entity.purchaseorderline.deliverystatus", "zh-HK", "行交货状态_hk", "行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）"),

            // entity.purchaseorderline.isobsolete
            new CultureLineSeedItem("entity.purchaseorderline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseorderline.isobsolete
            new CultureLineSeedItem("entity.purchaseorderline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseorderline.isobsolete
            new CultureLineSeedItem("entity.purchaseorderline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseorderline.isobsolete
            new CultureLineSeedItem("entity.purchaseorderline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
