// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Maintenance
// 文件名称：TaktMaintenanceTicketMaterialI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMaintenanceTicketMaterial 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Maintenance;

/// <summary>
/// TaktMaintenanceTicketMaterial 实体国际化翻译种子（键前缀 entity.maintenanceticketmaterial.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMaintenanceTicketMaterialI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMaintenanceTicketMaterial 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 maintenanceticketmaterial 实体翻译...", tenantCode);

        foreach (var item in GetMaintenanceTicketMaterialTranslations())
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

        TaktLogger.Information("TaktMaintenanceTicketMaterial 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMaintenanceTicketMaterial 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.maintenanceticketmaterial._self / entity.maintenanceticketmaterial.{{field}}；ResourceGroup=Maintenance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMaintenanceTicketMaterialTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.maintenanceticketmaterial._self
            new CultureLineSeedItem("entity.maintenanceticketmaterial._self", "en-US", "Maintenance Ticket Material Information_us", "实体名称"),
            // entity.maintenanceticketmaterial._self
            new CultureLineSeedItem("entity.maintenanceticketmaterial._self", "ja-JP", "维护工单领料明细信息_jp", "实体名称"),
            // entity.maintenanceticketmaterial._self
            new CultureLineSeedItem("entity.maintenanceticketmaterial._self", "zh-CN", "维护工单领料明细信息", "实体名称"),
            // entity.maintenanceticketmaterial._self
            new CultureLineSeedItem("entity.maintenanceticketmaterial._self", "zh-HK", "维护工单领料明细信息_hk", "实体名称"),

            // entity.maintenanceticketmaterial.maintenanceticketheaderid
            new CultureLineSeedItem("entity.maintenanceticketmaterial.maintenanceticketheaderid", "en-US", "维护工单ID_us", "维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketmaterial.maintenanceticketheaderid
            new CultureLineSeedItem("entity.maintenanceticketmaterial.maintenanceticketheaderid", "ja-JP", "维护工单ID_jp", "维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketmaterial.maintenanceticketheaderid
            new CultureLineSeedItem("entity.maintenanceticketmaterial.maintenanceticketheaderid", "zh-CN", "维护工单ID", "维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketmaterial.maintenanceticketheaderid
            new CultureLineSeedItem("entity.maintenanceticketmaterial.maintenanceticketheaderid", "zh-HK", "维护工单ID_hk", "维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）"),

            // entity.maintenanceticketmaterial.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.ticketcode", "en-US", "维护工单号_us", "维护工单号（冗余）"),
            // entity.maintenanceticketmaterial.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.ticketcode", "ja-JP", "维护工单号_jp", "维护工单号（冗余）"),
            // entity.maintenanceticketmaterial.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.ticketcode", "zh-CN", "维护工单号", "维护工单号（冗余）"),
            // entity.maintenanceticketmaterial.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.ticketcode", "zh-HK", "维护工单号_hk", "维护工单号（冗余）"),

            // entity.maintenanceticketmaterial.linenumber
            new CultureLineSeedItem("entity.maintenanceticketmaterial.linenumber", "en-US", "行号_us", "行号（步长10：10/20/30…）"),
            // entity.maintenanceticketmaterial.linenumber
            new CultureLineSeedItem("entity.maintenanceticketmaterial.linenumber", "ja-JP", "行号_jp", "行号（步长10：10/20/30…）"),
            // entity.maintenanceticketmaterial.linenumber
            new CultureLineSeedItem("entity.maintenanceticketmaterial.linenumber", "zh-CN", "行号", "行号（步长10：10/20/30…）"),
            // entity.maintenanceticketmaterial.linenumber
            new CultureLineSeedItem("entity.maintenanceticketmaterial.linenumber", "zh-HK", "行号_hk", "行号（步长10：10/20/30…）"),

            // entity.maintenanceticketmaterial.materialid
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialid", "en-US", "物料ID_us", "物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketmaterial.materialid
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialid", "ja-JP", "物料ID_jp", "物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketmaterial.materialid
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialid", "zh-CN", "物料ID", "物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketmaterial.materialid
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialid", "zh-HK", "物料ID_hk", "物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）"),

            // entity.maintenanceticketmaterial.materialcode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.maintenanceticketmaterial.materialcode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.maintenanceticketmaterial.materialcode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.maintenanceticketmaterial.materialcode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.maintenanceticketmaterial.materialdescription
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.maintenanceticketmaterial.materialdescription
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.maintenanceticketmaterial.materialdescription
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.maintenanceticketmaterial.materialdescription
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.maintenanceticketmaterial.requiredquantity
            new CultureLineSeedItem("entity.maintenanceticketmaterial.requiredquantity", "en-US", "需求数量_us", "需求数量"),
            // entity.maintenanceticketmaterial.requiredquantity
            new CultureLineSeedItem("entity.maintenanceticketmaterial.requiredquantity", "ja-JP", "需求数量_jp", "需求数量"),
            // entity.maintenanceticketmaterial.requiredquantity
            new CultureLineSeedItem("entity.maintenanceticketmaterial.requiredquantity", "zh-CN", "需求数量", "需求数量"),
            // entity.maintenanceticketmaterial.requiredquantity
            new CultureLineSeedItem("entity.maintenanceticketmaterial.requiredquantity", "zh-HK", "需求数量_hk", "需求数量"),

            // entity.maintenanceticketmaterial.issuedquantity
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuedquantity", "en-US", "已领数量_us", "已领数量"),
            // entity.maintenanceticketmaterial.issuedquantity
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuedquantity", "ja-JP", "已领数量_jp", "已领数量"),
            // entity.maintenanceticketmaterial.issuedquantity
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuedquantity", "zh-CN", "已领数量", "已领数量"),
            // entity.maintenanceticketmaterial.issuedquantity
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuedquantity", "zh-HK", "已领数量_hk", "已领数量"),

            // entity.maintenanceticketmaterial.materialunit
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialunit", "en-US", "单位_us", "单位"),
            // entity.maintenanceticketmaterial.materialunit
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialunit", "ja-JP", "单位_jp", "单位"),
            // entity.maintenanceticketmaterial.materialunit
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialunit", "zh-CN", "单位", "单位"),
            // entity.maintenanceticketmaterial.materialunit
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialunit", "zh-HK", "单位_hk", "单位"),

            // entity.maintenanceticketmaterial.unitprice
            new CultureLineSeedItem("entity.maintenanceticketmaterial.unitprice", "en-US", "单价_us", "单价"),
            // entity.maintenanceticketmaterial.unitprice
            new CultureLineSeedItem("entity.maintenanceticketmaterial.unitprice", "ja-JP", "单价_jp", "单价"),
            // entity.maintenanceticketmaterial.unitprice
            new CultureLineSeedItem("entity.maintenanceticketmaterial.unitprice", "zh-CN", "单价", "单价"),
            // entity.maintenanceticketmaterial.unitprice
            new CultureLineSeedItem("entity.maintenanceticketmaterial.unitprice", "zh-HK", "单价_hk", "单价"),

            // entity.maintenanceticketmaterial.amount
            new CultureLineSeedItem("entity.maintenanceticketmaterial.amount", "en-US", "金额_us", "金额"),
            // entity.maintenanceticketmaterial.amount
            new CultureLineSeedItem("entity.maintenanceticketmaterial.amount", "ja-JP", "金额_jp", "金额"),
            // entity.maintenanceticketmaterial.amount
            new CultureLineSeedItem("entity.maintenanceticketmaterial.amount", "zh-CN", "金额", "金额"),
            // entity.maintenanceticketmaterial.amount
            new CultureLineSeedItem("entity.maintenanceticketmaterial.amount", "zh-HK", "金额_hk", "金额"),

            // entity.maintenanceticketmaterial.warehousecode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.warehousecode", "en-US", "仓库编码_us", "仓库编码"),
            // entity.maintenanceticketmaterial.warehousecode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.warehousecode", "ja-JP", "仓库编码_jp", "仓库编码"),
            // entity.maintenanceticketmaterial.warehousecode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.warehousecode", "zh-CN", "仓库编码", "仓库编码"),
            // entity.maintenanceticketmaterial.warehousecode
            new CultureLineSeedItem("entity.maintenanceticketmaterial.warehousecode", "zh-HK", "仓库编码_hk", "仓库编码"),

            // entity.maintenanceticketmaterial.binlocation
            new CultureLineSeedItem("entity.maintenanceticketmaterial.binlocation", "en-US", "库位_us", "库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）"),
            // entity.maintenanceticketmaterial.binlocation
            new CultureLineSeedItem("entity.maintenanceticketmaterial.binlocation", "ja-JP", "库位_jp", "库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）"),
            // entity.maintenanceticketmaterial.binlocation
            new CultureLineSeedItem("entity.maintenanceticketmaterial.binlocation", "zh-CN", "库位", "库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）"),
            // entity.maintenanceticketmaterial.binlocation
            new CultureLineSeedItem("entity.maintenanceticketmaterial.binlocation", "zh-HK", "库位_hk", "库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）"),

            // entity.maintenanceticketmaterial.issuestatus
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuestatus", "en-US", "领料状态_us", "领料状态（0=待领料，1=部分领料，2=已领料）"),
            // entity.maintenanceticketmaterial.issuestatus
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuestatus", "ja-JP", "领料状态_jp", "领料状态（0=待领料，1=部分领料，2=已领料）"),
            // entity.maintenanceticketmaterial.issuestatus
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuestatus", "zh-CN", "领料状态", "领料状态（0=待领料，1=部分领料，2=已领料）"),
            // entity.maintenanceticketmaterial.issuestatus
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuestatus", "zh-HK", "领料状态_hk", "领料状态（0=待领料，1=部分领料，2=已领料）"),

            // entity.maintenanceticketmaterial.issuetime
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuetime", "en-US", "领料时间_us", "领料时间"),
            // entity.maintenanceticketmaterial.issuetime
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuetime", "ja-JP", "领料时间_jp", "领料时间"),
            // entity.maintenanceticketmaterial.issuetime
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuetime", "zh-CN", "领料时间", "领料时间"),
            // entity.maintenanceticketmaterial.issuetime
            new CultureLineSeedItem("entity.maintenanceticketmaterial.issuetime", "zh-HK", "领料时间_hk", "领料时间"),

            // entity.maintenanceticketmaterial.isobsolete
            new CultureLineSeedItem("entity.maintenanceticketmaterial.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.maintenanceticketmaterial.isobsolete
            new CultureLineSeedItem("entity.maintenanceticketmaterial.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.maintenanceticketmaterial.isobsolete
            new CultureLineSeedItem("entity.maintenanceticketmaterial.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.maintenanceticketmaterial.isobsolete
            new CultureLineSeedItem("entity.maintenanceticketmaterial.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.maintenanceticketmaterial.maintenanceticketheader
            new CultureLineSeedItem("entity.maintenanceticketmaterial.maintenanceticketheader", "en-US", "维护工单_us", "维护工单（主表）"),
            // entity.maintenanceticketmaterial.maintenanceticketheader
            new CultureLineSeedItem("entity.maintenanceticketmaterial.maintenanceticketheader", "ja-JP", "维护工单_jp", "维护工单（主表）"),
            // entity.maintenanceticketmaterial.maintenanceticketheader
            new CultureLineSeedItem("entity.maintenanceticketmaterial.maintenanceticketheader", "zh-CN", "维护工单", "维护工单（主表）"),
            // entity.maintenanceticketmaterial.maintenanceticketheader
            new CultureLineSeedItem("entity.maintenanceticketmaterial.maintenanceticketheader", "zh-HK", "维护工单_hk", "维护工单（主表）"),

            // entity.maintenanceticketmaterial.materialplant
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialplant", "en-US", "物料_us", "物料（工厂物料主数据）"),
            // entity.maintenanceticketmaterial.materialplant
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialplant", "ja-JP", "物料_jp", "物料（工厂物料主数据）"),
            // entity.maintenanceticketmaterial.materialplant
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialplant", "zh-CN", "物料", "物料（工厂物料主数据）"),
            // entity.maintenanceticketmaterial.materialplant
            new CultureLineSeedItem("entity.maintenanceticketmaterial.materialplant", "zh-HK", "物料_hk", "物料（工厂物料主数据）"),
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
        cultureLine.ResourceGroup = "Maintenance";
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
