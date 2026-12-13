// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseForecastHeaderI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPurchaseForecastHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPurchaseForecastHeader 实体国际化翻译种子（键前缀 entity.purchaseforecastheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseForecastHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseForecastHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseforecastheader 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseForecastHeaderTranslations())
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

        TaktLogger.Information("TaktPurchaseForecastHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseForecastHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseforecastheader._self / entity.purchaseforecastheader.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseForecastHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseforecastheader._self
            new CultureLineSeedItem("entity.purchaseforecastheader._self", "en-US", "Purchase Forecast Header Information_us", "实体名称"),
            // entity.purchaseforecastheader._self
            new CultureLineSeedItem("entity.purchaseforecastheader._self", "ja-JP", "采购预测信息_jp", "实体名称"),
            // entity.purchaseforecastheader._self
            new CultureLineSeedItem("entity.purchaseforecastheader._self", "zh-CN", "采购预测信息", "实体名称"),
            // entity.purchaseforecastheader._self
            new CultureLineSeedItem("entity.purchaseforecastheader._self", "zh-HK", "采购预测信息_hk", "实体名称"),

            // entity.purchaseforecastheader.purchaseforecastcode
            new CultureLineSeedItem("entity.purchaseforecastheader.purchaseforecastcode", "en-US", "采购预测编码_us", "采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）"),
            // entity.purchaseforecastheader.purchaseforecastcode
            new CultureLineSeedItem("entity.purchaseforecastheader.purchaseforecastcode", "ja-JP", "采购预测编码_jp", "采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）"),
            // entity.purchaseforecastheader.purchaseforecastcode
            new CultureLineSeedItem("entity.purchaseforecastheader.purchaseforecastcode", "zh-CN", "采购预测编码", "采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）"),
            // entity.purchaseforecastheader.purchaseforecastcode
            new CultureLineSeedItem("entity.purchaseforecastheader.purchaseforecastcode", "zh-HK", "采购预测编码_hk", "采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）"),

            // entity.purchaseforecastheader.plandate
            new CultureLineSeedItem("entity.purchaseforecastheader.plandate", "en-US", "计划编制日期_us", "计划编制日期（业务计划日；与发出日期分离）"),
            // entity.purchaseforecastheader.plandate
            new CultureLineSeedItem("entity.purchaseforecastheader.plandate", "ja-JP", "计划编制日期_jp", "计划编制日期（业务计划日；与发出日期分离）"),
            // entity.purchaseforecastheader.plandate
            new CultureLineSeedItem("entity.purchaseforecastheader.plandate", "zh-CN", "计划编制日期", "计划编制日期（业务计划日；与发出日期分离）"),
            // entity.purchaseforecastheader.plandate
            new CultureLineSeedItem("entity.purchaseforecastheader.plandate", "zh-HK", "计划编制日期_hk", "计划编制日期（业务计划日；与发出日期分离）"),

            // entity.purchaseforecastheader.senddate
            new CultureLineSeedItem("entity.purchaseforecastheader.senddate", "en-US", "发出日期_us", "发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）"),
            // entity.purchaseforecastheader.senddate
            new CultureLineSeedItem("entity.purchaseforecastheader.senddate", "ja-JP", "发出日期_jp", "发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）"),
            // entity.purchaseforecastheader.senddate
            new CultureLineSeedItem("entity.purchaseforecastheader.senddate", "zh-CN", "发出日期", "发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）"),
            // entity.purchaseforecastheader.senddate
            new CultureLineSeedItem("entity.purchaseforecastheader.senddate", "zh-HK", "发出日期_hk", "发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）"),

            // entity.purchaseforecastheader.sendversionno
            new CultureLineSeedItem("entity.purchaseforecastheader.sendversionno", "en-US", "发出版本号_us", "发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）"),
            // entity.purchaseforecastheader.sendversionno
            new CultureLineSeedItem("entity.purchaseforecastheader.sendversionno", "ja-JP", "发出版本号_jp", "发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）"),
            // entity.purchaseforecastheader.sendversionno
            new CultureLineSeedItem("entity.purchaseforecastheader.sendversionno", "zh-CN", "发出版本号", "发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）"),
            // entity.purchaseforecastheader.sendversionno
            new CultureLineSeedItem("entity.purchaseforecastheader.sendversionno", "zh-HK", "发出版本号_hk", "发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）"),

            // entity.purchaseforecastheader.salesproduct
            new CultureLineSeedItem("entity.purchaseforecastheader.salesproduct", "en-US", "产品_us", "产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）"),
            // entity.purchaseforecastheader.salesproduct
            new CultureLineSeedItem("entity.purchaseforecastheader.salesproduct", "ja-JP", "产品_jp", "产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）"),
            // entity.purchaseforecastheader.salesproduct
            new CultureLineSeedItem("entity.purchaseforecastheader.salesproduct", "zh-CN", "产品", "产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）"),
            // entity.purchaseforecastheader.salesproduct
            new CultureLineSeedItem("entity.purchaseforecastheader.salesproduct", "zh-HK", "产品_hk", "产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）"),

            // entity.purchaseforecastheader.productcategorycode
            new CultureLineSeedItem("entity.purchaseforecastheader.productcategorycode", "en-US", "产品类别_us", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）"),
            // entity.purchaseforecastheader.productcategorycode
            new CultureLineSeedItem("entity.purchaseforecastheader.productcategorycode", "ja-JP", "产品类别_jp", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）"),
            // entity.purchaseforecastheader.productcategorycode
            new CultureLineSeedItem("entity.purchaseforecastheader.productcategorycode", "zh-CN", "产品类别", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）"),
            // entity.purchaseforecastheader.productcategorycode
            new CultureLineSeedItem("entity.purchaseforecastheader.productcategorycode", "zh-HK", "产品类别_hk", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）"),

            // entity.purchaseforecastheader.profitcentercode
            new CultureLineSeedItem("entity.purchaseforecastheader.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）"),
            // entity.purchaseforecastheader.profitcentercode
            new CultureLineSeedItem("entity.purchaseforecastheader.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）"),
            // entity.purchaseforecastheader.profitcentercode
            new CultureLineSeedItem("entity.purchaseforecastheader.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）"),
            // entity.purchaseforecastheader.profitcentercode
            new CultureLineSeedItem("entity.purchaseforecastheader.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）"),

            // entity.purchaseforecastheader.modelcode
            new CultureLineSeedItem("entity.purchaseforecastheader.modelcode", "en-US", "机种编码_us", "机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）"),
            // entity.purchaseforecastheader.modelcode
            new CultureLineSeedItem("entity.purchaseforecastheader.modelcode", "ja-JP", "机种编码_jp", "机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）"),
            // entity.purchaseforecastheader.modelcode
            new CultureLineSeedItem("entity.purchaseforecastheader.modelcode", "zh-CN", "机种编码", "机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）"),
            // entity.purchaseforecastheader.modelcode
            new CultureLineSeedItem("entity.purchaseforecastheader.modelcode", "zh-HK", "机种编码_hk", "机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）"),

            // entity.purchaseforecastheader.materialcode
            new CultureLineSeedItem("entity.purchaseforecastheader.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）"),
            // entity.purchaseforecastheader.materialcode
            new CultureLineSeedItem("entity.purchaseforecastheader.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）"),
            // entity.purchaseforecastheader.materialcode
            new CultureLineSeedItem("entity.purchaseforecastheader.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）"),
            // entity.purchaseforecastheader.materialcode
            new CultureLineSeedItem("entity.purchaseforecastheader.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）"),

            // entity.purchaseforecastheader.materialdescription
            new CultureLineSeedItem("entity.purchaseforecastheader.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseforecastheader.materialdescription
            new CultureLineSeedItem("entity.purchaseforecastheader.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseforecastheader.materialdescription
            new CultureLineSeedItem("entity.purchaseforecastheader.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.purchaseforecastheader.materialdescription
            new CultureLineSeedItem("entity.purchaseforecastheader.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.purchaseforecastheader.suppliercode
            new CultureLineSeedItem("entity.purchaseforecastheader.suppliercode", "en-US", "供应商编码_us", "供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）"),
            // entity.purchaseforecastheader.suppliercode
            new CultureLineSeedItem("entity.purchaseforecastheader.suppliercode", "ja-JP", "供应商编码_jp", "供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）"),
            // entity.purchaseforecastheader.suppliercode
            new CultureLineSeedItem("entity.purchaseforecastheader.suppliercode", "zh-CN", "供应商编码", "供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）"),
            // entity.purchaseforecastheader.suppliercode
            new CultureLineSeedItem("entity.purchaseforecastheader.suppliercode", "zh-HK", "供应商编码_hk", "供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）"),

            // entity.purchaseforecastheader.suppliername1
            new CultureLineSeedItem("entity.purchaseforecastheader.suppliername1", "en-US", "供应商名称1_us", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaseforecastheader.suppliername1
            new CultureLineSeedItem("entity.purchaseforecastheader.suppliername1", "ja-JP", "供应商名称1_jp", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaseforecastheader.suppliername1
            new CultureLineSeedItem("entity.purchaseforecastheader.suppliername1", "zh-CN", "供应商名称1", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaseforecastheader.suppliername1
            new CultureLineSeedItem("entity.purchaseforecastheader.suppliername1", "zh-HK", "供应商名称1_hk", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),

            // entity.purchaseforecastheader.plannergroupcode
            new CultureLineSeedItem("entity.purchaseforecastheader.plannergroupcode", "en-US", "计划组编码_us", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.purchaseforecastheader.plannergroupcode
            new CultureLineSeedItem("entity.purchaseforecastheader.plannergroupcode", "ja-JP", "计划组编码_jp", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.purchaseforecastheader.plannergroupcode
            new CultureLineSeedItem("entity.purchaseforecastheader.plannergroupcode", "zh-CN", "计划组编码", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.purchaseforecastheader.plannergroupcode
            new CultureLineSeedItem("entity.purchaseforecastheader.plannergroupcode", "zh-HK", "计划组编码_hk", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),

            // entity.purchaseforecastheader.plannergroupname
            new CultureLineSeedItem("entity.purchaseforecastheader.plannergroupname", "en-US", "计划组名称_us", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.purchaseforecastheader.plannergroupname
            new CultureLineSeedItem("entity.purchaseforecastheader.plannergroupname", "ja-JP", "计划组名称_jp", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.purchaseforecastheader.plannergroupname
            new CultureLineSeedItem("entity.purchaseforecastheader.plannergroupname", "zh-CN", "计划组名称", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.purchaseforecastheader.plannergroupname
            new CultureLineSeedItem("entity.purchaseforecastheader.plannergroupname", "zh-HK", "计划组名称_hk", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),

            // entity.purchaseforecastheader.totalquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.totalquantity", "en-US", "计划总数量_us", "计划总数量（基本单位数量；通常汇总版本 002）"),
            // entity.purchaseforecastheader.totalquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.totalquantity", "ja-JP", "计划总数量_jp", "计划总数量（基本单位数量；通常汇总版本 002）"),
            // entity.purchaseforecastheader.totalquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.totalquantity", "zh-CN", "计划总数量", "计划总数量（基本单位数量；通常汇总版本 002）"),
            // entity.purchaseforecastheader.totalquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.totalquantity", "zh-HK", "计划总数量_hk", "计划总数量（基本单位数量；通常汇总版本 002）"),

            // entity.purchaseforecastheader.totalamount
            new CultureLineSeedItem("entity.purchaseforecastheader.totalamount", "en-US", "计划总金额_us", "计划总金额"),
            // entity.purchaseforecastheader.totalamount
            new CultureLineSeedItem("entity.purchaseforecastheader.totalamount", "ja-JP", "计划总金额_jp", "计划总金额"),
            // entity.purchaseforecastheader.totalamount
            new CultureLineSeedItem("entity.purchaseforecastheader.totalamount", "zh-CN", "计划总金额", "计划总金额"),
            // entity.purchaseforecastheader.totalamount
            new CultureLineSeedItem("entity.purchaseforecastheader.totalamount", "zh-HK", "计划总金额_hk", "计划总金额"),

            // entity.purchaseforecastheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedquantity", "en-US", "已转采购数量_us", "已转采购数量（基本单位数量）"),
            // entity.purchaseforecastheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedquantity", "ja-JP", "已转采购数量_jp", "已转采购数量（基本单位数量）"),
            // entity.purchaseforecastheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedquantity", "zh-CN", "已转采购数量", "已转采购数量（基本单位数量）"),
            // entity.purchaseforecastheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedquantity", "zh-HK", "已转采购数量_hk", "已转采购数量（基本单位数量）"),

            // entity.purchaseforecastheader.convertedamount
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedamount", "en-US", "已转采购金额_us", "已转采购金额"),
            // entity.purchaseforecastheader.convertedamount
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedamount", "ja-JP", "已转采购金额_jp", "已转采购金额"),
            // entity.purchaseforecastheader.convertedamount
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedamount", "zh-CN", "已转采购金额", "已转采购金额"),
            // entity.purchaseforecastheader.convertedamount
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedamount", "zh-HK", "已转采购金额_hk", "已转采购金额"),

            // entity.purchaseforecastheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaseforecastheader.planneddeliverytime", "en-US", "计划交货时间_us", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaseforecastheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaseforecastheader.planneddeliverytime", "ja-JP", "计划交货时间_jp", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaseforecastheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaseforecastheader.planneddeliverytime", "zh-CN", "计划交货时间", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaseforecastheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaseforecastheader.planneddeliverytime", "zh-HK", "计划交货时间_hk", "计划交货时间（天数，整数；默认 30）"),

            // entity.purchaseforecastheader.minorderquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.minorderquantity", "en-US", "最小起订量_us", "最小起订量（基本单位数量，整数）"),
            // entity.purchaseforecastheader.minorderquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（基本单位数量，整数）"),
            // entity.purchaseforecastheader.minorderquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.minorderquantity", "zh-CN", "最小起订量", "最小起订量（基本单位数量，整数）"),
            // entity.purchaseforecastheader.minorderquantity
            new CultureLineSeedItem("entity.purchaseforecastheader.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（基本单位数量，整数）"),

            // entity.purchaseforecastheader.planstatus
            new CultureLineSeedItem("entity.purchaseforecastheader.planstatus", "en-US", "计划状态_us", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.purchaseforecastheader.planstatus
            new CultureLineSeedItem("entity.purchaseforecastheader.planstatus", "ja-JP", "计划状态_jp", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.purchaseforecastheader.planstatus
            new CultureLineSeedItem("entity.purchaseforecastheader.planstatus", "zh-CN", "计划状态", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.purchaseforecastheader.planstatus
            new CultureLineSeedItem("entity.purchaseforecastheader.planstatus", "zh-HK", "计划状态_hk", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),

            // entity.purchaseforecastheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedstatus", "en-US", "转换状态_us", "转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaseforecastheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedstatus", "ja-JP", "转换状态_jp", "转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaseforecastheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedstatus", "zh-CN", "转换状态", "转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaseforecastheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseforecastheader.convertedstatus", "zh-HK", "转换状态_hk", "转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),

            // entity.purchaseforecastheader.plandescription
            new CultureLineSeedItem("entity.purchaseforecastheader.plandescription", "en-US", "计划说明_us", "计划说明"),
            // entity.purchaseforecastheader.plandescription
            new CultureLineSeedItem("entity.purchaseforecastheader.plandescription", "ja-JP", "计划说明_jp", "计划说明"),
            // entity.purchaseforecastheader.plandescription
            new CultureLineSeedItem("entity.purchaseforecastheader.plandescription", "zh-CN", "计划说明", "计划说明"),
            // entity.purchaseforecastheader.plandescription
            new CultureLineSeedItem("entity.purchaseforecastheader.plandescription", "zh-HK", "计划说明_hk", "计划说明"),

            // entity.purchaseforecastheader.lines
            new CultureLineSeedItem("entity.purchaseforecastheader.lines", "en-US", "采购预测明细列表_us", "采购预测明细列表（主子表；一行=财年×月计划量 001/002/增减；维度在主表）"),
            // entity.purchaseforecastheader.lines
            new CultureLineSeedItem("entity.purchaseforecastheader.lines", "ja-JP", "采购预测明细列表_jp", "采购预测明细列表（主子表；一行=财年×月计划量 001/002/增减；维度在主表）"),
            // entity.purchaseforecastheader.lines
            new CultureLineSeedItem("entity.purchaseforecastheader.lines", "zh-CN", "采购预测明细列表", "采购预测明细列表（主子表；一行=财年×月计划量 001/002/增减；维度在主表）"),
            // entity.purchaseforecastheader.lines
            new CultureLineSeedItem("entity.purchaseforecastheader.lines", "zh-HK", "采购预测明细列表_hk", "采购预测明细列表（主子表；一行=财年×月计划量 001/002/增减；维度在主表）"),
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
