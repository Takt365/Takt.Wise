// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseOrderHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseOrderHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPurchaseOrderHeader 实体国际化翻译种子（键前缀 entity.purchaseorderheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseOrderHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseOrderHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseorderheader 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseOrderHeaderTranslations())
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

        TaktLogger.Information("TaktPurchaseOrderHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseOrderHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseorderheader._self / entity.purchaseorderheader.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseOrderHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseorderheader._self
            new CultureLineSeedItem("entity.purchaseorderheader._self", "en-US", "Purchase Order Header Information_us", "实体名称"),
            // entity.purchaseorderheader._self
            new CultureLineSeedItem("entity.purchaseorderheader._self", "ja-JP", "Takt采购订单信息_jp", "实体名称"),
            // entity.purchaseorderheader._self
            new CultureLineSeedItem("entity.purchaseorderheader._self", "zh-CN", "Takt采购订单信息", "实体名称"),
            // entity.purchaseorderheader._self
            new CultureLineSeedItem("entity.purchaseorderheader._self", "zh-HK", "Takt采购订单信息_hk", "实体名称"),

            // entity.purchaseorderheader.purchaseordercode
            new CultureLineSeedItem("entity.purchaseorderheader.purchaseordercode", "en-US", "采购订单编码_us", "采购订单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购订单编码规则生成并展示，非手输；单据类型菜单：采购订单）"),
            // entity.purchaseorderheader.purchaseordercode
            new CultureLineSeedItem("entity.purchaseorderheader.purchaseordercode", "ja-JP", "采购订单编码_jp", "采购订单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购订单编码规则生成并展示，非手输；单据类型菜单：采购订单）"),
            // entity.purchaseorderheader.purchaseordercode
            new CultureLineSeedItem("entity.purchaseorderheader.purchaseordercode", "zh-CN", "采购订单编码", "采购订单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购订单编码规则生成并展示，非手输；单据类型菜单：采购订单）"),
            // entity.purchaseorderheader.purchaseordercode
            new CultureLineSeedItem("entity.purchaseorderheader.purchaseordercode", "zh-HK", "采购订单编码_hk", "采购订单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购订单编码规则生成并展示，非手输；单据类型菜单：采购订单）"),

            // entity.purchaseorderheader.suppliercode
            new CultureLineSeedItem("entity.purchaseorderheader.suppliercode", "en-US", "供应商编码_us", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.purchaseorderheader.suppliercode
            new CultureLineSeedItem("entity.purchaseorderheader.suppliercode", "ja-JP", "供应商编码_jp", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.purchaseorderheader.suppliercode
            new CultureLineSeedItem("entity.purchaseorderheader.suppliercode", "zh-CN", "供应商编码", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.purchaseorderheader.suppliercode
            new CultureLineSeedItem("entity.purchaseorderheader.suppliercode", "zh-HK", "供应商编码_hk", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.purchaseorderheader.suppliername1
            new CultureLineSeedItem("entity.purchaseorderheader.suppliername1", "en-US", "供应商名称1_us", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaseorderheader.suppliername1
            new CultureLineSeedItem("entity.purchaseorderheader.suppliername1", "ja-JP", "供应商名称1_jp", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaseorderheader.suppliername1
            new CultureLineSeedItem("entity.purchaseorderheader.suppliername1", "zh-CN", "供应商名称1", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaseorderheader.suppliername1
            new CultureLineSeedItem("entity.purchaseorderheader.suppliername1", "zh-HK", "供应商名称1_hk", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),

            // entity.purchaseorderheader.orderdate
            new CultureLineSeedItem("entity.purchaseorderheader.orderdate", "en-US", "订单日期_us", "订单日期"),
            // entity.purchaseorderheader.orderdate
            new CultureLineSeedItem("entity.purchaseorderheader.orderdate", "ja-JP", "订单日期_jp", "订单日期"),
            // entity.purchaseorderheader.orderdate
            new CultureLineSeedItem("entity.purchaseorderheader.orderdate", "zh-CN", "订单日期", "订单日期"),
            // entity.purchaseorderheader.orderdate
            new CultureLineSeedItem("entity.purchaseorderheader.orderdate", "zh-HK", "订单日期_hk", "订单日期"),

            // entity.purchaseorderheader.purchasegroup
            new CultureLineSeedItem("entity.purchaseorderheader.purchasegroup", "en-US", "采购组代码_us", "采购组编码（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),
            // entity.purchaseorderheader.purchasegroup
            new CultureLineSeedItem("entity.purchaseorderheader.purchasegroup", "ja-JP", "采购组代码_jp", "采购组编码（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),
            // entity.purchaseorderheader.purchasegroup
            new CultureLineSeedItem("entity.purchaseorderheader.purchasegroup", "zh-CN", "采购组代码", "采购组编码（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),
            // entity.purchaseorderheader.purchasegroup
            new CultureLineSeedItem("entity.purchaseorderheader.purchasegroup", "zh-HK", "采购组代码_hk", "采购组编码（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),

            // entity.purchaseorderheader.purchaseordertype
            new CultureLineSeedItem("entity.purchaseorderheader.purchaseordertype", "en-US", "采购订单类型_us", "采购订单类型（字典 logistics_order_type；字典组 DictGroup=P；与采购申请/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议）"),
            // entity.purchaseorderheader.purchaseordertype
            new CultureLineSeedItem("entity.purchaseorderheader.purchaseordertype", "ja-JP", "采购订单类型_jp", "采购订单类型（字典 logistics_order_type；字典组 DictGroup=P；与采购申请/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议）"),
            // entity.purchaseorderheader.purchaseordertype
            new CultureLineSeedItem("entity.purchaseorderheader.purchaseordertype", "zh-CN", "采购订单类型", "采购订单类型（字典 logistics_order_type；字典组 DictGroup=P；与采购申请/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议）"),
            // entity.purchaseorderheader.purchaseordertype
            new CultureLineSeedItem("entity.purchaseorderheader.purchaseordertype", "zh-HK", "采购订单类型_hk", "采购订单类型（字典 logistics_order_type；字典组 DictGroup=P；与采购申请/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议）"),

            // entity.purchaseorderheader.paymentterms
            new CultureLineSeedItem("entity.purchaseorderheader.paymentterms", "en-US", "付款条件_us", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),
            // entity.purchaseorderheader.paymentterms
            new CultureLineSeedItem("entity.purchaseorderheader.paymentterms", "ja-JP", "付款条件_jp", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),
            // entity.purchaseorderheader.paymentterms
            new CultureLineSeedItem("entity.purchaseorderheader.paymentterms", "zh-CN", "付款条件", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),
            // entity.purchaseorderheader.paymentterms
            new CultureLineSeedItem("entity.purchaseorderheader.paymentterms", "zh-HK", "付款条件_hk", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),

            // entity.purchaseorderheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaseorderheader.pricingprocedure", "en-US", "定价过程_us", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),
            // entity.purchaseorderheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaseorderheader.pricingprocedure", "ja-JP", "定价过程_jp", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),
            // entity.purchaseorderheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaseorderheader.pricingprocedure", "zh-CN", "定价过程", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),
            // entity.purchaseorderheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaseorderheader.pricingprocedure", "zh-HK", "定价过程_hk", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),

            // entity.purchaseorderheader.totalquantity
            new CultureLineSeedItem("entity.purchaseorderheader.totalquantity", "en-US", "订单总数量_us", "订单总数量（基本单位数量）"),
            // entity.purchaseorderheader.totalquantity
            new CultureLineSeedItem("entity.purchaseorderheader.totalquantity", "ja-JP", "订单总数量_jp", "订单总数量（基本单位数量）"),
            // entity.purchaseorderheader.totalquantity
            new CultureLineSeedItem("entity.purchaseorderheader.totalquantity", "zh-CN", "订单总数量", "订单总数量（基本单位数量）"),
            // entity.purchaseorderheader.totalquantity
            new CultureLineSeedItem("entity.purchaseorderheader.totalquantity", "zh-HK", "订单总数量_hk", "订单总数量（基本单位数量）"),

            // entity.purchaseorderheader.totalamount
            new CultureLineSeedItem("entity.purchaseorderheader.totalamount", "en-US", "订单总金额_us", "订单总金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.totalamount
            new CultureLineSeedItem("entity.purchaseorderheader.totalamount", "ja-JP", "订单总金额_jp", "订单总金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.totalamount
            new CultureLineSeedItem("entity.purchaseorderheader.totalamount", "zh-CN", "订单总金额", "订单总金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.totalamount
            new CultureLineSeedItem("entity.purchaseorderheader.totalamount", "zh-HK", "订单总金额_hk", "订单总金额（精确到分，存储为整数，单位为分）"),

            // entity.purchaseorderheader.discountamount
            new CultureLineSeedItem("entity.purchaseorderheader.discountamount", "en-US", "折扣金额_us", "折扣金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.discountamount
            new CultureLineSeedItem("entity.purchaseorderheader.discountamount", "ja-JP", "折扣金额_jp", "折扣金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.discountamount
            new CultureLineSeedItem("entity.purchaseorderheader.discountamount", "zh-CN", "折扣金额", "折扣金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.discountamount
            new CultureLineSeedItem("entity.purchaseorderheader.discountamount", "zh-HK", "折扣金额_hk", "折扣金额（精确到分，存储为整数，单位为分）"),

            // entity.purchaseorderheader.currencycode
            new CultureLineSeedItem("entity.purchaseorderheader.currencycode", "en-US", "结算币种_us", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.purchaseorderheader.currencycode
            new CultureLineSeedItem("entity.purchaseorderheader.currencycode", "ja-JP", "结算币种_jp", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.purchaseorderheader.currencycode
            new CultureLineSeedItem("entity.purchaseorderheader.currencycode", "zh-CN", "结算币种", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.purchaseorderheader.currencycode
            new CultureLineSeedItem("entity.purchaseorderheader.currencycode", "zh-HK", "结算币种_hk", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),

            // entity.purchaseorderheader.exchangerate
            new CultureLineSeedItem("entity.purchaseorderheader.exchangerate", "en-US", "汇率_us", "汇率"),
            // entity.purchaseorderheader.exchangerate
            new CultureLineSeedItem("entity.purchaseorderheader.exchangerate", "ja-JP", "汇率_jp", "汇率"),
            // entity.purchaseorderheader.exchangerate
            new CultureLineSeedItem("entity.purchaseorderheader.exchangerate", "zh-CN", "汇率", "汇率"),
            // entity.purchaseorderheader.exchangerate
            new CultureLineSeedItem("entity.purchaseorderheader.exchangerate", "zh-HK", "汇率_hk", "汇率"),

            // entity.purchaseorderheader.taxcode
            new CultureLineSeedItem("entity.purchaseorderheader.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseorderheader.taxcode
            new CultureLineSeedItem("entity.purchaseorderheader.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseorderheader.taxcode
            new CultureLineSeedItem("entity.purchaseorderheader.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseorderheader.taxcode
            new CultureLineSeedItem("entity.purchaseorderheader.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.purchaseorderheader.taxrate
            new CultureLineSeedItem("entity.purchaseorderheader.taxrate", "en-US", "税率_us", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),
            // entity.purchaseorderheader.taxrate
            new CultureLineSeedItem("entity.purchaseorderheader.taxrate", "ja-JP", "税率_jp", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),
            // entity.purchaseorderheader.taxrate
            new CultureLineSeedItem("entity.purchaseorderheader.taxrate", "zh-CN", "税率", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),
            // entity.purchaseorderheader.taxrate
            new CultureLineSeedItem("entity.purchaseorderheader.taxrate", "zh-HK", "税率_hk", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),

            // entity.purchaseorderheader.taxamount
            new CultureLineSeedItem("entity.purchaseorderheader.taxamount", "en-US", "税费_us", "税费（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.taxamount
            new CultureLineSeedItem("entity.purchaseorderheader.taxamount", "ja-JP", "税费_jp", "税费（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.taxamount
            new CultureLineSeedItem("entity.purchaseorderheader.taxamount", "zh-CN", "税费", "税费（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.taxamount
            new CultureLineSeedItem("entity.purchaseorderheader.taxamount", "zh-HK", "税费_hk", "税费（精确到分，存储为整数，单位为分）"),

            // entity.purchaseorderheader.actualamount
            new CultureLineSeedItem("entity.purchaseorderheader.actualamount", "en-US", "订单实付金额_us", "订单实付金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.actualamount
            new CultureLineSeedItem("entity.purchaseorderheader.actualamount", "ja-JP", "订单实付金额_jp", "订单实付金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.actualamount
            new CultureLineSeedItem("entity.purchaseorderheader.actualamount", "zh-CN", "订单实付金额", "订单实付金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaseorderheader.actualamount
            new CultureLineSeedItem("entity.purchaseorderheader.actualamount", "zh-HK", "订单实付金额_hk", "订单实付金额（精确到分，存储为整数，单位为分）"),

            // entity.purchaseorderheader.paymentmethod
            new CultureLineSeedItem("entity.purchaseorderheader.paymentmethod", "en-US", "支付方式_us", "支付方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.purchaseorderheader.paymentmethod
            new CultureLineSeedItem("entity.purchaseorderheader.paymentmethod", "ja-JP", "支付方式_jp", "支付方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.purchaseorderheader.paymentmethod
            new CultureLineSeedItem("entity.purchaseorderheader.paymentmethod", "zh-CN", "支付方式", "支付方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.purchaseorderheader.paymentmethod
            new CultureLineSeedItem("entity.purchaseorderheader.paymentmethod", "zh-HK", "支付方式_hk", "支付方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),

            // entity.purchaseorderheader.deliverymethod
            new CultureLineSeedItem("entity.purchaseorderheader.deliverymethod", "en-US", "交货方式_us", "交货方式（字典 logistics_sales_delivery_method；0=自提，1=送货上门（采购为供应商送货），2=物流配送，3=快递）"),
            // entity.purchaseorderheader.deliverymethod
            new CultureLineSeedItem("entity.purchaseorderheader.deliverymethod", "ja-JP", "交货方式_jp", "交货方式（字典 logistics_sales_delivery_method；0=自提，1=送货上门（采购为供应商送货），2=物流配送，3=快递）"),
            // entity.purchaseorderheader.deliverymethod
            new CultureLineSeedItem("entity.purchaseorderheader.deliverymethod", "zh-CN", "交货方式", "交货方式（字典 logistics_sales_delivery_method；0=自提，1=送货上门（采购为供应商送货），2=物流配送，3=快递）"),
            // entity.purchaseorderheader.deliverymethod
            new CultureLineSeedItem("entity.purchaseorderheader.deliverymethod", "zh-HK", "交货方式_hk", "交货方式（字典 logistics_sales_delivery_method；0=自提，1=送货上门（采购为供应商送货），2=物流配送，3=快递）"),

            // entity.purchaseorderheader.deliveryaddress
            new CultureLineSeedItem("entity.purchaseorderheader.deliveryaddress", "en-US", "交货地址_us", "交货地址"),
            // entity.purchaseorderheader.deliveryaddress
            new CultureLineSeedItem("entity.purchaseorderheader.deliveryaddress", "ja-JP", "交货地址_jp", "交货地址"),
            // entity.purchaseorderheader.deliveryaddress
            new CultureLineSeedItem("entity.purchaseorderheader.deliveryaddress", "zh-CN", "交货地址", "交货地址"),
            // entity.purchaseorderheader.deliveryaddress
            new CultureLineSeedItem("entity.purchaseorderheader.deliveryaddress", "zh-HK", "交货地址_hk", "交货地址"),

            // entity.purchaseorderheader.orderstatus
            new CultureLineSeedItem("entity.purchaseorderheader.orderstatus", "en-US", "订单状态_us", "订单状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.purchaseorderheader.orderstatus
            new CultureLineSeedItem("entity.purchaseorderheader.orderstatus", "ja-JP", "订单状态_jp", "订单状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.purchaseorderheader.orderstatus
            new CultureLineSeedItem("entity.purchaseorderheader.orderstatus", "zh-CN", "订单状态", "订单状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.purchaseorderheader.orderstatus
            new CultureLineSeedItem("entity.purchaseorderheader.orderstatus", "zh-HK", "订单状态_hk", "订单状态（字典 sys_normal_disable；1=启用，0=禁用）"),

            // entity.purchaseorderheader.deliverystatus
            new CultureLineSeedItem("entity.purchaseorderheader.deliverystatus", "en-US", "交货状态_us", "交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）"),
            // entity.purchaseorderheader.deliverystatus
            new CultureLineSeedItem("entity.purchaseorderheader.deliverystatus", "ja-JP", "交货状态_jp", "交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）"),
            // entity.purchaseorderheader.deliverystatus
            new CultureLineSeedItem("entity.purchaseorderheader.deliverystatus", "zh-CN", "交货状态", "交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）"),
            // entity.purchaseorderheader.deliverystatus
            new CultureLineSeedItem("entity.purchaseorderheader.deliverystatus", "zh-HK", "交货状态_hk", "交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）"),

            // entity.purchaseorderheader.lines
            new CultureLineSeedItem("entity.purchaseorderheader.lines", "en-US", "订单明细列表_us", "订单明细列表（主子表关系，一个订单可以有多个明细）"),
            // entity.purchaseorderheader.lines
            new CultureLineSeedItem("entity.purchaseorderheader.lines", "ja-JP", "订单明细列表_jp", "订单明细列表（主子表关系，一个订单可以有多个明细）"),
            // entity.purchaseorderheader.lines
            new CultureLineSeedItem("entity.purchaseorderheader.lines", "zh-CN", "订单明细列表", "订单明细列表（主子表关系，一个订单可以有多个明细）"),
            // entity.purchaseorderheader.lines
            new CultureLineSeedItem("entity.purchaseorderheader.lines", "zh-HK", "订单明细列表_hk", "订单明细列表（主子表关系，一个订单可以有多个明细）"),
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
