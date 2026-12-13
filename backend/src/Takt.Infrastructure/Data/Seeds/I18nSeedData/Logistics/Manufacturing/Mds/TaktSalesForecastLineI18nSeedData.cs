// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastLineI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesForecastLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSalesForecastLine 实体国际化翻译种子（键前缀 entity.salesforecastline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesForecastLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesForecastLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesforecastline 实体翻译...", tenantCode);

        foreach (var item in GetSalesForecastLineTranslations())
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

        TaktLogger.Information("TaktSalesForecastLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesForecastLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesforecastline._self / entity.salesforecastline.{{field}}；ResourceGroup=Mds；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesForecastLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesforecastline._self
            new CultureLineSeedItem("entity.salesforecastline._self", "en-US", "Sales Forecast Line Information_us", "实体名称"),
            // entity.salesforecastline._self
            new CultureLineSeedItem("entity.salesforecastline._self", "ja-JP", "销售预测明细信息_jp", "实体名称"),
            // entity.salesforecastline._self
            new CultureLineSeedItem("entity.salesforecastline._self", "zh-CN", "销售预测明细信息", "实体名称"),
            // entity.salesforecastline._self
            new CultureLineSeedItem("entity.salesforecastline._self", "zh-HK", "销售预测明细信息_hk", "实体名称"),

            // entity.salesforecastline.salesforecastheaderid
            new CultureLineSeedItem("entity.salesforecastline.salesforecastheaderid", "en-US", "销售预测ID_us", "销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.salesforecastline.salesforecastheaderid
            new CultureLineSeedItem("entity.salesforecastline.salesforecastheaderid", "ja-JP", "销售预测ID_jp", "销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.salesforecastline.salesforecastheaderid
            new CultureLineSeedItem("entity.salesforecastline.salesforecastheaderid", "zh-CN", "销售预测ID", "销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.salesforecastline.salesforecastheaderid
            new CultureLineSeedItem("entity.salesforecastline.salesforecastheaderid", "zh-HK", "销售预测ID_hk", "销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.salesforecastline.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastline.salesforecastcode", "en-US", "销售预测编码_us", "销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）"),
            // entity.salesforecastline.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastline.salesforecastcode", "ja-JP", "销售预测编码_jp", "销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）"),
            // entity.salesforecastline.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastline.salesforecastcode", "zh-CN", "销售预测编码", "销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）"),
            // entity.salesforecastline.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastline.salesforecastcode", "zh-HK", "销售预测编码_hk", "销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）"),

            // entity.salesforecastline.linenumber
            new CultureLineSeedItem("entity.salesforecastline.linenumber", "en-US", "行号_us", "行号（固定步长=10）"),
            // entity.salesforecastline.linenumber
            new CultureLineSeedItem("entity.salesforecastline.linenumber", "ja-JP", "行号_jp", "行号（固定步长=10）"),
            // entity.salesforecastline.linenumber
            new CultureLineSeedItem("entity.salesforecastline.linenumber", "zh-CN", "行号", "行号（固定步长=10）"),
            // entity.salesforecastline.linenumber
            new CultureLineSeedItem("entity.salesforecastline.linenumber", "zh-HK", "行号_hk", "行号（固定步长=10）"),

            // entity.salesforecastline.productcategorycode
            new CultureLineSeedItem("entity.salesforecastline.productcategorycode", "en-US", "产品类别_us", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）"),
            // entity.salesforecastline.productcategorycode
            new CultureLineSeedItem("entity.salesforecastline.productcategorycode", "ja-JP", "产品类别_jp", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）"),
            // entity.salesforecastline.productcategorycode
            new CultureLineSeedItem("entity.salesforecastline.productcategorycode", "zh-CN", "产品类别", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）"),
            // entity.salesforecastline.productcategorycode
            new CultureLineSeedItem("entity.salesforecastline.productcategorycode", "zh-HK", "产品类别_hk", "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）"),

            // entity.salesforecastline.profitcentercode
            new CultureLineSeedItem("entity.salesforecastline.profitcentercode", "en-US", "利润中心_us", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesforecastline.profitcentercode
            new CultureLineSeedItem("entity.salesforecastline.profitcentercode", "ja-JP", "利润中心_jp", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesforecastline.profitcentercode
            new CultureLineSeedItem("entity.salesforecastline.profitcentercode", "zh-CN", "利润中心", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),
            // entity.salesforecastline.profitcentercode
            new CultureLineSeedItem("entity.salesforecastline.profitcentercode", "zh-HK", "利润中心_hk", "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）"),

            // entity.salesforecastline.modelcode
            new CultureLineSeedItem("entity.salesforecastline.modelcode", "en-US", "机种编码_us", "机种编码"),
            // entity.salesforecastline.modelcode
            new CultureLineSeedItem("entity.salesforecastline.modelcode", "ja-JP", "机种编码_jp", "机种编码"),
            // entity.salesforecastline.modelcode
            new CultureLineSeedItem("entity.salesforecastline.modelcode", "zh-CN", "机种编码", "机种编码"),
            // entity.salesforecastline.modelcode
            new CultureLineSeedItem("entity.salesforecastline.modelcode", "zh-HK", "机种编码_hk", "机种编码"),

            // entity.salesforecastline.materialcode
            new CultureLineSeedItem("entity.salesforecastline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),
            // entity.salesforecastline.materialcode
            new CultureLineSeedItem("entity.salesforecastline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),
            // entity.salesforecastline.materialcode
            new CultureLineSeedItem("entity.salesforecastline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),
            // entity.salesforecastline.materialcode
            new CultureLineSeedItem("entity.salesforecastline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),

            // entity.salesforecastline.materialdescription
            new CultureLineSeedItem("entity.salesforecastline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.salesforecastline.materialdescription
            new CultureLineSeedItem("entity.salesforecastline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.salesforecastline.materialdescription
            new CultureLineSeedItem("entity.salesforecastline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.salesforecastline.materialdescription
            new CultureLineSeedItem("entity.salesforecastline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),

            // entity.salesforecastline.planquantity
            new CultureLineSeedItem("entity.salesforecastline.planquantity", "en-US", "预测数量_us", "预测数量（本主表财年、计划月份下的销售数量）"),
            // entity.salesforecastline.planquantity
            new CultureLineSeedItem("entity.salesforecastline.planquantity", "ja-JP", "预测数量_jp", "预测数量（本主表财年、计划月份下的销售数量）"),
            // entity.salesforecastline.planquantity
            new CultureLineSeedItem("entity.salesforecastline.planquantity", "zh-CN", "预测数量", "预测数量（本主表财年、计划月份下的销售数量）"),
            // entity.salesforecastline.planquantity
            new CultureLineSeedItem("entity.salesforecastline.planquantity", "zh-HK", "预测数量_hk", "预测数量（本主表财年、计划月份下的销售数量）"),

            // entity.salesforecastline.planquantitydelta
            new CultureLineSeedItem("entity.salesforecastline.planquantitydelta", "en-US", "预测增减_us", "预测增减（本版本数量减上一版本同物料数量）"),
            // entity.salesforecastline.planquantitydelta
            new CultureLineSeedItem("entity.salesforecastline.planquantitydelta", "ja-JP", "预测增减_jp", "预测增减（本版本数量减上一版本同物料数量）"),
            // entity.salesforecastline.planquantitydelta
            new CultureLineSeedItem("entity.salesforecastline.planquantitydelta", "zh-CN", "预测增减", "预测增减（本版本数量减上一版本同物料数量）"),
            // entity.salesforecastline.planquantitydelta
            new CultureLineSeedItem("entity.salesforecastline.planquantitydelta", "zh-HK", "预测增减_hk", "预测增减（本版本数量减上一版本同物料数量）"),

            // entity.salesforecastline.isobsolete
            new CultureLineSeedItem("entity.salesforecastline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesforecastline.isobsolete
            new CultureLineSeedItem("entity.salesforecastline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesforecastline.isobsolete
            new CultureLineSeedItem("entity.salesforecastline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.salesforecastline.isobsolete
            new CultureLineSeedItem("entity.salesforecastline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
