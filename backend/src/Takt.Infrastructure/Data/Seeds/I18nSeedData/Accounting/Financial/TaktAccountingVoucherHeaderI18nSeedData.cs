// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktAccountingVoucherHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktAccountingVoucherHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial;

/// <summary>
/// TaktAccountingVoucherHeader 实体国际化翻译种子（键前缀 entity.accountingvoucherheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktAccountingVoucherHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktAccountingVoucherHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 accountingvoucherheader 实体翻译...", tenantCode);

        foreach (var item in GetAccountingVoucherHeaderTranslations())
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

        TaktLogger.Information("TaktAccountingVoucherHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktAccountingVoucherHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.accountingvoucherheader._self / entity.accountingvoucherheader.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetAccountingVoucherHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.accountingvoucherheader._self
            new CultureLineSeedItem("entity.accountingvoucherheader._self", "en-US", "Accounting Voucher Header Information_us", "实体名称"),
            // entity.accountingvoucherheader._self
            new CultureLineSeedItem("entity.accountingvoucherheader._self", "ja-JP", "会计凭证主表信息_jp", "实体名称"),
            // entity.accountingvoucherheader._self
            new CultureLineSeedItem("entity.accountingvoucherheader._self", "zh-CN", "会计凭证主表信息", "实体名称"),
            // entity.accountingvoucherheader._self
            new CultureLineSeedItem("entity.accountingvoucherheader._self", "zh-HK", "会计凭证主表信息_hk", "实体名称"),

            // entity.accountingvoucherheader.accountingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvouchercode", "en-US", "凭证编号_us", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）"),
            // entity.accountingvoucherheader.accountingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvouchercode", "ja-JP", "凭证编号_jp", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）"),
            // entity.accountingvoucherheader.accountingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvouchercode", "zh-CN", "凭证编号", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）"),
            // entity.accountingvoucherheader.accountingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvouchercode", "zh-HK", "凭证编号_hk", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）"),

            // entity.accountingvoucherheader.accountingvouchertype
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvouchertype", "en-US", "凭证类型_us", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.accountingvoucherheader.accountingvouchertype
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvouchertype", "ja-JP", "凭证类型_jp", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.accountingvoucherheader.accountingvouchertype
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvouchertype", "zh-CN", "凭证类型", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.accountingvoucherheader.accountingvouchertype
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvouchertype", "zh-HK", "凭证类型_hk", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),

            // entity.accountingvoucherheader.controllingareacode
            new CultureLineSeedItem("entity.accountingvoucherheader.controllingareacode", "en-US", "控制范围_us", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),
            // entity.accountingvoucherheader.controllingareacode
            new CultureLineSeedItem("entity.accountingvoucherheader.controllingareacode", "ja-JP", "控制范围_jp", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),
            // entity.accountingvoucherheader.controllingareacode
            new CultureLineSeedItem("entity.accountingvoucherheader.controllingareacode", "zh-CN", "控制范围", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),
            // entity.accountingvoucherheader.controllingareacode
            new CultureLineSeedItem("entity.accountingvoucherheader.controllingareacode", "zh-HK", "控制范围_hk", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),

            // entity.accountingvoucherheader.periodcode
            new CultureLineSeedItem("entity.accountingvoucherheader.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；Length=7）"),
            // entity.accountingvoucherheader.periodcode
            new CultureLineSeedItem("entity.accountingvoucherheader.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；Length=7）"),
            // entity.accountingvoucherheader.periodcode
            new CultureLineSeedItem("entity.accountingvoucherheader.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；Length=7）"),
            // entity.accountingvoucherheader.periodcode
            new CultureLineSeedItem("entity.accountingvoucherheader.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；Length=7）"),

            // entity.accountingvoucherheader.documentdate
            new CultureLineSeedItem("entity.accountingvoucherheader.documentdate", "en-US", "凭证日期_us", "凭证日期（业务制单日）"),
            // entity.accountingvoucherheader.documentdate
            new CultureLineSeedItem("entity.accountingvoucherheader.documentdate", "ja-JP", "凭证日期_jp", "凭证日期（业务制单日）"),
            // entity.accountingvoucherheader.documentdate
            new CultureLineSeedItem("entity.accountingvoucherheader.documentdate", "zh-CN", "凭证日期", "凭证日期（业务制单日）"),
            // entity.accountingvoucherheader.documentdate
            new CultureLineSeedItem("entity.accountingvoucherheader.documentdate", "zh-HK", "凭证日期_hk", "凭证日期（业务制单日）"),

            // entity.accountingvoucherheader.postingdate
            new CultureLineSeedItem("entity.accountingvoucherheader.postingdate", "en-US", "过帐日期_us", "过帐日期"),
            // entity.accountingvoucherheader.postingdate
            new CultureLineSeedItem("entity.accountingvoucherheader.postingdate", "ja-JP", "过帐日期_jp", "过帐日期"),
            // entity.accountingvoucherheader.postingdate
            new CultureLineSeedItem("entity.accountingvoucherheader.postingdate", "zh-CN", "过帐日期", "过帐日期"),
            // entity.accountingvoucherheader.postingdate
            new CultureLineSeedItem("entity.accountingvoucherheader.postingdate", "zh-HK", "过帐日期_hk", "过帐日期"),

            // entity.accountingvoucherheader.voucheramount
            new CultureLineSeedItem("entity.accountingvoucherheader.voucheramount", "en-US", "凭证金额_us", "凭证金额"),
            // entity.accountingvoucherheader.voucheramount
            new CultureLineSeedItem("entity.accountingvoucherheader.voucheramount", "ja-JP", "凭证金额_jp", "凭证金额"),
            // entity.accountingvoucherheader.voucheramount
            new CultureLineSeedItem("entity.accountingvoucherheader.voucheramount", "zh-CN", "凭证金额", "凭证金额"),
            // entity.accountingvoucherheader.voucheramount
            new CultureLineSeedItem("entity.accountingvoucherheader.voucheramount", "zh-HK", "凭证金额_hk", "凭证金额"),

            // entity.accountingvoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherheader.vouchercurrencycode", "en-US", "凭证货币_us", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherheader.vouchercurrencycode", "ja-JP", "凭证货币_jp", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherheader.vouchercurrencycode", "zh-CN", "凭证货币", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherheader.vouchercurrencycode", "zh-HK", "凭证货币_hk", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.accountingvoucherheader.exchangerate
            new CultureLineSeedItem("entity.accountingvoucherheader.exchangerate", "en-US", "汇率_us", "汇率（对本位币；本币凭证为 1）"),
            // entity.accountingvoucherheader.exchangerate
            new CultureLineSeedItem("entity.accountingvoucherheader.exchangerate", "ja-JP", "汇率_jp", "汇率（对本位币；本币凭证为 1）"),
            // entity.accountingvoucherheader.exchangerate
            new CultureLineSeedItem("entity.accountingvoucherheader.exchangerate", "zh-CN", "汇率", "汇率（对本位币；本币凭证为 1）"),
            // entity.accountingvoucherheader.exchangerate
            new CultureLineSeedItem("entity.accountingvoucherheader.exchangerate", "zh-HK", "汇率_hk", "汇率（对本位币；本币凭证为 1）"),

            // entity.accountingvoucherheader.exchangeratetype
            new CultureLineSeedItem("entity.accountingvoucherheader.exchangeratetype", "en-US", "汇率类型_us", "汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）"),
            // entity.accountingvoucherheader.exchangeratetype
            new CultureLineSeedItem("entity.accountingvoucherheader.exchangeratetype", "ja-JP", "汇率类型_jp", "汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）"),
            // entity.accountingvoucherheader.exchangeratetype
            new CultureLineSeedItem("entity.accountingvoucherheader.exchangeratetype", "zh-CN", "汇率类型", "汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）"),
            // entity.accountingvoucherheader.exchangeratetype
            new CultureLineSeedItem("entity.accountingvoucherheader.exchangeratetype", "zh-HK", "汇率类型_hk", "汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）"),

            // entity.accountingvoucherheader.referencecode
            new CultureLineSeedItem("entity.accountingvoucherheader.referencecode", "en-US", "参照_us", "参照（Length=40）"),
            // entity.accountingvoucherheader.referencecode
            new CultureLineSeedItem("entity.accountingvoucherheader.referencecode", "ja-JP", "参照_jp", "参照（Length=40）"),
            // entity.accountingvoucherheader.referencecode
            new CultureLineSeedItem("entity.accountingvoucherheader.referencecode", "zh-CN", "参照", "参照（Length=40）"),
            // entity.accountingvoucherheader.referencecode
            new CultureLineSeedItem("entity.accountingvoucherheader.referencecode", "zh-HK", "参照_hk", "参照（Length=40）"),

            // entity.accountingvoucherheader.headertext
            new CultureLineSeedItem("entity.accountingvoucherheader.headertext", "en-US", "凭证抬头文本_us", "凭证抬头文本"),
            // entity.accountingvoucherheader.headertext
            new CultureLineSeedItem("entity.accountingvoucherheader.headertext", "ja-JP", "凭证抬头文本_jp", "凭证抬头文本"),
            // entity.accountingvoucherheader.headertext
            new CultureLineSeedItem("entity.accountingvoucherheader.headertext", "zh-CN", "凭证抬头文本", "凭证抬头文本"),
            // entity.accountingvoucherheader.headertext
            new CultureLineSeedItem("entity.accountingvoucherheader.headertext", "zh-HK", "凭证抬头文本_hk", "凭证抬头文本"),

            // entity.accountingvoucherheader.amount
            new CultureLineSeedItem("entity.accountingvoucherheader.amount", "en-US", "本币金额_us", "本币金额（公司本位币）"),
            // entity.accountingvoucherheader.amount
            new CultureLineSeedItem("entity.accountingvoucherheader.amount", "ja-JP", "本币金额_jp", "本币金额（公司本位币）"),
            // entity.accountingvoucherheader.amount
            new CultureLineSeedItem("entity.accountingvoucherheader.amount", "zh-CN", "本币金额", "本币金额（公司本位币）"),
            // entity.accountingvoucherheader.amount
            new CultureLineSeedItem("entity.accountingvoucherheader.amount", "zh-HK", "本币金额_hk", "本币金额（公司本位币）"),

            // entity.accountingvoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.accountingvoucherheader.basecurrencycode", "en-US", "本位货币_us", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.accountingvoucherheader.basecurrencycode", "ja-JP", "本位货币_jp", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.accountingvoucherheader.basecurrencycode", "zh-CN", "本位货币", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.accountingvoucherheader.basecurrencycode", "zh-HK", "本位货币_hk", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.accountingvoucherheader.iscalculatetax
            new CultureLineSeedItem("entity.accountingvoucherheader.iscalculatetax", "en-US", "计算税额_us", "计算税额（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherheader.iscalculatetax
            new CultureLineSeedItem("entity.accountingvoucherheader.iscalculatetax", "ja-JP", "计算税额_jp", "计算税额（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherheader.iscalculatetax
            new CultureLineSeedItem("entity.accountingvoucherheader.iscalculatetax", "zh-CN", "计算税额", "计算税额（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherheader.iscalculatetax
            new CultureLineSeedItem("entity.accountingvoucherheader.iscalculatetax", "zh-HK", "计算税额_hk", "计算税额（字典 sys_yes_no；0=否 1=是）"),

            // entity.accountingvoucherheader.istaxdetailchanged
            new CultureLineSeedItem("entity.accountingvoucherheader.istaxdetailchanged", "en-US", "税细目更改_us", "税细目更改（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherheader.istaxdetailchanged
            new CultureLineSeedItem("entity.accountingvoucherheader.istaxdetailchanged", "ja-JP", "税细目更改_jp", "税细目更改（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherheader.istaxdetailchanged
            new CultureLineSeedItem("entity.accountingvoucherheader.istaxdetailchanged", "zh-CN", "税细目更改", "税细目更改（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherheader.istaxdetailchanged
            new CultureLineSeedItem("entity.accountingvoucherheader.istaxdetailchanged", "zh-HK", "税细目更改_hk", "税细目更改（字典 sys_yes_no；0=否 1=是）"),

            // entity.accountingvoucherheader.isreversal
            new CultureLineSeedItem("entity.accountingvoucherheader.isreversal", "en-US", "冲销标记_us", "冲销标记（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherheader.isreversal
            new CultureLineSeedItem("entity.accountingvoucherheader.isreversal", "ja-JP", "冲销标记_jp", "冲销标记（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherheader.isreversal
            new CultureLineSeedItem("entity.accountingvoucherheader.isreversal", "zh-CN", "冲销标记", "冲销标记（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherheader.isreversal
            new CultureLineSeedItem("entity.accountingvoucherheader.isreversal", "zh-HK", "冲销标记_hk", "冲销标记（字典 sys_yes_no；0=否 1=是）"),

            // entity.accountingvoucherheader.reversalreason
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalreason", "en-US", "冲销原因_us", "冲销原因（Length=2）"),
            // entity.accountingvoucherheader.reversalreason
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalreason", "ja-JP", "冲销原因_jp", "冲销原因（Length=2）"),
            // entity.accountingvoucherheader.reversalreason
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalreason", "zh-CN", "冲销原因", "冲销原因（Length=2）"),
            // entity.accountingvoucherheader.reversalreason
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalreason", "zh-HK", "冲销原因_hk", "冲销原因（Length=2）"),

            // entity.accountingvoucherheader.reversalindicator
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalindicator", "en-US", "冲销标识_us", "冲销标识（Length=40）"),
            // entity.accountingvoucherheader.reversalindicator
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalindicator", "ja-JP", "冲销标识_jp", "冲销标识（Length=40）"),
            // entity.accountingvoucherheader.reversalindicator
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalindicator", "zh-CN", "冲销标识", "冲销标识（Length=40）"),
            // entity.accountingvoucherheader.reversalindicator
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalindicator", "zh-HK", "冲销标识_hk", "冲销标识（Length=40）"),

            // entity.accountingvoucherheader.reversalabout
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalabout", "en-US", "冲销关于_us", "冲销关于（Length=40）"),
            // entity.accountingvoucherheader.reversalabout
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalabout", "ja-JP", "冲销关于_jp", "冲销关于（Length=40）"),
            // entity.accountingvoucherheader.reversalabout
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalabout", "zh-CN", "冲销关于", "冲销关于（Length=40）"),
            // entity.accountingvoucherheader.reversalabout
            new CultureLineSeedItem("entity.accountingvoucherheader.reversalabout", "zh-HK", "冲销关于_hk", "冲销关于（Length=40）"),

            // entity.accountingvoucherheader.referencetransaction
            new CultureLineSeedItem("entity.accountingvoucherheader.referencetransaction", "en-US", "参考交易_us", "参考交易（Length=40）"),
            // entity.accountingvoucherheader.referencetransaction
            new CultureLineSeedItem("entity.accountingvoucherheader.referencetransaction", "ja-JP", "参考交易_jp", "参考交易（Length=40）"),
            // entity.accountingvoucherheader.referencetransaction
            new CultureLineSeedItem("entity.accountingvoucherheader.referencetransaction", "zh-CN", "参考交易", "参考交易（Length=40）"),
            // entity.accountingvoucherheader.referencetransaction
            new CultureLineSeedItem("entity.accountingvoucherheader.referencetransaction", "zh-HK", "参考交易_hk", "参考交易（Length=40）"),

            // entity.accountingvoucherheader.fieldreferencekey
            new CultureLineSeedItem("entity.accountingvoucherheader.fieldreferencekey", "en-US", "字段参考关键_us", "字段参考关键（Length=40）"),
            // entity.accountingvoucherheader.fieldreferencekey
            new CultureLineSeedItem("entity.accountingvoucherheader.fieldreferencekey", "ja-JP", "字段参考关键_jp", "字段参考关键（Length=40）"),
            // entity.accountingvoucherheader.fieldreferencekey
            new CultureLineSeedItem("entity.accountingvoucherheader.fieldreferencekey", "zh-CN", "字段参考关键", "字段参考关键（Length=40）"),
            // entity.accountingvoucherheader.fieldreferencekey
            new CultureLineSeedItem("entity.accountingvoucherheader.fieldreferencekey", "zh-HK", "字段参考关键_hk", "字段参考关键（Length=40）"),

            // entity.accountingvoucherheader.transactioncode
            new CultureLineSeedItem("entity.accountingvoucherheader.transactioncode", "en-US", "TCode_us", "TCode（Length=40）"),
            // entity.accountingvoucherheader.transactioncode
            new CultureLineSeedItem("entity.accountingvoucherheader.transactioncode", "ja-JP", "TCode_jp", "TCode（Length=40）"),
            // entity.accountingvoucherheader.transactioncode
            new CultureLineSeedItem("entity.accountingvoucherheader.transactioncode", "zh-CN", "TCode", "TCode（Length=40）"),
            // entity.accountingvoucherheader.transactioncode
            new CultureLineSeedItem("entity.accountingvoucherheader.transactioncode", "zh-HK", "TCode_hk", "TCode（Length=40）"),

            // entity.accountingvoucherheader.postedby
            new CultureLineSeedItem("entity.accountingvoucherheader.postedby", "en-US", "过账人_us", "过账人（Length=40）"),
            // entity.accountingvoucherheader.postedby
            new CultureLineSeedItem("entity.accountingvoucherheader.postedby", "ja-JP", "过账人_jp", "过账人（Length=40）"),
            // entity.accountingvoucherheader.postedby
            new CultureLineSeedItem("entity.accountingvoucherheader.postedby", "zh-CN", "过账人", "过账人（Length=40）"),
            // entity.accountingvoucherheader.postedby
            new CultureLineSeedItem("entity.accountingvoucherheader.postedby", "zh-HK", "过账人_hk", "过账人（Length=40）"),

            // entity.accountingvoucherheader.accountingvoucherlines
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvoucherlines", "en-US", "会计凭证分录明细列表_us", "会计凭证分录明细列表（主子表关系）"),
            // entity.accountingvoucherheader.accountingvoucherlines
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvoucherlines", "ja-JP", "会计凭证分录明细列表_jp", "会计凭证分录明细列表（主子表关系）"),
            // entity.accountingvoucherheader.accountingvoucherlines
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvoucherlines", "zh-CN", "会计凭证分录明细列表", "会计凭证分录明细列表（主子表关系）"),
            // entity.accountingvoucherheader.accountingvoucherlines
            new CultureLineSeedItem("entity.accountingvoucherheader.accountingvoucherlines", "zh-HK", "会计凭证分录明细列表_hk", "会计凭证分录明细列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Financial";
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
