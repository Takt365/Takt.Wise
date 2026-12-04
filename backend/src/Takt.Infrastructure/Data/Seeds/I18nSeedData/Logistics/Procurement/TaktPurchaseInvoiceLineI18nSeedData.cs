// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseInvoiceLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPurchaseInvoiceLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPurchaseInvoiceLine 实体国际化翻译种子（键前缀 entity.purchaseinvoiceline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseInvoiceLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseInvoiceLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseinvoiceline 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseInvoiceLineTranslations())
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

        TaktLogger.Information("TaktPurchaseInvoiceLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseInvoiceLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseinvoiceline._self / entity.purchaseinvoiceline.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseInvoiceLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseinvoiceline._self
            new CultureLineSeedItem("entity.purchaseinvoiceline._self", "en-US", "Purchase Invoice Line Information_us", "实体名称"),
            // entity.purchaseinvoiceline._self
            new CultureLineSeedItem("entity.purchaseinvoiceline._self", "ja-JP", "采购发票明细信息_jp", "实体名称"),
            // entity.purchaseinvoiceline._self
            new CultureLineSeedItem("entity.purchaseinvoiceline._self", "zh-CN", "采购发票明细信息", "实体名称"),
            // entity.purchaseinvoiceline._self
            new CultureLineSeedItem("entity.purchaseinvoiceline._self", "zh-HK", "采购发票明细信息_hk", "实体名称"),

            // entity.purchaseinvoiceline.purchaseinvoiceheaderid
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoiceheaderid", "en-US", "采购发票ID_us", "采购发票ID（选项 TaktPurchaseInvoiceHeaders/options；DictValue=Id）"),
            // entity.purchaseinvoiceline.purchaseinvoiceheaderid
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoiceheaderid", "ja-JP", "采购发票ID_jp", "采购发票ID（选项 TaktPurchaseInvoiceHeaders/options；DictValue=Id）"),
            // entity.purchaseinvoiceline.purchaseinvoiceheaderid
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoiceheaderid", "zh-CN", "采购发票ID", "采购发票ID（选项 TaktPurchaseInvoiceHeaders/options；DictValue=Id）"),
            // entity.purchaseinvoiceline.purchaseinvoiceheaderid
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoiceheaderid", "zh-HK", "采购发票ID_hk", "采购发票ID（选项 TaktPurchaseInvoiceHeaders/options；DictValue=Id）"),

            // entity.purchaseinvoiceline.purchaseinvoicecode
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoicecode", "en-US", "凭证编号_us", "凭证编号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseinvoiceline.purchaseinvoicecode
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoicecode", "ja-JP", "凭证编号_jp", "凭证编号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseinvoiceline.purchaseinvoicecode
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoicecode", "zh-CN", "凭证编号", "凭证编号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseinvoiceline.purchaseinvoicecode
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoicecode", "zh-HK", "凭证编号_hk", "凭证编号（冗余：按对应 Id 取主数据名称联动）"),

            // entity.purchaseinvoiceline.linenumber
            new CultureLineSeedItem("entity.purchaseinvoiceline.linenumber", "en-US", "凭证项目_us", "发票项目（发票行项目；行号步长生成器用 int，固定步长=10）"),
            // entity.purchaseinvoiceline.linenumber
            new CultureLineSeedItem("entity.purchaseinvoiceline.linenumber", "ja-JP", "凭证项目_jp", "发票项目（发票行项目；行号步长生成器用 int，固定步长=10）"),
            // entity.purchaseinvoiceline.linenumber
            new CultureLineSeedItem("entity.purchaseinvoiceline.linenumber", "zh-CN", "凭证项目", "发票项目（发票行项目；行号步长生成器用 int，固定步长=10）"),
            // entity.purchaseinvoiceline.linenumber
            new CultureLineSeedItem("entity.purchaseinvoiceline.linenumber", "zh-HK", "凭证项目_hk", "发票项目（发票行项目；行号步长生成器用 int，固定步长=10）"),

            // entity.purchaseinvoiceline.purchaseordercode
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseordercode", "en-US", "采购凭证_us", "采购凭证（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),
            // entity.purchaseinvoiceline.purchaseordercode
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseordercode", "ja-JP", "采购凭证_jp", "采购凭证（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),
            // entity.purchaseinvoiceline.purchaseordercode
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseordercode", "zh-CN", "采购凭证", "采购凭证（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),
            // entity.purchaseinvoiceline.purchaseordercode
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseordercode", "zh-HK", "采购凭证_hk", "采购凭证（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),

            // entity.purchaseinvoiceline.purchaseorderline
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseorderline", "en-US", "项目_us", "项目（采购凭证项目）"),
            // entity.purchaseinvoiceline.purchaseorderline
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseorderline", "ja-JP", "项目_jp", "项目（采购凭证项目）"),
            // entity.purchaseinvoiceline.purchaseorderline
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseorderline", "zh-CN", "项目", "项目（采购凭证项目）"),
            // entity.purchaseinvoiceline.purchaseorderline
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseorderline", "zh-HK", "项目_hk", "项目（采购凭证项目）"),

            // entity.purchaseinvoiceline.accountassignmentseq
            new CultureLineSeedItem("entity.purchaseinvoiceline.accountassignmentseq", "en-US", "科目分配序号_us", "科目分配序号"),
            // entity.purchaseinvoiceline.accountassignmentseq
            new CultureLineSeedItem("entity.purchaseinvoiceline.accountassignmentseq", "ja-JP", "科目分配序号_jp", "科目分配序号"),
            // entity.purchaseinvoiceline.accountassignmentseq
            new CultureLineSeedItem("entity.purchaseinvoiceline.accountassignmentseq", "zh-CN", "科目分配序号", "科目分配序号"),
            // entity.purchaseinvoiceline.accountassignmentseq
            new CultureLineSeedItem("entity.purchaseinvoiceline.accountassignmentseq", "zh-HK", "科目分配序号_hk", "科目分配序号"),

            // entity.purchaseinvoiceline.materialcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialcode", "en-US", "物料_us", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseinvoiceline.materialcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialcode", "ja-JP", "物料_jp", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseinvoiceline.materialcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialcode", "zh-CN", "物料", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseinvoiceline.materialcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialcode", "zh-HK", "物料_hk", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.purchaseinvoiceline.materialdescription
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseinvoiceline.materialdescription
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseinvoiceline.materialdescription
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseinvoiceline.materialdescription
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.purchaseinvoiceline.valuationarea
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuationarea", "en-US", "评估范围_us", "评估范围"),
            // entity.purchaseinvoiceline.valuationarea
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuationarea", "ja-JP", "评估范围_jp", "评估范围"),
            // entity.purchaseinvoiceline.valuationarea
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuationarea", "zh-CN", "评估范围", "评估范围"),
            // entity.purchaseinvoiceline.valuationarea
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuationarea", "zh-HK", "评估范围_hk", "评估范围"),

            // entity.purchaseinvoiceline.amount
            new CultureLineSeedItem("entity.purchaseinvoiceline.amount", "en-US", "金额_us", "金额"),
            // entity.purchaseinvoiceline.amount
            new CultureLineSeedItem("entity.purchaseinvoiceline.amount", "ja-JP", "金额_jp", "金额"),
            // entity.purchaseinvoiceline.amount
            new CultureLineSeedItem("entity.purchaseinvoiceline.amount", "zh-CN", "金额", "金额"),
            // entity.purchaseinvoiceline.amount
            new CultureLineSeedItem("entity.purchaseinvoiceline.amount", "zh-HK", "金额_hk", "金额"),

            // entity.purchaseinvoiceline.debitcreditindicator
            new CultureLineSeedItem("entity.purchaseinvoiceline.debitcreditindicator", "en-US", "借贷标识_us", "借贷标识"),
            // entity.purchaseinvoiceline.debitcreditindicator
            new CultureLineSeedItem("entity.purchaseinvoiceline.debitcreditindicator", "ja-JP", "借贷标识_jp", "借贷标识"),
            // entity.purchaseinvoiceline.debitcreditindicator
            new CultureLineSeedItem("entity.purchaseinvoiceline.debitcreditindicator", "zh-CN", "借贷标识", "借贷标识"),
            // entity.purchaseinvoiceline.debitcreditindicator
            new CultureLineSeedItem("entity.purchaseinvoiceline.debitcreditindicator", "zh-HK", "借贷标识_hk", "借贷标识"),

            // entity.purchaseinvoiceline.taxcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinvoiceline.taxcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinvoiceline.taxcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinvoiceline.taxcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.purchaseinvoiceline.quantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.quantity", "en-US", "数量_us", "数量"),
            // entity.purchaseinvoiceline.quantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.quantity", "ja-JP", "数量_jp", "数量"),
            // entity.purchaseinvoiceline.quantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.quantity", "zh-CN", "数量", "数量"),
            // entity.purchaseinvoiceline.quantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.quantity", "zh-HK", "数量_hk", "数量"),

            // entity.purchaseinvoiceline.orderunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.orderunit", "en-US", "订单单位_us", "订单单位"),
            // entity.purchaseinvoiceline.orderunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.orderunit", "ja-JP", "订单单位_jp", "订单单位"),
            // entity.purchaseinvoiceline.orderunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.orderunit", "zh-CN", "订单单位", "订单单位"),
            // entity.purchaseinvoiceline.orderunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.orderunit", "zh-HK", "订单单位_hk", "订单单位"),

            // entity.purchaseinvoiceline.popricequantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.popricequantity", "en-US", "订单价格单位数量_us", "订单价格单位数量"),
            // entity.purchaseinvoiceline.popricequantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.popricequantity", "ja-JP", "订单价格单位数量_jp", "订单价格单位数量"),
            // entity.purchaseinvoiceline.popricequantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.popricequantity", "zh-CN", "订单价格单位数量", "订单价格单位数量"),
            // entity.purchaseinvoiceline.popricequantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.popricequantity", "zh-HK", "订单价格单位数量_hk", "订单价格单位数量"),

            // entity.purchaseinvoiceline.popriceunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.popriceunit", "en-US", "订单价格单位_us", "订单价格单位"),
            // entity.purchaseinvoiceline.popriceunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.popriceunit", "ja-JP", "订单价格单位_jp", "订单价格单位"),
            // entity.purchaseinvoiceline.popriceunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.popriceunit", "zh-CN", "订单价格单位", "订单价格单位"),
            // entity.purchaseinvoiceline.popriceunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.popriceunit", "zh-HK", "订单价格单位_hk", "订单价格单位"),

            // entity.purchaseinvoiceline.valuatedstockquantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuatedstockquantity", "en-US", "总库存_us", "总库存"),
            // entity.purchaseinvoiceline.valuatedstockquantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuatedstockquantity", "ja-JP", "总库存_jp", "总库存"),
            // entity.purchaseinvoiceline.valuatedstockquantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuatedstockquantity", "zh-CN", "总库存", "总库存"),
            // entity.purchaseinvoiceline.valuatedstockquantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuatedstockquantity", "zh-HK", "总库存_hk", "总库存"),

            // entity.purchaseinvoiceline.previousperiodstock
            new CultureLineSeedItem("entity.purchaseinvoiceline.previousperiodstock", "en-US", "上一过账期间库存_us", "上一过账期间库存"),
            // entity.purchaseinvoiceline.previousperiodstock
            new CultureLineSeedItem("entity.purchaseinvoiceline.previousperiodstock", "ja-JP", "上一过账期间库存_jp", "上一过账期间库存"),
            // entity.purchaseinvoiceline.previousperiodstock
            new CultureLineSeedItem("entity.purchaseinvoiceline.previousperiodstock", "zh-CN", "上一过账期间库存", "上一过账期间库存"),
            // entity.purchaseinvoiceline.previousperiodstock
            new CultureLineSeedItem("entity.purchaseinvoiceline.previousperiodstock", "zh-HK", "上一过账期间库存_hk", "上一过账期间库存"),

            // entity.purchaseinvoiceline.baseunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.baseunit", "en-US", "基本计量单位_us", "基本计量单位"),
            // entity.purchaseinvoiceline.baseunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.baseunit", "ja-JP", "基本计量单位_jp", "基本计量单位"),
            // entity.purchaseinvoiceline.baseunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.baseunit", "zh-CN", "基本计量单位", "基本计量单位"),
            // entity.purchaseinvoiceline.baseunit
            new CultureLineSeedItem("entity.purchaseinvoiceline.baseunit", "zh-HK", "基本计量单位_hk", "基本计量单位"),

            // entity.purchaseinvoiceline.valuationclass
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuationclass", "en-US", "评估类_us", "评估类"),
            // entity.purchaseinvoiceline.valuationclass
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuationclass", "ja-JP", "评估类_jp", "评估类"),
            // entity.purchaseinvoiceline.valuationclass
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuationclass", "zh-CN", "评估类", "评估类"),
            // entity.purchaseinvoiceline.valuationclass
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuationclass", "zh-HK", "评估类_hk", "评估类"),

            // entity.purchaseinvoiceline.updatepohistoryflag
            new CultureLineSeedItem("entity.purchaseinvoiceline.updatepohistoryflag", "en-US", "标识: 更新采购订单历史_us", "标识: 更新采购订单历史"),
            // entity.purchaseinvoiceline.updatepohistoryflag
            new CultureLineSeedItem("entity.purchaseinvoiceline.updatepohistoryflag", "ja-JP", "标识: 更新采购订单历史_jp", "标识: 更新采购订单历史"),
            // entity.purchaseinvoiceline.updatepohistoryflag
            new CultureLineSeedItem("entity.purchaseinvoiceline.updatepohistoryflag", "zh-CN", "标识: 更新采购订单历史", "标识: 更新采购订单历史"),
            // entity.purchaseinvoiceline.updatepohistoryflag
            new CultureLineSeedItem("entity.purchaseinvoiceline.updatepohistoryflag", "zh-HK", "标识: 更新采购订单历史_hk", "标识: 更新采购订单历史"),

            // entity.purchaseinvoiceline.subsequentdebitcredit
            new CultureLineSeedItem("entity.purchaseinvoiceline.subsequentdebitcredit", "en-US", "后续借/贷_us", "后续借/贷"),
            // entity.purchaseinvoiceline.subsequentdebitcredit
            new CultureLineSeedItem("entity.purchaseinvoiceline.subsequentdebitcredit", "ja-JP", "后续借/贷_jp", "后续借/贷"),
            // entity.purchaseinvoiceline.subsequentdebitcredit
            new CultureLineSeedItem("entity.purchaseinvoiceline.subsequentdebitcredit", "zh-CN", "后续借/贷", "后续借/贷"),
            // entity.purchaseinvoiceline.subsequentdebitcredit
            new CultureLineSeedItem("entity.purchaseinvoiceline.subsequentdebitcredit", "zh-HK", "后续借/贷_hk", "后续借/贷"),

            // entity.purchaseinvoiceline.blockreasonprice
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonprice", "en-US", "价格冻结原因_us", "价格冻结原因"),
            // entity.purchaseinvoiceline.blockreasonprice
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonprice", "ja-JP", "价格冻结原因_jp", "价格冻结原因"),
            // entity.purchaseinvoiceline.blockreasonprice
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonprice", "zh-CN", "价格冻结原因", "价格冻结原因"),
            // entity.purchaseinvoiceline.blockreasonprice
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonprice", "zh-HK", "价格冻结原因_hk", "价格冻结原因"),

            // entity.purchaseinvoiceline.blockreasonquantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonquantity", "en-US", "数量冻结原因_us", "数量冻结原因"),
            // entity.purchaseinvoiceline.blockreasonquantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonquantity", "ja-JP", "数量冻结原因_jp", "数量冻结原因"),
            // entity.purchaseinvoiceline.blockreasonquantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonquantity", "zh-CN", "数量冻结原因", "数量冻结原因"),
            // entity.purchaseinvoiceline.blockreasonquantity
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonquantity", "zh-HK", "数量冻结原因_hk", "数量冻结原因"),

            // entity.purchaseinvoiceline.blockreasonquality
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonquality", "en-US", "质量冻结原因_us", "质量冻结原因"),
            // entity.purchaseinvoiceline.blockreasonquality
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonquality", "ja-JP", "质量冻结原因_jp", "质量冻结原因"),
            // entity.purchaseinvoiceline.blockreasonquality
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonquality", "zh-CN", "质量冻结原因", "质量冻结原因"),
            // entity.purchaseinvoiceline.blockreasonquality
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonquality", "zh-HK", "质量冻结原因_hk", "质量冻结原因"),

            // entity.purchaseinvoiceline.blockreasonenhanced
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonenhanced", "en-US", "增强冻结原因_us", "增强冻结原因"),
            // entity.purchaseinvoiceline.blockreasonenhanced
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonenhanced", "ja-JP", "增强冻结原因_jp", "增强冻结原因"),
            // entity.purchaseinvoiceline.blockreasonenhanced
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonenhanced", "zh-CN", "增强冻结原因", "增强冻结原因"),
            // entity.purchaseinvoiceline.blockreasonenhanced
            new CultureLineSeedItem("entity.purchaseinvoiceline.blockreasonenhanced", "zh-HK", "增强冻结原因_hk", "增强冻结原因"),

            // entity.purchaseinvoiceline.valuestring
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuestring", "en-US", "价值串_us", "价值串"),
            // entity.purchaseinvoiceline.valuestring
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuestring", "ja-JP", "价值串_jp", "价值串"),
            // entity.purchaseinvoiceline.valuestring
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuestring", "zh-CN", "价值串", "价值串"),
            // entity.purchaseinvoiceline.valuestring
            new CultureLineSeedItem("entity.purchaseinvoiceline.valuestring", "zh-HK", "价值串_hk", "价值串"),

            // entity.purchaseinvoiceline.referencecode
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencecode", "en-US", "参照_us", "参照"),
            // entity.purchaseinvoiceline.referencecode
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencecode", "ja-JP", "参照_jp", "参照"),
            // entity.purchaseinvoiceline.referencecode
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencecode", "zh-CN", "参照", "参照"),
            // entity.purchaseinvoiceline.referencecode
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencecode", "zh-HK", "参照_hk", "参照"),

            // entity.purchaseinvoiceline.conditiontype
            new CultureLineSeedItem("entity.purchaseinvoiceline.conditiontype", "en-US", "条件类型_us", "条件类型"),
            // entity.purchaseinvoiceline.conditiontype
            new CultureLineSeedItem("entity.purchaseinvoiceline.conditiontype", "ja-JP", "条件类型_jp", "条件类型"),
            // entity.purchaseinvoiceline.conditiontype
            new CultureLineSeedItem("entity.purchaseinvoiceline.conditiontype", "zh-CN", "条件类型", "条件类型"),
            // entity.purchaseinvoiceline.conditiontype
            new CultureLineSeedItem("entity.purchaseinvoiceline.conditiontype", "zh-HK", "条件类型_hk", "条件类型"),

            // entity.purchaseinvoiceline.totalvaluatedstockvalue
            new CultureLineSeedItem("entity.purchaseinvoiceline.totalvaluatedstockvalue", "en-US", "总价值_us", "总价值"),
            // entity.purchaseinvoiceline.totalvaluatedstockvalue
            new CultureLineSeedItem("entity.purchaseinvoiceline.totalvaluatedstockvalue", "ja-JP", "总价值_jp", "总价值"),
            // entity.purchaseinvoiceline.totalvaluatedstockvalue
            new CultureLineSeedItem("entity.purchaseinvoiceline.totalvaluatedstockvalue", "zh-CN", "总价值", "总价值"),
            // entity.purchaseinvoiceline.totalvaluatedstockvalue
            new CultureLineSeedItem("entity.purchaseinvoiceline.totalvaluatedstockvalue", "zh-HK", "总价值_hk", "总价值"),

            // entity.purchaseinvoiceline.previousperiodvalue
            new CultureLineSeedItem("entity.purchaseinvoiceline.previousperiodvalue", "en-US", "前期总值_us", "前期总值"),
            // entity.purchaseinvoiceline.previousperiodvalue
            new CultureLineSeedItem("entity.purchaseinvoiceline.previousperiodvalue", "ja-JP", "前期总值_jp", "前期总值"),
            // entity.purchaseinvoiceline.previousperiodvalue
            new CultureLineSeedItem("entity.purchaseinvoiceline.previousperiodvalue", "zh-CN", "前期总值", "前期总值"),
            // entity.purchaseinvoiceline.previousperiodvalue
            new CultureLineSeedItem("entity.purchaseinvoiceline.previousperiodvalue", "zh-HK", "前期总值_hk", "前期总值"),

            // entity.purchaseinvoiceline.referencedocumentcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentcode", "en-US", "参考凭证_us", "参考凭证"),
            // entity.purchaseinvoiceline.referencedocumentcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentcode", "ja-JP", "参考凭证_jp", "参考凭证"),
            // entity.purchaseinvoiceline.referencedocumentcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentcode", "zh-CN", "参考凭证", "参考凭证"),
            // entity.purchaseinvoiceline.referencedocumentcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentcode", "zh-HK", "参考凭证_hk", "参考凭证"),

            // entity.purchaseinvoiceline.referencedocumentyear
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentyear", "en-US", "当前期间年_us", "当前期间年"),
            // entity.purchaseinvoiceline.referencedocumentyear
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentyear", "ja-JP", "当前期间年_jp", "当前期间年"),
            // entity.purchaseinvoiceline.referencedocumentyear
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentyear", "zh-CN", "当前期间年", "当前期间年"),
            // entity.purchaseinvoiceline.referencedocumentyear
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentyear", "zh-HK", "当前期间年_hk", "当前期间年"),

            // entity.purchaseinvoiceline.referencedocumentitem
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentitem", "en-US", "参考凭证项目_us", "参考凭证项目"),
            // entity.purchaseinvoiceline.referencedocumentitem
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentitem", "ja-JP", "参考凭证项目_jp", "参考凭证项目"),
            // entity.purchaseinvoiceline.referencedocumentitem
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentitem", "zh-CN", "参考凭证项目", "参考凭证项目"),
            // entity.purchaseinvoiceline.referencedocumentitem
            new CultureLineSeedItem("entity.purchaseinvoiceline.referencedocumentitem", "zh-HK", "参考凭证项目_hk", "参考凭证项目"),

            // entity.purchaseinvoiceline.stockmanagedmaterialcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.stockmanagedmaterialcode", "en-US", "库存物料_us", "库存物料"),
            // entity.purchaseinvoiceline.stockmanagedmaterialcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.stockmanagedmaterialcode", "ja-JP", "库存物料_jp", "库存物料"),
            // entity.purchaseinvoiceline.stockmanagedmaterialcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.stockmanagedmaterialcode", "zh-CN", "库存物料", "库存物料"),
            // entity.purchaseinvoiceline.stockmanagedmaterialcode
            new CultureLineSeedItem("entity.purchaseinvoiceline.stockmanagedmaterialcode", "zh-HK", "库存物料_hk", "库存物料"),

            // entity.purchaseinvoiceline.itemtext
            new CultureLineSeedItem("entity.purchaseinvoiceline.itemtext", "en-US", "文本_us", "文本"),
            // entity.purchaseinvoiceline.itemtext
            new CultureLineSeedItem("entity.purchaseinvoiceline.itemtext", "ja-JP", "文本_jp", "文本"),
            // entity.purchaseinvoiceline.itemtext
            new CultureLineSeedItem("entity.purchaseinvoiceline.itemtext", "zh-CN", "文本", "文本"),
            // entity.purchaseinvoiceline.itemtext
            new CultureLineSeedItem("entity.purchaseinvoiceline.itemtext", "zh-HK", "文本_hk", "文本"),

            // entity.purchaseinvoiceline.materialdocumentline
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialdocumentline", "en-US", "来自到达的发票的存货过帐行_us", "来自到达的发票的存货过帐行"),
            // entity.purchaseinvoiceline.materialdocumentline
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialdocumentline", "ja-JP", "来自到达的发票的存货过帐行_jp", "来自到达的发票的存货过帐行"),
            // entity.purchaseinvoiceline.materialdocumentline
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialdocumentline", "zh-CN", "来自到达的发票的存货过帐行", "来自到达的发票的存货过帐行"),
            // entity.purchaseinvoiceline.materialdocumentline
            new CultureLineSeedItem("entity.purchaseinvoiceline.materialdocumentline", "zh-HK", "来自到达的发票的存货过帐行_hk", "来自到达的发票的存货过帐行"),

            // entity.purchaseinvoiceline.isobsolete
            new CultureLineSeedItem("entity.purchaseinvoiceline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseinvoiceline.isobsolete
            new CultureLineSeedItem("entity.purchaseinvoiceline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseinvoiceline.isobsolete
            new CultureLineSeedItem("entity.purchaseinvoiceline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseinvoiceline.isobsolete
            new CultureLineSeedItem("entity.purchaseinvoiceline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.purchaseinvoiceline.purchaseinvoiceheader
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoiceheader", "en-US", "采购发票主表_us", "采购发票主表"),
            // entity.purchaseinvoiceline.purchaseinvoiceheader
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoiceheader", "ja-JP", "采购发票主表_jp", "采购发票主表"),
            // entity.purchaseinvoiceline.purchaseinvoiceheader
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoiceheader", "zh-CN", "采购发票主表", "采购发票主表"),
            // entity.purchaseinvoiceline.purchaseinvoiceheader
            new CultureLineSeedItem("entity.purchaseinvoiceline.purchaseinvoiceheader", "zh-HK", "采购发票主表_hk", "采购发票主表"),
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
