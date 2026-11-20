// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktPurchasePlanLineI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchasePlanLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp;

/// <summary>
/// TaktPurchasePlanLine 实体国际化翻译种子（键前缀 entity.purchaseplanline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchasePlanLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchasePlanLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseplanline 实体翻译...", tenantCode);

        foreach (var item in GetPurchasePlanLineTranslations())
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

        TaktLogger.Information("TaktPurchasePlanLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchasePlanLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseplanline._self / entity.purchaseplanline.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchasePlanLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseplanline._self
            new CultureLineSeedItem("entity.purchaseplanline._self", "en-US", "Purchase Plan Line Information_us", "实体名称"),
            // entity.purchaseplanline._self
            new CultureLineSeedItem("entity.purchaseplanline._self", "ja-JP", "Takt采购计划明细信息_jp", "实体名称"),
            // entity.purchaseplanline._self
            new CultureLineSeedItem("entity.purchaseplanline._self", "zh-CN", "Takt采购计划明细信息", "实体名称"),
            // entity.purchaseplanline._self
            new CultureLineSeedItem("entity.purchaseplanline._self", "zh-HK", "Takt采购计划明细信息_hk", "实体名称"),

            // entity.purchaseplanline.purchaseplanheaderid
            new CultureLineSeedItem("entity.purchaseplanline.purchaseplanheaderid", "en-US", "采购计划ID_us", "采购计划ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanline.purchaseplanheaderid
            new CultureLineSeedItem("entity.purchaseplanline.purchaseplanheaderid", "ja-JP", "采购计划ID_jp", "采购计划ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanline.purchaseplanheaderid
            new CultureLineSeedItem("entity.purchaseplanline.purchaseplanheaderid", "zh-CN", "采购计划ID", "采购计划ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanline.purchaseplanheaderid
            new CultureLineSeedItem("entity.purchaseplanline.purchaseplanheaderid", "zh-HK", "采购计划ID_hk", "采购计划ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.purchaseplanline.purchaseplancode
            new CultureLineSeedItem("entity.purchaseplanline.purchaseplancode", "en-US", "采购计划编码_us", "采购计划编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseplanline.purchaseplancode
            new CultureLineSeedItem("entity.purchaseplanline.purchaseplancode", "ja-JP", "采购计划编码_jp", "采购计划编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseplanline.purchaseplancode
            new CultureLineSeedItem("entity.purchaseplanline.purchaseplancode", "zh-CN", "采购计划编码", "采购计划编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseplanline.purchaseplancode
            new CultureLineSeedItem("entity.purchaseplanline.purchaseplancode", "zh-HK", "采购计划编码_hk", "采购计划编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.purchaseplanline.linenumber
            new CultureLineSeedItem("entity.purchaseplanline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.purchaseplanline.linenumber
            new CultureLineSeedItem("entity.purchaseplanline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.purchaseplanline.linenumber
            new CultureLineSeedItem("entity.purchaseplanline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.purchaseplanline.linenumber
            new CultureLineSeedItem("entity.purchaseplanline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.purchaseplanline.productionplanheaderid
            new CultureLineSeedItem("entity.purchaseplanline.productionplanheaderid", "en-US", "来源生产计划ID_us", "来源生产计划ID（MRP 需求追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanline.productionplanheaderid
            new CultureLineSeedItem("entity.purchaseplanline.productionplanheaderid", "ja-JP", "来源生产计划ID_jp", "来源生产计划ID（MRP 需求追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanline.productionplanheaderid
            new CultureLineSeedItem("entity.purchaseplanline.productionplanheaderid", "zh-CN", "来源生产计划ID", "来源生产计划ID（MRP 需求追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanline.productionplanheaderid
            new CultureLineSeedItem("entity.purchaseplanline.productionplanheaderid", "zh-HK", "来源生产计划ID_hk", "来源生产计划ID（MRP 需求追溯，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.purchaseplanline.productionplancode
            new CultureLineSeedItem("entity.purchaseplanline.productionplancode", "en-US", "来源生产计划编码_us", "来源生产计划编码"),
            // entity.purchaseplanline.productionplancode
            new CultureLineSeedItem("entity.purchaseplanline.productionplancode", "ja-JP", "来源生产计划编码_jp", "来源生产计划编码"),
            // entity.purchaseplanline.productionplancode
            new CultureLineSeedItem("entity.purchaseplanline.productionplancode", "zh-CN", "来源生产计划编码", "来源生产计划编码"),
            // entity.purchaseplanline.productionplancode
            new CultureLineSeedItem("entity.purchaseplanline.productionplancode", "zh-HK", "来源生产计划编码_hk", "来源生产计划编码"),

            // entity.purchaseplanline.productionplanlinenumber
            new CultureLineSeedItem("entity.purchaseplanline.productionplanlinenumber", "en-US", "来源生产计划行号_us", "来源生产计划行号"),
            // entity.purchaseplanline.productionplanlinenumber
            new CultureLineSeedItem("entity.purchaseplanline.productionplanlinenumber", "ja-JP", "来源生产计划行号_jp", "来源生产计划行号"),
            // entity.purchaseplanline.productionplanlinenumber
            new CultureLineSeedItem("entity.purchaseplanline.productionplanlinenumber", "zh-CN", "来源生产计划行号", "来源生产计划行号"),
            // entity.purchaseplanline.productionplanlinenumber
            new CultureLineSeedItem("entity.purchaseplanline.productionplanlinenumber", "zh-HK", "来源生产计划行号_hk", "来源生产计划行号"),

            // entity.purchaseplanline.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.purchaseplanline.materialrequirementsplanninglineid", "en-US", "来源MRP明细ID_us", "来源 MRP 明细 ID（MRP 需求追溯，关联 TaktMaterialRequirementsPlanningLine.Id）"),
            // entity.purchaseplanline.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.purchaseplanline.materialrequirementsplanninglineid", "ja-JP", "来源MRP明细ID_jp", "来源 MRP 明细 ID（MRP 需求追溯，关联 TaktMaterialRequirementsPlanningLine.Id）"),
            // entity.purchaseplanline.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.purchaseplanline.materialrequirementsplanninglineid", "zh-CN", "来源MRP明细ID", "来源 MRP 明细 ID（MRP 需求追溯，关联 TaktMaterialRequirementsPlanningLine.Id）"),
            // entity.purchaseplanline.materialrequirementsplanninglineid
            new CultureLineSeedItem("entity.purchaseplanline.materialrequirementsplanninglineid", "zh-HK", "来源MRP明细ID_hk", "来源 MRP 明细 ID（MRP 需求追溯，关联 TaktMaterialRequirementsPlanningLine.Id）"),

            // entity.purchaseplanline.materialcode
            new CultureLineSeedItem("entity.purchaseplanline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseplanline.materialcode
            new CultureLineSeedItem("entity.purchaseplanline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseplanline.materialcode
            new CultureLineSeedItem("entity.purchaseplanline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.purchaseplanline.materialcode
            new CultureLineSeedItem("entity.purchaseplanline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.purchaseplanline.materialdescription
            new CultureLineSeedItem("entity.purchaseplanline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseplanline.materialdescription
            new CultureLineSeedItem("entity.purchaseplanline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseplanline.materialdescription
            new CultureLineSeedItem("entity.purchaseplanline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseplanline.materialdescription
            new CultureLineSeedItem("entity.purchaseplanline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.purchaseplanline.materialspecification
            new CultureLineSeedItem("entity.purchaseplanline.materialspecification", "en-US", "物料规格_us", "物料规格（回填：随物料）"),
            // entity.purchaseplanline.materialspecification
            new CultureLineSeedItem("entity.purchaseplanline.materialspecification", "ja-JP", "物料规格_jp", "物料规格（回填：随物料）"),
            // entity.purchaseplanline.materialspecification
            new CultureLineSeedItem("entity.purchaseplanline.materialspecification", "zh-CN", "物料规格", "物料规格（回填：随物料）"),
            // entity.purchaseplanline.materialspecification
            new CultureLineSeedItem("entity.purchaseplanline.materialspecification", "zh-HK", "物料规格_hk", "物料规格（回填：随物料）"),

            // entity.purchaseplanline.planunit
            new CultureLineSeedItem("entity.purchaseplanline.planunit", "en-US", "计划单位_us", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseplanline.planunit
            new CultureLineSeedItem("entity.purchaseplanline.planunit", "ja-JP", "计划单位_jp", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseplanline.planunit
            new CultureLineSeedItem("entity.purchaseplanline.planunit", "zh-CN", "计划单位", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),
            // entity.purchaseplanline.planunit
            new CultureLineSeedItem("entity.purchaseplanline.planunit", "zh-HK", "计划单位_hk", "计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）"),

            // entity.purchaseplanline.planquantity
            new CultureLineSeedItem("entity.purchaseplanline.planquantity", "en-US", "计划数量_us", "计划数量（基本单位数量）"),
            // entity.purchaseplanline.planquantity
            new CultureLineSeedItem("entity.purchaseplanline.planquantity", "ja-JP", "计划数量_jp", "计划数量（基本单位数量）"),
            // entity.purchaseplanline.planquantity
            new CultureLineSeedItem("entity.purchaseplanline.planquantity", "zh-CN", "计划数量", "计划数量（基本单位数量）"),
            // entity.purchaseplanline.planquantity
            new CultureLineSeedItem("entity.purchaseplanline.planquantity", "zh-HK", "计划数量_hk", "计划数量（基本单位数量）"),

            // entity.purchaseplanline.plannedarrivaldate
            new CultureLineSeedItem("entity.purchaseplanline.plannedarrivaldate", "en-US", "计划到货日期_us", "计划到货日期"),
            // entity.purchaseplanline.plannedarrivaldate
            new CultureLineSeedItem("entity.purchaseplanline.plannedarrivaldate", "ja-JP", "计划到货日期_jp", "计划到货日期"),
            // entity.purchaseplanline.plannedarrivaldate
            new CultureLineSeedItem("entity.purchaseplanline.plannedarrivaldate", "zh-CN", "计划到货日期", "计划到货日期"),
            // entity.purchaseplanline.plannedarrivaldate
            new CultureLineSeedItem("entity.purchaseplanline.plannedarrivaldate", "zh-HK", "计划到货日期_hk", "计划到货日期"),

            // entity.purchaseplanline.convertedquantity
            new CultureLineSeedItem("entity.purchaseplanline.convertedquantity", "en-US", "已转申请订单数量_us", "已转申请/订单数量（基本单位数量）"),
            // entity.purchaseplanline.convertedquantity
            new CultureLineSeedItem("entity.purchaseplanline.convertedquantity", "ja-JP", "已转申请订单数量_jp", "已转申请/订单数量（基本单位数量）"),
            // entity.purchaseplanline.convertedquantity
            new CultureLineSeedItem("entity.purchaseplanline.convertedquantity", "zh-CN", "已转申请订单数量", "已转申请/订单数量（基本单位数量）"),
            // entity.purchaseplanline.convertedquantity
            new CultureLineSeedItem("entity.purchaseplanline.convertedquantity", "zh-HK", "已转申请订单数量_hk", "已转申请/订单数量（基本单位数量）"),

            // entity.purchaseplanline.estimatedunitprice
            new CultureLineSeedItem("entity.purchaseplanline.estimatedunitprice", "en-US", "预计单价_us", "预计单价"),
            // entity.purchaseplanline.estimatedunitprice
            new CultureLineSeedItem("entity.purchaseplanline.estimatedunitprice", "ja-JP", "预计单价_jp", "预计单价"),
            // entity.purchaseplanline.estimatedunitprice
            new CultureLineSeedItem("entity.purchaseplanline.estimatedunitprice", "zh-CN", "预计单价", "预计单价"),
            // entity.purchaseplanline.estimatedunitprice
            new CultureLineSeedItem("entity.purchaseplanline.estimatedunitprice", "zh-HK", "预计单价_hk", "预计单价"),

            // entity.purchaseplanline.estimatedamount
            new CultureLineSeedItem("entity.purchaseplanline.estimatedamount", "en-US", "预计金额_us", "预计金额"),
            // entity.purchaseplanline.estimatedamount
            new CultureLineSeedItem("entity.purchaseplanline.estimatedamount", "ja-JP", "预计金额_jp", "预计金额"),
            // entity.purchaseplanline.estimatedamount
            new CultureLineSeedItem("entity.purchaseplanline.estimatedamount", "zh-CN", "预计金额", "预计金额"),
            // entity.purchaseplanline.estimatedamount
            new CultureLineSeedItem("entity.purchaseplanline.estimatedamount", "zh-HK", "预计金额_hk", "预计金额"),

            // entity.purchaseplanline.taxincludedprice
            new CultureLineSeedItem("entity.purchaseplanline.taxincludedprice", "en-US", "含税价格_us", "含税价格（打印用；如 100.00）"),
            // entity.purchaseplanline.taxincludedprice
            new CultureLineSeedItem("entity.purchaseplanline.taxincludedprice", "ja-JP", "含税价格_jp", "含税价格（打印用；如 100.00）"),
            // entity.purchaseplanline.taxincludedprice
            new CultureLineSeedItem("entity.purchaseplanline.taxincludedprice", "zh-CN", "含税价格", "含税价格（打印用；如 100.00）"),
            // entity.purchaseplanline.taxincludedprice
            new CultureLineSeedItem("entity.purchaseplanline.taxincludedprice", "zh-HK", "含税价格_hk", "含税价格（打印用；如 100.00）"),

            // entity.purchaseplanline.untaxedprice
            new CultureLineSeedItem("entity.purchaseplanline.untaxedprice", "en-US", "未税价格_us", "未税价格（打印用；如 88.50）"),
            // entity.purchaseplanline.untaxedprice
            new CultureLineSeedItem("entity.purchaseplanline.untaxedprice", "ja-JP", "未税价格_jp", "未税价格（打印用；如 88.50）"),
            // entity.purchaseplanline.untaxedprice
            new CultureLineSeedItem("entity.purchaseplanline.untaxedprice", "zh-CN", "未税价格", "未税价格（打印用；如 88.50）"),
            // entity.purchaseplanline.untaxedprice
            new CultureLineSeedItem("entity.purchaseplanline.untaxedprice", "zh-HK", "未税价格_hk", "未税价格（打印用；如 88.50）"),

            // entity.purchaseplanline.taxamount
            new CultureLineSeedItem("entity.purchaseplanline.taxamount", "en-US", "税费_us", "税费（打印用；行税额，如 11.50）"),
            // entity.purchaseplanline.taxamount
            new CultureLineSeedItem("entity.purchaseplanline.taxamount", "ja-JP", "税费_jp", "税费（打印用；行税额，如 11.50）"),
            // entity.purchaseplanline.taxamount
            new CultureLineSeedItem("entity.purchaseplanline.taxamount", "zh-CN", "税费", "税费（打印用；行税额，如 11.50）"),
            // entity.purchaseplanline.taxamount
            new CultureLineSeedItem("entity.purchaseplanline.taxamount", "zh-HK", "税费_hk", "税费（打印用；行税额，如 11.50）"),

            // entity.purchaseplanline.referencesuppliercode
            new CultureLineSeedItem("entity.purchaseplanline.referencesuppliercode", "en-US", "参考供货商编码_us", "参考供货商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.purchaseplanline.referencesuppliercode
            new CultureLineSeedItem("entity.purchaseplanline.referencesuppliercode", "ja-JP", "参考供货商编码_jp", "参考供货商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.purchaseplanline.referencesuppliercode
            new CultureLineSeedItem("entity.purchaseplanline.referencesuppliercode", "zh-CN", "参考供货商编码", "参考供货商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.purchaseplanline.referencesuppliercode
            new CultureLineSeedItem("entity.purchaseplanline.referencesuppliercode", "zh-HK", "参考供货商编码_hk", "参考供货商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.purchaseplanline.referencesuppliername1
            new CultureLineSeedItem("entity.purchaseplanline.referencesuppliername1", "en-US", "参考供货商名称1_us", "参考供货商名称"),
            // entity.purchaseplanline.referencesuppliername1
            new CultureLineSeedItem("entity.purchaseplanline.referencesuppliername1", "ja-JP", "参考供货商名称1_jp", "参考供货商名称"),
            // entity.purchaseplanline.referencesuppliername1
            new CultureLineSeedItem("entity.purchaseplanline.referencesuppliername1", "zh-CN", "参考供货商名称1", "参考供货商名称"),
            // entity.purchaseplanline.referencesuppliername1
            new CultureLineSeedItem("entity.purchaseplanline.referencesuppliername1", "zh-HK", "参考供货商名称1_hk", "参考供货商名称"),

            // entity.purchaseplanline.isobsolete
            new CultureLineSeedItem("entity.purchaseplanline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseplanline.isobsolete
            new CultureLineSeedItem("entity.purchaseplanline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseplanline.isobsolete
            new CultureLineSeedItem("entity.purchaseplanline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseplanline.isobsolete
            new CultureLineSeedItem("entity.purchaseplanline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
        cultureLine.ResourceGroup = "Mrp";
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
