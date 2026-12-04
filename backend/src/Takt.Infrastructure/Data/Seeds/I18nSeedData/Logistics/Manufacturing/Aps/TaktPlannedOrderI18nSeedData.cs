// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktPlannedOrderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPlannedOrder 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPlannedOrder 实体国际化翻译种子（键前缀 entity.plannedorder.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPlannedOrderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPlannedOrder 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 plannedorder 实体翻译...", tenantCode);

        foreach (var item in GetPlannedOrderTranslations())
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

        TaktLogger.Information("TaktPlannedOrder 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPlannedOrder 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.plannedorder._self / entity.plannedorder.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPlannedOrderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.plannedorder._self
            new CultureLineSeedItem("entity.plannedorder._self", "en-US", "Planned Order Information_us", "实体名称"),
            // entity.plannedorder._self
            new CultureLineSeedItem("entity.plannedorder._self", "ja-JP", "计划订单信息_jp", "实体名称"),
            // entity.plannedorder._self
            new CultureLineSeedItem("entity.plannedorder._self", "zh-CN", "计划订单信息", "实体名称"),
            // entity.plannedorder._self
            new CultureLineSeedItem("entity.plannedorder._self", "zh-HK", "计划订单信息_hk", "实体名称"),

            // entity.plannedorder.code
            new CultureLineSeedItem("entity.plannedorder.code", "en-US", "计划订单编码_us", "计划订单编码（前端表单选择编码规则后自动通过 TaktNumbering 计划订单编码规则生成并展示，非手输；单据类型菜单：计划订单）"),
            // entity.plannedorder.code
            new CultureLineSeedItem("entity.plannedorder.code", "ja-JP", "计划订单编码_jp", "计划订单编码（前端表单选择编码规则后自动通过 TaktNumbering 计划订单编码规则生成并展示，非手输；单据类型菜单：计划订单）"),
            // entity.plannedorder.code
            new CultureLineSeedItem("entity.plannedorder.code", "zh-CN", "计划订单编码", "计划订单编码（前端表单选择编码规则后自动通过 TaktNumbering 计划订单编码规则生成并展示，非手输；单据类型菜单：计划订单）"),
            // entity.plannedorder.code
            new CultureLineSeedItem("entity.plannedorder.code", "zh-HK", "计划订单编码_hk", "计划订单编码（前端表单选择编码规则后自动通过 TaktNumbering 计划订单编码规则生成并展示，非手输；单据类型菜单：计划订单）"),

            // entity.plannedorder.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanningheaderid", "en-US", "来源MRP头表ID_us", "来源 MRP 头表 ID"),
            // entity.plannedorder.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanningheaderid", "ja-JP", "来源MRP头表ID_jp", "来源 MRP 头表 ID"),
            // entity.plannedorder.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanningheaderid", "zh-CN", "来源MRP头表ID", "来源 MRP 头表 ID"),
            // entity.plannedorder.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanningheaderid", "zh-HK", "来源MRP头表ID_hk", "来源 MRP 头表 ID"),

            // entity.plannedorder.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanningcode", "en-US", "来源MRP编码_us", "来源 MRP 编码（冗余）"),
            // entity.plannedorder.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanningcode", "ja-JP", "来源MRP编码_jp", "来源 MRP 编码（冗余）"),
            // entity.plannedorder.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanningcode", "zh-CN", "来源MRP编码", "来源 MRP 编码（冗余）"),
            // entity.plannedorder.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanningcode", "zh-HK", "来源MRP编码_hk", "来源 MRP 编码（冗余）"),

            // entity.plannedorder.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanninglineid", "en-US", "来源MRP明细行ID_us", "来源 MRP 明细行 ID"),
            // entity.plannedorder.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanninglineid", "ja-JP", "来源MRP明细行ID_jp", "来源 MRP 明细行 ID"),
            // entity.plannedorder.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanninglineid", "zh-CN", "来源MRP明细行ID", "来源 MRP 明细行 ID"),
            // entity.plannedorder.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.plannedorder.materialrequirementsplanninglineid", "zh-HK", "来源MRP明细行ID_hk", "来源 MRP 明细行 ID"),

            // entity.plannedorder.materialcode
            new CultureLineSeedItem("entity.plannedorder.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.plannedorder.materialcode
            new CultureLineSeedItem("entity.plannedorder.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.plannedorder.materialcode
            new CultureLineSeedItem("entity.plannedorder.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.plannedorder.materialcode
            new CultureLineSeedItem("entity.plannedorder.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.plannedorder.plannedbatch
            new CultureLineSeedItem("entity.plannedorder.plannedbatch", "en-US", "计划批次_us", "计划批次（释放 APS 后带入，正式工单写入 ProdBatch）"),
            // entity.plannedorder.plannedbatch
            new CultureLineSeedItem("entity.plannedorder.plannedbatch", "ja-JP", "计划批次_jp", "计划批次（释放 APS 后带入，正式工单写入 ProdBatch）"),
            // entity.plannedorder.plannedbatch
            new CultureLineSeedItem("entity.plannedorder.plannedbatch", "zh-CN", "计划批次", "计划批次（释放 APS 后带入，正式工单写入 ProdBatch）"),
            // entity.plannedorder.plannedbatch
            new CultureLineSeedItem("entity.plannedorder.plannedbatch", "zh-HK", "计划批次_hk", "计划批次（释放 APS 后带入，正式工单写入 ProdBatch）"),

            // entity.plannedorder.plannedquantity
            new CultureLineSeedItem("entity.plannedorder.plannedquantity", "en-US", "计划数量_us", "计划数量"),
            // entity.plannedorder.plannedquantity
            new CultureLineSeedItem("entity.plannedorder.plannedquantity", "ja-JP", "计划数量_jp", "计划数量"),
            // entity.plannedorder.plannedquantity
            new CultureLineSeedItem("entity.plannedorder.plannedquantity", "zh-CN", "计划数量", "计划数量"),
            // entity.plannedorder.plannedquantity
            new CultureLineSeedItem("entity.plannedorder.plannedquantity", "zh-HK", "计划数量_hk", "计划数量"),

            // entity.plannedorder.unitofmeasure
            new CultureLineSeedItem("entity.plannedorder.unitofmeasure", "en-US", "计量单位_us", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.plannedorder.unitofmeasure
            new CultureLineSeedItem("entity.plannedorder.unitofmeasure", "ja-JP", "计量单位_jp", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.plannedorder.unitofmeasure
            new CultureLineSeedItem("entity.plannedorder.unitofmeasure", "zh-CN", "计量单位", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.plannedorder.unitofmeasure
            new CultureLineSeedItem("entity.plannedorder.unitofmeasure", "zh-HK", "计量单位_hk", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.plannedorder.plannedstarttime
            new CultureLineSeedItem("entity.plannedorder.plannedstarttime", "en-US", "计划开始时间_us", "计划开始时间"),
            // entity.plannedorder.plannedstarttime
            new CultureLineSeedItem("entity.plannedorder.plannedstarttime", "ja-JP", "计划开始时间_jp", "计划开始时间"),
            // entity.plannedorder.plannedstarttime
            new CultureLineSeedItem("entity.plannedorder.plannedstarttime", "zh-CN", "计划开始时间", "计划开始时间"),
            // entity.plannedorder.plannedstarttime
            new CultureLineSeedItem("entity.plannedorder.plannedstarttime", "zh-HK", "计划开始时间_hk", "计划开始时间"),

            // entity.plannedorder.plannedendtime
            new CultureLineSeedItem("entity.plannedorder.plannedendtime", "en-US", "计划结束时间_us", "计划结束时间"),
            // entity.plannedorder.plannedendtime
            new CultureLineSeedItem("entity.plannedorder.plannedendtime", "ja-JP", "计划结束时间_jp", "计划结束时间"),
            // entity.plannedorder.plannedendtime
            new CultureLineSeedItem("entity.plannedorder.plannedendtime", "zh-CN", "计划结束时间", "计划结束时间"),
            // entity.plannedorder.plannedendtime
            new CultureLineSeedItem("entity.plannedorder.plannedendtime", "zh-HK", "计划结束时间_hk", "计划结束时间"),

            // entity.plannedorder.routingcode
            new CultureLineSeedItem("entity.plannedorder.routingcode", "en-US", "工艺路线编码_us", "工艺路线编码（选项 TaktRoutingHeaders/options；DictValue=RoutingCode）"),
            // entity.plannedorder.routingcode
            new CultureLineSeedItem("entity.plannedorder.routingcode", "ja-JP", "工艺路线编码_jp", "工艺路线编码（选项 TaktRoutingHeaders/options；DictValue=RoutingCode）"),
            // entity.plannedorder.routingcode
            new CultureLineSeedItem("entity.plannedorder.routingcode", "zh-CN", "工艺路线编码", "工艺路线编码（选项 TaktRoutingHeaders/options；DictValue=RoutingCode）"),
            // entity.plannedorder.routingcode
            new CultureLineSeedItem("entity.plannedorder.routingcode", "zh-HK", "工艺路线编码_hk", "工艺路线编码（选项 TaktRoutingHeaders/options；DictValue=RoutingCode）"),

            // entity.plannedorder.plannedproductiontime
            new CultureLineSeedItem("entity.plannedorder.plannedproductiontime", "en-US", "计划生产时间_us", "计划生产时间（天数，整数）"),
            // entity.plannedorder.plannedproductiontime
            new CultureLineSeedItem("entity.plannedorder.plannedproductiontime", "ja-JP", "计划生产时间_jp", "计划生产时间（天数，整数）"),
            // entity.plannedorder.plannedproductiontime
            new CultureLineSeedItem("entity.plannedorder.plannedproductiontime", "zh-CN", "计划生产时间", "计划生产时间（天数，整数）"),
            // entity.plannedorder.plannedproductiontime
            new CultureLineSeedItem("entity.plannedorder.plannedproductiontime", "zh-HK", "计划生产时间_hk", "计划生产时间（天数，整数）"),

            // entity.plannedorder.minorderquantity
            new CultureLineSeedItem("entity.plannedorder.minorderquantity", "en-US", "最小起订量_us", "最小起订量（基本单位数量，整数）"),
            // entity.plannedorder.minorderquantity
            new CultureLineSeedItem("entity.plannedorder.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（基本单位数量，整数）"),
            // entity.plannedorder.minorderquantity
            new CultureLineSeedItem("entity.plannedorder.minorderquantity", "zh-CN", "最小起订量", "最小起订量（基本单位数量，整数）"),
            // entity.plannedorder.minorderquantity
            new CultureLineSeedItem("entity.plannedorder.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（基本单位数量，整数）"),

            // entity.plannedorder.orderstatus
            new CultureLineSeedItem("entity.plannedorder.orderstatus", "en-US", "计划订单状态_us", "计划订单状态（字典 planned_order_status；0=计划，1=确认，2=已释放，3=已关闭）"),
            // entity.plannedorder.orderstatus
            new CultureLineSeedItem("entity.plannedorder.orderstatus", "ja-JP", "计划订单状态_jp", "计划订单状态（字典 planned_order_status；0=计划，1=确认，2=已释放，3=已关闭）"),
            // entity.plannedorder.orderstatus
            new CultureLineSeedItem("entity.plannedorder.orderstatus", "zh-CN", "计划订单状态", "计划订单状态（字典 planned_order_status；0=计划，1=确认，2=已释放，3=已关闭）"),
            // entity.plannedorder.orderstatus
            new CultureLineSeedItem("entity.plannedorder.orderstatus", "zh-HK", "计划订单状态_hk", "计划订单状态（字典 planned_order_status；0=计划，1=确认，2=已释放，3=已关闭）"),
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
