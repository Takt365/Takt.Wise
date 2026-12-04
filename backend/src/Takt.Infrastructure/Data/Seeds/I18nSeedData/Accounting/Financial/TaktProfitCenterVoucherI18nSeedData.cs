// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktProfitCenterVoucherI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktProfitCenterVoucher 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktProfitCenterVoucher 实体国际化翻译种子（键前缀 entity.profitcentervoucher.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktProfitCenterVoucherI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktProfitCenterVoucher 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 profitcentervoucher 实体翻译...", tenantCode);

        foreach (var item in GetProfitCenterVoucherTranslations())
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

        TaktLogger.Information("TaktProfitCenterVoucher 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktProfitCenterVoucher 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.profitcentervoucher._self / entity.profitcentervoucher.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetProfitCenterVoucherTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.profitcentervoucher._self
            new CultureLineSeedItem("entity.profitcentervoucher._self", "en-US", "Profit Center Voucher Information_us", "实体名称"),
            // entity.profitcentervoucher._self
            new CultureLineSeedItem("entity.profitcentervoucher._self", "ja-JP", "利润中心凭证信息_jp", "实体名称"),
            // entity.profitcentervoucher._self
            new CultureLineSeedItem("entity.profitcentervoucher._self", "zh-CN", "利润中心凭证信息", "实体名称"),
            // entity.profitcentervoucher._self
            new CultureLineSeedItem("entity.profitcentervoucher._self", "zh-HK", "利润中心凭证信息_hk", "实体名称"),

            // entity.profitcentervoucher.periodcode
            new CultureLineSeedItem("entity.profitcentervoucher.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM）"),
            // entity.profitcentervoucher.periodcode
            new CultureLineSeedItem("entity.profitcentervoucher.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM）"),
            // entity.profitcentervoucher.periodcode
            new CultureLineSeedItem("entity.profitcentervoucher.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM）"),
            // entity.profitcentervoucher.periodcode
            new CultureLineSeedItem("entity.profitcentervoucher.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM）"),

            // entity.profitcentervoucher.documentdate
            new CultureLineSeedItem("entity.profitcentervoucher.documentdate", "en-US", "凭证日期_us", "凭证日期（业务制单日）"),
            // entity.profitcentervoucher.documentdate
            new CultureLineSeedItem("entity.profitcentervoucher.documentdate", "ja-JP", "凭证日期_jp", "凭证日期（业务制单日）"),
            // entity.profitcentervoucher.documentdate
            new CultureLineSeedItem("entity.profitcentervoucher.documentdate", "zh-CN", "凭证日期", "凭证日期（业务制单日）"),
            // entity.profitcentervoucher.documentdate
            new CultureLineSeedItem("entity.profitcentervoucher.documentdate", "zh-HK", "凭证日期_hk", "凭证日期（业务制单日）"),

            // entity.profitcentervoucher.postingdate
            new CultureLineSeedItem("entity.profitcentervoucher.postingdate", "en-US", "过帐日期_us", "过帐日期"),
            // entity.profitcentervoucher.postingdate
            new CultureLineSeedItem("entity.profitcentervoucher.postingdate", "ja-JP", "过帐日期_jp", "过帐日期"),
            // entity.profitcentervoucher.postingdate
            new CultureLineSeedItem("entity.profitcentervoucher.postingdate", "zh-CN", "过帐日期", "过帐日期"),
            // entity.profitcentervoucher.postingdate
            new CultureLineSeedItem("entity.profitcentervoucher.postingdate", "zh-HK", "过帐日期_hk", "过帐日期"),

            // entity.profitcentervoucher.code
            new CultureLineSeedItem("entity.profitcentervoucher.code", "en-US", "凭证编号_us", "凭证编号（租户+公司+工厂内与序号共同唯一）"),
            // entity.profitcentervoucher.code
            new CultureLineSeedItem("entity.profitcentervoucher.code", "ja-JP", "凭证编号_jp", "凭证编号（租户+公司+工厂内与序号共同唯一）"),
            // entity.profitcentervoucher.code
            new CultureLineSeedItem("entity.profitcentervoucher.code", "zh-CN", "凭证编号", "凭证编号（租户+公司+工厂内与序号共同唯一）"),
            // entity.profitcentervoucher.code
            new CultureLineSeedItem("entity.profitcentervoucher.code", "zh-HK", "凭证编号_hk", "凭证编号（租户+公司+工厂内与序号共同唯一）"),

            // entity.profitcentervoucher.linenumber
            new CultureLineSeedItem("entity.profitcentervoucher.linenumber", "en-US", "序号_us", "序号（凭证行号）"),
            // entity.profitcentervoucher.linenumber
            new CultureLineSeedItem("entity.profitcentervoucher.linenumber", "ja-JP", "序号_jp", "序号（凭证行号）"),
            // entity.profitcentervoucher.linenumber
            new CultureLineSeedItem("entity.profitcentervoucher.linenumber", "zh-CN", "序号", "序号（凭证行号）"),
            // entity.profitcentervoucher.linenumber
            new CultureLineSeedItem("entity.profitcentervoucher.linenumber", "zh-HK", "序号_hk", "序号（凭证行号）"),

            // entity.profitcentervoucher.customercode
            new CultureLineSeedItem("entity.profitcentervoucher.customercode", "en-US", "客户编码_us", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.profitcentervoucher.customercode
            new CultureLineSeedItem("entity.profitcentervoucher.customercode", "ja-JP", "客户编码_jp", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.profitcentervoucher.customercode
            new CultureLineSeedItem("entity.profitcentervoucher.customercode", "zh-CN", "客户编码", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.profitcentervoucher.customercode
            new CultureLineSeedItem("entity.profitcentervoucher.customercode", "zh-HK", "客户编码_hk", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.profitcentervoucher.customername1
            new CultureLineSeedItem("entity.profitcentervoucher.customername1", "en-US", "客户名称_us", "客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）"),
            // entity.profitcentervoucher.customername1
            new CultureLineSeedItem("entity.profitcentervoucher.customername1", "ja-JP", "客户名称_jp", "客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）"),
            // entity.profitcentervoucher.customername1
            new CultureLineSeedItem("entity.profitcentervoucher.customername1", "zh-CN", "客户名称", "客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）"),
            // entity.profitcentervoucher.customername1
            new CultureLineSeedItem("entity.profitcentervoucher.customername1", "zh-HK", "客户名称_hk", "客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）"),

            // entity.profitcentervoucher.suppliercode
            new CultureLineSeedItem("entity.profitcentervoucher.suppliercode", "en-US", "供应商_us", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.profitcentervoucher.suppliercode
            new CultureLineSeedItem("entity.profitcentervoucher.suppliercode", "ja-JP", "供应商_jp", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.profitcentervoucher.suppliercode
            new CultureLineSeedItem("entity.profitcentervoucher.suppliercode", "zh-CN", "供应商", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.profitcentervoucher.suppliercode
            new CultureLineSeedItem("entity.profitcentervoucher.suppliercode", "zh-HK", "供应商_hk", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.profitcentervoucher.suppliername1
            new CultureLineSeedItem("entity.profitcentervoucher.suppliername1", "en-US", "供应商名称_us", "供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）"),
            // entity.profitcentervoucher.suppliername1
            new CultureLineSeedItem("entity.profitcentervoucher.suppliername1", "ja-JP", "供应商名称_jp", "供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）"),
            // entity.profitcentervoucher.suppliername1
            new CultureLineSeedItem("entity.profitcentervoucher.suppliername1", "zh-CN", "供应商名称", "供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）"),
            // entity.profitcentervoucher.suppliername1
            new CultureLineSeedItem("entity.profitcentervoucher.suppliername1", "zh-HK", "供应商名称_hk", "供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）"),

            // entity.profitcentervoucher.profitcentercode
            new CultureLineSeedItem("entity.profitcentervoucher.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.profitcentervoucher.profitcentercode
            new CultureLineSeedItem("entity.profitcentervoucher.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.profitcentervoucher.profitcentercode
            new CultureLineSeedItem("entity.profitcentervoucher.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.profitcentervoucher.profitcentercode
            new CultureLineSeedItem("entity.profitcentervoucher.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),

            // entity.profitcentervoucher.profitcentername
            new CultureLineSeedItem("entity.profitcentervoucher.profitcentername", "en-US", "利润中心描述_us", "利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）"),
            // entity.profitcentervoucher.profitcentername
            new CultureLineSeedItem("entity.profitcentervoucher.profitcentername", "ja-JP", "利润中心描述_jp", "利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）"),
            // entity.profitcentervoucher.profitcentername
            new CultureLineSeedItem("entity.profitcentervoucher.profitcentername", "zh-CN", "利润中心描述", "利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）"),
            // entity.profitcentervoucher.profitcentername
            new CultureLineSeedItem("entity.profitcentervoucher.profitcentername", "zh-HK", "利润中心描述_hk", "利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）"),

            // entity.profitcentervoucher.modelcode
            new CultureLineSeedItem("entity.profitcentervoucher.modelcode", "en-US", "机种编码_us", "机种编码"),
            // entity.profitcentervoucher.modelcode
            new CultureLineSeedItem("entity.profitcentervoucher.modelcode", "ja-JP", "机种编码_jp", "机种编码"),
            // entity.profitcentervoucher.modelcode
            new CultureLineSeedItem("entity.profitcentervoucher.modelcode", "zh-CN", "机种编码", "机种编码"),
            // entity.profitcentervoucher.modelcode
            new CultureLineSeedItem("entity.profitcentervoucher.modelcode", "zh-HK", "机种编码_hk", "机种编码"),

            // entity.profitcentervoucher.materialcode
            new CultureLineSeedItem("entity.profitcentervoucher.materialcode", "en-US", "物料编码_us", "物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),
            // entity.profitcentervoucher.materialcode
            new CultureLineSeedItem("entity.profitcentervoucher.materialcode", "ja-JP", "物料编码_jp", "物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),
            // entity.profitcentervoucher.materialcode
            new CultureLineSeedItem("entity.profitcentervoucher.materialcode", "zh-CN", "物料编码", "物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),
            // entity.profitcentervoucher.materialcode
            new CultureLineSeedItem("entity.profitcentervoucher.materialcode", "zh-HK", "物料编码_hk", "物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),

            // entity.profitcentervoucher.materialdescription
            new CultureLineSeedItem("entity.profitcentervoucher.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.profitcentervoucher.materialdescription
            new CultureLineSeedItem("entity.profitcentervoucher.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.profitcentervoucher.materialdescription
            new CultureLineSeedItem("entity.profitcentervoucher.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.profitcentervoucher.materialdescription
            new CultureLineSeedItem("entity.profitcentervoucher.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),

            // entity.profitcentervoucher.transactionquantity
            new CultureLineSeedItem("entity.profitcentervoucher.transactionquantity", "en-US", "交易数量_us", "交易数量（基本单位数量）"),
            // entity.profitcentervoucher.transactionquantity
            new CultureLineSeedItem("entity.profitcentervoucher.transactionquantity", "ja-JP", "交易数量_jp", "交易数量（基本单位数量）"),
            // entity.profitcentervoucher.transactionquantity
            new CultureLineSeedItem("entity.profitcentervoucher.transactionquantity", "zh-CN", "交易数量", "交易数量（基本单位数量）"),
            // entity.profitcentervoucher.transactionquantity
            new CultureLineSeedItem("entity.profitcentervoucher.transactionquantity", "zh-HK", "交易数量_hk", "交易数量（基本单位数量）"),

            // entity.profitcentervoucher.baseunit
            new CultureLineSeedItem("entity.profitcentervoucher.baseunit", "en-US", "基本单位_us", "基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.profitcentervoucher.baseunit
            new CultureLineSeedItem("entity.profitcentervoucher.baseunit", "ja-JP", "基本单位_jp", "基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.profitcentervoucher.baseunit
            new CultureLineSeedItem("entity.profitcentervoucher.baseunit", "zh-CN", "基本单位", "基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.profitcentervoucher.baseunit
            new CultureLineSeedItem("entity.profitcentervoucher.baseunit", "zh-HK", "基本单位_hk", "基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.profitcentervoucher.transactioncurrencycode
            new CultureLineSeedItem("entity.profitcentervoucher.transactioncurrencycode", "en-US", "交易币种_us", "交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）"),
            // entity.profitcentervoucher.transactioncurrencycode
            new CultureLineSeedItem("entity.profitcentervoucher.transactioncurrencycode", "ja-JP", "交易币种_jp", "交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）"),
            // entity.profitcentervoucher.transactioncurrencycode
            new CultureLineSeedItem("entity.profitcentervoucher.transactioncurrencycode", "zh-CN", "交易币种", "交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）"),
            // entity.profitcentervoucher.transactioncurrencycode
            new CultureLineSeedItem("entity.profitcentervoucher.transactioncurrencycode", "zh-HK", "交易币种_hk", "交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）"),

            // entity.profitcentervoucher.transactionamount
            new CultureLineSeedItem("entity.profitcentervoucher.transactionamount", "en-US", "交易金额_us", "交易金额"),
            // entity.profitcentervoucher.transactionamount
            new CultureLineSeedItem("entity.profitcentervoucher.transactionamount", "ja-JP", "交易金额_jp", "交易金额"),
            // entity.profitcentervoucher.transactionamount
            new CultureLineSeedItem("entity.profitcentervoucher.transactionamount", "zh-CN", "交易金额", "交易金额"),
            // entity.profitcentervoucher.transactionamount
            new CultureLineSeedItem("entity.profitcentervoucher.transactionamount", "zh-HK", "交易金额_hk", "交易金额"),

            // entity.profitcentervoucher.referencevouchercode
            new CultureLineSeedItem("entity.profitcentervoucher.referencevouchercode", "en-US", "参考凭证_us", "参考凭证"),
            // entity.profitcentervoucher.referencevouchercode
            new CultureLineSeedItem("entity.profitcentervoucher.referencevouchercode", "ja-JP", "参考凭证_jp", "参考凭证"),
            // entity.profitcentervoucher.referencevouchercode
            new CultureLineSeedItem("entity.profitcentervoucher.referencevouchercode", "zh-CN", "参考凭证", "参考凭证"),
            // entity.profitcentervoucher.referencevouchercode
            new CultureLineSeedItem("entity.profitcentervoucher.referencevouchercode", "zh-HK", "参考凭证_hk", "参考凭证"),

            // entity.profitcentervoucher.referencelinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.referencelinenumber", "en-US", "参考序号_us", "参考序号"),
            // entity.profitcentervoucher.referencelinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.referencelinenumber", "ja-JP", "参考序号_jp", "参考序号"),
            // entity.profitcentervoucher.referencelinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.referencelinenumber", "zh-CN", "参考序号", "参考序号"),
            // entity.profitcentervoucher.referencelinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.referencelinenumber", "zh-HK", "参考序号_hk", "参考序号"),

            // entity.profitcentervoucher.debitcreditindicator
            new CultureLineSeedItem("entity.profitcentervoucher.debitcreditindicator", "en-US", "借贷方_us", "借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）"),
            // entity.profitcentervoucher.debitcreditindicator
            new CultureLineSeedItem("entity.profitcentervoucher.debitcreditindicator", "ja-JP", "借贷方_jp", "借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）"),
            // entity.profitcentervoucher.debitcreditindicator
            new CultureLineSeedItem("entity.profitcentervoucher.debitcreditindicator", "zh-CN", "借贷方", "借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）"),
            // entity.profitcentervoucher.debitcreditindicator
            new CultureLineSeedItem("entity.profitcentervoucher.debitcreditindicator", "zh-HK", "借贷方_hk", "借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）"),

            // entity.profitcentervoucher.accounttitlecode
            new CultureLineSeedItem("entity.profitcentervoucher.accounttitlecode", "en-US", "科目编码_us", "科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）"),
            // entity.profitcentervoucher.accounttitlecode
            new CultureLineSeedItem("entity.profitcentervoucher.accounttitlecode", "ja-JP", "科目编码_jp", "科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）"),
            // entity.profitcentervoucher.accounttitlecode
            new CultureLineSeedItem("entity.profitcentervoucher.accounttitlecode", "zh-CN", "科目编码", "科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）"),
            // entity.profitcentervoucher.accounttitlecode
            new CultureLineSeedItem("entity.profitcentervoucher.accounttitlecode", "zh-HK", "科目编码_hk", "科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）"),

            // entity.profitcentervoucher.accounttitlename
            new CultureLineSeedItem("entity.profitcentervoucher.accounttitlename", "en-US", "科目描述_us", "科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.profitcentervoucher.accounttitlename
            new CultureLineSeedItem("entity.profitcentervoucher.accounttitlename", "ja-JP", "科目描述_jp", "科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.profitcentervoucher.accounttitlename
            new CultureLineSeedItem("entity.profitcentervoucher.accounttitlename", "zh-CN", "科目描述", "科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),
            // entity.profitcentervoucher.accounttitlename
            new CultureLineSeedItem("entity.profitcentervoucher.accounttitlename", "zh-HK", "科目描述_hk", "科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）"),

            // entity.profitcentervoucher.type
            new CultureLineSeedItem("entity.profitcentervoucher.type", "en-US", "凭证类型_us", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）"),
            // entity.profitcentervoucher.type
            new CultureLineSeedItem("entity.profitcentervoucher.type", "ja-JP", "凭证类型_jp", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）"),
            // entity.profitcentervoucher.type
            new CultureLineSeedItem("entity.profitcentervoucher.type", "zh-CN", "凭证类型", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）"),
            // entity.profitcentervoucher.type
            new CultureLineSeedItem("entity.profitcentervoucher.type", "zh-HK", "凭证类型_hk", "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）"),

            // entity.profitcentervoucher.name
            new CultureLineSeedItem("entity.profitcentervoucher.name", "en-US", "凭证名称_us", "凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）"),
            // entity.profitcentervoucher.name
            new CultureLineSeedItem("entity.profitcentervoucher.name", "ja-JP", "凭证名称_jp", "凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）"),
            // entity.profitcentervoucher.name
            new CultureLineSeedItem("entity.profitcentervoucher.name", "zh-CN", "凭证名称", "凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）"),
            // entity.profitcentervoucher.name
            new CultureLineSeedItem("entity.profitcentervoucher.name", "zh-HK", "凭证名称_hk", "凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）"),

            // entity.profitcentervoucher.prodordertype
            new CultureLineSeedItem("entity.profitcentervoucher.prodordertype", "en-US", "生产工单类别_us", "生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）"),
            // entity.profitcentervoucher.prodordertype
            new CultureLineSeedItem("entity.profitcentervoucher.prodordertype", "ja-JP", "生产工单类别_jp", "生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）"),
            // entity.profitcentervoucher.prodordertype
            new CultureLineSeedItem("entity.profitcentervoucher.prodordertype", "zh-CN", "生产工单类别", "生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）"),
            // entity.profitcentervoucher.prodordertype
            new CultureLineSeedItem("entity.profitcentervoucher.prodordertype", "zh-HK", "生产工单类别_hk", "生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）"),

            // entity.profitcentervoucher.prodordercode
            new CultureLineSeedItem("entity.profitcentervoucher.prodordercode", "en-US", "生产工单_us", "生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),
            // entity.profitcentervoucher.prodordercode
            new CultureLineSeedItem("entity.profitcentervoucher.prodordercode", "ja-JP", "生产工单_jp", "生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),
            // entity.profitcentervoucher.prodordercode
            new CultureLineSeedItem("entity.profitcentervoucher.prodordercode", "zh-CN", "生产工单", "生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),
            // entity.profitcentervoucher.prodordercode
            new CultureLineSeedItem("entity.profitcentervoucher.prodordercode", "zh-HK", "生产工单_hk", "生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),

            // entity.profitcentervoucher.materialtype
            new CultureLineSeedItem("entity.profitcentervoucher.materialtype", "en-US", "物料类型_us", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),
            // entity.profitcentervoucher.materialtype
            new CultureLineSeedItem("entity.profitcentervoucher.materialtype", "ja-JP", "物料类型_jp", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),
            // entity.profitcentervoucher.materialtype
            new CultureLineSeedItem("entity.profitcentervoucher.materialtype", "zh-CN", "物料类型", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),
            // entity.profitcentervoucher.materialtype
            new CultureLineSeedItem("entity.profitcentervoucher.materialtype", "zh-HK", "物料类型_hk", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),

            // entity.profitcentervoucher.movementtype
            new CultureLineSeedItem("entity.profitcentervoucher.movementtype", "en-US", "移动类型_us", "移动类型（字典 logistics_materials_movement_type；DictValue=101 等）"),
            // entity.profitcentervoucher.movementtype
            new CultureLineSeedItem("entity.profitcentervoucher.movementtype", "ja-JP", "移动类型_jp", "移动类型（字典 logistics_materials_movement_type；DictValue=101 等）"),
            // entity.profitcentervoucher.movementtype
            new CultureLineSeedItem("entity.profitcentervoucher.movementtype", "zh-CN", "移动类型", "移动类型（字典 logistics_materials_movement_type；DictValue=101 等）"),
            // entity.profitcentervoucher.movementtype
            new CultureLineSeedItem("entity.profitcentervoucher.movementtype", "zh-HK", "移动类型_hk", "移动类型（字典 logistics_materials_movement_type；DictValue=101 等）"),

            // entity.profitcentervoucher.purchaseordercode
            new CultureLineSeedItem("entity.profitcentervoucher.purchaseordercode", "en-US", "采购订单_us", "采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),
            // entity.profitcentervoucher.purchaseordercode
            new CultureLineSeedItem("entity.profitcentervoucher.purchaseordercode", "ja-JP", "采购订单_jp", "采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),
            // entity.profitcentervoucher.purchaseordercode
            new CultureLineSeedItem("entity.profitcentervoucher.purchaseordercode", "zh-CN", "采购订单", "采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),
            // entity.profitcentervoucher.purchaseordercode
            new CultureLineSeedItem("entity.profitcentervoucher.purchaseordercode", "zh-HK", "采购订单_hk", "采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),

            // entity.profitcentervoucher.purchaseorderlinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.purchaseorderlinenumber", "en-US", "采购订单序号_us", "采购订单序号（对应采购订单行 LineNumber）"),
            // entity.profitcentervoucher.purchaseorderlinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.purchaseorderlinenumber", "ja-JP", "采购订单序号_jp", "采购订单序号（对应采购订单行 LineNumber）"),
            // entity.profitcentervoucher.purchaseorderlinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.purchaseorderlinenumber", "zh-CN", "采购订单序号", "采购订单序号（对应采购订单行 LineNumber）"),
            // entity.profitcentervoucher.purchaseorderlinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.purchaseorderlinenumber", "zh-HK", "采购订单序号_hk", "采购订单序号（对应采购订单行 LineNumber）"),

            // entity.profitcentervoucher.salesordercode
            new CultureLineSeedItem("entity.profitcentervoucher.salesordercode", "en-US", "销售订单_us", "销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）"),
            // entity.profitcentervoucher.salesordercode
            new CultureLineSeedItem("entity.profitcentervoucher.salesordercode", "ja-JP", "销售订单_jp", "销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）"),
            // entity.profitcentervoucher.salesordercode
            new CultureLineSeedItem("entity.profitcentervoucher.salesordercode", "zh-CN", "销售订单", "销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）"),
            // entity.profitcentervoucher.salesordercode
            new CultureLineSeedItem("entity.profitcentervoucher.salesordercode", "zh-HK", "销售订单_hk", "销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）"),

            // entity.profitcentervoucher.salesorderlinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.salesorderlinenumber", "en-US", "销售订单序号_us", "销售订单序号（对应销售订单行 LineNumber）"),
            // entity.profitcentervoucher.salesorderlinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.salesorderlinenumber", "ja-JP", "销售订单序号_jp", "销售订单序号（对应销售订单行 LineNumber）"),
            // entity.profitcentervoucher.salesorderlinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.salesorderlinenumber", "zh-CN", "销售订单序号", "销售订单序号（对应销售订单行 LineNumber）"),
            // entity.profitcentervoucher.salesorderlinenumber
            new CultureLineSeedItem("entity.profitcentervoucher.salesorderlinenumber", "zh-HK", "销售订单序号_hk", "销售订单序号（对应销售订单行 LineNumber）"),

            // entity.profitcentervoucher.postedby
            new CultureLineSeedItem("entity.profitcentervoucher.postedby", "en-US", "过帐人_us", "过帐人"),
            // entity.profitcentervoucher.postedby
            new CultureLineSeedItem("entity.profitcentervoucher.postedby", "ja-JP", "过帐人_jp", "过帐人"),
            // entity.profitcentervoucher.postedby
            new CultureLineSeedItem("entity.profitcentervoucher.postedby", "zh-CN", "过帐人", "过帐人"),
            // entity.profitcentervoucher.postedby
            new CultureLineSeedItem("entity.profitcentervoucher.postedby", "zh-HK", "过帐人_hk", "过帐人"),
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
