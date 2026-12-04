// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktAccountingVoucherLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktAccountingVoucherLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktAccountingVoucherLine 实体国际化翻译种子（键前缀 entity.accountingvoucherline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktAccountingVoucherLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktAccountingVoucherLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 accountingvoucherline 实体翻译...", tenantCode);

        foreach (var item in GetAccountingVoucherLineTranslations())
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

        TaktLogger.Information("TaktAccountingVoucherLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktAccountingVoucherLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.accountingvoucherline._self / entity.accountingvoucherline.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetAccountingVoucherLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.accountingvoucherline._self
            new CultureLineSeedItem("entity.accountingvoucherline._self", "en-US", "Accounting Voucher Line Information_us", "实体名称"),
            // entity.accountingvoucherline._self
            new CultureLineSeedItem("entity.accountingvoucherline._self", "ja-JP", "会计凭证分录明细信息_jp", "实体名称"),
            // entity.accountingvoucherline._self
            new CultureLineSeedItem("entity.accountingvoucherline._self", "zh-CN", "会计凭证分录明细信息", "实体名称"),
            // entity.accountingvoucherline._self
            new CultureLineSeedItem("entity.accountingvoucherline._self", "zh-HK", "会计凭证分录明细信息_hk", "实体名称"),

            // entity.accountingvoucherline.accountingvoucherheaderid
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvoucherheaderid", "en-US", "会计凭证主表ID_us", "会计凭证主表 ID（主子表关系）"),
            // entity.accountingvoucherline.accountingvoucherheaderid
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvoucherheaderid", "ja-JP", "会计凭证主表ID_jp", "会计凭证主表 ID（主子表关系）"),
            // entity.accountingvoucherline.accountingvoucherheaderid
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvoucherheaderid", "zh-CN", "会计凭证主表ID", "会计凭证主表 ID（主子表关系）"),
            // entity.accountingvoucherline.accountingvoucherheaderid
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvoucherheaderid", "zh-HK", "会计凭证主表ID_hk", "会计凭证主表 ID（主子表关系）"),

            // entity.accountingvoucherline.accountingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvouchercode", "en-US", "凭证编号_us", "凭证编号（与会计凭证主表凭证编码一致；Length=40）"),
            // entity.accountingvoucherline.accountingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvouchercode", "ja-JP", "凭证编号_jp", "凭证编号（与会计凭证主表凭证编码一致；Length=40）"),
            // entity.accountingvoucherline.accountingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvouchercode", "zh-CN", "凭证编号", "凭证编号（与会计凭证主表凭证编码一致；Length=40）"),
            // entity.accountingvoucherline.accountingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvouchercode", "zh-HK", "凭证编号_hk", "凭证编号（与会计凭证主表凭证编码一致；Length=40）"),

            // entity.accountingvoucherline.linenumber
            new CultureLineSeedItem("entity.accountingvoucherline.linenumber", "en-US", "行项目_us", "行项目（项号/序号，固定步长=10）"),
            // entity.accountingvoucherline.linenumber
            new CultureLineSeedItem("entity.accountingvoucherline.linenumber", "ja-JP", "行项目_jp", "行项目（项号/序号，固定步长=10）"),
            // entity.accountingvoucherline.linenumber
            new CultureLineSeedItem("entity.accountingvoucherline.linenumber", "zh-CN", "行项目", "行项目（项号/序号，固定步长=10）"),
            // entity.accountingvoucherline.linenumber
            new CultureLineSeedItem("entity.accountingvoucherline.linenumber", "zh-HK", "行项目_hk", "行项目（项号/序号，固定步长=10）"),

            // entity.accountingvoucherline.clearingdate
            new CultureLineSeedItem("entity.accountingvoucherline.clearingdate", "en-US", "清帐日期_us", "清帐日期（未清帐为空）"),
            // entity.accountingvoucherline.clearingdate
            new CultureLineSeedItem("entity.accountingvoucherline.clearingdate", "ja-JP", "清帐日期_jp", "清帐日期（未清帐为空）"),
            // entity.accountingvoucherline.clearingdate
            new CultureLineSeedItem("entity.accountingvoucherline.clearingdate", "zh-CN", "清帐日期", "清帐日期（未清帐为空）"),
            // entity.accountingvoucherline.clearingdate
            new CultureLineSeedItem("entity.accountingvoucherline.clearingdate", "zh-HK", "清帐日期_hk", "清帐日期（未清帐为空）"),

            // entity.accountingvoucherline.clearingentrydate
            new CultureLineSeedItem("entity.accountingvoucherline.clearingentrydate", "en-US", "清算分录日期_us", "清算分录日期（清帐凭证上的分录日期；未清帐为空）"),
            // entity.accountingvoucherline.clearingentrydate
            new CultureLineSeedItem("entity.accountingvoucherline.clearingentrydate", "ja-JP", "清算分录日期_jp", "清算分录日期（清帐凭证上的分录日期；未清帐为空）"),
            // entity.accountingvoucherline.clearingentrydate
            new CultureLineSeedItem("entity.accountingvoucherline.clearingentrydate", "zh-CN", "清算分录日期", "清算分录日期（清帐凭证上的分录日期；未清帐为空）"),
            // entity.accountingvoucherline.clearingentrydate
            new CultureLineSeedItem("entity.accountingvoucherline.clearingentrydate", "zh-HK", "清算分录日期_hk", "清算分录日期（清帐凭证上的分录日期；未清帐为空）"),

            // entity.accountingvoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherline.clearingvouchercode", "en-US", "清帐凭证_us", "清帐凭证（完成清帐的会计凭证编码；Length=40）"),
            // entity.accountingvoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherline.clearingvouchercode", "ja-JP", "清帐凭证_jp", "清帐凭证（完成清帐的会计凭证编码；Length=40）"),
            // entity.accountingvoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherline.clearingvouchercode", "zh-CN", "清帐凭证", "清帐凭证（完成清帐的会计凭证编码；Length=40）"),
            // entity.accountingvoucherline.clearingvouchercode
            new CultureLineSeedItem("entity.accountingvoucherline.clearingvouchercode", "zh-HK", "清帐凭证_hk", "清帐凭证（完成清帐的会计凭证编码；Length=40）"),

            // entity.accountingvoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.accountingvoucherline.debitcreditindicator", "en-US", "借贷标识_us", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.accountingvoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.accountingvoucherline.debitcreditindicator", "ja-JP", "借贷标识_jp", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.accountingvoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.accountingvoucherline.debitcreditindicator", "zh-CN", "借贷标识", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),
            // entity.accountingvoucherline.debitcreditindicator
            new CultureLineSeedItem("entity.accountingvoucherline.debitcreditindicator", "zh-HK", "借贷标识_hk", "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）"),

            // entity.accountingvoucherline.accounttype
            new CultureLineSeedItem("entity.accountingvoucherline.accounttype", "en-US", "账户类型_us", "账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）"),
            // entity.accountingvoucherline.accounttype
            new CultureLineSeedItem("entity.accountingvoucherline.accounttype", "ja-JP", "账户类型_jp", "账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）"),
            // entity.accountingvoucherline.accounttype
            new CultureLineSeedItem("entity.accountingvoucherline.accounttype", "zh-CN", "账户类型", "账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）"),
            // entity.accountingvoucherline.accounttype
            new CultureLineSeedItem("entity.accountingvoucherline.accounttype", "zh-HK", "账户类型_hk", "账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）"),

            // entity.accountingvoucherline.accounttitlecode
            new CultureLineSeedItem("entity.accountingvoucherline.accounttitlecode", "en-US", "总账科目_us", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.accountingvoucherline.accounttitlecode
            new CultureLineSeedItem("entity.accountingvoucherline.accounttitlecode", "ja-JP", "总账科目_jp", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.accountingvoucherline.accounttitlecode
            new CultureLineSeedItem("entity.accountingvoucherline.accounttitlecode", "zh-CN", "总账科目", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),
            // entity.accountingvoucherline.accounttitlecode
            new CultureLineSeedItem("entity.accountingvoucherline.accounttitlecode", "zh-HK", "总账科目_hk", "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）"),

            // entity.accountingvoucherline.accounttitlename
            new CultureLineSeedItem("entity.accountingvoucherline.accounttitlename", "en-US", "总账科目名称_us", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.accountingvoucherline.accounttitlename
            new CultureLineSeedItem("entity.accountingvoucherline.accounttitlename", "ja-JP", "总账科目名称_jp", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.accountingvoucherline.accounttitlename
            new CultureLineSeedItem("entity.accountingvoucherline.accounttitlename", "zh-CN", "总账科目名称", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.accountingvoucherline.accounttitlename
            new CultureLineSeedItem("entity.accountingvoucherline.accounttitlename", "zh-HK", "总账科目名称_hk", "总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),

            // entity.accountingvoucherline.generalledgeramount
            new CultureLineSeedItem("entity.accountingvoucherline.generalledgeramount", "en-US", "总帐金额_us", "总帐金额（计入总账的金额）"),
            // entity.accountingvoucherline.generalledgeramount
            new CultureLineSeedItem("entity.accountingvoucherline.generalledgeramount", "ja-JP", "总帐金额_jp", "总帐金额（计入总账的金额）"),
            // entity.accountingvoucherline.generalledgeramount
            new CultureLineSeedItem("entity.accountingvoucherline.generalledgeramount", "zh-CN", "总帐金额", "总帐金额（计入总账的金额）"),
            // entity.accountingvoucherline.generalledgeramount
            new CultureLineSeedItem("entity.accountingvoucherline.generalledgeramount", "zh-HK", "总帐金额_hk", "总帐金额（计入总账的金额）"),

            // entity.accountingvoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.generalledgercurrencycode", "en-US", "总帐货币_us", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.generalledgercurrencycode", "ja-JP", "总帐货币_jp", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.generalledgercurrencycode", "zh-CN", "总帐货币", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherline.generalledgercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.generalledgercurrencycode", "zh-HK", "总帐货币_hk", "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.accountingvoucherline.voucheramount
            new CultureLineSeedItem("entity.accountingvoucherline.voucheramount", "en-US", "凭证金额_us", "凭证金额（按凭证抬头币种计）"),
            // entity.accountingvoucherline.voucheramount
            new CultureLineSeedItem("entity.accountingvoucherline.voucheramount", "ja-JP", "凭证金额_jp", "凭证金额（按凭证抬头币种计）"),
            // entity.accountingvoucherline.voucheramount
            new CultureLineSeedItem("entity.accountingvoucherline.voucheramount", "zh-CN", "凭证金额", "凭证金额（按凭证抬头币种计）"),
            // entity.accountingvoucherline.voucheramount
            new CultureLineSeedItem("entity.accountingvoucherline.voucheramount", "zh-HK", "凭证金额_hk", "凭证金额（按凭证抬头币种计）"),

            // entity.accountingvoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.vouchercurrencycode", "en-US", "凭证货币_us", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.vouchercurrencycode", "ja-JP", "凭证货币_jp", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.vouchercurrencycode", "zh-CN", "凭证货币", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherline.vouchercurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.vouchercurrencycode", "zh-HK", "凭证货币_hk", "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.accountingvoucherline.amount
            new CultureLineSeedItem("entity.accountingvoucherline.amount", "en-US", "本币金额_us", "本币金额（公司本位币）"),
            // entity.accountingvoucherline.amount
            new CultureLineSeedItem("entity.accountingvoucherline.amount", "ja-JP", "本币金额_jp", "本币金额（公司本位币）"),
            // entity.accountingvoucherline.amount
            new CultureLineSeedItem("entity.accountingvoucherline.amount", "zh-CN", "本币金额", "本币金额（公司本位币）"),
            // entity.accountingvoucherline.amount
            new CultureLineSeedItem("entity.accountingvoucherline.amount", "zh-HK", "本币金额_hk", "本币金额（公司本位币）"),

            // entity.accountingvoucherline.basecurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.basecurrencycode", "en-US", "本位货币_us", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherline.basecurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.basecurrencycode", "ja-JP", "本位货币_jp", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherline.basecurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.basecurrencycode", "zh-CN", "本位货币", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),
            // entity.accountingvoucherline.basecurrencycode
            new CultureLineSeedItem("entity.accountingvoucherline.basecurrencycode", "zh-HK", "本位货币_hk", "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）"),

            // entity.accountingvoucherline.isbs
            new CultureLineSeedItem("entity.accountingvoucherline.isbs", "en-US", "是否BS_us", "是否BS（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherline.isbs
            new CultureLineSeedItem("entity.accountingvoucherline.isbs", "ja-JP", "是否BS_jp", "是否BS（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherline.isbs
            new CultureLineSeedItem("entity.accountingvoucherline.isbs", "zh-CN", "是否BS", "是否BS（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherline.isbs
            new CultureLineSeedItem("entity.accountingvoucherline.isbs", "zh-HK", "是否BS_hk", "是否BS（字典 sys_yes_no；0=否 1=是）"),

            // entity.accountingvoucherline.ispl
            new CultureLineSeedItem("entity.accountingvoucherline.ispl", "en-US", "是否PL_us", "是否PL（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherline.ispl
            new CultureLineSeedItem("entity.accountingvoucherline.ispl", "ja-JP", "是否PL_jp", "是否PL（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherline.ispl
            new CultureLineSeedItem("entity.accountingvoucherline.ispl", "zh-CN", "是否PL", "是否PL（字典 sys_yes_no；0=否 1=是）"),
            // entity.accountingvoucherline.ispl
            new CultureLineSeedItem("entity.accountingvoucherline.ispl", "zh-HK", "是否PL_hk", "是否PL（字典 sys_yes_no；0=否 1=是）"),

            // entity.accountingvoucherline.materialcode
            new CultureLineSeedItem("entity.accountingvoucherline.materialcode", "en-US", "物料_us", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）"),
            // entity.accountingvoucherline.materialcode
            new CultureLineSeedItem("entity.accountingvoucherline.materialcode", "ja-JP", "物料_jp", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）"),
            // entity.accountingvoucherline.materialcode
            new CultureLineSeedItem("entity.accountingvoucherline.materialcode", "zh-CN", "物料", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）"),
            // entity.accountingvoucherline.materialcode
            new CultureLineSeedItem("entity.accountingvoucherline.materialcode", "zh-HK", "物料_hk", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）"),

            // entity.accountingvoucherline.quantity
            new CultureLineSeedItem("entity.accountingvoucherline.quantity", "en-US", "数量_us", "数量"),
            // entity.accountingvoucherline.quantity
            new CultureLineSeedItem("entity.accountingvoucherline.quantity", "ja-JP", "数量_jp", "数量"),
            // entity.accountingvoucherline.quantity
            new CultureLineSeedItem("entity.accountingvoucherline.quantity", "zh-CN", "数量", "数量"),
            // entity.accountingvoucherline.quantity
            new CultureLineSeedItem("entity.accountingvoucherline.quantity", "zh-HK", "数量_hk", "数量"),

            // entity.accountingvoucherline.baseunit
            new CultureLineSeedItem("entity.accountingvoucherline.baseunit", "en-US", "基本单位_us", "基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）"),
            // entity.accountingvoucherline.baseunit
            new CultureLineSeedItem("entity.accountingvoucherline.baseunit", "ja-JP", "基本单位_jp", "基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）"),
            // entity.accountingvoucherline.baseunit
            new CultureLineSeedItem("entity.accountingvoucherline.baseunit", "zh-CN", "基本单位", "基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）"),
            // entity.accountingvoucherline.baseunit
            new CultureLineSeedItem("entity.accountingvoucherline.baseunit", "zh-HK", "基本单位_hk", "基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）"),

            // entity.accountingvoucherline.customercode
            new CultureLineSeedItem("entity.accountingvoucherline.customercode", "en-US", "客户_us", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),
            // entity.accountingvoucherline.customercode
            new CultureLineSeedItem("entity.accountingvoucherline.customercode", "ja-JP", "客户_jp", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),
            // entity.accountingvoucherline.customercode
            new CultureLineSeedItem("entity.accountingvoucherline.customercode", "zh-CN", "客户", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),
            // entity.accountingvoucherline.customercode
            new CultureLineSeedItem("entity.accountingvoucherline.customercode", "zh-HK", "客户_hk", "客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）"),

            // entity.accountingvoucherline.suppliercode
            new CultureLineSeedItem("entity.accountingvoucherline.suppliercode", "en-US", "供应商_us", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.accountingvoucherline.suppliercode
            new CultureLineSeedItem("entity.accountingvoucherline.suppliercode", "ja-JP", "供应商_jp", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.accountingvoucherline.suppliercode
            new CultureLineSeedItem("entity.accountingvoucherline.suppliercode", "zh-CN", "供应商", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.accountingvoucherline.suppliercode
            new CultureLineSeedItem("entity.accountingvoucherline.suppliercode", "zh-HK", "供应商_hk", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),

            // entity.accountingvoucherline.paymentterms
            new CultureLineSeedItem("entity.accountingvoucherline.paymentterms", "en-US", "付款条件_us", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.accountingvoucherline.paymentterms
            new CultureLineSeedItem("entity.accountingvoucherline.paymentterms", "ja-JP", "付款条件_jp", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.accountingvoucherline.paymentterms
            new CultureLineSeedItem("entity.accountingvoucherline.paymentterms", "zh-CN", "付款条件", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),
            // entity.accountingvoucherline.paymentterms
            new CultureLineSeedItem("entity.accountingvoucherline.paymentterms", "zh-HK", "付款条件_hk", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）"),

            // entity.accountingvoucherline.paymentmethod
            new CultureLineSeedItem("entity.accountingvoucherline.paymentmethod", "en-US", "付款方式_us", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.accountingvoucherline.paymentmethod
            new CultureLineSeedItem("entity.accountingvoucherline.paymentmethod", "ja-JP", "付款方式_jp", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.accountingvoucherline.paymentmethod
            new CultureLineSeedItem("entity.accountingvoucherline.paymentmethod", "zh-CN", "付款方式", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),
            // entity.accountingvoucherline.paymentmethod
            new CultureLineSeedItem("entity.accountingvoucherline.paymentmethod", "zh-HK", "付款方式_hk", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）"),

            // entity.accountingvoucherline.linetext
            new CultureLineSeedItem("entity.accountingvoucherline.linetext", "en-US", "文本_us", "文本"),
            // entity.accountingvoucherline.linetext
            new CultureLineSeedItem("entity.accountingvoucherline.linetext", "ja-JP", "文本_jp", "文本"),
            // entity.accountingvoucherline.linetext
            new CultureLineSeedItem("entity.accountingvoucherline.linetext", "zh-CN", "文本", "文本"),
            // entity.accountingvoucherline.linetext
            new CultureLineSeedItem("entity.accountingvoucherline.linetext", "zh-HK", "文本_hk", "文本"),

            // entity.accountingvoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.accountingvoucherline.invoicereferencecode", "en-US", "发票参考号_us", "发票参考号（Length=40）"),
            // entity.accountingvoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.accountingvoucherline.invoicereferencecode", "ja-JP", "发票参考号_jp", "发票参考号（Length=40）"),
            // entity.accountingvoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.accountingvoucherline.invoicereferencecode", "zh-CN", "发票参考号", "发票参考号（Length=40）"),
            // entity.accountingvoucherline.invoicereferencecode
            new CultureLineSeedItem("entity.accountingvoucherline.invoicereferencecode", "zh-HK", "发票参考号_hk", "发票参考号（Length=40）"),

            // entity.accountingvoucherline.taxcode
            new CultureLineSeedItem("entity.accountingvoucherline.taxcode", "en-US", "税务代码_us", "税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.accountingvoucherline.taxcode
            new CultureLineSeedItem("entity.accountingvoucherline.taxcode", "ja-JP", "税务代码_jp", "税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.accountingvoucherline.taxcode
            new CultureLineSeedItem("entity.accountingvoucherline.taxcode", "zh-CN", "税务代码", "税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),
            // entity.accountingvoucherline.taxcode
            new CultureLineSeedItem("entity.accountingvoucherline.taxcode", "zh-HK", "税务代码_hk", "税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）"),

            // entity.accountingvoucherline.netamount
            new CultureLineSeedItem("entity.accountingvoucherline.netamount", "en-US", "净额_us", "净额"),
            // entity.accountingvoucherline.netamount
            new CultureLineSeedItem("entity.accountingvoucherline.netamount", "ja-JP", "净额_jp", "净额"),
            // entity.accountingvoucherline.netamount
            new CultureLineSeedItem("entity.accountingvoucherline.netamount", "zh-CN", "净额", "净额"),
            // entity.accountingvoucherline.netamount
            new CultureLineSeedItem("entity.accountingvoucherline.netamount", "zh-HK", "净额_hk", "净额"),

            // entity.accountingvoucherline.taxamount
            new CultureLineSeedItem("entity.accountingvoucherline.taxamount", "en-US", "税金_us", "税金"),
            // entity.accountingvoucherline.taxamount
            new CultureLineSeedItem("entity.accountingvoucherline.taxamount", "ja-JP", "税金_jp", "税金"),
            // entity.accountingvoucherline.taxamount
            new CultureLineSeedItem("entity.accountingvoucherline.taxamount", "zh-CN", "税金", "税金"),
            // entity.accountingvoucherline.taxamount
            new CultureLineSeedItem("entity.accountingvoucherline.taxamount", "zh-HK", "税金_hk", "税金"),

            // entity.accountingvoucherline.costcentercode
            new CultureLineSeedItem("entity.accountingvoucherline.costcentercode", "en-US", "成本中心_us", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),
            // entity.accountingvoucherline.costcentercode
            new CultureLineSeedItem("entity.accountingvoucherline.costcentercode", "ja-JP", "成本中心_jp", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),
            // entity.accountingvoucherline.costcentercode
            new CultureLineSeedItem("entity.accountingvoucherline.costcentercode", "zh-CN", "成本中心", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),
            // entity.accountingvoucherline.costcentercode
            new CultureLineSeedItem("entity.accountingvoucherline.costcentercode", "zh-HK", "成本中心_hk", "成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）"),

            // entity.accountingvoucherline.profitcentercode
            new CultureLineSeedItem("entity.accountingvoucherline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),
            // entity.accountingvoucherline.profitcentercode
            new CultureLineSeedItem("entity.accountingvoucherline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),
            // entity.accountingvoucherline.profitcentercode
            new CultureLineSeedItem("entity.accountingvoucherline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),
            // entity.accountingvoucherline.profitcentercode
            new CultureLineSeedItem("entity.accountingvoucherline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）"),

            // entity.accountingvoucherline.costelementcode
            new CultureLineSeedItem("entity.accountingvoucherline.costelementcode", "en-US", "成本要素_us", "成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）"),
            // entity.accountingvoucherline.costelementcode
            new CultureLineSeedItem("entity.accountingvoucherline.costelementcode", "ja-JP", "成本要素_jp", "成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）"),
            // entity.accountingvoucherline.costelementcode
            new CultureLineSeedItem("entity.accountingvoucherline.costelementcode", "zh-CN", "成本要素", "成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）"),
            // entity.accountingvoucherline.costelementcode
            new CultureLineSeedItem("entity.accountingvoucherline.costelementcode", "zh-HK", "成本要素_hk", "成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）"),

            // entity.accountingvoucherline.isobsolete
            new CultureLineSeedItem("entity.accountingvoucherline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.accountingvoucherline.isobsolete
            new CultureLineSeedItem("entity.accountingvoucherline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.accountingvoucherline.isobsolete
            new CultureLineSeedItem("entity.accountingvoucherline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.accountingvoucherline.isobsolete
            new CultureLineSeedItem("entity.accountingvoucherline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.accountingvoucherline.accountingvoucherheader
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvoucherheader", "en-US", "会计凭证主表_us", "会计凭证主表"),
            // entity.accountingvoucherline.accountingvoucherheader
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvoucherheader", "ja-JP", "会计凭证主表_jp", "会计凭证主表"),
            // entity.accountingvoucherline.accountingvoucherheader
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvoucherheader", "zh-CN", "会计凭证主表", "会计凭证主表"),
            // entity.accountingvoucherline.accountingvoucherheader
            new CultureLineSeedItem("entity.accountingvoucherline.accountingvoucherheader", "zh-HK", "会计凭证主表_hk", "会计凭证主表"),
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
