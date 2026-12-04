// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Defect
// 文件名称：TaktPcbaInspectionHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPcbaInspectionHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Defect;

/// <summary>
/// TaktPcbaInspectionHeader 实体国际化翻译种子（键前缀 entity.pcbainspectionheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPcbaInspectionHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPcbaInspectionHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 pcbainspectionheader 实体翻译...", tenantCode);

        foreach (var item in GetPcbaInspectionHeaderTranslations())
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

        TaktLogger.Information("TaktPcbaInspectionHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPcbaInspectionHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.pcbainspectionheader._self / entity.pcbainspectionheader.{{field}}；ResourceGroup=Defect；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPcbaInspectionHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.pcbainspectionheader._self
            new CultureLineSeedItem("entity.pcbainspectionheader._self", "en-US", "Pcba Inspection Header Information_us", "实体名称"),
            // entity.pcbainspectionheader._self
            new CultureLineSeedItem("entity.pcbainspectionheader._self", "ja-JP", "PCBA检查日报信息_jp", "实体名称"),
            // entity.pcbainspectionheader._self
            new CultureLineSeedItem("entity.pcbainspectionheader._self", "zh-CN", "PCBA检查日报信息", "实体名称"),
            // entity.pcbainspectionheader._self
            new CultureLineSeedItem("entity.pcbainspectionheader._self", "zh-HK", "PCBA检查日报信息_hk", "实体名称"),

            // entity.pcbainspectionheader.prodcategory
            new CultureLineSeedItem("entity.pcbainspectionheader.prodcategory", "en-US", "生产类别_us", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.pcbainspectionheader.prodcategory
            new CultureLineSeedItem("entity.pcbainspectionheader.prodcategory", "ja-JP", "生产类别_jp", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.pcbainspectionheader.prodcategory
            new CultureLineSeedItem("entity.pcbainspectionheader.prodcategory", "zh-CN", "生产类别", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.pcbainspectionheader.prodcategory
            new CultureLineSeedItem("entity.pcbainspectionheader.prodcategory", "zh-HK", "生产类别_hk", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),

            // entity.pcbainspectionheader.prodordertype
            new CultureLineSeedItem("entity.pcbainspectionheader.prodordertype", "en-US", "工单类别_us", "工单类别（回填：随工单）"),
            // entity.pcbainspectionheader.prodordertype
            new CultureLineSeedItem("entity.pcbainspectionheader.prodordertype", "ja-JP", "工单类别_jp", "工单类别（回填：随工单）"),
            // entity.pcbainspectionheader.prodordertype
            new CultureLineSeedItem("entity.pcbainspectionheader.prodordertype", "zh-CN", "工单类别", "工单类别（回填：随工单）"),
            // entity.pcbainspectionheader.prodordertype
            new CultureLineSeedItem("entity.pcbainspectionheader.prodordertype", "zh-HK", "工单类别_hk", "工单类别（回填：随工单）"),

            // entity.pcbainspectionheader.prodordercode
            new CultureLineSeedItem("entity.pcbainspectionheader.prodordercode", "en-US", "工单号_us", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),
            // entity.pcbainspectionheader.prodordercode
            new CultureLineSeedItem("entity.pcbainspectionheader.prodordercode", "ja-JP", "工单号_jp", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),
            // entity.pcbainspectionheader.prodordercode
            new CultureLineSeedItem("entity.pcbainspectionheader.prodordercode", "zh-CN", "工单号", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),
            // entity.pcbainspectionheader.prodordercode
            new CultureLineSeedItem("entity.pcbainspectionheader.prodordercode", "zh-HK", "工单号_hk", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),

            // entity.pcbainspectionheader.prodorderqty
            new CultureLineSeedItem("entity.pcbainspectionheader.prodorderqty", "en-US", "工单数量_us", "工单数量"),
            // entity.pcbainspectionheader.prodorderqty
            new CultureLineSeedItem("entity.pcbainspectionheader.prodorderqty", "ja-JP", "工单数量_jp", "工单数量"),
            // entity.pcbainspectionheader.prodorderqty
            new CultureLineSeedItem("entity.pcbainspectionheader.prodorderqty", "zh-CN", "工单数量", "工单数量"),
            // entity.pcbainspectionheader.prodorderqty
            new CultureLineSeedItem("entity.pcbainspectionheader.prodorderqty", "zh-HK", "工单数量_hk", "工单数量"),

            // entity.pcbainspectionheader.modelcode
            new CultureLineSeedItem("entity.pcbainspectionheader.modelcode", "en-US", "机种_us", "机种"),
            // entity.pcbainspectionheader.modelcode
            new CultureLineSeedItem("entity.pcbainspectionheader.modelcode", "ja-JP", "机种_jp", "机种"),
            // entity.pcbainspectionheader.modelcode
            new CultureLineSeedItem("entity.pcbainspectionheader.modelcode", "zh-CN", "机种", "机种"),
            // entity.pcbainspectionheader.modelcode
            new CultureLineSeedItem("entity.pcbainspectionheader.modelcode", "zh-HK", "机种_hk", "机种"),

            // entity.pcbainspectionheader.prodbatch
            new CultureLineSeedItem("entity.pcbainspectionheader.prodbatch", "en-US", "批次_us", "批次"),
            // entity.pcbainspectionheader.prodbatch
            new CultureLineSeedItem("entity.pcbainspectionheader.prodbatch", "ja-JP", "批次_jp", "批次"),
            // entity.pcbainspectionheader.prodbatch
            new CultureLineSeedItem("entity.pcbainspectionheader.prodbatch", "zh-CN", "批次", "批次"),
            // entity.pcbainspectionheader.prodbatch
            new CultureLineSeedItem("entity.pcbainspectionheader.prodbatch", "zh-HK", "批次_hk", "批次"),

            // entity.pcbainspectionheader.materialcode
            new CultureLineSeedItem("entity.pcbainspectionheader.materialcode", "en-US", "物料编码_us", "物料编码"),
            // entity.pcbainspectionheader.materialcode
            new CultureLineSeedItem("entity.pcbainspectionheader.materialcode", "ja-JP", "物料编码_jp", "物料编码"),
            // entity.pcbainspectionheader.materialcode
            new CultureLineSeedItem("entity.pcbainspectionheader.materialcode", "zh-CN", "物料编码", "物料编码"),
            // entity.pcbainspectionheader.materialcode
            new CultureLineSeedItem("entity.pcbainspectionheader.materialcode", "zh-HK", "物料编码_hk", "物料编码"),

            // entity.pcbainspectionheader.pcbainspectiondetails
            new CultureLineSeedItem("entity.pcbainspectionheader.pcbainspectiondetails", "en-US", "PCBA检查明细列表_us", "PCBA检查明细列表"),
            // entity.pcbainspectionheader.pcbainspectiondetails
            new CultureLineSeedItem("entity.pcbainspectionheader.pcbainspectiondetails", "ja-JP", "PCBA检查明细列表_jp", "PCBA检查明细列表"),
            // entity.pcbainspectionheader.pcbainspectiondetails
            new CultureLineSeedItem("entity.pcbainspectionheader.pcbainspectiondetails", "zh-CN", "PCBA检查明细列表", "PCBA检查明细列表"),
            // entity.pcbainspectionheader.pcbainspectiondetails
            new CultureLineSeedItem("entity.pcbainspectionheader.pcbainspectiondetails", "zh-HK", "PCBA检查明细列表_hk", "PCBA检查明细列表"),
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
        cultureLine.ResourceGroup = "Defect";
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
