// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Defect
// 文件名称：TaktPcbaRepairHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPcbaRepairHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPcbaRepairHeader 实体国际化翻译种子（键前缀 entity.pcbarepairheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPcbaRepairHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPcbaRepairHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 pcbarepairheader 实体翻译...", tenantCode);

        foreach (var item in GetPcbaRepairHeaderTranslations())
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

        TaktLogger.Information("TaktPcbaRepairHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPcbaRepairHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.pcbarepairheader._self / entity.pcbarepairheader.{{field}}；ResourceGroup=Defect；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPcbaRepairHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.pcbarepairheader._self
            new CultureLineSeedItem("entity.pcbarepairheader._self", "en-US", "Pcba Repair Header Information_us", "实体名称"),
            // entity.pcbarepairheader._self
            new CultureLineSeedItem("entity.pcbarepairheader._self", "ja-JP", "PCBA改修日报信息_jp", "实体名称"),
            // entity.pcbarepairheader._self
            new CultureLineSeedItem("entity.pcbarepairheader._self", "zh-CN", "PCBA改修日报信息", "实体名称"),
            // entity.pcbarepairheader._self
            new CultureLineSeedItem("entity.pcbarepairheader._self", "zh-HK", "PCBA改修日报信息_hk", "实体名称"),

            // entity.pcbarepairheader.prodcategory
            new CultureLineSeedItem("entity.pcbarepairheader.prodcategory", "en-US", "生产类别_us", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.pcbarepairheader.prodcategory
            new CultureLineSeedItem("entity.pcbarepairheader.prodcategory", "ja-JP", "生产类别_jp", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.pcbarepairheader.prodcategory
            new CultureLineSeedItem("entity.pcbarepairheader.prodcategory", "zh-CN", "生产类别", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.pcbarepairheader.prodcategory
            new CultureLineSeedItem("entity.pcbarepairheader.prodcategory", "zh-HK", "生产类别_hk", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),

            // entity.pcbarepairheader.proddate
            new CultureLineSeedItem("entity.pcbarepairheader.proddate", "en-US", "生产日期_us", "生产日期"),
            // entity.pcbarepairheader.proddate
            new CultureLineSeedItem("entity.pcbarepairheader.proddate", "ja-JP", "生产日期_jp", "生产日期"),
            // entity.pcbarepairheader.proddate
            new CultureLineSeedItem("entity.pcbarepairheader.proddate", "zh-CN", "生产日期", "生产日期"),
            // entity.pcbarepairheader.proddate
            new CultureLineSeedItem("entity.pcbarepairheader.proddate", "zh-HK", "生产日期_hk", "生产日期"),

            // entity.pcbarepairheader.teamcode
            new CultureLineSeedItem("entity.pcbarepairheader.teamcode", "en-US", "生产班组_us", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbarepairheader.teamcode
            new CultureLineSeedItem("entity.pcbarepairheader.teamcode", "ja-JP", "生产班组_jp", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbarepairheader.teamcode
            new CultureLineSeedItem("entity.pcbarepairheader.teamcode", "zh-CN", "生产班组", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbarepairheader.teamcode
            new CultureLineSeedItem("entity.pcbarepairheader.teamcode", "zh-HK", "生产班组_hk", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),

            // entity.pcbarepairheader.shiftno
            new CultureLineSeedItem("entity.pcbarepairheader.shiftno", "en-US", "班次_us", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbarepairheader.shiftno
            new CultureLineSeedItem("entity.pcbarepairheader.shiftno", "ja-JP", "班次_jp", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbarepairheader.shiftno
            new CultureLineSeedItem("entity.pcbarepairheader.shiftno", "zh-CN", "班次", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbarepairheader.shiftno
            new CultureLineSeedItem("entity.pcbarepairheader.shiftno", "zh-HK", "班次_hk", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),

            // entity.pcbarepairheader.prodordertype
            new CultureLineSeedItem("entity.pcbarepairheader.prodordertype", "en-US", "工单类别_us", "工单类别（回填：随工单）"),
            // entity.pcbarepairheader.prodordertype
            new CultureLineSeedItem("entity.pcbarepairheader.prodordertype", "ja-JP", "工单类别_jp", "工单类别（回填：随工单）"),
            // entity.pcbarepairheader.prodordertype
            new CultureLineSeedItem("entity.pcbarepairheader.prodordertype", "zh-CN", "工单类别", "工单类别（回填：随工单）"),
            // entity.pcbarepairheader.prodordertype
            new CultureLineSeedItem("entity.pcbarepairheader.prodordertype", "zh-HK", "工单类别_hk", "工单类别（回填：随工单）"),

            // entity.pcbarepairheader.prodordercode
            new CultureLineSeedItem("entity.pcbarepairheader.prodordercode", "en-US", "工单号_us", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),
            // entity.pcbarepairheader.prodordercode
            new CultureLineSeedItem("entity.pcbarepairheader.prodordercode", "ja-JP", "工单号_jp", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),
            // entity.pcbarepairheader.prodordercode
            new CultureLineSeedItem("entity.pcbarepairheader.prodordercode", "zh-CN", "工单号", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),
            // entity.pcbarepairheader.prodordercode
            new CultureLineSeedItem("entity.pcbarepairheader.prodordercode", "zh-HK", "工单号_hk", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),

            // entity.pcbarepairheader.prodorderqty
            new CultureLineSeedItem("entity.pcbarepairheader.prodorderqty", "en-US", "工单数量_us", "工单数量"),
            // entity.pcbarepairheader.prodorderqty
            new CultureLineSeedItem("entity.pcbarepairheader.prodorderqty", "ja-JP", "工单数量_jp", "工单数量"),
            // entity.pcbarepairheader.prodorderqty
            new CultureLineSeedItem("entity.pcbarepairheader.prodorderqty", "zh-CN", "工单数量", "工单数量"),
            // entity.pcbarepairheader.prodorderqty
            new CultureLineSeedItem("entity.pcbarepairheader.prodorderqty", "zh-HK", "工单数量_hk", "工单数量"),

            // entity.pcbarepairheader.modelcode
            new CultureLineSeedItem("entity.pcbarepairheader.modelcode", "en-US", "机种_us", "机种"),
            // entity.pcbarepairheader.modelcode
            new CultureLineSeedItem("entity.pcbarepairheader.modelcode", "ja-JP", "机种_jp", "机种"),
            // entity.pcbarepairheader.modelcode
            new CultureLineSeedItem("entity.pcbarepairheader.modelcode", "zh-CN", "机种", "机种"),
            // entity.pcbarepairheader.modelcode
            new CultureLineSeedItem("entity.pcbarepairheader.modelcode", "zh-HK", "机种_hk", "机种"),

            // entity.pcbarepairheader.prodbatch
            new CultureLineSeedItem("entity.pcbarepairheader.prodbatch", "en-US", "批次_us", "批次"),
            // entity.pcbarepairheader.prodbatch
            new CultureLineSeedItem("entity.pcbarepairheader.prodbatch", "ja-JP", "批次_jp", "批次"),
            // entity.pcbarepairheader.prodbatch
            new CultureLineSeedItem("entity.pcbarepairheader.prodbatch", "zh-CN", "批次", "批次"),
            // entity.pcbarepairheader.prodbatch
            new CultureLineSeedItem("entity.pcbarepairheader.prodbatch", "zh-HK", "批次_hk", "批次"),

            // entity.pcbarepairheader.materialcode
            new CultureLineSeedItem("entity.pcbarepairheader.materialcode", "en-US", "物料编码_us", "物料编码"),
            // entity.pcbarepairheader.materialcode
            new CultureLineSeedItem("entity.pcbarepairheader.materialcode", "ja-JP", "物料编码_jp", "物料编码"),
            // entity.pcbarepairheader.materialcode
            new CultureLineSeedItem("entity.pcbarepairheader.materialcode", "zh-CN", "物料编码", "物料编码"),
            // entity.pcbarepairheader.materialcode
            new CultureLineSeedItem("entity.pcbarepairheader.materialcode", "zh-HK", "物料编码_hk", "物料编码"),

            // entity.pcbarepairheader.pcbarepairdetails
            new CultureLineSeedItem("entity.pcbarepairheader.pcbarepairdetails", "en-US", "PCBA改修明细列表_us", "PCBA改修明细列表"),
            // entity.pcbarepairheader.pcbarepairdetails
            new CultureLineSeedItem("entity.pcbarepairheader.pcbarepairdetails", "ja-JP", "PCBA改修明细列表_jp", "PCBA改修明细列表"),
            // entity.pcbarepairheader.pcbarepairdetails
            new CultureLineSeedItem("entity.pcbarepairheader.pcbarepairdetails", "zh-CN", "PCBA改修明细列表", "PCBA改修明细列表"),
            // entity.pcbarepairheader.pcbarepairdetails
            new CultureLineSeedItem("entity.pcbarepairheader.pcbarepairdetails", "zh-HK", "PCBA改修明细列表_hk", "PCBA改修明细列表"),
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
