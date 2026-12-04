// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance
// 文件名称：TaktShiftScheduleI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktShiftSchedule 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktShiftSchedule 实体国际化翻译种子（键前缀 entity.shiftschedule.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktShiftScheduleI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktShiftSchedule 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 shiftschedule 实体翻译...", tenantCode);

        foreach (var item in GetShiftScheduleTranslations())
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

        TaktLogger.Information("TaktShiftSchedule 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktShiftSchedule 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.shiftschedule._self / entity.shiftschedule.{{field}}；ResourceGroup=Attendance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetShiftScheduleTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.shiftschedule._self
            new CultureLineSeedItem("entity.shiftschedule._self", "en-US", "Shift Schedule Information_us", "实体名称"),
            // entity.shiftschedule._self
            new CultureLineSeedItem("entity.shiftschedule._self", "ja-JP", "排班计划信息_jp", "实体名称"),
            // entity.shiftschedule._self
            new CultureLineSeedItem("entity.shiftschedule._self", "zh-CN", "排班计划信息", "实体名称"),
            // entity.shiftschedule._self
            new CultureLineSeedItem("entity.shiftschedule._self", "zh-HK", "排班计划信息_hk", "实体名称"),

            // entity.shiftschedule.scheduletype
            new CultureLineSeedItem("entity.shiftschedule.scheduletype", "en-US", "排班类别_us", "排班类别（字典 humanresource_attendance_schedule_type；0=部门 1=人员）"),
            // entity.shiftschedule.scheduletype
            new CultureLineSeedItem("entity.shiftschedule.scheduletype", "ja-JP", "排班类别_jp", "排班类别（字典 humanresource_attendance_schedule_type；0=部门 1=人员）"),
            // entity.shiftschedule.scheduletype
            new CultureLineSeedItem("entity.shiftschedule.scheduletype", "zh-CN", "排班类别", "排班类别（字典 humanresource_attendance_schedule_type；0=部门 1=人员）"),
            // entity.shiftschedule.scheduletype
            new CultureLineSeedItem("entity.shiftschedule.scheduletype", "zh-HK", "排班类别_hk", "排班类别（字典 humanresource_attendance_schedule_type；0=部门 1=人员）"),

            // entity.shiftschedule.deptid
            new CultureLineSeedItem("entity.shiftschedule.deptid", "en-US", "部门ID_us", "部门（选项 TaktDepts/tree-options；DictValue=Id；ScheduleType=0 时必填）"),
            // entity.shiftschedule.deptid
            new CultureLineSeedItem("entity.shiftschedule.deptid", "ja-JP", "部门ID_jp", "部门（选项 TaktDepts/tree-options；DictValue=Id；ScheduleType=0 时必填）"),
            // entity.shiftschedule.deptid
            new CultureLineSeedItem("entity.shiftschedule.deptid", "zh-CN", "部门ID", "部门（选项 TaktDepts/tree-options；DictValue=Id；ScheduleType=0 时必填）"),
            // entity.shiftschedule.deptid
            new CultureLineSeedItem("entity.shiftschedule.deptid", "zh-HK", "部门ID_hk", "部门（选项 TaktDepts/tree-options；DictValue=Id；ScheduleType=0 时必填）"),

            // entity.shiftschedule.deptname
            new CultureLineSeedItem("entity.shiftschedule.deptname", "en-US", "部门名称_us", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.shiftschedule.deptname
            new CultureLineSeedItem("entity.shiftschedule.deptname", "ja-JP", "部门名称_jp", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.shiftschedule.deptname
            new CultureLineSeedItem("entity.shiftschedule.deptname", "zh-CN", "部门名称", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.shiftschedule.deptname
            new CultureLineSeedItem("entity.shiftschedule.deptname", "zh-HK", "部门名称_hk", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),

            // entity.shiftschedule.employeeid
            new CultureLineSeedItem("entity.shiftschedule.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id；ScheduleType=1 时必填）"),
            // entity.shiftschedule.employeeid
            new CultureLineSeedItem("entity.shiftschedule.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id；ScheduleType=1 时必填）"),
            // entity.shiftschedule.employeeid
            new CultureLineSeedItem("entity.shiftschedule.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id；ScheduleType=1 时必填）"),
            // entity.shiftschedule.employeeid
            new CultureLineSeedItem("entity.shiftschedule.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id；ScheduleType=1 时必填）"),

            // entity.shiftschedule.employeename
            new CultureLineSeedItem("entity.shiftschedule.employeename", "en-US", "员工名称_us", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.shiftschedule.employeename
            new CultureLineSeedItem("entity.shiftschedule.employeename", "ja-JP", "员工名称_jp", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.shiftschedule.employeename
            new CultureLineSeedItem("entity.shiftschedule.employeename", "zh-CN", "员工名称", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.shiftschedule.employeename
            new CultureLineSeedItem("entity.shiftschedule.employeename", "zh-HK", "员工名称_hk", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.shiftschedule.scheduledate
            new CultureLineSeedItem("entity.shiftschedule.scheduledate", "en-US", "排班日期_us", "排班日期"),
            // entity.shiftschedule.scheduledate
            new CultureLineSeedItem("entity.shiftschedule.scheduledate", "ja-JP", "排班日期_jp", "排班日期"),
            // entity.shiftschedule.scheduledate
            new CultureLineSeedItem("entity.shiftschedule.scheduledate", "zh-CN", "排班日期", "排班日期"),
            // entity.shiftschedule.scheduledate
            new CultureLineSeedItem("entity.shiftschedule.scheduledate", "zh-HK", "排班日期_hk", "排班日期"),

            // entity.shiftschedule.shiftid
            new CultureLineSeedItem("entity.shiftschedule.shiftid", "en-US", "班次ID_us", "班次（选项 TaktWorkShifts/options；DictValue=Id）"),
            // entity.shiftschedule.shiftid
            new CultureLineSeedItem("entity.shiftschedule.shiftid", "ja-JP", "班次ID_jp", "班次（选项 TaktWorkShifts/options；DictValue=Id）"),
            // entity.shiftschedule.shiftid
            new CultureLineSeedItem("entity.shiftschedule.shiftid", "zh-CN", "班次ID", "班次（选项 TaktWorkShifts/options；DictValue=Id）"),
            // entity.shiftschedule.shiftid
            new CultureLineSeedItem("entity.shiftschedule.shiftid", "zh-HK", "班次ID_hk", "班次（选项 TaktWorkShifts/options；DictValue=Id）"),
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
