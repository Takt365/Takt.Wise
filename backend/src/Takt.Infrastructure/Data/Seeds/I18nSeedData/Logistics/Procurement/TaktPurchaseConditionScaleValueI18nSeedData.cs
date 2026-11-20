// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseConditionScaleValueI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseConditionScaleValue 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement;

/// <summary>
/// TaktPurchaseConditionScaleValue 实体国际化翻译种子（键前缀 entity.purchaseconditionscalevalue.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseConditionScaleValueI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseConditionScaleValue 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseconditionscalevalue 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseConditionScaleValueTranslations())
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

        TaktLogger.Information("TaktPurchaseConditionScaleValue 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseConditionScaleValue 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseconditionscalevalue._self / entity.purchaseconditionscalevalue.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseConditionScaleValueTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseconditionscalevalue._self
            new CultureLineSeedItem("entity.purchaseconditionscalevalue._self", "en-US", "Purchase Condition Scale Value Information_us", "实体名称"),
            // entity.purchaseconditionscalevalue._self
            new CultureLineSeedItem("entity.purchaseconditionscalevalue._self", "ja-JP", "Takt采购阶梯价格信息_jp", "实体名称"),
            // entity.purchaseconditionscalevalue._self
            new CultureLineSeedItem("entity.purchaseconditionscalevalue._self", "zh-CN", "Takt采购阶梯价格信息", "实体名称"),
            // entity.purchaseconditionscalevalue._self
            new CultureLineSeedItem("entity.purchaseconditionscalevalue._self", "zh-HK", "Takt采购阶梯价格信息_hk", "实体名称"),

            // entity.purchaseconditionscalevalue.purchaseconditionlineid
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionlineid", "en-US", "采购条件行ID_us", "采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）"),
            // entity.purchaseconditionscalevalue.purchaseconditionlineid
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionlineid", "ja-JP", "采购条件行ID_jp", "采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）"),
            // entity.purchaseconditionscalevalue.purchaseconditionlineid
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionlineid", "zh-CN", "采购条件行ID", "采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）"),
            // entity.purchaseconditionscalevalue.purchaseconditionlineid
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionlineid", "zh-HK", "采购条件行ID_hk", "采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）"),

            // entity.purchaseconditionscalevalue.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditioncode", "en-US", "定价条件编码_us", "定价条件编码（冗余：与明细 PurchaseConditionCode 一致）"),
            // entity.purchaseconditionscalevalue.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditioncode", "ja-JP", "定价条件编码_jp", "定价条件编码（冗余：与明细 PurchaseConditionCode 一致）"),
            // entity.purchaseconditionscalevalue.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditioncode", "zh-CN", "定价条件编码", "定价条件编码（冗余：与明细 PurchaseConditionCode 一致）"),
            // entity.purchaseconditionscalevalue.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditioncode", "zh-HK", "定价条件编码_hk", "定价条件编码（冗余：与明细 PurchaseConditionCode 一致）"),

            // entity.purchaseconditionscalevalue.purchaseconditionseq
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionseq", "en-US", "定价序号_us", "定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）"),
            // entity.purchaseconditionscalevalue.purchaseconditionseq
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionseq", "ja-JP", "定价序号_jp", "定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）"),
            // entity.purchaseconditionscalevalue.purchaseconditionseq
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionseq", "zh-CN", "定价序号", "定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）"),
            // entity.purchaseconditionscalevalue.purchaseconditionseq
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionseq", "zh-HK", "定价序号_hk", "定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）"),

            // entity.purchaseconditionscalevalue.purchasescaleseq
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchasescaleseq", "en-US", "等级序号_us", "等级序号（回填：同一明细内阶梯序号，固定步长=10）"),
            // entity.purchaseconditionscalevalue.purchasescaleseq
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchasescaleseq", "ja-JP", "等级序号_jp", "等级序号（回填：同一明细内阶梯序号，固定步长=10）"),
            // entity.purchaseconditionscalevalue.purchasescaleseq
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchasescaleseq", "zh-CN", "等级序号", "等级序号（回填：同一明细内阶梯序号，固定步长=10）"),
            // entity.purchaseconditionscalevalue.purchasescaleseq
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchasescaleseq", "zh-HK", "等级序号_hk", "等级序号（回填：同一明细内阶梯序号，固定步长=10）"),

            // entity.purchaseconditionscalevalue.scalevalue
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.scalevalue", "en-US", "等级值_us", "等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）"),
            // entity.purchaseconditionscalevalue.scalevalue
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.scalevalue", "ja-JP", "等级值_jp", "等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）"),
            // entity.purchaseconditionscalevalue.scalevalue
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.scalevalue", "zh-CN", "等级值", "等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）"),
            // entity.purchaseconditionscalevalue.scalevalue
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.scalevalue", "zh-HK", "等级值_hk", "等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）"),

            // entity.purchaseconditionscalevalue.price
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.price", "en-US", "价格_us", "价格"),
            // entity.purchaseconditionscalevalue.price
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.price", "ja-JP", "价格_jp", "价格"),
            // entity.purchaseconditionscalevalue.price
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.price", "zh-CN", "价格", "价格"),
            // entity.purchaseconditionscalevalue.price
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.price", "zh-HK", "价格_hk", "价格"),

            // entity.purchaseconditionscalevalue.untaxedprice
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.untaxedprice", "en-US", "未税价格_us", "未税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionscalevalue.untaxedprice
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.untaxedprice", "ja-JP", "未税价格_jp", "未税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionscalevalue.untaxedprice
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.untaxedprice", "zh-CN", "未税价格", "未税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionscalevalue.untaxedprice
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.untaxedprice", "zh-HK", "未税价格_hk", "未税价格（冗余；可由 Price 与税码推算后回写）"),

            // entity.purchaseconditionscalevalue.taxincludedprice
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.taxincludedprice", "en-US", "含税价格_us", "含税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionscalevalue.taxincludedprice
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.taxincludedprice", "ja-JP", "含税价格_jp", "含税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionscalevalue.taxincludedprice
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.taxincludedprice", "zh-CN", "含税价格", "含税价格（冗余；可由 Price 与税码推算后回写）"),
            // entity.purchaseconditionscalevalue.taxincludedprice
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.taxincludedprice", "zh-HK", "含税价格_hk", "含税价格（冗余；可由 Price 与税码推算后回写）"),

            // entity.purchaseconditionscalevalue.taxamount
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.taxamount", "en-US", "税费_us", "税费（冗余；含税−未税，打印用）"),
            // entity.purchaseconditionscalevalue.taxamount
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.taxamount", "ja-JP", "税费_jp", "税费（冗余；含税−未税，打印用）"),
            // entity.purchaseconditionscalevalue.taxamount
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.taxamount", "zh-CN", "税费", "税费（冗余；含税−未税，打印用）"),
            // entity.purchaseconditionscalevalue.taxamount
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.taxamount", "zh-HK", "税费_hk", "税费（冗余；含税−未税，打印用）"),

            // entity.purchaseconditionscalevalue.isobsolete
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseconditionscalevalue.isobsolete
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseconditionscalevalue.isobsolete
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseconditionscalevalue.isobsolete
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.purchaseconditionscalevalue.purchaseconditionline
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionline", "en-US", "所属采购条件行_us", "所属采购条件行（多对一）"),
            // entity.purchaseconditionscalevalue.purchaseconditionline
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionline", "ja-JP", "所属采购条件行_jp", "所属采购条件行（多对一）"),
            // entity.purchaseconditionscalevalue.purchaseconditionline
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionline", "zh-CN", "所属采购条件行", "所属采购条件行（多对一）"),
            // entity.purchaseconditionscalevalue.purchaseconditionline
            new CultureLineSeedItem("entity.purchaseconditionscalevalue.purchaseconditionline", "zh-HK", "所属采购条件行_hk", "所属采购条件行（多对一）"),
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
        cultureLine.ResourceGroup = "Procurement";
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
