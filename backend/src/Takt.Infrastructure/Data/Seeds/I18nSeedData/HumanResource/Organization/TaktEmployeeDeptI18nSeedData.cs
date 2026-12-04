// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Organization
// 文件名称：TaktEmployeeDeptI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEmployeeDept 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Organization;

/// <summary>
/// TaktEmployeeDept 实体国际化翻译种子（键前缀 entity.employeedept.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEmployeeDeptI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEmployeeDept 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 employeedept 实体翻译...", tenantCode);

        foreach (var item in GetEmployeeDeptTranslations())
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

        TaktLogger.Information("TaktEmployeeDept 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEmployeeDept 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.employeedept._self / entity.employeedept.{{field}}；ResourceGroup=Organization；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEmployeeDeptTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.employeedept._self
            new CultureLineSeedItem("entity.employeedept._self", "en-US", "Employee Dept Information_us", "实体名称"),
            // entity.employeedept._self
            new CultureLineSeedItem("entity.employeedept._self", "ja-JP", "员工-部门关联信息_jp", "实体名称"),
            // entity.employeedept._self
            new CultureLineSeedItem("entity.employeedept._self", "zh-CN", "员工-部门关联信息", "实体名称"),
            // entity.employeedept._self
            new CultureLineSeedItem("entity.employeedept._self", "zh-HK", "员工-部门关联信息_hk", "实体名称"),

            // entity.employeedept.employeeid
            new CultureLineSeedItem("entity.employeedept.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeedept.employeeid
            new CultureLineSeedItem("entity.employeedept.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeedept.employeeid
            new CultureLineSeedItem("entity.employeedept.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeedept.employeeid
            new CultureLineSeedItem("entity.employeedept.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.employeedept.deptid
            new CultureLineSeedItem("entity.employeedept.deptid", "en-US", "部门ID_us", "部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeedept.deptid
            new CultureLineSeedItem("entity.employeedept.deptid", "ja-JP", "部门ID_jp", "部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeedept.deptid
            new CultureLineSeedItem("entity.employeedept.deptid", "zh-CN", "部门ID", "部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.employeedept.deptid
            new CultureLineSeedItem("entity.employeedept.deptid", "zh-HK", "部门ID_hk", "部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),

            // entity.employeedept.employeeheader
            new CultureLineSeedItem("entity.employeedept.employeeheader", "en-US", "员工_us", "员工（多对一）"),
            // entity.employeedept.employeeheader
            new CultureLineSeedItem("entity.employeedept.employeeheader", "ja-JP", "员工_jp", "员工（多对一）"),
            // entity.employeedept.employeeheader
            new CultureLineSeedItem("entity.employeedept.employeeheader", "zh-CN", "员工", "员工（多对一）"),
            // entity.employeedept.employeeheader
            new CultureLineSeedItem("entity.employeedept.employeeheader", "zh-HK", "员工_hk", "员工（多对一）"),

            // entity.employeedept.dept
            new CultureLineSeedItem("entity.employeedept.dept", "en-US", "部门_us", "部门（多对一）"),
            // entity.employeedept.dept
            new CultureLineSeedItem("entity.employeedept.dept", "ja-JP", "部门_jp", "部门（多对一）"),
            // entity.employeedept.dept
            new CultureLineSeedItem("entity.employeedept.dept", "zh-CN", "部门", "部门（多对一）"),
            // entity.employeedept.dept
            new CultureLineSeedItem("entity.employeedept.dept", "zh-HK", "部门_hk", "部门（多对一）"),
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
        cultureLine.ResourceGroup = "Organization";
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
