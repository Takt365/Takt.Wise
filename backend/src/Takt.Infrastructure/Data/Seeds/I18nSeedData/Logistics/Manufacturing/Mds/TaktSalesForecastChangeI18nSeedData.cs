// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastChangeI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesForecastChange 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds;

/// <summary>
/// TaktSalesForecastChange 实体国际化翻译种子（键前缀 entity.salesforecastchange.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesForecastChangeI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesForecastChange 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesforecastchange 实体翻译...", tenantCode);

        foreach (var item in GetSalesForecastChangeTranslations())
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

        TaktLogger.Information("TaktSalesForecastChange 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesForecastChange 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesforecastchange._self / entity.salesforecastchange.{{field}}；ResourceGroup=Mds；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesForecastChangeTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesforecastchange._self
            new CultureLineSeedItem("entity.salesforecastchange._self", "en-US", "Sales Forecast Change Information_us", "实体名称"),
            // entity.salesforecastchange._self
            new CultureLineSeedItem("entity.salesforecastchange._self", "ja-JP", "销售预测变更履历信息_jp", "实体名称"),
            // entity.salesforecastchange._self
            new CultureLineSeedItem("entity.salesforecastchange._self", "zh-CN", "销售预测变更履历信息", "实体名称"),
            // entity.salesforecastchange._self
            new CultureLineSeedItem("entity.salesforecastchange._self", "zh-HK", "销售预测变更履历信息_hk", "实体名称"),

            // entity.salesforecastchange.salesforecastheaderid
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastheaderid", "en-US", "销售预测ID_us", "物理表名（流程表单 RelatedTableName 与此一致）"),
            // entity.salesforecastchange.salesforecastheaderid
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastheaderid", "ja-JP", "销售预测ID_jp", "物理表名（流程表单 RelatedTableName 与此一致）"),
            // entity.salesforecastchange.salesforecastheaderid
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastheaderid", "zh-CN", "销售预测ID", "物理表名（流程表单 RelatedTableName 与此一致）"),
            // entity.salesforecastchange.salesforecastheaderid
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastheaderid", "zh-HK", "销售预测ID_hk", "物理表名（流程表单 RelatedTableName 与此一致）"),

            // entity.salesforecastchange.salesforecastlineid
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastlineid", "en-US", "销售预测明细ID_us", "销售预测明细 ID"),
            // entity.salesforecastchange.salesforecastlineid
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastlineid", "ja-JP", "销售预测明细ID_jp", "销售预测明细 ID"),
            // entity.salesforecastchange.salesforecastlineid
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastlineid", "zh-CN", "销售预测明细ID", "销售预测明细 ID"),
            // entity.salesforecastchange.salesforecastlineid
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastlineid", "zh-HK", "销售预测明细ID_hk", "销售预测明细 ID"),

            // entity.salesforecastchange.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastcode", "en-US", "销售预测编码_us", "销售预测编码（冗余：按主表 SalesForecastCode）"),
            // entity.salesforecastchange.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastcode", "ja-JP", "销售预测编码_jp", "销售预测编码（冗余：按主表 SalesForecastCode）"),
            // entity.salesforecastchange.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastcode", "zh-CN", "销售预测编码", "销售预测编码（冗余：按主表 SalesForecastCode）"),
            // entity.salesforecastchange.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastchange.salesforecastcode", "zh-HK", "销售预测编码_hk", "销售预测编码（冗余：按主表 SalesForecastCode）"),

            // entity.salesforecastchange.previousplanversioncode
            new CultureLineSeedItem("entity.salesforecastchange.previousplanversioncode", "en-US", "变更前计划版本_us", "变更前计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划）"),
            // entity.salesforecastchange.previousplanversioncode
            new CultureLineSeedItem("entity.salesforecastchange.previousplanversioncode", "ja-JP", "变更前计划版本_jp", "变更前计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划）"),
            // entity.salesforecastchange.previousplanversioncode
            new CultureLineSeedItem("entity.salesforecastchange.previousplanversioncode", "zh-CN", "变更前计划版本", "变更前计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划）"),
            // entity.salesforecastchange.previousplanversioncode
            new CultureLineSeedItem("entity.salesforecastchange.previousplanversioncode", "zh-HK", "变更前计划版本_hk", "变更前计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划）"),

            // entity.salesforecastchange.planversioncode
            new CultureLineSeedItem("entity.salesforecastchange.planversioncode", "en-US", "变更后计划版本_us", "变更后计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划。与主表当前版本不同，作为本次变更的版本控制）"),
            // entity.salesforecastchange.planversioncode
            new CultureLineSeedItem("entity.salesforecastchange.planversioncode", "ja-JP", "变更后计划版本_jp", "变更后计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划。与主表当前版本不同，作为本次变更的版本控制）"),
            // entity.salesforecastchange.planversioncode
            new CultureLineSeedItem("entity.salesforecastchange.planversioncode", "zh-CN", "变更后计划版本", "变更后计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划。与主表当前版本不同，作为本次变更的版本控制）"),
            // entity.salesforecastchange.planversioncode
            new CultureLineSeedItem("entity.salesforecastchange.planversioncode", "zh-HK", "变更后计划版本_hk", "变更后计划版本（字典 logistics_manufacturing_mds_plan_version；001=4月计划 … 012=3月计划。与主表当前版本不同，作为本次变更的版本控制）"),

            // entity.salesforecastchange.materialcode
            new CultureLineSeedItem("entity.salesforecastchange.materialcode", "en-US", "物料编码_us", "物料编码"),
            // entity.salesforecastchange.materialcode
            new CultureLineSeedItem("entity.salesforecastchange.materialcode", "ja-JP", "物料编码_jp", "物料编码"),
            // entity.salesforecastchange.materialcode
            new CultureLineSeedItem("entity.salesforecastchange.materialcode", "zh-CN", "物料编码", "物料编码"),
            // entity.salesforecastchange.materialcode
            new CultureLineSeedItem("entity.salesforecastchange.materialcode", "zh-HK", "物料编码_hk", "物料编码"),

            // entity.salesforecastchange.materialdescription
            new CultureLineSeedItem("entity.salesforecastchange.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：明细物料描述）"),
            // entity.salesforecastchange.materialdescription
            new CultureLineSeedItem("entity.salesforecastchange.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：明细物料描述）"),
            // entity.salesforecastchange.materialdescription
            new CultureLineSeedItem("entity.salesforecastchange.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：明细物料描述）"),
            // entity.salesforecastchange.materialdescription
            new CultureLineSeedItem("entity.salesforecastchange.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：明细物料描述）"),

            // entity.salesforecastchange.changeversion
            new CultureLineSeedItem("entity.salesforecastchange.changeversion", "en-US", "变更版本_us", "变更版本（同一明细从 1 递增；1 为初次建立，其后为审批变更）"),
            // entity.salesforecastchange.changeversion
            new CultureLineSeedItem("entity.salesforecastchange.changeversion", "ja-JP", "变更版本_jp", "变更版本（同一明细从 1 递增；1 为初次建立，其后为审批变更）"),
            // entity.salesforecastchange.changeversion
            new CultureLineSeedItem("entity.salesforecastchange.changeversion", "zh-CN", "变更版本", "变更版本（同一明细从 1 递增；1 为初次建立，其后为审批变更）"),
            // entity.salesforecastchange.changeversion
            new CultureLineSeedItem("entity.salesforecastchange.changeversion", "zh-HK", "变更版本_hk", "变更版本（同一明细从 1 递增；1 为初次建立，其后为审批变更）"),

            // entity.salesforecastchange.previousquantity
            new CultureLineSeedItem("entity.salesforecastchange.previousquantity", "en-US", "变更前数量_us", "变更前数量"),
            // entity.salesforecastchange.previousquantity
            new CultureLineSeedItem("entity.salesforecastchange.previousquantity", "ja-JP", "变更前数量_jp", "变更前数量"),
            // entity.salesforecastchange.previousquantity
            new CultureLineSeedItem("entity.salesforecastchange.previousquantity", "zh-CN", "变更前数量", "变更前数量"),
            // entity.salesforecastchange.previousquantity
            new CultureLineSeedItem("entity.salesforecastchange.previousquantity", "zh-HK", "变更前数量_hk", "变更前数量"),

            // entity.salesforecastchange.planquantity
            new CultureLineSeedItem("entity.salesforecastchange.planquantity", "en-US", "变更后数量_us", "变更后数量"),
            // entity.salesforecastchange.planquantity
            new CultureLineSeedItem("entity.salesforecastchange.planquantity", "ja-JP", "变更后数量_jp", "变更后数量"),
            // entity.salesforecastchange.planquantity
            new CultureLineSeedItem("entity.salesforecastchange.planquantity", "zh-CN", "变更后数量", "变更后数量"),
            // entity.salesforecastchange.planquantity
            new CultureLineSeedItem("entity.salesforecastchange.planquantity", "zh-HK", "变更后数量_hk", "变更后数量"),

            // entity.salesforecastchange.planquantitydelta
            new CultureLineSeedItem("entity.salesforecastchange.planquantitydelta", "en-US", "预测增减_us", "预测增减（变更后数量减变更前数量）"),
            // entity.salesforecastchange.planquantitydelta
            new CultureLineSeedItem("entity.salesforecastchange.planquantitydelta", "ja-JP", "预测增减_jp", "预测增减（变更后数量减变更前数量）"),
            // entity.salesforecastchange.planquantitydelta
            new CultureLineSeedItem("entity.salesforecastchange.planquantitydelta", "zh-CN", "预测增减", "预测增减（变更后数量减变更前数量）"),
            // entity.salesforecastchange.planquantitydelta
            new CultureLineSeedItem("entity.salesforecastchange.planquantitydelta", "zh-HK", "预测增减_hk", "预测增减（变更后数量减变更前数量）"),

            // entity.salesforecastchange.changereason
            new CultureLineSeedItem("entity.salesforecastchange.changereason", "en-US", "变更理由_us", "变更理由（必填；须为说明原因的文字，Length=200）"),
            // entity.salesforecastchange.changereason
            new CultureLineSeedItem("entity.salesforecastchange.changereason", "ja-JP", "变更理由_jp", "变更理由（必填；须为说明原因的文字，Length=200）"),
            // entity.salesforecastchange.changereason
            new CultureLineSeedItem("entity.salesforecastchange.changereason", "zh-CN", "变更理由", "变更理由（必填；须为说明原因的文字，Length=200）"),
            // entity.salesforecastchange.changereason
            new CultureLineSeedItem("entity.salesforecastchange.changereason", "zh-HK", "变更理由_hk", "变更理由（必填；须为说明原因的文字，Length=200）"),

            // entity.salesforecastchange.impactdescription
            new CultureLineSeedItem("entity.salesforecastchange.impactdescription", "en-US", "可能影响_us", "可能影响（必填；须说明对计划、采购或生产的影响，与变更理由不能相同；Length=500）"),
            // entity.salesforecastchange.impactdescription
            new CultureLineSeedItem("entity.salesforecastchange.impactdescription", "ja-JP", "可能影响_jp", "可能影响（必填；须说明对计划、采购或生产的影响，与变更理由不能相同；Length=500）"),
            // entity.salesforecastchange.impactdescription
            new CultureLineSeedItem("entity.salesforecastchange.impactdescription", "zh-CN", "可能影响", "可能影响（必填；须说明对计划、采购或生产的影响，与变更理由不能相同；Length=500）"),
            // entity.salesforecastchange.impactdescription
            new CultureLineSeedItem("entity.salesforecastchange.impactdescription", "zh-HK", "可能影响_hk", "可能影响（必填；须说明对计划、采购或生产的影响，与变更理由不能相同；Length=500）"),

            // entity.salesforecastchange.changedby
            new CultureLineSeedItem("entity.salesforecastchange.changedby", "en-US", "变更人ID_us", "变更人（当前登录用户）"),
            // entity.salesforecastchange.changedby
            new CultureLineSeedItem("entity.salesforecastchange.changedby", "ja-JP", "变更人ID_jp", "变更人（当前登录用户）"),
            // entity.salesforecastchange.changedby
            new CultureLineSeedItem("entity.salesforecastchange.changedby", "zh-CN", "变更人ID", "变更人（当前登录用户）"),
            // entity.salesforecastchange.changedby
            new CultureLineSeedItem("entity.salesforecastchange.changedby", "zh-HK", "变更人ID_hk", "变更人（当前登录用户）"),

            // entity.salesforecastchange.changedbyname
            new CultureLineSeedItem("entity.salesforecastchange.changedbyname", "en-US", "变更人姓名_us", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
            // entity.salesforecastchange.changedbyname
            new CultureLineSeedItem("entity.salesforecastchange.changedbyname", "ja-JP", "变更人姓名_jp", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
            // entity.salesforecastchange.changedbyname
            new CultureLineSeedItem("entity.salesforecastchange.changedbyname", "zh-CN", "变更人姓名", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
            // entity.salesforecastchange.changedbyname
            new CultureLineSeedItem("entity.salesforecastchange.changedbyname", "zh-HK", "变更人姓名_hk", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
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
        cultureLine.ResourceGroup = "Mds";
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
