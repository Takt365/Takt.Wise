// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktPayableVoucherLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPayableVoucherLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPayableVoucherLine 实体国际化翻译种子（键前缀 entity.payablevoucherline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPayableVoucherLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPayableVoucherLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 payablevoucherline 实体翻译...", tenantCode);

        foreach (var item in GetPayableVoucherLineTranslations())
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

        TaktLogger.Information("TaktPayableVoucherLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPayableVoucherLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.payablevoucherline._self / entity.payablevoucherline.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPayableVoucherLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.payablevoucherline._self
            new CultureLineSeedItem("entity.payablevoucherline._self", "en-US", "Payable Voucher Line Information_us", "实体名称"),
            // entity.payablevoucherline._self
            new CultureLineSeedItem("entity.payablevoucherline._self", "ja-JP", "应付凭证分录明细信息_jp", "实体名称"),
            // entity.payablevoucherline._self
            new CultureLineSeedItem("entity.payablevoucherline._self", "zh-CN", "应付凭证分录明细信息", "实体名称"),
            // entity.payablevoucherline._self
            new CultureLineSeedItem("entity.payablevoucherline._self", "zh-HK", "应付凭证分录明细信息_hk", "实体名称"),

            // entity.payablevoucherline.payablevoucherheaderid
            new CultureLineSeedItem("entity.payablevoucherline.payablevoucherheaderid", "en-US", "应付凭证主表ID_us", "应付凭证主表 ID（主子表关系）"),
            // entity.payablevoucherline.payablevoucherheaderid
            new CultureLineSeedItem("entity.payablevoucherline.payablevoucherheaderid", "ja-JP", "应付凭证主表ID_jp", "应付凭证主表 ID（主子表关系）"),
            // entity.payablevoucherline.payablevoucherheaderid
            new CultureLineSeedItem("entity.payablevoucherline.payablevoucherheaderid", "zh-CN", "应付凭证主表ID", "应付凭证主表 ID（主子表关系）"),
            // entity.payablevoucherline.payablevoucherheaderid
            new CultureLineSeedItem("entity.payablevoucherline.payablevoucherheaderid", "zh-HK", "应付凭证主表ID_hk", "应付凭证主表 ID（主子表关系）"),

            // entity.payablevoucherline.payablevouchercode
            new CultureLineSeedItem("entity.payablevoucherline.payablevouchercode", "en-US", "凭证编号_us", "凭证编号（与应付凭证主表凭证编号一致；Length=40）"),
            // entity.payablevoucherline.payablevouchercode
            new CultureLineSeedItem("entity.payablevoucherline.payablevouchercode", "ja-JP", "凭证编号_jp", "凭证编号（与应付凭证主表凭证编号一致；Length=40）"),
            // entity.payablevoucherline.payablevouchercode
            new CultureLineSeedItem("entity.payablevoucherline.payablevouchercode", "zh-CN", "凭证编号", "凭证编号（与应付凭证主表凭证编号一致；Length=40）"),
            // entity.payablevoucherline.payablevouchercode
            new CultureLineSeedItem("entity.payablevoucherline.payablevouchercode", "zh-HK", "凭证编号_hk", "凭证编号（与应付凭证主表凭证编号一致；Length=40）"),

            // entity.payablevoucherline.linenumber
            new CultureLineSeedItem("entity.payablevoucherline.linenumber", "en-US", "行项目_us", "行项目（项号/序号，固定步长=10）"),
            // entity.payablevoucherline.linenumber
            new CultureLineSeedItem("entity.payablevoucherline.linenumber", "ja-JP", "行项目_jp", "行项目（项号/序号，固定步长=10）"),
            // entity.payablevoucherline.linenumber
            new CultureLineSeedItem("entity.payablevoucherline.linenumber", "zh-CN", "行项目", "行项目（项号/序号，固定步长=10）"),
            // entity.payablevoucherline.linenumber
            new CultureLineSeedItem("entity.payablevoucherline.linenumber", "zh-HK", "行项目_hk", "行项目（项号/序号，固定步长=10）"),

            // entity.payablevoucherline.suppliercode
            new CultureLineSeedItem("entity.payablevoucherline.suppliercode", "en-US", "供应商_us", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.payablevoucherline.suppliercode
            new CultureLineSeedItem("entity.payablevoucherline.suppliercode", "ja-JP", "供应商_jp", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.payablevoucherline.suppliercode
            new CultureLineSeedItem("entity.payablevoucherline.suppliercode", "zh-CN", "供应商", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.payablevoucherline.suppliercode
            new CultureLineSeedItem("entity.payablevoucherline.suppliercode", "zh-HK", "供应商_hk", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),

            // entity.payablevoucherline.clearingdate
            new CultureLineSeedItem("entity.payablevoucherline.clearingdate", "en-US", "清帐日期_us", "清帐日期（未清帐为空）"),
            // entity.payablevoucherline.clearingdate
            new CultureLineSeedItem("entity.payablevoucherline.clearingdate", "ja-JP", "清帐日期_jp", "清帐日期（未清帐为空）"),
            // entity.payablevoucherline.clearingdate
            new CultureLineSeedItem("entity.payablevoucherline.clearingdate", "zh-CN", "清帐日期", "清帐日期（未清帐为空）"),
            // entity.payablevoucherline.clearingdate
            new CultureLineSeedItem("entity.payablevoucherline.clearingdate", "zh-HK", "清帐日期_hk", "清帐日期（未清帐为空）"),

            // entity.payablevoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.payablevoucherline.clearingvouchercode", "en-US", "清帐凭证_us", "清帐凭证（完成清帐的凭证编码；Length=40）"),
            // entity.payablevoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.payablevoucherline.clearingvouchercode", "ja-JP", "清帐凭证_jp", "清帐凭证（完成清帐的凭证编码；Length=40）"),
            // entity.payablevoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.payablevoucherline.clearingvouchercode", "zh-CN", "清帐凭证", "清帐凭证（完成清帐的凭证编码；Length=40）"),
            // entity.payablevoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.payablevoucherline.clearingvouchercode", "zh-HK", "清帐凭证_hk", "清帐凭证（完成清帐的凭证编码；Length=40）"),

            // entity.payablevoucherline.assignment
            new CultureLineSeedItem("entity.payablevoucherline.assignment", "en-US", "分配_us", "分配（Length=40）"),
            // entity.payablevoucherline.assignment
            new CultureLineSeedItem("entity.payablevoucherline.assignment", "ja-JP", "分配_jp", "分配（Length=40）"),
            // entity.payablevoucherline.assignment
            new CultureLineSeedItem("entity.payablevoucherline.assignment", "zh-CN", "分配", "分配（Length=40）"),
            // entity.payablevoucherline.assignment
            new CultureLineSeedItem("entity.payablevoucherline.assignment", "zh-HK", "分配_hk", "分配（Length=40）"),

            // entity.payablevoucherline.referencecode
            new CultureLineSeedItem("entity.payablevoucherline.referencecode", "en-US", "参照_us", "参照（外部单号/冲销源等；Length=40）"),
            // entity.payablevoucherline.referencecode
            new CultureLineSeedItem("entity.payablevoucherline.referencecode", "ja-JP", "参照_jp", "参照（外部单号/冲销源等；Length=40）"),
            // entity.payablevoucherline.referencecode
            new CultureLineSeedItem("entity.payablevoucherline.referencecode", "zh-CN", "参照", "参照（外部单号/冲销源等；Length=40）"),
            // entity.payablevoucherline.referencecode
            new CultureLineSeedItem("entity.payablevoucherline.referencecode", "zh-HK", "参照_hk", "参照（外部单号/冲销源等；Length=40）"),

            // entity.payablevoucherline.payablevouchertype
            new CultureLineSeedItem("entity.payablevoucherline.payablevouchertype", "en-US", "凭证类型_us", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.payablevoucherline.payablevouchertype
            new CultureLineSeedItem("entity.payablevoucherline.payablevouchertype", "ja-JP", "凭证类型_jp", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.payablevoucherline.payablevouchertype
            new CultureLineSeedItem("entity.payablevoucherline.payablevouchertype", "zh-CN", "凭证类型", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),
            // entity.payablevoucherline.payablevouchertype
            new CultureLineSeedItem("entity.payablevoucherline.payablevouchertype", "zh-HK", "凭证类型_hk", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）"),

            // entity.payablevoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.payablevoucherline.debitcreditindicator", "en-US", "借贷标识_us", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.payablevoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.payablevoucherline.debitcreditindicator", "ja-JP", "借贷标识_jp", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.payablevoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.payablevoucherline.debitcreditindicator", "zh-CN", "借贷标识", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.payablevoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.payablevoucherline.debitcreditindicator", "zh-HK", "借贷标识_hk", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),

            // entity.payablevoucherline.amount
            new CultureLineSeedItem("entity.payablevoucherline.amount", "en-US", "本币金额_us", "本币金额（公司本位币）"),
            // entity.payablevoucherline.amount
            new CultureLineSeedItem("entity.payablevoucherline.amount", "ja-JP", "本币金额_jp", "本币金额（公司本位币）"),
            // entity.payablevoucherline.amount
            new CultureLineSeedItem("entity.payablevoucherline.amount", "zh-CN", "本币金额", "本币金额（公司本位币）"),
            // entity.payablevoucherline.amount
            new CultureLineSeedItem("entity.payablevoucherline.amount", "zh-HK", "本币金额_hk", "本币金额（公司本位币）"),

            // entity.payablevoucherline.basecurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.basecurrencycode", "en-US", "本位货币_us", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherline.basecurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.basecurrencycode", "ja-JP", "本位货币_jp", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherline.basecurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.basecurrencycode", "zh-CN", "本位货币", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherline.basecurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.basecurrencycode", "zh-HK", "本位货币_hk", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.payablevoucherline.voucheramount
            new CultureLineSeedItem("entity.payablevoucherline.voucheramount", "en-US", "凭证金额_us", "凭证金额"),
            // entity.payablevoucherline.voucheramount
            new CultureLineSeedItem("entity.payablevoucherline.voucheramount", "ja-JP", "凭证金额_jp", "凭证金额"),
            // entity.payablevoucherline.voucheramount
            new CultureLineSeedItem("entity.payablevoucherline.voucheramount", "zh-CN", "凭证金额", "凭证金额"),
            // entity.payablevoucherline.voucheramount
            new CultureLineSeedItem("entity.payablevoucherline.voucheramount", "zh-HK", "凭证金额_hk", "凭证金额"),

            // entity.payablevoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.vouchercurrencycode", "en-US", "凭证货币_us", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.vouchercurrencycode", "ja-JP", "凭证货币_jp", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.vouchercurrencycode", "zh-CN", "凭证货币", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.vouchercurrencycode", "zh-HK", "凭证货币_hk", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.payablevoucherline.taxcode
            new CultureLineSeedItem("entity.payablevoucherline.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.payablevoucherline.taxcode
            new CultureLineSeedItem("entity.payablevoucherline.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.payablevoucherline.taxcode
            new CultureLineSeedItem("entity.payablevoucherline.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.payablevoucherline.taxcode
            new CultureLineSeedItem("entity.payablevoucherline.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),

            // entity.payablevoucherline.taxamount
            new CultureLineSeedItem("entity.payablevoucherline.taxamount", "en-US", "税额_us", "税额"),
            // entity.payablevoucherline.taxamount
            new CultureLineSeedItem("entity.payablevoucherline.taxamount", "ja-JP", "税额_jp", "税额"),
            // entity.payablevoucherline.taxamount
            new CultureLineSeedItem("entity.payablevoucherline.taxamount", "zh-CN", "税额", "税额"),
            // entity.payablevoucherline.taxamount
            new CultureLineSeedItem("entity.payablevoucherline.taxamount", "zh-HK", "税额_hk", "税额"),

            // entity.payablevoucherline.linetext
            new CultureLineSeedItem("entity.payablevoucherline.linetext", "en-US", "文本_us", "文本"),
            // entity.payablevoucherline.linetext
            new CultureLineSeedItem("entity.payablevoucherline.linetext", "ja-JP", "文本_jp", "文本"),
            // entity.payablevoucherline.linetext
            new CultureLineSeedItem("entity.payablevoucherline.linetext", "zh-CN", "文本", "文本"),
            // entity.payablevoucherline.linetext
            new CultureLineSeedItem("entity.payablevoucherline.linetext", "zh-HK", "文本_hk", "文本"),

            // entity.payablevoucherline.accounttitlecode
            new CultureLineSeedItem("entity.payablevoucherline.accounttitlecode", "en-US", "总账科目_us", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.payablevoucherline.accounttitlecode
            new CultureLineSeedItem("entity.payablevoucherline.accounttitlecode", "ja-JP", "总账科目_jp", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.payablevoucherline.accounttitlecode
            new CultureLineSeedItem("entity.payablevoucherline.accounttitlecode", "zh-CN", "总账科目", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.payablevoucherline.accounttitlecode
            new CultureLineSeedItem("entity.payablevoucherline.accounttitlecode", "zh-HK", "总账科目_hk", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),

            // entity.payablevoucherline.accounttitlename
            new CultureLineSeedItem("entity.payablevoucherline.accounttitlename", "en-US", "总账科目名称_us", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.payablevoucherline.accounttitlename
            new CultureLineSeedItem("entity.payablevoucherline.accounttitlename", "ja-JP", "总账科目名称_jp", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.payablevoucherline.accounttitlename
            new CultureLineSeedItem("entity.payablevoucherline.accounttitlename", "zh-CN", "总账科目名称", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.payablevoucherline.accounttitlename
            new CultureLineSeedItem("entity.payablevoucherline.accounttitlename", "zh-HK", "总账科目名称_hk", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),

            // entity.payablevoucherline.generalledgeramount
            new CultureLineSeedItem("entity.payablevoucherline.generalledgeramount", "en-US", "总帐金额_us", "总帐金额（计入总账的金额）"),
            // entity.payablevoucherline.generalledgeramount
            new CultureLineSeedItem("entity.payablevoucherline.generalledgeramount", "ja-JP", "总帐金额_jp", "总帐金额（计入总账的金额）"),
            // entity.payablevoucherline.generalledgeramount
            new CultureLineSeedItem("entity.payablevoucherline.generalledgeramount", "zh-CN", "总帐金额", "总帐金额（计入总账的金额）"),
            // entity.payablevoucherline.generalledgeramount
            new CultureLineSeedItem("entity.payablevoucherline.generalledgeramount", "zh-HK", "总帐金额_hk", "总帐金额（计入总账的金额）"),

            // entity.payablevoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.generalledgercurrencycode", "en-US", "总帐货币_us", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.generalledgercurrencycode", "ja-JP", "总帐货币_jp", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.generalledgercurrencycode", "zh-CN", "总帐货币", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.payablevoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.payablevoucherline.generalledgercurrencycode", "zh-HK", "总帐货币_hk", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.payablevoucherline.paymentterms
            new CultureLineSeedItem("entity.payablevoucherline.paymentterms", "en-US", "付款条件_us", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.payablevoucherline.paymentterms
            new CultureLineSeedItem("entity.payablevoucherline.paymentterms", "ja-JP", "付款条件_jp", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.payablevoucherline.paymentterms
            new CultureLineSeedItem("entity.payablevoucherline.paymentterms", "zh-CN", "付款条件", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.payablevoucherline.paymentterms
            new CultureLineSeedItem("entity.payablevoucherline.paymentterms", "zh-HK", "付款条件_hk", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),

            // entity.payablevoucherline.paymentmethod
            new CultureLineSeedItem("entity.payablevoucherline.paymentmethod", "en-US", "付款方式_us", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.payablevoucherline.paymentmethod
            new CultureLineSeedItem("entity.payablevoucherline.paymentmethod", "ja-JP", "付款方式_jp", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.payablevoucherline.paymentmethod
            new CultureLineSeedItem("entity.payablevoucherline.paymentmethod", "zh-CN", "付款方式", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.payablevoucherline.paymentmethod
            new CultureLineSeedItem("entity.payablevoucherline.paymentmethod", "zh-HK", "付款方式_hk", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),

            // entity.payablevoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.payablevoucherline.invoicereferencecode", "en-US", "发票参考号_us", "发票参考号（Length=40）"),
            // entity.payablevoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.payablevoucherline.invoicereferencecode", "ja-JP", "发票参考号_jp", "发票参考号（Length=40）"),
            // entity.payablevoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.payablevoucherline.invoicereferencecode", "zh-CN", "发票参考号", "发票参考号（Length=40）"),
            // entity.payablevoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.payablevoucherline.invoicereferencecode", "zh-HK", "发票参考号_hk", "发票参考号（Length=40）"),

            // entity.payablevoucherline.invoicereferencelinenumber
            new CultureLineSeedItem("entity.payablevoucherline.invoicereferencelinenumber", "en-US", "行项目_us", "发票参考行项目（发票参考号对应的行项目）"),
            // entity.payablevoucherline.invoicereferencelinenumber
            new CultureLineSeedItem("entity.payablevoucherline.invoicereferencelinenumber", "ja-JP", "行项目_jp", "发票参考行项目（发票参考号对应的行项目）"),
            // entity.payablevoucherline.invoicereferencelinenumber
            new CultureLineSeedItem("entity.payablevoucherline.invoicereferencelinenumber", "zh-CN", "行项目", "发票参考行项目（发票参考号对应的行项目）"),
            // entity.payablevoucherline.invoicereferencelinenumber
            new CultureLineSeedItem("entity.payablevoucherline.invoicereferencelinenumber", "zh-HK", "行项目_hk", "发票参考行项目（发票参考号对应的行项目）"),

            // entity.payablevoucherline.isvoucherarchived
            new CultureLineSeedItem("entity.payablevoucherline.isvoucherarchived", "en-US", "凭证已存档_us", "凭证已存档（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherline.isvoucherarchived
            new CultureLineSeedItem("entity.payablevoucherline.isvoucherarchived", "ja-JP", "凭证已存档_jp", "凭证已存档（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherline.isvoucherarchived
            new CultureLineSeedItem("entity.payablevoucherline.isvoucherarchived", "zh-CN", "凭证已存档", "凭证已存档（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherline.isvoucherarchived
            new CultureLineSeedItem("entity.payablevoucherline.isvoucherarchived", "zh-HK", "凭证已存档_hk", "凭证已存档（字典 sys_yes_no；0=否 1=是）"),

            // entity.payablevoucherline.costcentercode
            new CultureLineSeedItem("entity.payablevoucherline.costcentercode", "en-US", "成本中心_us", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),
            // entity.payablevoucherline.costcentercode
            new CultureLineSeedItem("entity.payablevoucherline.costcentercode", "ja-JP", "成本中心_jp", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),
            // entity.payablevoucherline.costcentercode
            new CultureLineSeedItem("entity.payablevoucherline.costcentercode", "zh-CN", "成本中心", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),
            // entity.payablevoucherline.costcentercode
            new CultureLineSeedItem("entity.payablevoucherline.costcentercode", "zh-HK", "成本中心_hk", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),

            // entity.payablevoucherline.profitcentercode
            new CultureLineSeedItem("entity.payablevoucherline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),
            // entity.payablevoucherline.profitcentercode
            new CultureLineSeedItem("entity.payablevoucherline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),
            // entity.payablevoucherline.profitcentercode
            new CultureLineSeedItem("entity.payablevoucherline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),
            // entity.payablevoucherline.profitcentercode
            new CultureLineSeedItem("entity.payablevoucherline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),

            // entity.payablevoucherline.isreverseposting
            new CultureLineSeedItem("entity.payablevoucherline.isreverseposting", "en-US", "反记帐_us", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherline.isreverseposting
            new CultureLineSeedItem("entity.payablevoucherline.isreverseposting", "ja-JP", "反记帐_jp", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherline.isreverseposting
            new CultureLineSeedItem("entity.payablevoucherline.isreverseposting", "zh-CN", "反记帐", "反记帐（字典 sys_yes_no；0=否 1=是）"),
            // entity.payablevoucherline.isreverseposting
            new CultureLineSeedItem("entity.payablevoucherline.isreverseposting", "zh-HK", "反记帐_hk", "反记帐（字典 sys_yes_no；0=否 1=是）"),

            // entity.payablevoucherline.isobsolete
            new CultureLineSeedItem("entity.payablevoucherline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.payablevoucherline.isobsolete
            new CultureLineSeedItem("entity.payablevoucherline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.payablevoucherline.isobsolete
            new CultureLineSeedItem("entity.payablevoucherline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.payablevoucherline.isobsolete
            new CultureLineSeedItem("entity.payablevoucherline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.payablevoucherline.payablevoucherheader
            new CultureLineSeedItem("entity.payablevoucherline.payablevoucherheader", "en-US", "应付凭证主表_us", "应付凭证主表"),
            // entity.payablevoucherline.payablevoucherheader
            new CultureLineSeedItem("entity.payablevoucherline.payablevoucherheader", "ja-JP", "应付凭证主表_jp", "应付凭证主表"),
            // entity.payablevoucherline.payablevoucherheader
            new CultureLineSeedItem("entity.payablevoucherline.payablevoucherheader", "zh-CN", "应付凭证主表", "应付凭证主表"),
            // entity.payablevoucherline.payablevoucherheader
            new CultureLineSeedItem("entity.payablevoucherline.payablevoucherheader", "zh-HK", "应付凭证主表_hk", "应付凭证主表"),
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
