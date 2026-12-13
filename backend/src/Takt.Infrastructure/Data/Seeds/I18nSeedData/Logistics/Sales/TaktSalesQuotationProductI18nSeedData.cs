// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesQuotationProductI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesQuotationProduct 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSalesQuotationProduct 实体国际化翻译种子（键前缀 entity.salesquotationproduct.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesQuotationProductI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesQuotationProduct 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesquotationproduct 实体翻译...", tenantCode);

        foreach (var item in GetSalesQuotationProductTranslations())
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

        TaktLogger.Information("TaktSalesQuotationProduct 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesQuotationProduct 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesquotationproduct._self / entity.salesquotationproduct.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesQuotationProductTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesquotationproduct._self
            new CultureLineSeedItem("entity.salesquotationproduct._self", "en-US", "Sales Quotation Product Information_us", "实体名称"),
            // entity.salesquotationproduct._self
            new CultureLineSeedItem("entity.salesquotationproduct._self", "ja-JP", "销售报价成品/半成品行信息_jp", "实体名称"),
            // entity.salesquotationproduct._self
            new CultureLineSeedItem("entity.salesquotationproduct._self", "zh-CN", "销售报价成品/半成品行信息", "实体名称"),
            // entity.salesquotationproduct._self
            new CultureLineSeedItem("entity.salesquotationproduct._self", "zh-HK", "销售报价成品/半成品行信息_hk", "实体名称"),

            // entity.salesquotationproduct.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationheaderid", "en-US", "销售报价ID_us", "销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）"),
            // entity.salesquotationproduct.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationheaderid", "ja-JP", "销售报价ID_jp", "销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）"),
            // entity.salesquotationproduct.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationheaderid", "zh-CN", "销售报价ID", "销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）"),
            // entity.salesquotationproduct.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationheaderid", "zh-HK", "销售报价ID_hk", "销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）"),

            // entity.salesquotationproduct.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationcode", "en-US", "销售报价编码_us", "销售报价编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.salesquotationproduct.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationcode", "ja-JP", "销售报价编码_jp", "销售报价编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.salesquotationproduct.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationcode", "zh-CN", "销售报价编码", "销售报价编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.salesquotationproduct.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationcode", "zh-HK", "销售报价编码_hk", "销售报价编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.salesquotationproduct.linenumber
            new CultureLineSeedItem("entity.salesquotationproduct.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.salesquotationproduct.linenumber
            new CultureLineSeedItem("entity.salesquotationproduct.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.salesquotationproduct.linenumber
            new CultureLineSeedItem("entity.salesquotationproduct.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.salesquotationproduct.linenumber
            new CultureLineSeedItem("entity.salesquotationproduct.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.salesquotationproduct.modelcode
            new CultureLineSeedItem("entity.salesquotationproduct.modelcode", "en-US", "机种_us", "机种（选项 TaktBomMaterialCosts/model-options；DictValue=ModelCode；产品选项 TaktBomMaterialCosts/product-options，须传该机种；上月无成本头时改取该机种最新核算月）"),
            // entity.salesquotationproduct.modelcode
            new CultureLineSeedItem("entity.salesquotationproduct.modelcode", "ja-JP", "机种_jp", "机种（选项 TaktBomMaterialCosts/model-options；DictValue=ModelCode；产品选项 TaktBomMaterialCosts/product-options，须传该机种；上月无成本头时改取该机种最新核算月）"),
            // entity.salesquotationproduct.modelcode
            new CultureLineSeedItem("entity.salesquotationproduct.modelcode", "zh-CN", "机种", "机种（选项 TaktBomMaterialCosts/model-options；DictValue=ModelCode；产品选项 TaktBomMaterialCosts/product-options，须传该机种；上月无成本头时改取该机种最新核算月）"),
            // entity.salesquotationproduct.modelcode
            new CultureLineSeedItem("entity.salesquotationproduct.modelcode", "zh-HK", "机种_hk", "机种（选项 TaktBomMaterialCosts/model-options；DictValue=ModelCode；产品选项 TaktBomMaterialCosts/product-options，须传该机种；上月无成本头时改取该机种最新核算月）"),

            // entity.salesquotationproduct.materialcode
            new CultureLineSeedItem("entity.salesquotationproduct.materialcode", "en-US", "物料编码_us", "成品/半成品物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode；按报价工厂过滤）"),
            // entity.salesquotationproduct.materialcode
            new CultureLineSeedItem("entity.salesquotationproduct.materialcode", "ja-JP", "物料编码_jp", "成品/半成品物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode；按报价工厂过滤）"),
            // entity.salesquotationproduct.materialcode
            new CultureLineSeedItem("entity.salesquotationproduct.materialcode", "zh-CN", "物料编码", "成品/半成品物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode；按报价工厂过滤）"),
            // entity.salesquotationproduct.materialcode
            new CultureLineSeedItem("entity.salesquotationproduct.materialcode", "zh-HK", "物料编码_hk", "成品/半成品物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode；按报价工厂过滤）"),

            // entity.salesquotationproduct.materialdescription
            new CultureLineSeedItem("entity.salesquotationproduct.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesquotationproduct.materialdescription
            new CultureLineSeedItem("entity.salesquotationproduct.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesquotationproduct.materialdescription
            new CultureLineSeedItem("entity.salesquotationproduct.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesquotationproduct.materialdescription
            new CultureLineSeedItem("entity.salesquotationproduct.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.salesquotationproduct.materialspecification
            new CultureLineSeedItem("entity.salesquotationproduct.materialspecification", "en-US", "物料规格_us", "物料规格（回填：随物料）"),
            // entity.salesquotationproduct.materialspecification
            new CultureLineSeedItem("entity.salesquotationproduct.materialspecification", "ja-JP", "物料规格_jp", "物料规格（回填：随物料）"),
            // entity.salesquotationproduct.materialspecification
            new CultureLineSeedItem("entity.salesquotationproduct.materialspecification", "zh-CN", "物料规格", "物料规格（回填：随物料）"),
            // entity.salesquotationproduct.materialspecification
            new CultureLineSeedItem("entity.salesquotationproduct.materialspecification", "zh-HK", "物料规格_hk", "物料规格（回填：随物料）"),

            // entity.salesquotationproduct.hscode
            new CultureLineSeedItem("entity.salesquotationproduct.hscode", "en-US", "海关编码_us", "海关编码（HS Code；与 TaktPackagingMaterial.HsCode 同长；报关必填）"),
            // entity.salesquotationproduct.hscode
            new CultureLineSeedItem("entity.salesquotationproduct.hscode", "ja-JP", "海关编码_jp", "海关编码（HS Code；与 TaktPackagingMaterial.HsCode 同长；报关必填）"),
            // entity.salesquotationproduct.hscode
            new CultureLineSeedItem("entity.salesquotationproduct.hscode", "zh-CN", "海关编码", "海关编码（HS Code；与 TaktPackagingMaterial.HsCode 同长；报关必填）"),
            // entity.salesquotationproduct.hscode
            new CultureLineSeedItem("entity.salesquotationproduct.hscode", "zh-HK", "海关编码_hk", "海关编码（HS Code；与 TaktPackagingMaterial.HsCode 同长；报关必填）"),

            // entity.salesquotationproduct.salesunit
            new CultureLineSeedItem("entity.salesquotationproduct.salesunit", "en-US", "销售单位_us", "销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.salesquotationproduct.salesunit
            new CultureLineSeedItem("entity.salesquotationproduct.salesunit", "ja-JP", "销售单位_jp", "销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.salesquotationproduct.salesunit
            new CultureLineSeedItem("entity.salesquotationproduct.salesunit", "zh-CN", "销售单位", "销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.salesquotationproduct.salesunit
            new CultureLineSeedItem("entity.salesquotationproduct.salesunit", "zh-HK", "销售单位_hk", "销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.salesquotationproduct.quotationquantity
            new CultureLineSeedItem("entity.salesquotationproduct.quotationquantity", "en-US", "报价数量_us", "报价数量（基本单位数量；新增默认 1）"),
            // entity.salesquotationproduct.quotationquantity
            new CultureLineSeedItem("entity.salesquotationproduct.quotationquantity", "ja-JP", "报价数量_jp", "报价数量（基本单位数量；新增默认 1）"),
            // entity.salesquotationproduct.quotationquantity
            new CultureLineSeedItem("entity.salesquotationproduct.quotationquantity", "zh-CN", "报价数量", "报价数量（基本单位数量；新增默认 1）"),
            // entity.salesquotationproduct.quotationquantity
            new CultureLineSeedItem("entity.salesquotationproduct.quotationquantity", "zh-HK", "报价数量_hk", "报价数量（基本单位数量；新增默认 1）"),

            // entity.salesquotationproduct.salesperunit
            new CultureLineSeedItem("entity.salesquotationproduct.salesperunit", "en-US", "价格单位_us", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationproduct.salesperunit
            new CultureLineSeedItem("entity.salesquotationproduct.salesperunit", "ja-JP", "价格单位_jp", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationproduct.salesperunit
            new CultureLineSeedItem("entity.salesquotationproduct.salesperunit", "zh-CN", "价格单位", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 0；重算时 ≤0 按 1 换算）"),
            // entity.salesquotationproduct.salesperunit
            new CultureLineSeedItem("entity.salesquotationproduct.salesperunit", "zh-HK", "价格单位_hk", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 0；重算时 ≤0 按 1 换算）"),

            // entity.salesquotationproduct.quotationunitprice
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitprice", "en-US", "报价单价_us", "报价单价（取移动建议单价；IsPriceOverridden=1 时保留手工值；对应组件移动平均价）"),
            // entity.salesquotationproduct.quotationunitprice
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitprice", "ja-JP", "报价单价_jp", "报价单价（取移动建议单价；IsPriceOverridden=1 时保留手工值；对应组件移动平均价）"),
            // entity.salesquotationproduct.quotationunitprice
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitprice", "zh-CN", "报价单价", "报价单价（取移动建议单价；IsPriceOverridden=1 时保留手工值；对应组件移动平均价）"),
            // entity.salesquotationproduct.quotationunitprice
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitprice", "zh-HK", "报价单价_hk", "报价单价（取移动建议单价；IsPriceOverridden=1 时保留手工值；对应组件移动平均价）"),

            // entity.salesquotationproduct.quotationunitpricemoving
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricemoving", "en-US", "移动报价单价_us", "移动报价单价（= 移动建议单价；重算回填；对应组件移动平均价）"),
            // entity.salesquotationproduct.quotationunitpricemoving
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricemoving", "ja-JP", "移动报价单价_jp", "移动报价单价（= 移动建议单价；重算回填；对应组件移动平均价）"),
            // entity.salesquotationproduct.quotationunitpricemoving
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricemoving", "zh-CN", "移动报价单价", "移动报价单价（= 移动建议单价；重算回填；对应组件移动平均价）"),
            // entity.salesquotationproduct.quotationunitpricemoving
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricemoving", "zh-HK", "移动报价单价_hk", "移动报价单价（= 移动建议单价；重算回填；对应组件移动平均价）"),

            // entity.salesquotationproduct.quotationunitpricestandard
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricestandard", "en-US", "标准报价单价_us", "标准报价单价（= 标准建议单价；重算回填；对应组件标准价格）"),
            // entity.salesquotationproduct.quotationunitpricestandard
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricestandard", "ja-JP", "标准报价单价_jp", "标准报价单价（= 标准建议单价；重算回填；对应组件标准价格）"),
            // entity.salesquotationproduct.quotationunitpricestandard
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricestandard", "zh-CN", "标准报价单价", "标准报价单价（= 标准建议单价；重算回填；对应组件标准价格）"),
            // entity.salesquotationproduct.quotationunitpricestandard
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricestandard", "zh-HK", "标准报价单价_hk", "标准报价单价（= 标准建议单价；重算回填；对应组件标准价格）"),

            // entity.salesquotationproduct.quotationunitpricepurchase
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricepurchase", "en-US", "采购报价单价_us", "采购报价单价（= 采购建议单价；重算回填；对应组件采购价格）"),
            // entity.salesquotationproduct.quotationunitpricepurchase
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricepurchase", "ja-JP", "采购报价单价_jp", "采购报价单价（= 采购建议单价；重算回填；对应组件采购价格）"),
            // entity.salesquotationproduct.quotationunitpricepurchase
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricepurchase", "zh-CN", "采购报价单价", "采购报价单价（= 采购建议单价；重算回填；对应组件采购价格）"),
            // entity.salesquotationproduct.quotationunitpricepurchase
            new CultureLineSeedItem("entity.salesquotationproduct.quotationunitpricepurchase", "zh-HK", "采购报价单价_hk", "采购报价单价（= 采购建议单价；重算回填；对应组件采购价格）"),

            // entity.salesquotationproduct.stdminutes
            new CultureLineSeedItem("entity.salesquotationproduct.stdminutes", "en-US", "标准工时_us", "标准工时合计（分钟；按成品 MaterialCode 汇总 TaktStandardOperationTime.ConvertedMinutes）"),
            // entity.salesquotationproduct.stdminutes
            new CultureLineSeedItem("entity.salesquotationproduct.stdminutes", "ja-JP", "标准工时_jp", "标准工时合计（分钟；按成品 MaterialCode 汇总 TaktStandardOperationTime.ConvertedMinutes）"),
            // entity.salesquotationproduct.stdminutes
            new CultureLineSeedItem("entity.salesquotationproduct.stdminutes", "zh-CN", "标准工时", "标准工时合计（分钟；按成品 MaterialCode 汇总 TaktStandardOperationTime.ConvertedMinutes）"),
            // entity.salesquotationproduct.stdminutes
            new CultureLineSeedItem("entity.salesquotationproduct.stdminutes", "zh-HK", "标准工时_hk", "标准工时合计（分钟；按成品 MaterialCode 汇总 TaktStandardOperationTime.ConvertedMinutes）"),

            // entity.salesquotationproduct.stdshorts
            new CultureLineSeedItem("entity.salesquotationproduct.stdshorts", "en-US", "标准点数_us", "标准点数合计（按成品 MaterialCode 汇总 TaktStandardOperationTime.StandardShorts；与 StdMinutes 成对）"),
            // entity.salesquotationproduct.stdshorts
            new CultureLineSeedItem("entity.salesquotationproduct.stdshorts", "ja-JP", "标准点数_jp", "标准点数合计（按成品 MaterialCode 汇总 TaktStandardOperationTime.StandardShorts；与 StdMinutes 成对）"),
            // entity.salesquotationproduct.stdshorts
            new CultureLineSeedItem("entity.salesquotationproduct.stdshorts", "zh-CN", "标准点数", "标准点数合计（按成品 MaterialCode 汇总 TaktStandardOperationTime.StandardShorts；与 StdMinutes 成对）"),
            // entity.salesquotationproduct.stdshorts
            new CultureLineSeedItem("entity.salesquotationproduct.stdshorts", "zh-HK", "标准点数_hk", "标准点数合计（按成品 MaterialCode 汇总 TaktStandardOperationTime.StandardShorts；与 StdMinutes 成对）"),

            // entity.salesquotationproduct.materialcostmoving
            new CultureLineSeedItem("entity.salesquotationproduct.materialcostmoving", "en-US", "移动材料费_us", "移动材料费（单件；BOM 组件按移动平均价汇总，含损耗）"),
            // entity.salesquotationproduct.materialcostmoving
            new CultureLineSeedItem("entity.salesquotationproduct.materialcostmoving", "ja-JP", "移动材料费_jp", "移动材料费（单件；BOM 组件按移动平均价汇总，含损耗）"),
            // entity.salesquotationproduct.materialcostmoving
            new CultureLineSeedItem("entity.salesquotationproduct.materialcostmoving", "zh-CN", "移动材料费", "移动材料费（单件；BOM 组件按移动平均价汇总，含损耗）"),
            // entity.salesquotationproduct.materialcostmoving
            new CultureLineSeedItem("entity.salesquotationproduct.materialcostmoving", "zh-HK", "移动材料费_hk", "移动材料费（单件；BOM 组件按移动平均价汇总，含损耗）"),

            // entity.salesquotationproduct.materialcoststandard
            new CultureLineSeedItem("entity.salesquotationproduct.materialcoststandard", "en-US", "标准材料费_us", "标准材料费（单件；BOM 组件按标准价格汇总，含损耗）"),
            // entity.salesquotationproduct.materialcoststandard
            new CultureLineSeedItem("entity.salesquotationproduct.materialcoststandard", "ja-JP", "标准材料费_jp", "标准材料费（单件；BOM 组件按标准价格汇总，含损耗）"),
            // entity.salesquotationproduct.materialcoststandard
            new CultureLineSeedItem("entity.salesquotationproduct.materialcoststandard", "zh-CN", "标准材料费", "标准材料费（单件；BOM 组件按标准价格汇总，含损耗）"),
            // entity.salesquotationproduct.materialcoststandard
            new CultureLineSeedItem("entity.salesquotationproduct.materialcoststandard", "zh-HK", "标准材料费_hk", "标准材料费（单件；BOM 组件按标准价格汇总，含损耗）"),

            // entity.salesquotationproduct.materialcostpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.materialcostpurchase", "en-US", "采购材料费_us", "采购材料费（单件；BOM 组件按采购价格汇总，含损耗）"),
            // entity.salesquotationproduct.materialcostpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.materialcostpurchase", "ja-JP", "采购材料费_jp", "采购材料费（单件；BOM 组件按采购价格汇总，含损耗）"),
            // entity.salesquotationproduct.materialcostpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.materialcostpurchase", "zh-CN", "采购材料费", "采购材料费（单件；BOM 组件按采购价格汇总，含损耗）"),
            // entity.salesquotationproduct.materialcostpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.materialcostpurchase", "zh-HK", "采购材料费_hk", "采购材料费（单件；BOM 组件按采购价格汇总，含损耗）"),

            // entity.salesquotationproduct.laborcost
            new CultureLineSeedItem("entity.salesquotationproduct.laborcost", "en-US", "人工费_us", "人工费（单件；标准工时小时 × Header.LaborHourRate）"),
            // entity.salesquotationproduct.laborcost
            new CultureLineSeedItem("entity.salesquotationproduct.laborcost", "ja-JP", "人工费_jp", "人工费（单件；标准工时小时 × Header.LaborHourRate）"),
            // entity.salesquotationproduct.laborcost
            new CultureLineSeedItem("entity.salesquotationproduct.laborcost", "zh-CN", "人工费", "人工费（单件；标准工时小时 × Header.LaborHourRate）"),
            // entity.salesquotationproduct.laborcost
            new CultureLineSeedItem("entity.salesquotationproduct.laborcost", "zh-HK", "人工费_hk", "人工费（单件；标准工时小时 × Header.LaborHourRate）"),

            // entity.salesquotationproduct.manufacturingcost
            new CultureLineSeedItem("entity.salesquotationproduct.manufacturingcost", "en-US", "制造费_us", "制造费（单件；标准工时小时 × Header.ManufacturingHourRate）"),
            // entity.salesquotationproduct.manufacturingcost
            new CultureLineSeedItem("entity.salesquotationproduct.manufacturingcost", "ja-JP", "制造费_jp", "制造费（单件；标准工时小时 × Header.ManufacturingHourRate）"),
            // entity.salesquotationproduct.manufacturingcost
            new CultureLineSeedItem("entity.salesquotationproduct.manufacturingcost", "zh-CN", "制造费", "制造费（单件；标准工时小时 × Header.ManufacturingHourRate）"),
            // entity.salesquotationproduct.manufacturingcost
            new CultureLineSeedItem("entity.salesquotationproduct.manufacturingcost", "zh-HK", "制造费_hk", "制造费（单件；标准工时小时 × Header.ManufacturingHourRate）"),

            // entity.salesquotationproduct.packagingcost
            new CultureLineSeedItem("entity.salesquotationproduct.packagingcost", "en-US", "包装费_us", "包装费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.packagingcost
            new CultureLineSeedItem("entity.salesquotationproduct.packagingcost", "ja-JP", "包装费_jp", "包装费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.packagingcost
            new CultureLineSeedItem("entity.salesquotationproduct.packagingcost", "zh-CN", "包装费", "包装费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.packagingcost
            new CultureLineSeedItem("entity.salesquotationproduct.packagingcost", "zh-HK", "包装费_hk", "包装费（单件；手输；重算 BOM/工时时保留）"),

            // entity.salesquotationproduct.transportationcost
            new CultureLineSeedItem("entity.salesquotationproduct.transportationcost", "en-US", "运输费_us", "运输费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.transportationcost
            new CultureLineSeedItem("entity.salesquotationproduct.transportationcost", "ja-JP", "运输费_jp", "运输费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.transportationcost
            new CultureLineSeedItem("entity.salesquotationproduct.transportationcost", "zh-CN", "运输费", "运输费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.transportationcost
            new CultureLineSeedItem("entity.salesquotationproduct.transportationcost", "zh-HK", "运输费_hk", "运输费（单件；手输；重算 BOM/工时时保留）"),

            // entity.salesquotationproduct.customscost
            new CultureLineSeedItem("entity.salesquotationproduct.customscost", "en-US", "报关费_us", "报关费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.customscost
            new CultureLineSeedItem("entity.salesquotationproduct.customscost", "ja-JP", "报关费_jp", "报关费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.customscost
            new CultureLineSeedItem("entity.salesquotationproduct.customscost", "zh-CN", "报关费", "报关费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.customscost
            new CultureLineSeedItem("entity.salesquotationproduct.customscost", "zh-HK", "报关费_hk", "报关费（单件；手输；重算 BOM/工时时保留）"),

            // entity.salesquotationproduct.toolingcost
            new CultureLineSeedItem("entity.salesquotationproduct.toolingcost", "en-US", "模具装备费_us", "模具装备费（单件；冗余：自 TaktSalesQuotationTooling.UnitToolingCost 汇总；重算保留明细后回填）"),
            // entity.salesquotationproduct.toolingcost
            new CultureLineSeedItem("entity.salesquotationproduct.toolingcost", "ja-JP", "模具装备费_jp", "模具装备费（单件；冗余：自 TaktSalesQuotationTooling.UnitToolingCost 汇总；重算保留明细后回填）"),
            // entity.salesquotationproduct.toolingcost
            new CultureLineSeedItem("entity.salesquotationproduct.toolingcost", "zh-CN", "模具装备费", "模具装备费（单件；冗余：自 TaktSalesQuotationTooling.UnitToolingCost 汇总；重算保留明细后回填）"),
            // entity.salesquotationproduct.toolingcost
            new CultureLineSeedItem("entity.salesquotationproduct.toolingcost", "zh-HK", "模具装备费_hk", "模具装备费（单件；冗余：自 TaktSalesQuotationTooling.UnitToolingCost 汇总；重算保留明细后回填）"),

            // entity.salesquotationproduct.developmentcost
            new CultureLineSeedItem("entity.salesquotationproduct.developmentcost", "en-US", "开发费_us", "开发费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.developmentcost
            new CultureLineSeedItem("entity.salesquotationproduct.developmentcost", "ja-JP", "开发费_jp", "开发费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.developmentcost
            new CultureLineSeedItem("entity.salesquotationproduct.developmentcost", "zh-CN", "开发费", "开发费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.developmentcost
            new CultureLineSeedItem("entity.salesquotationproduct.developmentcost", "zh-HK", "开发费_hk", "开发费（单件；手输；重算 BOM/工时时保留）"),

            // entity.salesquotationproduct.managementcost
            new CultureLineSeedItem("entity.salesquotationproduct.managementcost", "en-US", "管理费_us", "管理费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.managementcost
            new CultureLineSeedItem("entity.salesquotationproduct.managementcost", "ja-JP", "管理费_jp", "管理费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.managementcost
            new CultureLineSeedItem("entity.salesquotationproduct.managementcost", "zh-CN", "管理费", "管理费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.managementcost
            new CultureLineSeedItem("entity.salesquotationproduct.managementcost", "zh-HK", "管理费_hk", "管理费（单件；手输；重算 BOM/工时时保留）"),

            // entity.salesquotationproduct.riskcost
            new CultureLineSeedItem("entity.salesquotationproduct.riskcost", "en-US", "风险费_us", "风险费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.riskcost
            new CultureLineSeedItem("entity.salesquotationproduct.riskcost", "ja-JP", "风险费_jp", "风险费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.riskcost
            new CultureLineSeedItem("entity.salesquotationproduct.riskcost", "zh-CN", "风险费", "风险费（单件；手输；重算 BOM/工时时保留）"),
            // entity.salesquotationproduct.riskcost
            new CultureLineSeedItem("entity.salesquotationproduct.riskcost", "zh-HK", "风险费_hk", "风险费（单件；手输；重算 BOM/工时时保留）"),

            // entity.salesquotationproduct.unitcostmoving
            new CultureLineSeedItem("entity.salesquotationproduct.unitcostmoving", "en-US", "移动单件成本_us", "移动单件成本（单件；移动材料费与人工、制造及各项费用合计）"),
            // entity.salesquotationproduct.unitcostmoving
            new CultureLineSeedItem("entity.salesquotationproduct.unitcostmoving", "ja-JP", "移动单件成本_jp", "移动单件成本（单件；移动材料费与人工、制造及各项费用合计）"),
            // entity.salesquotationproduct.unitcostmoving
            new CultureLineSeedItem("entity.salesquotationproduct.unitcostmoving", "zh-CN", "移动单件成本", "移动单件成本（单件；移动材料费与人工、制造及各项费用合计）"),
            // entity.salesquotationproduct.unitcostmoving
            new CultureLineSeedItem("entity.salesquotationproduct.unitcostmoving", "zh-HK", "移动单件成本_hk", "移动单件成本（单件；移动材料费与人工、制造及各项费用合计）"),

            // entity.salesquotationproduct.unitcoststandard
            new CultureLineSeedItem("entity.salesquotationproduct.unitcoststandard", "en-US", "标准单件成本_us", "标准单件成本（单件；标准材料费与人工、制造及各项费用合计）"),
            // entity.salesquotationproduct.unitcoststandard
            new CultureLineSeedItem("entity.salesquotationproduct.unitcoststandard", "ja-JP", "标准单件成本_jp", "标准单件成本（单件；标准材料费与人工、制造及各项费用合计）"),
            // entity.salesquotationproduct.unitcoststandard
            new CultureLineSeedItem("entity.salesquotationproduct.unitcoststandard", "zh-CN", "标准单件成本", "标准单件成本（单件；标准材料费与人工、制造及各项费用合计）"),
            // entity.salesquotationproduct.unitcoststandard
            new CultureLineSeedItem("entity.salesquotationproduct.unitcoststandard", "zh-HK", "标准单件成本_hk", "标准单件成本（单件；标准材料费与人工、制造及各项费用合计）"),

            // entity.salesquotationproduct.unitcostpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.unitcostpurchase", "en-US", "采购单件成本_us", "采购单件成本（单件；采购材料费与人工、制造及各项费用合计）"),
            // entity.salesquotationproduct.unitcostpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.unitcostpurchase", "ja-JP", "采购单件成本_jp", "采购单件成本（单件；采购材料费与人工、制造及各项费用合计）"),
            // entity.salesquotationproduct.unitcostpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.unitcostpurchase", "zh-CN", "采购单件成本", "采购单件成本（单件；采购材料费与人工、制造及各项费用合计）"),
            // entity.salesquotationproduct.unitcostpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.unitcostpurchase", "zh-HK", "采购单件成本_hk", "采购单件成本（单件；采购材料费与人工、制造及各项费用合计）"),

            // entity.salesquotationproduct.profitrate
            new CultureLineSeedItem("entity.salesquotationproduct.profitrate", "en-US", "利润率_us", "利润率（百分比；0-100；手输后重算保留；三套单价共用；汇总落在本表）"),
            // entity.salesquotationproduct.profitrate
            new CultureLineSeedItem("entity.salesquotationproduct.profitrate", "ja-JP", "利润率_jp", "利润率（百分比；0-100；手输后重算保留；三套单价共用；汇总落在本表）"),
            // entity.salesquotationproduct.profitrate
            new CultureLineSeedItem("entity.salesquotationproduct.profitrate", "zh-CN", "利润率", "利润率（百分比；0-100；手输后重算保留；三套单价共用；汇总落在本表）"),
            // entity.salesquotationproduct.profitrate
            new CultureLineSeedItem("entity.salesquotationproduct.profitrate", "zh-HK", "利润率_hk", "利润率（百分比；0-100；手输后重算保留；三套单价共用；汇总落在本表）"),

            // entity.salesquotationproduct.profitamountmoving
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountmoving", "en-US", "移动利润额_us", "移动利润额（单件；移动单件成本 × 利润率 / 100）"),
            // entity.salesquotationproduct.profitamountmoving
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountmoving", "ja-JP", "移动利润额_jp", "移动利润额（单件；移动单件成本 × 利润率 / 100）"),
            // entity.salesquotationproduct.profitamountmoving
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountmoving", "zh-CN", "移动利润额", "移动利润额（单件；移动单件成本 × 利润率 / 100）"),
            // entity.salesquotationproduct.profitamountmoving
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountmoving", "zh-HK", "移动利润额_hk", "移动利润额（单件；移动单件成本 × 利润率 / 100）"),

            // entity.salesquotationproduct.profitamountstandard
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountstandard", "en-US", "标准利润额_us", "标准利润额（单件；标准单件成本 × 利润率 / 100）"),
            // entity.salesquotationproduct.profitamountstandard
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountstandard", "ja-JP", "标准利润额_jp", "标准利润额（单件；标准单件成本 × 利润率 / 100）"),
            // entity.salesquotationproduct.profitamountstandard
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountstandard", "zh-CN", "标准利润额", "标准利润额（单件；标准单件成本 × 利润率 / 100）"),
            // entity.salesquotationproduct.profitamountstandard
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountstandard", "zh-HK", "标准利润额_hk", "标准利润额（单件；标准单件成本 × 利润率 / 100）"),

            // entity.salesquotationproduct.profitamountpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountpurchase", "en-US", "采购利润额_us", "采购利润额（单件；采购单件成本 × 利润率 / 100）"),
            // entity.salesquotationproduct.profitamountpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountpurchase", "ja-JP", "采购利润额_jp", "采购利润额（单件；采购单件成本 × 利润率 / 100）"),
            // entity.salesquotationproduct.profitamountpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountpurchase", "zh-CN", "采购利润额", "采购利润额（单件；采购单件成本 × 利润率 / 100）"),
            // entity.salesquotationproduct.profitamountpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.profitamountpurchase", "zh-HK", "采购利润额_hk", "采购利润额（单件；采购单件成本 × 利润率 / 100）"),

            // entity.salesquotationproduct.suggestedunitpricemoving
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricemoving", "en-US", "移动建议单价_us", "移动建议单价（单件；移动单件成本 + 移动利润额）"),
            // entity.salesquotationproduct.suggestedunitpricemoving
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricemoving", "ja-JP", "移动建议单价_jp", "移动建议单价（单件；移动单件成本 + 移动利润额）"),
            // entity.salesquotationproduct.suggestedunitpricemoving
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricemoving", "zh-CN", "移动建议单价", "移动建议单价（单件；移动单件成本 + 移动利润额）"),
            // entity.salesquotationproduct.suggestedunitpricemoving
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricemoving", "zh-HK", "移动建议单价_hk", "移动建议单价（单件；移动单件成本 + 移动利润额）"),

            // entity.salesquotationproduct.suggestedunitpricestandard
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricestandard", "en-US", "标准建议单价_us", "标准建议单价（单件；标准单件成本 + 标准利润额）"),
            // entity.salesquotationproduct.suggestedunitpricestandard
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricestandard", "ja-JP", "标准建议单价_jp", "标准建议单价（单件；标准单件成本 + 标准利润额）"),
            // entity.salesquotationproduct.suggestedunitpricestandard
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricestandard", "zh-CN", "标准建议单价", "标准建议单价（单件；标准单件成本 + 标准利润额）"),
            // entity.salesquotationproduct.suggestedunitpricestandard
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricestandard", "zh-HK", "标准建议单价_hk", "标准建议单价（单件；标准单件成本 + 标准利润额）"),

            // entity.salesquotationproduct.suggestedunitpricepurchase
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricepurchase", "en-US", "采购建议单价_us", "采购建议单价（单件；采购单件成本 + 采购利润额）"),
            // entity.salesquotationproduct.suggestedunitpricepurchase
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricepurchase", "ja-JP", "采购建议单价_jp", "采购建议单价（单件；采购单件成本 + 采购利润额）"),
            // entity.salesquotationproduct.suggestedunitpricepurchase
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricepurchase", "zh-CN", "采购建议单价", "采购建议单价（单件；采购单件成本 + 采购利润额）"),
            // entity.salesquotationproduct.suggestedunitpricepurchase
            new CultureLineSeedItem("entity.salesquotationproduct.suggestedunitpricepurchase", "zh-HK", "采购建议单价_hk", "采购建议单价（单件；采购单件成本 + 采购利润额）"),

            // entity.salesquotationproduct.costingdate
            new CultureLineSeedItem("entity.salesquotationproduct.costingdate", "en-US", "核算日期_us", "核算日期（实际命中的 BOM 核算日；必填）"),
            // entity.salesquotationproduct.costingdate
            new CultureLineSeedItem("entity.salesquotationproduct.costingdate", "ja-JP", "核算日期_jp", "核算日期（实际命中的 BOM 核算日；必填）"),
            // entity.salesquotationproduct.costingdate
            new CultureLineSeedItem("entity.salesquotationproduct.costingdate", "zh-CN", "核算日期", "核算日期（实际命中的 BOM 核算日；必填）"),
            // entity.salesquotationproduct.costingdate
            new CultureLineSeedItem("entity.salesquotationproduct.costingdate", "zh-HK", "核算日期_hk", "核算日期（实际命中的 BOM 核算日；必填）"),

            // entity.salesquotationproduct.ispriceoverridden
            new CultureLineSeedItem("entity.salesquotationproduct.ispriceoverridden", "en-US", "单价已覆盖_us", "是否手工覆盖单价（字典 sys_yes_no；0=否 1=是；为 1 时重算不覆盖 QuotationUnitPrice）"),
            // entity.salesquotationproduct.ispriceoverridden
            new CultureLineSeedItem("entity.salesquotationproduct.ispriceoverridden", "ja-JP", "单价已覆盖_jp", "是否手工覆盖单价（字典 sys_yes_no；0=否 1=是；为 1 时重算不覆盖 QuotationUnitPrice）"),
            // entity.salesquotationproduct.ispriceoverridden
            new CultureLineSeedItem("entity.salesquotationproduct.ispriceoverridden", "zh-CN", "单价已覆盖", "是否手工覆盖单价（字典 sys_yes_no；0=否 1=是；为 1 时重算不覆盖 QuotationUnitPrice）"),
            // entity.salesquotationproduct.ispriceoverridden
            new CultureLineSeedItem("entity.salesquotationproduct.ispriceoverridden", "zh-HK", "单价已覆盖_hk", "是否手工覆盖单价（字典 sys_yes_no；0=否 1=是；为 1 时重算不覆盖 QuotationUnitPrice）"),

            // entity.salesquotationproduct.discountrate
            new CultureLineSeedItem("entity.salesquotationproduct.discountrate", "en-US", "折扣率_us", "折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）"),
            // entity.salesquotationproduct.discountrate
            new CultureLineSeedItem("entity.salesquotationproduct.discountrate", "ja-JP", "折扣率_jp", "折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）"),
            // entity.salesquotationproduct.discountrate
            new CultureLineSeedItem("entity.salesquotationproduct.discountrate", "zh-CN", "折扣率", "折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）"),
            // entity.salesquotationproduct.discountrate
            new CultureLineSeedItem("entity.salesquotationproduct.discountrate", "zh-HK", "折扣率_hk", "折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）"),

            // entity.salesquotationproduct.discountamount
            new CultureLineSeedItem("entity.salesquotationproduct.discountamount", "en-US", "折扣金额_us", "折扣金额"),
            // entity.salesquotationproduct.discountamount
            new CultureLineSeedItem("entity.salesquotationproduct.discountamount", "ja-JP", "折扣金额_jp", "折扣金额"),
            // entity.salesquotationproduct.discountamount
            new CultureLineSeedItem("entity.salesquotationproduct.discountamount", "zh-CN", "折扣金额", "折扣金额"),
            // entity.salesquotationproduct.discountamount
            new CultureLineSeedItem("entity.salesquotationproduct.discountamount", "zh-HK", "折扣金额_hk", "折扣金额"),

            // entity.salesquotationproduct.taxcode
            new CultureLineSeedItem("entity.salesquotationproduct.taxcode", "en-US", "税码_us", "税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.salesquotationproduct.taxcode
            new CultureLineSeedItem("entity.salesquotationproduct.taxcode", "ja-JP", "税码_jp", "税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.salesquotationproduct.taxcode
            new CultureLineSeedItem("entity.salesquotationproduct.taxcode", "zh-CN", "税码", "税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.salesquotationproduct.taxcode
            new CultureLineSeedItem("entity.salesquotationproduct.taxcode", "zh-HK", "税码_hk", "税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.salesquotationproduct.taxincludedamount
            new CultureLineSeedItem("entity.salesquotationproduct.taxincludedamount", "en-US", "含税金额_us", "含税金额"),
            // entity.salesquotationproduct.taxincludedamount
            new CultureLineSeedItem("entity.salesquotationproduct.taxincludedamount", "ja-JP", "含税金额_jp", "含税金额"),
            // entity.salesquotationproduct.taxincludedamount
            new CultureLineSeedItem("entity.salesquotationproduct.taxincludedamount", "zh-CN", "含税金额", "含税金额"),
            // entity.salesquotationproduct.taxincludedamount
            new CultureLineSeedItem("entity.salesquotationproduct.taxincludedamount", "zh-HK", "含税金额_hk", "含税金额"),

            // entity.salesquotationproduct.untaxedamount
            new CultureLineSeedItem("entity.salesquotationproduct.untaxedamount", "en-US", "未税金额_us", "未税金额"),
            // entity.salesquotationproduct.untaxedamount
            new CultureLineSeedItem("entity.salesquotationproduct.untaxedamount", "ja-JP", "未税金额_jp", "未税金额"),
            // entity.salesquotationproduct.untaxedamount
            new CultureLineSeedItem("entity.salesquotationproduct.untaxedamount", "zh-CN", "未税金额", "未税金额"),
            // entity.salesquotationproduct.untaxedamount
            new CultureLineSeedItem("entity.salesquotationproduct.untaxedamount", "zh-HK", "未税金额_hk", "未税金额"),

            // entity.salesquotationproduct.taxamount
            new CultureLineSeedItem("entity.salesquotationproduct.taxamount", "en-US", "税费_us", "税费"),
            // entity.salesquotationproduct.taxamount
            new CultureLineSeedItem("entity.salesquotationproduct.taxamount", "ja-JP", "税费_jp", "税费"),
            // entity.salesquotationproduct.taxamount
            new CultureLineSeedItem("entity.salesquotationproduct.taxamount", "zh-CN", "税费", "税费"),
            // entity.salesquotationproduct.taxamount
            new CultureLineSeedItem("entity.salesquotationproduct.taxamount", "zh-HK", "税费_hk", "税费"),

            // entity.salesquotationproduct.quotationamountmoving
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountmoving", "en-US", "移动报价金额_us", "移动报价金额（数量 × 移动报价单价 / 价格单位 − 行折扣）"),
            // entity.salesquotationproduct.quotationamountmoving
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountmoving", "ja-JP", "移动报价金额_jp", "移动报价金额（数量 × 移动报价单价 / 价格单位 − 行折扣）"),
            // entity.salesquotationproduct.quotationamountmoving
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountmoving", "zh-CN", "移动报价金额", "移动报价金额（数量 × 移动报价单价 / 价格单位 − 行折扣）"),
            // entity.salesquotationproduct.quotationamountmoving
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountmoving", "zh-HK", "移动报价金额_hk", "移动报价金额（数量 × 移动报价单价 / 价格单位 − 行折扣）"),

            // entity.salesquotationproduct.quotationamountstandard
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountstandard", "en-US", "标准报价金额_us", "标准报价金额（数量 × 标准报价单价 / 价格单位 − 行折扣）"),
            // entity.salesquotationproduct.quotationamountstandard
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountstandard", "ja-JP", "标准报价金额_jp", "标准报价金额（数量 × 标准报价单价 / 价格单位 − 行折扣）"),
            // entity.salesquotationproduct.quotationamountstandard
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountstandard", "zh-CN", "标准报价金额", "标准报价金额（数量 × 标准报价单价 / 价格单位 − 行折扣）"),
            // entity.salesquotationproduct.quotationamountstandard
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountstandard", "zh-HK", "标准报价金额_hk", "标准报价金额（数量 × 标准报价单价 / 价格单位 − 行折扣）"),

            // entity.salesquotationproduct.quotationamountpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountpurchase", "en-US", "采购报价金额_us", "采购报价金额（数量 × 采购报价单价 / 价格单位 − 行折扣）"),
            // entity.salesquotationproduct.quotationamountpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountpurchase", "ja-JP", "采购报价金额_jp", "采购报价金额（数量 × 采购报价单价 / 价格单位 − 行折扣）"),
            // entity.salesquotationproduct.quotationamountpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountpurchase", "zh-CN", "采购报价金额", "采购报价金额（数量 × 采购报价单价 / 价格单位 − 行折扣）"),
            // entity.salesquotationproduct.quotationamountpurchase
            new CultureLineSeedItem("entity.salesquotationproduct.quotationamountpurchase", "zh-HK", "采购报价金额_hk", "采购报价金额（数量 × 采购报价单价 / 价格单位 − 行折扣）"),

            // entity.salesquotationproduct.grossweight
            new CultureLineSeedItem("entity.salesquotationproduct.grossweight", "en-US", "毛重_us", "毛重"),
            // entity.salesquotationproduct.grossweight
            new CultureLineSeedItem("entity.salesquotationproduct.grossweight", "ja-JP", "毛重_jp", "毛重"),
            // entity.salesquotationproduct.grossweight
            new CultureLineSeedItem("entity.salesquotationproduct.grossweight", "zh-CN", "毛重", "毛重"),
            // entity.salesquotationproduct.grossweight
            new CultureLineSeedItem("entity.salesquotationproduct.grossweight", "zh-HK", "毛重_hk", "毛重"),

            // entity.salesquotationproduct.netweight
            new CultureLineSeedItem("entity.salesquotationproduct.netweight", "en-US", "净重_us", "净重"),
            // entity.salesquotationproduct.netweight
            new CultureLineSeedItem("entity.salesquotationproduct.netweight", "ja-JP", "净重_jp", "净重"),
            // entity.salesquotationproduct.netweight
            new CultureLineSeedItem("entity.salesquotationproduct.netweight", "zh-CN", "净重", "净重"),
            // entity.salesquotationproduct.netweight
            new CultureLineSeedItem("entity.salesquotationproduct.netweight", "zh-HK", "净重_hk", "净重"),

            // entity.salesquotationproduct.weightunit
            new CultureLineSeedItem("entity.salesquotationproduct.weightunit", "en-US", "重量单位_us", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.salesquotationproduct.weightunit
            new CultureLineSeedItem("entity.salesquotationproduct.weightunit", "ja-JP", "重量单位_jp", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.salesquotationproduct.weightunit
            new CultureLineSeedItem("entity.salesquotationproduct.weightunit", "zh-CN", "重量单位", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.salesquotationproduct.weightunit
            new CultureLineSeedItem("entity.salesquotationproduct.weightunit", "zh-HK", "重量单位_hk", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),

            // entity.salesquotationproduct.volume
            new CultureLineSeedItem("entity.salesquotationproduct.volume", "en-US", "体积_us", "体积"),
            // entity.salesquotationproduct.volume
            new CultureLineSeedItem("entity.salesquotationproduct.volume", "ja-JP", "体积_jp", "体积"),
            // entity.salesquotationproduct.volume
            new CultureLineSeedItem("entity.salesquotationproduct.volume", "zh-CN", "体积", "体积"),
            // entity.salesquotationproduct.volume
            new CultureLineSeedItem("entity.salesquotationproduct.volume", "zh-HK", "体积_hk", "体积"),

            // entity.salesquotationproduct.volumeunit
            new CultureLineSeedItem("entity.salesquotationproduct.volumeunit", "en-US", "体积单位_us", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.salesquotationproduct.volumeunit
            new CultureLineSeedItem("entity.salesquotationproduct.volumeunit", "ja-JP", "体积单位_jp", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.salesquotationproduct.volumeunit
            new CultureLineSeedItem("entity.salesquotationproduct.volumeunit", "zh-CN", "体积单位", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.salesquotationproduct.volumeunit
            new CultureLineSeedItem("entity.salesquotationproduct.volumeunit", "zh-HK", "体积单位_hk", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),

            // entity.salesquotationproduct.profitcentercode
            new CultureLineSeedItem("entity.salesquotationproduct.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesquotationproduct.profitcentercode
            new CultureLineSeedItem("entity.salesquotationproduct.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesquotationproduct.profitcentercode
            new CultureLineSeedItem("entity.salesquotationproduct.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesquotationproduct.profitcentercode
            new CultureLineSeedItem("entity.salesquotationproduct.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),

            // entity.salesquotationproduct.isobsolete
            new CultureLineSeedItem("entity.salesquotationproduct.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesquotationproduct.isobsolete
            new CultureLineSeedItem("entity.salesquotationproduct.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesquotationproduct.isobsolete
            new CultureLineSeedItem("entity.salesquotationproduct.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesquotationproduct.isobsolete
            new CultureLineSeedItem("entity.salesquotationproduct.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.salesquotationproduct.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationheader", "en-US", "销售报价主表_us", "销售报价主表"),
            // entity.salesquotationproduct.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationheader", "ja-JP", "销售报价主表_jp", "销售报价主表"),
            // entity.salesquotationproduct.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationheader", "zh-CN", "销售报价主表", "销售报价主表"),
            // entity.salesquotationproduct.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationproduct.salesquotationheader", "zh-HK", "销售报价主表_hk", "销售报价主表"),

            // entity.salesquotationproduct.components
            new CultureLineSeedItem("entity.salesquotationproduct.components", "en-US", "BOM 构成组件快照_us", "BOM 构成组件快照（仅材料组件）"),
            // entity.salesquotationproduct.components
            new CultureLineSeedItem("entity.salesquotationproduct.components", "ja-JP", "BOM 构成组件快照_jp", "BOM 构成组件快照（仅材料组件）"),
            // entity.salesquotationproduct.components
            new CultureLineSeedItem("entity.salesquotationproduct.components", "zh-CN", "BOM 构成组件快照", "BOM 构成组件快照（仅材料组件）"),
            // entity.salesquotationproduct.components
            new CultureLineSeedItem("entity.salesquotationproduct.components", "zh-HK", "BOM 构成组件快照_hk", "BOM 构成组件快照（仅材料组件）"),

            // entity.salesquotationproduct.operations
            new CultureLineSeedItem("entity.salesquotationproduct.operations", "en-US", "工序快照_us", "工序快照"),
            // entity.salesquotationproduct.operations
            new CultureLineSeedItem("entity.salesquotationproduct.operations", "ja-JP", "工序快照_jp", "工序快照"),
            // entity.salesquotationproduct.operations
            new CultureLineSeedItem("entity.salesquotationproduct.operations", "zh-CN", "工序快照", "工序快照"),
            // entity.salesquotationproduct.operations
            new CultureLineSeedItem("entity.salesquotationproduct.operations", "zh-HK", "工序快照_hk", "工序快照"),

            // entity.salesquotationproduct.toolings
            new CultureLineSeedItem("entity.salesquotationproduct.toolings", "en-US", "模具装备明细_us", "模具装备明细（一手维护；可多行）"),
            // entity.salesquotationproduct.toolings
            new CultureLineSeedItem("entity.salesquotationproduct.toolings", "ja-JP", "模具装备明细_jp", "模具装备明细（一手维护；可多行）"),
            // entity.salesquotationproduct.toolings
            new CultureLineSeedItem("entity.salesquotationproduct.toolings", "zh-CN", "模具装备明细", "模具装备明细（一手维护；可多行）"),
            // entity.salesquotationproduct.toolings
            new CultureLineSeedItem("entity.salesquotationproduct.toolings", "zh-HK", "模具装备明细_hk", "模具装备明细（一手维护；可多行）"),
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
