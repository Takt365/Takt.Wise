// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials
// 文件名称：TaktMaterialDocumentLineI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：MaterialDocumentLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials;

/// <summary>
/// TaktMaterialDocumentLine 实体国际化翻译种子（键前缀 entity.materialdocumentline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMaterialDocumentLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMaterialDocumentLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 materialdocumentline 实体翻译...", tenantCode);

        foreach (var item in GetMaterialDocumentLineTranslations())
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

        TaktLogger.Information("TaktMaterialDocumentLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMaterialDocumentLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.materialdocumentline._self / entity.materialdocumentline.{{field}}；ResourceGroup=Materials；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMaterialDocumentLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.materialdocumentline._self
            new CultureLineSeedItem("entity.materialdocumentline._self", "en-US", "Material Document Line Information_us", "实体名称"),
            // entity.materialdocumentline._self
            new CultureLineSeedItem("entity.materialdocumentline._self", "ja-JP", "Takt物料凭证行项目信息_jp", "实体名称"),
            // entity.materialdocumentline._self
            new CultureLineSeedItem("entity.materialdocumentline._self", "zh-CN", "Takt物料凭证行项目信息", "实体名称"),
            // entity.materialdocumentline._self
            new CultureLineSeedItem("entity.materialdocumentline._self", "zh-HK", "Takt物料凭证行项目信息_hk", "实体名称"),

            // entity.materialdocumentline.materialdocumentheaderid
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentheaderid", "en-US", "物料凭证ID_us", "物料凭证ID（选项 TaktMaterialDocumentHeaders/options；DictValue=Id）"),
            // entity.materialdocumentline.materialdocumentheaderid
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentheaderid", "ja-JP", "物料凭证ID_jp", "物料凭证ID（选项 TaktMaterialDocumentHeaders/options；DictValue=Id）"),
            // entity.materialdocumentline.materialdocumentheaderid
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentheaderid", "zh-CN", "物料凭证ID", "物料凭证ID（选项 TaktMaterialDocumentHeaders/options；DictValue=Id）"),
            // entity.materialdocumentline.materialdocumentheaderid
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentheaderid", "zh-HK", "物料凭证ID_hk", "物料凭证ID（选项 TaktMaterialDocumentHeaders/options；DictValue=Id）"),

            // entity.materialdocumentline.materialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentcode", "en-US", "物料凭证_us", "物料凭证（冗余：按对应 Id 取主数据名称联动）"),
            // entity.materialdocumentline.materialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentcode", "ja-JP", "物料凭证_jp", "物料凭证（冗余：按对应 Id 取主数据名称联动）"),
            // entity.materialdocumentline.materialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentcode", "zh-CN", "物料凭证", "物料凭证（冗余：按对应 Id 取主数据名称联动）"),
            // entity.materialdocumentline.materialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentcode", "zh-HK", "物料凭证_hk", "物料凭证（冗余：按对应 Id 取主数据名称联动）"),

            // entity.materialdocumentline.linenumber
            new CultureLineSeedItem("entity.materialdocumentline.linenumber", "en-US", "物料凭证项目_us", "物料凭证项目（行号步长生成器用 int，固定步长=10）"),
            // entity.materialdocumentline.linenumber
            new CultureLineSeedItem("entity.materialdocumentline.linenumber", "ja-JP", "物料凭证项目_jp", "物料凭证项目（行号步长生成器用 int，固定步长=10）"),
            // entity.materialdocumentline.linenumber
            new CultureLineSeedItem("entity.materialdocumentline.linenumber", "zh-CN", "物料凭证项目", "物料凭证项目（行号步长生成器用 int，固定步长=10）"),
            // entity.materialdocumentline.linenumber
            new CultureLineSeedItem("entity.materialdocumentline.linenumber", "zh-HK", "物料凭证项目_hk", "物料凭证项目（行号步长生成器用 int，固定步长=10）"),

            // entity.materialdocumentline.lineid
            new CultureLineSeedItem("entity.materialdocumentline.lineid", "en-US", "行标识_us", "行标识"),
            // entity.materialdocumentline.lineid
            new CultureLineSeedItem("entity.materialdocumentline.lineid", "ja-JP", "行标识_jp", "行标识"),
            // entity.materialdocumentline.lineid
            new CultureLineSeedItem("entity.materialdocumentline.lineid", "zh-CN", "行标识", "行标识"),
            // entity.materialdocumentline.lineid
            new CultureLineSeedItem("entity.materialdocumentline.lineid", "zh-HK", "行标识_hk", "行标识"),

            // entity.materialdocumentline.parentlineid
            new CultureLineSeedItem("entity.materialdocumentline.parentlineid", "en-US", "上级行 ID_us", "上级行 ID"),
            // entity.materialdocumentline.parentlineid
            new CultureLineSeedItem("entity.materialdocumentline.parentlineid", "ja-JP", "上级行 ID_jp", "上级行 ID"),
            // entity.materialdocumentline.parentlineid
            new CultureLineSeedItem("entity.materialdocumentline.parentlineid", "zh-CN", "上级行 ID", "上级行 ID"),
            // entity.materialdocumentline.parentlineid
            new CultureLineSeedItem("entity.materialdocumentline.parentlineid", "zh-HK", "上级行 ID_hk", "上级行 ID"),

            // entity.materialdocumentline.linedepth
            new CultureLineSeedItem("entity.materialdocumentline.linedepth", "en-US", "层次结构级别_us", "层次结构级别"),
            // entity.materialdocumentline.linedepth
            new CultureLineSeedItem("entity.materialdocumentline.linedepth", "ja-JP", "层次结构级别_jp", "层次结构级别"),
            // entity.materialdocumentline.linedepth
            new CultureLineSeedItem("entity.materialdocumentline.linedepth", "zh-CN", "层次结构级别", "层次结构级别"),
            // entity.materialdocumentline.linedepth
            new CultureLineSeedItem("entity.materialdocumentline.linedepth", "zh-HK", "层次结构级别_hk", "层次结构级别"),

            // entity.materialdocumentline.movementtype
            new CultureLineSeedItem("entity.materialdocumentline.movementtype", "en-US", "移动类型_us", "移动类型（字典 logistics_materials_movement_type）"),
            // entity.materialdocumentline.movementtype
            new CultureLineSeedItem("entity.materialdocumentline.movementtype", "ja-JP", "移动类型_jp", "移动类型（字典 logistics_materials_movement_type）"),
            // entity.materialdocumentline.movementtype
            new CultureLineSeedItem("entity.materialdocumentline.movementtype", "zh-CN", "移动类型", "移动类型（字典 logistics_materials_movement_type）"),
            // entity.materialdocumentline.movementtype
            new CultureLineSeedItem("entity.materialdocumentline.movementtype", "zh-HK", "移动类型_hk", "移动类型（字典 logistics_materials_movement_type）"),

            // entity.materialdocumentline.autocreatedflag
            new CultureLineSeedItem("entity.materialdocumentline.autocreatedflag", "en-US", "项目自动创建_us", "项目自动创建"),
            // entity.materialdocumentline.autocreatedflag
            new CultureLineSeedItem("entity.materialdocumentline.autocreatedflag", "ja-JP", "项目自动创建_jp", "项目自动创建"),
            // entity.materialdocumentline.autocreatedflag
            new CultureLineSeedItem("entity.materialdocumentline.autocreatedflag", "zh-CN", "项目自动创建", "项目自动创建"),
            // entity.materialdocumentline.autocreatedflag
            new CultureLineSeedItem("entity.materialdocumentline.autocreatedflag", "zh-HK", "项目自动创建_hk", "项目自动创建"),

            // entity.materialdocumentline.materialcode
            new CultureLineSeedItem("entity.materialdocumentline.materialcode", "en-US", "物料_us", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.materialdocumentline.materialcode
            new CultureLineSeedItem("entity.materialdocumentline.materialcode", "ja-JP", "物料_jp", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.materialdocumentline.materialcode
            new CultureLineSeedItem("entity.materialdocumentline.materialcode", "zh-CN", "物料", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.materialdocumentline.materialcode
            new CultureLineSeedItem("entity.materialdocumentline.materialcode", "zh-HK", "物料_hk", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.materialdocumentline.warehousecode
            new CultureLineSeedItem("entity.materialdocumentline.warehousecode", "en-US", "库存地点_us", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),
            // entity.materialdocumentline.warehousecode
            new CultureLineSeedItem("entity.materialdocumentline.warehousecode", "ja-JP", "库存地点_jp", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),
            // entity.materialdocumentline.warehousecode
            new CultureLineSeedItem("entity.materialdocumentline.warehousecode", "zh-CN", "库存地点", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),
            // entity.materialdocumentline.warehousecode
            new CultureLineSeedItem("entity.materialdocumentline.warehousecode", "zh-HK", "库存地点_hk", "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）"),

            // entity.materialdocumentline.prodbatch
            new CultureLineSeedItem("entity.materialdocumentline.prodbatch", "en-US", "批次_us", "批次"),
            // entity.materialdocumentline.prodbatch
            new CultureLineSeedItem("entity.materialdocumentline.prodbatch", "ja-JP", "批次_jp", "批次"),
            // entity.materialdocumentline.prodbatch
            new CultureLineSeedItem("entity.materialdocumentline.prodbatch", "zh-CN", "批次", "批次"),
            // entity.materialdocumentline.prodbatch
            new CultureLineSeedItem("entity.materialdocumentline.prodbatch", "zh-HK", "批次_hk", "批次"),

            // entity.materialdocumentline.stocktype
            new CultureLineSeedItem("entity.materialdocumentline.stocktype", "en-US", "库存类型_us", "库存类型（字典 logistics_stock_type）"),
            // entity.materialdocumentline.stocktype
            new CultureLineSeedItem("entity.materialdocumentline.stocktype", "ja-JP", "库存类型_jp", "库存类型（字典 logistics_stock_type）"),
            // entity.materialdocumentline.stocktype
            new CultureLineSeedItem("entity.materialdocumentline.stocktype", "zh-CN", "库存类型", "库存类型（字典 logistics_stock_type）"),
            // entity.materialdocumentline.stocktype
            new CultureLineSeedItem("entity.materialdocumentline.stocktype", "zh-HK", "库存类型_hk", "库存类型（字典 logistics_stock_type）"),

            // entity.materialdocumentline.restrictedstockflag
            new CultureLineSeedItem("entity.materialdocumentline.restrictedstockflag", "en-US", "批次限制_us", "批次限制"),
            // entity.materialdocumentline.restrictedstockflag
            new CultureLineSeedItem("entity.materialdocumentline.restrictedstockflag", "ja-JP", "批次限制_jp", "批次限制"),
            // entity.materialdocumentline.restrictedstockflag
            new CultureLineSeedItem("entity.materialdocumentline.restrictedstockflag", "zh-CN", "批次限制", "批次限制"),
            // entity.materialdocumentline.restrictedstockflag
            new CultureLineSeedItem("entity.materialdocumentline.restrictedstockflag", "zh-HK", "批次限制_hk", "批次限制"),

            // entity.materialdocumentline.specialstock
            new CultureLineSeedItem("entity.materialdocumentline.specialstock", "en-US", "特殊库存_us", "特殊库存（字典 logistics_materials_special_stock_type）"),
            // entity.materialdocumentline.specialstock
            new CultureLineSeedItem("entity.materialdocumentline.specialstock", "ja-JP", "特殊库存_jp", "特殊库存（字典 logistics_materials_special_stock_type）"),
            // entity.materialdocumentline.specialstock
            new CultureLineSeedItem("entity.materialdocumentline.specialstock", "zh-CN", "特殊库存", "特殊库存（字典 logistics_materials_special_stock_type）"),
            // entity.materialdocumentline.specialstock
            new CultureLineSeedItem("entity.materialdocumentline.specialstock", "zh-HK", "特殊库存_hk", "特殊库存（字典 logistics_materials_special_stock_type）"),

            // entity.materialdocumentline.suppliercode
            new CultureLineSeedItem("entity.materialdocumentline.suppliercode", "en-US", "供应商_us", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.materialdocumentline.suppliercode
            new CultureLineSeedItem("entity.materialdocumentline.suppliercode", "ja-JP", "供应商_jp", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.materialdocumentline.suppliercode
            new CultureLineSeedItem("entity.materialdocumentline.suppliercode", "zh-CN", "供应商", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.materialdocumentline.suppliercode
            new CultureLineSeedItem("entity.materialdocumentline.suppliercode", "zh-HK", "供应商_hk", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.materialdocumentline.customercode
            new CultureLineSeedItem("entity.materialdocumentline.customercode", "en-US", "客户_us", "客户（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.materialdocumentline.customercode
            new CultureLineSeedItem("entity.materialdocumentline.customercode", "ja-JP", "客户_jp", "客户（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.materialdocumentline.customercode
            new CultureLineSeedItem("entity.materialdocumentline.customercode", "zh-CN", "客户", "客户（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.materialdocumentline.customercode
            new CultureLineSeedItem("entity.materialdocumentline.customercode", "zh-HK", "客户_hk", "客户（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.materialdocumentline.debitcreditindicator
            new CultureLineSeedItem("entity.materialdocumentline.debitcreditindicator", "en-US", "借贷标识_us", "借贷标识（S=借方入库/增加，H=贷方冲销退货/减少；入库实绩统计按此加减，不以移动类型取反）"),
            // entity.materialdocumentline.debitcreditindicator
            new CultureLineSeedItem("entity.materialdocumentline.debitcreditindicator", "ja-JP", "借贷标识_jp", "借贷标识（S=借方入库/增加，H=贷方冲销退货/减少；入库实绩统计按此加减，不以移动类型取反）"),
            // entity.materialdocumentline.debitcreditindicator
            new CultureLineSeedItem("entity.materialdocumentline.debitcreditindicator", "zh-CN", "借贷标识", "借贷标识（S=借方入库/增加，H=贷方冲销退货/减少；入库实绩统计按此加减，不以移动类型取反）"),
            // entity.materialdocumentline.debitcreditindicator
            new CultureLineSeedItem("entity.materialdocumentline.debitcreditindicator", "zh-HK", "借贷标识_hk", "借贷标识（S=借方入库/增加，H=贷方冲销退货/减少；入库实绩统计按此加减，不以移动类型取反）"),

            // entity.materialdocumentline.currencycode
            new CultureLineSeedItem("entity.materialdocumentline.currencycode", "en-US", "货币_us", "货币（字典 accounting_financial_currency_code）"),
            // entity.materialdocumentline.currencycode
            new CultureLineSeedItem("entity.materialdocumentline.currencycode", "ja-JP", "货币_jp", "货币（字典 accounting_financial_currency_code）"),
            // entity.materialdocumentline.currencycode
            new CultureLineSeedItem("entity.materialdocumentline.currencycode", "zh-CN", "货币", "货币（字典 accounting_financial_currency_code）"),
            // entity.materialdocumentline.currencycode
            new CultureLineSeedItem("entity.materialdocumentline.currencycode", "zh-HK", "货币_hk", "货币（字典 accounting_financial_currency_code）"),

            // entity.materialdocumentline.localcurrencyamount
            new CultureLineSeedItem("entity.materialdocumentline.localcurrencyamount", "en-US", "本位币金额_us", "本位币金额"),
            // entity.materialdocumentline.localcurrencyamount
            new CultureLineSeedItem("entity.materialdocumentline.localcurrencyamount", "ja-JP", "本位币金额_jp", "本位币金额"),
            // entity.materialdocumentline.localcurrencyamount
            new CultureLineSeedItem("entity.materialdocumentline.localcurrencyamount", "zh-CN", "本位币金额", "本位币金额"),
            // entity.materialdocumentline.localcurrencyamount
            new CultureLineSeedItem("entity.materialdocumentline.localcurrencyamount", "zh-HK", "本位币金额_hk", "本位币金额"),

            // entity.materialdocumentline.alternativeamount
            new CultureLineSeedItem("entity.materialdocumentline.alternativeamount", "en-US", "金额_us", "金额"),
            // entity.materialdocumentline.alternativeamount
            new CultureLineSeedItem("entity.materialdocumentline.alternativeamount", "ja-JP", "金额_jp", "金额"),
            // entity.materialdocumentline.alternativeamount
            new CultureLineSeedItem("entity.materialdocumentline.alternativeamount", "zh-CN", "金额", "金额"),
            // entity.materialdocumentline.alternativeamount
            new CultureLineSeedItem("entity.materialdocumentline.alternativeamount", "zh-HK", "金额_hk", "金额"),

            // entity.materialdocumentline.quantity
            new CultureLineSeedItem("entity.materialdocumentline.quantity", "en-US", "数量_us", "数量（基本计量单位）"),
            // entity.materialdocumentline.quantity
            new CultureLineSeedItem("entity.materialdocumentline.quantity", "ja-JP", "数量_jp", "数量（基本计量单位）"),
            // entity.materialdocumentline.quantity
            new CultureLineSeedItem("entity.materialdocumentline.quantity", "zh-CN", "数量", "数量（基本计量单位）"),
            // entity.materialdocumentline.quantity
            new CultureLineSeedItem("entity.materialdocumentline.quantity", "zh-HK", "数量_hk", "数量（基本计量单位）"),

            // entity.materialdocumentline.baseunit
            new CultureLineSeedItem("entity.materialdocumentline.baseunit", "en-US", "基本计量单位_us", "基本计量单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.materialdocumentline.baseunit
            new CultureLineSeedItem("entity.materialdocumentline.baseunit", "ja-JP", "基本计量单位_jp", "基本计量单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.materialdocumentline.baseunit
            new CultureLineSeedItem("entity.materialdocumentline.baseunit", "zh-CN", "基本计量单位", "基本计量单位（字典 logistics_materials_unit_of_measure_code）"),
            // entity.materialdocumentline.baseunit
            new CultureLineSeedItem("entity.materialdocumentline.baseunit", "zh-HK", "基本计量单位_hk", "基本计量单位（字典 logistics_materials_unit_of_measure_code）"),

            // entity.materialdocumentline.entryquantity
            new CultureLineSeedItem("entity.materialdocumentline.entryquantity", "en-US", "输入单位数量_us", "输入单位数量"),
            // entity.materialdocumentline.entryquantity
            new CultureLineSeedItem("entity.materialdocumentline.entryquantity", "ja-JP", "输入单位数量_jp", "输入单位数量"),
            // entity.materialdocumentline.entryquantity
            new CultureLineSeedItem("entity.materialdocumentline.entryquantity", "zh-CN", "输入单位数量", "输入单位数量"),
            // entity.materialdocumentline.entryquantity
            new CultureLineSeedItem("entity.materialdocumentline.entryquantity", "zh-HK", "输入单位数量_hk", "输入单位数量"),

            // entity.materialdocumentline.entryunit
            new CultureLineSeedItem("entity.materialdocumentline.entryunit", "en-US", "条目单位_us", "条目单位"),
            // entity.materialdocumentline.entryunit
            new CultureLineSeedItem("entity.materialdocumentline.entryunit", "ja-JP", "条目单位_jp", "条目单位"),
            // entity.materialdocumentline.entryunit
            new CultureLineSeedItem("entity.materialdocumentline.entryunit", "zh-CN", "条目单位", "条目单位"),
            // entity.materialdocumentline.entryunit
            new CultureLineSeedItem("entity.materialdocumentline.entryunit", "zh-HK", "条目单位_hk", "条目单位"),

            // entity.materialdocumentline.popricequantity
            new CultureLineSeedItem("entity.materialdocumentline.popricequantity", "en-US", "订单价格单位数量_us", "订单价格单位数量"),
            // entity.materialdocumentline.popricequantity
            new CultureLineSeedItem("entity.materialdocumentline.popricequantity", "ja-JP", "订单价格单位数量_jp", "订单价格单位数量"),
            // entity.materialdocumentline.popricequantity
            new CultureLineSeedItem("entity.materialdocumentline.popricequantity", "zh-CN", "订单价格单位数量", "订单价格单位数量"),
            // entity.materialdocumentline.popricequantity
            new CultureLineSeedItem("entity.materialdocumentline.popricequantity", "zh-HK", "订单价格单位数量_hk", "订单价格单位数量"),

            // entity.materialdocumentline.popriceunit
            new CultureLineSeedItem("entity.materialdocumentline.popriceunit", "en-US", "订单价格单位_us", "订单价格单位"),
            // entity.materialdocumentline.popriceunit
            new CultureLineSeedItem("entity.materialdocumentline.popriceunit", "ja-JP", "订单价格单位_jp", "订单价格单位"),
            // entity.materialdocumentline.popriceunit
            new CultureLineSeedItem("entity.materialdocumentline.popriceunit", "zh-CN", "订单价格单位", "订单价格单位"),
            // entity.materialdocumentline.popriceunit
            new CultureLineSeedItem("entity.materialdocumentline.popriceunit", "zh-HK", "订单价格单位_hk", "订单价格单位"),

            // entity.materialdocumentline.purchaseordercode
            new CultureLineSeedItem("entity.materialdocumentline.purchaseordercode", "en-US", "采购订单_us", "采购订单"),
            // entity.materialdocumentline.purchaseordercode
            new CultureLineSeedItem("entity.materialdocumentline.purchaseordercode", "ja-JP", "采购订单_jp", "采购订单"),
            // entity.materialdocumentline.purchaseordercode
            new CultureLineSeedItem("entity.materialdocumentline.purchaseordercode", "zh-CN", "采购订单", "采购订单"),
            // entity.materialdocumentline.purchaseordercode
            new CultureLineSeedItem("entity.materialdocumentline.purchaseordercode", "zh-HK", "采购订单_hk", "采购订单"),

            // entity.materialdocumentline.purchaseorderline
            new CultureLineSeedItem("entity.materialdocumentline.purchaseorderline", "en-US", "项目_us", "采购订单项目"),
            // entity.materialdocumentline.purchaseorderline
            new CultureLineSeedItem("entity.materialdocumentline.purchaseorderline", "ja-JP", "项目_jp", "采购订单项目"),
            // entity.materialdocumentline.purchaseorderline
            new CultureLineSeedItem("entity.materialdocumentline.purchaseorderline", "zh-CN", "项目", "采购订单项目"),
            // entity.materialdocumentline.purchaseorderline
            new CultureLineSeedItem("entity.materialdocumentline.purchaseorderline", "zh-HK", "项目_hk", "采购订单项目"),

            // entity.materialdocumentline.referencedocumentyear
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentyear", "en-US", "参考凭证会计年度_us", "参考凭证会计年度"),
            // entity.materialdocumentline.referencedocumentyear
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentyear", "ja-JP", "参考凭证会计年度_jp", "参考凭证会计年度"),
            // entity.materialdocumentline.referencedocumentyear
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentyear", "zh-CN", "参考凭证会计年度", "参考凭证会计年度"),
            // entity.materialdocumentline.referencedocumentyear
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentyear", "zh-HK", "参考凭证会计年度_hk", "参考凭证会计年度"),

            // entity.materialdocumentline.referencedocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentcode", "en-US", "参考凭证_us", "参考凭证"),
            // entity.materialdocumentline.referencedocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentcode", "ja-JP", "参考凭证_jp", "参考凭证"),
            // entity.materialdocumentline.referencedocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentcode", "zh-CN", "参考凭证", "参考凭证"),
            // entity.materialdocumentline.referencedocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentcode", "zh-HK", "参考凭证_hk", "参考凭证"),

            // entity.materialdocumentline.referencedocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentitem", "en-US", "参考凭证项目_us", "参考凭证项目"),
            // entity.materialdocumentline.referencedocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentitem", "ja-JP", "参考凭证项目_jp", "参考凭证项目"),
            // entity.materialdocumentline.referencedocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentitem", "zh-CN", "参考凭证项目", "参考凭证项目"),
            // entity.materialdocumentline.referencedocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.referencedocumentitem", "zh-HK", "参考凭证项目_hk", "参考凭证项目"),

            // entity.materialdocumentline.originalmaterialdocumentyear
            new CultureLineSeedItem("entity.materialdocumentline.originalmaterialdocumentyear", "en-US", "物料凭证的年份_us", "冲销物料凭证的年份"),
            // entity.materialdocumentline.originalmaterialdocumentyear
            new CultureLineSeedItem("entity.materialdocumentline.originalmaterialdocumentyear", "ja-JP", "物料凭证的年份_jp", "冲销物料凭证的年份"),
            // entity.materialdocumentline.originalmaterialdocumentyear
            new CultureLineSeedItem("entity.materialdocumentline.originalmaterialdocumentyear", "zh-CN", "物料凭证的年份", "冲销物料凭证的年份"),
            // entity.materialdocumentline.originalmaterialdocumentyear
            new CultureLineSeedItem("entity.materialdocumentline.originalmaterialdocumentyear", "zh-HK", "物料凭证的年份_hk", "冲销物料凭证的年份"),

            // entity.materialdocumentline.originalmaterialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.originalmaterialdocumentcode", "en-US", "物料凭证_us", "冲销物料凭证"),
            // entity.materialdocumentline.originalmaterialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.originalmaterialdocumentcode", "ja-JP", "物料凭证_jp", "冲销物料凭证"),
            // entity.materialdocumentline.originalmaterialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.originalmaterialdocumentcode", "zh-CN", "物料凭证", "冲销物料凭证"),
            // entity.materialdocumentline.originalmaterialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.originalmaterialdocumentcode", "zh-HK", "物料凭证_hk", "冲销物料凭证"),

            // entity.materialdocumentline.originallinenumber
            new CultureLineSeedItem("entity.materialdocumentline.originallinenumber", "en-US", "物料凭证项目_us", "冲销物料凭证项目"),
            // entity.materialdocumentline.originallinenumber
            new CultureLineSeedItem("entity.materialdocumentline.originallinenumber", "ja-JP", "物料凭证项目_jp", "冲销物料凭证项目"),
            // entity.materialdocumentline.originallinenumber
            new CultureLineSeedItem("entity.materialdocumentline.originallinenumber", "zh-CN", "物料凭证项目", "冲销物料凭证项目"),
            // entity.materialdocumentline.originallinenumber
            new CultureLineSeedItem("entity.materialdocumentline.originallinenumber", "zh-HK", "物料凭证项目_hk", "冲销物料凭证项目"),

            // entity.materialdocumentline.deliverycompletedflag
            new CultureLineSeedItem("entity.materialdocumentline.deliverycompletedflag", "en-US", "交货已完成_us", "交货已完成"),
            // entity.materialdocumentline.deliverycompletedflag
            new CultureLineSeedItem("entity.materialdocumentline.deliverycompletedflag", "ja-JP", "交货已完成_jp", "交货已完成"),
            // entity.materialdocumentline.deliverycompletedflag
            new CultureLineSeedItem("entity.materialdocumentline.deliverycompletedflag", "zh-CN", "交货已完成", "交货已完成"),
            // entity.materialdocumentline.deliverycompletedflag
            new CultureLineSeedItem("entity.materialdocumentline.deliverycompletedflag", "zh-HK", "交货已完成_hk", "交货已完成"),

            // entity.materialdocumentline.itemtext
            new CultureLineSeedItem("entity.materialdocumentline.itemtext", "en-US", "文本_us", "文本（项目文本最长 50，故 Length=50）"),
            // entity.materialdocumentline.itemtext
            new CultureLineSeedItem("entity.materialdocumentline.itemtext", "ja-JP", "文本_jp", "文本（项目文本最长 50，故 Length=50）"),
            // entity.materialdocumentline.itemtext
            new CultureLineSeedItem("entity.materialdocumentline.itemtext", "zh-CN", "文本", "文本（项目文本最长 50，故 Length=50）"),
            // entity.materialdocumentline.itemtext
            new CultureLineSeedItem("entity.materialdocumentline.itemtext", "zh-HK", "文本_hk", "文本（项目文本最长 50，故 Length=50）"),

            // entity.materialdocumentline.equipmentcode
            new CultureLineSeedItem("entity.materialdocumentline.equipmentcode", "en-US", "设备_us", "设备"),
            // entity.materialdocumentline.equipmentcode
            new CultureLineSeedItem("entity.materialdocumentline.equipmentcode", "ja-JP", "设备_jp", "设备"),
            // entity.materialdocumentline.equipmentcode
            new CultureLineSeedItem("entity.materialdocumentline.equipmentcode", "zh-CN", "设备", "设备"),
            // entity.materialdocumentline.equipmentcode
            new CultureLineSeedItem("entity.materialdocumentline.equipmentcode", "zh-HK", "设备_hk", "设备"),

            // entity.materialdocumentline.goodsrecipient
            new CultureLineSeedItem("entity.materialdocumentline.goodsrecipient", "en-US", "收货方_us", "收货方（最长 12，故 Length=12）"),
            // entity.materialdocumentline.goodsrecipient
            new CultureLineSeedItem("entity.materialdocumentline.goodsrecipient", "ja-JP", "收货方_jp", "收货方（最长 12，故 Length=12）"),
            // entity.materialdocumentline.goodsrecipient
            new CultureLineSeedItem("entity.materialdocumentline.goodsrecipient", "zh-CN", "收货方", "收货方（最长 12，故 Length=12）"),
            // entity.materialdocumentline.goodsrecipient
            new CultureLineSeedItem("entity.materialdocumentline.goodsrecipient", "zh-HK", "收货方_hk", "收货方（最长 12，故 Length=12）"),

            // entity.materialdocumentline.unloadingpoint
            new CultureLineSeedItem("entity.materialdocumentline.unloadingpoint", "en-US", "卸货点_us", "卸货点（最长 25，故 Length=25）"),
            // entity.materialdocumentline.unloadingpoint
            new CultureLineSeedItem("entity.materialdocumentline.unloadingpoint", "ja-JP", "卸货点_jp", "卸货点（最长 25，故 Length=25）"),
            // entity.materialdocumentline.unloadingpoint
            new CultureLineSeedItem("entity.materialdocumentline.unloadingpoint", "zh-CN", "卸货点", "卸货点（最长 25，故 Length=25）"),
            // entity.materialdocumentline.unloadingpoint
            new CultureLineSeedItem("entity.materialdocumentline.unloadingpoint", "zh-HK", "卸货点_hk", "卸货点（最长 25，故 Length=25）"),

            // entity.materialdocumentline.businessareacode
            new CultureLineSeedItem("entity.materialdocumentline.businessareacode", "en-US", "业务范围_us", "业务范围"),
            // entity.materialdocumentline.businessareacode
            new CultureLineSeedItem("entity.materialdocumentline.businessareacode", "ja-JP", "业务范围_jp", "业务范围"),
            // entity.materialdocumentline.businessareacode
            new CultureLineSeedItem("entity.materialdocumentline.businessareacode", "zh-CN", "业务范围", "业务范围"),
            // entity.materialdocumentline.businessareacode
            new CultureLineSeedItem("entity.materialdocumentline.businessareacode", "zh-HK", "业务范围_hk", "业务范围"),

            // entity.materialdocumentline.controllingareacode
            new CultureLineSeedItem("entity.materialdocumentline.controllingareacode", "en-US", "成本控制域_us", "成本控制域"),
            // entity.materialdocumentline.controllingareacode
            new CultureLineSeedItem("entity.materialdocumentline.controllingareacode", "ja-JP", "成本控制域_jp", "成本控制域"),
            // entity.materialdocumentline.controllingareacode
            new CultureLineSeedItem("entity.materialdocumentline.controllingareacode", "zh-CN", "成本控制域", "成本控制域"),
            // entity.materialdocumentline.controllingareacode
            new CultureLineSeedItem("entity.materialdocumentline.controllingareacode", "zh-HK", "成本控制域_hk", "成本控制域"),

            // entity.materialdocumentline.tradingpartnerbusinessarea
            new CultureLineSeedItem("entity.materialdocumentline.tradingpartnerbusinessarea", "en-US", "伙伴业务范围_us", "伙伴业务范围"),
            // entity.materialdocumentline.tradingpartnerbusinessarea
            new CultureLineSeedItem("entity.materialdocumentline.tradingpartnerbusinessarea", "ja-JP", "伙伴业务范围_jp", "伙伴业务范围"),
            // entity.materialdocumentline.tradingpartnerbusinessarea
            new CultureLineSeedItem("entity.materialdocumentline.tradingpartnerbusinessarea", "zh-CN", "伙伴业务范围", "伙伴业务范围"),
            // entity.materialdocumentline.tradingpartnerbusinessarea
            new CultureLineSeedItem("entity.materialdocumentline.tradingpartnerbusinessarea", "zh-HK", "伙伴业务范围_hk", "伙伴业务范围"),

            // entity.materialdocumentline.productionordercode
            new CultureLineSeedItem("entity.materialdocumentline.productionordercode", "en-US", "订单_us", "订单"),
            // entity.materialdocumentline.productionordercode
            new CultureLineSeedItem("entity.materialdocumentline.productionordercode", "ja-JP", "订单_jp", "订单"),
            // entity.materialdocumentline.productionordercode
            new CultureLineSeedItem("entity.materialdocumentline.productionordercode", "zh-CN", "订单", "订单"),
            // entity.materialdocumentline.productionordercode
            new CultureLineSeedItem("entity.materialdocumentline.productionordercode", "zh-HK", "订单_hk", "订单"),

            // entity.materialdocumentline.assetcode
            new CultureLineSeedItem("entity.materialdocumentline.assetcode", "en-US", "资产_us", "资产"),
            // entity.materialdocumentline.assetcode
            new CultureLineSeedItem("entity.materialdocumentline.assetcode", "ja-JP", "资产_jp", "资产"),
            // entity.materialdocumentline.assetcode
            new CultureLineSeedItem("entity.materialdocumentline.assetcode", "zh-CN", "资产", "资产"),
            // entity.materialdocumentline.assetcode
            new CultureLineSeedItem("entity.materialdocumentline.assetcode", "zh-HK", "资产_hk", "资产"),

            // entity.materialdocumentline.assetsubcode
            new CultureLineSeedItem("entity.materialdocumentline.assetsubcode", "en-US", "次级编号_us", "次级编号"),
            // entity.materialdocumentline.assetsubcode
            new CultureLineSeedItem("entity.materialdocumentline.assetsubcode", "ja-JP", "次级编号_jp", "次级编号"),
            // entity.materialdocumentline.assetsubcode
            new CultureLineSeedItem("entity.materialdocumentline.assetsubcode", "zh-CN", "次级编号", "次级编号"),
            // entity.materialdocumentline.assetsubcode
            new CultureLineSeedItem("entity.materialdocumentline.assetsubcode", "zh-HK", "次级编号_hk", "次级编号"),

            // entity.materialdocumentline.fiscalyear
            new CultureLineSeedItem("entity.materialdocumentline.fiscalyear", "en-US", "会计年度_us", "会计年度"),
            // entity.materialdocumentline.fiscalyear
            new CultureLineSeedItem("entity.materialdocumentline.fiscalyear", "ja-JP", "会计年度_jp", "会计年度"),
            // entity.materialdocumentline.fiscalyear
            new CultureLineSeedItem("entity.materialdocumentline.fiscalyear", "zh-CN", "会计年度", "会计年度"),
            // entity.materialdocumentline.fiscalyear
            new CultureLineSeedItem("entity.materialdocumentline.fiscalyear", "zh-HK", "会计年度_hk", "会计年度"),

            // entity.materialdocumentline.posttopreviousperiodflag
            new CultureLineSeedItem("entity.materialdocumentline.posttopreviousperiodflag", "en-US", "允许前期记帐_us", "允许前期记帐"),
            // entity.materialdocumentline.posttopreviousperiodflag
            new CultureLineSeedItem("entity.materialdocumentline.posttopreviousperiodflag", "ja-JP", "允许前期记帐_jp", "允许前期记帐"),
            // entity.materialdocumentline.posttopreviousperiodflag
            new CultureLineSeedItem("entity.materialdocumentline.posttopreviousperiodflag", "zh-CN", "允许前期记帐", "允许前期记帐"),
            // entity.materialdocumentline.posttopreviousperiodflag
            new CultureLineSeedItem("entity.materialdocumentline.posttopreviousperiodflag", "zh-HK", "允许前期记帐_hk", "允许前期记帐"),

            // entity.materialdocumentline.posttopreviousyearflag
            new CultureLineSeedItem("entity.materialdocumentline.posttopreviousyearflag", "en-US", "上年度记帐_us", "上年度记帐"),
            // entity.materialdocumentline.posttopreviousyearflag
            new CultureLineSeedItem("entity.materialdocumentline.posttopreviousyearflag", "ja-JP", "上年度记帐_jp", "上年度记帐"),
            // entity.materialdocumentline.posttopreviousyearflag
            new CultureLineSeedItem("entity.materialdocumentline.posttopreviousyearflag", "zh-CN", "上年度记帐", "上年度记帐"),
            // entity.materialdocumentline.posttopreviousyearflag
            new CultureLineSeedItem("entity.materialdocumentline.posttopreviousyearflag", "zh-HK", "上年度记帐_hk", "上年度记帐"),

            // entity.materialdocumentline.accountingdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.accountingdocumentcode", "en-US", "凭证编号_us", "会计凭证编号"),
            // entity.materialdocumentline.accountingdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.accountingdocumentcode", "ja-JP", "凭证编号_jp", "会计凭证编号"),
            // entity.materialdocumentline.accountingdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.accountingdocumentcode", "zh-CN", "凭证编号", "会计凭证编号"),
            // entity.materialdocumentline.accountingdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.accountingdocumentcode", "zh-HK", "凭证编号_hk", "会计凭证编号"),

            // entity.materialdocumentline.accountingdocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.accountingdocumentitem", "en-US", "行项目_us", "会计凭证行项目"),
            // entity.materialdocumentline.accountingdocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.accountingdocumentitem", "ja-JP", "行项目_jp", "会计凭证行项目"),
            // entity.materialdocumentline.accountingdocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.accountingdocumentitem", "zh-CN", "行项目", "会计凭证行项目"),
            // entity.materialdocumentline.accountingdocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.accountingdocumentitem", "zh-HK", "行项目_hk", "会计凭证行项目"),

            // entity.materialdocumentline.revaluationdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.revaluationdocumentcode", "en-US", "凭证编号_us", "再评估凭证编号"),
            // entity.materialdocumentline.revaluationdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.revaluationdocumentcode", "ja-JP", "凭证编号_jp", "再评估凭证编号"),
            // entity.materialdocumentline.revaluationdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.revaluationdocumentcode", "zh-CN", "凭证编号", "再评估凭证编号"),
            // entity.materialdocumentline.revaluationdocumentcode
            new CultureLineSeedItem("entity.materialdocumentline.revaluationdocumentcode", "zh-HK", "凭证编号_hk", "再评估凭证编号"),

            // entity.materialdocumentline.revaluationdocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.revaluationdocumentitem", "en-US", "行项目_us", "再评估凭证行项目"),
            // entity.materialdocumentline.revaluationdocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.revaluationdocumentitem", "ja-JP", "行项目_jp", "再评估凭证行项目"),
            // entity.materialdocumentline.revaluationdocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.revaluationdocumentitem", "zh-CN", "行项目", "再评估凭证行项目"),
            // entity.materialdocumentline.revaluationdocumentitem
            new CultureLineSeedItem("entity.materialdocumentline.revaluationdocumentitem", "zh-HK", "行项目_hk", "再评估凭证行项目"),

            // entity.materialdocumentline.reservationcode
            new CultureLineSeedItem("entity.materialdocumentline.reservationcode", "en-US", "预留编号_us", "预留编号"),
            // entity.materialdocumentline.reservationcode
            new CultureLineSeedItem("entity.materialdocumentline.reservationcode", "ja-JP", "预留编号_jp", "预留编号"),
            // entity.materialdocumentline.reservationcode
            new CultureLineSeedItem("entity.materialdocumentline.reservationcode", "zh-CN", "预留编号", "预留编号"),
            // entity.materialdocumentline.reservationcode
            new CultureLineSeedItem("entity.materialdocumentline.reservationcode", "zh-HK", "预留编号_hk", "预留编号"),

            // entity.materialdocumentline.reservationitem
            new CultureLineSeedItem("entity.materialdocumentline.reservationitem", "en-US", "项目编号库存转储预留_us", "项目编号库存转储预留"),
            // entity.materialdocumentline.reservationitem
            new CultureLineSeedItem("entity.materialdocumentline.reservationitem", "ja-JP", "项目编号库存转储预留_jp", "项目编号库存转储预留"),
            // entity.materialdocumentline.reservationitem
            new CultureLineSeedItem("entity.materialdocumentline.reservationitem", "zh-CN", "项目编号库存转储预留", "项目编号库存转储预留"),
            // entity.materialdocumentline.reservationitem
            new CultureLineSeedItem("entity.materialdocumentline.reservationitem", "zh-HK", "项目编号库存转储预留_hk", "项目编号库存转储预留"),

            // entity.materialdocumentline.finalissueflag
            new CultureLineSeedItem("entity.materialdocumentline.finalissueflag", "en-US", "最终发货标识_us", "最终发货标识"),
            // entity.materialdocumentline.finalissueflag
            new CultureLineSeedItem("entity.materialdocumentline.finalissueflag", "ja-JP", "最终发货标识_jp", "最终发货标识"),
            // entity.materialdocumentline.finalissueflag
            new CultureLineSeedItem("entity.materialdocumentline.finalissueflag", "zh-CN", "最终发货标识", "最终发货标识"),
            // entity.materialdocumentline.finalissueflag
            new CultureLineSeedItem("entity.materialdocumentline.finalissueflag", "zh-HK", "最终发货标识_hk", "最终发货标识"),

            // entity.materialdocumentline.reservationquantity
            new CultureLineSeedItem("entity.materialdocumentline.reservationquantity", "en-US", "预留已处理数量_us", "预留已处理数量"),
            // entity.materialdocumentline.reservationquantity
            new CultureLineSeedItem("entity.materialdocumentline.reservationquantity", "ja-JP", "预留已处理数量_jp", "预留已处理数量"),
            // entity.materialdocumentline.reservationquantity
            new CultureLineSeedItem("entity.materialdocumentline.reservationquantity", "zh-CN", "预留已处理数量", "预留已处理数量"),
            // entity.materialdocumentline.reservationquantity
            new CultureLineSeedItem("entity.materialdocumentline.reservationquantity", "zh-HK", "预留已处理数量_hk", "预留已处理数量"),

            // entity.materialdocumentline.receivingmaterialcode
            new CultureLineSeedItem("entity.materialdocumentline.receivingmaterialcode", "en-US", "接收物料_us", "接收物料"),
            // entity.materialdocumentline.receivingmaterialcode
            new CultureLineSeedItem("entity.materialdocumentline.receivingmaterialcode", "ja-JP", "接收物料_jp", "接收物料"),
            // entity.materialdocumentline.receivingmaterialcode
            new CultureLineSeedItem("entity.materialdocumentline.receivingmaterialcode", "zh-CN", "接收物料", "接收物料"),
            // entity.materialdocumentline.receivingmaterialcode
            new CultureLineSeedItem("entity.materialdocumentline.receivingmaterialcode", "zh-HK", "接收物料_hk", "接收物料"),

            // entity.materialdocumentline.receivingplantcode
            new CultureLineSeedItem("entity.materialdocumentline.receivingplantcode", "en-US", "收货工厂_us", "收货工厂"),
            // entity.materialdocumentline.receivingplantcode
            new CultureLineSeedItem("entity.materialdocumentline.receivingplantcode", "ja-JP", "收货工厂_jp", "收货工厂"),
            // entity.materialdocumentline.receivingplantcode
            new CultureLineSeedItem("entity.materialdocumentline.receivingplantcode", "zh-CN", "收货工厂", "收货工厂"),
            // entity.materialdocumentline.receivingplantcode
            new CultureLineSeedItem("entity.materialdocumentline.receivingplantcode", "zh-HK", "收货工厂_hk", "收货工厂"),

            // entity.materialdocumentline.receivingwarehousecode
            new CultureLineSeedItem("entity.materialdocumentline.receivingwarehousecode", "en-US", "收货库存地点_us", "收货库存地点"),
            // entity.materialdocumentline.receivingwarehousecode
            new CultureLineSeedItem("entity.materialdocumentline.receivingwarehousecode", "ja-JP", "收货库存地点_jp", "收货库存地点"),
            // entity.materialdocumentline.receivingwarehousecode
            new CultureLineSeedItem("entity.materialdocumentline.receivingwarehousecode", "zh-CN", "收货库存地点", "收货库存地点"),
            // entity.materialdocumentline.receivingwarehousecode
            new CultureLineSeedItem("entity.materialdocumentline.receivingwarehousecode", "zh-HK", "收货库存地点_hk", "收货库存地点"),

            // entity.materialdocumentline.profitcentercode
            new CultureLineSeedItem("entity.materialdocumentline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.materialdocumentline.profitcentercode
            new CultureLineSeedItem("entity.materialdocumentline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.materialdocumentline.profitcentercode
            new CultureLineSeedItem("entity.materialdocumentline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.materialdocumentline.profitcentercode
            new CultureLineSeedItem("entity.materialdocumentline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),

            // entity.materialdocumentline.valuatedstockquantity
            new CultureLineSeedItem("entity.materialdocumentline.valuatedstockquantity", "en-US", "过帐前总计估价库存_us", "过帐前总计估价库存"),
            // entity.materialdocumentline.valuatedstockquantity
            new CultureLineSeedItem("entity.materialdocumentline.valuatedstockquantity", "ja-JP", "过帐前总计估价库存_jp", "过帐前总计估价库存"),
            // entity.materialdocumentline.valuatedstockquantity
            new CultureLineSeedItem("entity.materialdocumentline.valuatedstockquantity", "zh-CN", "过帐前总计估价库存", "过帐前总计估价库存"),
            // entity.materialdocumentline.valuatedstockquantity
            new CultureLineSeedItem("entity.materialdocumentline.valuatedstockquantity", "zh-HK", "过帐前总计估价库存_hk", "过帐前总计估价库存"),

            // entity.materialdocumentline.totalvaluatedstockvalue
            new CultureLineSeedItem("entity.materialdocumentline.totalvaluatedstockvalue", "en-US", "过帐前总计评估的库存的价值_us", "过帐前总计评估的库存的价值"),
            // entity.materialdocumentline.totalvaluatedstockvalue
            new CultureLineSeedItem("entity.materialdocumentline.totalvaluatedstockvalue", "ja-JP", "过帐前总计评估的库存的价值_jp", "过帐前总计评估的库存的价值"),
            // entity.materialdocumentline.totalvaluatedstockvalue
            new CultureLineSeedItem("entity.materialdocumentline.totalvaluatedstockvalue", "zh-CN", "过帐前总计评估的库存的价值", "过帐前总计评估的库存的价值"),
            // entity.materialdocumentline.totalvaluatedstockvalue
            new CultureLineSeedItem("entity.materialdocumentline.totalvaluatedstockvalue", "zh-HK", "过帐前总计评估的库存的价值_hk", "过帐前总计评估的库存的价值"),

            // entity.materialdocumentline.pricecontrol
            new CultureLineSeedItem("entity.materialdocumentline.pricecontrol", "en-US", "价格控制_us", "价格控制"),
            // entity.materialdocumentline.pricecontrol
            new CultureLineSeedItem("entity.materialdocumentline.pricecontrol", "ja-JP", "价格控制_jp", "价格控制"),
            // entity.materialdocumentline.pricecontrol
            new CultureLineSeedItem("entity.materialdocumentline.pricecontrol", "zh-CN", "价格控制", "价格控制"),
            // entity.materialdocumentline.pricecontrol
            new CultureLineSeedItem("entity.materialdocumentline.pricecontrol", "zh-HK", "价格控制_hk", "价格控制"),

            // entity.materialdocumentline.manufacturerpartmaterialcode
            new CultureLineSeedItem("entity.materialdocumentline.manufacturerpartmaterialcode", "en-US", "制造商物料编码_us", "制造商物料编码"),
            // entity.materialdocumentline.manufacturerpartmaterialcode
            new CultureLineSeedItem("entity.materialdocumentline.manufacturerpartmaterialcode", "ja-JP", "制造商物料编码_jp", "制造商物料编码"),
            // entity.materialdocumentline.manufacturerpartmaterialcode
            new CultureLineSeedItem("entity.materialdocumentline.manufacturerpartmaterialcode", "zh-CN", "制造商物料编码", "制造商物料编码"),
            // entity.materialdocumentline.manufacturerpartmaterialcode
            new CultureLineSeedItem("entity.materialdocumentline.manufacturerpartmaterialcode", "zh-HK", "制造商物料编码_hk", "制造商物料编码"),

            // entity.materialdocumentline.mkpfreferencecode
            new CultureLineSeedItem("entity.materialdocumentline.mkpfreferencecode", "en-US", "参考_us", "参考（最长 32，故 Length=32）"),
            // entity.materialdocumentline.mkpfreferencecode
            new CultureLineSeedItem("entity.materialdocumentline.mkpfreferencecode", "ja-JP", "参考_jp", "参考（最长 32，故 Length=32）"),
            // entity.materialdocumentline.mkpfreferencecode
            new CultureLineSeedItem("entity.materialdocumentline.mkpfreferencecode", "zh-CN", "参考", "参考（最长 32，故 Length=32）"),
            // entity.materialdocumentline.mkpfreferencecode
            new CultureLineSeedItem("entity.materialdocumentline.mkpfreferencecode", "zh-HK", "参考_hk", "参考（最长 32，故 Length=32）"),

            // entity.materialdocumentline.imdeliverycode
            new CultureLineSeedItem("entity.materialdocumentline.imdeliverycode", "en-US", "交货_us", "交货"),
            // entity.materialdocumentline.imdeliverycode
            new CultureLineSeedItem("entity.materialdocumentline.imdeliverycode", "ja-JP", "交货_jp", "交货"),
            // entity.materialdocumentline.imdeliverycode
            new CultureLineSeedItem("entity.materialdocumentline.imdeliverycode", "zh-CN", "交货", "交货"),
            // entity.materialdocumentline.imdeliverycode
            new CultureLineSeedItem("entity.materialdocumentline.imdeliverycode", "zh-HK", "交货_hk", "交货"),

            // entity.materialdocumentline.imdeliveryitem
            new CultureLineSeedItem("entity.materialdocumentline.imdeliveryitem", "en-US", "交货项目_us", "交货项目"),
            // entity.materialdocumentline.imdeliveryitem
            new CultureLineSeedItem("entity.materialdocumentline.imdeliveryitem", "ja-JP", "交货项目_jp", "交货项目"),
            // entity.materialdocumentline.imdeliveryitem
            new CultureLineSeedItem("entity.materialdocumentline.imdeliveryitem", "zh-CN", "交货项目", "交货项目"),
            // entity.materialdocumentline.imdeliveryitem
            new CultureLineSeedItem("entity.materialdocumentline.imdeliveryitem", "zh-HK", "交货项目_hk", "交货项目"),

            // entity.materialdocumentline.isobsolete
            new CultureLineSeedItem("entity.materialdocumentline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.materialdocumentline.isobsolete
            new CultureLineSeedItem("entity.materialdocumentline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.materialdocumentline.isobsolete
            new CultureLineSeedItem("entity.materialdocumentline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.materialdocumentline.isobsolete
            new CultureLineSeedItem("entity.materialdocumentline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.materialdocumentline.materialdocumentheader
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentheader", "en-US", "物料凭证主表_us", "物料凭证主表"),
            // entity.materialdocumentline.materialdocumentheader
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentheader", "ja-JP", "物料凭证主表_jp", "物料凭证主表"),
            // entity.materialdocumentline.materialdocumentheader
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentheader", "zh-CN", "物料凭证主表", "物料凭证主表"),
            // entity.materialdocumentline.materialdocumentheader
            new CultureLineSeedItem("entity.materialdocumentline.materialdocumentheader", "zh-HK", "物料凭证主表_hk", "物料凭证主表"),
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
        cultureLine.ResourceGroup = "Materials";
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
