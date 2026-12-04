// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktInventoryProvisionLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktInventoryProvisionLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktInventoryProvisionLine 实体国际化翻译种子（键前缀 entity.inventoryprovisionline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktInventoryProvisionLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktInventoryProvisionLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 inventoryprovisionline 实体翻译...", tenantCode);

        foreach (var item in GetInventoryProvisionLineTranslations())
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

        TaktLogger.Information("TaktInventoryProvisionLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktInventoryProvisionLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.inventoryprovisionline._self / entity.inventoryprovisionline.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetInventoryProvisionLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.inventoryprovisionline._self
            new CultureLineSeedItem("entity.inventoryprovisionline._self", "en-US", "Inventory Provision Line Information_us", "实体名称"),
            // entity.inventoryprovisionline._self
            new CultureLineSeedItem("entity.inventoryprovisionline._self", "ja-JP", "存货跌价准备明细信息_jp", "实体名称"),
            // entity.inventoryprovisionline._self
            new CultureLineSeedItem("entity.inventoryprovisionline._self", "zh-CN", "存货跌价准备明细信息", "实体名称"),
            // entity.inventoryprovisionline._self
            new CultureLineSeedItem("entity.inventoryprovisionline._self", "zh-HK", "存货跌价准备明细信息_hk", "实体名称"),

            // entity.inventoryprovisionline.inventoryprovisionheaderid
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisionheaderid", "en-US", "跌价准备主表ID_us", "存货跌价准备主表ID（主子表关系）"),
            // entity.inventoryprovisionline.inventoryprovisionheaderid
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisionheaderid", "ja-JP", "跌价准备主表ID_jp", "存货跌价准备主表ID（主子表关系）"),
            // entity.inventoryprovisionline.inventoryprovisionheaderid
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisionheaderid", "zh-CN", "跌价准备主表ID", "存货跌价准备主表ID（主子表关系）"),
            // entity.inventoryprovisionline.inventoryprovisionheaderid
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisionheaderid", "zh-HK", "跌价准备主表ID_hk", "存货跌价准备主表ID（主子表关系）"),

            // entity.inventoryprovisionline.inventoryprovisioncode
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisioncode", "en-US", "跌价准备编码_us", "跌价准备编码（冗余，便于查询）"),
            // entity.inventoryprovisionline.inventoryprovisioncode
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisioncode", "ja-JP", "跌价准备编码_jp", "跌价准备编码（冗余，便于查询）"),
            // entity.inventoryprovisionline.inventoryprovisioncode
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisioncode", "zh-CN", "跌价准备编码", "跌价准备编码（冗余，便于查询）"),
            // entity.inventoryprovisionline.inventoryprovisioncode
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisioncode", "zh-HK", "跌价准备编码_hk", "跌价准备编码（冗余，便于查询）"),

            // entity.inventoryprovisionline.linenumber
            new CultureLineSeedItem("entity.inventoryprovisionline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.inventoryprovisionline.linenumber
            new CultureLineSeedItem("entity.inventoryprovisionline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.inventoryprovisionline.linenumber
            new CultureLineSeedItem("entity.inventoryprovisionline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.inventoryprovisionline.linenumber
            new CultureLineSeedItem("entity.inventoryprovisionline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.inventoryprovisionline.itemtype
            new CultureLineSeedItem("entity.inventoryprovisionline.itemtype", "en-US", "物料类型_us", "物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）"),
            // entity.inventoryprovisionline.itemtype
            new CultureLineSeedItem("entity.inventoryprovisionline.itemtype", "ja-JP", "物料类型_jp", "物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）"),
            // entity.inventoryprovisionline.itemtype
            new CultureLineSeedItem("entity.inventoryprovisionline.itemtype", "zh-CN", "物料类型", "物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）"),
            // entity.inventoryprovisionline.itemtype
            new CultureLineSeedItem("entity.inventoryprovisionline.itemtype", "zh-HK", "物料类型_hk", "物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）"),

            // entity.inventoryprovisionline.division
            new CultureLineSeedItem("entity.inventoryprovisionline.division", "en-US", "产品组_us", "产品组（对应对方 Division；与销售产品组同长 Length=2）"),
            // entity.inventoryprovisionline.division
            new CultureLineSeedItem("entity.inventoryprovisionline.division", "ja-JP", "产品组_jp", "产品组（对应对方 Division；与销售产品组同长 Length=2）"),
            // entity.inventoryprovisionline.division
            new CultureLineSeedItem("entity.inventoryprovisionline.division", "zh-CN", "产品组", "产品组（对应对方 Division；与销售产品组同长 Length=2）"),
            // entity.inventoryprovisionline.division
            new CultureLineSeedItem("entity.inventoryprovisionline.division", "zh-HK", "产品组_hk", "产品组（对应对方 Division；与销售产品组同长 Length=2）"),

            // entity.inventoryprovisionline.category
            new CultureLineSeedItem("entity.inventoryprovisionline.category", "en-US", "品类_us", "品类（对应对方 Category）"),
            // entity.inventoryprovisionline.category
            new CultureLineSeedItem("entity.inventoryprovisionline.category", "ja-JP", "品类_jp", "品类（对应对方 Category）"),
            // entity.inventoryprovisionline.category
            new CultureLineSeedItem("entity.inventoryprovisionline.category", "zh-CN", "品类", "品类（对应对方 Category）"),
            // entity.inventoryprovisionline.category
            new CultureLineSeedItem("entity.inventoryprovisionline.category", "zh-HK", "品类_hk", "品类（对应对方 Category）"),

            // entity.inventoryprovisionline.modelgroup
            new CultureLineSeedItem("entity.inventoryprovisionline.modelgroup", "en-US", "机种组_us", "机种组（对应对方 Model Group）"),
            // entity.inventoryprovisionline.modelgroup
            new CultureLineSeedItem("entity.inventoryprovisionline.modelgroup", "ja-JP", "机种组_jp", "机种组（对应对方 Model Group）"),
            // entity.inventoryprovisionline.modelgroup
            new CultureLineSeedItem("entity.inventoryprovisionline.modelgroup", "zh-CN", "机种组", "机种组（对应对方 Model Group）"),
            // entity.inventoryprovisionline.modelgroup
            new CultureLineSeedItem("entity.inventoryprovisionline.modelgroup", "zh-HK", "机种组_hk", "机种组（对应对方 Model Group）"),

            // entity.inventoryprovisionline.materialcode
            new CultureLineSeedItem("entity.inventoryprovisionline.materialcode", "en-US", "物料编码_us", "物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.inventoryprovisionline.materialcode
            new CultureLineSeedItem("entity.inventoryprovisionline.materialcode", "ja-JP", "物料编码_jp", "物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.inventoryprovisionline.materialcode
            new CultureLineSeedItem("entity.inventoryprovisionline.materialcode", "zh-CN", "物料编码", "物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.inventoryprovisionline.materialcode
            new CultureLineSeedItem("entity.inventoryprovisionline.materialcode", "zh-HK", "物料编码_hk", "物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.inventoryprovisionline.materialdescription
            new CultureLineSeedItem("entity.inventoryprovisionline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.inventoryprovisionline.materialdescription
            new CultureLineSeedItem("entity.inventoryprovisionline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.inventoryprovisionline.materialdescription
            new CultureLineSeedItem("entity.inventoryprovisionline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.inventoryprovisionline.materialdescription
            new CultureLineSeedItem("entity.inventoryprovisionline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）"),

            // entity.inventoryprovisionline.modelcode
            new CultureLineSeedItem("entity.inventoryprovisionline.modelcode", "en-US", "机种_us", "机种（对应对方 Model；Length=40）"),
            // entity.inventoryprovisionline.modelcode
            new CultureLineSeedItem("entity.inventoryprovisionline.modelcode", "ja-JP", "机种_jp", "机种（对应对方 Model；Length=40）"),
            // entity.inventoryprovisionline.modelcode
            new CultureLineSeedItem("entity.inventoryprovisionline.modelcode", "zh-CN", "机种", "机种（对应对方 Model；Length=40）"),
            // entity.inventoryprovisionline.modelcode
            new CultureLineSeedItem("entity.inventoryprovisionline.modelcode", "zh-HK", "机种_hk", "机种（对应对方 Model；Length=40）"),

            // entity.inventoryprovisionline.valuation
            new CultureLineSeedItem("entity.inventoryprovisionline.valuation", "en-US", "评估类别_us", "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.inventoryprovisionline.valuation
            new CultureLineSeedItem("entity.inventoryprovisionline.valuation", "ja-JP", "评估类别_jp", "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.inventoryprovisionline.valuation
            new CultureLineSeedItem("entity.inventoryprovisionline.valuation", "zh-CN", "评估类别", "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),
            // entity.inventoryprovisionline.valuation
            new CultureLineSeedItem("entity.inventoryprovisionline.valuation", "zh-HK", "评估类别_hk", "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）"),

            // entity.inventoryprovisionline.unitcode
            new CultureLineSeedItem("entity.inventoryprovisionline.unitcode", "en-US", "计量单位_us", "计量单位"),
            // entity.inventoryprovisionline.unitcode
            new CultureLineSeedItem("entity.inventoryprovisionline.unitcode", "ja-JP", "计量单位_jp", "计量单位"),
            // entity.inventoryprovisionline.unitcode
            new CultureLineSeedItem("entity.inventoryprovisionline.unitcode", "zh-CN", "计量单位", "计量单位"),
            // entity.inventoryprovisionline.unitcode
            new CultureLineSeedItem("entity.inventoryprovisionline.unitcode", "zh-HK", "计量单位_hk", "计量单位"),

            // entity.inventoryprovisionline.stockquantity
            new CultureLineSeedItem("entity.inventoryprovisionline.stockquantity", "en-US", "库存数量_us", "库存数量（对应对方 Inventory Qty；基本单位期末结存）"),
            // entity.inventoryprovisionline.stockquantity
            new CultureLineSeedItem("entity.inventoryprovisionline.stockquantity", "ja-JP", "库存数量_jp", "库存数量（对应对方 Inventory Qty；基本单位期末结存）"),
            // entity.inventoryprovisionline.stockquantity
            new CultureLineSeedItem("entity.inventoryprovisionline.stockquantity", "zh-CN", "库存数量", "库存数量（对应对方 Inventory Qty；基本单位期末结存）"),
            // entity.inventoryprovisionline.stockquantity
            new CultureLineSeedItem("entity.inventoryprovisionline.stockquantity", "zh-HK", "库存数量_hk", "库存数量（对应对方 Inventory Qty；基本单位期末结存）"),

            // entity.inventoryprovisionline.unitcost
            new CultureLineSeedItem("entity.inventoryprovisionline.unitcost", "en-US", "单位成本_us", "单位成本（对应对方 Unit Cost）"),
            // entity.inventoryprovisionline.unitcost
            new CultureLineSeedItem("entity.inventoryprovisionline.unitcost", "ja-JP", "单位成本_jp", "单位成本（对应对方 Unit Cost）"),
            // entity.inventoryprovisionline.unitcost
            new CultureLineSeedItem("entity.inventoryprovisionline.unitcost", "zh-CN", "单位成本", "单位成本（对应对方 Unit Cost）"),
            // entity.inventoryprovisionline.unitcost
            new CultureLineSeedItem("entity.inventoryprovisionline.unitcost", "zh-HK", "单位成本_hk", "单位成本（对应对方 Unit Cost）"),

            // entity.inventoryprovisionline.extendedcost
            new CultureLineSeedItem("entity.inventoryprovisionline.extendedcost", "en-US", "存货成本金额_us", "存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）"),
            // entity.inventoryprovisionline.extendedcost
            new CultureLineSeedItem("entity.inventoryprovisionline.extendedcost", "ja-JP", "存货成本金额_jp", "存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）"),
            // entity.inventoryprovisionline.extendedcost
            new CultureLineSeedItem("entity.inventoryprovisionline.extendedcost", "zh-CN", "存货成本金额", "存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）"),
            // entity.inventoryprovisionline.extendedcost
            new CultureLineSeedItem("entity.inventoryprovisionline.extendedcost", "zh-HK", "存货成本金额_hk", "存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）"),

            // entity.inventoryprovisionline.sellableprice
            new CultureLineSeedItem("entity.inventoryprovisionline.sellableprice", "en-US", "可变现售价_us", "可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）"),
            // entity.inventoryprovisionline.sellableprice
            new CultureLineSeedItem("entity.inventoryprovisionline.sellableprice", "ja-JP", "可变现售价_jp", "可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）"),
            // entity.inventoryprovisionline.sellableprice
            new CultureLineSeedItem("entity.inventoryprovisionline.sellableprice", "zh-CN", "可变现售价", "可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）"),
            // entity.inventoryprovisionline.sellableprice
            new CultureLineSeedItem("entity.inventoryprovisionline.sellableprice", "zh-HK", "可变现售价_hk", "可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）"),

            // entity.inventoryprovisionline.normalqty
            new CultureLineSeedItem("entity.inventoryprovisionline.normalqty", "en-US", "正常库存数量_us", "正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）"),
            // entity.inventoryprovisionline.normalqty
            new CultureLineSeedItem("entity.inventoryprovisionline.normalqty", "ja-JP", "正常库存数量_jp", "正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）"),
            // entity.inventoryprovisionline.normalqty
            new CultureLineSeedItem("entity.inventoryprovisionline.normalqty", "zh-CN", "正常库存数量", "正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）"),
            // entity.inventoryprovisionline.normalqty
            new CultureLineSeedItem("entity.inventoryprovisionline.normalqty", "zh-HK", "正常库存数量_hk", "正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）"),

            // entity.inventoryprovisionline.bstockqty
            new CultureLineSeedItem("entity.inventoryprovisionline.bstockqty", "en-US", "B类库存数量_us", "B类库存数量（对应对方 B-Stock Qty）"),
            // entity.inventoryprovisionline.bstockqty
            new CultureLineSeedItem("entity.inventoryprovisionline.bstockqty", "ja-JP", "B类库存数量_jp", "B类库存数量（对应对方 B-Stock Qty）"),
            // entity.inventoryprovisionline.bstockqty
            new CultureLineSeedItem("entity.inventoryprovisionline.bstockqty", "zh-CN", "B类库存数量", "B类库存数量（对应对方 B-Stock Qty）"),
            // entity.inventoryprovisionline.bstockqty
            new CultureLineSeedItem("entity.inventoryprovisionline.bstockqty", "zh-HK", "B类库存数量_hk", "B类库存数量（对应对方 B-Stock Qty）"),

            // entity.inventoryprovisionline.breserveratio
            new CultureLineSeedItem("entity.inventoryprovisionline.breserveratio", "en-US", "B类计提比例_us", "B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）"),
            // entity.inventoryprovisionline.breserveratio
            new CultureLineSeedItem("entity.inventoryprovisionline.breserveratio", "ja-JP", "B类计提比例_jp", "B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）"),
            // entity.inventoryprovisionline.breserveratio
            new CultureLineSeedItem("entity.inventoryprovisionline.breserveratio", "zh-CN", "B类计提比例", "B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）"),
            // entity.inventoryprovisionline.breserveratio
            new CultureLineSeedItem("entity.inventoryprovisionline.breserveratio", "zh-HK", "B类计提比例_hk", "B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）"),

            // entity.inventoryprovisionline.cstockqty
            new CultureLineSeedItem("entity.inventoryprovisionline.cstockqty", "en-US", "C类库存数量_us", "C类库存数量（对应对方 C-Stock Qty）"),
            // entity.inventoryprovisionline.cstockqty
            new CultureLineSeedItem("entity.inventoryprovisionline.cstockqty", "ja-JP", "C类库存数量_jp", "C类库存数量（对应对方 C-Stock Qty）"),
            // entity.inventoryprovisionline.cstockqty
            new CultureLineSeedItem("entity.inventoryprovisionline.cstockqty", "zh-CN", "C类库存数量", "C类库存数量（对应对方 C-Stock Qty）"),
            // entity.inventoryprovisionline.cstockqty
            new CultureLineSeedItem("entity.inventoryprovisionline.cstockqty", "zh-HK", "C类库存数量_hk", "C类库存数量（对应对方 C-Stock Qty）"),

            // entity.inventoryprovisionline.creserveratio
            new CultureLineSeedItem("entity.inventoryprovisionline.creserveratio", "en-US", "C类计提比例_us", "C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）"),
            // entity.inventoryprovisionline.creserveratio
            new CultureLineSeedItem("entity.inventoryprovisionline.creserveratio", "ja-JP", "C类计提比例_jp", "C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）"),
            // entity.inventoryprovisionline.creserveratio
            new CultureLineSeedItem("entity.inventoryprovisionline.creserveratio", "zh-CN", "C类计提比例", "C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）"),
            // entity.inventoryprovisionline.creserveratio
            new CultureLineSeedItem("entity.inventoryprovisionline.creserveratio", "zh-HK", "C类计提比例_hk", "C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）"),

            // entity.inventoryprovisionline.agingreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.agingreserve", "en-US", "库龄跌价准备_us", "库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）"),
            // entity.inventoryprovisionline.agingreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.agingreserve", "ja-JP", "库龄跌价准备_jp", "库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）"),
            // entity.inventoryprovisionline.agingreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.agingreserve", "zh-CN", "库龄跌价准备", "库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）"),
            // entity.inventoryprovisionline.agingreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.agingreserve", "zh-HK", "库龄跌价准备_hk", "库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）"),

            // entity.inventoryprovisionline.nrvreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.nrvreserve", "en-US", "可变现净值跌价准备_us", "可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）"),
            // entity.inventoryprovisionline.nrvreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.nrvreserve", "ja-JP", "可变现净值跌价准备_jp", "可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）"),
            // entity.inventoryprovisionline.nrvreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.nrvreserve", "zh-CN", "可变现净值跌价准备", "可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）"),
            // entity.inventoryprovisionline.nrvreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.nrvreserve", "zh-HK", "可变现净值跌价准备_hk", "可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）"),

            // entity.inventoryprovisionline.finalreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.finalreserve", "en-US", "最终跌价准备_us", "最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）"),
            // entity.inventoryprovisionline.finalreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.finalreserve", "ja-JP", "最终跌价准备_jp", "最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）"),
            // entity.inventoryprovisionline.finalreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.finalreserve", "zh-CN", "最终跌价准备", "最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）"),
            // entity.inventoryprovisionline.finalreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.finalreserve", "zh-HK", "最终跌价准备_hk", "最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）"),

            // entity.inventoryprovisionline.adjustmentsreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.adjustmentsreserve", "en-US", "调整跌价准备_us", "调整跌价准备（对应对方 Adjustments Reserve）"),
            // entity.inventoryprovisionline.adjustmentsreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.adjustmentsreserve", "ja-JP", "调整跌价准备_jp", "调整跌价准备（对应对方 Adjustments Reserve）"),
            // entity.inventoryprovisionline.adjustmentsreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.adjustmentsreserve", "zh-CN", "调整跌价准备", "调整跌价准备（对应对方 Adjustments Reserve）"),
            // entity.inventoryprovisionline.adjustmentsreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.adjustmentsreserve", "zh-HK", "调整跌价准备_hk", "调整跌价准备（对应对方 Adjustments Reserve）"),

            // entity.inventoryprovisionline.bstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.bstockreserve", "en-US", "B类跌价准备_us", "B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）"),
            // entity.inventoryprovisionline.bstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.bstockreserve", "ja-JP", "B类跌价准备_jp", "B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）"),
            // entity.inventoryprovisionline.bstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.bstockreserve", "zh-CN", "B类跌价准备", "B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）"),
            // entity.inventoryprovisionline.bstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.bstockreserve", "zh-HK", "B类跌价准备_hk", "B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）"),

            // entity.inventoryprovisionline.cstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.cstockreserve", "en-US", "C类跌价准备_us", "C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）"),
            // entity.inventoryprovisionline.cstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.cstockreserve", "ja-JP", "C类跌价准备_jp", "C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）"),
            // entity.inventoryprovisionline.cstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.cstockreserve", "zh-CN", "C类跌价准备", "C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）"),
            // entity.inventoryprovisionline.cstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.cstockreserve", "zh-HK", "C类跌价准备_hk", "C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）"),

            // entity.inventoryprovisionline.totalreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.totalreserve", "en-US", "跌价准备合计_us", "跌价准备合计（对应对方 Total Reserve）"),
            // entity.inventoryprovisionline.totalreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.totalreserve", "ja-JP", "跌价准备合计_jp", "跌价准备合计（对应对方 Total Reserve）"),
            // entity.inventoryprovisionline.totalreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.totalreserve", "zh-CN", "跌价准备合计", "跌价准备合计（对应对方 Total Reserve）"),
            // entity.inventoryprovisionline.totalreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.totalreserve", "zh-HK", "跌价准备合计_hk", "跌价准备合计（对应对方 Total Reserve）"),

            // entity.inventoryprovisionline.currentreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.currentreserve", "en-US", "现有跌价准备_us", "现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）"),
            // entity.inventoryprovisionline.currentreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.currentreserve", "ja-JP", "现有跌价准备_jp", "现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）"),
            // entity.inventoryprovisionline.currentreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.currentreserve", "zh-CN", "现有跌价准备", "现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）"),
            // entity.inventoryprovisionline.currentreserve
            new CultureLineSeedItem("entity.inventoryprovisionline.currentreserve", "zh-HK", "现有跌价准备_hk", "现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）"),

            // entity.inventoryprovisionline.addreserverequired
            new CultureLineSeedItem("entity.inventoryprovisionline.addreserverequired", "en-US", "应补提跌价准备_us", "应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）"),
            // entity.inventoryprovisionline.addreserverequired
            new CultureLineSeedItem("entity.inventoryprovisionline.addreserverequired", "ja-JP", "应补提跌价准备_jp", "应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）"),
            // entity.inventoryprovisionline.addreserverequired
            new CultureLineSeedItem("entity.inventoryprovisionline.addreserverequired", "zh-CN", "应补提跌价准备", "应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）"),
            // entity.inventoryprovisionline.addreserverequired
            new CultureLineSeedItem("entity.inventoryprovisionline.addreserverequired", "zh-HK", "应补提跌价准备_hk", "应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）"),

            // entity.inventoryprovisionline.astockqty1year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty1year", "en-US", "A类1年库龄数量_us", "A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）"),
            // entity.inventoryprovisionline.astockqty1year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty1year", "ja-JP", "A类1年库龄数量_jp", "A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）"),
            // entity.inventoryprovisionline.astockqty1year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty1year", "zh-CN", "A类1年库龄数量", "A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）"),
            // entity.inventoryprovisionline.astockqty1year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty1year", "zh-HK", "A类1年库龄数量_hk", "A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）"),

            // entity.inventoryprovisionline.astockqty2year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty2year", "en-US", "A类2年库龄数量_us", "A类2年库龄数量（对应对方 A-StockQty(2 Year)）"),
            // entity.inventoryprovisionline.astockqty2year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty2year", "ja-JP", "A类2年库龄数量_jp", "A类2年库龄数量（对应对方 A-StockQty(2 Year)）"),
            // entity.inventoryprovisionline.astockqty2year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty2year", "zh-CN", "A类2年库龄数量", "A类2年库龄数量（对应对方 A-StockQty(2 Year)）"),
            // entity.inventoryprovisionline.astockqty2year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty2year", "zh-HK", "A类2年库龄数量_hk", "A类2年库龄数量（对应对方 A-StockQty(2 Year)）"),

            // entity.inventoryprovisionline.astockqty3year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty3year", "en-US", "A类3年库龄数量_us", "A类3年库龄数量（对应对方 A-StockQty(3 Year)）"),
            // entity.inventoryprovisionline.astockqty3year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty3year", "ja-JP", "A类3年库龄数量_jp", "A类3年库龄数量（对应对方 A-StockQty(3 Year)）"),
            // entity.inventoryprovisionline.astockqty3year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty3year", "zh-CN", "A类3年库龄数量", "A类3年库龄数量（对应对方 A-StockQty(3 Year)）"),
            // entity.inventoryprovisionline.astockqty3year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty3year", "zh-HK", "A类3年库龄数量_hk", "A类3年库龄数量（对应对方 A-StockQty(3 Year)）"),

            // entity.inventoryprovisionline.astockqty4year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty4year", "en-US", "A类4年库龄数量_us", "A类4年库龄数量（对应对方 A-StockQty(4 Year)）"),
            // entity.inventoryprovisionline.astockqty4year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty4year", "ja-JP", "A类4年库龄数量_jp", "A类4年库龄数量（对应对方 A-StockQty(4 Year)）"),
            // entity.inventoryprovisionline.astockqty4year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty4year", "zh-CN", "A类4年库龄数量", "A类4年库龄数量（对应对方 A-StockQty(4 Year)）"),
            // entity.inventoryprovisionline.astockqty4year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty4year", "zh-HK", "A类4年库龄数量_hk", "A类4年库龄数量（对应对方 A-StockQty(4 Year)）"),

            // entity.inventoryprovisionline.astockqty5year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty5year", "en-US", "A类5年库龄数量_us", "A类5年库龄数量（对应对方 A-StockQty(5 Year)）"),
            // entity.inventoryprovisionline.astockqty5year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty5year", "ja-JP", "A类5年库龄数量_jp", "A类5年库龄数量（对应对方 A-StockQty(5 Year)）"),
            // entity.inventoryprovisionline.astockqty5year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty5year", "zh-CN", "A类5年库龄数量", "A类5年库龄数量（对应对方 A-StockQty(5 Year)）"),
            // entity.inventoryprovisionline.astockqty5year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty5year", "zh-HK", "A类5年库龄数量_hk", "A类5年库龄数量（对应对方 A-StockQty(5 Year)）"),

            // entity.inventoryprovisionline.astockqty6year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty6year", "en-US", "A类6年库龄数量_us", "A类6年库龄数量（对应对方 A-StockQty(6 Year)）"),
            // entity.inventoryprovisionline.astockqty6year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty6year", "ja-JP", "A类6年库龄数量_jp", "A类6年库龄数量（对应对方 A-StockQty(6 Year)）"),
            // entity.inventoryprovisionline.astockqty6year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty6year", "zh-CN", "A类6年库龄数量", "A类6年库龄数量（对应对方 A-StockQty(6 Year)）"),
            // entity.inventoryprovisionline.astockqty6year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty6year", "zh-HK", "A类6年库龄数量_hk", "A类6年库龄数量（对应对方 A-StockQty(6 Year)）"),

            // entity.inventoryprovisionline.astockqty7year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty7year", "en-US", "A类7年库龄数量_us", "A类7年库龄数量（对应对方 A-StockQty(7 Year)）"),
            // entity.inventoryprovisionline.astockqty7year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty7year", "ja-JP", "A类7年库龄数量_jp", "A类7年库龄数量（对应对方 A-StockQty(7 Year)）"),
            // entity.inventoryprovisionline.astockqty7year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty7year", "zh-CN", "A类7年库龄数量", "A类7年库龄数量（对应对方 A-StockQty(7 Year)）"),
            // entity.inventoryprovisionline.astockqty7year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty7year", "zh-HK", "A类7年库龄数量_hk", "A类7年库龄数量（对应对方 A-StockQty(7 Year)）"),

            // entity.inventoryprovisionline.astockqty8year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty8year", "en-US", "A类8年库龄数量_us", "A类8年库龄数量（对应对方 A-StockQty(8 Year)）"),
            // entity.inventoryprovisionline.astockqty8year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty8year", "ja-JP", "A类8年库龄数量_jp", "A类8年库龄数量（对应对方 A-StockQty(8 Year)）"),
            // entity.inventoryprovisionline.astockqty8year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty8year", "zh-CN", "A类8年库龄数量", "A类8年库龄数量（对应对方 A-StockQty(8 Year)）"),
            // entity.inventoryprovisionline.astockqty8year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty8year", "zh-HK", "A类8年库龄数量_hk", "A类8年库龄数量（对应对方 A-StockQty(8 Year)）"),

            // entity.inventoryprovisionline.astockqty9year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty9year", "en-US", "A类9年库龄数量_us", "A类9年库龄数量（对应对方 A-StockQty(9 Year)）"),
            // entity.inventoryprovisionline.astockqty9year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty9year", "ja-JP", "A类9年库龄数量_jp", "A类9年库龄数量（对应对方 A-StockQty(9 Year)）"),
            // entity.inventoryprovisionline.astockqty9year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty9year", "zh-CN", "A类9年库龄数量", "A类9年库龄数量（对应对方 A-StockQty(9 Year)）"),
            // entity.inventoryprovisionline.astockqty9year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty9year", "zh-HK", "A类9年库龄数量_hk", "A类9年库龄数量（对应对方 A-StockQty(9 Year)）"),

            // entity.inventoryprovisionline.astockqty10year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty10year", "en-US", "A类10年库龄数量_us", "A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）"),
            // entity.inventoryprovisionline.astockqty10year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty10year", "ja-JP", "A类10年库龄数量_jp", "A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）"),
            // entity.inventoryprovisionline.astockqty10year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty10year", "zh-CN", "A类10年库龄数量", "A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）"),
            // entity.inventoryprovisionline.astockqty10year
            new CultureLineSeedItem("entity.inventoryprovisionline.astockqty10year", "zh-HK", "A类10年库龄数量_hk", "A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）"),

            // entity.inventoryprovisionline.reserveamount
            new CultureLineSeedItem("entity.inventoryprovisionline.reserveamount", "en-US", "库龄准备金额_us", "库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）"),
            // entity.inventoryprovisionline.reserveamount
            new CultureLineSeedItem("entity.inventoryprovisionline.reserveamount", "ja-JP", "库龄准备金额_jp", "库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）"),
            // entity.inventoryprovisionline.reserveamount
            new CultureLineSeedItem("entity.inventoryprovisionline.reserveamount", "zh-CN", "库龄准备金额", "库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）"),
            // entity.inventoryprovisionline.reserveamount
            new CultureLineSeedItem("entity.inventoryprovisionline.reserveamount", "zh-HK", "库龄准备金额_hk", "库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）"),

            // entity.inventoryprovisionline.abalance1year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance1year", "en-US", "A类1年库龄余额_us", "A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）"),
            // entity.inventoryprovisionline.abalance1year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance1year", "ja-JP", "A类1年库龄余额_jp", "A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）"),
            // entity.inventoryprovisionline.abalance1year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance1year", "zh-CN", "A类1年库龄余额", "A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）"),
            // entity.inventoryprovisionline.abalance1year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance1year", "zh-HK", "A类1年库龄余额_hk", "A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）"),

            // entity.inventoryprovisionline.abalance2year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance2year", "en-US", "A类2年库龄余额_us", "A类2年库龄余额（对应对方 A-Balance(2Year)）"),
            // entity.inventoryprovisionline.abalance2year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance2year", "ja-JP", "A类2年库龄余额_jp", "A类2年库龄余额（对应对方 A-Balance(2Year)）"),
            // entity.inventoryprovisionline.abalance2year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance2year", "zh-CN", "A类2年库龄余额", "A类2年库龄余额（对应对方 A-Balance(2Year)）"),
            // entity.inventoryprovisionline.abalance2year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance2year", "zh-HK", "A类2年库龄余额_hk", "A类2年库龄余额（对应对方 A-Balance(2Year)）"),

            // entity.inventoryprovisionline.abalance3year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance3year", "en-US", "A类3年库龄余额_us", "A类3年库龄余额（对应对方 A-Balance(3Year)）"),
            // entity.inventoryprovisionline.abalance3year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance3year", "ja-JP", "A类3年库龄余额_jp", "A类3年库龄余额（对应对方 A-Balance(3Year)）"),
            // entity.inventoryprovisionline.abalance3year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance3year", "zh-CN", "A类3年库龄余额", "A类3年库龄余额（对应对方 A-Balance(3Year)）"),
            // entity.inventoryprovisionline.abalance3year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance3year", "zh-HK", "A类3年库龄余额_hk", "A类3年库龄余额（对应对方 A-Balance(3Year)）"),

            // entity.inventoryprovisionline.abalance4year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance4year", "en-US", "A类4年库龄余额_us", "A类4年库龄余额（对应对方 A-Balance(4Year)）"),
            // entity.inventoryprovisionline.abalance4year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance4year", "ja-JP", "A类4年库龄余额_jp", "A类4年库龄余额（对应对方 A-Balance(4Year)）"),
            // entity.inventoryprovisionline.abalance4year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance4year", "zh-CN", "A类4年库龄余额", "A类4年库龄余额（对应对方 A-Balance(4Year)）"),
            // entity.inventoryprovisionline.abalance4year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance4year", "zh-HK", "A类4年库龄余额_hk", "A类4年库龄余额（对应对方 A-Balance(4Year)）"),

            // entity.inventoryprovisionline.abalance5year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance5year", "en-US", "A类5年库龄余额_us", "A类5年库龄余额（对应对方 A-Balance(5Year)）"),
            // entity.inventoryprovisionline.abalance5year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance5year", "ja-JP", "A类5年库龄余额_jp", "A类5年库龄余额（对应对方 A-Balance(5Year)）"),
            // entity.inventoryprovisionline.abalance5year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance5year", "zh-CN", "A类5年库龄余额", "A类5年库龄余额（对应对方 A-Balance(5Year)）"),
            // entity.inventoryprovisionline.abalance5year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance5year", "zh-HK", "A类5年库龄余额_hk", "A类5年库龄余额（对应对方 A-Balance(5Year)）"),

            // entity.inventoryprovisionline.abalance6year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance6year", "en-US", "A类6年库龄余额_us", "A类6年库龄余额（对应对方 A-Balance(6Year)）"),
            // entity.inventoryprovisionline.abalance6year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance6year", "ja-JP", "A类6年库龄余额_jp", "A类6年库龄余额（对应对方 A-Balance(6Year)）"),
            // entity.inventoryprovisionline.abalance6year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance6year", "zh-CN", "A类6年库龄余额", "A类6年库龄余额（对应对方 A-Balance(6Year)）"),
            // entity.inventoryprovisionline.abalance6year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance6year", "zh-HK", "A类6年库龄余额_hk", "A类6年库龄余额（对应对方 A-Balance(6Year)）"),

            // entity.inventoryprovisionline.abalance7year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance7year", "en-US", "A类7年库龄余额_us", "A类7年库龄余额（对应对方 A-Balance(7Year)）"),
            // entity.inventoryprovisionline.abalance7year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance7year", "ja-JP", "A类7年库龄余额_jp", "A类7年库龄余额（对应对方 A-Balance(7Year)）"),
            // entity.inventoryprovisionline.abalance7year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance7year", "zh-CN", "A类7年库龄余额", "A类7年库龄余额（对应对方 A-Balance(7Year)）"),
            // entity.inventoryprovisionline.abalance7year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance7year", "zh-HK", "A类7年库龄余额_hk", "A类7年库龄余额（对应对方 A-Balance(7Year)）"),

            // entity.inventoryprovisionline.abalance8year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance8year", "en-US", "A类8年库龄余额_us", "A类8年库龄余额（对应对方 A-Balance(8Year)）"),
            // entity.inventoryprovisionline.abalance8year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance8year", "ja-JP", "A类8年库龄余额_jp", "A类8年库龄余额（对应对方 A-Balance(8Year)）"),
            // entity.inventoryprovisionline.abalance8year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance8year", "zh-CN", "A类8年库龄余额", "A类8年库龄余额（对应对方 A-Balance(8Year)）"),
            // entity.inventoryprovisionline.abalance8year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance8year", "zh-HK", "A类8年库龄余额_hk", "A类8年库龄余额（对应对方 A-Balance(8Year)）"),

            // entity.inventoryprovisionline.abalance9year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance9year", "en-US", "A类9年库龄余额_us", "A类9年库龄余额（对应对方 A-Balance(9Year)）"),
            // entity.inventoryprovisionline.abalance9year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance9year", "ja-JP", "A类9年库龄余额_jp", "A类9年库龄余额（对应对方 A-Balance(9Year)）"),
            // entity.inventoryprovisionline.abalance9year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance9year", "zh-CN", "A类9年库龄余额", "A类9年库龄余额（对应对方 A-Balance(9Year)）"),
            // entity.inventoryprovisionline.abalance9year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance9year", "zh-HK", "A类9年库龄余额_hk", "A类9年库龄余额（对应对方 A-Balance(9Year)）"),

            // entity.inventoryprovisionline.abalance10year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance10year", "en-US", "A类10年库龄余额_us", "A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）"),
            // entity.inventoryprovisionline.abalance10year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance10year", "ja-JP", "A类10年库龄余额_jp", "A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）"),
            // entity.inventoryprovisionline.abalance10year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance10year", "zh-CN", "A类10年库龄余额", "A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）"),
            // entity.inventoryprovisionline.abalance10year
            new CultureLineSeedItem("entity.inventoryprovisionline.abalance10year", "zh-HK", "A类10年库龄余额_hk", "A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）"),

            // entity.inventoryprovisionline.bbalance
            new CultureLineSeedItem("entity.inventoryprovisionline.bbalance", "en-US", "B类余额_us", "B类余额（对应对方 B-Balance；B 类库存成本金额）"),
            // entity.inventoryprovisionline.bbalance
            new CultureLineSeedItem("entity.inventoryprovisionline.bbalance", "ja-JP", "B类余额_jp", "B类余额（对应对方 B-Balance；B 类库存成本金额）"),
            // entity.inventoryprovisionline.bbalance
            new CultureLineSeedItem("entity.inventoryprovisionline.bbalance", "zh-CN", "B类余额", "B类余额（对应对方 B-Balance；B 类库存成本金额）"),
            // entity.inventoryprovisionline.bbalance
            new CultureLineSeedItem("entity.inventoryprovisionline.bbalance", "zh-HK", "B类余额_hk", "B类余额（对应对方 B-Balance；B 类库存成本金额）"),

            // entity.inventoryprovisionline.cbalance
            new CultureLineSeedItem("entity.inventoryprovisionline.cbalance", "en-US", "C类余额_us", "C类余额（对应对方 C-Balance；C 类库存成本金额）"),
            // entity.inventoryprovisionline.cbalance
            new CultureLineSeedItem("entity.inventoryprovisionline.cbalance", "ja-JP", "C类余额_jp", "C类余额（对应对方 C-Balance；C 类库存成本金额）"),
            // entity.inventoryprovisionline.cbalance
            new CultureLineSeedItem("entity.inventoryprovisionline.cbalance", "zh-CN", "C类余额", "C类余额（对应对方 C-Balance；C 类库存成本金额）"),
            // entity.inventoryprovisionline.cbalance
            new CultureLineSeedItem("entity.inventoryprovisionline.cbalance", "zh-HK", "C类余额_hk", "C类余额（对应对方 C-Balance；C 类库存成本金额）"),

            // entity.inventoryprovisionline.isobsolete
            new CultureLineSeedItem("entity.inventoryprovisionline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.inventoryprovisionline.isobsolete
            new CultureLineSeedItem("entity.inventoryprovisionline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.inventoryprovisionline.isobsolete
            new CultureLineSeedItem("entity.inventoryprovisionline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.inventoryprovisionline.isobsolete
            new CultureLineSeedItem("entity.inventoryprovisionline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.inventoryprovisionline.inventoryprovisionheader
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisionheader", "en-US", "存货跌价准备主表_us", "存货跌价准备主表"),
            // entity.inventoryprovisionline.inventoryprovisionheader
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisionheader", "ja-JP", "存货跌价准备主表_jp", "存货跌价准备主表"),
            // entity.inventoryprovisionline.inventoryprovisionheader
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisionheader", "zh-CN", "存货跌价准备主表", "存货跌价准备主表"),
            // entity.inventoryprovisionline.inventoryprovisionheader
            new CultureLineSeedItem("entity.inventoryprovisionline.inventoryprovisionheader", "zh-HK", "存货跌价准备主表_hk", "存货跌价准备主表"),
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
