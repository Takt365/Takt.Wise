// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseInquiryHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseInquiryHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPurchaseInquiryHeader 实体国际化翻译种子（键前缀 entity.purchaseinquiryheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseInquiryHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseInquiryHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseinquiryheader 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseInquiryHeaderTranslations())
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

        TaktLogger.Information("TaktPurchaseInquiryHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseInquiryHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseinquiryheader._self / entity.purchaseinquiryheader.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseInquiryHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseinquiryheader._self
            new CultureLineSeedItem("entity.purchaseinquiryheader._self", "en-US", "Purchase Inquiry Header Information_us", "实体名称"),
            // entity.purchaseinquiryheader._self
            new CultureLineSeedItem("entity.purchaseinquiryheader._self", "ja-JP", "采购询价信息_jp", "实体名称"),
            // entity.purchaseinquiryheader._self
            new CultureLineSeedItem("entity.purchaseinquiryheader._self", "zh-CN", "采购询价信息", "实体名称"),
            // entity.purchaseinquiryheader._self
            new CultureLineSeedItem("entity.purchaseinquiryheader._self", "zh-HK", "采购询价信息_hk", "实体名称"),

            // entity.purchaseinquiryheader.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaseinquiryheader.purchaseinquirycode", "en-US", "采购询价编码_us", "采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）"),
            // entity.purchaseinquiryheader.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaseinquiryheader.purchaseinquirycode", "ja-JP", "采购询价编码_jp", "采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）"),
            // entity.purchaseinquiryheader.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaseinquiryheader.purchaseinquirycode", "zh-CN", "采购询价编码", "采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）"),
            // entity.purchaseinquiryheader.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaseinquiryheader.purchaseinquirycode", "zh-HK", "采购询价编码_hk", "采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）"),

            // entity.purchaseinquiryheader.inquirydate
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquirydate", "en-US", "询价日期_us", "询价日期"),
            // entity.purchaseinquiryheader.inquirydate
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquirydate", "ja-JP", "询价日期_jp", "询价日期"),
            // entity.purchaseinquiryheader.inquirydate
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquirydate", "zh-CN", "询价日期", "询价日期"),
            // entity.purchaseinquiryheader.inquirydate
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquirydate", "zh-HK", "询价日期_hk", "询价日期"),

            // entity.purchaseinquiryheader.quotedeadlinedate
            new CultureLineSeedItem("entity.purchaseinquiryheader.quotedeadlinedate", "en-US", "报价截止日期_us", "报价截止日期"),
            // entity.purchaseinquiryheader.quotedeadlinedate
            new CultureLineSeedItem("entity.purchaseinquiryheader.quotedeadlinedate", "ja-JP", "报价截止日期_jp", "报价截止日期"),
            // entity.purchaseinquiryheader.quotedeadlinedate
            new CultureLineSeedItem("entity.purchaseinquiryheader.quotedeadlinedate", "zh-CN", "报价截止日期", "报价截止日期"),
            // entity.purchaseinquiryheader.quotedeadlinedate
            new CultureLineSeedItem("entity.purchaseinquiryheader.quotedeadlinedate", "zh-HK", "报价截止日期_hk", "报价截止日期"),

            // entity.purchaseinquiryheader.inquiryemployeeid
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryemployeeid", "en-US", "询价人员工ID_us", "询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.purchaseinquiryheader.inquiryemployeeid
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryemployeeid", "ja-JP", "询价人员工ID_jp", "询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.purchaseinquiryheader.inquiryemployeeid
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryemployeeid", "zh-CN", "询价人员工ID", "询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.purchaseinquiryheader.inquiryemployeeid
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryemployeeid", "zh-HK", "询价人员工ID_hk", "询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.purchaseinquiryheader.inquiryemployeename
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryemployeename", "en-US", "询价人名称_us", "询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.purchaseinquiryheader.inquiryemployeename
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryemployeename", "ja-JP", "询价人名称_jp", "询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.purchaseinquiryheader.inquiryemployeename
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryemployeename", "zh-CN", "询价人名称", "询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.purchaseinquiryheader.inquiryemployeename
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryemployeename", "zh-HK", "询价人名称_hk", "询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.purchaseinquiryheader.suppliercode
            new CultureLineSeedItem("entity.purchaseinquiryheader.suppliercode", "en-US", "询价供应商编码_us", "询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）"),
            // entity.purchaseinquiryheader.suppliercode
            new CultureLineSeedItem("entity.purchaseinquiryheader.suppliercode", "ja-JP", "询价供应商编码_jp", "询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）"),
            // entity.purchaseinquiryheader.suppliercode
            new CultureLineSeedItem("entity.purchaseinquiryheader.suppliercode", "zh-CN", "询价供应商编码", "询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）"),
            // entity.purchaseinquiryheader.suppliercode
            new CultureLineSeedItem("entity.purchaseinquiryheader.suppliercode", "zh-HK", "询价供应商编码_hk", "询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）"),

            // entity.purchaseinquiryheader.suppliername1
            new CultureLineSeedItem("entity.purchaseinquiryheader.suppliername1", "en-US", "询价供应商名称1_us", "询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaseinquiryheader.suppliername1
            new CultureLineSeedItem("entity.purchaseinquiryheader.suppliername1", "ja-JP", "询价供应商名称1_jp", "询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaseinquiryheader.suppliername1
            new CultureLineSeedItem("entity.purchaseinquiryheader.suppliername1", "zh-CN", "询价供应商名称1", "询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaseinquiryheader.suppliername1
            new CultureLineSeedItem("entity.purchaseinquiryheader.suppliername1", "zh-HK", "询价供应商名称1_hk", "询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),

            // entity.purchaseinquiryheader.purchaseinquirytype
            new CultureLineSeedItem("entity.purchaseinquiryheader.purchaseinquirytype", "en-US", "采购询价类型_us", "采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）"),
            // entity.purchaseinquiryheader.purchaseinquirytype
            new CultureLineSeedItem("entity.purchaseinquiryheader.purchaseinquirytype", "ja-JP", "采购询价类型_jp", "采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）"),
            // entity.purchaseinquiryheader.purchaseinquirytype
            new CultureLineSeedItem("entity.purchaseinquiryheader.purchaseinquirytype", "zh-CN", "采购询价类型", "采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）"),
            // entity.purchaseinquiryheader.purchaseinquirytype
            new CultureLineSeedItem("entity.purchaseinquiryheader.purchaseinquirytype", "zh-HK", "采购询价类型_hk", "采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）"),

            // entity.purchaseinquiryheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaseinquiryheader.pricingprocedure", "en-US", "定价过程_us", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),
            // entity.purchaseinquiryheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaseinquiryheader.pricingprocedure", "ja-JP", "定价过程_jp", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),
            // entity.purchaseinquiryheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaseinquiryheader.pricingprocedure", "zh-CN", "定价过程", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),
            // entity.purchaseinquiryheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaseinquiryheader.pricingprocedure", "zh-HK", "定价过程_hk", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),

            // entity.purchaseinquiryheader.pricingconditioncode
            new CultureLineSeedItem("entity.purchaseinquiryheader.pricingconditioncode", "en-US", "定价条件编码_us", "定价条件编码"),
            // entity.purchaseinquiryheader.pricingconditioncode
            new CultureLineSeedItem("entity.purchaseinquiryheader.pricingconditioncode", "ja-JP", "定价条件编码_jp", "定价条件编码"),
            // entity.purchaseinquiryheader.pricingconditioncode
            new CultureLineSeedItem("entity.purchaseinquiryheader.pricingconditioncode", "zh-CN", "定价条件编码", "定价条件编码"),
            // entity.purchaseinquiryheader.pricingconditioncode
            new CultureLineSeedItem("entity.purchaseinquiryheader.pricingconditioncode", "zh-HK", "定价条件编码_hk", "定价条件编码"),

            // entity.purchaseinquiryheader.currencycode
            new CultureLineSeedItem("entity.purchaseinquiryheader.currencycode", "en-US", "结算币种_us", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.purchaseinquiryheader.currencycode
            new CultureLineSeedItem("entity.purchaseinquiryheader.currencycode", "ja-JP", "结算币种_jp", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.purchaseinquiryheader.currencycode
            new CultureLineSeedItem("entity.purchaseinquiryheader.currencycode", "zh-CN", "结算币种", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.purchaseinquiryheader.currencycode
            new CultureLineSeedItem("entity.purchaseinquiryheader.currencycode", "zh-HK", "结算币种_hk", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),

            // entity.purchaseinquiryheader.taxcode
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinquiryheader.taxcode
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinquiryheader.taxcode
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinquiryheader.taxcode
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.purchaseinquiryheader.taxrate
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxrate", "en-US", "税率_us", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),
            // entity.purchaseinquiryheader.taxrate
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxrate", "ja-JP", "税率_jp", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),
            // entity.purchaseinquiryheader.taxrate
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxrate", "zh-CN", "税率", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),
            // entity.purchaseinquiryheader.taxrate
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxrate", "zh-HK", "税率_hk", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),

            // entity.purchaseinquiryheader.taxamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxamount", "en-US", "税费_us", "税费"),
            // entity.purchaseinquiryheader.taxamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxamount", "ja-JP", "税费_jp", "税费"),
            // entity.purchaseinquiryheader.taxamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxamount", "zh-CN", "税费", "税费"),
            // entity.purchaseinquiryheader.taxamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.taxamount", "zh-HK", "税费_hk", "税费"),

            // entity.purchaseinquiryheader.paymentmode
            new CultureLineSeedItem("entity.purchaseinquiryheader.paymentmode", "en-US", "付款方式_us", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.purchaseinquiryheader.paymentmode
            new CultureLineSeedItem("entity.purchaseinquiryheader.paymentmode", "ja-JP", "付款方式_jp", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.purchaseinquiryheader.paymentmode
            new CultureLineSeedItem("entity.purchaseinquiryheader.paymentmode", "zh-CN", "付款方式", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.purchaseinquiryheader.paymentmode
            new CultureLineSeedItem("entity.purchaseinquiryheader.paymentmode", "zh-HK", "付款方式_hk", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),

            // entity.purchaseinquiryheader.chainscheme
            new CultureLineSeedItem("entity.purchaseinquiryheader.chainscheme", "en-US", "采购链路方案_us", "采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）"),
            // entity.purchaseinquiryheader.chainscheme
            new CultureLineSeedItem("entity.purchaseinquiryheader.chainscheme", "ja-JP", "采购链路方案_jp", "采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）"),
            // entity.purchaseinquiryheader.chainscheme
            new CultureLineSeedItem("entity.purchaseinquiryheader.chainscheme", "zh-CN", "采购链路方案", "采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）"),
            // entity.purchaseinquiryheader.chainscheme
            new CultureLineSeedItem("entity.purchaseinquiryheader.chainscheme", "zh-HK", "采购链路方案_hk", "采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）"),

            // entity.purchaseinquiryheader.totalquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.totalquantity", "en-US", "询价总数量_us", "询价总数量（基本单位数量）"),
            // entity.purchaseinquiryheader.totalquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.totalquantity", "ja-JP", "询价总数量_jp", "询价总数量（基本单位数量）"),
            // entity.purchaseinquiryheader.totalquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.totalquantity", "zh-CN", "询价总数量", "询价总数量（基本单位数量）"),
            // entity.purchaseinquiryheader.totalquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.totalquantity", "zh-HK", "询价总数量_hk", "询价总数量（基本单位数量）"),

            // entity.purchaseinquiryheader.totalamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.totalamount", "en-US", "询价总金额_us", "询价总金额"),
            // entity.purchaseinquiryheader.totalamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.totalamount", "ja-JP", "询价总金额_jp", "询价总金额"),
            // entity.purchaseinquiryheader.totalamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.totalamount", "zh-CN", "询价总金额", "询价总金额"),
            // entity.purchaseinquiryheader.totalamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.totalamount", "zh-HK", "询价总金额_hk", "询价总金额"),

            // entity.purchaseinquiryheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedquantity", "en-US", "已转价格数量_us", "已转价格数量（基本单位数量）"),
            // entity.purchaseinquiryheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedquantity", "ja-JP", "已转价格数量_jp", "已转价格数量（基本单位数量）"),
            // entity.purchaseinquiryheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedquantity", "zh-CN", "已转价格数量", "已转价格数量（基本单位数量）"),
            // entity.purchaseinquiryheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedquantity", "zh-HK", "已转价格数量_hk", "已转价格数量（基本单位数量）"),

            // entity.purchaseinquiryheader.convertedamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedamount", "en-US", "已转价格金额_us", "已转价格金额"),
            // entity.purchaseinquiryheader.convertedamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedamount", "ja-JP", "已转价格金额_jp", "已转价格金额"),
            // entity.purchaseinquiryheader.convertedamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedamount", "zh-CN", "已转价格金额", "已转价格金额"),
            // entity.purchaseinquiryheader.convertedamount
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedamount", "zh-HK", "已转价格金额_hk", "已转价格金额"),

            // entity.purchaseinquiryheader.inquiryreason
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryreason", "en-US", "询价原因_us", "询价原因"),
            // entity.purchaseinquiryheader.inquiryreason
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryreason", "ja-JP", "询价原因_jp", "询价原因"),
            // entity.purchaseinquiryheader.inquiryreason
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryreason", "zh-CN", "询价原因", "询价原因"),
            // entity.purchaseinquiryheader.inquiryreason
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquiryreason", "zh-HK", "询价原因_hk", "询价原因"),

                        // entity.purchaseinquiryheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaseinquiryheader.planneddeliverytime", "en-US", "计划交货时间_us", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaseinquiryheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaseinquiryheader.planneddeliverytime", "ja-JP", "计划交货时间_jp", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaseinquiryheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaseinquiryheader.planneddeliverytime", "zh-CN", "计划交货时间", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaseinquiryheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaseinquiryheader.planneddeliverytime", "zh-HK", "计划交货时间_hk", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaseinquiryheader.minorderquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.minorderquantity", "en-US", "最小起订量_us", "最小起订量（基本单位数量）"),
            // entity.purchaseinquiryheader.minorderquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（基本单位数量）"),
            // entity.purchaseinquiryheader.minorderquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.minorderquantity", "zh-CN", "最小起订量", "最小起订量（基本单位数量）"),
            // entity.purchaseinquiryheader.minorderquantity
            new CultureLineSeedItem("entity.purchaseinquiryheader.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（基本单位数量）"),
// entity.purchaseinquiryheader.inquirystatus
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquirystatus", "en-US", "询价状态_us", "询价状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.purchaseinquiryheader.inquirystatus
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquirystatus", "ja-JP", "询价状态_jp", "询价状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.purchaseinquiryheader.inquirystatus
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquirystatus", "zh-CN", "询价状态", "询价状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.purchaseinquiryheader.inquirystatus
            new CultureLineSeedItem("entity.purchaseinquiryheader.inquirystatus", "zh-HK", "询价状态_hk", "询价状态（字典 sys_normal_disable；1=启用，0=禁用）"),

            // entity.purchaseinquiryheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedstatus", "en-US", "转价格状态_us", "转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaseinquiryheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedstatus", "ja-JP", "转价格状态_jp", "转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaseinquiryheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedstatus", "zh-CN", "转价格状态", "转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaseinquiryheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseinquiryheader.convertedstatus", "zh-HK", "转价格状态_hk", "转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),

            // entity.purchaseinquiryheader.lines
            new CultureLineSeedItem("entity.purchaseinquiryheader.lines", "en-US", "采购询价明细列表_us", "采购询价明细列表（主子表关系）"),
            // entity.purchaseinquiryheader.lines
            new CultureLineSeedItem("entity.purchaseinquiryheader.lines", "ja-JP", "采购询价明细列表_jp", "采购询价明细列表（主子表关系）"),
            // entity.purchaseinquiryheader.lines
            new CultureLineSeedItem("entity.purchaseinquiryheader.lines", "zh-CN", "采购询价明细列表", "采购询价明细列表（主子表关系）"),
            // entity.purchaseinquiryheader.lines
            new CultureLineSeedItem("entity.purchaseinquiryheader.lines", "zh-HK", "采购询价明细列表_hk", "采购询价明细列表（主子表关系）"),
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
