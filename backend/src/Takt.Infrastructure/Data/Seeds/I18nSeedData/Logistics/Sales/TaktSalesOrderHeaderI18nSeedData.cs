// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesOrderHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesOrderHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSalesOrderHeader 实体国际化翻译种子（键前缀 entity.salesorderheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesOrderHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesOrderHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesorderheader 实体翻译...", tenantCode);

        foreach (var item in GetSalesOrderHeaderTranslations())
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

        TaktLogger.Information("TaktSalesOrderHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesOrderHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesorderheader._self / entity.salesorderheader.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesOrderHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesorderheader._self
            new CultureLineSeedItem("entity.salesorderheader._self", "en-US", "Sales Order Header Information_us", "实体名称"),
            // entity.salesorderheader._self
            new CultureLineSeedItem("entity.salesorderheader._self", "ja-JP", "销售订单信息_jp", "实体名称"),
            // entity.salesorderheader._self
            new CultureLineSeedItem("entity.salesorderheader._self", "zh-CN", "销售订单信息", "实体名称"),
            // entity.salesorderheader._self
            new CultureLineSeedItem("entity.salesorderheader._self", "zh-HK", "销售订单信息_hk", "实体名称"),

            // entity.salesorderheader.salesordercode
            new CultureLineSeedItem("entity.salesorderheader.salesordercode", "en-US", "销售订单编码_us", "销售订单编码（按销售订单类型取号：Z800/Z801/Z850/Z851 共用前缀 195+6 位序号，ZCR 前缀 60+6 位，ZDR 前缀 70+6 位；按自然年重置）"),
            // entity.salesorderheader.salesordercode
            new CultureLineSeedItem("entity.salesorderheader.salesordercode", "ja-JP", "销售订单编码_jp", "销售订单编码（按销售订单类型取号：Z800/Z801/Z850/Z851 共用前缀 195+6 位序号，ZCR 前缀 60+6 位，ZDR 前缀 70+6 位；按自然年重置）"),
            // entity.salesorderheader.salesordercode
            new CultureLineSeedItem("entity.salesorderheader.salesordercode", "zh-CN", "销售订单编码", "销售订单编码（按销售订单类型取号：Z800/Z801/Z850/Z851 共用前缀 195+6 位序号，ZCR 前缀 60+6 位，ZDR 前缀 70+6 位；按自然年重置）"),
            // entity.salesorderheader.salesordercode
            new CultureLineSeedItem("entity.salesorderheader.salesordercode", "zh-HK", "销售订单编码_hk", "销售订单编码（按销售订单类型取号：Z800/Z801/Z850/Z851 共用前缀 195+6 位序号，ZCR 前缀 60+6 位，ZDR 前缀 70+6 位；按自然年重置）"),

            // entity.salesorderheader.customercode
            new CultureLineSeedItem("entity.salesorderheader.customercode", "en-US", "客户编码_us", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesorderheader.customercode
            new CultureLineSeedItem("entity.salesorderheader.customercode", "ja-JP", "客户编码_jp", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesorderheader.customercode
            new CultureLineSeedItem("entity.salesorderheader.customercode", "zh-CN", "客户编码", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesorderheader.customercode
            new CultureLineSeedItem("entity.salesorderheader.customercode", "zh-HK", "客户编码_hk", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.salesorderheader.customername1
            new CultureLineSeedItem("entity.salesorderheader.customername1", "en-US", "客户名称1_us", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.salesorderheader.customername1
            new CultureLineSeedItem("entity.salesorderheader.customername1", "ja-JP", "客户名称1_jp", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.salesorderheader.customername1
            new CultureLineSeedItem("entity.salesorderheader.customername1", "zh-CN", "客户名称1", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.salesorderheader.customername1
            new CultureLineSeedItem("entity.salesorderheader.customername1", "zh-HK", "客户名称1_hk", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),

            // entity.salesorderheader.orderdate
            new CultureLineSeedItem("entity.salesorderheader.orderdate", "en-US", "订单日期_us", "订单日期"),
            // entity.salesorderheader.orderdate
            new CultureLineSeedItem("entity.salesorderheader.orderdate", "ja-JP", "订单日期_jp", "订单日期"),
            // entity.salesorderheader.orderdate
            new CultureLineSeedItem("entity.salesorderheader.orderdate", "zh-CN", "订单日期", "订单日期"),
            // entity.salesorderheader.orderdate
            new CultureLineSeedItem("entity.salesorderheader.orderdate", "zh-HK", "订单日期_hk", "订单日期"),

            // entity.salesorderheader.salesgroup
            new CultureLineSeedItem("entity.salesorderheader.salesgroup", "en-US", "销售组_us", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.salesorderheader.salesgroup
            new CultureLineSeedItem("entity.salesorderheader.salesgroup", "ja-JP", "销售组_jp", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.salesorderheader.salesgroup
            new CultureLineSeedItem("entity.salesorderheader.salesgroup", "zh-CN", "销售组", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.salesorderheader.salesgroup
            new CultureLineSeedItem("entity.salesorderheader.salesgroup", "zh-HK", "销售组_hk", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),

            // entity.salesorderheader.salesordertype
            new CultureLineSeedItem("entity.salesorderheader.salesordertype", "en-US", "销售订单类型_us", "销售订单类型（字典 logistics_order_type；字典组 DictGroup=0；DictValue=Z800/Z801/Z850/Z851/ZCR/ZDR/ZOR/ZOR1；ExtLabel=凭证类别 C订单/H退货/K贷项/L借项）"),
            // entity.salesorderheader.salesordertype
            new CultureLineSeedItem("entity.salesorderheader.salesordertype", "ja-JP", "销售订单类型_jp", "销售订单类型（字典 logistics_order_type；字典组 DictGroup=0；DictValue=Z800/Z801/Z850/Z851/ZCR/ZDR/ZOR/ZOR1；ExtLabel=凭证类别 C订单/H退货/K贷项/L借项）"),
            // entity.salesorderheader.salesordertype
            new CultureLineSeedItem("entity.salesorderheader.salesordertype", "zh-CN", "销售订单类型", "销售订单类型（字典 logistics_order_type；字典组 DictGroup=0；DictValue=Z800/Z801/Z850/Z851/ZCR/ZDR/ZOR/ZOR1；ExtLabel=凭证类别 C订单/H退货/K贷项/L借项）"),
            // entity.salesorderheader.salesordertype
            new CultureLineSeedItem("entity.salesorderheader.salesordertype", "zh-HK", "销售订单类型_hk", "销售订单类型（字典 logistics_order_type；字典组 DictGroup=0；DictValue=Z800/Z801/Z850/Z851/ZCR/ZDR/ZOR/ZOR1；ExtLabel=凭证类别 C订单/H退货/K贷项/L借项）"),

            // entity.salesorderheader.orderreason
            new CultureLineSeedItem("entity.salesorderheader.orderreason", "en-US", "订单原因_us", "订单原因（字典 logistics_order_reason；DictValue=001～008/100～105/200）"),
            // entity.salesorderheader.orderreason
            new CultureLineSeedItem("entity.salesorderheader.orderreason", "ja-JP", "订单原因_jp", "订单原因（字典 logistics_order_reason；DictValue=001～008/100～105/200）"),
            // entity.salesorderheader.orderreason
            new CultureLineSeedItem("entity.salesorderheader.orderreason", "zh-CN", "订单原因", "订单原因（字典 logistics_order_reason；DictValue=001～008/100～105/200）"),
            // entity.salesorderheader.orderreason
            new CultureLineSeedItem("entity.salesorderheader.orderreason", "zh-HK", "订单原因_hk", "订单原因（字典 logistics_order_reason；DictValue=001～008/100～105/200）"),

            // entity.salesorderheader.salesorganization
            new CultureLineSeedItem("entity.salesorderheader.salesorganization", "en-US", "销售组织_us", "销售组织（选项 TaktCompanies/options；DictValue=CompanyCode）"),
            // entity.salesorderheader.salesorganization
            new CultureLineSeedItem("entity.salesorderheader.salesorganization", "ja-JP", "销售组织_jp", "销售组织（选项 TaktCompanies/options；DictValue=CompanyCode）"),
            // entity.salesorderheader.salesorganization
            new CultureLineSeedItem("entity.salesorderheader.salesorganization", "zh-CN", "销售组织", "销售组织（选项 TaktCompanies/options；DictValue=CompanyCode）"),
            // entity.salesorderheader.salesorganization
            new CultureLineSeedItem("entity.salesorderheader.salesorganization", "zh-HK", "销售组织_hk", "销售组织（选项 TaktCompanies/options；DictValue=CompanyCode）"),

            // entity.salesorderheader.pricingprocedure
            new CultureLineSeedItem("entity.salesorderheader.pricingprocedure", "en-US", "定价过程_us", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=V；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 ZVAA99）"),
            // entity.salesorderheader.pricingprocedure
            new CultureLineSeedItem("entity.salesorderheader.pricingprocedure", "ja-JP", "定价过程_jp", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=V；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 ZVAA99）"),
            // entity.salesorderheader.pricingprocedure
            new CultureLineSeedItem("entity.salesorderheader.pricingprocedure", "zh-CN", "定价过程", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=V；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 ZVAA99）"),
            // entity.salesorderheader.pricingprocedure
            new CultureLineSeedItem("entity.salesorderheader.pricingprocedure", "zh-HK", "定价过程_hk", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=V；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 ZVAA99）"),

            // entity.salesorderheader.invoicetype
            new CultureLineSeedItem("entity.salesorderheader.invoicetype", "en-US", "发票类型_us", "发票类型（字典 logistics_sales_billing_type；DictValue=B1/F2/G2/RE 等）"),
            // entity.salesorderheader.invoicetype
            new CultureLineSeedItem("entity.salesorderheader.invoicetype", "ja-JP", "发票类型_jp", "发票类型（字典 logistics_sales_billing_type；DictValue=B1/F2/G2/RE 等）"),
            // entity.salesorderheader.invoicetype
            new CultureLineSeedItem("entity.salesorderheader.invoicetype", "zh-CN", "发票类型", "发票类型（字典 logistics_sales_billing_type；DictValue=B1/F2/G2/RE 等）"),
            // entity.salesorderheader.invoicetype
            new CultureLineSeedItem("entity.salesorderheader.invoicetype", "zh-HK", "发票类型_hk", "发票类型（字典 logistics_sales_billing_type；DictValue=B1/F2/G2/RE 等）"),

            // entity.salesorderheader.purchaseordercode
            new CultureLineSeedItem("entity.salesorderheader.purchaseordercode", "en-US", "采购订单编码_us", "采购订单编码"),
            // entity.salesorderheader.purchaseordercode
            new CultureLineSeedItem("entity.salesorderheader.purchaseordercode", "ja-JP", "采购订单编码_jp", "采购订单编码"),
            // entity.salesorderheader.purchaseordercode
            new CultureLineSeedItem("entity.salesorderheader.purchaseordercode", "zh-CN", "采购订单编码", "采购订单编码"),
            // entity.salesorderheader.purchaseordercode
            new CultureLineSeedItem("entity.salesorderheader.purchaseordercode", "zh-HK", "采购订单编码_hk", "采购订单编码"),

            // entity.salesorderheader.purchaseorderdate
            new CultureLineSeedItem("entity.salesorderheader.purchaseorderdate", "en-US", "采购订单日期_us", "采购订单日期"),
            // entity.salesorderheader.purchaseorderdate
            new CultureLineSeedItem("entity.salesorderheader.purchaseorderdate", "ja-JP", "采购订单日期_jp", "采购订单日期"),
            // entity.salesorderheader.purchaseorderdate
            new CultureLineSeedItem("entity.salesorderheader.purchaseorderdate", "zh-CN", "采购订单日期", "采购订单日期"),
            // entity.salesorderheader.purchaseorderdate
            new CultureLineSeedItem("entity.salesorderheader.purchaseorderdate", "zh-HK", "采购订单日期_hk", "采购订单日期"),

            // entity.salesorderheader.totalquantity
            new CultureLineSeedItem("entity.salesorderheader.totalquantity", "en-US", "订单总数量_us", "订单总数量（未作废明细订购数量合计，小数 4 位，保存时回填）"),
            // entity.salesorderheader.totalquantity
            new CultureLineSeedItem("entity.salesorderheader.totalquantity", "ja-JP", "订单总数量_jp", "订单总数量（未作废明细订购数量合计，小数 4 位，保存时回填）"),
            // entity.salesorderheader.totalquantity
            new CultureLineSeedItem("entity.salesorderheader.totalquantity", "zh-CN", "订单总数量", "订单总数量（未作废明细订购数量合计，小数 4 位，保存时回填）"),
            // entity.salesorderheader.totalquantity
            new CultureLineSeedItem("entity.salesorderheader.totalquantity", "zh-HK", "订单总数量_hk", "订单总数量（未作废明细订购数量合计，小数 4 位，保存时回填）"),

            // entity.salesorderheader.totalamount
            new CultureLineSeedItem("entity.salesorderheader.totalamount", "en-US", "订单总金额_us", "订单总金额（未作废明细销售金额合计，小数 2 位，保存时回填）"),
            // entity.salesorderheader.totalamount
            new CultureLineSeedItem("entity.salesorderheader.totalamount", "ja-JP", "订单总金额_jp", "订单总金额（未作废明细销售金额合计，小数 2 位，保存时回填）"),
            // entity.salesorderheader.totalamount
            new CultureLineSeedItem("entity.salesorderheader.totalamount", "zh-CN", "订单总金额", "订单总金额（未作废明细销售金额合计，小数 2 位，保存时回填）"),
            // entity.salesorderheader.totalamount
            new CultureLineSeedItem("entity.salesorderheader.totalamount", "zh-HK", "订单总金额_hk", "订单总金额（未作废明细销售金额合计，小数 2 位，保存时回填）"),

            // entity.salesorderheader.currencycode
            new CultureLineSeedItem("entity.salesorderheader.currencycode", "en-US", "结算币种_us", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.salesorderheader.currencycode
            new CultureLineSeedItem("entity.salesorderheader.currencycode", "ja-JP", "结算币种_jp", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.salesorderheader.currencycode
            new CultureLineSeedItem("entity.salesorderheader.currencycode", "zh-CN", "结算币种", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.salesorderheader.currencycode
            new CultureLineSeedItem("entity.salesorderheader.currencycode", "zh-HK", "结算币种_hk", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),

            // entity.salesorderheader.exchangerate
            new CultureLineSeedItem("entity.salesorderheader.exchangerate", "en-US", "汇率_us", "汇率"),
            // entity.salesorderheader.exchangerate
            new CultureLineSeedItem("entity.salesorderheader.exchangerate", "ja-JP", "汇率_jp", "汇率"),
            // entity.salesorderheader.exchangerate
            new CultureLineSeedItem("entity.salesorderheader.exchangerate", "zh-CN", "汇率", "汇率"),
            // entity.salesorderheader.exchangerate
            new CultureLineSeedItem("entity.salesorderheader.exchangerate", "zh-HK", "汇率_hk", "汇率"),

            // entity.salesorderheader.taxcode
            new CultureLineSeedItem("entity.salesorderheader.taxcode", "en-US", "税码_us", "税码（字典 accounting_tax_code；DictValue=J0/J2 等；ExtValue=税率百分比整数；必填。明细税费按该百分比 × 未税金额回填）"),
            // entity.salesorderheader.taxcode
            new CultureLineSeedItem("entity.salesorderheader.taxcode", "ja-JP", "税码_jp", "税码（字典 accounting_tax_code；DictValue=J0/J2 等；ExtValue=税率百分比整数；必填。明细税费按该百分比 × 未税金额回填）"),
            // entity.salesorderheader.taxcode
            new CultureLineSeedItem("entity.salesorderheader.taxcode", "zh-CN", "税码", "税码（字典 accounting_tax_code；DictValue=J0/J2 等；ExtValue=税率百分比整数；必填。明细税费按该百分比 × 未税金额回填）"),
            // entity.salesorderheader.taxcode
            new CultureLineSeedItem("entity.salesorderheader.taxcode", "zh-HK", "税码_hk", "税码（字典 accounting_tax_code；DictValue=J0/J2 等；ExtValue=税率百分比整数；必填。明细税费按该百分比 × 未税金额回填）"),

            // entity.salesorderheader.taxamount
            new CultureLineSeedItem("entity.salesorderheader.taxamount", "en-US", "税费总金额_us", "税费总金额（未作废明细税费合计，保存时回填，小数 2 位）"),
            // entity.salesorderheader.taxamount
            new CultureLineSeedItem("entity.salesorderheader.taxamount", "ja-JP", "税费总金额_jp", "税费总金额（未作废明细税费合计，保存时回填，小数 2 位）"),
            // entity.salesorderheader.taxamount
            new CultureLineSeedItem("entity.salesorderheader.taxamount", "zh-CN", "税费总金额", "税费总金额（未作废明细税费合计，保存时回填，小数 2 位）"),
            // entity.salesorderheader.taxamount
            new CultureLineSeedItem("entity.salesorderheader.taxamount", "zh-HK", "税费总金额_hk", "税费总金额（未作废明细税费合计，保存时回填，小数 2 位）"),

            // entity.salesorderheader.actualamount
            new CultureLineSeedItem("entity.salesorderheader.actualamount", "en-US", "订单实付金额_us", "订单实付金额（精确到分，存储为整数，单位为分）"),
            // entity.salesorderheader.actualamount
            new CultureLineSeedItem("entity.salesorderheader.actualamount", "ja-JP", "订单实付金额_jp", "订单实付金额（精确到分，存储为整数，单位为分）"),
            // entity.salesorderheader.actualamount
            new CultureLineSeedItem("entity.salesorderheader.actualamount", "zh-CN", "订单实付金额", "订单实付金额（精确到分，存储为整数，单位为分）"),
            // entity.salesorderheader.actualamount
            new CultureLineSeedItem("entity.salesorderheader.actualamount", "zh-HK", "订单实付金额_hk", "订单实付金额（精确到分，存储为整数，单位为分）"),

            // entity.salesorderheader.deliverymethod
            new CultureLineSeedItem("entity.salesorderheader.deliverymethod", "en-US", "交货方式_us", "交货方式（字典 logistics_sales_delivery_method；0=自提 1=送货上门 2=物流配送 3=快递）"),
            // entity.salesorderheader.deliverymethod
            new CultureLineSeedItem("entity.salesorderheader.deliverymethod", "ja-JP", "交货方式_jp", "交货方式（字典 logistics_sales_delivery_method；0=自提 1=送货上门 2=物流配送 3=快递）"),
            // entity.salesorderheader.deliverymethod
            new CultureLineSeedItem("entity.salesorderheader.deliverymethod", "zh-CN", "交货方式", "交货方式（字典 logistics_sales_delivery_method；0=自提 1=送货上门 2=物流配送 3=快递）"),
            // entity.salesorderheader.deliverymethod
            new CultureLineSeedItem("entity.salesorderheader.deliverymethod", "zh-HK", "交货方式_hk", "交货方式（字典 logistics_sales_delivery_method；0=自提 1=送货上门 2=物流配送 3=快递）"),

            // entity.salesorderheader.paymentmethod
            new CultureLineSeedItem("entity.salesorderheader.paymentmethod", "en-US", "收款方式_us", "收款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.salesorderheader.paymentmethod
            new CultureLineSeedItem("entity.salesorderheader.paymentmethod", "ja-JP", "收款方式_jp", "收款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.salesorderheader.paymentmethod
            new CultureLineSeedItem("entity.salesorderheader.paymentmethod", "zh-CN", "收款方式", "收款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.salesorderheader.paymentmethod
            new CultureLineSeedItem("entity.salesorderheader.paymentmethod", "zh-HK", "收款方式_hk", "收款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),

            // entity.salesorderheader.deliveryaddress
            new CultureLineSeedItem("entity.salesorderheader.deliveryaddress", "en-US", "交货地址_us", "交货地址"),
            // entity.salesorderheader.deliveryaddress
            new CultureLineSeedItem("entity.salesorderheader.deliveryaddress", "ja-JP", "交货地址_jp", "交货地址"),
            // entity.salesorderheader.deliveryaddress
            new CultureLineSeedItem("entity.salesorderheader.deliveryaddress", "zh-CN", "交货地址", "交货地址"),
            // entity.salesorderheader.deliveryaddress
            new CultureLineSeedItem("entity.salesorderheader.deliveryaddress", "zh-HK", "交货地址_hk", "交货地址"),

            // entity.salesorderheader.orderstatus
            new CultureLineSeedItem("entity.salesorderheader.orderstatus", "en-US", "订单状态_us", "订单状态（字典 sys_normal_disable；1=启用 0=禁用）"),
            // entity.salesorderheader.orderstatus
            new CultureLineSeedItem("entity.salesorderheader.orderstatus", "ja-JP", "订单状态_jp", "订单状态（字典 sys_normal_disable；1=启用 0=禁用）"),
            // entity.salesorderheader.orderstatus
            new CultureLineSeedItem("entity.salesorderheader.orderstatus", "zh-CN", "订单状态", "订单状态（字典 sys_normal_disable；1=启用 0=禁用）"),
            // entity.salesorderheader.orderstatus
            new CultureLineSeedItem("entity.salesorderheader.orderstatus", "zh-HK", "订单状态_hk", "订单状态（字典 sys_normal_disable；1=启用 0=禁用）"),

            // entity.salesorderheader.deliverystatus
            new CultureLineSeedItem("entity.salesorderheader.deliverystatus", "en-US", "交货状态_us", "交货状态（字典 logistics_sales_delivery_status；0=未交货 1=部分交货 2=全部交货）"),
            // entity.salesorderheader.deliverystatus
            new CultureLineSeedItem("entity.salesorderheader.deliverystatus", "ja-JP", "交货状态_jp", "交货状态（字典 logistics_sales_delivery_status；0=未交货 1=部分交货 2=全部交货）"),
            // entity.salesorderheader.deliverystatus
            new CultureLineSeedItem("entity.salesorderheader.deliverystatus", "zh-CN", "交货状态", "交货状态（字典 logistics_sales_delivery_status；0=未交货 1=部分交货 2=全部交货）"),
            // entity.salesorderheader.deliverystatus
            new CultureLineSeedItem("entity.salesorderheader.deliverystatus", "zh-HK", "交货状态_hk", "交货状态（字典 logistics_sales_delivery_status；0=未交货 1=部分交货 2=全部交货）"),

            // entity.salesorderheader.lines
            new CultureLineSeedItem("entity.salesorderheader.lines", "en-US", "销售订单明细列表_us", "销售订单明细列表（主子表关系，一个订单可以有多个明细）"),
            // entity.salesorderheader.lines
            new CultureLineSeedItem("entity.salesorderheader.lines", "ja-JP", "销售订单明细列表_jp", "销售订单明细列表（主子表关系，一个订单可以有多个明细）"),
            // entity.salesorderheader.lines
            new CultureLineSeedItem("entity.salesorderheader.lines", "zh-CN", "销售订单明细列表", "销售订单明细列表（主子表关系，一个订单可以有多个明细）"),
            // entity.salesorderheader.lines
            new CultureLineSeedItem("entity.salesorderheader.lines", "zh-HK", "销售订单明细列表_hk", "销售订单明细列表（主子表关系，一个订单可以有多个明细）"),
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
