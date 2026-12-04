// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance
// 文件名称：TaktTripHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktTripHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktTripHeader 实体国际化翻译种子（键前缀 entity.tripheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktTripHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktTripHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 tripheader 实体翻译...", tenantCode);

        foreach (var item in GetTripHeaderTranslations())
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

        TaktLogger.Information("TaktTripHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktTripHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.tripheader._self / entity.tripheader.{{field}}；ResourceGroup=Attendance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetTripHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.tripheader._self
            new CultureLineSeedItem("entity.tripheader._self", "en-US", "Trip Header Information_us", "实体名称"),
            // entity.tripheader._self
            new CultureLineSeedItem("entity.tripheader._self", "ja-JP", "出差申请主表信息_jp", "实体名称"),
            // entity.tripheader._self
            new CultureLineSeedItem("entity.tripheader._self", "zh-CN", "出差申请主表信息", "实体名称"),
            // entity.tripheader._self
            new CultureLineSeedItem("entity.tripheader._self", "zh-HK", "出差申请主表信息_hk", "实体名称"),

            // entity.tripheader.tripcode
            new CultureLineSeedItem("entity.tripheader.tripcode", "en-US", "出差单号_us", "出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）"),
            // entity.tripheader.tripcode
            new CultureLineSeedItem("entity.tripheader.tripcode", "ja-JP", "出差单号_jp", "出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）"),
            // entity.tripheader.tripcode
            new CultureLineSeedItem("entity.tripheader.tripcode", "zh-CN", "出差单号", "出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）"),
            // entity.tripheader.tripcode
            new CultureLineSeedItem("entity.tripheader.tripcode", "zh-HK", "出差单号_hk", "出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）"),

            // entity.tripheader.deptid
            new CultureLineSeedItem("entity.tripheader.deptid", "en-US", "部门ID_us", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.tripheader.deptid
            new CultureLineSeedItem("entity.tripheader.deptid", "ja-JP", "部门ID_jp", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.tripheader.deptid
            new CultureLineSeedItem("entity.tripheader.deptid", "zh-CN", "部门ID", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.tripheader.deptid
            new CultureLineSeedItem("entity.tripheader.deptid", "zh-HK", "部门ID_hk", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.tripheader.deptname
            new CultureLineSeedItem("entity.tripheader.deptname", "en-US", "部门名称_us", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.tripheader.deptname
            new CultureLineSeedItem("entity.tripheader.deptname", "ja-JP", "部门名称_jp", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.tripheader.deptname
            new CultureLineSeedItem("entity.tripheader.deptname", "zh-CN", "部门名称", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.tripheader.deptname
            new CultureLineSeedItem("entity.tripheader.deptname", "zh-HK", "部门名称_hk", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),

            // entity.tripheader.triptype
            new CultureLineSeedItem("entity.tripheader.triptype", "en-US", "出差类型_us", "出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）"),
            // entity.tripheader.triptype
            new CultureLineSeedItem("entity.tripheader.triptype", "ja-JP", "出差类型_jp", "出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）"),
            // entity.tripheader.triptype
            new CultureLineSeedItem("entity.tripheader.triptype", "zh-CN", "出差类型", "出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）"),
            // entity.tripheader.triptype
            new CultureLineSeedItem("entity.tripheader.triptype", "zh-HK", "出差类型_hk", "出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）"),

            // entity.tripheader.destination
            new CultureLineSeedItem("entity.tripheader.destination", "en-US", "出差目的地_us", "出差目的地"),
            // entity.tripheader.destination
            new CultureLineSeedItem("entity.tripheader.destination", "ja-JP", "出差目的地_jp", "出差目的地"),
            // entity.tripheader.destination
            new CultureLineSeedItem("entity.tripheader.destination", "zh-CN", "出差目的地", "出差目的地"),
            // entity.tripheader.destination
            new CultureLineSeedItem("entity.tripheader.destination", "zh-HK", "出差目的地_hk", "出差目的地"),

            // entity.tripheader.startdate
            new CultureLineSeedItem("entity.tripheader.startdate", "en-US", "开始日期_us", "开始日期"),
            // entity.tripheader.startdate
            new CultureLineSeedItem("entity.tripheader.startdate", "ja-JP", "开始日期_jp", "开始日期"),
            // entity.tripheader.startdate
            new CultureLineSeedItem("entity.tripheader.startdate", "zh-CN", "开始日期", "开始日期"),
            // entity.tripheader.startdate
            new CultureLineSeedItem("entity.tripheader.startdate", "zh-HK", "开始日期_hk", "开始日期"),

            // entity.tripheader.enddate
            new CultureLineSeedItem("entity.tripheader.enddate", "en-US", "结束日期_us", "结束日期"),
            // entity.tripheader.enddate
            new CultureLineSeedItem("entity.tripheader.enddate", "ja-JP", "结束日期_jp", "结束日期"),
            // entity.tripheader.enddate
            new CultureLineSeedItem("entity.tripheader.enddate", "zh-CN", "结束日期", "结束日期"),
            // entity.tripheader.enddate
            new CultureLineSeedItem("entity.tripheader.enddate", "zh-HK", "结束日期_hk", "结束日期"),

            // entity.tripheader.planneddays
            new CultureLineSeedItem("entity.tripheader.planneddays", "en-US", "计划出差天数_us", "计划出差天数"),
            // entity.tripheader.planneddays
            new CultureLineSeedItem("entity.tripheader.planneddays", "ja-JP", "计划出差天数_jp", "计划出差天数"),
            // entity.tripheader.planneddays
            new CultureLineSeedItem("entity.tripheader.planneddays", "zh-CN", "计划出差天数", "计划出差天数"),
            // entity.tripheader.planneddays
            new CultureLineSeedItem("entity.tripheader.planneddays", "zh-HK", "计划出差天数_hk", "计划出差天数"),

            // entity.tripheader.totalemployees
            new CultureLineSeedItem("entity.tripheader.totalemployees", "en-US", "出差总人数_us", "出差总人数"),
            // entity.tripheader.totalemployees
            new CultureLineSeedItem("entity.tripheader.totalemployees", "ja-JP", "出差总人数_jp", "出差总人数"),
            // entity.tripheader.totalemployees
            new CultureLineSeedItem("entity.tripheader.totalemployees", "zh-CN", "出差总人数", "出差总人数"),
            // entity.tripheader.totalemployees
            new CultureLineSeedItem("entity.tripheader.totalemployees", "zh-HK", "出差总人数_hk", "出差总人数"),

            // entity.tripheader.reason
            new CultureLineSeedItem("entity.tripheader.reason", "en-US", "出差事由_us", "出差事由"),
            // entity.tripheader.reason
            new CultureLineSeedItem("entity.tripheader.reason", "ja-JP", "出差事由_jp", "出差事由"),
            // entity.tripheader.reason
            new CultureLineSeedItem("entity.tripheader.reason", "zh-CN", "出差事由", "出差事由"),
            // entity.tripheader.reason
            new CultureLineSeedItem("entity.tripheader.reason", "zh-HK", "出差事由_hk", "出差事由"),

            // entity.tripheader.handlingby
            new CultureLineSeedItem("entity.tripheader.handlingby", "en-US", "经办人ID_us", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.tripheader.handlingby
            new CultureLineSeedItem("entity.tripheader.handlingby", "ja-JP", "经办人ID_jp", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.tripheader.handlingby
            new CultureLineSeedItem("entity.tripheader.handlingby", "zh-CN", "经办人ID", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.tripheader.handlingby
            new CultureLineSeedItem("entity.tripheader.handlingby", "zh-HK", "经办人ID_hk", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.tripheader.handlingbyname
            new CultureLineSeedItem("entity.tripheader.handlingbyname", "en-US", "经办人名称_us", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.tripheader.handlingbyname
            new CultureLineSeedItem("entity.tripheader.handlingbyname", "ja-JP", "经办人名称_jp", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.tripheader.handlingbyname
            new CultureLineSeedItem("entity.tripheader.handlingbyname", "zh-CN", "经办人名称", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.tripheader.handlingbyname
            new CultureLineSeedItem("entity.tripheader.handlingbyname", "zh-HK", "经办人名称_hk", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.tripheader.handlingat
            new CultureLineSeedItem("entity.tripheader.handlingat", "en-US", "经办时间_us", "经办时间"),
            // entity.tripheader.handlingat
            new CultureLineSeedItem("entity.tripheader.handlingat", "ja-JP", "经办时间_jp", "经办时间"),
            // entity.tripheader.handlingat
            new CultureLineSeedItem("entity.tripheader.handlingat", "zh-CN", "经办时间", "经办时间"),
            // entity.tripheader.handlingat
            new CultureLineSeedItem("entity.tripheader.handlingat", "zh-HK", "经办时间_hk", "经办时间"),

            // entity.tripheader.handlingcomment
            new CultureLineSeedItem("entity.tripheader.handlingcomment", "en-US", "经办备注_us", "经办备注"),
            // entity.tripheader.handlingcomment
            new CultureLineSeedItem("entity.tripheader.handlingcomment", "ja-JP", "经办备注_jp", "经办备注"),
            // entity.tripheader.handlingcomment
            new CultureLineSeedItem("entity.tripheader.handlingcomment", "zh-CN", "经办备注", "经办备注"),
            // entity.tripheader.handlingcomment
            new CultureLineSeedItem("entity.tripheader.handlingcomment", "zh-HK", "经办备注_hk", "经办备注"),

            // entity.tripheader.tripstatus
            new CultureLineSeedItem("entity.tripheader.tripstatus", "en-US", "出差状态_us", "出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
            // entity.tripheader.tripstatus
            new CultureLineSeedItem("entity.tripheader.tripstatus", "ja-JP", "出差状态_jp", "出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
            // entity.tripheader.tripstatus
            new CultureLineSeedItem("entity.tripheader.tripstatus", "zh-CN", "出差状态", "出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
            // entity.tripheader.tripstatus
            new CultureLineSeedItem("entity.tripheader.tripstatus", "zh-HK", "出差状态_hk", "出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),

            // entity.tripheader.lines
            new CultureLineSeedItem("entity.tripheader.lines", "en-US", "出差人员明细列表_us", "出差人员明细列表"),
            // entity.tripheader.lines
            new CultureLineSeedItem("entity.tripheader.lines", "ja-JP", "出差人员明细列表_jp", "出差人员明细列表"),
            // entity.tripheader.lines
            new CultureLineSeedItem("entity.tripheader.lines", "zh-CN", "出差人员明细列表", "出差人员明细列表"),
            // entity.tripheader.lines
            new CultureLineSeedItem("entity.tripheader.lines", "zh-HK", "出差人员明细列表_hk", "出差人员明细列表"),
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
