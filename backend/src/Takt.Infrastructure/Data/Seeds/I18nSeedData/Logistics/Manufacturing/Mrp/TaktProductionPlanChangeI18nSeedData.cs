// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktProductionPlanChangeI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktProductionPlanChange 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp;

/// <summary>
/// TaktProductionPlanChange 实体国际化翻译种子（键前缀 entity.productionplanchange.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktProductionPlanChangeI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktProductionPlanChange 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 productionplanchange 实体翻译...", tenantCode);

        foreach (var item in GetProductionPlanChangeTranslations())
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

        TaktLogger.Information("TaktProductionPlanChange 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktProductionPlanChange 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.productionplanchange._self / entity.productionplanchange.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetProductionPlanChangeTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.productionplanchange._self
            new CultureLineSeedItem("entity.productionplanchange._self", "en-US", "Production Plan Change Information_us", "实体名称"),
            // entity.productionplanchange._self
            new CultureLineSeedItem("entity.productionplanchange._self", "ja-JP", "生产计划变更履历信息_jp", "实体名称"),
            // entity.productionplanchange._self
            new CultureLineSeedItem("entity.productionplanchange._self", "zh-CN", "生产计划变更履历信息", "实体名称"),
            // entity.productionplanchange._self
            new CultureLineSeedItem("entity.productionplanchange._self", "zh-HK", "生产计划变更履历信息_hk", "实体名称"),

            // entity.productionplanchange.productionplanheaderid
            new CultureLineSeedItem("entity.productionplanchange.productionplanheaderid", "en-US", "生产计划ID_us", "调整已有明细的数量或计划日期"),
            // entity.productionplanchange.productionplanheaderid
            new CultureLineSeedItem("entity.productionplanchange.productionplanheaderid", "ja-JP", "生产计划ID_jp", "调整已有明细的数量或计划日期"),
            // entity.productionplanchange.productionplanheaderid
            new CultureLineSeedItem("entity.productionplanchange.productionplanheaderid", "zh-CN", "生产计划ID", "调整已有明细的数量或计划日期"),
            // entity.productionplanchange.productionplanheaderid
            new CultureLineSeedItem("entity.productionplanchange.productionplanheaderid", "zh-HK", "生产计划ID_hk", "调整已有明细的数量或计划日期"),

            // entity.productionplanchange.productionplanlineid
            new CultureLineSeedItem("entity.productionplanchange.productionplanlineid", "en-US", "生产计划明细ID_us", "生产计划明细 ID（插单在审批通过前为 0）"),
            // entity.productionplanchange.productionplanlineid
            new CultureLineSeedItem("entity.productionplanchange.productionplanlineid", "ja-JP", "生产计划明细ID_jp", "生产计划明细 ID（插单在审批通过前为 0）"),
            // entity.productionplanchange.productionplanlineid
            new CultureLineSeedItem("entity.productionplanchange.productionplanlineid", "zh-CN", "生产计划明细ID", "生产计划明细 ID（插单在审批通过前为 0）"),
            // entity.productionplanchange.productionplanlineid
            new CultureLineSeedItem("entity.productionplanchange.productionplanlineid", "zh-HK", "生产计划明细ID_hk", "生产计划明细 ID（插单在审批通过前为 0）"),

            // entity.productionplanchange.productionplancode
            new CultureLineSeedItem("entity.productionplanchange.productionplancode", "en-US", "生产计划编码_us", "生产计划编码（冗余：与主表生产计划编码一致）"),
            // entity.productionplanchange.productionplancode
            new CultureLineSeedItem("entity.productionplanchange.productionplancode", "ja-JP", "生产计划编码_jp", "生产计划编码（冗余：与主表生产计划编码一致）"),
            // entity.productionplanchange.productionplancode
            new CultureLineSeedItem("entity.productionplanchange.productionplancode", "zh-CN", "生产计划编码", "生产计划编码（冗余：与主表生产计划编码一致）"),
            // entity.productionplanchange.productionplancode
            new CultureLineSeedItem("entity.productionplanchange.productionplancode", "zh-HK", "生产计划编码_hk", "生产计划编码（冗余：与主表生产计划编码一致）"),

            // entity.productionplanchange.changekind
            new CultureLineSeedItem("entity.productionplanchange.changekind", "en-US", "变更类型_us", "变更类型（1=调整 2=插单 3=移除）"),
            // entity.productionplanchange.changekind
            new CultureLineSeedItem("entity.productionplanchange.changekind", "ja-JP", "变更类型_jp", "变更类型（1=调整 2=插单 3=移除）"),
            // entity.productionplanchange.changekind
            new CultureLineSeedItem("entity.productionplanchange.changekind", "zh-CN", "变更类型", "变更类型（1=调整 2=插单 3=移除）"),
            // entity.productionplanchange.changekind
            new CultureLineSeedItem("entity.productionplanchange.changekind", "zh-HK", "变更类型_hk", "变更类型（1=调整 2=插单 3=移除）"),

            // entity.productionplanchange.previousversionno
            new CultureLineSeedItem("entity.productionplanchange.previousversionno", "en-US", "变更前版本号_us", "变更前版本号"),
            // entity.productionplanchange.previousversionno
            new CultureLineSeedItem("entity.productionplanchange.previousversionno", "ja-JP", "变更前版本号_jp", "变更前版本号"),
            // entity.productionplanchange.previousversionno
            new CultureLineSeedItem("entity.productionplanchange.previousversionno", "zh-CN", "变更前版本号", "变更前版本号"),
            // entity.productionplanchange.previousversionno
            new CultureLineSeedItem("entity.productionplanchange.previousversionno", "zh-HK", "变更前版本号_hk", "变更前版本号"),

            // entity.productionplanchange.planversionno
            new CultureLineSeedItem("entity.productionplanchange.planversionno", "en-US", "变更后版本号_us", "变更后版本号（审批通过后写入主表）"),
            // entity.productionplanchange.planversionno
            new CultureLineSeedItem("entity.productionplanchange.planversionno", "ja-JP", "变更后版本号_jp", "变更后版本号（审批通过后写入主表）"),
            // entity.productionplanchange.planversionno
            new CultureLineSeedItem("entity.productionplanchange.planversionno", "zh-CN", "变更后版本号", "变更后版本号（审批通过后写入主表）"),
            // entity.productionplanchange.planversionno
            new CultureLineSeedItem("entity.productionplanchange.planversionno", "zh-HK", "变更后版本号_hk", "变更后版本号（审批通过后写入主表）"),

            // entity.productionplanchange.materialcode
            new CultureLineSeedItem("entity.productionplanchange.materialcode", "en-US", "物料编码_us", "物料编码"),
            // entity.productionplanchange.materialcode
            new CultureLineSeedItem("entity.productionplanchange.materialcode", "ja-JP", "物料编码_jp", "物料编码"),
            // entity.productionplanchange.materialcode
            new CultureLineSeedItem("entity.productionplanchange.materialcode", "zh-CN", "物料编码", "物料编码"),
            // entity.productionplanchange.materialcode
            new CultureLineSeedItem("entity.productionplanchange.materialcode", "zh-HK", "物料编码_hk", "物料编码"),

            // entity.productionplanchange.materialdescription
            new CultureLineSeedItem("entity.productionplanchange.materialdescription", "en-US", "物料描述_us", "物料描述"),
            // entity.productionplanchange.materialdescription
            new CultureLineSeedItem("entity.productionplanchange.materialdescription", "ja-JP", "物料描述_jp", "物料描述"),
            // entity.productionplanchange.materialdescription
            new CultureLineSeedItem("entity.productionplanchange.materialdescription", "zh-CN", "物料描述", "物料描述"),
            // entity.productionplanchange.materialdescription
            new CultureLineSeedItem("entity.productionplanchange.materialdescription", "zh-HK", "物料描述_hk", "物料描述"),

            // entity.productionplanchange.previousquantity
            new CultureLineSeedItem("entity.productionplanchange.previousquantity", "en-US", "变更前数量_us", "变更前数量"),
            // entity.productionplanchange.previousquantity
            new CultureLineSeedItem("entity.productionplanchange.previousquantity", "ja-JP", "变更前数量_jp", "变更前数量"),
            // entity.productionplanchange.previousquantity
            new CultureLineSeedItem("entity.productionplanchange.previousquantity", "zh-CN", "变更前数量", "变更前数量"),
            // entity.productionplanchange.previousquantity
            new CultureLineSeedItem("entity.productionplanchange.previousquantity", "zh-HK", "变更前数量_hk", "变更前数量"),

            // entity.productionplanchange.planquantity
            new CultureLineSeedItem("entity.productionplanchange.planquantity", "en-US", "变更后数量_us", "变更后数量"),
            // entity.productionplanchange.planquantity
            new CultureLineSeedItem("entity.productionplanchange.planquantity", "ja-JP", "变更后数量_jp", "变更后数量"),
            // entity.productionplanchange.planquantity
            new CultureLineSeedItem("entity.productionplanchange.planquantity", "zh-CN", "变更后数量", "变更后数量"),
            // entity.productionplanchange.planquantity
            new CultureLineSeedItem("entity.productionplanchange.planquantity", "zh-HK", "变更后数量_hk", "变更后数量"),

            // entity.productionplanchange.planquantitydelta
            new CultureLineSeedItem("entity.productionplanchange.planquantitydelta", "en-US", "数量增减_us", "数量增减（变更后数量减变更前数量）"),
            // entity.productionplanchange.planquantitydelta
            new CultureLineSeedItem("entity.productionplanchange.planquantitydelta", "ja-JP", "数量增减_jp", "数量增减（变更后数量减变更前数量）"),
            // entity.productionplanchange.planquantitydelta
            new CultureLineSeedItem("entity.productionplanchange.planquantitydelta", "zh-CN", "数量增减", "数量增减（变更后数量减变更前数量）"),
            // entity.productionplanchange.planquantitydelta
            new CultureLineSeedItem("entity.productionplanchange.planquantitydelta", "zh-HK", "数量增减_hk", "数量增减（变更后数量减变更前数量）"),

            // entity.productionplanchange.previousplannedstartdate
            new CultureLineSeedItem("entity.productionplanchange.previousplannedstartdate", "en-US", "变更前计划开工日期_us", "变更前计划开工日期"),
            // entity.productionplanchange.previousplannedstartdate
            new CultureLineSeedItem("entity.productionplanchange.previousplannedstartdate", "ja-JP", "变更前计划开工日期_jp", "变更前计划开工日期"),
            // entity.productionplanchange.previousplannedstartdate
            new CultureLineSeedItem("entity.productionplanchange.previousplannedstartdate", "zh-CN", "变更前计划开工日期", "变更前计划开工日期"),
            // entity.productionplanchange.previousplannedstartdate
            new CultureLineSeedItem("entity.productionplanchange.previousplannedstartdate", "zh-HK", "变更前计划开工日期_hk", "变更前计划开工日期"),

            // entity.productionplanchange.plannedstartdate
            new CultureLineSeedItem("entity.productionplanchange.plannedstartdate", "en-US", "变更后计划开工日期_us", "变更后计划开工日期"),
            // entity.productionplanchange.plannedstartdate
            new CultureLineSeedItem("entity.productionplanchange.plannedstartdate", "ja-JP", "变更后计划开工日期_jp", "变更后计划开工日期"),
            // entity.productionplanchange.plannedstartdate
            new CultureLineSeedItem("entity.productionplanchange.plannedstartdate", "zh-CN", "变更后计划开工日期", "变更后计划开工日期"),
            // entity.productionplanchange.plannedstartdate
            new CultureLineSeedItem("entity.productionplanchange.plannedstartdate", "zh-HK", "变更后计划开工日期_hk", "变更后计划开工日期"),

            // entity.productionplanchange.previousplannedenddate
            new CultureLineSeedItem("entity.productionplanchange.previousplannedenddate", "en-US", "变更前计划完工日期_us", "变更前计划完工日期"),
            // entity.productionplanchange.previousplannedenddate
            new CultureLineSeedItem("entity.productionplanchange.previousplannedenddate", "ja-JP", "变更前计划完工日期_jp", "变更前计划完工日期"),
            // entity.productionplanchange.previousplannedenddate
            new CultureLineSeedItem("entity.productionplanchange.previousplannedenddate", "zh-CN", "变更前计划完工日期", "变更前计划完工日期"),
            // entity.productionplanchange.previousplannedenddate
            new CultureLineSeedItem("entity.productionplanchange.previousplannedenddate", "zh-HK", "变更前计划完工日期_hk", "变更前计划完工日期"),

            // entity.productionplanchange.plannedenddate
            new CultureLineSeedItem("entity.productionplanchange.plannedenddate", "en-US", "变更后计划完工日期_us", "变更后计划完工日期"),
            // entity.productionplanchange.plannedenddate
            new CultureLineSeedItem("entity.productionplanchange.plannedenddate", "ja-JP", "变更后计划完工日期_jp", "变更后计划完工日期"),
            // entity.productionplanchange.plannedenddate
            new CultureLineSeedItem("entity.productionplanchange.plannedenddate", "zh-CN", "变更后计划完工日期", "变更后计划完工日期"),
            // entity.productionplanchange.plannedenddate
            new CultureLineSeedItem("entity.productionplanchange.plannedenddate", "zh-HK", "变更后计划完工日期_hk", "变更后计划完工日期"),

            // entity.productionplanchange.changereason
            new CultureLineSeedItem("entity.productionplanchange.changereason", "en-US", "变更理由_us", "变更理由（必填；须为说明原因的文字，Length=200）"),
            // entity.productionplanchange.changereason
            new CultureLineSeedItem("entity.productionplanchange.changereason", "ja-JP", "变更理由_jp", "变更理由（必填；须为说明原因的文字，Length=200）"),
            // entity.productionplanchange.changereason
            new CultureLineSeedItem("entity.productionplanchange.changereason", "zh-CN", "变更理由", "变更理由（必填；须为说明原因的文字，Length=200）"),
            // entity.productionplanchange.changereason
            new CultureLineSeedItem("entity.productionplanchange.changereason", "zh-HK", "变更理由_hk", "变更理由（必填；须为说明原因的文字，Length=200）"),

            // entity.productionplanchange.impactdescription
            new CultureLineSeedItem("entity.productionplanchange.impactdescription", "en-US", "可能影响_us", "可能影响（必填；须说明对计划、物料或排程的影响，与变更理由不能相同；Length=500）"),
            // entity.productionplanchange.impactdescription
            new CultureLineSeedItem("entity.productionplanchange.impactdescription", "ja-JP", "可能影响_jp", "可能影响（必填；须说明对计划、物料或排程的影响，与变更理由不能相同；Length=500）"),
            // entity.productionplanchange.impactdescription
            new CultureLineSeedItem("entity.productionplanchange.impactdescription", "zh-CN", "可能影响", "可能影响（必填；须说明对计划、物料或排程的影响，与变更理由不能相同；Length=500）"),
            // entity.productionplanchange.impactdescription
            new CultureLineSeedItem("entity.productionplanchange.impactdescription", "zh-HK", "可能影响_hk", "可能影响（必填；须说明对计划、物料或排程的影响，与变更理由不能相同；Length=500）"),

            // entity.productionplanchange.changedby
            new CultureLineSeedItem("entity.productionplanchange.changedby", "en-US", "变更人ID_us", "变更人（当前登录用户）"),
            // entity.productionplanchange.changedby
            new CultureLineSeedItem("entity.productionplanchange.changedby", "ja-JP", "变更人ID_jp", "变更人（当前登录用户）"),
            // entity.productionplanchange.changedby
            new CultureLineSeedItem("entity.productionplanchange.changedby", "zh-CN", "变更人ID", "变更人（当前登录用户）"),
            // entity.productionplanchange.changedby
            new CultureLineSeedItem("entity.productionplanchange.changedby", "zh-HK", "变更人ID_hk", "变更人（当前登录用户）"),

            // entity.productionplanchange.changedbyname
            new CultureLineSeedItem("entity.productionplanchange.changedbyname", "en-US", "变更人姓名_us", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
            // entity.productionplanchange.changedbyname
            new CultureLineSeedItem("entity.productionplanchange.changedbyname", "ja-JP", "变更人姓名_jp", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
            // entity.productionplanchange.changedbyname
            new CultureLineSeedItem("entity.productionplanchange.changedbyname", "zh-CN", "变更人姓名", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
            // entity.productionplanchange.changedbyname
            new CultureLineSeedItem("entity.productionplanchange.changedbyname", "zh-HK", "变更人姓名_hk", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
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
        cultureLine.ResourceGroup = "Mrp";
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
