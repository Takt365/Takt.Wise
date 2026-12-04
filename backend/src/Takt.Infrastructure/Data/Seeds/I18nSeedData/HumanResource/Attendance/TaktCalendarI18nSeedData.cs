// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance
// 文件名称：TaktCalendarI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCalendar 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance;

/// <summary>
/// TaktCalendar 实体国际化翻译种子（键前缀 entity.calendar.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCalendarI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCalendar 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 calendar 实体翻译...", tenantCode);

        foreach (var item in GetCalendarTranslations())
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

        TaktLogger.Information("TaktCalendar 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCalendar 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.calendar._self / entity.calendar.{{field}}；ResourceGroup=Attendance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCalendarTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.calendar._self
            new CultureLineSeedItem("entity.calendar._self", "en-US", "Calendar Information_us", "实体名称"),
            // entity.calendar._self
            new CultureLineSeedItem("entity.calendar._self", "ja-JP", "工厂日历信息_jp", "实体名称"),
            // entity.calendar._self
            new CultureLineSeedItem("entity.calendar._self", "zh-CN", "工厂日历信息", "实体名称"),
            // entity.calendar._self
            new CultureLineSeedItem("entity.calendar._self", "zh-HK", "工厂日历信息_hk", "实体名称"),

            // entity.calendar.date
            new CultureLineSeedItem("entity.calendar.date", "en-US", "日历日期_us", "日历日期"),
            // entity.calendar.date
            new CultureLineSeedItem("entity.calendar.date", "ja-JP", "日历日期_jp", "日历日期"),
            // entity.calendar.date
            new CultureLineSeedItem("entity.calendar.date", "zh-CN", "日历日期", "日历日期"),
            // entity.calendar.date
            new CultureLineSeedItem("entity.calendar.date", "zh-HK", "日历日期_hk", "日历日期"),

            // entity.calendar.dayofmonth
            new CultureLineSeedItem("entity.calendar.dayofmonth", "en-US", "月内第几天_us", "月内第几天（1～31；由 CalendarDate 派生）"),
            // entity.calendar.dayofmonth
            new CultureLineSeedItem("entity.calendar.dayofmonth", "ja-JP", "月内第几天_jp", "月内第几天（1～31；由 CalendarDate 派生）"),
            // entity.calendar.dayofmonth
            new CultureLineSeedItem("entity.calendar.dayofmonth", "zh-CN", "月内第几天", "月内第几天（1～31；由 CalendarDate 派生）"),
            // entity.calendar.dayofmonth
            new CultureLineSeedItem("entity.calendar.dayofmonth", "zh-HK", "月内第几天_hk", "月内第几天（1～31；由 CalendarDate 派生）"),

            // entity.calendar.weekday
            new CultureLineSeedItem("entity.calendar.weekday", "en-US", "星期_us", "星期（1=周一 2=周二 3=周三 4=周四 5=周五 6=周六 7=周日；由 CalendarDate 派生）"),
            // entity.calendar.weekday
            new CultureLineSeedItem("entity.calendar.weekday", "ja-JP", "星期_jp", "星期（1=周一 2=周二 3=周三 4=周四 5=周五 6=周六 7=周日；由 CalendarDate 派生）"),
            // entity.calendar.weekday
            new CultureLineSeedItem("entity.calendar.weekday", "zh-CN", "星期", "星期（1=周一 2=周二 3=周三 4=周四 5=周五 6=周六 7=周日；由 CalendarDate 派生）"),
            // entity.calendar.weekday
            new CultureLineSeedItem("entity.calendar.weekday", "zh-HK", "星期_hk", "星期（1=周一 2=周二 3=周三 4=周四 5=周五 6=周六 7=周日；由 CalendarDate 派生）"),

            // entity.calendar.weekofyear
            new CultureLineSeedItem("entity.calendar.weekofyear", "en-US", "年内第几周_us", "年内第几周（ISO 8601；1～53；由 CalendarDate 派生）"),
            // entity.calendar.weekofyear
            new CultureLineSeedItem("entity.calendar.weekofyear", "ja-JP", "年内第几周_jp", "年内第几周（ISO 8601；1～53；由 CalendarDate 派生）"),
            // entity.calendar.weekofyear
            new CultureLineSeedItem("entity.calendar.weekofyear", "zh-CN", "年内第几周", "年内第几周（ISO 8601；1～53；由 CalendarDate 派生）"),
            // entity.calendar.weekofyear
            new CultureLineSeedItem("entity.calendar.weekofyear", "zh-HK", "年内第几周_hk", "年内第几周（ISO 8601；1～53；由 CalendarDate 派生）"),

            // entity.calendar.quarter
            new CultureLineSeedItem("entity.calendar.quarter", "en-US", "季度_us", "季度（1～4；自然年 Q1=1～3 月；由 CalendarDate 派生）"),
            // entity.calendar.quarter
            new CultureLineSeedItem("entity.calendar.quarter", "ja-JP", "季度_jp", "季度（1～4；自然年 Q1=1～3 月；由 CalendarDate 派生）"),
            // entity.calendar.quarter
            new CultureLineSeedItem("entity.calendar.quarter", "zh-CN", "季度", "季度（1～4；自然年 Q1=1～3 月；由 CalendarDate 派生）"),
            // entity.calendar.quarter
            new CultureLineSeedItem("entity.calendar.quarter", "zh-HK", "季度_hk", "季度（1～4；自然年 Q1=1～3 月；由 CalendarDate 派生）"),

            // entity.calendar.dayofquarter
            new CultureLineSeedItem("entity.calendar.dayofquarter", "en-US", "季内第几天_us", "季内第几天（1～92；自然年季度；由 CalendarDate 派生）"),
            // entity.calendar.dayofquarter
            new CultureLineSeedItem("entity.calendar.dayofquarter", "ja-JP", "季内第几天_jp", "季内第几天（1～92；自然年季度；由 CalendarDate 派生）"),
            // entity.calendar.dayofquarter
            new CultureLineSeedItem("entity.calendar.dayofquarter", "zh-CN", "季内第几天", "季内第几天（1～92；自然年季度；由 CalendarDate 派生）"),
            // entity.calendar.dayofquarter
            new CultureLineSeedItem("entity.calendar.dayofquarter", "zh-HK", "季内第几天_hk", "季内第几天（1～92；自然年季度；由 CalendarDate 派生）"),

            // entity.calendar.dayofyear
            new CultureLineSeedItem("entity.calendar.dayofyear", "en-US", "年内第几天_us", "年内第几天（1～366；由 CalendarDate 派生）"),
            // entity.calendar.dayofyear
            new CultureLineSeedItem("entity.calendar.dayofyear", "ja-JP", "年内第几天_jp", "年内第几天（1～366；由 CalendarDate 派生）"),
            // entity.calendar.dayofyear
            new CultureLineSeedItem("entity.calendar.dayofyear", "zh-CN", "年内第几天", "年内第几天（1～366；由 CalendarDate 派生）"),
            // entity.calendar.dayofyear
            new CultureLineSeedItem("entity.calendar.dayofyear", "zh-HK", "年内第几天_hk", "年内第几天（1～366；由 CalendarDate 派生）"),

            // entity.calendar.isworkingday
            new CultureLineSeedItem("entity.calendar.isworkingday", "en-US", "是否工作日_us", "是否工作日（字典 humanresource_attendance_holiday_working_day_type；0=非工作日 1=工作日 2=半天等）"),
            // entity.calendar.isworkingday
            new CultureLineSeedItem("entity.calendar.isworkingday", "ja-JP", "是否工作日_jp", "是否工作日（字典 humanresource_attendance_holiday_working_day_type；0=非工作日 1=工作日 2=半天等）"),
            // entity.calendar.isworkingday
            new CultureLineSeedItem("entity.calendar.isworkingday", "zh-CN", "是否工作日", "是否工作日（字典 humanresource_attendance_holiday_working_day_type；0=非工作日 1=工作日 2=半天等）"),
            // entity.calendar.isworkingday
            new CultureLineSeedItem("entity.calendar.isworkingday", "zh-HK", "是否工作日_hk", "是否工作日（字典 humanresource_attendance_holiday_working_day_type；0=非工作日 1=工作日 2=半天等）"),

            // entity.calendar.holidayid
            new CultureLineSeedItem("entity.calendar.holidayid", "en-US", "关联假日ID_us", "关联假日（选项 TaktHolidays/options；DictValue=Id）"),
            // entity.calendar.holidayid
            new CultureLineSeedItem("entity.calendar.holidayid", "ja-JP", "关联假日ID_jp", "关联假日（选项 TaktHolidays/options；DictValue=Id）"),
            // entity.calendar.holidayid
            new CultureLineSeedItem("entity.calendar.holidayid", "zh-CN", "关联假日ID", "关联假日（选项 TaktHolidays/options；DictValue=Id）"),
            // entity.calendar.holidayid
            new CultureLineSeedItem("entity.calendar.holidayid", "zh-HK", "关联假日ID_hk", "关联假日（选项 TaktHolidays/options；DictValue=Id）"),

            // entity.calendar.shiftid
            new CultureLineSeedItem("entity.calendar.shiftid", "en-US", "关联班次ID_us", "关联班次（选项 TaktWorkShifts/options；DictValue=Id）"),
            // entity.calendar.shiftid
            new CultureLineSeedItem("entity.calendar.shiftid", "ja-JP", "关联班次ID_jp", "关联班次（选项 TaktWorkShifts/options；DictValue=Id）"),
            // entity.calendar.shiftid
            new CultureLineSeedItem("entity.calendar.shiftid", "zh-CN", "关联班次ID", "关联班次（选项 TaktWorkShifts/options；DictValue=Id）"),
            // entity.calendar.shiftid
            new CultureLineSeedItem("entity.calendar.shiftid", "zh-HK", "关联班次ID_hk", "关联班次（选项 TaktWorkShifts/options；DictValue=Id）"),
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
        cultureLine.ResourceGroup = "Attendance";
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
