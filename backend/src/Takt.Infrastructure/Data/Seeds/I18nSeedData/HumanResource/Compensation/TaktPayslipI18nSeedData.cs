// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Compensation
// 文件名称：TaktPayslipI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPayslip 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPayslip 实体国际化翻译种子（键前缀 entity.payslip.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPayslipI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPayslip 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 payslip 实体翻译...", tenantCode);

        foreach (var item in GetPayslipTranslations())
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

        TaktLogger.Information("TaktPayslip 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPayslip 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.payslip._self / entity.payslip.{{field}}；ResourceGroup=Compensation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPayslipTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.payslip._self
            new CultureLineSeedItem("entity.payslip._self", "en-US", "Payslip Information_us", "实体名称"),
            // entity.payslip._self
            new CultureLineSeedItem("entity.payslip._self", "ja-JP", "员工工资条信息_jp", "实体名称"),
            // entity.payslip._self
            new CultureLineSeedItem("entity.payslip._self", "zh-CN", "员工工资条信息", "实体名称"),
            // entity.payslip._self
            new CultureLineSeedItem("entity.payslip._self", "zh-HK", "员工工资条信息_hk", "实体名称"),

            // entity.payslip.employeeid
            new CultureLineSeedItem("entity.payslip.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.payslip.employeeid
            new CultureLineSeedItem("entity.payslip.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.payslip.employeeid
            new CultureLineSeedItem("entity.payslip.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.payslip.employeeid
            new CultureLineSeedItem("entity.payslip.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.payslip.employeename
            new CultureLineSeedItem("entity.payslip.employeename", "en-US", "员工姓名_us", "员工姓名"),
            // entity.payslip.employeename
            new CultureLineSeedItem("entity.payslip.employeename", "ja-JP", "员工姓名_jp", "员工姓名"),
            // entity.payslip.employeename
            new CultureLineSeedItem("entity.payslip.employeename", "zh-CN", "员工姓名", "员工姓名"),
            // entity.payslip.employeename
            new CultureLineSeedItem("entity.payslip.employeename", "zh-HK", "员工姓名_hk", "员工姓名"),

            // entity.payslip.payperiod
            new CultureLineSeedItem("entity.payslip.payperiod", "en-US", "发薪期间_us", "发薪期间（如 2026-06）"),
            // entity.payslip.payperiod
            new CultureLineSeedItem("entity.payslip.payperiod", "ja-JP", "发薪期间_jp", "发薪期间（如 2026-06）"),
            // entity.payslip.payperiod
            new CultureLineSeedItem("entity.payslip.payperiod", "zh-CN", "发薪期间", "发薪期间（如 2026-06）"),
            // entity.payslip.payperiod
            new CultureLineSeedItem("entity.payslip.payperiod", "zh-HK", "发薪期间_hk", "发薪期间（如 2026-06）"),

            // entity.payslip.basesalary
            new CultureLineSeedItem("entity.payslip.basesalary", "en-US", "基本工资_us", "基本工资（元）"),
            // entity.payslip.basesalary
            new CultureLineSeedItem("entity.payslip.basesalary", "ja-JP", "基本工资_jp", "基本工资（元）"),
            // entity.payslip.basesalary
            new CultureLineSeedItem("entity.payslip.basesalary", "zh-CN", "基本工资", "基本工资（元）"),
            // entity.payslip.basesalary
            new CultureLineSeedItem("entity.payslip.basesalary", "zh-HK", "基本工资_hk", "基本工资（元）"),

            // entity.payslip.positionsalary
            new CultureLineSeedItem("entity.payslip.positionsalary", "en-US", "岗位工资_us", "岗位工资（元）"),
            // entity.payslip.positionsalary
            new CultureLineSeedItem("entity.payslip.positionsalary", "ja-JP", "岗位工资_jp", "岗位工资（元）"),
            // entity.payslip.positionsalary
            new CultureLineSeedItem("entity.payslip.positionsalary", "zh-CN", "岗位工资", "岗位工资（元）"),
            // entity.payslip.positionsalary
            new CultureLineSeedItem("entity.payslip.positionsalary", "zh-HK", "岗位工资_hk", "岗位工资（元）"),

            // entity.payslip.bonusamount
            new CultureLineSeedItem("entity.payslip.bonusamount", "en-US", "绩效奖金_us", "绩效/奖金（元）"),
            // entity.payslip.bonusamount
            new CultureLineSeedItem("entity.payslip.bonusamount", "ja-JP", "绩效奖金_jp", "绩效/奖金（元）"),
            // entity.payslip.bonusamount
            new CultureLineSeedItem("entity.payslip.bonusamount", "zh-CN", "绩效奖金", "绩效/奖金（元）"),
            // entity.payslip.bonusamount
            new CultureLineSeedItem("entity.payslip.bonusamount", "zh-HK", "绩效奖金_hk", "绩效/奖金（元）"),

            // entity.payslip.overtimepay
            new CultureLineSeedItem("entity.payslip.overtimepay", "en-US", "加班费_us", "加班费（元）"),
            // entity.payslip.overtimepay
            new CultureLineSeedItem("entity.payslip.overtimepay", "ja-JP", "加班费_jp", "加班费（元）"),
            // entity.payslip.overtimepay
            new CultureLineSeedItem("entity.payslip.overtimepay", "zh-CN", "加班费", "加班费（元）"),
            // entity.payslip.overtimepay
            new CultureLineSeedItem("entity.payslip.overtimepay", "zh-HK", "加班费_hk", "加班费（元）"),

            // entity.payslip.allowancetotal
            new CultureLineSeedItem("entity.payslip.allowancetotal", "en-US", "津贴合计_us", "津贴合计（元）"),
            // entity.payslip.allowancetotal
            new CultureLineSeedItem("entity.payslip.allowancetotal", "ja-JP", "津贴合计_jp", "津贴合计（元）"),
            // entity.payslip.allowancetotal
            new CultureLineSeedItem("entity.payslip.allowancetotal", "zh-CN", "津贴合计", "津贴合计（元）"),
            // entity.payslip.allowancetotal
            new CultureLineSeedItem("entity.payslip.allowancetotal", "zh-HK", "津贴合计_hk", "津贴合计（元）"),

            // entity.payslip.grossamount
            new CultureLineSeedItem("entity.payslip.grossamount", "en-US", "应发合计_us", "应发合计（元）"),
            // entity.payslip.grossamount
            new CultureLineSeedItem("entity.payslip.grossamount", "ja-JP", "应发合计_jp", "应发合计（元）"),
            // entity.payslip.grossamount
            new CultureLineSeedItem("entity.payslip.grossamount", "zh-CN", "应发合计", "应发合计（元）"),
            // entity.payslip.grossamount
            new CultureLineSeedItem("entity.payslip.grossamount", "zh-HK", "应发合计_hk", "应发合计（元）"),

            // entity.payslip.socialsecuritydeduction
            new CultureLineSeedItem("entity.payslip.socialsecuritydeduction", "en-US", "社保扣款_us", "社保扣款（元）"),
            // entity.payslip.socialsecuritydeduction
            new CultureLineSeedItem("entity.payslip.socialsecuritydeduction", "ja-JP", "社保扣款_jp", "社保扣款（元）"),
            // entity.payslip.socialsecuritydeduction
            new CultureLineSeedItem("entity.payslip.socialsecuritydeduction", "zh-CN", "社保扣款", "社保扣款（元）"),
            // entity.payslip.socialsecuritydeduction
            new CultureLineSeedItem("entity.payslip.socialsecuritydeduction", "zh-HK", "社保扣款_hk", "社保扣款（元）"),

            // entity.payslip.housingfunddeduction
            new CultureLineSeedItem("entity.payslip.housingfunddeduction", "en-US", "公积金扣款_us", "公积金扣款（元）"),
            // entity.payslip.housingfunddeduction
            new CultureLineSeedItem("entity.payslip.housingfunddeduction", "ja-JP", "公积金扣款_jp", "公积金扣款（元）"),
            // entity.payslip.housingfunddeduction
            new CultureLineSeedItem("entity.payslip.housingfunddeduction", "zh-CN", "公积金扣款", "公积金扣款（元）"),
            // entity.payslip.housingfunddeduction
            new CultureLineSeedItem("entity.payslip.housingfunddeduction", "zh-HK", "公积金扣款_hk", "公积金扣款（元）"),

            // entity.payslip.taxdeduction
            new CultureLineSeedItem("entity.payslip.taxdeduction", "en-US", "个税扣款_us", "个税扣款（元）"),
            // entity.payslip.taxdeduction
            new CultureLineSeedItem("entity.payslip.taxdeduction", "ja-JP", "个税扣款_jp", "个税扣款（元）"),
            // entity.payslip.taxdeduction
            new CultureLineSeedItem("entity.payslip.taxdeduction", "zh-CN", "个税扣款", "个税扣款（元）"),
            // entity.payslip.taxdeduction
            new CultureLineSeedItem("entity.payslip.taxdeduction", "zh-HK", "个税扣款_hk", "个税扣款（元）"),

            // entity.payslip.otherdeduction
            new CultureLineSeedItem("entity.payslip.otherdeduction", "en-US", "其他扣款_us", "其他扣款（元）"),
            // entity.payslip.otherdeduction
            new CultureLineSeedItem("entity.payslip.otherdeduction", "ja-JP", "其他扣款_jp", "其他扣款（元）"),
            // entity.payslip.otherdeduction
            new CultureLineSeedItem("entity.payslip.otherdeduction", "zh-CN", "其他扣款", "其他扣款（元）"),
            // entity.payslip.otherdeduction
            new CultureLineSeedItem("entity.payslip.otherdeduction", "zh-HK", "其他扣款_hk", "其他扣款（元）"),

            // entity.payslip.netamount
            new CultureLineSeedItem("entity.payslip.netamount", "en-US", "实发金额_us", "实发金额（元）"),
            // entity.payslip.netamount
            new CultureLineSeedItem("entity.payslip.netamount", "ja-JP", "实发金额_jp", "实发金额（元）"),
            // entity.payslip.netamount
            new CultureLineSeedItem("entity.payslip.netamount", "zh-CN", "实发金额", "实发金额（元）"),
            // entity.payslip.netamount
            new CultureLineSeedItem("entity.payslip.netamount", "zh-HK", "实发金额_hk", "实发金额（元）"),

            // entity.payslip.formulasetcode
            new CultureLineSeedItem("entity.payslip.formulasetcode", "en-US", "公式方案编码_us", "公式方案编码（关联 TaktSalaryFormula.SetCode，核算时按同编码多行步骤顺序执行）"),
            // entity.payslip.formulasetcode
            new CultureLineSeedItem("entity.payslip.formulasetcode", "ja-JP", "公式方案编码_jp", "公式方案编码（关联 TaktSalaryFormula.SetCode，核算时按同编码多行步骤顺序执行）"),
            // entity.payslip.formulasetcode
            new CultureLineSeedItem("entity.payslip.formulasetcode", "zh-CN", "公式方案编码", "公式方案编码（关联 TaktSalaryFormula.SetCode，核算时按同编码多行步骤顺序执行）"),
            // entity.payslip.formulasetcode
            new CultureLineSeedItem("entity.payslip.formulasetcode", "zh-HK", "公式方案编码_hk", "公式方案编码（关联 TaktSalaryFormula.SetCode，核算时按同编码多行步骤顺序执行）"),

            // entity.payslip.issuedate
            new CultureLineSeedItem("entity.payslip.issuedate", "en-US", "发放日期_us", "发放日期"),
            // entity.payslip.issuedate
            new CultureLineSeedItem("entity.payslip.issuedate", "ja-JP", "发放日期_jp", "发放日期"),
            // entity.payslip.issuedate
            new CultureLineSeedItem("entity.payslip.issuedate", "zh-CN", "发放日期", "发放日期"),
            // entity.payslip.issuedate
            new CultureLineSeedItem("entity.payslip.issuedate", "zh-HK", "发放日期_hk", "发放日期"),

            // entity.payslip.issuestatus
            new CultureLineSeedItem("entity.payslip.issuestatus", "en-US", "发放状态_us", "发放状态（字典 humanresource_compensation_payslip_issue_status；0=待发放 1=已发放 2=已确认）"),
            // entity.payslip.issuestatus
            new CultureLineSeedItem("entity.payslip.issuestatus", "ja-JP", "发放状态_jp", "发放状态（字典 humanresource_compensation_payslip_issue_status；0=待发放 1=已发放 2=已确认）"),
            // entity.payslip.issuestatus
            new CultureLineSeedItem("entity.payslip.issuestatus", "zh-CN", "发放状态", "发放状态（字典 humanresource_compensation_payslip_issue_status；0=待发放 1=已发放 2=已确认）"),
            // entity.payslip.issuestatus
            new CultureLineSeedItem("entity.payslip.issuestatus", "zh-HK", "发放状态_hk", "发放状态（字典 humanresource_compensation_payslip_issue_status；0=待发放 1=已发放 2=已确认）"),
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
