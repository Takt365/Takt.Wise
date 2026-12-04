// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds
// 文件名称：TaktMasterDemandScheduleLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMasterDemandScheduleLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMasterDemandScheduleLine 实体国际化翻译种子（键前缀 entity.masterdemandscheduleline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMasterDemandScheduleLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMasterDemandScheduleLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 masterdemandscheduleline 实体翻译...", tenantCode);

        foreach (var item in GetMasterDemandScheduleLineTranslations())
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

        TaktLogger.Information("TaktMasterDemandScheduleLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMasterDemandScheduleLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.masterdemandscheduleline._self / entity.masterdemandscheduleline.{{field}}；ResourceGroup=Mds；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMasterDemandScheduleLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.masterdemandscheduleline._self
            new CultureLineSeedItem("entity.masterdemandscheduleline._self", "en-US", "Master Demand Schedule Line Information_us", "实体名称"),
            // entity.masterdemandscheduleline._self
            new CultureLineSeedItem("entity.masterdemandscheduleline._self", "ja-JP", "主需求计划 MDS 行信息_jp", "实体名称"),
            // entity.masterdemandscheduleline._self
            new CultureLineSeedItem("entity.masterdemandscheduleline._self", "zh-CN", "主需求计划 MDS 行信息", "实体名称"),
            // entity.masterdemandscheduleline._self
            new CultureLineSeedItem("entity.masterdemandscheduleline._self", "zh-HK", "主需求计划 MDS 行信息_hk", "实体名称"),

            // entity.masterdemandscheduleline.masterdemandscheduleheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.masterdemandscheduleheaderid", "en-US", "MDS头表ID_us", "MDS 头表 ID（主子表关系）"),
            // entity.masterdemandscheduleline.masterdemandscheduleheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.masterdemandscheduleheaderid", "ja-JP", "MDS头表ID_jp", "MDS 头表 ID（主子表关系）"),
            // entity.masterdemandscheduleline.masterdemandscheduleheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.masterdemandscheduleheaderid", "zh-CN", "MDS头表ID", "MDS 头表 ID（主子表关系）"),
            // entity.masterdemandscheduleline.masterdemandscheduleheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.masterdemandscheduleheaderid", "zh-HK", "MDS头表ID_hk", "MDS 头表 ID（主子表关系）"),

            // entity.masterdemandscheduleline.mdscode
            new CultureLineSeedItem("entity.masterdemandscheduleline.mdscode", "en-US", "MDS编码_us", "MDS 编码（冗余）"),
            // entity.masterdemandscheduleline.mdscode
            new CultureLineSeedItem("entity.masterdemandscheduleline.mdscode", "ja-JP", "MDS编码_jp", "MDS 编码（冗余）"),
            // entity.masterdemandscheduleline.mdscode
            new CultureLineSeedItem("entity.masterdemandscheduleline.mdscode", "zh-CN", "MDS编码", "MDS 编码（冗余）"),
            // entity.masterdemandscheduleline.mdscode
            new CultureLineSeedItem("entity.masterdemandscheduleline.mdscode", "zh-HK", "MDS编码_hk", "MDS 编码（冗余）"),

            // entity.masterdemandscheduleline.linenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.masterdemandscheduleline.linenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.masterdemandscheduleline.linenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.masterdemandscheduleline.linenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.masterdemandscheduleline.demandsourcetype
            new CultureLineSeedItem("entity.masterdemandscheduleline.demandsourcetype", "en-US", "需求来源_us", "需求来源（字典 mds_demand_source；0=销售订单，1=预测，2=手工）"),
            // entity.masterdemandscheduleline.demandsourcetype
            new CultureLineSeedItem("entity.masterdemandscheduleline.demandsourcetype", "ja-JP", "需求来源_jp", "需求来源（字典 mds_demand_source；0=销售订单，1=预测，2=手工）"),
            // entity.masterdemandscheduleline.demandsourcetype
            new CultureLineSeedItem("entity.masterdemandscheduleline.demandsourcetype", "zh-CN", "需求来源", "需求来源（字典 mds_demand_source；0=销售订单，1=预测，2=手工）"),
            // entity.masterdemandscheduleline.demandsourcetype
            new CultureLineSeedItem("entity.masterdemandscheduleline.demandsourcetype", "zh-HK", "需求来源_hk", "需求来源（字典 mds_demand_source；0=销售订单，1=预测，2=手工）"),

            // entity.masterdemandscheduleline.salesorderheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesorderheaderid", "en-US", "来源销售订单ID_us", "来源销售订单 ID（可选）"),
            // entity.masterdemandscheduleline.salesorderheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesorderheaderid", "ja-JP", "来源销售订单ID_jp", "来源销售订单 ID（可选）"),
            // entity.masterdemandscheduleline.salesorderheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesorderheaderid", "zh-CN", "来源销售订单ID", "来源销售订单 ID（可选）"),
            // entity.masterdemandscheduleline.salesorderheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesorderheaderid", "zh-HK", "来源销售订单ID_hk", "来源销售订单 ID（可选）"),

            // entity.masterdemandscheduleline.salesorderlinenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesorderlinenumber", "en-US", "来源销售订单行号_us", "来源销售订单行号（可选；与 SalesOrderHeaderId 成对）"),
            // entity.masterdemandscheduleline.salesorderlinenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesorderlinenumber", "ja-JP", "来源销售订单行号_jp", "来源销售订单行号（可选；与 SalesOrderHeaderId 成对）"),
            // entity.masterdemandscheduleline.salesorderlinenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesorderlinenumber", "zh-CN", "来源销售订单行号", "来源销售订单行号（可选；与 SalesOrderHeaderId 成对）"),
            // entity.masterdemandscheduleline.salesorderlinenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesorderlinenumber", "zh-HK", "来源销售订单行号_hk", "来源销售订单行号（可选；与 SalesOrderHeaderId 成对）"),

            // entity.masterdemandscheduleline.salesforecastheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastheaderid", "en-US", "来源销售预测ID_us", "来源销售预测 ID（可选；预测/计划类需求）"),
            // entity.masterdemandscheduleline.salesforecastheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastheaderid", "ja-JP", "来源销售预测ID_jp", "来源销售预测 ID（可选；预测/计划类需求）"),
            // entity.masterdemandscheduleline.salesforecastheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastheaderid", "zh-CN", "来源销售预测ID", "来源销售预测 ID（可选；预测/计划类需求）"),
            // entity.masterdemandscheduleline.salesforecastheaderid
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastheaderid", "zh-HK", "来源销售预测ID_hk", "来源销售预测 ID（可选；预测/计划类需求）"),

            // entity.masterdemandscheduleline.salesforecastlinenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastlinenumber", "en-US", "来源销售预测行号_us", "来源销售预测行号（可选；与 SalesForecastHeaderId 成对）"),
            // entity.masterdemandscheduleline.salesforecastlinenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastlinenumber", "ja-JP", "来源销售预测行号_jp", "来源销售预测行号（可选；与 SalesForecastHeaderId 成对）"),
            // entity.masterdemandscheduleline.salesforecastlinenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastlinenumber", "zh-CN", "来源销售预测行号", "来源销售预测行号（可选；与 SalesForecastHeaderId 成对）"),
            // entity.masterdemandscheduleline.salesforecastlinenumber
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastlinenumber", "zh-HK", "来源销售预测行号_hk", "来源销售预测行号（可选；与 SalesForecastHeaderId 成对）"),

            // entity.masterdemandscheduleline.salesforecastversionno
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastversionno", "en-US", "来源预测版本_us", "来源销售预测版本号（1～20；取该月参与 MDS 的版本）"),
            // entity.masterdemandscheduleline.salesforecastversionno
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastversionno", "ja-JP", "来源预测版本_jp", "来源销售预测版本号（1～20；取该月参与 MDS 的版本）"),
            // entity.masterdemandscheduleline.salesforecastversionno
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastversionno", "zh-CN", "来源预测版本", "来源销售预测版本号（1～20；取该月参与 MDS 的版本）"),
            // entity.masterdemandscheduleline.salesforecastversionno
            new CultureLineSeedItem("entity.masterdemandscheduleline.salesforecastversionno", "zh-HK", "来源预测版本_hk", "来源销售预测版本号（1～20；取该月参与 MDS 的版本）"),

            // entity.masterdemandscheduleline.materialcode
            new CultureLineSeedItem("entity.masterdemandscheduleline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.masterdemandscheduleline.materialcode
            new CultureLineSeedItem("entity.masterdemandscheduleline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.masterdemandscheduleline.materialcode
            new CultureLineSeedItem("entity.masterdemandscheduleline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.masterdemandscheduleline.materialcode
            new CultureLineSeedItem("entity.masterdemandscheduleline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.masterdemandscheduleline.plannedbatch
            new CultureLineSeedItem("entity.masterdemandscheduleline.plannedbatch", "en-US", "计划批次_us", "计划批次（生成 MPS 时下传，正式工单写入 ProdBatch）"),
            // entity.masterdemandscheduleline.plannedbatch
            new CultureLineSeedItem("entity.masterdemandscheduleline.plannedbatch", "ja-JP", "计划批次_jp", "计划批次（生成 MPS 时下传，正式工单写入 ProdBatch）"),
            // entity.masterdemandscheduleline.plannedbatch
            new CultureLineSeedItem("entity.masterdemandscheduleline.plannedbatch", "zh-CN", "计划批次", "计划批次（生成 MPS 时下传，正式工单写入 ProdBatch）"),
            // entity.masterdemandscheduleline.plannedbatch
            new CultureLineSeedItem("entity.masterdemandscheduleline.plannedbatch", "zh-HK", "计划批次_hk", "计划批次（生成 MPS 时下传，正式工单写入 ProdBatch）"),

            // entity.masterdemandscheduleline.bucketstart
            new CultureLineSeedItem("entity.masterdemandscheduleline.bucketstart", "en-US", "时间桶开始_us", "时间桶开始"),
            // entity.masterdemandscheduleline.bucketstart
            new CultureLineSeedItem("entity.masterdemandscheduleline.bucketstart", "ja-JP", "时间桶开始_jp", "时间桶开始"),
            // entity.masterdemandscheduleline.bucketstart
            new CultureLineSeedItem("entity.masterdemandscheduleline.bucketstart", "zh-CN", "时间桶开始", "时间桶开始"),
            // entity.masterdemandscheduleline.bucketstart
            new CultureLineSeedItem("entity.masterdemandscheduleline.bucketstart", "zh-HK", "时间桶开始_hk", "时间桶开始"),

            // entity.masterdemandscheduleline.bucketend
            new CultureLineSeedItem("entity.masterdemandscheduleline.bucketend", "en-US", "时间桶结束_us", "时间桶结束"),
            // entity.masterdemandscheduleline.bucketend
            new CultureLineSeedItem("entity.masterdemandscheduleline.bucketend", "ja-JP", "时间桶结束_jp", "时间桶结束"),
            // entity.masterdemandscheduleline.bucketend
            new CultureLineSeedItem("entity.masterdemandscheduleline.bucketend", "zh-CN", "时间桶结束", "时间桶结束"),
            // entity.masterdemandscheduleline.bucketend
            new CultureLineSeedItem("entity.masterdemandscheduleline.bucketend", "zh-HK", "时间桶结束_hk", "时间桶结束"),

            // entity.masterdemandscheduleline.demandquantity
            new CultureLineSeedItem("entity.masterdemandscheduleline.demandquantity", "en-US", "需求数量_us", "需求数量（基本单位）"),
            // entity.masterdemandscheduleline.demandquantity
            new CultureLineSeedItem("entity.masterdemandscheduleline.demandquantity", "ja-JP", "需求数量_jp", "需求数量（基本单位）"),
            // entity.masterdemandscheduleline.demandquantity
            new CultureLineSeedItem("entity.masterdemandscheduleline.demandquantity", "zh-CN", "需求数量", "需求数量（基本单位）"),
            // entity.masterdemandscheduleline.demandquantity
            new CultureLineSeedItem("entity.masterdemandscheduleline.demandquantity", "zh-HK", "需求数量_hk", "需求数量（基本单位）"),

            // entity.masterdemandscheduleline.unitofmeasure
            new CultureLineSeedItem("entity.masterdemandscheduleline.unitofmeasure", "en-US", "计量单位_us", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.masterdemandscheduleline.unitofmeasure
            new CultureLineSeedItem("entity.masterdemandscheduleline.unitofmeasure", "ja-JP", "计量单位_jp", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.masterdemandscheduleline.unitofmeasure
            new CultureLineSeedItem("entity.masterdemandscheduleline.unitofmeasure", "zh-CN", "计量单位", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.masterdemandscheduleline.unitofmeasure
            new CultureLineSeedItem("entity.masterdemandscheduleline.unitofmeasure", "zh-HK", "计量单位_hk", "计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.masterdemandscheduleline.isobsolete
            new CultureLineSeedItem("entity.masterdemandscheduleline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.masterdemandscheduleline.isobsolete
            new CultureLineSeedItem("entity.masterdemandscheduleline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.masterdemandscheduleline.isobsolete
            new CultureLineSeedItem("entity.masterdemandscheduleline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.masterdemandscheduleline.isobsolete
            new CultureLineSeedItem("entity.masterdemandscheduleline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
