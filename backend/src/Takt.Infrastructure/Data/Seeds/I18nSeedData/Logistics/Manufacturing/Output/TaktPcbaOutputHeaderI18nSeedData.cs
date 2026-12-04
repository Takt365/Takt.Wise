// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Output
// 文件名称：TaktPcbaOutputHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPcbaOutputHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Output;

/// <summary>
/// TaktPcbaOutputHeader 实体国际化翻译种子（键前缀 entity.pcbaoutputheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPcbaOutputHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPcbaOutputHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 pcbaoutputheader 实体翻译...", tenantCode);

        foreach (var item in GetPcbaOutputHeaderTranslations())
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

        TaktLogger.Information("TaktPcbaOutputHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPcbaOutputHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.pcbaoutputheader._self / entity.pcbaoutputheader.{{field}}；ResourceGroup=Output；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPcbaOutputHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.pcbaoutputheader._self
            new CultureLineSeedItem("entity.pcbaoutputheader._self", "en-US", "Pcba Output Header Information_us", "实体名称"),
            // entity.pcbaoutputheader._self
            new CultureLineSeedItem("entity.pcbaoutputheader._self", "ja-JP", "PCBA日报信息_jp", "实体名称"),
            // entity.pcbaoutputheader._self
            new CultureLineSeedItem("entity.pcbaoutputheader._self", "zh-CN", "PCBA日报信息", "实体名称"),
            // entity.pcbaoutputheader._self
            new CultureLineSeedItem("entity.pcbaoutputheader._self", "zh-HK", "PCBA日报信息_hk", "实体名称"),

            // entity.pcbaoutputheader.prodcategory
            new CultureLineSeedItem("entity.pcbaoutputheader.prodcategory", "en-US", "生产类别_us", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.pcbaoutputheader.prodcategory
            new CultureLineSeedItem("entity.pcbaoutputheader.prodcategory", "ja-JP", "生产类别_jp", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.pcbaoutputheader.prodcategory
            new CultureLineSeedItem("entity.pcbaoutputheader.prodcategory", "zh-CN", "生产类别", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),
            // entity.pcbaoutputheader.prodcategory
            new CultureLineSeedItem("entity.pcbaoutputheader.prodcategory", "zh-HK", "生产类别_hk", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）"),

            // entity.pcbaoutputheader.proddate
            new CultureLineSeedItem("entity.pcbaoutputheader.proddate", "en-US", "生产日期_us", "生产日期"),
            // entity.pcbaoutputheader.proddate
            new CultureLineSeedItem("entity.pcbaoutputheader.proddate", "ja-JP", "生产日期_jp", "生产日期"),
            // entity.pcbaoutputheader.proddate
            new CultureLineSeedItem("entity.pcbaoutputheader.proddate", "zh-CN", "生产日期", "生产日期"),
            // entity.pcbaoutputheader.proddate
            new CultureLineSeedItem("entity.pcbaoutputheader.proddate", "zh-HK", "生产日期_hk", "生产日期"),

            // entity.pcbaoutputheader.teamleaderemployeeid
            new CultureLineSeedItem("entity.pcbaoutputheader.teamleaderemployeeid", "en-US", "班长_us", "班长（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.pcbaoutputheader.teamleaderemployeeid
            new CultureLineSeedItem("entity.pcbaoutputheader.teamleaderemployeeid", "ja-JP", "班长_jp", "班长（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.pcbaoutputheader.teamleaderemployeeid
            new CultureLineSeedItem("entity.pcbaoutputheader.teamleaderemployeeid", "zh-CN", "班长", "班长（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.pcbaoutputheader.teamleaderemployeeid
            new CultureLineSeedItem("entity.pcbaoutputheader.teamleaderemployeeid", "zh-HK", "班长_hk", "班长（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.pcbaoutputheader.teamleadername
            new CultureLineSeedItem("entity.pcbaoutputheader.teamleadername", "en-US", "班长名称_us", "班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.pcbaoutputheader.teamleadername
            new CultureLineSeedItem("entity.pcbaoutputheader.teamleadername", "ja-JP", "班长名称_jp", "班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.pcbaoutputheader.teamleadername
            new CultureLineSeedItem("entity.pcbaoutputheader.teamleadername", "zh-CN", "班长名称", "班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.pcbaoutputheader.teamleadername
            new CultureLineSeedItem("entity.pcbaoutputheader.teamleadername", "zh-HK", "班长名称_hk", "班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.pcbaoutputheader.prodordertype
            new CultureLineSeedItem("entity.pcbaoutputheader.prodordertype", "en-US", "工单类别_us", "工单类别（回填：随工单）"),
            // entity.pcbaoutputheader.prodordertype
            new CultureLineSeedItem("entity.pcbaoutputheader.prodordertype", "ja-JP", "工单类别_jp", "工单类别（回填：随工单）"),
            // entity.pcbaoutputheader.prodordertype
            new CultureLineSeedItem("entity.pcbaoutputheader.prodordertype", "zh-CN", "工单类别", "工单类别（回填：随工单）"),
            // entity.pcbaoutputheader.prodordertype
            new CultureLineSeedItem("entity.pcbaoutputheader.prodordertype", "zh-HK", "工单类别_hk", "工单类别（回填：随工单）"),

            // entity.pcbaoutputheader.prodordercode
            new CultureLineSeedItem("entity.pcbaoutputheader.prodordercode", "en-US", "工单号_us", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),
            // entity.pcbaoutputheader.prodordercode
            new CultureLineSeedItem("entity.pcbaoutputheader.prodordercode", "ja-JP", "工单号_jp", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),
            // entity.pcbaoutputheader.prodordercode
            new CultureLineSeedItem("entity.pcbaoutputheader.prodordercode", "zh-CN", "工单号", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),
            // entity.pcbaoutputheader.prodordercode
            new CultureLineSeedItem("entity.pcbaoutputheader.prodordercode", "zh-HK", "工单号_hk", "工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）"),

            // entity.pcbaoutputheader.modelcode
            new CultureLineSeedItem("entity.pcbaoutputheader.modelcode", "en-US", "机种_us", "机种（回填：随工单）"),
            // entity.pcbaoutputheader.modelcode
            new CultureLineSeedItem("entity.pcbaoutputheader.modelcode", "ja-JP", "机种_jp", "机种（回填：随工单）"),
            // entity.pcbaoutputheader.modelcode
            new CultureLineSeedItem("entity.pcbaoutputheader.modelcode", "zh-CN", "机种", "机种（回填：随工单）"),
            // entity.pcbaoutputheader.modelcode
            new CultureLineSeedItem("entity.pcbaoutputheader.modelcode", "zh-HK", "机种_hk", "机种（回填：随工单）"),

            // entity.pcbaoutputheader.materialcode
            new CultureLineSeedItem("entity.pcbaoutputheader.materialcode", "en-US", "物料编码_us", "物料编码（回填：随工单）"),
            // entity.pcbaoutputheader.materialcode
            new CultureLineSeedItem("entity.pcbaoutputheader.materialcode", "ja-JP", "物料编码_jp", "物料编码（回填：随工单）"),
            // entity.pcbaoutputheader.materialcode
            new CultureLineSeedItem("entity.pcbaoutputheader.materialcode", "zh-CN", "物料编码", "物料编码（回填：随工单）"),
            // entity.pcbaoutputheader.materialcode
            new CultureLineSeedItem("entity.pcbaoutputheader.materialcode", "zh-HK", "物料编码_hk", "物料编码（回填：随工单）"),

            // entity.pcbaoutputheader.prodbatch
            new CultureLineSeedItem("entity.pcbaoutputheader.prodbatch", "en-US", "批次_us", "批次（回填：随工单）"),
            // entity.pcbaoutputheader.prodbatch
            new CultureLineSeedItem("entity.pcbaoutputheader.prodbatch", "ja-JP", "批次_jp", "批次（回填：随工单）"),
            // entity.pcbaoutputheader.prodbatch
            new CultureLineSeedItem("entity.pcbaoutputheader.prodbatch", "zh-CN", "批次", "批次（回填：随工单）"),
            // entity.pcbaoutputheader.prodbatch
            new CultureLineSeedItem("entity.pcbaoutputheader.prodbatch", "zh-HK", "批次_hk", "批次（回填：随工单）"),

            // entity.pcbaoutputheader.prodorderqty
            new CultureLineSeedItem("entity.pcbaoutputheader.prodorderqty", "en-US", "工单数量_us", "工单数量（回填：随工单）"),
            // entity.pcbaoutputheader.prodorderqty
            new CultureLineSeedItem("entity.pcbaoutputheader.prodorderqty", "ja-JP", "工单数量_jp", "工单数量（回填：随工单）"),
            // entity.pcbaoutputheader.prodorderqty
            new CultureLineSeedItem("entity.pcbaoutputheader.prodorderqty", "zh-CN", "工单数量", "工单数量（回填：随工单）"),
            // entity.pcbaoutputheader.prodorderqty
            new CultureLineSeedItem("entity.pcbaoutputheader.prodorderqty", "zh-HK", "工单数量_hk", "工单数量（回填：随工单）"),

            // entity.pcbaoutputheader.serialcode
            new CultureLineSeedItem("entity.pcbaoutputheader.serialcode", "en-US", "序列号_us", "序列号（回填：随工单）"),
            // entity.pcbaoutputheader.serialcode
            new CultureLineSeedItem("entity.pcbaoutputheader.serialcode", "ja-JP", "序列号_jp", "序列号（回填：随工单）"),
            // entity.pcbaoutputheader.serialcode
            new CultureLineSeedItem("entity.pcbaoutputheader.serialcode", "zh-CN", "序列号", "序列号（回填：随工单）"),
            // entity.pcbaoutputheader.serialcode
            new CultureLineSeedItem("entity.pcbaoutputheader.serialcode", "zh-HK", "序列号_hk", "序列号（回填：随工单）"),

            // entity.pcbaoutputheader.lines
            new CultureLineSeedItem("entity.pcbaoutputheader.lines", "en-US", "PCBA明细列表_us", "PCBA明细列表"),
            // entity.pcbaoutputheader.lines
            new CultureLineSeedItem("entity.pcbaoutputheader.lines", "ja-JP", "PCBA明细列表_jp", "PCBA明细列表"),
            // entity.pcbaoutputheader.lines
            new CultureLineSeedItem("entity.pcbaoutputheader.lines", "zh-CN", "PCBA明细列表", "PCBA明细列表"),
            // entity.pcbaoutputheader.lines
            new CultureLineSeedItem("entity.pcbaoutputheader.lines", "zh-HK", "PCBA明细列表_hk", "PCBA明细列表"),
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
        cultureLine.ResourceGroup = "Output";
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
