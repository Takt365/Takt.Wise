// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesBillingHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesBillingHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSalesBillingHeader 实体国际化翻译种子（键前缀 entity.salesbillingheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesBillingHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesBillingHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesbillingheader 实体翻译...", tenantCode);

        foreach (var item in GetSalesBillingHeaderTranslations())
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

        TaktLogger.Information("TaktSalesBillingHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesBillingHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesbillingheader._self / entity.salesbillingheader.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesBillingHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesbillingheader._self
            new CultureLineSeedItem("entity.salesbillingheader._self", "en-US", "Sales Billing Header Information_us", "实体名称"),
            // entity.salesbillingheader._self
            new CultureLineSeedItem("entity.salesbillingheader._self", "ja-JP", "Takt销售开票主表信息_jp", "实体名称"),
            // entity.salesbillingheader._self
            new CultureLineSeedItem("entity.salesbillingheader._self", "zh-CN", "Takt销售开票主表信息", "实体名称"),
            // entity.salesbillingheader._self
            new CultureLineSeedItem("entity.salesbillingheader._self", "zh-HK", "Takt销售开票主表信息_hk", "实体名称"),

            // entity.salesbillingheader.billingdocumentcode
            new CultureLineSeedItem("entity.salesbillingheader.billingdocumentcode", "en-US", "开票凭证_us", "开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）"),
            // entity.salesbillingheader.billingdocumentcode
            new CultureLineSeedItem("entity.salesbillingheader.billingdocumentcode", "ja-JP", "开票凭证_jp", "开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）"),
            // entity.salesbillingheader.billingdocumentcode
            new CultureLineSeedItem("entity.salesbillingheader.billingdocumentcode", "zh-CN", "开票凭证", "开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）"),
            // entity.salesbillingheader.billingdocumentcode
            new CultureLineSeedItem("entity.salesbillingheader.billingdocumentcode", "zh-HK", "开票凭证_hk", "开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）"),

            // entity.salesbillingheader.billingtype
            new CultureLineSeedItem("entity.salesbillingheader.billingtype", "en-US", "开票类型_us", "开票类型"),
            // entity.salesbillingheader.billingtype
            new CultureLineSeedItem("entity.salesbillingheader.billingtype", "ja-JP", "开票类型_jp", "开票类型"),
            // entity.salesbillingheader.billingtype
            new CultureLineSeedItem("entity.salesbillingheader.billingtype", "zh-CN", "开票类型", "开票类型"),
            // entity.salesbillingheader.billingtype
            new CultureLineSeedItem("entity.salesbillingheader.billingtype", "zh-HK", "开票类型_hk", "开票类型"),

            // entity.salesbillingheader.billingcategory
            new CultureLineSeedItem("entity.salesbillingheader.billingcategory", "en-US", "出具发票类别_us", "出具发票类别"),
            // entity.salesbillingheader.billingcategory
            new CultureLineSeedItem("entity.salesbillingheader.billingcategory", "ja-JP", "出具发票类别_jp", "出具发票类别"),
            // entity.salesbillingheader.billingcategory
            new CultureLineSeedItem("entity.salesbillingheader.billingcategory", "zh-CN", "出具发票类别", "出具发票类别"),
            // entity.salesbillingheader.billingcategory
            new CultureLineSeedItem("entity.salesbillingheader.billingcategory", "zh-HK", "出具发票类别_hk", "出具发票类别"),

            // entity.salesbillingheader.documentcategory
            new CultureLineSeedItem("entity.salesbillingheader.documentcategory", "en-US", "SD 凭证类别_us", "SD 凭证类别"),
            // entity.salesbillingheader.documentcategory
            new CultureLineSeedItem("entity.salesbillingheader.documentcategory", "ja-JP", "SD 凭证类别_jp", "SD 凭证类别"),
            // entity.salesbillingheader.documentcategory
            new CultureLineSeedItem("entity.salesbillingheader.documentcategory", "zh-CN", "SD 凭证类别", "SD 凭证类别"),
            // entity.salesbillingheader.documentcategory
            new CultureLineSeedItem("entity.salesbillingheader.documentcategory", "zh-HK", "SD 凭证类别_hk", "SD 凭证类别"),

            // entity.salesbillingheader.currencycode
            new CultureLineSeedItem("entity.salesbillingheader.currencycode", "en-US", "凭证货币_us", "凭证货币（字典 accounting_financial_currency_code）"),
            // entity.salesbillingheader.currencycode
            new CultureLineSeedItem("entity.salesbillingheader.currencycode", "ja-JP", "凭证货币_jp", "凭证货币（字典 accounting_financial_currency_code）"),
            // entity.salesbillingheader.currencycode
            new CultureLineSeedItem("entity.salesbillingheader.currencycode", "zh-CN", "凭证货币", "凭证货币（字典 accounting_financial_currency_code）"),
            // entity.salesbillingheader.currencycode
            new CultureLineSeedItem("entity.salesbillingheader.currencycode", "zh-HK", "凭证货币_hk", "凭证货币（字典 accounting_financial_currency_code）"),

            // entity.salesbillingheader.salesorganization
            new CultureLineSeedItem("entity.salesbillingheader.salesorganization", "en-US", "销售组织_us", "销售组织"),
            // entity.salesbillingheader.salesorganization
            new CultureLineSeedItem("entity.salesbillingheader.salesorganization", "ja-JP", "销售组织_jp", "销售组织"),
            // entity.salesbillingheader.salesorganization
            new CultureLineSeedItem("entity.salesbillingheader.salesorganization", "zh-CN", "销售组织", "销售组织"),
            // entity.salesbillingheader.salesorganization
            new CultureLineSeedItem("entity.salesbillingheader.salesorganization", "zh-HK", "销售组织_hk", "销售组织"),

            // entity.salesbillingheader.distributionchannel
            new CultureLineSeedItem("entity.salesbillingheader.distributionchannel", "en-US", "分销渠道_us", "分销渠道"),
            // entity.salesbillingheader.distributionchannel
            new CultureLineSeedItem("entity.salesbillingheader.distributionchannel", "ja-JP", "分销渠道_jp", "分销渠道"),
            // entity.salesbillingheader.distributionchannel
            new CultureLineSeedItem("entity.salesbillingheader.distributionchannel", "zh-CN", "分销渠道", "分销渠道"),
            // entity.salesbillingheader.distributionchannel
            new CultureLineSeedItem("entity.salesbillingheader.distributionchannel", "zh-HK", "分销渠道_hk", "分销渠道"),

            // entity.salesbillingheader.pricingprocedure
            new CultureLineSeedItem("entity.salesbillingheader.pricingprocedure", "en-US", "定价过程_us", "定价过程"),
            // entity.salesbillingheader.pricingprocedure
            new CultureLineSeedItem("entity.salesbillingheader.pricingprocedure", "ja-JP", "定价过程_jp", "定价过程"),
            // entity.salesbillingheader.pricingprocedure
            new CultureLineSeedItem("entity.salesbillingheader.pricingprocedure", "zh-CN", "定价过程", "定价过程"),
            // entity.salesbillingheader.pricingprocedure
            new CultureLineSeedItem("entity.salesbillingheader.pricingprocedure", "zh-HK", "定价过程_hk", "定价过程"),

            // entity.salesbillingheader.conditioncode
            new CultureLineSeedItem("entity.salesbillingheader.conditioncode", "en-US", "单据条件号_us", "单据条件号"),
            // entity.salesbillingheader.conditioncode
            new CultureLineSeedItem("entity.salesbillingheader.conditioncode", "ja-JP", "单据条件号_jp", "单据条件号"),
            // entity.salesbillingheader.conditioncode
            new CultureLineSeedItem("entity.salesbillingheader.conditioncode", "zh-CN", "单据条件号", "单据条件号"),
            // entity.salesbillingheader.conditioncode
            new CultureLineSeedItem("entity.salesbillingheader.conditioncode", "zh-HK", "单据条件号_hk", "单据条件号"),

            // entity.salesbillingheader.shippingconditions
            new CultureLineSeedItem("entity.salesbillingheader.shippingconditions", "en-US", "装运条件_us", "装运条件（字典 logistics_sales_shipping_conditions）"),
            // entity.salesbillingheader.shippingconditions
            new CultureLineSeedItem("entity.salesbillingheader.shippingconditions", "ja-JP", "装运条件_jp", "装运条件（字典 logistics_sales_shipping_conditions）"),
            // entity.salesbillingheader.shippingconditions
            new CultureLineSeedItem("entity.salesbillingheader.shippingconditions", "zh-CN", "装运条件", "装运条件（字典 logistics_sales_shipping_conditions）"),
            // entity.salesbillingheader.shippingconditions
            new CultureLineSeedItem("entity.salesbillingheader.shippingconditions", "zh-HK", "装运条件_hk", "装运条件（字典 logistics_sales_shipping_conditions）"),

            // entity.salesbillingheader.billingdate
            new CultureLineSeedItem("entity.salesbillingheader.billingdate", "en-US", "出具发票日期_us", "出具发票日期"),
            // entity.salesbillingheader.billingdate
            new CultureLineSeedItem("entity.salesbillingheader.billingdate", "ja-JP", "出具发票日期_jp", "出具发票日期"),
            // entity.salesbillingheader.billingdate
            new CultureLineSeedItem("entity.salesbillingheader.billingdate", "zh-CN", "出具发票日期", "出具发票日期"),
            // entity.salesbillingheader.billingdate
            new CultureLineSeedItem("entity.salesbillingheader.billingdate", "zh-HK", "出具发票日期_hk", "出具发票日期"),

            // entity.salesbillingheader.customergroup
            new CultureLineSeedItem("entity.salesbillingheader.customergroup", "en-US", "客户组_us", "客户组"),
            // entity.salesbillingheader.customergroup
            new CultureLineSeedItem("entity.salesbillingheader.customergroup", "ja-JP", "客户组_jp", "客户组"),
            // entity.salesbillingheader.customergroup
            new CultureLineSeedItem("entity.salesbillingheader.customergroup", "zh-CN", "客户组", "客户组"),
            // entity.salesbillingheader.customergroup
            new CultureLineSeedItem("entity.salesbillingheader.customergroup", "zh-HK", "客户组_hk", "客户组"),

            // entity.salesbillingheader.incoterms1
            new CultureLineSeedItem("entity.salesbillingheader.incoterms1", "en-US", "国际贸易条件_us", "国际贸易条件"),
            // entity.salesbillingheader.incoterms1
            new CultureLineSeedItem("entity.salesbillingheader.incoterms1", "ja-JP", "国际贸易条件_jp", "国际贸易条件"),
            // entity.salesbillingheader.incoterms1
            new CultureLineSeedItem("entity.salesbillingheader.incoterms1", "zh-CN", "国际贸易条件", "国际贸易条件"),
            // entity.salesbillingheader.incoterms1
            new CultureLineSeedItem("entity.salesbillingheader.incoterms1", "zh-HK", "国际贸易条件_hk", "国际贸易条件"),

            // entity.salesbillingheader.incoterms2
            new CultureLineSeedItem("entity.salesbillingheader.incoterms2", "en-US", "国际贸易条件(部分2)_us", "国际贸易条件(部分2)（最长 28，故 Length=28）"),
            // entity.salesbillingheader.incoterms2
            new CultureLineSeedItem("entity.salesbillingheader.incoterms2", "ja-JP", "国际贸易条件(部分2)_jp", "国际贸易条件(部分2)（最长 28，故 Length=28）"),
            // entity.salesbillingheader.incoterms2
            new CultureLineSeedItem("entity.salesbillingheader.incoterms2", "zh-CN", "国际贸易条件(部分2)", "国际贸易条件(部分2)（最长 28，故 Length=28）"),
            // entity.salesbillingheader.incoterms2
            new CultureLineSeedItem("entity.salesbillingheader.incoterms2", "zh-HK", "国际贸易条件(部分2)_hk", "国际贸易条件(部分2)（最长 28，故 Length=28）"),

            // entity.salesbillingheader.postingstatus
            new CultureLineSeedItem("entity.salesbillingheader.postingstatus", "en-US", "过账状态_us", "过账状态"),
            // entity.salesbillingheader.postingstatus
            new CultureLineSeedItem("entity.salesbillingheader.postingstatus", "ja-JP", "过账状态_jp", "过账状态"),
            // entity.salesbillingheader.postingstatus
            new CultureLineSeedItem("entity.salesbillingheader.postingstatus", "zh-CN", "过账状态", "过账状态"),
            // entity.salesbillingheader.postingstatus
            new CultureLineSeedItem("entity.salesbillingheader.postingstatus", "zh-HK", "过账状态_hk", "过账状态"),

            // entity.salesbillingheader.accountingexchangerate
            new CultureLineSeedItem("entity.salesbillingheader.accountingexchangerate", "en-US", "会计汇率_us", "会计汇率"),
            // entity.salesbillingheader.accountingexchangerate
            new CultureLineSeedItem("entity.salesbillingheader.accountingexchangerate", "ja-JP", "会计汇率_jp", "会计汇率"),
            // entity.salesbillingheader.accountingexchangerate
            new CultureLineSeedItem("entity.salesbillingheader.accountingexchangerate", "zh-CN", "会计汇率", "会计汇率"),
            // entity.salesbillingheader.accountingexchangerate
            new CultureLineSeedItem("entity.salesbillingheader.accountingexchangerate", "zh-HK", "会计汇率_hk", "会计汇率"),

            // entity.salesbillingheader.paymentterms
            new CultureLineSeedItem("entity.salesbillingheader.paymentterms", "en-US", "付款条件_us", "付款条件"),
            // entity.salesbillingheader.paymentterms
            new CultureLineSeedItem("entity.salesbillingheader.paymentterms", "ja-JP", "付款条件_jp", "付款条件"),
            // entity.salesbillingheader.paymentterms
            new CultureLineSeedItem("entity.salesbillingheader.paymentterms", "zh-CN", "付款条件", "付款条件"),
            // entity.salesbillingheader.paymentterms
            new CultureLineSeedItem("entity.salesbillingheader.paymentterms", "zh-HK", "付款条件_hk", "付款条件"),

            // entity.salesbillingheader.accountassignmentgroup
            new CultureLineSeedItem("entity.salesbillingheader.accountassignmentgroup", "en-US", "客户分配帐户组别_us", "客户分配帐户组别"),
            // entity.salesbillingheader.accountassignmentgroup
            new CultureLineSeedItem("entity.salesbillingheader.accountassignmentgroup", "ja-JP", "客户分配帐户组别_jp", "客户分配帐户组别"),
            // entity.salesbillingheader.accountassignmentgroup
            new CultureLineSeedItem("entity.salesbillingheader.accountassignmentgroup", "zh-CN", "客户分配帐户组别", "客户分配帐户组别"),
            // entity.salesbillingheader.accountassignmentgroup
            new CultureLineSeedItem("entity.salesbillingheader.accountassignmentgroup", "zh-HK", "客户分配帐户组别_hk", "客户分配帐户组别"),

            // entity.salesbillingheader.countrycode
            new CultureLineSeedItem("entity.salesbillingheader.countrycode", "en-US", "目的地国家_us", "目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingheader.countrycode
            new CultureLineSeedItem("entity.salesbillingheader.countrycode", "ja-JP", "目的地国家_jp", "目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingheader.countrycode
            new CultureLineSeedItem("entity.salesbillingheader.countrycode", "zh-CN", "目的地国家", "目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingheader.countrycode
            new CultureLineSeedItem("entity.salesbillingheader.countrycode", "zh-HK", "目的地国家_hk", "目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.salesbillingheader.netamount
            new CultureLineSeedItem("entity.salesbillingheader.netamount", "en-US", "净价值_us", "净价值"),
            // entity.salesbillingheader.netamount
            new CultureLineSeedItem("entity.salesbillingheader.netamount", "ja-JP", "净价值_jp", "净价值"),
            // entity.salesbillingheader.netamount
            new CultureLineSeedItem("entity.salesbillingheader.netamount", "zh-CN", "净价值", "净价值"),
            // entity.salesbillingheader.netamount
            new CultureLineSeedItem("entity.salesbillingheader.netamount", "zh-HK", "净价值_hk", "净价值"),

            // entity.salesbillingheader.payercode
            new CultureLineSeedItem("entity.salesbillingheader.payercode", "en-US", "付款方_us", "付款方（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesbillingheader.payercode
            new CultureLineSeedItem("entity.salesbillingheader.payercode", "ja-JP", "付款方_jp", "付款方（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesbillingheader.payercode
            new CultureLineSeedItem("entity.salesbillingheader.payercode", "zh-CN", "付款方", "付款方（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesbillingheader.payercode
            new CultureLineSeedItem("entity.salesbillingheader.payercode", "zh-HK", "付款方_hk", "付款方（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.salesbillingheader.customercode
            new CultureLineSeedItem("entity.salesbillingheader.customercode", "en-US", "售达方_us", "售达方（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesbillingheader.customercode
            new CultureLineSeedItem("entity.salesbillingheader.customercode", "ja-JP", "售达方_jp", "售达方（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesbillingheader.customercode
            new CultureLineSeedItem("entity.salesbillingheader.customercode", "zh-CN", "售达方", "售达方（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesbillingheader.customercode
            new CultureLineSeedItem("entity.salesbillingheader.customercode", "zh-HK", "售达方_hk", "售达方（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.salesbillingheader.statisticscurrencycode
            new CultureLineSeedItem("entity.salesbillingheader.statisticscurrencycode", "en-US", "统计货币_us", "统计货币（字典 accounting_financial_currency_code）"),
            // entity.salesbillingheader.statisticscurrencycode
            new CultureLineSeedItem("entity.salesbillingheader.statisticscurrencycode", "ja-JP", "统计货币_jp", "统计货币（字典 accounting_financial_currency_code）"),
            // entity.salesbillingheader.statisticscurrencycode
            new CultureLineSeedItem("entity.salesbillingheader.statisticscurrencycode", "zh-CN", "统计货币", "统计货币（字典 accounting_financial_currency_code）"),
            // entity.salesbillingheader.statisticscurrencycode
            new CultureLineSeedItem("entity.salesbillingheader.statisticscurrencycode", "zh-HK", "统计货币_hk", "统计货币（字典 accounting_financial_currency_code）"),

            // entity.salesbillingheader.foreigntradecode
            new CultureLineSeedItem("entity.salesbillingheader.foreigntradecode", "en-US", "外贸数据编号_us", "外贸数据编号"),
            // entity.salesbillingheader.foreigntradecode
            new CultureLineSeedItem("entity.salesbillingheader.foreigntradecode", "ja-JP", "外贸数据编号_jp", "外贸数据编号"),
            // entity.salesbillingheader.foreigntradecode
            new CultureLineSeedItem("entity.salesbillingheader.foreigntradecode", "zh-CN", "外贸数据编号", "外贸数据编号"),
            // entity.salesbillingheader.foreigntradecode
            new CultureLineSeedItem("entity.salesbillingheader.foreigntradecode", "zh-HK", "外贸数据编号_hk", "外贸数据编号"),

            // entity.salesbillingheader.cancelledbillingdocument
            new CultureLineSeedItem("entity.salesbillingheader.cancelledbillingdocument", "en-US", "已取消的开票凭证_us", "已取消的开票凭证"),
            // entity.salesbillingheader.cancelledbillingdocument
            new CultureLineSeedItem("entity.salesbillingheader.cancelledbillingdocument", "ja-JP", "已取消的开票凭证_jp", "已取消的开票凭证"),
            // entity.salesbillingheader.cancelledbillingdocument
            new CultureLineSeedItem("entity.salesbillingheader.cancelledbillingdocument", "zh-CN", "已取消的开票凭证", "已取消的开票凭证"),
            // entity.salesbillingheader.cancelledbillingdocument
            new CultureLineSeedItem("entity.salesbillingheader.cancelledbillingdocument", "zh-HK", "已取消的开票凭证_hk", "已取消的开票凭证"),

            // entity.salesbillingheader.invoicelisttype
            new CultureLineSeedItem("entity.salesbillingheader.invoicelisttype", "en-US", "发票清单类型_us", "发票清单类型"),
            // entity.salesbillingheader.invoicelisttype
            new CultureLineSeedItem("entity.salesbillingheader.invoicelisttype", "ja-JP", "发票清单类型_jp", "发票清单类型"),
            // entity.salesbillingheader.invoicelisttype
            new CultureLineSeedItem("entity.salesbillingheader.invoicelisttype", "zh-CN", "发票清单类型", "发票清单类型"),
            // entity.salesbillingheader.invoicelisttype
            new CultureLineSeedItem("entity.salesbillingheader.invoicelisttype", "zh-HK", "发票清单类型_hk", "发票清单类型"),

            // entity.salesbillingheader.division
            new CultureLineSeedItem("entity.salesbillingheader.division", "en-US", "产品组_us", "产品组"),
            // entity.salesbillingheader.division
            new CultureLineSeedItem("entity.salesbillingheader.division", "ja-JP", "产品组_jp", "产品组"),
            // entity.salesbillingheader.division
            new CultureLineSeedItem("entity.salesbillingheader.division", "zh-CN", "产品组", "产品组"),
            // entity.salesbillingheader.division
            new CultureLineSeedItem("entity.salesbillingheader.division", "zh-HK", "产品组_hk", "产品组"),

            // entity.salesbillingheader.pricinghierarchytype
            new CultureLineSeedItem("entity.salesbillingheader.pricinghierarchytype", "en-US", "定价的层次类型_us", "定价的层次类型"),
            // entity.salesbillingheader.pricinghierarchytype
            new CultureLineSeedItem("entity.salesbillingheader.pricinghierarchytype", "ja-JP", "定价的层次类型_jp", "定价的层次类型"),
            // entity.salesbillingheader.pricinghierarchytype
            new CultureLineSeedItem("entity.salesbillingheader.pricinghierarchytype", "zh-CN", "定价的层次类型", "定价的层次类型"),
            // entity.salesbillingheader.pricinghierarchytype
            new CultureLineSeedItem("entity.salesbillingheader.pricinghierarchytype", "zh-HK", "定价的层次类型_hk", "定价的层次类型"),

            // entity.salesbillingheader.tradingpartner
            new CultureLineSeedItem("entity.salesbillingheader.tradingpartner", "en-US", "贸易伙伴_us", "贸易伙伴"),
            // entity.salesbillingheader.tradingpartner
            new CultureLineSeedItem("entity.salesbillingheader.tradingpartner", "ja-JP", "贸易伙伴_jp", "贸易伙伴"),
            // entity.salesbillingheader.tradingpartner
            new CultureLineSeedItem("entity.salesbillingheader.tradingpartner", "zh-CN", "贸易伙伴", "贸易伙伴"),
            // entity.salesbillingheader.tradingpartner
            new CultureLineSeedItem("entity.salesbillingheader.tradingpartner", "zh-HK", "贸易伙伴_hk", "贸易伙伴"),

            // entity.salesbillingheader.taxdeparturecountry
            new CultureLineSeedItem("entity.salesbillingheader.taxdeparturecountry", "en-US", "征税国家_us", "征税国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingheader.taxdeparturecountry
            new CultureLineSeedItem("entity.salesbillingheader.taxdeparturecountry", "ja-JP", "征税国家_jp", "征税国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingheader.taxdeparturecountry
            new CultureLineSeedItem("entity.salesbillingheader.taxdeparturecountry", "zh-CN", "征税国家", "征税国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.salesbillingheader.taxdeparturecountry
            new CultureLineSeedItem("entity.salesbillingheader.taxdeparturecountry", "zh-HK", "征税国家_hk", "征税国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.salesbillingheader.organizationsalestaxnumber
            new CultureLineSeedItem("entity.salesbillingheader.organizationsalestaxnumber", "en-US", "组织销售税编号_us", "组织销售税编号"),
            // entity.salesbillingheader.organizationsalestaxnumber
            new CultureLineSeedItem("entity.salesbillingheader.organizationsalestaxnumber", "ja-JP", "组织销售税编号_jp", "组织销售税编号"),
            // entity.salesbillingheader.organizationsalestaxnumber
            new CultureLineSeedItem("entity.salesbillingheader.organizationsalestaxnumber", "zh-CN", "组织销售税编号", "组织销售税编号"),
            // entity.salesbillingheader.organizationsalestaxnumber
            new CultureLineSeedItem("entity.salesbillingheader.organizationsalestaxnumber", "zh-HK", "组织销售税编号_hk", "组织销售税编号"),

            // entity.salesbillingheader.countrysalestaxnumber
            new CultureLineSeedItem("entity.salesbillingheader.countrysalestaxnumber", "en-US", "国家销售税编号_us", "国家销售税编号"),
            // entity.salesbillingheader.countrysalestaxnumber
            new CultureLineSeedItem("entity.salesbillingheader.countrysalestaxnumber", "ja-JP", "国家销售税编号_jp", "国家销售税编号"),
            // entity.salesbillingheader.countrysalestaxnumber
            new CultureLineSeedItem("entity.salesbillingheader.countrysalestaxnumber", "zh-CN", "国家销售税编号", "国家销售税编号"),
            // entity.salesbillingheader.countrysalestaxnumber
            new CultureLineSeedItem("entity.salesbillingheader.countrysalestaxnumber", "zh-HK", "国家销售税编号_hk", "国家销售税编号"),

            // entity.salesbillingheader.referencecode
            new CultureLineSeedItem("entity.salesbillingheader.referencecode", "en-US", "参考_us", "参考（最长 16，故 Length=16）"),
            // entity.salesbillingheader.referencecode
            new CultureLineSeedItem("entity.salesbillingheader.referencecode", "ja-JP", "参考_jp", "参考（最长 16，故 Length=16）"),
            // entity.salesbillingheader.referencecode
            new CultureLineSeedItem("entity.salesbillingheader.referencecode", "zh-CN", "参考", "参考（最长 16，故 Length=16）"),
            // entity.salesbillingheader.referencecode
            new CultureLineSeedItem("entity.salesbillingheader.referencecode", "zh-HK", "参考_hk", "参考（最长 16，故 Length=16）"),

            // entity.salesbillingheader.cancelledflag
            new CultureLineSeedItem("entity.salesbillingheader.cancelledflag", "en-US", "已被取消_us", "已被取消"),
            // entity.salesbillingheader.cancelledflag
            new CultureLineSeedItem("entity.salesbillingheader.cancelledflag", "ja-JP", "已被取消_jp", "已被取消"),
            // entity.salesbillingheader.cancelledflag
            new CultureLineSeedItem("entity.salesbillingheader.cancelledflag", "zh-CN", "已被取消", "已被取消"),
            // entity.salesbillingheader.cancelledflag
            new CultureLineSeedItem("entity.salesbillingheader.cancelledflag", "zh-HK", "已被取消_hk", "已被取消"),

            // entity.salesbillingheader.exchangeratedate
            new CultureLineSeedItem("entity.salesbillingheader.exchangeratedate", "en-US", "换算日期_us", "换算日期"),
            // entity.salesbillingheader.exchangeratedate
            new CultureLineSeedItem("entity.salesbillingheader.exchangeratedate", "ja-JP", "换算日期_jp", "换算日期"),
            // entity.salesbillingheader.exchangeratedate
            new CultureLineSeedItem("entity.salesbillingheader.exchangeratedate", "zh-CN", "换算日期", "换算日期"),
            // entity.salesbillingheader.exchangeratedate
            new CultureLineSeedItem("entity.salesbillingheader.exchangeratedate", "zh-HK", "换算日期_hk", "换算日期"),

            // entity.salesbillingheader.paymentreference
            new CultureLineSeedItem("entity.salesbillingheader.paymentreference", "en-US", "付款参考_us", "付款参考（最长 30，故 Length=30）"),
            // entity.salesbillingheader.paymentreference
            new CultureLineSeedItem("entity.salesbillingheader.paymentreference", "ja-JP", "付款参考_jp", "付款参考（最长 30，故 Length=30）"),
            // entity.salesbillingheader.paymentreference
            new CultureLineSeedItem("entity.salesbillingheader.paymentreference", "zh-CN", "付款参考", "付款参考（最长 30，故 Length=30）"),
            // entity.salesbillingheader.paymentreference
            new CultureLineSeedItem("entity.salesbillingheader.paymentreference", "zh-HK", "付款参考_hk", "付款参考（最长 30，故 Length=30）"),

            // entity.salesbillingheader.reversalreason
            new CultureLineSeedItem("entity.salesbillingheader.reversalreason", "en-US", "冲销原因_us", "冲销原因"),
            // entity.salesbillingheader.reversalreason
            new CultureLineSeedItem("entity.salesbillingheader.reversalreason", "ja-JP", "冲销原因_jp", "冲销原因"),
            // entity.salesbillingheader.reversalreason
            new CultureLineSeedItem("entity.salesbillingheader.reversalreason", "zh-CN", "冲销原因", "冲销原因"),
            // entity.salesbillingheader.reversalreason
            new CultureLineSeedItem("entity.salesbillingheader.reversalreason", "zh-HK", "冲销原因_hk", "冲销原因"),

            // entity.salesbillingheader.postedby
            new CultureLineSeedItem("entity.salesbillingheader.postedby", "en-US", "过账人_us", "过账人（当前登录用户对应的 EmployeeCode）"),
            // entity.salesbillingheader.postedby
            new CultureLineSeedItem("entity.salesbillingheader.postedby", "ja-JP", "过账人_jp", "过账人（当前登录用户对应的 EmployeeCode）"),
            // entity.salesbillingheader.postedby
            new CultureLineSeedItem("entity.salesbillingheader.postedby", "zh-CN", "过账人", "过账人（当前登录用户对应的 EmployeeCode）"),
            // entity.salesbillingheader.postedby
            new CultureLineSeedItem("entity.salesbillingheader.postedby", "zh-HK", "过账人_hk", "过账人（当前登录用户对应的 EmployeeCode）"),

            // entity.salesbillingheader.lines
            new CultureLineSeedItem("entity.salesbillingheader.lines", "en-US", "销售开票明细列表_us", "销售开票明细列表（主子表关系）"),
            // entity.salesbillingheader.lines
            new CultureLineSeedItem("entity.salesbillingheader.lines", "ja-JP", "销售开票明细列表_jp", "销售开票明细列表（主子表关系）"),
            // entity.salesbillingheader.lines
            new CultureLineSeedItem("entity.salesbillingheader.lines", "zh-CN", "销售开票明细列表", "销售开票明细列表（主子表关系）"),
            // entity.salesbillingheader.lines
            new CultureLineSeedItem("entity.salesbillingheader.lines", "zh-HK", "销售开票明细列表_hk", "销售开票明细列表（主子表关系）"),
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
