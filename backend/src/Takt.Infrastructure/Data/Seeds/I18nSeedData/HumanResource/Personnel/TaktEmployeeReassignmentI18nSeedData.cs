// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel
// 文件名称：TaktEmployeeReassignmentI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：EmployeeReassignment 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktEmployeeReassignment 实体国际化翻译种子（键前缀 entity.employeereassignment.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEmployeeReassignmentI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEmployeeReassignment 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 employeereassignment 实体翻译...", tenantCode);

        foreach (var item in GetEmployeeReassignmentTranslations())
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

        TaktLogger.Information("TaktEmployeeReassignment 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEmployeeReassignment 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.employeereassignment._self / entity.employeereassignment.{{field}}；ResourceGroup=Personnel；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEmployeeReassignmentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.employeereassignment._self
            new CultureLineSeedItem("entity.employeereassignment._self", "en-US", "Employee Reassignment Information_us", "实体名称"),
            // entity.employeereassignment._self
            new CultureLineSeedItem("entity.employeereassignment._self", "ja-JP", "员工调动记录信息_jp", "实体名称"),
            // entity.employeereassignment._self
            new CultureLineSeedItem("entity.employeereassignment._self", "zh-CN", "员工调动记录信息", "实体名称"),
            // entity.employeereassignment._self
            new CultureLineSeedItem("entity.employeereassignment._self", "zh-HK", "员工调动记录信息_hk", "实体名称"),

            // entity.employeereassignment.employeeid
            new CultureLineSeedItem("entity.employeereassignment.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeereassignment.employeeid
            new CultureLineSeedItem("entity.employeereassignment.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeereassignment.employeeid
            new CultureLineSeedItem("entity.employeereassignment.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeereassignment.employeeid
            new CultureLineSeedItem("entity.employeereassignment.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.employeereassignment.employeecode
            new CultureLineSeedItem("entity.employeereassignment.employeecode", "en-US", "员工编码_us", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeereassignment.employeecode
            new CultureLineSeedItem("entity.employeereassignment.employeecode", "ja-JP", "员工编码_jp", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeereassignment.employeecode
            new CultureLineSeedItem("entity.employeereassignment.employeecode", "zh-CN", "员工编码", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeereassignment.employeecode
            new CultureLineSeedItem("entity.employeereassignment.employeecode", "zh-HK", "员工编码_hk", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),

            // entity.employeereassignment.employeename
            new CultureLineSeedItem("entity.employeereassignment.employeename", "en-US", "员工姓名_us", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeereassignment.employeename
            new CultureLineSeedItem("entity.employeereassignment.employeename", "ja-JP", "员工姓名_jp", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeereassignment.employeename
            new CultureLineSeedItem("entity.employeereassignment.employeename", "zh-CN", "员工姓名", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeereassignment.employeename
            new CultureLineSeedItem("entity.employeereassignment.employeename", "zh-HK", "员工姓名_hk", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),

            // entity.employeereassignment.reassignmenttype
            new CultureLineSeedItem("entity.employeereassignment.reassignmenttype", "en-US", "调动类型_us", "调动类型（字典 humanresource_personnel_reassignment_type；0=转岗 1=调岗）"),
            // entity.employeereassignment.reassignmenttype
            new CultureLineSeedItem("entity.employeereassignment.reassignmenttype", "ja-JP", "调动类型_jp", "调动类型（字典 humanresource_personnel_reassignment_type；0=转岗 1=调岗）"),
            // entity.employeereassignment.reassignmenttype
            new CultureLineSeedItem("entity.employeereassignment.reassignmenttype", "zh-CN", "调动类型", "调动类型（字典 humanresource_personnel_reassignment_type；0=转岗 1=调岗）"),
            // entity.employeereassignment.reassignmenttype
            new CultureLineSeedItem("entity.employeereassignment.reassignmenttype", "zh-HK", "调动类型_hk", "调动类型（字典 humanresource_personnel_reassignment_type；0=转岗 1=调岗）"),

            // entity.employeereassignment.fromdeptid
            new CultureLineSeedItem("entity.employeereassignment.fromdeptid", "en-US", "调出部门ID_us", "调出部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeereassignment.fromdeptid
            new CultureLineSeedItem("entity.employeereassignment.fromdeptid", "ja-JP", "调出部门ID_jp", "调出部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeereassignment.fromdeptid
            new CultureLineSeedItem("entity.employeereassignment.fromdeptid", "zh-CN", "调出部门ID", "调出部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeereassignment.fromdeptid
            new CultureLineSeedItem("entity.employeereassignment.fromdeptid", "zh-HK", "调出部门ID_hk", "调出部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),

            // entity.employeereassignment.fromdeptname
            new CultureLineSeedItem("entity.employeereassignment.fromdeptname", "en-US", "调出部门名称_us", "调出部门名称"),
            // entity.employeereassignment.fromdeptname
            new CultureLineSeedItem("entity.employeereassignment.fromdeptname", "ja-JP", "调出部门名称_jp", "调出部门名称"),
            // entity.employeereassignment.fromdeptname
            new CultureLineSeedItem("entity.employeereassignment.fromdeptname", "zh-CN", "调出部门名称", "调出部门名称"),
            // entity.employeereassignment.fromdeptname
            new CultureLineSeedItem("entity.employeereassignment.fromdeptname", "zh-HK", "调出部门名称_hk", "调出部门名称"),

            // entity.employeereassignment.frompostid
            new CultureLineSeedItem("entity.employeereassignment.frompostid", "en-US", "调出岗位ID_us", "调出岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.employeereassignment.frompostid
            new CultureLineSeedItem("entity.employeereassignment.frompostid", "ja-JP", "调出岗位ID_jp", "调出岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.employeereassignment.frompostid
            new CultureLineSeedItem("entity.employeereassignment.frompostid", "zh-CN", "调出岗位ID", "调出岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.employeereassignment.frompostid
            new CultureLineSeedItem("entity.employeereassignment.frompostid", "zh-HK", "调出岗位ID_hk", "调出岗位（选项 TaktPosts/options；DictValue=Id）"),

            // entity.employeereassignment.frompostname
            new CultureLineSeedItem("entity.employeereassignment.frompostname", "en-US", "调出岗位名称_us", "调出岗位名称"),
            // entity.employeereassignment.frompostname
            new CultureLineSeedItem("entity.employeereassignment.frompostname", "ja-JP", "调出岗位名称_jp", "调出岗位名称"),
            // entity.employeereassignment.frompostname
            new CultureLineSeedItem("entity.employeereassignment.frompostname", "zh-CN", "调出岗位名称", "调出岗位名称"),
            // entity.employeereassignment.frompostname
            new CultureLineSeedItem("entity.employeereassignment.frompostname", "zh-HK", "调出岗位名称_hk", "调出岗位名称"),

            // entity.employeereassignment.todeptid
            new CultureLineSeedItem("entity.employeereassignment.todeptid", "en-US", "调入部门ID_us", "调入部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeereassignment.todeptid
            new CultureLineSeedItem("entity.employeereassignment.todeptid", "ja-JP", "调入部门ID_jp", "调入部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeereassignment.todeptid
            new CultureLineSeedItem("entity.employeereassignment.todeptid", "zh-CN", "调入部门ID", "调入部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeereassignment.todeptid
            new CultureLineSeedItem("entity.employeereassignment.todeptid", "zh-HK", "调入部门ID_hk", "调入部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),

            // entity.employeereassignment.todeptname
            new CultureLineSeedItem("entity.employeereassignment.todeptname", "en-US", "调入部门名称_us", "调入部门名称"),
            // entity.employeereassignment.todeptname
            new CultureLineSeedItem("entity.employeereassignment.todeptname", "ja-JP", "调入部门名称_jp", "调入部门名称"),
            // entity.employeereassignment.todeptname
            new CultureLineSeedItem("entity.employeereassignment.todeptname", "zh-CN", "调入部门名称", "调入部门名称"),
            // entity.employeereassignment.todeptname
            new CultureLineSeedItem("entity.employeereassignment.todeptname", "zh-HK", "调入部门名称_hk", "调入部门名称"),

            // entity.employeereassignment.topostid
            new CultureLineSeedItem("entity.employeereassignment.topostid", "en-US", "调入岗位ID_us", "调入岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.employeereassignment.topostid
            new CultureLineSeedItem("entity.employeereassignment.topostid", "ja-JP", "调入岗位ID_jp", "调入岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.employeereassignment.topostid
            new CultureLineSeedItem("entity.employeereassignment.topostid", "zh-CN", "调入岗位ID", "调入岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.employeereassignment.topostid
            new CultureLineSeedItem("entity.employeereassignment.topostid", "zh-HK", "调入岗位ID_hk", "调入岗位（选项 TaktPosts/options；DictValue=Id）"),

            // entity.employeereassignment.topostname
            new CultureLineSeedItem("entity.employeereassignment.topostname", "en-US", "调入岗位名称_us", "调入岗位名称"),
            // entity.employeereassignment.topostname
            new CultureLineSeedItem("entity.employeereassignment.topostname", "ja-JP", "调入岗位名称_jp", "调入岗位名称"),
            // entity.employeereassignment.topostname
            new CultureLineSeedItem("entity.employeereassignment.topostname", "zh-CN", "调入岗位名称", "调入岗位名称"),
            // entity.employeereassignment.topostname
            new CultureLineSeedItem("entity.employeereassignment.topostname", "zh-HK", "调入岗位名称_hk", "调入岗位名称"),

            // entity.employeereassignment.effectivedate
            new CultureLineSeedItem("entity.employeereassignment.effectivedate", "en-US", "生效日期_us", "生效日期"),
            // entity.employeereassignment.effectivedate
            new CultureLineSeedItem("entity.employeereassignment.effectivedate", "ja-JP", "生效日期_jp", "生效日期"),
            // entity.employeereassignment.effectivedate
            new CultureLineSeedItem("entity.employeereassignment.effectivedate", "zh-CN", "生效日期", "生效日期"),
            // entity.employeereassignment.effectivedate
            new CultureLineSeedItem("entity.employeereassignment.effectivedate", "zh-HK", "生效日期_hk", "生效日期"),

            // entity.employeereassignment.reason
            new CultureLineSeedItem("entity.employeereassignment.reason", "en-US", "调动原因_us", "调动原因"),
            // entity.employeereassignment.reason
            new CultureLineSeedItem("entity.employeereassignment.reason", "ja-JP", "调动原因_jp", "调动原因"),
            // entity.employeereassignment.reason
            new CultureLineSeedItem("entity.employeereassignment.reason", "zh-CN", "调动原因", "调动原因"),
            // entity.employeereassignment.reason
            new CultureLineSeedItem("entity.employeereassignment.reason", "zh-HK", "调动原因_hk", "调动原因"),

            // entity.employeereassignment.employeeheader
            new CultureLineSeedItem("entity.employeereassignment.employeeheader", "en-US", "员工主档_us", "员工主档（多对一）"),
            // entity.employeereassignment.employeeheader
            new CultureLineSeedItem("entity.employeereassignment.employeeheader", "ja-JP", "员工主档_jp", "员工主档（多对一）"),
            // entity.employeereassignment.employeeheader
            new CultureLineSeedItem("entity.employeereassignment.employeeheader", "zh-CN", "员工主档", "员工主档（多对一）"),
            // entity.employeereassignment.employeeheader
            new CultureLineSeedItem("entity.employeereassignment.employeeheader", "zh-HK", "员工主档_hk", "员工主档（多对一）"),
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
