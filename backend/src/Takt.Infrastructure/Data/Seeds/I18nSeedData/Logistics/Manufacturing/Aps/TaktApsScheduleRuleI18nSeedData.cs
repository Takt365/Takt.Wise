// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleRuleI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktApsScheduleRule 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps;

/// <summary>
/// TaktApsScheduleRule 实体国际化翻译种子（键前缀 entity.apsschedulerule.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktApsScheduleRuleI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktApsScheduleRule 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 apsschedulerule 实体翻译...", tenantCode);

        foreach (var item in GetApsScheduleRuleTranslations())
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

        TaktLogger.Information("TaktApsScheduleRule 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktApsScheduleRule 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.apsschedulerule._self / entity.apsschedulerule.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetApsScheduleRuleTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.apsschedulerule._self
            new CultureLineSeedItem("entity.apsschedulerule._self", "en-US", "Aps Schedule Rule Information_us", "实体名称"),
            // entity.apsschedulerule._self
            new CultureLineSeedItem("entity.apsschedulerule._self", "ja-JP", "APS 排程规则信息_jp", "实体名称"),
            // entity.apsschedulerule._self
            new CultureLineSeedItem("entity.apsschedulerule._self", "zh-CN", "APS 排程规则信息", "实体名称"),
            // entity.apsschedulerule._self
            new CultureLineSeedItem("entity.apsschedulerule._self", "zh-HK", "APS 排程规则信息_hk", "实体名称"),

            // entity.apsschedulerule.schedulerulecode
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulecode", "en-US", "排程规则编码_us", "排程规则编码（租户+公司+工厂内业务唯一）"),
            // entity.apsschedulerule.schedulerulecode
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulecode", "ja-JP", "排程规则编码_jp", "排程规则编码（租户+公司+工厂内业务唯一）"),
            // entity.apsschedulerule.schedulerulecode
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulecode", "zh-CN", "排程规则编码", "排程规则编码（租户+公司+工厂内业务唯一）"),
            // entity.apsschedulerule.schedulerulecode
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulecode", "zh-HK", "排程规则编码_hk", "排程规则编码（租户+公司+工厂内业务唯一）"),

            // entity.apsschedulerule.schedulerulename
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulename", "en-US", "排程规则名称_us", "排程规则名称"),
            // entity.apsschedulerule.schedulerulename
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulename", "ja-JP", "排程规则名称_jp", "排程规则名称"),
            // entity.apsschedulerule.schedulerulename
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulename", "zh-CN", "排程规则名称", "排程规则名称"),
            // entity.apsschedulerule.schedulerulename
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulename", "zh-HK", "排程规则名称_hk", "排程规则名称"),

            // entity.apsschedulerule.prioritystrategy
            new CultureLineSeedItem("entity.apsschedulerule.prioritystrategy", "en-US", "优先级策略_us", "优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）"),
            // entity.apsschedulerule.prioritystrategy
            new CultureLineSeedItem("entity.apsschedulerule.prioritystrategy", "ja-JP", "优先级策略_jp", "优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）"),
            // entity.apsschedulerule.prioritystrategy
            new CultureLineSeedItem("entity.apsschedulerule.prioritystrategy", "zh-CN", "优先级策略", "优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）"),
            // entity.apsschedulerule.prioritystrategy
            new CultureLineSeedItem("entity.apsschedulerule.prioritystrategy", "zh-HK", "优先级策略_hk", "优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）"),

            // entity.apsschedulerule.tiebreakstrategy
            new CultureLineSeedItem("entity.apsschedulerule.tiebreakstrategy", "en-US", "平手打破策略_us", "平手打破策略（0=订单号 1=数量大优先 2=数量小优先）"),
            // entity.apsschedulerule.tiebreakstrategy
            new CultureLineSeedItem("entity.apsschedulerule.tiebreakstrategy", "ja-JP", "平手打破策略_jp", "平手打破策略（0=订单号 1=数量大优先 2=数量小优先）"),
            // entity.apsschedulerule.tiebreakstrategy
            new CultureLineSeedItem("entity.apsschedulerule.tiebreakstrategy", "zh-CN", "平手打破策略", "平手打破策略（0=订单号 1=数量大优先 2=数量小优先）"),
            // entity.apsschedulerule.tiebreakstrategy
            new CultureLineSeedItem("entity.apsschedulerule.tiebreakstrategy", "zh-HK", "平手打破策略_hk", "平手打破策略（0=订单号 1=数量大优先 2=数量小优先）"),

            // entity.apsschedulerule.prefersameworkcenter
            new CultureLineSeedItem("entity.apsschedulerule.prefersameworkcenter", "en-US", "优先同工作中心_us", "优先同工作中心（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsschedulerule.prefersameworkcenter
            new CultureLineSeedItem("entity.apsschedulerule.prefersameworkcenter", "ja-JP", "优先同工作中心_jp", "优先同工作中心（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsschedulerule.prefersameworkcenter
            new CultureLineSeedItem("entity.apsschedulerule.prefersameworkcenter", "zh-CN", "优先同工作中心", "优先同工作中心（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsschedulerule.prefersameworkcenter
            new CultureLineSeedItem("entity.apsschedulerule.prefersameworkcenter", "zh-HK", "优先同工作中心_hk", "优先同工作中心（字典 sys_yes_no；0=否 1=是）"),

            // entity.apsschedulerule.maxdailyloadpercent
            new CultureLineSeedItem("entity.apsschedulerule.maxdailyloadpercent", "en-US", "日负载上限百分比_us", "日负载上限百分比（1～200；默认 100）"),
            // entity.apsschedulerule.maxdailyloadpercent
            new CultureLineSeedItem("entity.apsschedulerule.maxdailyloadpercent", "ja-JP", "日负载上限百分比_jp", "日负载上限百分比（1～200；默认 100）"),
            // entity.apsschedulerule.maxdailyloadpercent
            new CultureLineSeedItem("entity.apsschedulerule.maxdailyloadpercent", "zh-CN", "日负载上限百分比", "日负载上限百分比（1～200；默认 100）"),
            // entity.apsschedulerule.maxdailyloadpercent
            new CultureLineSeedItem("entity.apsschedulerule.maxdailyloadpercent", "zh-HK", "日负载上限百分比_hk", "日负载上限百分比（1～200；默认 100）"),

            // entity.apsschedulerule.isdefault
            new CultureLineSeedItem("entity.apsschedulerule.isdefault", "en-US", "是否工厂默认_us", "是否工厂默认（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsschedulerule.isdefault
            new CultureLineSeedItem("entity.apsschedulerule.isdefault", "ja-JP", "是否工厂默认_jp", "是否工厂默认（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsschedulerule.isdefault
            new CultureLineSeedItem("entity.apsschedulerule.isdefault", "zh-CN", "是否工厂默认", "是否工厂默认（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsschedulerule.isdefault
            new CultureLineSeedItem("entity.apsschedulerule.isdefault", "zh-HK", "是否工厂默认_hk", "是否工厂默认（字典 sys_yes_no；0=否 1=是）"),

            // entity.apsschedulerule.ruledescription
            new CultureLineSeedItem("entity.apsschedulerule.ruledescription", "en-US", "规则说明_us", "规则说明"),
            // entity.apsschedulerule.ruledescription
            new CultureLineSeedItem("entity.apsschedulerule.ruledescription", "ja-JP", "规则说明_jp", "规则说明"),
            // entity.apsschedulerule.ruledescription
            new CultureLineSeedItem("entity.apsschedulerule.ruledescription", "zh-CN", "规则说明", "规则说明"),
            // entity.apsschedulerule.ruledescription
            new CultureLineSeedItem("entity.apsschedulerule.ruledescription", "zh-HK", "规则说明_hk", "规则说明"),

            // entity.apsschedulerule.schedulerulestatus
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulestatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsschedulerule.schedulerulestatus
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulestatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsschedulerule.schedulerulestatus
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulestatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsschedulerule.schedulerulestatus
            new CultureLineSeedItem("entity.apsschedulerule.schedulerulestatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
        cultureLine.ResourceGroup = "Aps";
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
