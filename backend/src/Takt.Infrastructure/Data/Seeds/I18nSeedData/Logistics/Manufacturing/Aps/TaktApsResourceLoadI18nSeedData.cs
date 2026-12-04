// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktApsResourceLoadI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktApsResourceLoad 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktApsResourceLoad 实体国际化翻译种子（键前缀 entity.apsresourceload.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktApsResourceLoadI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktApsResourceLoad 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 apsresourceload 实体翻译...", tenantCode);

        foreach (var item in GetApsResourceLoadTranslations())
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

        TaktLogger.Information("TaktApsResourceLoad 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktApsResourceLoad 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.apsresourceload._self / entity.apsresourceload.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetApsResourceLoadTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.apsresourceload._self
            new CultureLineSeedItem("entity.apsresourceload._self", "en-US", "Aps Resource Load Information_us", "实体名称"),
            // entity.apsresourceload._self
            new CultureLineSeedItem("entity.apsresourceload._self", "ja-JP", "APS 资源负载信息_jp", "实体名称"),
            // entity.apsresourceload._self
            new CultureLineSeedItem("entity.apsresourceload._self", "zh-CN", "APS 资源负载信息", "实体名称"),
            // entity.apsresourceload._self
            new CultureLineSeedItem("entity.apsresourceload._self", "zh-HK", "APS 资源负载信息_hk", "实体名称"),

            // entity.apsresourceload.resourceloadcode
            new CultureLineSeedItem("entity.apsresourceload.resourceloadcode", "en-US", "资源负载编码_us", "资源负载编码（租户+公司+工厂内业务唯一）"),
            // entity.apsresourceload.resourceloadcode
            new CultureLineSeedItem("entity.apsresourceload.resourceloadcode", "ja-JP", "资源负载编码_jp", "资源负载编码（租户+公司+工厂内业务唯一）"),
            // entity.apsresourceload.resourceloadcode
            new CultureLineSeedItem("entity.apsresourceload.resourceloadcode", "zh-CN", "资源负载编码", "资源负载编码（租户+公司+工厂内业务唯一）"),
            // entity.apsresourceload.resourceloadcode
            new CultureLineSeedItem("entity.apsresourceload.resourceloadcode", "zh-HK", "资源负载编码_hk", "资源负载编码（租户+公司+工厂内业务唯一）"),

            // entity.apsresourceload.workcentercode
            new CultureLineSeedItem("entity.apsresourceload.workcentercode", "en-US", "工作中心编码_us", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.apsresourceload.workcentercode
            new CultureLineSeedItem("entity.apsresourceload.workcentercode", "ja-JP", "工作中心编码_jp", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.apsresourceload.workcentercode
            new CultureLineSeedItem("entity.apsresourceload.workcentercode", "zh-CN", "工作中心编码", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.apsresourceload.workcentercode
            new CultureLineSeedItem("entity.apsresourceload.workcentercode", "zh-HK", "工作中心编码_hk", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),

            // entity.apsresourceload.loaddate
            new CultureLineSeedItem("entity.apsresourceload.loaddate", "en-US", "负载日期_us", "负载日期"),
            // entity.apsresourceload.loaddate
            new CultureLineSeedItem("entity.apsresourceload.loaddate", "ja-JP", "负载日期_jp", "负载日期"),
            // entity.apsresourceload.loaddate
            new CultureLineSeedItem("entity.apsresourceload.loaddate", "zh-CN", "负载日期", "负载日期"),
            // entity.apsresourceload.loaddate
            new CultureLineSeedItem("entity.apsresourceload.loaddate", "zh-HK", "负载日期_hk", "负载日期"),

            // entity.apsresourceload.availableminutes
            new CultureLineSeedItem("entity.apsresourceload.availableminutes", "en-US", "可用分钟_us", "可用分钟"),
            // entity.apsresourceload.availableminutes
            new CultureLineSeedItem("entity.apsresourceload.availableminutes", "ja-JP", "可用分钟_jp", "可用分钟"),
            // entity.apsresourceload.availableminutes
            new CultureLineSeedItem("entity.apsresourceload.availableminutes", "zh-CN", "可用分钟", "可用分钟"),
            // entity.apsresourceload.availableminutes
            new CultureLineSeedItem("entity.apsresourceload.availableminutes", "zh-HK", "可用分钟_hk", "可用分钟"),

            // entity.apsresourceload.plannedminutes
            new CultureLineSeedItem("entity.apsresourceload.plannedminutes", "en-US", "已排分钟_us", "已排分钟"),
            // entity.apsresourceload.plannedminutes
            new CultureLineSeedItem("entity.apsresourceload.plannedminutes", "ja-JP", "已排分钟_jp", "已排分钟"),
            // entity.apsresourceload.plannedminutes
            new CultureLineSeedItem("entity.apsresourceload.plannedminutes", "zh-CN", "已排分钟", "已排分钟"),
            // entity.apsresourceload.plannedminutes
            new CultureLineSeedItem("entity.apsresourceload.plannedminutes", "zh-HK", "已排分钟_hk", "已排分钟"),

            // entity.apsresourceload.loadpercent
            new CultureLineSeedItem("entity.apsresourceload.loadpercent", "en-US", "负载率百分比_us", "负载率百分比（已排/可用×100；可用为 0 时为 0）"),
            // entity.apsresourceload.loadpercent
            new CultureLineSeedItem("entity.apsresourceload.loadpercent", "ja-JP", "负载率百分比_jp", "负载率百分比（已排/可用×100；可用为 0 时为 0）"),
            // entity.apsresourceload.loadpercent
            new CultureLineSeedItem("entity.apsresourceload.loadpercent", "zh-CN", "负载率百分比", "负载率百分比（已排/可用×100；可用为 0 时为 0）"),
            // entity.apsresourceload.loadpercent
            new CultureLineSeedItem("entity.apsresourceload.loadpercent", "zh-HK", "负载率百分比_hk", "负载率百分比（已排/可用×100；可用为 0 时为 0）"),

            // entity.apsresourceload.schedulecode
            new CultureLineSeedItem("entity.apsresourceload.schedulecode", "en-US", "关联排程编码_us", "关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 同长 Length=50）"),
            // entity.apsresourceload.schedulecode
            new CultureLineSeedItem("entity.apsresourceload.schedulecode", "ja-JP", "关联排程编码_jp", "关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 同长 Length=50）"),
            // entity.apsresourceload.schedulecode
            new CultureLineSeedItem("entity.apsresourceload.schedulecode", "zh-CN", "关联排程编码", "关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 同长 Length=50）"),
            // entity.apsresourceload.schedulecode
            new CultureLineSeedItem("entity.apsresourceload.schedulecode", "zh-HK", "关联排程编码_hk", "关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 同长 Length=50）"),

            // entity.apsresourceload.isoverload
            new CultureLineSeedItem("entity.apsresourceload.isoverload", "en-US", "是否过载_us", "是否过载（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsresourceload.isoverload
            new CultureLineSeedItem("entity.apsresourceload.isoverload", "ja-JP", "是否过载_jp", "是否过载（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsresourceload.isoverload
            new CultureLineSeedItem("entity.apsresourceload.isoverload", "zh-CN", "是否过载", "是否过载（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsresourceload.isoverload
            new CultureLineSeedItem("entity.apsresourceload.isoverload", "zh-HK", "是否过载_hk", "是否过载（字典 sys_yes_no；0=否 1=是）"),

            // entity.apsresourceload.resourceloadstatus
            new CultureLineSeedItem("entity.apsresourceload.resourceloadstatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsresourceload.resourceloadstatus
            new CultureLineSeedItem("entity.apsresourceload.resourceloadstatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsresourceload.resourceloadstatus
            new CultureLineSeedItem("entity.apsresourceload.resourceloadstatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsresourceload.resourceloadstatus
            new CultureLineSeedItem("entity.apsresourceload.resourceloadstatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
