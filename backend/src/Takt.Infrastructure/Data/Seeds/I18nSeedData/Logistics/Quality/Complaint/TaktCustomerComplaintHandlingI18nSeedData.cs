// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint
// 文件名称：TaktCustomerComplaintHandlingI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCustomerComplaintHandling 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCustomerComplaintHandling 实体国际化翻译种子（键前缀 entity.customercomplainthandling.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCustomerComplaintHandlingI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCustomerComplaintHandling 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 customercomplainthandling 实体翻译...", tenantCode);

        foreach (var item in GetCustomerComplaintHandlingTranslations())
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

        TaktLogger.Information("TaktCustomerComplaintHandling 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCustomerComplaintHandling 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.customercomplainthandling._self / entity.customercomplainthandling.{{field}}；ResourceGroup=Complaint；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCustomerComplaintHandlingTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.customercomplainthandling._self
            new CultureLineSeedItem("entity.customercomplainthandling._self", "en-US", "Customer Complaint Handling Information_us", "实体名称"),
            // entity.customercomplainthandling._self
            new CultureLineSeedItem("entity.customercomplainthandling._self", "ja-JP", "客诉处理记录信息_jp", "实体名称"),
            // entity.customercomplainthandling._self
            new CultureLineSeedItem("entity.customercomplainthandling._self", "zh-CN", "客诉处理记录信息", "实体名称"),
            // entity.customercomplainthandling._self
            new CultureLineSeedItem("entity.customercomplainthandling._self", "zh-HK", "客诉处理记录信息_hk", "实体名称"),

            // entity.customercomplainthandling.complainthandlingcode
            new CultureLineSeedItem("entity.customercomplainthandling.complainthandlingcode", "en-US", "客诉处理记录编码_us", "客诉处理记录编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 客诉处理记录编码规则生成并展示，非手输；单据类型菜单：客诉处理）"),
            // entity.customercomplainthandling.complainthandlingcode
            new CultureLineSeedItem("entity.customercomplainthandling.complainthandlingcode", "ja-JP", "客诉处理记录编码_jp", "客诉处理记录编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 客诉处理记录编码规则生成并展示，非手输；单据类型菜单：客诉处理）"),
            // entity.customercomplainthandling.complainthandlingcode
            new CultureLineSeedItem("entity.customercomplainthandling.complainthandlingcode", "zh-CN", "客诉处理记录编码", "客诉处理记录编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 客诉处理记录编码规则生成并展示，非手输；单据类型菜单：客诉处理）"),
            // entity.customercomplainthandling.complainthandlingcode
            new CultureLineSeedItem("entity.customercomplainthandling.complainthandlingcode", "zh-HK", "客诉处理记录编码_hk", "客诉处理记录编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 客诉处理记录编码规则生成并展示，非手输；单据类型菜单：客诉处理）"),

            // entity.customercomplainthandling.customercomplaintheaderid
            new CultureLineSeedItem("entity.customercomplainthandling.customercomplaintheaderid", "en-US", "客诉ID_us", "客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),
            // entity.customercomplainthandling.customercomplaintheaderid
            new CultureLineSeedItem("entity.customercomplainthandling.customercomplaintheaderid", "ja-JP", "客诉ID_jp", "客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),
            // entity.customercomplainthandling.customercomplaintheaderid
            new CultureLineSeedItem("entity.customercomplainthandling.customercomplaintheaderid", "zh-CN", "客诉ID", "客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),
            // entity.customercomplainthandling.customercomplaintheaderid
            new CultureLineSeedItem("entity.customercomplainthandling.customercomplaintheaderid", "zh-HK", "客诉ID_hk", "客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),

            // entity.customercomplainthandling.complaintcode
            new CultureLineSeedItem("entity.customercomplainthandling.complaintcode", "en-US", "客诉单号_us", "客诉单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customercomplainthandling.complaintcode
            new CultureLineSeedItem("entity.customercomplainthandling.complaintcode", "ja-JP", "客诉单号_jp", "客诉单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customercomplainthandling.complaintcode
            new CultureLineSeedItem("entity.customercomplainthandling.complaintcode", "zh-CN", "客诉单号", "客诉单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customercomplainthandling.complaintcode
            new CultureLineSeedItem("entity.customercomplainthandling.complaintcode", "zh-HK", "客诉单号_hk", "客诉单号（冗余：按对应 Id 取主数据名称联动）"),

            // entity.customercomplainthandling.complaintitemid
            new CultureLineSeedItem("entity.customercomplainthandling.complaintitemid", "en-US", "客诉明细ID_us", "客诉明细 ID（选项 TaktCustomerComplaintLines/options；DictValue=Id）"),
            // entity.customercomplainthandling.complaintitemid
            new CultureLineSeedItem("entity.customercomplainthandling.complaintitemid", "ja-JP", "客诉明细ID_jp", "客诉明细 ID（选项 TaktCustomerComplaintLines/options；DictValue=Id）"),
            // entity.customercomplainthandling.complaintitemid
            new CultureLineSeedItem("entity.customercomplainthandling.complaintitemid", "zh-CN", "客诉明细ID", "客诉明细 ID（选项 TaktCustomerComplaintLines/options；DictValue=Id）"),
            // entity.customercomplainthandling.complaintitemid
            new CultureLineSeedItem("entity.customercomplainthandling.complaintitemid", "zh-HK", "客诉明细ID_hk", "客诉明细 ID（选项 TaktCustomerComplaintLines/options；DictValue=Id）"),

            // entity.customercomplainthandling.handlingstage
            new CultureLineSeedItem("entity.customercomplainthandling.handlingstage", "en-US", "处理阶段_us", "处理阶段（字典 logistics_quality_complaint_handling_stage）"),
            // entity.customercomplainthandling.handlingstage
            new CultureLineSeedItem("entity.customercomplainthandling.handlingstage", "ja-JP", "处理阶段_jp", "处理阶段（字典 logistics_quality_complaint_handling_stage）"),
            // entity.customercomplainthandling.handlingstage
            new CultureLineSeedItem("entity.customercomplainthandling.handlingstage", "zh-CN", "处理阶段", "处理阶段（字典 logistics_quality_complaint_handling_stage）"),
            // entity.customercomplainthandling.handlingstage
            new CultureLineSeedItem("entity.customercomplainthandling.handlingstage", "zh-HK", "处理阶段_hk", "处理阶段（字典 logistics_quality_complaint_handling_stage）"),

            // entity.customercomplainthandling.handlingmethod
            new CultureLineSeedItem("entity.customercomplainthandling.handlingmethod", "en-US", "处理方式_us", "处理方式（字典 logistics_quality_complaint_handling_method）"),
            // entity.customercomplainthandling.handlingmethod
            new CultureLineSeedItem("entity.customercomplainthandling.handlingmethod", "ja-JP", "处理方式_jp", "处理方式（字典 logistics_quality_complaint_handling_method）"),
            // entity.customercomplainthandling.handlingmethod
            new CultureLineSeedItem("entity.customercomplainthandling.handlingmethod", "zh-CN", "处理方式", "处理方式（字典 logistics_quality_complaint_handling_method）"),
            // entity.customercomplainthandling.handlingmethod
            new CultureLineSeedItem("entity.customercomplainthandling.handlingmethod", "zh-HK", "处理方式_hk", "处理方式（字典 logistics_quality_complaint_handling_method）"),

            // entity.customercomplainthandling.handlingdescription
            new CultureLineSeedItem("entity.customercomplainthandling.handlingdescription", "en-US", "处理说明_us", "处理说明"),
            // entity.customercomplainthandling.handlingdescription
            new CultureLineSeedItem("entity.customercomplainthandling.handlingdescription", "ja-JP", "处理说明_jp", "处理说明"),
            // entity.customercomplainthandling.handlingdescription
            new CultureLineSeedItem("entity.customercomplainthandling.handlingdescription", "zh-CN", "处理说明", "处理说明"),
            // entity.customercomplainthandling.handlingdescription
            new CultureLineSeedItem("entity.customercomplainthandling.handlingdescription", "zh-HK", "处理说明_hk", "处理说明"),

            // entity.customercomplainthandling.causeanalysis
            new CultureLineSeedItem("entity.customercomplainthandling.causeanalysis", "en-US", "原因分析_us", "原因分析"),
            // entity.customercomplainthandling.causeanalysis
            new CultureLineSeedItem("entity.customercomplainthandling.causeanalysis", "ja-JP", "原因分析_jp", "原因分析"),
            // entity.customercomplainthandling.causeanalysis
            new CultureLineSeedItem("entity.customercomplainthandling.causeanalysis", "zh-CN", "原因分析", "原因分析"),
            // entity.customercomplainthandling.causeanalysis
            new CultureLineSeedItem("entity.customercomplainthandling.causeanalysis", "zh-HK", "原因分析_hk", "原因分析"),

            // entity.customercomplainthandling.correctiveaction
            new CultureLineSeedItem("entity.customercomplainthandling.correctiveaction", "en-US", "纠正措施_us", "改善对策/纠正措施"),
            // entity.customercomplainthandling.correctiveaction
            new CultureLineSeedItem("entity.customercomplainthandling.correctiveaction", "ja-JP", "纠正措施_jp", "改善对策/纠正措施"),
            // entity.customercomplainthandling.correctiveaction
            new CultureLineSeedItem("entity.customercomplainthandling.correctiveaction", "zh-CN", "纠正措施", "改善对策/纠正措施"),
            // entity.customercomplainthandling.correctiveaction
            new CultureLineSeedItem("entity.customercomplainthandling.correctiveaction", "zh-HK", "纠正措施_hk", "改善对策/纠正措施"),

            // entity.customercomplainthandling.preventiveaction
            new CultureLineSeedItem("entity.customercomplainthandling.preventiveaction", "en-US", "预防措施_us", "预防措施"),
            // entity.customercomplainthandling.preventiveaction
            new CultureLineSeedItem("entity.customercomplainthandling.preventiveaction", "ja-JP", "预防措施_jp", "预防措施"),
            // entity.customercomplainthandling.preventiveaction
            new CultureLineSeedItem("entity.customercomplainthandling.preventiveaction", "zh-CN", "预防措施", "预防措施"),
            // entity.customercomplainthandling.preventiveaction
            new CultureLineSeedItem("entity.customercomplainthandling.preventiveaction", "zh-HK", "预防措施_hk", "预防措施"),

            // entity.customercomplainthandling.responsibledeptid
            new CultureLineSeedItem("entity.customercomplainthandling.responsibledeptid", "en-US", "责任部门ID_us", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.customercomplainthandling.responsibledeptid
            new CultureLineSeedItem("entity.customercomplainthandling.responsibledeptid", "ja-JP", "责任部门ID_jp", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.customercomplainthandling.responsibledeptid
            new CultureLineSeedItem("entity.customercomplainthandling.responsibledeptid", "zh-CN", "责任部门ID", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.customercomplainthandling.responsibledeptid
            new CultureLineSeedItem("entity.customercomplainthandling.responsibledeptid", "zh-HK", "责任部门ID_hk", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.customercomplainthandling.responsibledeptname
            new CultureLineSeedItem("entity.customercomplainthandling.responsibledeptname", "en-US", "责任部门名称_us", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.customercomplainthandling.responsibledeptname
            new CultureLineSeedItem("entity.customercomplainthandling.responsibledeptname", "ja-JP", "责任部门名称_jp", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.customercomplainthandling.responsibledeptname
            new CultureLineSeedItem("entity.customercomplainthandling.responsibledeptname", "zh-CN", "责任部门名称", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.customercomplainthandling.responsibledeptname
            new CultureLineSeedItem("entity.customercomplainthandling.responsibledeptname", "zh-HK", "责任部门名称_hk", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),

            // entity.customercomplainthandling.responsiblegroupcode
            new CultureLineSeedItem("entity.customercomplainthandling.responsiblegroupcode", "en-US", "责任组编码_us", "责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）"),
            // entity.customercomplainthandling.responsiblegroupcode
            new CultureLineSeedItem("entity.customercomplainthandling.responsiblegroupcode", "ja-JP", "责任组编码_jp", "责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）"),
            // entity.customercomplainthandling.responsiblegroupcode
            new CultureLineSeedItem("entity.customercomplainthandling.responsiblegroupcode", "zh-CN", "责任组编码", "责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）"),
            // entity.customercomplainthandling.responsiblegroupcode
            new CultureLineSeedItem("entity.customercomplainthandling.responsiblegroupcode", "zh-HK", "责任组编码_hk", "责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）"),

            // entity.customercomplainthandling.responsiblegroupname
            new CultureLineSeedItem("entity.customercomplainthandling.responsiblegroupname", "en-US", "责任组名称_us", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplainthandling.responsiblegroupname
            new CultureLineSeedItem("entity.customercomplainthandling.responsiblegroupname", "ja-JP", "责任组名称_jp", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplainthandling.responsiblegroupname
            new CultureLineSeedItem("entity.customercomplainthandling.responsiblegroupname", "zh-CN", "责任组名称", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplainthandling.responsiblegroupname
            new CultureLineSeedItem("entity.customercomplainthandling.responsiblegroupname", "zh-HK", "责任组名称_hk", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),

            // entity.customercomplainthandling.handlergroupcode
            new CultureLineSeedItem("entity.customercomplainthandling.handlergroupcode", "en-US", "处理组编码_us", "处理组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=2；DictValue=ComplaintGroupCode）"),
            // entity.customercomplainthandling.handlergroupcode
            new CultureLineSeedItem("entity.customercomplainthandling.handlergroupcode", "ja-JP", "处理组编码_jp", "处理组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=2；DictValue=ComplaintGroupCode）"),
            // entity.customercomplainthandling.handlergroupcode
            new CultureLineSeedItem("entity.customercomplainthandling.handlergroupcode", "zh-CN", "处理组编码", "处理组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=2；DictValue=ComplaintGroupCode）"),
            // entity.customercomplainthandling.handlergroupcode
            new CultureLineSeedItem("entity.customercomplainthandling.handlergroupcode", "zh-HK", "处理组编码_hk", "处理组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=2；DictValue=ComplaintGroupCode）"),

            // entity.customercomplainthandling.handlergroupname
            new CultureLineSeedItem("entity.customercomplainthandling.handlergroupname", "en-US", "处理组名称_us", "处理组名称（冗余：按 HandlerGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplainthandling.handlergroupname
            new CultureLineSeedItem("entity.customercomplainthandling.handlergroupname", "ja-JP", "处理组名称_jp", "处理组名称（冗余：按 HandlerGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplainthandling.handlergroupname
            new CultureLineSeedItem("entity.customercomplainthandling.handlergroupname", "zh-CN", "处理组名称", "处理组名称（冗余：按 HandlerGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplainthandling.handlergroupname
            new CultureLineSeedItem("entity.customercomplainthandling.handlergroupname", "zh-HK", "处理组名称_hk", "处理组名称（冗余：按 HandlerGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),

            // entity.customercomplainthandling.handlingat
            new CultureLineSeedItem("entity.customercomplainthandling.handlingat", "en-US", "处理时间_us", "处理时间"),
            // entity.customercomplainthandling.handlingat
            new CultureLineSeedItem("entity.customercomplainthandling.handlingat", "ja-JP", "处理时间_jp", "处理时间"),
            // entity.customercomplainthandling.handlingat
            new CultureLineSeedItem("entity.customercomplainthandling.handlingat", "zh-CN", "处理时间", "处理时间"),
            // entity.customercomplainthandling.handlingat
            new CultureLineSeedItem("entity.customercomplainthandling.handlingat", "zh-HK", "处理时间_hk", "处理时间"),

            // entity.customercomplainthandling.plannedcompletiondate
            new CultureLineSeedItem("entity.customercomplainthandling.plannedcompletiondate", "en-US", "计划完成日期_us", "计划完成日期"),
            // entity.customercomplainthandling.plannedcompletiondate
            new CultureLineSeedItem("entity.customercomplainthandling.plannedcompletiondate", "ja-JP", "计划完成日期_jp", "计划完成日期"),
            // entity.customercomplainthandling.plannedcompletiondate
            new CultureLineSeedItem("entity.customercomplainthandling.plannedcompletiondate", "zh-CN", "计划完成日期", "计划完成日期"),
            // entity.customercomplainthandling.plannedcompletiondate
            new CultureLineSeedItem("entity.customercomplainthandling.plannedcompletiondate", "zh-HK", "计划完成日期_hk", "计划完成日期"),

            // entity.customercomplainthandling.actualcompletiondate
            new CultureLineSeedItem("entity.customercomplainthandling.actualcompletiondate", "en-US", "实际完成日期_us", "实际完成日期"),
            // entity.customercomplainthandling.actualcompletiondate
            new CultureLineSeedItem("entity.customercomplainthandling.actualcompletiondate", "ja-JP", "实际完成日期_jp", "实际完成日期"),
            // entity.customercomplainthandling.actualcompletiondate
            new CultureLineSeedItem("entity.customercomplainthandling.actualcompletiondate", "zh-CN", "实际完成日期", "实际完成日期"),
            // entity.customercomplainthandling.actualcompletiondate
            new CultureLineSeedItem("entity.customercomplainthandling.actualcompletiondate", "zh-HK", "实际完成日期_hk", "实际完成日期"),

            // entity.customercomplainthandling.handlingcost
            new CultureLineSeedItem("entity.customercomplainthandling.handlingcost", "en-US", "处理成本_us", "处理成本/损失金额"),
            // entity.customercomplainthandling.handlingcost
            new CultureLineSeedItem("entity.customercomplainthandling.handlingcost", "ja-JP", "处理成本_jp", "处理成本/损失金额"),
            // entity.customercomplainthandling.handlingcost
            new CultureLineSeedItem("entity.customercomplainthandling.handlingcost", "zh-CN", "处理成本", "处理成本/损失金额"),
            // entity.customercomplainthandling.handlingcost
            new CultureLineSeedItem("entity.customercomplainthandling.handlingcost", "zh-HK", "处理成本_hk", "处理成本/损失金额"),

            // entity.customercomplainthandling.customerfeedback
            new CultureLineSeedItem("entity.customercomplainthandling.customerfeedback", "en-US", "客户反馈_us", "客户反馈"),
            // entity.customercomplainthandling.customerfeedback
            new CultureLineSeedItem("entity.customercomplainthandling.customerfeedback", "ja-JP", "客户反馈_jp", "客户反馈"),
            // entity.customercomplainthandling.customerfeedback
            new CultureLineSeedItem("entity.customercomplainthandling.customerfeedback", "zh-CN", "客户反馈", "客户反馈"),
            // entity.customercomplainthandling.customerfeedback
            new CultureLineSeedItem("entity.customercomplainthandling.customerfeedback", "zh-HK", "客户反馈_hk", "客户反馈"),

            // entity.customercomplainthandling.customersatisfaction
            new CultureLineSeedItem("entity.customercomplainthandling.customersatisfaction", "en-US", "客户满意度_us", "客户满意度（字典 logistics_quality_customer_satisfaction）"),
            // entity.customercomplainthandling.customersatisfaction
            new CultureLineSeedItem("entity.customercomplainthandling.customersatisfaction", "ja-JP", "客户满意度_jp", "客户满意度（字典 logistics_quality_customer_satisfaction）"),
            // entity.customercomplainthandling.customersatisfaction
            new CultureLineSeedItem("entity.customercomplainthandling.customersatisfaction", "zh-CN", "客户满意度", "客户满意度（字典 logistics_quality_customer_satisfaction）"),
            // entity.customercomplainthandling.customersatisfaction
            new CultureLineSeedItem("entity.customercomplainthandling.customersatisfaction", "zh-HK", "客户满意度_hk", "客户满意度（字典 logistics_quality_customer_satisfaction）"),

            // entity.customercomplainthandling.filename
            new CultureLineSeedItem("entity.customercomplainthandling.filename", "en-US", "文件名称_us", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.customercomplainthandling.filename
            new CultureLineSeedItem("entity.customercomplainthandling.filename", "ja-JP", "文件名称_jp", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.customercomplainthandling.filename
            new CultureLineSeedItem("entity.customercomplainthandling.filename", "zh-CN", "文件名称", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.customercomplainthandling.filename
            new CultureLineSeedItem("entity.customercomplainthandling.filename", "zh-HK", "文件名称_hk", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),

            // entity.customercomplainthandling.accessurl
            new CultureLineSeedItem("entity.customercomplainthandling.accessurl", "en-US", "访问地址_us", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.customercomplainthandling.accessurl
            new CultureLineSeedItem("entity.customercomplainthandling.accessurl", "ja-JP", "访问地址_jp", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.customercomplainthandling.accessurl
            new CultureLineSeedItem("entity.customercomplainthandling.accessurl", "zh-CN", "访问地址", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.customercomplainthandling.accessurl
            new CultureLineSeedItem("entity.customercomplainthandling.accessurl", "zh-HK", "访问地址_hk", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),

            // entity.customercomplainthandling.handlingstatus
            new CultureLineSeedItem("entity.customercomplainthandling.handlingstatus", "en-US", "处理状态_us", "处理状态（字典 logistics_quality_complaint_handling_status）"),
            // entity.customercomplainthandling.handlingstatus
            new CultureLineSeedItem("entity.customercomplainthandling.handlingstatus", "ja-JP", "处理状态_jp", "处理状态（字典 logistics_quality_complaint_handling_status）"),
            // entity.customercomplainthandling.handlingstatus
            new CultureLineSeedItem("entity.customercomplainthandling.handlingstatus", "zh-CN", "处理状态", "处理状态（字典 logistics_quality_complaint_handling_status）"),
            // entity.customercomplainthandling.handlingstatus
            new CultureLineSeedItem("entity.customercomplainthandling.handlingstatus", "zh-HK", "处理状态_hk", "处理状态（字典 logistics_quality_complaint_handling_status）"),

            // entity.customercomplainthandling.complaint
            new CultureLineSeedItem("entity.customercomplainthandling.complaint", "en-US", "客诉主表_us", "客诉主表"),
            // entity.customercomplainthandling.complaint
            new CultureLineSeedItem("entity.customercomplainthandling.complaint", "ja-JP", "客诉主表_jp", "客诉主表"),
            // entity.customercomplainthandling.complaint
            new CultureLineSeedItem("entity.customercomplainthandling.complaint", "zh-CN", "客诉主表", "客诉主表"),
            // entity.customercomplainthandling.complaint
            new CultureLineSeedItem("entity.customercomplainthandling.complaint", "zh-HK", "客诉主表_hk", "客诉主表"),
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
