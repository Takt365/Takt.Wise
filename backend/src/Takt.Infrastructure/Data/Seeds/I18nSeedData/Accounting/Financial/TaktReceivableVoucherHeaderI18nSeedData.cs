// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktReceivableVoucherHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktReceivableVoucherHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktReceivableVoucherHeader 实体国际化翻译种子（键前缀 entity.receivablevoucherheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktReceivableVoucherHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktReceivableVoucherHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 receivablevoucherheader 实体翻译...", tenantCode);

        foreach (var item in GetReceivableVoucherHeaderTranslations())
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

        TaktLogger.Information("TaktReceivableVoucherHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktReceivableVoucherHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.receivablevoucherheader._self / entity.receivablevoucherheader.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetReceivableVoucherHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.receivablevoucherheader._self
            new CultureLineSeedItem("entity.receivablevoucherheader._self", "en-US", "Receivable Voucher Header Information_us", "实体名称"),
            // entity.receivablevoucherheader._self
            new CultureLineSeedItem("entity.receivablevoucherheader._self", "ja-JP", "应收凭证主表信息_jp", "实体名称"),
            // entity.receivablevoucherheader._self
            new CultureLineSeedItem("entity.receivablevoucherheader._self", "zh-CN", "应收凭证主表信息", "实体名称"),
            // entity.receivablevoucherheader._self
            new CultureLineSeedItem("entity.receivablevoucherheader._self", "zh-HK", "应收凭证主表信息_hk", "实体名称"),

            // entity.receivablevoucherheader.receivablevouchercode
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevouchercode", "en-US", "凭证编号_us", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应收凭证编码规则生成并展示，非手输；单据类型菜单：应收凭证）"),
            // entity.receivablevoucherheader.receivablevouchercode
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevouchercode", "ja-JP", "凭证编号_jp", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应收凭证编码规则生成并展示，非手输；单据类型菜单：应收凭证）"),
            // entity.receivablevoucherheader.receivablevouchercode
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevouchercode", "zh-CN", "凭证编号", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应收凭证编码规则生成并展示，非手输；单据类型菜单：应收凭证）"),
            // entity.receivablevoucherheader.receivablevouchercode
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevouchercode", "zh-HK", "凭证编号_hk", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应收凭证编码规则生成并展示，非手输；单据类型菜单：应收凭证）"),

            // entity.receivablevoucherheader.linenumber
            new CultureLineSeedItem("entity.receivablevoucherheader.linenumber", "en-US", "行项目_us", "行项目（项号/序号，固定步长=10）"),
            // entity.receivablevoucherheader.linenumber
            new CultureLineSeedItem("entity.receivablevoucherheader.linenumber", "ja-JP", "行项目_jp", "行项目（项号/序号，固定步长=10）"),
            // entity.receivablevoucherheader.linenumber
            new CultureLineSeedItem("entity.receivablevoucherheader.linenumber", "zh-CN", "行项目", "行项目（项号/序号，固定步长=10）"),
            // entity.receivablevoucherheader.linenumber
            new CultureLineSeedItem("entity.receivablevoucherheader.linenumber", "zh-HK", "行项目_hk", "行项目（项号/序号，固定步长=10）"),

            // entity.receivablevoucherheader.customercode
            new CultureLineSeedItem("entity.receivablevoucherheader.customercode", "en-US", "客户_us", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),
            // entity.receivablevoucherheader.customercode
            new CultureLineSeedItem("entity.receivablevoucherheader.customercode", "ja-JP", "客户_jp", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),
            // entity.receivablevoucherheader.customercode
            new CultureLineSeedItem("entity.receivablevoucherheader.customercode", "zh-CN", "客户", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),
            // entity.receivablevoucherheader.customercode
            new CultureLineSeedItem("entity.receivablevoucherheader.customercode", "zh-HK", "客户_hk", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),

            // entity.receivablevoucherheader.referencecode
            new CultureLineSeedItem("entity.receivablevoucherheader.referencecode", "en-US", "参照_us", "参照（外部单号/冲销源等；Length=40）"),
            // entity.receivablevoucherheader.referencecode
            new CultureLineSeedItem("entity.receivablevoucherheader.referencecode", "ja-JP", "参照_jp", "参照（外部单号/冲销源等；Length=40）"),
            // entity.receivablevoucherheader.referencecode
            new CultureLineSeedItem("entity.receivablevoucherheader.referencecode", "zh-CN", "参照", "参照（外部单号/冲销源等；Length=40）"),
            // entity.receivablevoucherheader.referencecode
            new CultureLineSeedItem("entity.receivablevoucherheader.referencecode", "zh-HK", "参照_hk", "参照（外部单号/冲销源等；Length=40）"),

            // entity.receivablevoucherheader.receivablevouchertype
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevouchertype", "en-US", "凭证类型_us", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.receivablevoucherheader.receivablevouchertype
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevouchertype", "ja-JP", "凭证类型_jp", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.receivablevoucherheader.receivablevouchertype
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevouchertype", "zh-CN", "凭证类型", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.receivablevoucherheader.receivablevouchertype
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevouchertype", "zh-HK", "凭证类型_hk", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),

            // entity.receivablevoucherheader.controllingareacode
            new CultureLineSeedItem("entity.receivablevoucherheader.controllingareacode", "en-US", "控制范围_us", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),
            // entity.receivablevoucherheader.controllingareacode
            new CultureLineSeedItem("entity.receivablevoucherheader.controllingareacode", "ja-JP", "控制范围_jp", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),
            // entity.receivablevoucherheader.controllingareacode
            new CultureLineSeedItem("entity.receivablevoucherheader.controllingareacode", "zh-CN", "控制范围", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),
            // entity.receivablevoucherheader.controllingareacode
            new CultureLineSeedItem("entity.receivablevoucherheader.controllingareacode", "zh-HK", "控制范围_hk", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),

            // entity.receivablevoucherheader.periodcode
            new CultureLineSeedItem("entity.receivablevoucherheader.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；Length=7）"),
            // entity.receivablevoucherheader.periodcode
            new CultureLineSeedItem("entity.receivablevoucherheader.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；Length=7）"),
            // entity.receivablevoucherheader.periodcode
            new CultureLineSeedItem("entity.receivablevoucherheader.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；Length=7）"),
            // entity.receivablevoucherheader.periodcode
            new CultureLineSeedItem("entity.receivablevoucherheader.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；Length=7）"),

            // entity.receivablevoucherheader.documentdate
            new CultureLineSeedItem("entity.receivablevoucherheader.documentdate", "en-US", "凭证日期_us", "凭证日期（业务制单日）"),
            // entity.receivablevoucherheader.documentdate
            new CultureLineSeedItem("entity.receivablevoucherheader.documentdate", "ja-JP", "凭证日期_jp", "凭证日期（业务制单日）"),
            // entity.receivablevoucherheader.documentdate
            new CultureLineSeedItem("entity.receivablevoucherheader.documentdate", "zh-CN", "凭证日期", "凭证日期（业务制单日）"),
            // entity.receivablevoucherheader.documentdate
            new CultureLineSeedItem("entity.receivablevoucherheader.documentdate", "zh-HK", "凭证日期_hk", "凭证日期（业务制单日）"),

            // entity.receivablevoucherheader.postingdate
            new CultureLineSeedItem("entity.receivablevoucherheader.postingdate", "en-US", "过帐日期_us", "过帐日期"),
            // entity.receivablevoucherheader.postingdate
            new CultureLineSeedItem("entity.receivablevoucherheader.postingdate", "ja-JP", "过帐日期_jp", "过帐日期"),
            // entity.receivablevoucherheader.postingdate
            new CultureLineSeedItem("entity.receivablevoucherheader.postingdate", "zh-CN", "过帐日期", "过帐日期"),
            // entity.receivablevoucherheader.postingdate
            new CultureLineSeedItem("entity.receivablevoucherheader.postingdate", "zh-HK", "过帐日期_hk", "过帐日期"),

            // entity.receivablevoucherheader.debitcreditindicator
            new CultureLineSeedItem("entity.receivablevoucherheader.debitcreditindicator", "en-US", "借贷标识_us", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.receivablevoucherheader.debitcreditindicator
            new CultureLineSeedItem("entity.receivablevoucherheader.debitcreditindicator", "ja-JP", "借贷标识_jp", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.receivablevoucherheader.debitcreditindicator
            new CultureLineSeedItem("entity.receivablevoucherheader.debitcreditindicator", "zh-CN", "借贷标识", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.receivablevoucherheader.debitcreditindicator
            new CultureLineSeedItem("entity.receivablevoucherheader.debitcreditindicator", "zh-HK", "借贷标识_hk", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),

            // entity.receivablevoucherheader.amount
            new CultureLineSeedItem("entity.receivablevoucherheader.amount", "en-US", "本币金额_us", "本币金额（公司本位币）"),
            // entity.receivablevoucherheader.amount
            new CultureLineSeedItem("entity.receivablevoucherheader.amount", "ja-JP", "本币金额_jp", "本币金额（公司本位币）"),
            // entity.receivablevoucherheader.amount
            new CultureLineSeedItem("entity.receivablevoucherheader.amount", "zh-CN", "本币金额", "本币金额（公司本位币）"),
            // entity.receivablevoucherheader.amount
            new CultureLineSeedItem("entity.receivablevoucherheader.amount", "zh-HK", "本币金额_hk", "本币金额（公司本位币）"),

            // entity.receivablevoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.basecurrencycode", "en-US", "本位货币_us", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.basecurrencycode", "ja-JP", "本位货币_jp", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.basecurrencycode", "zh-CN", "本位货币", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.basecurrencycode", "zh-HK", "本位货币_hk", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.receivablevoucherheader.voucheramount
            new CultureLineSeedItem("entity.receivablevoucherheader.voucheramount", "en-US", "凭证金额_us", "凭证金额"),
            // entity.receivablevoucherheader.voucheramount
            new CultureLineSeedItem("entity.receivablevoucherheader.voucheramount", "ja-JP", "凭证金额_jp", "凭证金额"),
            // entity.receivablevoucherheader.voucheramount
            new CultureLineSeedItem("entity.receivablevoucherheader.voucheramount", "zh-CN", "凭证金额", "凭证金额"),
            // entity.receivablevoucherheader.voucheramount
            new CultureLineSeedItem("entity.receivablevoucherheader.voucheramount", "zh-HK", "凭证金额_hk", "凭证金额"),

            // entity.receivablevoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.vouchercurrencycode", "en-US", "凭证货币_us", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.vouchercurrencycode", "ja-JP", "凭证货币_jp", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.vouchercurrencycode", "zh-CN", "凭证货币", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.vouchercurrencycode", "zh-HK", "凭证货币_hk", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.receivablevoucherheader.taxcode
            new CultureLineSeedItem("entity.receivablevoucherheader.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.receivablevoucherheader.taxcode
            new CultureLineSeedItem("entity.receivablevoucherheader.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.receivablevoucherheader.taxcode
            new CultureLineSeedItem("entity.receivablevoucherheader.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.receivablevoucherheader.taxcode
            new CultureLineSeedItem("entity.receivablevoucherheader.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),

            // entity.receivablevoucherheader.taxamount
            new CultureLineSeedItem("entity.receivablevoucherheader.taxamount", "en-US", "税额_us", "税额"),
            // entity.receivablevoucherheader.taxamount
            new CultureLineSeedItem("entity.receivablevoucherheader.taxamount", "ja-JP", "税额_jp", "税额"),
            // entity.receivablevoucherheader.taxamount
            new CultureLineSeedItem("entity.receivablevoucherheader.taxamount", "zh-CN", "税额", "税额"),
            // entity.receivablevoucherheader.taxamount
            new CultureLineSeedItem("entity.receivablevoucherheader.taxamount", "zh-HK", "税额_hk", "税额"),

            // entity.receivablevoucherheader.valuationdifference
            new CultureLineSeedItem("entity.receivablevoucherheader.valuationdifference", "en-US", "估价差额_us", "估价差额"),
            // entity.receivablevoucherheader.valuationdifference
            new CultureLineSeedItem("entity.receivablevoucherheader.valuationdifference", "ja-JP", "估价差额_jp", "估价差额"),
            // entity.receivablevoucherheader.valuationdifference
            new CultureLineSeedItem("entity.receivablevoucherheader.valuationdifference", "zh-CN", "估价差额", "估价差额"),
            // entity.receivablevoucherheader.valuationdifference
            new CultureLineSeedItem("entity.receivablevoucherheader.valuationdifference", "zh-HK", "估价差额_hk", "估价差额"),

            // entity.receivablevoucherheader.headertext
            new CultureLineSeedItem("entity.receivablevoucherheader.headertext", "en-US", "文本_us", "文本"),
            // entity.receivablevoucherheader.headertext
            new CultureLineSeedItem("entity.receivablevoucherheader.headertext", "ja-JP", "文本_jp", "文本"),
            // entity.receivablevoucherheader.headertext
            new CultureLineSeedItem("entity.receivablevoucherheader.headertext", "zh-CN", "文本", "文本"),
            // entity.receivablevoucherheader.headertext
            new CultureLineSeedItem("entity.receivablevoucherheader.headertext", "zh-HK", "文本_hk", "文本"),

            // entity.receivablevoucherheader.accounttitlecode
            new CultureLineSeedItem("entity.receivablevoucherheader.accounttitlecode", "en-US", "总账科目_us", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.receivablevoucherheader.accounttitlecode
            new CultureLineSeedItem("entity.receivablevoucherheader.accounttitlecode", "ja-JP", "总账科目_jp", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.receivablevoucherheader.accounttitlecode
            new CultureLineSeedItem("entity.receivablevoucherheader.accounttitlecode", "zh-CN", "总账科目", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.receivablevoucherheader.accounttitlecode
            new CultureLineSeedItem("entity.receivablevoucherheader.accounttitlecode", "zh-HK", "总账科目_hk", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),

            // entity.receivablevoucherheader.accounttitlename
            new CultureLineSeedItem("entity.receivablevoucherheader.accounttitlename", "en-US", "总账科目名称_us", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.receivablevoucherheader.accounttitlename
            new CultureLineSeedItem("entity.receivablevoucherheader.accounttitlename", "ja-JP", "总账科目名称_jp", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.receivablevoucherheader.accounttitlename
            new CultureLineSeedItem("entity.receivablevoucherheader.accounttitlename", "zh-CN", "总账科目名称", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.receivablevoucherheader.accounttitlename
            new CultureLineSeedItem("entity.receivablevoucherheader.accounttitlename", "zh-HK", "总账科目名称_hk", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),

            // entity.receivablevoucherheader.generalledgeramount
            new CultureLineSeedItem("entity.receivablevoucherheader.generalledgeramount", "en-US", "总帐金额_us", "总帐金额（计入总账的金额）"),
            // entity.receivablevoucherheader.generalledgeramount
            new CultureLineSeedItem("entity.receivablevoucherheader.generalledgeramount", "ja-JP", "总帐金额_jp", "总帐金额（计入总账的金额）"),
            // entity.receivablevoucherheader.generalledgeramount
            new CultureLineSeedItem("entity.receivablevoucherheader.generalledgeramount", "zh-CN", "总帐金额", "总帐金额（计入总账的金额）"),
            // entity.receivablevoucherheader.generalledgeramount
            new CultureLineSeedItem("entity.receivablevoucherheader.generalledgeramount", "zh-HK", "总帐金额_hk", "总帐金额（计入总账的金额）"),

            // entity.receivablevoucherheader.generalledgercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.generalledgercurrencycode", "en-US", "总帐货币_us", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherheader.generalledgercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.generalledgercurrencycode", "ja-JP", "总帐货币_jp", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherheader.generalledgercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.generalledgercurrencycode", "zh-CN", "总帐货币", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherheader.generalledgercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherheader.generalledgercurrencycode", "zh-HK", "总帐货币_hk", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.receivablevoucherheader.paymentterms
            new CultureLineSeedItem("entity.receivablevoucherheader.paymentterms", "en-US", "付款条件_us", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.receivablevoucherheader.paymentterms
            new CultureLineSeedItem("entity.receivablevoucherheader.paymentterms", "ja-JP", "付款条件_jp", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.receivablevoucherheader.paymentterms
            new CultureLineSeedItem("entity.receivablevoucherheader.paymentterms", "zh-CN", "付款条件", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.receivablevoucherheader.paymentterms
            new CultureLineSeedItem("entity.receivablevoucherheader.paymentterms", "zh-HK", "付款条件_hk", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),

            // entity.receivablevoucherheader.paymentmethod
            new CultureLineSeedItem("entity.receivablevoucherheader.paymentmethod", "en-US", "付款方式_us", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.receivablevoucherheader.paymentmethod
            new CultureLineSeedItem("entity.receivablevoucherheader.paymentmethod", "ja-JP", "付款方式_jp", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.receivablevoucherheader.paymentmethod
            new CultureLineSeedItem("entity.receivablevoucherheader.paymentmethod", "zh-CN", "付款方式", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.receivablevoucherheader.paymentmethod
            new CultureLineSeedItem("entity.receivablevoucherheader.paymentmethod", "zh-HK", "付款方式_hk", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),

            // entity.receivablevoucherheader.invoicereferencecode
            new CultureLineSeedItem("entity.receivablevoucherheader.invoicereferencecode", "en-US", "发票参考号_us", "发票参考号（Length=40）"),
            // entity.receivablevoucherheader.invoicereferencecode
            new CultureLineSeedItem("entity.receivablevoucherheader.invoicereferencecode", "ja-JP", "发票参考号_jp", "发票参考号（Length=40）"),
            // entity.receivablevoucherheader.invoicereferencecode
            new CultureLineSeedItem("entity.receivablevoucherheader.invoicereferencecode", "zh-CN", "发票参考号", "发票参考号（Length=40）"),
            // entity.receivablevoucherheader.invoicereferencecode
            new CultureLineSeedItem("entity.receivablevoucherheader.invoicereferencecode", "zh-HK", "发票参考号_hk", "发票参考号（Length=40）"),

            // entity.receivablevoucherheader.invoicereferencelinenumber
            new CultureLineSeedItem("entity.receivablevoucherheader.invoicereferencelinenumber", "en-US", "行项目_us", "发票参考行项目（发票参考号对应的行项目）"),
            // entity.receivablevoucherheader.invoicereferencelinenumber
            new CultureLineSeedItem("entity.receivablevoucherheader.invoicereferencelinenumber", "ja-JP", "行项目_jp", "发票参考行项目（发票参考号对应的行项目）"),
            // entity.receivablevoucherheader.invoicereferencelinenumber
            new CultureLineSeedItem("entity.receivablevoucherheader.invoicereferencelinenumber", "zh-CN", "行项目", "发票参考行项目（发票参考号对应的行项目）"),
            // entity.receivablevoucherheader.invoicereferencelinenumber
            new CultureLineSeedItem("entity.receivablevoucherheader.invoicereferencelinenumber", "zh-HK", "行项目_hk", "发票参考行项目（发票参考号对应的行项目）"),

            // entity.receivablevoucherheader.billingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherheader.billingvouchercode", "en-US", "开票凭证_us", "开票凭证（Length=40）"),
            // entity.receivablevoucherheader.billingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherheader.billingvouchercode", "ja-JP", "开票凭证_jp", "开票凭证（Length=40）"),
            // entity.receivablevoucherheader.billingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherheader.billingvouchercode", "zh-CN", "开票凭证", "开票凭证（Length=40）"),
            // entity.receivablevoucherheader.billingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherheader.billingvouchercode", "zh-HK", "开票凭证_hk", "开票凭证（Length=40）"),

            // entity.receivablevoucherheader.isreverseposting
            new CultureLineSeedItem("entity.receivablevoucherheader.isreverseposting", "en-US", "反记帐_us", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.receivablevoucherheader.isreverseposting
            new CultureLineSeedItem("entity.receivablevoucherheader.isreverseposting", "ja-JP", "反记帐_jp", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.receivablevoucherheader.isreverseposting
            new CultureLineSeedItem("entity.receivablevoucherheader.isreverseposting", "zh-CN", "反记帐", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.receivablevoucherheader.isreverseposting
            new CultureLineSeedItem("entity.receivablevoucherheader.isreverseposting", "zh-HK", "反记帐_hk", "反记帐（字典 sys_yes_no；0=否 1=是）"),

            // entity.receivablevoucherheader.assignment
            new CultureLineSeedItem("entity.receivablevoucherheader.assignment", "en-US", "分配_us", "分配（Length=40）"),
            // entity.receivablevoucherheader.assignment
            new CultureLineSeedItem("entity.receivablevoucherheader.assignment", "ja-JP", "分配_jp", "分配（Length=40）"),
            // entity.receivablevoucherheader.assignment
            new CultureLineSeedItem("entity.receivablevoucherheader.assignment", "zh-CN", "分配", "分配（Length=40）"),
            // entity.receivablevoucherheader.assignment
            new CultureLineSeedItem("entity.receivablevoucherheader.assignment", "zh-HK", "分配_hk", "分配（Length=40）"),

            // entity.receivablevoucherheader.receivablevoucherlines
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevoucherlines", "en-US", "应收凭证分录明细列表_us", "应收凭证分录明细列表（主子表关系）"),
            // entity.receivablevoucherheader.receivablevoucherlines
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevoucherlines", "ja-JP", "应收凭证分录明细列表_jp", "应收凭证分录明细列表（主子表关系）"),
            // entity.receivablevoucherheader.receivablevoucherlines
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevoucherlines", "zh-CN", "应收凭证分录明细列表", "应收凭证分录明细列表（主子表关系）"),
            // entity.receivablevoucherheader.receivablevoucherlines
            new CultureLineSeedItem("entity.receivablevoucherheader.receivablevoucherlines", "zh-HK", "应收凭证分录明细列表_hk", "应收凭证分录明细列表（主子表关系）"),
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
