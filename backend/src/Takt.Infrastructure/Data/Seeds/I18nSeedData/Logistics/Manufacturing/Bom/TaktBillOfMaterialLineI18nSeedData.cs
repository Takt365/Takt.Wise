// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom
// 文件名称：TaktBillOfMaterialLineI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：BillOfMaterialLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom;

/// <summary>
/// TaktBillOfMaterialLine 实体国际化翻译种子（键前缀 entity.billofmaterialline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktBillOfMaterialLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktBillOfMaterialLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 billofmaterialline 实体翻译...", tenantCode);

        foreach (var item in GetBillOfMaterialLineTranslations())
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

        TaktLogger.Information("TaktBillOfMaterialLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktBillOfMaterialLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.billofmaterialline._self / entity.billofmaterialline.{{field}}；ResourceGroup=Bom；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetBillOfMaterialLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.billofmaterialline._self
            new CultureLineSeedItem("entity.billofmaterialline._self", "en-US", "Bill Of Material Line Information_us", "实体名称"),
            // entity.billofmaterialline._self
            new CultureLineSeedItem("entity.billofmaterialline._self", "ja-JP", "Takt物料清单明细信息_jp", "实体名称"),
            // entity.billofmaterialline._self
            new CultureLineSeedItem("entity.billofmaterialline._self", "zh-CN", "Takt物料清单明细信息", "实体名称"),
            // entity.billofmaterialline._self
            new CultureLineSeedItem("entity.billofmaterialline._self", "zh-HK", "Takt物料清单明细信息_hk", "实体名称"),

            // entity.billofmaterialline.billofmaterialheaderid
            new CultureLineSeedItem("entity.billofmaterialline.billofmaterialheaderid", "en-US", "物料清单ID_us", "物料清单ID（关联BOM头，序列化为string以避免Javascript精度问题）"),
            // entity.billofmaterialline.billofmaterialheaderid
            new CultureLineSeedItem("entity.billofmaterialline.billofmaterialheaderid", "ja-JP", "物料清单ID_jp", "物料清单ID（关联BOM头，序列化为string以避免Javascript精度问题）"),
            // entity.billofmaterialline.billofmaterialheaderid
            new CultureLineSeedItem("entity.billofmaterialline.billofmaterialheaderid", "zh-CN", "物料清单ID", "物料清单ID（关联BOM头，序列化为string以避免Javascript精度问题）"),
            // entity.billofmaterialline.billofmaterialheaderid
            new CultureLineSeedItem("entity.billofmaterialline.billofmaterialheaderid", "zh-HK", "物料清单ID_hk", "物料清单ID（关联BOM头，序列化为string以避免Javascript精度问题）"),

            // entity.billofmaterialline.bomcode
            new CultureLineSeedItem("entity.billofmaterialline.bomcode", "en-US", "BOM编码_us", "BOM编码（冗余，便于查询）"),
            // entity.billofmaterialline.bomcode
            new CultureLineSeedItem("entity.billofmaterialline.bomcode", "ja-JP", "BOM编码_jp", "BOM编码（冗余，便于查询）"),
            // entity.billofmaterialline.bomcode
            new CultureLineSeedItem("entity.billofmaterialline.bomcode", "zh-CN", "BOM编码", "BOM编码（冗余，便于查询）"),
            // entity.billofmaterialline.bomcode
            new CultureLineSeedItem("entity.billofmaterialline.bomcode", "zh-HK", "BOM编码_hk", "BOM编码（冗余，便于查询）"),

            // entity.billofmaterialline.linenumber
            new CultureLineSeedItem("entity.billofmaterialline.linenumber", "en-US", "行号_us", "行号（项号，步长10：10/20/30…）"),
            // entity.billofmaterialline.linenumber
            new CultureLineSeedItem("entity.billofmaterialline.linenumber", "ja-JP", "行号_jp", "行号（项号，步长10：10/20/30…）"),
            // entity.billofmaterialline.linenumber
            new CultureLineSeedItem("entity.billofmaterialline.linenumber", "zh-CN", "行号", "行号（项号，步长10：10/20/30…）"),
            // entity.billofmaterialline.linenumber
            new CultureLineSeedItem("entity.billofmaterialline.linenumber", "zh-HK", "行号_hk", "行号（项号，步长10：10/20/30…）"),

            // entity.billofmaterialline.materialcode
            new CultureLineSeedItem("entity.billofmaterialline.materialcode", "en-US", "子项物料编码_us", "子项物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.billofmaterialline.materialcode
            new CultureLineSeedItem("entity.billofmaterialline.materialcode", "ja-JP", "子项物料编码_jp", "子项物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.billofmaterialline.materialcode
            new CultureLineSeedItem("entity.billofmaterialline.materialcode", "zh-CN", "子项物料编码", "子项物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.billofmaterialline.materialcode
            new CultureLineSeedItem("entity.billofmaterialline.materialcode", "zh-HK", "子项物料编码_hk", "子项物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.billofmaterialline.materialdescription
            new CultureLineSeedItem("entity.billofmaterialline.materialdescription", "en-US", "子项物料描述_us", "子项物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.billofmaterialline.materialdescription
            new CultureLineSeedItem("entity.billofmaterialline.materialdescription", "ja-JP", "子项物料描述_jp", "子项物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.billofmaterialline.materialdescription
            new CultureLineSeedItem("entity.billofmaterialline.materialdescription", "zh-CN", "子项物料描述", "子项物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.billofmaterialline.materialdescription
            new CultureLineSeedItem("entity.billofmaterialline.materialdescription", "zh-HK", "子项物料描述_hk", "子项物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.billofmaterialline.usagequantity
            new CultureLineSeedItem("entity.billofmaterialline.usagequantity", "en-US", "用量_us", "用量（quantity）"),
            // entity.billofmaterialline.usagequantity
            new CultureLineSeedItem("entity.billofmaterialline.usagequantity", "ja-JP", "用量_jp", "用量（quantity）"),
            // entity.billofmaterialline.usagequantity
            new CultureLineSeedItem("entity.billofmaterialline.usagequantity", "zh-CN", "用量", "用量（quantity）"),
            // entity.billofmaterialline.usagequantity
            new CultureLineSeedItem("entity.billofmaterialline.usagequantity", "zh-HK", "用量_hk", "用量（quantity）"),

            // entity.billofmaterialline.materialunit
            new CultureLineSeedItem("entity.billofmaterialline.materialunit", "en-US", "单位_us", "单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.billofmaterialline.materialunit
            new CultureLineSeedItem("entity.billofmaterialline.materialunit", "ja-JP", "单位_jp", "单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.billofmaterialline.materialunit
            new CultureLineSeedItem("entity.billofmaterialline.materialunit", "zh-CN", "单位", "单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.billofmaterialline.materialunit
            new CultureLineSeedItem("entity.billofmaterialline.materialunit", "zh-HK", "单位_hk", "单位（字典 logistics_materials_unit_of_measure_code）"),

            // entity.billofmaterialline.scraprate
            new CultureLineSeedItem("entity.billofmaterialline.scraprate", "en-US", "损耗率_us", "损耗率（0-100，scrap_rate）"),
            // entity.billofmaterialline.scraprate
            new CultureLineSeedItem("entity.billofmaterialline.scraprate", "ja-JP", "损耗率_jp", "损耗率（0-100，scrap_rate）"),
            // entity.billofmaterialline.scraprate
            new CultureLineSeedItem("entity.billofmaterialline.scraprate", "zh-CN", "损耗率", "损耗率（0-100，scrap_rate）"),
            // entity.billofmaterialline.scraprate
            new CultureLineSeedItem("entity.billofmaterialline.scraprate", "zh-HK", "损耗率_hk", "损耗率（0-100，scrap_rate）"),

            // entity.billofmaterialline.actualusagequantity
            new CultureLineSeedItem("entity.billofmaterialline.actualusagequantity", "en-US", "实际用量_us", "实际用量（用量 × (1 + 损耗率/100)）"),
            // entity.billofmaterialline.actualusagequantity
            new CultureLineSeedItem("entity.billofmaterialline.actualusagequantity", "ja-JP", "实际用量_jp", "实际用量（用量 × (1 + 损耗率/100)）"),
            // entity.billofmaterialline.actualusagequantity
            new CultureLineSeedItem("entity.billofmaterialline.actualusagequantity", "zh-CN", "实际用量", "实际用量（用量 × (1 + 损耗率/100)）"),
            // entity.billofmaterialline.actualusagequantity
            new CultureLineSeedItem("entity.billofmaterialline.actualusagequantity", "zh-HK", "实际用量_hk", "实际用量（用量 × (1 + 损耗率/100)）"),

            // entity.billofmaterialline.operationseq
            new CultureLineSeedItem("entity.billofmaterialline.operationseq", "en-US", "工序号_us", "工序号（operation_seq）"),
            // entity.billofmaterialline.operationseq
            new CultureLineSeedItem("entity.billofmaterialline.operationseq", "ja-JP", "工序号_jp", "工序号（operation_seq）"),
            // entity.billofmaterialline.operationseq
            new CultureLineSeedItem("entity.billofmaterialline.operationseq", "zh-CN", "工序号", "工序号（operation_seq）"),
            // entity.billofmaterialline.operationseq
            new CultureLineSeedItem("entity.billofmaterialline.operationseq", "zh-HK", "工序号_hk", "工序号（operation_seq）"),

            // entity.billofmaterialline.workcenter
            new CultureLineSeedItem("entity.billofmaterialline.workcenter", "en-US", "工作中心_us", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.billofmaterialline.workcenter
            new CultureLineSeedItem("entity.billofmaterialline.workcenter", "ja-JP", "工作中心_jp", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.billofmaterialline.workcenter
            new CultureLineSeedItem("entity.billofmaterialline.workcenter", "zh-CN", "工作中心", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.billofmaterialline.workcenter
            new CultureLineSeedItem("entity.billofmaterialline.workcenter", "zh-HK", "工作中心_hk", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),

            // entity.billofmaterialline.position
            new CultureLineSeedItem("entity.billofmaterialline.position", "en-US", "位号_us", "位号（position，PCB位号等）"),
            // entity.billofmaterialline.position
            new CultureLineSeedItem("entity.billofmaterialline.position", "ja-JP", "位号_jp", "位号（position，PCB位号等）"),
            // entity.billofmaterialline.position
            new CultureLineSeedItem("entity.billofmaterialline.position", "zh-CN", "位号", "位号（position，PCB位号等）"),
            // entity.billofmaterialline.position
            new CultureLineSeedItem("entity.billofmaterialline.position", "zh-HK", "位号_hk", "位号（position，PCB位号等）"),

            // entity.billofmaterialline.substitutegroup
            new CultureLineSeedItem("entity.billofmaterialline.substitutegroup", "en-US", "替代组号_us", "替代组号（substitute_group）"),
            // entity.billofmaterialline.substitutegroup
            new CultureLineSeedItem("entity.billofmaterialline.substitutegroup", "ja-JP", "替代组号_jp", "替代组号（substitute_group）"),
            // entity.billofmaterialline.substitutegroup
            new CultureLineSeedItem("entity.billofmaterialline.substitutegroup", "zh-CN", "替代组号", "替代组号（substitute_group）"),
            // entity.billofmaterialline.substitutegroup
            new CultureLineSeedItem("entity.billofmaterialline.substitutegroup", "zh-HK", "替代组号_hk", "替代组号（substitute_group）"),

            // entity.billofmaterialline.substitutepriority
            new CultureLineSeedItem("entity.billofmaterialline.substitutepriority", "en-US", "替代优先级_us", "替代优先级（组内越小越优先）"),
            // entity.billofmaterialline.substitutepriority
            new CultureLineSeedItem("entity.billofmaterialline.substitutepriority", "ja-JP", "替代优先级_jp", "替代优先级（组内越小越优先）"),
            // entity.billofmaterialline.substitutepriority
            new CultureLineSeedItem("entity.billofmaterialline.substitutepriority", "zh-CN", "替代优先级", "替代优先级（组内越小越优先）"),
            // entity.billofmaterialline.substitutepriority
            new CultureLineSeedItem("entity.billofmaterialline.substitutepriority", "zh-HK", "替代优先级_hk", "替代优先级（组内越小越优先）"),

            // entity.billofmaterialline.isoptional
            new CultureLineSeedItem("entity.billofmaterialline.isoptional", "en-US", "是否可选件_us", "是否可选件（字典 sys_yes_no；0=否，1=是）"),
            // entity.billofmaterialline.isoptional
            new CultureLineSeedItem("entity.billofmaterialline.isoptional", "ja-JP", "是否可选件_jp", "是否可选件（字典 sys_yes_no；0=否，1=是）"),
            // entity.billofmaterialline.isoptional
            new CultureLineSeedItem("entity.billofmaterialline.isoptional", "zh-CN", "是否可选件", "是否可选件（字典 sys_yes_no；0=否，1=是）"),
            // entity.billofmaterialline.isoptional
            new CultureLineSeedItem("entity.billofmaterialline.isoptional", "zh-HK", "是否可选件_hk", "是否可选件（字典 sys_yes_no；0=否，1=是）"),

            // entity.billofmaterialline.isphantom
            new CultureLineSeedItem("entity.billofmaterialline.isphantom", "en-US", "是否虚拟件_us", "是否虚拟件（字典 sys_yes_no；0=否，1=是）"),
            // entity.billofmaterialline.isphantom
            new CultureLineSeedItem("entity.billofmaterialline.isphantom", "ja-JP", "是否虚拟件_jp", "是否虚拟件（字典 sys_yes_no；0=否，1=是）"),
            // entity.billofmaterialline.isphantom
            new CultureLineSeedItem("entity.billofmaterialline.isphantom", "zh-CN", "是否虚拟件", "是否虚拟件（字典 sys_yes_no；0=否，1=是）"),
            // entity.billofmaterialline.isphantom
            new CultureLineSeedItem("entity.billofmaterialline.isphantom", "zh-HK", "是否虚拟件_hk", "是否虚拟件（字典 sys_yes_no；0=否，1=是）"),

            // entity.billofmaterialline.isobsolete
            new CultureLineSeedItem("entity.billofmaterialline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.billofmaterialline.isobsolete
            new CultureLineSeedItem("entity.billofmaterialline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.billofmaterialline.isobsolete
            new CultureLineSeedItem("entity.billofmaterialline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.billofmaterialline.isobsolete
            new CultureLineSeedItem("entity.billofmaterialline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.billofmaterialline.bom
            new CultureLineSeedItem("entity.billofmaterialline.bom", "en-US", "物料清单_us", "物料清单（BOM头）"),
            // entity.billofmaterialline.bom
            new CultureLineSeedItem("entity.billofmaterialline.bom", "ja-JP", "物料清单_jp", "物料清单（BOM头）"),
            // entity.billofmaterialline.bom
            new CultureLineSeedItem("entity.billofmaterialline.bom", "zh-CN", "物料清单", "物料清单（BOM头）"),
            // entity.billofmaterialline.bom
            new CultureLineSeedItem("entity.billofmaterialline.bom", "zh-HK", "物料清单_hk", "物料清单（BOM头）"),

            // entity.billofmaterialline.substitutes
            new CultureLineSeedItem("entity.billofmaterialline.substitutes", "en-US", "替代料明细_us", "替代料明细（一行主件可维护多条替代物料）"),
            // entity.billofmaterialline.substitutes
            new CultureLineSeedItem("entity.billofmaterialline.substitutes", "ja-JP", "替代料明细_jp", "替代料明细（一行主件可维护多条替代物料）"),
            // entity.billofmaterialline.substitutes
            new CultureLineSeedItem("entity.billofmaterialline.substitutes", "zh-CN", "替代料明细", "替代料明细（一行主件可维护多条替代物料）"),
            // entity.billofmaterialline.substitutes
            new CultureLineSeedItem("entity.billofmaterialline.substitutes", "zh-HK", "替代料明细_hk", "替代料明细（一行主件可维护多条替代物料）"),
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
        cultureLine.ResourceGroup = "Bom";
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
