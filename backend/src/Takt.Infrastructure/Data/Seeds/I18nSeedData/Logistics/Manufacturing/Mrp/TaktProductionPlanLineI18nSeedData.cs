// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktProductionPlanLineI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：ProductionPlanLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktProductionPlanLine 实体国际化翻译种子（键前缀 entity.productionplanline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktProductionPlanLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktProductionPlanLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 productionplanline 实体翻译...", tenantCode);

        foreach (var item in GetProductionPlanLineTranslations())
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

        TaktLogger.Information("TaktProductionPlanLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktProductionPlanLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.productionplanline._self / entity.productionplanline.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetProductionPlanLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.productionplanline._self
            new CultureLineSeedItem("entity.productionplanline._self", "en-US", "Production Plan Line Information_us", "实体名称"),
            // entity.productionplanline._self
            new CultureLineSeedItem("entity.productionplanline._self", "ja-JP", "Takt生产计划明细信息_jp", "实体名称"),
            // entity.productionplanline._self
            new CultureLineSeedItem("entity.productionplanline._self", "zh-CN", "Takt生产计划明细信息", "实体名称"),
            // entity.productionplanline._self
            new CultureLineSeedItem("entity.productionplanline._self", "zh-HK", "Takt生产计划明细信息_hk", "实体名称"),

            // entity.productionplanline.productionplanheaderid
            new CultureLineSeedItem("entity.productionplanline.productionplanheaderid", "en-US", "生产计划ID_us", "生产计划ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanline.productionplanheaderid
            new CultureLineSeedItem("entity.productionplanline.productionplanheaderid", "ja-JP", "生产计划ID_jp", "生产计划ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanline.productionplanheaderid
            new CultureLineSeedItem("entity.productionplanline.productionplanheaderid", "zh-CN", "生产计划ID", "生产计划ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanline.productionplanheaderid
            new CultureLineSeedItem("entity.productionplanline.productionplanheaderid", "zh-HK", "生产计划ID_hk", "生产计划ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.productionplanline.productionplancode
            new CultureLineSeedItem("entity.productionplanline.productionplancode", "en-US", "生产计划编码_us", "生产计划编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.productionplanline.productionplancode
            new CultureLineSeedItem("entity.productionplanline.productionplancode", "ja-JP", "生产计划编码_jp", "生产计划编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.productionplanline.productionplancode
            new CultureLineSeedItem("entity.productionplanline.productionplancode", "zh-CN", "生产计划编码", "生产计划编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.productionplanline.productionplancode
            new CultureLineSeedItem("entity.productionplanline.productionplancode", "zh-HK", "生产计划编码_hk", "生产计划编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.productionplanline.linenumber
            new CultureLineSeedItem("entity.productionplanline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.productionplanline.linenumber
            new CultureLineSeedItem("entity.productionplanline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.productionplanline.linenumber
            new CultureLineSeedItem("entity.productionplanline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.productionplanline.linenumber
            new CultureLineSeedItem("entity.productionplanline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.productionplanline.salesforecastheaderid
            new CultureLineSeedItem("entity.productionplanline.salesforecastheaderid", "en-US", "来源销售计划ID_us", "来源销售计划ID（MRP 需求追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanline.salesforecastheaderid
            new CultureLineSeedItem("entity.productionplanline.salesforecastheaderid", "ja-JP", "来源销售计划ID_jp", "来源销售计划ID（MRP 需求追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanline.salesforecastheaderid
            new CultureLineSeedItem("entity.productionplanline.salesforecastheaderid", "zh-CN", "来源销售计划ID", "来源销售计划ID（MRP 需求追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanline.salesforecastheaderid
            new CultureLineSeedItem("entity.productionplanline.salesforecastheaderid", "zh-HK", "来源销售计划ID_hk", "来源销售计划ID（MRP 需求追溯，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.productionplanline.salesforecastcode
            new CultureLineSeedItem("entity.productionplanline.salesforecastcode", "en-US", "来源销售计划编码_us", "来源销售计划编码"),
            // entity.productionplanline.salesforecastcode
            new CultureLineSeedItem("entity.productionplanline.salesforecastcode", "ja-JP", "来源销售计划编码_jp", "来源销售计划编码"),
            // entity.productionplanline.salesforecastcode
            new CultureLineSeedItem("entity.productionplanline.salesforecastcode", "zh-CN", "来源销售计划编码", "来源销售计划编码"),
            // entity.productionplanline.salesforecastcode
            new CultureLineSeedItem("entity.productionplanline.salesforecastcode", "zh-HK", "来源销售计划编码_hk", "来源销售计划编码"),

            // entity.productionplanline.salesforecastlinenumber
            new CultureLineSeedItem("entity.productionplanline.salesforecastlinenumber", "en-US", "来源销售计划行号_us", "来源销售计划行号"),
            // entity.productionplanline.salesforecastlinenumber
            new CultureLineSeedItem("entity.productionplanline.salesforecastlinenumber", "ja-JP", "来源销售计划行号_jp", "来源销售计划行号"),
            // entity.productionplanline.salesforecastlinenumber
            new CultureLineSeedItem("entity.productionplanline.salesforecastlinenumber", "zh-CN", "来源销售计划行号", "来源销售计划行号"),
            // entity.productionplanline.salesforecastlinenumber
            new CultureLineSeedItem("entity.productionplanline.salesforecastlinenumber", "zh-HK", "来源销售计划行号_hk", "来源销售计划行号"),

            // entity.productionplanline.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.productionplanline.materialrequirementsplanninglineid", "en-US", "来源MRP明细ID_us", "来源 MRP 明细 ID（MRP 需求追溯，关联 TaktMaterialRequirementsPlanningLine.Id）"),
            // entity.productionplanline.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.productionplanline.materialrequirementsplanninglineid", "ja-JP", "来源MRP明细ID_jp", "来源 MRP 明细 ID（MRP 需求追溯，关联 TaktMaterialRequirementsPlanningLine.Id）"),
            // entity.productionplanline.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.productionplanline.materialrequirementsplanninglineid", "zh-CN", "来源MRP明细ID", "来源 MRP 明细 ID（MRP 需求追溯，关联 TaktMaterialRequirementsPlanningLine.Id）"),
            // entity.productionplanline.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.productionplanline.materialrequirementsplanninglineid", "zh-HK", "来源MRP明细ID_hk", "来源 MRP 明细 ID（MRP 需求追溯，关联 TaktMaterialRequirementsPlanningLine.Id）"),

            // entity.productionplanline.materialcode
            new CultureLineSeedItem("entity.productionplanline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.productionplanline.materialcode
            new CultureLineSeedItem("entity.productionplanline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.productionplanline.materialcode
            new CultureLineSeedItem("entity.productionplanline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.productionplanline.materialcode
            new CultureLineSeedItem("entity.productionplanline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.productionplanline.plannedbatch
            new CultureLineSeedItem("entity.productionplanline.plannedbatch", "en-US", "计划批次_us", "计划批次（来自 MRP 明细；释放计划订单后带入 APS，正式工单写入 ProdBatch）"),
            // entity.productionplanline.plannedbatch
            new CultureLineSeedItem("entity.productionplanline.plannedbatch", "ja-JP", "计划批次_jp", "计划批次（来自 MRP 明细；释放计划订单后带入 APS，正式工单写入 ProdBatch）"),
            // entity.productionplanline.plannedbatch
            new CultureLineSeedItem("entity.productionplanline.plannedbatch", "zh-CN", "计划批次", "计划批次（来自 MRP 明细；释放计划订单后带入 APS，正式工单写入 ProdBatch）"),
            // entity.productionplanline.plannedbatch
            new CultureLineSeedItem("entity.productionplanline.plannedbatch", "zh-HK", "计划批次_hk", "计划批次（来自 MRP 明细；释放计划订单后带入 APS，正式工单写入 ProdBatch）"),

            // entity.productionplanline.materialdescription
            new CultureLineSeedItem("entity.productionplanline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.productionplanline.materialdescription
            new CultureLineSeedItem("entity.productionplanline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.productionplanline.materialdescription
            new CultureLineSeedItem("entity.productionplanline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.productionplanline.materialdescription
            new CultureLineSeedItem("entity.productionplanline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.productionplanline.materialspecification
            new CultureLineSeedItem("entity.productionplanline.materialspecification", "en-US", "物料规格_us", "物料规格（回填：随物料）"),
            // entity.productionplanline.materialspecification
            new CultureLineSeedItem("entity.productionplanline.materialspecification", "ja-JP", "物料规格_jp", "物料规格（回填：随物料）"),
            // entity.productionplanline.materialspecification
            new CultureLineSeedItem("entity.productionplanline.materialspecification", "zh-CN", "物料规格", "物料规格（回填：随物料）"),
            // entity.productionplanline.materialspecification
            new CultureLineSeedItem("entity.productionplanline.materialspecification", "zh-HK", "物料规格_hk", "物料规格（回填：随物料）"),

            // entity.productionplanline.modelcode
            new CultureLineSeedItem("entity.productionplanline.modelcode", "en-US", "机种编码_us", "机种编码（关联 TaktModelDestination.ModelCode，与物料机种主数据对齐）"),
            // entity.productionplanline.modelcode
            new CultureLineSeedItem("entity.productionplanline.modelcode", "ja-JP", "机种编码_jp", "机种编码（关联 TaktModelDestination.ModelCode，与物料机种主数据对齐）"),
            // entity.productionplanline.modelcode
            new CultureLineSeedItem("entity.productionplanline.modelcode", "zh-CN", "机种编码", "机种编码（关联 TaktModelDestination.ModelCode，与物料机种主数据对齐）"),
            // entity.productionplanline.modelcode
            new CultureLineSeedItem("entity.productionplanline.modelcode", "zh-HK", "机种编码_hk", "机种编码（关联 TaktModelDestination.ModelCode，与物料机种主数据对齐）"),

            // entity.productionplanline.modelname
            new CultureLineSeedItem("entity.productionplanline.modelname", "en-US", "机种名称_us", "机种名称（冗余字段，便于查询展示）"),
            // entity.productionplanline.modelname
            new CultureLineSeedItem("entity.productionplanline.modelname", "ja-JP", "机种名称_jp", "机种名称（冗余字段，便于查询展示）"),
            // entity.productionplanline.modelname
            new CultureLineSeedItem("entity.productionplanline.modelname", "zh-CN", "机种名称", "机种名称（冗余字段，便于查询展示）"),
            // entity.productionplanline.modelname
            new CultureLineSeedItem("entity.productionplanline.modelname", "zh-HK", "机种名称_hk", "机种名称（冗余字段，便于查询展示）"),

            // entity.productionplanline.planunit
            new CultureLineSeedItem("entity.productionplanline.planunit", "en-US", "计划单位_us", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.productionplanline.planunit
            new CultureLineSeedItem("entity.productionplanline.planunit", "ja-JP", "计划单位_jp", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.productionplanline.planunit
            new CultureLineSeedItem("entity.productionplanline.planunit", "zh-CN", "计划单位", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.productionplanline.planunit
            new CultureLineSeedItem("entity.productionplanline.planunit", "zh-HK", "计划单位_hk", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.productionplanline.planquantity
            new CultureLineSeedItem("entity.productionplanline.planquantity", "en-US", "计划数量_us", "计划数量（基本单位数量）"),
            // entity.productionplanline.planquantity
            new CultureLineSeedItem("entity.productionplanline.planquantity", "ja-JP", "计划数量_jp", "计划数量（基本单位数量）"),
            // entity.productionplanline.planquantity
            new CultureLineSeedItem("entity.productionplanline.planquantity", "zh-CN", "计划数量", "计划数量（基本单位数量）"),
            // entity.productionplanline.planquantity
            new CultureLineSeedItem("entity.productionplanline.planquantity", "zh-HK", "计划数量_hk", "计划数量（基本单位数量）"),

            // entity.productionplanline.plannedstartdate
            new CultureLineSeedItem("entity.productionplanline.plannedstartdate", "en-US", "计划开工日期_us", "计划开工日期"),
            // entity.productionplanline.plannedstartdate
            new CultureLineSeedItem("entity.productionplanline.plannedstartdate", "ja-JP", "计划开工日期_jp", "计划开工日期"),
            // entity.productionplanline.plannedstartdate
            new CultureLineSeedItem("entity.productionplanline.plannedstartdate", "zh-CN", "计划开工日期", "计划开工日期"),
            // entity.productionplanline.plannedstartdate
            new CultureLineSeedItem("entity.productionplanline.plannedstartdate", "zh-HK", "计划开工日期_hk", "计划开工日期"),

            // entity.productionplanline.plannedenddate
            new CultureLineSeedItem("entity.productionplanline.plannedenddate", "en-US", "计划完工日期_us", "计划完工日期"),
            // entity.productionplanline.plannedenddate
            new CultureLineSeedItem("entity.productionplanline.plannedenddate", "ja-JP", "计划完工日期_jp", "计划完工日期"),
            // entity.productionplanline.plannedenddate
            new CultureLineSeedItem("entity.productionplanline.plannedenddate", "zh-CN", "计划完工日期", "计划完工日期"),
            // entity.productionplanline.plannedenddate
            new CultureLineSeedItem("entity.productionplanline.plannedenddate", "zh-HK", "计划完工日期_hk", "计划完工日期"),

            // entity.productionplanline.convertedquantity
            new CultureLineSeedItem("entity.productionplanline.convertedquantity", "en-US", "已转工单采购数量_us", "已转工单/采购数量（基本单位数量）"),
            // entity.productionplanline.convertedquantity
            new CultureLineSeedItem("entity.productionplanline.convertedquantity", "ja-JP", "已转工单采购数量_jp", "已转工单/采购数量（基本单位数量）"),
            // entity.productionplanline.convertedquantity
            new CultureLineSeedItem("entity.productionplanline.convertedquantity", "zh-CN", "已转工单采购数量", "已转工单/采购数量（基本单位数量）"),
            // entity.productionplanline.convertedquantity
            new CultureLineSeedItem("entity.productionplanline.convertedquantity", "zh-HK", "已转工单采购数量_hk", "已转工单/采购数量（基本单位数量）"),

            // entity.productionplanline.estimatedunitcost
            new CultureLineSeedItem("entity.productionplanline.estimatedunitcost", "en-US", "预计单位成本_us", "预计单位成本"),
            // entity.productionplanline.estimatedunitcost
            new CultureLineSeedItem("entity.productionplanline.estimatedunitcost", "ja-JP", "预计单位成本_jp", "预计单位成本"),
            // entity.productionplanline.estimatedunitcost
            new CultureLineSeedItem("entity.productionplanline.estimatedunitcost", "zh-CN", "预计单位成本", "预计单位成本"),
            // entity.productionplanline.estimatedunitcost
            new CultureLineSeedItem("entity.productionplanline.estimatedunitcost", "zh-HK", "预计单位成本_hk", "预计单位成本"),

            // entity.productionplanline.estimatedamount
            new CultureLineSeedItem("entity.productionplanline.estimatedamount", "en-US", "预计金额_us", "预计金额"),
            // entity.productionplanline.estimatedamount
            new CultureLineSeedItem("entity.productionplanline.estimatedamount", "ja-JP", "预计金额_jp", "预计金额"),
            // entity.productionplanline.estimatedamount
            new CultureLineSeedItem("entity.productionplanline.estimatedamount", "zh-CN", "预计金额", "预计金额"),
            // entity.productionplanline.estimatedamount
            new CultureLineSeedItem("entity.productionplanline.estimatedamount", "zh-HK", "预计金额_hk", "预计金额"),

            // entity.productionplanline.isobsolete
            new CultureLineSeedItem("entity.productionplanline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.productionplanline.isobsolete
            new CultureLineSeedItem("entity.productionplanline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.productionplanline.isobsolete
            new CultureLineSeedItem("entity.productionplanline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.productionplanline.isobsolete
            new CultureLineSeedItem("entity.productionplanline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
