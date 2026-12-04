// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktPayableVoucherHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPayableVoucherHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPayableVoucherHeader 实体国际化翻译种子（键前缀 entity.payablevoucherheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPayableVoucherHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPayableVoucherHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 payablevoucherheader 实体翻译...", tenantCode);

        foreach (var item in GetPayableVoucherHeaderTranslations())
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

        TaktLogger.Information("TaktPayableVoucherHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPayableVoucherHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.payablevoucherheader._self / entity.payablevoucherheader.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPayableVoucherHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.payablevoucherheader._self
            new CultureLineSeedItem("entity.payablevoucherheader._self", "en-US", "Payable Voucher Header Information_us", "实体名称"),
            // entity.payablevoucherheader._self
            new CultureLineSeedItem("entity.payablevoucherheader._self", "ja-JP", "应付凭证主表信息_jp", "实体名称"),
            // entity.payablevoucherheader._self
            new CultureLineSeedItem("entity.payablevoucherheader._self", "zh-CN", "应付凭证主表信息", "实体名称"),
            // entity.payablevoucherheader._self
            new CultureLineSeedItem("entity.payablevoucherheader._self", "zh-HK", "应付凭证主表信息_hk", "实体名称"),

            // entity.payablevoucherheader.payablevouchercode
            new CultureLineSeedItem("entity.payablevoucherheader.payablevouchercode", "en-US", "凭证编号_us", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）"),
            // entity.payablevoucherheader.payablevouchercode
            new CultureLineSeedItem("entity.payablevoucherheader.payablevouchercode", "ja-JP", "凭证编号_jp", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）"),
            // entity.payablevoucherheader.payablevouchercode
            new CultureLineSeedItem("entity.payablevoucherheader.payablevouchercode", "zh-CN", "凭证编号", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）"),
            // entity.payablevoucherheader.payablevouchercode
            new CultureLineSeedItem("entity.payablevoucherheader.payablevouchercode", "zh-HK", "凭证编号_hk", "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）"),

            // entity.payablevoucherheader.linenumber
            new CultureLineSeedItem("entity.payablevoucherheader.linenumber", "en-US", "行项目_us", "行项目（项号/序号，固定步长=10）"),
            // entity.payablevoucherheader.linenumber
            new CultureLineSeedItem("entity.payablevoucherheader.linenumber", "ja-JP", "行项目_jp", "行项目（项号/序号，固定步长=10）"),
            // entity.payablevoucherheader.linenumber
            new CultureLineSeedItem("entity.payablevoucherheader.linenumber", "zh-CN", "行项目", "行项目（项号/序号，固定步长=10）"),
            // entity.payablevoucherheader.linenumber
            new CultureLineSeedItem("entity.payablevoucherheader.linenumber", "zh-HK", "行项目_hk", "行项目（项号/序号，固定步长=10）"),

            // entity.payablevoucherheader.suppliercode
            new CultureLineSeedItem("entity.payablevoucherheader.suppliercode", "en-US", "供应商_us", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.payablevoucherheader.suppliercode
            new CultureLineSeedItem("entity.payablevoucherheader.suppliercode", "ja-JP", "供应商_jp", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.payablevoucherheader.suppliercode
            new CultureLineSeedItem("entity.payablevoucherheader.suppliercode", "zh-CN", "供应商", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.payablevoucherheader.suppliercode
            new CultureLineSeedItem("entity.payablevoucherheader.suppliercode", "zh-HK", "供应商_hk", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),

            // entity.payablevoucherheader.referencecode
            new CultureLineSeedItem("entity.payablevoucherheader.referencecode", "en-US", "参照_us", "参照（外部单号/冲销源等；Length=40）"),
            // entity.payablevoucherheader.referencecode
            new CultureLineSeedItem("entity.payablevoucherheader.referencecode", "ja-JP", "参照_jp", "参照（外部单号/冲销源等；Length=40）"),
            // entity.payablevoucherheader.referencecode
            new CultureLineSeedItem("entity.payablevoucherheader.referencecode", "zh-CN", "参照", "参照（外部单号/冲销源等；Length=40）"),
            // entity.payablevoucherheader.referencecode
            new CultureLineSeedItem("entity.payablevoucherheader.referencecode", "zh-HK", "参照_hk", "参照（外部单号/冲销源等；Length=40）"),

            // entity.payablevoucherheader.payablevouchertype
            new CultureLineSeedItem("entity.payablevoucherheader.payablevouchertype", "en-US", "凭证类型_us", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.payablevoucherheader.payablevouchertype
            new CultureLineSeedItem("entity.payablevoucherheader.payablevouchertype", "ja-JP", "凭证类型_jp", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.payablevoucherheader.payablevouchertype
            new CultureLineSeedItem("entity.payablevoucherheader.payablevouchertype", "zh-CN", "凭证类型", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.payablevoucherheader.payablevouchertype
            new CultureLineSeedItem("entity.payablevoucherheader.payablevouchertype", "zh-HK", "凭证类型_hk", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),

            // entity.payablevoucherheader.controllingareacode
            new CultureLineSeedItem("entity.payablevoucherheader.controllingareacode", "en-US", "控制范围_us", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),
            // entity.payablevoucherheader.controllingareacode
            new CultureLineSeedItem("entity.payablevoucherheader.controllingareacode", "ja-JP", "控制范围_jp", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),
            // entity.payablevoucherheader.controllingareacode
            new CultureLineSeedItem("entity.payablevoucherheader.controllingareacode", "zh-CN", "控制范围", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),
            // entity.payablevoucherheader.controllingareacode
            new CultureLineSeedItem("entity.payablevoucherheader.controllingareacode", "zh-HK", "控制范围_hk", "控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）"),

            // entity.payablevoucherheader.periodcode
            new CultureLineSeedItem("entity.payablevoucherheader.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；Length=7）"),
            // entity.payablevoucherheader.periodcode
            new CultureLineSeedItem("entity.payablevoucherheader.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；Length=7）"),
            // entity.payablevoucherheader.periodcode
            new CultureLineSeedItem("entity.payablevoucherheader.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；Length=7）"),
            // entity.payablevoucherheader.periodcode
            new CultureLineSeedItem("entity.payablevoucherheader.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；Length=7）"),

            // entity.payablevoucherheader.documentdate
            new CultureLineSeedItem("entity.payablevoucherheader.documentdate", "en-US", "凭证日期_us", "凭证日期（业务制单日）"),
            // entity.payablevoucherheader.documentdate
            new CultureLineSeedItem("entity.payablevoucherheader.documentdate", "ja-JP", "凭证日期_jp", "凭证日期（业务制单日）"),
            // entity.payablevoucherheader.documentdate
            new CultureLineSeedItem("entity.payablevoucherheader.documentdate", "zh-CN", "凭证日期", "凭证日期（业务制单日）"),
            // entity.payablevoucherheader.documentdate
            new CultureLineSeedItem("entity.payablevoucherheader.documentdate", "zh-HK", "凭证日期_hk", "凭证日期（业务制单日）"),

            // entity.payablevoucherheader.postingdate
            new CultureLineSeedItem("entity.payablevoucherheader.postingdate", "en-US", "过帐日期_us", "过帐日期"),
            // entity.payablevoucherheader.postingdate
            new CultureLineSeedItem("entity.payablevoucherheader.postingdate", "ja-JP", "过帐日期_jp", "过帐日期"),
            // entity.payablevoucherheader.postingdate
            new CultureLineSeedItem("entity.payablevoucherheader.postingdate", "zh-CN", "过帐日期", "过帐日期"),
            // entity.payablevoucherheader.postingdate
            new CultureLineSeedItem("entity.payablevoucherheader.postingdate", "zh-HK", "过帐日期_hk", "过帐日期"),

            // entity.payablevoucherheader.debitcreditindicator
            new CultureLineSeedItem("entity.payablevoucherheader.debitcreditindicator", "en-US", "借贷标识_us", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.payablevoucherheader.debitcreditindicator
            new CultureLineSeedItem("entity.payablevoucherheader.debitcreditindicator", "ja-JP", "借贷标识_jp", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.payablevoucherheader.debitcreditindicator
            new CultureLineSeedItem("entity.payablevoucherheader.debitcreditindicator", "zh-CN", "借贷标识", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.payablevoucherheader.debitcreditindicator
            new CultureLineSeedItem("entity.payablevoucherheader.debitcreditindicator", "zh-HK", "借贷标识_hk", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),

            // entity.payablevoucherheader.amount
            new CultureLineSeedItem("entity.payablevoucherheader.amount", "en-US", "本币金额_us", "本币金额（公司本位币）"),
            // entity.payablevoucherheader.amount
            new CultureLineSeedItem("entity.payablevoucherheader.amount", "ja-JP", "本币金额_jp", "本币金额（公司本位币）"),
            // entity.payablevoucherheader.amount
            new CultureLineSeedItem("entity.payablevoucherheader.amount", "zh-CN", "本币金额", "本币金额（公司本位币）"),
            // entity.payablevoucherheader.amount
            new CultureLineSeedItem("entity.payablevoucherheader.amount", "zh-HK", "本币金额_hk", "本币金额（公司本位币）"),

            // entity.payablevoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.basecurrencycode", "en-US", "本位货币_us", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.basecurrencycode", "ja-JP", "本位货币_jp", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.basecurrencycode", "zh-CN", "本位货币", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherheader.basecurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.basecurrencycode", "zh-HK", "本位货币_hk", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.payablevoucherheader.voucheramount
            new CultureLineSeedItem("entity.payablevoucherheader.voucheramount", "en-US", "凭证金额_us", "凭证金额"),
            // entity.payablevoucherheader.voucheramount
            new CultureLineSeedItem("entity.payablevoucherheader.voucheramount", "ja-JP", "凭证金额_jp", "凭证金额"),
            // entity.payablevoucherheader.voucheramount
            new CultureLineSeedItem("entity.payablevoucherheader.voucheramount", "zh-CN", "凭证金额", "凭证金额"),
            // entity.payablevoucherheader.voucheramount
            new CultureLineSeedItem("entity.payablevoucherheader.voucheramount", "zh-HK", "凭证金额_hk", "凭证金额"),

            // entity.payablevoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.vouchercurrencycode", "en-US", "凭证货币_us", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.vouchercurrencycode", "ja-JP", "凭证货币_jp", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.vouchercurrencycode", "zh-CN", "凭证货币", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherheader.vouchercurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.vouchercurrencycode", "zh-HK", "凭证货币_hk", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.payablevoucherheader.taxcode
            new CultureLineSeedItem("entity.payablevoucherheader.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.payablevoucherheader.taxcode
            new CultureLineSeedItem("entity.payablevoucherheader.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.payablevoucherheader.taxcode
            new CultureLineSeedItem("entity.payablevoucherheader.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.payablevoucherheader.taxcode
            new CultureLineSeedItem("entity.payablevoucherheader.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),

            // entity.payablevoucherheader.taxamount
            new CultureLineSeedItem("entity.payablevoucherheader.taxamount", "en-US", "税额_us", "税额"),
            // entity.payablevoucherheader.taxamount
            new CultureLineSeedItem("entity.payablevoucherheader.taxamount", "ja-JP", "税额_jp", "税额"),
            // entity.payablevoucherheader.taxamount
            new CultureLineSeedItem("entity.payablevoucherheader.taxamount", "zh-CN", "税额", "税额"),
            // entity.payablevoucherheader.taxamount
            new CultureLineSeedItem("entity.payablevoucherheader.taxamount", "zh-HK", "税额_hk", "税额"),

            // entity.payablevoucherheader.headertext
            new CultureLineSeedItem("entity.payablevoucherheader.headertext", "en-US", "文本_us", "文本"),
            // entity.payablevoucherheader.headertext
            new CultureLineSeedItem("entity.payablevoucherheader.headertext", "ja-JP", "文本_jp", "文本"),
            // entity.payablevoucherheader.headertext
            new CultureLineSeedItem("entity.payablevoucherheader.headertext", "zh-CN", "文本", "文本"),
            // entity.payablevoucherheader.headertext
            new CultureLineSeedItem("entity.payablevoucherheader.headertext", "zh-HK", "文本_hk", "文本"),

            // entity.payablevoucherheader.accounttitlecode
            new CultureLineSeedItem("entity.payablevoucherheader.accounttitlecode", "en-US", "总账科目_us", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.payablevoucherheader.accounttitlecode
            new CultureLineSeedItem("entity.payablevoucherheader.accounttitlecode", "ja-JP", "总账科目_jp", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.payablevoucherheader.accounttitlecode
            new CultureLineSeedItem("entity.payablevoucherheader.accounttitlecode", "zh-CN", "总账科目", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.payablevoucherheader.accounttitlecode
            new CultureLineSeedItem("entity.payablevoucherheader.accounttitlecode", "zh-HK", "总账科目_hk", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),

            // entity.payablevoucherheader.accounttitlename
            new CultureLineSeedItem("entity.payablevoucherheader.accounttitlename", "en-US", "总账科目名称_us", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.payablevoucherheader.accounttitlename
            new CultureLineSeedItem("entity.payablevoucherheader.accounttitlename", "ja-JP", "总账科目名称_jp", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.payablevoucherheader.accounttitlename
            new CultureLineSeedItem("entity.payablevoucherheader.accounttitlename", "zh-CN", "总账科目名称", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.payablevoucherheader.accounttitlename
            new CultureLineSeedItem("entity.payablevoucherheader.accounttitlename", "zh-HK", "总账科目名称_hk", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),

            // entity.payablevoucherheader.generalledgeramount
            new CultureLineSeedItem("entity.payablevoucherheader.generalledgeramount", "en-US", "总帐金额_us", "总帐金额（计入总账的金额）"),
            // entity.payablevoucherheader.generalledgeramount
            new CultureLineSeedItem("entity.payablevoucherheader.generalledgeramount", "ja-JP", "总帐金额_jp", "总帐金额（计入总账的金额）"),
            // entity.payablevoucherheader.generalledgeramount
            new CultureLineSeedItem("entity.payablevoucherheader.generalledgeramount", "zh-CN", "总帐金额", "总帐金额（计入总账的金额）"),
            // entity.payablevoucherheader.generalledgeramount
            new CultureLineSeedItem("entity.payablevoucherheader.generalledgeramount", "zh-HK", "总帐金额_hk", "总帐金额（计入总账的金额）"),

            // entity.payablevoucherheader.generalledgercurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.generalledgercurrencycode", "en-US", "总帐货币_us", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherheader.generalledgercurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.generalledgercurrencycode", "ja-JP", "总帐货币_jp", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherheader.generalledgercurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.generalledgercurrencycode", "zh-CN", "总帐货币", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherheader.generalledgercurrencycode
            new CultureLineSeedItem("entity.payablevoucherheader.generalledgercurrencycode", "zh-HK", "总帐货币_hk", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.payablevoucherheader.paymentterms
            new CultureLineSeedItem("entity.payablevoucherheader.paymentterms", "en-US", "付款条件_us", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.payablevoucherheader.paymentterms
            new CultureLineSeedItem("entity.payablevoucherheader.paymentterms", "ja-JP", "付款条件_jp", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.payablevoucherheader.paymentterms
            new CultureLineSeedItem("entity.payablevoucherheader.paymentterms", "zh-CN", "付款条件", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.payablevoucherheader.paymentterms
            new CultureLineSeedItem("entity.payablevoucherheader.paymentterms", "zh-HK", "付款条件_hk", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),

            // entity.payablevoucherheader.paymentmethod
            new CultureLineSeedItem("entity.payablevoucherheader.paymentmethod", "en-US", "付款方式_us", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.payablevoucherheader.paymentmethod
            new CultureLineSeedItem("entity.payablevoucherheader.paymentmethod", "ja-JP", "付款方式_jp", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.payablevoucherheader.paymentmethod
            new CultureLineSeedItem("entity.payablevoucherheader.paymentmethod", "zh-CN", "付款方式", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.payablevoucherheader.paymentmethod
            new CultureLineSeedItem("entity.payablevoucherheader.paymentmethod", "zh-HK", "付款方式_hk", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),

            // entity.payablevoucherheader.isvoucherarchived
            new CultureLineSeedItem("entity.payablevoucherheader.isvoucherarchived", "en-US", "凭证已存档_us", "凭证已存档（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherheader.isvoucherarchived
            new CultureLineSeedItem("entity.payablevoucherheader.isvoucherarchived", "ja-JP", "凭证已存档_jp", "凭证已存档（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherheader.isvoucherarchived
            new CultureLineSeedItem("entity.payablevoucherheader.isvoucherarchived", "zh-CN", "凭证已存档", "凭证已存档（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherheader.isvoucherarchived
            new CultureLineSeedItem("entity.payablevoucherheader.isvoucherarchived", "zh-HK", "凭证已存档_hk", "凭证已存档（字典 sys_yes_no；0=否 1=是）"),

            // entity.payablevoucherheader.isreverseposting
            new CultureLineSeedItem("entity.payablevoucherheader.isreverseposting", "en-US", "反记帐_us", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherheader.isreverseposting
            new CultureLineSeedItem("entity.payablevoucherheader.isreverseposting", "ja-JP", "反记帐_jp", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherheader.isreverseposting
            new CultureLineSeedItem("entity.payablevoucherheader.isreverseposting", "zh-CN", "反记帐", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherheader.isreverseposting
            new CultureLineSeedItem("entity.payablevoucherheader.isreverseposting", "zh-HK", "反记帐_hk", "反记帐（字典 sys_yes_no；0=否 1=是）"),

            // entity.payablevoucherheader.assignment
            new CultureLineSeedItem("entity.payablevoucherheader.assignment", "en-US", "分配_us", "分配（Length=40）"),
            // entity.payablevoucherheader.assignment
            new CultureLineSeedItem("entity.payablevoucherheader.assignment", "ja-JP", "分配_jp", "分配（Length=40）"),
            // entity.payablevoucherheader.assignment
            new CultureLineSeedItem("entity.payablevoucherheader.assignment", "zh-CN", "分配", "分配（Length=40）"),
            // entity.payablevoucherheader.assignment
            new CultureLineSeedItem("entity.payablevoucherheader.assignment", "zh-HK", "分配_hk", "分配（Length=40）"),

            // entity.payablevoucherheader.payablevoucherlines
            new CultureLineSeedItem("entity.payablevoucherheader.payablevoucherlines", "en-US", "应付凭证分录明细列表_us", "应付凭证分录明细列表（主子表关系）"),
            // entity.payablevoucherheader.payablevoucherlines
            new CultureLineSeedItem("entity.payablevoucherheader.payablevoucherlines", "ja-JP", "应付凭证分录明细列表_jp", "应付凭证分录明细列表（主子表关系）"),
            // entity.payablevoucherheader.payablevoucherlines
            new CultureLineSeedItem("entity.payablevoucherheader.payablevoucherlines", "zh-CN", "应付凭证分录明细列表", "应付凭证分录明细列表（主子表关系）"),
            // entity.payablevoucherheader.payablevoucherlines
            new CultureLineSeedItem("entity.payablevoucherheader.payablevoucherlines", "zh-HK", "应付凭证分录明细列表_hk", "应付凭证分录明细列表（主子表关系）"),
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
