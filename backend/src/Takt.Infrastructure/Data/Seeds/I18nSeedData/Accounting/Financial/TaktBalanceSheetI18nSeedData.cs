// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktBalanceSheetI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktBalanceSheet 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktBalanceSheet 实体国际化翻译种子（键前缀 entity.balancesheet.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktBalanceSheetI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktBalanceSheet 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 balancesheet 实体翻译...", tenantCode);

        foreach (var item in GetBalanceSheetTranslations())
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

        TaktLogger.Information("TaktBalanceSheet 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktBalanceSheet 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.balancesheet._self / entity.balancesheet.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetBalanceSheetTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.balancesheet._self
            new CultureLineSeedItem("entity.balancesheet._self", "en-US", "Balance Sheet Information_us", "实体名称"),
            // entity.balancesheet._self
            new CultureLineSeedItem("entity.balancesheet._self", "ja-JP", "资产负债表行信息_jp", "实体名称"),
            // entity.balancesheet._self
            new CultureLineSeedItem("entity.balancesheet._self", "zh-CN", "资产负债表行信息", "实体名称"),
            // entity.balancesheet._self
            new CultureLineSeedItem("entity.balancesheet._self", "zh-HK", "资产负债表行信息_hk", "实体名称"),

            // entity.balancesheet.periodcode
            new CultureLineSeedItem("entity.balancesheet.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；Length=7；资产负债表日所属报告期）"),
            // entity.balancesheet.periodcode
            new CultureLineSeedItem("entity.balancesheet.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；Length=7；资产负债表日所属报告期）"),
            // entity.balancesheet.periodcode
            new CultureLineSeedItem("entity.balancesheet.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；Length=7；资产负债表日所属报告期）"),
            // entity.balancesheet.periodcode
            new CultureLineSeedItem("entity.balancesheet.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；Length=7；资产负债表日所属报告期）"),

            // entity.balancesheet.statementlinecode
            new CultureLineSeedItem("entity.balancesheet.statementlinecode", "en-US", "报表项目编码_us", "报表项目编码（资产负债表行项目；可与总账科目多对一映射）"),
            // entity.balancesheet.statementlinecode
            new CultureLineSeedItem("entity.balancesheet.statementlinecode", "ja-JP", "报表项目编码_jp", "报表项目编码（资产负债表行项目；可与总账科目多对一映射）"),
            // entity.balancesheet.statementlinecode
            new CultureLineSeedItem("entity.balancesheet.statementlinecode", "zh-CN", "报表项目编码", "报表项目编码（资产负债表行项目；可与总账科目多对一映射）"),
            // entity.balancesheet.statementlinecode
            new CultureLineSeedItem("entity.balancesheet.statementlinecode", "zh-HK", "报表项目编码_hk", "报表项目编码（资产负债表行项目；可与总账科目多对一映射）"),

            // entity.balancesheet.statementlinename
            new CultureLineSeedItem("entity.balancesheet.statementlinename", "en-US", "报表项目名称_us", "报表项目名称（如「货币资金」「应付账款」「未分配利润」）"),
            // entity.balancesheet.statementlinename
            new CultureLineSeedItem("entity.balancesheet.statementlinename", "ja-JP", "报表项目名称_jp", "报表项目名称（如「货币资金」「应付账款」「未分配利润」）"),
            // entity.balancesheet.statementlinename
            new CultureLineSeedItem("entity.balancesheet.statementlinename", "zh-CN", "报表项目名称", "报表项目名称（如「货币资金」「应付账款」「未分配利润」）"),
            // entity.balancesheet.statementlinename
            new CultureLineSeedItem("entity.balancesheet.statementlinename", "zh-HK", "报表项目名称_hk", "报表项目名称（如「货币资金」「应付账款」「未分配利润」）"),

            // entity.balancesheet.accounttitlecode
            new CultureLineSeedItem("entity.balancesheet.accounttitlecode", "en-US", "会计科目编码_us", "会计科目编码（可选；选项 TaktAccountTitles/options，用于追溯总账）"),
            // entity.balancesheet.accounttitlecode
            new CultureLineSeedItem("entity.balancesheet.accounttitlecode", "ja-JP", "会计科目编码_jp", "会计科目编码（可选；选项 TaktAccountTitles/options，用于追溯总账）"),
            // entity.balancesheet.accounttitlecode
            new CultureLineSeedItem("entity.balancesheet.accounttitlecode", "zh-CN", "会计科目编码", "会计科目编码（可选；选项 TaktAccountTitles/options，用于追溯总账）"),
            // entity.balancesheet.accounttitlecode
            new CultureLineSeedItem("entity.balancesheet.accounttitlecode", "zh-HK", "会计科目编码_hk", "会计科目编码（可选；选项 TaktAccountTitles/options，用于追溯总账）"),

            // entity.balancesheet.accounttitlename
            new CultureLineSeedItem("entity.balancesheet.accounttitlename", "en-US", "会计科目名称_us", "会计科目名称（冗余）"),
            // entity.balancesheet.accounttitlename
            new CultureLineSeedItem("entity.balancesheet.accounttitlename", "ja-JP", "会计科目名称_jp", "会计科目名称（冗余）"),
            // entity.balancesheet.accounttitlename
            new CultureLineSeedItem("entity.balancesheet.accounttitlename", "zh-CN", "会计科目名称", "会计科目名称（冗余）"),
            // entity.balancesheet.accounttitlename
            new CultureLineSeedItem("entity.balancesheet.accounttitlename", "zh-HK", "会计科目名称_hk", "会计科目名称（冗余）"),

            // entity.balancesheet.linecategory
            new CultureLineSeedItem("entity.balancesheet.linecategory", "en-US", "行类别_us", "行类别（字典 accounting_financial_balance_sheet_line_category；1=流动资产，2=非流动资产，3=流动负债，4=非流动负债，5=所有者权益；对齐 CAS/IAS 1 流动非流动列报）"),
            // entity.balancesheet.linecategory
            new CultureLineSeedItem("entity.balancesheet.linecategory", "ja-JP", "行类别_jp", "行类别（字典 accounting_financial_balance_sheet_line_category；1=流动资产，2=非流动资产，3=流动负债，4=非流动负债，5=所有者权益；对齐 CAS/IAS 1 流动非流动列报）"),
            // entity.balancesheet.linecategory
            new CultureLineSeedItem("entity.balancesheet.linecategory", "zh-CN", "行类别", "行类别（字典 accounting_financial_balance_sheet_line_category；1=流动资产，2=非流动资产，3=流动负债，4=非流动负债，5=所有者权益；对齐 CAS/IAS 1 流动非流动列报）"),
            // entity.balancesheet.linecategory
            new CultureLineSeedItem("entity.balancesheet.linecategory", "zh-HK", "行类别_hk", "行类别（字典 accounting_financial_balance_sheet_line_category；1=流动资产，2=非流动资产，3=流动负债，4=非流动负债，5=所有者权益；对齐 CAS/IAS 1 流动非流动列报）"),

            // entity.balancesheet.balancedirection
            new CultureLineSeedItem("entity.balancesheet.balancedirection", "en-US", "余额方向_us", "余额方向（0=借方余额为正列报，1=贷方余额为正列报；资产多为借方，负债权益多为贷方）"),
            // entity.balancesheet.balancedirection
            new CultureLineSeedItem("entity.balancesheet.balancedirection", "ja-JP", "余额方向_jp", "余额方向（0=借方余额为正列报，1=贷方余额为正列报；资产多为借方，负债权益多为贷方）"),
            // entity.balancesheet.balancedirection
            new CultureLineSeedItem("entity.balancesheet.balancedirection", "zh-CN", "余额方向", "余额方向（0=借方余额为正列报，1=贷方余额为正列报；资产多为借方，负债权益多为贷方）"),
            // entity.balancesheet.balancedirection
            new CultureLineSeedItem("entity.balancesheet.balancedirection", "zh-HK", "余额方向_hk", "余额方向（0=借方余额为正列报，1=贷方余额为正列报；资产多为借方，负债权益多为贷方）"),

            // entity.balancesheet.istotalline
            new CultureLineSeedItem("entity.balancesheet.istotalline", "en-US", "是否合计行_us", "是否合计/小计行（字典 sys_yes_no；1=是，0=否；合计行一般不直接来自单一科目发生额）"),
            // entity.balancesheet.istotalline
            new CultureLineSeedItem("entity.balancesheet.istotalline", "ja-JP", "是否合计行_jp", "是否合计/小计行（字典 sys_yes_no；1=是，0=否；合计行一般不直接来自单一科目发生额）"),
            // entity.balancesheet.istotalline
            new CultureLineSeedItem("entity.balancesheet.istotalline", "zh-CN", "是否合计行", "是否合计/小计行（字典 sys_yes_no；1=是，0=否；合计行一般不直接来自单一科目发生额）"),
            // entity.balancesheet.istotalline
            new CultureLineSeedItem("entity.balancesheet.istotalline", "zh-HK", "是否合计行_hk", "是否合计/小计行（字典 sys_yes_no；1=是，0=否；合计行一般不直接来自单一科目发生额）"),

            // entity.balancesheet.openingbalance
            new CultureLineSeedItem("entity.balancesheet.openingbalance", "en-US", "期初余额_us", "期初余额（总账口径）"),
            // entity.balancesheet.openingbalance
            new CultureLineSeedItem("entity.balancesheet.openingbalance", "ja-JP", "期初余额_jp", "期初余额（总账口径）"),
            // entity.balancesheet.openingbalance
            new CultureLineSeedItem("entity.balancesheet.openingbalance", "zh-CN", "期初余额", "期初余额（总账口径）"),
            // entity.balancesheet.openingbalance
            new CultureLineSeedItem("entity.balancesheet.openingbalance", "zh-HK", "期初余额_hk", "期初余额（总账口径）"),

            // entity.balancesheet.debitamount
            new CultureLineSeedItem("entity.balancesheet.debitamount", "en-US", "借方发生额_us", "本期借方发生额"),
            // entity.balancesheet.debitamount
            new CultureLineSeedItem("entity.balancesheet.debitamount", "ja-JP", "借方发生额_jp", "本期借方发生额"),
            // entity.balancesheet.debitamount
            new CultureLineSeedItem("entity.balancesheet.debitamount", "zh-CN", "借方发生额", "本期借方发生额"),
            // entity.balancesheet.debitamount
            new CultureLineSeedItem("entity.balancesheet.debitamount", "zh-HK", "借方发生额_hk", "本期借方发生额"),

            // entity.balancesheet.creditamount
            new CultureLineSeedItem("entity.balancesheet.creditamount", "en-US", "贷方发生额_us", "本期贷方发生额"),
            // entity.balancesheet.creditamount
            new CultureLineSeedItem("entity.balancesheet.creditamount", "ja-JP", "贷方发生额_jp", "本期贷方发生额"),
            // entity.balancesheet.creditamount
            new CultureLineSeedItem("entity.balancesheet.creditamount", "zh-CN", "贷方发生额", "本期贷方发生额"),
            // entity.balancesheet.creditamount
            new CultureLineSeedItem("entity.balancesheet.creditamount", "zh-HK", "贷方发生额_hk", "本期贷方发生额"),

            // entity.balancesheet.closingbalance
            new CultureLineSeedItem("entity.balancesheet.closingbalance", "en-US", "期末余额_us", "期末余额（总账口径；借方余额科目≈期初+借方−贷方，贷方余额科目≈期初+贷方−借方）"),
            // entity.balancesheet.closingbalance
            new CultureLineSeedItem("entity.balancesheet.closingbalance", "ja-JP", "期末余额_jp", "期末余额（总账口径；借方余额科目≈期初+借方−贷方，贷方余额科目≈期初+贷方−借方）"),
            // entity.balancesheet.closingbalance
            new CultureLineSeedItem("entity.balancesheet.closingbalance", "zh-CN", "期末余额", "期末余额（总账口径；借方余额科目≈期初+借方−贷方，贷方余额科目≈期初+贷方−借方）"),
            // entity.balancesheet.closingbalance
            new CultureLineSeedItem("entity.balancesheet.closingbalance", "zh-HK", "期末余额_hk", "期末余额（总账口径；借方余额科目≈期初+借方−贷方，贷方余额科目≈期初+贷方−借方）"),

            // entity.balancesheet.presentationamount
            new CultureLineSeedItem("entity.balancesheet.presentationamount", "en-US", "期末列报金额_us", "期末列报金额（按余额方向调整后的报表数列；CAS/IAS 1 比较列报用）"),
            // entity.balancesheet.presentationamount
            new CultureLineSeedItem("entity.balancesheet.presentationamount", "ja-JP", "期末列报金额_jp", "期末列报金额（按余额方向调整后的报表数列；CAS/IAS 1 比较列报用）"),
            // entity.balancesheet.presentationamount
            new CultureLineSeedItem("entity.balancesheet.presentationamount", "zh-CN", "期末列报金额", "期末列报金额（按余额方向调整后的报表数列；CAS/IAS 1 比较列报用）"),
            // entity.balancesheet.presentationamount
            new CultureLineSeedItem("entity.balancesheet.presentationamount", "zh-HK", "期末列报金额_hk", "期末列报金额（按余额方向调整后的报表数列；CAS/IAS 1 比较列报用）"),

            // entity.balancesheet.priorperiodamount
            new CultureLineSeedItem("entity.balancesheet.priorperiodamount", "en-US", "上期列报金额_us", "上期列报金额（比较信息；IAS 1 / CAS 要求列示比较期）"),
            // entity.balancesheet.priorperiodamount
            new CultureLineSeedItem("entity.balancesheet.priorperiodamount", "ja-JP", "上期列报金额_jp", "上期列报金额（比较信息；IAS 1 / CAS 要求列示比较期）"),
            // entity.balancesheet.priorperiodamount
            new CultureLineSeedItem("entity.balancesheet.priorperiodamount", "zh-CN", "上期列报金额", "上期列报金额（比较信息；IAS 1 / CAS 要求列示比较期）"),
            // entity.balancesheet.priorperiodamount
            new CultureLineSeedItem("entity.balancesheet.priorperiodamount", "zh-HK", "上期列报金额_hk", "上期列报金额（比较信息；IAS 1 / CAS 要求列示比较期）"),

            // entity.balancesheet.currencycode
            new CultureLineSeedItem("entity.balancesheet.currencycode", "en-US", "币种_us", "币种（字典 accounting_financial_currency_code；报告货币）"),
            // entity.balancesheet.currencycode
            new CultureLineSeedItem("entity.balancesheet.currencycode", "ja-JP", "币种_jp", "币种（字典 accounting_financial_currency_code；报告货币）"),
            // entity.balancesheet.currencycode
            new CultureLineSeedItem("entity.balancesheet.currencycode", "zh-CN", "币种", "币种（字典 accounting_financial_currency_code；报告货币）"),
            // entity.balancesheet.currencycode
            new CultureLineSeedItem("entity.balancesheet.currencycode", "zh-HK", "币种_hk", "币种（字典 accounting_financial_currency_code；报告货币）"),

            // entity.balancesheet.sortorder
            new CultureLineSeedItem("entity.balancesheet.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前；应与报表印刷顺序一致）"),
            // entity.balancesheet.sortorder
            new CultureLineSeedItem("entity.balancesheet.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前；应与报表印刷顺序一致）"),
            // entity.balancesheet.sortorder
            new CultureLineSeedItem("entity.balancesheet.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前；应与报表印刷顺序一致）"),
            // entity.balancesheet.sortorder
            new CultureLineSeedItem("entity.balancesheet.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前；应与报表印刷顺序一致）"),

            // entity.balancesheet.status
            new CultureLineSeedItem("entity.balancesheet.status", "en-US", "状态_us", "状态（字典 sys_normal_disable；1=启用，0=停用）"),
            // entity.balancesheet.status
            new CultureLineSeedItem("entity.balancesheet.status", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；1=启用，0=停用）"),
            // entity.balancesheet.status
            new CultureLineSeedItem("entity.balancesheet.status", "zh-CN", "状态", "状态（字典 sys_normal_disable；1=启用，0=停用）"),
            // entity.balancesheet.status
            new CultureLineSeedItem("entity.balancesheet.status", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；1=启用，0=停用）"),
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
