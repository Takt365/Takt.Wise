// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesForecastHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds;

/// <summary>
/// TaktSalesForecastHeader 实体国际化翻译种子（键前缀 entity.salesforecastheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesForecastHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesForecastHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesforecastheader 实体翻译...", tenantCode);

        foreach (var item in GetSalesForecastHeaderTranslations())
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

        TaktLogger.Information("TaktSalesForecastHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesForecastHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesforecastheader._self / entity.salesforecastheader.{{field}}；ResourceGroup=Mds；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesForecastHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesforecastheader._self
            new CultureLineSeedItem("entity.salesforecastheader._self", "en-US", "Sales Forecast Header Information_us", "实体名称"),
            // entity.salesforecastheader._self
            new CultureLineSeedItem("entity.salesforecastheader._self", "ja-JP", "Takt销售预测信息_jp", "实体名称"),
            // entity.salesforecastheader._self
            new CultureLineSeedItem("entity.salesforecastheader._self", "zh-CN", "Takt销售预测信息", "实体名称"),
            // entity.salesforecastheader._self
            new CultureLineSeedItem("entity.salesforecastheader._self", "zh-HK", "Takt销售预测信息_hk", "实体名称"),

            // entity.salesforecastheader.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastheader.salesforecastcode", "en-US", "销售预测编码_us", "销售预测编码（租户+公司+工厂内与接收版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测）"),
            // entity.salesforecastheader.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastheader.salesforecastcode", "ja-JP", "销售预测编码_jp", "销售预测编码（租户+公司+工厂内与接收版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测）"),
            // entity.salesforecastheader.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastheader.salesforecastcode", "zh-CN", "销售预测编码", "销售预测编码（租户+公司+工厂内与接收版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测）"),
            // entity.salesforecastheader.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastheader.salesforecastcode", "zh-HK", "销售预测编码_hk", "销售预测编码（租户+公司+工厂内与接收版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测）"),

            // entity.salesforecastheader.plandate
            new CultureLineSeedItem("entity.salesforecastheader.plandate", "en-US", "计划编制日期_us", "计划编制日期（客户侧业务计划日；与接收日期分离）"),
            // entity.salesforecastheader.plandate
            new CultureLineSeedItem("entity.salesforecastheader.plandate", "ja-JP", "计划编制日期_jp", "计划编制日期（客户侧业务计划日；与接收日期分离）"),
            // entity.salesforecastheader.plandate
            new CultureLineSeedItem("entity.salesforecastheader.plandate", "zh-CN", "计划编制日期", "计划编制日期（客户侧业务计划日；与接收日期分离）"),
            // entity.salesforecastheader.plandate
            new CultureLineSeedItem("entity.salesforecastheader.plandate", "zh-HK", "计划编制日期_hk", "计划编制日期（客户侧业务计划日；与接收日期分离）"),

            // entity.salesforecastheader.receivedate
            new CultureLineSeedItem("entity.salesforecastheader.receivedate", "en-US", "接收日期_us", "接收日期（我方收到该版客户销售预测的日期）"),
            // entity.salesforecastheader.receivedate
            new CultureLineSeedItem("entity.salesforecastheader.receivedate", "ja-JP", "接收日期_jp", "接收日期（我方收到该版客户销售预测的日期）"),
            // entity.salesforecastheader.receivedate
            new CultureLineSeedItem("entity.salesforecastheader.receivedate", "zh-CN", "接收日期", "接收日期（我方收到该版客户销售预测的日期）"),
            // entity.salesforecastheader.receivedate
            new CultureLineSeedItem("entity.salesforecastheader.receivedate", "zh-HK", "接收日期_hk", "接收日期（我方收到该版客户销售预测的日期）"),

            // entity.salesforecastheader.receiveversionno
            new CultureLineSeedItem("entity.salesforecastheader.receiveversionno", "en-US", "接收版本号_us", "接收版本号（同工厂+预测编码下递增；从 1 起）"),
            // entity.salesforecastheader.receiveversionno
            new CultureLineSeedItem("entity.salesforecastheader.receiveversionno", "ja-JP", "接收版本号_jp", "接收版本号（同工厂+预测编码下递增；从 1 起）"),
            // entity.salesforecastheader.receiveversionno
            new CultureLineSeedItem("entity.salesforecastheader.receiveversionno", "zh-CN", "接收版本号", "接收版本号（同工厂+预测编码下递增；从 1 起）"),
            // entity.salesforecastheader.receiveversionno
            new CultureLineSeedItem("entity.salesforecastheader.receiveversionno", "zh-HK", "接收版本号_hk", "接收版本号（同工厂+预测编码下递增；从 1 起）"),

            // entity.salesforecastheader.salesproduct
            new CultureLineSeedItem("entity.salesforecastheader.salesproduct", "en-US", "产品_us", "产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）"),
            // entity.salesforecastheader.salesproduct
            new CultureLineSeedItem("entity.salesforecastheader.salesproduct", "ja-JP", "产品_jp", "产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）"),
            // entity.salesforecastheader.salesproduct
            new CultureLineSeedItem("entity.salesforecastheader.salesproduct", "zh-CN", "产品", "产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）"),
            // entity.salesforecastheader.salesproduct
            new CultureLineSeedItem("entity.salesforecastheader.salesproduct", "zh-HK", "产品_hk", "产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）"),

            // entity.salesforecastheader.productcategorycode
            new CultureLineSeedItem("entity.salesforecastheader.productcategorycode", "en-US", "产品类别_us", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD；四阶第 2 层）"),
            // entity.salesforecastheader.productcategorycode
            new CultureLineSeedItem("entity.salesforecastheader.productcategorycode", "ja-JP", "产品类别_jp", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD；四阶第 2 层）"),
            // entity.salesforecastheader.productcategorycode
            new CultureLineSeedItem("entity.salesforecastheader.productcategorycode", "zh-CN", "产品类别", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD；四阶第 2 层）"),
            // entity.salesforecastheader.productcategorycode
            new CultureLineSeedItem("entity.salesforecastheader.productcategorycode", "zh-HK", "产品类别_hk", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD；四阶第 2 层）"),

            // entity.salesforecastheader.profitcentercode
            new CultureLineSeedItem("entity.salesforecastheader.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）"),
            // entity.salesforecastheader.profitcentercode
            new CultureLineSeedItem("entity.salesforecastheader.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）"),
            // entity.salesforecastheader.profitcentercode
            new CultureLineSeedItem("entity.salesforecastheader.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）"),
            // entity.salesforecastheader.profitcentercode
            new CultureLineSeedItem("entity.salesforecastheader.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）"),

            // entity.salesforecastheader.modelcode
            new CultureLineSeedItem("entity.salesforecastheader.modelcode", "en-US", "机种编码_us", "机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）"),
            // entity.salesforecastheader.modelcode
            new CultureLineSeedItem("entity.salesforecastheader.modelcode", "ja-JP", "机种编码_jp", "机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）"),
            // entity.salesforecastheader.modelcode
            new CultureLineSeedItem("entity.salesforecastheader.modelcode", "zh-CN", "机种编码", "机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）"),
            // entity.salesforecastheader.modelcode
            new CultureLineSeedItem("entity.salesforecastheader.modelcode", "zh-HK", "机种编码_hk", "机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）"),

            // entity.salesforecastheader.materialcode
            new CultureLineSeedItem("entity.salesforecastheader.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）"),
            // entity.salesforecastheader.materialcode
            new CultureLineSeedItem("entity.salesforecastheader.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）"),
            // entity.salesforecastheader.materialcode
            new CultureLineSeedItem("entity.salesforecastheader.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）"),
            // entity.salesforecastheader.materialcode
            new CultureLineSeedItem("entity.salesforecastheader.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）"),

            // entity.salesforecastheader.materialdescription
            new CultureLineSeedItem("entity.salesforecastheader.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesforecastheader.materialdescription
            new CultureLineSeedItem("entity.salesforecastheader.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesforecastheader.materialdescription
            new CultureLineSeedItem("entity.salesforecastheader.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesforecastheader.materialdescription
            new CultureLineSeedItem("entity.salesforecastheader.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.salesforecastheader.plannedbatch
            new CultureLineSeedItem("entity.salesforecastheader.plannedbatch", "en-US", "计划批次_us", "计划批次（转入 MDS 后沿计划链下传，正式工单写入 ProdBatch）"),
            // entity.salesforecastheader.plannedbatch
            new CultureLineSeedItem("entity.salesforecastheader.plannedbatch", "ja-JP", "计划批次_jp", "计划批次（转入 MDS 后沿计划链下传，正式工单写入 ProdBatch）"),
            // entity.salesforecastheader.plannedbatch
            new CultureLineSeedItem("entity.salesforecastheader.plannedbatch", "zh-CN", "计划批次", "计划批次（转入 MDS 后沿计划链下传，正式工单写入 ProdBatch）"),
            // entity.salesforecastheader.plannedbatch
            new CultureLineSeedItem("entity.salesforecastheader.plannedbatch", "zh-HK", "计划批次_hk", "计划批次（转入 MDS 后沿计划链下传，正式工单写入 ProdBatch）"),

            // entity.salesforecastheader.customercode
            new CultureLineSeedItem("entity.salesforecastheader.customercode", "en-US", "客户编码_us", "客户编码（选项 TaktCustomers/options；汇总计划时可为空，DictValue=Id）"),
            // entity.salesforecastheader.customercode
            new CultureLineSeedItem("entity.salesforecastheader.customercode", "ja-JP", "客户编码_jp", "客户编码（选项 TaktCustomers/options；汇总计划时可为空，DictValue=Id）"),
            // entity.salesforecastheader.customercode
            new CultureLineSeedItem("entity.salesforecastheader.customercode", "zh-CN", "客户编码", "客户编码（选项 TaktCustomers/options；汇总计划时可为空，DictValue=Id）"),
            // entity.salesforecastheader.customercode
            new CultureLineSeedItem("entity.salesforecastheader.customercode", "zh-HK", "客户编码_hk", "客户编码（选项 TaktCustomers/options；汇总计划时可为空，DictValue=Id）"),

            // entity.salesforecastheader.customername1
            new CultureLineSeedItem("entity.salesforecastheader.customername1", "en-US", "客户名称1_us", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.salesforecastheader.customername1
            new CultureLineSeedItem("entity.salesforecastheader.customername1", "ja-JP", "客户名称1_jp", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.salesforecastheader.customername1
            new CultureLineSeedItem("entity.salesforecastheader.customername1", "zh-CN", "客户名称1", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.salesforecastheader.customername1
            new CultureLineSeedItem("entity.salesforecastheader.customername1", "zh-HK", "客户名称1_hk", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),

            // entity.salesforecastheader.plannergroupcode
            new CultureLineSeedItem("entity.salesforecastheader.plannergroupcode", "en-US", "计划组编码_us", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.salesforecastheader.plannergroupcode
            new CultureLineSeedItem("entity.salesforecastheader.plannergroupcode", "ja-JP", "计划组编码_jp", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.salesforecastheader.plannergroupcode
            new CultureLineSeedItem("entity.salesforecastheader.plannergroupcode", "zh-CN", "计划组编码", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.salesforecastheader.plannergroupcode
            new CultureLineSeedItem("entity.salesforecastheader.plannergroupcode", "zh-HK", "计划组编码_hk", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),

            // entity.salesforecastheader.plannergroupname
            new CultureLineSeedItem("entity.salesforecastheader.plannergroupname", "en-US", "计划组名称_us", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.salesforecastheader.plannergroupname
            new CultureLineSeedItem("entity.salesforecastheader.plannergroupname", "ja-JP", "计划组名称_jp", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.salesforecastheader.plannergroupname
            new CultureLineSeedItem("entity.salesforecastheader.plannergroupname", "zh-CN", "计划组名称", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.salesforecastheader.plannergroupname
            new CultureLineSeedItem("entity.salesforecastheader.plannergroupname", "zh-HK", "计划组名称_hk", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),

            // entity.salesforecastheader.totalquantity
            new CultureLineSeedItem("entity.salesforecastheader.totalquantity", "en-US", "计划总数量_us", "计划总数量（各月最新版本数量之和）"),
            // entity.salesforecastheader.totalquantity
            new CultureLineSeedItem("entity.salesforecastheader.totalquantity", "ja-JP", "计划总数量_jp", "计划总数量（各月最新版本数量之和）"),
            // entity.salesforecastheader.totalquantity
            new CultureLineSeedItem("entity.salesforecastheader.totalquantity", "zh-CN", "计划总数量", "计划总数量（各月最新版本数量之和）"),
            // entity.salesforecastheader.totalquantity
            new CultureLineSeedItem("entity.salesforecastheader.totalquantity", "zh-HK", "计划总数量_hk", "计划总数量（各月最新版本数量之和）"),

            // entity.salesforecastheader.totalamount
            new CultureLineSeedItem("entity.salesforecastheader.totalamount", "en-US", "计划总金额_us", "计划总金额"),
            // entity.salesforecastheader.totalamount
            new CultureLineSeedItem("entity.salesforecastheader.totalamount", "ja-JP", "计划总金额_jp", "计划总金额"),
            // entity.salesforecastheader.totalamount
            new CultureLineSeedItem("entity.salesforecastheader.totalamount", "zh-CN", "计划总金额", "计划总金额"),
            // entity.salesforecastheader.totalamount
            new CultureLineSeedItem("entity.salesforecastheader.totalamount", "zh-HK", "计划总金额_hk", "计划总金额"),

            // entity.salesforecastheader.convertedquantity
            new CultureLineSeedItem("entity.salesforecastheader.convertedquantity", "en-US", "已转生产销售数量_us", "已转生产/销售数量（基本单位数量）"),
            // entity.salesforecastheader.convertedquantity
            new CultureLineSeedItem("entity.salesforecastheader.convertedquantity", "ja-JP", "已转生产销售数量_jp", "已转生产/销售数量（基本单位数量）"),
            // entity.salesforecastheader.convertedquantity
            new CultureLineSeedItem("entity.salesforecastheader.convertedquantity", "zh-CN", "已转生产销售数量", "已转生产/销售数量（基本单位数量）"),
            // entity.salesforecastheader.convertedquantity
            new CultureLineSeedItem("entity.salesforecastheader.convertedquantity", "zh-HK", "已转生产销售数量_hk", "已转生产/销售数量（基本单位数量）"),

            // entity.salesforecastheader.convertedamount
            new CultureLineSeedItem("entity.salesforecastheader.convertedamount", "en-US", "已转生产销售金额_us", "已转生产/销售金额"),
            // entity.salesforecastheader.convertedamount
            new CultureLineSeedItem("entity.salesforecastheader.convertedamount", "ja-JP", "已转生产销售金额_jp", "已转生产/销售金额"),
            // entity.salesforecastheader.convertedamount
            new CultureLineSeedItem("entity.salesforecastheader.convertedamount", "zh-CN", "已转生产销售金额", "已转生产/销售金额"),
            // entity.salesforecastheader.convertedamount
            new CultureLineSeedItem("entity.salesforecastheader.convertedamount", "zh-HK", "已转生产销售金额_hk", "已转生产/销售金额"),

            // entity.salesforecastheader.plannedproductiontime
            new CultureLineSeedItem("entity.salesforecastheader.plannedproductiontime", "en-US", "计划生产时间_us", "计划生产时间（天数，整数）"),
            // entity.salesforecastheader.plannedproductiontime
            new CultureLineSeedItem("entity.salesforecastheader.plannedproductiontime", "ja-JP", "计划生产时间_jp", "计划生产时间（天数，整数）"),
            // entity.salesforecastheader.plannedproductiontime
            new CultureLineSeedItem("entity.salesforecastheader.plannedproductiontime", "zh-CN", "计划生产时间", "计划生产时间（天数，整数）"),
            // entity.salesforecastheader.plannedproductiontime
            new CultureLineSeedItem("entity.salesforecastheader.plannedproductiontime", "zh-HK", "计划生产时间_hk", "计划生产时间（天数，整数）"),
// entity.salesforecastheader.planstatus
            new CultureLineSeedItem("entity.salesforecastheader.planstatus", "en-US", "计划状态_us", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.salesforecastheader.planstatus
            new CultureLineSeedItem("entity.salesforecastheader.planstatus", "ja-JP", "计划状态_jp", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.salesforecastheader.planstatus
            new CultureLineSeedItem("entity.salesforecastheader.planstatus", "zh-CN", "计划状态", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.salesforecastheader.planstatus
            new CultureLineSeedItem("entity.salesforecastheader.planstatus", "zh-HK", "计划状态_hk", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),

            // entity.salesforecastheader.convertedstatus
            new CultureLineSeedItem("entity.salesforecastheader.convertedstatus", "en-US", "转单状态_us", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.salesforecastheader.convertedstatus
            new CultureLineSeedItem("entity.salesforecastheader.convertedstatus", "ja-JP", "转单状态_jp", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.salesforecastheader.convertedstatus
            new CultureLineSeedItem("entity.salesforecastheader.convertedstatus", "zh-CN", "转单状态", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.salesforecastheader.convertedstatus
            new CultureLineSeedItem("entity.salesforecastheader.convertedstatus", "zh-HK", "转单状态_hk", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),

            // entity.salesforecastheader.plandescription
            new CultureLineSeedItem("entity.salesforecastheader.plandescription", "en-US", "计划说明_us", "计划说明"),
            // entity.salesforecastheader.plandescription
            new CultureLineSeedItem("entity.salesforecastheader.plandescription", "ja-JP", "计划说明_jp", "计划说明"),
            // entity.salesforecastheader.plandescription
            new CultureLineSeedItem("entity.salesforecastheader.plandescription", "zh-CN", "计划说明", "计划说明"),
            // entity.salesforecastheader.plandescription
            new CultureLineSeedItem("entity.salesforecastheader.plandescription", "zh-HK", "计划说明_hk", "计划说明"),

            // entity.salesforecastheader.lines
            new CultureLineSeedItem("entity.salesforecastheader.lines", "en-US", "销售预测明细列表_us", "销售预测明细列表（主子表；一行=财年×月×版本，版本号 1～20；维度在主表）"),
            // entity.salesforecastheader.lines
            new CultureLineSeedItem("entity.salesforecastheader.lines", "ja-JP", "销售预测明细列表_jp", "销售预测明细列表（主子表；一行=财年×月×版本，版本号 1～20；维度在主表）"),
            // entity.salesforecastheader.lines
            new CultureLineSeedItem("entity.salesforecastheader.lines", "zh-CN", "销售预测明细列表", "销售预测明细列表（主子表；一行=财年×月×版本，版本号 1～20；维度在主表）"),
            // entity.salesforecastheader.lines
            new CultureLineSeedItem("entity.salesforecastheader.lines", "zh-HK", "销售预测明细列表_hk", "销售预测明细列表（主子表；一行=财年×月×版本，版本号 1～20；维度在主表）"),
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
        cultureLine.ResourceGroup = "Mds";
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
