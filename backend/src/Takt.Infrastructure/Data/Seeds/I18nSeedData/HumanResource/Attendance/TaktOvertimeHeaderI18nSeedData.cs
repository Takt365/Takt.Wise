// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance
// 文件名称：TaktOvertimeHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktOvertimeHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktOvertimeHeader 实体国际化翻译种子（键前缀 entity.overtimeheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktOvertimeHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktOvertimeHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 overtimeheader 实体翻译...", tenantCode);

        foreach (var item in GetOvertimeHeaderTranslations())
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

        TaktLogger.Information("TaktOvertimeHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktOvertimeHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.overtimeheader._self / entity.overtimeheader.{{field}}；ResourceGroup=Attendance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetOvertimeHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.overtimeheader._self
            new CultureLineSeedItem("entity.overtimeheader._self", "en-US", "Overtime Header Information_us", "实体名称"),
            // entity.overtimeheader._self
            new CultureLineSeedItem("entity.overtimeheader._self", "ja-JP", "加班申请信息_jp", "实体名称"),
            // entity.overtimeheader._self
            new CultureLineSeedItem("entity.overtimeheader._self", "zh-CN", "加班申请信息", "实体名称"),
            // entity.overtimeheader._self
            new CultureLineSeedItem("entity.overtimeheader._self", "zh-HK", "加班申请信息_hk", "实体名称"),

            // entity.overtimeheader.deptid
            new CultureLineSeedItem("entity.overtimeheader.deptid", "en-US", "部门ID_us", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.overtimeheader.deptid
            new CultureLineSeedItem("entity.overtimeheader.deptid", "ja-JP", "部门ID_jp", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.overtimeheader.deptid
            new CultureLineSeedItem("entity.overtimeheader.deptid", "zh-CN", "部门ID", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.overtimeheader.deptid
            new CultureLineSeedItem("entity.overtimeheader.deptid", "zh-HK", "部门ID_hk", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.overtimeheader.deptname
            new CultureLineSeedItem("entity.overtimeheader.deptname", "en-US", "部门名称_us", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.overtimeheader.deptname
            new CultureLineSeedItem("entity.overtimeheader.deptname", "ja-JP", "部门名称_jp", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.overtimeheader.deptname
            new CultureLineSeedItem("entity.overtimeheader.deptname", "zh-CN", "部门名称", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.overtimeheader.deptname
            new CultureLineSeedItem("entity.overtimeheader.deptname", "zh-HK", "部门名称_hk", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),

            // entity.overtimeheader.overtimedate
            new CultureLineSeedItem("entity.overtimeheader.overtimedate", "en-US", "加班日期_us", "加班归属日期"),
            // entity.overtimeheader.overtimedate
            new CultureLineSeedItem("entity.overtimeheader.overtimedate", "ja-JP", "加班日期_jp", "加班归属日期"),
            // entity.overtimeheader.overtimedate
            new CultureLineSeedItem("entity.overtimeheader.overtimedate", "zh-CN", "加班日期", "加班归属日期"),
            // entity.overtimeheader.overtimedate
            new CultureLineSeedItem("entity.overtimeheader.overtimedate", "zh-HK", "加班日期_hk", "加班归属日期"),

            // entity.overtimeheader.plannedstarttime
            new CultureLineSeedItem("entity.overtimeheader.plannedstarttime", "en-US", "计划开始时间_us", "计划加班开始时间"),
            // entity.overtimeheader.plannedstarttime
            new CultureLineSeedItem("entity.overtimeheader.plannedstarttime", "ja-JP", "计划开始时间_jp", "计划加班开始时间"),
            // entity.overtimeheader.plannedstarttime
            new CultureLineSeedItem("entity.overtimeheader.plannedstarttime", "zh-CN", "计划开始时间", "计划加班开始时间"),
            // entity.overtimeheader.plannedstarttime
            new CultureLineSeedItem("entity.overtimeheader.plannedstarttime", "zh-HK", "计划开始时间_hk", "计划加班开始时间"),

            // entity.overtimeheader.plannedendtime
            new CultureLineSeedItem("entity.overtimeheader.plannedendtime", "en-US", "计划结束时间_us", "计划加班结束时间"),
            // entity.overtimeheader.plannedendtime
            new CultureLineSeedItem("entity.overtimeheader.plannedendtime", "ja-JP", "计划结束时间_jp", "计划加班结束时间"),
            // entity.overtimeheader.plannedendtime
            new CultureLineSeedItem("entity.overtimeheader.plannedendtime", "zh-CN", "计划结束时间", "计划加班结束时间"),
            // entity.overtimeheader.plannedendtime
            new CultureLineSeedItem("entity.overtimeheader.plannedendtime", "zh-HK", "计划结束时间_hk", "计划加班结束时间"),

            // entity.overtimeheader.totalemployees
            new CultureLineSeedItem("entity.overtimeheader.totalemployees", "en-US", "加班总人数_us", "加班总人数"),
            // entity.overtimeheader.totalemployees
            new CultureLineSeedItem("entity.overtimeheader.totalemployees", "ja-JP", "加班总人数_jp", "加班总人数"),
            // entity.overtimeheader.totalemployees
            new CultureLineSeedItem("entity.overtimeheader.totalemployees", "zh-CN", "加班总人数", "加班总人数"),
            // entity.overtimeheader.totalemployees
            new CultureLineSeedItem("entity.overtimeheader.totalemployees", "zh-HK", "加班总人数_hk", "加班总人数"),

            // entity.overtimeheader.totalplannedhours
            new CultureLineSeedItem("entity.overtimeheader.totalplannedhours", "en-US", "计划总小时数_us", "计划加班总小时数"),
            // entity.overtimeheader.totalplannedhours
            new CultureLineSeedItem("entity.overtimeheader.totalplannedhours", "ja-JP", "计划总小时数_jp", "计划加班总小时数"),
            // entity.overtimeheader.totalplannedhours
            new CultureLineSeedItem("entity.overtimeheader.totalplannedhours", "zh-CN", "计划总小时数", "计划加班总小时数"),
            // entity.overtimeheader.totalplannedhours
            new CultureLineSeedItem("entity.overtimeheader.totalplannedhours", "zh-HK", "计划总小时数_hk", "计划加班总小时数"),

            // entity.overtimeheader.totalactualhours
            new CultureLineSeedItem("entity.overtimeheader.totalactualhours", "en-US", "实际总小时数_us", "实际加班总小时数"),
            // entity.overtimeheader.totalactualhours
            new CultureLineSeedItem("entity.overtimeheader.totalactualhours", "ja-JP", "实际总小时数_jp", "实际加班总小时数"),
            // entity.overtimeheader.totalactualhours
            new CultureLineSeedItem("entity.overtimeheader.totalactualhours", "zh-CN", "实际总小时数", "实际加班总小时数"),
            // entity.overtimeheader.totalactualhours
            new CultureLineSeedItem("entity.overtimeheader.totalactualhours", "zh-HK", "实际总小时数_hk", "实际加班总小时数"),

            // entity.overtimeheader.overtimetype
            new CultureLineSeedItem("entity.overtimeheader.overtimetype", "en-US", "加班类型_us", "加班类型（字典 humanresource_attendance_overtime_type；0=工作日加班 1=休息日加班 2=法定节假日加班）"),
            // entity.overtimeheader.overtimetype
            new CultureLineSeedItem("entity.overtimeheader.overtimetype", "ja-JP", "加班类型_jp", "加班类型（字典 humanresource_attendance_overtime_type；0=工作日加班 1=休息日加班 2=法定节假日加班）"),
            // entity.overtimeheader.overtimetype
            new CultureLineSeedItem("entity.overtimeheader.overtimetype", "zh-CN", "加班类型", "加班类型（字典 humanresource_attendance_overtime_type；0=工作日加班 1=休息日加班 2=法定节假日加班）"),
            // entity.overtimeheader.overtimetype
            new CultureLineSeedItem("entity.overtimeheader.overtimetype", "zh-HK", "加班类型_hk", "加班类型（字典 humanresource_attendance_overtime_type；0=工作日加班 1=休息日加班 2=法定节假日加班）"),

            // entity.overtimeheader.reason
            new CultureLineSeedItem("entity.overtimeheader.reason", "en-US", "加班原因_us", "加班原因"),
            // entity.overtimeheader.reason
            new CultureLineSeedItem("entity.overtimeheader.reason", "ja-JP", "加班原因_jp", "加班原因"),
            // entity.overtimeheader.reason
            new CultureLineSeedItem("entity.overtimeheader.reason", "zh-CN", "加班原因", "加班原因"),
            // entity.overtimeheader.reason
            new CultureLineSeedItem("entity.overtimeheader.reason", "zh-HK", "加班原因_hk", "加班原因"),

            // entity.overtimeheader.handlingby
            new CultureLineSeedItem("entity.overtimeheader.handlingby", "en-US", "经办人ID_us", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.overtimeheader.handlingby
            new CultureLineSeedItem("entity.overtimeheader.handlingby", "ja-JP", "经办人ID_jp", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.overtimeheader.handlingby
            new CultureLineSeedItem("entity.overtimeheader.handlingby", "zh-CN", "经办人ID", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.overtimeheader.handlingby
            new CultureLineSeedItem("entity.overtimeheader.handlingby", "zh-HK", "经办人ID_hk", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.overtimeheader.handlingbyname
            new CultureLineSeedItem("entity.overtimeheader.handlingbyname", "en-US", "经办人名称_us", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.overtimeheader.handlingbyname
            new CultureLineSeedItem("entity.overtimeheader.handlingbyname", "ja-JP", "经办人名称_jp", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.overtimeheader.handlingbyname
            new CultureLineSeedItem("entity.overtimeheader.handlingbyname", "zh-CN", "经办人名称", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.overtimeheader.handlingbyname
            new CultureLineSeedItem("entity.overtimeheader.handlingbyname", "zh-HK", "经办人名称_hk", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.overtimeheader.handlingat
            new CultureLineSeedItem("entity.overtimeheader.handlingat", "en-US", "经办时间_us", "经办时间"),
            // entity.overtimeheader.handlingat
            new CultureLineSeedItem("entity.overtimeheader.handlingat", "ja-JP", "经办时间_jp", "经办时间"),
            // entity.overtimeheader.handlingat
            new CultureLineSeedItem("entity.overtimeheader.handlingat", "zh-CN", "经办时间", "经办时间"),
            // entity.overtimeheader.handlingat
            new CultureLineSeedItem("entity.overtimeheader.handlingat", "zh-HK", "经办时间_hk", "经办时间"),

            // entity.overtimeheader.handlingcomment
            new CultureLineSeedItem("entity.overtimeheader.handlingcomment", "en-US", "经办备注_us", "经办备注"),
            // entity.overtimeheader.handlingcomment
            new CultureLineSeedItem("entity.overtimeheader.handlingcomment", "ja-JP", "经办备注_jp", "经办备注"),
            // entity.overtimeheader.handlingcomment
            new CultureLineSeedItem("entity.overtimeheader.handlingcomment", "zh-CN", "经办备注", "经办备注"),
            // entity.overtimeheader.handlingcomment
            new CultureLineSeedItem("entity.overtimeheader.handlingcomment", "zh-HK", "经办备注_hk", "经办备注"),

            // entity.overtimeheader.overtimestatus
            new CultureLineSeedItem("entity.overtimeheader.overtimestatus", "en-US", "加班状态_us", "加班状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
            // entity.overtimeheader.overtimestatus
            new CultureLineSeedItem("entity.overtimeheader.overtimestatus", "ja-JP", "加班状态_jp", "加班状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
            // entity.overtimeheader.overtimestatus
            new CultureLineSeedItem("entity.overtimeheader.overtimestatus", "zh-CN", "加班状态", "加班状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
            // entity.overtimeheader.overtimestatus
            new CultureLineSeedItem("entity.overtimeheader.overtimestatus", "zh-HK", "加班状态_hk", "加班状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),

            // entity.overtimeheader.lines
            new CultureLineSeedItem("entity.overtimeheader.lines", "en-US", "加班明细列表_us", "加班明细列表"),
            // entity.overtimeheader.lines
            new CultureLineSeedItem("entity.overtimeheader.lines", "ja-JP", "加班明细列表_jp", "加班明细列表"),
            // entity.overtimeheader.lines
            new CultureLineSeedItem("entity.overtimeheader.lines", "zh-CN", "加班明细列表", "加班明细列表"),
            // entity.overtimeheader.lines
            new CultureLineSeedItem("entity.overtimeheader.lines", "zh-HK", "加班明细列表_hk", "加班明细列表"),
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
