// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint
// 文件名称：TaktCustomerSatisfactionSurveyLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCustomerSatisfactionSurveyLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint;

/// <summary>
/// TaktCustomerSatisfactionSurveyLine 实体国际化翻译种子（键前缀 entity.customersatisfactionsurveyline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCustomerSatisfactionSurveyLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCustomerSatisfactionSurveyLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 customersatisfactionsurveyline 实体翻译...", tenantCode);

        foreach (var item in GetCustomerSatisfactionSurveyLineTranslations())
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

        TaktLogger.Information("TaktCustomerSatisfactionSurveyLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCustomerSatisfactionSurveyLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.customersatisfactionsurveyline._self / entity.customersatisfactionsurveyline.{{field}}；ResourceGroup=Complaint；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCustomerSatisfactionSurveyLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.customersatisfactionsurveyline._self
            new CultureLineSeedItem("entity.customersatisfactionsurveyline._self", "en-US", "Customer Satisfaction Survey Line Information_us", "实体名称"),
            // entity.customersatisfactionsurveyline._self
            new CultureLineSeedItem("entity.customersatisfactionsurveyline._self", "ja-JP", "客户满意度调查项目明细信息_jp", "实体名称"),
            // entity.customersatisfactionsurveyline._self
            new CultureLineSeedItem("entity.customersatisfactionsurveyline._self", "zh-CN", "客户满意度调查项目明细信息", "实体名称"),
            // entity.customersatisfactionsurveyline._self
            new CultureLineSeedItem("entity.customersatisfactionsurveyline._self", "zh-HK", "客户满意度调查项目明细信息_hk", "实体名称"),

            // entity.customersatisfactionsurveyline.customersatisfactionsurveyheaderid
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customersatisfactionsurveyheaderid", "en-US", "调查表ID_us", "调查表 ID（选项 TaktCustomerSatisfactionSurveyHeaders/options；DictValue=Id）"),
            // entity.customersatisfactionsurveyline.customersatisfactionsurveyheaderid
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customersatisfactionsurveyheaderid", "ja-JP", "调查表ID_jp", "调查表 ID（选项 TaktCustomerSatisfactionSurveyHeaders/options；DictValue=Id）"),
            // entity.customersatisfactionsurveyline.customersatisfactionsurveyheaderid
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customersatisfactionsurveyheaderid", "zh-CN", "调查表ID", "调查表 ID（选项 TaktCustomerSatisfactionSurveyHeaders/options；DictValue=Id）"),
            // entity.customersatisfactionsurveyline.customersatisfactionsurveyheaderid
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customersatisfactionsurveyheaderid", "zh-HK", "调查表ID_hk", "调查表 ID（选项 TaktCustomerSatisfactionSurveyHeaders/options；DictValue=Id）"),

            // entity.customersatisfactionsurveyline.customersatisfactionsurveycode
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customersatisfactionsurveycode", "en-US", "调查表编码_us", "调查表编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customersatisfactionsurveyline.customersatisfactionsurveycode
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customersatisfactionsurveycode", "ja-JP", "调查表编码_jp", "调查表编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customersatisfactionsurveyline.customersatisfactionsurveycode
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customersatisfactionsurveycode", "zh-CN", "调查表编码", "调查表编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customersatisfactionsurveyline.customersatisfactionsurveycode
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customersatisfactionsurveycode", "zh-HK", "调查表编码_hk", "调查表编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.customersatisfactionsurveyline.linenumber
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.customersatisfactionsurveyline.linenumber
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.customersatisfactionsurveyline.linenumber
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.customersatisfactionsurveyline.linenumber
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.customersatisfactionsurveyline.categorytype
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.categorytype", "en-US", "调查类别_us", "调查类别类型（字典 logistics_quality_satisfaction_category）"),
            // entity.customersatisfactionsurveyline.categorytype
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.categorytype", "ja-JP", "调查类别_jp", "调查类别类型（字典 logistics_quality_satisfaction_category）"),
            // entity.customersatisfactionsurveyline.categorytype
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.categorytype", "zh-CN", "调查类别", "调查类别类型（字典 logistics_quality_satisfaction_category）"),
            // entity.customersatisfactionsurveyline.categorytype
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.categorytype", "zh-HK", "调查类别_hk", "调查类别类型（字典 logistics_quality_satisfaction_category）"),

            // entity.customersatisfactionsurveyline.itemname
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.itemname", "en-US", "调查项目_us", "调查项目名称"),
            // entity.customersatisfactionsurveyline.itemname
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.itemname", "ja-JP", "调查项目_jp", "调查项目名称"),
            // entity.customersatisfactionsurveyline.itemname
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.itemname", "zh-CN", "调查项目", "调查项目名称"),
            // entity.customersatisfactionsurveyline.itemname
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.itemname", "zh-HK", "调查项目_hk", "调查项目名称"),

            // entity.customersatisfactionsurveyline.itemdescription
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.itemdescription", "en-US", "项目说明_us", "调查项目说明"),
            // entity.customersatisfactionsurveyline.itemdescription
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.itemdescription", "ja-JP", "项目说明_jp", "调查项目说明"),
            // entity.customersatisfactionsurveyline.itemdescription
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.itemdescription", "zh-CN", "项目说明", "调查项目说明"),
            // entity.customersatisfactionsurveyline.itemdescription
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.itemdescription", "zh-HK", "项目说明_hk", "调查项目说明"),

            // entity.customersatisfactionsurveyline.weight
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.weight", "en-US", "权重_us", "权重（%）"),
            // entity.customersatisfactionsurveyline.weight
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.weight", "ja-JP", "权重_jp", "权重（%）"),
            // entity.customersatisfactionsurveyline.weight
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.weight", "zh-CN", "权重", "权重（%）"),
            // entity.customersatisfactionsurveyline.weight
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.weight", "zh-HK", "权重_hk", "权重（%）"),

            // entity.customersatisfactionsurveyline.score
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.score", "en-US", "评分_us", "评分（0-100分）"),
            // entity.customersatisfactionsurveyline.score
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.score", "ja-JP", "评分_jp", "评分（0-100分）"),
            // entity.customersatisfactionsurveyline.score
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.score", "zh-CN", "评分", "评分（0-100分）"),
            // entity.customersatisfactionsurveyline.score
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.score", "zh-HK", "评分_hk", "评分（0-100分）"),

            // entity.customersatisfactionsurveyline.satisfactionlevel
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.satisfactionlevel", "en-US", "满意度等级_us", "满意度等级（字典 logistics_quality_satisfaction_level）"),
            // entity.customersatisfactionsurveyline.satisfactionlevel
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.satisfactionlevel", "ja-JP", "满意度等级_jp", "满意度等级（字典 logistics_quality_satisfaction_level）"),
            // entity.customersatisfactionsurveyline.satisfactionlevel
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.satisfactionlevel", "zh-CN", "满意度等级", "满意度等级（字典 logistics_quality_satisfaction_level）"),
            // entity.customersatisfactionsurveyline.satisfactionlevel
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.satisfactionlevel", "zh-HK", "满意度等级_hk", "满意度等级（字典 logistics_quality_satisfaction_level）"),

            // entity.customersatisfactionsurveyline.customerfeedback
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customerfeedback", "en-US", "客户反馈_us", "客户反馈/意见"),
            // entity.customersatisfactionsurveyline.customerfeedback
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customerfeedback", "ja-JP", "客户反馈_jp", "客户反馈/意见"),
            // entity.customersatisfactionsurveyline.customerfeedback
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customerfeedback", "zh-CN", "客户反馈", "客户反馈/意见"),
            // entity.customersatisfactionsurveyline.customerfeedback
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.customerfeedback", "zh-HK", "客户反馈_hk", "客户反馈/意见"),

            // entity.customersatisfactionsurveyline.improvementsuggestion
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.improvementsuggestion", "en-US", "改进建议_us", "改进建议"),
            // entity.customersatisfactionsurveyline.improvementsuggestion
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.improvementsuggestion", "ja-JP", "改进建议_jp", "改进建议"),
            // entity.customersatisfactionsurveyline.improvementsuggestion
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.improvementsuggestion", "zh-CN", "改进建议", "改进建议"),
            // entity.customersatisfactionsurveyline.improvementsuggestion
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.improvementsuggestion", "zh-HK", "改进建议_hk", "改进建议"),

            // entity.customersatisfactionsurveyline.followupaction
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.followupaction", "en-US", "跟进措施_us", "跟进措施"),
            // entity.customersatisfactionsurveyline.followupaction
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.followupaction", "ja-JP", "跟进措施_jp", "跟进措施"),
            // entity.customersatisfactionsurveyline.followupaction
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.followupaction", "zh-CN", "跟进措施", "跟进措施"),
            // entity.customersatisfactionsurveyline.followupaction
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.followupaction", "zh-HK", "跟进措施_hk", "跟进措施"),

            // entity.customersatisfactionsurveyline.followupstatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.followupstatus", "en-US", "跟进状态_us", "跟进状态（字典 logistics_quality_follow_up_status）"),
            // entity.customersatisfactionsurveyline.followupstatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.followupstatus", "ja-JP", "跟进状态_jp", "跟进状态（字典 logistics_quality_follow_up_status）"),
            // entity.customersatisfactionsurveyline.followupstatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.followupstatus", "zh-CN", "跟进状态", "跟进状态（字典 logistics_quality_follow_up_status）"),
            // entity.customersatisfactionsurveyline.followupstatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.followupstatus", "zh-HK", "跟进状态_hk", "跟进状态（字典 logistics_quality_follow_up_status）"),

            // entity.customersatisfactionsurveyline.isobsolete
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.customersatisfactionsurveyline.isobsolete
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.customersatisfactionsurveyline.isobsolete
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.customersatisfactionsurveyline.isobsolete
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.customersatisfactionsurveyline.survey
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.survey", "en-US", "调查表主表_us", "调查表主表"),
            // entity.customersatisfactionsurveyline.survey
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.survey", "ja-JP", "调查表主表_jp", "调查表主表"),
            // entity.customersatisfactionsurveyline.survey
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.survey", "zh-CN", "调查表主表", "调查表主表"),
            // entity.customersatisfactionsurveyline.survey
            new CultureLineSeedItem("entity.customersatisfactionsurveyline.survey", "zh-HK", "调查表主表_hk", "调查表主表"),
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
        cultureLine.ResourceGroup = "Complaint";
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
