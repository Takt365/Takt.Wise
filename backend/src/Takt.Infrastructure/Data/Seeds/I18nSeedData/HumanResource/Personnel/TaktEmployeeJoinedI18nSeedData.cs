// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel
// 文件名称：TaktEmployeeJoinedI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEmployeeJoined 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel;

/// <summary>
/// TaktEmployeeJoined 实体国际化翻译种子（键前缀 entity.employeejoined.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEmployeeJoinedI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEmployeeJoined 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 employeejoined 实体翻译...", tenantCode);

        foreach (var item in GetEmployeeJoinedTranslations())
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

        TaktLogger.Information("TaktEmployeeJoined 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEmployeeJoined 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.employeejoined._self / entity.employeejoined.{{field}}；ResourceGroup=Personnel；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEmployeeJoinedTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.employeejoined._self
            new CultureLineSeedItem("entity.employeejoined._self", "en-US", "Employee Joined Information_us", "实体名称"),
            // entity.employeejoined._self
            new CultureLineSeedItem("entity.employeejoined._self", "ja-JP", "员工入职上岗办理记录信息_jp", "实体名称"),
            // entity.employeejoined._self
            new CultureLineSeedItem("entity.employeejoined._self", "zh-CN", "员工入职上岗办理记录信息", "实体名称"),
            // entity.employeejoined._self
            new CultureLineSeedItem("entity.employeejoined._self", "zh-HK", "员工入职上岗办理记录信息_hk", "实体名称"),

            // entity.employeejoined.employeeid
            new CultureLineSeedItem("entity.employeejoined.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeejoined.employeeid
            new CultureLineSeedItem("entity.employeejoined.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeejoined.employeeid
            new CultureLineSeedItem("entity.employeejoined.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeejoined.employeeid
            new CultureLineSeedItem("entity.employeejoined.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.employeejoined.employeecode
            new CultureLineSeedItem("entity.employeejoined.employeecode", "en-US", "员工编码_us", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeejoined.employeecode
            new CultureLineSeedItem("entity.employeejoined.employeecode", "ja-JP", "员工编码_jp", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeejoined.employeecode
            new CultureLineSeedItem("entity.employeejoined.employeecode", "zh-CN", "员工编码", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeejoined.employeecode
            new CultureLineSeedItem("entity.employeejoined.employeecode", "zh-HK", "员工编码_hk", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),

            // entity.employeejoined.employeename
            new CultureLineSeedItem("entity.employeejoined.employeename", "en-US", "员工姓名_us", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeejoined.employeename
            new CultureLineSeedItem("entity.employeejoined.employeename", "ja-JP", "员工姓名_jp", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeejoined.employeename
            new CultureLineSeedItem("entity.employeejoined.employeename", "zh-CN", "员工姓名", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeejoined.employeename
            new CultureLineSeedItem("entity.employeejoined.employeename", "zh-HK", "员工姓名_hk", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),

            // entity.employeejoined.onboardingid
            new CultureLineSeedItem("entity.employeejoined.onboardingid", "en-US", "入职待办ID_us", "入职待办（选项 TaktEmployeeOnboardings/options；DictValue=Id）"),
            // entity.employeejoined.onboardingid
            new CultureLineSeedItem("entity.employeejoined.onboardingid", "ja-JP", "入职待办ID_jp", "入职待办（选项 TaktEmployeeOnboardings/options；DictValue=Id）"),
            // entity.employeejoined.onboardingid
            new CultureLineSeedItem("entity.employeejoined.onboardingid", "zh-CN", "入职待办ID", "入职待办（选项 TaktEmployeeOnboardings/options；DictValue=Id）"),
            // entity.employeejoined.onboardingid
            new CultureLineSeedItem("entity.employeejoined.onboardingid", "zh-HK", "入职待办ID_hk", "入职待办（选项 TaktEmployeeOnboardings/options；DictValue=Id）"),

            // entity.employeejoined.joineddate
            new CultureLineSeedItem("entity.employeejoined.joineddate", "en-US", "实际上岗日期_us", "实际上岗日期（JoinedDate：我去上班）"),
            // entity.employeejoined.joineddate
            new CultureLineSeedItem("entity.employeejoined.joineddate", "ja-JP", "实际上岗日期_jp", "实际上岗日期（JoinedDate：我去上班）"),
            // entity.employeejoined.joineddate
            new CultureLineSeedItem("entity.employeejoined.joineddate", "zh-CN", "实际上岗日期", "实际上岗日期（JoinedDate：我去上班）"),
            // entity.employeejoined.joineddate
            new CultureLineSeedItem("entity.employeejoined.joineddate", "zh-HK", "实际上岗日期_hk", "实际上岗日期（JoinedDate：我去上班）"),

            // entity.employeejoined.probationenddate
            new CultureLineSeedItem("entity.employeejoined.probationenddate", "en-US", "试用期结束日期_us", "试用期结束日期"),
            // entity.employeejoined.probationenddate
            new CultureLineSeedItem("entity.employeejoined.probationenddate", "ja-JP", "试用期结束日期_jp", "试用期结束日期"),
            // entity.employeejoined.probationenddate
            new CultureLineSeedItem("entity.employeejoined.probationenddate", "zh-CN", "试用期结束日期", "试用期结束日期"),
            // entity.employeejoined.probationenddate
            new CultureLineSeedItem("entity.employeejoined.probationenddate", "zh-HK", "试用期结束日期_hk", "试用期结束日期"),

            // entity.employeejoined.regulardate
            new CultureLineSeedItem("entity.employeejoined.regulardate", "en-US", "转正日期_us", "转正日期"),
            // entity.employeejoined.regulardate
            new CultureLineSeedItem("entity.employeejoined.regulardate", "ja-JP", "转正日期_jp", "转正日期"),
            // entity.employeejoined.regulardate
            new CultureLineSeedItem("entity.employeejoined.regulardate", "zh-CN", "转正日期", "转正日期"),
            // entity.employeejoined.regulardate
            new CultureLineSeedItem("entity.employeejoined.regulardate", "zh-HK", "转正日期_hk", "转正日期"),

            // entity.employeejoined.deptid
            new CultureLineSeedItem("entity.employeejoined.deptid", "en-US", "上岗部门ID_us", "上岗部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeejoined.deptid
            new CultureLineSeedItem("entity.employeejoined.deptid", "ja-JP", "上岗部门ID_jp", "上岗部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeejoined.deptid
            new CultureLineSeedItem("entity.employeejoined.deptid", "zh-CN", "上岗部门ID", "上岗部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeejoined.deptid
            new CultureLineSeedItem("entity.employeejoined.deptid", "zh-HK", "上岗部门ID_hk", "上岗部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),

            // entity.employeejoined.deptname
            new CultureLineSeedItem("entity.employeejoined.deptname", "en-US", "上岗部门名称_us", "上岗部门名称"),
            // entity.employeejoined.deptname
            new CultureLineSeedItem("entity.employeejoined.deptname", "ja-JP", "上岗部门名称_jp", "上岗部门名称"),
            // entity.employeejoined.deptname
            new CultureLineSeedItem("entity.employeejoined.deptname", "zh-CN", "上岗部门名称", "上岗部门名称"),
            // entity.employeejoined.deptname
            new CultureLineSeedItem("entity.employeejoined.deptname", "zh-HK", "上岗部门名称_hk", "上岗部门名称"),

            // entity.employeejoined.postid
            new CultureLineSeedItem("entity.employeejoined.postid", "en-US", "上岗岗位ID_us", "上岗岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.employeejoined.postid
            new CultureLineSeedItem("entity.employeejoined.postid", "ja-JP", "上岗岗位ID_jp", "上岗岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.employeejoined.postid
            new CultureLineSeedItem("entity.employeejoined.postid", "zh-CN", "上岗岗位ID", "上岗岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.employeejoined.postid
            new CultureLineSeedItem("entity.employeejoined.postid", "zh-HK", "上岗岗位ID_hk", "上岗岗位（选项 TaktPosts/options；DictValue=Id）"),

            // entity.employeejoined.postname
            new CultureLineSeedItem("entity.employeejoined.postname", "en-US", "上岗岗位名称_us", "上岗岗位名称"),
            // entity.employeejoined.postname
            new CultureLineSeedItem("entity.employeejoined.postname", "ja-JP", "上岗岗位名称_jp", "上岗岗位名称"),
            // entity.employeejoined.postname
            new CultureLineSeedItem("entity.employeejoined.postname", "zh-CN", "上岗岗位名称", "上岗岗位名称"),
            // entity.employeejoined.postname
            new CultureLineSeedItem("entity.employeejoined.postname", "zh-HK", "上岗岗位名称_hk", "上岗岗位名称"),

            // entity.employeejoined.jobtitle
            new CultureLineSeedItem("entity.employeejoined.jobtitle", "en-US", "职务_us", "职务/职称"),
            // entity.employeejoined.jobtitle
            new CultureLineSeedItem("entity.employeejoined.jobtitle", "ja-JP", "职务_jp", "职务/职称"),
            // entity.employeejoined.jobtitle
            new CultureLineSeedItem("entity.employeejoined.jobtitle", "zh-CN", "职务", "职务/职称"),
            // entity.employeejoined.jobtitle
            new CultureLineSeedItem("entity.employeejoined.jobtitle", "zh-HK", "职务_hk", "职务/职称"),

            // entity.employeejoined.worknature
            new CultureLineSeedItem("entity.employeejoined.worknature", "en-US", "工作性质_us", "工作性质（字典 humanresource_personnel_employee_work_nature；0=全职 1=兼职 2=实习 3=外包 4=其他）"),
            // entity.employeejoined.worknature
            new CultureLineSeedItem("entity.employeejoined.worknature", "ja-JP", "工作性质_jp", "工作性质（字典 humanresource_personnel_employee_work_nature；0=全职 1=兼职 2=实习 3=外包 4=其他）"),
            // entity.employeejoined.worknature
            new CultureLineSeedItem("entity.employeejoined.worknature", "zh-CN", "工作性质", "工作性质（字典 humanresource_personnel_employee_work_nature；0=全职 1=兼职 2=实习 3=外包 4=其他）"),
            // entity.employeejoined.worknature
            new CultureLineSeedItem("entity.employeejoined.worknature", "zh-HK", "工作性质_hk", "工作性质（字典 humanresource_personnel_employee_work_nature；0=全职 1=兼职 2=实习 3=外包 4=其他）"),

            // entity.employeejoined.employmenttype
            new CultureLineSeedItem("entity.employeejoined.employmenttype", "en-US", "任职类型_us", "任职类型（字典 humanresource_personnel_employee_employment_type；0=主职 1=兼职 2=借调 3=挂职）"),
            // entity.employeejoined.employmenttype
            new CultureLineSeedItem("entity.employeejoined.employmenttype", "ja-JP", "任职类型_jp", "任职类型（字典 humanresource_personnel_employee_employment_type；0=主职 1=兼职 2=借调 3=挂职）"),
            // entity.employeejoined.employmenttype
            new CultureLineSeedItem("entity.employeejoined.employmenttype", "zh-CN", "任职类型", "任职类型（字典 humanresource_personnel_employee_employment_type；0=主职 1=兼职 2=借调 3=挂职）"),
            // entity.employeejoined.employmenttype
            new CultureLineSeedItem("entity.employeejoined.employmenttype", "zh-HK", "任职类型_hk", "任职类型（字典 humanresource_personnel_employee_employment_type；0=主职 1=兼职 2=借调 3=挂职）"),

            // entity.employeejoined.directmanagerid
            new CultureLineSeedItem("entity.employeejoined.directmanagerid", "en-US", "直属上级员工ID_us", "直属上级（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeejoined.directmanagerid
            new CultureLineSeedItem("entity.employeejoined.directmanagerid", "ja-JP", "直属上级员工ID_jp", "直属上级（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeejoined.directmanagerid
            new CultureLineSeedItem("entity.employeejoined.directmanagerid", "zh-CN", "直属上级员工ID", "直属上级（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeejoined.directmanagerid
            new CultureLineSeedItem("entity.employeejoined.directmanagerid", "zh-HK", "直属上级员工ID_hk", "直属上级（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.employeejoined.directmanagername
            new CultureLineSeedItem("entity.employeejoined.directmanagername", "en-US", "直属上级姓名_us", "直属上级姓名"),
            // entity.employeejoined.directmanagername
            new CultureLineSeedItem("entity.employeejoined.directmanagername", "ja-JP", "直属上级姓名_jp", "直属上级姓名"),
            // entity.employeejoined.directmanagername
            new CultureLineSeedItem("entity.employeejoined.directmanagername", "zh-CN", "直属上级姓名", "直属上级姓名"),
            // entity.employeejoined.directmanagername
            new CultureLineSeedItem("entity.employeejoined.directmanagername", "zh-HK", "直属上级姓名_hk", "直属上级姓名"),

            // entity.employeejoined.employeeheader
            new CultureLineSeedItem("entity.employeejoined.employeeheader", "en-US", "员工主档_us", "员工主档（多对一）"),
            // entity.employeejoined.employeeheader
            new CultureLineSeedItem("entity.employeejoined.employeeheader", "ja-JP", "员工主档_jp", "员工主档（多对一）"),
            // entity.employeejoined.employeeheader
            new CultureLineSeedItem("entity.employeejoined.employeeheader", "zh-CN", "员工主档", "员工主档（多对一）"),
            // entity.employeejoined.employeeheader
            new CultureLineSeedItem("entity.employeejoined.employeeheader", "zh-HK", "员工主档_hk", "员工主档（多对一）"),

            // entity.employeejoined.directmanager
            new CultureLineSeedItem("entity.employeejoined.directmanager", "en-US", "直属上级员工_us", "直属上级员工（多对一）"),
            // entity.employeejoined.directmanager
            new CultureLineSeedItem("entity.employeejoined.directmanager", "ja-JP", "直属上级员工_jp", "直属上级员工（多对一）"),
            // entity.employeejoined.directmanager
            new CultureLineSeedItem("entity.employeejoined.directmanager", "zh-CN", "直属上级员工", "直属上级员工（多对一）"),
            // entity.employeejoined.directmanager
            new CultureLineSeedItem("entity.employeejoined.directmanager", "zh-HK", "直属上级员工_hk", "直属上级员工（多对一）"),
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
        cultureLine.ResourceGroup = "Personnel";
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
