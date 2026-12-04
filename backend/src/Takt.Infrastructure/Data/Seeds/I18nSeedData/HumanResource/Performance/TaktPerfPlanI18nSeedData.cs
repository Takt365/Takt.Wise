// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Performance
// 文件名称：TaktPerfPlanI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPerfPlan 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPerfPlan 实体国际化翻译种子（键前缀 entity.perfplan.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPerfPlanI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPerfPlan 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 perfplan 实体翻译...", tenantCode);

        foreach (var item in GetPerfPlanTranslations())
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

        TaktLogger.Information("TaktPerfPlan 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPerfPlan 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.perfplan._self / entity.perfplan.{{field}}；ResourceGroup=Performance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPerfPlanTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.perfplan._self
            new CultureLineSeedItem("entity.perfplan._self", "en-US", "Perf Plan Information_us", "实体名称"),
            // entity.perfplan._self
            new CultureLineSeedItem("entity.perfplan._self", "ja-JP", "绩效方案指标信息_jp", "实体名称"),
            // entity.perfplan._self
            new CultureLineSeedItem("entity.perfplan._self", "zh-CN", "绩效方案指标信息", "实体名称"),
            // entity.perfplan._self
            new CultureLineSeedItem("entity.perfplan._self", "zh-HK", "绩效方案指标信息_hk", "实体名称"),

            // entity.perfplan.plancode
            new CultureLineSeedItem("entity.perfplan.plancode", "en-US", "方案编码_us", "方案编码（前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：绩效方案）"),
            // entity.perfplan.plancode
            new CultureLineSeedItem("entity.perfplan.plancode", "ja-JP", "方案编码_jp", "方案编码（前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：绩效方案）"),
            // entity.perfplan.plancode
            new CultureLineSeedItem("entity.perfplan.plancode", "zh-CN", "方案编码", "方案编码（前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：绩效方案）"),
            // entity.perfplan.plancode
            new CultureLineSeedItem("entity.perfplan.plancode", "zh-HK", "方案编码_hk", "方案编码（前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：绩效方案）"),

            // entity.perfplan.planname
            new CultureLineSeedItem("entity.perfplan.planname", "en-US", "方案名称_us", "方案名称"),
            // entity.perfplan.planname
            new CultureLineSeedItem("entity.perfplan.planname", "ja-JP", "方案名称_jp", "方案名称"),
            // entity.perfplan.planname
            new CultureLineSeedItem("entity.perfplan.planname", "zh-CN", "方案名称", "方案名称"),
            // entity.perfplan.planname
            new CultureLineSeedItem("entity.perfplan.planname", "zh-HK", "方案名称_hk", "方案名称"),

            // entity.perfplan.applicabledepartment
            new CultureLineSeedItem("entity.perfplan.applicabledepartment", "en-US", "适用部门_us", "适用部门"),
            // entity.perfplan.applicabledepartment
            new CultureLineSeedItem("entity.perfplan.applicabledepartment", "ja-JP", "适用部门_jp", "适用部门"),
            // entity.perfplan.applicabledepartment
            new CultureLineSeedItem("entity.perfplan.applicabledepartment", "zh-CN", "适用部门", "适用部门"),
            // entity.perfplan.applicabledepartment
            new CultureLineSeedItem("entity.perfplan.applicabledepartment", "zh-HK", "适用部门_hk", "适用部门"),

            // entity.perfplan.cycletype
            new CultureLineSeedItem("entity.perfplan.cycletype", "en-US", "考核周期类型_us", "考核周期类型（字典 humanresource_performance_cycle；列存 DictValue：MONTH/QUARTER/HALFYEAR/YEAR）"),
            // entity.perfplan.cycletype
            new CultureLineSeedItem("entity.perfplan.cycletype", "ja-JP", "考核周期类型_jp", "考核周期类型（字典 humanresource_performance_cycle；列存 DictValue：MONTH/QUARTER/HALFYEAR/YEAR）"),
            // entity.perfplan.cycletype
            new CultureLineSeedItem("entity.perfplan.cycletype", "zh-CN", "考核周期类型", "考核周期类型（字典 humanresource_performance_cycle；列存 DictValue：MONTH/QUARTER/HALFYEAR/YEAR）"),
            // entity.perfplan.cycletype
            new CultureLineSeedItem("entity.perfplan.cycletype", "zh-HK", "考核周期类型_hk", "考核周期类型（字典 humanresource_performance_cycle；列存 DictValue：MONTH/QUARTER/HALFYEAR/YEAR）"),

            // entity.perfplan.scoringstandard
            new CultureLineSeedItem("entity.perfplan.scoringstandard", "en-US", "评分标准_us", "评分标准（字典 humanresource_performance_scoring_standard；列存 DictValue：PERCENT/FIVE/GRADE）"),
            // entity.perfplan.scoringstandard
            new CultureLineSeedItem("entity.perfplan.scoringstandard", "ja-JP", "评分标准_jp", "评分标准（字典 humanresource_performance_scoring_standard；列存 DictValue：PERCENT/FIVE/GRADE）"),
            // entity.perfplan.scoringstandard
            new CultureLineSeedItem("entity.perfplan.scoringstandard", "zh-CN", "评分标准", "评分标准（字典 humanresource_performance_scoring_standard；列存 DictValue：PERCENT/FIVE/GRADE）"),
            // entity.perfplan.scoringstandard
            new CultureLineSeedItem("entity.perfplan.scoringstandard", "zh-HK", "评分标准_hk", "评分标准（字典 humanresource_performance_scoring_standard；列存 DictValue：PERCENT/FIVE/GRADE）"),

            // entity.perfplan.selfevaluationweight
            new CultureLineSeedItem("entity.perfplan.selfevaluationweight", "en-US", "自评权重_us", "自评权重（%）"),
            // entity.perfplan.selfevaluationweight
            new CultureLineSeedItem("entity.perfplan.selfevaluationweight", "ja-JP", "自评权重_jp", "自评权重（%）"),
            // entity.perfplan.selfevaluationweight
            new CultureLineSeedItem("entity.perfplan.selfevaluationweight", "zh-CN", "自评权重", "自评权重（%）"),
            // entity.perfplan.selfevaluationweight
            new CultureLineSeedItem("entity.perfplan.selfevaluationweight", "zh-HK", "自评权重_hk", "自评权重（%）"),

            // entity.perfplan.supervisorweight
            new CultureLineSeedItem("entity.perfplan.supervisorweight", "en-US", "主管评分权重_us", "主管评分权重（%）"),
            // entity.perfplan.supervisorweight
            new CultureLineSeedItem("entity.perfplan.supervisorweight", "ja-JP", "主管评分权重_jp", "主管评分权重（%）"),
            // entity.perfplan.supervisorweight
            new CultureLineSeedItem("entity.perfplan.supervisorweight", "zh-CN", "主管评分权重", "主管评分权重（%）"),
            // entity.perfplan.supervisorweight
            new CultureLineSeedItem("entity.perfplan.supervisorweight", "zh-HK", "主管评分权重_hk", "主管评分权重（%）"),

            // entity.perfplan.metriccode
            new CultureLineSeedItem("entity.perfplan.metriccode", "en-US", "指标编码_us", "指标编码"),
            // entity.perfplan.metriccode
            new CultureLineSeedItem("entity.perfplan.metriccode", "ja-JP", "指标编码_jp", "指标编码"),
            // entity.perfplan.metriccode
            new CultureLineSeedItem("entity.perfplan.metriccode", "zh-CN", "指标编码", "指标编码"),
            // entity.perfplan.metriccode
            new CultureLineSeedItem("entity.perfplan.metriccode", "zh-HK", "指标编码_hk", "指标编码"),

            // entity.perfplan.metricname
            new CultureLineSeedItem("entity.perfplan.metricname", "en-US", "指标名称_us", "指标名称"),
            // entity.perfplan.metricname
            new CultureLineSeedItem("entity.perfplan.metricname", "ja-JP", "指标名称_jp", "指标名称"),
            // entity.perfplan.metricname
            new CultureLineSeedItem("entity.perfplan.metricname", "zh-CN", "指标名称", "指标名称"),
            // entity.perfplan.metricname
            new CultureLineSeedItem("entity.perfplan.metricname", "zh-HK", "指标名称_hk", "指标名称"),

            // entity.perfplan.category
            new CultureLineSeedItem("entity.perfplan.category", "en-US", "指标类别_us", "指标类别（字典 humanresource_performance_metric_category；列存 DictValue：PERF/CAPABILITY/ATTITUDE/MANAGEMENT/INNOVATION/QUALITY/EFFICIENCY/SAFETY）"),
            // entity.perfplan.category
            new CultureLineSeedItem("entity.perfplan.category", "ja-JP", "指标类别_jp", "指标类别（字典 humanresource_performance_metric_category；列存 DictValue：PERF/CAPABILITY/ATTITUDE/MANAGEMENT/INNOVATION/QUALITY/EFFICIENCY/SAFETY）"),
            // entity.perfplan.category
            new CultureLineSeedItem("entity.perfplan.category", "zh-CN", "指标类别", "指标类别（字典 humanresource_performance_metric_category；列存 DictValue：PERF/CAPABILITY/ATTITUDE/MANAGEMENT/INNOVATION/QUALITY/EFFICIENCY/SAFETY）"),
            // entity.perfplan.category
            new CultureLineSeedItem("entity.perfplan.category", "zh-HK", "指标类别_hk", "指标类别（字典 humanresource_performance_metric_category；列存 DictValue：PERF/CAPABILITY/ATTITUDE/MANAGEMENT/INNOVATION/QUALITY/EFFICIENCY/SAFETY）"),

            // entity.perfplan.metrictype
            new CultureLineSeedItem("entity.perfplan.metrictype", "en-US", "指标类型_us", "指标类型（字典 humanresource_performance_metric_type；列存 DictValue：QUANT/QUAL）"),
            // entity.perfplan.metrictype
            new CultureLineSeedItem("entity.perfplan.metrictype", "ja-JP", "指标类型_jp", "指标类型（字典 humanresource_performance_metric_type；列存 DictValue：QUANT/QUAL）"),
            // entity.perfplan.metrictype
            new CultureLineSeedItem("entity.perfplan.metrictype", "zh-CN", "指标类型", "指标类型（字典 humanresource_performance_metric_type；列存 DictValue：QUANT/QUAL）"),
            // entity.perfplan.metrictype
            new CultureLineSeedItem("entity.perfplan.metrictype", "zh-HK", "指标类型_hk", "指标类型（字典 humanresource_performance_metric_type；列存 DictValue：QUANT/QUAL）"),

            // entity.perfplan.scoringcriteria
            new CultureLineSeedItem("entity.perfplan.scoringcriteria", "en-US", "评分标准说明_us", "评分标准说明"),
            // entity.perfplan.scoringcriteria
            new CultureLineSeedItem("entity.perfplan.scoringcriteria", "ja-JP", "评分标准说明_jp", "评分标准说明"),
            // entity.perfplan.scoringcriteria
            new CultureLineSeedItem("entity.perfplan.scoringcriteria", "zh-CN", "评分标准说明", "评分标准说明"),
            // entity.perfplan.scoringcriteria
            new CultureLineSeedItem("entity.perfplan.scoringcriteria", "zh-HK", "评分标准说明_hk", "评分标准说明"),

            // entity.perfplan.standardweight
            new CultureLineSeedItem("entity.perfplan.standardweight", "en-US", "标准权重_us", "标准权重（%）"),
            // entity.perfplan.standardweight
            new CultureLineSeedItem("entity.perfplan.standardweight", "ja-JP", "标准权重_jp", "标准权重（%）"),
            // entity.perfplan.standardweight
            new CultureLineSeedItem("entity.perfplan.standardweight", "zh-CN", "标准权重", "标准权重（%）"),
            // entity.perfplan.standardweight
            new CultureLineSeedItem("entity.perfplan.standardweight", "zh-HK", "标准权重_hk", "标准权重（%）"),

            // entity.perfplan.sortorder
            new CultureLineSeedItem("entity.perfplan.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.perfplan.sortorder
            new CultureLineSeedItem("entity.perfplan.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.perfplan.sortorder
            new CultureLineSeedItem("entity.perfplan.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.perfplan.sortorder
            new CultureLineSeedItem("entity.perfplan.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.perfplan.status
            new CultureLineSeedItem("entity.perfplan.status", "en-US", "状态_us", "状态（字典 humanresource_performance_perf_plan_status；0=启用 1=停用）"),
            // entity.perfplan.status
            new CultureLineSeedItem("entity.perfplan.status", "ja-JP", "状态_jp", "状态（字典 humanresource_performance_perf_plan_status；0=启用 1=停用）"),
            // entity.perfplan.status
            new CultureLineSeedItem("entity.perfplan.status", "zh-CN", "状态", "状态（字典 humanresource_performance_perf_plan_status；0=启用 1=停用）"),
            // entity.perfplan.status
            new CultureLineSeedItem("entity.perfplan.status", "zh-HK", "状态_hk", "状态（字典 humanresource_performance_perf_plan_status；0=启用 1=停用）"),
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
