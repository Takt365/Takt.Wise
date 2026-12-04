// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktApsScheduleHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps;

/// <summary>
/// TaktApsScheduleHeader 实体国际化翻译种子（键前缀 entity.apsscheduleheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktApsScheduleHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktApsScheduleHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 apsscheduleheader 实体翻译...", tenantCode);

        foreach (var item in GetApsScheduleHeaderTranslations())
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

        TaktLogger.Information("TaktApsScheduleHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktApsScheduleHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.apsscheduleheader._self / entity.apsscheduleheader.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetApsScheduleHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.apsscheduleheader._self
            new CultureLineSeedItem("entity.apsscheduleheader._self", "en-US", "Aps Schedule Header Information_us", "实体名称"),
            // entity.apsscheduleheader._self
            new CultureLineSeedItem("entity.apsscheduleheader._self", "ja-JP", "APS排程主表信息_jp", "实体名称"),
            // entity.apsscheduleheader._self
            new CultureLineSeedItem("entity.apsscheduleheader._self", "zh-CN", "APS排程主表信息", "实体名称"),
            // entity.apsscheduleheader._self
            new CultureLineSeedItem("entity.apsscheduleheader._self", "zh-HK", "APS排程主表信息_hk", "实体名称"),

            // entity.apsscheduleheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.apsscheduleheader.materialrequirementsplanningheaderid", "en-US", "来源MRP头表ID_us", "来源 MRP 头表 ID（Planning 层上游，关联 TaktMaterialRequirementsPlanningHeader.Id）"),
            // entity.apsscheduleheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.apsscheduleheader.materialrequirementsplanningheaderid", "ja-JP", "来源MRP头表ID_jp", "来源 MRP 头表 ID（Planning 层上游，关联 TaktMaterialRequirementsPlanningHeader.Id）"),
            // entity.apsscheduleheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.apsscheduleheader.materialrequirementsplanningheaderid", "zh-CN", "来源MRP头表ID", "来源 MRP 头表 ID（Planning 层上游，关联 TaktMaterialRequirementsPlanningHeader.Id）"),
            // entity.apsscheduleheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.apsscheduleheader.materialrequirementsplanningheaderid", "zh-HK", "来源MRP头表ID_hk", "来源 MRP 头表 ID（Planning 层上游，关联 TaktMaterialRequirementsPlanningHeader.Id）"),

            // entity.apsscheduleheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.apsscheduleheader.materialrequirementsplanningcode", "en-US", "来源MRP编码_us", "来源 MRP 编码（冗余）"),
            // entity.apsscheduleheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.apsscheduleheader.materialrequirementsplanningcode", "ja-JP", "来源MRP编码_jp", "来源 MRP 编码（冗余）"),
            // entity.apsscheduleheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.apsscheduleheader.materialrequirementsplanningcode", "zh-CN", "来源MRP编码", "来源 MRP 编码（冗余）"),
            // entity.apsscheduleheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.apsscheduleheader.materialrequirementsplanningcode", "zh-HK", "来源MRP编码_hk", "来源 MRP 编码（冗余）"),

            // entity.apsscheduleheader.schedulecode
            new CultureLineSeedItem("entity.apsscheduleheader.schedulecode", "en-US", "排程编码_us", "排程编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 排程编码规则生成并展示，非手输；单据类型菜单：高级排程）"),
            // entity.apsscheduleheader.schedulecode
            new CultureLineSeedItem("entity.apsscheduleheader.schedulecode", "ja-JP", "排程编码_jp", "排程编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 排程编码规则生成并展示，非手输；单据类型菜单：高级排程）"),
            // entity.apsscheduleheader.schedulecode
            new CultureLineSeedItem("entity.apsscheduleheader.schedulecode", "zh-CN", "排程编码", "排程编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 排程编码规则生成并展示，非手输；单据类型菜单：高级排程）"),
            // entity.apsscheduleheader.schedulecode
            new CultureLineSeedItem("entity.apsscheduleheader.schedulecode", "zh-HK", "排程编码_hk", "排程编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 排程编码规则生成并展示，非手输；单据类型菜单：高级排程）"),

            // entity.apsscheduleheader.schedulename
            new CultureLineSeedItem("entity.apsscheduleheader.schedulename", "en-US", "排程名称_us", "排程名称"),
            // entity.apsscheduleheader.schedulename
            new CultureLineSeedItem("entity.apsscheduleheader.schedulename", "ja-JP", "排程名称_jp", "排程名称"),
            // entity.apsscheduleheader.schedulename
            new CultureLineSeedItem("entity.apsscheduleheader.schedulename", "zh-CN", "排程名称", "排程名称"),
            // entity.apsscheduleheader.schedulename
            new CultureLineSeedItem("entity.apsscheduleheader.schedulename", "zh-HK", "排程名称_hk", "排程名称"),

            // entity.apsscheduleheader.scheduletype
            new CultureLineSeedItem("entity.apsscheduleheader.scheduletype", "en-US", "排程类型_us", "排程类型（0=主生产计划，1=车间作业计划，2=紧急插单，3=计划调整）"),
            // entity.apsscheduleheader.scheduletype
            new CultureLineSeedItem("entity.apsscheduleheader.scheduletype", "ja-JP", "排程类型_jp", "排程类型（0=主生产计划，1=车间作业计划，2=紧急插单，3=计划调整）"),
            // entity.apsscheduleheader.scheduletype
            new CultureLineSeedItem("entity.apsscheduleheader.scheduletype", "zh-CN", "排程类型", "排程类型（0=主生产计划，1=车间作业计划，2=紧急插单，3=计划调整）"),
            // entity.apsscheduleheader.scheduletype
            new CultureLineSeedItem("entity.apsscheduleheader.scheduletype", "zh-HK", "排程类型_hk", "排程类型（0=主生产计划，1=车间作业计划，2=紧急插单，3=计划调整）"),

            // entity.apsscheduleheader.plandate
            new CultureLineSeedItem("entity.apsscheduleheader.plandate", "en-US", "计划日期_us", "计划日期"),
            // entity.apsscheduleheader.plandate
            new CultureLineSeedItem("entity.apsscheduleheader.plandate", "ja-JP", "计划日期_jp", "计划日期"),
            // entity.apsscheduleheader.plandate
            new CultureLineSeedItem("entity.apsscheduleheader.plandate", "zh-CN", "计划日期", "计划日期"),
            // entity.apsscheduleheader.plandate
            new CultureLineSeedItem("entity.apsscheduleheader.plandate", "zh-HK", "计划日期_hk", "计划日期"),

            // entity.apsscheduleheader.planstarttime
            new CultureLineSeedItem("entity.apsscheduleheader.planstarttime", "en-US", "计划开始时间_us", "计划开始时间"),
            // entity.apsscheduleheader.planstarttime
            new CultureLineSeedItem("entity.apsscheduleheader.planstarttime", "ja-JP", "计划开始时间_jp", "计划开始时间"),
            // entity.apsscheduleheader.planstarttime
            new CultureLineSeedItem("entity.apsscheduleheader.planstarttime", "zh-CN", "计划开始时间", "计划开始时间"),
            // entity.apsscheduleheader.planstarttime
            new CultureLineSeedItem("entity.apsscheduleheader.planstarttime", "zh-HK", "计划开始时间_hk", "计划开始时间"),

            // entity.apsscheduleheader.planendtime
            new CultureLineSeedItem("entity.apsscheduleheader.planendtime", "en-US", "计划结束时间_us", "计划结束时间"),
            // entity.apsscheduleheader.planendtime
            new CultureLineSeedItem("entity.apsscheduleheader.planendtime", "ja-JP", "计划结束时间_jp", "计划结束时间"),
            // entity.apsscheduleheader.planendtime
            new CultureLineSeedItem("entity.apsscheduleheader.planendtime", "zh-CN", "计划结束时间", "计划结束时间"),
            // entity.apsscheduleheader.planendtime
            new CultureLineSeedItem("entity.apsscheduleheader.planendtime", "zh-HK", "计划结束时间_hk", "计划结束时间"),

            // entity.apsscheduleheader.plancycle
            new CultureLineSeedItem("entity.apsscheduleheader.plancycle", "en-US", "计划周期_us", "计划周期（0=日计划，1=周计划，2=月计划）"),
            // entity.apsscheduleheader.plancycle
            new CultureLineSeedItem("entity.apsscheduleheader.plancycle", "ja-JP", "计划周期_jp", "计划周期（0=日计划，1=周计划，2=月计划）"),
            // entity.apsscheduleheader.plancycle
            new CultureLineSeedItem("entity.apsscheduleheader.plancycle", "zh-CN", "计划周期", "计划周期（0=日计划，1=周计划，2=月计划）"),
            // entity.apsscheduleheader.plancycle
            new CultureLineSeedItem("entity.apsscheduleheader.plancycle", "zh-HK", "计划周期_hk", "计划周期（0=日计划，1=周计划，2=月计划）"),

            // entity.apsscheduleheader.workshopcode
            new CultureLineSeedItem("entity.apsscheduleheader.workshopcode", "en-US", "车间编码_us", "车间编码"),
            // entity.apsscheduleheader.workshopcode
            new CultureLineSeedItem("entity.apsscheduleheader.workshopcode", "ja-JP", "车间编码_jp", "车间编码"),
            // entity.apsscheduleheader.workshopcode
            new CultureLineSeedItem("entity.apsscheduleheader.workshopcode", "zh-CN", "车间编码", "车间编码"),
            // entity.apsscheduleheader.workshopcode
            new CultureLineSeedItem("entity.apsscheduleheader.workshopcode", "zh-HK", "车间编码_hk", "车间编码"),

            // entity.apsscheduleheader.workshopname
            new CultureLineSeedItem("entity.apsscheduleheader.workshopname", "en-US", "车间名称_us", "车间名称"),
            // entity.apsscheduleheader.workshopname
            new CultureLineSeedItem("entity.apsscheduleheader.workshopname", "ja-JP", "车间名称_jp", "车间名称"),
            // entity.apsscheduleheader.workshopname
            new CultureLineSeedItem("entity.apsscheduleheader.workshopname", "zh-CN", "车间名称", "车间名称"),
            // entity.apsscheduleheader.workshopname
            new CultureLineSeedItem("entity.apsscheduleheader.workshopname", "zh-HK", "车间名称_hk", "车间名称"),

            // entity.apsscheduleheader.productionlinecode
            new CultureLineSeedItem("entity.apsscheduleheader.productionlinecode", "en-US", "生产线编码_us", "生产班组编码"),
            // entity.apsscheduleheader.productionlinecode
            new CultureLineSeedItem("entity.apsscheduleheader.productionlinecode", "ja-JP", "生产线编码_jp", "生产班组编码"),
            // entity.apsscheduleheader.productionlinecode
            new CultureLineSeedItem("entity.apsscheduleheader.productionlinecode", "zh-CN", "生产线编码", "生产班组编码"),
            // entity.apsscheduleheader.productionlinecode
            new CultureLineSeedItem("entity.apsscheduleheader.productionlinecode", "zh-HK", "生产线编码_hk", "生产班组编码"),

            // entity.apsscheduleheader.productionlinename
            new CultureLineSeedItem("entity.apsscheduleheader.productionlinename", "en-US", "生产班组名称_us", "生产班组名称"),
            // entity.apsscheduleheader.productionlinename
            new CultureLineSeedItem("entity.apsscheduleheader.productionlinename", "ja-JP", "生产班组名称_jp", "生产班组名称"),
            // entity.apsscheduleheader.productionlinename
            new CultureLineSeedItem("entity.apsscheduleheader.productionlinename", "zh-CN", "生产班组名称", "生产班组名称"),
            // entity.apsscheduleheader.productionlinename
            new CultureLineSeedItem("entity.apsscheduleheader.productionlinename", "zh-HK", "生产班组名称_hk", "生产班组名称"),

            // entity.apsscheduleheader.schedulestrategy
            new CultureLineSeedItem("entity.apsscheduleheader.schedulestrategy", "en-US", "排程策略_us", "排程策略（0=按订单排程，1=按库存排程，2=混合排程）"),
            // entity.apsscheduleheader.schedulestrategy
            new CultureLineSeedItem("entity.apsscheduleheader.schedulestrategy", "ja-JP", "排程策略_jp", "排程策略（0=按订单排程，1=按库存排程，2=混合排程）"),
            // entity.apsscheduleheader.schedulestrategy
            new CultureLineSeedItem("entity.apsscheduleheader.schedulestrategy", "zh-CN", "排程策略", "排程策略（0=按订单排程，1=按库存排程，2=混合排程）"),
            // entity.apsscheduleheader.schedulestrategy
            new CultureLineSeedItem("entity.apsscheduleheader.schedulestrategy", "zh-HK", "排程策略_hk", "排程策略（0=按订单排程，1=按库存排程，2=混合排程）"),

            // entity.apsscheduleheader.schedulealgorithm
            new CultureLineSeedItem("entity.apsscheduleheader.schedulealgorithm", "en-US", "排程算法_us", "排程算法（0=正向排程，1=逆向排程，2=双向排程）"),
            // entity.apsscheduleheader.schedulealgorithm
            new CultureLineSeedItem("entity.apsscheduleheader.schedulealgorithm", "ja-JP", "排程算法_jp", "排程算法（0=正向排程，1=逆向排程，2=双向排程）"),
            // entity.apsscheduleheader.schedulealgorithm
            new CultureLineSeedItem("entity.apsscheduleheader.schedulealgorithm", "zh-CN", "排程算法", "排程算法（0=正向排程，1=逆向排程，2=双向排程）"),
            // entity.apsscheduleheader.schedulealgorithm
            new CultureLineSeedItem("entity.apsscheduleheader.schedulealgorithm", "zh-HK", "排程算法_hk", "排程算法（0=正向排程，1=逆向排程，2=双向排程）"),

            // entity.apsscheduleheader.optimizationobjective
            new CultureLineSeedItem("entity.apsscheduleheader.optimizationobjective", "en-US", "优化目标_us", "优化目标（0=交期优先，1=产能优先，2=成本优先，3=均衡生产）"),
            // entity.apsscheduleheader.optimizationobjective
            new CultureLineSeedItem("entity.apsscheduleheader.optimizationobjective", "ja-JP", "优化目标_jp", "优化目标（0=交期优先，1=产能优先，2=成本优先，3=均衡生产）"),
            // entity.apsscheduleheader.optimizationobjective
            new CultureLineSeedItem("entity.apsscheduleheader.optimizationobjective", "zh-CN", "优化目标", "优化目标（0=交期优先，1=产能优先，2=成本优先，3=均衡生产）"),
            // entity.apsscheduleheader.optimizationobjective
            new CultureLineSeedItem("entity.apsscheduleheader.optimizationobjective", "zh-HK", "优化目标_hk", "优化目标（0=交期优先，1=产能优先，2=成本优先，3=均衡生产）"),

            // entity.apsscheduleheader.scheduleversionno
            new CultureLineSeedItem("entity.apsscheduleheader.scheduleversionno", "en-US", "排程版本号_us", "排程版本号（从 1 起；数量、时间、优先级、插单、移除须审批，通过后加 1）"),
            // entity.apsscheduleheader.scheduleversionno
            new CultureLineSeedItem("entity.apsscheduleheader.scheduleversionno", "ja-JP", "排程版本号_jp", "排程版本号（从 1 起；数量、时间、优先级、插单、移除须审批，通过后加 1）"),
            // entity.apsscheduleheader.scheduleversionno
            new CultureLineSeedItem("entity.apsscheduleheader.scheduleversionno", "zh-CN", "排程版本号", "排程版本号（从 1 起；数量、时间、优先级、插单、移除须审批，通过后加 1）"),
            // entity.apsscheduleheader.scheduleversionno
            new CultureLineSeedItem("entity.apsscheduleheader.scheduleversionno", "zh-HK", "排程版本号_hk", "排程版本号（从 1 起；数量、时间、优先级、插单、移除须审批，通过后加 1）"),

            // entity.apsscheduleheader.schedulestatus
            new CultureLineSeedItem("entity.apsscheduleheader.schedulestatus", "en-US", "排程状态_us", "排程状态（0=草稿，1=计算中，2=已计算，3=已发布，4=执行中，5=已完成，6=已取消）"),
            // entity.apsscheduleheader.schedulestatus
            new CultureLineSeedItem("entity.apsscheduleheader.schedulestatus", "ja-JP", "排程状态_jp", "排程状态（0=草稿，1=计算中，2=已计算，3=已发布，4=执行中，5=已完成，6=已取消）"),
            // entity.apsscheduleheader.schedulestatus
            new CultureLineSeedItem("entity.apsscheduleheader.schedulestatus", "zh-CN", "排程状态", "排程状态（0=草稿，1=计算中，2=已计算，3=已发布，4=执行中，5=已完成，6=已取消）"),
            // entity.apsscheduleheader.schedulestatus
            new CultureLineSeedItem("entity.apsscheduleheader.schedulestatus", "zh-HK", "排程状态_hk", "排程状态（0=草稿，1=计算中，2=已计算，3=已发布，4=执行中，5=已完成，6=已取消）"),

            // entity.apsscheduleheader.plannergroupcode
            new CultureLineSeedItem("entity.apsscheduleheader.plannergroupcode", "en-US", "计划组编码_us", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.apsscheduleheader.plannergroupcode
            new CultureLineSeedItem("entity.apsscheduleheader.plannergroupcode", "ja-JP", "计划组编码_jp", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.apsscheduleheader.plannergroupcode
            new CultureLineSeedItem("entity.apsscheduleheader.plannergroupcode", "zh-CN", "计划组编码", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.apsscheduleheader.plannergroupcode
            new CultureLineSeedItem("entity.apsscheduleheader.plannergroupcode", "zh-HK", "计划组编码_hk", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),

            // entity.apsscheduleheader.plannergroupname
            new CultureLineSeedItem("entity.apsscheduleheader.plannergroupname", "en-US", "计划组名称_us", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.apsscheduleheader.plannergroupname
            new CultureLineSeedItem("entity.apsscheduleheader.plannergroupname", "ja-JP", "计划组名称_jp", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.apsscheduleheader.plannergroupname
            new CultureLineSeedItem("entity.apsscheduleheader.plannergroupname", "zh-CN", "计划组名称", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.apsscheduleheader.plannergroupname
            new CultureLineSeedItem("entity.apsscheduleheader.plannergroupname", "zh-HK", "计划组名称_hk", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),

            // entity.apsscheduleheader.publishtime
            new CultureLineSeedItem("entity.apsscheduleheader.publishtime", "en-US", "发布时间_us", "发布时间"),
            // entity.apsscheduleheader.publishtime
            new CultureLineSeedItem("entity.apsscheduleheader.publishtime", "ja-JP", "发布时间_jp", "发布时间"),
            // entity.apsscheduleheader.publishtime
            new CultureLineSeedItem("entity.apsscheduleheader.publishtime", "zh-CN", "发布时间", "发布时间"),
            // entity.apsscheduleheader.publishtime
            new CultureLineSeedItem("entity.apsscheduleheader.publishtime", "zh-HK", "发布时间_hk", "发布时间"),

            // entity.apsscheduleheader.publishuserid
            new CultureLineSeedItem("entity.apsscheduleheader.publishuserid", "en-US", "发布人ID_us", "发布人（选项 TaktApsGroups/options?apsGroupCategory=2；DictValue=Id）"),
            // entity.apsscheduleheader.publishuserid
            new CultureLineSeedItem("entity.apsscheduleheader.publishuserid", "ja-JP", "发布人ID_jp", "发布人（选项 TaktApsGroups/options?apsGroupCategory=2；DictValue=Id）"),
            // entity.apsscheduleheader.publishuserid
            new CultureLineSeedItem("entity.apsscheduleheader.publishuserid", "zh-CN", "发布人ID", "发布人（选项 TaktApsGroups/options?apsGroupCategory=2；DictValue=Id）"),
            // entity.apsscheduleheader.publishuserid
            new CultureLineSeedItem("entity.apsscheduleheader.publishuserid", "zh-HK", "发布人ID_hk", "发布人（选项 TaktApsGroups/options?apsGroupCategory=2；DictValue=Id）"),

            // entity.apsscheduleheader.publishusername
            new CultureLineSeedItem("entity.apsscheduleheader.publishusername", "en-US", "发布人姓名_us", "发布人姓名（冗余字段,便于查询）"),
            // entity.apsscheduleheader.publishusername
            new CultureLineSeedItem("entity.apsscheduleheader.publishusername", "ja-JP", "发布人姓名_jp", "发布人姓名（冗余字段,便于查询）"),
            // entity.apsscheduleheader.publishusername
            new CultureLineSeedItem("entity.apsscheduleheader.publishusername", "zh-CN", "发布人姓名", "发布人姓名（冗余字段,便于查询）"),
            // entity.apsscheduleheader.publishusername
            new CultureLineSeedItem("entity.apsscheduleheader.publishusername", "zh-HK", "发布人姓名_hk", "发布人姓名（冗余字段,便于查询）"),

            // entity.apsscheduleheader.scheduledescription
            new CultureLineSeedItem("entity.apsscheduleheader.scheduledescription", "en-US", "排程说明_us", "排程说明"),
            // entity.apsscheduleheader.scheduledescription
            new CultureLineSeedItem("entity.apsscheduleheader.scheduledescription", "ja-JP", "排程说明_jp", "排程说明"),
            // entity.apsscheduleheader.scheduledescription
            new CultureLineSeedItem("entity.apsscheduleheader.scheduledescription", "zh-CN", "排程说明", "排程说明"),
            // entity.apsscheduleheader.scheduledescription
            new CultureLineSeedItem("entity.apsscheduleheader.scheduledescription", "zh-HK", "排程说明_hk", "排程说明"),

            // entity.apsscheduleheader.orders
            new CultureLineSeedItem("entity.apsscheduleheader.orders", "en-US", "APS 排程订单列表_us", "APS 排程订单列表（排程批次关联的订单）"),
            // entity.apsscheduleheader.orders
            new CultureLineSeedItem("entity.apsscheduleheader.orders", "ja-JP", "APS 排程订单列表_jp", "APS 排程订单列表（排程批次关联的订单）"),
            // entity.apsscheduleheader.orders
            new CultureLineSeedItem("entity.apsscheduleheader.orders", "zh-CN", "APS 排程订单列表", "APS 排程订单列表（排程批次关联的订单）"),
            // entity.apsscheduleheader.orders
            new CultureLineSeedItem("entity.apsscheduleheader.orders", "zh-HK", "APS 排程订单列表_hk", "APS 排程订单列表（排程批次关联的订单）"),

            // entity.apsscheduleheader.lines
            new CultureLineSeedItem("entity.apsscheduleheader.lines", "en-US", "排程明细列表_us", "排程明细列表（主子表关系）"),
            // entity.apsscheduleheader.lines
            new CultureLineSeedItem("entity.apsscheduleheader.lines", "ja-JP", "排程明细列表_jp", "排程明细列表（主子表关系）"),
            // entity.apsscheduleheader.lines
            new CultureLineSeedItem("entity.apsscheduleheader.lines", "zh-CN", "排程明细列表", "排程明细列表（主子表关系）"),
            // entity.apsscheduleheader.lines
            new CultureLineSeedItem("entity.apsscheduleheader.lines", "zh-HK", "排程明细列表_hk", "排程明细列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Aps";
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
