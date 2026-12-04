// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance
// 文件名称：TaktLeaveI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktLeave 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktLeave 实体国际化翻译种子（键前缀 entity.leave.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktLeaveI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktLeave 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 leave 实体翻译...", tenantCode);

        foreach (var item in GetLeaveTranslations())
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

        TaktLogger.Information("TaktLeave 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktLeave 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.leave._self / entity.leave.{{field}}；ResourceGroup=Attendance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetLeaveTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.leave._self
            new CultureLineSeedItem("entity.leave._self", "en-US", "Leave Information_us", "实体名称"),
            // entity.leave._self
            new CultureLineSeedItem("entity.leave._self", "ja-JP", "请假信息_jp", "实体名称"),
            // entity.leave._self
            new CultureLineSeedItem("entity.leave._self", "zh-CN", "请假信息", "实体名称"),
            // entity.leave._self
            new CultureLineSeedItem("entity.leave._self", "zh-HK", "请假信息_hk", "实体名称"),

            // entity.leave.employeeid
            new CultureLineSeedItem("entity.leave.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.leave.employeeid
            new CultureLineSeedItem("entity.leave.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.leave.employeeid
            new CultureLineSeedItem("entity.leave.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.leave.employeeid
            new CultureLineSeedItem("entity.leave.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.leave.employeename
            new CultureLineSeedItem("entity.leave.employeename", "en-US", "员工姓名_us", "员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.leave.employeename
            new CultureLineSeedItem("entity.leave.employeename", "ja-JP", "员工姓名_jp", "员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.leave.employeename
            new CultureLineSeedItem("entity.leave.employeename", "zh-CN", "员工姓名", "员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.leave.employeename
            new CultureLineSeedItem("entity.leave.employeename", "zh-HK", "员工姓名_hk", "员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.leave.deptid
            new CultureLineSeedItem("entity.leave.deptid", "en-US", "部门ID_us", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.leave.deptid
            new CultureLineSeedItem("entity.leave.deptid", "ja-JP", "部门ID_jp", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.leave.deptid
            new CultureLineSeedItem("entity.leave.deptid", "zh-CN", "部门ID", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.leave.deptid
            new CultureLineSeedItem("entity.leave.deptid", "zh-HK", "部门ID_hk", "部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.leave.deptname
            new CultureLineSeedItem("entity.leave.deptname", "en-US", "部门名称_us", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.leave.deptname
            new CultureLineSeedItem("entity.leave.deptname", "ja-JP", "部门名称_jp", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.leave.deptname
            new CultureLineSeedItem("entity.leave.deptname", "zh-CN", "部门名称", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.leave.deptname
            new CultureLineSeedItem("entity.leave.deptname", "zh-HK", "部门名称_hk", "部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),

            // entity.leave.type
            new CultureLineSeedItem("entity.leave.type", "en-US", "请假类型_us", "请假类型（字典 sys_leave_type；列存 DictValue）"),
            // entity.leave.type
            new CultureLineSeedItem("entity.leave.type", "ja-JP", "请假类型_jp", "请假类型（字典 sys_leave_type；列存 DictValue）"),
            // entity.leave.type
            new CultureLineSeedItem("entity.leave.type", "zh-CN", "请假类型", "请假类型（字典 sys_leave_type；列存 DictValue）"),
            // entity.leave.type
            new CultureLineSeedItem("entity.leave.type", "zh-HK", "请假类型_hk", "请假类型（字典 sys_leave_type；列存 DictValue）"),

            // entity.leave.startdate
            new CultureLineSeedItem("entity.leave.startdate", "en-US", "开始日期_us", "开始日期"),
            // entity.leave.startdate
            new CultureLineSeedItem("entity.leave.startdate", "ja-JP", "开始日期_jp", "开始日期"),
            // entity.leave.startdate
            new CultureLineSeedItem("entity.leave.startdate", "zh-CN", "开始日期", "开始日期"),
            // entity.leave.startdate
            new CultureLineSeedItem("entity.leave.startdate", "zh-HK", "开始日期_hk", "开始日期"),

            // entity.leave.enddate
            new CultureLineSeedItem("entity.leave.enddate", "en-US", "结束日期_us", "结束日期"),
            // entity.leave.enddate
            new CultureLineSeedItem("entity.leave.enddate", "ja-JP", "结束日期_jp", "结束日期"),
            // entity.leave.enddate
            new CultureLineSeedItem("entity.leave.enddate", "zh-CN", "结束日期", "结束日期"),
            // entity.leave.enddate
            new CultureLineSeedItem("entity.leave.enddate", "zh-HK", "结束日期_hk", "结束日期"),

            // entity.leave.reason
            new CultureLineSeedItem("entity.leave.reason", "en-US", "请假事由_us", "请假事由"),
            // entity.leave.reason
            new CultureLineSeedItem("entity.leave.reason", "ja-JP", "请假事由_jp", "请假事由"),
            // entity.leave.reason
            new CultureLineSeedItem("entity.leave.reason", "zh-CN", "请假事由", "请假事由"),
            // entity.leave.reason
            new CultureLineSeedItem("entity.leave.reason", "zh-HK", "请假事由_hk", "请假事由"),

            // entity.leave.attachments
            new CultureLineSeedItem("entity.leave.attachments", "en-US", "证明附件JSON_us", "证明附件（JSON 列表，由 TaktFile 统一上传）"),
            // entity.leave.attachments
            new CultureLineSeedItem("entity.leave.attachments", "ja-JP", "证明附件JSON_jp", "证明附件（JSON 列表，由 TaktFile 统一上传）"),
            // entity.leave.attachments
            new CultureLineSeedItem("entity.leave.attachments", "zh-CN", "证明附件JSON", "证明附件（JSON 列表，由 TaktFile 统一上传）"),
            // entity.leave.attachments
            new CultureLineSeedItem("entity.leave.attachments", "zh-HK", "证明附件JSON_hk", "证明附件（JSON 列表，由 TaktFile 统一上传）"),

            // entity.leave.handlingby
            new CultureLineSeedItem("entity.leave.handlingby", "en-US", "经办人ID_us", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.leave.handlingby
            new CultureLineSeedItem("entity.leave.handlingby", "ja-JP", "经办人ID_jp", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.leave.handlingby
            new CultureLineSeedItem("entity.leave.handlingby", "zh-CN", "经办人ID", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.leave.handlingby
            new CultureLineSeedItem("entity.leave.handlingby", "zh-HK", "经办人ID_hk", "经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.leave.handlingbyname
            new CultureLineSeedItem("entity.leave.handlingbyname", "en-US", "经办人名称_us", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.leave.handlingbyname
            new CultureLineSeedItem("entity.leave.handlingbyname", "ja-JP", "经办人名称_jp", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.leave.handlingbyname
            new CultureLineSeedItem("entity.leave.handlingbyname", "zh-CN", "经办人名称", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.leave.handlingbyname
            new CultureLineSeedItem("entity.leave.handlingbyname", "zh-HK", "经办人名称_hk", "经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.leave.handlingat
            new CultureLineSeedItem("entity.leave.handlingat", "en-US", "经办时间_us", "经办时间"),
            // entity.leave.handlingat
            new CultureLineSeedItem("entity.leave.handlingat", "ja-JP", "经办时间_jp", "经办时间"),
            // entity.leave.handlingat
            new CultureLineSeedItem("entity.leave.handlingat", "zh-CN", "经办时间", "经办时间"),
            // entity.leave.handlingat
            new CultureLineSeedItem("entity.leave.handlingat", "zh-HK", "经办时间_hk", "经办时间"),

            // entity.leave.handlingcomment
            new CultureLineSeedItem("entity.leave.handlingcomment", "en-US", "经办备注_us", "经办备注"),
            // entity.leave.handlingcomment
            new CultureLineSeedItem("entity.leave.handlingcomment", "ja-JP", "经办备注_jp", "经办备注"),
            // entity.leave.handlingcomment
            new CultureLineSeedItem("entity.leave.handlingcomment", "zh-CN", "经办备注", "经办备注"),
            // entity.leave.handlingcomment
            new CultureLineSeedItem("entity.leave.handlingcomment", "zh-HK", "经办备注_hk", "经办备注"),

            // entity.leave.status
            new CultureLineSeedItem("entity.leave.status", "en-US", "请假状态_us", "请假状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
            // entity.leave.status
            new CultureLineSeedItem("entity.leave.status", "ja-JP", "请假状态_jp", "请假状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
            // entity.leave.status
            new CultureLineSeedItem("entity.leave.status", "zh-CN", "请假状态", "请假状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
            // entity.leave.status
            new CultureLineSeedItem("entity.leave.status", "zh-HK", "请假状态_hk", "请假状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）"),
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
