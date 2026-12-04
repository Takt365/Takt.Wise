// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktReceivableVoucherLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktReceivableVoucherLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktReceivableVoucherLine 实体国际化翻译种子（键前缀 entity.receivablevoucherline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktReceivableVoucherLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktReceivableVoucherLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 receivablevoucherline 实体翻译...", tenantCode);

        foreach (var item in GetReceivableVoucherLineTranslations())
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

        TaktLogger.Information("TaktReceivableVoucherLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktReceivableVoucherLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.receivablevoucherline._self / entity.receivablevoucherline.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetReceivableVoucherLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.receivablevoucherline._self
            new CultureLineSeedItem("entity.receivablevoucherline._self", "en-US", "Receivable Voucher Line Information_us", "实体名称"),
            // entity.receivablevoucherline._self
            new CultureLineSeedItem("entity.receivablevoucherline._self", "ja-JP", "应收凭证分录明细信息_jp", "实体名称"),
            // entity.receivablevoucherline._self
            new CultureLineSeedItem("entity.receivablevoucherline._self", "zh-CN", "应收凭证分录明细信息", "实体名称"),
            // entity.receivablevoucherline._self
            new CultureLineSeedItem("entity.receivablevoucherline._self", "zh-HK", "应收凭证分录明细信息_hk", "实体名称"),

            // entity.receivablevoucherline.receivablevoucherheaderid
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevoucherheaderid", "en-US", "应收凭证主表ID_us", "应收凭证主表 ID（主子表关系）"),
            // entity.receivablevoucherline.receivablevoucherheaderid
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevoucherheaderid", "ja-JP", "应收凭证主表ID_jp", "应收凭证主表 ID（主子表关系）"),
            // entity.receivablevoucherline.receivablevoucherheaderid
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevoucherheaderid", "zh-CN", "应收凭证主表ID", "应收凭证主表 ID（主子表关系）"),
            // entity.receivablevoucherline.receivablevoucherheaderid
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevoucherheaderid", "zh-HK", "应收凭证主表ID_hk", "应收凭证主表 ID（主子表关系）"),

            // entity.receivablevoucherline.receivablevouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevouchercode", "en-US", "凭证编号_us", "凭证编号（与应收凭证主表凭证编号一致；Length=40）"),
            // entity.receivablevoucherline.receivablevouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevouchercode", "ja-JP", "凭证编号_jp", "凭证编号（与应收凭证主表凭证编号一致；Length=40）"),
            // entity.receivablevoucherline.receivablevouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevouchercode", "zh-CN", "凭证编号", "凭证编号（与应收凭证主表凭证编号一致；Length=40）"),
            // entity.receivablevoucherline.receivablevouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevouchercode", "zh-HK", "凭证编号_hk", "凭证编号（与应收凭证主表凭证编号一致；Length=40）"),

            // entity.receivablevoucherline.linenumber
            new CultureLineSeedItem("entity.receivablevoucherline.linenumber", "en-US", "行项目_us", "行项目（项号/序号，固定步长=10）"),
            // entity.receivablevoucherline.linenumber
            new CultureLineSeedItem("entity.receivablevoucherline.linenumber", "ja-JP", "行项目_jp", "行项目（项号/序号，固定步长=10）"),
            // entity.receivablevoucherline.linenumber
            new CultureLineSeedItem("entity.receivablevoucherline.linenumber", "zh-CN", "行项目", "行项目（项号/序号，固定步长=10）"),
            // entity.receivablevoucherline.linenumber
            new CultureLineSeedItem("entity.receivablevoucherline.linenumber", "zh-HK", "行项目_hk", "行项目（项号/序号，固定步长=10）"),

            // entity.receivablevoucherline.customercode
            new CultureLineSeedItem("entity.receivablevoucherline.customercode", "en-US", "客户_us", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),
            // entity.receivablevoucherline.customercode
            new CultureLineSeedItem("entity.receivablevoucherline.customercode", "ja-JP", "客户_jp", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),
            // entity.receivablevoucherline.customercode
            new CultureLineSeedItem("entity.receivablevoucherline.customercode", "zh-CN", "客户", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),
            // entity.receivablevoucherline.customercode
            new CultureLineSeedItem("entity.receivablevoucherline.customercode", "zh-HK", "客户_hk", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),

            // entity.receivablevoucherline.clearingdate
            new CultureLineSeedItem("entity.receivablevoucherline.clearingdate", "en-US", "清帐日期_us", "清帐日期（未清帐为空）"),
            // entity.receivablevoucherline.clearingdate
            new CultureLineSeedItem("entity.receivablevoucherline.clearingdate", "ja-JP", "清帐日期_jp", "清帐日期（未清帐为空）"),
            // entity.receivablevoucherline.clearingdate
            new CultureLineSeedItem("entity.receivablevoucherline.clearingdate", "zh-CN", "清帐日期", "清帐日期（未清帐为空）"),
            // entity.receivablevoucherline.clearingdate
            new CultureLineSeedItem("entity.receivablevoucherline.clearingdate", "zh-HK", "清帐日期_hk", "清帐日期（未清帐为空）"),

            // entity.receivablevoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.clearingvouchercode", "en-US", "清帐凭证_us", "清帐凭证（完成清帐的凭证编码；Length=40）"),
            // entity.receivablevoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.clearingvouchercode", "ja-JP", "清帐凭证_jp", "清帐凭证（完成清帐的凭证编码；Length=40）"),
            // entity.receivablevoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.clearingvouchercode", "zh-CN", "清帐凭证", "清帐凭证（完成清帐的凭证编码；Length=40）"),
            // entity.receivablevoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.clearingvouchercode", "zh-HK", "清帐凭证_hk", "清帐凭证（完成清帐的凭证编码；Length=40）"),

            // entity.receivablevoucherline.assignment
            new CultureLineSeedItem("entity.receivablevoucherline.assignment", "en-US", "分配_us", "分配（Length=40）"),
            // entity.receivablevoucherline.assignment
            new CultureLineSeedItem("entity.receivablevoucherline.assignment", "ja-JP", "分配_jp", "分配（Length=40）"),
            // entity.receivablevoucherline.assignment
            new CultureLineSeedItem("entity.receivablevoucherline.assignment", "zh-CN", "分配", "分配（Length=40）"),
            // entity.receivablevoucherline.assignment
            new CultureLineSeedItem("entity.receivablevoucherline.assignment", "zh-HK", "分配_hk", "分配（Length=40）"),

            // entity.receivablevoucherline.referencecode
            new CultureLineSeedItem("entity.receivablevoucherline.referencecode", "en-US", "参照_us", "参照（外部单号/冲销源等；Length=40）"),
            // entity.receivablevoucherline.referencecode
            new CultureLineSeedItem("entity.receivablevoucherline.referencecode", "ja-JP", "参照_jp", "参照（外部单号/冲销源等；Length=40）"),
            // entity.receivablevoucherline.referencecode
            new CultureLineSeedItem("entity.receivablevoucherline.referencecode", "zh-CN", "参照", "参照（外部单号/冲销源等；Length=40）"),
            // entity.receivablevoucherline.referencecode
            new CultureLineSeedItem("entity.receivablevoucherline.referencecode", "zh-HK", "参照_hk", "参照（外部单号/冲销源等；Length=40）"),

            // entity.receivablevoucherline.receivablevouchertype
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevouchertype", "en-US", "凭证类型_us", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.receivablevoucherline.receivablevouchertype
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevouchertype", "ja-JP", "凭证类型_jp", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.receivablevoucherline.receivablevouchertype
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevouchertype", "zh-CN", "凭证类型", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.receivablevoucherline.receivablevouchertype
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevouchertype", "zh-HK", "凭证类型_hk", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),

            // entity.receivablevoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.receivablevoucherline.debitcreditindicator", "en-US", "借贷标识_us", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.receivablevoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.receivablevoucherline.debitcreditindicator", "ja-JP", "借贷标识_jp", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.receivablevoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.receivablevoucherline.debitcreditindicator", "zh-CN", "借贷标识", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.receivablevoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.receivablevoucherline.debitcreditindicator", "zh-HK", "借贷标识_hk", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),

            // entity.receivablevoucherline.amount
            new CultureLineSeedItem("entity.receivablevoucherline.amount", "en-US", "本币金额_us", "本币金额（公司本位币）"),
            // entity.receivablevoucherline.amount
            new CultureLineSeedItem("entity.receivablevoucherline.amount", "ja-JP", "本币金额_jp", "本币金额（公司本位币）"),
            // entity.receivablevoucherline.amount
            new CultureLineSeedItem("entity.receivablevoucherline.amount", "zh-CN", "本币金额", "本币金额（公司本位币）"),
            // entity.receivablevoucherline.amount
            new CultureLineSeedItem("entity.receivablevoucherline.amount", "zh-HK", "本币金额_hk", "本币金额（公司本位币）"),

            // entity.receivablevoucherline.basecurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.basecurrencycode", "en-US", "本位货币_us", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherline.basecurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.basecurrencycode", "ja-JP", "本位货币_jp", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherline.basecurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.basecurrencycode", "zh-CN", "本位货币", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherline.basecurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.basecurrencycode", "zh-HK", "本位货币_hk", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.receivablevoucherline.voucheramount
            new CultureLineSeedItem("entity.receivablevoucherline.voucheramount", "en-US", "凭证金额_us", "凭证金额"),
            // entity.receivablevoucherline.voucheramount
            new CultureLineSeedItem("entity.receivablevoucherline.voucheramount", "ja-JP", "凭证金额_jp", "凭证金额"),
            // entity.receivablevoucherline.voucheramount
            new CultureLineSeedItem("entity.receivablevoucherline.voucheramount", "zh-CN", "凭证金额", "凭证金额"),
            // entity.receivablevoucherline.voucheramount
            new CultureLineSeedItem("entity.receivablevoucherline.voucheramount", "zh-HK", "凭证金额_hk", "凭证金额"),

            // entity.receivablevoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.vouchercurrencycode", "en-US", "凭证货币_us", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.vouchercurrencycode", "ja-JP", "凭证货币_jp", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.vouchercurrencycode", "zh-CN", "凭证货币", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.vouchercurrencycode", "zh-HK", "凭证货币_hk", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.receivablevoucherline.taxcode
            new CultureLineSeedItem("entity.receivablevoucherline.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.receivablevoucherline.taxcode
            new CultureLineSeedItem("entity.receivablevoucherline.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.receivablevoucherline.taxcode
            new CultureLineSeedItem("entity.receivablevoucherline.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.receivablevoucherline.taxcode
            new CultureLineSeedItem("entity.receivablevoucherline.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),

            // entity.receivablevoucherline.taxamount
            new CultureLineSeedItem("entity.receivablevoucherline.taxamount", "en-US", "税额_us", "税额"),
            // entity.receivablevoucherline.taxamount
            new CultureLineSeedItem("entity.receivablevoucherline.taxamount", "ja-JP", "税额_jp", "税额"),
            // entity.receivablevoucherline.taxamount
            new CultureLineSeedItem("entity.receivablevoucherline.taxamount", "zh-CN", "税额", "税额"),
            // entity.receivablevoucherline.taxamount
            new CultureLineSeedItem("entity.receivablevoucherline.taxamount", "zh-HK", "税额_hk", "税额"),

            // entity.receivablevoucherline.linetext
            new CultureLineSeedItem("entity.receivablevoucherline.linetext", "en-US", "文本_us", "文本"),
            // entity.receivablevoucherline.linetext
            new CultureLineSeedItem("entity.receivablevoucherline.linetext", "ja-JP", "文本_jp", "文本"),
            // entity.receivablevoucherline.linetext
            new CultureLineSeedItem("entity.receivablevoucherline.linetext", "zh-CN", "文本", "文本"),
            // entity.receivablevoucherline.linetext
            new CultureLineSeedItem("entity.receivablevoucherline.linetext", "zh-HK", "文本_hk", "文本"),

            // entity.receivablevoucherline.accounttitlecode
            new CultureLineSeedItem("entity.receivablevoucherline.accounttitlecode", "en-US", "总账科目_us", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.receivablevoucherline.accounttitlecode
            new CultureLineSeedItem("entity.receivablevoucherline.accounttitlecode", "ja-JP", "总账科目_jp", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.receivablevoucherline.accounttitlecode
            new CultureLineSeedItem("entity.receivablevoucherline.accounttitlecode", "zh-CN", "总账科目", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.receivablevoucherline.accounttitlecode
            new CultureLineSeedItem("entity.receivablevoucherline.accounttitlecode", "zh-HK", "总账科目_hk", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),

            // entity.receivablevoucherline.accounttitlename
            new CultureLineSeedItem("entity.receivablevoucherline.accounttitlename", "en-US", "总账科目名称_us", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.receivablevoucherline.accounttitlename
            new CultureLineSeedItem("entity.receivablevoucherline.accounttitlename", "ja-JP", "总账科目名称_jp", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.receivablevoucherline.accounttitlename
            new CultureLineSeedItem("entity.receivablevoucherline.accounttitlename", "zh-CN", "总账科目名称", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.receivablevoucherline.accounttitlename
            new CultureLineSeedItem("entity.receivablevoucherline.accounttitlename", "zh-HK", "总账科目名称_hk", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),

            // entity.receivablevoucherline.generalledgeramount
            new CultureLineSeedItem("entity.receivablevoucherline.generalledgeramount", "en-US", "总帐金额_us", "总帐金额（计入总账的金额）"),
            // entity.receivablevoucherline.generalledgeramount
            new CultureLineSeedItem("entity.receivablevoucherline.generalledgeramount", "ja-JP", "总帐金额_jp", "总帐金额（计入总账的金额）"),
            // entity.receivablevoucherline.generalledgeramount
            new CultureLineSeedItem("entity.receivablevoucherline.generalledgeramount", "zh-CN", "总帐金额", "总帐金额（计入总账的金额）"),
            // entity.receivablevoucherline.generalledgeramount
            new CultureLineSeedItem("entity.receivablevoucherline.generalledgeramount", "zh-HK", "总帐金额_hk", "总帐金额（计入总账的金额）"),

            // entity.receivablevoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.generalledgercurrencycode", "en-US", "总帐货币_us", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.generalledgercurrencycode", "ja-JP", "总帐货币_jp", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.generalledgercurrencycode", "zh-CN", "总帐货币", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.receivablevoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.receivablevoucherline.generalledgercurrencycode", "zh-HK", "总帐货币_hk", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.receivablevoucherline.paymentterms
            new CultureLineSeedItem("entity.receivablevoucherline.paymentterms", "en-US", "付款条件_us", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.receivablevoucherline.paymentterms
            new CultureLineSeedItem("entity.receivablevoucherline.paymentterms", "ja-JP", "付款条件_jp", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.receivablevoucherline.paymentterms
            new CultureLineSeedItem("entity.receivablevoucherline.paymentterms", "zh-CN", "付款条件", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.receivablevoucherline.paymentterms
            new CultureLineSeedItem("entity.receivablevoucherline.paymentterms", "zh-HK", "付款条件_hk", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),

            // entity.receivablevoucherline.paymentmethod
            new CultureLineSeedItem("entity.receivablevoucherline.paymentmethod", "en-US", "付款方式_us", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.receivablevoucherline.paymentmethod
            new CultureLineSeedItem("entity.receivablevoucherline.paymentmethod", "ja-JP", "付款方式_jp", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.receivablevoucherline.paymentmethod
            new CultureLineSeedItem("entity.receivablevoucherline.paymentmethod", "zh-CN", "付款方式", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.receivablevoucherline.paymentmethod
            new CultureLineSeedItem("entity.receivablevoucherline.paymentmethod", "zh-HK", "付款方式_hk", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),

            // entity.receivablevoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.receivablevoucherline.invoicereferencecode", "en-US", "发票参考号_us", "发票参考号（Length=40）"),
            // entity.receivablevoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.receivablevoucherline.invoicereferencecode", "ja-JP", "发票参考号_jp", "发票参考号（Length=40）"),
            // entity.receivablevoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.receivablevoucherline.invoicereferencecode", "zh-CN", "发票参考号", "发票参考号（Length=40）"),
            // entity.receivablevoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.receivablevoucherline.invoicereferencecode", "zh-HK", "发票参考号_hk", "发票参考号（Length=40）"),

            // entity.receivablevoucherline.invoicereferencelinenumber
            new CultureLineSeedItem("entity.receivablevoucherline.invoicereferencelinenumber", "en-US", "行项目_us", "发票参考行项目（发票参考号对应的行项目）"),
            // entity.receivablevoucherline.invoicereferencelinenumber
            new CultureLineSeedItem("entity.receivablevoucherline.invoicereferencelinenumber", "ja-JP", "行项目_jp", "发票参考行项目（发票参考号对应的行项目）"),
            // entity.receivablevoucherline.invoicereferencelinenumber
            new CultureLineSeedItem("entity.receivablevoucherline.invoicereferencelinenumber", "zh-CN", "行项目", "发票参考行项目（发票参考号对应的行项目）"),
            // entity.receivablevoucherline.invoicereferencelinenumber
            new CultureLineSeedItem("entity.receivablevoucherline.invoicereferencelinenumber", "zh-HK", "行项目_hk", "发票参考行项目（发票参考号对应的行项目）"),

            // entity.receivablevoucherline.billingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.billingvouchercode", "en-US", "开票凭证_us", "开票凭证（Length=40）"),
            // entity.receivablevoucherline.billingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.billingvouchercode", "ja-JP", "开票凭证_jp", "开票凭证（Length=40）"),
            // entity.receivablevoucherline.billingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.billingvouchercode", "zh-CN", "开票凭证", "开票凭证（Length=40）"),
            // entity.receivablevoucherline.billingvouchercode
            new CultureLineSeedItem("entity.receivablevoucherline.billingvouchercode", "zh-HK", "开票凭证_hk", "开票凭证（Length=40）"),

            // entity.receivablevoucherline.costcentercode
            new CultureLineSeedItem("entity.receivablevoucherline.costcentercode", "en-US", "成本中心_us", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),
            // entity.receivablevoucherline.costcentercode
            new CultureLineSeedItem("entity.receivablevoucherline.costcentercode", "ja-JP", "成本中心_jp", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),
            // entity.receivablevoucherline.costcentercode
            new CultureLineSeedItem("entity.receivablevoucherline.costcentercode", "zh-CN", "成本中心", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),
            // entity.receivablevoucherline.costcentercode
            new CultureLineSeedItem("entity.receivablevoucherline.costcentercode", "zh-HK", "成本中心_hk", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),

            // entity.receivablevoucherline.profitcentercode
            new CultureLineSeedItem("entity.receivablevoucherline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),
            // entity.receivablevoucherline.profitcentercode
            new CultureLineSeedItem("entity.receivablevoucherline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),
            // entity.receivablevoucherline.profitcentercode
            new CultureLineSeedItem("entity.receivablevoucherline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),
            // entity.receivablevoucherline.profitcentercode
            new CultureLineSeedItem("entity.receivablevoucherline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),

            // entity.receivablevoucherline.isreverseposting
            new CultureLineSeedItem("entity.receivablevoucherline.isreverseposting", "en-US", "反记帐_us", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.receivablevoucherline.isreverseposting
            new CultureLineSeedItem("entity.receivablevoucherline.isreverseposting", "ja-JP", "反记帐_jp", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.receivablevoucherline.isreverseposting
            new CultureLineSeedItem("entity.receivablevoucherline.isreverseposting", "zh-CN", "反记帐", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.receivablevoucherline.isreverseposting
            new CultureLineSeedItem("entity.receivablevoucherline.isreverseposting", "zh-HK", "反记帐_hk", "反记帐（字典 sys_yes_no；0=否 1=是）"),

            // entity.receivablevoucherline.isobsolete
            new CultureLineSeedItem("entity.receivablevoucherline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.receivablevoucherline.isobsolete
            new CultureLineSeedItem("entity.receivablevoucherline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.receivablevoucherline.isobsolete
            new CultureLineSeedItem("entity.receivablevoucherline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.receivablevoucherline.isobsolete
            new CultureLineSeedItem("entity.receivablevoucherline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.receivablevoucherline.receivablevoucherheader
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevoucherheader", "en-US", "应收凭证主表_us", "应收凭证主表"),
            // entity.receivablevoucherline.receivablevoucherheader
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevoucherheader", "ja-JP", "应收凭证主表_jp", "应收凭证主表"),
            // entity.receivablevoucherline.receivablevoucherheader
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevoucherheader", "zh-CN", "应收凭证主表", "应收凭证主表"),
            // entity.receivablevoucherline.receivablevoucherheader
            new CultureLineSeedItem("entity.receivablevoucherline.receivablevoucherheader", "zh-HK", "应收凭证主表_hk", "应收凭证主表"),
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
