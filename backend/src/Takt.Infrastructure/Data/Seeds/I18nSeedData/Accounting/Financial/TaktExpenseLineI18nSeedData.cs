// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktExpenseLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktExpenseLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktExpenseLine 实体国际化翻译种子（键前缀 entity.expenseline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktExpenseLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktExpenseLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 expenseline 实体翻译...", tenantCode);

        foreach (var item in GetExpenseLineTranslations())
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

        TaktLogger.Information("TaktExpenseLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktExpenseLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.expenseline._self / entity.expenseline.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetExpenseLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.expenseline._self
            new CultureLineSeedItem("entity.expenseline._self", "en-US", "Expense Line Information_us", "实体名称"),
            // entity.expenseline._self
            new CultureLineSeedItem("entity.expenseline._self", "ja-JP", "费用明细信息_jp", "实体名称"),
            // entity.expenseline._self
            new CultureLineSeedItem("entity.expenseline._self", "zh-CN", "费用明细信息", "实体名称"),
            // entity.expenseline._self
            new CultureLineSeedItem("entity.expenseline._self", "zh-HK", "费用明细信息_hk", "实体名称"),

            // entity.expenseline.expenseheaderid
            new CultureLineSeedItem("entity.expenseline.expenseheaderid", "en-US", "费用单ID_us", "费用单 ID（主子表关系）"),
            // entity.expenseline.expenseheaderid
            new CultureLineSeedItem("entity.expenseline.expenseheaderid", "ja-JP", "费用单ID_jp", "费用单 ID（主子表关系）"),
            // entity.expenseline.expenseheaderid
            new CultureLineSeedItem("entity.expenseline.expenseheaderid", "zh-CN", "费用单ID", "费用单 ID（主子表关系）"),
            // entity.expenseline.expenseheaderid
            new CultureLineSeedItem("entity.expenseline.expenseheaderid", "zh-HK", "费用单ID_hk", "费用单 ID（主子表关系）"),

            // entity.expenseline.expensecode
            new CultureLineSeedItem("entity.expenseline.expensecode", "en-US", "费用单编码_us", "费用单编码（冗余，便于查询）"),
            // entity.expenseline.expensecode
            new CultureLineSeedItem("entity.expenseline.expensecode", "ja-JP", "费用单编码_jp", "费用单编码（冗余，便于查询）"),
            // entity.expenseline.expensecode
            new CultureLineSeedItem("entity.expenseline.expensecode", "zh-CN", "费用单编码", "费用单编码（冗余，便于查询）"),
            // entity.expenseline.expensecode
            new CultureLineSeedItem("entity.expenseline.expensecode", "zh-HK", "费用单编码_hk", "费用单编码（冗余，便于查询）"),

            // entity.expenseline.linenumber
            new CultureLineSeedItem("entity.expenseline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.expenseline.linenumber
            new CultureLineSeedItem("entity.expenseline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.expenseline.linenumber
            new CultureLineSeedItem("entity.expenseline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.expenseline.linenumber
            new CultureLineSeedItem("entity.expenseline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.expenseline.allocationcategory
            new CultureLineSeedItem("entity.expenseline.allocationcategory", "en-US", "分配类别_us", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用明细共用）"),
            // entity.expenseline.allocationcategory
            new CultureLineSeedItem("entity.expenseline.allocationcategory", "ja-JP", "分配类别_jp", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用明细共用）"),
            // entity.expenseline.allocationcategory
            new CultureLineSeedItem("entity.expenseline.allocationcategory", "zh-CN", "分配类别", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用明细共用）"),
            // entity.expenseline.allocationcategory
            new CultureLineSeedItem("entity.expenseline.allocationcategory", "zh-HK", "分配类别_hk", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用明细共用）"),

            // entity.expenseline.itemname
            new CultureLineSeedItem("entity.expenseline.itemname", "en-US", "明细项名称_us", "明细项名称"),
            // entity.expenseline.itemname
            new CultureLineSeedItem("entity.expenseline.itemname", "ja-JP", "明细项名称_jp", "明细项名称"),
            // entity.expenseline.itemname
            new CultureLineSeedItem("entity.expenseline.itemname", "zh-CN", "明细项名称", "明细项名称"),
            // entity.expenseline.itemname
            new CultureLineSeedItem("entity.expenseline.itemname", "zh-HK", "明细项名称_hk", "明细项名称"),

            // entity.expenseline.itemdescription
            new CultureLineSeedItem("entity.expenseline.itemdescription", "en-US", "明细项说明_us", "明细项说明"),
            // entity.expenseline.itemdescription
            new CultureLineSeedItem("entity.expenseline.itemdescription", "ja-JP", "明细项说明_jp", "明细项说明"),
            // entity.expenseline.itemdescription
            new CultureLineSeedItem("entity.expenseline.itemdescription", "zh-CN", "明细项说明", "明细项说明"),
            // entity.expenseline.itemdescription
            new CultureLineSeedItem("entity.expenseline.itemdescription", "zh-HK", "明细项说明_hk", "明细项说明"),

            // entity.expenseline.itemquantity
            new CultureLineSeedItem("entity.expenseline.itemquantity", "en-US", "数量_us", "数量"),
            // entity.expenseline.itemquantity
            new CultureLineSeedItem("entity.expenseline.itemquantity", "ja-JP", "数量_jp", "数量"),
            // entity.expenseline.itemquantity
            new CultureLineSeedItem("entity.expenseline.itemquantity", "zh-CN", "数量", "数量"),
            // entity.expenseline.itemquantity
            new CultureLineSeedItem("entity.expenseline.itemquantity", "zh-HK", "数量_hk", "数量"),

            // entity.expenseline.itemamount
            new CultureLineSeedItem("entity.expenseline.itemamount", "en-US", "金额_us", "金额"),
            // entity.expenseline.itemamount
            new CultureLineSeedItem("entity.expenseline.itemamount", "ja-JP", "金额_jp", "金额"),
            // entity.expenseline.itemamount
            new CultureLineSeedItem("entity.expenseline.itemamount", "zh-CN", "金额", "金额"),
            // entity.expenseline.itemamount
            new CultureLineSeedItem("entity.expenseline.itemamount", "zh-HK", "金额_hk", "金额"),

            // entity.expenseline.accounttitle
            new CultureLineSeedItem("entity.expenseline.accounttitle", "en-US", "会计科目_us", "会计科目（选项 TaktAccountTitles/options；DictValue=Id）"),
            // entity.expenseline.accounttitle
            new CultureLineSeedItem("entity.expenseline.accounttitle", "ja-JP", "会计科目_jp", "会计科目（选项 TaktAccountTitles/options；DictValue=Id）"),
            // entity.expenseline.accounttitle
            new CultureLineSeedItem("entity.expenseline.accounttitle", "zh-CN", "会计科目", "会计科目（选项 TaktAccountTitles/options；DictValue=Id）"),
            // entity.expenseline.accounttitle
            new CultureLineSeedItem("entity.expenseline.accounttitle", "zh-HK", "会计科目_hk", "会计科目（选项 TaktAccountTitles/options；DictValue=Id）"),

            // entity.expenseline.invoicecode
            new CultureLineSeedItem("entity.expenseline.invoicecode", "en-US", "发票号码_us", "发票号码"),
            // entity.expenseline.invoicecode
            new CultureLineSeedItem("entity.expenseline.invoicecode", "ja-JP", "发票号码_jp", "发票号码"),
            // entity.expenseline.invoicecode
            new CultureLineSeedItem("entity.expenseline.invoicecode", "zh-CN", "发票号码", "发票号码"),
            // entity.expenseline.invoicecode
            new CultureLineSeedItem("entity.expenseline.invoicecode", "zh-HK", "发票号码_hk", "发票号码"),

            // entity.expenseline.date
            new CultureLineSeedItem("entity.expenseline.date", "en-US", "费用发生日期_us", "费用发生日期"),
            // entity.expenseline.date
            new CultureLineSeedItem("entity.expenseline.date", "ja-JP", "费用发生日期_jp", "费用发生日期"),
            // entity.expenseline.date
            new CultureLineSeedItem("entity.expenseline.date", "zh-CN", "费用发生日期", "费用发生日期"),
            // entity.expenseline.date
            new CultureLineSeedItem("entity.expenseline.date", "zh-HK", "费用发生日期_hk", "费用发生日期"),

            // entity.expenseline.isobsolete
            new CultureLineSeedItem("entity.expenseline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.expenseline.isobsolete
            new CultureLineSeedItem("entity.expenseline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.expenseline.isobsolete
            new CultureLineSeedItem("entity.expenseline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.expenseline.isobsolete
            new CultureLineSeedItem("entity.expenseline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
