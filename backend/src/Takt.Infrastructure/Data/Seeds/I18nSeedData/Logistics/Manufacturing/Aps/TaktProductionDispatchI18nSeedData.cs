// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktProductionDispatchI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktProductionDispatch 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps;

/// <summary>
/// TaktProductionDispatch 实体国际化翻译种子（键前缀 entity.productiondispatch.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktProductionDispatchI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktProductionDispatch 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 productiondispatch 实体翻译...", tenantCode);

        foreach (var item in GetProductionDispatchTranslations())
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

        TaktLogger.Information("TaktProductionDispatch 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktProductionDispatch 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.productiondispatch._self / entity.productiondispatch.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetProductionDispatchTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.productiondispatch._self
            new CultureLineSeedItem("entity.productiondispatch._self", "en-US", "Production Dispatch Information_us", "实体名称"),
            // entity.productiondispatch._self
            new CultureLineSeedItem("entity.productiondispatch._self", "ja-JP", "生产派工单信息_jp", "实体名称"),
            // entity.productiondispatch._self
            new CultureLineSeedItem("entity.productiondispatch._self", "zh-CN", "生产派工单信息", "实体名称"),
            // entity.productiondispatch._self
            new CultureLineSeedItem("entity.productiondispatch._self", "zh-HK", "生产派工单信息_hk", "实体名称"),

            // entity.productiondispatch.dispatchcode
            new CultureLineSeedItem("entity.productiondispatch.dispatchcode", "en-US", "派工单编码_us", "派工单编码（前端表单选择编码规则后自动通过 TaktNumbering 派工单编码规则生成并展示，非手输；单据类型菜单：生产派工）"),
            // entity.productiondispatch.dispatchcode
            new CultureLineSeedItem("entity.productiondispatch.dispatchcode", "ja-JP", "派工单编码_jp", "派工单编码（前端表单选择编码规则后自动通过 TaktNumbering 派工单编码规则生成并展示，非手输；单据类型菜单：生产派工）"),
            // entity.productiondispatch.dispatchcode
            new CultureLineSeedItem("entity.productiondispatch.dispatchcode", "zh-CN", "派工单编码", "派工单编码（前端表单选择编码规则后自动通过 TaktNumbering 派工单编码规则生成并展示，非手输；单据类型菜单：生产派工）"),
            // entity.productiondispatch.dispatchcode
            new CultureLineSeedItem("entity.productiondispatch.dispatchcode", "zh-HK", "派工单编码_hk", "派工单编码（前端表单选择编码规则后自动通过 TaktNumbering 派工单编码规则生成并展示，非手输；单据类型菜单：生产派工）"),

            // entity.productiondispatch.productionorderid
            new CultureLineSeedItem("entity.productiondispatch.productionorderid", "en-US", "生产工单ID_us", "生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id）"),
            // entity.productiondispatch.productionorderid
            new CultureLineSeedItem("entity.productiondispatch.productionorderid", "ja-JP", "生产工单ID_jp", "生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id）"),
            // entity.productiondispatch.productionorderid
            new CultureLineSeedItem("entity.productiondispatch.productionorderid", "zh-CN", "生产工单ID", "生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id）"),
            // entity.productiondispatch.productionorderid
            new CultureLineSeedItem("entity.productiondispatch.productionorderid", "zh-HK", "生产工单ID_hk", "生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id）"),

            // entity.productiondispatch.prodordercode
            new CultureLineSeedItem("entity.productiondispatch.prodordercode", "en-US", "工单号_us", "工单号（关联 TaktProductionOrder.ProdOrderCode，冗余）"),
            // entity.productiondispatch.prodordercode
            new CultureLineSeedItem("entity.productiondispatch.prodordercode", "ja-JP", "工单号_jp", "工单号（关联 TaktProductionOrder.ProdOrderCode，冗余）"),
            // entity.productiondispatch.prodordercode
            new CultureLineSeedItem("entity.productiondispatch.prodordercode", "zh-CN", "工单号", "工单号（关联 TaktProductionOrder.ProdOrderCode，冗余）"),
            // entity.productiondispatch.prodordercode
            new CultureLineSeedItem("entity.productiondispatch.prodordercode", "zh-HK", "工单号_hk", "工单号（关联 TaktProductionOrder.ProdOrderCode，冗余）"),

            // entity.productiondispatch.apsoperationid
            new CultureLineSeedItem("entity.productiondispatch.apsoperationid", "en-US", "APS工序排程ID_us", "APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id）"),
            // entity.productiondispatch.apsoperationid
            new CultureLineSeedItem("entity.productiondispatch.apsoperationid", "ja-JP", "APS工序排程ID_jp", "APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id）"),
            // entity.productiondispatch.apsoperationid
            new CultureLineSeedItem("entity.productiondispatch.apsoperationid", "zh-CN", "APS工序排程ID", "APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id）"),
            // entity.productiondispatch.apsoperationid
            new CultureLineSeedItem("entity.productiondispatch.apsoperationid", "zh-HK", "APS工序排程ID_hk", "APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id）"),

            // entity.productiondispatch.workcentercode
            new CultureLineSeedItem("entity.productiondispatch.workcentercode", "en-US", "工作中心编码_us", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.productiondispatch.workcentercode
            new CultureLineSeedItem("entity.productiondispatch.workcentercode", "ja-JP", "工作中心编码_jp", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.productiondispatch.workcentercode
            new CultureLineSeedItem("entity.productiondispatch.workcentercode", "zh-CN", "工作中心编码", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.productiondispatch.workcentercode
            new CultureLineSeedItem("entity.productiondispatch.workcentercode", "zh-HK", "工作中心编码_hk", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),

            // entity.productiondispatch.processcode
            new CultureLineSeedItem("entity.productiondispatch.processcode", "en-US", "工序编码_us", "工序编码"),
            // entity.productiondispatch.processcode
            new CultureLineSeedItem("entity.productiondispatch.processcode", "ja-JP", "工序编码_jp", "工序编码"),
            // entity.productiondispatch.processcode
            new CultureLineSeedItem("entity.productiondispatch.processcode", "zh-CN", "工序编码", "工序编码"),
            // entity.productiondispatch.processcode
            new CultureLineSeedItem("entity.productiondispatch.processcode", "zh-HK", "工序编码_hk", "工序编码"),

            // entity.productiondispatch.dispatchquantity
            new CultureLineSeedItem("entity.productiondispatch.dispatchquantity", "en-US", "派工数量_us", "派工数量"),
            // entity.productiondispatch.dispatchquantity
            new CultureLineSeedItem("entity.productiondispatch.dispatchquantity", "ja-JP", "派工数量_jp", "派工数量"),
            // entity.productiondispatch.dispatchquantity
            new CultureLineSeedItem("entity.productiondispatch.dispatchquantity", "zh-CN", "派工数量", "派工数量"),
            // entity.productiondispatch.dispatchquantity
            new CultureLineSeedItem("entity.productiondispatch.dispatchquantity", "zh-HK", "派工数量_hk", "派工数量"),

            // entity.productiondispatch.plannedstarttime
            new CultureLineSeedItem("entity.productiondispatch.plannedstarttime", "en-US", "计划开始时间_us", "计划开始时间"),
            // entity.productiondispatch.plannedstarttime
            new CultureLineSeedItem("entity.productiondispatch.plannedstarttime", "ja-JP", "计划开始时间_jp", "计划开始时间"),
            // entity.productiondispatch.plannedstarttime
            new CultureLineSeedItem("entity.productiondispatch.plannedstarttime", "zh-CN", "计划开始时间", "计划开始时间"),
            // entity.productiondispatch.plannedstarttime
            new CultureLineSeedItem("entity.productiondispatch.plannedstarttime", "zh-HK", "计划开始时间_hk", "计划开始时间"),

            // entity.productiondispatch.plannedendtime
            new CultureLineSeedItem("entity.productiondispatch.plannedendtime", "en-US", "计划结束时间_us", "计划结束时间"),
            // entity.productiondispatch.plannedendtime
            new CultureLineSeedItem("entity.productiondispatch.plannedendtime", "ja-JP", "计划结束时间_jp", "计划结束时间"),
            // entity.productiondispatch.plannedendtime
            new CultureLineSeedItem("entity.productiondispatch.plannedendtime", "zh-CN", "计划结束时间", "计划结束时间"),
            // entity.productiondispatch.plannedendtime
            new CultureLineSeedItem("entity.productiondispatch.plannedendtime", "zh-HK", "计划结束时间_hk", "计划结束时间"),

            // entity.productiondispatch.dispatchstatus
            new CultureLineSeedItem("entity.productiondispatch.dispatchstatus", "en-US", "派工状态_us", "派工状态（字典 production_dispatch_status；0=待执行，1=执行中，2=已完成，3=已取消）"),
            // entity.productiondispatch.dispatchstatus
            new CultureLineSeedItem("entity.productiondispatch.dispatchstatus", "ja-JP", "派工状态_jp", "派工状态（字典 production_dispatch_status；0=待执行，1=执行中，2=已完成，3=已取消）"),
            // entity.productiondispatch.dispatchstatus
            new CultureLineSeedItem("entity.productiondispatch.dispatchstatus", "zh-CN", "派工状态", "派工状态（字典 production_dispatch_status；0=待执行，1=执行中，2=已完成，3=已取消）"),
            // entity.productiondispatch.dispatchstatus
            new CultureLineSeedItem("entity.productiondispatch.dispatchstatus", "zh-HK", "派工状态_hk", "派工状态（字典 production_dispatch_status；0=待执行，1=执行中，2=已完成，3=已取消）"),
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
        cultureLine.ResourceGroup = "Aps";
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
