// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.LaborHour
// 文件名称：TaktPcbaRepairLaborHourI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPcbaRepairLaborHour 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.LaborHour;

/// <summary>
/// TaktPcbaRepairLaborHour 实体国际化翻译种子（键前缀 entity.pcbarepairlaborhour.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPcbaRepairLaborHourI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPcbaRepairLaborHour 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 pcbarepairlaborhour 实体翻译...", tenantCode);

        foreach (var item in GetPcbaRepairLaborHourTranslations())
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

        TaktLogger.Information("TaktPcbaRepairLaborHour 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPcbaRepairLaborHour 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.pcbarepairlaborhour._self / entity.pcbarepairlaborhour.{{field}}；ResourceGroup=LaborHour；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPcbaRepairLaborHourTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.pcbarepairlaborhour._self
            new CultureLineSeedItem("entity.pcbarepairlaborhour._self", "en-US", "Pcba Repair Labor Hour Information_us", "实体名称"),
            // entity.pcbarepairlaborhour._self
            new CultureLineSeedItem("entity.pcbarepairlaborhour._self", "ja-JP", "PCBA改修工数统计信息_jp", "实体名称"),
            // entity.pcbarepairlaborhour._self
            new CultureLineSeedItem("entity.pcbarepairlaborhour._self", "zh-CN", "PCBA改修工数统计信息", "实体名称"),
            // entity.pcbarepairlaborhour._self
            new CultureLineSeedItem("entity.pcbarepairlaborhour._self", "zh-HK", "PCBA改修工数统计信息_hk", "实体名称"),

            // entity.pcbarepairlaborhour.proddate
            new CultureLineSeedItem("entity.pcbarepairlaborhour.proddate", "en-US", "生产日期_us", "生产日期"),
            // entity.pcbarepairlaborhour.proddate
            new CultureLineSeedItem("entity.pcbarepairlaborhour.proddate", "ja-JP", "生产日期_jp", "生产日期"),
            // entity.pcbarepairlaborhour.proddate
            new CultureLineSeedItem("entity.pcbarepairlaborhour.proddate", "zh-CN", "生产日期", "生产日期"),
            // entity.pcbarepairlaborhour.proddate
            new CultureLineSeedItem("entity.pcbarepairlaborhour.proddate", "zh-HK", "生产日期_hk", "生产日期"),

            // entity.pcbarepairlaborhour.teamcode
            new CultureLineSeedItem("entity.pcbarepairlaborhour.teamcode", "en-US", "生产班组_us", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbarepairlaborhour.teamcode
            new CultureLineSeedItem("entity.pcbarepairlaborhour.teamcode", "ja-JP", "生产班组_jp", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbarepairlaborhour.teamcode
            new CultureLineSeedItem("entity.pcbarepairlaborhour.teamcode", "zh-CN", "生产班组", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbarepairlaborhour.teamcode
            new CultureLineSeedItem("entity.pcbarepairlaborhour.teamcode", "zh-HK", "生产班组_hk", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),

            // entity.pcbarepairlaborhour.shiftno
            new CultureLineSeedItem("entity.pcbarepairlaborhour.shiftno", "en-US", "班次_us", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbarepairlaborhour.shiftno
            new CultureLineSeedItem("entity.pcbarepairlaborhour.shiftno", "ja-JP", "班次_jp", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbarepairlaborhour.shiftno
            new CultureLineSeedItem("entity.pcbarepairlaborhour.shiftno", "zh-CN", "班次", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbarepairlaborhour.shiftno
            new CultureLineSeedItem("entity.pcbarepairlaborhour.shiftno", "zh-HK", "班次_hk", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),

            // entity.pcbarepairlaborhour.stdcapacity
            new CultureLineSeedItem("entity.pcbarepairlaborhour.stdcapacity", "en-US", "标准产能_us", "标准产能（统计：TaktPcbaOutputHeader.StdCapacity 合计）"),
            // entity.pcbarepairlaborhour.stdcapacity
            new CultureLineSeedItem("entity.pcbarepairlaborhour.stdcapacity", "ja-JP", "标准产能_jp", "标准产能（统计：TaktPcbaOutputHeader.StdCapacity 合计）"),
            // entity.pcbarepairlaborhour.stdcapacity
            new CultureLineSeedItem("entity.pcbarepairlaborhour.stdcapacity", "zh-CN", "标准产能", "标准产能（统计：TaktPcbaOutputHeader.StdCapacity 合计）"),
            // entity.pcbarepairlaborhour.stdcapacity
            new CultureLineSeedItem("entity.pcbarepairlaborhour.stdcapacity", "zh-HK", "标准产能_hk", "标准产能（统计：TaktPcbaOutputHeader.StdCapacity 合计）"),

            // entity.pcbarepairlaborhour.prodactualqty
            new CultureLineSeedItem("entity.pcbarepairlaborhour.prodactualqty", "en-US", "实际生产数量_us", "实际生产数量（统计：TaktPcbaOutputLine.DailyCompletedQty 合计）"),
            // entity.pcbarepairlaborhour.prodactualqty
            new CultureLineSeedItem("entity.pcbarepairlaborhour.prodactualqty", "ja-JP", "实际生产数量_jp", "实际生产数量（统计：TaktPcbaOutputLine.DailyCompletedQty 合计）"),
            // entity.pcbarepairlaborhour.prodactualqty
            new CultureLineSeedItem("entity.pcbarepairlaborhour.prodactualqty", "zh-CN", "实际生产数量", "实际生产数量（统计：TaktPcbaOutputLine.DailyCompletedQty 合计）"),
            // entity.pcbarepairlaborhour.prodactualqty
            new CultureLineSeedItem("entity.pcbarepairlaborhour.prodactualqty", "zh-HK", "实际生产数量_hk", "实际生产数量（统计：TaktPcbaOutputLine.DailyCompletedQty 合计）"),

            // entity.pcbarepairlaborhour.inputminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.inputminutes", "en-US", "投入工时_us", "投入工时(分钟)（统计：TaktPcbaOutputLine.InputMinutes 合计）"),
            // entity.pcbarepairlaborhour.inputminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.inputminutes", "ja-JP", "投入工时_jp", "投入工时(分钟)（统计：TaktPcbaOutputLine.InputMinutes 合计）"),
            // entity.pcbarepairlaborhour.inputminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.inputminutes", "zh-CN", "投入工时", "投入工时(分钟)（统计：TaktPcbaOutputLine.InputMinutes 合计）"),
            // entity.pcbarepairlaborhour.inputminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.inputminutes", "zh-HK", "投入工时_hk", "投入工时(分钟)（统计：TaktPcbaOutputLine.InputMinutes 合计）"),

            // entity.pcbarepairlaborhour.downtimeminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.downtimeminutes", "en-US", "停线损失工时_us", "停线损失工时(分钟)（统计：TaktPcbaOutputLine.DowntimeMinutes 合计）"),
            // entity.pcbarepairlaborhour.downtimeminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.downtimeminutes", "ja-JP", "停线损失工时_jp", "停线损失工时(分钟)（统计：TaktPcbaOutputLine.DowntimeMinutes 合计）"),
            // entity.pcbarepairlaborhour.downtimeminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.downtimeminutes", "zh-CN", "停线损失工时", "停线损失工时(分钟)（统计：TaktPcbaOutputLine.DowntimeMinutes 合计）"),
            // entity.pcbarepairlaborhour.downtimeminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.downtimeminutes", "zh-HK", "停线损失工时_hk", "停线损失工时(分钟)（统计：TaktPcbaOutputLine.DowntimeMinutes 合计）"),

            // entity.pcbarepairlaborhour.confirmminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.confirmminutes", "en-US", "报工工时_us", "报工工时(分钟)（统计：TaktPcbaOutputLine.ConfirmMinutes 合计）"),
            // entity.pcbarepairlaborhour.confirmminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.confirmminutes", "ja-JP", "报工工时_jp", "报工工时(分钟)（统计：TaktPcbaOutputLine.ConfirmMinutes 合计）"),
            // entity.pcbarepairlaborhour.confirmminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.confirmminutes", "zh-CN", "报工工时", "报工工时(分钟)（统计：TaktPcbaOutputLine.ConfirmMinutes 合计）"),
            // entity.pcbarepairlaborhour.confirmminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.confirmminutes", "zh-HK", "报工工时_hk", "报工工时(分钟)（统计：TaktPcbaOutputLine.ConfirmMinutes 合计）"),

            // entity.pcbarepairlaborhour.actualminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.actualminutes", "en-US", "实际工时_us", "实际工时(分钟)（统计：TaktPcbaOutputLine.ActualMinutes 合计）"),
            // entity.pcbarepairlaborhour.actualminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.actualminutes", "ja-JP", "实际工时_jp", "实际工时(分钟)（统计：TaktPcbaOutputLine.ActualMinutes 合计）"),
            // entity.pcbarepairlaborhour.actualminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.actualminutes", "zh-CN", "实际工时", "实际工时(分钟)（统计：TaktPcbaOutputLine.ActualMinutes 合计）"),
            // entity.pcbarepairlaborhour.actualminutes
            new CultureLineSeedItem("entity.pcbarepairlaborhour.actualminutes", "zh-HK", "实际工时_hk", "实际工时(分钟)（统计：TaktPcbaOutputLine.ActualMinutes 合计）"),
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
        cultureLine.ResourceGroup = "LaborHour";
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
