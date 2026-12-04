// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Controlling
// 文件名称：TaktMaterialCostI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMaterialCost 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Controlling;

/// <summary>
/// TaktMaterialCost 实体国际化翻译种子（键前缀 entity.materialcost.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMaterialCostI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMaterialCost 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 materialcost 实体翻译...", tenantCode);

        foreach (var item in GetMaterialCostTranslations())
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

        TaktLogger.Information("TaktMaterialCost 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMaterialCost 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.materialcost._self / entity.materialcost.{{field}}；ResourceGroup=Controlling；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMaterialCostTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.materialcost._self
            new CultureLineSeedItem("entity.materialcost._self", "en-US", "Material Cost Information_us", "实体名称"),
            // entity.materialcost._self
            new CultureLineSeedItem("entity.materialcost._self", "ja-JP", "材料费表信息_jp", "实体名称"),
            // entity.materialcost._self
            new CultureLineSeedItem("entity.materialcost._self", "zh-CN", "材料费表信息", "实体名称"),
            // entity.materialcost._self
            new CultureLineSeedItem("entity.materialcost._self", "zh-HK", "材料费表信息_hk", "实体名称"),

            // entity.materialcost.periodcode
            new CultureLineSeedItem("entity.materialcost.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM）"),
            // entity.materialcost.periodcode
            new CultureLineSeedItem("entity.materialcost.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM）"),
            // entity.materialcost.periodcode
            new CultureLineSeedItem("entity.materialcost.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM）"),
            // entity.materialcost.periodcode
            new CultureLineSeedItem("entity.materialcost.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM）"),

            // entity.materialcost.customercode
            new CultureLineSeedItem("entity.materialcost.customercode", "en-US", "客户编码_us", "客户编码"),
            // entity.materialcost.customercode
            new CultureLineSeedItem("entity.materialcost.customercode", "ja-JP", "客户编码_jp", "客户编码"),
            // entity.materialcost.customercode
            new CultureLineSeedItem("entity.materialcost.customercode", "zh-CN", "客户编码", "客户编码"),
            // entity.materialcost.customercode
            new CultureLineSeedItem("entity.materialcost.customercode", "zh-HK", "客户编码_hk", "客户编码"),

            // entity.materialcost.profitcentercode
            new CultureLineSeedItem("entity.materialcost.profitcentercode", "en-US", "利润中心_us", "利润中心编码"),
            // entity.materialcost.profitcentercode
            new CultureLineSeedItem("entity.materialcost.profitcentercode", "ja-JP", "利润中心_jp", "利润中心编码"),
            // entity.materialcost.profitcentercode
            new CultureLineSeedItem("entity.materialcost.profitcentercode", "zh-CN", "利润中心", "利润中心编码"),
            // entity.materialcost.profitcentercode
            new CultureLineSeedItem("entity.materialcost.profitcentercode", "zh-HK", "利润中心_hk", "利润中心编码"),

            // entity.materialcost.modelcode
            new CultureLineSeedItem("entity.materialcost.modelcode", "en-US", "机种编码_us", "机种编码"),
            // entity.materialcost.modelcode
            new CultureLineSeedItem("entity.materialcost.modelcode", "ja-JP", "机种编码_jp", "机种编码"),
            // entity.materialcost.modelcode
            new CultureLineSeedItem("entity.materialcost.modelcode", "zh-CN", "机种编码", "机种编码"),
            // entity.materialcost.modelcode
            new CultureLineSeedItem("entity.materialcost.modelcode", "zh-HK", "机种编码_hk", "机种编码"),

            // entity.materialcost.materialcode
            new CultureLineSeedItem("entity.materialcost.materialcode", "en-US", "物料编码_us", "物料编码（本厂物料编码）"),
            // entity.materialcost.materialcode
            new CultureLineSeedItem("entity.materialcost.materialcode", "ja-JP", "物料编码_jp", "物料编码（本厂物料编码）"),
            // entity.materialcost.materialcode
            new CultureLineSeedItem("entity.materialcost.materialcode", "zh-CN", "物料编码", "物料编码（本厂物料编码）"),
            // entity.materialcost.materialcode
            new CultureLineSeedItem("entity.materialcost.materialcode", "zh-HK", "物料编码_hk", "物料编码（本厂物料编码）"),

            // entity.materialcost.materialdescription
            new CultureLineSeedItem("entity.materialcost.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.materialcost.materialdescription
            new CultureLineSeedItem("entity.materialcost.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.materialcost.materialdescription
            new CultureLineSeedItem("entity.materialcost.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),
            // entity.materialcost.materialdescription
            new CultureLineSeedItem("entity.materialcost.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）"),

            // entity.materialcost.materialtype
            new CultureLineSeedItem("entity.materialcost.materialtype", "en-US", "物料类型_us", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),
            // entity.materialcost.materialtype
            new CultureLineSeedItem("entity.materialcost.materialtype", "ja-JP", "物料类型_jp", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),
            // entity.materialcost.materialtype
            new CultureLineSeedItem("entity.materialcost.materialtype", "zh-CN", "物料类型", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),
            // entity.materialcost.materialtype
            new CultureLineSeedItem("entity.materialcost.materialtype", "zh-HK", "物料类型_hk", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）"),

            // entity.materialcost.discontinuedstatus
            new CultureLineSeedItem("entity.materialcost.discontinuedstatus", "en-US", "停产状态_us", "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）"),
            // entity.materialcost.discontinuedstatus
            new CultureLineSeedItem("entity.materialcost.discontinuedstatus", "ja-JP", "停产状态_jp", "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）"),
            // entity.materialcost.discontinuedstatus
            new CultureLineSeedItem("entity.materialcost.discontinuedstatus", "zh-CN", "停产状态", "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）"),
            // entity.materialcost.discontinuedstatus
            new CultureLineSeedItem("entity.materialcost.discontinuedstatus", "zh-HK", "停产状态_hk", "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）"),

            // entity.materialcost.transactionquantity
            new CultureLineSeedItem("entity.materialcost.transactionquantity", "en-US", "交易数量_us", "交易数量"),
            // entity.materialcost.transactionquantity
            new CultureLineSeedItem("entity.materialcost.transactionquantity", "ja-JP", "交易数量_jp", "交易数量"),
            // entity.materialcost.transactionquantity
            new CultureLineSeedItem("entity.materialcost.transactionquantity", "zh-CN", "交易数量", "交易数量"),
            // entity.materialcost.transactionquantity
            new CultureLineSeedItem("entity.materialcost.transactionquantity", "zh-HK", "交易数量_hk", "交易数量"),

            // entity.materialcost.transactionamount
            new CultureLineSeedItem("entity.materialcost.transactionamount", "en-US", "交易金额_us", "交易金额"),
            // entity.materialcost.transactionamount
            new CultureLineSeedItem("entity.materialcost.transactionamount", "ja-JP", "交易金额_jp", "交易金额"),
            // entity.materialcost.transactionamount
            new CultureLineSeedItem("entity.materialcost.transactionamount", "zh-CN", "交易金额", "交易金额"),
            // entity.materialcost.transactionamount
            new CultureLineSeedItem("entity.materialcost.transactionamount", "zh-HK", "交易金额_hk", "交易金额"),

            // entity.materialcost.unitbomcost
            new CultureLineSeedItem("entity.materialcost.unitbomcost", "en-US", "单位BOM成本_us", "单位BOM成本"),
            // entity.materialcost.unitbomcost
            new CultureLineSeedItem("entity.materialcost.unitbomcost", "ja-JP", "单位BOM成本_jp", "单位BOM成本"),
            // entity.materialcost.unitbomcost
            new CultureLineSeedItem("entity.materialcost.unitbomcost", "zh-CN", "单位BOM成本", "单位BOM成本"),
            // entity.materialcost.unitbomcost
            new CultureLineSeedItem("entity.materialcost.unitbomcost", "zh-HK", "单位BOM成本_hk", "单位BOM成本"),

            // entity.materialcost.totalmaterialcost
            new CultureLineSeedItem("entity.materialcost.totalmaterialcost", "en-US", "总材料费_us", "总材料费"),
            // entity.materialcost.totalmaterialcost
            new CultureLineSeedItem("entity.materialcost.totalmaterialcost", "ja-JP", "总材料费_jp", "总材料费"),
            // entity.materialcost.totalmaterialcost
            new CultureLineSeedItem("entity.materialcost.totalmaterialcost", "zh-CN", "总材料费", "总材料费"),
            // entity.materialcost.totalmaterialcost
            new CultureLineSeedItem("entity.materialcost.totalmaterialcost", "zh-HK", "总材料费_hk", "总材料费"),

            // entity.materialcost.rate
            new CultureLineSeedItem("entity.materialcost.rate", "en-US", "材料费比率_us", "材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）"),
            // entity.materialcost.rate
            new CultureLineSeedItem("entity.materialcost.rate", "ja-JP", "材料费比率_jp", "材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）"),
            // entity.materialcost.rate
            new CultureLineSeedItem("entity.materialcost.rate", "zh-CN", "材料费比率", "材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）"),
            // entity.materialcost.rate
            new CultureLineSeedItem("entity.materialcost.rate", "zh-HK", "材料费比率_hk", "材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）"),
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
        cultureLine.ResourceGroup = "Controlling";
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
