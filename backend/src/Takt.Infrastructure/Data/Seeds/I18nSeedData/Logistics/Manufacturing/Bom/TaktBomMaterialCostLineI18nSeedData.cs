// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom
// 文件名称：TaktBomMaterialCostLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktBomMaterialCostLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktBomMaterialCostLine 实体国际化翻译种子（键前缀 entity.bommaterialcostline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktBomMaterialCostLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktBomMaterialCostLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 bommaterialcostline 实体翻译...", tenantCode);

        foreach (var item in GetBomMaterialCostLineTranslations())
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

        TaktLogger.Information("TaktBomMaterialCostLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktBomMaterialCostLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.bommaterialcostline._self / entity.bommaterialcostline.{{field}}；ResourceGroup=Bom；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetBomMaterialCostLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.bommaterialcostline._self
            new CultureLineSeedItem("entity.bommaterialcostline._self", "en-US", "Bom Material Cost Line Information_us", "实体名称"),
            // entity.bommaterialcostline._self
            new CultureLineSeedItem("entity.bommaterialcostline._self", "ja-JP", "BOM 物料成本明细行信息_jp", "实体名称"),
            // entity.bommaterialcostline._self
            new CultureLineSeedItem("entity.bommaterialcostline._self", "zh-CN", "BOM 物料成本明细行信息", "实体名称"),
            // entity.bommaterialcostline._self
            new CultureLineSeedItem("entity.bommaterialcostline._self", "zh-HK", "BOM 物料成本明细行信息_hk", "实体名称"),

            // entity.bommaterialcostline.bomlevel
            new CultureLineSeedItem("entity.bommaterialcostline.bomlevel", "en-US", "层级_us", "层级（BOM 展开层级，如 01/02）"),
            // entity.bommaterialcostline.bomlevel
            new CultureLineSeedItem("entity.bommaterialcostline.bomlevel", "ja-JP", "层级_jp", "层级（BOM 展开层级，如 01/02）"),
            // entity.bommaterialcostline.bomlevel
            new CultureLineSeedItem("entity.bommaterialcostline.bomlevel", "zh-CN", "层级", "层级（BOM 展开层级，如 01/02）"),
            // entity.bommaterialcostline.bomlevel
            new CultureLineSeedItem("entity.bommaterialcostline.bomlevel", "zh-HK", "层级_hk", "层级（BOM 展开层级，如 01/02）"),

            // entity.bommaterialcostline.bomitemcode
            new CultureLineSeedItem("entity.bommaterialcostline.bomitemcode", "en-US", "BOM项目号_us", "BOM 项目号（子件行项目号，如 0010）"),
            // entity.bommaterialcostline.bomitemcode
            new CultureLineSeedItem("entity.bommaterialcostline.bomitemcode", "ja-JP", "BOM项目号_jp", "BOM 项目号（子件行项目号，如 0010）"),
            // entity.bommaterialcostline.bomitemcode
            new CultureLineSeedItem("entity.bommaterialcostline.bomitemcode", "zh-CN", "BOM项目号", "BOM 项目号（子件行项目号，如 0010）"),
            // entity.bommaterialcostline.bomitemcode
            new CultureLineSeedItem("entity.bommaterialcostline.bomitemcode", "zh-HK", "BOM项目号_hk", "BOM 项目号（子件行项目号，如 0010）"),

            // entity.bommaterialcostline.productcode
            new CultureLineSeedItem("entity.bommaterialcostline.productcode", "en-US", "产品编码_us", "产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位"),
            // entity.bommaterialcostline.productcode
            new CultureLineSeedItem("entity.bommaterialcostline.productcode", "ja-JP", "产品编码_jp", "产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位"),
            // entity.bommaterialcostline.productcode
            new CultureLineSeedItem("entity.bommaterialcostline.productcode", "zh-CN", "产品编码", "产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位"),
            // entity.bommaterialcostline.productcode
            new CultureLineSeedItem("entity.bommaterialcostline.productcode", "zh-HK", "产品编码_hk", "产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位"),

            // entity.bommaterialcostline.linenumber
            new CultureLineSeedItem("entity.bommaterialcostline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.bommaterialcostline.linenumber
            new CultureLineSeedItem("entity.bommaterialcostline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.bommaterialcostline.linenumber
            new CultureLineSeedItem("entity.bommaterialcostline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.bommaterialcostline.linenumber
            new CultureLineSeedItem("entity.bommaterialcostline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.bommaterialcostline.productdescription
            new CultureLineSeedItem("entity.bommaterialcostline.productdescription", "en-US", "产品描述_us", "产品描述"),
            // entity.bommaterialcostline.productdescription
            new CultureLineSeedItem("entity.bommaterialcostline.productdescription", "ja-JP", "产品描述_jp", "产品描述"),
            // entity.bommaterialcostline.productdescription
            new CultureLineSeedItem("entity.bommaterialcostline.productdescription", "zh-CN", "产品描述", "产品描述"),
            // entity.bommaterialcostline.productdescription
            new CultureLineSeedItem("entity.bommaterialcostline.productdescription", "zh-HK", "产品描述_hk", "产品描述"),

            // entity.bommaterialcostline.componentcode
            new CultureLineSeedItem("entity.bommaterialcostline.componentcode", "en-US", "组件编码_us", "组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位"),
            // entity.bommaterialcostline.componentcode
            new CultureLineSeedItem("entity.bommaterialcostline.componentcode", "ja-JP", "组件编码_jp", "组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位"),
            // entity.bommaterialcostline.componentcode
            new CultureLineSeedItem("entity.bommaterialcostline.componentcode", "zh-CN", "组件编码", "组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位"),
            // entity.bommaterialcostline.componentcode
            new CultureLineSeedItem("entity.bommaterialcostline.componentcode", "zh-HK", "组件编码_hk", "组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位"),

            // entity.bommaterialcostline.componentdescription
            new CultureLineSeedItem("entity.bommaterialcostline.componentdescription", "en-US", "组件描述_us", "组件描述"),
            // entity.bommaterialcostline.componentdescription
            new CultureLineSeedItem("entity.bommaterialcostline.componentdescription", "ja-JP", "组件描述_jp", "组件描述"),
            // entity.bommaterialcostline.componentdescription
            new CultureLineSeedItem("entity.bommaterialcostline.componentdescription", "zh-CN", "组件描述", "组件描述"),
            // entity.bommaterialcostline.componentdescription
            new CultureLineSeedItem("entity.bommaterialcostline.componentdescription", "zh-HK", "组件描述_hk", "组件描述"),

            // entity.bommaterialcostline.componentquantity
            new CultureLineSeedItem("entity.bommaterialcostline.componentquantity", "en-US", "组件数量_us", "组件数量"),
            // entity.bommaterialcostline.componentquantity
            new CultureLineSeedItem("entity.bommaterialcostline.componentquantity", "ja-JP", "组件数量_jp", "组件数量"),
            // entity.bommaterialcostline.componentquantity
            new CultureLineSeedItem("entity.bommaterialcostline.componentquantity", "zh-CN", "组件数量", "组件数量"),
            // entity.bommaterialcostline.componentquantity
            new CultureLineSeedItem("entity.bommaterialcostline.componentquantity", "zh-HK", "组件数量_hk", "组件数量"),

            // entity.bommaterialcostline.batchindicator
            new CultureLineSeedItem("entity.bommaterialcostline.batchindicator", "en-US", "批量标识_us", "批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）"),
            // entity.bommaterialcostline.batchindicator
            new CultureLineSeedItem("entity.bommaterialcostline.batchindicator", "ja-JP", "批量标识_jp", "批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）"),
            // entity.bommaterialcostline.batchindicator
            new CultureLineSeedItem("entity.bommaterialcostline.batchindicator", "zh-CN", "批量标识", "批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）"),
            // entity.bommaterialcostline.batchindicator
            new CultureLineSeedItem("entity.bommaterialcostline.batchindicator", "zh-HK", "批量标识_hk", "批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）"),

            // entity.bommaterialcostline.productionrelated
            new CultureLineSeedItem("entity.bommaterialcostline.productionrelated", "en-US", "生产相关_us", "生产相关（空或 X）"),
            // entity.bommaterialcostline.productionrelated
            new CultureLineSeedItem("entity.bommaterialcostline.productionrelated", "ja-JP", "生产相关_jp", "生产相关（空或 X）"),
            // entity.bommaterialcostline.productionrelated
            new CultureLineSeedItem("entity.bommaterialcostline.productionrelated", "zh-CN", "生产相关", "生产相关（空或 X）"),
            // entity.bommaterialcostline.productionrelated
            new CultureLineSeedItem("entity.bommaterialcostline.productionrelated", "zh-HK", "生产相关_hk", "生产相关（空或 X）"),

            // entity.bommaterialcostline.pcbsectindicator
            new CultureLineSeedItem("entity.bommaterialcostline.pcbsectindicator", "en-US", "PCB SECT标识_us", "PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）"),
            // entity.bommaterialcostline.pcbsectindicator
            new CultureLineSeedItem("entity.bommaterialcostline.pcbsectindicator", "ja-JP", "PCB SECT标识_jp", "PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）"),
            // entity.bommaterialcostline.pcbsectindicator
            new CultureLineSeedItem("entity.bommaterialcostline.pcbsectindicator", "zh-CN", "PCB SECT标识", "PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）"),
            // entity.bommaterialcostline.pcbsectindicator
            new CultureLineSeedItem("entity.bommaterialcostline.pcbsectindicator", "zh-HK", "PCB SECT标识_hk", "PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）"),

            // entity.bommaterialcostline.purchasetype
            new CultureLineSeedItem("entity.bommaterialcostline.purchasetype", "en-US", "采购类型_us", "采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数"),
            // entity.bommaterialcostline.purchasetype
            new CultureLineSeedItem("entity.bommaterialcostline.purchasetype", "ja-JP", "采购类型_jp", "采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数"),
            // entity.bommaterialcostline.purchasetype
            new CultureLineSeedItem("entity.bommaterialcostline.purchasetype", "zh-CN", "采购类型", "采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数"),
            // entity.bommaterialcostline.purchasetype
            new CultureLineSeedItem("entity.bommaterialcostline.purchasetype", "zh-HK", "采购类型_hk", "采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数"),

            // entity.bommaterialcostline.specialprocurementtype
            new CultureLineSeedItem("entity.bommaterialcostline.specialprocurementtype", "en-US", "特殊采购类_us", "特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）"),
            // entity.bommaterialcostline.specialprocurementtype
            new CultureLineSeedItem("entity.bommaterialcostline.specialprocurementtype", "ja-JP", "特殊采购类_jp", "特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）"),
            // entity.bommaterialcostline.specialprocurementtype
            new CultureLineSeedItem("entity.bommaterialcostline.specialprocurementtype", "zh-CN", "特殊采购类", "特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）"),
            // entity.bommaterialcostline.specialprocurementtype
            new CultureLineSeedItem("entity.bommaterialcostline.specialprocurementtype", "zh-HK", "特殊采购类_hk", "特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）"),

            // entity.bommaterialcostline.profitcentercode
            new CultureLineSeedItem("entity.bommaterialcostline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=Id）"),
            // entity.bommaterialcostline.profitcentercode
            new CultureLineSeedItem("entity.bommaterialcostline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=Id）"),
            // entity.bommaterialcostline.profitcentercode
            new CultureLineSeedItem("entity.bommaterialcostline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=Id）"),
            // entity.bommaterialcostline.profitcentercode
            new CultureLineSeedItem("entity.bommaterialcostline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=Id）"),

            // entity.bommaterialcostline.movingaverageprice
            new CultureLineSeedItem("entity.bommaterialcostline.movingaverageprice", "en-US", "移动平均价_us", "移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）"),
            // entity.bommaterialcostline.movingaverageprice
            new CultureLineSeedItem("entity.bommaterialcostline.movingaverageprice", "ja-JP", "移动平均价_jp", "移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）"),
            // entity.bommaterialcostline.movingaverageprice
            new CultureLineSeedItem("entity.bommaterialcostline.movingaverageprice", "zh-CN", "移动平均价", "移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）"),
            // entity.bommaterialcostline.movingaverageprice
            new CultureLineSeedItem("entity.bommaterialcostline.movingaverageprice", "zh-HK", "移动平均价_hk", "移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）"),

            // entity.bommaterialcostline.movingpriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.movingpriceunit", "en-US", "移动价格单位_us", "移动价格单位"),
            // entity.bommaterialcostline.movingpriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.movingpriceunit", "ja-JP", "移动价格单位_jp", "移动价格单位"),
            // entity.bommaterialcostline.movingpriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.movingpriceunit", "zh-CN", "移动价格单位", "移动价格单位"),
            // entity.bommaterialcostline.movingpriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.movingpriceunit", "zh-HK", "移动价格单位_hk", "移动价格单位"),

            // entity.bommaterialcostline.movingpricecurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.movingpricecurrencycode", "en-US", "移动货币_us", "移动货币（字典 accounting_financial_currency_code；默认 CNY）"),
            // entity.bommaterialcostline.movingpricecurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.movingpricecurrencycode", "ja-JP", "移动货币_jp", "移动货币（字典 accounting_financial_currency_code；默认 CNY）"),
            // entity.bommaterialcostline.movingpricecurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.movingpricecurrencycode", "zh-CN", "移动货币", "移动货币（字典 accounting_financial_currency_code；默认 CNY）"),
            // entity.bommaterialcostline.movingpricecurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.movingpricecurrencycode", "zh-HK", "移动货币_hk", "移动货币（字典 accounting_financial_currency_code；默认 CNY）"),

            // entity.bommaterialcostline.standardprice
            new CultureLineSeedItem("entity.bommaterialcostline.standardprice", "en-US", "标准价格_us", "标准价格（5 位小数）"),
            // entity.bommaterialcostline.standardprice
            new CultureLineSeedItem("entity.bommaterialcostline.standardprice", "ja-JP", "标准价格_jp", "标准价格（5 位小数）"),
            // entity.bommaterialcostline.standardprice
            new CultureLineSeedItem("entity.bommaterialcostline.standardprice", "zh-CN", "标准价格", "标准价格（5 位小数）"),
            // entity.bommaterialcostline.standardprice
            new CultureLineSeedItem("entity.bommaterialcostline.standardprice", "zh-HK", "标准价格_hk", "标准价格（5 位小数）"),

            // entity.bommaterialcostline.standardpriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.standardpriceunit", "en-US", "标准价格单位_us", "标准价格单位"),
            // entity.bommaterialcostline.standardpriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.standardpriceunit", "ja-JP", "标准价格单位_jp", "标准价格单位"),
            // entity.bommaterialcostline.standardpriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.standardpriceunit", "zh-CN", "标准价格单位", "标准价格单位"),
            // entity.bommaterialcostline.standardpriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.standardpriceunit", "zh-HK", "标准价格单位_hk", "标准价格单位"),

            // entity.bommaterialcostline.standardcurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.standardcurrencycode", "en-US", "标准货币_us", "标准货币（字典 accounting_financial_currency_code；默认 CNY）"),
            // entity.bommaterialcostline.standardcurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.standardcurrencycode", "ja-JP", "标准货币_jp", "标准货币（字典 accounting_financial_currency_code；默认 CNY）"),
            // entity.bommaterialcostline.standardcurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.standardcurrencycode", "zh-CN", "标准货币", "标准货币（字典 accounting_financial_currency_code；默认 CNY）"),
            // entity.bommaterialcostline.standardcurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.standardcurrencycode", "zh-HK", "标准货币_hk", "标准货币（字典 accounting_financial_currency_code；默认 CNY）"),

            // entity.bommaterialcostline.purchaseorganization
            new CultureLineSeedItem("entity.bommaterialcostline.purchaseorganization", "en-US", "采购组织_us", "采购组织（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.bommaterialcostline.purchaseorganization
            new CultureLineSeedItem("entity.bommaterialcostline.purchaseorganization", "ja-JP", "采购组织_jp", "采购组织（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.bommaterialcostline.purchaseorganization
            new CultureLineSeedItem("entity.bommaterialcostline.purchaseorganization", "zh-CN", "采购组织", "采购组织（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.bommaterialcostline.purchaseorganization
            new CultureLineSeedItem("entity.bommaterialcostline.purchaseorganization", "zh-HK", "采购组织_hk", "采购组织（选项 TaktPlants/options；DictValue=PlantCode）"),

            // entity.bommaterialcostline.suppliercode
            new CultureLineSeedItem("entity.bommaterialcostline.suppliercode", "en-US", "供应商_us", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.bommaterialcostline.suppliercode
            new CultureLineSeedItem("entity.bommaterialcostline.suppliercode", "ja-JP", "供应商_jp", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.bommaterialcostline.suppliercode
            new CultureLineSeedItem("entity.bommaterialcostline.suppliercode", "zh-CN", "供应商", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.bommaterialcostline.suppliercode
            new CultureLineSeedItem("entity.bommaterialcostline.suppliercode", "zh-HK", "供应商_hk", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.bommaterialcostline.purchasegroup
            new CultureLineSeedItem("entity.bommaterialcostline.purchasegroup", "en-US", "采购组_us", "采购组（选项 TaktPurchaseGroups/options；DictValue=Id）"),
            // entity.bommaterialcostline.purchasegroup
            new CultureLineSeedItem("entity.bommaterialcostline.purchasegroup", "ja-JP", "采购组_jp", "采购组（选项 TaktPurchaseGroups/options；DictValue=Id）"),
            // entity.bommaterialcostline.purchasegroup
            new CultureLineSeedItem("entity.bommaterialcostline.purchasegroup", "zh-CN", "采购组", "采购组（选项 TaktPurchaseGroups/options；DictValue=Id）"),
            // entity.bommaterialcostline.purchasegroup
            new CultureLineSeedItem("entity.bommaterialcostline.purchasegroup", "zh-HK", "采购组_hk", "采购组（选项 TaktPurchaseGroups/options；DictValue=Id）"),

            // entity.bommaterialcostline.netpurchaseprice
            new CultureLineSeedItem("entity.bommaterialcostline.netpurchaseprice", "en-US", "净价_us", "净价（采购价格，5 位小数）"),
            // entity.bommaterialcostline.netpurchaseprice
            new CultureLineSeedItem("entity.bommaterialcostline.netpurchaseprice", "ja-JP", "净价_jp", "净价（采购价格，5 位小数）"),
            // entity.bommaterialcostline.netpurchaseprice
            new CultureLineSeedItem("entity.bommaterialcostline.netpurchaseprice", "zh-CN", "净价", "净价（采购价格，5 位小数）"),
            // entity.bommaterialcostline.netpurchaseprice
            new CultureLineSeedItem("entity.bommaterialcostline.netpurchaseprice", "zh-HK", "净价_hk", "净价（采购价格，5 位小数）"),

            // entity.bommaterialcostline.purchasepriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.purchasepriceunit", "en-US", "采购价格单位_us", "采购价格单位"),
            // entity.bommaterialcostline.purchasepriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.purchasepriceunit", "ja-JP", "采购价格单位_jp", "采购价格单位"),
            // entity.bommaterialcostline.purchasepriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.purchasepriceunit", "zh-CN", "采购价格单位", "采购价格单位"),
            // entity.bommaterialcostline.purchasepriceunit
            new CultureLineSeedItem("entity.bommaterialcostline.purchasepriceunit", "zh-HK", "采购价格单位_hk", "采购价格单位"),

            // entity.bommaterialcostline.purchasecurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.purchasecurrencycode", "en-US", "采购货币_us", "采购货币（字典 accounting_financial_currency_code；默认 CNY）"),
            // entity.bommaterialcostline.purchasecurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.purchasecurrencycode", "ja-JP", "采购货币_jp", "采购货币（字典 accounting_financial_currency_code；默认 CNY）"),
            // entity.bommaterialcostline.purchasecurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.purchasecurrencycode", "zh-CN", "采购货币", "采购货币（字典 accounting_financial_currency_code；默认 CNY）"),
            // entity.bommaterialcostline.purchasecurrencycode
            new CultureLineSeedItem("entity.bommaterialcostline.purchasecurrencycode", "zh-HK", "采购货币_hk", "采购货币（字典 accounting_financial_currency_code；默认 CNY）"),

            // entity.bommaterialcostline.periodcode
            new CultureLineSeedItem("entity.bommaterialcostline.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）"),
            // entity.bommaterialcostline.periodcode
            new CultureLineSeedItem("entity.bommaterialcostline.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）"),
            // entity.bommaterialcostline.periodcode
            new CultureLineSeedItem("entity.bommaterialcostline.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）"),
            // entity.bommaterialcostline.periodcode
            new CultureLineSeedItem("entity.bommaterialcostline.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）"),

            // entity.bommaterialcostline.costingdate
            new CultureLineSeedItem("entity.bommaterialcostline.costingdate", "en-US", "核算日期_us", "核算日期"),
            // entity.bommaterialcostline.costingdate
            new CultureLineSeedItem("entity.bommaterialcostline.costingdate", "ja-JP", "核算日期_jp", "核算日期"),
            // entity.bommaterialcostline.costingdate
            new CultureLineSeedItem("entity.bommaterialcostline.costingdate", "zh-CN", "核算日期", "核算日期"),
            // entity.bommaterialcostline.costingdate
            new CultureLineSeedItem("entity.bommaterialcostline.costingdate", "zh-HK", "核算日期_hk", "核算日期"),

            // entity.bommaterialcostline.bommaterialcostheader
            new CultureLineSeedItem("entity.bommaterialcostline.bommaterialcostheader", "en-US", "材料成本主表_us", "材料成本主表（按产品编码+核算日期关联；同工厂。不存主表 Id）"),
            // entity.bommaterialcostline.bommaterialcostheader
            new CultureLineSeedItem("entity.bommaterialcostline.bommaterialcostheader", "ja-JP", "材料成本主表_jp", "材料成本主表（按产品编码+核算日期关联；同工厂。不存主表 Id）"),
            // entity.bommaterialcostline.bommaterialcostheader
            new CultureLineSeedItem("entity.bommaterialcostline.bommaterialcostheader", "zh-CN", "材料成本主表", "材料成本主表（按产品编码+核算日期关联；同工厂。不存主表 Id）"),
            // entity.bommaterialcostline.bommaterialcostheader
            new CultureLineSeedItem("entity.bommaterialcostline.bommaterialcostheader", "zh-HK", "材料成本主表_hk", "材料成本主表（按产品编码+核算日期关联；同工厂。不存主表 Id）"),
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
