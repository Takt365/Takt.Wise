// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps
// 文件名称：TaktProductionTeamEquipmentI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktProductionTeamEquipment 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps;

/// <summary>
/// TaktProductionTeamEquipment 实体国际化翻译种子（键前缀 entity.productionteamequipment.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktProductionTeamEquipmentI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktProductionTeamEquipment 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 productionteamequipment 实体翻译...", tenantCode);

        foreach (var item in GetProductionTeamEquipmentTranslations())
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

        TaktLogger.Information("TaktProductionTeamEquipment 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktProductionTeamEquipment 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.productionteamequipment._self / entity.productionteamequipment.{{field}}；ResourceGroup=Mps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetProductionTeamEquipmentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.productionteamequipment._self
            new CultureLineSeedItem("entity.productionteamequipment._self", "en-US", "Production Team Equipment Information_us", "实体名称"),
            // entity.productionteamequipment._self
            new CultureLineSeedItem("entity.productionteamequipment._self", "ja-JP", "生产班组设备组明细信息_jp", "实体名称"),
            // entity.productionteamequipment._self
            new CultureLineSeedItem("entity.productionteamequipment._self", "zh-CN", "生产班组设备组明细信息", "实体名称"),
            // entity.productionteamequipment._self
            new CultureLineSeedItem("entity.productionteamequipment._self", "zh-HK", "生产班组设备组明细信息_hk", "实体名称"),

            // entity.productionteamequipment.prodteamid
            new CultureLineSeedItem("entity.productionteamequipment.prodteamid", "en-US", "生产班组主键_us", "生产班组主键（主子表关系，关联 TaktProductionTeam.Id）"),
            // entity.productionteamequipment.prodteamid
            new CultureLineSeedItem("entity.productionteamequipment.prodteamid", "ja-JP", "生产班组主键_jp", "生产班组主键（主子表关系，关联 TaktProductionTeam.Id）"),
            // entity.productionteamequipment.prodteamid
            new CultureLineSeedItem("entity.productionteamequipment.prodteamid", "zh-CN", "生产班组主键", "生产班组主键（主子表关系，关联 TaktProductionTeam.Id）"),
            // entity.productionteamequipment.prodteamid
            new CultureLineSeedItem("entity.productionteamequipment.prodteamid", "zh-HK", "生产班组主键_hk", "生产班组主键（主子表关系，关联 TaktProductionTeam.Id）"),

            // entity.productionteamequipment.teamcode
            new CultureLineSeedItem("entity.productionteamequipment.teamcode", "en-US", "班组编码_us", "班组编码（冗余快照，与 TaktProductionTeam.TeamCode 一致）"),
            // entity.productionteamequipment.teamcode
            new CultureLineSeedItem("entity.productionteamequipment.teamcode", "ja-JP", "班组编码_jp", "班组编码（冗余快照，与 TaktProductionTeam.TeamCode 一致）"),
            // entity.productionteamequipment.teamcode
            new CultureLineSeedItem("entity.productionteamequipment.teamcode", "zh-CN", "班组编码", "班组编码（冗余快照，与 TaktProductionTeam.TeamCode 一致）"),
            // entity.productionteamequipment.teamcode
            new CultureLineSeedItem("entity.productionteamequipment.teamcode", "zh-HK", "班组编码_hk", "班组编码（冗余快照，与 TaktProductionTeam.TeamCode 一致）"),

            // entity.productionteamequipment.linenumber
            new CultureLineSeedItem("entity.productionteamequipment.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.productionteamequipment.linenumber
            new CultureLineSeedItem("entity.productionteamequipment.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.productionteamequipment.linenumber
            new CultureLineSeedItem("entity.productionteamequipment.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.productionteamequipment.linenumber
            new CultureLineSeedItem("entity.productionteamequipment.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.productionteamequipment.prodequipid
            new CultureLineSeedItem("entity.productionteamequipment.prodequipid", "en-US", "生产设备主键_us", "生产设备主键（关联 TaktProductionEquipment.Id）"),
            // entity.productionteamequipment.prodequipid
            new CultureLineSeedItem("entity.productionteamequipment.prodequipid", "ja-JP", "生产设备主键_jp", "生产设备主键（关联 TaktProductionEquipment.Id）"),
            // entity.productionteamequipment.prodequipid
            new CultureLineSeedItem("entity.productionteamequipment.prodequipid", "zh-CN", "生产设备主键", "生产设备主键（关联 TaktProductionEquipment.Id）"),
            // entity.productionteamequipment.prodequipid
            new CultureLineSeedItem("entity.productionteamequipment.prodequipid", "zh-HK", "生产设备主键_hk", "生产设备主键（关联 TaktProductionEquipment.Id）"),

            // entity.productionteamequipment.prodequipcode
            new CultureLineSeedItem("entity.productionteamequipment.prodequipcode", "en-US", "生产设备编码_us", "生产设备编码（冗余快照，与 TaktProductionEquipment.ProdEquipCode 一致）"),
            // entity.productionteamequipment.prodequipcode
            new CultureLineSeedItem("entity.productionteamequipment.prodequipcode", "ja-JP", "生产设备编码_jp", "生产设备编码（冗余快照，与 TaktProductionEquipment.ProdEquipCode 一致）"),
            // entity.productionteamequipment.prodequipcode
            new CultureLineSeedItem("entity.productionteamequipment.prodequipcode", "zh-CN", "生产设备编码", "生产设备编码（冗余快照，与 TaktProductionEquipment.ProdEquipCode 一致）"),
            // entity.productionteamequipment.prodequipcode
            new CultureLineSeedItem("entity.productionteamequipment.prodequipcode", "zh-HK", "生产设备编码_hk", "生产设备编码（冗余快照，与 TaktProductionEquipment.ProdEquipCode 一致）"),

            // entity.productionteamequipment.placementlocation
            new CultureLineSeedItem("entity.productionteamequipment.placementlocation", "en-US", "安置位置_us", "安置位置（冗余快照，与 TaktProductionEquipment.PlacementLocation 一致；物理场所 Placement Location；≠ 物料库位 BinLocation）"),
            // entity.productionteamequipment.placementlocation
            new CultureLineSeedItem("entity.productionteamequipment.placementlocation", "ja-JP", "安置位置_jp", "安置位置（冗余快照，与 TaktProductionEquipment.PlacementLocation 一致；物理场所 Placement Location；≠ 物料库位 BinLocation）"),
            // entity.productionteamequipment.placementlocation
            new CultureLineSeedItem("entity.productionteamequipment.placementlocation", "zh-CN", "安置位置", "安置位置（冗余快照，与 TaktProductionEquipment.PlacementLocation 一致；物理场所 Placement Location；≠ 物料库位 BinLocation）"),
            // entity.productionteamequipment.placementlocation
            new CultureLineSeedItem("entity.productionteamequipment.placementlocation", "zh-HK", "安置位置_hk", "安置位置（冗余快照，与 TaktProductionEquipment.PlacementLocation 一致；物理场所 Placement Location；≠ 物料库位 BinLocation）"),

            // entity.productionteamequipment.equipquantity
            new CultureLineSeedItem("entity.productionteamequipment.equipquantity", "en-US", "设备台数_us", "设备台数（同型号多台时 &gt;1）"),
            // entity.productionteamequipment.equipquantity
            new CultureLineSeedItem("entity.productionteamequipment.equipquantity", "ja-JP", "设备台数_jp", "设备台数（同型号多台时 &gt;1）"),
            // entity.productionteamequipment.equipquantity
            new CultureLineSeedItem("entity.productionteamequipment.equipquantity", "zh-CN", "设备台数", "设备台数（同型号多台时 &gt;1）"),
            // entity.productionteamequipment.equipquantity
            new CultureLineSeedItem("entity.productionteamequipment.equipquantity", "zh-HK", "设备台数_hk", "设备台数（同型号多台时 &gt;1）"),

            // entity.productionteamequipment.teamequipstatus
            new CultureLineSeedItem("entity.productionteamequipment.teamequipstatus", "en-US", "班组设备状态_us", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.productionteamequipment.teamequipstatus
            new CultureLineSeedItem("entity.productionteamequipment.teamequipstatus", "ja-JP", "班组设备状态_jp", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.productionteamequipment.teamequipstatus
            new CultureLineSeedItem("entity.productionteamequipment.teamequipstatus", "zh-CN", "班组设备状态", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.productionteamequipment.teamequipstatus
            new CultureLineSeedItem("entity.productionteamequipment.teamequipstatus", "zh-HK", "班组设备状态_hk", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),

            // entity.productionteamequipment.isobsolete
            new CultureLineSeedItem("entity.productionteamequipment.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.productionteamequipment.isobsolete
            new CultureLineSeedItem("entity.productionteamequipment.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.productionteamequipment.isobsolete
            new CultureLineSeedItem("entity.productionteamequipment.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.productionteamequipment.isobsolete
            new CultureLineSeedItem("entity.productionteamequipment.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
        cultureLine.ResourceGroup = "Mps";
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
