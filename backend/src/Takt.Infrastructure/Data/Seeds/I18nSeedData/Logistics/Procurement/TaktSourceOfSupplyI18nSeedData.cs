// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktSourceOfSupplyI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：SourceOfSupply 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement;

/// <summary>
/// TaktSourceOfSupply 实体国际化翻译种子（键前缀 entity.sourceofsupply.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSourceOfSupplyI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSourceOfSupply 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sourceofsupply 实体翻译...", tenantCode);

        foreach (var item in GetSourceOfSupplyTranslations())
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

        TaktLogger.Information("TaktSourceOfSupply 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSourceOfSupply 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sourceofsupply._self / entity.sourceofsupply.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSourceOfSupplyTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sourceofsupply._self
            new CultureLineSeedItem("entity.sourceofsupply._self", "en-US", "Source Of Supply Information_us", "实体名称"),
            // entity.sourceofsupply._self
            new CultureLineSeedItem("entity.sourceofsupply._self", "ja-JP", "Takt货源清单信息_jp", "实体名称"),
            // entity.sourceofsupply._self
            new CultureLineSeedItem("entity.sourceofsupply._self", "zh-CN", "Takt货源清单信息", "实体名称"),
            // entity.sourceofsupply._self
            new CultureLineSeedItem("entity.sourceofsupply._self", "zh-HK", "Takt货源清单信息_hk", "实体名称"),

            // entity.sourceofsupply.materialcode
            new CultureLineSeedItem("entity.sourceofsupply.materialcode", "en-US", "物料_us", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）"),
            // entity.sourceofsupply.materialcode
            new CultureLineSeedItem("entity.sourceofsupply.materialcode", "ja-JP", "物料_jp", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）"),
            // entity.sourceofsupply.materialcode
            new CultureLineSeedItem("entity.sourceofsupply.materialcode", "zh-CN", "物料", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）"),
            // entity.sourceofsupply.materialcode
            new CultureLineSeedItem("entity.sourceofsupply.materialcode", "zh-HK", "物料_hk", "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）"),

            // entity.sourceofsupply.linenumber
            new CultureLineSeedItem("entity.sourceofsupply.linenumber", "en-US", "行号_us", "行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）"),
            // entity.sourceofsupply.linenumber
            new CultureLineSeedItem("entity.sourceofsupply.linenumber", "ja-JP", "行号_jp", "行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）"),
            // entity.sourceofsupply.linenumber
            new CultureLineSeedItem("entity.sourceofsupply.linenumber", "zh-CN", "行号", "行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）"),
            // entity.sourceofsupply.linenumber
            new CultureLineSeedItem("entity.sourceofsupply.linenumber", "zh-HK", "行号_hk", "行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）"),

            // entity.sourceofsupply.suppliercode
            new CultureLineSeedItem("entity.sourceofsupply.suppliercode", "en-US", "供应商_us", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.sourceofsupply.suppliercode
            new CultureLineSeedItem("entity.sourceofsupply.suppliercode", "ja-JP", "供应商_jp", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.sourceofsupply.suppliercode
            new CultureLineSeedItem("entity.sourceofsupply.suppliercode", "zh-CN", "供应商", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),
            // entity.sourceofsupply.suppliercode
            new CultureLineSeedItem("entity.sourceofsupply.suppliercode", "zh-HK", "供应商_hk", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）"),

            // entity.sourceofsupply.fixedsupplier
            new CultureLineSeedItem("entity.sourceofsupply.fixedsupplier", "en-US", "固定的供应商_us", "固定的供应商（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.fixedsupplier
            new CultureLineSeedItem("entity.sourceofsupply.fixedsupplier", "ja-JP", "固定的供应商_jp", "固定的供应商（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.fixedsupplier
            new CultureLineSeedItem("entity.sourceofsupply.fixedsupplier", "zh-CN", "固定的供应商", "固定的供应商（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.fixedsupplier
            new CultureLineSeedItem("entity.sourceofsupply.fixedsupplier", "zh-HK", "固定的供应商_hk", "固定的供应商（字典 sys_yes_no；0=否 1=是）"),

            // entity.sourceofsupply.validfrom
            new CultureLineSeedItem("entity.sourceofsupply.validfrom", "en-US", "有效起始日_us", "有效起始日"),
            // entity.sourceofsupply.validfrom
            new CultureLineSeedItem("entity.sourceofsupply.validfrom", "ja-JP", "有效起始日_jp", "有效起始日"),
            // entity.sourceofsupply.validfrom
            new CultureLineSeedItem("entity.sourceofsupply.validfrom", "zh-CN", "有效起始日", "有效起始日"),
            // entity.sourceofsupply.validfrom
            new CultureLineSeedItem("entity.sourceofsupply.validfrom", "zh-HK", "有效起始日_hk", "有效起始日"),

            // entity.sourceofsupply.validto
            new CultureLineSeedItem("entity.sourceofsupply.validto", "en-US", "有效截至日_us", "有效截至日"),
            // entity.sourceofsupply.validto
            new CultureLineSeedItem("entity.sourceofsupply.validto", "ja-JP", "有效截至日_jp", "有效截至日"),
            // entity.sourceofsupply.validto
            new CultureLineSeedItem("entity.sourceofsupply.validto", "zh-CN", "有效截至日", "有效截至日"),
            // entity.sourceofsupply.validto
            new CultureLineSeedItem("entity.sourceofsupply.validto", "zh-HK", "有效截至日_hk", "有效截至日"),

            // entity.sourceofsupply.purchasingorganization
            new CultureLineSeedItem("entity.sourceofsupply.purchasingorganization", "en-US", "采购组织_us", "采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）"),
            // entity.sourceofsupply.purchasingorganization
            new CultureLineSeedItem("entity.sourceofsupply.purchasingorganization", "ja-JP", "采购组织_jp", "采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）"),
            // entity.sourceofsupply.purchasingorganization
            new CultureLineSeedItem("entity.sourceofsupply.purchasingorganization", "zh-CN", "采购组织", "采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）"),
            // entity.sourceofsupply.purchasingorganization
            new CultureLineSeedItem("entity.sourceofsupply.purchasingorganization", "zh-HK", "采购组织_hk", "采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）"),

            // entity.sourceofsupply.purchasingdocumentcategory
            new CultureLineSeedItem("entity.sourceofsupply.purchasingdocumentcategory", "en-US", "采购凭证类别_us", "采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）"),
            // entity.sourceofsupply.purchasingdocumentcategory
            new CultureLineSeedItem("entity.sourceofsupply.purchasingdocumentcategory", "ja-JP", "采购凭证类别_jp", "采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）"),
            // entity.sourceofsupply.purchasingdocumentcategory
            new CultureLineSeedItem("entity.sourceofsupply.purchasingdocumentcategory", "zh-CN", "采购凭证类别", "采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）"),
            // entity.sourceofsupply.purchasingdocumentcategory
            new CultureLineSeedItem("entity.sourceofsupply.purchasingdocumentcategory", "zh-HK", "采购凭证类别_hk", "采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）"),

            // entity.sourceofsupply.controlindicator
            new CultureLineSeedItem("entity.sourceofsupply.controlindicator", "en-US", "控制标识_us", "控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）"),
            // entity.sourceofsupply.controlindicator
            new CultureLineSeedItem("entity.sourceofsupply.controlindicator", "ja-JP", "控制标识_jp", "控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）"),
            // entity.sourceofsupply.controlindicator
            new CultureLineSeedItem("entity.sourceofsupply.controlindicator", "zh-CN", "控制标识", "控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）"),
            // entity.sourceofsupply.controlindicator
            new CultureLineSeedItem("entity.sourceofsupply.controlindicator", "zh-HK", "控制标识_hk", "控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）"),

            // entity.sourceofsupply.materialplanning
            new CultureLineSeedItem("entity.sourceofsupply.materialplanning", "en-US", "物料计划_us", "物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）"),
            // entity.sourceofsupply.materialplanning
            new CultureLineSeedItem("entity.sourceofsupply.materialplanning", "ja-JP", "物料计划_jp", "物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）"),
            // entity.sourceofsupply.materialplanning
            new CultureLineSeedItem("entity.sourceofsupply.materialplanning", "zh-CN", "物料计划", "物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）"),
            // entity.sourceofsupply.materialplanning
            new CultureLineSeedItem("entity.sourceofsupply.materialplanning", "zh-HK", "物料计划_hk", "物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）"),

            // entity.sourceofsupply.orderunit
            new CultureLineSeedItem("entity.sourceofsupply.orderunit", "en-US", "订单单位_us", "订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）"),
            // entity.sourceofsupply.orderunit
            new CultureLineSeedItem("entity.sourceofsupply.orderunit", "ja-JP", "订单单位_jp", "订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）"),
            // entity.sourceofsupply.orderunit
            new CultureLineSeedItem("entity.sourceofsupply.orderunit", "zh-CN", "订单单位", "订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）"),
            // entity.sourceofsupply.orderunit
            new CultureLineSeedItem("entity.sourceofsupply.orderunit", "zh-HK", "订单单位_hk", "订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）"),

            // entity.sourceofsupply.logicalsystem
            new CultureLineSeedItem("entity.sourceofsupply.logicalsystem", "en-US", "逻辑系统_us", "逻辑系统（Length=10）"),
            // entity.sourceofsupply.logicalsystem
            new CultureLineSeedItem("entity.sourceofsupply.logicalsystem", "ja-JP", "逻辑系统_jp", "逻辑系统（Length=10）"),
            // entity.sourceofsupply.logicalsystem
            new CultureLineSeedItem("entity.sourceofsupply.logicalsystem", "zh-CN", "逻辑系统", "逻辑系统（Length=10）"),
            // entity.sourceofsupply.logicalsystem
            new CultureLineSeedItem("entity.sourceofsupply.logicalsystem", "zh-HK", "逻辑系统_hk", "逻辑系统（Length=10）"),

            // entity.sourceofsupply.specialstock
            new CultureLineSeedItem("entity.sourceofsupply.specialstock", "en-US", "特殊库存_us", "特殊库存（字典 logistics_materials_special_stock_type；Length=1）"),
            // entity.sourceofsupply.specialstock
            new CultureLineSeedItem("entity.sourceofsupply.specialstock", "ja-JP", "特殊库存_jp", "特殊库存（字典 logistics_materials_special_stock_type；Length=1）"),
            // entity.sourceofsupply.specialstock
            new CultureLineSeedItem("entity.sourceofsupply.specialstock", "zh-CN", "特殊库存", "特殊库存（字典 logistics_materials_special_stock_type；Length=1）"),
            // entity.sourceofsupply.specialstock
            new CultureLineSeedItem("entity.sourceofsupply.specialstock", "zh-HK", "特殊库存_hk", "特殊库存（字典 logistics_materials_special_stock_type；Length=1）"),

            // entity.sourceofsupply.centralcontractcode
            new CultureLineSeedItem("entity.sourceofsupply.centralcontractcode", "en-US", "中心合同_us", "中心合同（Length=20）"),
            // entity.sourceofsupply.centralcontractcode
            new CultureLineSeedItem("entity.sourceofsupply.centralcontractcode", "ja-JP", "中心合同_jp", "中心合同（Length=20）"),
            // entity.sourceofsupply.centralcontractcode
            new CultureLineSeedItem("entity.sourceofsupply.centralcontractcode", "zh-CN", "中心合同", "中心合同（Length=20）"),
            // entity.sourceofsupply.centralcontractcode
            new CultureLineSeedItem("entity.sourceofsupply.centralcontractcode", "zh-HK", "中心合同_hk", "中心合同（Length=20）"),

            // entity.sourceofsupply.centralcontractitem
            new CultureLineSeedItem("entity.sourceofsupply.centralcontractitem", "en-US", "中心合同项目_us", "中心合同项目（Length=5）"),
            // entity.sourceofsupply.centralcontractitem
            new CultureLineSeedItem("entity.sourceofsupply.centralcontractitem", "ja-JP", "中心合同项目_jp", "中心合同项目（Length=5）"),
            // entity.sourceofsupply.centralcontractitem
            new CultureLineSeedItem("entity.sourceofsupply.centralcontractitem", "zh-CN", "中心合同项目", "中心合同项目（Length=5）"),
            // entity.sourceofsupply.centralcontractitem
            new CultureLineSeedItem("entity.sourceofsupply.centralcontractitem", "zh-HK", "中心合同项目_hk", "中心合同项目（Length=5）"),

            // entity.sourceofsupply.fixedsupplyingplant
            new CultureLineSeedItem("entity.sourceofsupply.fixedsupplyingplant", "en-US", "固定的发货工厂_us", "固定的发货工厂（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.fixedsupplyingplant
            new CultureLineSeedItem("entity.sourceofsupply.fixedsupplyingplant", "ja-JP", "固定的发货工厂_jp", "固定的发货工厂（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.fixedsupplyingplant
            new CultureLineSeedItem("entity.sourceofsupply.fixedsupplyingplant", "zh-CN", "固定的发货工厂", "固定的发货工厂（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.fixedsupplyingplant
            new CultureLineSeedItem("entity.sourceofsupply.fixedsupplyingplant", "zh-HK", "固定的发货工厂_hk", "固定的发货工厂（字典 sys_yes_no；0=否 1=是）"),

            // entity.sourceofsupply.mpnmaterialcode
            new CultureLineSeedItem("entity.sourceofsupply.mpnmaterialcode", "en-US", "MPN物料_us", "MPN 物料（选项/制造商物料编码；Length=40）"),
            // entity.sourceofsupply.mpnmaterialcode
            new CultureLineSeedItem("entity.sourceofsupply.mpnmaterialcode", "ja-JP", "MPN物料_jp", "MPN 物料（选项/制造商物料编码；Length=40）"),
            // entity.sourceofsupply.mpnmaterialcode
            new CultureLineSeedItem("entity.sourceofsupply.mpnmaterialcode", "zh-CN", "MPN物料", "MPN 物料（选项/制造商物料编码；Length=40）"),
            // entity.sourceofsupply.mpnmaterialcode
            new CultureLineSeedItem("entity.sourceofsupply.mpnmaterialcode", "zh-HK", "MPN物料_hk", "MPN 物料（选项/制造商物料编码；Length=40）"),

            // entity.sourceofsupply.isblocked
            new CultureLineSeedItem("entity.sourceofsupply.isblocked", "en-US", "已冻结_us", "已冻结（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.isblocked
            new CultureLineSeedItem("entity.sourceofsupply.isblocked", "ja-JP", "已冻结_jp", "已冻结（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.isblocked
            new CultureLineSeedItem("entity.sourceofsupply.isblocked", "zh-CN", "已冻结", "已冻结（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.isblocked
            new CultureLineSeedItem("entity.sourceofsupply.isblocked", "zh-HK", "已冻结_hk", "已冻结（字典 sys_yes_no；0=否 1=是）"),

            // entity.sourceofsupply.agreementcode
            new CultureLineSeedItem("entity.sourceofsupply.agreementcode", "en-US", "协议_us", "协议（Length=20）"),
            // entity.sourceofsupply.agreementcode
            new CultureLineSeedItem("entity.sourceofsupply.agreementcode", "ja-JP", "协议_jp", "协议（Length=20）"),
            // entity.sourceofsupply.agreementcode
            new CultureLineSeedItem("entity.sourceofsupply.agreementcode", "zh-CN", "协议", "协议（Length=20）"),
            // entity.sourceofsupply.agreementcode
            new CultureLineSeedItem("entity.sourceofsupply.agreementcode", "zh-HK", "协议_hk", "协议（Length=20）"),

            // entity.sourceofsupply.agreementitem
            new CultureLineSeedItem("entity.sourceofsupply.agreementitem", "en-US", "协议项目_us", "协议项目（Length=5）"),
            // entity.sourceofsupply.agreementitem
            new CultureLineSeedItem("entity.sourceofsupply.agreementitem", "ja-JP", "协议项目_jp", "协议项目（Length=5）"),
            // entity.sourceofsupply.agreementitem
            new CultureLineSeedItem("entity.sourceofsupply.agreementitem", "zh-CN", "协议项目", "协议项目（Length=5）"),
            // entity.sourceofsupply.agreementitem
            new CultureLineSeedItem("entity.sourceofsupply.agreementitem", "zh-HK", "协议项目_hk", "协议项目（Length=5）"),

            // entity.sourceofsupply.fixedagreementterms
            new CultureLineSeedItem("entity.sourceofsupply.fixedagreementterms", "en-US", "固定协议条款_us", "固定协议条款（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.fixedagreementterms
            new CultureLineSeedItem("entity.sourceofsupply.fixedagreementterms", "ja-JP", "固定协议条款_jp", "固定协议条款（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.fixedagreementterms
            new CultureLineSeedItem("entity.sourceofsupply.fixedagreementterms", "zh-CN", "固定协议条款", "固定协议条款（字典 sys_yes_no；0=否 1=是）"),
            // entity.sourceofsupply.fixedagreementterms
            new CultureLineSeedItem("entity.sourceofsupply.fixedagreementterms", "zh-HK", "固定协议条款_hk", "固定协议条款（字典 sys_yes_no；0=否 1=是）"),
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
        cultureLine.ResourceGroup = "Procurement";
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
