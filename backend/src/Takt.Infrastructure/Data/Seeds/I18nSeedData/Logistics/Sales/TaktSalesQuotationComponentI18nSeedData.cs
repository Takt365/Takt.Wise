// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesQuotationComponentI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesQuotationComponent 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales;

/// <summary>
/// TaktSalesQuotationComponent 实体国际化翻译种子（键前缀 entity.salesquotationcomponent.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesQuotationComponentI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesQuotationComponent 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesquotationcomponent 实体翻译...", tenantCode);

        foreach (var item in GetSalesQuotationComponentTranslations())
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

        TaktLogger.Information("TaktSalesQuotationComponent 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesQuotationComponent 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesquotationcomponent._self / entity.salesquotationcomponent.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesQuotationComponentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesquotationcomponent._self
            new CultureLineSeedItem("entity.salesquotationcomponent._self", "en-US", "Sales Quotation Component Information_us", "实体名称"),
            // entity.salesquotationcomponent._self
            new CultureLineSeedItem("entity.salesquotationcomponent._self", "ja-JP", "销售报价 BOM 构成组件快照信息_jp", "实体名称"),
            // entity.salesquotationcomponent._self
            new CultureLineSeedItem("entity.salesquotationcomponent._self", "zh-CN", "销售报价 BOM 构成组件快照信息", "实体名称"),
            // entity.salesquotationcomponent._self
            new CultureLineSeedItem("entity.salesquotationcomponent._self", "zh-HK", "销售报价 BOM 构成组件快照信息_hk", "实体名称"),

            // entity.salesquotationcomponent.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationheaderid", "en-US", "销售报价ID_us", "销售报价主表 Id"),
            // entity.salesquotationcomponent.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationheaderid", "ja-JP", "销售报价ID_jp", "销售报价主表 Id"),
            // entity.salesquotationcomponent.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationheaderid", "zh-CN", "销售报价ID", "销售报价主表 Id"),
            // entity.salesquotationcomponent.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationheaderid", "zh-HK", "销售报价ID_hk", "销售报价主表 Id"),

            // entity.salesquotationcomponent.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationproductid", "en-US", "销售报价产品ID_us", "销售报价成品/半成品行 Id（TaktSalesQuotationProduct）"),
            // entity.salesquotationcomponent.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationproductid", "ja-JP", "销售报价产品ID_jp", "销售报价成品/半成品行 Id（TaktSalesQuotationProduct）"),
            // entity.salesquotationcomponent.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationproductid", "zh-CN", "销售报价产品ID", "销售报价成品/半成品行 Id（TaktSalesQuotationProduct）"),
            // entity.salesquotationcomponent.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationproductid", "zh-HK", "销售报价产品ID_hk", "销售报价成品/半成品行 Id（TaktSalesQuotationProduct）"),

            // entity.salesquotationcomponent.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationcode", "en-US", "销售报价编码_us", "销售报价编码（冗余）"),
            // entity.salesquotationcomponent.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationcode", "ja-JP", "销售报价编码_jp", "销售报价编码（冗余）"),
            // entity.salesquotationcomponent.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationcode", "zh-CN", "销售报价编码", "销售报价编码（冗余）"),
            // entity.salesquotationcomponent.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationcode", "zh-HK", "销售报价编码_hk", "销售报价编码（冗余）"),

            // entity.salesquotationcomponent.linenumber
            new CultureLineSeedItem("entity.salesquotationcomponent.linenumber", "en-US", "行号_us", "行号（直接带入 TaktBomMaterialCostLine.LineNumber；步长 10）"),
            // entity.salesquotationcomponent.linenumber
            new CultureLineSeedItem("entity.salesquotationcomponent.linenumber", "ja-JP", "行号_jp", "行号（直接带入 TaktBomMaterialCostLine.LineNumber；步长 10）"),
            // entity.salesquotationcomponent.linenumber
            new CultureLineSeedItem("entity.salesquotationcomponent.linenumber", "zh-CN", "行号", "行号（直接带入 TaktBomMaterialCostLine.LineNumber；步长 10）"),
            // entity.salesquotationcomponent.linenumber
            new CultureLineSeedItem("entity.salesquotationcomponent.linenumber", "zh-HK", "行号_hk", "行号（直接带入 TaktBomMaterialCostLine.LineNumber；步长 10）"),

            // entity.salesquotationcomponent.bomlevel
            new CultureLineSeedItem("entity.salesquotationcomponent.bomlevel", "en-US", "层级_us", "层级（快照自 TaktBomMaterialCostLine.BomLevel；前导点表示展开深度，如 1、.1、..2）"),
            // entity.salesquotationcomponent.bomlevel
            new CultureLineSeedItem("entity.salesquotationcomponent.bomlevel", "ja-JP", "层级_jp", "层级（快照自 TaktBomMaterialCostLine.BomLevel；前导点表示展开深度，如 1、.1、..2）"),
            // entity.salesquotationcomponent.bomlevel
            new CultureLineSeedItem("entity.salesquotationcomponent.bomlevel", "zh-CN", "层级", "层级（快照自 TaktBomMaterialCostLine.BomLevel；前导点表示展开深度，如 1、.1、..2）"),
            // entity.salesquotationcomponent.bomlevel
            new CultureLineSeedItem("entity.salesquotationcomponent.bomlevel", "zh-HK", "层级_hk", "层级（快照自 TaktBomMaterialCostLine.BomLevel；前导点表示展开深度，如 1、.1、..2）"),

            // entity.salesquotationcomponent.bomitemcode
            new CultureLineSeedItem("entity.salesquotationcomponent.bomitemcode", "en-US", "BOM项目号_us", "BOM 项目号（快照自 TaktBomMaterialCostLine.BomItemCode，如 0010；与层级+行号+组件编码组成业务唯一键）"),
            // entity.salesquotationcomponent.bomitemcode
            new CultureLineSeedItem("entity.salesquotationcomponent.bomitemcode", "ja-JP", "BOM项目号_jp", "BOM 项目号（快照自 TaktBomMaterialCostLine.BomItemCode，如 0010；与层级+行号+组件编码组成业务唯一键）"),
            // entity.salesquotationcomponent.bomitemcode
            new CultureLineSeedItem("entity.salesquotationcomponent.bomitemcode", "zh-CN", "BOM项目号", "BOM 项目号（快照自 TaktBomMaterialCostLine.BomItemCode，如 0010；与层级+行号+组件编码组成业务唯一键）"),
            // entity.salesquotationcomponent.bomitemcode
            new CultureLineSeedItem("entity.salesquotationcomponent.bomitemcode", "zh-HK", "BOM项目号_hk", "BOM 项目号（快照自 TaktBomMaterialCostLine.BomItemCode，如 0010；与层级+行号+组件编码组成业务唯一键）"),

            // entity.salesquotationcomponent.componentcode
            new CultureLineSeedItem("entity.salesquotationcomponent.componentcode", "en-US", "组件编码_us", "组件编码（BOM 子件；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.salesquotationcomponent.componentcode
            new CultureLineSeedItem("entity.salesquotationcomponent.componentcode", "ja-JP", "组件编码_jp", "组件编码（BOM 子件；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.salesquotationcomponent.componentcode
            new CultureLineSeedItem("entity.salesquotationcomponent.componentcode", "zh-CN", "组件编码", "组件编码（BOM 子件；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.salesquotationcomponent.componentcode
            new CultureLineSeedItem("entity.salesquotationcomponent.componentcode", "zh-HK", "组件编码_hk", "组件编码（BOM 子件；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.salesquotationcomponent.componentsharetype
            new CultureLineSeedItem("entity.salesquotationcomponent.componentsharetype", "en-US", "组件标识_us", "组件标识（整棵 BOM 树均落库；0=不参与共通/专用；1=共通；2=专用。判定仅采购件 F：批量空+生产相关=X+PCB空+采购=F+特殊采购空；≥2 成品含同编码=共通）"),
            // entity.salesquotationcomponent.componentsharetype
            new CultureLineSeedItem("entity.salesquotationcomponent.componentsharetype", "ja-JP", "组件标识_jp", "组件标识（整棵 BOM 树均落库；0=不参与共通/专用；1=共通；2=专用。判定仅采购件 F：批量空+生产相关=X+PCB空+采购=F+特殊采购空；≥2 成品含同编码=共通）"),
            // entity.salesquotationcomponent.componentsharetype
            new CultureLineSeedItem("entity.salesquotationcomponent.componentsharetype", "zh-CN", "组件标识", "组件标识（整棵 BOM 树均落库；0=不参与共通/专用；1=共通；2=专用。判定仅采购件 F：批量空+生产相关=X+PCB空+采购=F+特殊采购空；≥2 成品含同编码=共通）"),
            // entity.salesquotationcomponent.componentsharetype
            new CultureLineSeedItem("entity.salesquotationcomponent.componentsharetype", "zh-HK", "组件标识_hk", "组件标识（整棵 BOM 树均落库；0=不参与共通/专用；1=共通；2=专用。判定仅采购件 F：批量空+生产相关=X+PCB空+采购=F+特殊采购空；≥2 成品含同编码=共通）"),

            // entity.salesquotationcomponent.componentdescription
            new CultureLineSeedItem("entity.salesquotationcomponent.componentdescription", "en-US", "组件描述_us", "组件描述"),
            // entity.salesquotationcomponent.componentdescription
            new CultureLineSeedItem("entity.salesquotationcomponent.componentdescription", "ja-JP", "组件描述_jp", "组件描述"),
            // entity.salesquotationcomponent.componentdescription
            new CultureLineSeedItem("entity.salesquotationcomponent.componentdescription", "zh-CN", "组件描述", "组件描述"),
            // entity.salesquotationcomponent.componentdescription
            new CultureLineSeedItem("entity.salesquotationcomponent.componentdescription", "zh-HK", "组件描述_hk", "组件描述"),

            // entity.salesquotationcomponent.componentquantity
            new CultureLineSeedItem("entity.salesquotationcomponent.componentquantity", "en-US", "组件数量_us", "组件数量"),
            // entity.salesquotationcomponent.componentquantity
            new CultureLineSeedItem("entity.salesquotationcomponent.componentquantity", "ja-JP", "组件数量_jp", "组件数量"),
            // entity.salesquotationcomponent.componentquantity
            new CultureLineSeedItem("entity.salesquotationcomponent.componentquantity", "zh-CN", "组件数量", "组件数量"),
            // entity.salesquotationcomponent.componentquantity
            new CultureLineSeedItem("entity.salesquotationcomponent.componentquantity", "zh-HK", "组件数量_hk", "组件数量"),

            // entity.salesquotationcomponent.scraprate
            new CultureLineSeedItem("entity.salesquotationcomponent.scraprate", "en-US", "标准损耗率_us", "标准损耗率（0-100，百分数；材料默认 0.5；与 TaktBillOfMaterialLine.ScrapRate 同语义）"),
            // entity.salesquotationcomponent.scraprate
            new CultureLineSeedItem("entity.salesquotationcomponent.scraprate", "ja-JP", "标准损耗率_jp", "标准损耗率（0-100，百分数；材料默认 0.5；与 TaktBillOfMaterialLine.ScrapRate 同语义）"),
            // entity.salesquotationcomponent.scraprate
            new CultureLineSeedItem("entity.salesquotationcomponent.scraprate", "zh-CN", "标准损耗率", "标准损耗率（0-100，百分数；材料默认 0.5；与 TaktBillOfMaterialLine.ScrapRate 同语义）"),
            // entity.salesquotationcomponent.scraprate
            new CultureLineSeedItem("entity.salesquotationcomponent.scraprate", "zh-HK", "标准损耗率_hk", "标准损耗率（0-100，百分数；材料默认 0.5；与 TaktBillOfMaterialLine.ScrapRate 同语义）"),

            // entity.salesquotationcomponent.actualcomponentquantity
            new CultureLineSeedItem("entity.salesquotationcomponent.actualcomponentquantity", "en-US", "实际组件数量_us", "实际组件数量（组件数量 × (1 + 标准损耗率/100)）"),
            // entity.salesquotationcomponent.actualcomponentquantity
            new CultureLineSeedItem("entity.salesquotationcomponent.actualcomponentquantity", "ja-JP", "实际组件数量_jp", "实际组件数量（组件数量 × (1 + 标准损耗率/100)）"),
            // entity.salesquotationcomponent.actualcomponentquantity
            new CultureLineSeedItem("entity.salesquotationcomponent.actualcomponentquantity", "zh-CN", "实际组件数量", "实际组件数量（组件数量 × (1 + 标准损耗率/100)）"),
            // entity.salesquotationcomponent.actualcomponentquantity
            new CultureLineSeedItem("entity.salesquotationcomponent.actualcomponentquantity", "zh-HK", "实际组件数量_hk", "实际组件数量（组件数量 × (1 + 标准损耗率/100)）"),

            // entity.salesquotationcomponent.batchindicator
            new CultureLineSeedItem("entity.salesquotationcomponent.batchindicator", "en-US", "批量标识_us", "批量标识（空才参与成本合计；X 排除；快照自 TaktBomMaterialCostLine.BatchIndicator）"),
            // entity.salesquotationcomponent.batchindicator
            new CultureLineSeedItem("entity.salesquotationcomponent.batchindicator", "ja-JP", "批量标识_jp", "批量标识（空才参与成本合计；X 排除；快照自 TaktBomMaterialCostLine.BatchIndicator）"),
            // entity.salesquotationcomponent.batchindicator
            new CultureLineSeedItem("entity.salesquotationcomponent.batchindicator", "zh-CN", "批量标识", "批量标识（空才参与成本合计；X 排除；快照自 TaktBomMaterialCostLine.BatchIndicator）"),
            // entity.salesquotationcomponent.batchindicator
            new CultureLineSeedItem("entity.salesquotationcomponent.batchindicator", "zh-HK", "批量标识_hk", "批量标识（空才参与成本合计；X 排除；快照自 TaktBomMaterialCostLine.BatchIndicator）"),

            // entity.salesquotationcomponent.productionrelated
            new CultureLineSeedItem("entity.salesquotationcomponent.productionrelated", "en-US", "生产相关_us", "生产相关（空或 X；快照自 TaktBomMaterialCostLine.ProductionRelated）"),
            // entity.salesquotationcomponent.productionrelated
            new CultureLineSeedItem("entity.salesquotationcomponent.productionrelated", "ja-JP", "生产相关_jp", "生产相关（空或 X；快照自 TaktBomMaterialCostLine.ProductionRelated）"),
            // entity.salesquotationcomponent.productionrelated
            new CultureLineSeedItem("entity.salesquotationcomponent.productionrelated", "zh-CN", "生产相关", "生产相关（空或 X；快照自 TaktBomMaterialCostLine.ProductionRelated）"),
            // entity.salesquotationcomponent.productionrelated
            new CultureLineSeedItem("entity.salesquotationcomponent.productionrelated", "zh-HK", "生产相关_hk", "生产相关（空或 X；快照自 TaktBomMaterialCostLine.ProductionRelated）"),

            // entity.salesquotationcomponent.pcbsectindicator
            new CultureLineSeedItem("entity.salesquotationcomponent.pcbsectindicator", "en-US", "PCB SECT标识_us", "PCB SECT 标识（空才可参与成本合计；非空排除；快照自 TaktBomMaterialCostLine.PcbSectIndicator）"),
            // entity.salesquotationcomponent.pcbsectindicator
            new CultureLineSeedItem("entity.salesquotationcomponent.pcbsectindicator", "ja-JP", "PCB SECT标识_jp", "PCB SECT 标识（空才可参与成本合计；非空排除；快照自 TaktBomMaterialCostLine.PcbSectIndicator）"),
            // entity.salesquotationcomponent.pcbsectindicator
            new CultureLineSeedItem("entity.salesquotationcomponent.pcbsectindicator", "zh-CN", "PCB SECT标识", "PCB SECT 标识（空才可参与成本合计；非空排除；快照自 TaktBomMaterialCostLine.PcbSectIndicator）"),
            // entity.salesquotationcomponent.pcbsectindicator
            new CultureLineSeedItem("entity.salesquotationcomponent.pcbsectindicator", "zh-HK", "PCB SECT标识_hk", "PCB SECT 标识（空才可参与成本合计；非空排除；快照自 TaktBomMaterialCostLine.PcbSectIndicator）"),

            // entity.salesquotationcomponent.purchasetype
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasetype", "en-US", "采购类型_us", "采购类型（F=外部采购，E=自制生产；快照自 TaktBomMaterialCostLine.PurchaseType）"),
            // entity.salesquotationcomponent.purchasetype
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasetype", "ja-JP", "采购类型_jp", "采购类型（F=外部采购，E=自制生产；快照自 TaktBomMaterialCostLine.PurchaseType）"),
            // entity.salesquotationcomponent.purchasetype
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasetype", "zh-CN", "采购类型", "采购类型（F=外部采购，E=自制生产；快照自 TaktBomMaterialCostLine.PurchaseType）"),
            // entity.salesquotationcomponent.purchasetype
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasetype", "zh-HK", "采购类型_hk", "采购类型（F=外部采购，E=自制生产；快照自 TaktBomMaterialCostLine.PurchaseType）"),

            // entity.salesquotationcomponent.specialprocurementtype
            new CultureLineSeedItem("entity.salesquotationcomponent.specialprocurementtype", "en-US", "特殊采购类_us", "特殊采购类（空才参与成本合计；有值排除；Length=50 与 TaktBomMaterialCostLine.SpecialProcurementType 同长）"),
            // entity.salesquotationcomponent.specialprocurementtype
            new CultureLineSeedItem("entity.salesquotationcomponent.specialprocurementtype", "ja-JP", "特殊采购类_jp", "特殊采购类（空才参与成本合计；有值排除；Length=50 与 TaktBomMaterialCostLine.SpecialProcurementType 同长）"),
            // entity.salesquotationcomponent.specialprocurementtype
            new CultureLineSeedItem("entity.salesquotationcomponent.specialprocurementtype", "zh-CN", "特殊采购类", "特殊采购类（空才参与成本合计；有值排除；Length=50 与 TaktBomMaterialCostLine.SpecialProcurementType 同长）"),
            // entity.salesquotationcomponent.specialprocurementtype
            new CultureLineSeedItem("entity.salesquotationcomponent.specialprocurementtype", "zh-HK", "特殊采购类_hk", "特殊采购类（空才参与成本合计；有值排除；Length=50 与 TaktBomMaterialCostLine.SpecialProcurementType 同长）"),

            // entity.salesquotationcomponent.profitcentercode
            new CultureLineSeedItem("entity.salesquotationcomponent.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；快照自 TaktBomMaterialCostLine.ProfitCenterCode）"),
            // entity.salesquotationcomponent.profitcentercode
            new CultureLineSeedItem("entity.salesquotationcomponent.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；快照自 TaktBomMaterialCostLine.ProfitCenterCode）"),
            // entity.salesquotationcomponent.profitcentercode
            new CultureLineSeedItem("entity.salesquotationcomponent.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；快照自 TaktBomMaterialCostLine.ProfitCenterCode）"),
            // entity.salesquotationcomponent.profitcentercode
            new CultureLineSeedItem("entity.salesquotationcomponent.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；快照自 TaktBomMaterialCostLine.ProfitCenterCode）"),

            // entity.salesquotationcomponent.suppliercode
            new CultureLineSeedItem("entity.salesquotationcomponent.suppliercode", "en-US", "供应商_us", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；快照自 TaktBomMaterialCostLine.SupplierCode）"),
            // entity.salesquotationcomponent.suppliercode
            new CultureLineSeedItem("entity.salesquotationcomponent.suppliercode", "ja-JP", "供应商_jp", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；快照自 TaktBomMaterialCostLine.SupplierCode）"),
            // entity.salesquotationcomponent.suppliercode
            new CultureLineSeedItem("entity.salesquotationcomponent.suppliercode", "zh-CN", "供应商", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；快照自 TaktBomMaterialCostLine.SupplierCode）"),
            // entity.salesquotationcomponent.suppliercode
            new CultureLineSeedItem("entity.salesquotationcomponent.suppliercode", "zh-HK", "供应商_hk", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；快照自 TaktBomMaterialCostLine.SupplierCode）"),

            // entity.salesquotationcomponent.purchasegroup
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasegroup", "en-US", "采购组_us", "采购组（选项 TaktPurchaseGroups/options；DictValue=Id；快照自 TaktBomMaterialCostLine.PurchaseGroup）"),
            // entity.salesquotationcomponent.purchasegroup
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasegroup", "ja-JP", "采购组_jp", "采购组（选项 TaktPurchaseGroups/options；DictValue=Id；快照自 TaktBomMaterialCostLine.PurchaseGroup）"),
            // entity.salesquotationcomponent.purchasegroup
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasegroup", "zh-CN", "采购组", "采购组（选项 TaktPurchaseGroups/options；DictValue=Id；快照自 TaktBomMaterialCostLine.PurchaseGroup）"),
            // entity.salesquotationcomponent.purchasegroup
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasegroup", "zh-HK", "采购组_hk", "采购组（选项 TaktPurchaseGroups/options；DictValue=Id；快照自 TaktBomMaterialCostLine.PurchaseGroup）"),

            // entity.salesquotationcomponent.movingaverageprice
            new CultureLineSeedItem("entity.salesquotationcomponent.movingaverageprice", "en-US", "移动平均价_us", "移动平均价快照"),
            // entity.salesquotationcomponent.movingaverageprice
            new CultureLineSeedItem("entity.salesquotationcomponent.movingaverageprice", "ja-JP", "移动平均价_jp", "移动平均价快照"),
            // entity.salesquotationcomponent.movingaverageprice
            new CultureLineSeedItem("entity.salesquotationcomponent.movingaverageprice", "zh-CN", "移动平均价", "移动平均价快照"),
            // entity.salesquotationcomponent.movingaverageprice
            new CultureLineSeedItem("entity.salesquotationcomponent.movingaverageprice", "zh-HK", "移动平均价_hk", "移动平均价快照"),

            // entity.salesquotationcomponent.movingpriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.movingpriceunit", "en-US", "移动价格单位_us", "移动价格单位（默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationcomponent.movingpriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.movingpriceunit", "ja-JP", "移动价格单位_jp", "移动价格单位（默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationcomponent.movingpriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.movingpriceunit", "zh-CN", "移动价格单位", "移动价格单位（默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationcomponent.movingpriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.movingpriceunit", "zh-HK", "移动价格单位_hk", "移动价格单位（默认 0；重算时 ≤0 按 1 换算）"),

            // entity.salesquotationcomponent.standardprice
            new CultureLineSeedItem("entity.salesquotationcomponent.standardprice", "en-US", "标准价格_us", "标准价格（BOM 暂无独立标准价列时重算用移动平均价兜底写入）"),
            // entity.salesquotationcomponent.standardprice
            new CultureLineSeedItem("entity.salesquotationcomponent.standardprice", "ja-JP", "标准价格_jp", "标准价格（BOM 暂无独立标准价列时重算用移动平均价兜底写入）"),
            // entity.salesquotationcomponent.standardprice
            new CultureLineSeedItem("entity.salesquotationcomponent.standardprice", "zh-CN", "标准价格", "标准价格（BOM 暂无独立标准价列时重算用移动平均价兜底写入）"),
            // entity.salesquotationcomponent.standardprice
            new CultureLineSeedItem("entity.salesquotationcomponent.standardprice", "zh-HK", "标准价格_hk", "标准价格（BOM 暂无独立标准价列时重算用移动平均价兜底写入）"),

            // entity.salesquotationcomponent.standardpriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.standardpriceunit", "en-US", "标准价格单位_us", "标准价格单位（字典 logistics_materials_price_unit_param；与标准价格成对；默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationcomponent.standardpriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.standardpriceunit", "ja-JP", "标准价格单位_jp", "标准价格单位（字典 logistics_materials_price_unit_param；与标准价格成对；默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationcomponent.standardpriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.standardpriceunit", "zh-CN", "标准价格单位", "标准价格单位（字典 logistics_materials_price_unit_param；与标准价格成对；默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationcomponent.standardpriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.standardpriceunit", "zh-HK", "标准价格单位_hk", "标准价格单位（字典 logistics_materials_price_unit_param；与标准价格成对；默认 0；重算时 ≤0 按 1 换算）"),

            // entity.salesquotationcomponent.netpurchaseprice
            new CultureLineSeedItem("entity.salesquotationcomponent.netpurchaseprice", "en-US", "采购价格_us", "采购价格快照（采购净价）"),
            // entity.salesquotationcomponent.netpurchaseprice
            new CultureLineSeedItem("entity.salesquotationcomponent.netpurchaseprice", "ja-JP", "采购价格_jp", "采购价格快照（采购净价）"),
            // entity.salesquotationcomponent.netpurchaseprice
            new CultureLineSeedItem("entity.salesquotationcomponent.netpurchaseprice", "zh-CN", "采购价格", "采购价格快照（采购净价）"),
            // entity.salesquotationcomponent.netpurchaseprice
            new CultureLineSeedItem("entity.salesquotationcomponent.netpurchaseprice", "zh-HK", "采购价格_hk", "采购价格快照（采购净价）"),

            // entity.salesquotationcomponent.purchasepriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasepriceunit", "en-US", "采购价格单位_us", "采购价格单位（默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationcomponent.purchasepriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasepriceunit", "ja-JP", "采购价格单位_jp", "采购价格单位（默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationcomponent.purchasepriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasepriceunit", "zh-CN", "采购价格单位", "采购价格单位（默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationcomponent.purchasepriceunit
            new CultureLineSeedItem("entity.salesquotationcomponent.purchasepriceunit", "zh-HK", "采购价格单位_hk", "采购价格单位（默认 0；重算时 ≤0 按 1 换算）"),

            // entity.salesquotationcomponent.componentmaterialcostmoving
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcostmoving", "en-US", "移动材料成本_us", "移动材料成本（含损耗；单件成品）"),
            // entity.salesquotationcomponent.componentmaterialcostmoving
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcostmoving", "ja-JP", "移动材料成本_jp", "移动材料成本（含损耗；单件成品）"),
            // entity.salesquotationcomponent.componentmaterialcostmoving
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcostmoving", "zh-CN", "移动材料成本", "移动材料成本（含损耗；单件成品）"),
            // entity.salesquotationcomponent.componentmaterialcostmoving
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcostmoving", "zh-HK", "移动材料成本_hk", "移动材料成本（含损耗；单件成品）"),

            // entity.salesquotationcomponent.componentmaterialcoststandard
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcoststandard", "en-US", "标准材料成本_us", "标准材料成本（含损耗；单件成品）"),
            // entity.salesquotationcomponent.componentmaterialcoststandard
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcoststandard", "ja-JP", "标准材料成本_jp", "标准材料成本（含损耗；单件成品）"),
            // entity.salesquotationcomponent.componentmaterialcoststandard
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcoststandard", "zh-CN", "标准材料成本", "标准材料成本（含损耗；单件成品）"),
            // entity.salesquotationcomponent.componentmaterialcoststandard
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcoststandard", "zh-HK", "标准材料成本_hk", "标准材料成本（含损耗；单件成品）"),

            // entity.salesquotationcomponent.componentmaterialcostpurchase
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcostpurchase", "en-US", "采购材料成本_us", "采购材料成本（含损耗；单件成品）"),
            // entity.salesquotationcomponent.componentmaterialcostpurchase
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcostpurchase", "ja-JP", "采购材料成本_jp", "采购材料成本（含损耗；单件成品）"),
            // entity.salesquotationcomponent.componentmaterialcostpurchase
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcostpurchase", "zh-CN", "采购材料成本", "采购材料成本（含损耗；单件成品）"),
            // entity.salesquotationcomponent.componentmaterialcostpurchase
            new CultureLineSeedItem("entity.salesquotationcomponent.componentmaterialcostpurchase", "zh-HK", "采购材料成本_hk", "采购材料成本（含损耗；单件成品）"),

            // entity.salesquotationcomponent.costingdate
            new CultureLineSeedItem("entity.salesquotationcomponent.costingdate", "en-US", "核算日期_us", "BOM 核算日快照（必填；来源 TaktBomMaterialCostLine.CostingDate，BOM 核算日永不为空，写入时直接带入）"),
            // entity.salesquotationcomponent.costingdate
            new CultureLineSeedItem("entity.salesquotationcomponent.costingdate", "ja-JP", "核算日期_jp", "BOM 核算日快照（必填；来源 TaktBomMaterialCostLine.CostingDate，BOM 核算日永不为空，写入时直接带入）"),
            // entity.salesquotationcomponent.costingdate
            new CultureLineSeedItem("entity.salesquotationcomponent.costingdate", "zh-CN", "核算日期", "BOM 核算日快照（必填；来源 TaktBomMaterialCostLine.CostingDate，BOM 核算日永不为空，写入时直接带入）"),
            // entity.salesquotationcomponent.costingdate
            new CultureLineSeedItem("entity.salesquotationcomponent.costingdate", "zh-HK", "核算日期_hk", "BOM 核算日快照（必填；来源 TaktBomMaterialCostLine.CostingDate，BOM 核算日永不为空，写入时直接带入）"),

            // entity.salesquotationcomponent.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationheader", "en-US", "销售报价主表_us", "销售报价主表"),
            // entity.salesquotationcomponent.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationheader", "ja-JP", "销售报价主表_jp", "销售报价主表"),
            // entity.salesquotationcomponent.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationheader", "zh-CN", "销售报价主表", "销售报价主表"),
            // entity.salesquotationcomponent.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationheader", "zh-HK", "销售报价主表_hk", "销售报价主表"),

            // entity.salesquotationcomponent.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationproduct", "en-US", "销售报价成品/半成品行_us", "销售报价成品/半成品行"),
            // entity.salesquotationcomponent.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationproduct", "ja-JP", "销售报价成品/半成品行_jp", "销售报价成品/半成品行"),
            // entity.salesquotationcomponent.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationproduct", "zh-CN", "销售报价成品/半成品行", "销售报价成品/半成品行"),
            // entity.salesquotationcomponent.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationcomponent.salesquotationproduct", "zh-HK", "销售报价成品/半成品行_hk", "销售报价成品/半成品行"),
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
        cultureLine.ResourceGroup = "Sales";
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
