// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktMaterialRequirementsPlanningLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMaterialRequirementsPlanningLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMaterialRequirementsPlanningLine 实体国际化翻译种子（键前缀 entity.materialrequirementsplanningline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMaterialRequirementsPlanningLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMaterialRequirementsPlanningLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 materialrequirementsplanningline 实体翻译...", tenantCode);

        foreach (var item in GetMaterialRequirementsPlanningLineTranslations())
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

        TaktLogger.Information("TaktMaterialRequirementsPlanningLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMaterialRequirementsPlanningLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.materialrequirementsplanningline._self / entity.materialrequirementsplanningline.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMaterialRequirementsPlanningLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.materialrequirementsplanningline._self
            new CultureLineSeedItem("entity.materialrequirementsplanningline._self", "en-US", "Material Requirements Planning Line Information_us", "实体名称"),
            // entity.materialrequirementsplanningline._self
            new CultureLineSeedItem("entity.materialrequirementsplanningline._self", "ja-JP", "物料需求计划 MRP 明细行信息_jp", "实体名称"),
            // entity.materialrequirementsplanningline._self
            new CultureLineSeedItem("entity.materialrequirementsplanningline._self", "zh-CN", "物料需求计划 MRP 明细行信息", "实体名称"),
            // entity.materialrequirementsplanningline._self
            new CultureLineSeedItem("entity.materialrequirementsplanningline._self", "zh-HK", "物料需求计划 MRP 明细行信息_hk", "实体名称"),

            // entity.materialrequirementsplanningline.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialrequirementsplanningheaderid", "en-US", "MRP头表ID_us", "MRP 头表 ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.materialrequirementsplanningline.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialrequirementsplanningheaderid", "ja-JP", "MRP头表ID_jp", "MRP 头表 ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.materialrequirementsplanningline.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialrequirementsplanningheaderid", "zh-CN", "MRP头表ID", "MRP 头表 ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.materialrequirementsplanningline.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialrequirementsplanningheaderid", "zh-HK", "MRP头表ID_hk", "MRP 头表 ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.materialrequirementsplanningline.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialrequirementsplanningcode", "en-US", "MRP编码_us", "MRP 编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.materialrequirementsplanningline.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialrequirementsplanningcode", "ja-JP", "MRP编码_jp", "MRP 编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.materialrequirementsplanningline.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialrequirementsplanningcode", "zh-CN", "MRP编码", "MRP 编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.materialrequirementsplanningline.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialrequirementsplanningcode", "zh-HK", "MRP编码_hk", "MRP 编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.materialrequirementsplanningline.linenumber
            new CultureLineSeedItem("entity.materialrequirementsplanningline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.materialrequirementsplanningline.linenumber
            new CultureLineSeedItem("entity.materialrequirementsplanningline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.materialrequirementsplanningline.linenumber
            new CultureLineSeedItem("entity.materialrequirementsplanningline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.materialrequirementsplanningline.linenumber
            new CultureLineSeedItem("entity.materialrequirementsplanningline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.materialrequirementsplanningline.materialcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.materialrequirementsplanningline.materialcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.materialrequirementsplanningline.materialcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.materialrequirementsplanningline.materialcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.materialrequirementsplanningline.plannedbatch
            new CultureLineSeedItem("entity.materialrequirementsplanningline.plannedbatch", "en-US", "计划批次_us", "计划批次（来自 MPS 行；发布时写入生产计划与计划订单，正式工单写入 ProdBatch）"),
            // entity.materialrequirementsplanningline.plannedbatch
            new CultureLineSeedItem("entity.materialrequirementsplanningline.plannedbatch", "ja-JP", "计划批次_jp", "计划批次（来自 MPS 行；发布时写入生产计划与计划订单，正式工单写入 ProdBatch）"),
            // entity.materialrequirementsplanningline.plannedbatch
            new CultureLineSeedItem("entity.materialrequirementsplanningline.plannedbatch", "zh-CN", "计划批次", "计划批次（来自 MPS 行；发布时写入生产计划与计划订单，正式工单写入 ProdBatch）"),
            // entity.materialrequirementsplanningline.plannedbatch
            new CultureLineSeedItem("entity.materialrequirementsplanningline.plannedbatch", "zh-HK", "计划批次_hk", "计划批次（来自 MPS 行；发布时写入生产计划与计划订单，正式工单写入 ProdBatch）"),

            // entity.materialrequirementsplanningline.materialdescription
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.materialrequirementsplanningline.materialdescription
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.materialrequirementsplanningline.materialdescription
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.materialrequirementsplanningline.materialdescription
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.materialrequirementsplanningline.materialspecification
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialspecification", "en-US", "物料规格_us", "物料规格（回填：随物料）"),
            // entity.materialrequirementsplanningline.materialspecification
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialspecification", "ja-JP", "物料规格_jp", "物料规格（回填：随物料）"),
            // entity.materialrequirementsplanningline.materialspecification
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialspecification", "zh-CN", "物料规格", "物料规格（回填：随物料）"),
            // entity.materialrequirementsplanningline.materialspecification
            new CultureLineSeedItem("entity.materialrequirementsplanningline.materialspecification", "zh-HK", "物料规格_hk", "物料规格（回填：随物料）"),

            // entity.materialrequirementsplanningline.modelcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.modelcode", "en-US", "机种编码_us", "机种编码（关联 TaktModelDestination.ModelCode，可选）"),
            // entity.materialrequirementsplanningline.modelcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.modelcode", "ja-JP", "机种编码_jp", "机种编码（关联 TaktModelDestination.ModelCode，可选）"),
            // entity.materialrequirementsplanningline.modelcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.modelcode", "zh-CN", "机种编码", "机种编码（关联 TaktModelDestination.ModelCode，可选）"),
            // entity.materialrequirementsplanningline.modelcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.modelcode", "zh-HK", "机种编码_hk", "机种编码（关联 TaktModelDestination.ModelCode，可选）"),

            // entity.materialrequirementsplanningline.modelname
            new CultureLineSeedItem("entity.materialrequirementsplanningline.modelname", "en-US", "机种名称_us", "机种名称（冗余）"),
            // entity.materialrequirementsplanningline.modelname
            new CultureLineSeedItem("entity.materialrequirementsplanningline.modelname", "ja-JP", "机种名称_jp", "机种名称（冗余）"),
            // entity.materialrequirementsplanningline.modelname
            new CultureLineSeedItem("entity.materialrequirementsplanningline.modelname", "zh-CN", "机种名称", "机种名称（冗余）"),
            // entity.materialrequirementsplanningline.modelname
            new CultureLineSeedItem("entity.materialrequirementsplanningline.modelname", "zh-HK", "机种名称_hk", "机种名称（冗余）"),

            // entity.materialrequirementsplanningline.parentmaterialcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.parentmaterialcode", "en-US", "父项物料编码_us", "父项物料编码（BOM 展开上级，可选）"),
            // entity.materialrequirementsplanningline.parentmaterialcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.parentmaterialcode", "ja-JP", "父项物料编码_jp", "父项物料编码（BOM 展开上级，可选）"),
            // entity.materialrequirementsplanningline.parentmaterialcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.parentmaterialcode", "zh-CN", "父项物料编码", "父项物料编码（BOM 展开上级，可选）"),
            // entity.materialrequirementsplanningline.parentmaterialcode
            new CultureLineSeedItem("entity.materialrequirementsplanningline.parentmaterialcode", "zh-HK", "父项物料编码_hk", "父项物料编码（BOM 展开上级，可选）"),

            // entity.materialrequirementsplanningline.bomlevel
            new CultureLineSeedItem("entity.materialrequirementsplanningline.bomlevel", "en-US", "BOM层级_us", "BOM 层级（1=顶层成品）"),
            // entity.materialrequirementsplanningline.bomlevel
            new CultureLineSeedItem("entity.materialrequirementsplanningline.bomlevel", "ja-JP", "BOM层级_jp", "BOM 层级（1=顶层成品）"),
            // entity.materialrequirementsplanningline.bomlevel
            new CultureLineSeedItem("entity.materialrequirementsplanningline.bomlevel", "zh-CN", "BOM层级", "BOM 层级（1=顶层成品）"),
            // entity.materialrequirementsplanningline.bomlevel
            new CultureLineSeedItem("entity.materialrequirementsplanningline.bomlevel", "zh-HK", "BOM层级_hk", "BOM 层级（1=顶层成品）"),

            // entity.materialrequirementsplanningline.requirementdate
            new CultureLineSeedItem("entity.materialrequirementsplanningline.requirementdate", "en-US", "需求日期_us", "需求日期"),
            // entity.materialrequirementsplanningline.requirementdate
            new CultureLineSeedItem("entity.materialrequirementsplanningline.requirementdate", "ja-JP", "需求日期_jp", "需求日期"),
            // entity.materialrequirementsplanningline.requirementdate
            new CultureLineSeedItem("entity.materialrequirementsplanningline.requirementdate", "zh-CN", "需求日期", "需求日期"),
            // entity.materialrequirementsplanningline.requirementdate
            new CultureLineSeedItem("entity.materialrequirementsplanningline.requirementdate", "zh-HK", "需求日期_hk", "需求日期"),

            // entity.materialrequirementsplanningline.planunit
            new CultureLineSeedItem("entity.materialrequirementsplanningline.planunit", "en-US", "计划单位_us", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.materialrequirementsplanningline.planunit
            new CultureLineSeedItem("entity.materialrequirementsplanningline.planunit", "ja-JP", "计划单位_jp", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.materialrequirementsplanningline.planunit
            new CultureLineSeedItem("entity.materialrequirementsplanningline.planunit", "zh-CN", "计划单位", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.materialrequirementsplanningline.planunit
            new CultureLineSeedItem("entity.materialrequirementsplanningline.planunit", "zh-HK", "计划单位_hk", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.materialrequirementsplanningline.grossrequirement
            new CultureLineSeedItem("entity.materialrequirementsplanningline.grossrequirement", "en-US", "毛需求数量_us", "毛需求数量（基本单位数量）"),
            // entity.materialrequirementsplanningline.grossrequirement
            new CultureLineSeedItem("entity.materialrequirementsplanningline.grossrequirement", "ja-JP", "毛需求数量_jp", "毛需求数量（基本单位数量）"),
            // entity.materialrequirementsplanningline.grossrequirement
            new CultureLineSeedItem("entity.materialrequirementsplanningline.grossrequirement", "zh-CN", "毛需求数量", "毛需求数量（基本单位数量）"),
            // entity.materialrequirementsplanningline.grossrequirement
            new CultureLineSeedItem("entity.materialrequirementsplanningline.grossrequirement", "zh-HK", "毛需求数量_hk", "毛需求数量（基本单位数量）"),

            // entity.materialrequirementsplanningline.scheduledreceipts
            new CultureLineSeedItem("entity.materialrequirementsplanningline.scheduledreceipts", "en-US", "计划接收数量_us", "计划接收数量（在途/已订未收等，运算快照）"),
            // entity.materialrequirementsplanningline.scheduledreceipts
            new CultureLineSeedItem("entity.materialrequirementsplanningline.scheduledreceipts", "ja-JP", "计划接收数量_jp", "计划接收数量（在途/已订未收等，运算快照）"),
            // entity.materialrequirementsplanningline.scheduledreceipts
            new CultureLineSeedItem("entity.materialrequirementsplanningline.scheduledreceipts", "zh-CN", "计划接收数量", "计划接收数量（在途/已订未收等，运算快照）"),
            // entity.materialrequirementsplanningline.scheduledreceipts
            new CultureLineSeedItem("entity.materialrequirementsplanningline.scheduledreceipts", "zh-HK", "计划接收数量_hk", "计划接收数量（在途/已订未收等，运算快照）"),

            // entity.materialrequirementsplanningline.onhandquantity
            new CultureLineSeedItem("entity.materialrequirementsplanningline.onhandquantity", "en-US", "现有库存数量_us", "现有库存数量（运算快照，来源 TaktMaterialPlant.CurrentStock）"),
            // entity.materialrequirementsplanningline.onhandquantity
            new CultureLineSeedItem("entity.materialrequirementsplanningline.onhandquantity", "ja-JP", "现有库存数量_jp", "现有库存数量（运算快照，来源 TaktMaterialPlant.CurrentStock）"),
            // entity.materialrequirementsplanningline.onhandquantity
            new CultureLineSeedItem("entity.materialrequirementsplanningline.onhandquantity", "zh-CN", "现有库存数量", "现有库存数量（运算快照，来源 TaktMaterialPlant.CurrentStock）"),
            // entity.materialrequirementsplanningline.onhandquantity
            new CultureLineSeedItem("entity.materialrequirementsplanningline.onhandquantity", "zh-HK", "现有库存数量_hk", "现有库存数量（运算快照，来源 TaktMaterialPlant.CurrentStock）"),

            // entity.materialrequirementsplanningline.projectedonhand
            new CultureLineSeedItem("entity.materialrequirementsplanningline.projectedonhand", "en-US", "预计可用库存_us", "预计可用库存（运算后 POH 快照）"),
            // entity.materialrequirementsplanningline.projectedonhand
            new CultureLineSeedItem("entity.materialrequirementsplanningline.projectedonhand", "ja-JP", "预计可用库存_jp", "预计可用库存（运算后 POH 快照）"),
            // entity.materialrequirementsplanningline.projectedonhand
            new CultureLineSeedItem("entity.materialrequirementsplanningline.projectedonhand", "zh-CN", "预计可用库存", "预计可用库存（运算后 POH 快照）"),
            // entity.materialrequirementsplanningline.projectedonhand
            new CultureLineSeedItem("entity.materialrequirementsplanningline.projectedonhand", "zh-HK", "预计可用库存_hk", "预计可用库存（运算后 POH 快照）"),

            // entity.materialrequirementsplanningline.netrequirement
            new CultureLineSeedItem("entity.materialrequirementsplanningline.netrequirement", "en-US", "净需求数量_us", "净需求数量（基本单位数量）"),
            // entity.materialrequirementsplanningline.netrequirement
            new CultureLineSeedItem("entity.materialrequirementsplanningline.netrequirement", "ja-JP", "净需求数量_jp", "净需求数量（基本单位数量）"),
            // entity.materialrequirementsplanningline.netrequirement
            new CultureLineSeedItem("entity.materialrequirementsplanningline.netrequirement", "zh-CN", "净需求数量", "净需求数量（基本单位数量）"),
            // entity.materialrequirementsplanningline.netrequirement
            new CultureLineSeedItem("entity.materialrequirementsplanningline.netrequirement", "zh-HK", "净需求数量_hk", "净需求数量（基本单位数量）"),

            // entity.materialrequirementsplanningline.procurementtype
            new CultureLineSeedItem("entity.materialrequirementsplanningline.procurementtype", "en-US", "供应类型_us", "供应类型（字典 logistics_procurement_type；0=自制，1=外购，2=委外）"),
            // entity.materialrequirementsplanningline.procurementtype
            new CultureLineSeedItem("entity.materialrequirementsplanningline.procurementtype", "ja-JP", "供应类型_jp", "供应类型（字典 logistics_procurement_type；0=自制，1=外购，2=委外）"),
            // entity.materialrequirementsplanningline.procurementtype
            new CultureLineSeedItem("entity.materialrequirementsplanningline.procurementtype", "zh-CN", "供应类型", "供应类型（字典 logistics_procurement_type；0=自制，1=外购，2=委外）"),
            // entity.materialrequirementsplanningline.procurementtype
            new CultureLineSeedItem("entity.materialrequirementsplanningline.procurementtype", "zh-HK", "供应类型_hk", "供应类型（字典 logistics_procurement_type；0=自制，1=外购，2=委外）"),

            // entity.materialrequirementsplanningline.isobsolete
            new CultureLineSeedItem("entity.materialrequirementsplanningline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是）"),
            // entity.materialrequirementsplanningline.isobsolete
            new CultureLineSeedItem("entity.materialrequirementsplanningline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是）"),
            // entity.materialrequirementsplanningline.isobsolete
            new CultureLineSeedItem("entity.materialrequirementsplanningline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是）"),
            // entity.materialrequirementsplanningline.isobsolete
            new CultureLineSeedItem("entity.materialrequirementsplanningline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是）"),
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
