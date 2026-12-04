// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom
// 文件名称：TaktBillOfMaterialLineSubstituteI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktBillOfMaterialLineSubstitute 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktBillOfMaterialLineSubstitute 实体国际化翻译种子（键前缀 entity.billofmateriallinesubstitute.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktBillOfMaterialLineSubstituteI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktBillOfMaterialLineSubstitute 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 billofmateriallinesubstitute 实体翻译...", tenantCode);

        foreach (var item in GetBillOfMaterialLineSubstituteTranslations())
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

        TaktLogger.Information("TaktBillOfMaterialLineSubstitute 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktBillOfMaterialLineSubstitute 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.billofmateriallinesubstitute._self / entity.billofmateriallinesubstitute.{{field}}；ResourceGroup=Bom；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetBillOfMaterialLineSubstituteTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.billofmateriallinesubstitute._self
            new CultureLineSeedItem("entity.billofmateriallinesubstitute._self", "en-US", "Bill Of Material Line Substitute Information_us", "实体名称"),
            // entity.billofmateriallinesubstitute._self
            new CultureLineSeedItem("entity.billofmateriallinesubstitute._self", "ja-JP", "BOM替代料信息_jp", "实体名称"),
            // entity.billofmateriallinesubstitute._self
            new CultureLineSeedItem("entity.billofmateriallinesubstitute._self", "zh-CN", "BOM替代料信息", "实体名称"),
            // entity.billofmateriallinesubstitute._self
            new CultureLineSeedItem("entity.billofmateriallinesubstitute._self", "zh-HK", "BOM替代料信息_hk", "实体名称"),

            // entity.billofmateriallinesubstitute.billofmateriallineid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmateriallineid", "en-US", "物料清单明细ID_us", "物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.billofmateriallinesubstitute.billofmateriallineid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmateriallineid", "ja-JP", "物料清单明细ID_jp", "物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.billofmateriallinesubstitute.billofmateriallineid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmateriallineid", "zh-CN", "物料清单明细ID", "物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.billofmateriallinesubstitute.billofmateriallineid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmateriallineid", "zh-HK", "物料清单明细ID_hk", "物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）"),

            // entity.billofmateriallinesubstitute.billofmaterialheaderid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmaterialheaderid", "en-US", "物料清单ID_us", "物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）"),
            // entity.billofmateriallinesubstitute.billofmaterialheaderid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmaterialheaderid", "ja-JP", "物料清单ID_jp", "物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）"),
            // entity.billofmateriallinesubstitute.billofmaterialheaderid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmaterialheaderid", "zh-CN", "物料清单ID", "物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）"),
            // entity.billofmateriallinesubstitute.billofmaterialheaderid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmaterialheaderid", "zh-HK", "物料清单ID_hk", "物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）"),

            // entity.billofmateriallinesubstitute.bomcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.bomcode", "en-US", "BOM编码_us", "BOM编码（冗余，便于查询）"),
            // entity.billofmateriallinesubstitute.bomcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.bomcode", "ja-JP", "BOM编码_jp", "BOM编码（冗余，便于查询）"),
            // entity.billofmateriallinesubstitute.bomcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.bomcode", "zh-CN", "BOM编码", "BOM编码（冗余，便于查询）"),
            // entity.billofmateriallinesubstitute.bomcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.bomcode", "zh-HK", "BOM编码_hk", "BOM编码（冗余，便于查询）"),

            // entity.billofmateriallinesubstitute.primarymaterialcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.primarymaterialcode", "en-US", "主件物料编码_us", "主件物料编码（冗余，对应明细行子项物料编码）"),
            // entity.billofmateriallinesubstitute.primarymaterialcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.primarymaterialcode", "ja-JP", "主件物料编码_jp", "主件物料编码（冗余，对应明细行子项物料编码）"),
            // entity.billofmateriallinesubstitute.primarymaterialcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.primarymaterialcode", "zh-CN", "主件物料编码", "主件物料编码（冗余，对应明细行子项物料编码）"),
            // entity.billofmateriallinesubstitute.primarymaterialcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.primarymaterialcode", "zh-HK", "主件物料编码_hk", "主件物料编码（冗余，对应明细行子项物料编码）"),

            // entity.billofmateriallinesubstitute.linenumber
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.linenumber", "en-US", "替代行号_us", "替代行号（步长10：10/20/30…）"),
            // entity.billofmateriallinesubstitute.linenumber
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.linenumber", "ja-JP", "替代行号_jp", "替代行号（步长10：10/20/30…）"),
            // entity.billofmateriallinesubstitute.linenumber
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.linenumber", "zh-CN", "替代行号", "替代行号（步长10：10/20/30…）"),
            // entity.billofmateriallinesubstitute.linenumber
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.linenumber", "zh-HK", "替代行号_hk", "替代行号（步长10：10/20/30…）"),

            // entity.billofmateriallinesubstitute.substitutematerialid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialid", "en-US", "替代物料ID_us", "替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）"),
            // entity.billofmateriallinesubstitute.substitutematerialid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialid", "ja-JP", "替代物料ID_jp", "替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）"),
            // entity.billofmateriallinesubstitute.substitutematerialid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialid", "zh-CN", "替代物料ID", "替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）"),
            // entity.billofmateriallinesubstitute.substitutematerialid
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialid", "zh-HK", "替代物料ID_hk", "替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）"),

            // entity.billofmateriallinesubstitute.substitutematerialcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialcode", "en-US", "替代物料编码_us", "替代物料编码（冗余）"),
            // entity.billofmateriallinesubstitute.substitutematerialcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialcode", "ja-JP", "替代物料编码_jp", "替代物料编码（冗余）"),
            // entity.billofmateriallinesubstitute.substitutematerialcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialcode", "zh-CN", "替代物料编码", "替代物料编码（冗余）"),
            // entity.billofmateriallinesubstitute.substitutematerialcode
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialcode", "zh-HK", "替代物料编码_hk", "替代物料编码（冗余）"),

            // entity.billofmateriallinesubstitute.substitutegroup
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutegroup", "en-US", "替代组号_us", "替代组号（与明细行 substitute_group 对齐，便于组内检索）"),
            // entity.billofmateriallinesubstitute.substitutegroup
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutegroup", "ja-JP", "替代组号_jp", "替代组号（与明细行 substitute_group 对齐，便于组内检索）"),
            // entity.billofmateriallinesubstitute.substitutegroup
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutegroup", "zh-CN", "替代组号", "替代组号（与明细行 substitute_group 对齐，便于组内检索）"),
            // entity.billofmateriallinesubstitute.substitutegroup
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutegroup", "zh-HK", "替代组号_hk", "替代组号（与明细行 substitute_group 对齐，便于组内检索）"),

            // entity.billofmateriallinesubstitute.substitutepriority
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutepriority", "en-US", "替代优先级_us", "替代优先级（越小越优先）"),
            // entity.billofmateriallinesubstitute.substitutepriority
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutepriority", "ja-JP", "替代优先级_jp", "替代优先级（越小越优先）"),
            // entity.billofmateriallinesubstitute.substitutepriority
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutepriority", "zh-CN", "替代优先级", "替代优先级（越小越优先）"),
            // entity.billofmateriallinesubstitute.substitutepriority
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutepriority", "zh-HK", "替代优先级_hk", "替代优先级（越小越优先）"),

            // entity.billofmateriallinesubstitute.usagequantity
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.usagequantity", "en-US", "替代用量_us", "替代用量"),
            // entity.billofmateriallinesubstitute.usagequantity
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.usagequantity", "ja-JP", "替代用量_jp", "替代用量"),
            // entity.billofmateriallinesubstitute.usagequantity
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.usagequantity", "zh-CN", "替代用量", "替代用量"),
            // entity.billofmateriallinesubstitute.usagequantity
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.usagequantity", "zh-HK", "替代用量_hk", "替代用量"),

            // entity.billofmateriallinesubstitute.materialunit
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.materialunit", "en-US", "单位_us", "单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.billofmateriallinesubstitute.materialunit
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.materialunit", "ja-JP", "单位_jp", "单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.billofmateriallinesubstitute.materialunit
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.materialunit", "zh-CN", "单位", "单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.billofmateriallinesubstitute.materialunit
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.materialunit", "zh-HK", "单位_hk", "单位（字典 logistics_materials_unit_of_measure_code）"),

            // entity.billofmateriallinesubstitute.usageratio
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.usageratio", "en-US", "替代比例_us", "替代比例（相对主件用量，默认1表示等量替代）"),
            // entity.billofmateriallinesubstitute.usageratio
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.usageratio", "ja-JP", "替代比例_jp", "替代比例（相对主件用量，默认1表示等量替代）"),
            // entity.billofmateriallinesubstitute.usageratio
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.usageratio", "zh-CN", "替代比例", "替代比例（相对主件用量，默认1表示等量替代）"),
            // entity.billofmateriallinesubstitute.usageratio
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.usageratio", "zh-HK", "替代比例_hk", "替代比例（相对主件用量，默认1表示等量替代）"),

            // entity.billofmateriallinesubstitute.isenabled
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.isenabled", "en-US", "是否启用_us", "是否启用（0=否，1=是，字典 sys_yes_no）"),
            // entity.billofmateriallinesubstitute.isenabled
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.isenabled", "ja-JP", "是否启用_jp", "是否启用（0=否，1=是，字典 sys_yes_no）"),
            // entity.billofmateriallinesubstitute.isenabled
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.isenabled", "zh-CN", "是否启用", "是否启用（0=否，1=是，字典 sys_yes_no）"),
            // entity.billofmateriallinesubstitute.isenabled
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.isenabled", "zh-HK", "是否启用_hk", "是否启用（0=否，1=是，字典 sys_yes_no）"),

            // entity.billofmateriallinesubstitute.validfrom
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.validfrom", "en-US", "有效起始日_us", "有效起始日"),
            // entity.billofmateriallinesubstitute.validfrom
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.validfrom", "ja-JP", "有效起始日_jp", "有效起始日"),
            // entity.billofmateriallinesubstitute.validfrom
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.validfrom", "zh-CN", "有效起始日", "有效起始日"),
            // entity.billofmateriallinesubstitute.validfrom
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.validfrom", "zh-HK", "有效起始日_hk", "有效起始日"),

            // entity.billofmateriallinesubstitute.validto
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.validto", "en-US", "有效截止日_us", "有效截止日（默认 9999-12-31，表示长期有效）"),
            // entity.billofmateriallinesubstitute.validto
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.validto", "ja-JP", "有效截止日_jp", "有效截止日（默认 9999-12-31，表示长期有效）"),
            // entity.billofmateriallinesubstitute.validto
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.validto", "zh-CN", "有效截止日", "有效截止日（默认 9999-12-31，表示长期有效）"),
            // entity.billofmateriallinesubstitute.validto
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.validto", "zh-HK", "有效截止日_hk", "有效截止日（默认 9999-12-31，表示长期有效）"),

            // entity.billofmateriallinesubstitute.isobsolete
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.billofmateriallinesubstitute.isobsolete
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.billofmateriallinesubstitute.isobsolete
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.billofmateriallinesubstitute.isobsolete
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.billofmateriallinesubstitute.billofmaterialline
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmaterialline", "en-US", "物料清单明细_us", "物料清单明细（主表）"),
            // entity.billofmateriallinesubstitute.billofmaterialline
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmaterialline", "ja-JP", "物料清单明细_jp", "物料清单明细（主表）"),
            // entity.billofmateriallinesubstitute.billofmaterialline
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmaterialline", "zh-CN", "物料清单明细", "物料清单明细（主表）"),
            // entity.billofmateriallinesubstitute.billofmaterialline
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.billofmaterialline", "zh-HK", "物料清单明细_hk", "物料清单明细（主表）"),

            // entity.billofmateriallinesubstitute.substitutematerialplant
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialplant", "en-US", "替代物料_us", "替代物料（工厂物料主数据）"),
            // entity.billofmateriallinesubstitute.substitutematerialplant
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialplant", "ja-JP", "替代物料_jp", "替代物料（工厂物料主数据）"),
            // entity.billofmateriallinesubstitute.substitutematerialplant
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialplant", "zh-CN", "替代物料", "替代物料（工厂物料主数据）"),
            // entity.billofmateriallinesubstitute.substitutematerialplant
            new CultureLineSeedItem("entity.billofmateriallinesubstitute.substitutematerialplant", "zh-HK", "替代物料_hk", "替代物料（工厂物料主数据）"),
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
