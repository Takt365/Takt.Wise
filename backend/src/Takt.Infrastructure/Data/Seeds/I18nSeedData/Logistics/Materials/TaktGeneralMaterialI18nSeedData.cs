// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials
// 文件名称：TaktGeneralMaterialI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：GeneralMaterial 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktGeneralMaterial 实体国际化翻译种子（键前缀 entity.generalmaterial.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktGeneralMaterialI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktGeneralMaterial 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 generalmaterial 实体翻译...", tenantCode);

        foreach (var item in GetGeneralMaterialTranslations())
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

        TaktLogger.Information("TaktGeneralMaterial 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktGeneralMaterial 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.generalmaterial._self / entity.generalmaterial.{{field}}；ResourceGroup=Materials；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetGeneralMaterialTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.generalmaterial._self
            new CultureLineSeedItem("entity.generalmaterial._self", "en-US", "General Material Information_us", "实体名称"),
            // entity.generalmaterial._self
            new CultureLineSeedItem("entity.generalmaterial._self", "ja-JP", "Takt全局物料信息_jp", "实体名称"),
            // entity.generalmaterial._self
            new CultureLineSeedItem("entity.generalmaterial._self", "zh-CN", "Takt全局物料信息", "实体名称"),
            // entity.generalmaterial._self
            new CultureLineSeedItem("entity.generalmaterial._self", "zh-HK", "Takt全局物料信息_hk", "实体名称"),

            // entity.generalmaterial.materialcode
            new CultureLineSeedItem("entity.generalmaterial.materialcode", "en-US", "物料编码_us", "物料编码（租户内唯一；前端表单选择编码规则后自动通过 TaktNumbering 物料编码规则生成并展示，非手输；单据类型菜单：全局物料）"),
            // entity.generalmaterial.materialcode
            new CultureLineSeedItem("entity.generalmaterial.materialcode", "ja-JP", "物料编码_jp", "物料编码（租户内唯一；前端表单选择编码规则后自动通过 TaktNumbering 物料编码规则生成并展示，非手输；单据类型菜单：全局物料）"),
            // entity.generalmaterial.materialcode
            new CultureLineSeedItem("entity.generalmaterial.materialcode", "zh-CN", "物料编码", "物料编码（租户内唯一；前端表单选择编码规则后自动通过 TaktNumbering 物料编码规则生成并展示，非手输；单据类型菜单：全局物料）"),
            // entity.generalmaterial.materialcode
            new CultureLineSeedItem("entity.generalmaterial.materialcode", "zh-HK", "物料编码_hk", "物料编码（租户内唯一；前端表单选择编码规则后自动通过 TaktNumbering 物料编码规则生成并展示，非手输；单据类型菜单：全局物料）"),

            // entity.generalmaterial.completemaintenancestatus
            new CultureLineSeedItem("entity.generalmaterial.completemaintenancestatus", "en-US", "完整状态_us", "完整状态"),
            // entity.generalmaterial.completemaintenancestatus
            new CultureLineSeedItem("entity.generalmaterial.completemaintenancestatus", "ja-JP", "完整状态_jp", "完整状态"),
            // entity.generalmaterial.completemaintenancestatus
            new CultureLineSeedItem("entity.generalmaterial.completemaintenancestatus", "zh-CN", "完整状态", "完整状态"),
            // entity.generalmaterial.completemaintenancestatus
            new CultureLineSeedItem("entity.generalmaterial.completemaintenancestatus", "zh-HK", "完整状态_hk", "完整状态"),

            // entity.generalmaterial.maintenancestatus
            new CultureLineSeedItem("entity.generalmaterial.maintenancestatus", "en-US", "维护状态_us", "维护状态"),
            // entity.generalmaterial.maintenancestatus
            new CultureLineSeedItem("entity.generalmaterial.maintenancestatus", "ja-JP", "维护状态_jp", "维护状态"),
            // entity.generalmaterial.maintenancestatus
            new CultureLineSeedItem("entity.generalmaterial.maintenancestatus", "zh-CN", "维护状态", "维护状态"),
            // entity.generalmaterial.maintenancestatus
            new CultureLineSeedItem("entity.generalmaterial.maintenancestatus", "zh-HK", "维护状态_hk", "维护状态"),

            // entity.generalmaterial.clientdeletionflag
            new CultureLineSeedItem("entity.generalmaterial.clientdeletionflag", "en-US", "客户级删除标记_us", "客户级删除标记（字典 logistics_client_deletion_flag；空=未删除，X=已标记删除）"),
            // entity.generalmaterial.clientdeletionflag
            new CultureLineSeedItem("entity.generalmaterial.clientdeletionflag", "ja-JP", "客户级删除标记_jp", "客户级删除标记（字典 logistics_client_deletion_flag；空=未删除，X=已标记删除）"),
            // entity.generalmaterial.clientdeletionflag
            new CultureLineSeedItem("entity.generalmaterial.clientdeletionflag", "zh-CN", "客户级删除标记", "客户级删除标记（字典 logistics_client_deletion_flag；空=未删除，X=已标记删除）"),
            // entity.generalmaterial.clientdeletionflag
            new CultureLineSeedItem("entity.generalmaterial.clientdeletionflag", "zh-HK", "客户级删除标记_hk", "客户级删除标记（字典 logistics_client_deletion_flag；空=未删除，X=已标记删除）"),

            // entity.generalmaterial.materialtype
            new CultureLineSeedItem("entity.generalmaterial.materialtype", "en-US", "物料类型_us", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),
            // entity.generalmaterial.materialtype
            new CultureLineSeedItem("entity.generalmaterial.materialtype", "ja-JP", "物料类型_jp", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),
            // entity.generalmaterial.materialtype
            new CultureLineSeedItem("entity.generalmaterial.materialtype", "zh-CN", "物料类型", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),
            // entity.generalmaterial.materialtype
            new CultureLineSeedItem("entity.generalmaterial.materialtype", "zh-HK", "物料类型_hk", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),

            // entity.generalmaterial.industrysector
            new CultureLineSeedItem("entity.generalmaterial.industrysector", "en-US", "行业领域_us", "行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）"),
            // entity.generalmaterial.industrysector
            new CultureLineSeedItem("entity.generalmaterial.industrysector", "ja-JP", "行业领域_jp", "行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）"),
            // entity.generalmaterial.industrysector
            new CultureLineSeedItem("entity.generalmaterial.industrysector", "zh-CN", "行业领域", "行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）"),
            // entity.generalmaterial.industrysector
            new CultureLineSeedItem("entity.generalmaterial.industrysector", "zh-HK", "行业领域_hk", "行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）"),

            // entity.generalmaterial.materialgroup
            new CultureLineSeedItem("entity.generalmaterial.materialgroup", "en-US", "物料组_us", "物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）"),
            // entity.generalmaterial.materialgroup
            new CultureLineSeedItem("entity.generalmaterial.materialgroup", "ja-JP", "物料组_jp", "物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）"),
            // entity.generalmaterial.materialgroup
            new CultureLineSeedItem("entity.generalmaterial.materialgroup", "zh-CN", "物料组", "物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）"),
            // entity.generalmaterial.materialgroup
            new CultureLineSeedItem("entity.generalmaterial.materialgroup", "zh-HK", "物料组_hk", "物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）"),

            // entity.generalmaterial.oldmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.oldmaterialnumber", "en-US", "旧物料号_us", "旧物料号"),
            // entity.generalmaterial.oldmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.oldmaterialnumber", "ja-JP", "旧物料号_jp", "旧物料号"),
            // entity.generalmaterial.oldmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.oldmaterialnumber", "zh-CN", "旧物料号", "旧物料号"),
            // entity.generalmaterial.oldmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.oldmaterialnumber", "zh-HK", "旧物料号_hk", "旧物料号"),

            // entity.generalmaterial.baseunit
            new CultureLineSeedItem("entity.generalmaterial.baseunit", "en-US", "基本计量单位_us", "基本计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.generalmaterial.baseunit
            new CultureLineSeedItem("entity.generalmaterial.baseunit", "ja-JP", "基本计量单位_jp", "基本计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.generalmaterial.baseunit
            new CultureLineSeedItem("entity.generalmaterial.baseunit", "zh-CN", "基本计量单位", "基本计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.generalmaterial.baseunit
            new CultureLineSeedItem("entity.generalmaterial.baseunit", "zh-HK", "基本计量单位_hk", "基本计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.generalmaterial.orderunit
            new CultureLineSeedItem("entity.generalmaterial.orderunit", "en-US", "采购订单单位_us", "采购订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),
            // entity.generalmaterial.orderunit
            new CultureLineSeedItem("entity.generalmaterial.orderunit", "ja-JP", "采购订单单位_jp", "采购订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),
            // entity.generalmaterial.orderunit
            new CultureLineSeedItem("entity.generalmaterial.orderunit", "zh-CN", "采购订单单位", "采购订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),
            // entity.generalmaterial.orderunit
            new CultureLineSeedItem("entity.generalmaterial.orderunit", "zh-HK", "采购订单单位_hk", "采购订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),

            // entity.generalmaterial.documentnumber
            new CultureLineSeedItem("entity.generalmaterial.documentnumber", "en-US", "单据号_us", "单据号"),
            // entity.generalmaterial.documentnumber
            new CultureLineSeedItem("entity.generalmaterial.documentnumber", "ja-JP", "单据号_jp", "单据号"),
            // entity.generalmaterial.documentnumber
            new CultureLineSeedItem("entity.generalmaterial.documentnumber", "zh-CN", "单据号", "单据号"),
            // entity.generalmaterial.documentnumber
            new CultureLineSeedItem("entity.generalmaterial.documentnumber", "zh-HK", "单据号_hk", "单据号"),

            // entity.generalmaterial.documenttype
            new CultureLineSeedItem("entity.generalmaterial.documenttype", "en-US", "单据类型_us", "单据类型（字典 logistics_document_type；DictValue=单据类型编码）"),
            // entity.generalmaterial.documenttype
            new CultureLineSeedItem("entity.generalmaterial.documenttype", "ja-JP", "单据类型_jp", "单据类型（字典 logistics_document_type；DictValue=单据类型编码）"),
            // entity.generalmaterial.documenttype
            new CultureLineSeedItem("entity.generalmaterial.documenttype", "zh-CN", "单据类型", "单据类型（字典 logistics_document_type；DictValue=单据类型编码）"),
            // entity.generalmaterial.documenttype
            new CultureLineSeedItem("entity.generalmaterial.documenttype", "zh-HK", "单据类型_hk", "单据类型（字典 logistics_document_type；DictValue=单据类型编码）"),

            // entity.generalmaterial.documentversion
            new CultureLineSeedItem("entity.generalmaterial.documentversion", "en-US", "单据版本_us", "单据版本"),
            // entity.generalmaterial.documentversion
            new CultureLineSeedItem("entity.generalmaterial.documentversion", "ja-JP", "单据版本_jp", "单据版本"),
            // entity.generalmaterial.documentversion
            new CultureLineSeedItem("entity.generalmaterial.documentversion", "zh-CN", "单据版本", "单据版本"),
            // entity.generalmaterial.documentversion
            new CultureLineSeedItem("entity.generalmaterial.documentversion", "zh-HK", "单据版本_hk", "单据版本"),

            // entity.generalmaterial.documentpageformat
            new CultureLineSeedItem("entity.generalmaterial.documentpageformat", "en-US", "单据页格式_us", "单据页格式（字典 logistics_document_page_format；DictValue=页格式编码）"),
            // entity.generalmaterial.documentpageformat
            new CultureLineSeedItem("entity.generalmaterial.documentpageformat", "ja-JP", "单据页格式_jp", "单据页格式（字典 logistics_document_page_format；DictValue=页格式编码）"),
            // entity.generalmaterial.documentpageformat
            new CultureLineSeedItem("entity.generalmaterial.documentpageformat", "zh-CN", "单据页格式", "单据页格式（字典 logistics_document_page_format；DictValue=页格式编码）"),
            // entity.generalmaterial.documentpageformat
            new CultureLineSeedItem("entity.generalmaterial.documentpageformat", "zh-HK", "单据页格式_hk", "单据页格式（字典 logistics_document_page_format；DictValue=页格式编码）"),

            // entity.generalmaterial.documentchangenumber
            new CultureLineSeedItem("entity.generalmaterial.documentchangenumber", "en-US", "单据更改号_us", "单据更改号"),
            // entity.generalmaterial.documentchangenumber
            new CultureLineSeedItem("entity.generalmaterial.documentchangenumber", "ja-JP", "单据更改号_jp", "单据更改号"),
            // entity.generalmaterial.documentchangenumber
            new CultureLineSeedItem("entity.generalmaterial.documentchangenumber", "zh-CN", "单据更改号", "单据更改号"),
            // entity.generalmaterial.documentchangenumber
            new CultureLineSeedItem("entity.generalmaterial.documentchangenumber", "zh-HK", "单据更改号_hk", "单据更改号"),

            // entity.generalmaterial.documentpagenumber
            new CultureLineSeedItem("entity.generalmaterial.documentpagenumber", "en-US", "单据页号_us", "单据页号"),
            // entity.generalmaterial.documentpagenumber
            new CultureLineSeedItem("entity.generalmaterial.documentpagenumber", "ja-JP", "单据页号_jp", "单据页号"),
            // entity.generalmaterial.documentpagenumber
            new CultureLineSeedItem("entity.generalmaterial.documentpagenumber", "zh-CN", "单据页号", "单据页号"),
            // entity.generalmaterial.documentpagenumber
            new CultureLineSeedItem("entity.generalmaterial.documentpagenumber", "zh-HK", "单据页号_hk", "单据页号"),

            // entity.generalmaterial.documentsheetcount
            new CultureLineSeedItem("entity.generalmaterial.documentsheetcount", "en-US", "单据页数_us", "单据页数"),
            // entity.generalmaterial.documentsheetcount
            new CultureLineSeedItem("entity.generalmaterial.documentsheetcount", "ja-JP", "单据页数_jp", "单据页数"),
            // entity.generalmaterial.documentsheetcount
            new CultureLineSeedItem("entity.generalmaterial.documentsheetcount", "zh-CN", "单据页数", "单据页数"),
            // entity.generalmaterial.documentsheetcount
            new CultureLineSeedItem("entity.generalmaterial.documentsheetcount", "zh-HK", "单据页数_hk", "单据页数"),

            // entity.generalmaterial.productioninspectionmemo
            new CultureLineSeedItem("entity.generalmaterial.productioninspectionmemo", "en-US", "生产/检验备忘_us", "生产/检验备忘"),
            // entity.generalmaterial.productioninspectionmemo
            new CultureLineSeedItem("entity.generalmaterial.productioninspectionmemo", "ja-JP", "生产/检验备忘_jp", "生产/检验备忘"),
            // entity.generalmaterial.productioninspectionmemo
            new CultureLineSeedItem("entity.generalmaterial.productioninspectionmemo", "zh-CN", "生产/检验备忘", "生产/检验备忘"),
            // entity.generalmaterial.productioninspectionmemo
            new CultureLineSeedItem("entity.generalmaterial.productioninspectionmemo", "zh-HK", "生产/检验备忘_hk", "生产/检验备忘"),

            // entity.generalmaterial.productionmemopageformat
            new CultureLineSeedItem("entity.generalmaterial.productionmemopageformat", "en-US", "生产备忘页格式_us", "生产备忘页格式（字典 logistics_production_memo_page_format；DictValue=页格式编码）"),
            // entity.generalmaterial.productionmemopageformat
            new CultureLineSeedItem("entity.generalmaterial.productionmemopageformat", "ja-JP", "生产备忘页格式_jp", "生产备忘页格式（字典 logistics_production_memo_page_format；DictValue=页格式编码）"),
            // entity.generalmaterial.productionmemopageformat
            new CultureLineSeedItem("entity.generalmaterial.productionmemopageformat", "zh-CN", "生产备忘页格式", "生产备忘页格式（字典 logistics_production_memo_page_format；DictValue=页格式编码）"),
            // entity.generalmaterial.productionmemopageformat
            new CultureLineSeedItem("entity.generalmaterial.productionmemopageformat", "zh-HK", "生产备忘页格式_hk", "生产备忘页格式（字典 logistics_production_memo_page_format；DictValue=页格式编码）"),

            // entity.generalmaterial.sizedimensions
            new CultureLineSeedItem("entity.generalmaterial.sizedimensions", "en-US", "尺寸/规格_us", "尺寸/规格"),
            // entity.generalmaterial.sizedimensions
            new CultureLineSeedItem("entity.generalmaterial.sizedimensions", "ja-JP", "尺寸/规格_jp", "尺寸/规格"),
            // entity.generalmaterial.sizedimensions
            new CultureLineSeedItem("entity.generalmaterial.sizedimensions", "zh-CN", "尺寸/规格", "尺寸/规格"),
            // entity.generalmaterial.sizedimensions
            new CultureLineSeedItem("entity.generalmaterial.sizedimensions", "zh-HK", "尺寸/规格_hk", "尺寸/规格"),

            // entity.generalmaterial.basicmaterial
            new CultureLineSeedItem("entity.generalmaterial.basicmaterial", "en-US", "基本物料（材质）_us", "基本物料（材质）"),
            // entity.generalmaterial.basicmaterial
            new CultureLineSeedItem("entity.generalmaterial.basicmaterial", "ja-JP", "基本物料（材质）_jp", "基本物料（材质）"),
            // entity.generalmaterial.basicmaterial
            new CultureLineSeedItem("entity.generalmaterial.basicmaterial", "zh-CN", "基本物料（材质）", "基本物料（材质）"),
            // entity.generalmaterial.basicmaterial
            new CultureLineSeedItem("entity.generalmaterial.basicmaterial", "zh-HK", "基本物料（材质）_hk", "基本物料（材质）"),

            // entity.generalmaterial.industrystandarddescription
            new CultureLineSeedItem("entity.generalmaterial.industrystandarddescription", "en-US", "行业标准描述_us", "行业标准描述"),
            // entity.generalmaterial.industrystandarddescription
            new CultureLineSeedItem("entity.generalmaterial.industrystandarddescription", "ja-JP", "行业标准描述_jp", "行业标准描述"),
            // entity.generalmaterial.industrystandarddescription
            new CultureLineSeedItem("entity.generalmaterial.industrystandarddescription", "zh-CN", "行业标准描述", "行业标准描述"),
            // entity.generalmaterial.industrystandarddescription
            new CultureLineSeedItem("entity.generalmaterial.industrystandarddescription", "zh-HK", "行业标准描述_hk", "行业标准描述"),

            // entity.generalmaterial.laboratorydesignoffice
            new CultureLineSeedItem("entity.generalmaterial.laboratorydesignoffice", "en-US", "实验室/设计室_us", "实验室/设计室（字典 logistics_laboratory_design_office；DictValue=实验室编码）"),
            // entity.generalmaterial.laboratorydesignoffice
            new CultureLineSeedItem("entity.generalmaterial.laboratorydesignoffice", "ja-JP", "实验室/设计室_jp", "实验室/设计室（字典 logistics_laboratory_design_office；DictValue=实验室编码）"),
            // entity.generalmaterial.laboratorydesignoffice
            new CultureLineSeedItem("entity.generalmaterial.laboratorydesignoffice", "zh-CN", "实验室/设计室", "实验室/设计室（字典 logistics_laboratory_design_office；DictValue=实验室编码）"),
            // entity.generalmaterial.laboratorydesignoffice
            new CultureLineSeedItem("entity.generalmaterial.laboratorydesignoffice", "zh-HK", "实验室/设计室_hk", "实验室/设计室（字典 logistics_laboratory_design_office；DictValue=实验室编码）"),

            // entity.generalmaterial.purchasingvaluekey
            new CultureLineSeedItem("entity.generalmaterial.purchasingvaluekey", "en-US", "采购价值码_us", "采购价值码（字典 logistics_purchasing_value_key；DictValue=采购价值码）"),
            // entity.generalmaterial.purchasingvaluekey
            new CultureLineSeedItem("entity.generalmaterial.purchasingvaluekey", "ja-JP", "采购价值码_jp", "采购价值码（字典 logistics_purchasing_value_key；DictValue=采购价值码）"),
            // entity.generalmaterial.purchasingvaluekey
            new CultureLineSeedItem("entity.generalmaterial.purchasingvaluekey", "zh-CN", "采购价值码", "采购价值码（字典 logistics_purchasing_value_key；DictValue=采购价值码）"),
            // entity.generalmaterial.purchasingvaluekey
            new CultureLineSeedItem("entity.generalmaterial.purchasingvaluekey", "zh-HK", "采购价值码_hk", "采购价值码（字典 logistics_purchasing_value_key；DictValue=采购价值码）"),

            // entity.generalmaterial.grossweight
            new CultureLineSeedItem("entity.generalmaterial.grossweight", "en-US", "毛重_us", "毛重"),
            // entity.generalmaterial.grossweight
            new CultureLineSeedItem("entity.generalmaterial.grossweight", "ja-JP", "毛重_jp", "毛重"),
            // entity.generalmaterial.grossweight
            new CultureLineSeedItem("entity.generalmaterial.grossweight", "zh-CN", "毛重", "毛重"),
            // entity.generalmaterial.grossweight
            new CultureLineSeedItem("entity.generalmaterial.grossweight", "zh-HK", "毛重_hk", "毛重"),

            // entity.generalmaterial.netweight
            new CultureLineSeedItem("entity.generalmaterial.netweight", "en-US", "净重_us", "净重"),
            // entity.generalmaterial.netweight
            new CultureLineSeedItem("entity.generalmaterial.netweight", "ja-JP", "净重_jp", "净重"),
            // entity.generalmaterial.netweight
            new CultureLineSeedItem("entity.generalmaterial.netweight", "zh-CN", "净重", "净重"),
            // entity.generalmaterial.netweight
            new CultureLineSeedItem("entity.generalmaterial.netweight", "zh-HK", "净重_hk", "净重"),

            // entity.generalmaterial.weightunit
            new CultureLineSeedItem("entity.generalmaterial.weightunit", "en-US", "重量单位_us", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.generalmaterial.weightunit
            new CultureLineSeedItem("entity.generalmaterial.weightunit", "ja-JP", "重量单位_jp", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.generalmaterial.weightunit
            new CultureLineSeedItem("entity.generalmaterial.weightunit", "zh-CN", "重量单位", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.generalmaterial.weightunit
            new CultureLineSeedItem("entity.generalmaterial.weightunit", "zh-HK", "重量单位_hk", "重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),

            // entity.generalmaterial.volume
            new CultureLineSeedItem("entity.generalmaterial.volume", "en-US", "体积_us", "体积"),
            // entity.generalmaterial.volume
            new CultureLineSeedItem("entity.generalmaterial.volume", "ja-JP", "体积_jp", "体积"),
            // entity.generalmaterial.volume
            new CultureLineSeedItem("entity.generalmaterial.volume", "zh-CN", "体积", "体积"),
            // entity.generalmaterial.volume
            new CultureLineSeedItem("entity.generalmaterial.volume", "zh-HK", "体积_hk", "体积"),

            // entity.generalmaterial.volumeunit
            new CultureLineSeedItem("entity.generalmaterial.volumeunit", "en-US", "体积单位_us", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.generalmaterial.volumeunit
            new CultureLineSeedItem("entity.generalmaterial.volumeunit", "ja-JP", "体积单位_jp", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.generalmaterial.volumeunit
            new CultureLineSeedItem("entity.generalmaterial.volumeunit", "zh-CN", "体积单位", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.generalmaterial.volumeunit
            new CultureLineSeedItem("entity.generalmaterial.volumeunit", "zh-HK", "体积单位_hk", "体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),

            // entity.generalmaterial.containerrequirements
            new CultureLineSeedItem("entity.generalmaterial.containerrequirements", "en-US", "容器要求_us", "容器要求（字典 logistics_container_requirements；DictValue=容器要求编码）"),
            // entity.generalmaterial.containerrequirements
            new CultureLineSeedItem("entity.generalmaterial.containerrequirements", "ja-JP", "容器要求_jp", "容器要求（字典 logistics_container_requirements；DictValue=容器要求编码）"),
            // entity.generalmaterial.containerrequirements
            new CultureLineSeedItem("entity.generalmaterial.containerrequirements", "zh-CN", "容器要求", "容器要求（字典 logistics_container_requirements；DictValue=容器要求编码）"),
            // entity.generalmaterial.containerrequirements
            new CultureLineSeedItem("entity.generalmaterial.containerrequirements", "zh-HK", "容器要求_hk", "容器要求（字典 logistics_container_requirements；DictValue=容器要求编码）"),

            // entity.generalmaterial.storageconditions
            new CultureLineSeedItem("entity.generalmaterial.storageconditions", "en-US", "仓储条件_us", "仓储条件（字典 logistics_storage_conditions；DictValue=仓储条件编码）"),
            // entity.generalmaterial.storageconditions
            new CultureLineSeedItem("entity.generalmaterial.storageconditions", "ja-JP", "仓储条件_jp", "仓储条件（字典 logistics_storage_conditions；DictValue=仓储条件编码）"),
            // entity.generalmaterial.storageconditions
            new CultureLineSeedItem("entity.generalmaterial.storageconditions", "zh-CN", "仓储条件", "仓储条件（字典 logistics_storage_conditions；DictValue=仓储条件编码）"),
            // entity.generalmaterial.storageconditions
            new CultureLineSeedItem("entity.generalmaterial.storageconditions", "zh-HK", "仓储条件_hk", "仓储条件（字典 logistics_storage_conditions；DictValue=仓储条件编码）"),

            // entity.generalmaterial.temperatureconditions
            new CultureLineSeedItem("entity.generalmaterial.temperatureconditions", "en-US", "温度条件_us", "温度条件（字典 logistics_temperature_conditions；DictValue=温度条件编码）"),
            // entity.generalmaterial.temperatureconditions
            new CultureLineSeedItem("entity.generalmaterial.temperatureconditions", "ja-JP", "温度条件_jp", "温度条件（字典 logistics_temperature_conditions；DictValue=温度条件编码）"),
            // entity.generalmaterial.temperatureconditions
            new CultureLineSeedItem("entity.generalmaterial.temperatureconditions", "zh-CN", "温度条件", "温度条件（字典 logistics_temperature_conditions；DictValue=温度条件编码）"),
            // entity.generalmaterial.temperatureconditions
            new CultureLineSeedItem("entity.generalmaterial.temperatureconditions", "zh-HK", "温度条件_hk", "温度条件（字典 logistics_temperature_conditions；DictValue=温度条件编码）"),

            // entity.generalmaterial.lowlevelcode
            new CultureLineSeedItem("entity.generalmaterial.lowlevelcode", "en-US", "低层码_us", "低层码"),
            // entity.generalmaterial.lowlevelcode
            new CultureLineSeedItem("entity.generalmaterial.lowlevelcode", "ja-JP", "低层码_jp", "低层码"),
            // entity.generalmaterial.lowlevelcode
            new CultureLineSeedItem("entity.generalmaterial.lowlevelcode", "zh-CN", "低层码", "低层码"),
            // entity.generalmaterial.lowlevelcode
            new CultureLineSeedItem("entity.generalmaterial.lowlevelcode", "zh-HK", "低层码_hk", "低层码"),

            // entity.generalmaterial.transportationgroup
            new CultureLineSeedItem("entity.generalmaterial.transportationgroup", "en-US", "运输组_us", "运输组（字典 logistics_transportation_group；DictValue=运输组编码）"),
            // entity.generalmaterial.transportationgroup
            new CultureLineSeedItem("entity.generalmaterial.transportationgroup", "ja-JP", "运输组_jp", "运输组（字典 logistics_transportation_group；DictValue=运输组编码）"),
            // entity.generalmaterial.transportationgroup
            new CultureLineSeedItem("entity.generalmaterial.transportationgroup", "zh-CN", "运输组", "运输组（字典 logistics_transportation_group；DictValue=运输组编码）"),
            // entity.generalmaterial.transportationgroup
            new CultureLineSeedItem("entity.generalmaterial.transportationgroup", "zh-HK", "运输组_hk", "运输组（字典 logistics_transportation_group；DictValue=运输组编码）"),

            // entity.generalmaterial.hazardousmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.hazardousmaterialnumber", "en-US", "危险品编码_us", "危险品编码"),
            // entity.generalmaterial.hazardousmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.hazardousmaterialnumber", "ja-JP", "危险品编码_jp", "危险品编码"),
            // entity.generalmaterial.hazardousmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.hazardousmaterialnumber", "zh-CN", "危险品编码", "危险品编码"),
            // entity.generalmaterial.hazardousmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.hazardousmaterialnumber", "zh-HK", "危险品编码_hk", "危险品编码"),

            // entity.generalmaterial.division
            new CultureLineSeedItem("entity.generalmaterial.division", "en-US", "产品组_us", "产品组（字典 logistics_product_group；DictValue=产品组编码）"),
            // entity.generalmaterial.division
            new CultureLineSeedItem("entity.generalmaterial.division", "ja-JP", "产品组_jp", "产品组（字典 logistics_product_group；DictValue=产品组编码）"),
            // entity.generalmaterial.division
            new CultureLineSeedItem("entity.generalmaterial.division", "zh-CN", "产品组", "产品组（字典 logistics_product_group；DictValue=产品组编码）"),
            // entity.generalmaterial.division
            new CultureLineSeedItem("entity.generalmaterial.division", "zh-HK", "产品组_hk", "产品组（字典 logistics_product_group；DictValue=产品组编码）"),

            // entity.generalmaterial.competitor
            new CultureLineSeedItem("entity.generalmaterial.competitor", "en-US", "竞争对手_us", "竞争对手"),
            // entity.generalmaterial.competitor
            new CultureLineSeedItem("entity.generalmaterial.competitor", "ja-JP", "竞争对手_jp", "竞争对手"),
            // entity.generalmaterial.competitor
            new CultureLineSeedItem("entity.generalmaterial.competitor", "zh-CN", "竞争对手", "竞争对手"),
            // entity.generalmaterial.competitor
            new CultureLineSeedItem("entity.generalmaterial.competitor", "zh-HK", "竞争对手_hk", "竞争对手"),

            // entity.generalmaterial.europeanarticlenumberobsolete
            new CultureLineSeedItem("entity.generalmaterial.europeanarticlenumberobsolete", "en-US", "欧洲商品号（旧）_us", "欧洲商品号（旧）"),
            // entity.generalmaterial.europeanarticlenumberobsolete
            new CultureLineSeedItem("entity.generalmaterial.europeanarticlenumberobsolete", "ja-JP", "欧洲商品号（旧）_jp", "欧洲商品号（旧）"),
            // entity.generalmaterial.europeanarticlenumberobsolete
            new CultureLineSeedItem("entity.generalmaterial.europeanarticlenumberobsolete", "zh-CN", "欧洲商品号（旧）", "欧洲商品号（旧）"),
            // entity.generalmaterial.europeanarticlenumberobsolete
            new CultureLineSeedItem("entity.generalmaterial.europeanarticlenumberobsolete", "zh-HK", "欧洲商品号（旧）_hk", "欧洲商品号（旧）"),

            // entity.generalmaterial.grgislipquantity
            new CultureLineSeedItem("entity.generalmaterial.grgislipquantity", "en-US", "收发货凭证打印数量_us", "收发货凭证打印数量"),
            // entity.generalmaterial.grgislipquantity
            new CultureLineSeedItem("entity.generalmaterial.grgislipquantity", "ja-JP", "收发货凭证打印数量_jp", "收发货凭证打印数量"),
            // entity.generalmaterial.grgislipquantity
            new CultureLineSeedItem("entity.generalmaterial.grgislipquantity", "zh-CN", "收发货凭证打印数量", "收发货凭证打印数量"),
            // entity.generalmaterial.grgislipquantity
            new CultureLineSeedItem("entity.generalmaterial.grgislipquantity", "zh-HK", "收发货凭证打印数量_hk", "收发货凭证打印数量"),

            // entity.generalmaterial.procurementrule
            new CultureLineSeedItem("entity.generalmaterial.procurementrule", "en-US", "采购规则_us", "采购规则（字典 logistics_procurement_rule；DictValue=采购规则编码）"),
            // entity.generalmaterial.procurementrule
            new CultureLineSeedItem("entity.generalmaterial.procurementrule", "ja-JP", "采购规则_jp", "采购规则（字典 logistics_procurement_rule；DictValue=采购规则编码）"),
            // entity.generalmaterial.procurementrule
            new CultureLineSeedItem("entity.generalmaterial.procurementrule", "zh-CN", "采购规则", "采购规则（字典 logistics_procurement_rule；DictValue=采购规则编码）"),
            // entity.generalmaterial.procurementrule
            new CultureLineSeedItem("entity.generalmaterial.procurementrule", "zh-HK", "采购规则_hk", "采购规则（字典 logistics_procurement_rule；DictValue=采购规则编码）"),

            // entity.generalmaterial.sourceofsupply
            new CultureLineSeedItem("entity.generalmaterial.sourceofsupply", "en-US", "货源_us", "货源（字典 logistics_source_of_supply_type；DictValue=货源标识）"),
            // entity.generalmaterial.sourceofsupply
            new CultureLineSeedItem("entity.generalmaterial.sourceofsupply", "ja-JP", "货源_jp", "货源（字典 logistics_source_of_supply_type；DictValue=货源标识）"),
            // entity.generalmaterial.sourceofsupply
            new CultureLineSeedItem("entity.generalmaterial.sourceofsupply", "zh-CN", "货源", "货源（字典 logistics_source_of_supply_type；DictValue=货源标识）"),
            // entity.generalmaterial.sourceofsupply
            new CultureLineSeedItem("entity.generalmaterial.sourceofsupply", "zh-HK", "货源_hk", "货源（字典 logistics_source_of_supply_type；DictValue=货源标识）"),

            // entity.generalmaterial.seasoncategory
            new CultureLineSeedItem("entity.generalmaterial.seasoncategory", "en-US", "季节类别_us", "季节类别（字典 logistics_season_category；DictValue=季节类别编码）"),
            // entity.generalmaterial.seasoncategory
            new CultureLineSeedItem("entity.generalmaterial.seasoncategory", "ja-JP", "季节类别_jp", "季节类别（字典 logistics_season_category；DictValue=季节类别编码）"),
            // entity.generalmaterial.seasoncategory
            new CultureLineSeedItem("entity.generalmaterial.seasoncategory", "zh-CN", "季节类别", "季节类别（字典 logistics_season_category；DictValue=季节类别编码）"),
            // entity.generalmaterial.seasoncategory
            new CultureLineSeedItem("entity.generalmaterial.seasoncategory", "zh-HK", "季节类别_hk", "季节类别（字典 logistics_season_category；DictValue=季节类别编码）"),

            // entity.generalmaterial.labeltype
            new CultureLineSeedItem("entity.generalmaterial.labeltype", "en-US", "标签类型_us", "标签类型（字典 logistics_label_type；DictValue=标签类型编码）"),
            // entity.generalmaterial.labeltype
            new CultureLineSeedItem("entity.generalmaterial.labeltype", "ja-JP", "标签类型_jp", "标签类型（字典 logistics_label_type；DictValue=标签类型编码）"),
            // entity.generalmaterial.labeltype
            new CultureLineSeedItem("entity.generalmaterial.labeltype", "zh-CN", "标签类型", "标签类型（字典 logistics_label_type；DictValue=标签类型编码）"),
            // entity.generalmaterial.labeltype
            new CultureLineSeedItem("entity.generalmaterial.labeltype", "zh-HK", "标签类型_hk", "标签类型（字典 logistics_label_type；DictValue=标签类型编码）"),

            // entity.generalmaterial.labelform
            new CultureLineSeedItem("entity.generalmaterial.labelform", "en-US", "标签格式_us", "标签格式（字典 logistics_label_form；DictValue=标签格式编码）"),
            // entity.generalmaterial.labelform
            new CultureLineSeedItem("entity.generalmaterial.labelform", "ja-JP", "标签格式_jp", "标签格式（字典 logistics_label_form；DictValue=标签格式编码）"),
            // entity.generalmaterial.labelform
            new CultureLineSeedItem("entity.generalmaterial.labelform", "zh-CN", "标签格式", "标签格式（字典 logistics_label_form；DictValue=标签格式编码）"),
            // entity.generalmaterial.labelform
            new CultureLineSeedItem("entity.generalmaterial.labelform", "zh-HK", "标签格式_hk", "标签格式（字典 logistics_label_form；DictValue=标签格式编码）"),

            // entity.generalmaterial.deactivatedfield
            new CultureLineSeedItem("entity.generalmaterial.deactivatedfield", "en-US", "已停用字段_us", "已停用字段"),
            // entity.generalmaterial.deactivatedfield
            new CultureLineSeedItem("entity.generalmaterial.deactivatedfield", "ja-JP", "已停用字段_jp", "已停用字段"),
            // entity.generalmaterial.deactivatedfield
            new CultureLineSeedItem("entity.generalmaterial.deactivatedfield", "zh-CN", "已停用字段", "已停用字段"),
            // entity.generalmaterial.deactivatedfield
            new CultureLineSeedItem("entity.generalmaterial.deactivatedfield", "zh-HK", "已停用字段_hk", "已停用字段"),

            // entity.generalmaterial.internationalarticlenumber
            new CultureLineSeedItem("entity.generalmaterial.internationalarticlenumber", "en-US", "国际商品编码EAN/UPC_us", "国际商品编码EAN/UPC"),
            // entity.generalmaterial.internationalarticlenumber
            new CultureLineSeedItem("entity.generalmaterial.internationalarticlenumber", "ja-JP", "国际商品编码EAN/UPC_jp", "国际商品编码EAN/UPC"),
            // entity.generalmaterial.internationalarticlenumber
            new CultureLineSeedItem("entity.generalmaterial.internationalarticlenumber", "zh-CN", "国际商品编码EAN/UPC", "国际商品编码EAN/UPC"),
            // entity.generalmaterial.internationalarticlenumber
            new CultureLineSeedItem("entity.generalmaterial.internationalarticlenumber", "zh-HK", "国际商品编码EAN/UPC_hk", "国际商品编码EAN/UPC"),

            // entity.generalmaterial.eancategory
            new CultureLineSeedItem("entity.generalmaterial.eancategory", "en-US", "EAN类别_us", "EAN类别（字典 logistics_ean_category；DictValue=EAN类别编码）"),
            // entity.generalmaterial.eancategory
            new CultureLineSeedItem("entity.generalmaterial.eancategory", "ja-JP", "EAN类别_jp", "EAN类别（字典 logistics_ean_category；DictValue=EAN类别编码）"),
            // entity.generalmaterial.eancategory
            new CultureLineSeedItem("entity.generalmaterial.eancategory", "zh-CN", "EAN类别", "EAN类别（字典 logistics_ean_category；DictValue=EAN类别编码）"),
            // entity.generalmaterial.eancategory
            new CultureLineSeedItem("entity.generalmaterial.eancategory", "zh-HK", "EAN类别_hk", "EAN类别（字典 logistics_ean_category；DictValue=EAN类别编码）"),

            // entity.generalmaterial.length
            new CultureLineSeedItem("entity.generalmaterial.length", "en-US", "长度_us", "长度"),
            // entity.generalmaterial.length
            new CultureLineSeedItem("entity.generalmaterial.length", "ja-JP", "长度_jp", "长度"),
            // entity.generalmaterial.length
            new CultureLineSeedItem("entity.generalmaterial.length", "zh-CN", "长度", "长度"),
            // entity.generalmaterial.length
            new CultureLineSeedItem("entity.generalmaterial.length", "zh-HK", "长度_hk", "长度"),

            // entity.generalmaterial.width
            new CultureLineSeedItem("entity.generalmaterial.width", "en-US", "宽度_us", "宽度"),
            // entity.generalmaterial.width
            new CultureLineSeedItem("entity.generalmaterial.width", "ja-JP", "宽度_jp", "宽度"),
            // entity.generalmaterial.width
            new CultureLineSeedItem("entity.generalmaterial.width", "zh-CN", "宽度", "宽度"),
            // entity.generalmaterial.width
            new CultureLineSeedItem("entity.generalmaterial.width", "zh-HK", "宽度_hk", "宽度"),

            // entity.generalmaterial.height
            new CultureLineSeedItem("entity.generalmaterial.height", "en-US", "高度_us", "高度"),
            // entity.generalmaterial.height
            new CultureLineSeedItem("entity.generalmaterial.height", "ja-JP", "高度_jp", "高度"),
            // entity.generalmaterial.height
            new CultureLineSeedItem("entity.generalmaterial.height", "zh-CN", "高度", "高度"),
            // entity.generalmaterial.height
            new CultureLineSeedItem("entity.generalmaterial.height", "zh-HK", "高度_hk", "高度"),

            // entity.generalmaterial.dimensionunit
            new CultureLineSeedItem("entity.generalmaterial.dimensionunit", "en-US", "长宽高单位_us", "长宽高单位（字典 logistics_materials_unit_of_measure_code；DictValue=M/CM/MM 等）"),
            // entity.generalmaterial.dimensionunit
            new CultureLineSeedItem("entity.generalmaterial.dimensionunit", "ja-JP", "长宽高单位_jp", "长宽高单位（字典 logistics_materials_unit_of_measure_code；DictValue=M/CM/MM 等）"),
            // entity.generalmaterial.dimensionunit
            new CultureLineSeedItem("entity.generalmaterial.dimensionunit", "zh-CN", "长宽高单位", "长宽高单位（字典 logistics_materials_unit_of_measure_code；DictValue=M/CM/MM 等）"),
            // entity.generalmaterial.dimensionunit
            new CultureLineSeedItem("entity.generalmaterial.dimensionunit", "zh-HK", "长宽高单位_hk", "长宽高单位（字典 logistics_materials_unit_of_measure_code；DictValue=M/CM/MM 等）"),

            // entity.generalmaterial.producthierarchy
            new CultureLineSeedItem("entity.generalmaterial.producthierarchy", "en-US", "产品层次_us", "产品层次（字典 logistics_product_hierarchy；DictValue=产品层次编码）"),
            // entity.generalmaterial.producthierarchy
            new CultureLineSeedItem("entity.generalmaterial.producthierarchy", "ja-JP", "产品层次_jp", "产品层次（字典 logistics_product_hierarchy；DictValue=产品层次编码）"),
            // entity.generalmaterial.producthierarchy
            new CultureLineSeedItem("entity.generalmaterial.producthierarchy", "zh-CN", "产品层次", "产品层次（字典 logistics_product_hierarchy；DictValue=产品层次编码）"),
            // entity.generalmaterial.producthierarchy
            new CultureLineSeedItem("entity.generalmaterial.producthierarchy", "zh-HK", "产品层次_hk", "产品层次（字典 logistics_product_hierarchy；DictValue=产品层次编码）"),

            // entity.generalmaterial.stocktransfernetchangecosting
            new CultureLineSeedItem("entity.generalmaterial.stocktransfernetchangecosting", "en-US", "库存调拨净更改成本核算_us", "库存调拨净更改成本核算"),
            // entity.generalmaterial.stocktransfernetchangecosting
            new CultureLineSeedItem("entity.generalmaterial.stocktransfernetchangecosting", "ja-JP", "库存调拨净更改成本核算_jp", "库存调拨净更改成本核算"),
            // entity.generalmaterial.stocktransfernetchangecosting
            new CultureLineSeedItem("entity.generalmaterial.stocktransfernetchangecosting", "zh-CN", "库存调拨净更改成本核算", "库存调拨净更改成本核算"),
            // entity.generalmaterial.stocktransfernetchangecosting
            new CultureLineSeedItem("entity.generalmaterial.stocktransfernetchangecosting", "zh-HK", "库存调拨净更改成本核算_hk", "库存调拨净更改成本核算"),

            // entity.generalmaterial.cadindicator
            new CultureLineSeedItem("entity.generalmaterial.cadindicator", "en-US", "CAD标识_us", "CAD标识"),
            // entity.generalmaterial.cadindicator
            new CultureLineSeedItem("entity.generalmaterial.cadindicator", "ja-JP", "CAD标识_jp", "CAD标识"),
            // entity.generalmaterial.cadindicator
            new CultureLineSeedItem("entity.generalmaterial.cadindicator", "zh-CN", "CAD标识", "CAD标识"),
            // entity.generalmaterial.cadindicator
            new CultureLineSeedItem("entity.generalmaterial.cadindicator", "zh-HK", "CAD标识_hk", "CAD标识"),

            // entity.generalmaterial.qminprocurement
            new CultureLineSeedItem("entity.generalmaterial.qminprocurement", "en-US", "采购QM激活_us", "采购QM激活"),
            // entity.generalmaterial.qminprocurement
            new CultureLineSeedItem("entity.generalmaterial.qminprocurement", "ja-JP", "采购QM激活_jp", "采购QM激活"),
            // entity.generalmaterial.qminprocurement
            new CultureLineSeedItem("entity.generalmaterial.qminprocurement", "zh-CN", "采购QM激活", "采购QM激活"),
            // entity.generalmaterial.qminprocurement
            new CultureLineSeedItem("entity.generalmaterial.qminprocurement", "zh-HK", "采购QM激活_hk", "采购QM激活"),

            // entity.generalmaterial.allowedpackagingweight
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingweight", "en-US", "允许包装重量_us", "允许包装重量"),
            // entity.generalmaterial.allowedpackagingweight
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingweight", "ja-JP", "允许包装重量_jp", "允许包装重量"),
            // entity.generalmaterial.allowedpackagingweight
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingweight", "zh-CN", "允许包装重量", "允许包装重量"),
            // entity.generalmaterial.allowedpackagingweight
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingweight", "zh-HK", "允许包装重量_hk", "允许包装重量"),

            // entity.generalmaterial.allowedpackagingweightunit
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingweightunit", "en-US", "允许包装重量单位_us", "允许包装重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.generalmaterial.allowedpackagingweightunit
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingweightunit", "ja-JP", "允许包装重量单位_jp", "允许包装重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.generalmaterial.allowedpackagingweightunit
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingweightunit", "zh-CN", "允许包装重量单位", "允许包装重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),
            // entity.generalmaterial.allowedpackagingweightunit
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingweightunit", "zh-HK", "允许包装重量单位_hk", "允许包装重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）"),

            // entity.generalmaterial.allowedpackagingvolume
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingvolume", "en-US", "允许包装体积_us", "允许包装体积"),
            // entity.generalmaterial.allowedpackagingvolume
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingvolume", "ja-JP", "允许包装体积_jp", "允许包装体积"),
            // entity.generalmaterial.allowedpackagingvolume
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingvolume", "zh-CN", "允许包装体积", "允许包装体积"),
            // entity.generalmaterial.allowedpackagingvolume
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingvolume", "zh-HK", "允许包装体积_hk", "允许包装体积"),

            // entity.generalmaterial.allowedpackagingvolumeunit
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingvolumeunit", "en-US", "允许包装体积单位_us", "允许包装体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.generalmaterial.allowedpackagingvolumeunit
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingvolumeunit", "ja-JP", "允许包装体积单位_jp", "允许包装体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.generalmaterial.allowedpackagingvolumeunit
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingvolumeunit", "zh-CN", "允许包装体积单位", "允许包装体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),
            // entity.generalmaterial.allowedpackagingvolumeunit
            new CultureLineSeedItem("entity.generalmaterial.allowedpackagingvolumeunit", "zh-HK", "允许包装体积单位_hk", "允许包装体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）"),

            // entity.generalmaterial.excessweighttolerance
            new CultureLineSeedItem("entity.generalmaterial.excessweighttolerance", "en-US", "超重容差_us", "超重容差"),
            // entity.generalmaterial.excessweighttolerance
            new CultureLineSeedItem("entity.generalmaterial.excessweighttolerance", "ja-JP", "超重容差_jp", "超重容差"),
            // entity.generalmaterial.excessweighttolerance
            new CultureLineSeedItem("entity.generalmaterial.excessweighttolerance", "zh-CN", "超重容差", "超重容差"),
            // entity.generalmaterial.excessweighttolerance
            new CultureLineSeedItem("entity.generalmaterial.excessweighttolerance", "zh-HK", "超重容差_hk", "超重容差"),

            // entity.generalmaterial.excessvolumetolerance
            new CultureLineSeedItem("entity.generalmaterial.excessvolumetolerance", "en-US", "超体积容差_us", "超体积容差"),
            // entity.generalmaterial.excessvolumetolerance
            new CultureLineSeedItem("entity.generalmaterial.excessvolumetolerance", "ja-JP", "超体积容差_jp", "超体积容差"),
            // entity.generalmaterial.excessvolumetolerance
            new CultureLineSeedItem("entity.generalmaterial.excessvolumetolerance", "zh-CN", "超体积容差", "超体积容差"),
            // entity.generalmaterial.excessvolumetolerance
            new CultureLineSeedItem("entity.generalmaterial.excessvolumetolerance", "zh-HK", "超体积容差_hk", "超体积容差"),

            // entity.generalmaterial.variablepurchaseorderunit
            new CultureLineSeedItem("entity.generalmaterial.variablepurchaseorderunit", "en-US", "可变采购订单单位_us", "可变采购订单单位"),
            // entity.generalmaterial.variablepurchaseorderunit
            new CultureLineSeedItem("entity.generalmaterial.variablepurchaseorderunit", "ja-JP", "可变采购订单单位_jp", "可变采购订单单位"),
            // entity.generalmaterial.variablepurchaseorderunit
            new CultureLineSeedItem("entity.generalmaterial.variablepurchaseorderunit", "zh-CN", "可变采购订单单位", "可变采购订单单位"),
            // entity.generalmaterial.variablepurchaseorderunit
            new CultureLineSeedItem("entity.generalmaterial.variablepurchaseorderunit", "zh-HK", "可变采购订单单位_hk", "可变采购订单单位"),

            // entity.generalmaterial.revisionlevelassigned
            new CultureLineSeedItem("entity.generalmaterial.revisionlevelassigned", "en-US", "已分配修订级别_us", "已分配修订级别"),
            // entity.generalmaterial.revisionlevelassigned
            new CultureLineSeedItem("entity.generalmaterial.revisionlevelassigned", "ja-JP", "已分配修订级别_jp", "已分配修订级别"),
            // entity.generalmaterial.revisionlevelassigned
            new CultureLineSeedItem("entity.generalmaterial.revisionlevelassigned", "zh-CN", "已分配修订级别", "已分配修订级别"),
            // entity.generalmaterial.revisionlevelassigned
            new CultureLineSeedItem("entity.generalmaterial.revisionlevelassigned", "zh-HK", "已分配修订级别_hk", "已分配修订级别"),

            // entity.generalmaterial.configurablematerial
            new CultureLineSeedItem("entity.generalmaterial.configurablematerial", "en-US", "可配置物料_us", "可配置物料"),
            // entity.generalmaterial.configurablematerial
            new CultureLineSeedItem("entity.generalmaterial.configurablematerial", "ja-JP", "可配置物料_jp", "可配置物料"),
            // entity.generalmaterial.configurablematerial
            new CultureLineSeedItem("entity.generalmaterial.configurablematerial", "zh-CN", "可配置物料", "可配置物料"),
            // entity.generalmaterial.configurablematerial
            new CultureLineSeedItem("entity.generalmaterial.configurablematerial", "zh-HK", "可配置物料_hk", "可配置物料"),

            // entity.generalmaterial.batchmanagementrequired
            new CultureLineSeedItem("entity.generalmaterial.batchmanagementrequired", "en-US", "批次管理要求_us", "批次管理要求（字典 sys_yes_no；0=否，1=是；同步源可能为 X/空）"),
            // entity.generalmaterial.batchmanagementrequired
            new CultureLineSeedItem("entity.generalmaterial.batchmanagementrequired", "ja-JP", "批次管理要求_jp", "批次管理要求（字典 sys_yes_no；0=否，1=是；同步源可能为 X/空）"),
            // entity.generalmaterial.batchmanagementrequired
            new CultureLineSeedItem("entity.generalmaterial.batchmanagementrequired", "zh-CN", "批次管理要求", "批次管理要求（字典 sys_yes_no；0=否，1=是；同步源可能为 X/空）"),
            // entity.generalmaterial.batchmanagementrequired
            new CultureLineSeedItem("entity.generalmaterial.batchmanagementrequired", "zh-HK", "批次管理要求_hk", "批次管理要求（字典 sys_yes_no；0=否，1=是；同步源可能为 X/空）"),

            // entity.generalmaterial.packagingmaterialtype
            new CultureLineSeedItem("entity.generalmaterial.packagingmaterialtype", "en-US", "包装物料类型_us", "包装物料类型（字典 logistics_materials_material_type；DictValue=VERP 等）"),
            // entity.generalmaterial.packagingmaterialtype
            new CultureLineSeedItem("entity.generalmaterial.packagingmaterialtype", "ja-JP", "包装物料类型_jp", "包装物料类型（字典 logistics_materials_material_type；DictValue=VERP 等）"),
            // entity.generalmaterial.packagingmaterialtype
            new CultureLineSeedItem("entity.generalmaterial.packagingmaterialtype", "zh-CN", "包装物料类型", "包装物料类型（字典 logistics_materials_material_type；DictValue=VERP 等）"),
            // entity.generalmaterial.packagingmaterialtype
            new CultureLineSeedItem("entity.generalmaterial.packagingmaterialtype", "zh-HK", "包装物料类型_hk", "包装物料类型（字典 logistics_materials_material_type；DictValue=VERP 等）"),

            // entity.generalmaterial.maximumlevelbyvolume
            new CultureLineSeedItem("entity.generalmaterial.maximumlevelbyvolume", "en-US", "最大装载量（体积）_us", "最大装载量（体积）"),
            // entity.generalmaterial.maximumlevelbyvolume
            new CultureLineSeedItem("entity.generalmaterial.maximumlevelbyvolume", "ja-JP", "最大装载量（体积）_jp", "最大装载量（体积）"),
            // entity.generalmaterial.maximumlevelbyvolume
            new CultureLineSeedItem("entity.generalmaterial.maximumlevelbyvolume", "zh-CN", "最大装载量（体积）", "最大装载量（体积）"),
            // entity.generalmaterial.maximumlevelbyvolume
            new CultureLineSeedItem("entity.generalmaterial.maximumlevelbyvolume", "zh-HK", "最大装载量（体积）_hk", "最大装载量（体积）"),

            // entity.generalmaterial.stackingfactor
            new CultureLineSeedItem("entity.generalmaterial.stackingfactor", "en-US", "堆叠因子_us", "堆叠因子"),
            // entity.generalmaterial.stackingfactor
            new CultureLineSeedItem("entity.generalmaterial.stackingfactor", "ja-JP", "堆叠因子_jp", "堆叠因子"),
            // entity.generalmaterial.stackingfactor
            new CultureLineSeedItem("entity.generalmaterial.stackingfactor", "zh-CN", "堆叠因子", "堆叠因子"),
            // entity.generalmaterial.stackingfactor
            new CultureLineSeedItem("entity.generalmaterial.stackingfactor", "zh-HK", "堆叠因子_hk", "堆叠因子"),

            // entity.generalmaterial.packagingmaterialgroup
            new CultureLineSeedItem("entity.generalmaterial.packagingmaterialgroup", "en-US", "包装物料组_us", "包装物料组（字典 logistics_packaging_material_group；DictValue=包装物料组编码）"),
            // entity.generalmaterial.packagingmaterialgroup
            new CultureLineSeedItem("entity.generalmaterial.packagingmaterialgroup", "ja-JP", "包装物料组_jp", "包装物料组（字典 logistics_packaging_material_group；DictValue=包装物料组编码）"),
            // entity.generalmaterial.packagingmaterialgroup
            new CultureLineSeedItem("entity.generalmaterial.packagingmaterialgroup", "zh-CN", "包装物料组", "包装物料组（字典 logistics_packaging_material_group；DictValue=包装物料组编码）"),
            // entity.generalmaterial.packagingmaterialgroup
            new CultureLineSeedItem("entity.generalmaterial.packagingmaterialgroup", "zh-HK", "包装物料组_hk", "包装物料组（字典 logistics_packaging_material_group；DictValue=包装物料组编码）"),

            // entity.generalmaterial.authorizationgroup
            new CultureLineSeedItem("entity.generalmaterial.authorizationgroup", "en-US", "权限组_us", "权限组（字典 logistics_authorization_group；DictValue=权限组编码）"),
            // entity.generalmaterial.authorizationgroup
            new CultureLineSeedItem("entity.generalmaterial.authorizationgroup", "ja-JP", "权限组_jp", "权限组（字典 logistics_authorization_group；DictValue=权限组编码）"),
            // entity.generalmaterial.authorizationgroup
            new CultureLineSeedItem("entity.generalmaterial.authorizationgroup", "zh-CN", "权限组", "权限组（字典 logistics_authorization_group；DictValue=权限组编码）"),
            // entity.generalmaterial.authorizationgroup
            new CultureLineSeedItem("entity.generalmaterial.authorizationgroup", "zh-HK", "权限组_hk", "权限组（字典 logistics_authorization_group；DictValue=权限组编码）"),

            // entity.generalmaterial.validfromdate
            new CultureLineSeedItem("entity.generalmaterial.validfromdate", "en-US", "有效起始日期_us", "有效起始日期"),
            // entity.generalmaterial.validfromdate
            new CultureLineSeedItem("entity.generalmaterial.validfromdate", "ja-JP", "有效起始日期_jp", "有效起始日期"),
            // entity.generalmaterial.validfromdate
            new CultureLineSeedItem("entity.generalmaterial.validfromdate", "zh-CN", "有效起始日期", "有效起始日期"),
            // entity.generalmaterial.validfromdate
            new CultureLineSeedItem("entity.generalmaterial.validfromdate", "zh-HK", "有效起始日期_hk", "有效起始日期"),

            // entity.generalmaterial.validtodate
            new CultureLineSeedItem("entity.generalmaterial.validtodate", "en-US", "有效至/删除日期_us", "有效至/删除日期"),
            // entity.generalmaterial.validtodate
            new CultureLineSeedItem("entity.generalmaterial.validtodate", "ja-JP", "有效至/删除日期_jp", "有效至/删除日期"),
            // entity.generalmaterial.validtodate
            new CultureLineSeedItem("entity.generalmaterial.validtodate", "zh-CN", "有效至/删除日期", "有效至/删除日期"),
            // entity.generalmaterial.validtodate
            new CultureLineSeedItem("entity.generalmaterial.validtodate", "zh-HK", "有效至/删除日期_hk", "有效至/删除日期"),

            // entity.generalmaterial.seasonyear
            new CultureLineSeedItem("entity.generalmaterial.seasonyear", "en-US", "季节年份_us", "季节年份（字典 logistics_season_year；DictValue=季节年份）"),
            // entity.generalmaterial.seasonyear
            new CultureLineSeedItem("entity.generalmaterial.seasonyear", "ja-JP", "季节年份_jp", "季节年份（字典 logistics_season_year；DictValue=季节年份）"),
            // entity.generalmaterial.seasonyear
            new CultureLineSeedItem("entity.generalmaterial.seasonyear", "zh-CN", "季节年份", "季节年份（字典 logistics_season_year；DictValue=季节年份）"),
            // entity.generalmaterial.seasonyear
            new CultureLineSeedItem("entity.generalmaterial.seasonyear", "zh-HK", "季节年份_hk", "季节年份（字典 logistics_season_year；DictValue=季节年份）"),

            // entity.generalmaterial.pricebandcategory
            new CultureLineSeedItem("entity.generalmaterial.pricebandcategory", "en-US", "价格带类别_us", "价格带类别（字典 logistics_price_band_category；DictValue=价格带类别编码）"),
            // entity.generalmaterial.pricebandcategory
            new CultureLineSeedItem("entity.generalmaterial.pricebandcategory", "ja-JP", "价格带类别_jp", "价格带类别（字典 logistics_price_band_category；DictValue=价格带类别编码）"),
            // entity.generalmaterial.pricebandcategory
            new CultureLineSeedItem("entity.generalmaterial.pricebandcategory", "zh-CN", "价格带类别", "价格带类别（字典 logistics_price_band_category；DictValue=价格带类别编码）"),
            // entity.generalmaterial.pricebandcategory
            new CultureLineSeedItem("entity.generalmaterial.pricebandcategory", "zh-HK", "价格带类别_hk", "价格带类别（字典 logistics_price_band_category；DictValue=价格带类别编码）"),

            // entity.generalmaterial.emptiesbillofmaterial
            new CultureLineSeedItem("entity.generalmaterial.emptiesbillofmaterial", "en-US", "空容器BOM_us", "空容器BOM"),
            // entity.generalmaterial.emptiesbillofmaterial
            new CultureLineSeedItem("entity.generalmaterial.emptiesbillofmaterial", "ja-JP", "空容器BOM_jp", "空容器BOM"),
            // entity.generalmaterial.emptiesbillofmaterial
            new CultureLineSeedItem("entity.generalmaterial.emptiesbillofmaterial", "zh-CN", "空容器BOM", "空容器BOM"),
            // entity.generalmaterial.emptiesbillofmaterial
            new CultureLineSeedItem("entity.generalmaterial.emptiesbillofmaterial", "zh-HK", "空容器BOM_hk", "空容器BOM"),

            // entity.generalmaterial.externalmaterialgroup
            new CultureLineSeedItem("entity.generalmaterial.externalmaterialgroup", "en-US", "外部物料组_us", "外部物料组（字典 logistics_external_material_group；DictValue=外部物料组编码）"),
            // entity.generalmaterial.externalmaterialgroup
            new CultureLineSeedItem("entity.generalmaterial.externalmaterialgroup", "ja-JP", "外部物料组_jp", "外部物料组（字典 logistics_external_material_group；DictValue=外部物料组编码）"),
            // entity.generalmaterial.externalmaterialgroup
            new CultureLineSeedItem("entity.generalmaterial.externalmaterialgroup", "zh-CN", "外部物料组", "外部物料组（字典 logistics_external_material_group；DictValue=外部物料组编码）"),
            // entity.generalmaterial.externalmaterialgroup
            new CultureLineSeedItem("entity.generalmaterial.externalmaterialgroup", "zh-HK", "外部物料组_hk", "外部物料组（字典 logistics_external_material_group；DictValue=外部物料组编码）"),

            // entity.generalmaterial.crossplantconfigurablematerial
            new CultureLineSeedItem("entity.generalmaterial.crossplantconfigurablematerial", "en-US", "跨工厂可配置物料_us", "跨工厂可配置物料"),
            // entity.generalmaterial.crossplantconfigurablematerial
            new CultureLineSeedItem("entity.generalmaterial.crossplantconfigurablematerial", "ja-JP", "跨工厂可配置物料_jp", "跨工厂可配置物料"),
            // entity.generalmaterial.crossplantconfigurablematerial
            new CultureLineSeedItem("entity.generalmaterial.crossplantconfigurablematerial", "zh-CN", "跨工厂可配置物料", "跨工厂可配置物料"),
            // entity.generalmaterial.crossplantconfigurablematerial
            new CultureLineSeedItem("entity.generalmaterial.crossplantconfigurablematerial", "zh-HK", "跨工厂可配置物料_hk", "跨工厂可配置物料"),

            // entity.generalmaterial.materialcategory
            new CultureLineSeedItem("entity.generalmaterial.materialcategory", "en-US", "物料类别_us", "物料类别（字典 logistics_material_category；DictValue=物料类别编码）"),
            // entity.generalmaterial.materialcategory
            new CultureLineSeedItem("entity.generalmaterial.materialcategory", "ja-JP", "物料类别_jp", "物料类别（字典 logistics_material_category；DictValue=物料类别编码）"),
            // entity.generalmaterial.materialcategory
            new CultureLineSeedItem("entity.generalmaterial.materialcategory", "zh-CN", "物料类别", "物料类别（字典 logistics_material_category；DictValue=物料类别编码）"),
            // entity.generalmaterial.materialcategory
            new CultureLineSeedItem("entity.generalmaterial.materialcategory", "zh-HK", "物料类别_hk", "物料类别（字典 logistics_material_category；DictValue=物料类别编码）"),

            // entity.generalmaterial.coproductindicator
            new CultureLineSeedItem("entity.generalmaterial.coproductindicator", "en-US", "联产品标识_us", "联产品标识"),
            // entity.generalmaterial.coproductindicator
            new CultureLineSeedItem("entity.generalmaterial.coproductindicator", "ja-JP", "联产品标识_jp", "联产品标识"),
            // entity.generalmaterial.coproductindicator
            new CultureLineSeedItem("entity.generalmaterial.coproductindicator", "zh-CN", "联产品标识", "联产品标识"),
            // entity.generalmaterial.coproductindicator
            new CultureLineSeedItem("entity.generalmaterial.coproductindicator", "zh-HK", "联产品标识_hk", "联产品标识"),

            // entity.generalmaterial.followupmaterialindicator
            new CultureLineSeedItem("entity.generalmaterial.followupmaterialindicator", "en-US", "后续物料标识_us", "后续物料标识"),
            // entity.generalmaterial.followupmaterialindicator
            new CultureLineSeedItem("entity.generalmaterial.followupmaterialindicator", "ja-JP", "后续物料标识_jp", "后续物料标识"),
            // entity.generalmaterial.followupmaterialindicator
            new CultureLineSeedItem("entity.generalmaterial.followupmaterialindicator", "zh-CN", "后续物料标识", "后续物料标识"),
            // entity.generalmaterial.followupmaterialindicator
            new CultureLineSeedItem("entity.generalmaterial.followupmaterialindicator", "zh-HK", "后续物料标识_hk", "后续物料标识"),

            // entity.generalmaterial.pricingreferencematerial
            new CultureLineSeedItem("entity.generalmaterial.pricingreferencematerial", "en-US", "定价参考物料_us", "定价参考物料"),
            // entity.generalmaterial.pricingreferencematerial
            new CultureLineSeedItem("entity.generalmaterial.pricingreferencematerial", "ja-JP", "定价参考物料_jp", "定价参考物料"),
            // entity.generalmaterial.pricingreferencematerial
            new CultureLineSeedItem("entity.generalmaterial.pricingreferencematerial", "zh-CN", "定价参考物料", "定价参考物料"),
            // entity.generalmaterial.pricingreferencematerial
            new CultureLineSeedItem("entity.generalmaterial.pricingreferencematerial", "zh-HK", "定价参考物料_hk", "定价参考物料"),

            // entity.generalmaterial.crossplantmaterialstatus
            new CultureLineSeedItem("entity.generalmaterial.crossplantmaterialstatus", "en-US", "跨工厂物料状态_us", "跨工厂物料状态（字典 logistics_cross_plant_material_status；DictValue=物料状态编码）"),
            // entity.generalmaterial.crossplantmaterialstatus
            new CultureLineSeedItem("entity.generalmaterial.crossplantmaterialstatus", "ja-JP", "跨工厂物料状态_jp", "跨工厂物料状态（字典 logistics_cross_plant_material_status；DictValue=物料状态编码）"),
            // entity.generalmaterial.crossplantmaterialstatus
            new CultureLineSeedItem("entity.generalmaterial.crossplantmaterialstatus", "zh-CN", "跨工厂物料状态", "跨工厂物料状态（字典 logistics_cross_plant_material_status；DictValue=物料状态编码）"),
            // entity.generalmaterial.crossplantmaterialstatus
            new CultureLineSeedItem("entity.generalmaterial.crossplantmaterialstatus", "zh-HK", "跨工厂物料状态_hk", "跨工厂物料状态（字典 logistics_cross_plant_material_status；DictValue=物料状态编码）"),

            // entity.generalmaterial.crossdistributionchainstatus
            new CultureLineSeedItem("entity.generalmaterial.crossdistributionchainstatus", "en-US", "跨分销链物料状态_us", "跨分销链物料状态（字典 logistics_cross_distribution_chain_status；DictValue=物料状态编码）"),
            // entity.generalmaterial.crossdistributionchainstatus
            new CultureLineSeedItem("entity.generalmaterial.crossdistributionchainstatus", "ja-JP", "跨分销链物料状态_jp", "跨分销链物料状态（字典 logistics_cross_distribution_chain_status；DictValue=物料状态编码）"),
            // entity.generalmaterial.crossdistributionchainstatus
            new CultureLineSeedItem("entity.generalmaterial.crossdistributionchainstatus", "zh-CN", "跨分销链物料状态", "跨分销链物料状态（字典 logistics_cross_distribution_chain_status；DictValue=物料状态编码）"),
            // entity.generalmaterial.crossdistributionchainstatus
            new CultureLineSeedItem("entity.generalmaterial.crossdistributionchainstatus", "zh-HK", "跨分销链物料状态_hk", "跨分销链物料状态（字典 logistics_cross_distribution_chain_status；DictValue=物料状态编码）"),

            // entity.generalmaterial.crossplantstatusvalidfrom
            new CultureLineSeedItem("entity.generalmaterial.crossplantstatusvalidfrom", "en-US", "跨工厂状态生效日期_us", "跨工厂状态生效日期"),
            // entity.generalmaterial.crossplantstatusvalidfrom
            new CultureLineSeedItem("entity.generalmaterial.crossplantstatusvalidfrom", "ja-JP", "跨工厂状态生效日期_jp", "跨工厂状态生效日期"),
            // entity.generalmaterial.crossplantstatusvalidfrom
            new CultureLineSeedItem("entity.generalmaterial.crossplantstatusvalidfrom", "zh-CN", "跨工厂状态生效日期", "跨工厂状态生效日期"),
            // entity.generalmaterial.crossplantstatusvalidfrom
            new CultureLineSeedItem("entity.generalmaterial.crossplantstatusvalidfrom", "zh-HK", "跨工厂状态生效日期_hk", "跨工厂状态生效日期"),

            // entity.generalmaterial.crossdistributionstatusvalidfrom
            new CultureLineSeedItem("entity.generalmaterial.crossdistributionstatusvalidfrom", "en-US", "跨分销链状态生效日期_us", "跨分销链状态生效日期"),
            // entity.generalmaterial.crossdistributionstatusvalidfrom
            new CultureLineSeedItem("entity.generalmaterial.crossdistributionstatusvalidfrom", "ja-JP", "跨分销链状态生效日期_jp", "跨分销链状态生效日期"),
            // entity.generalmaterial.crossdistributionstatusvalidfrom
            new CultureLineSeedItem("entity.generalmaterial.crossdistributionstatusvalidfrom", "zh-CN", "跨分销链状态生效日期", "跨分销链状态生效日期"),
            // entity.generalmaterial.crossdistributionstatusvalidfrom
            new CultureLineSeedItem("entity.generalmaterial.crossdistributionstatusvalidfrom", "zh-HK", "跨分销链状态生效日期_hk", "跨分销链状态生效日期"),

            // entity.generalmaterial.taxclassification
            new CultureLineSeedItem("entity.generalmaterial.taxclassification", "en-US", "物料税分类_us", "物料税分类（字典 logistics_material_tax_classification；DictValue=税分类编码）"),
            // entity.generalmaterial.taxclassification
            new CultureLineSeedItem("entity.generalmaterial.taxclassification", "ja-JP", "物料税分类_jp", "物料税分类（字典 logistics_material_tax_classification；DictValue=税分类编码）"),
            // entity.generalmaterial.taxclassification
            new CultureLineSeedItem("entity.generalmaterial.taxclassification", "zh-CN", "物料税分类", "物料税分类（字典 logistics_material_tax_classification；DictValue=税分类编码）"),
            // entity.generalmaterial.taxclassification
            new CultureLineSeedItem("entity.generalmaterial.taxclassification", "zh-HK", "物料税分类_hk", "物料税分类（字典 logistics_material_tax_classification；DictValue=税分类编码）"),

            // entity.generalmaterial.catalogprofile
            new CultureLineSeedItem("entity.generalmaterial.catalogprofile", "en-US", "目录参数文件_us", "目录参数文件（字典 logistics_catalog_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.catalogprofile
            new CultureLineSeedItem("entity.generalmaterial.catalogprofile", "ja-JP", "目录参数文件_jp", "目录参数文件（字典 logistics_catalog_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.catalogprofile
            new CultureLineSeedItem("entity.generalmaterial.catalogprofile", "zh-CN", "目录参数文件", "目录参数文件（字典 logistics_catalog_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.catalogprofile
            new CultureLineSeedItem("entity.generalmaterial.catalogprofile", "zh-HK", "目录参数文件_hk", "目录参数文件（字典 logistics_catalog_profile；DictValue=参数文件编码）"),

            // entity.generalmaterial.minimumremainingshelflife
            new CultureLineSeedItem("entity.generalmaterial.minimumremainingshelflife", "en-US", "最短剩余货架寿命_us", "最短剩余货架寿命"),
            // entity.generalmaterial.minimumremainingshelflife
            new CultureLineSeedItem("entity.generalmaterial.minimumremainingshelflife", "ja-JP", "最短剩余货架寿命_jp", "最短剩余货架寿命"),
            // entity.generalmaterial.minimumremainingshelflife
            new CultureLineSeedItem("entity.generalmaterial.minimumremainingshelflife", "zh-CN", "最短剩余货架寿命", "最短剩余货架寿命"),
            // entity.generalmaterial.minimumremainingshelflife
            new CultureLineSeedItem("entity.generalmaterial.minimumremainingshelflife", "zh-HK", "最短剩余货架寿命_hk", "最短剩余货架寿命"),

            // entity.generalmaterial.totalshelflife
            new CultureLineSeedItem("entity.generalmaterial.totalshelflife", "en-US", "总货架寿命_us", "总货架寿命"),
            // entity.generalmaterial.totalshelflife
            new CultureLineSeedItem("entity.generalmaterial.totalshelflife", "ja-JP", "总货架寿命_jp", "总货架寿命"),
            // entity.generalmaterial.totalshelflife
            new CultureLineSeedItem("entity.generalmaterial.totalshelflife", "zh-CN", "总货架寿命", "总货架寿命"),
            // entity.generalmaterial.totalshelflife
            new CultureLineSeedItem("entity.generalmaterial.totalshelflife", "zh-HK", "总货架寿命_hk", "总货架寿命"),

            // entity.generalmaterial.storagepercentage
            new CultureLineSeedItem("entity.generalmaterial.storagepercentage", "en-US", "仓储百分比_us", "仓储百分比"),
            // entity.generalmaterial.storagepercentage
            new CultureLineSeedItem("entity.generalmaterial.storagepercentage", "ja-JP", "仓储百分比_jp", "仓储百分比"),
            // entity.generalmaterial.storagepercentage
            new CultureLineSeedItem("entity.generalmaterial.storagepercentage", "zh-CN", "仓储百分比", "仓储百分比"),
            // entity.generalmaterial.storagepercentage
            new CultureLineSeedItem("entity.generalmaterial.storagepercentage", "zh-HK", "仓储百分比_hk", "仓储百分比"),

            // entity.generalmaterial.contentunit
            new CultureLineSeedItem("entity.generalmaterial.contentunit", "en-US", "含量单位_us", "含量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/L/KG 等）"),
            // entity.generalmaterial.contentunit
            new CultureLineSeedItem("entity.generalmaterial.contentunit", "ja-JP", "含量单位_jp", "含量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/L/KG 等）"),
            // entity.generalmaterial.contentunit
            new CultureLineSeedItem("entity.generalmaterial.contentunit", "zh-CN", "含量单位", "含量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/L/KG 等）"),
            // entity.generalmaterial.contentunit
            new CultureLineSeedItem("entity.generalmaterial.contentunit", "zh-HK", "含量单位_hk", "含量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/L/KG 等）"),

            // entity.generalmaterial.netcontents
            new CultureLineSeedItem("entity.generalmaterial.netcontents", "en-US", "净含量_us", "净含量"),
            // entity.generalmaterial.netcontents
            new CultureLineSeedItem("entity.generalmaterial.netcontents", "ja-JP", "净含量_jp", "净含量"),
            // entity.generalmaterial.netcontents
            new CultureLineSeedItem("entity.generalmaterial.netcontents", "zh-CN", "净含量", "净含量"),
            // entity.generalmaterial.netcontents
            new CultureLineSeedItem("entity.generalmaterial.netcontents", "zh-HK", "净含量_hk", "净含量"),

            // entity.generalmaterial.comparisonpriceunit
            new CultureLineSeedItem("entity.generalmaterial.comparisonpriceunit", "en-US", "比较价格单位_us", "比较价格单位"),
            // entity.generalmaterial.comparisonpriceunit
            new CultureLineSeedItem("entity.generalmaterial.comparisonpriceunit", "ja-JP", "比较价格单位_jp", "比较价格单位"),
            // entity.generalmaterial.comparisonpriceunit
            new CultureLineSeedItem("entity.generalmaterial.comparisonpriceunit", "zh-CN", "比较价格单位", "比较价格单位"),
            // entity.generalmaterial.comparisonpriceunit
            new CultureLineSeedItem("entity.generalmaterial.comparisonpriceunit", "zh-HK", "比较价格单位_hk", "比较价格单位"),

            // entity.generalmaterial.labelingmaterialgrouping
            new CultureLineSeedItem("entity.generalmaterial.labelingmaterialgrouping", "en-US", "标签物料分组_us", "标签物料分组（字典 logistics_labeling_material_grouping；DictValue=分组编码）"),
            // entity.generalmaterial.labelingmaterialgrouping
            new CultureLineSeedItem("entity.generalmaterial.labelingmaterialgrouping", "ja-JP", "标签物料分组_jp", "标签物料分组（字典 logistics_labeling_material_grouping；DictValue=分组编码）"),
            // entity.generalmaterial.labelingmaterialgrouping
            new CultureLineSeedItem("entity.generalmaterial.labelingmaterialgrouping", "zh-CN", "标签物料分组", "标签物料分组（字典 logistics_labeling_material_grouping；DictValue=分组编码）"),
            // entity.generalmaterial.labelingmaterialgrouping
            new CultureLineSeedItem("entity.generalmaterial.labelingmaterialgrouping", "zh-HK", "标签物料分组_hk", "标签物料分组（字典 logistics_labeling_material_grouping；DictValue=分组编码）"),

            // entity.generalmaterial.grosscontents
            new CultureLineSeedItem("entity.generalmaterial.grosscontents", "en-US", "毛含量_us", "毛含量"),
            // entity.generalmaterial.grosscontents
            new CultureLineSeedItem("entity.generalmaterial.grosscontents", "ja-JP", "毛含量_jp", "毛含量"),
            // entity.generalmaterial.grosscontents
            new CultureLineSeedItem("entity.generalmaterial.grosscontents", "zh-CN", "毛含量", "毛含量"),
            // entity.generalmaterial.grosscontents
            new CultureLineSeedItem("entity.generalmaterial.grosscontents", "zh-HK", "毛含量_hk", "毛含量"),

            // entity.generalmaterial.quantityconversionmethod
            new CultureLineSeedItem("entity.generalmaterial.quantityconversionmethod", "en-US", "数量换算方法_us", "数量换算方法（字典 logistics_quantity_conversion_method；DictValue=换算方法）"),
            // entity.generalmaterial.quantityconversionmethod
            new CultureLineSeedItem("entity.generalmaterial.quantityconversionmethod", "ja-JP", "数量换算方法_jp", "数量换算方法（字典 logistics_quantity_conversion_method；DictValue=换算方法）"),
            // entity.generalmaterial.quantityconversionmethod
            new CultureLineSeedItem("entity.generalmaterial.quantityconversionmethod", "zh-CN", "数量换算方法", "数量换算方法（字典 logistics_quantity_conversion_method；DictValue=换算方法）"),
            // entity.generalmaterial.quantityconversionmethod
            new CultureLineSeedItem("entity.generalmaterial.quantityconversionmethod", "zh-HK", "数量换算方法_hk", "数量换算方法（字典 logistics_quantity_conversion_method；DictValue=换算方法）"),

            // entity.generalmaterial.internalobjectnumber
            new CultureLineSeedItem("entity.generalmaterial.internalobjectnumber", "en-US", "内部对象号_us", "内部对象号"),
            // entity.generalmaterial.internalobjectnumber
            new CultureLineSeedItem("entity.generalmaterial.internalobjectnumber", "ja-JP", "内部对象号_jp", "内部对象号"),
            // entity.generalmaterial.internalobjectnumber
            new CultureLineSeedItem("entity.generalmaterial.internalobjectnumber", "zh-CN", "内部对象号", "内部对象号"),
            // entity.generalmaterial.internalobjectnumber
            new CultureLineSeedItem("entity.generalmaterial.internalobjectnumber", "zh-HK", "内部对象号_hk", "内部对象号"),

            // entity.generalmaterial.environmentallyrelevant
            new CultureLineSeedItem("entity.generalmaterial.environmentallyrelevant", "en-US", "环境相关_us", "环境相关"),
            // entity.generalmaterial.environmentallyrelevant
            new CultureLineSeedItem("entity.generalmaterial.environmentallyrelevant", "ja-JP", "环境相关_jp", "环境相关"),
            // entity.generalmaterial.environmentallyrelevant
            new CultureLineSeedItem("entity.generalmaterial.environmentallyrelevant", "zh-CN", "环境相关", "环境相关"),
            // entity.generalmaterial.environmentallyrelevant
            new CultureLineSeedItem("entity.generalmaterial.environmentallyrelevant", "zh-HK", "环境相关_hk", "环境相关"),

            // entity.generalmaterial.productallocationprocedure
            new CultureLineSeedItem("entity.generalmaterial.productallocationprocedure", "en-US", "产品分配确定过程_us", "产品分配确定过程（字典 logistics_product_allocation_procedure；DictValue=过程编码）"),
            // entity.generalmaterial.productallocationprocedure
            new CultureLineSeedItem("entity.generalmaterial.productallocationprocedure", "ja-JP", "产品分配确定过程_jp", "产品分配确定过程（字典 logistics_product_allocation_procedure；DictValue=过程编码）"),
            // entity.generalmaterial.productallocationprocedure
            new CultureLineSeedItem("entity.generalmaterial.productallocationprocedure", "zh-CN", "产品分配确定过程", "产品分配确定过程（字典 logistics_product_allocation_procedure；DictValue=过程编码）"),
            // entity.generalmaterial.productallocationprocedure
            new CultureLineSeedItem("entity.generalmaterial.productallocationprocedure", "zh-HK", "产品分配确定过程_hk", "产品分配确定过程（字典 logistics_product_allocation_procedure；DictValue=过程编码）"),

            // entity.generalmaterial.variantpricingprofile
            new CultureLineSeedItem("entity.generalmaterial.variantpricingprofile", "en-US", "变式定价参数文件_us", "变式定价参数文件（字典 logistics_variant_pricing_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.variantpricingprofile
            new CultureLineSeedItem("entity.generalmaterial.variantpricingprofile", "ja-JP", "变式定价参数文件_jp", "变式定价参数文件（字典 logistics_variant_pricing_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.variantpricingprofile
            new CultureLineSeedItem("entity.generalmaterial.variantpricingprofile", "zh-CN", "变式定价参数文件", "变式定价参数文件（字典 logistics_variant_pricing_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.variantpricingprofile
            new CultureLineSeedItem("entity.generalmaterial.variantpricingprofile", "zh-HK", "变式定价参数文件_hk", "变式定价参数文件（字典 logistics_variant_pricing_profile；DictValue=参数文件编码）"),

            // entity.generalmaterial.discountinkind
            new CultureLineSeedItem("entity.generalmaterial.discountinkind", "en-US", "实物折扣资格_us", "实物折扣资格"),
            // entity.generalmaterial.discountinkind
            new CultureLineSeedItem("entity.generalmaterial.discountinkind", "ja-JP", "实物折扣资格_jp", "实物折扣资格"),
            // entity.generalmaterial.discountinkind
            new CultureLineSeedItem("entity.generalmaterial.discountinkind", "zh-CN", "实物折扣资格", "实物折扣资格"),
            // entity.generalmaterial.discountinkind
            new CultureLineSeedItem("entity.generalmaterial.discountinkind", "zh-HK", "实物折扣资格_hk", "实物折扣资格"),

            // entity.generalmaterial.manufacturerpartnumber
            new CultureLineSeedItem("entity.generalmaterial.manufacturerpartnumber", "en-US", "制造商零件号_us", "制造商零件号（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）"),
            // entity.generalmaterial.manufacturerpartnumber
            new CultureLineSeedItem("entity.generalmaterial.manufacturerpartnumber", "ja-JP", "制造商零件号_jp", "制造商零件号（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）"),
            // entity.generalmaterial.manufacturerpartnumber
            new CultureLineSeedItem("entity.generalmaterial.manufacturerpartnumber", "zh-CN", "制造商零件号", "制造商零件号（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）"),
            // entity.generalmaterial.manufacturerpartnumber
            new CultureLineSeedItem("entity.generalmaterial.manufacturerpartnumber", "zh-HK", "制造商零件号_hk", "制造商零件号（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）"),

            // entity.generalmaterial.manufacturernumber
            new CultureLineSeedItem("entity.generalmaterial.manufacturernumber", "en-US", "制造商编码_us", "制造商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.generalmaterial.manufacturernumber
            new CultureLineSeedItem("entity.generalmaterial.manufacturernumber", "ja-JP", "制造商编码_jp", "制造商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.generalmaterial.manufacturernumber
            new CultureLineSeedItem("entity.generalmaterial.manufacturernumber", "zh-CN", "制造商编码", "制造商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.generalmaterial.manufacturernumber
            new CultureLineSeedItem("entity.generalmaterial.manufacturernumber", "zh-HK", "制造商编码_hk", "制造商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.generalmaterial.inventorymanagedmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.inventorymanagedmaterialnumber", "en-US", "自有库存管理物料号_us", "自有库存管理物料号"),
            // entity.generalmaterial.inventorymanagedmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.inventorymanagedmaterialnumber", "ja-JP", "自有库存管理物料号_jp", "自有库存管理物料号"),
            // entity.generalmaterial.inventorymanagedmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.inventorymanagedmaterialnumber", "zh-CN", "自有库存管理物料号", "自有库存管理物料号"),
            // entity.generalmaterial.inventorymanagedmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.inventorymanagedmaterialnumber", "zh-HK", "自有库存管理物料号_hk", "自有库存管理物料号"),

            // entity.generalmaterial.manufacturerpartprofile
            new CultureLineSeedItem("entity.generalmaterial.manufacturerpartprofile", "en-US", "制造商零件参数文件_us", "制造商零件参数文件（字典 logistics_manufacturer_part_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.manufacturerpartprofile
            new CultureLineSeedItem("entity.generalmaterial.manufacturerpartprofile", "ja-JP", "制造商零件参数文件_jp", "制造商零件参数文件（字典 logistics_manufacturer_part_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.manufacturerpartprofile
            new CultureLineSeedItem("entity.generalmaterial.manufacturerpartprofile", "zh-CN", "制造商零件参数文件", "制造商零件参数文件（字典 logistics_manufacturer_part_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.manufacturerpartprofile
            new CultureLineSeedItem("entity.generalmaterial.manufacturerpartprofile", "zh-HK", "制造商零件参数文件_hk", "制造商零件参数文件（字典 logistics_manufacturer_part_profile；DictValue=参数文件编码）"),

            // entity.generalmaterial.unitsofmeasureusage
            new CultureLineSeedItem("entity.generalmaterial.unitsofmeasureusage", "en-US", "计量单位用途_us", "计量单位用途（字典 logistics_units_of_measure_usage；DictValue=用途编码）"),
            // entity.generalmaterial.unitsofmeasureusage
            new CultureLineSeedItem("entity.generalmaterial.unitsofmeasureusage", "ja-JP", "计量单位用途_jp", "计量单位用途（字典 logistics_units_of_measure_usage；DictValue=用途编码）"),
            // entity.generalmaterial.unitsofmeasureusage
            new CultureLineSeedItem("entity.generalmaterial.unitsofmeasureusage", "zh-CN", "计量单位用途", "计量单位用途（字典 logistics_units_of_measure_usage；DictValue=用途编码）"),
            // entity.generalmaterial.unitsofmeasureusage
            new CultureLineSeedItem("entity.generalmaterial.unitsofmeasureusage", "zh-HK", "计量单位用途_hk", "计量单位用途（字典 logistics_units_of_measure_usage；DictValue=用途编码）"),

            // entity.generalmaterial.seasonrollout
            new CultureLineSeedItem("entity.generalmaterial.seasonrollout", "en-US", "季节推出_us", "季节推出（字典 logistics_season_rollout；DictValue=推出编码）"),
            // entity.generalmaterial.seasonrollout
            new CultureLineSeedItem("entity.generalmaterial.seasonrollout", "ja-JP", "季节推出_jp", "季节推出（字典 logistics_season_rollout；DictValue=推出编码）"),
            // entity.generalmaterial.seasonrollout
            new CultureLineSeedItem("entity.generalmaterial.seasonrollout", "zh-CN", "季节推出", "季节推出（字典 logistics_season_rollout；DictValue=推出编码）"),
            // entity.generalmaterial.seasonrollout
            new CultureLineSeedItem("entity.generalmaterial.seasonrollout", "zh-HK", "季节推出_hk", "季节推出（字典 logistics_season_rollout；DictValue=推出编码）"),

            // entity.generalmaterial.dangerousgoodsprofile
            new CultureLineSeedItem("entity.generalmaterial.dangerousgoodsprofile", "en-US", "危险品参数文件_us", "危险品参数文件（字典 logistics_dangerous_goods_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.dangerousgoodsprofile
            new CultureLineSeedItem("entity.generalmaterial.dangerousgoodsprofile", "ja-JP", "危险品参数文件_jp", "危险品参数文件（字典 logistics_dangerous_goods_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.dangerousgoodsprofile
            new CultureLineSeedItem("entity.generalmaterial.dangerousgoodsprofile", "zh-CN", "危险品参数文件", "危险品参数文件（字典 logistics_dangerous_goods_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.dangerousgoodsprofile
            new CultureLineSeedItem("entity.generalmaterial.dangerousgoodsprofile", "zh-HK", "危险品参数文件_hk", "危险品参数文件（字典 logistics_dangerous_goods_profile；DictValue=参数文件编码）"),

            // entity.generalmaterial.highlyviscous
            new CultureLineSeedItem("entity.generalmaterial.highlyviscous", "en-US", "高粘度_us", "高粘度"),
            // entity.generalmaterial.highlyviscous
            new CultureLineSeedItem("entity.generalmaterial.highlyviscous", "ja-JP", "高粘度_jp", "高粘度"),
            // entity.generalmaterial.highlyviscous
            new CultureLineSeedItem("entity.generalmaterial.highlyviscous", "zh-CN", "高粘度", "高粘度"),
            // entity.generalmaterial.highlyviscous
            new CultureLineSeedItem("entity.generalmaterial.highlyviscous", "zh-HK", "高粘度_hk", "高粘度"),

            // entity.generalmaterial.inbulkliquid
            new CultureLineSeedItem("entity.generalmaterial.inbulkliquid", "en-US", "散装/液体_us", "散装/液体"),
            // entity.generalmaterial.inbulkliquid
            new CultureLineSeedItem("entity.generalmaterial.inbulkliquid", "ja-JP", "散装/液体_jp", "散装/液体"),
            // entity.generalmaterial.inbulkliquid
            new CultureLineSeedItem("entity.generalmaterial.inbulkliquid", "zh-CN", "散装/液体", "散装/液体"),
            // entity.generalmaterial.inbulkliquid
            new CultureLineSeedItem("entity.generalmaterial.inbulkliquid", "zh-HK", "散装/液体_hk", "散装/液体"),

            // entity.generalmaterial.serialnumberexplicitness
            new CultureLineSeedItem("entity.generalmaterial.serialnumberexplicitness", "en-US", "序列号明确级别_us", "序列号明确级别（字典 logistics_serial_number_explicitness；DictValue=级别编码）"),
            // entity.generalmaterial.serialnumberexplicitness
            new CultureLineSeedItem("entity.generalmaterial.serialnumberexplicitness", "ja-JP", "序列号明确级别_jp", "序列号明确级别（字典 logistics_serial_number_explicitness；DictValue=级别编码）"),
            // entity.generalmaterial.serialnumberexplicitness
            new CultureLineSeedItem("entity.generalmaterial.serialnumberexplicitness", "zh-CN", "序列号明确级别", "序列号明确级别（字典 logistics_serial_number_explicitness；DictValue=级别编码）"),
            // entity.generalmaterial.serialnumberexplicitness
            new CultureLineSeedItem("entity.generalmaterial.serialnumberexplicitness", "zh-HK", "序列号明确级别_hk", "序列号明确级别（字典 logistics_serial_number_explicitness；DictValue=级别编码）"),

            // entity.generalmaterial.closedpackaging
            new CultureLineSeedItem("entity.generalmaterial.closedpackaging", "en-US", "封闭包装_us", "封闭包装"),
            // entity.generalmaterial.closedpackaging
            new CultureLineSeedItem("entity.generalmaterial.closedpackaging", "ja-JP", "封闭包装_jp", "封闭包装"),
            // entity.generalmaterial.closedpackaging
            new CultureLineSeedItem("entity.generalmaterial.closedpackaging", "zh-CN", "封闭包装", "封闭包装"),
            // entity.generalmaterial.closedpackaging
            new CultureLineSeedItem("entity.generalmaterial.closedpackaging", "zh-HK", "封闭包装_hk", "封闭包装"),

            // entity.generalmaterial.approvedbatchrecordrequired
            new CultureLineSeedItem("entity.generalmaterial.approvedbatchrecordrequired", "en-US", "需批准批次记录_us", "需批准批次记录"),
            // entity.generalmaterial.approvedbatchrecordrequired
            new CultureLineSeedItem("entity.generalmaterial.approvedbatchrecordrequired", "ja-JP", "需批准批次记录_jp", "需批准批次记录"),
            // entity.generalmaterial.approvedbatchrecordrequired
            new CultureLineSeedItem("entity.generalmaterial.approvedbatchrecordrequired", "zh-CN", "需批准批次记录", "需批准批次记录"),
            // entity.generalmaterial.approvedbatchrecordrequired
            new CultureLineSeedItem("entity.generalmaterial.approvedbatchrecordrequired", "zh-HK", "需批准批次记录_hk", "需批准批次记录"),

            // entity.generalmaterial.effectivityparameteroverride
            new CultureLineSeedItem("entity.generalmaterial.effectivityparameteroverride", "en-US", "有效性参数覆盖_us", "有效性参数覆盖"),
            // entity.generalmaterial.effectivityparameteroverride
            new CultureLineSeedItem("entity.generalmaterial.effectivityparameteroverride", "ja-JP", "有效性参数覆盖_jp", "有效性参数覆盖"),
            // entity.generalmaterial.effectivityparameteroverride
            new CultureLineSeedItem("entity.generalmaterial.effectivityparameteroverride", "zh-CN", "有效性参数覆盖", "有效性参数覆盖"),
            // entity.generalmaterial.effectivityparameteroverride
            new CultureLineSeedItem("entity.generalmaterial.effectivityparameteroverride", "zh-HK", "有效性参数覆盖_hk", "有效性参数覆盖"),

            // entity.generalmaterial.materialcompletionlevel
            new CultureLineSeedItem("entity.generalmaterial.materialcompletionlevel", "en-US", "物料完成级别_us", "物料完成级别（字典 logistics_material_completion_level；DictValue=完成级别编码）"),
            // entity.generalmaterial.materialcompletionlevel
            new CultureLineSeedItem("entity.generalmaterial.materialcompletionlevel", "ja-JP", "物料完成级别_jp", "物料完成级别（字典 logistics_material_completion_level；DictValue=完成级别编码）"),
            // entity.generalmaterial.materialcompletionlevel
            new CultureLineSeedItem("entity.generalmaterial.materialcompletionlevel", "zh-CN", "物料完成级别", "物料完成级别（字典 logistics_material_completion_level；DictValue=完成级别编码）"),
            // entity.generalmaterial.materialcompletionlevel
            new CultureLineSeedItem("entity.generalmaterial.materialcompletionlevel", "zh-HK", "物料完成级别_hk", "物料完成级别（字典 logistics_material_completion_level；DictValue=完成级别编码）"),

            // entity.generalmaterial.shelflifeperiodindicator
            new CultureLineSeedItem("entity.generalmaterial.shelflifeperiodindicator", "en-US", "货架寿命期间标识_us", "货架寿命期间标识（字典 logistics_shelf_life_period_indicator；DictValue=期间标识）"),
            // entity.generalmaterial.shelflifeperiodindicator
            new CultureLineSeedItem("entity.generalmaterial.shelflifeperiodindicator", "ja-JP", "货架寿命期间标识_jp", "货架寿命期间标识（字典 logistics_shelf_life_period_indicator；DictValue=期间标识）"),
            // entity.generalmaterial.shelflifeperiodindicator
            new CultureLineSeedItem("entity.generalmaterial.shelflifeperiodindicator", "zh-CN", "货架寿命期间标识", "货架寿命期间标识（字典 logistics_shelf_life_period_indicator；DictValue=期间标识）"),
            // entity.generalmaterial.shelflifeperiodindicator
            new CultureLineSeedItem("entity.generalmaterial.shelflifeperiodindicator", "zh-HK", "货架寿命期间标识_hk", "货架寿命期间标识（字典 logistics_shelf_life_period_indicator；DictValue=期间标识）"),

            // entity.generalmaterial.shelfliferoundingrule
            new CultureLineSeedItem("entity.generalmaterial.shelfliferoundingrule", "en-US", "货架寿命舍入规则_us", "货架寿命舍入规则（字典 logistics_shelf_life_rounding_rule；DictValue=舍入规则）"),
            // entity.generalmaterial.shelfliferoundingrule
            new CultureLineSeedItem("entity.generalmaterial.shelfliferoundingrule", "ja-JP", "货架寿命舍入规则_jp", "货架寿命舍入规则（字典 logistics_shelf_life_rounding_rule；DictValue=舍入规则）"),
            // entity.generalmaterial.shelfliferoundingrule
            new CultureLineSeedItem("entity.generalmaterial.shelfliferoundingrule", "zh-CN", "货架寿命舍入规则", "货架寿命舍入规则（字典 logistics_shelf_life_rounding_rule；DictValue=舍入规则）"),
            // entity.generalmaterial.shelfliferoundingrule
            new CultureLineSeedItem("entity.generalmaterial.shelfliferoundingrule", "zh-HK", "货架寿命舍入规则_hk", "货架寿命舍入规则（字典 logistics_shelf_life_rounding_rule；DictValue=舍入规则）"),

            // entity.generalmaterial.productcompositiononpackaging
            new CultureLineSeedItem("entity.generalmaterial.productcompositiononpackaging", "en-US", "包装打印产品成分_us", "包装打印产品成分"),
            // entity.generalmaterial.productcompositiononpackaging
            new CultureLineSeedItem("entity.generalmaterial.productcompositiononpackaging", "ja-JP", "包装打印产品成分_jp", "包装打印产品成分"),
            // entity.generalmaterial.productcompositiononpackaging
            new CultureLineSeedItem("entity.generalmaterial.productcompositiononpackaging", "zh-CN", "包装打印产品成分", "包装打印产品成分"),
            // entity.generalmaterial.productcompositiononpackaging
            new CultureLineSeedItem("entity.generalmaterial.productcompositiononpackaging", "zh-HK", "包装打印产品成分_hk", "包装打印产品成分"),

            // entity.generalmaterial.generalitemcategorygroup
            new CultureLineSeedItem("entity.generalmaterial.generalitemcategorygroup", "en-US", "通用项目类别组_us", "通用项目类别组（字典 logistics_general_item_category_group；DictValue=项目类别组编码）"),
            // entity.generalmaterial.generalitemcategorygroup
            new CultureLineSeedItem("entity.generalmaterial.generalitemcategorygroup", "ja-JP", "通用项目类别组_jp", "通用项目类别组（字典 logistics_general_item_category_group；DictValue=项目类别组编码）"),
            // entity.generalmaterial.generalitemcategorygroup
            new CultureLineSeedItem("entity.generalmaterial.generalitemcategorygroup", "zh-CN", "通用项目类别组", "通用项目类别组（字典 logistics_general_item_category_group；DictValue=项目类别组编码）"),
            // entity.generalmaterial.generalitemcategorygroup
            new CultureLineSeedItem("entity.generalmaterial.generalitemcategorygroup", "zh-HK", "通用项目类别组_hk", "通用项目类别组（字典 logistics_general_item_category_group；DictValue=项目类别组编码）"),

            // entity.generalmaterial.logisticalvariants
            new CultureLineSeedItem("entity.generalmaterial.logisticalvariants", "en-US", "后勤变式通用物料_us", "后勤变式通用物料"),
            // entity.generalmaterial.logisticalvariants
            new CultureLineSeedItem("entity.generalmaterial.logisticalvariants", "ja-JP", "后勤变式通用物料_jp", "后勤变式通用物料"),
            // entity.generalmaterial.logisticalvariants
            new CultureLineSeedItem("entity.generalmaterial.logisticalvariants", "zh-CN", "后勤变式通用物料", "后勤变式通用物料"),
            // entity.generalmaterial.logisticalvariants
            new CultureLineSeedItem("entity.generalmaterial.logisticalvariants", "zh-HK", "后勤变式通用物料_hk", "后勤变式通用物料"),

            // entity.generalmaterial.materiallocked
            new CultureLineSeedItem("entity.generalmaterial.materiallocked", "en-US", "物料锁定_us", "物料锁定"),
            // entity.generalmaterial.materiallocked
            new CultureLineSeedItem("entity.generalmaterial.materiallocked", "ja-JP", "物料锁定_jp", "物料锁定"),
            // entity.generalmaterial.materiallocked
            new CultureLineSeedItem("entity.generalmaterial.materiallocked", "zh-CN", "物料锁定", "物料锁定"),
            // entity.generalmaterial.materiallocked
            new CultureLineSeedItem("entity.generalmaterial.materiallocked", "zh-HK", "物料锁定_hk", "物料锁定"),

            // entity.generalmaterial.configurationmanagementrelevant
            new CultureLineSeedItem("entity.generalmaterial.configurationmanagementrelevant", "en-US", "配置管理相关_us", "配置管理相关"),
            // entity.generalmaterial.configurationmanagementrelevant
            new CultureLineSeedItem("entity.generalmaterial.configurationmanagementrelevant", "ja-JP", "配置管理相关_jp", "配置管理相关"),
            // entity.generalmaterial.configurationmanagementrelevant
            new CultureLineSeedItem("entity.generalmaterial.configurationmanagementrelevant", "zh-CN", "配置管理相关", "配置管理相关"),
            // entity.generalmaterial.configurationmanagementrelevant
            new CultureLineSeedItem("entity.generalmaterial.configurationmanagementrelevant", "zh-HK", "配置管理相关_hk", "配置管理相关"),

            // entity.generalmaterial.assortmentlisttype
            new CultureLineSeedItem("entity.generalmaterial.assortmentlisttype", "en-US", "品种清单类型_us", "品种清单类型"),
            // entity.generalmaterial.assortmentlisttype
            new CultureLineSeedItem("entity.generalmaterial.assortmentlisttype", "ja-JP", "品种清单类型_jp", "品种清单类型"),
            // entity.generalmaterial.assortmentlisttype
            new CultureLineSeedItem("entity.generalmaterial.assortmentlisttype", "zh-CN", "品种清单类型", "品种清单类型"),
            // entity.generalmaterial.assortmentlisttype
            new CultureLineSeedItem("entity.generalmaterial.assortmentlisttype", "zh-HK", "品种清单类型_hk", "品种清单类型"),

            // entity.generalmaterial.expirationdatetype
            new CultureLineSeedItem("entity.generalmaterial.expirationdatetype", "en-US", "到期日期类型_us", "到期日期类型"),
            // entity.generalmaterial.expirationdatetype
            new CultureLineSeedItem("entity.generalmaterial.expirationdatetype", "ja-JP", "到期日期类型_jp", "到期日期类型"),
            // entity.generalmaterial.expirationdatetype
            new CultureLineSeedItem("entity.generalmaterial.expirationdatetype", "zh-CN", "到期日期类型", "到期日期类型"),
            // entity.generalmaterial.expirationdatetype
            new CultureLineSeedItem("entity.generalmaterial.expirationdatetype", "zh-HK", "到期日期类型_hk", "到期日期类型"),

            // entity.generalmaterial.gtinvariant
            new CultureLineSeedItem("entity.generalmaterial.gtinvariant", "en-US", "GTIN变式_us", "GTIN变式"),
            // entity.generalmaterial.gtinvariant
            new CultureLineSeedItem("entity.generalmaterial.gtinvariant", "ja-JP", "GTIN变式_jp", "GTIN变式"),
            // entity.generalmaterial.gtinvariant
            new CultureLineSeedItem("entity.generalmaterial.gtinvariant", "zh-CN", "GTIN变式", "GTIN变式"),
            // entity.generalmaterial.gtinvariant
            new CultureLineSeedItem("entity.generalmaterial.gtinvariant", "zh-HK", "GTIN变式_hk", "GTIN变式"),

            // entity.generalmaterial.genericmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.genericmaterialnumber", "en-US", "通用物料号_us", "通用物料号"),
            // entity.generalmaterial.genericmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.genericmaterialnumber", "ja-JP", "通用物料号_jp", "通用物料号"),
            // entity.generalmaterial.genericmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.genericmaterialnumber", "zh-CN", "通用物料号", "通用物料号"),
            // entity.generalmaterial.genericmaterialnumber
            new CultureLineSeedItem("entity.generalmaterial.genericmaterialnumber", "zh-HK", "通用物料号_hk", "通用物料号"),

            // entity.generalmaterial.samepackingreferencematerial
            new CultureLineSeedItem("entity.generalmaterial.samepackingreferencematerial", "en-US", "相同包装参考物料_us", "相同包装参考物料"),
            // entity.generalmaterial.samepackingreferencematerial
            new CultureLineSeedItem("entity.generalmaterial.samepackingreferencematerial", "ja-JP", "相同包装参考物料_jp", "相同包装参考物料"),
            // entity.generalmaterial.samepackingreferencematerial
            new CultureLineSeedItem("entity.generalmaterial.samepackingreferencematerial", "zh-CN", "相同包装参考物料", "相同包装参考物料"),
            // entity.generalmaterial.samepackingreferencematerial
            new CultureLineSeedItem("entity.generalmaterial.samepackingreferencematerial", "zh-HK", "相同包装参考物料_hk", "相同包装参考物料"),

            // entity.generalmaterial.globaldatasyncrelevant
            new CultureLineSeedItem("entity.generalmaterial.globaldatasyncrelevant", "en-US", "全球数据同步相关_us", "全球数据同步相关"),
            // entity.generalmaterial.globaldatasyncrelevant
            new CultureLineSeedItem("entity.generalmaterial.globaldatasyncrelevant", "ja-JP", "全球数据同步相关_jp", "全球数据同步相关"),
            // entity.generalmaterial.globaldatasyncrelevant
            new CultureLineSeedItem("entity.generalmaterial.globaldatasyncrelevant", "zh-CN", "全球数据同步相关", "全球数据同步相关"),
            // entity.generalmaterial.globaldatasyncrelevant
            new CultureLineSeedItem("entity.generalmaterial.globaldatasyncrelevant", "zh-HK", "全球数据同步相关_hk", "全球数据同步相关"),

            // entity.generalmaterial.acceptanceatorigin
            new CultureLineSeedItem("entity.generalmaterial.acceptanceatorigin", "en-US", "原产地验收_us", "原产地验收"),
            // entity.generalmaterial.acceptanceatorigin
            new CultureLineSeedItem("entity.generalmaterial.acceptanceatorigin", "ja-JP", "原产地验收_jp", "原产地验收"),
            // entity.generalmaterial.acceptanceatorigin
            new CultureLineSeedItem("entity.generalmaterial.acceptanceatorigin", "zh-CN", "原产地验收", "原产地验收"),
            // entity.generalmaterial.acceptanceatorigin
            new CultureLineSeedItem("entity.generalmaterial.acceptanceatorigin", "zh-HK", "原产地验收_hk", "原产地验收"),

            // entity.generalmaterial.standardhutype
            new CultureLineSeedItem("entity.generalmaterial.standardhutype", "en-US", "标准HU类型_us", "标准HU类型（字典 logistics_standard_hu_type；DictValue=HU类型编码）"),
            // entity.generalmaterial.standardhutype
            new CultureLineSeedItem("entity.generalmaterial.standardhutype", "ja-JP", "标准HU类型_jp", "标准HU类型（字典 logistics_standard_hu_type；DictValue=HU类型编码）"),
            // entity.generalmaterial.standardhutype
            new CultureLineSeedItem("entity.generalmaterial.standardhutype", "zh-CN", "标准HU类型", "标准HU类型（字典 logistics_standard_hu_type；DictValue=HU类型编码）"),
            // entity.generalmaterial.standardhutype
            new CultureLineSeedItem("entity.generalmaterial.standardhutype", "zh-HK", "标准HU类型_hk", "标准HU类型（字典 logistics_standard_hu_type；DictValue=HU类型编码）"),

            // entity.generalmaterial.pilferable
            new CultureLineSeedItem("entity.generalmaterial.pilferable", "en-US", "易被盗_us", "易被盗"),
            // entity.generalmaterial.pilferable
            new CultureLineSeedItem("entity.generalmaterial.pilferable", "ja-JP", "易被盗_jp", "易被盗"),
            // entity.generalmaterial.pilferable
            new CultureLineSeedItem("entity.generalmaterial.pilferable", "zh-CN", "易被盗", "易被盗"),
            // entity.generalmaterial.pilferable
            new CultureLineSeedItem("entity.generalmaterial.pilferable", "zh-HK", "易被盗_hk", "易被盗"),

            // entity.generalmaterial.warehousestoragecondition
            new CultureLineSeedItem("entity.generalmaterial.warehousestoragecondition", "en-US", "仓储存储条件_us", "仓储存储条件（字典 logistics_warehouse_storage_condition；DictValue=存储条件编码）"),
            // entity.generalmaterial.warehousestoragecondition
            new CultureLineSeedItem("entity.generalmaterial.warehousestoragecondition", "ja-JP", "仓储存储条件_jp", "仓储存储条件（字典 logistics_warehouse_storage_condition；DictValue=存储条件编码）"),
            // entity.generalmaterial.warehousestoragecondition
            new CultureLineSeedItem("entity.generalmaterial.warehousestoragecondition", "zh-CN", "仓储存储条件", "仓储存储条件（字典 logistics_warehouse_storage_condition；DictValue=存储条件编码）"),
            // entity.generalmaterial.warehousestoragecondition
            new CultureLineSeedItem("entity.generalmaterial.warehousestoragecondition", "zh-HK", "仓储存储条件_hk", "仓储存储条件（字典 logistics_warehouse_storage_condition；DictValue=存储条件编码）"),

            // entity.generalmaterial.warehousematerialgroup
            new CultureLineSeedItem("entity.generalmaterial.warehousematerialgroup", "en-US", "仓储物料组_us", "仓储物料组（字典 logistics_warehouse_material_group；DictValue=仓储物料组编码）"),
            // entity.generalmaterial.warehousematerialgroup
            new CultureLineSeedItem("entity.generalmaterial.warehousematerialgroup", "ja-JP", "仓储物料组_jp", "仓储物料组（字典 logistics_warehouse_material_group；DictValue=仓储物料组编码）"),
            // entity.generalmaterial.warehousematerialgroup
            new CultureLineSeedItem("entity.generalmaterial.warehousematerialgroup", "zh-CN", "仓储物料组", "仓储物料组（字典 logistics_warehouse_material_group；DictValue=仓储物料组编码）"),
            // entity.generalmaterial.warehousematerialgroup
            new CultureLineSeedItem("entity.generalmaterial.warehousematerialgroup", "zh-HK", "仓储物料组_hk", "仓储物料组（字典 logistics_warehouse_material_group；DictValue=仓储物料组编码）"),

            // entity.generalmaterial.handlingindicator
            new CultureLineSeedItem("entity.generalmaterial.handlingindicator", "en-US", "处理标识_us", "处理标识（字典 logistics_handling_indicator；DictValue=处理标识编码）"),
            // entity.generalmaterial.handlingindicator
            new CultureLineSeedItem("entity.generalmaterial.handlingindicator", "ja-JP", "处理标识_jp", "处理标识（字典 logistics_handling_indicator；DictValue=处理标识编码）"),
            // entity.generalmaterial.handlingindicator
            new CultureLineSeedItem("entity.generalmaterial.handlingindicator", "zh-CN", "处理标识", "处理标识（字典 logistics_handling_indicator；DictValue=处理标识编码）"),
            // entity.generalmaterial.handlingindicator
            new CultureLineSeedItem("entity.generalmaterial.handlingindicator", "zh-HK", "处理标识_hk", "处理标识（字典 logistics_handling_indicator；DictValue=处理标识编码）"),

            // entity.generalmaterial.hazardoussubstancesrelevant
            new CultureLineSeedItem("entity.generalmaterial.hazardoussubstancesrelevant", "en-US", "危险物质相关_us", "危险物质相关"),
            // entity.generalmaterial.hazardoussubstancesrelevant
            new CultureLineSeedItem("entity.generalmaterial.hazardoussubstancesrelevant", "ja-JP", "危险物质相关_jp", "危险物质相关"),
            // entity.generalmaterial.hazardoussubstancesrelevant
            new CultureLineSeedItem("entity.generalmaterial.hazardoussubstancesrelevant", "zh-CN", "危险物质相关", "危险物质相关"),
            // entity.generalmaterial.hazardoussubstancesrelevant
            new CultureLineSeedItem("entity.generalmaterial.hazardoussubstancesrelevant", "zh-HK", "危险物质相关_hk", "危险物质相关"),

            // entity.generalmaterial.handlingunittype
            new CultureLineSeedItem("entity.generalmaterial.handlingunittype", "en-US", "处理单元类型_us", "处理单元类型（字典 logistics_handling_unit_type；DictValue=HU类型编码）"),
            // entity.generalmaterial.handlingunittype
            new CultureLineSeedItem("entity.generalmaterial.handlingunittype", "ja-JP", "处理单元类型_jp", "处理单元类型（字典 logistics_handling_unit_type；DictValue=HU类型编码）"),
            // entity.generalmaterial.handlingunittype
            new CultureLineSeedItem("entity.generalmaterial.handlingunittype", "zh-CN", "处理单元类型", "处理单元类型（字典 logistics_handling_unit_type；DictValue=HU类型编码）"),
            // entity.generalmaterial.handlingunittype
            new CultureLineSeedItem("entity.generalmaterial.handlingunittype", "zh-HK", "处理单元类型_hk", "处理单元类型（字典 logistics_handling_unit_type；DictValue=HU类型编码）"),

            // entity.generalmaterial.variabletareweight
            new CultureLineSeedItem("entity.generalmaterial.variabletareweight", "en-US", "可变皮重_us", "可变皮重"),
            // entity.generalmaterial.variabletareweight
            new CultureLineSeedItem("entity.generalmaterial.variabletareweight", "ja-JP", "可变皮重_jp", "可变皮重"),
            // entity.generalmaterial.variabletareweight
            new CultureLineSeedItem("entity.generalmaterial.variabletareweight", "zh-CN", "可变皮重", "可变皮重"),
            // entity.generalmaterial.variabletareweight
            new CultureLineSeedItem("entity.generalmaterial.variabletareweight", "zh-HK", "可变皮重_hk", "可变皮重"),

            // entity.generalmaterial.maximumallowedcapacity
            new CultureLineSeedItem("entity.generalmaterial.maximumallowedcapacity", "en-US", "最大允许容量_us", "最大允许容量"),
            // entity.generalmaterial.maximumallowedcapacity
            new CultureLineSeedItem("entity.generalmaterial.maximumallowedcapacity", "ja-JP", "最大允许容量_jp", "最大允许容量"),
            // entity.generalmaterial.maximumallowedcapacity
            new CultureLineSeedItem("entity.generalmaterial.maximumallowedcapacity", "zh-CN", "最大允许容量", "最大允许容量"),
            // entity.generalmaterial.maximumallowedcapacity
            new CultureLineSeedItem("entity.generalmaterial.maximumallowedcapacity", "zh-HK", "最大允许容量_hk", "最大允许容量"),

            // entity.generalmaterial.overcapacitytolerance
            new CultureLineSeedItem("entity.generalmaterial.overcapacitytolerance", "en-US", "超容量容差_us", "超容量容差"),
            // entity.generalmaterial.overcapacitytolerance
            new CultureLineSeedItem("entity.generalmaterial.overcapacitytolerance", "ja-JP", "超容量容差_jp", "超容量容差"),
            // entity.generalmaterial.overcapacitytolerance
            new CultureLineSeedItem("entity.generalmaterial.overcapacitytolerance", "zh-CN", "超容量容差", "超容量容差"),
            // entity.generalmaterial.overcapacitytolerance
            new CultureLineSeedItem("entity.generalmaterial.overcapacitytolerance", "zh-HK", "超容量容差_hk", "超容量容差"),

            // entity.generalmaterial.maximumpackinglength
            new CultureLineSeedItem("entity.generalmaterial.maximumpackinglength", "en-US", "最大包装长度_us", "最大包装长度"),
            // entity.generalmaterial.maximumpackinglength
            new CultureLineSeedItem("entity.generalmaterial.maximumpackinglength", "ja-JP", "最大包装长度_jp", "最大包装长度"),
            // entity.generalmaterial.maximumpackinglength
            new CultureLineSeedItem("entity.generalmaterial.maximumpackinglength", "zh-CN", "最大包装长度", "最大包装长度"),
            // entity.generalmaterial.maximumpackinglength
            new CultureLineSeedItem("entity.generalmaterial.maximumpackinglength", "zh-HK", "最大包装长度_hk", "最大包装长度"),

            // entity.generalmaterial.maximumpackingwidth
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingwidth", "en-US", "最大包装宽度_us", "最大包装宽度"),
            // entity.generalmaterial.maximumpackingwidth
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingwidth", "ja-JP", "最大包装宽度_jp", "最大包装宽度"),
            // entity.generalmaterial.maximumpackingwidth
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingwidth", "zh-CN", "最大包装宽度", "最大包装宽度"),
            // entity.generalmaterial.maximumpackingwidth
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingwidth", "zh-HK", "最大包装宽度_hk", "最大包装宽度"),

            // entity.generalmaterial.maximumpackingheight
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingheight", "en-US", "最大包装高度_us", "最大包装高度"),
            // entity.generalmaterial.maximumpackingheight
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingheight", "ja-JP", "最大包装高度_jp", "最大包装高度"),
            // entity.generalmaterial.maximumpackingheight
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingheight", "zh-CN", "最大包装高度", "最大包装高度"),
            // entity.generalmaterial.maximumpackingheight
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingheight", "zh-HK", "最大包装高度_hk", "最大包装高度"),

            // entity.generalmaterial.maximumpackingdimensionunit
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingdimensionunit", "en-US", "最大包装尺寸单位_us", "最大包装尺寸单位（字典 logistics_materials_unit_of_measure_code；DictValue=M/CM/MM 等）"),
            // entity.generalmaterial.maximumpackingdimensionunit
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingdimensionunit", "ja-JP", "最大包装尺寸单位_jp", "最大包装尺寸单位（字典 logistics_materials_unit_of_measure_code；DictValue=M/CM/MM 等）"),
            // entity.generalmaterial.maximumpackingdimensionunit
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingdimensionunit", "zh-CN", "最大包装尺寸单位", "最大包装尺寸单位（字典 logistics_materials_unit_of_measure_code；DictValue=M/CM/MM 等）"),
            // entity.generalmaterial.maximumpackingdimensionunit
            new CultureLineSeedItem("entity.generalmaterial.maximumpackingdimensionunit", "zh-HK", "最大包装尺寸单位_hk", "最大包装尺寸单位（字典 logistics_materials_unit_of_measure_code；DictValue=M/CM/MM 等）"),

            // entity.generalmaterial.countryoforigin
            new CultureLineSeedItem("entity.generalmaterial.countryoforigin", "en-US", "原产国_us", "原产国（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.generalmaterial.countryoforigin
            new CultureLineSeedItem("entity.generalmaterial.countryoforigin", "ja-JP", "原产国_jp", "原产国（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.generalmaterial.countryoforigin
            new CultureLineSeedItem("entity.generalmaterial.countryoforigin", "zh-CN", "原产国", "原产国（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.generalmaterial.countryoforigin
            new CultureLineSeedItem("entity.generalmaterial.countryoforigin", "zh-HK", "原产国_hk", "原产国（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.generalmaterial.materialfreightgroup
            new CultureLineSeedItem("entity.generalmaterial.materialfreightgroup", "en-US", "物料运费组_us", "物料运费组（字典 logistics_material_freight_group；DictValue=运费组编码）"),
            // entity.generalmaterial.materialfreightgroup
            new CultureLineSeedItem("entity.generalmaterial.materialfreightgroup", "ja-JP", "物料运费组_jp", "物料运费组（字典 logistics_material_freight_group；DictValue=运费组编码）"),
            // entity.generalmaterial.materialfreightgroup
            new CultureLineSeedItem("entity.generalmaterial.materialfreightgroup", "zh-CN", "物料运费组", "物料运费组（字典 logistics_material_freight_group；DictValue=运费组编码）"),
            // entity.generalmaterial.materialfreightgroup
            new CultureLineSeedItem("entity.generalmaterial.materialfreightgroup", "zh-HK", "物料运费组_hk", "物料运费组（字典 logistics_material_freight_group；DictValue=运费组编码）"),

            // entity.generalmaterial.quarantineperiod
            new CultureLineSeedItem("entity.generalmaterial.quarantineperiod", "en-US", "隔离期_us", "隔离期"),
            // entity.generalmaterial.quarantineperiod
            new CultureLineSeedItem("entity.generalmaterial.quarantineperiod", "ja-JP", "隔离期_jp", "隔离期"),
            // entity.generalmaterial.quarantineperiod
            new CultureLineSeedItem("entity.generalmaterial.quarantineperiod", "zh-CN", "隔离期", "隔离期"),
            // entity.generalmaterial.quarantineperiod
            new CultureLineSeedItem("entity.generalmaterial.quarantineperiod", "zh-HK", "隔离期_hk", "隔离期"),

            // entity.generalmaterial.quarantineperiodunit
            new CultureLineSeedItem("entity.generalmaterial.quarantineperiodunit", "en-US", "隔离期单位_us", "隔离期单位（字典 logistics_materials_unit_of_measure_code；DictValue=计量单位代码）"),
            // entity.generalmaterial.quarantineperiodunit
            new CultureLineSeedItem("entity.generalmaterial.quarantineperiodunit", "ja-JP", "隔离期单位_jp", "隔离期单位（字典 logistics_materials_unit_of_measure_code；DictValue=计量单位代码）"),
            // entity.generalmaterial.quarantineperiodunit
            new CultureLineSeedItem("entity.generalmaterial.quarantineperiodunit", "zh-CN", "隔离期单位", "隔离期单位（字典 logistics_materials_unit_of_measure_code；DictValue=计量单位代码）"),
            // entity.generalmaterial.quarantineperiodunit
            new CultureLineSeedItem("entity.generalmaterial.quarantineperiodunit", "zh-HK", "隔离期单位_hk", "隔离期单位（字典 logistics_materials_unit_of_measure_code；DictValue=计量单位代码）"),

            // entity.generalmaterial.qualityinspectiongroup
            new CultureLineSeedItem("entity.generalmaterial.qualityinspectiongroup", "en-US", "质检组_us", "质检组（字典 logistics_quality_inspection_group；DictValue=质检组编码）"),
            // entity.generalmaterial.qualityinspectiongroup
            new CultureLineSeedItem("entity.generalmaterial.qualityinspectiongroup", "ja-JP", "质检组_jp", "质检组（字典 logistics_quality_inspection_group；DictValue=质检组编码）"),
            // entity.generalmaterial.qualityinspectiongroup
            new CultureLineSeedItem("entity.generalmaterial.qualityinspectiongroup", "zh-CN", "质检组", "质检组（字典 logistics_quality_inspection_group；DictValue=质检组编码）"),
            // entity.generalmaterial.qualityinspectiongroup
            new CultureLineSeedItem("entity.generalmaterial.qualityinspectiongroup", "zh-HK", "质检组_hk", "质检组（字典 logistics_quality_inspection_group；DictValue=质检组编码）"),

            // entity.generalmaterial.serialnumberprofile
            new CultureLineSeedItem("entity.generalmaterial.serialnumberprofile", "en-US", "序列号参数文件_us", "序列号参数文件（字典 logistics_serial_number_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.serialnumberprofile
            new CultureLineSeedItem("entity.generalmaterial.serialnumberprofile", "ja-JP", "序列号参数文件_jp", "序列号参数文件（字典 logistics_serial_number_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.serialnumberprofile
            new CultureLineSeedItem("entity.generalmaterial.serialnumberprofile", "zh-CN", "序列号参数文件", "序列号参数文件（字典 logistics_serial_number_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.serialnumberprofile
            new CultureLineSeedItem("entity.generalmaterial.serialnumberprofile", "zh-HK", "序列号参数文件_hk", "序列号参数文件（字典 logistics_serial_number_profile；DictValue=参数文件编码）"),

            // entity.generalmaterial.formname
            new CultureLineSeedItem("entity.generalmaterial.formname", "en-US", "表单名称_us", "表单名称（字典 logistics_form_name；DictValue=表单名称编码）"),
            // entity.generalmaterial.formname
            new CultureLineSeedItem("entity.generalmaterial.formname", "ja-JP", "表单名称_jp", "表单名称（字典 logistics_form_name；DictValue=表单名称编码）"),
            // entity.generalmaterial.formname
            new CultureLineSeedItem("entity.generalmaterial.formname", "zh-CN", "表单名称", "表单名称（字典 logistics_form_name；DictValue=表单名称编码）"),
            // entity.generalmaterial.formname
            new CultureLineSeedItem("entity.generalmaterial.formname", "zh-HK", "表单名称_hk", "表单名称（字典 logistics_form_name；DictValue=表单名称编码）"),

            // entity.generalmaterial.logisticsunitofmeasure
            new CultureLineSeedItem("entity.generalmaterial.logisticsunitofmeasure", "en-US", "后勤计量单位_us", "后勤计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),
            // entity.generalmaterial.logisticsunitofmeasure
            new CultureLineSeedItem("entity.generalmaterial.logisticsunitofmeasure", "ja-JP", "后勤计量单位_jp", "后勤计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),
            // entity.generalmaterial.logisticsunitofmeasure
            new CultureLineSeedItem("entity.generalmaterial.logisticsunitofmeasure", "zh-CN", "后勤计量单位", "后勤计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),
            // entity.generalmaterial.logisticsunitofmeasure
            new CultureLineSeedItem("entity.generalmaterial.logisticsunitofmeasure", "zh-HK", "后勤计量单位_hk", "后勤计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等）"),

            // entity.generalmaterial.catchweightmaterial
            new CultureLineSeedItem("entity.generalmaterial.catchweightmaterial", "en-US", "捕捞重量物料_us", "捕捞重量物料"),
            // entity.generalmaterial.catchweightmaterial
            new CultureLineSeedItem("entity.generalmaterial.catchweightmaterial", "ja-JP", "捕捞重量物料_jp", "捕捞重量物料"),
            // entity.generalmaterial.catchweightmaterial
            new CultureLineSeedItem("entity.generalmaterial.catchweightmaterial", "zh-CN", "捕捞重量物料", "捕捞重量物料"),
            // entity.generalmaterial.catchweightmaterial
            new CultureLineSeedItem("entity.generalmaterial.catchweightmaterial", "zh-HK", "捕捞重量物料_hk", "捕捞重量物料"),

            // entity.generalmaterial.catchweightprofile
            new CultureLineSeedItem("entity.generalmaterial.catchweightprofile", "en-US", "捕捞重量参数文件_us", "捕捞重量参数文件（字典 logistics_catch_weight_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.catchweightprofile
            new CultureLineSeedItem("entity.generalmaterial.catchweightprofile", "ja-JP", "捕捞重量参数文件_jp", "捕捞重量参数文件（字典 logistics_catch_weight_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.catchweightprofile
            new CultureLineSeedItem("entity.generalmaterial.catchweightprofile", "zh-CN", "捕捞重量参数文件", "捕捞重量参数文件（字典 logistics_catch_weight_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.catchweightprofile
            new CultureLineSeedItem("entity.generalmaterial.catchweightprofile", "zh-HK", "捕捞重量参数文件_hk", "捕捞重量参数文件（字典 logistics_catch_weight_profile；DictValue=参数文件编码）"),

            // entity.generalmaterial.catchweighttolerancegroup
            new CultureLineSeedItem("entity.generalmaterial.catchweighttolerancegroup", "en-US", "捕捞重量容差组_us", "捕捞重量容差组（字典 logistics_catch_weight_tolerance_group；DictValue=容差组编码）"),
            // entity.generalmaterial.catchweighttolerancegroup
            new CultureLineSeedItem("entity.generalmaterial.catchweighttolerancegroup", "ja-JP", "捕捞重量容差组_jp", "捕捞重量容差组（字典 logistics_catch_weight_tolerance_group；DictValue=容差组编码）"),
            // entity.generalmaterial.catchweighttolerancegroup
            new CultureLineSeedItem("entity.generalmaterial.catchweighttolerancegroup", "zh-CN", "捕捞重量容差组", "捕捞重量容差组（字典 logistics_catch_weight_tolerance_group；DictValue=容差组编码）"),
            // entity.generalmaterial.catchweighttolerancegroup
            new CultureLineSeedItem("entity.generalmaterial.catchweighttolerancegroup", "zh-HK", "捕捞重量容差组_hk", "捕捞重量容差组（字典 logistics_catch_weight_tolerance_group；DictValue=容差组编码）"),

            // entity.generalmaterial.adjustmentprofile
            new CultureLineSeedItem("entity.generalmaterial.adjustmentprofile", "en-US", "调整参数文件_us", "调整参数文件（字典 logistics_adjustment_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.adjustmentprofile
            new CultureLineSeedItem("entity.generalmaterial.adjustmentprofile", "ja-JP", "调整参数文件_jp", "调整参数文件（字典 logistics_adjustment_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.adjustmentprofile
            new CultureLineSeedItem("entity.generalmaterial.adjustmentprofile", "zh-CN", "调整参数文件", "调整参数文件（字典 logistics_adjustment_profile；DictValue=参数文件编码）"),
            // entity.generalmaterial.adjustmentprofile
            new CultureLineSeedItem("entity.generalmaterial.adjustmentprofile", "zh-HK", "调整参数文件_hk", "调整参数文件（字典 logistics_adjustment_profile；DictValue=参数文件编码）"),

            // entity.generalmaterial.intellectualpropertyid
            new CultureLineSeedItem("entity.generalmaterial.intellectualpropertyid", "en-US", "知识产权ID_us", "知识产权ID"),
            // entity.generalmaterial.intellectualpropertyid
            new CultureLineSeedItem("entity.generalmaterial.intellectualpropertyid", "ja-JP", "知识产权ID_jp", "知识产权ID"),
            // entity.generalmaterial.intellectualpropertyid
            new CultureLineSeedItem("entity.generalmaterial.intellectualpropertyid", "zh-CN", "知识产权ID", "知识产权ID"),
            // entity.generalmaterial.intellectualpropertyid
            new CultureLineSeedItem("entity.generalmaterial.intellectualpropertyid", "zh-HK", "知识产权ID_hk", "知识产权ID"),

            // entity.generalmaterial.variantpriceallowed
            new CultureLineSeedItem("entity.generalmaterial.variantpriceallowed", "en-US", "允许变式价格_us", "允许变式价格"),
            // entity.generalmaterial.variantpriceallowed
            new CultureLineSeedItem("entity.generalmaterial.variantpriceallowed", "ja-JP", "允许变式价格_jp", "允许变式价格"),
            // entity.generalmaterial.variantpriceallowed
            new CultureLineSeedItem("entity.generalmaterial.variantpriceallowed", "zh-CN", "允许变式价格", "允许变式价格"),
            // entity.generalmaterial.variantpriceallowed
            new CultureLineSeedItem("entity.generalmaterial.variantpriceallowed", "zh-HK", "允许变式价格_hk", "允许变式价格"),

            // entity.generalmaterial.medium
            new CultureLineSeedItem("entity.generalmaterial.medium", "en-US", "介质_us", "介质（字典 logistics_medium；DictValue=介质编码）"),
            // entity.generalmaterial.medium
            new CultureLineSeedItem("entity.generalmaterial.medium", "ja-JP", "介质_jp", "介质（字典 logistics_medium；DictValue=介质编码）"),
            // entity.generalmaterial.medium
            new CultureLineSeedItem("entity.generalmaterial.medium", "zh-CN", "介质", "介质（字典 logistics_medium；DictValue=介质编码）"),
            // entity.generalmaterial.medium
            new CultureLineSeedItem("entity.generalmaterial.medium", "zh-HK", "介质_hk", "介质（字典 logistics_medium；DictValue=介质编码）"),

            // entity.generalmaterial.physicalcommodity
            new CultureLineSeedItem("entity.generalmaterial.physicalcommodity", "en-US", "实物商品_us", "实物商品（字典 logistics_physical_commodity；DictValue=实物商品编码）"),
            // entity.generalmaterial.physicalcommodity
            new CultureLineSeedItem("entity.generalmaterial.physicalcommodity", "ja-JP", "实物商品_jp", "实物商品（字典 logistics_physical_commodity；DictValue=实物商品编码）"),
            // entity.generalmaterial.physicalcommodity
            new CultureLineSeedItem("entity.generalmaterial.physicalcommodity", "zh-CN", "实物商品", "实物商品（字典 logistics_physical_commodity；DictValue=实物商品编码）"),
            // entity.generalmaterial.physicalcommodity
            new CultureLineSeedItem("entity.generalmaterial.physicalcommodity", "zh-HK", "实物商品_hk", "实物商品（字典 logistics_physical_commodity；DictValue=实物商品编码）"),

            // entity.generalmaterial.animalorigin
            new CultureLineSeedItem("entity.generalmaterial.animalorigin", "en-US", "动物源_us", "动物源"),
            // entity.generalmaterial.animalorigin
            new CultureLineSeedItem("entity.generalmaterial.animalorigin", "ja-JP", "动物源_jp", "动物源"),
            // entity.generalmaterial.animalorigin
            new CultureLineSeedItem("entity.generalmaterial.animalorigin", "zh-CN", "动物源", "动物源"),
            // entity.generalmaterial.animalorigin
            new CultureLineSeedItem("entity.generalmaterial.animalorigin", "zh-HK", "动物源_hk", "动物源"),

            // entity.generalmaterial.textilecompositionfunction
            new CultureLineSeedItem("entity.generalmaterial.textilecompositionfunction", "en-US", "纺织成分功能_us", "纺织成分功能"),
            // entity.generalmaterial.textilecompositionfunction
            new CultureLineSeedItem("entity.generalmaterial.textilecompositionfunction", "ja-JP", "纺织成分功能_jp", "纺织成分功能"),
            // entity.generalmaterial.textilecompositionfunction
            new CultureLineSeedItem("entity.generalmaterial.textilecompositionfunction", "zh-CN", "纺织成分功能", "纺织成分功能"),
            // entity.generalmaterial.textilecompositionfunction
            new CultureLineSeedItem("entity.generalmaterial.textilecompositionfunction", "zh-HK", "纺织成分功能_hk", "纺织成分功能"),

            // entity.generalmaterial.segmentationstructure
            new CultureLineSeedItem("entity.generalmaterial.segmentationstructure", "en-US", "细分结构_us", "细分结构（字典 logistics_segmentation_structure；DictValue=细分结构编码）"),
            // entity.generalmaterial.segmentationstructure
            new CultureLineSeedItem("entity.generalmaterial.segmentationstructure", "ja-JP", "细分结构_jp", "细分结构（字典 logistics_segmentation_structure；DictValue=细分结构编码）"),
            // entity.generalmaterial.segmentationstructure
            new CultureLineSeedItem("entity.generalmaterial.segmentationstructure", "zh-CN", "细分结构", "细分结构（字典 logistics_segmentation_structure；DictValue=细分结构编码）"),
            // entity.generalmaterial.segmentationstructure
            new CultureLineSeedItem("entity.generalmaterial.segmentationstructure", "zh-HK", "细分结构_hk", "细分结构（字典 logistics_segmentation_structure；DictValue=细分结构编码）"),

            // entity.generalmaterial.segmentationstrategy
            new CultureLineSeedItem("entity.generalmaterial.segmentationstrategy", "en-US", "细分策略_us", "细分策略（字典 logistics_segmentation_strategy；DictValue=细分策略编码）"),
            // entity.generalmaterial.segmentationstrategy
            new CultureLineSeedItem("entity.generalmaterial.segmentationstrategy", "ja-JP", "细分策略_jp", "细分策略（字典 logistics_segmentation_strategy；DictValue=细分策略编码）"),
            // entity.generalmaterial.segmentationstrategy
            new CultureLineSeedItem("entity.generalmaterial.segmentationstrategy", "zh-CN", "细分策略", "细分策略（字典 logistics_segmentation_strategy；DictValue=细分策略编码）"),
            // entity.generalmaterial.segmentationstrategy
            new CultureLineSeedItem("entity.generalmaterial.segmentationstrategy", "zh-HK", "细分策略_hk", "细分策略（字典 logistics_segmentation_strategy；DictValue=细分策略编码）"),

            // entity.generalmaterial.segmentationstatus
            new CultureLineSeedItem("entity.generalmaterial.segmentationstatus", "en-US", "细分状态_us", "细分状态（字典 logistics_segmentation_status；DictValue=细分状态编码）"),
            // entity.generalmaterial.segmentationstatus
            new CultureLineSeedItem("entity.generalmaterial.segmentationstatus", "ja-JP", "细分状态_jp", "细分状态（字典 logistics_segmentation_status；DictValue=细分状态编码）"),
            // entity.generalmaterial.segmentationstatus
            new CultureLineSeedItem("entity.generalmaterial.segmentationstatus", "zh-CN", "细分状态", "细分状态（字典 logistics_segmentation_status；DictValue=细分状态编码）"),
            // entity.generalmaterial.segmentationstatus
            new CultureLineSeedItem("entity.generalmaterial.segmentationstatus", "zh-HK", "细分状态_hk", "细分状态（字典 logistics_segmentation_status；DictValue=细分状态编码）"),

            // entity.generalmaterial.segmentationscope
            new CultureLineSeedItem("entity.generalmaterial.segmentationscope", "en-US", "细分范围_us", "细分范围（字典 logistics_segmentation_scope；DictValue=细分范围编码）"),
            // entity.generalmaterial.segmentationscope
            new CultureLineSeedItem("entity.generalmaterial.segmentationscope", "ja-JP", "细分范围_jp", "细分范围（字典 logistics_segmentation_scope；DictValue=细分范围编码）"),
            // entity.generalmaterial.segmentationscope
            new CultureLineSeedItem("entity.generalmaterial.segmentationscope", "zh-CN", "细分范围", "细分范围（字典 logistics_segmentation_scope；DictValue=细分范围编码）"),
            // entity.generalmaterial.segmentationscope
            new CultureLineSeedItem("entity.generalmaterial.segmentationscope", "zh-HK", "细分范围_hk", "细分范围（字典 logistics_segmentation_scope；DictValue=细分范围编码）"),

            // entity.generalmaterial.segmentationrelevant
            new CultureLineSeedItem("entity.generalmaterial.segmentationrelevant", "en-US", "细分相关_us", "细分相关"),
            // entity.generalmaterial.segmentationrelevant
            new CultureLineSeedItem("entity.generalmaterial.segmentationrelevant", "ja-JP", "细分相关_jp", "细分相关"),
            // entity.generalmaterial.segmentationrelevant
            new CultureLineSeedItem("entity.generalmaterial.segmentationrelevant", "zh-CN", "细分相关", "细分相关"),
            // entity.generalmaterial.segmentationrelevant
            new CultureLineSeedItem("entity.generalmaterial.segmentationrelevant", "zh-HK", "细分相关_hk", "细分相关"),

            // entity.generalmaterial.anpcode
            new CultureLineSeedItem("entity.generalmaterial.anpcode", "en-US", "ANP代码_us", "ANP代码（字典 logistics_anp_code；DictValue=ANP代码）"),
            // entity.generalmaterial.anpcode
            new CultureLineSeedItem("entity.generalmaterial.anpcode", "ja-JP", "ANP代码_jp", "ANP代码（字典 logistics_anp_code；DictValue=ANP代码）"),
            // entity.generalmaterial.anpcode
            new CultureLineSeedItem("entity.generalmaterial.anpcode", "zh-CN", "ANP代码", "ANP代码（字典 logistics_anp_code；DictValue=ANP代码）"),
            // entity.generalmaterial.anpcode
            new CultureLineSeedItem("entity.generalmaterial.anpcode", "zh-HK", "ANP代码_hk", "ANP代码（字典 logistics_anp_code；DictValue=ANP代码）"),

            // entity.generalmaterial.fashionattribute1
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute1", "en-US", "时装属性1_us", "时装属性1（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),
            // entity.generalmaterial.fashionattribute1
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute1", "ja-JP", "时装属性1_jp", "时装属性1（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),
            // entity.generalmaterial.fashionattribute1
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute1", "zh-CN", "时装属性1", "时装属性1（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),
            // entity.generalmaterial.fashionattribute1
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute1", "zh-HK", "时装属性1_hk", "时装属性1（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),

            // entity.generalmaterial.fashionattribute2
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute2", "en-US", "时装属性2_us", "时装属性2（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),
            // entity.generalmaterial.fashionattribute2
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute2", "ja-JP", "时装属性2_jp", "时装属性2（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),
            // entity.generalmaterial.fashionattribute2
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute2", "zh-CN", "时装属性2", "时装属性2（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),
            // entity.generalmaterial.fashionattribute2
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute2", "zh-HK", "时装属性2_hk", "时装属性2（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),

            // entity.generalmaterial.fashionattribute3
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute3", "en-US", "时装属性3_us", "时装属性3（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),
            // entity.generalmaterial.fashionattribute3
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute3", "ja-JP", "时装属性3_jp", "时装属性3（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),
            // entity.generalmaterial.fashionattribute3
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute3", "zh-CN", "时装属性3", "时装属性3（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),
            // entity.generalmaterial.fashionattribute3
            new CultureLineSeedItem("entity.generalmaterial.fashionattribute3", "zh-HK", "时装属性3_hk", "时装属性3（字典 logistics_fashion_attribute；DictValue=时装属性编码）"),

            // entity.generalmaterial.seasonusageindicator
            new CultureLineSeedItem("entity.generalmaterial.seasonusageindicator", "en-US", "季节使用标识_us", "季节使用标识（字典 logistics_season_usage_indicator；DictValue=使用标识）"),
            // entity.generalmaterial.seasonusageindicator
            new CultureLineSeedItem("entity.generalmaterial.seasonusageindicator", "ja-JP", "季节使用标识_jp", "季节使用标识（字典 logistics_season_usage_indicator；DictValue=使用标识）"),
            // entity.generalmaterial.seasonusageindicator
            new CultureLineSeedItem("entity.generalmaterial.seasonusageindicator", "zh-CN", "季节使用标识", "季节使用标识（字典 logistics_season_usage_indicator；DictValue=使用标识）"),
            // entity.generalmaterial.seasonusageindicator
            new CultureLineSeedItem("entity.generalmaterial.seasonusageindicator", "zh-HK", "季节使用标识_hk", "季节使用标识（字典 logistics_season_usage_indicator；DictValue=使用标识）"),

            // entity.generalmaterial.seasonactiveininventory
            new CultureLineSeedItem("entity.generalmaterial.seasonactiveininventory", "en-US", "库存季节激活_us", "库存季节激活"),
            // entity.generalmaterial.seasonactiveininventory
            new CultureLineSeedItem("entity.generalmaterial.seasonactiveininventory", "ja-JP", "库存季节激活_jp", "库存季节激活"),
            // entity.generalmaterial.seasonactiveininventory
            new CultureLineSeedItem("entity.generalmaterial.seasonactiveininventory", "zh-CN", "库存季节激活", "库存季节激活"),
            // entity.generalmaterial.seasonactiveininventory
            new CultureLineSeedItem("entity.generalmaterial.seasonactiveininventory", "zh-HK", "库存季节激活_hk", "库存季节激活"),

            // entity.generalmaterial.characteristicconversionid
            new CultureLineSeedItem("entity.generalmaterial.characteristicconversionid", "en-US", "特性转换ID_us", "特性转换ID"),
            // entity.generalmaterial.characteristicconversionid
            new CultureLineSeedItem("entity.generalmaterial.characteristicconversionid", "ja-JP", "特性转换ID_jp", "特性转换ID"),
            // entity.generalmaterial.characteristicconversionid
            new CultureLineSeedItem("entity.generalmaterial.characteristicconversionid", "zh-CN", "特性转换ID", "特性转换ID"),
            // entity.generalmaterial.characteristicconversionid
            new CultureLineSeedItem("entity.generalmaterial.characteristicconversionid", "zh-HK", "特性转换ID_hk", "特性转换ID"),

            // entity.generalmaterial.packagingcode
            new CultureLineSeedItem("entity.generalmaterial.packagingcode", "en-US", "包装代码_us", "包装代码（字典 logistics_packaging_code；DictValue=包装代码）"),
            // entity.generalmaterial.packagingcode
            new CultureLineSeedItem("entity.generalmaterial.packagingcode", "ja-JP", "包装代码_jp", "包装代码（字典 logistics_packaging_code；DictValue=包装代码）"),
            // entity.generalmaterial.packagingcode
            new CultureLineSeedItem("entity.generalmaterial.packagingcode", "zh-CN", "包装代码", "包装代码（字典 logistics_packaging_code；DictValue=包装代码）"),
            // entity.generalmaterial.packagingcode
            new CultureLineSeedItem("entity.generalmaterial.packagingcode", "zh-HK", "包装代码_hk", "包装代码（字典 logistics_packaging_code；DictValue=包装代码）"),

            // entity.generalmaterial.dangerousgoodspackagingstatus
            new CultureLineSeedItem("entity.generalmaterial.dangerousgoodspackagingstatus", "en-US", "危险品包装状态_us", "危险品包装状态（字典 logistics_dangerous_goods_packaging_status；DictValue=包装状态编码）"),
            // entity.generalmaterial.dangerousgoodspackagingstatus
            new CultureLineSeedItem("entity.generalmaterial.dangerousgoodspackagingstatus", "ja-JP", "危险品包装状态_jp", "危险品包装状态（字典 logistics_dangerous_goods_packaging_status；DictValue=包装状态编码）"),
            // entity.generalmaterial.dangerousgoodspackagingstatus
            new CultureLineSeedItem("entity.generalmaterial.dangerousgoodspackagingstatus", "zh-CN", "危险品包装状态", "危险品包装状态（字典 logistics_dangerous_goods_packaging_status；DictValue=包装状态编码）"),
            // entity.generalmaterial.dangerousgoodspackagingstatus
            new CultureLineSeedItem("entity.generalmaterial.dangerousgoodspackagingstatus", "zh-HK", "危险品包装状态_hk", "危险品包装状态（字典 logistics_dangerous_goods_packaging_status；DictValue=包装状态编码）"),

            // entity.generalmaterial.materialconditionmanagement
            new CultureLineSeedItem("entity.generalmaterial.materialconditionmanagement", "en-US", "物料条件管理_us", "物料条件管理"),
            // entity.generalmaterial.materialconditionmanagement
            new CultureLineSeedItem("entity.generalmaterial.materialconditionmanagement", "ja-JP", "物料条件管理_jp", "物料条件管理"),
            // entity.generalmaterial.materialconditionmanagement
            new CultureLineSeedItem("entity.generalmaterial.materialconditionmanagement", "zh-CN", "物料条件管理", "物料条件管理"),
            // entity.generalmaterial.materialconditionmanagement
            new CultureLineSeedItem("entity.generalmaterial.materialconditionmanagement", "zh-HK", "物料条件管理_hk", "物料条件管理"),

            // entity.generalmaterial.returncode
            new CultureLineSeedItem("entity.generalmaterial.returncode", "en-US", "退货代码_us", "退货代码（字典 logistics_return_code；DictValue=退货代码）"),
            // entity.generalmaterial.returncode
            new CultureLineSeedItem("entity.generalmaterial.returncode", "ja-JP", "退货代码_jp", "退货代码（字典 logistics_return_code；DictValue=退货代码）"),
            // entity.generalmaterial.returncode
            new CultureLineSeedItem("entity.generalmaterial.returncode", "zh-CN", "退货代码", "退货代码（字典 logistics_return_code；DictValue=退货代码）"),
            // entity.generalmaterial.returncode
            new CultureLineSeedItem("entity.generalmaterial.returncode", "zh-HK", "退货代码_hk", "退货代码（字典 logistics_return_code；DictValue=退货代码）"),

            // entity.generalmaterial.returntologisticslevel
            new CultureLineSeedItem("entity.generalmaterial.returntologisticslevel", "en-US", "退回后勤级别_us", "退回后勤级别（字典 logistics_return_to_logistics_level；DictValue=后勤级别）"),
            // entity.generalmaterial.returntologisticslevel
            new CultureLineSeedItem("entity.generalmaterial.returntologisticslevel", "ja-JP", "退回后勤级别_jp", "退回后勤级别（字典 logistics_return_to_logistics_level；DictValue=后勤级别）"),
            // entity.generalmaterial.returntologisticslevel
            new CultureLineSeedItem("entity.generalmaterial.returntologisticslevel", "zh-CN", "退回后勤级别", "退回后勤级别（字典 logistics_return_to_logistics_level；DictValue=后勤级别）"),
            // entity.generalmaterial.returntologisticslevel
            new CultureLineSeedItem("entity.generalmaterial.returntologisticslevel", "zh-HK", "退回后勤级别_hk", "退回后勤级别（字典 logistics_return_to_logistics_level；DictValue=后勤级别）"),

            // entity.generalmaterial.natoitemidentificationnumber
            new CultureLineSeedItem("entity.generalmaterial.natoitemidentificationnumber", "en-US", "NATO物料识别号_us", "NATO物料识别号"),
            // entity.generalmaterial.natoitemidentificationnumber
            new CultureLineSeedItem("entity.generalmaterial.natoitemidentificationnumber", "ja-JP", "NATO物料识别号_jp", "NATO物料识别号"),
            // entity.generalmaterial.natoitemidentificationnumber
            new CultureLineSeedItem("entity.generalmaterial.natoitemidentificationnumber", "zh-CN", "NATO物料识别号", "NATO物料识别号"),
            // entity.generalmaterial.natoitemidentificationnumber
            new CultureLineSeedItem("entity.generalmaterial.natoitemidentificationnumber", "zh-HK", "NATO物料识别号_hk", "NATO物料识别号"),

            // entity.generalmaterial.fffclass
            new CultureLineSeedItem("entity.generalmaterial.fffclass", "en-US", "FFF类别_us", "FFF类别（字典 logistics_fff_class；DictValue=FFF类别编码）"),
            // entity.generalmaterial.fffclass
            new CultureLineSeedItem("entity.generalmaterial.fffclass", "ja-JP", "FFF类别_jp", "FFF类别（字典 logistics_fff_class；DictValue=FFF类别编码）"),
            // entity.generalmaterial.fffclass
            new CultureLineSeedItem("entity.generalmaterial.fffclass", "zh-CN", "FFF类别", "FFF类别（字典 logistics_fff_class；DictValue=FFF类别编码）"),
            // entity.generalmaterial.fffclass
            new CultureLineSeedItem("entity.generalmaterial.fffclass", "zh-HK", "FFF类别_hk", "FFF类别（字典 logistics_fff_class；DictValue=FFF类别编码）"),

            // entity.generalmaterial.supersessionchainnumber
            new CultureLineSeedItem("entity.generalmaterial.supersessionchainnumber", "en-US", "替代链编码_us", "替代链编码"),
            // entity.generalmaterial.supersessionchainnumber
            new CultureLineSeedItem("entity.generalmaterial.supersessionchainnumber", "ja-JP", "替代链编码_jp", "替代链编码"),
            // entity.generalmaterial.supersessionchainnumber
            new CultureLineSeedItem("entity.generalmaterial.supersessionchainnumber", "zh-CN", "替代链编码", "替代链编码"),
            // entity.generalmaterial.supersessionchainnumber
            new CultureLineSeedItem("entity.generalmaterial.supersessionchainnumber", "zh-HK", "替代链编码_hk", "替代链编码"),

            // entity.generalmaterial.seasonalprocurementcreationstatus
            new CultureLineSeedItem("entity.generalmaterial.seasonalprocurementcreationstatus", "en-US", "季节采购创建状态_us", "季节采购创建状态（字典 logistics_seasonal_procurement_creation_status；DictValue=创建状态编码）"),
            // entity.generalmaterial.seasonalprocurementcreationstatus
            new CultureLineSeedItem("entity.generalmaterial.seasonalprocurementcreationstatus", "ja-JP", "季节采购创建状态_jp", "季节采购创建状态（字典 logistics_seasonal_procurement_creation_status；DictValue=创建状态编码）"),
            // entity.generalmaterial.seasonalprocurementcreationstatus
            new CultureLineSeedItem("entity.generalmaterial.seasonalprocurementcreationstatus", "zh-CN", "季节采购创建状态", "季节采购创建状态（字典 logistics_seasonal_procurement_creation_status；DictValue=创建状态编码）"),
            // entity.generalmaterial.seasonalprocurementcreationstatus
            new CultureLineSeedItem("entity.generalmaterial.seasonalprocurementcreationstatus", "zh-HK", "季节采购创建状态_hk", "季节采购创建状态（字典 logistics_seasonal_procurement_creation_status；DictValue=创建状态编码）"),

            // entity.generalmaterial.colorcharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.colorcharacteristicinternalnumber", "en-US", "颜色特性内部号_us", "颜色特性内部号"),
            // entity.generalmaterial.colorcharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.colorcharacteristicinternalnumber", "ja-JP", "颜色特性内部号_jp", "颜色特性内部号"),
            // entity.generalmaterial.colorcharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.colorcharacteristicinternalnumber", "zh-CN", "颜色特性内部号", "颜色特性内部号"),
            // entity.generalmaterial.colorcharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.colorcharacteristicinternalnumber", "zh-HK", "颜色特性内部号_hk", "颜色特性内部号"),

            // entity.generalmaterial.mainsizecharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.mainsizecharacteristicinternalnumber", "en-US", "主尺码特性内部号_us", "主尺码特性内部号"),
            // entity.generalmaterial.mainsizecharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.mainsizecharacteristicinternalnumber", "ja-JP", "主尺码特性内部号_jp", "主尺码特性内部号"),
            // entity.generalmaterial.mainsizecharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.mainsizecharacteristicinternalnumber", "zh-CN", "主尺码特性内部号", "主尺码特性内部号"),
            // entity.generalmaterial.mainsizecharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.mainsizecharacteristicinternalnumber", "zh-HK", "主尺码特性内部号_hk", "主尺码特性内部号"),

            // entity.generalmaterial.secondsizecharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.secondsizecharacteristicinternalnumber", "en-US", "次尺码特性内部号_us", "次尺码特性内部号"),
            // entity.generalmaterial.secondsizecharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.secondsizecharacteristicinternalnumber", "ja-JP", "次尺码特性内部号_jp", "次尺码特性内部号"),
            // entity.generalmaterial.secondsizecharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.secondsizecharacteristicinternalnumber", "zh-CN", "次尺码特性内部号", "次尺码特性内部号"),
            // entity.generalmaterial.secondsizecharacteristicinternalnumber
            new CultureLineSeedItem("entity.generalmaterial.secondsizecharacteristicinternalnumber", "zh-HK", "次尺码特性内部号_hk", "次尺码特性内部号"),

            // entity.generalmaterial.color
            new CultureLineSeedItem("entity.generalmaterial.color", "en-US", "颜色_us", "颜色（字典 logistics_color；DictValue=颜色编码）"),
            // entity.generalmaterial.color
            new CultureLineSeedItem("entity.generalmaterial.color", "ja-JP", "颜色_jp", "颜色（字典 logistics_color；DictValue=颜色编码）"),
            // entity.generalmaterial.color
            new CultureLineSeedItem("entity.generalmaterial.color", "zh-CN", "颜色", "颜色（字典 logistics_color；DictValue=颜色编码）"),
            // entity.generalmaterial.color
            new CultureLineSeedItem("entity.generalmaterial.color", "zh-HK", "颜色_hk", "颜色（字典 logistics_color；DictValue=颜色编码）"),

            // entity.generalmaterial.mainsize
            new CultureLineSeedItem("entity.generalmaterial.mainsize", "en-US", "主尺码_us", "主尺码（字典 logistics_main_size；DictValue=尺码编码）"),
            // entity.generalmaterial.mainsize
            new CultureLineSeedItem("entity.generalmaterial.mainsize", "ja-JP", "主尺码_jp", "主尺码（字典 logistics_main_size；DictValue=尺码编码）"),
            // entity.generalmaterial.mainsize
            new CultureLineSeedItem("entity.generalmaterial.mainsize", "zh-CN", "主尺码", "主尺码（字典 logistics_main_size；DictValue=尺码编码）"),
            // entity.generalmaterial.mainsize
            new CultureLineSeedItem("entity.generalmaterial.mainsize", "zh-HK", "主尺码_hk", "主尺码（字典 logistics_main_size；DictValue=尺码编码）"),

            // entity.generalmaterial.secondsize
            new CultureLineSeedItem("entity.generalmaterial.secondsize", "en-US", "次尺码_us", "次尺码（字典 logistics_second_size；DictValue=尺码编码）"),
            // entity.generalmaterial.secondsize
            new CultureLineSeedItem("entity.generalmaterial.secondsize", "ja-JP", "次尺码_jp", "次尺码（字典 logistics_second_size；DictValue=尺码编码）"),
            // entity.generalmaterial.secondsize
            new CultureLineSeedItem("entity.generalmaterial.secondsize", "zh-CN", "次尺码", "次尺码（字典 logistics_second_size；DictValue=尺码编码）"),
            // entity.generalmaterial.secondsize
            new CultureLineSeedItem("entity.generalmaterial.secondsize", "zh-HK", "次尺码_hk", "次尺码（字典 logistics_second_size；DictValue=尺码编码）"),

            // entity.generalmaterial.evaluationcharacteristicvalue
            new CultureLineSeedItem("entity.generalmaterial.evaluationcharacteristicvalue", "en-US", "评估特性值_us", "评估特性值（字典 logistics_evaluation_characteristic_value；DictValue=特性值）"),
            // entity.generalmaterial.evaluationcharacteristicvalue
            new CultureLineSeedItem("entity.generalmaterial.evaluationcharacteristicvalue", "ja-JP", "评估特性值_jp", "评估特性值（字典 logistics_evaluation_characteristic_value；DictValue=特性值）"),
            // entity.generalmaterial.evaluationcharacteristicvalue
            new CultureLineSeedItem("entity.generalmaterial.evaluationcharacteristicvalue", "zh-CN", "评估特性值", "评估特性值（字典 logistics_evaluation_characteristic_value；DictValue=特性值）"),
            // entity.generalmaterial.evaluationcharacteristicvalue
            new CultureLineSeedItem("entity.generalmaterial.evaluationcharacteristicvalue", "zh-HK", "评估特性值_hk", "评估特性值（字典 logistics_evaluation_characteristic_value；DictValue=特性值）"),

            // entity.generalmaterial.carecode
            new CultureLineSeedItem("entity.generalmaterial.carecode", "en-US", "护理代码_us", "护理代码（字典 logistics_care_code；DictValue=护理代码）"),
            // entity.generalmaterial.carecode
            new CultureLineSeedItem("entity.generalmaterial.carecode", "ja-JP", "护理代码_jp", "护理代码（字典 logistics_care_code；DictValue=护理代码）"),
            // entity.generalmaterial.carecode
            new CultureLineSeedItem("entity.generalmaterial.carecode", "zh-CN", "护理代码", "护理代码（字典 logistics_care_code；DictValue=护理代码）"),
            // entity.generalmaterial.carecode
            new CultureLineSeedItem("entity.generalmaterial.carecode", "zh-HK", "护理代码_hk", "护理代码（字典 logistics_care_code；DictValue=护理代码）"),

            // entity.generalmaterial.brandid
            new CultureLineSeedItem("entity.generalmaterial.brandid", "en-US", "品牌_us", "品牌（字典 logistics_brand_id；DictValue=品牌编码）"),
            // entity.generalmaterial.brandid
            new CultureLineSeedItem("entity.generalmaterial.brandid", "ja-JP", "品牌_jp", "品牌（字典 logistics_brand_id；DictValue=品牌编码）"),
            // entity.generalmaterial.brandid
            new CultureLineSeedItem("entity.generalmaterial.brandid", "zh-CN", "品牌", "品牌（字典 logistics_brand_id；DictValue=品牌编码）"),
            // entity.generalmaterial.brandid
            new CultureLineSeedItem("entity.generalmaterial.brandid", "zh-HK", "品牌_hk", "品牌（字典 logistics_brand_id；DictValue=品牌编码）"),

            // entity.generalmaterial.fibercode1
            new CultureLineSeedItem("entity.generalmaterial.fibercode1", "en-US", "纤维代码1_us", "纤维代码1（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode1
            new CultureLineSeedItem("entity.generalmaterial.fibercode1", "ja-JP", "纤维代码1_jp", "纤维代码1（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode1
            new CultureLineSeedItem("entity.generalmaterial.fibercode1", "zh-CN", "纤维代码1", "纤维代码1（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode1
            new CultureLineSeedItem("entity.generalmaterial.fibercode1", "zh-HK", "纤维代码1_hk", "纤维代码1（字典 logistics_fiber_code；DictValue=纤维代码）"),

            // entity.generalmaterial.fiberpart1
            new CultureLineSeedItem("entity.generalmaterial.fiberpart1", "en-US", "纤维占比1_us", "纤维占比1"),
            // entity.generalmaterial.fiberpart1
            new CultureLineSeedItem("entity.generalmaterial.fiberpart1", "ja-JP", "纤维占比1_jp", "纤维占比1"),
            // entity.generalmaterial.fiberpart1
            new CultureLineSeedItem("entity.generalmaterial.fiberpart1", "zh-CN", "纤维占比1", "纤维占比1"),
            // entity.generalmaterial.fiberpart1
            new CultureLineSeedItem("entity.generalmaterial.fiberpart1", "zh-HK", "纤维占比1_hk", "纤维占比1"),

            // entity.generalmaterial.fibercode2
            new CultureLineSeedItem("entity.generalmaterial.fibercode2", "en-US", "纤维代码2_us", "纤维代码2（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode2
            new CultureLineSeedItem("entity.generalmaterial.fibercode2", "ja-JP", "纤维代码2_jp", "纤维代码2（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode2
            new CultureLineSeedItem("entity.generalmaterial.fibercode2", "zh-CN", "纤维代码2", "纤维代码2（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode2
            new CultureLineSeedItem("entity.generalmaterial.fibercode2", "zh-HK", "纤维代码2_hk", "纤维代码2（字典 logistics_fiber_code；DictValue=纤维代码）"),

            // entity.generalmaterial.fiberpart2
            new CultureLineSeedItem("entity.generalmaterial.fiberpart2", "en-US", "纤维占比2_us", "纤维占比2"),
            // entity.generalmaterial.fiberpart2
            new CultureLineSeedItem("entity.generalmaterial.fiberpart2", "ja-JP", "纤维占比2_jp", "纤维占比2"),
            // entity.generalmaterial.fiberpart2
            new CultureLineSeedItem("entity.generalmaterial.fiberpart2", "zh-CN", "纤维占比2", "纤维占比2"),
            // entity.generalmaterial.fiberpart2
            new CultureLineSeedItem("entity.generalmaterial.fiberpart2", "zh-HK", "纤维占比2_hk", "纤维占比2"),

            // entity.generalmaterial.fibercode3
            new CultureLineSeedItem("entity.generalmaterial.fibercode3", "en-US", "纤维代码3_us", "纤维代码3（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode3
            new CultureLineSeedItem("entity.generalmaterial.fibercode3", "ja-JP", "纤维代码3_jp", "纤维代码3（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode3
            new CultureLineSeedItem("entity.generalmaterial.fibercode3", "zh-CN", "纤维代码3", "纤维代码3（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode3
            new CultureLineSeedItem("entity.generalmaterial.fibercode3", "zh-HK", "纤维代码3_hk", "纤维代码3（字典 logistics_fiber_code；DictValue=纤维代码）"),

            // entity.generalmaterial.fiberpart3
            new CultureLineSeedItem("entity.generalmaterial.fiberpart3", "en-US", "纤维占比3_us", "纤维占比3"),
            // entity.generalmaterial.fiberpart3
            new CultureLineSeedItem("entity.generalmaterial.fiberpart3", "ja-JP", "纤维占比3_jp", "纤维占比3"),
            // entity.generalmaterial.fiberpart3
            new CultureLineSeedItem("entity.generalmaterial.fiberpart3", "zh-CN", "纤维占比3", "纤维占比3"),
            // entity.generalmaterial.fiberpart3
            new CultureLineSeedItem("entity.generalmaterial.fiberpart3", "zh-HK", "纤维占比3_hk", "纤维占比3"),

            // entity.generalmaterial.fibercode4
            new CultureLineSeedItem("entity.generalmaterial.fibercode4", "en-US", "纤维代码4_us", "纤维代码4（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode4
            new CultureLineSeedItem("entity.generalmaterial.fibercode4", "ja-JP", "纤维代码4_jp", "纤维代码4（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode4
            new CultureLineSeedItem("entity.generalmaterial.fibercode4", "zh-CN", "纤维代码4", "纤维代码4（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode4
            new CultureLineSeedItem("entity.generalmaterial.fibercode4", "zh-HK", "纤维代码4_hk", "纤维代码4（字典 logistics_fiber_code；DictValue=纤维代码）"),

            // entity.generalmaterial.fiberpart4
            new CultureLineSeedItem("entity.generalmaterial.fiberpart4", "en-US", "纤维占比4_us", "纤维占比4"),
            // entity.generalmaterial.fiberpart4
            new CultureLineSeedItem("entity.generalmaterial.fiberpart4", "ja-JP", "纤维占比4_jp", "纤维占比4"),
            // entity.generalmaterial.fiberpart4
            new CultureLineSeedItem("entity.generalmaterial.fiberpart4", "zh-CN", "纤维占比4", "纤维占比4"),
            // entity.generalmaterial.fiberpart4
            new CultureLineSeedItem("entity.generalmaterial.fiberpart4", "zh-HK", "纤维占比4_hk", "纤维占比4"),

            // entity.generalmaterial.fibercode5
            new CultureLineSeedItem("entity.generalmaterial.fibercode5", "en-US", "纤维代码5_us", "纤维代码5（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode5
            new CultureLineSeedItem("entity.generalmaterial.fibercode5", "ja-JP", "纤维代码5_jp", "纤维代码5（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode5
            new CultureLineSeedItem("entity.generalmaterial.fibercode5", "zh-CN", "纤维代码5", "纤维代码5（字典 logistics_fiber_code；DictValue=纤维代码）"),
            // entity.generalmaterial.fibercode5
            new CultureLineSeedItem("entity.generalmaterial.fibercode5", "zh-HK", "纤维代码5_hk", "纤维代码5（字典 logistics_fiber_code；DictValue=纤维代码）"),

            // entity.generalmaterial.fiberpart5
            new CultureLineSeedItem("entity.generalmaterial.fiberpart5", "en-US", "纤维占比5_us", "纤维占比5"),
            // entity.generalmaterial.fiberpart5
            new CultureLineSeedItem("entity.generalmaterial.fiberpart5", "ja-JP", "纤维占比5_jp", "纤维占比5"),
            // entity.generalmaterial.fiberpart5
            new CultureLineSeedItem("entity.generalmaterial.fiberpart5", "zh-CN", "纤维占比5", "纤维占比5"),
            // entity.generalmaterial.fiberpart5
            new CultureLineSeedItem("entity.generalmaterial.fiberpart5", "zh-HK", "纤维占比5_hk", "纤维占比5"),

            // entity.generalmaterial.fashiongrade
            new CultureLineSeedItem("entity.generalmaterial.fashiongrade", "en-US", "时装等级_us", "时装等级（字典 logistics_fashion_grade；DictValue=时装等级编码）"),
            // entity.generalmaterial.fashiongrade
            new CultureLineSeedItem("entity.generalmaterial.fashiongrade", "ja-JP", "时装等级_jp", "时装等级（字典 logistics_fashion_grade；DictValue=时装等级编码）"),
            // entity.generalmaterial.fashiongrade
            new CultureLineSeedItem("entity.generalmaterial.fashiongrade", "zh-CN", "时装等级", "时装等级（字典 logistics_fashion_grade；DictValue=时装等级编码）"),
            // entity.generalmaterial.fashiongrade
            new CultureLineSeedItem("entity.generalmaterial.fashiongrade", "zh-HK", "时装等级_hk", "时装等级（字典 logistics_fashion_grade；DictValue=时装等级编码）"),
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
