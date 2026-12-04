// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel
// 文件名称：TaktEmployeeDelegationI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEmployeeDelegation 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktEmployeeDelegation 实体国际化翻译种子（键前缀 entity.employeedelegation.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEmployeeDelegationI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEmployeeDelegation 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 employeedelegation 实体翻译...", tenantCode);

        foreach (var item in GetEmployeeDelegationTranslations())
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

        TaktLogger.Information("TaktEmployeeDelegation 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEmployeeDelegation 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.employeedelegation._self / entity.employeedelegation.{{field}}；ResourceGroup=Personnel；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEmployeeDelegationTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.employeedelegation._self
            new CultureLineSeedItem("entity.employeedelegation._self", "en-US", "Employee Delegation Information_us", "实体名称"),
            // entity.employeedelegation._self
            new CultureLineSeedItem("entity.employeedelegation._self", "ja-JP", "员工代理关系信息_jp", "实体名称"),
            // entity.employeedelegation._self
            new CultureLineSeedItem("entity.employeedelegation._self", "zh-CN", "员工代理关系信息", "实体名称"),
            // entity.employeedelegation._self
            new CultureLineSeedItem("entity.employeedelegation._self", "zh-HK", "员工代理关系信息_hk", "实体名称"),

            // entity.employeedelegation.proxyemployeeheaderid
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeeheaderid", "en-US", "代理人ID_us", "代理人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeedelegation.proxyemployeeheaderid
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeeheaderid", "ja-JP", "代理人ID_jp", "代理人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeedelegation.proxyemployeeheaderid
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeeheaderid", "zh-CN", "代理人ID", "代理人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeedelegation.proxyemployeeheaderid
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeeheaderid", "zh-HK", "代理人ID_hk", "代理人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.employeedelegation.proxyemployeecode
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeecode", "en-US", "代理人编码_us", "代理人编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeedelegation.proxyemployeecode
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeecode", "ja-JP", "代理人编码_jp", "代理人编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeedelegation.proxyemployeecode
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeecode", "zh-CN", "代理人编码", "代理人编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeedelegation.proxyemployeecode
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeecode", "zh-HK", "代理人编码_hk", "代理人编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),

            // entity.employeedelegation.proxyemployeename
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeename", "en-US", "代理人姓名_us", "代理人姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeedelegation.proxyemployeename
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeename", "ja-JP", "代理人姓名_jp", "代理人姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeedelegation.proxyemployeename
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeename", "zh-CN", "代理人姓名", "代理人姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeedelegation.proxyemployeename
            new CultureLineSeedItem("entity.employeedelegation.proxyemployeename", "zh-HK", "代理人姓名_hk", "代理人姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),

            // entity.employeedelegation.originalemployeeheaderid
            new CultureLineSeedItem("entity.employeedelegation.originalemployeeheaderid", "en-US", "被代理人ID_us", "被代理人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeedelegation.originalemployeeheaderid
            new CultureLineSeedItem("entity.employeedelegation.originalemployeeheaderid", "ja-JP", "被代理人ID_jp", "被代理人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeedelegation.originalemployeeheaderid
            new CultureLineSeedItem("entity.employeedelegation.originalemployeeheaderid", "zh-CN", "被代理人ID", "被代理人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeedelegation.originalemployeeheaderid
            new CultureLineSeedItem("entity.employeedelegation.originalemployeeheaderid", "zh-HK", "被代理人ID_hk", "被代理人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.employeedelegation.originalemployeecode
            new CultureLineSeedItem("entity.employeedelegation.originalemployeecode", "en-US", "被代理人编码_us", "被代理人编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeedelegation.originalemployeecode
            new CultureLineSeedItem("entity.employeedelegation.originalemployeecode", "ja-JP", "被代理人编码_jp", "被代理人编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeedelegation.originalemployeecode
            new CultureLineSeedItem("entity.employeedelegation.originalemployeecode", "zh-CN", "被代理人编码", "被代理人编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeedelegation.originalemployeecode
            new CultureLineSeedItem("entity.employeedelegation.originalemployeecode", "zh-HK", "被代理人编码_hk", "被代理人编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),

            // entity.employeedelegation.originalemployeename
            new CultureLineSeedItem("entity.employeedelegation.originalemployeename", "en-US", "被代理人姓名_us", "被代理人姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeedelegation.originalemployeename
            new CultureLineSeedItem("entity.employeedelegation.originalemployeename", "ja-JP", "被代理人姓名_jp", "被代理人姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeedelegation.originalemployeename
            new CultureLineSeedItem("entity.employeedelegation.originalemployeename", "zh-CN", "被代理人姓名", "被代理人姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeedelegation.originalemployeename
            new CultureLineSeedItem("entity.employeedelegation.originalemployeename", "zh-HK", "被代理人姓名_hk", "被代理人姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),

            // entity.employeedelegation.delegationtype
            new CultureLineSeedItem("entity.employeedelegation.delegationtype", "en-US", "代理类型_us", "代理类型（字典 humanresource_personnel_employee_delegation_type；1=完全代理 2=部分代理 3=审批代理）"),
            // entity.employeedelegation.delegationtype
            new CultureLineSeedItem("entity.employeedelegation.delegationtype", "ja-JP", "代理类型_jp", "代理类型（字典 humanresource_personnel_employee_delegation_type；1=完全代理 2=部分代理 3=审批代理）"),
            // entity.employeedelegation.delegationtype
            new CultureLineSeedItem("entity.employeedelegation.delegationtype", "zh-CN", "代理类型", "代理类型（字典 humanresource_personnel_employee_delegation_type；1=完全代理 2=部分代理 3=审批代理）"),
            // entity.employeedelegation.delegationtype
            new CultureLineSeedItem("entity.employeedelegation.delegationtype", "zh-HK", "代理类型_hk", "代理类型（字典 humanresource_personnel_employee_delegation_type；1=完全代理 2=部分代理 3=审批代理）"),

            // entity.employeedelegation.scopetype
            new CultureLineSeedItem("entity.employeedelegation.scopetype", "en-US", "代理范围类型_us", "代理范围类型（字典 humanresource_personnel_employee_delegation_scope；1=部门级别 2=岗位级别 3=全局代理 4=特定业务）"),
            // entity.employeedelegation.scopetype
            new CultureLineSeedItem("entity.employeedelegation.scopetype", "ja-JP", "代理范围类型_jp", "代理范围类型（字典 humanresource_personnel_employee_delegation_scope；1=部门级别 2=岗位级别 3=全局代理 4=特定业务）"),
            // entity.employeedelegation.scopetype
            new CultureLineSeedItem("entity.employeedelegation.scopetype", "zh-CN", "代理范围类型", "代理范围类型（字典 humanresource_personnel_employee_delegation_scope；1=部门级别 2=岗位级别 3=全局代理 4=特定业务）"),
            // entity.employeedelegation.scopetype
            new CultureLineSeedItem("entity.employeedelegation.scopetype", "zh-HK", "代理范围类型_hk", "代理范围类型（字典 humanresource_personnel_employee_delegation_scope；1=部门级别 2=岗位级别 3=全局代理 4=特定业务）"),

            // entity.employeedelegation.scopeid
            new CultureLineSeedItem("entity.employeedelegation.scopeid", "en-US", "代理范围ID_us", "代理范围 ID（ScopeType=1 时关联 TaktDept.Id/TaktDepts/tree-options；=2 时关联 TaktPost.Id/TaktPosts/options；=4 时为业务主键）"),
            // entity.employeedelegation.scopeid
            new CultureLineSeedItem("entity.employeedelegation.scopeid", "ja-JP", "代理范围ID_jp", "代理范围 ID（ScopeType=1 时关联 TaktDept.Id/TaktDepts/tree-options；=2 时关联 TaktPost.Id/TaktPosts/options；=4 时为业务主键）"),
            // entity.employeedelegation.scopeid
            new CultureLineSeedItem("entity.employeedelegation.scopeid", "zh-CN", "代理范围ID", "代理范围 ID（ScopeType=1 时关联 TaktDept.Id/TaktDepts/tree-options；=2 时关联 TaktPost.Id/TaktPosts/options；=4 时为业务主键）"),
            // entity.employeedelegation.scopeid
            new CultureLineSeedItem("entity.employeedelegation.scopeid", "zh-HK", "代理范围ID_hk", "代理范围 ID（ScopeType=1 时关联 TaktDept.Id/TaktDepts/tree-options；=2 时关联 TaktPost.Id/TaktPosts/options；=4 时为业务主键）"),

            // entity.employeedelegation.reason
            new CultureLineSeedItem("entity.employeedelegation.reason", "en-US", "代理原因_us", "代理原因（如休假、出差、培训、岗位空缺、病假等）"),
            // entity.employeedelegation.reason
            new CultureLineSeedItem("entity.employeedelegation.reason", "ja-JP", "代理原因_jp", "代理原因（如休假、出差、培训、岗位空缺、病假等）"),
            // entity.employeedelegation.reason
            new CultureLineSeedItem("entity.employeedelegation.reason", "zh-CN", "代理原因", "代理原因（如休假、出差、培训、岗位空缺、病假等）"),
            // entity.employeedelegation.reason
            new CultureLineSeedItem("entity.employeedelegation.reason", "zh-HK", "代理原因_hk", "代理原因（如休假、出差、培训、岗位空缺、病假等）"),

            // entity.employeedelegation.startdate
            new CultureLineSeedItem("entity.employeedelegation.startdate", "en-US", "代理开始时间_us", "代理开始时间"),
            // entity.employeedelegation.startdate
            new CultureLineSeedItem("entity.employeedelegation.startdate", "ja-JP", "代理开始时间_jp", "代理开始时间"),
            // entity.employeedelegation.startdate
            new CultureLineSeedItem("entity.employeedelegation.startdate", "zh-CN", "代理开始时间", "代理开始时间"),
            // entity.employeedelegation.startdate
            new CultureLineSeedItem("entity.employeedelegation.startdate", "zh-HK", "代理开始时间_hk", "代理开始时间"),

            // entity.employeedelegation.enddate
            new CultureLineSeedItem("entity.employeedelegation.enddate", "en-US", "代理结束时间_us", "代理结束时间（null=长期有效，直到手动删除）"),
            // entity.employeedelegation.enddate
            new CultureLineSeedItem("entity.employeedelegation.enddate", "ja-JP", "代理结束时间_jp", "代理结束时间（null=长期有效，直到手动删除）"),
            // entity.employeedelegation.enddate
            new CultureLineSeedItem("entity.employeedelegation.enddate", "zh-CN", "代理结束时间", "代理结束时间（null=长期有效，直到手动删除）"),
            // entity.employeedelegation.enddate
            new CultureLineSeedItem("entity.employeedelegation.enddate", "zh-HK", "代理结束时间_hk", "代理结束时间（null=长期有效，直到手动删除）"),

            // entity.employeedelegation.originalemployee
            new CultureLineSeedItem("entity.employeedelegation.originalemployee", "en-US", "被代理人_us", "被代理人（多对一；外键 OriginalEmployeeHeaderId，非 EmployeeHeaderId）"),
            // entity.employeedelegation.originalemployee
            new CultureLineSeedItem("entity.employeedelegation.originalemployee", "ja-JP", "被代理人_jp", "被代理人（多对一；外键 OriginalEmployeeHeaderId，非 EmployeeHeaderId）"),
            // entity.employeedelegation.originalemployee
            new CultureLineSeedItem("entity.employeedelegation.originalemployee", "zh-CN", "被代理人", "被代理人（多对一；外键 OriginalEmployeeHeaderId，非 EmployeeHeaderId）"),
            // entity.employeedelegation.originalemployee
            new CultureLineSeedItem("entity.employeedelegation.originalemployee", "zh-HK", "被代理人_hk", "被代理人（多对一；外键 OriginalEmployeeHeaderId，非 EmployeeHeaderId）"),

            // entity.employeedelegation.proxyemployee
            new CultureLineSeedItem("entity.employeedelegation.proxyemployee", "en-US", "代理人_us", "代理人（多对一；外键 ProxyEmployeeHeaderId，非 EmployeeHeaderId）"),
            // entity.employeedelegation.proxyemployee
            new CultureLineSeedItem("entity.employeedelegation.proxyemployee", "ja-JP", "代理人_jp", "代理人（多对一；外键 ProxyEmployeeHeaderId，非 EmployeeHeaderId）"),
            // entity.employeedelegation.proxyemployee
            new CultureLineSeedItem("entity.employeedelegation.proxyemployee", "zh-CN", "代理人", "代理人（多对一；外键 ProxyEmployeeHeaderId，非 EmployeeHeaderId）"),
            // entity.employeedelegation.proxyemployee
            new CultureLineSeedItem("entity.employeedelegation.proxyemployee", "zh-HK", "代理人_hk", "代理人（多对一；外键 ProxyEmployeeHeaderId，非 EmployeeHeaderId）"),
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
