// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpSupplyDemandTraceI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMrpSupplyDemandTrace 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMrpSupplyDemandTrace 实体国际化翻译种子（键前缀 entity.mrpsupplydemandtrace.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMrpSupplyDemandTraceI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMrpSupplyDemandTrace 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mrpsupplydemandtrace 实体翻译...", tenantCode);

        foreach (var item in GetMrpSupplyDemandTraceTranslations())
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

        TaktLogger.Information("TaktMrpSupplyDemandTrace 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMrpSupplyDemandTrace 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mrpsupplydemandtrace._self / entity.mrpsupplydemandtrace.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMrpSupplyDemandTraceTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mrpsupplydemandtrace._self
            new CultureLineSeedItem("entity.mrpsupplydemandtrace._self", "en-US", "Mrp Supply Demand Trace Information_us", "实体名称"),
            // entity.mrpsupplydemandtrace._self
            new CultureLineSeedItem("entity.mrpsupplydemandtrace._self", "ja-JP", "MRP 供需追溯行信息_jp", "实体名称"),
            // entity.mrpsupplydemandtrace._self
            new CultureLineSeedItem("entity.mrpsupplydemandtrace._self", "zh-CN", "MRP 供需追溯行信息", "实体名称"),
            // entity.mrpsupplydemandtrace._self
            new CultureLineSeedItem("entity.mrpsupplydemandtrace._self", "zh-HK", "MRP 供需追溯行信息_hk", "实体名称"),

            // entity.mrpsupplydemandtrace.tracecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.tracecode", "en-US", "追溯编码_us", "追溯编码（同次运算内可重复业务码；展示用）"),
            // entity.mrpsupplydemandtrace.tracecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.tracecode", "ja-JP", "追溯编码_jp", "追溯编码（同次运算内可重复业务码；展示用）"),
            // entity.mrpsupplydemandtrace.tracecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.tracecode", "zh-CN", "追溯编码", "追溯编码（同次运算内可重复业务码；展示用）"),
            // entity.mrpsupplydemandtrace.tracecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.tracecode", "zh-HK", "追溯编码_hk", "追溯编码（同次运算内可重复业务码；展示用）"),

            // entity.mrpsupplydemandtrace.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanningheaderid", "en-US", "MRP头表ID_us", "MRP 头表 ID"),
            // entity.mrpsupplydemandtrace.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanningheaderid", "ja-JP", "MRP头表ID_jp", "MRP 头表 ID"),
            // entity.mrpsupplydemandtrace.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanningheaderid", "zh-CN", "MRP头表ID", "MRP 头表 ID"),
            // entity.mrpsupplydemandtrace.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanningheaderid", "zh-HK", "MRP头表ID_hk", "MRP 头表 ID"),

            // entity.mrpsupplydemandtrace.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanningcode", "en-US", "MRP编码_us", "MRP 编码（冗余）"),
            // entity.mrpsupplydemandtrace.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanningcode", "ja-JP", "MRP编码_jp", "MRP 编码（冗余）"),
            // entity.mrpsupplydemandtrace.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanningcode", "zh-CN", "MRP编码", "MRP 编码（冗余）"),
            // entity.mrpsupplydemandtrace.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanningcode", "zh-HK", "MRP编码_hk", "MRP 编码（冗余）"),

            // entity.mrpsupplydemandtrace.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanninglineid", "en-US", "MRP明细行ID_us", "MRP 明细行 ID（可空：汇总供应行）"),
            // entity.mrpsupplydemandtrace.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanninglineid", "ja-JP", "MRP明细行ID_jp", "MRP 明细行 ID（可空：汇总供应行）"),
            // entity.mrpsupplydemandtrace.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanninglineid", "zh-CN", "MRP明细行ID", "MRP 明细行 ID（可空：汇总供应行）"),
            // entity.mrpsupplydemandtrace.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialrequirementsplanninglineid", "zh-HK", "MRP明细行ID_hk", "MRP 明细行 ID（可空：汇总供应行）"),

            // entity.mrpsupplydemandtrace.materialcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialcode", "en-US", "物料编码_us", "物料编码"),
            // entity.mrpsupplydemandtrace.materialcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialcode", "ja-JP", "物料编码_jp", "物料编码"),
            // entity.mrpsupplydemandtrace.materialcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialcode", "zh-CN", "物料编码", "物料编码"),
            // entity.mrpsupplydemandtrace.materialcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialcode", "zh-HK", "物料编码_hk", "物料编码"),

            // entity.mrpsupplydemandtrace.materialdescription
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialdescription", "en-US", "物料描述_us", "物料描述（冗余）"),
            // entity.mrpsupplydemandtrace.materialdescription
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余）"),
            // entity.mrpsupplydemandtrace.materialdescription
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialdescription", "zh-CN", "物料描述", "物料描述（冗余）"),
            // entity.mrpsupplydemandtrace.materialdescription
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余）"),

            // entity.mrpsupplydemandtrace.parentmaterialcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.parentmaterialcode", "en-US", "父项物料编码_us", "父项物料编码"),
            // entity.mrpsupplydemandtrace.parentmaterialcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.parentmaterialcode", "ja-JP", "父项物料编码_jp", "父项物料编码"),
            // entity.mrpsupplydemandtrace.parentmaterialcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.parentmaterialcode", "zh-CN", "父项物料编码", "父项物料编码"),
            // entity.mrpsupplydemandtrace.parentmaterialcode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.parentmaterialcode", "zh-HK", "父项物料编码_hk", "父项物料编码"),

            // entity.mrpsupplydemandtrace.bomlevel
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.bomlevel", "en-US", "BOM层级_us", "BOM 层级"),
            // entity.mrpsupplydemandtrace.bomlevel
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.bomlevel", "ja-JP", "BOM层级_jp", "BOM 层级"),
            // entity.mrpsupplydemandtrace.bomlevel
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.bomlevel", "zh-CN", "BOM层级", "BOM 层级"),
            // entity.mrpsupplydemandtrace.bomlevel
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.bomlevel", "zh-HK", "BOM层级_hk", "BOM 层级"),

            // entity.mrpsupplydemandtrace.requirementdate
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.requirementdate", "en-US", "需求日期_us", "需求日期"),
            // entity.mrpsupplydemandtrace.requirementdate
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.requirementdate", "ja-JP", "需求日期_jp", "需求日期"),
            // entity.mrpsupplydemandtrace.requirementdate
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.requirementdate", "zh-CN", "需求日期", "需求日期"),
            // entity.mrpsupplydemandtrace.requirementdate
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.requirementdate", "zh-HK", "需求日期_hk", "需求日期"),

            // entity.mrpsupplydemandtrace.plannedbatch
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.plannedbatch", "en-US", "计划批次_us", "计划批次"),
            // entity.mrpsupplydemandtrace.plannedbatch
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.plannedbatch", "ja-JP", "计划批次_jp", "计划批次"),
            // entity.mrpsupplydemandtrace.plannedbatch
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.plannedbatch", "zh-CN", "计划批次", "计划批次"),
            // entity.mrpsupplydemandtrace.plannedbatch
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.plannedbatch", "zh-HK", "计划批次_hk", "计划批次"),

            // entity.mrpsupplydemandtrace.demandtype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandtype", "en-US", "需求类型_us", "需求类型（0=MPS独立需求 1=BOM相关需求）"),
            // entity.mrpsupplydemandtrace.demandtype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandtype", "ja-JP", "需求类型_jp", "需求类型（0=MPS独立需求 1=BOM相关需求）"),
            // entity.mrpsupplydemandtrace.demandtype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandtype", "zh-CN", "需求类型", "需求类型（0=MPS独立需求 1=BOM相关需求）"),
            // entity.mrpsupplydemandtrace.demandtype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandtype", "zh-HK", "需求类型_hk", "需求类型（0=MPS独立需求 1=BOM相关需求）"),

            // entity.mrpsupplydemandtrace.demandsourcecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandsourcecode", "en-US", "需求来源编码_us", "需求来源编码（MPS 编码或父项物料）"),
            // entity.mrpsupplydemandtrace.demandsourcecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandsourcecode", "ja-JP", "需求来源编码_jp", "需求来源编码（MPS 编码或父项物料）"),
            // entity.mrpsupplydemandtrace.demandsourcecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandsourcecode", "zh-CN", "需求来源编码", "需求来源编码（MPS 编码或父项物料）"),
            // entity.mrpsupplydemandtrace.demandsourcecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandsourcecode", "zh-HK", "需求来源编码_hk", "需求来源编码（MPS 编码或父项物料）"),

            // entity.mrpsupplydemandtrace.demandquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandquantity", "en-US", "需求数量_us", "需求数量"),
            // entity.mrpsupplydemandtrace.demandquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandquantity", "ja-JP", "需求数量_jp", "需求数量"),
            // entity.mrpsupplydemandtrace.demandquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandquantity", "zh-CN", "需求数量", "需求数量"),
            // entity.mrpsupplydemandtrace.demandquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.demandquantity", "zh-HK", "需求数量_hk", "需求数量"),

            // entity.mrpsupplydemandtrace.supplytype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplytype", "en-US", "供应类型_us", "供应类型（0=现有库存 1=计划接收 2=净需求待供应）"),
            // entity.mrpsupplydemandtrace.supplytype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplytype", "ja-JP", "供应类型_jp", "供应类型（0=现有库存 1=计划接收 2=净需求待供应）"),
            // entity.mrpsupplydemandtrace.supplytype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplytype", "zh-CN", "供应类型", "供应类型（0=现有库存 1=计划接收 2=净需求待供应）"),
            // entity.mrpsupplydemandtrace.supplytype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplytype", "zh-HK", "供应类型_hk", "供应类型（0=现有库存 1=计划接收 2=净需求待供应）"),

            // entity.mrpsupplydemandtrace.supplysourcecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplysourcecode", "en-US", "供应来源编码_us", "供应来源编码（库存/PO/计划订单等标识）"),
            // entity.mrpsupplydemandtrace.supplysourcecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplysourcecode", "ja-JP", "供应来源编码_jp", "供应来源编码（库存/PO/计划订单等标识）"),
            // entity.mrpsupplydemandtrace.supplysourcecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplysourcecode", "zh-CN", "供应来源编码", "供应来源编码（库存/PO/计划订单等标识）"),
            // entity.mrpsupplydemandtrace.supplysourcecode
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplysourcecode", "zh-HK", "供应来源编码_hk", "供应来源编码（库存/PO/计划订单等标识）"),

            // entity.mrpsupplydemandtrace.supplyquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplyquantity", "en-US", "供应数量_us", "供应数量"),
            // entity.mrpsupplydemandtrace.supplyquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplyquantity", "ja-JP", "供应数量_jp", "供应数量"),
            // entity.mrpsupplydemandtrace.supplyquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplyquantity", "zh-CN", "供应数量", "供应数量"),
            // entity.mrpsupplydemandtrace.supplyquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.supplyquantity", "zh-HK", "供应数量_hk", "供应数量"),

            // entity.mrpsupplydemandtrace.peggingquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.peggingquantity", "en-US", "对冲数量_us", "对冲数量（pegging）"),
            // entity.mrpsupplydemandtrace.peggingquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.peggingquantity", "ja-JP", "对冲数量_jp", "对冲数量（pegging）"),
            // entity.mrpsupplydemandtrace.peggingquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.peggingquantity", "zh-CN", "对冲数量", "对冲数量（pegging）"),
            // entity.mrpsupplydemandtrace.peggingquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.peggingquantity", "zh-HK", "对冲数量_hk", "对冲数量（pegging）"),

            // entity.mrpsupplydemandtrace.grossrequirement
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.grossrequirement", "en-US", "毛需求数量_us", "毛需求（快照）"),
            // entity.mrpsupplydemandtrace.grossrequirement
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.grossrequirement", "ja-JP", "毛需求数量_jp", "毛需求（快照）"),
            // entity.mrpsupplydemandtrace.grossrequirement
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.grossrequirement", "zh-CN", "毛需求数量", "毛需求（快照）"),
            // entity.mrpsupplydemandtrace.grossrequirement
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.grossrequirement", "zh-HK", "毛需求数量_hk", "毛需求（快照）"),

            // entity.mrpsupplydemandtrace.onhandquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.onhandquantity", "en-US", "现有库存数量_us", "现有库存（快照）"),
            // entity.mrpsupplydemandtrace.onhandquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.onhandquantity", "ja-JP", "现有库存数量_jp", "现有库存（快照）"),
            // entity.mrpsupplydemandtrace.onhandquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.onhandquantity", "zh-CN", "现有库存数量", "现有库存（快照）"),
            // entity.mrpsupplydemandtrace.onhandquantity
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.onhandquantity", "zh-HK", "现有库存数量_hk", "现有库存（快照）"),

            // entity.mrpsupplydemandtrace.scheduledreceipts
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.scheduledreceipts", "en-US", "计划接收数量_us", "计划接收（快照）"),
            // entity.mrpsupplydemandtrace.scheduledreceipts
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.scheduledreceipts", "ja-JP", "计划接收数量_jp", "计划接收（快照）"),
            // entity.mrpsupplydemandtrace.scheduledreceipts
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.scheduledreceipts", "zh-CN", "计划接收数量", "计划接收（快照）"),
            // entity.mrpsupplydemandtrace.scheduledreceipts
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.scheduledreceipts", "zh-HK", "计划接收数量_hk", "计划接收（快照）"),

            // entity.mrpsupplydemandtrace.netrequirement
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.netrequirement", "en-US", "净需求数量_us", "净需求（快照）"),
            // entity.mrpsupplydemandtrace.netrequirement
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.netrequirement", "ja-JP", "净需求数量_jp", "净需求（快照）"),
            // entity.mrpsupplydemandtrace.netrequirement
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.netrequirement", "zh-CN", "净需求数量", "净需求（快照）"),
            // entity.mrpsupplydemandtrace.netrequirement
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.netrequirement", "zh-HK", "净需求数量_hk", "净需求（快照）"),

            // entity.mrpsupplydemandtrace.procurementtype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.procurementtype", "en-US", "采购供应类型_us", "供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）"),
            // entity.mrpsupplydemandtrace.procurementtype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.procurementtype", "ja-JP", "采购供应类型_jp", "供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）"),
            // entity.mrpsupplydemandtrace.procurementtype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.procurementtype", "zh-CN", "采购供应类型", "供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）"),
            // entity.mrpsupplydemandtrace.procurementtype
            new CultureLineSeedItem("entity.mrpsupplydemandtrace.procurementtype", "zh-HK", "采购供应类型_hk", "供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）"),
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
