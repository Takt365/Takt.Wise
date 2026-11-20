// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom
// 文件名称：TaktBillOfMaterialHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：BillOfMaterialHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktBillOfMaterialHeader 实体国际化翻译种子（键前缀 entity.billofmaterialheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktBillOfMaterialHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktBillOfMaterialHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 billofmaterialheader 实体翻译...", tenantCode);

        foreach (var item in GetBillOfMaterialHeaderTranslations())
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

        TaktLogger.Information("TaktBillOfMaterialHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktBillOfMaterialHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.billofmaterialheader._self / entity.billofmaterialheader.{{field}}；ResourceGroup=Bom；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetBillOfMaterialHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.billofmaterialheader._self
            new CultureLineSeedItem("entity.billofmaterialheader._self", "en-US", "Bill Of Material Header Information_us", "实体名称"),
            // entity.billofmaterialheader._self
            new CultureLineSeedItem("entity.billofmaterialheader._self", "ja-JP", "Takt物料清单信息_jp", "实体名称"),
            // entity.billofmaterialheader._self
            new CultureLineSeedItem("entity.billofmaterialheader._self", "zh-CN", "Takt物料清单信息", "实体名称"),
            // entity.billofmaterialheader._self
            new CultureLineSeedItem("entity.billofmaterialheader._self", "zh-HK", "Takt物料清单信息_hk", "实体名称"),

            // entity.billofmaterialheader.bomcode
            new CultureLineSeedItem("entity.billofmaterialheader.bomcode", "en-US", "BOM编码_us", "BOM编码（业务单据号，便于检索，非唯一键）"),
            // entity.billofmaterialheader.bomcode
            new CultureLineSeedItem("entity.billofmaterialheader.bomcode", "ja-JP", "BOM编码_jp", "BOM编码（业务单据号，便于检索，非唯一键）"),
            // entity.billofmaterialheader.bomcode
            new CultureLineSeedItem("entity.billofmaterialheader.bomcode", "zh-CN", "BOM编码", "BOM编码（业务单据号，便于检索，非唯一键）"),
            // entity.billofmaterialheader.bomcode
            new CultureLineSeedItem("entity.billofmaterialheader.bomcode", "zh-HK", "BOM编码_hk", "BOM编码（业务单据号，便于检索，非唯一键）"),

            // entity.billofmaterialheader.bomname
            new CultureLineSeedItem("entity.billofmaterialheader.bomname", "en-US", "BOM名称_us", "BOM名称"),
            // entity.billofmaterialheader.bomname
            new CultureLineSeedItem("entity.billofmaterialheader.bomname", "ja-JP", "BOM名称_jp", "BOM名称"),
            // entity.billofmaterialheader.bomname
            new CultureLineSeedItem("entity.billofmaterialheader.bomname", "zh-CN", "BOM名称", "BOM名称"),
            // entity.billofmaterialheader.bomname
            new CultureLineSeedItem("entity.billofmaterialheader.bomname", "zh-HK", "BOM名称_hk", "BOM名称"),

            // entity.billofmaterialheader.parentmaterialcode
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialcode", "en-US", "父物料编码_us", "父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.billofmaterialheader.parentmaterialcode
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialcode", "ja-JP", "父物料编码_jp", "父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.billofmaterialheader.parentmaterialcode
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialcode", "zh-CN", "父物料编码", "父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.billofmaterialheader.parentmaterialcode
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialcode", "zh-HK", "父物料编码_hk", "父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.billofmaterialheader.parentmaterialdescription
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialdescription", "en-US", "父物料描述_us", "父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.billofmaterialheader.parentmaterialdescription
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialdescription", "ja-JP", "父物料描述_jp", "父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.billofmaterialheader.parentmaterialdescription
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialdescription", "zh-CN", "父物料描述", "父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.billofmaterialheader.parentmaterialdescription
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialdescription", "zh-HK", "父物料描述_hk", "父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.billofmaterialheader.bomversion
            new CultureLineSeedItem("entity.billofmaterialheader.bomversion", "en-US", "BOM版本号_us", "BOM版本号"),
            // entity.billofmaterialheader.bomversion
            new CultureLineSeedItem("entity.billofmaterialheader.bomversion", "ja-JP", "BOM版本号_jp", "BOM版本号"),
            // entity.billofmaterialheader.bomversion
            new CultureLineSeedItem("entity.billofmaterialheader.bomversion", "zh-CN", "BOM版本号", "BOM版本号"),
            // entity.billofmaterialheader.bomversion
            new CultureLineSeedItem("entity.billofmaterialheader.bomversion", "zh-HK", "BOM版本号_hk", "BOM版本号"),

            // entity.billofmaterialheader.bomtype
            new CultureLineSeedItem("entity.billofmaterialheader.bomtype", "en-US", "BOM类型_us", "BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）"),
            // entity.billofmaterialheader.bomtype
            new CultureLineSeedItem("entity.billofmaterialheader.bomtype", "ja-JP", "BOM类型_jp", "BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）"),
            // entity.billofmaterialheader.bomtype
            new CultureLineSeedItem("entity.billofmaterialheader.bomtype", "zh-CN", "BOM类型", "BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）"),
            // entity.billofmaterialheader.bomtype
            new CultureLineSeedItem("entity.billofmaterialheader.bomtype", "zh-HK", "BOM类型_hk", "BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）"),

            // entity.billofmaterialheader.alternativebomnumber
            new CultureLineSeedItem("entity.billofmaterialheader.alternativebomnumber", "en-US", "备选BOM编码_us", "备选BOM编码（对应，如01/02）"),
            // entity.billofmaterialheader.alternativebomnumber
            new CultureLineSeedItem("entity.billofmaterialheader.alternativebomnumber", "ja-JP", "备选BOM编码_jp", "备选BOM编码（对应，如01/02）"),
            // entity.billofmaterialheader.alternativebomnumber
            new CultureLineSeedItem("entity.billofmaterialheader.alternativebomnumber", "zh-CN", "备选BOM编码", "备选BOM编码（对应，如01/02）"),
            // entity.billofmaterialheader.alternativebomnumber
            new CultureLineSeedItem("entity.billofmaterialheader.alternativebomnumber", "zh-HK", "备选BOM编码_hk", "备选BOM编码（对应，如01/02）"),

            // entity.billofmaterialheader.effectivedate
            new CultureLineSeedItem("entity.billofmaterialheader.effectivedate", "en-US", "生效日期_us", "生效日期"),
            // entity.billofmaterialheader.effectivedate
            new CultureLineSeedItem("entity.billofmaterialheader.effectivedate", "ja-JP", "生效日期_jp", "生效日期"),
            // entity.billofmaterialheader.effectivedate
            new CultureLineSeedItem("entity.billofmaterialheader.effectivedate", "zh-CN", "生效日期", "生效日期"),
            // entity.billofmaterialheader.effectivedate
            new CultureLineSeedItem("entity.billofmaterialheader.effectivedate", "zh-HK", "生效日期_hk", "生效日期"),

            // entity.billofmaterialheader.expirydate
            new CultureLineSeedItem("entity.billofmaterialheader.expirydate", "en-US", "失效日期_us", "失效日期（为空表示永久有效）"),
            // entity.billofmaterialheader.expirydate
            new CultureLineSeedItem("entity.billofmaterialheader.expirydate", "ja-JP", "失效日期_jp", "失效日期（为空表示永久有效）"),
            // entity.billofmaterialheader.expirydate
            new CultureLineSeedItem("entity.billofmaterialheader.expirydate", "zh-CN", "失效日期", "失效日期（为空表示永久有效）"),
            // entity.billofmaterialheader.expirydate
            new CultureLineSeedItem("entity.billofmaterialheader.expirydate", "zh-HK", "失效日期_hk", "失效日期（为空表示永久有效）"),

            // entity.billofmaterialheader.parentmaterialunit
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialunit", "en-US", "父物料单位_us", "父物料单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.billofmaterialheader.parentmaterialunit
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialunit", "ja-JP", "父物料单位_jp", "父物料单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.billofmaterialheader.parentmaterialunit
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialunit", "zh-CN", "父物料单位", "父物料单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.billofmaterialheader.parentmaterialunit
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialunit", "zh-HK", "父物料单位_hk", "父物料单位（字典 logistics_materials_unit_of_measure_code）"),

            // entity.billofmaterialheader.parentmaterialquantity
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialquantity", "en-US", "基本数量_us", "基本数量（BOM基数，对应）"),
            // entity.billofmaterialheader.parentmaterialquantity
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialquantity", "ja-JP", "基本数量_jp", "基本数量（BOM基数，对应）"),
            // entity.billofmaterialheader.parentmaterialquantity
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialquantity", "zh-CN", "基本数量", "基本数量（BOM基数，对应）"),
            // entity.billofmaterialheader.parentmaterialquantity
            new CultureLineSeedItem("entity.billofmaterialheader.parentmaterialquantity", "zh-HK", "基本数量_hk", "基本数量（BOM基数，对应）"),

            // entity.billofmaterialheader.bomdescription
            new CultureLineSeedItem("entity.billofmaterialheader.bomdescription", "en-US", "BOM描述_us", "BOM描述"),
            // entity.billofmaterialheader.bomdescription
            new CultureLineSeedItem("entity.billofmaterialheader.bomdescription", "ja-JP", "BOM描述_jp", "BOM描述"),
            // entity.billofmaterialheader.bomdescription
            new CultureLineSeedItem("entity.billofmaterialheader.bomdescription", "zh-CN", "BOM描述", "BOM描述"),
            // entity.billofmaterialheader.bomdescription
            new CultureLineSeedItem("entity.billofmaterialheader.bomdescription", "zh-HK", "BOM描述_hk", "BOM描述"),

            // entity.billofmaterialheader.bomgroupcode
            new CultureLineSeedItem("entity.billofmaterialheader.bomgroupcode", "en-US", "BOM组编码_us", "BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）"),
            // entity.billofmaterialheader.bomgroupcode
            new CultureLineSeedItem("entity.billofmaterialheader.bomgroupcode", "ja-JP", "BOM组编码_jp", "BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）"),
            // entity.billofmaterialheader.bomgroupcode
            new CultureLineSeedItem("entity.billofmaterialheader.bomgroupcode", "zh-CN", "BOM组编码", "BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）"),
            // entity.billofmaterialheader.bomgroupcode
            new CultureLineSeedItem("entity.billofmaterialheader.bomgroupcode", "zh-HK", "BOM组编码_hk", "BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）"),

            // entity.billofmaterialheader.bomgroupname
            new CultureLineSeedItem("entity.billofmaterialheader.bomgroupname", "en-US", "BOM组名称_us", "BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）"),
            // entity.billofmaterialheader.bomgroupname
            new CultureLineSeedItem("entity.billofmaterialheader.bomgroupname", "ja-JP", "BOM组名称_jp", "BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）"),
            // entity.billofmaterialheader.bomgroupname
            new CultureLineSeedItem("entity.billofmaterialheader.bomgroupname", "zh-CN", "BOM组名称", "BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）"),
            // entity.billofmaterialheader.bomgroupname
            new CultureLineSeedItem("entity.billofmaterialheader.bomgroupname", "zh-HK", "BOM组名称_hk", "BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）"),

            // entity.billofmaterialheader.sortorder
            new CultureLineSeedItem("entity.billofmaterialheader.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.billofmaterialheader.sortorder
            new CultureLineSeedItem("entity.billofmaterialheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.billofmaterialheader.sortorder
            new CultureLineSeedItem("entity.billofmaterialheader.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.billofmaterialheader.sortorder
            new CultureLineSeedItem("entity.billofmaterialheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.billofmaterialheader.bomstatus
            new CultureLineSeedItem("entity.billofmaterialheader.bomstatus", "en-US", "BOM状态_us", "BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）"),
            // entity.billofmaterialheader.bomstatus
            new CultureLineSeedItem("entity.billofmaterialheader.bomstatus", "ja-JP", "BOM状态_jp", "BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）"),
            // entity.billofmaterialheader.bomstatus
            new CultureLineSeedItem("entity.billofmaterialheader.bomstatus", "zh-CN", "BOM状态", "BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）"),
            // entity.billofmaterialheader.bomstatus
            new CultureLineSeedItem("entity.billofmaterialheader.bomstatus", "zh-HK", "BOM状态_hk", "BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）"),

            // entity.billofmaterialheader.lines
            new CultureLineSeedItem("entity.billofmaterialheader.lines", "en-US", "BOM组成件明细_us", "BOM组成件明细（扁平单层；多层通过子件物料关联其BOM头递归展开）"),
            // entity.billofmaterialheader.lines
            new CultureLineSeedItem("entity.billofmaterialheader.lines", "ja-JP", "BOM组成件明细_jp", "BOM组成件明细（扁平单层；多层通过子件物料关联其BOM头递归展开）"),
            // entity.billofmaterialheader.lines
            new CultureLineSeedItem("entity.billofmaterialheader.lines", "zh-CN", "BOM组成件明细", "BOM组成件明细（扁平单层；多层通过子件物料关联其BOM头递归展开）"),
            // entity.billofmaterialheader.lines
            new CultureLineSeedItem("entity.billofmaterialheader.lines", "zh-HK", "BOM组成件明细_hk", "BOM组成件明细（扁平单层；多层通过子件物料关联其BOM头递归展开）"),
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
