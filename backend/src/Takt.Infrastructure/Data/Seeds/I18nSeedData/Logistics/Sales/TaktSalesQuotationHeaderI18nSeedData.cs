// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesQuotationHeaderI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesQuotationHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSalesQuotationHeader 实体国际化翻译种子（键前缀 entity.salesquotationheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesQuotationHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesQuotationHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesquotationheader 实体翻译...", tenantCode);

        foreach (var item in GetSalesQuotationHeaderTranslations())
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

        TaktLogger.Information("TaktSalesQuotationHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesQuotationHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesquotationheader._self / entity.salesquotationheader.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesQuotationHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesquotationheader._self
            new CultureLineSeedItem("entity.salesquotationheader._self", "en-US", "Sales Quotation Header Information_us", "实体名称"),
            // entity.salesquotationheader._self
            new CultureLineSeedItem("entity.salesquotationheader._self", "ja-JP", "销售报价信息_jp", "实体名称"),
            // entity.salesquotationheader._self
            new CultureLineSeedItem("entity.salesquotationheader._self", "zh-CN", "销售报价信息", "实体名称"),
            // entity.salesquotationheader._self
            new CultureLineSeedItem("entity.salesquotationheader._self", "zh-HK", "销售报价信息_hk", "实体名称"),

            // entity.salesquotationheader.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationheader.salesquotationcode", "en-US", "销售报价编码_us", "销售报价编码（租户+公司+工厂内唯一；前缀 45 + 8 位序号；创建时由规则 LG-SLS-QUO 生成，非手输）"),
            // entity.salesquotationheader.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationheader.salesquotationcode", "ja-JP", "销售报价编码_jp", "销售报价编码（租户+公司+工厂内唯一；前缀 45 + 8 位序号；创建时由规则 LG-SLS-QUO 生成，非手输）"),
            // entity.salesquotationheader.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationheader.salesquotationcode", "zh-CN", "销售报价编码", "销售报价编码（租户+公司+工厂内唯一；前缀 45 + 8 位序号；创建时由规则 LG-SLS-QUO 生成，非手输）"),
            // entity.salesquotationheader.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationheader.salesquotationcode", "zh-HK", "销售报价编码_hk", "销售报价编码（租户+公司+工厂内唯一；前缀 45 + 8 位序号；创建时由规则 LG-SLS-QUO 生成，非手输）"),

            // entity.salesquotationheader.customercode
            new CultureLineSeedItem("entity.salesquotationheader.customercode", "en-US", "客户编码_us", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesquotationheader.customercode
            new CultureLineSeedItem("entity.salesquotationheader.customercode", "ja-JP", "客户编码_jp", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesquotationheader.customercode
            new CultureLineSeedItem("entity.salesquotationheader.customercode", "zh-CN", "客户编码", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesquotationheader.customercode
            new CultureLineSeedItem("entity.salesquotationheader.customercode", "zh-HK", "客户编码_hk", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.salesquotationheader.customername1
            new CultureLineSeedItem("entity.salesquotationheader.customername1", "en-US", "客户名称1_us", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.salesquotationheader.customername1
            new CultureLineSeedItem("entity.salesquotationheader.customername1", "ja-JP", "客户名称1_jp", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.salesquotationheader.customername1
            new CultureLineSeedItem("entity.salesquotationheader.customername1", "zh-CN", "客户名称1", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.salesquotationheader.customername1
            new CultureLineSeedItem("entity.salesquotationheader.customername1", "zh-HK", "客户名称1_hk", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),

            // entity.salesquotationheader.quotationdate
            new CultureLineSeedItem("entity.salesquotationheader.quotationdate", "en-US", "报价日期_us", "报价日期"),
            // entity.salesquotationheader.quotationdate
            new CultureLineSeedItem("entity.salesquotationheader.quotationdate", "ja-JP", "报价日期_jp", "报价日期"),
            // entity.salesquotationheader.quotationdate
            new CultureLineSeedItem("entity.salesquotationheader.quotationdate", "zh-CN", "报价日期", "报价日期"),
            // entity.salesquotationheader.quotationdate
            new CultureLineSeedItem("entity.salesquotationheader.quotationdate", "zh-HK", "报价日期_hk", "报价日期"),

            // entity.salesquotationheader.validfrom
            new CultureLineSeedItem("entity.salesquotationheader.validfrom", "en-US", "有效起始日_us", "有效起始日（必填；创建缺省取报价日期）"),
            // entity.salesquotationheader.validfrom
            new CultureLineSeedItem("entity.salesquotationheader.validfrom", "ja-JP", "有效起始日_jp", "有效起始日（必填；创建缺省取报价日期）"),
            // entity.salesquotationheader.validfrom
            new CultureLineSeedItem("entity.salesquotationheader.validfrom", "zh-CN", "有效起始日", "有效起始日（必填；创建缺省取报价日期）"),
            // entity.salesquotationheader.validfrom
            new CultureLineSeedItem("entity.salesquotationheader.validfrom", "zh-HK", "有效起始日_hk", "有效起始日（必填；创建缺省取报价日期）"),

            // entity.salesquotationheader.validto
            new CultureLineSeedItem("entity.salesquotationheader.validto", "en-US", "有效截止日_us", "有效截止日（必填；默认 9999-12-31 表示长期有效）"),
            // entity.salesquotationheader.validto
            new CultureLineSeedItem("entity.salesquotationheader.validto", "ja-JP", "有效截止日_jp", "有效截止日（必填；默认 9999-12-31 表示长期有效）"),
            // entity.salesquotationheader.validto
            new CultureLineSeedItem("entity.salesquotationheader.validto", "zh-CN", "有效截止日", "有效截止日（必填；默认 9999-12-31 表示长期有效）"),
            // entity.salesquotationheader.validto
            new CultureLineSeedItem("entity.salesquotationheader.validto", "zh-HK", "有效截止日_hk", "有效截止日（必填；默认 9999-12-31 表示长期有效）"),

            // entity.salesquotationheader.planneddeliverytime
            new CultureLineSeedItem("entity.salesquotationheader.planneddeliverytime", "en-US", "计划交货时间_us", "计划交货时间（天数，整数；默认 30）"),
            // entity.salesquotationheader.planneddeliverytime
            new CultureLineSeedItem("entity.salesquotationheader.planneddeliverytime", "ja-JP", "计划交货时间_jp", "计划交货时间（天数，整数；默认 30）"),
            // entity.salesquotationheader.planneddeliverytime
            new CultureLineSeedItem("entity.salesquotationheader.planneddeliverytime", "zh-CN", "计划交货时间", "计划交货时间（天数，整数；默认 30）"),
            // entity.salesquotationheader.planneddeliverytime
            new CultureLineSeedItem("entity.salesquotationheader.planneddeliverytime", "zh-HK", "计划交货时间_hk", "计划交货时间（天数，整数；默认 30）"),

            // entity.salesquotationheader.minorderquantity
            new CultureLineSeedItem("entity.salesquotationheader.minorderquantity", "en-US", "最小起订量_us", "最小起订量（基本单位数量，整数）"),
            // entity.salesquotationheader.minorderquantity
            new CultureLineSeedItem("entity.salesquotationheader.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（基本单位数量，整数）"),
            // entity.salesquotationheader.minorderquantity
            new CultureLineSeedItem("entity.salesquotationheader.minorderquantity", "zh-CN", "最小起订量", "最小起订量（基本单位数量，整数）"),
            // entity.salesquotationheader.minorderquantity
            new CultureLineSeedItem("entity.salesquotationheader.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（基本单位数量，整数）"),

            // entity.salesquotationheader.salesgroup
            new CultureLineSeedItem("entity.salesquotationheader.salesgroup", "en-US", "销售组_us", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.salesquotationheader.salesgroup
            new CultureLineSeedItem("entity.salesquotationheader.salesgroup", "ja-JP", "销售组_jp", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.salesquotationheader.salesgroup
            new CultureLineSeedItem("entity.salesquotationheader.salesgroup", "zh-CN", "销售组", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.salesquotationheader.salesgroup
            new CultureLineSeedItem("entity.salesquotationheader.salesgroup", "zh-HK", "销售组_hk", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),

            // entity.salesquotationheader.salesquotationtype
            new CultureLineSeedItem("entity.salesquotationheader.salesquotationtype", "en-US", "销售报价类型_us", "销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）"),
            // entity.salesquotationheader.salesquotationtype
            new CultureLineSeedItem("entity.salesquotationheader.salesquotationtype", "ja-JP", "销售报价类型_jp", "销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）"),
            // entity.salesquotationheader.salesquotationtype
            new CultureLineSeedItem("entity.salesquotationheader.salesquotationtype", "zh-CN", "销售报价类型", "销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）"),
            // entity.salesquotationheader.salesquotationtype
            new CultureLineSeedItem("entity.salesquotationheader.salesquotationtype", "zh-HK", "销售报价类型_hk", "销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）"),

            // entity.salesquotationheader.pricingprocedure
            new CultureLineSeedItem("entity.salesquotationheader.pricingprocedure", "en-US", "定价过程_us", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=V；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）"),
            // entity.salesquotationheader.pricingprocedure
            new CultureLineSeedItem("entity.salesquotationheader.pricingprocedure", "ja-JP", "定价过程_jp", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=V；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）"),
            // entity.salesquotationheader.pricingprocedure
            new CultureLineSeedItem("entity.salesquotationheader.pricingprocedure", "zh-CN", "定价过程", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=V；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）"),
            // entity.salesquotationheader.pricingprocedure
            new CultureLineSeedItem("entity.salesquotationheader.pricingprocedure", "zh-HK", "定价过程_hk", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=V；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）"),

            // entity.salesquotationheader.pricingconditioncode
            new CultureLineSeedItem("entity.salesquotationheader.pricingconditioncode", "en-US", "定价条件编码_us", "定价条件编码（前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：销售报价）"),
            // entity.salesquotationheader.pricingconditioncode
            new CultureLineSeedItem("entity.salesquotationheader.pricingconditioncode", "ja-JP", "定价条件编码_jp", "定价条件编码（前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：销售报价）"),
            // entity.salesquotationheader.pricingconditioncode
            new CultureLineSeedItem("entity.salesquotationheader.pricingconditioncode", "zh-CN", "定价条件编码", "定价条件编码（前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：销售报价）"),
            // entity.salesquotationheader.pricingconditioncode
            new CultureLineSeedItem("entity.salesquotationheader.pricingconditioncode", "zh-HK", "定价条件编码_hk", "定价条件编码（前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：销售报价）"),

            // entity.salesquotationheader.totalquantity
            new CultureLineSeedItem("entity.salesquotationheader.totalquantity", "en-US", "报价总数量_us", "报价总数量（未作废明细报价数量合计，小数 4 位，保存时回填）"),
            // entity.salesquotationheader.totalquantity
            new CultureLineSeedItem("entity.salesquotationheader.totalquantity", "ja-JP", "报价总数量_jp", "报价总数量（未作废明细报价数量合计，小数 4 位，保存时回填）"),
            // entity.salesquotationheader.totalquantity
            new CultureLineSeedItem("entity.salesquotationheader.totalquantity", "zh-CN", "报价总数量", "报价总数量（未作废明细报价数量合计，小数 4 位，保存时回填）"),
            // entity.salesquotationheader.totalquantity
            new CultureLineSeedItem("entity.salesquotationheader.totalquantity", "zh-HK", "报价总数量_hk", "报价总数量（未作废明细报价数量合计，小数 4 位，保存时回填）"),

            // entity.salesquotationheader.discountamount
            new CultureLineSeedItem("entity.salesquotationheader.discountamount", "en-US", "折扣金额_us", "折扣金额"),
            // entity.salesquotationheader.discountamount
            new CultureLineSeedItem("entity.salesquotationheader.discountamount", "ja-JP", "折扣金额_jp", "折扣金额"),
            // entity.salesquotationheader.discountamount
            new CultureLineSeedItem("entity.salesquotationheader.discountamount", "zh-CN", "折扣金额", "折扣金额"),
            // entity.salesquotationheader.discountamount
            new CultureLineSeedItem("entity.salesquotationheader.discountamount", "zh-HK", "折扣金额_hk", "折扣金额"),

            // entity.salesquotationheader.currencycode
            new CultureLineSeedItem("entity.salesquotationheader.currencycode", "en-US", "结算币种_us", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.salesquotationheader.currencycode
            new CultureLineSeedItem("entity.salesquotationheader.currencycode", "ja-JP", "结算币种_jp", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.salesquotationheader.currencycode
            new CultureLineSeedItem("entity.salesquotationheader.currencycode", "zh-CN", "结算币种", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.salesquotationheader.currencycode
            new CultureLineSeedItem("entity.salesquotationheader.currencycode", "zh-HK", "结算币种_hk", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),

            // entity.salesquotationheader.taxcode
            new CultureLineSeedItem("entity.salesquotationheader.taxcode", "en-US", "税码_us", "税码（字典 accounting_tax_code；DictValue=J0/J2 等；ExtValue=税率百分比整数；必填。明细税费按该百分比 × 未税金额回填）"),
            // entity.salesquotationheader.taxcode
            new CultureLineSeedItem("entity.salesquotationheader.taxcode", "ja-JP", "税码_jp", "税码（字典 accounting_tax_code；DictValue=J0/J2 等；ExtValue=税率百分比整数；必填。明细税费按该百分比 × 未税金额回填）"),
            // entity.salesquotationheader.taxcode
            new CultureLineSeedItem("entity.salesquotationheader.taxcode", "zh-CN", "税码", "税码（字典 accounting_tax_code；DictValue=J0/J2 等；ExtValue=税率百分比整数；必填。明细税费按该百分比 × 未税金额回填）"),
            // entity.salesquotationheader.taxcode
            new CultureLineSeedItem("entity.salesquotationheader.taxcode", "zh-HK", "税码_hk", "税码（字典 accounting_tax_code；DictValue=J0/J2 等；ExtValue=税率百分比整数；必填。明细税费按该百分比 × 未税金额回填）"),

            // entity.salesquotationheader.taxamount
            new CultureLineSeedItem("entity.salesquotationheader.taxamount", "en-US", "税费总金额_us", "税费总金额（未作废明细税费合计，保存时回填，小数 2 位）"),
            // entity.salesquotationheader.taxamount
            new CultureLineSeedItem("entity.salesquotationheader.taxamount", "ja-JP", "税费总金额_jp", "税费总金额（未作废明细税费合计，保存时回填，小数 2 位）"),
            // entity.salesquotationheader.taxamount
            new CultureLineSeedItem("entity.salesquotationheader.taxamount", "zh-CN", "税费总金额", "税费总金额（未作废明细税费合计，保存时回填，小数 2 位）"),
            // entity.salesquotationheader.taxamount
            new CultureLineSeedItem("entity.salesquotationheader.taxamount", "zh-HK", "税费总金额_hk", "税费总金额（未作废明细税费合计，保存时回填，小数 2 位）"),

            // entity.salesquotationheader.quotationamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountmoving", "en-US", "移动材料金额_us", "移动材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件移动材料成本）"),
            // entity.salesquotationheader.quotationamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountmoving", "ja-JP", "移动材料金额_jp", "移动材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件移动材料成本）"),
            // entity.salesquotationheader.quotationamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountmoving", "zh-CN", "移动材料金额", "移动材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件移动材料成本）"),
            // entity.salesquotationheader.quotationamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountmoving", "zh-HK", "移动材料金额_hk", "移动材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件移动材料成本）"),

            // entity.salesquotationheader.quotationamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountstandard", "en-US", "标准材料金额_us", "标准材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件标准材料成本）"),
            // entity.salesquotationheader.quotationamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountstandard", "ja-JP", "标准材料金额_jp", "标准材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件标准材料成本）"),
            // entity.salesquotationheader.quotationamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountstandard", "zh-CN", "标准材料金额", "标准材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件标准材料成本）"),
            // entity.salesquotationheader.quotationamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountstandard", "zh-HK", "标准材料金额_hk", "标准材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件标准材料成本）"),

            // entity.salesquotationheader.quotationamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountpurchase", "en-US", "采购材料金额_us", "采购材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件采购材料成本）"),
            // entity.salesquotationheader.quotationamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountpurchase", "ja-JP", "采购材料金额_jp", "采购材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件采购材料成本）"),
            // entity.salesquotationheader.quotationamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountpurchase", "zh-CN", "采购材料金额", "采购材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件采购材料成本）"),
            // entity.salesquotationheader.quotationamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.quotationamountpurchase", "zh-HK", "采购材料金额_hk", "采购材料金额（重算回填：各成品报价数量 × 该行参与成本合计的组件采购材料成本）"),

            // entity.salesquotationheader.totalamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.totalamountmoving", "en-US", "移动报价总金额_us", "移动报价总金额（重算回填：各成品按移动报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),
            // entity.salesquotationheader.totalamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.totalamountmoving", "ja-JP", "移动报价总金额_jp", "移动报价总金额（重算回填：各成品按移动报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),
            // entity.salesquotationheader.totalamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.totalamountmoving", "zh-CN", "移动报价总金额", "移动报价总金额（重算回填：各成品按移动报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),
            // entity.salesquotationheader.totalamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.totalamountmoving", "zh-HK", "移动报价总金额_hk", "移动报价总金额（重算回填：各成品按移动报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),

            // entity.salesquotationheader.actualamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.actualamountmoving", "en-US", "移动报价实付金额_us", "移动报价实付金额（重算回填：移动报价总金额 − 主表折扣金额 + 该套税费）"),
            // entity.salesquotationheader.actualamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.actualamountmoving", "ja-JP", "移动报价实付金额_jp", "移动报价实付金额（重算回填：移动报价总金额 − 主表折扣金额 + 该套税费）"),
            // entity.salesquotationheader.actualamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.actualamountmoving", "zh-CN", "移动报价实付金额", "移动报价实付金额（重算回填：移动报价总金额 − 主表折扣金额 + 该套税费）"),
            // entity.salesquotationheader.actualamountmoving
            new CultureLineSeedItem("entity.salesquotationheader.actualamountmoving", "zh-HK", "移动报价实付金额_hk", "移动报价实付金额（重算回填：移动报价总金额 − 主表折扣金额 + 该套税费）"),

            // entity.salesquotationheader.totalamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.totalamountstandard", "en-US", "标准报价总金额_us", "标准报价总金额（重算回填：各成品按标准报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),
            // entity.salesquotationheader.totalamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.totalamountstandard", "ja-JP", "标准报价总金额_jp", "标准报价总金额（重算回填：各成品按标准报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),
            // entity.salesquotationheader.totalamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.totalamountstandard", "zh-CN", "标准报价总金额", "标准报价总金额（重算回填：各成品按标准报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),
            // entity.salesquotationheader.totalamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.totalamountstandard", "zh-HK", "标准报价总金额_hk", "标准报价总金额（重算回填：各成品按标准报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),

            // entity.salesquotationheader.actualamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.actualamountstandard", "en-US", "标准报价实付金额_us", "标准报价实付金额（重算回填：标准报价总金额 − 主表折扣金额 + 该套税费）"),
            // entity.salesquotationheader.actualamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.actualamountstandard", "ja-JP", "标准报价实付金额_jp", "标准报价实付金额（重算回填：标准报价总金额 − 主表折扣金额 + 该套税费）"),
            // entity.salesquotationheader.actualamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.actualamountstandard", "zh-CN", "标准报价实付金额", "标准报价实付金额（重算回填：标准报价总金额 − 主表折扣金额 + 该套税费）"),
            // entity.salesquotationheader.actualamountstandard
            new CultureLineSeedItem("entity.salesquotationheader.actualamountstandard", "zh-HK", "标准报价实付金额_hk", "标准报价实付金额（重算回填：标准报价总金额 − 主表折扣金额 + 该套税费）"),

            // entity.salesquotationheader.totalamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.totalamountpurchase", "en-US", "采购报价总金额_us", "采购报价总金额（重算回填：各成品按采购报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),
            // entity.salesquotationheader.totalamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.totalamountpurchase", "ja-JP", "采购报价总金额_jp", "采购报价总金额（重算回填：各成品按采购报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),
            // entity.salesquotationheader.totalamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.totalamountpurchase", "zh-CN", "采购报价总金额", "采购报价总金额（重算回填：各成品按采购报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),
            // entity.salesquotationheader.totalamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.totalamountpurchase", "zh-HK", "采购报价总金额_hk", "采购报价总金额（重算回填：各成品按采购报价单价计未税金额之和，四舍五入到分；行折扣规则与报价总金额相同）"),

            // entity.salesquotationheader.actualamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.actualamountpurchase", "en-US", "采购报价实付金额_us", "采购报价实付金额（重算回填：采购报价总金额 − 主表折扣金额 + 该套税费）"),
            // entity.salesquotationheader.actualamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.actualamountpurchase", "ja-JP", "采购报价实付金额_jp", "采购报价实付金额（重算回填：采购报价总金额 − 主表折扣金额 + 该套税费）"),
            // entity.salesquotationheader.actualamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.actualamountpurchase", "zh-CN", "采购报价实付金额", "采购报价实付金额（重算回填：采购报价总金额 − 主表折扣金额 + 该套税费）"),
            // entity.salesquotationheader.actualamountpurchase
            new CultureLineSeedItem("entity.salesquotationheader.actualamountpurchase", "zh-HK", "采购报价实付金额_hk", "采购报价实付金额（重算回填：采购报价总金额 − 主表折扣金额 + 该套税费）"),

            // entity.salesquotationheader.laborhourrate
            new CultureLineSeedItem("entity.salesquotationheader.laborhourrate", "en-US", "工时费率_us", "工时费率（元/小时；手输快照，BOM 驱动算价用）"),
            // entity.salesquotationheader.laborhourrate
            new CultureLineSeedItem("entity.salesquotationheader.laborhourrate", "ja-JP", "工时费率_jp", "工时费率（元/小时；手输快照，BOM 驱动算价用）"),
            // entity.salesquotationheader.laborhourrate
            new CultureLineSeedItem("entity.salesquotationheader.laborhourrate", "zh-CN", "工时费率", "工时费率（元/小时；手输快照，BOM 驱动算价用）"),
            // entity.salesquotationheader.laborhourrate
            new CultureLineSeedItem("entity.salesquotationheader.laborhourrate", "zh-HK", "工时费率_hk", "工时费率（元/小时；手输快照，BOM 驱动算价用）"),

            // entity.salesquotationheader.manufacturinghourrate
            new CultureLineSeedItem("entity.salesquotationheader.manufacturinghourrate", "en-US", "制造费率_us", "制造费率（元/小时；手输快照，BOM 驱动算价用）"),
            // entity.salesquotationheader.manufacturinghourrate
            new CultureLineSeedItem("entity.salesquotationheader.manufacturinghourrate", "ja-JP", "制造费率_jp", "制造费率（元/小时；手输快照，BOM 驱动算价用）"),
            // entity.salesquotationheader.manufacturinghourrate
            new CultureLineSeedItem("entity.salesquotationheader.manufacturinghourrate", "zh-CN", "制造费率", "制造费率（元/小时；手输快照，BOM 驱动算价用）"),
            // entity.salesquotationheader.manufacturinghourrate
            new CultureLineSeedItem("entity.salesquotationheader.manufacturinghourrate", "zh-HK", "制造费率_hk", "制造费率（元/小时；手输快照，BOM 驱动算价用）"),

            // entity.salesquotationheader.hassalesorder
            new CultureLineSeedItem("entity.salesquotationheader.hassalesorder", "en-US", "是否有销售订单_us", "是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后按来源报价回填，一张报价可对应多张订单）"),
            // entity.salesquotationheader.hassalesorder
            new CultureLineSeedItem("entity.salesquotationheader.hassalesorder", "ja-JP", "是否有销售订单_jp", "是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后按来源报价回填，一张报价可对应多张订单）"),
            // entity.salesquotationheader.hassalesorder
            new CultureLineSeedItem("entity.salesquotationheader.hassalesorder", "zh-CN", "是否有销售订单", "是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后按来源报价回填，一张报价可对应多张订单）"),
            // entity.salesquotationheader.hassalesorder
            new CultureLineSeedItem("entity.salesquotationheader.hassalesorder", "zh-HK", "是否有销售订单_hk", "是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后按来源报价回填，一张报价可对应多张订单）"),

            // entity.salesquotationheader.quotationstatus
            new CultureLineSeedItem("entity.salesquotationheader.quotationstatus", "en-US", "报价状态_us", "报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）"),
            // entity.salesquotationheader.quotationstatus
            new CultureLineSeedItem("entity.salesquotationheader.quotationstatus", "ja-JP", "报价状态_jp", "报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）"),
            // entity.salesquotationheader.quotationstatus
            new CultureLineSeedItem("entity.salesquotationheader.quotationstatus", "zh-CN", "报价状态", "报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）"),
            // entity.salesquotationheader.quotationstatus
            new CultureLineSeedItem("entity.salesquotationheader.quotationstatus", "zh-HK", "报价状态_hk", "报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）"),

            // entity.salesquotationheader.products
            new CultureLineSeedItem("entity.salesquotationheader.products", "en-US", "销售报价成品/半成品行列表_us", "销售报价成品/半成品行列表（Header→Product）"),
            // entity.salesquotationheader.products
            new CultureLineSeedItem("entity.salesquotationheader.products", "ja-JP", "销售报价成品/半成品行列表_jp", "销售报价成品/半成品行列表（Header→Product）"),
            // entity.salesquotationheader.products
            new CultureLineSeedItem("entity.salesquotationheader.products", "zh-CN", "销售报价成品/半成品行列表", "销售报价成品/半成品行列表（Header→Product）"),
            // entity.salesquotationheader.products
            new CultureLineSeedItem("entity.salesquotationheader.products", "zh-HK", "销售报价成品/半成品行列表_hk", "销售报价成品/半成品行列表（Header→Product）"),

            // entity.salesquotationheader.components
            new CultureLineSeedItem("entity.salesquotationheader.components", "en-US", "销售报价 BOM 构成组件快照列表_us", "销售报价 BOM 构成组件快照列表（Header→Product→Component）"),
            // entity.salesquotationheader.components
            new CultureLineSeedItem("entity.salesquotationheader.components", "ja-JP", "销售报价 BOM 构成组件快照列表_jp", "销售报价 BOM 构成组件快照列表（Header→Product→Component）"),
            // entity.salesquotationheader.components
            new CultureLineSeedItem("entity.salesquotationheader.components", "zh-CN", "销售报价 BOM 构成组件快照列表", "销售报价 BOM 构成组件快照列表（Header→Product→Component）"),
            // entity.salesquotationheader.components
            new CultureLineSeedItem("entity.salesquotationheader.components", "zh-HK", "销售报价 BOM 构成组件快照列表_hk", "销售报价 BOM 构成组件快照列表（Header→Product→Component）"),

            // entity.salesquotationheader.operations
            new CultureLineSeedItem("entity.salesquotationheader.operations", "en-US", "销售报价工序快照列表_us", "销售报价工序快照列表（Header→Product→Operation）"),
            // entity.salesquotationheader.operations
            new CultureLineSeedItem("entity.salesquotationheader.operations", "ja-JP", "销售报价工序快照列表_jp", "销售报价工序快照列表（Header→Product→Operation）"),
            // entity.salesquotationheader.operations
            new CultureLineSeedItem("entity.salesquotationheader.operations", "zh-CN", "销售报价工序快照列表", "销售报价工序快照列表（Header→Product→Operation）"),
            // entity.salesquotationheader.operations
            new CultureLineSeedItem("entity.salesquotationheader.operations", "zh-HK", "销售报价工序快照列表_hk", "销售报价工序快照列表（Header→Product→Operation）"),

            // entity.salesquotationheader.toolings
            new CultureLineSeedItem("entity.salesquotationheader.toolings", "en-US", "销售报价模具装备明细列表_us", "销售报价模具装备明细列表（Header→Product→Tooling）"),
            // entity.salesquotationheader.toolings
            new CultureLineSeedItem("entity.salesquotationheader.toolings", "ja-JP", "销售报价模具装备明细列表_jp", "销售报价模具装备明细列表（Header→Product→Tooling）"),
            // entity.salesquotationheader.toolings
            new CultureLineSeedItem("entity.salesquotationheader.toolings", "zh-CN", "销售报价模具装备明细列表", "销售报价模具装备明细列表（Header→Product→Tooling）"),
            // entity.salesquotationheader.toolings
            new CultureLineSeedItem("entity.salesquotationheader.toolings", "zh-HK", "销售报价模具装备明细列表_hk", "销售报价模具装备明细列表（Header→Product→Tooling）"),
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
