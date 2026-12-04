// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktCountersignLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCountersignLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCountersignLine 实体国际化翻译种子（键前缀 entity.countersignline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCountersignLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCountersignLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 countersignline 实体翻译...", tenantCode);

        foreach (var item in GetCountersignLineTranslations())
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

        TaktLogger.Information("TaktCountersignLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCountersignLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.countersignline._self / entity.countersignline.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCountersignLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.countersignline._self
            new CultureLineSeedItem("entity.countersignline._self", "en-US", "Countersign Line Information_us", "实体名称"),
            // entity.countersignline._self
            new CultureLineSeedItem("entity.countersignline._self", "ja-JP", "会签明细信息_jp", "实体名称"),
            // entity.countersignline._self
            new CultureLineSeedItem("entity.countersignline._self", "zh-CN", "会签明细信息", "实体名称"),
            // entity.countersignline._self
            new CultureLineSeedItem("entity.countersignline._self", "zh-HK", "会签明细信息_hk", "实体名称"),

            // entity.countersignline.countersignheaderid
            new CultureLineSeedItem("entity.countersignline.countersignheaderid", "en-US", "会签单ID_us", "会签单 ID（主子表关系）"),
            // entity.countersignline.countersignheaderid
            new CultureLineSeedItem("entity.countersignline.countersignheaderid", "ja-JP", "会签单ID_jp", "会签单 ID（主子表关系）"),
            // entity.countersignline.countersignheaderid
            new CultureLineSeedItem("entity.countersignline.countersignheaderid", "zh-CN", "会签单ID", "会签单 ID（主子表关系）"),
            // entity.countersignline.countersignheaderid
            new CultureLineSeedItem("entity.countersignline.countersignheaderid", "zh-HK", "会签单ID_hk", "会签单 ID（主子表关系）"),

            // entity.countersignline.countersigncode
            new CultureLineSeedItem("entity.countersignline.countersigncode", "en-US", "会签编码_us", "会签编码（冗余，便于查询）"),
            // entity.countersignline.countersigncode
            new CultureLineSeedItem("entity.countersignline.countersigncode", "ja-JP", "会签编码_jp", "会签编码（冗余，便于查询）"),
            // entity.countersignline.countersigncode
            new CultureLineSeedItem("entity.countersignline.countersigncode", "zh-CN", "会签编码", "会签编码（冗余，便于查询）"),
            // entity.countersignline.countersigncode
            new CultureLineSeedItem("entity.countersignline.countersigncode", "zh-HK", "会签编码_hk", "会签编码（冗余，便于查询）"),

            // entity.countersignline.linenumber
            new CultureLineSeedItem("entity.countersignline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.countersignline.linenumber
            new CultureLineSeedItem("entity.countersignline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.countersignline.linenumber
            new CultureLineSeedItem("entity.countersignline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.countersignline.linenumber
            new CultureLineSeedItem("entity.countersignline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.countersignline.allocationcategory
            new CultureLineSeedItem("entity.countersignline.allocationcategory", "en-US", "分配类别_us", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用明细共用）"),
            // entity.countersignline.allocationcategory
            new CultureLineSeedItem("entity.countersignline.allocationcategory", "ja-JP", "分配类别_jp", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用明细共用）"),
            // entity.countersignline.allocationcategory
            new CultureLineSeedItem("entity.countersignline.allocationcategory", "zh-CN", "分配类别", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用明细共用）"),
            // entity.countersignline.allocationcategory
            new CultureLineSeedItem("entity.countersignline.allocationcategory", "zh-HK", "分配类别_hk", "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用明细共用）"),

            // entity.countersignline.accounttitle
            new CultureLineSeedItem("entity.countersignline.accounttitle", "en-US", "会计科目_us", "会计科目（选项 TaktAccountTitles/options；DictValue=Id）"),
            // entity.countersignline.accounttitle
            new CultureLineSeedItem("entity.countersignline.accounttitle", "ja-JP", "会计科目_jp", "会计科目（选项 TaktAccountTitles/options；DictValue=Id）"),
            // entity.countersignline.accounttitle
            new CultureLineSeedItem("entity.countersignline.accounttitle", "zh-CN", "会计科目", "会计科目（选项 TaktAccountTitles/options；DictValue=Id）"),
            // entity.countersignline.accounttitle
            new CultureLineSeedItem("entity.countersignline.accounttitle", "zh-HK", "会计科目_hk", "会计科目（选项 TaktAccountTitles/options；DictValue=Id）"),

            // entity.countersignline.itemname
            new CultureLineSeedItem("entity.countersignline.itemname", "en-US", "明细项名称_us", "明细项名称"),
            // entity.countersignline.itemname
            new CultureLineSeedItem("entity.countersignline.itemname", "ja-JP", "明细项名称_jp", "明细项名称"),
            // entity.countersignline.itemname
            new CultureLineSeedItem("entity.countersignline.itemname", "zh-CN", "明细项名称", "明细项名称"),
            // entity.countersignline.itemname
            new CultureLineSeedItem("entity.countersignline.itemname", "zh-HK", "明细项名称_hk", "明细项名称"),

            // entity.countersignline.itemdescription
            new CultureLineSeedItem("entity.countersignline.itemdescription", "en-US", "明细项说明_us", "明细项说明"),
            // entity.countersignline.itemdescription
            new CultureLineSeedItem("entity.countersignline.itemdescription", "ja-JP", "明细项说明_jp", "明细项说明"),
            // entity.countersignline.itemdescription
            new CultureLineSeedItem("entity.countersignline.itemdescription", "zh-CN", "明细项说明", "明细项说明"),
            // entity.countersignline.itemdescription
            new CultureLineSeedItem("entity.countersignline.itemdescription", "zh-HK", "明细项说明_hk", "明细项说明"),

            // entity.countersignline.itemquantity
            new CultureLineSeedItem("entity.countersignline.itemquantity", "en-US", "数量_us", "数量"),
            // entity.countersignline.itemquantity
            new CultureLineSeedItem("entity.countersignline.itemquantity", "ja-JP", "数量_jp", "数量"),
            // entity.countersignline.itemquantity
            new CultureLineSeedItem("entity.countersignline.itemquantity", "zh-CN", "数量", "数量"),
            // entity.countersignline.itemquantity
            new CultureLineSeedItem("entity.countersignline.itemquantity", "zh-HK", "数量_hk", "数量"),

            // entity.countersignline.itemamount
            new CultureLineSeedItem("entity.countersignline.itemamount", "en-US", "金额_us", "金额"),
            // entity.countersignline.itemamount
            new CultureLineSeedItem("entity.countersignline.itemamount", "ja-JP", "金额_jp", "金额"),
            // entity.countersignline.itemamount
            new CultureLineSeedItem("entity.countersignline.itemamount", "zh-CN", "金额", "金额"),
            // entity.countersignline.itemamount
            new CultureLineSeedItem("entity.countersignline.itemamount", "zh-HK", "金额_hk", "金额"),

            // entity.countersignline.isobsolete
            new CultureLineSeedItem("entity.countersignline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.countersignline.isobsolete
            new CultureLineSeedItem("entity.countersignline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.countersignline.isobsolete
            new CultureLineSeedItem("entity.countersignline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.countersignline.isobsolete
            new CultureLineSeedItem("entity.countersignline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
