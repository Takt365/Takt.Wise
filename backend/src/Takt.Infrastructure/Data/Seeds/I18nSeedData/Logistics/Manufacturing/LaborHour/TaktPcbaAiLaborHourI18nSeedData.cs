// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.LaborHour
// 文件名称：TaktPcbaAiLaborHourI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPcbaAiLaborHour 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPcbaAiLaborHour 实体国际化翻译种子（键前缀 entity.pcbaailaborhour.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPcbaAiLaborHourI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPcbaAiLaborHour 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 pcbaailaborhour 实体翻译...", tenantCode);

        foreach (var item in GetPcbaAiLaborHourTranslations())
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

        TaktLogger.Information("TaktPcbaAiLaborHour 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPcbaAiLaborHour 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.pcbaailaborhour._self / entity.pcbaailaborhour.{{field}}；ResourceGroup=LaborHour；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPcbaAiLaborHourTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.pcbaailaborhour._self
            new CultureLineSeedItem("entity.pcbaailaborhour._self", "en-US", "Pcba Ai Labor Hour Information_us", "实体名称"),
            // entity.pcbaailaborhour._self
            new CultureLineSeedItem("entity.pcbaailaborhour._self", "ja-JP", "PCBA自插工数统计信息_jp", "实体名称"),
            // entity.pcbaailaborhour._self
            new CultureLineSeedItem("entity.pcbaailaborhour._self", "zh-CN", "PCBA自插工数统计信息", "实体名称"),
            // entity.pcbaailaborhour._self
            new CultureLineSeedItem("entity.pcbaailaborhour._self", "zh-HK", "PCBA自插工数统计信息_hk", "实体名称"),

            // entity.pcbaailaborhour.proddate
            new CultureLineSeedItem("entity.pcbaailaborhour.proddate", "en-US", "生产日期_us", "生产日期"),
            // entity.pcbaailaborhour.proddate
            new CultureLineSeedItem("entity.pcbaailaborhour.proddate", "ja-JP", "生产日期_jp", "生产日期"),
            // entity.pcbaailaborhour.proddate
            new CultureLineSeedItem("entity.pcbaailaborhour.proddate", "zh-CN", "生产日期", "生产日期"),
            // entity.pcbaailaborhour.proddate
            new CultureLineSeedItem("entity.pcbaailaborhour.proddate", "zh-HK", "生产日期_hk", "生产日期"),

            // entity.pcbaailaborhour.teamcode
            new CultureLineSeedItem("entity.pcbaailaborhour.teamcode", "en-US", "生产班组_us", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbaailaborhour.teamcode
            new CultureLineSeedItem("entity.pcbaailaborhour.teamcode", "ja-JP", "生产班组_jp", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbaailaborhour.teamcode
            new CultureLineSeedItem("entity.pcbaailaborhour.teamcode", "zh-CN", "生产班组", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbaailaborhour.teamcode
            new CultureLineSeedItem("entity.pcbaailaborhour.teamcode", "zh-HK", "生产班组_hk", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),

            // entity.pcbaailaborhour.shiftno
            new CultureLineSeedItem("entity.pcbaailaborhour.shiftno", "en-US", "班次_us", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbaailaborhour.shiftno
            new CultureLineSeedItem("entity.pcbaailaborhour.shiftno", "ja-JP", "班次_jp", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbaailaborhour.shiftno
            new CultureLineSeedItem("entity.pcbaailaborhour.shiftno", "zh-CN", "班次", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbaailaborhour.shiftno
            new CultureLineSeedItem("entity.pcbaailaborhour.shiftno", "zh-HK", "班次_hk", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),

            // entity.pcbaailaborhour.stdcapacity
            new CultureLineSeedItem("entity.pcbaailaborhour.stdcapacity", "en-US", "标准产能_us", "标准产能（统计：TaktPcbaOutputHeader.StdCapacity 合计）"),
            // entity.pcbaailaborhour.stdcapacity
            new CultureLineSeedItem("entity.pcbaailaborhour.stdcapacity", "ja-JP", "标准产能_jp", "标准产能（统计：TaktPcbaOutputHeader.StdCapacity 合计）"),
            // entity.pcbaailaborhour.stdcapacity
            new CultureLineSeedItem("entity.pcbaailaborhour.stdcapacity", "zh-CN", "标准产能", "标准产能（统计：TaktPcbaOutputHeader.StdCapacity 合计）"),
            // entity.pcbaailaborhour.stdcapacity
            new CultureLineSeedItem("entity.pcbaailaborhour.stdcapacity", "zh-HK", "标准产能_hk", "标准产能（统计：TaktPcbaOutputHeader.StdCapacity 合计）"),

            // entity.pcbaailaborhour.prodactualqty
            new CultureLineSeedItem("entity.pcbaailaborhour.prodactualqty", "en-US", "实际生产数量_us", "实际生产数量（统计：TaktPcbaOutputLine.DailyCompletedQty 合计）"),
            // entity.pcbaailaborhour.prodactualqty
            new CultureLineSeedItem("entity.pcbaailaborhour.prodactualqty", "ja-JP", "实际生产数量_jp", "实际生产数量（统计：TaktPcbaOutputLine.DailyCompletedQty 合计）"),
            // entity.pcbaailaborhour.prodactualqty
            new CultureLineSeedItem("entity.pcbaailaborhour.prodactualqty", "zh-CN", "实际生产数量", "实际生产数量（统计：TaktPcbaOutputLine.DailyCompletedQty 合计）"),
            // entity.pcbaailaborhour.prodactualqty
            new CultureLineSeedItem("entity.pcbaailaborhour.prodactualqty", "zh-HK", "实际生产数量_hk", "实际生产数量（统计：TaktPcbaOutputLine.DailyCompletedQty 合计）"),

            // entity.pcbaailaborhour.inputminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.inputminutes", "en-US", "投入工时_us", "投入工时(分钟)（统计：TaktPcbaOutputLine.InputMinutes 合计）"),
            // entity.pcbaailaborhour.inputminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.inputminutes", "ja-JP", "投入工时_jp", "投入工时(分钟)（统计：TaktPcbaOutputLine.InputMinutes 合计）"),
            // entity.pcbaailaborhour.inputminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.inputminutes", "zh-CN", "投入工时", "投入工时(分钟)（统计：TaktPcbaOutputLine.InputMinutes 合计）"),
            // entity.pcbaailaborhour.inputminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.inputminutes", "zh-HK", "投入工时_hk", "投入工时(分钟)（统计：TaktPcbaOutputLine.InputMinutes 合计）"),

            // entity.pcbaailaborhour.downtimeminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.downtimeminutes", "en-US", "停线损失工时_us", "停线损失工时(分钟)（统计：TaktPcbaOutputLine.DowntimeMinutes 合计）"),
            // entity.pcbaailaborhour.downtimeminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.downtimeminutes", "ja-JP", "停线损失工时_jp", "停线损失工时(分钟)（统计：TaktPcbaOutputLine.DowntimeMinutes 合计）"),
            // entity.pcbaailaborhour.downtimeminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.downtimeminutes", "zh-CN", "停线损失工时", "停线损失工时(分钟)（统计：TaktPcbaOutputLine.DowntimeMinutes 合计）"),
            // entity.pcbaailaborhour.downtimeminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.downtimeminutes", "zh-HK", "停线损失工时_hk", "停线损失工时(分钟)（统计：TaktPcbaOutputLine.DowntimeMinutes 合计）"),

            // entity.pcbaailaborhour.confirmminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.confirmminutes", "en-US", "报工工时_us", "报工工时(分钟)（统计：TaktPcbaOutputLine.ConfirmMinutes 合计）"),
            // entity.pcbaailaborhour.confirmminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.confirmminutes", "ja-JP", "报工工时_jp", "报工工时(分钟)（统计：TaktPcbaOutputLine.ConfirmMinutes 合计）"),
            // entity.pcbaailaborhour.confirmminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.confirmminutes", "zh-CN", "报工工时", "报工工时(分钟)（统计：TaktPcbaOutputLine.ConfirmMinutes 合计）"),
            // entity.pcbaailaborhour.confirmminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.confirmminutes", "zh-HK", "报工工时_hk", "报工工时(分钟)（统计：TaktPcbaOutputLine.ConfirmMinutes 合计）"),

            // entity.pcbaailaborhour.actualminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.actualminutes", "en-US", "实际工时_us", "实际工时(分钟)（统计：TaktPcbaOutputLine.ActualMinutes 合计）"),
            // entity.pcbaailaborhour.actualminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.actualminutes", "ja-JP", "实际工时_jp", "实际工时(分钟)（统计：TaktPcbaOutputLine.ActualMinutes 合计）"),
            // entity.pcbaailaborhour.actualminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.actualminutes", "zh-CN", "实际工时", "实际工时(分钟)（统计：TaktPcbaOutputLine.ActualMinutes 合计）"),
            // entity.pcbaailaborhour.actualminutes
            new CultureLineSeedItem("entity.pcbaailaborhour.actualminutes", "zh-HK", "实际工时_hk", "实际工时(分钟)（统计：TaktPcbaOutputLine.ActualMinutes 合计）"),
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
