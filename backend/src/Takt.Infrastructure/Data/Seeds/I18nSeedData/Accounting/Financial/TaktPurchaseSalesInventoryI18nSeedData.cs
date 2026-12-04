// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktPurchaseSalesInventoryI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPurchaseSalesInventory 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial;

/// <summary>
/// TaktPurchaseSalesInventory 实体国际化翻译种子（键前缀 entity.purchasesalesinventory.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseSalesInventoryI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseSalesInventory 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchasesalesinventory 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseSalesInventoryTranslations())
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

        TaktLogger.Information("TaktPurchaseSalesInventory 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseSalesInventory 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchasesalesinventory._self / entity.purchasesalesinventory.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseSalesInventoryTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchasesalesinventory._self
            new CultureLineSeedItem("entity.purchasesalesinventory._self", "en-US", "Purchase Sales Inventory Information_us", "实体名称"),
            // entity.purchasesalesinventory._self
            new CultureLineSeedItem("entity.purchasesalesinventory._self", "ja-JP", "进销存表信息_jp", "实体名称"),
            // entity.purchasesalesinventory._self
            new CultureLineSeedItem("entity.purchasesalesinventory._self", "zh-CN", "进销存表信息", "实体名称"),
            // entity.purchasesalesinventory._self
            new CultureLineSeedItem("entity.purchasesalesinventory._self", "zh-HK", "进销存表信息_hk", "实体名称"),

            // entity.purchasesalesinventory.periodcode
            new CultureLineSeedItem("entity.purchasesalesinventory.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；Length=7）"),
            // entity.purchasesalesinventory.periodcode
            new CultureLineSeedItem("entity.purchasesalesinventory.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；Length=7）"),
            // entity.purchasesalesinventory.periodcode
            new CultureLineSeedItem("entity.purchasesalesinventory.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；Length=7）"),
            // entity.purchasesalesinventory.periodcode
            new CultureLineSeedItem("entity.purchasesalesinventory.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；Length=7）"),

            // entity.purchasesalesinventory.materialcode
            new CultureLineSeedItem("entity.purchasesalesinventory.materialcode", "en-US", "物料编码_us", "物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchasesalesinventory.materialcode
            new CultureLineSeedItem("entity.purchasesalesinventory.materialcode", "ja-JP", "物料编码_jp", "物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchasesalesinventory.materialcode
            new CultureLineSeedItem("entity.purchasesalesinventory.materialcode", "zh-CN", "物料编码", "物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchasesalesinventory.materialcode
            new CultureLineSeedItem("entity.purchasesalesinventory.materialcode", "zh-HK", "物料编码_hk", "物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.purchasesalesinventory.materialdescription
            new CultureLineSeedItem("entity.purchasesalesinventory.materialdescription", "en-US", "物料描述_us", "物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.purchasesalesinventory.materialdescription
            new CultureLineSeedItem("entity.purchasesalesinventory.materialdescription", "ja-JP", "物料描述_jp", "物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.purchasesalesinventory.materialdescription
            new CultureLineSeedItem("entity.purchasesalesinventory.materialdescription", "zh-CN", "物料描述", "物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.purchasesalesinventory.materialdescription
            new CultureLineSeedItem("entity.purchasesalesinventory.materialdescription", "zh-HK", "物料描述_hk", "物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）"),

            // entity.purchasesalesinventory.unitcode
            new CultureLineSeedItem("entity.purchasesalesinventory.unitcode", "en-US", "计量单位_us", "计量单位"),
            // entity.purchasesalesinventory.unitcode
            new CultureLineSeedItem("entity.purchasesalesinventory.unitcode", "ja-JP", "计量单位_jp", "计量单位"),
            // entity.purchasesalesinventory.unitcode
            new CultureLineSeedItem("entity.purchasesalesinventory.unitcode", "zh-CN", "计量单位", "计量单位"),
            // entity.purchasesalesinventory.unitcode
            new CultureLineSeedItem("entity.purchasesalesinventory.unitcode", "zh-HK", "计量单位_hk", "计量单位"),

            // entity.purchasesalesinventory.warehousecode
            new CultureLineSeedItem("entity.purchasesalesinventory.warehousecode", "en-US", "库存地点_us", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),
            // entity.purchasesalesinventory.warehousecode
            new CultureLineSeedItem("entity.purchasesalesinventory.warehousecode", "ja-JP", "库存地点_jp", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),
            // entity.purchasesalesinventory.warehousecode
            new CultureLineSeedItem("entity.purchasesalesinventory.warehousecode", "zh-CN", "库存地点", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),
            // entity.purchasesalesinventory.warehousecode
            new CultureLineSeedItem("entity.purchasesalesinventory.warehousecode", "zh-HK", "库存地点_hk", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),

            // entity.purchasesalesinventory.warehousedescription
            new CultureLineSeedItem("entity.purchasesalesinventory.warehousedescription", "en-US", "库存地点描述_us", "库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）"),
            // entity.purchasesalesinventory.warehousedescription
            new CultureLineSeedItem("entity.purchasesalesinventory.warehousedescription", "ja-JP", "库存地点描述_jp", "库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）"),
            // entity.purchasesalesinventory.warehousedescription
            new CultureLineSeedItem("entity.purchasesalesinventory.warehousedescription", "zh-CN", "库存地点描述", "库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）"),
            // entity.purchasesalesinventory.warehousedescription
            new CultureLineSeedItem("entity.purchasesalesinventory.warehousedescription", "zh-HK", "库存地点描述_hk", "库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）"),

            // entity.purchasesalesinventory.binlocation
            new CultureLineSeedItem("entity.purchasesalesinventory.binlocation", "en-US", "库位_us", "库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）"),
            // entity.purchasesalesinventory.binlocation
            new CultureLineSeedItem("entity.purchasesalesinventory.binlocation", "ja-JP", "库位_jp", "库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）"),
            // entity.purchasesalesinventory.binlocation
            new CultureLineSeedItem("entity.purchasesalesinventory.binlocation", "zh-CN", "库位", "库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）"),
            // entity.purchasesalesinventory.binlocation
            new CultureLineSeedItem("entity.purchasesalesinventory.binlocation", "zh-HK", "库位_hk", "库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）"),

            // entity.purchasesalesinventory.profitcenter
            new CultureLineSeedItem("entity.purchasesalesinventory.profitcenter", "en-US", "利润中心_us", "利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）"),
            // entity.purchasesalesinventory.profitcenter
            new CultureLineSeedItem("entity.purchasesalesinventory.profitcenter", "ja-JP", "利润中心_jp", "利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）"),
            // entity.purchasesalesinventory.profitcenter
            new CultureLineSeedItem("entity.purchasesalesinventory.profitcenter", "zh-CN", "利润中心", "利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）"),
            // entity.purchasesalesinventory.profitcenter
            new CultureLineSeedItem("entity.purchasesalesinventory.profitcenter", "zh-HK", "利润中心_hk", "利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）"),

            // entity.purchasesalesinventory.valuation
            new CultureLineSeedItem("entity.purchasesalesinventory.valuation", "en-US", "评估类_us", "评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.purchasesalesinventory.valuation
            new CultureLineSeedItem("entity.purchasesalesinventory.valuation", "ja-JP", "评估类_jp", "评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.purchasesalesinventory.valuation
            new CultureLineSeedItem("entity.purchasesalesinventory.valuation", "zh-CN", "评估类", "评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.purchasesalesinventory.valuation
            new CultureLineSeedItem("entity.purchasesalesinventory.valuation", "zh-HK", "评估类_hk", "评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),

            // entity.purchasesalesinventory.valuationdescription
            new CultureLineSeedItem("entity.purchasesalesinventory.valuationdescription", "en-US", "评估类描述_us", "评估类描述（冗余：按 Valuation 取字典标签联动）"),
            // entity.purchasesalesinventory.valuationdescription
            new CultureLineSeedItem("entity.purchasesalesinventory.valuationdescription", "ja-JP", "评估类描述_jp", "评估类描述（冗余：按 Valuation 取字典标签联动）"),
            // entity.purchasesalesinventory.valuationdescription
            new CultureLineSeedItem("entity.purchasesalesinventory.valuationdescription", "zh-CN", "评估类描述", "评估类描述（冗余：按 Valuation 取字典标签联动）"),
            // entity.purchasesalesinventory.valuationdescription
            new CultureLineSeedItem("entity.purchasesalesinventory.valuationdescription", "zh-HK", "评估类描述_hk", "评估类描述（冗余：按 Valuation 取字典标签联动）"),

            // entity.purchasesalesinventory.openingqty
            new CultureLineSeedItem("entity.purchasesalesinventory.openingqty", "en-US", "期初库存量_us", "期初库存量"),
            // entity.purchasesalesinventory.openingqty
            new CultureLineSeedItem("entity.purchasesalesinventory.openingqty", "ja-JP", "期初库存量_jp", "期初库存量"),
            // entity.purchasesalesinventory.openingqty
            new CultureLineSeedItem("entity.purchasesalesinventory.openingqty", "zh-CN", "期初库存量", "期初库存量"),
            // entity.purchasesalesinventory.openingqty
            new CultureLineSeedItem("entity.purchasesalesinventory.openingqty", "zh-HK", "期初库存量_hk", "期初库存量"),

            // entity.purchasesalesinventory.openingamount
            new CultureLineSeedItem("entity.purchasesalesinventory.openingamount", "en-US", "期初库存额_us", "期初库存额（IAS 2 / CAS 成本口径）"),
            // entity.purchasesalesinventory.openingamount
            new CultureLineSeedItem("entity.purchasesalesinventory.openingamount", "ja-JP", "期初库存额_jp", "期初库存额（IAS 2 / CAS 成本口径）"),
            // entity.purchasesalesinventory.openingamount
            new CultureLineSeedItem("entity.purchasesalesinventory.openingamount", "zh-CN", "期初库存额", "期初库存额（IAS 2 / CAS 成本口径）"),
            // entity.purchasesalesinventory.openingamount
            new CultureLineSeedItem("entity.purchasesalesinventory.openingamount", "zh-HK", "期初库存额_hk", "期初库存额（IAS 2 / CAS 成本口径）"),

            // entity.purchasesalesinventory.inboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.inboundqty", "en-US", "本期入库量_us", "本期入库量（各类入库合计）"),
            // entity.purchasesalesinventory.inboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.inboundqty", "ja-JP", "本期入库量_jp", "本期入库量（各类入库合计）"),
            // entity.purchasesalesinventory.inboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.inboundqty", "zh-CN", "本期入库量", "本期入库量（各类入库合计）"),
            // entity.purchasesalesinventory.inboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.inboundqty", "zh-HK", "本期入库量_hk", "本期入库量（各类入库合计）"),

            // entity.purchasesalesinventory.inboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.inboundamount", "en-US", "本期入库额_us", "本期入库额"),
            // entity.purchasesalesinventory.inboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.inboundamount", "ja-JP", "本期入库额_jp", "本期入库额"),
            // entity.purchasesalesinventory.inboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.inboundamount", "zh-CN", "本期入库额", "本期入库额"),
            // entity.purchasesalesinventory.inboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.inboundamount", "zh-HK", "本期入库额_hk", "本期入库额"),

            // entity.purchasesalesinventory.outboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.outboundqty", "en-US", "本期出库量_us", "本期出库量（各类出库合计）"),
            // entity.purchasesalesinventory.outboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.outboundqty", "ja-JP", "本期出库量_jp", "本期出库量（各类出库合计）"),
            // entity.purchasesalesinventory.outboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.outboundqty", "zh-CN", "本期出库量", "本期出库量（各类出库合计）"),
            // entity.purchasesalesinventory.outboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.outboundqty", "zh-HK", "本期出库量_hk", "本期出库量（各类出库合计）"),

            // entity.purchasesalesinventory.outboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.outboundamount", "en-US", "本期出库额_us", "本期出库额（结转成本合计）"),
            // entity.purchasesalesinventory.outboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.outboundamount", "ja-JP", "本期出库额_jp", "本期出库额（结转成本合计）"),
            // entity.purchasesalesinventory.outboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.outboundamount", "zh-CN", "本期出库额", "本期出库额（结转成本合计）"),
            // entity.purchasesalesinventory.outboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.outboundamount", "zh-HK", "本期出库额_hk", "本期出库额（结转成本合计）"),

            // entity.purchasesalesinventory.salesqty
            new CultureLineSeedItem("entity.purchasesalesinventory.salesqty", "en-US", "本期销货量_us", "本期销货量"),
            // entity.purchasesalesinventory.salesqty
            new CultureLineSeedItem("entity.purchasesalesinventory.salesqty", "ja-JP", "本期销货量_jp", "本期销货量"),
            // entity.purchasesalesinventory.salesqty
            new CultureLineSeedItem("entity.purchasesalesinventory.salesqty", "zh-CN", "本期销货量", "本期销货量"),
            // entity.purchasesalesinventory.salesqty
            new CultureLineSeedItem("entity.purchasesalesinventory.salesqty", "zh-HK", "本期销货量_hk", "本期销货量"),

            // entity.purchasesalesinventory.salesamount
            new CultureLineSeedItem("entity.purchasesalesinventory.salesamount", "en-US", "本期销货额_us", "本期销货额（销货出库结转成本）"),
            // entity.purchasesalesinventory.salesamount
            new CultureLineSeedItem("entity.purchasesalesinventory.salesamount", "ja-JP", "本期销货额_jp", "本期销货额（销货出库结转成本）"),
            // entity.purchasesalesinventory.salesamount
            new CultureLineSeedItem("entity.purchasesalesinventory.salesamount", "zh-CN", "本期销货额", "本期销货额（销货出库结转成本）"),
            // entity.purchasesalesinventory.salesamount
            new CultureLineSeedItem("entity.purchasesalesinventory.salesamount", "zh-HK", "本期销货额_hk", "本期销货额（销货出库结转成本）"),

            // entity.purchasesalesinventory.salesreturnqty
            new CultureLineSeedItem("entity.purchasesalesinventory.salesreturnqty", "en-US", "本期销退量_us", "本期销退量"),
            // entity.purchasesalesinventory.salesreturnqty
            new CultureLineSeedItem("entity.purchasesalesinventory.salesreturnqty", "ja-JP", "本期销退量_jp", "本期销退量"),
            // entity.purchasesalesinventory.salesreturnqty
            new CultureLineSeedItem("entity.purchasesalesinventory.salesreturnqty", "zh-CN", "本期销退量", "本期销退量"),
            // entity.purchasesalesinventory.salesreturnqty
            new CultureLineSeedItem("entity.purchasesalesinventory.salesreturnqty", "zh-HK", "本期销退量_hk", "本期销退量"),

            // entity.purchasesalesinventory.salesreturnamount
            new CultureLineSeedItem("entity.purchasesalesinventory.salesreturnamount", "en-US", "本期销退额_us", "本期销退额"),
            // entity.purchasesalesinventory.salesreturnamount
            new CultureLineSeedItem("entity.purchasesalesinventory.salesreturnamount", "ja-JP", "本期销退额_jp", "本期销退额"),
            // entity.purchasesalesinventory.salesreturnamount
            new CultureLineSeedItem("entity.purchasesalesinventory.salesreturnamount", "zh-CN", "本期销退额", "本期销退额"),
            // entity.purchasesalesinventory.salesreturnamount
            new CultureLineSeedItem("entity.purchasesalesinventory.salesreturnamount", "zh-HK", "本期销退额_hk", "本期销退额"),

            // entity.purchasesalesinventory.issueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.issueqty", "en-US", "本期领料量_us", "本期领料量"),
            // entity.purchasesalesinventory.issueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.issueqty", "ja-JP", "本期领料量_jp", "本期领料量"),
            // entity.purchasesalesinventory.issueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.issueqty", "zh-CN", "本期领料量", "本期领料量"),
            // entity.purchasesalesinventory.issueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.issueqty", "zh-HK", "本期领料量_hk", "本期领料量"),

            // entity.purchasesalesinventory.issueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.issueamount", "en-US", "本期领料额_us", "本期领料额"),
            // entity.purchasesalesinventory.issueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.issueamount", "ja-JP", "本期领料额_jp", "本期领料额"),
            // entity.purchasesalesinventory.issueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.issueamount", "zh-CN", "本期领料额", "本期领料额"),
            // entity.purchasesalesinventory.issueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.issueamount", "zh-HK", "本期领料额_hk", "本期领料额"),

            // entity.purchasesalesinventory.issuereturnqty
            new CultureLineSeedItem("entity.purchasesalesinventory.issuereturnqty", "en-US", "本期退料量_us", "本期退料量"),
            // entity.purchasesalesinventory.issuereturnqty
            new CultureLineSeedItem("entity.purchasesalesinventory.issuereturnqty", "ja-JP", "本期退料量_jp", "本期退料量"),
            // entity.purchasesalesinventory.issuereturnqty
            new CultureLineSeedItem("entity.purchasesalesinventory.issuereturnqty", "zh-CN", "本期退料量", "本期退料量"),
            // entity.purchasesalesinventory.issuereturnqty
            new CultureLineSeedItem("entity.purchasesalesinventory.issuereturnqty", "zh-HK", "本期退料量_hk", "本期退料量"),

            // entity.purchasesalesinventory.issuereturnamount
            new CultureLineSeedItem("entity.purchasesalesinventory.issuereturnamount", "en-US", "本期退料额_us", "本期退料额"),
            // entity.purchasesalesinventory.issuereturnamount
            new CultureLineSeedItem("entity.purchasesalesinventory.issuereturnamount", "ja-JP", "本期退料额_jp", "本期退料额"),
            // entity.purchasesalesinventory.issuereturnamount
            new CultureLineSeedItem("entity.purchasesalesinventory.issuereturnamount", "zh-CN", "本期退料额", "本期退料额"),
            // entity.purchasesalesinventory.issuereturnamount
            new CultureLineSeedItem("entity.purchasesalesinventory.issuereturnamount", "zh-HK", "本期退料额_hk", "本期退料额"),

            // entity.purchasesalesinventory.transferinqty
            new CultureLineSeedItem("entity.purchasesalesinventory.transferinqty", "en-US", "本期调拨入量_us", "本期调拨（入）量"),
            // entity.purchasesalesinventory.transferinqty
            new CultureLineSeedItem("entity.purchasesalesinventory.transferinqty", "ja-JP", "本期调拨入量_jp", "本期调拨（入）量"),
            // entity.purchasesalesinventory.transferinqty
            new CultureLineSeedItem("entity.purchasesalesinventory.transferinqty", "zh-CN", "本期调拨入量", "本期调拨（入）量"),
            // entity.purchasesalesinventory.transferinqty
            new CultureLineSeedItem("entity.purchasesalesinventory.transferinqty", "zh-HK", "本期调拨入量_hk", "本期调拨（入）量"),

            // entity.purchasesalesinventory.transferinamount
            new CultureLineSeedItem("entity.purchasesalesinventory.transferinamount", "en-US", "本期调拨入额_us", "本期调拨（入）额"),
            // entity.purchasesalesinventory.transferinamount
            new CultureLineSeedItem("entity.purchasesalesinventory.transferinamount", "ja-JP", "本期调拨入额_jp", "本期调拨（入）额"),
            // entity.purchasesalesinventory.transferinamount
            new CultureLineSeedItem("entity.purchasesalesinventory.transferinamount", "zh-CN", "本期调拨入额", "本期调拨（入）额"),
            // entity.purchasesalesinventory.transferinamount
            new CultureLineSeedItem("entity.purchasesalesinventory.transferinamount", "zh-HK", "本期调拨入额_hk", "本期调拨（入）额"),

            // entity.purchasesalesinventory.transferoutqty
            new CultureLineSeedItem("entity.purchasesalesinventory.transferoutqty", "en-US", "本期调拨出量_us", "本期调拨（出）量"),
            // entity.purchasesalesinventory.transferoutqty
            new CultureLineSeedItem("entity.purchasesalesinventory.transferoutqty", "ja-JP", "本期调拨出量_jp", "本期调拨（出）量"),
            // entity.purchasesalesinventory.transferoutqty
            new CultureLineSeedItem("entity.purchasesalesinventory.transferoutqty", "zh-CN", "本期调拨出量", "本期调拨（出）量"),
            // entity.purchasesalesinventory.transferoutqty
            new CultureLineSeedItem("entity.purchasesalesinventory.transferoutqty", "zh-HK", "本期调拨出量_hk", "本期调拨（出）量"),

            // entity.purchasesalesinventory.transferoutamount
            new CultureLineSeedItem("entity.purchasesalesinventory.transferoutamount", "en-US", "本期调拨出额_us", "本期调拨（出）额"),
            // entity.purchasesalesinventory.transferoutamount
            new CultureLineSeedItem("entity.purchasesalesinventory.transferoutamount", "ja-JP", "本期调拨出额_jp", "本期调拨（出）额"),
            // entity.purchasesalesinventory.transferoutamount
            new CultureLineSeedItem("entity.purchasesalesinventory.transferoutamount", "zh-CN", "本期调拨出额", "本期调拨（出）额"),
            // entity.purchasesalesinventory.transferoutamount
            new CultureLineSeedItem("entity.purchasesalesinventory.transferoutamount", "zh-HK", "本期调拨出额_hk", "本期调拨（出）额"),

            // entity.purchasesalesinventory.adjustinqty
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustinqty", "en-US", "本期调整入量_us", "本期调整（入）量"),
            // entity.purchasesalesinventory.adjustinqty
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustinqty", "ja-JP", "本期调整入量_jp", "本期调整（入）量"),
            // entity.purchasesalesinventory.adjustinqty
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustinqty", "zh-CN", "本期调整入量", "本期调整（入）量"),
            // entity.purchasesalesinventory.adjustinqty
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustinqty", "zh-HK", "本期调整入量_hk", "本期调整（入）量"),

            // entity.purchasesalesinventory.adjustinamount
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustinamount", "en-US", "本期调整入额_us", "本期调整（入）额"),
            // entity.purchasesalesinventory.adjustinamount
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustinamount", "ja-JP", "本期调整入额_jp", "本期调整（入）额"),
            // entity.purchasesalesinventory.adjustinamount
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustinamount", "zh-CN", "本期调整入额", "本期调整（入）额"),
            // entity.purchasesalesinventory.adjustinamount
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustinamount", "zh-HK", "本期调整入额_hk", "本期调整（入）额"),

            // entity.purchasesalesinventory.adjustoutqty
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustoutqty", "en-US", "本期调整出量_us", "本期调整（出）量"),
            // entity.purchasesalesinventory.adjustoutqty
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustoutqty", "ja-JP", "本期调整出量_jp", "本期调整（出）量"),
            // entity.purchasesalesinventory.adjustoutqty
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustoutqty", "zh-CN", "本期调整出量", "本期调整（出）量"),
            // entity.purchasesalesinventory.adjustoutqty
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustoutqty", "zh-HK", "本期调整出量_hk", "本期调整（出）量"),

            // entity.purchasesalesinventory.adjustoutamount
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustoutamount", "en-US", "本期调整出额_us", "本期调整（出）额"),
            // entity.purchasesalesinventory.adjustoutamount
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustoutamount", "ja-JP", "本期调整出额_jp", "本期调整（出）额"),
            // entity.purchasesalesinventory.adjustoutamount
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustoutamount", "zh-CN", "本期调整出额", "本期调整（出）额"),
            // entity.purchasesalesinventory.adjustoutamount
            new CultureLineSeedItem("entity.purchasesalesinventory.adjustoutamount", "zh-HK", "本期调整出额_hk", "本期调整（出）额"),

            // entity.purchasesalesinventory.closingqty
            new CultureLineSeedItem("entity.purchasesalesinventory.closingqty", "en-US", "期末库存量_us", "期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）"),
            // entity.purchasesalesinventory.closingqty
            new CultureLineSeedItem("entity.purchasesalesinventory.closingqty", "ja-JP", "期末库存量_jp", "期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）"),
            // entity.purchasesalesinventory.closingqty
            new CultureLineSeedItem("entity.purchasesalesinventory.closingqty", "zh-CN", "期末库存量", "期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）"),
            // entity.purchasesalesinventory.closingqty
            new CultureLineSeedItem("entity.purchasesalesinventory.closingqty", "zh-HK", "期末库存量_hk", "期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）"),

            // entity.purchasesalesinventory.closingamount
            new CultureLineSeedItem("entity.purchasesalesinventory.closingamount", "en-US", "期末库存额_us", "期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）"),
            // entity.purchasesalesinventory.closingamount
            new CultureLineSeedItem("entity.purchasesalesinventory.closingamount", "ja-JP", "期末库存额_jp", "期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）"),
            // entity.purchasesalesinventory.closingamount
            new CultureLineSeedItem("entity.purchasesalesinventory.closingamount", "zh-CN", "期末库存额", "期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）"),
            // entity.purchasesalesinventory.closingamount
            new CultureLineSeedItem("entity.purchasesalesinventory.closingamount", "zh-HK", "期末库存额_hk", "期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）"),

            // entity.purchasesalesinventory.netinboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netinboundqty", "en-US", "本期入库净量_us", "本期入库净量（入库相关轧差）"),
            // entity.purchasesalesinventory.netinboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netinboundqty", "ja-JP", "本期入库净量_jp", "本期入库净量（入库相关轧差）"),
            // entity.purchasesalesinventory.netinboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netinboundqty", "zh-CN", "本期入库净量", "本期入库净量（入库相关轧差）"),
            // entity.purchasesalesinventory.netinboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netinboundqty", "zh-HK", "本期入库净量_hk", "本期入库净量（入库相关轧差）"),

            // entity.purchasesalesinventory.netinboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netinboundamount", "en-US", "本期入库净额_us", "本期入库净额"),
            // entity.purchasesalesinventory.netinboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netinboundamount", "ja-JP", "本期入库净额_jp", "本期入库净额"),
            // entity.purchasesalesinventory.netinboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netinboundamount", "zh-CN", "本期入库净额", "本期入库净额"),
            // entity.purchasesalesinventory.netinboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netinboundamount", "zh-HK", "本期入库净额_hk", "本期入库净额"),

            // entity.purchasesalesinventory.netsalesqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netsalesqty", "en-US", "本期销货净量_us", "本期销货净量（= 本期销货量 − 本期销退量）"),
            // entity.purchasesalesinventory.netsalesqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netsalesqty", "ja-JP", "本期销货净量_jp", "本期销货净量（= 本期销货量 − 本期销退量）"),
            // entity.purchasesalesinventory.netsalesqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netsalesqty", "zh-CN", "本期销货净量", "本期销货净量（= 本期销货量 − 本期销退量）"),
            // entity.purchasesalesinventory.netsalesqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netsalesqty", "zh-HK", "本期销货净量_hk", "本期销货净量（= 本期销货量 − 本期销退量）"),

            // entity.purchasesalesinventory.netsalesamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netsalesamount", "en-US", "本期销货净额_us", "本期销货净额（= 本期销货额 − 本期销退额）"),
            // entity.purchasesalesinventory.netsalesamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netsalesamount", "ja-JP", "本期销货净额_jp", "本期销货净额（= 本期销货额 − 本期销退额）"),
            // entity.purchasesalesinventory.netsalesamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netsalesamount", "zh-CN", "本期销货净额", "本期销货净额（= 本期销货额 − 本期销退额）"),
            // entity.purchasesalesinventory.netsalesamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netsalesamount", "zh-HK", "本期销货净额_hk", "本期销货净额（= 本期销货额 − 本期销退额）"),

            // entity.purchasesalesinventory.netissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netissueqty", "en-US", "本期领料净量_us", "本期领料净量（= 本期领料量 − 本期退料量）"),
            // entity.purchasesalesinventory.netissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netissueqty", "ja-JP", "本期领料净量_jp", "本期领料净量（= 本期领料量 − 本期退料量）"),
            // entity.purchasesalesinventory.netissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netissueqty", "zh-CN", "本期领料净量", "本期领料净量（= 本期领料量 − 本期退料量）"),
            // entity.purchasesalesinventory.netissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netissueqty", "zh-HK", "本期领料净量_hk", "本期领料净量（= 本期领料量 − 本期退料量）"),

            // entity.purchasesalesinventory.netissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netissueamount", "en-US", "本期领料净额_us", "本期领料净额（= 本期领料额 − 本期退料额）"),
            // entity.purchasesalesinventory.netissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netissueamount", "ja-JP", "本期领料净额_jp", "本期领料净额（= 本期领料额 − 本期退料额）"),
            // entity.purchasesalesinventory.netissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netissueamount", "zh-CN", "本期领料净额", "本期领料净额（= 本期领料额 − 本期退料额）"),
            // entity.purchasesalesinventory.netissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netissueamount", "zh-HK", "本期领料净额_hk", "本期领料净额（= 本期领料额 − 本期退料额）"),

            // entity.purchasesalesinventory.nettransferqty
            new CultureLineSeedItem("entity.purchasesalesinventory.nettransferqty", "en-US", "本期调拨净量_us", "本期调拨净量（= 本期调拨入量 − 本期调拨出量）"),
            // entity.purchasesalesinventory.nettransferqty
            new CultureLineSeedItem("entity.purchasesalesinventory.nettransferqty", "ja-JP", "本期调拨净量_jp", "本期调拨净量（= 本期调拨入量 − 本期调拨出量）"),
            // entity.purchasesalesinventory.nettransferqty
            new CultureLineSeedItem("entity.purchasesalesinventory.nettransferqty", "zh-CN", "本期调拨净量", "本期调拨净量（= 本期调拨入量 − 本期调拨出量）"),
            // entity.purchasesalesinventory.nettransferqty
            new CultureLineSeedItem("entity.purchasesalesinventory.nettransferqty", "zh-HK", "本期调拨净量_hk", "本期调拨净量（= 本期调拨入量 − 本期调拨出量）"),

            // entity.purchasesalesinventory.nettransferamount
            new CultureLineSeedItem("entity.purchasesalesinventory.nettransferamount", "en-US", "本期调拨净额_us", "本期调拨净额（= 本期调拨入额 − 本期调拨出额）"),
            // entity.purchasesalesinventory.nettransferamount
            new CultureLineSeedItem("entity.purchasesalesinventory.nettransferamount", "ja-JP", "本期调拨净额_jp", "本期调拨净额（= 本期调拨入额 − 本期调拨出额）"),
            // entity.purchasesalesinventory.nettransferamount
            new CultureLineSeedItem("entity.purchasesalesinventory.nettransferamount", "zh-CN", "本期调拨净额", "本期调拨净额（= 本期调拨入额 − 本期调拨出额）"),
            // entity.purchasesalesinventory.nettransferamount
            new CultureLineSeedItem("entity.purchasesalesinventory.nettransferamount", "zh-HK", "本期调拨净额_hk", "本期调拨净额（= 本期调拨入额 − 本期调拨出额）"),

            // entity.purchasesalesinventory.netadjustqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netadjustqty", "en-US", "本期调整净量_us", "本期调整净量（= 本期调整入量 − 本期调整出量）"),
            // entity.purchasesalesinventory.netadjustqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netadjustqty", "ja-JP", "本期调整净量_jp", "本期调整净量（= 本期调整入量 − 本期调整出量）"),
            // entity.purchasesalesinventory.netadjustqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netadjustqty", "zh-CN", "本期调整净量", "本期调整净量（= 本期调整入量 − 本期调整出量）"),
            // entity.purchasesalesinventory.netadjustqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netadjustqty", "zh-HK", "本期调整净量_hk", "本期调整净量（= 本期调整入量 − 本期调整出量）"),

            // entity.purchasesalesinventory.netadjustamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netadjustamount", "en-US", "本期调整净额_us", "本期调整净额（= 本期调整入额 − 本期调整出额）"),
            // entity.purchasesalesinventory.netadjustamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netadjustamount", "ja-JP", "本期调整净额_jp", "本期调整净额（= 本期调整入额 − 本期调整出额）"),
            // entity.purchasesalesinventory.netadjustamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netadjustamount", "zh-CN", "本期调整净额", "本期调整净额（= 本期调整入额 − 本期调整出额）"),
            // entity.purchasesalesinventory.netadjustamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netadjustamount", "zh-HK", "本期调整净额_hk", "本期调整净额（= 本期调整入额 − 本期调整出额）"),

            // entity.purchasesalesinventory.netinventoryqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netinventoryqty", "en-US", "本期库存净量_us", "本期库存净量（= 期末库存量 − 期初库存量）"),
            // entity.purchasesalesinventory.netinventoryqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netinventoryqty", "ja-JP", "本期库存净量_jp", "本期库存净量（= 期末库存量 − 期初库存量）"),
            // entity.purchasesalesinventory.netinventoryqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netinventoryqty", "zh-CN", "本期库存净量", "本期库存净量（= 期末库存量 − 期初库存量）"),
            // entity.purchasesalesinventory.netinventoryqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netinventoryqty", "zh-HK", "本期库存净量_hk", "本期库存净量（= 期末库存量 − 期初库存量）"),

            // entity.purchasesalesinventory.netinventoryamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netinventoryamount", "en-US", "本期库存净额_us", "本期库存净额（= 期末库存额 − 期初库存额）"),
            // entity.purchasesalesinventory.netinventoryamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netinventoryamount", "ja-JP", "本期库存净额_jp", "本期库存净额（= 期末库存额 − 期初库存额）"),
            // entity.purchasesalesinventory.netinventoryamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netinventoryamount", "zh-CN", "本期库存净额", "本期库存净额（= 期末库存额 − 期初库存额）"),
            // entity.purchasesalesinventory.netinventoryamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netinventoryamount", "zh-HK", "本期库存净额_hk", "本期库存净额（= 期末库存额 − 期初库存额）"),

            // entity.purchasesalesinventory.netpurchaseqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netpurchaseqty", "en-US", "本期采购净量_us", "本期采购净量"),
            // entity.purchasesalesinventory.netpurchaseqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netpurchaseqty", "ja-JP", "本期采购净量_jp", "本期采购净量"),
            // entity.purchasesalesinventory.netpurchaseqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netpurchaseqty", "zh-CN", "本期采购净量", "本期采购净量"),
            // entity.purchasesalesinventory.netpurchaseqty
            new CultureLineSeedItem("entity.purchasesalesinventory.netpurchaseqty", "zh-HK", "本期采购净量_hk", "本期采购净量"),

            // entity.purchasesalesinventory.netpurchaseamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netpurchaseamount", "en-US", "本期采购净额_us", "本期采购净额"),
            // entity.purchasesalesinventory.netpurchaseamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netpurchaseamount", "ja-JP", "本期采购净额_jp", "本期采购净额"),
            // entity.purchasesalesinventory.netpurchaseamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netpurchaseamount", "zh-CN", "本期采购净额", "本期采购净额"),
            // entity.purchasesalesinventory.netpurchaseamount
            new CultureLineSeedItem("entity.purchasesalesinventory.netpurchaseamount", "zh-HK", "本期采购净额_hk", "本期采购净额"),

            // entity.purchasesalesinventory.purchaseinboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.purchaseinboundqty", "en-US", "本期采购入库量_us", "本期采购入库量"),
            // entity.purchasesalesinventory.purchaseinboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.purchaseinboundqty", "ja-JP", "本期采购入库量_jp", "本期采购入库量"),
            // entity.purchasesalesinventory.purchaseinboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.purchaseinboundqty", "zh-CN", "本期采购入库量", "本期采购入库量"),
            // entity.purchasesalesinventory.purchaseinboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.purchaseinboundqty", "zh-HK", "本期采购入库量_hk", "本期采购入库量"),

            // entity.purchasesalesinventory.purchaseinboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.purchaseinboundamount", "en-US", "本期采购入库额_us", "本期采购入库额"),
            // entity.purchasesalesinventory.purchaseinboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.purchaseinboundamount", "ja-JP", "本期采购入库额_jp", "本期采购入库额"),
            // entity.purchasesalesinventory.purchaseinboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.purchaseinboundamount", "zh-CN", "本期采购入库额", "本期采购入库额"),
            // entity.purchasesalesinventory.purchaseinboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.purchaseinboundamount", "zh-HK", "本期采购入库额_hk", "本期采购入库额"),

            // entity.purchasesalesinventory.productioninboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.productioninboundqty", "en-US", "本期工单入库量_us", "本期工单入库量"),
            // entity.purchasesalesinventory.productioninboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.productioninboundqty", "ja-JP", "本期工单入库量_jp", "本期工单入库量"),
            // entity.purchasesalesinventory.productioninboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.productioninboundqty", "zh-CN", "本期工单入库量", "本期工单入库量"),
            // entity.purchasesalesinventory.productioninboundqty
            new CultureLineSeedItem("entity.purchasesalesinventory.productioninboundqty", "zh-HK", "本期工单入库量_hk", "本期工单入库量"),

            // entity.purchasesalesinventory.productioninboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.productioninboundamount", "en-US", "本期工单入库额_us", "本期工单入库额"),
            // entity.purchasesalesinventory.productioninboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.productioninboundamount", "ja-JP", "本期工单入库额_jp", "本期工单入库额"),
            // entity.purchasesalesinventory.productioninboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.productioninboundamount", "zh-CN", "本期工单入库额", "本期工单入库额"),
            // entity.purchasesalesinventory.productioninboundamount
            new CultureLineSeedItem("entity.purchasesalesinventory.productioninboundamount", "zh-HK", "本期工单入库额_hk", "本期工单入库额"),

            // entity.purchasesalesinventory.stockissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.stockissueqty", "en-US", "本期库存领料量_us", "本期库存领料量"),
            // entity.purchasesalesinventory.stockissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.stockissueqty", "ja-JP", "本期库存领料量_jp", "本期库存领料量"),
            // entity.purchasesalesinventory.stockissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.stockissueqty", "zh-CN", "本期库存领料量", "本期库存领料量"),
            // entity.purchasesalesinventory.stockissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.stockissueqty", "zh-HK", "本期库存领料量_hk", "本期库存领料量"),

            // entity.purchasesalesinventory.stockissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.stockissueamount", "en-US", "本期库存领料额_us", "本期库存领料额"),
            // entity.purchasesalesinventory.stockissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.stockissueamount", "ja-JP", "本期库存领料额_jp", "本期库存领料额"),
            // entity.purchasesalesinventory.stockissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.stockissueamount", "zh-CN", "本期库存领料额", "本期库存领料额"),
            // entity.purchasesalesinventory.stockissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.stockissueamount", "zh-HK", "本期库存领料额_hk", "本期库存领料额"),

            // entity.purchasesalesinventory.productionissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.productionissueqty", "en-US", "本期工单领料量_us", "本期工单领料量"),
            // entity.purchasesalesinventory.productionissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.productionissueqty", "ja-JP", "本期工单领料量_jp", "本期工单领料量"),
            // entity.purchasesalesinventory.productionissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.productionissueqty", "zh-CN", "本期工单领料量", "本期工单领料量"),
            // entity.purchasesalesinventory.productionissueqty
            new CultureLineSeedItem("entity.purchasesalesinventory.productionissueqty", "zh-HK", "本期工单领料量_hk", "本期工单领料量"),

            // entity.purchasesalesinventory.productionissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.productionissueamount", "en-US", "本期工单领料额_us", "本期工单领料额"),
            // entity.purchasesalesinventory.productionissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.productionissueamount", "ja-JP", "本期工单领料额_jp", "本期工单领料额"),
            // entity.purchasesalesinventory.productionissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.productionissueamount", "zh-CN", "本期工单领料额", "本期工单领料额"),
            // entity.purchasesalesinventory.productionissueamount
            new CultureLineSeedItem("entity.purchasesalesinventory.productionissueamount", "zh-HK", "本期工单领料额_hk", "本期工单领料额"),

            // entity.purchasesalesinventory.purchasevariance
            new CultureLineSeedItem("entity.purchasesalesinventory.purchasevariance", "en-US", "采购差异_us", "采购差异（采购价格/数量成本差异）"),
            // entity.purchasesalesinventory.purchasevariance
            new CultureLineSeedItem("entity.purchasesalesinventory.purchasevariance", "ja-JP", "采购差异_jp", "采购差异（采购价格/数量成本差异）"),
            // entity.purchasesalesinventory.purchasevariance
            new CultureLineSeedItem("entity.purchasesalesinventory.purchasevariance", "zh-CN", "采购差异", "采购差异（采购价格/数量成本差异）"),
            // entity.purchasesalesinventory.purchasevariance
            new CultureLineSeedItem("entity.purchasesalesinventory.purchasevariance", "zh-HK", "采购差异_hk", "采购差异（采购价格/数量成本差异）"),

            // entity.purchasesalesinventory.productionvariance
            new CultureLineSeedItem("entity.purchasesalesinventory.productionvariance", "en-US", "生产差异_us", "生产差异（工单入库/领用成本差异）"),
            // entity.purchasesalesinventory.productionvariance
            new CultureLineSeedItem("entity.purchasesalesinventory.productionvariance", "ja-JP", "生产差异_jp", "生产差异（工单入库/领用成本差异）"),
            // entity.purchasesalesinventory.productionvariance
            new CultureLineSeedItem("entity.purchasesalesinventory.productionvariance", "zh-CN", "生产差异", "生产差异（工单入库/领用成本差异）"),
            // entity.purchasesalesinventory.productionvariance
            new CultureLineSeedItem("entity.purchasesalesinventory.productionvariance", "zh-HK", "生产差异_hk", "生产差异（工单入库/领用成本差异）"),

            // entity.purchasesalesinventory.salesvariance
            new CultureLineSeedItem("entity.purchasesalesinventory.salesvariance", "en-US", "销货差异_us", "销货差异（销货出库成本差异）"),
            // entity.purchasesalesinventory.salesvariance
            new CultureLineSeedItem("entity.purchasesalesinventory.salesvariance", "ja-JP", "销货差异_jp", "销货差异（销货出库成本差异）"),
            // entity.purchasesalesinventory.salesvariance
            new CultureLineSeedItem("entity.purchasesalesinventory.salesvariance", "zh-CN", "销货差异", "销货差异（销货出库成本差异）"),
            // entity.purchasesalesinventory.salesvariance
            new CultureLineSeedItem("entity.purchasesalesinventory.salesvariance", "zh-HK", "销货差异_hk", "销货差异（销货出库成本差异）"),

            // entity.purchasesalesinventory.othervariance
            new CultureLineSeedItem("entity.purchasesalesinventory.othervariance", "en-US", "其他差异_us", "其他差异"),
            // entity.purchasesalesinventory.othervariance
            new CultureLineSeedItem("entity.purchasesalesinventory.othervariance", "ja-JP", "其他差异_jp", "其他差异"),
            // entity.purchasesalesinventory.othervariance
            new CultureLineSeedItem("entity.purchasesalesinventory.othervariance", "zh-CN", "其他差异", "其他差异"),
            // entity.purchasesalesinventory.othervariance
            new CultureLineSeedItem("entity.purchasesalesinventory.othervariance", "zh-HK", "其他差异_hk", "其他差异"),

            // entity.purchasesalesinventory.currencycode
            new CultureLineSeedItem("entity.purchasesalesinventory.currencycode", "en-US", "币种_us", "币种（字典 accounting_financial_currency_code；ISO 4217）"),
            // entity.purchasesalesinventory.currencycode
            new CultureLineSeedItem("entity.purchasesalesinventory.currencycode", "ja-JP", "币种_jp", "币种（字典 accounting_financial_currency_code；ISO 4217）"),
            // entity.purchasesalesinventory.currencycode
            new CultureLineSeedItem("entity.purchasesalesinventory.currencycode", "zh-CN", "币种", "币种（字典 accounting_financial_currency_code；ISO 4217）"),
            // entity.purchasesalesinventory.currencycode
            new CultureLineSeedItem("entity.purchasesalesinventory.currencycode", "zh-HK", "币种_hk", "币种（字典 accounting_financial_currency_code；ISO 4217）"),

            // entity.purchasesalesinventory.sortorder
            new CultureLineSeedItem("entity.purchasesalesinventory.sortorder", "en-US", "排序号_us", "排序号（回填；越小越靠前）"),
            // entity.purchasesalesinventory.sortorder
            new CultureLineSeedItem("entity.purchasesalesinventory.sortorder", "ja-JP", "排序号_jp", "排序号（回填；越小越靠前）"),
            // entity.purchasesalesinventory.sortorder
            new CultureLineSeedItem("entity.purchasesalesinventory.sortorder", "zh-CN", "排序号", "排序号（回填；越小越靠前）"),
            // entity.purchasesalesinventory.sortorder
            new CultureLineSeedItem("entity.purchasesalesinventory.sortorder", "zh-HK", "排序号_hk", "排序号（回填；越小越靠前）"),

            // entity.purchasesalesinventory.psistatus
            new CultureLineSeedItem("entity.purchasesalesinventory.psistatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；1=启用，0=停用）"),
            // entity.purchasesalesinventory.psistatus
            new CultureLineSeedItem("entity.purchasesalesinventory.psistatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；1=启用，0=停用）"),
            // entity.purchasesalesinventory.psistatus
            new CultureLineSeedItem("entity.purchasesalesinventory.psistatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；1=启用，0=停用）"),
            // entity.purchasesalesinventory.psistatus
            new CultureLineSeedItem("entity.purchasesalesinventory.psistatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；1=启用，0=停用）"),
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
        cultureLine.ResourceGroup = "Financial";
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
