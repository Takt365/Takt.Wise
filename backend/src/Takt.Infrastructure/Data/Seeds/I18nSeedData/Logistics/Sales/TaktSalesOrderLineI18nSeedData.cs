// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesOrderLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesOrderLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSalesOrderLine 实体国际化翻译种子（键前缀 entity.salesorderline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesOrderLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesOrderLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesorderline 实体翻译...", tenantCode);

        foreach (var item in GetSalesOrderLineTranslations())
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

        TaktLogger.Information("TaktSalesOrderLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesOrderLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesorderline._self / entity.salesorderline.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesOrderLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesorderline._self
            new CultureLineSeedItem("entity.salesorderline._self", "en-US", "Sales Order Line Information_us", "实体名称"),
            // entity.salesorderline._self
            new CultureLineSeedItem("entity.salesorderline._self", "ja-JP", "销售订单明细信息_jp", "实体名称"),
            // entity.salesorderline._self
            new CultureLineSeedItem("entity.salesorderline._self", "zh-CN", "销售订单明细信息", "实体名称"),
            // entity.salesorderline._self
            new CultureLineSeedItem("entity.salesorderline._self", "zh-HK", "销售订单明细信息_hk", "实体名称"),

            // entity.salesorderline.salesorderheaderid
            new CultureLineSeedItem("entity.salesorderline.salesorderheaderid", "en-US", "销售订单ID_us", "销售订单（选项 TaktSalesOrderHeaders/options；DictValue=Id）"),
            // entity.salesorderline.salesorderheaderid
            new CultureLineSeedItem("entity.salesorderline.salesorderheaderid", "ja-JP", "销售订单ID_jp", "销售订单（选项 TaktSalesOrderHeaders/options；DictValue=Id）"),
            // entity.salesorderline.salesorderheaderid
            new CultureLineSeedItem("entity.salesorderline.salesorderheaderid", "zh-CN", "销售订单ID", "销售订单（选项 TaktSalesOrderHeaders/options；DictValue=Id）"),
            // entity.salesorderline.salesorderheaderid
            new CultureLineSeedItem("entity.salesorderline.salesorderheaderid", "zh-HK", "销售订单ID_hk", "销售订单（选项 TaktSalesOrderHeaders/options；DictValue=Id）"),

            // entity.salesorderline.salesordercode
            new CultureLineSeedItem("entity.salesorderline.salesordercode", "en-US", "销售订单编码_us", "销售订单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.salesorderline.salesordercode
            new CultureLineSeedItem("entity.salesorderline.salesordercode", "ja-JP", "销售订单编码_jp", "销售订单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.salesorderline.salesordercode
            new CultureLineSeedItem("entity.salesorderline.salesordercode", "zh-CN", "销售订单编码", "销售订单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.salesorderline.salesordercode
            new CultureLineSeedItem("entity.salesorderline.salesordercode", "zh-HK", "销售订单编码_hk", "销售订单编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.salesorderline.linenumber
            new CultureLineSeedItem("entity.salesorderline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.salesorderline.linenumber
            new CultureLineSeedItem("entity.salesorderline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.salesorderline.linenumber
            new CultureLineSeedItem("entity.salesorderline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.salesorderline.linenumber
            new CultureLineSeedItem("entity.salesorderline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.salesorderline.materialcode
            new CultureLineSeedItem("entity.salesorderline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.salesorderline.materialcode
            new CultureLineSeedItem("entity.salesorderline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.salesorderline.materialcode
            new CultureLineSeedItem("entity.salesorderline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.salesorderline.materialcode
            new CultureLineSeedItem("entity.salesorderline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.salesorderline.materialdescription
            new CultureLineSeedItem("entity.salesorderline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesorderline.materialdescription
            new CultureLineSeedItem("entity.salesorderline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesorderline.materialdescription
            new CultureLineSeedItem("entity.salesorderline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesorderline.materialdescription
            new CultureLineSeedItem("entity.salesorderline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.salesorderline.materialspecification
            new CultureLineSeedItem("entity.salesorderline.materialspecification", "en-US", "物料规格_us", "物料规格（回填：随物料）"),
            // entity.salesorderline.materialspecification
            new CultureLineSeedItem("entity.salesorderline.materialspecification", "ja-JP", "物料规格_jp", "物料规格（回填：随物料）"),
            // entity.salesorderline.materialspecification
            new CultureLineSeedItem("entity.salesorderline.materialspecification", "zh-CN", "物料规格", "物料规格（回填：随物料）"),
            // entity.salesorderline.materialspecification
            new CultureLineSeedItem("entity.salesorderline.materialspecification", "zh-HK", "物料规格_hk", "物料规格（回填：随物料）"),

            // entity.salesorderline.salesunit
            new CultureLineSeedItem("entity.salesorderline.salesunit", "en-US", "销售单位_us", "销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.salesorderline.salesunit
            new CultureLineSeedItem("entity.salesorderline.salesunit", "ja-JP", "销售单位_jp", "销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.salesorderline.salesunit
            new CultureLineSeedItem("entity.salesorderline.salesunit", "zh-CN", "销售单位", "销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.salesorderline.salesunit
            new CultureLineSeedItem("entity.salesorderline.salesunit", "zh-HK", "销售单位_hk", "销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.salesorderline.orderquantity
            new CultureLineSeedItem("entity.salesorderline.orderquantity", "en-US", "订购数量_us", "订购数量（基本单位数量）"),
            // entity.salesorderline.orderquantity
            new CultureLineSeedItem("entity.salesorderline.orderquantity", "ja-JP", "订购数量_jp", "订购数量（基本单位数量）"),
            // entity.salesorderline.orderquantity
            new CultureLineSeedItem("entity.salesorderline.orderquantity", "zh-CN", "订购数量", "订购数量（基本单位数量）"),
            // entity.salesorderline.orderquantity
            new CultureLineSeedItem("entity.salesorderline.orderquantity", "zh-HK", "订购数量_hk", "订购数量（基本单位数量）"),

            // entity.salesorderline.pricingconditioncode
            new CultureLineSeedItem("entity.salesorderline.pricingconditioncode", "en-US", "定价条件编码_us", "定价条件编码（选项 TaktSalesConditionHeaders/options；DictValue=SalesConditionCode）"),
            // entity.salesorderline.pricingconditioncode
            new CultureLineSeedItem("entity.salesorderline.pricingconditioncode", "ja-JP", "定价条件编码_jp", "定价条件编码（选项 TaktSalesConditionHeaders/options；DictValue=SalesConditionCode）"),
            // entity.salesorderline.pricingconditioncode
            new CultureLineSeedItem("entity.salesorderline.pricingconditioncode", "zh-CN", "定价条件编码", "定价条件编码（选项 TaktSalesConditionHeaders/options；DictValue=SalesConditionCode）"),
            // entity.salesorderline.pricingconditioncode
            new CultureLineSeedItem("entity.salesorderline.pricingconditioncode", "zh-HK", "定价条件编码_hk", "定价条件编码（选项 TaktSalesConditionHeaders/options；DictValue=SalesConditionCode）"),

            // entity.salesorderline.pricingconditionlinenumber
            new CultureLineSeedItem("entity.salesorderline.pricingconditionlinenumber", "en-US", "定价条件行号_us", "定价条件行号（对应 TaktSalesConditionLine.SalesConditionSeq）"),
            // entity.salesorderline.pricingconditionlinenumber
            new CultureLineSeedItem("entity.salesorderline.pricingconditionlinenumber", "ja-JP", "定价条件行号_jp", "定价条件行号（对应 TaktSalesConditionLine.SalesConditionSeq）"),
            // entity.salesorderline.pricingconditionlinenumber
            new CultureLineSeedItem("entity.salesorderline.pricingconditionlinenumber", "zh-CN", "定价条件行号", "定价条件行号（对应 TaktSalesConditionLine.SalesConditionSeq）"),
            // entity.salesorderline.pricingconditionlinenumber
            new CultureLineSeedItem("entity.salesorderline.pricingconditionlinenumber", "zh-HK", "定价条件行号_hk", "定价条件行号（对应 TaktSalesConditionLine.SalesConditionSeq）"),

            // entity.salesorderline.salesquotationcode
            new CultureLineSeedItem("entity.salesorderline.salesquotationcode", "en-US", "来源销售报价编码_us", "来源销售报价编码（选项 TaktSalesQuotationHeaders/options；DictValue=SalesQuotationCode）"),
            // entity.salesorderline.salesquotationcode
            new CultureLineSeedItem("entity.salesorderline.salesquotationcode", "ja-JP", "来源销售报价编码_jp", "来源销售报价编码（选项 TaktSalesQuotationHeaders/options；DictValue=SalesQuotationCode）"),
            // entity.salesorderline.salesquotationcode
            new CultureLineSeedItem("entity.salesorderline.salesquotationcode", "zh-CN", "来源销售报价编码", "来源销售报价编码（选项 TaktSalesQuotationHeaders/options；DictValue=SalesQuotationCode）"),
            // entity.salesorderline.salesquotationcode
            new CultureLineSeedItem("entity.salesorderline.salesquotationcode", "zh-HK", "来源销售报价编码_hk", "来源销售报价编码（选项 TaktSalesQuotationHeaders/options；DictValue=SalesQuotationCode）"),

            // entity.salesorderline.salesquotationlinenumber
            new CultureLineSeedItem("entity.salesorderline.salesquotationlinenumber", "en-US", "来源销售报价行号_us", "来源销售报价行号（选项对应该销售报价成品行的行号；对应 TaktSalesQuotationProduct.LineNumber）"),
            // entity.salesorderline.salesquotationlinenumber
            new CultureLineSeedItem("entity.salesorderline.salesquotationlinenumber", "ja-JP", "来源销售报价行号_jp", "来源销售报价行号（选项对应该销售报价成品行的行号；对应 TaktSalesQuotationProduct.LineNumber）"),
            // entity.salesorderline.salesquotationlinenumber
            new CultureLineSeedItem("entity.salesorderline.salesquotationlinenumber", "zh-CN", "来源销售报价行号", "来源销售报价行号（选项对应该销售报价成品行的行号；对应 TaktSalesQuotationProduct.LineNumber）"),
            // entity.salesorderline.salesquotationlinenumber
            new CultureLineSeedItem("entity.salesorderline.salesquotationlinenumber", "zh-HK", "来源销售报价行号_hk", "来源销售报价行号（选项对应该销售报价成品行的行号；对应 TaktSalesQuotationProduct.LineNumber）"),

            // entity.salesorderline.requireddeliverydate
            new CultureLineSeedItem("entity.salesorderline.requireddeliverydate", "en-US", "要求交货日期_us", "要求交货日期"),
            // entity.salesorderline.requireddeliverydate
            new CultureLineSeedItem("entity.salesorderline.requireddeliverydate", "ja-JP", "要求交货日期_jp", "要求交货日期"),
            // entity.salesorderline.requireddeliverydate
            new CultureLineSeedItem("entity.salesorderline.requireddeliverydate", "zh-CN", "要求交货日期", "要求交货日期"),
            // entity.salesorderline.requireddeliverydate
            new CultureLineSeedItem("entity.salesorderline.requireddeliverydate", "zh-HK", "要求交货日期_hk", "要求交货日期"),

            // entity.salesorderline.actualdeliverydate
            new CultureLineSeedItem("entity.salesorderline.actualdeliverydate", "en-US", "实际交货日期_us", "实际交货日期"),
            // entity.salesorderline.actualdeliverydate
            new CultureLineSeedItem("entity.salesorderline.actualdeliverydate", "ja-JP", "实际交货日期_jp", "实际交货日期"),
            // entity.salesorderline.actualdeliverydate
            new CultureLineSeedItem("entity.salesorderline.actualdeliverydate", "zh-CN", "实际交货日期", "实际交货日期"),
            // entity.salesorderline.actualdeliverydate
            new CultureLineSeedItem("entity.salesorderline.actualdeliverydate", "zh-HK", "实际交货日期_hk", "实际交货日期"),

            // entity.salesorderline.planneddeliverytime
            new CultureLineSeedItem("entity.salesorderline.planneddeliverytime", "en-US", "计划交货时间_us", "计划交货时间（天数，整数；默认 30）"),
            // entity.salesorderline.planneddeliverytime
            new CultureLineSeedItem("entity.salesorderline.planneddeliverytime", "ja-JP", "计划交货时间_jp", "计划交货时间（天数，整数；默认 30）"),
            // entity.salesorderline.planneddeliverytime
            new CultureLineSeedItem("entity.salesorderline.planneddeliverytime", "zh-CN", "计划交货时间", "计划交货时间（天数，整数；默认 30）"),
            // entity.salesorderline.planneddeliverytime
            new CultureLineSeedItem("entity.salesorderline.planneddeliverytime", "zh-HK", "计划交货时间_hk", "计划交货时间（天数，整数；默认 30）"),

            // entity.salesorderline.minorderquantity
            new CultureLineSeedItem("entity.salesorderline.minorderquantity", "en-US", "最小起订量_us", "最小起订量（基本单位数量，整数）"),
            // entity.salesorderline.minorderquantity
            new CultureLineSeedItem("entity.salesorderline.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（基本单位数量，整数）"),
            // entity.salesorderline.minorderquantity
            new CultureLineSeedItem("entity.salesorderline.minorderquantity", "zh-CN", "最小起订量", "最小起订量（基本单位数量，整数）"),
            // entity.salesorderline.minorderquantity
            new CultureLineSeedItem("entity.salesorderline.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（基本单位数量，整数）"),

            // entity.salesorderline.targetquantity
            new CultureLineSeedItem("entity.salesorderline.targetquantity", "en-US", "目标数量_us", "目标数量（基本单位数量）"),
            // entity.salesorderline.targetquantity
            new CultureLineSeedItem("entity.salesorderline.targetquantity", "ja-JP", "目标数量_jp", "目标数量（基本单位数量）"),
            // entity.salesorderline.targetquantity
            new CultureLineSeedItem("entity.salesorderline.targetquantity", "zh-CN", "目标数量", "目标数量（基本单位数量）"),
            // entity.salesorderline.targetquantity
            new CultureLineSeedItem("entity.salesorderline.targetquantity", "zh-HK", "目标数量_hk", "目标数量（基本单位数量）"),

            // entity.salesorderline.shippedquantity
            new CultureLineSeedItem("entity.salesorderline.shippedquantity", "en-US", "已发货数量_us", "已发货数量（基本单位数量）"),
            // entity.salesorderline.shippedquantity
            new CultureLineSeedItem("entity.salesorderline.shippedquantity", "ja-JP", "已发货数量_jp", "已发货数量（基本单位数量）"),
            // entity.salesorderline.shippedquantity
            new CultureLineSeedItem("entity.salesorderline.shippedquantity", "zh-CN", "已发货数量", "已发货数量（基本单位数量）"),
            // entity.salesorderline.shippedquantity
            new CultureLineSeedItem("entity.salesorderline.shippedquantity", "zh-HK", "已发货数量_hk", "已发货数量（基本单位数量）"),

            // entity.salesorderline.shippedamount
            new CultureLineSeedItem("entity.salesorderline.shippedamount", "en-US", "已发货金额_us", "已发货金额（精确到分）"),
            // entity.salesorderline.shippedamount
            new CultureLineSeedItem("entity.salesorderline.shippedamount", "ja-JP", "已发货金额_jp", "已发货金额（精确到分）"),
            // entity.salesorderline.shippedamount
            new CultureLineSeedItem("entity.salesorderline.shippedamount", "zh-CN", "已发货金额", "已发货金额（精确到分）"),
            // entity.salesorderline.shippedamount
            new CultureLineSeedItem("entity.salesorderline.shippedamount", "zh-HK", "已发货金额_hk", "已发货金额（精确到分）"),

            // entity.salesorderline.receivedamount
            new CultureLineSeedItem("entity.salesorderline.receivedamount", "en-US", "已收款金额_us", "已收款金额（精确到分）"),
            // entity.salesorderline.receivedamount
            new CultureLineSeedItem("entity.salesorderline.receivedamount", "ja-JP", "已收款金额_jp", "已收款金额（精确到分）"),
            // entity.salesorderline.receivedamount
            new CultureLineSeedItem("entity.salesorderline.receivedamount", "zh-CN", "已收款金额", "已收款金额（精确到分）"),
            // entity.salesorderline.receivedamount
            new CultureLineSeedItem("entity.salesorderline.receivedamount", "zh-HK", "已收款金额_hk", "已收款金额（精确到分）"),

            // entity.salesorderline.salesperunit
            new CultureLineSeedItem("entity.salesorderline.salesperunit", "en-US", "价格单位_us", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.salesorderline.salesperunit
            new CultureLineSeedItem("entity.salesorderline.salesperunit", "ja-JP", "价格单位_jp", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.salesorderline.salesperunit
            new CultureLineSeedItem("entity.salesorderline.salesperunit", "zh-CN", "价格单位", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),
            // entity.salesorderline.salesperunit
            new CultureLineSeedItem("entity.salesorderline.salesperunit", "zh-HK", "价格单位_hk", "价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）"),

            // entity.salesorderline.salesunitprice
            new CultureLineSeedItem("entity.salesorderline.salesunitprice", "en-US", "销售单价_us", "销售单价"),
            // entity.salesorderline.salesunitprice
            new CultureLineSeedItem("entity.salesorderline.salesunitprice", "ja-JP", "销售单价_jp", "销售单价"),
            // entity.salesorderline.salesunitprice
            new CultureLineSeedItem("entity.salesorderline.salesunitprice", "zh-CN", "销售单价", "销售单价"),
            // entity.salesorderline.salesunitprice
            new CultureLineSeedItem("entity.salesorderline.salesunitprice", "zh-HK", "销售单价_hk", "销售单价"),

            // entity.salesorderline.taxincludedamount
            new CultureLineSeedItem("entity.salesorderline.taxincludedamount", "en-US", "含税金额_us", "含税金额（未税金额 + 税费，保存时回填）"),
            // entity.salesorderline.taxincludedamount
            new CultureLineSeedItem("entity.salesorderline.taxincludedamount", "ja-JP", "含税金额_jp", "含税金额（未税金额 + 税费，保存时回填）"),
            // entity.salesorderline.taxincludedamount
            new CultureLineSeedItem("entity.salesorderline.taxincludedamount", "zh-CN", "含税金额", "含税金额（未税金额 + 税费，保存时回填）"),
            // entity.salesorderline.taxincludedamount
            new CultureLineSeedItem("entity.salesorderline.taxincludedamount", "zh-HK", "含税金额_hk", "含税金额（未税金额 + 税费，保存时回填）"),

            // entity.salesorderline.untaxedamount
            new CultureLineSeedItem("entity.salesorderline.untaxedamount", "en-US", "未税金额_us", "未税金额（订购数量 × 销售单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）"),
            // entity.salesorderline.untaxedamount
            new CultureLineSeedItem("entity.salesorderline.untaxedamount", "ja-JP", "未税金额_jp", "未税金额（订购数量 × 销售单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）"),
            // entity.salesorderline.untaxedamount
            new CultureLineSeedItem("entity.salesorderline.untaxedamount", "zh-CN", "未税金额", "未税金额（订购数量 × 销售单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）"),
            // entity.salesorderline.untaxedamount
            new CultureLineSeedItem("entity.salesorderline.untaxedamount", "zh-HK", "未税金额_hk", "未税金额（订购数量 × 销售单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）"),

            // entity.salesorderline.taxamount
            new CultureLineSeedItem("entity.salesorderline.taxamount", "en-US", "税费_us", "税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）"),
            // entity.salesorderline.taxamount
            new CultureLineSeedItem("entity.salesorderline.taxamount", "ja-JP", "税费_jp", "税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）"),
            // entity.salesorderline.taxamount
            new CultureLineSeedItem("entity.salesorderline.taxamount", "zh-CN", "税费", "税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）"),
            // entity.salesorderline.taxamount
            new CultureLineSeedItem("entity.salesorderline.taxamount", "zh-HK", "税费_hk", "税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）"),

            // entity.salesorderline.salesamount
            new CultureLineSeedItem("entity.salesorderline.salesamount", "en-US", "销售金额_us", "销售金额（等于未税金额，小数 5 位，保存时回填）"),
            // entity.salesorderline.salesamount
            new CultureLineSeedItem("entity.salesorderline.salesamount", "ja-JP", "销售金额_jp", "销售金额（等于未税金额，小数 5 位，保存时回填）"),
            // entity.salesorderline.salesamount
            new CultureLineSeedItem("entity.salesorderline.salesamount", "zh-CN", "销售金额", "销售金额（等于未税金额，小数 5 位，保存时回填）"),
            // entity.salesorderline.salesamount
            new CultureLineSeedItem("entity.salesorderline.salesamount", "zh-HK", "销售金额_hk", "销售金额（等于未税金额，小数 5 位，保存时回填）"),

            // entity.salesorderline.grossweight
            new CultureLineSeedItem("entity.salesorderline.grossweight", "en-US", "毛重_us", "毛重"),
            // entity.salesorderline.grossweight
            new CultureLineSeedItem("entity.salesorderline.grossweight", "ja-JP", "毛重_jp", "毛重"),
            // entity.salesorderline.grossweight
            new CultureLineSeedItem("entity.salesorderline.grossweight", "zh-CN", "毛重", "毛重"),
            // entity.salesorderline.grossweight
            new CultureLineSeedItem("entity.salesorderline.grossweight", "zh-HK", "毛重_hk", "毛重"),

            // entity.salesorderline.netweight
            new CultureLineSeedItem("entity.salesorderline.netweight", "en-US", "净重_us", "净重"),
            // entity.salesorderline.netweight
            new CultureLineSeedItem("entity.salesorderline.netweight", "ja-JP", "净重_jp", "净重"),
            // entity.salesorderline.netweight
            new CultureLineSeedItem("entity.salesorderline.netweight", "zh-CN", "净重", "净重"),
            // entity.salesorderline.netweight
            new CultureLineSeedItem("entity.salesorderline.netweight", "zh-HK", "净重_hk", "净重"),

            // entity.salesorderline.weightunit
            new CultureLineSeedItem("entity.salesorderline.weightunit", "en-US", "重量单位_us", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.salesorderline.weightunit
            new CultureLineSeedItem("entity.salesorderline.weightunit", "ja-JP", "重量单位_jp", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.salesorderline.weightunit
            new CultureLineSeedItem("entity.salesorderline.weightunit", "zh-CN", "重量单位", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.salesorderline.weightunit
            new CultureLineSeedItem("entity.salesorderline.weightunit", "zh-HK", "重量单位_hk", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),

            // entity.salesorderline.volume
            new CultureLineSeedItem("entity.salesorderline.volume", "en-US", "体积_us", "体积"),
            // entity.salesorderline.volume
            new CultureLineSeedItem("entity.salesorderline.volume", "ja-JP", "体积_jp", "体积"),
            // entity.salesorderline.volume
            new CultureLineSeedItem("entity.salesorderline.volume", "zh-CN", "体积", "体积"),
            // entity.salesorderline.volume
            new CultureLineSeedItem("entity.salesorderline.volume", "zh-HK", "体积_hk", "体积"),

            // entity.salesorderline.volumeunit
            new CultureLineSeedItem("entity.salesorderline.volumeunit", "en-US", "体积单位_us", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.salesorderline.volumeunit
            new CultureLineSeedItem("entity.salesorderline.volumeunit", "ja-JP", "体积单位_jp", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.salesorderline.volumeunit
            new CultureLineSeedItem("entity.salesorderline.volumeunit", "zh-CN", "体积单位", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.salesorderline.volumeunit
            new CultureLineSeedItem("entity.salesorderline.volumeunit", "zh-HK", "体积单位_hk", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),

            // entity.salesorderline.profitcentercode
            new CultureLineSeedItem("entity.salesorderline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesorderline.profitcentercode
            new CultureLineSeedItem("entity.salesorderline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesorderline.profitcentercode
            new CultureLineSeedItem("entity.salesorderline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesorderline.profitcentercode
            new CultureLineSeedItem("entity.salesorderline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),

            // entity.salesorderline.deliverystatus
            new CultureLineSeedItem("entity.salesorderline.deliverystatus", "en-US", "行交货状态_us", "行交货状态（字典 logistics_sales_delivery_status；0=未交货 1=部分交货 2=全部交货）"),
            // entity.salesorderline.deliverystatus
            new CultureLineSeedItem("entity.salesorderline.deliverystatus", "ja-JP", "行交货状态_jp", "行交货状态（字典 logistics_sales_delivery_status；0=未交货 1=部分交货 2=全部交货）"),
            // entity.salesorderline.deliverystatus
            new CultureLineSeedItem("entity.salesorderline.deliverystatus", "zh-CN", "行交货状态", "行交货状态（字典 logistics_sales_delivery_status；0=未交货 1=部分交货 2=全部交货）"),
            // entity.salesorderline.deliverystatus
            new CultureLineSeedItem("entity.salesorderline.deliverystatus", "zh-HK", "行交货状态_hk", "行交货状态（字典 logistics_sales_delivery_status；0=未交货 1=部分交货 2=全部交货）"),

            // entity.salesorderline.isobsolete
            new CultureLineSeedItem("entity.salesorderline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesorderline.isobsolete
            new CultureLineSeedItem("entity.salesorderline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesorderline.isobsolete
            new CultureLineSeedItem("entity.salesorderline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesorderline.isobsolete
            new CultureLineSeedItem("entity.salesorderline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.salesorderline.salesorderheader
            new CultureLineSeedItem("entity.salesorderline.salesorderheader", "en-US", "销售订单主表_us", "销售订单主表"),
            // entity.salesorderline.salesorderheader
            new CultureLineSeedItem("entity.salesorderline.salesorderheader", "ja-JP", "销售订单主表_jp", "销售订单主表"),
            // entity.salesorderline.salesorderheader
            new CultureLineSeedItem("entity.salesorderline.salesorderheader", "zh-CN", "销售订单主表", "销售订单主表"),
            // entity.salesorderline.salesorderheader
            new CultureLineSeedItem("entity.salesorderline.salesorderheader", "zh-HK", "销售订单主表_hk", "销售订单主表"),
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
