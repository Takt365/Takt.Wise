// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Defect
// 文件名称：TaktAssyDefectHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktAssyDefectHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktAssyDefectHeader 实体国际化翻译种子（键前缀 entity.assydefectheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktAssyDefectHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktAssyDefectHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 assydefectheader 实体翻译...", tenantCode);

        foreach (var item in GetAssyDefectHeaderTranslations())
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

        TaktLogger.Information("TaktAssyDefectHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktAssyDefectHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.assydefectheader._self / entity.assydefectheader.{{field}}；ResourceGroup=Defect；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetAssyDefectHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.assydefectheader._self
            new CultureLineSeedItem("entity.assydefectheader._self", "en-US", "Assy Defect Header Information_us", "实体名称"),
            // entity.assydefectheader._self
            new CultureLineSeedItem("entity.assydefectheader._self", "ja-JP", "组立不良日报信息_jp", "实体名称"),
            // entity.assydefectheader._self
            new CultureLineSeedItem("entity.assydefectheader._self", "zh-CN", "组立不良日报信息", "实体名称"),
            // entity.assydefectheader._self
            new CultureLineSeedItem("entity.assydefectheader._self", "zh-HK", "组立不良日报信息_hk", "实体名称"),

            // entity.assydefectheader.prodcategory
            new CultureLineSeedItem("entity.assydefectheader.prodcategory", "en-US", "生产类别_us", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.assydefectheader.prodcategory
            new CultureLineSeedItem("entity.assydefectheader.prodcategory", "ja-JP", "生产类别_jp", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.assydefectheader.prodcategory
            new CultureLineSeedItem("entity.assydefectheader.prodcategory", "zh-CN", "生产类别", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.assydefectheader.prodcategory
            new CultureLineSeedItem("entity.assydefectheader.prodcategory", "zh-HK", "生产类别_hk", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),

            // entity.assydefectheader.proddate
            new CultureLineSeedItem("entity.assydefectheader.proddate", "en-US", "生产日期_us", "生产日期"),
            // entity.assydefectheader.proddate
            new CultureLineSeedItem("entity.assydefectheader.proddate", "ja-JP", "生产日期_jp", "生产日期"),
            // entity.assydefectheader.proddate
            new CultureLineSeedItem("entity.assydefectheader.proddate", "zh-CN", "生产日期", "生产日期"),
            // entity.assydefectheader.proddate
            new CultureLineSeedItem("entity.assydefectheader.proddate", "zh-HK", "生产日期_hk", "生产日期"),

            // entity.assydefectheader.teamcode
            new CultureLineSeedItem("entity.assydefectheader.teamcode", "en-US", "生产班组_us", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.assydefectheader.teamcode
            new CultureLineSeedItem("entity.assydefectheader.teamcode", "ja-JP", "生产班组_jp", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.assydefectheader.teamcode
            new CultureLineSeedItem("entity.assydefectheader.teamcode", "zh-CN", "生产班组", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.assydefectheader.teamcode
            new CultureLineSeedItem("entity.assydefectheader.teamcode", "zh-HK", "生产班组_hk", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),

            // entity.assydefectheader.shiftno
            new CultureLineSeedItem("entity.assydefectheader.shiftno", "en-US", "班次_us", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.assydefectheader.shiftno
            new CultureLineSeedItem("entity.assydefectheader.shiftno", "ja-JP", "班次_jp", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.assydefectheader.shiftno
            new CultureLineSeedItem("entity.assydefectheader.shiftno", "zh-CN", "班次", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.assydefectheader.shiftno
            new CultureLineSeedItem("entity.assydefectheader.shiftno", "zh-HK", "班次_hk", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),

            // entity.assydefectheader.prodordertype
            new CultureLineSeedItem("entity.assydefectheader.prodordertype", "en-US", "工单类别_us", "工单类别（回填：随工单）"),
            // entity.assydefectheader.prodordertype
            new CultureLineSeedItem("entity.assydefectheader.prodordertype", "ja-JP", "工单类别_jp", "工单类别（回填：随工单）"),
            // entity.assydefectheader.prodordertype
            new CultureLineSeedItem("entity.assydefectheader.prodordertype", "zh-CN", "工单类别", "工单类别（回填：随工单）"),
            // entity.assydefectheader.prodordertype
            new CultureLineSeedItem("entity.assydefectheader.prodordertype", "zh-HK", "工单类别_hk", "工单类别（回填：随工单）"),

            // entity.assydefectheader.prodordercode
            new CultureLineSeedItem("entity.assydefectheader.prodordercode", "en-US", "工单号_us", "工单号（选项 TaktAssyOutputHeaders/prod-order-options，来源组立日报；同日同工单已存在不良日报则不再展示）"),
            // entity.assydefectheader.prodordercode
            new CultureLineSeedItem("entity.assydefectheader.prodordercode", "ja-JP", "工单号_jp", "工单号（选项 TaktAssyOutputHeaders/prod-order-options，来源组立日报；同日同工单已存在不良日报则不再展示）"),
            // entity.assydefectheader.prodordercode
            new CultureLineSeedItem("entity.assydefectheader.prodordercode", "zh-CN", "工单号", "工单号（选项 TaktAssyOutputHeaders/prod-order-options，来源组立日报；同日同工单已存在不良日报则不再展示）"),
            // entity.assydefectheader.prodordercode
            new CultureLineSeedItem("entity.assydefectheader.prodordercode", "zh-HK", "工单号_hk", "工单号（选项 TaktAssyOutputHeaders/prod-order-options，来源组立日报；同日同工单已存在不良日报则不再展示）"),

            // entity.assydefectheader.prodorderqty
            new CultureLineSeedItem("entity.assydefectheader.prodorderqty", "en-US", "工单数量_us", "工单数量"),
            // entity.assydefectheader.prodorderqty
            new CultureLineSeedItem("entity.assydefectheader.prodorderqty", "ja-JP", "工单数量_jp", "工单数量"),
            // entity.assydefectheader.prodorderqty
            new CultureLineSeedItem("entity.assydefectheader.prodorderqty", "zh-CN", "工单数量", "工单数量"),
            // entity.assydefectheader.prodorderqty
            new CultureLineSeedItem("entity.assydefectheader.prodorderqty", "zh-HK", "工单数量_hk", "工单数量"),

            // entity.assydefectheader.modelcode
            new CultureLineSeedItem("entity.assydefectheader.modelcode", "en-US", "机种_us", "机种"),
            // entity.assydefectheader.modelcode
            new CultureLineSeedItem("entity.assydefectheader.modelcode", "ja-JP", "机种_jp", "机种"),
            // entity.assydefectheader.modelcode
            new CultureLineSeedItem("entity.assydefectheader.modelcode", "zh-CN", "机种", "机种"),
            // entity.assydefectheader.modelcode
            new CultureLineSeedItem("entity.assydefectheader.modelcode", "zh-HK", "机种_hk", "机种"),

            // entity.assydefectheader.prodbatch
            new CultureLineSeedItem("entity.assydefectheader.prodbatch", "en-US", "批次_us", "批次"),
            // entity.assydefectheader.prodbatch
            new CultureLineSeedItem("entity.assydefectheader.prodbatch", "ja-JP", "批次_jp", "批次"),
            // entity.assydefectheader.prodbatch
            new CultureLineSeedItem("entity.assydefectheader.prodbatch", "zh-CN", "批次", "批次"),
            // entity.assydefectheader.prodbatch
            new CultureLineSeedItem("entity.assydefectheader.prodbatch", "zh-HK", "批次_hk", "批次"),

            // entity.assydefectheader.materialcode
            new CultureLineSeedItem("entity.assydefectheader.materialcode", "en-US", "物料编码_us", "物料编码"),
            // entity.assydefectheader.materialcode
            new CultureLineSeedItem("entity.assydefectheader.materialcode", "ja-JP", "物料编码_jp", "物料编码"),
            // entity.assydefectheader.materialcode
            new CultureLineSeedItem("entity.assydefectheader.materialcode", "zh-CN", "物料编码", "物料编码"),
            // entity.assydefectheader.materialcode
            new CultureLineSeedItem("entity.assydefectheader.materialcode", "zh-HK", "物料编码_hk", "物料编码"),

            // entity.assydefectheader.prodactualqty
            new CultureLineSeedItem("entity.assydefectheader.prodactualqty", "en-US", "生实实绩_us", "生实实绩"),
            // entity.assydefectheader.prodactualqty
            new CultureLineSeedItem("entity.assydefectheader.prodactualqty", "ja-JP", "生实实绩_jp", "生实实绩"),
            // entity.assydefectheader.prodactualqty
            new CultureLineSeedItem("entity.assydefectheader.prodactualqty", "zh-CN", "生实实绩", "生实实绩"),
            // entity.assydefectheader.prodactualqty
            new CultureLineSeedItem("entity.assydefectheader.prodactualqty", "zh-HK", "生实实绩_hk", "生实实绩"),

            // entity.assydefectheader.goodquantity
            new CultureLineSeedItem("entity.assydefectheader.goodquantity", "en-US", "无不良数量_us", "无不良数量"),
            // entity.assydefectheader.goodquantity
            new CultureLineSeedItem("entity.assydefectheader.goodquantity", "ja-JP", "无不良数量_jp", "无不良数量"),
            // entity.assydefectheader.goodquantity
            new CultureLineSeedItem("entity.assydefectheader.goodquantity", "zh-CN", "无不良数量", "无不良数量"),
            // entity.assydefectheader.goodquantity
            new CultureLineSeedItem("entity.assydefectheader.goodquantity", "zh-HK", "无不良数量_hk", "无不良数量"),

            // entity.assydefectheader.lines
            new CultureLineSeedItem("entity.assydefectheader.lines", "en-US", "组立不良明细列表_us", "组立不良明细列表"),
            // entity.assydefectheader.lines
            new CultureLineSeedItem("entity.assydefectheader.lines", "ja-JP", "组立不良明细列表_jp", "组立不良明细列表"),
            // entity.assydefectheader.lines
            new CultureLineSeedItem("entity.assydefectheader.lines", "zh-CN", "组立不良明细列表", "组立不良明细列表"),
            // entity.assydefectheader.lines
            new CultureLineSeedItem("entity.assydefectheader.lines", "zh-HK", "组立不良明细列表_hk", "组立不良明细列表"),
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
