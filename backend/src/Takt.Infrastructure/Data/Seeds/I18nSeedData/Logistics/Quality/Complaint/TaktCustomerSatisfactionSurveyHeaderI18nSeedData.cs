// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint
// 文件名称：TaktCustomerSatisfactionSurveyHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCustomerSatisfactionSurveyHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCustomerSatisfactionSurveyHeader 实体国际化翻译种子（键前缀 entity.customersatisfactionsurveyheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCustomerSatisfactionSurveyHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCustomerSatisfactionSurveyHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 customersatisfactionsurveyheader 实体翻译...", tenantCode);

        foreach (var item in GetCustomerSatisfactionSurveyHeaderTranslations())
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

        TaktLogger.Information("TaktCustomerSatisfactionSurveyHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCustomerSatisfactionSurveyHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.customersatisfactionsurveyheader._self / entity.customersatisfactionsurveyheader.{{field}}；ResourceGroup=Complaint；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCustomerSatisfactionSurveyHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.customersatisfactionsurveyheader._self
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader._self", "en-US", "Customer Satisfaction Survey Header Information_us", "实体名称"),
            // entity.customersatisfactionsurveyheader._self
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader._self", "ja-JP", "客户满意度调查表主表信息_jp", "实体名称"),
            // entity.customersatisfactionsurveyheader._self
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader._self", "zh-CN", "客户满意度调查表主表信息", "实体名称"),
            // entity.customersatisfactionsurveyheader._self
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader._self", "zh-HK", "客户满意度调查表主表信息_hk", "实体名称"),

            // entity.customersatisfactionsurveyheader.customersatisfactionsurveycode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customersatisfactionsurveycode", "en-US", "调查表编码_us", "调查表编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 调查表编码规则生成并展示，非手输；单据类型菜单：客户满意度调查）"),
            // entity.customersatisfactionsurveyheader.customersatisfactionsurveycode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customersatisfactionsurveycode", "ja-JP", "调查表编码_jp", "调查表编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 调查表编码规则生成并展示，非手输；单据类型菜单：客户满意度调查）"),
            // entity.customersatisfactionsurveyheader.customersatisfactionsurveycode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customersatisfactionsurveycode", "zh-CN", "调查表编码", "调查表编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 调查表编码规则生成并展示，非手输；单据类型菜单：客户满意度调查）"),
            // entity.customersatisfactionsurveyheader.customersatisfactionsurveycode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customersatisfactionsurveycode", "zh-HK", "调查表编码_hk", "调查表编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 调查表编码规则生成并展示，非手输；单据类型菜单：客户满意度调查）"),

            // entity.customersatisfactionsurveyheader.customerid
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerid", "en-US", "客户ID_us", "客户 ID（选项 TaktCustomers/options；DictValue=Id）"),
            // entity.customersatisfactionsurveyheader.customerid
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerid", "ja-JP", "客户ID_jp", "客户 ID（选项 TaktCustomers/options；DictValue=Id）"),
            // entity.customersatisfactionsurveyheader.customerid
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerid", "zh-CN", "客户ID", "客户 ID（选项 TaktCustomers/options；DictValue=Id）"),
            // entity.customersatisfactionsurveyheader.customerid
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerid", "zh-HK", "客户ID_hk", "客户 ID（选项 TaktCustomers/options；DictValue=Id）"),

            // entity.customersatisfactionsurveyheader.customername1
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customername1", "en-US", "客户名称1_us", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.customersatisfactionsurveyheader.customername1
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customername1", "ja-JP", "客户名称1_jp", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.customersatisfactionsurveyheader.customername1
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customername1", "zh-CN", "客户名称1", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.customersatisfactionsurveyheader.customername1
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customername1", "zh-HK", "客户名称1_hk", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),

            // entity.customersatisfactionsurveyheader.customercode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customercode", "en-US", "客户编码_us", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.customersatisfactionsurveyheader.customercode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customercode", "ja-JP", "客户编码_jp", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.customersatisfactionsurveyheader.customercode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customercode", "zh-CN", "客户编码", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.customersatisfactionsurveyheader.customercode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customercode", "zh-HK", "客户编码_hk", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.customersatisfactionsurveyheader.surveydate
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveydate", "en-US", "调查日期_us", "调查日期"),
            // entity.customersatisfactionsurveyheader.surveydate
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveydate", "ja-JP", "调查日期_jp", "调查日期"),
            // entity.customersatisfactionsurveyheader.surveydate
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveydate", "zh-CN", "调查日期", "调查日期"),
            // entity.customersatisfactionsurveyheader.surveydate
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveydate", "zh-HK", "调查日期_hk", "调查日期"),

            // entity.customersatisfactionsurveyheader.surveymethod
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveymethod", "en-US", "调查方式_us", "调查方式（字典 logistics_quality_survey_method）"),
            // entity.customersatisfactionsurveyheader.surveymethod
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveymethod", "ja-JP", "调查方式_jp", "调查方式（字典 logistics_quality_survey_method）"),
            // entity.customersatisfactionsurveyheader.surveymethod
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveymethod", "zh-CN", "调查方式", "调查方式（字典 logistics_quality_survey_method）"),
            // entity.customersatisfactionsurveyheader.surveymethod
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveymethod", "zh-HK", "调查方式_hk", "调查方式（字典 logistics_quality_survey_method）"),

            // entity.customersatisfactionsurveyheader.surveytype
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveytype", "en-US", "调查类型_us", "调查类型（字典 logistics_quality_survey_type）"),
            // entity.customersatisfactionsurveyheader.surveytype
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveytype", "ja-JP", "调查类型_jp", "调查类型（字典 logistics_quality_survey_type）"),
            // entity.customersatisfactionsurveyheader.surveytype
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveytype", "zh-CN", "调查类型", "调查类型（字典 logistics_quality_survey_type）"),
            // entity.customersatisfactionsurveyheader.surveytype
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveytype", "zh-HK", "调查类型_hk", "调查类型（字典 logistics_quality_survey_type）"),

            // entity.customersatisfactionsurveyheader.surveyperiod
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyperiod", "en-US", "调查周期_us", "调查周期（字典 logistics_quality_period）"),
            // entity.customersatisfactionsurveyheader.surveyperiod
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyperiod", "ja-JP", "调查周期_jp", "调查周期（字典 logistics_quality_period）"),
            // entity.customersatisfactionsurveyheader.surveyperiod
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyperiod", "zh-CN", "调查周期", "调查周期（字典 logistics_quality_period）"),
            // entity.customersatisfactionsurveyheader.surveyperiod
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyperiod", "zh-HK", "调查周期_hk", "调查周期（字典 logistics_quality_period）"),

            // entity.customersatisfactionsurveyheader.surveyorbygroupcode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyorbygroupcode", "en-US", "调查组编码_us", "调查组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=5；DictValue=ComplaintGroupCode）"),
            // entity.customersatisfactionsurveyheader.surveyorbygroupcode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyorbygroupcode", "ja-JP", "调查组编码_jp", "调查组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=5；DictValue=ComplaintGroupCode）"),
            // entity.customersatisfactionsurveyheader.surveyorbygroupcode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyorbygroupcode", "zh-CN", "调查组编码", "调查组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=5；DictValue=ComplaintGroupCode）"),
            // entity.customersatisfactionsurveyheader.surveyorbygroupcode
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyorbygroupcode", "zh-HK", "调查组编码_hk", "调查组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=5；DictValue=ComplaintGroupCode）"),

            // entity.customersatisfactionsurveyheader.surveyorbygroupname
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyorbygroupname", "en-US", "调查组名称_us", "调查组名称（冗余：按 SurveyorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customersatisfactionsurveyheader.surveyorbygroupname
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyorbygroupname", "ja-JP", "调查组名称_jp", "调查组名称（冗余：按 SurveyorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customersatisfactionsurveyheader.surveyorbygroupname
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyorbygroupname", "zh-CN", "调查组名称", "调查组名称（冗余：按 SurveyorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customersatisfactionsurveyheader.surveyorbygroupname
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveyorbygroupname", "zh-HK", "调查组名称_hk", "调查组名称（冗余：按 SurveyorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),

            // entity.customersatisfactionsurveyheader.customercontact
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customercontact", "en-US", "客户联系人_us", "客户联系人"),
            // entity.customersatisfactionsurveyheader.customercontact
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customercontact", "ja-JP", "客户联系人_jp", "客户联系人"),
            // entity.customersatisfactionsurveyheader.customercontact
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customercontact", "zh-CN", "客户联系人", "客户联系人"),
            // entity.customersatisfactionsurveyheader.customercontact
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customercontact", "zh-HK", "客户联系人_hk", "客户联系人"),

            // entity.customersatisfactionsurveyheader.customerphone
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerphone", "en-US", "客户联系电话_us", "客户联系电话"),
            // entity.customersatisfactionsurveyheader.customerphone
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerphone", "ja-JP", "客户联系电话_jp", "客户联系电话"),
            // entity.customersatisfactionsurveyheader.customerphone
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerphone", "zh-CN", "客户联系电话", "客户联系电话"),
            // entity.customersatisfactionsurveyheader.customerphone
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerphone", "zh-HK", "客户联系电话_hk", "客户联系电话"),

            // entity.customersatisfactionsurveyheader.overallsatisfaction
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.overallsatisfaction", "en-US", "整体满意度_us", "整体满意度（字典 logistics_quality_satisfaction_level）"),
            // entity.customersatisfactionsurveyheader.overallsatisfaction
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.overallsatisfaction", "ja-JP", "整体满意度_jp", "整体满意度（字典 logistics_quality_satisfaction_level）"),
            // entity.customersatisfactionsurveyheader.overallsatisfaction
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.overallsatisfaction", "zh-CN", "整体满意度", "整体满意度（字典 logistics_quality_satisfaction_level）"),
            // entity.customersatisfactionsurveyheader.overallsatisfaction
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.overallsatisfaction", "zh-HK", "整体满意度_hk", "整体满意度（字典 logistics_quality_satisfaction_level）"),

            // entity.customersatisfactionsurveyheader.totalscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.totalscore", "en-US", "综合评分_us", "综合评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.totalscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.totalscore", "ja-JP", "综合评分_jp", "综合评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.totalscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.totalscore", "zh-CN", "综合评分", "综合评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.totalscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.totalscore", "zh-HK", "综合评分_hk", "综合评分（0-100分）"),

            // entity.customersatisfactionsurveyheader.qualityscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.qualityscore", "en-US", "产品质量评分_us", "产品质量评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.qualityscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.qualityscore", "ja-JP", "产品质量评分_jp", "产品质量评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.qualityscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.qualityscore", "zh-CN", "产品质量评分", "产品质量评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.qualityscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.qualityscore", "zh-HK", "产品质量评分_hk", "产品质量评分（0-100分）"),

            // entity.customersatisfactionsurveyheader.deliveryscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.deliveryscore", "en-US", "交付准时率评分_us", "交付准时率评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.deliveryscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.deliveryscore", "ja-JP", "交付准时率评分_jp", "交付准时率评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.deliveryscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.deliveryscore", "zh-CN", "交付准时率评分", "交付准时率评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.deliveryscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.deliveryscore", "zh-HK", "交付准时率评分_hk", "交付准时率评分（0-100分）"),

            // entity.customersatisfactionsurveyheader.servicescore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.servicescore", "en-US", "服务质量评分_us", "服务质量评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.servicescore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.servicescore", "ja-JP", "服务质量评分_jp", "服务质量评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.servicescore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.servicescore", "zh-CN", "服务质量评分", "服务质量评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.servicescore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.servicescore", "zh-HK", "服务质量评分_hk", "服务质量评分（0-100分）"),

            // entity.customersatisfactionsurveyheader.pricescore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.pricescore", "en-US", "价格竞争力评分_us", "价格竞争力评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.pricescore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.pricescore", "ja-JP", "价格竞争力评分_jp", "价格竞争力评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.pricescore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.pricescore", "zh-CN", "价格竞争力评分", "价格竞争力评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.pricescore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.pricescore", "zh-HK", "价格竞争力评分_hk", "价格竞争力评分（0-100分）"),

            // entity.customersatisfactionsurveyheader.technicalscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.technicalscore", "en-US", "技术支持评分_us", "技术支持评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.technicalscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.technicalscore", "ja-JP", "技术支持评分_jp", "技术支持评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.technicalscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.technicalscore", "zh-CN", "技术支持评分", "技术支持评分（0-100分）"),
            // entity.customersatisfactionsurveyheader.technicalscore
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.technicalscore", "zh-HK", "技术支持评分_hk", "技术支持评分（0-100分）"),

            // entity.customersatisfactionsurveyheader.customerpraise
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerpraise", "en-US", "客户主要表扬_us", "客户主要表扬"),
            // entity.customersatisfactionsurveyheader.customerpraise
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerpraise", "ja-JP", "客户主要表扬_jp", "客户主要表扬"),
            // entity.customersatisfactionsurveyheader.customerpraise
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerpraise", "zh-CN", "客户主要表扬", "客户主要表扬"),
            // entity.customersatisfactionsurveyheader.customerpraise
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerpraise", "zh-HK", "客户主要表扬_hk", "客户主要表扬"),

            // entity.customersatisfactionsurveyheader.customerfeedback
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerfeedback", "en-US", "客户意见_us", "客户主要意见/建议"),
            // entity.customersatisfactionsurveyheader.customerfeedback
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerfeedback", "ja-JP", "客户意见_jp", "客户主要意见/建议"),
            // entity.customersatisfactionsurveyheader.customerfeedback
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerfeedback", "zh-CN", "客户意见", "客户主要意见/建议"),
            // entity.customersatisfactionsurveyheader.customerfeedback
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.customerfeedback", "zh-HK", "客户意见_hk", "客户主要意见/建议"),

            // entity.customersatisfactionsurveyheader.improvementplan
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.improvementplan", "en-US", "改进计划_us", "改进计划/措施"),
            // entity.customersatisfactionsurveyheader.improvementplan
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.improvementplan", "ja-JP", "改进计划_jp", "改进计划/措施"),
            // entity.customersatisfactionsurveyheader.improvementplan
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.improvementplan", "zh-CN", "改进计划", "改进计划/措施"),
            // entity.customersatisfactionsurveyheader.improvementplan
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.improvementplan", "zh-HK", "改进计划_hk", "改进计划/措施"),

            // entity.customersatisfactionsurveyheader.relatedcustomercomplaintheaderid
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.relatedcustomercomplaintheaderid", "en-US", "关联客诉ID_us", "关联客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),
            // entity.customersatisfactionsurveyheader.relatedcustomercomplaintheaderid
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.relatedcustomercomplaintheaderid", "ja-JP", "关联客诉ID_jp", "关联客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),
            // entity.customersatisfactionsurveyheader.relatedcustomercomplaintheaderid
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.relatedcustomercomplaintheaderid", "zh-CN", "关联客诉ID", "关联客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),
            // entity.customersatisfactionsurveyheader.relatedcustomercomplaintheaderid
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.relatedcustomercomplaintheaderid", "zh-HK", "关联客诉ID_hk", "关联客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),

            // entity.customersatisfactionsurveyheader.attachments
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.attachments", "en-US", "附件JSON_us", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.customersatisfactionsurveyheader.attachments
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.attachments", "ja-JP", "附件JSON_jp", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.customersatisfactionsurveyheader.attachments
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.attachments", "zh-CN", "附件JSON", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.customersatisfactionsurveyheader.attachments
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.attachments", "zh-HK", "附件JSON_hk", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),

            // entity.customersatisfactionsurveyheader.surveystatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveystatus", "en-US", "调查状态_us", "调查状态（字典 logistics_quality_survey_status）"),
            // entity.customersatisfactionsurveyheader.surveystatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveystatus", "ja-JP", "调查状态_jp", "调查状态（字典 logistics_quality_survey_status）"),
            // entity.customersatisfactionsurveyheader.surveystatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveystatus", "zh-CN", "调查状态", "调查状态（字典 logistics_quality_survey_status）"),
            // entity.customersatisfactionsurveyheader.surveystatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.surveystatus", "zh-HK", "调查状态_hk", "调查状态（字典 logistics_quality_survey_status）"),

            // entity.customersatisfactionsurveyheader.sortorder
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.customersatisfactionsurveyheader.sortorder
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.customersatisfactionsurveyheader.sortorder
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.customersatisfactionsurveyheader.sortorder
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.customersatisfactionsurveyheader.followupstatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.followupstatus", "en-US", "跟进状态_us", "跟进状态（字典 logistics_quality_follow_up_status）"),
            // entity.customersatisfactionsurveyheader.followupstatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.followupstatus", "ja-JP", "跟进状态_jp", "跟进状态（字典 logistics_quality_follow_up_status）"),
            // entity.customersatisfactionsurveyheader.followupstatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.followupstatus", "zh-CN", "跟进状态", "跟进状态（字典 logistics_quality_follow_up_status）"),
            // entity.customersatisfactionsurveyheader.followupstatus
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.followupstatus", "zh-HK", "跟进状态_hk", "跟进状态（字典 logistics_quality_follow_up_status）"),

            // entity.customersatisfactionsurveyheader.lines
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.lines", "en-US", "调查项目明细列表_us", "调查项目明细列表（主子表关系）"),
            // entity.customersatisfactionsurveyheader.lines
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.lines", "ja-JP", "调查项目明细列表_jp", "调查项目明细列表（主子表关系）"),
            // entity.customersatisfactionsurveyheader.lines
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.lines", "zh-CN", "调查项目明细列表", "调查项目明细列表（主子表关系）"),
            // entity.customersatisfactionsurveyheader.lines
            new CultureLineSeedItem("entity.customersatisfactionsurveyheader.lines", "zh-HK", "调查项目明细列表_hk", "调查项目明细列表（主子表关系）"),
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
