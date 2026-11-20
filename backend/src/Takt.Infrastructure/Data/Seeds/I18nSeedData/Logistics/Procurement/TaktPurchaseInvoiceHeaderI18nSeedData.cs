// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseInvoiceHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseInvoiceHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPurchaseInvoiceHeader 实体国际化翻译种子（键前缀 entity.purchaseinvoiceheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseInvoiceHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseInvoiceHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseinvoiceheader 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseInvoiceHeaderTranslations())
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

        TaktLogger.Information("TaktPurchaseInvoiceHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseInvoiceHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseinvoiceheader._self / entity.purchaseinvoiceheader.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseInvoiceHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseinvoiceheader._self
            new CultureLineSeedItem("entity.purchaseinvoiceheader._self", "en-US", "Purchase Invoice Header Information_us", "实体名称"),
            // entity.purchaseinvoiceheader._self
            new CultureLineSeedItem("entity.purchaseinvoiceheader._self", "ja-JP", "Takt采购发票主表信息_jp", "实体名称"),
            // entity.purchaseinvoiceheader._self
            new CultureLineSeedItem("entity.purchaseinvoiceheader._self", "zh-CN", "Takt采购发票主表信息", "实体名称"),
            // entity.purchaseinvoiceheader._self
            new CultureLineSeedItem("entity.purchaseinvoiceheader._self", "zh-HK", "Takt采购发票主表信息_hk", "实体名称"),

            // entity.purchaseinvoiceheader.purchaseinvoicecode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.purchaseinvoicecode", "en-US", "发票凭证编号_us", "发票凭证编号（前端表单选择编码规则后自动通过 TaktNumbering 发票凭证编号规则生成并展示，非手输；单据类型菜单：采购发票）"),
            // entity.purchaseinvoiceheader.purchaseinvoicecode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.purchaseinvoicecode", "ja-JP", "发票凭证编号_jp", "发票凭证编号（前端表单选择编码规则后自动通过 TaktNumbering 发票凭证编号规则生成并展示，非手输；单据类型菜单：采购发票）"),
            // entity.purchaseinvoiceheader.purchaseinvoicecode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.purchaseinvoicecode", "zh-CN", "发票凭证编号", "发票凭证编号（前端表单选择编码规则后自动通过 TaktNumbering 发票凭证编号规则生成并展示，非手输；单据类型菜单：采购发票）"),
            // entity.purchaseinvoiceheader.purchaseinvoicecode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.purchaseinvoicecode", "zh-HK", "发票凭证编号_hk", "发票凭证编号（前端表单选择编码规则后自动通过 TaktNumbering 发票凭证编号规则生成并展示，非手输；单据类型菜单：采购发票）"),

            // entity.purchaseinvoiceheader.fiscalyear
            new CultureLineSeedItem("entity.purchaseinvoiceheader.fiscalyear", "en-US", "会计年度_us", "会计年度"),
            // entity.purchaseinvoiceheader.fiscalyear
            new CultureLineSeedItem("entity.purchaseinvoiceheader.fiscalyear", "ja-JP", "会计年度_jp", "会计年度"),
            // entity.purchaseinvoiceheader.fiscalyear
            new CultureLineSeedItem("entity.purchaseinvoiceheader.fiscalyear", "zh-CN", "会计年度", "会计年度"),
            // entity.purchaseinvoiceheader.fiscalyear
            new CultureLineSeedItem("entity.purchaseinvoiceheader.fiscalyear", "zh-HK", "会计年度_hk", "会计年度"),

            // entity.purchaseinvoiceheader.documenttype
            new CultureLineSeedItem("entity.purchaseinvoiceheader.documenttype", "en-US", "凭证类型_us", "凭证类型（字典 logistics_purchase_invoice_document_type）"),
            // entity.purchaseinvoiceheader.documenttype
            new CultureLineSeedItem("entity.purchaseinvoiceheader.documenttype", "ja-JP", "凭证类型_jp", "凭证类型（字典 logistics_purchase_invoice_document_type）"),
            // entity.purchaseinvoiceheader.documenttype
            new CultureLineSeedItem("entity.purchaseinvoiceheader.documenttype", "zh-CN", "凭证类型", "凭证类型（字典 logistics_purchase_invoice_document_type）"),
            // entity.purchaseinvoiceheader.documenttype
            new CultureLineSeedItem("entity.purchaseinvoiceheader.documenttype", "zh-HK", "凭证类型_hk", "凭证类型（字典 logistics_purchase_invoice_document_type）"),

            // entity.purchaseinvoiceheader.documentdate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.documentdate", "en-US", "凭证日期_us", "凭证日期"),
            // entity.purchaseinvoiceheader.documentdate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.documentdate", "ja-JP", "凭证日期_jp", "凭证日期"),
            // entity.purchaseinvoiceheader.documentdate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.documentdate", "zh-CN", "凭证日期", "凭证日期"),
            // entity.purchaseinvoiceheader.documentdate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.documentdate", "zh-HK", "凭证日期_hk", "凭证日期"),

            // entity.purchaseinvoiceheader.postingdate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.postingdate", "en-US", "过帐日期_us", "过帐日期"),
            // entity.purchaseinvoiceheader.postingdate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.postingdate", "ja-JP", "过帐日期_jp", "过帐日期"),
            // entity.purchaseinvoiceheader.postingdate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.postingdate", "zh-CN", "过帐日期", "过帐日期"),
            // entity.purchaseinvoiceheader.postingdate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.postingdate", "zh-HK", "过帐日期_hk", "过帐日期"),

            // entity.purchaseinvoiceheader.transactioneventtype
            new CultureLineSeedItem("entity.purchaseinvoiceheader.transactioneventtype", "en-US", "交易类型_us", "交易类型（字典 logistics_purchase_invoice_transaction_event_type）"),
            // entity.purchaseinvoiceheader.transactioneventtype
            new CultureLineSeedItem("entity.purchaseinvoiceheader.transactioneventtype", "ja-JP", "交易类型_jp", "交易类型（字典 logistics_purchase_invoice_transaction_event_type）"),
            // entity.purchaseinvoiceheader.transactioneventtype
            new CultureLineSeedItem("entity.purchaseinvoiceheader.transactioneventtype", "zh-CN", "交易类型", "交易类型（字典 logistics_purchase_invoice_transaction_event_type）"),
            // entity.purchaseinvoiceheader.transactioneventtype
            new CultureLineSeedItem("entity.purchaseinvoiceheader.transactioneventtype", "zh-HK", "交易类型_hk", "交易类型（字典 logistics_purchase_invoice_transaction_event_type）"),

            // entity.purchaseinvoiceheader.referencecode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.referencecode", "en-US", "参照_us", "参照"),
            // entity.purchaseinvoiceheader.referencecode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.referencecode", "ja-JP", "参照_jp", "参照"),
            // entity.purchaseinvoiceheader.referencecode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.referencecode", "zh-CN", "参照", "参照"),
            // entity.purchaseinvoiceheader.referencecode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.referencecode", "zh-HK", "参照_hk", "参照"),

            // entity.purchaseinvoiceheader.suppliercode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.suppliercode", "en-US", "出票方_us", "出票方（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.purchaseinvoiceheader.suppliercode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.suppliercode", "ja-JP", "出票方_jp", "出票方（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.purchaseinvoiceheader.suppliercode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.suppliercode", "zh-CN", "出票方", "出票方（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.purchaseinvoiceheader.suppliercode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.suppliercode", "zh-HK", "出票方_hk", "出票方（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.purchaseinvoiceheader.currencycode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.currencycode", "en-US", "货币_us", "货币（字典 accounting_financial_currency_code）"),
            // entity.purchaseinvoiceheader.currencycode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.currencycode", "ja-JP", "货币_jp", "货币（字典 accounting_financial_currency_code）"),
            // entity.purchaseinvoiceheader.currencycode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.currencycode", "zh-CN", "货币", "货币（字典 accounting_financial_currency_code）"),
            // entity.purchaseinvoiceheader.currencycode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.currencycode", "zh-HK", "货币_hk", "货币（字典 accounting_financial_currency_code）"),

            // entity.purchaseinvoiceheader.exchangerate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.exchangerate", "en-US", "汇率_us", "汇率"),
            // entity.purchaseinvoiceheader.exchangerate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.exchangerate", "ja-JP", "汇率_jp", "汇率"),
            // entity.purchaseinvoiceheader.exchangerate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.exchangerate", "zh-CN", "汇率", "汇率"),
            // entity.purchaseinvoiceheader.exchangerate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.exchangerate", "zh-HK", "汇率_hk", "汇率"),

            // entity.purchaseinvoiceheader.grossamount
            new CultureLineSeedItem("entity.purchaseinvoiceheader.grossamount", "en-US", "总发票金额_us", "总发票金额"),
            // entity.purchaseinvoiceheader.grossamount
            new CultureLineSeedItem("entity.purchaseinvoiceheader.grossamount", "ja-JP", "总发票金额_jp", "总发票金额"),
            // entity.purchaseinvoiceheader.grossamount
            new CultureLineSeedItem("entity.purchaseinvoiceheader.grossamount", "zh-CN", "总发票金额", "总发票金额"),
            // entity.purchaseinvoiceheader.grossamount
            new CultureLineSeedItem("entity.purchaseinvoiceheader.grossamount", "zh-HK", "总发票金额_hk", "总发票金额"),

            // entity.purchaseinvoiceheader.vatamount
            new CultureLineSeedItem("entity.purchaseinvoiceheader.vatamount", "en-US", "增值税金额_us", "增值税金额"),
            // entity.purchaseinvoiceheader.vatamount
            new CultureLineSeedItem("entity.purchaseinvoiceheader.vatamount", "ja-JP", "增值税金额_jp", "增值税金额"),
            // entity.purchaseinvoiceheader.vatamount
            new CultureLineSeedItem("entity.purchaseinvoiceheader.vatamount", "zh-CN", "增值税金额", "增值税金额"),
            // entity.purchaseinvoiceheader.vatamount
            new CultureLineSeedItem("entity.purchaseinvoiceheader.vatamount", "zh-HK", "增值税金额_hk", "增值税金额"),

            // entity.purchaseinvoiceheader.taxjurisdictioncode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxjurisdictioncode", "en-US", "税务代码_us", "税务代码"),
            // entity.purchaseinvoiceheader.taxjurisdictioncode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxjurisdictioncode", "ja-JP", "税务代码_jp", "税务代码"),
            // entity.purchaseinvoiceheader.taxjurisdictioncode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxjurisdictioncode", "zh-CN", "税务代码", "税务代码"),
            // entity.purchaseinvoiceheader.taxjurisdictioncode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxjurisdictioncode", "zh-HK", "税务代码_hk", "税务代码"),

            // entity.purchaseinvoiceheader.cashdiscountdays1
            new CultureLineSeedItem("entity.purchaseinvoiceheader.cashdiscountdays1", "en-US", "天数 1_us", "天数 1（现金折扣天数）"),
            // entity.purchaseinvoiceheader.cashdiscountdays1
            new CultureLineSeedItem("entity.purchaseinvoiceheader.cashdiscountdays1", "ja-JP", "天数 1_jp", "天数 1（现金折扣天数）"),
            // entity.purchaseinvoiceheader.cashdiscountdays1
            new CultureLineSeedItem("entity.purchaseinvoiceheader.cashdiscountdays1", "zh-CN", "天数 1", "天数 1（现金折扣天数）"),
            // entity.purchaseinvoiceheader.cashdiscountdays1
            new CultureLineSeedItem("entity.purchaseinvoiceheader.cashdiscountdays1", "zh-HK", "天数 1_hk", "天数 1（现金折扣天数）"),

            // entity.purchaseinvoiceheader.invoiceflag
            new CultureLineSeedItem("entity.purchaseinvoiceheader.invoiceflag", "en-US", "发票_us", "发票"),
            // entity.purchaseinvoiceheader.invoiceflag
            new CultureLineSeedItem("entity.purchaseinvoiceheader.invoiceflag", "ja-JP", "发票_jp", "发票"),
            // entity.purchaseinvoiceheader.invoiceflag
            new CultureLineSeedItem("entity.purchaseinvoiceheader.invoiceflag", "zh-CN", "发票", "发票"),
            // entity.purchaseinvoiceheader.invoiceflag
            new CultureLineSeedItem("entity.purchaseinvoiceheader.invoiceflag", "zh-HK", "发票_hk", "发票"),

            // entity.purchaseinvoiceheader.headertext
            new CultureLineSeedItem("entity.purchaseinvoiceheader.headertext", "en-US", "凭证抬头文本_us", "凭证抬头文本"),
            // entity.purchaseinvoiceheader.headertext
            new CultureLineSeedItem("entity.purchaseinvoiceheader.headertext", "ja-JP", "凭证抬头文本_jp", "凭证抬头文本"),
            // entity.purchaseinvoiceheader.headertext
            new CultureLineSeedItem("entity.purchaseinvoiceheader.headertext", "zh-CN", "凭证抬头文本", "凭证抬头文本"),
            // entity.purchaseinvoiceheader.headertext
            new CultureLineSeedItem("entity.purchaseinvoiceheader.headertext", "zh-HK", "凭证抬头文本_hk", "凭证抬头文本"),

            // entity.purchaseinvoiceheader.reversaldocumentcode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.reversaldocumentcode", "en-US", "冲销者_us", "冲销者（冲销凭证编号）"),
            // entity.purchaseinvoiceheader.reversaldocumentcode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.reversaldocumentcode", "ja-JP", "冲销者_jp", "冲销者（冲销凭证编号）"),
            // entity.purchaseinvoiceheader.reversaldocumentcode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.reversaldocumentcode", "zh-CN", "冲销者", "冲销者（冲销凭证编号）"),
            // entity.purchaseinvoiceheader.reversaldocumentcode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.reversaldocumentcode", "zh-HK", "冲销者_hk", "冲销者（冲销凭证编号）"),

            // entity.purchaseinvoiceheader.reversalfiscalyear
            new CultureLineSeedItem("entity.purchaseinvoiceheader.reversalfiscalyear", "en-US", "年_us", "年（冲销会计年度）"),
            // entity.purchaseinvoiceheader.reversalfiscalyear
            new CultureLineSeedItem("entity.purchaseinvoiceheader.reversalfiscalyear", "ja-JP", "年_jp", "年（冲销会计年度）"),
            // entity.purchaseinvoiceheader.reversalfiscalyear
            new CultureLineSeedItem("entity.purchaseinvoiceheader.reversalfiscalyear", "zh-CN", "年", "年（冲销会计年度）"),
            // entity.purchaseinvoiceheader.reversalfiscalyear
            new CultureLineSeedItem("entity.purchaseinvoiceheader.reversalfiscalyear", "zh-HK", "年_hk", "年（冲销会计年度）"),

            // entity.purchaseinvoiceheader.taxcode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinvoiceheader.taxcode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinvoiceheader.taxcode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaseinvoiceheader.taxcode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.purchaseinvoiceheader.supplyingcountry
            new CultureLineSeedItem("entity.purchaseinvoiceheader.supplyingcountry", "en-US", "供货国家_us", "供货国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.purchaseinvoiceheader.supplyingcountry
            new CultureLineSeedItem("entity.purchaseinvoiceheader.supplyingcountry", "ja-JP", "供货国家_jp", "供货国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.purchaseinvoiceheader.supplyingcountry
            new CultureLineSeedItem("entity.purchaseinvoiceheader.supplyingcountry", "zh-CN", "供货国家", "供货国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.purchaseinvoiceheader.supplyingcountry
            new CultureLineSeedItem("entity.purchaseinvoiceheader.supplyingcountry", "zh-HK", "供货国家_hk", "供货国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.purchaseinvoiceheader.taxexchangerate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxexchangerate", "en-US", "税率_us", "税率（税务汇率）"),
            // entity.purchaseinvoiceheader.taxexchangerate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxexchangerate", "ja-JP", "税率_jp", "税率（税务汇率）"),
            // entity.purchaseinvoiceheader.taxexchangerate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxexchangerate", "zh-CN", "税率", "税率（税务汇率）"),
            // entity.purchaseinvoiceheader.taxexchangerate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.taxexchangerate", "zh-HK", "税率_hk", "税率（税务汇率）"),

            // entity.purchaseinvoiceheader.baselinedate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.baselinedate", "en-US", "付款基准日期_us", "付款基准日期"),
            // entity.purchaseinvoiceheader.baselinedate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.baselinedate", "ja-JP", "付款基准日期_jp", "付款基准日期"),
            // entity.purchaseinvoiceheader.baselinedate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.baselinedate", "zh-CN", "付款基准日期", "付款基准日期"),
            // entity.purchaseinvoiceheader.baselinedate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.baselinedate", "zh-HK", "付款基准日期_hk", "付款基准日期"),

            // entity.purchaseinvoiceheader.exchangeratedate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.exchangeratedate", "en-US", "换算日期_us", "换算日期"),
            // entity.purchaseinvoiceheader.exchangeratedate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.exchangeratedate", "ja-JP", "换算日期_jp", "换算日期"),
            // entity.purchaseinvoiceheader.exchangeratedate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.exchangeratedate", "zh-CN", "换算日期", "换算日期"),
            // entity.purchaseinvoiceheader.exchangeratedate
            new CultureLineSeedItem("entity.purchaseinvoiceheader.exchangeratedate", "zh-HK", "换算日期_hk", "换算日期"),

            // entity.purchaseinvoiceheader.transactioncode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.transactioncode", "en-US", "事务代码_us", "事务代码"),
            // entity.purchaseinvoiceheader.transactioncode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.transactioncode", "ja-JP", "事务代码_jp", "事务代码"),
            // entity.purchaseinvoiceheader.transactioncode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.transactioncode", "zh-CN", "事务代码", "事务代码"),
            // entity.purchaseinvoiceheader.transactioncode
            new CultureLineSeedItem("entity.purchaseinvoiceheader.transactioncode", "zh-HK", "事务代码_hk", "事务代码"),

            // entity.purchaseinvoiceheader.postedby
            new CultureLineSeedItem("entity.purchaseinvoiceheader.postedby", "en-US", "过账人_us", "过账人（当前登录用户对应的 EmployeeCode）"),
            // entity.purchaseinvoiceheader.postedby
            new CultureLineSeedItem("entity.purchaseinvoiceheader.postedby", "ja-JP", "过账人_jp", "过账人（当前登录用户对应的 EmployeeCode）"),
            // entity.purchaseinvoiceheader.postedby
            new CultureLineSeedItem("entity.purchaseinvoiceheader.postedby", "zh-CN", "过账人", "过账人（当前登录用户对应的 EmployeeCode）"),
            // entity.purchaseinvoiceheader.postedby
            new CultureLineSeedItem("entity.purchaseinvoiceheader.postedby", "zh-HK", "过账人_hk", "过账人（当前登录用户对应的 EmployeeCode）"),

            // entity.purchaseinvoiceheader.lines
            new CultureLineSeedItem("entity.purchaseinvoiceheader.lines", "en-US", "采购发票明细列表_us", "采购发票明细列表（主子表关系）"),
            // entity.purchaseinvoiceheader.lines
            new CultureLineSeedItem("entity.purchaseinvoiceheader.lines", "ja-JP", "采购发票明细列表_jp", "采购发票明细列表（主子表关系）"),
            // entity.purchaseinvoiceheader.lines
            new CultureLineSeedItem("entity.purchaseinvoiceheader.lines", "zh-CN", "采购发票明细列表", "采购发票明细列表（主子表关系）"),
            // entity.purchaseinvoiceheader.lines
            new CultureLineSeedItem("entity.purchaseinvoiceheader.lines", "zh-HK", "采购发票明细列表_hk", "采购发票明细列表（主子表关系）"),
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
