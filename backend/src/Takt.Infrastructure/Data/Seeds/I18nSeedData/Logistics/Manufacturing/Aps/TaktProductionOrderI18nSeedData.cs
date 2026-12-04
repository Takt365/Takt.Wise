// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktProductionOrderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktProductionOrder 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktProductionOrder 实体国际化翻译种子（键前缀 entity.productionorder.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktProductionOrderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktProductionOrder 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 productionorder 实体翻译...", tenantCode);

        foreach (var item in GetProductionOrderTranslations())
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

        TaktLogger.Information("TaktProductionOrder 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktProductionOrder 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.productionorder._self / entity.productionorder.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetProductionOrderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.productionorder._self
            new CultureLineSeedItem("entity.productionorder._self", "en-US", "Production Order Information_us", "实体名称"),
            // entity.productionorder._self
            new CultureLineSeedItem("entity.productionorder._self", "ja-JP", "生产工单信息_jp", "实体名称"),
            // entity.productionorder._self
            new CultureLineSeedItem("entity.productionorder._self", "zh-CN", "生产工单信息", "实体名称"),
            // entity.productionorder._self
            new CultureLineSeedItem("entity.productionorder._self", "zh-HK", "生产工单信息_hk", "实体名称"),

            // entity.productionorder.prodordertype
            new CultureLineSeedItem("entity.productionorder.prodordertype", "en-US", "工单类别_us", "工单类别（字典 logistics_manufacturing_prod_order_type；存 DictValue，如 ZDTA/ZDTB/ZDTC/ZDTD/ZDTE/ZDTF）"),
            // entity.productionorder.prodordertype
            new CultureLineSeedItem("entity.productionorder.prodordertype", "ja-JP", "工单类别_jp", "工单类别（字典 logistics_manufacturing_prod_order_type；存 DictValue，如 ZDTA/ZDTB/ZDTC/ZDTD/ZDTE/ZDTF）"),
            // entity.productionorder.prodordertype
            new CultureLineSeedItem("entity.productionorder.prodordertype", "zh-CN", "工单类别", "工单类别（字典 logistics_manufacturing_prod_order_type；存 DictValue，如 ZDTA/ZDTB/ZDTC/ZDTD/ZDTE/ZDTF）"),
            // entity.productionorder.prodordertype
            new CultureLineSeedItem("entity.productionorder.prodordertype", "zh-HK", "工单类别_hk", "工单类别（字典 logistics_manufacturing_prod_order_type；存 DictValue，如 ZDTA/ZDTB/ZDTC/ZDTD/ZDTE/ZDTF）"),

            // entity.productionorder.prodordercode
            new CultureLineSeedItem("entity.productionorder.prodordercode", "en-US", "工单号_us", "工单号（自动通过 TaktNumbering 生成；组立：试产/常规 LG-APS-ASSY-STD=44、改修 LG-APS-ASSY-MDP=54、返工 LG-APS-ASSY-RWP=64；PCBA：试产/常规 LG-APS-PCBA-STD=47、改修 LG-APS-PCBA-MDP=57、返工 LG-APS-PCBA-RWP=67；均为前缀+5位序号，范围 1～29999，不重置；单据类型菜单：生产工单）"),
            // entity.productionorder.prodordercode
            new CultureLineSeedItem("entity.productionorder.prodordercode", "ja-JP", "工单号_jp", "工单号（自动通过 TaktNumbering 生成；组立：试产/常规 LG-APS-ASSY-STD=44、改修 LG-APS-ASSY-MDP=54、返工 LG-APS-ASSY-RWP=64；PCBA：试产/常规 LG-APS-PCBA-STD=47、改修 LG-APS-PCBA-MDP=57、返工 LG-APS-PCBA-RWP=67；均为前缀+5位序号，范围 1～29999，不重置；单据类型菜单：生产工单）"),
            // entity.productionorder.prodordercode
            new CultureLineSeedItem("entity.productionorder.prodordercode", "zh-CN", "工单号", "工单号（自动通过 TaktNumbering 生成；组立：试产/常规 LG-APS-ASSY-STD=44、改修 LG-APS-ASSY-MDP=54、返工 LG-APS-ASSY-RWP=64；PCBA：试产/常规 LG-APS-PCBA-STD=47、改修 LG-APS-PCBA-MDP=57、返工 LG-APS-PCBA-RWP=67；均为前缀+5位序号，范围 1～29999，不重置；单据类型菜单：生产工单）"),
            // entity.productionorder.prodordercode
            new CultureLineSeedItem("entity.productionorder.prodordercode", "zh-HK", "工单号_hk", "工单号（自动通过 TaktNumbering 生成；组立：试产/常规 LG-APS-ASSY-STD=44、改修 LG-APS-ASSY-MDP=54、返工 LG-APS-ASSY-RWP=64；PCBA：试产/常规 LG-APS-PCBA-STD=47、改修 LG-APS-PCBA-MDP=57、返工 LG-APS-PCBA-RWP=67；均为前缀+5位序号，范围 1～29999，不重置；单据类型菜单：生产工单）"),

            // entity.productionorder.materialcode
            new CultureLineSeedItem("entity.productionorder.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.productionorder.materialcode
            new CultureLineSeedItem("entity.productionorder.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.productionorder.materialcode
            new CultureLineSeedItem("entity.productionorder.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.productionorder.materialcode
            new CultureLineSeedItem("entity.productionorder.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.productionorder.materialdescription
            new CultureLineSeedItem("entity.productionorder.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.productionorder.materialdescription
            new CultureLineSeedItem("entity.productionorder.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.productionorder.materialdescription
            new CultureLineSeedItem("entity.productionorder.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.productionorder.materialdescription
            new CultureLineSeedItem("entity.productionorder.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.productionorder.prodorderqty
            new CultureLineSeedItem("entity.productionorder.prodorderqty", "en-US", "工单数量_us", "工单数量"),
            // entity.productionorder.prodorderqty
            new CultureLineSeedItem("entity.productionorder.prodorderqty", "ja-JP", "工单数量_jp", "工单数量"),
            // entity.productionorder.prodorderqty
            new CultureLineSeedItem("entity.productionorder.prodorderqty", "zh-CN", "工单数量", "工单数量"),
            // entity.productionorder.prodorderqty
            new CultureLineSeedItem("entity.productionorder.prodorderqty", "zh-HK", "工单数量_hk", "工单数量"),

            // entity.productionorder.producedqty
            new CultureLineSeedItem("entity.productionorder.producedqty", "en-US", "已生产数量_us", "已生产数量"),
            // entity.productionorder.producedqty
            new CultureLineSeedItem("entity.productionorder.producedqty", "ja-JP", "已生产数量_jp", "已生产数量"),
            // entity.productionorder.producedqty
            new CultureLineSeedItem("entity.productionorder.producedqty", "zh-CN", "已生产数量", "已生产数量"),
            // entity.productionorder.producedqty
            new CultureLineSeedItem("entity.productionorder.producedqty", "zh-HK", "已生产数量_hk", "已生产数量"),

            // entity.productionorder.unitofmeasure
            new CultureLineSeedItem("entity.productionorder.unitofmeasure", "en-US", "计量单位_us", "计量单位（字典 logistics_materials_unit_of_measure_code；存 DictValue）"),
            // entity.productionorder.unitofmeasure
            new CultureLineSeedItem("entity.productionorder.unitofmeasure", "ja-JP", "计量单位_jp", "计量单位（字典 logistics_materials_unit_of_measure_code；存 DictValue）"),
            // entity.productionorder.unitofmeasure
            new CultureLineSeedItem("entity.productionorder.unitofmeasure", "zh-CN", "计量单位", "计量单位（字典 logistics_materials_unit_of_measure_code；存 DictValue）"),
            // entity.productionorder.unitofmeasure
            new CultureLineSeedItem("entity.productionorder.unitofmeasure", "zh-HK", "计量单位_hk", "计量单位（字典 logistics_materials_unit_of_measure_code；存 DictValue）"),

            // entity.productionorder.actualstartdate
            new CultureLineSeedItem("entity.productionorder.actualstartdate", "en-US", "实际开始日期_us", "实际开始日期"),
            // entity.productionorder.actualstartdate
            new CultureLineSeedItem("entity.productionorder.actualstartdate", "ja-JP", "实际开始日期_jp", "实际开始日期"),
            // entity.productionorder.actualstartdate
            new CultureLineSeedItem("entity.productionorder.actualstartdate", "zh-CN", "实际开始日期", "实际开始日期"),
            // entity.productionorder.actualstartdate
            new CultureLineSeedItem("entity.productionorder.actualstartdate", "zh-HK", "实际开始日期_hk", "实际开始日期"),

            // entity.productionorder.actualenddate
            new CultureLineSeedItem("entity.productionorder.actualenddate", "en-US", "实际完成日期_us", "实际完成日期"),
            // entity.productionorder.actualenddate
            new CultureLineSeedItem("entity.productionorder.actualenddate", "ja-JP", "实际完成日期_jp", "实际完成日期"),
            // entity.productionorder.actualenddate
            new CultureLineSeedItem("entity.productionorder.actualenddate", "zh-CN", "实际完成日期", "实际完成日期"),
            // entity.productionorder.actualenddate
            new CultureLineSeedItem("entity.productionorder.actualenddate", "zh-HK", "实际完成日期_hk", "实际完成日期"),

            // entity.productionorder.priority
            new CultureLineSeedItem("entity.productionorder.priority", "en-US", "优先级_us", "优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）"),
            // entity.productionorder.priority
            new CultureLineSeedItem("entity.productionorder.priority", "ja-JP", "优先级_jp", "优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）"),
            // entity.productionorder.priority
            new CultureLineSeedItem("entity.productionorder.priority", "zh-CN", "优先级", "优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）"),
            // entity.productionorder.priority
            new CultureLineSeedItem("entity.productionorder.priority", "zh-HK", "优先级_hk", "优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）"),

            // entity.productionorder.workcenter
            new CultureLineSeedItem("entity.productionorder.workcenter", "en-US", "工作中心_us", "工作中心（表单可选单码 TaktWorkCenterHeaders/options，故 Length=140，非单码 10）"),
            // entity.productionorder.workcenter
            new CultureLineSeedItem("entity.productionorder.workcenter", "ja-JP", "工作中心_jp", "工作中心（表单可选单码 TaktWorkCenterHeaders/options，故 Length=140，非单码 10）"),
            // entity.productionorder.workcenter
            new CultureLineSeedItem("entity.productionorder.workcenter", "zh-CN", "工作中心", "工作中心（表单可选单码 TaktWorkCenterHeaders/options，故 Length=140，非单码 10）"),
            // entity.productionorder.workcenter
            new CultureLineSeedItem("entity.productionorder.workcenter", "zh-HK", "工作中心_hk", "工作中心（表单可选单码 TaktWorkCenterHeaders/options，故 Length=140，非单码 10）"),

            // entity.productionorder.prodbatch
            new CultureLineSeedItem("entity.productionorder.prodbatch", "en-US", "批次_us", "生产批次（与组立不良、PCBA 检查、PCBA 改修的 ProdBatch 同名同长）"),
            // entity.productionorder.prodbatch
            new CultureLineSeedItem("entity.productionorder.prodbatch", "ja-JP", "批次_jp", "生产批次（与组立不良、PCBA 检查、PCBA 改修的 ProdBatch 同名同长）"),
            // entity.productionorder.prodbatch
            new CultureLineSeedItem("entity.productionorder.prodbatch", "zh-CN", "批次", "生产批次（与组立不良、PCBA 检查、PCBA 改修的 ProdBatch 同名同长）"),
            // entity.productionorder.prodbatch
            new CultureLineSeedItem("entity.productionorder.prodbatch", "zh-HK", "批次_hk", "生产批次（与组立不良、PCBA 检查、PCBA 改修的 ProdBatch 同名同长）"),

            // entity.productionorder.serialcode
            new CultureLineSeedItem("entity.productionorder.serialcode", "en-US", "序列号_us", "序列号"),
            // entity.productionorder.serialcode
            new CultureLineSeedItem("entity.productionorder.serialcode", "ja-JP", "序列号_jp", "序列号"),
            // entity.productionorder.serialcode
            new CultureLineSeedItem("entity.productionorder.serialcode", "zh-CN", "序列号", "序列号"),
            // entity.productionorder.serialcode
            new CultureLineSeedItem("entity.productionorder.serialcode", "zh-HK", "序列号_hk", "序列号"),

            // entity.productionorder.routingcode
            new CultureLineSeedItem("entity.productionorder.routingcode", "en-US", "工艺路线编码_us", "工艺路线编码"),
            // entity.productionorder.routingcode
            new CultureLineSeedItem("entity.productionorder.routingcode", "ja-JP", "工艺路线编码_jp", "工艺路线编码"),
            // entity.productionorder.routingcode
            new CultureLineSeedItem("entity.productionorder.routingcode", "zh-CN", "工艺路线编码", "工艺路线编码"),
            // entity.productionorder.routingcode
            new CultureLineSeedItem("entity.productionorder.routingcode", "zh-HK", "工艺路线编码_hk", "工艺路线编码"),

            // entity.productionorder.plannedorderid
            new CultureLineSeedItem("entity.productionorder.plannedorderid", "en-US", "来源计划订单ID_us", "来源计划订单 ID（选项 TaktPlannedOrders/options，ExtValue=PlantCode 过滤，DictValue=Id）"),
            // entity.productionorder.plannedorderid
            new CultureLineSeedItem("entity.productionorder.plannedorderid", "ja-JP", "来源计划订单ID_jp", "来源计划订单 ID（选项 TaktPlannedOrders/options，ExtValue=PlantCode 过滤，DictValue=Id）"),
            // entity.productionorder.plannedorderid
            new CultureLineSeedItem("entity.productionorder.plannedorderid", "zh-CN", "来源计划订单ID", "来源计划订单 ID（选项 TaktPlannedOrders/options，ExtValue=PlantCode 过滤，DictValue=Id）"),
            // entity.productionorder.plannedorderid
            new CultureLineSeedItem("entity.productionorder.plannedorderid", "zh-HK", "来源计划订单ID_hk", "来源计划订单 ID（选项 TaktPlannedOrders/options，ExtValue=PlantCode 过滤，DictValue=Id）"),

            // entity.productionorder.apsorderid
            new CultureLineSeedItem("entity.productionorder.apsorderid", "en-US", "来源APS订单ID_us", "来源 APS 订单 ID（选项 TaktApsOrders/options，ExtValue=PlantCode 过滤，DictValue=Id）"),
            // entity.productionorder.apsorderid
            new CultureLineSeedItem("entity.productionorder.apsorderid", "ja-JP", "来源APS订单ID_jp", "来源 APS 订单 ID（选项 TaktApsOrders/options，ExtValue=PlantCode 过滤，DictValue=Id）"),
            // entity.productionorder.apsorderid
            new CultureLineSeedItem("entity.productionorder.apsorderid", "zh-CN", "来源APS订单ID", "来源 APS 订单 ID（选项 TaktApsOrders/options，ExtValue=PlantCode 过滤，DictValue=Id）"),
            // entity.productionorder.apsorderid
            new CultureLineSeedItem("entity.productionorder.apsorderid", "zh-HK", "来源APS订单ID_hk", "来源 APS 订单 ID（选项 TaktApsOrders/options，ExtValue=PlantCode 过滤，DictValue=Id）"),

            // entity.productionorder.plannedstarttime
            new CultureLineSeedItem("entity.productionorder.plannedstarttime", "en-US", "计划开工时间_us", "计划开工时间"),
            // entity.productionorder.plannedstarttime
            new CultureLineSeedItem("entity.productionorder.plannedstarttime", "ja-JP", "计划开工时间_jp", "计划开工时间"),
            // entity.productionorder.plannedstarttime
            new CultureLineSeedItem("entity.productionorder.plannedstarttime", "zh-CN", "计划开工时间", "计划开工时间"),
            // entity.productionorder.plannedstarttime
            new CultureLineSeedItem("entity.productionorder.plannedstarttime", "zh-HK", "计划开工时间_hk", "计划开工时间"),

            // entity.productionorder.plannedendtime
            new CultureLineSeedItem("entity.productionorder.plannedendtime", "en-US", "计划完工时间_us", "计划完工时间"),
            // entity.productionorder.plannedendtime
            new CultureLineSeedItem("entity.productionorder.plannedendtime", "ja-JP", "计划完工时间_jp", "计划完工时间"),
            // entity.productionorder.plannedendtime
            new CultureLineSeedItem("entity.productionorder.plannedendtime", "zh-CN", "计划完工时间", "计划完工时间"),
            // entity.productionorder.plannedendtime
            new CultureLineSeedItem("entity.productionorder.plannedendtime", "zh-HK", "计划完工时间_hk", "计划完工时间"),

            // entity.productionorder.plannedproductiontime
            new CultureLineSeedItem("entity.productionorder.plannedproductiontime", "en-US", "计划生产时间_us", "计划生产时间（天数，整数）"),
            // entity.productionorder.plannedproductiontime
            new CultureLineSeedItem("entity.productionorder.plannedproductiontime", "ja-JP", "计划生产时间_jp", "计划生产时间（天数，整数）"),
            // entity.productionorder.plannedproductiontime
            new CultureLineSeedItem("entity.productionorder.plannedproductiontime", "zh-CN", "计划生产时间", "计划生产时间（天数，整数）"),
            // entity.productionorder.plannedproductiontime
            new CultureLineSeedItem("entity.productionorder.plannedproductiontime", "zh-HK", "计划生产时间_hk", "计划生产时间（天数，整数）"),

            // entity.productionorder.minorderquantity
            new CultureLineSeedItem("entity.productionorder.minorderquantity", "en-US", "最小起订量_us", "最小起订量（基本单位数量，整数）"),
            // entity.productionorder.minorderquantity
            new CultureLineSeedItem("entity.productionorder.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（基本单位数量，整数）"),
            // entity.productionorder.minorderquantity
            new CultureLineSeedItem("entity.productionorder.minorderquantity", "zh-CN", "最小起订量", "最小起订量（基本单位数量，整数）"),
            // entity.productionorder.minorderquantity
            new CultureLineSeedItem("entity.productionorder.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（基本单位数量，整数）"),

            // entity.productionorder.orderstatus
            new CultureLineSeedItem("entity.productionorder.orderstatus", "en-US", "状态_us", "状态（字典 logistics_manufacturing_prod_status；1=进行中 2=已完成）"),
            // entity.productionorder.orderstatus
            new CultureLineSeedItem("entity.productionorder.orderstatus", "ja-JP", "状态_jp", "状态（字典 logistics_manufacturing_prod_status；1=进行中 2=已完成）"),
            // entity.productionorder.orderstatus
            new CultureLineSeedItem("entity.productionorder.orderstatus", "zh-CN", "状态", "状态（字典 logistics_manufacturing_prod_status；1=进行中 2=已完成）"),
            // entity.productionorder.orderstatus
            new CultureLineSeedItem("entity.productionorder.orderstatus", "zh-HK", "状态_hk", "状态（字典 logistics_manufacturing_prod_status；1=进行中 2=已完成）"),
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
