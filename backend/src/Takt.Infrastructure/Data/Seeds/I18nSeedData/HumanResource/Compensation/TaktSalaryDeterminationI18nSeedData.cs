// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Compensation
// 文件名称：TaktSalaryDeterminationI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：SalaryDetermination 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Compensation;

/// <summary>
/// TaktSalaryDetermination 实体国际化翻译种子（键前缀 entity.salarydetermination.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalaryDeterminationI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalaryDetermination 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salarydetermination 实体翻译...", tenantCode);

        foreach (var item in GetSalaryDeterminationTranslations())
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

        TaktLogger.Information("TaktSalaryDetermination 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalaryDetermination 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salarydetermination._self / entity.salarydetermination.{{field}}；ResourceGroup=Compensation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalaryDeterminationTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salarydetermination._self
            new CultureLineSeedItem("entity.salarydetermination._self", "en-US", "Salary Determination Information_us", "实体名称"),
            // entity.salarydetermination._self
            new CultureLineSeedItem("entity.salarydetermination._self", "ja-JP", "员工薪酬档案信息_jp", "实体名称"),
            // entity.salarydetermination._self
            new CultureLineSeedItem("entity.salarydetermination._self", "zh-CN", "员工薪酬档案信息", "实体名称"),
            // entity.salarydetermination._self
            new CultureLineSeedItem("entity.salarydetermination._self", "zh-HK", "员工薪酬档案信息_hk", "实体名称"),

            // entity.salarydetermination.employeeid
            new CultureLineSeedItem("entity.salarydetermination.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.salarydetermination.employeeid
            new CultureLineSeedItem("entity.salarydetermination.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.salarydetermination.employeeid
            new CultureLineSeedItem("entity.salarydetermination.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.salarydetermination.employeeid
            new CultureLineSeedItem("entity.salarydetermination.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.salarydetermination.employeename
            new CultureLineSeedItem("entity.salarydetermination.employeename", "en-US", "员工姓名_us", "员工姓名"),
            // entity.salarydetermination.employeename
            new CultureLineSeedItem("entity.salarydetermination.employeename", "ja-JP", "员工姓名_jp", "员工姓名"),
            // entity.salarydetermination.employeename
            new CultureLineSeedItem("entity.salarydetermination.employeename", "zh-CN", "员工姓名", "员工姓名"),
            // entity.salarydetermination.employeename
            new CultureLineSeedItem("entity.salarydetermination.employeename", "zh-HK", "员工姓名_hk", "员工姓名"),

            // entity.salarydetermination.payrollid
            new CultureLineSeedItem("entity.salarydetermination.payrollid", "en-US", "薪酬体系ID_us", "薪酬体系（选项 TaktPayrolls/options；DictValue=Id）"),
            // entity.salarydetermination.payrollid
            new CultureLineSeedItem("entity.salarydetermination.payrollid", "ja-JP", "薪酬体系ID_jp", "薪酬体系（选项 TaktPayrolls/options；DictValue=Id）"),
            // entity.salarydetermination.payrollid
            new CultureLineSeedItem("entity.salarydetermination.payrollid", "zh-CN", "薪酬体系ID", "薪酬体系（选项 TaktPayrolls/options；DictValue=Id）"),
            // entity.salarydetermination.payrollid
            new CultureLineSeedItem("entity.salarydetermination.payrollid", "zh-HK", "薪酬体系ID_hk", "薪酬体系（选项 TaktPayrolls/options；DictValue=Id）"),

            // entity.salarydetermination.payscaleid
            new CultureLineSeedItem("entity.salarydetermination.payscaleid", "en-US", "薪级ID_us", "薪级（选项 TaktPayScales/options；DictValue=Id）"),
            // entity.salarydetermination.payscaleid
            new CultureLineSeedItem("entity.salarydetermination.payscaleid", "ja-JP", "薪级ID_jp", "薪级（选项 TaktPayScales/options；DictValue=Id）"),
            // entity.salarydetermination.payscaleid
            new CultureLineSeedItem("entity.salarydetermination.payscaleid", "zh-CN", "薪级ID", "薪级（选项 TaktPayScales/options；DictValue=Id）"),
            // entity.salarydetermination.payscaleid
            new CultureLineSeedItem("entity.salarydetermination.payscaleid", "zh-HK", "薪级ID_hk", "薪级（选项 TaktPayScales/options；DictValue=Id）"),

            // entity.salarydetermination.basesalary
            new CultureLineSeedItem("entity.salarydetermination.basesalary", "en-US", "基本工资_us", "基本工资（元）"),
            // entity.salarydetermination.basesalary
            new CultureLineSeedItem("entity.salarydetermination.basesalary", "ja-JP", "基本工资_jp", "基本工资（元）"),
            // entity.salarydetermination.basesalary
            new CultureLineSeedItem("entity.salarydetermination.basesalary", "zh-CN", "基本工资", "基本工资（元）"),
            // entity.salarydetermination.basesalary
            new CultureLineSeedItem("entity.salarydetermination.basesalary", "zh-HK", "基本工资_hk", "基本工资（元）"),

            // entity.salarydetermination.positionsalary
            new CultureLineSeedItem("entity.salarydetermination.positionsalary", "en-US", "岗位工资_us", "岗位工资（元）"),
            // entity.salarydetermination.positionsalary
            new CultureLineSeedItem("entity.salarydetermination.positionsalary", "ja-JP", "岗位工资_jp", "岗位工资（元）"),
            // entity.salarydetermination.positionsalary
            new CultureLineSeedItem("entity.salarydetermination.positionsalary", "zh-CN", "岗位工资", "岗位工资（元）"),
            // entity.salarydetermination.positionsalary
            new CultureLineSeedItem("entity.salarydetermination.positionsalary", "zh-HK", "岗位工资_hk", "岗位工资（元）"),

            // entity.salarydetermination.allowancetotal
            new CultureLineSeedItem("entity.salarydetermination.allowancetotal", "en-US", "津贴合计_us", "津贴合计（元）"),
            // entity.salarydetermination.allowancetotal
            new CultureLineSeedItem("entity.salarydetermination.allowancetotal", "ja-JP", "津贴合计_jp", "津贴合计（元）"),
            // entity.salarydetermination.allowancetotal
            new CultureLineSeedItem("entity.salarydetermination.allowancetotal", "zh-CN", "津贴合计", "津贴合计（元）"),
            // entity.salarydetermination.allowancetotal
            new CultureLineSeedItem("entity.salarydetermination.allowancetotal", "zh-HK", "津贴合计_hk", "津贴合计（元）"),

            // entity.salarydetermination.salaryitemid
            new CultureLineSeedItem("entity.salarydetermination.salaryitemid", "en-US", "薪资项目ID_us", "薪资项目（选项 TaktSalaryItems/options；item_type=5 股权激励时使用，DictValue=Id）"),
            // entity.salarydetermination.salaryitemid
            new CultureLineSeedItem("entity.salarydetermination.salaryitemid", "ja-JP", "薪资项目ID_jp", "薪资项目（选项 TaktSalaryItems/options；item_type=5 股权激励时使用，DictValue=Id）"),
            // entity.salarydetermination.salaryitemid
            new CultureLineSeedItem("entity.salarydetermination.salaryitemid", "zh-CN", "薪资项目ID", "薪资项目（选项 TaktSalaryItems/options；item_type=5 股权激励时使用，DictValue=Id）"),
            // entity.salarydetermination.salaryitemid
            new CultureLineSeedItem("entity.salarydetermination.salaryitemid", "zh-HK", "薪资项目ID_hk", "薪资项目（选项 TaktSalaryItems/options；item_type=5 股权激励时使用，DictValue=Id）"),

            // entity.salarydetermination.sharecount
            new CultureLineSeedItem("entity.salarydetermination.sharecount", "en-US", "授予股数_us", "授予股数/份数（股权激励定薪时使用）"),
            // entity.salarydetermination.sharecount
            new CultureLineSeedItem("entity.salarydetermination.sharecount", "ja-JP", "授予股数_jp", "授予股数/份数（股权激励定薪时使用）"),
            // entity.salarydetermination.sharecount
            new CultureLineSeedItem("entity.salarydetermination.sharecount", "zh-CN", "授予股数", "授予股数/份数（股权激励定薪时使用）"),
            // entity.salarydetermination.sharecount
            new CultureLineSeedItem("entity.salarydetermination.sharecount", "zh-HK", "授予股数_hk", "授予股数/份数（股权激励定薪时使用）"),

            // entity.salarydetermination.effectivedate
            new CultureLineSeedItem("entity.salarydetermination.effectivedate", "en-US", "生效日期_us", "生效日期"),
            // entity.salarydetermination.effectivedate
            new CultureLineSeedItem("entity.salarydetermination.effectivedate", "ja-JP", "生效日期_jp", "生效日期"),
            // entity.salarydetermination.effectivedate
            new CultureLineSeedItem("entity.salarydetermination.effectivedate", "zh-CN", "生效日期", "生效日期"),
            // entity.salarydetermination.effectivedate
            new CultureLineSeedItem("entity.salarydetermination.effectivedate", "zh-HK", "生效日期_hk", "生效日期"),

            // entity.salarydetermination.status
            new CultureLineSeedItem("entity.salarydetermination.status", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
            // entity.salarydetermination.status
            new CultureLineSeedItem("entity.salarydetermination.status", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
            // entity.salarydetermination.status
            new CultureLineSeedItem("entity.salarydetermination.status", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
            // entity.salarydetermination.status
            new CultureLineSeedItem("entity.salarydetermination.status", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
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
        cultureLine.ResourceGroup = "Compensation";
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
