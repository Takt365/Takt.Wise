// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Performance
// 文件名称：TaktPerfCycleI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPerfCycle 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Performance;

/// <summary>
/// TaktPerfCycle 实体国际化翻译种子（键前缀 entity.perfcycle.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPerfCycleI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPerfCycle 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 perfcycle 实体翻译...", tenantCode);

        foreach (var item in GetPerfCycleTranslations())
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

        TaktLogger.Information("TaktPerfCycle 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPerfCycle 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.perfcycle._self / entity.perfcycle.{{field}}；ResourceGroup=Performance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPerfCycleTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.perfcycle._self
            new CultureLineSeedItem("entity.perfcycle._self", "en-US", "Perf Cycle Information_us", "实体名称"),
            // entity.perfcycle._self
            new CultureLineSeedItem("entity.perfcycle._self", "ja-JP", "绩效考核周期日程安排信息_jp", "实体名称"),
            // entity.perfcycle._self
            new CultureLineSeedItem("entity.perfcycle._self", "zh-CN", "绩效考核周期日程安排信息", "实体名称"),
            // entity.perfcycle._self
            new CultureLineSeedItem("entity.perfcycle._self", "zh-HK", "绩效考核周期日程安排信息_hk", "实体名称"),

            // entity.perfcycle.cyclecode
            new CultureLineSeedItem("entity.perfcycle.cyclecode", "en-US", "周期编码_us", "周期编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 周期编码规则生成并展示，非手输；单据类型菜单：绩效周期）"),
            // entity.perfcycle.cyclecode
            new CultureLineSeedItem("entity.perfcycle.cyclecode", "ja-JP", "周期编码_jp", "周期编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 周期编码规则生成并展示，非手输；单据类型菜单：绩效周期）"),
            // entity.perfcycle.cyclecode
            new CultureLineSeedItem("entity.perfcycle.cyclecode", "zh-CN", "周期编码", "周期编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 周期编码规则生成并展示，非手输；单据类型菜单：绩效周期）"),
            // entity.perfcycle.cyclecode
            new CultureLineSeedItem("entity.perfcycle.cyclecode", "zh-HK", "周期编码_hk", "周期编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 周期编码规则生成并展示，非手输；单据类型菜单：绩效周期）"),

            // entity.perfcycle.cyclename
            new CultureLineSeedItem("entity.perfcycle.cyclename", "en-US", "周期名称_us", "周期名称"),
            // entity.perfcycle.cyclename
            new CultureLineSeedItem("entity.perfcycle.cyclename", "ja-JP", "周期名称_jp", "周期名称"),
            // entity.perfcycle.cyclename
            new CultureLineSeedItem("entity.perfcycle.cyclename", "zh-CN", "周期名称", "周期名称"),
            // entity.perfcycle.cyclename
            new CultureLineSeedItem("entity.perfcycle.cyclename", "zh-HK", "周期名称_hk", "周期名称"),

            // entity.perfcycle.cycletype
            new CultureLineSeedItem("entity.perfcycle.cycletype", "en-US", "周期类型_us", "周期类型（字典 humanresource_performance_cycle；列存 DictValue：MONTH/QUARTER/HALFYEAR/YEAR）"),
            // entity.perfcycle.cycletype
            new CultureLineSeedItem("entity.perfcycle.cycletype", "ja-JP", "周期类型_jp", "周期类型（字典 humanresource_performance_cycle；列存 DictValue：MONTH/QUARTER/HALFYEAR/YEAR）"),
            // entity.perfcycle.cycletype
            new CultureLineSeedItem("entity.perfcycle.cycletype", "zh-CN", "周期类型", "周期类型（字典 humanresource_performance_cycle；列存 DictValue：MONTH/QUARTER/HALFYEAR/YEAR）"),
            // entity.perfcycle.cycletype
            new CultureLineSeedItem("entity.perfcycle.cycletype", "zh-HK", "周期类型_hk", "周期类型（字典 humanresource_performance_cycle；列存 DictValue：MONTH/QUARTER/HALFYEAR/YEAR）"),

            // entity.perfcycle.cycleyear
            new CultureLineSeedItem("entity.perfcycle.cycleyear", "en-US", "周期年度_us", "周期年度"),
            // entity.perfcycle.cycleyear
            new CultureLineSeedItem("entity.perfcycle.cycleyear", "ja-JP", "周期年度_jp", "周期年度"),
            // entity.perfcycle.cycleyear
            new CultureLineSeedItem("entity.perfcycle.cycleyear", "zh-CN", "周期年度", "周期年度"),
            // entity.perfcycle.cycleyear
            new CultureLineSeedItem("entity.perfcycle.cycleyear", "zh-HK", "周期年度_hk", "周期年度"),

            // entity.perfcycle.cyclesequence
            new CultureLineSeedItem("entity.perfcycle.cyclesequence", "en-US", "周期序号_us", "周期序号"),
            // entity.perfcycle.cyclesequence
            new CultureLineSeedItem("entity.perfcycle.cyclesequence", "ja-JP", "周期序号_jp", "周期序号"),
            // entity.perfcycle.cyclesequence
            new CultureLineSeedItem("entity.perfcycle.cyclesequence", "zh-CN", "周期序号", "周期序号"),
            // entity.perfcycle.cyclesequence
            new CultureLineSeedItem("entity.perfcycle.cyclesequence", "zh-HK", "周期序号_hk", "周期序号"),

            // entity.perfcycle.startdate
            new CultureLineSeedItem("entity.perfcycle.startdate", "en-US", "开始日期_us", "开始日期"),
            // entity.perfcycle.startdate
            new CultureLineSeedItem("entity.perfcycle.startdate", "ja-JP", "开始日期_jp", "开始日期"),
            // entity.perfcycle.startdate
            new CultureLineSeedItem("entity.perfcycle.startdate", "zh-CN", "开始日期", "开始日期"),
            // entity.perfcycle.startdate
            new CultureLineSeedItem("entity.perfcycle.startdate", "zh-HK", "开始日期_hk", "开始日期"),

            // entity.perfcycle.enddate
            new CultureLineSeedItem("entity.perfcycle.enddate", "en-US", "结束日期_us", "结束日期"),
            // entity.perfcycle.enddate
            new CultureLineSeedItem("entity.perfcycle.enddate", "ja-JP", "结束日期_jp", "结束日期"),
            // entity.perfcycle.enddate
            new CultureLineSeedItem("entity.perfcycle.enddate", "zh-CN", "结束日期", "结束日期"),
            // entity.perfcycle.enddate
            new CultureLineSeedItem("entity.perfcycle.enddate", "zh-HK", "结束日期_hk", "结束日期"),

            // entity.perfcycle.goalsettingduedate
            new CultureLineSeedItem("entity.perfcycle.goalsettingduedate", "en-US", "目标设定截止日期_us", "目标设定截止日期"),
            // entity.perfcycle.goalsettingduedate
            new CultureLineSeedItem("entity.perfcycle.goalsettingduedate", "ja-JP", "目标设定截止日期_jp", "目标设定截止日期"),
            // entity.perfcycle.goalsettingduedate
            new CultureLineSeedItem("entity.perfcycle.goalsettingduedate", "zh-CN", "目标设定截止日期", "目标设定截止日期"),
            // entity.perfcycle.goalsettingduedate
            new CultureLineSeedItem("entity.perfcycle.goalsettingduedate", "zh-HK", "目标设定截止日期_hk", "目标设定截止日期"),

            // entity.perfcycle.selfevaluationduedate
            new CultureLineSeedItem("entity.perfcycle.selfevaluationduedate", "en-US", "自评截止日期_us", "自评截止日期"),
            // entity.perfcycle.selfevaluationduedate
            new CultureLineSeedItem("entity.perfcycle.selfevaluationduedate", "ja-JP", "自评截止日期_jp", "自评截止日期"),
            // entity.perfcycle.selfevaluationduedate
            new CultureLineSeedItem("entity.perfcycle.selfevaluationduedate", "zh-CN", "自评截止日期", "自评截止日期"),
            // entity.perfcycle.selfevaluationduedate
            new CultureLineSeedItem("entity.perfcycle.selfevaluationduedate", "zh-HK", "自评截止日期_hk", "自评截止日期"),

            // entity.perfcycle.supervisorreviewduedate
            new CultureLineSeedItem("entity.perfcycle.supervisorreviewduedate", "en-US", "主管评审截止日期_us", "主管评审截止日期"),
            // entity.perfcycle.supervisorreviewduedate
            new CultureLineSeedItem("entity.perfcycle.supervisorreviewduedate", "ja-JP", "主管评审截止日期_jp", "主管评审截止日期"),
            // entity.perfcycle.supervisorreviewduedate
            new CultureLineSeedItem("entity.perfcycle.supervisorreviewduedate", "zh-CN", "主管评审截止日期", "主管评审截止日期"),
            // entity.perfcycle.supervisorreviewduedate
            new CultureLineSeedItem("entity.perfcycle.supervisorreviewduedate", "zh-HK", "主管评审截止日期_hk", "主管评审截止日期"),

            // entity.perfcycle.interviewduedate
            new CultureLineSeedItem("entity.perfcycle.interviewduedate", "en-US", "面谈截止日期_us", "面谈截止日期"),
            // entity.perfcycle.interviewduedate
            new CultureLineSeedItem("entity.perfcycle.interviewduedate", "ja-JP", "面谈截止日期_jp", "面谈截止日期"),
            // entity.perfcycle.interviewduedate
            new CultureLineSeedItem("entity.perfcycle.interviewduedate", "zh-CN", "面谈截止日期", "面谈截止日期"),
            // entity.perfcycle.interviewduedate
            new CultureLineSeedItem("entity.perfcycle.interviewduedate", "zh-HK", "面谈截止日期_hk", "面谈截止日期"),

            // entity.perfcycle.resultconfirmationduedate
            new CultureLineSeedItem("entity.perfcycle.resultconfirmationduedate", "en-US", "结果确认截止日期_us", "结果确认截止日期"),
            // entity.perfcycle.resultconfirmationduedate
            new CultureLineSeedItem("entity.perfcycle.resultconfirmationduedate", "ja-JP", "结果确认截止日期_jp", "结果确认截止日期"),
            // entity.perfcycle.resultconfirmationduedate
            new CultureLineSeedItem("entity.perfcycle.resultconfirmationduedate", "zh-CN", "结果确认截止日期", "结果确认截止日期"),
            // entity.perfcycle.resultconfirmationduedate
            new CultureLineSeedItem("entity.perfcycle.resultconfirmationduedate", "zh-HK", "结果确认截止日期_hk", "结果确认截止日期"),

            // entity.perfcycle.applicabledepartment
            new CultureLineSeedItem("entity.perfcycle.applicabledepartment", "en-US", "适用部门_us", "适用部门"),
            // entity.perfcycle.applicabledepartment
            new CultureLineSeedItem("entity.perfcycle.applicabledepartment", "ja-JP", "适用部门_jp", "适用部门"),
            // entity.perfcycle.applicabledepartment
            new CultureLineSeedItem("entity.perfcycle.applicabledepartment", "zh-CN", "适用部门", "适用部门"),
            // entity.perfcycle.applicabledepartment
            new CultureLineSeedItem("entity.perfcycle.applicabledepartment", "zh-HK", "适用部门_hk", "适用部门"),

            // entity.perfcycle.description
            new CultureLineSeedItem("entity.perfcycle.description", "en-US", "周期说明_us", "周期说明"),
            // entity.perfcycle.description
            new CultureLineSeedItem("entity.perfcycle.description", "ja-JP", "周期说明_jp", "周期说明"),
            // entity.perfcycle.description
            new CultureLineSeedItem("entity.perfcycle.description", "zh-CN", "周期说明", "周期说明"),
            // entity.perfcycle.description
            new CultureLineSeedItem("entity.perfcycle.description", "zh-HK", "周期说明_hk", "周期说明"),

            // entity.perfcycle.cycleschedulestatus
            new CultureLineSeedItem("entity.perfcycle.cycleschedulestatus", "en-US", "状态_us", "状态（字典 humanresource_performance_cycle_schedule_status；0=待启动 1=目标设定中 2=进行中 3=评审中 4=已完成 5=已归档）"),
            // entity.perfcycle.cycleschedulestatus
            new CultureLineSeedItem("entity.perfcycle.cycleschedulestatus", "ja-JP", "状态_jp", "状态（字典 humanresource_performance_cycle_schedule_status；0=待启动 1=目标设定中 2=进行中 3=评审中 4=已完成 5=已归档）"),
            // entity.perfcycle.cycleschedulestatus
            new CultureLineSeedItem("entity.perfcycle.cycleschedulestatus", "zh-CN", "状态", "状态（字典 humanresource_performance_cycle_schedule_status；0=待启动 1=目标设定中 2=进行中 3=评审中 4=已完成 5=已归档）"),
            // entity.perfcycle.cycleschedulestatus
            new CultureLineSeedItem("entity.perfcycle.cycleschedulestatus", "zh-HK", "状态_hk", "状态（字典 humanresource_performance_cycle_schedule_status；0=待启动 1=目标设定中 2=进行中 3=评审中 4=已完成 5=已归档）"),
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
        cultureLine.ResourceGroup = "Performance";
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
