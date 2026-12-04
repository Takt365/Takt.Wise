// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Maintenance
// 文件名称：TaktMaintenanceTicketHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMaintenanceTicketHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Maintenance;

/// <summary>
/// TaktMaintenanceTicketHeader 实体国际化翻译种子（键前缀 entity.maintenanceticketheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMaintenanceTicketHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMaintenanceTicketHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 maintenanceticketheader 实体翻译...", tenantCode);

        foreach (var item in GetMaintenanceTicketHeaderTranslations())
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

        TaktLogger.Information("TaktMaintenanceTicketHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMaintenanceTicketHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.maintenanceticketheader._self / entity.maintenanceticketheader.{{field}}；ResourceGroup=Maintenance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMaintenanceTicketHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.maintenanceticketheader._self
            new CultureLineSeedItem("entity.maintenanceticketheader._self", "en-US", "Maintenance Ticket Header Information_us", "实体名称"),
            // entity.maintenanceticketheader._self
            new CultureLineSeedItem("entity.maintenanceticketheader._self", "ja-JP", "维护工单信息_jp", "实体名称"),
            // entity.maintenanceticketheader._self
            new CultureLineSeedItem("entity.maintenanceticketheader._self", "zh-CN", "维护工单信息", "实体名称"),
            // entity.maintenanceticketheader._self
            new CultureLineSeedItem("entity.maintenanceticketheader._self", "zh-HK", "维护工单信息_hk", "实体名称"),

            // entity.maintenanceticketheader.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketheader.ticketcode", "en-US", "维护工单号_us", "维护工单号（前端表单选择编码规则后自动通过 TaktNumbering 维护工单号规则生成并展示，非手输；单据类型菜单：维护工单）"),
            // entity.maintenanceticketheader.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketheader.ticketcode", "ja-JP", "维护工单号_jp", "维护工单号（前端表单选择编码规则后自动通过 TaktNumbering 维护工单号规则生成并展示，非手输；单据类型菜单：维护工单）"),
            // entity.maintenanceticketheader.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketheader.ticketcode", "zh-CN", "维护工单号", "维护工单号（前端表单选择编码规则后自动通过 TaktNumbering 维护工单号规则生成并展示，非手输；单据类型菜单：维护工单）"),
            // entity.maintenanceticketheader.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketheader.ticketcode", "zh-HK", "维护工单号_hk", "维护工单号（前端表单选择编码规则后自动通过 TaktNumbering 维护工单号规则生成并展示，非手输；单据类型菜单：维护工单）"),

            // entity.maintenanceticketheader.maintenancenotificationid
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancenotificationid", "en-US", "来源维护通知单ID_us", "来源维护通知单ID（直接建单可为空，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.maintenancenotificationid
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancenotificationid", "ja-JP", "来源维护通知单ID_jp", "来源维护通知单ID（直接建单可为空，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.maintenancenotificationid
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancenotificationid", "zh-CN", "来源维护通知单ID", "来源维护通知单ID（直接建单可为空，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.maintenancenotificationid
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancenotificationid", "zh-HK", "来源维护通知单ID_hk", "来源维护通知单ID（直接建单可为空，序列化为string以避免Javascript精度问题）"),

            // entity.maintenanceticketheader.notificationcode
            new CultureLineSeedItem("entity.maintenanceticketheader.notificationcode", "en-US", "来源通知单号_us", "来源通知单号（冗余）"),
            // entity.maintenanceticketheader.notificationcode
            new CultureLineSeedItem("entity.maintenanceticketheader.notificationcode", "ja-JP", "来源通知单号_jp", "来源通知单号（冗余）"),
            // entity.maintenanceticketheader.notificationcode
            new CultureLineSeedItem("entity.maintenanceticketheader.notificationcode", "zh-CN", "来源通知单号", "来源通知单号（冗余）"),
            // entity.maintenanceticketheader.notificationcode
            new CultureLineSeedItem("entity.maintenanceticketheader.notificationcode", "zh-HK", "来源通知单号_hk", "来源通知单号（冗余）"),

            // entity.maintenanceticketheader.equipmentid
            new CultureLineSeedItem("entity.maintenanceticketheader.equipmentid", "en-US", "设备ID_us", "设备ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.equipmentid
            new CultureLineSeedItem("entity.maintenanceticketheader.equipmentid", "ja-JP", "设备ID_jp", "设备ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.equipmentid
            new CultureLineSeedItem("entity.maintenanceticketheader.equipmentid", "zh-CN", "设备ID", "设备ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.equipmentid
            new CultureLineSeedItem("entity.maintenanceticketheader.equipmentid", "zh-HK", "设备ID_hk", "设备ID（序列化为string以避免Javascript精度问题）"),

            // entity.maintenanceticketheader.equipcode
            new CultureLineSeedItem("entity.maintenanceticketheader.equipcode", "en-US", "设备编码_us", "设备编码（冗余）"),
            // entity.maintenanceticketheader.equipcode
            new CultureLineSeedItem("entity.maintenanceticketheader.equipcode", "ja-JP", "设备编码_jp", "设备编码（冗余）"),
            // entity.maintenanceticketheader.equipcode
            new CultureLineSeedItem("entity.maintenanceticketheader.equipcode", "zh-CN", "设备编码", "设备编码（冗余）"),
            // entity.maintenanceticketheader.equipcode
            new CultureLineSeedItem("entity.maintenanceticketheader.equipcode", "zh-HK", "设备编码_hk", "设备编码（冗余）"),

            // entity.maintenanceticketheader.equipmentname
            new CultureLineSeedItem("entity.maintenanceticketheader.equipmentname", "en-US", "设备名称_us", "设备名称（冗余）"),
            // entity.maintenanceticketheader.equipmentname
            new CultureLineSeedItem("entity.maintenanceticketheader.equipmentname", "ja-JP", "设备名称_jp", "设备名称（冗余）"),
            // entity.maintenanceticketheader.equipmentname
            new CultureLineSeedItem("entity.maintenanceticketheader.equipmentname", "zh-CN", "设备名称", "设备名称（冗余）"),
            // entity.maintenanceticketheader.equipmentname
            new CultureLineSeedItem("entity.maintenanceticketheader.equipmentname", "zh-HK", "设备名称_hk", "设备名称（冗余）"),

            // entity.maintenanceticketheader.maintenancecategory
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecategory", "en-US", "维护类别_us", "维护类别（字典 logistics_maintenance_category）"),
            // entity.maintenanceticketheader.maintenancecategory
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecategory", "ja-JP", "维护类别_jp", "维护类别（字典 logistics_maintenance_category）"),
            // entity.maintenanceticketheader.maintenancecategory
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecategory", "zh-CN", "维护类别", "维护类别（字典 logistics_maintenance_category）"),
            // entity.maintenanceticketheader.maintenancecategory
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecategory", "zh-HK", "维护类别_hk", "维护类别（字典 logistics_maintenance_category）"),

            // entity.maintenanceticketheader.maintenancetype
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancetype", "en-US", "维护类型_us", "维护类型（字典 logistics_maintenance_type；0=定期保养，1=故障维修，2=大修，3=改造升级，4=其他）"),
            // entity.maintenanceticketheader.maintenancetype
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancetype", "ja-JP", "维护类型_jp", "维护类型（字典 logistics_maintenance_type；0=定期保养，1=故障维修，2=大修，3=改造升级，4=其他）"),
            // entity.maintenanceticketheader.maintenancetype
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancetype", "zh-CN", "维护类型", "维护类型（字典 logistics_maintenance_type；0=定期保养，1=故障维修，2=大修，3=改造升级，4=其他）"),
            // entity.maintenanceticketheader.maintenancetype
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancetype", "zh-HK", "维护类型_hk", "维护类型（字典 logistics_maintenance_type；0=定期保养，1=故障维修，2=大修，3=改造升级，4=其他）"),

            // entity.maintenanceticketheader.ticketstatus
            new CultureLineSeedItem("entity.maintenanceticketheader.ticketstatus", "en-US", "工单状态_us", "工单状态（字典 sys_ticket_status；0=新建，1=已分配，2=处理中，3=待确认，4=已完成，5=已关闭，6=已取消）"),
            // entity.maintenanceticketheader.ticketstatus
            new CultureLineSeedItem("entity.maintenanceticketheader.ticketstatus", "ja-JP", "工单状态_jp", "工单状态（字典 sys_ticket_status；0=新建，1=已分配，2=处理中，3=待确认，4=已完成，5=已关闭，6=已取消）"),
            // entity.maintenanceticketheader.ticketstatus
            new CultureLineSeedItem("entity.maintenanceticketheader.ticketstatus", "zh-CN", "工单状态", "工单状态（字典 sys_ticket_status；0=新建，1=已分配，2=处理中，3=待确认，4=已完成，5=已关闭，6=已取消）"),
            // entity.maintenanceticketheader.ticketstatus
            new CultureLineSeedItem("entity.maintenanceticketheader.ticketstatus", "zh-HK", "工单状态_hk", "工单状态（字典 sys_ticket_status；0=新建，1=已分配，2=处理中，3=待确认，4=已完成，5=已关闭，6=已取消）"),

            // entity.maintenanceticketheader.priority
            new CultureLineSeedItem("entity.maintenanceticketheader.priority", "en-US", "优先级_us", "优先级（1=低，2=中，3=高，4=紧急）"),
            // entity.maintenanceticketheader.priority
            new CultureLineSeedItem("entity.maintenanceticketheader.priority", "ja-JP", "优先级_jp", "优先级（1=低，2=中，3=高，4=紧急）"),
            // entity.maintenanceticketheader.priority
            new CultureLineSeedItem("entity.maintenanceticketheader.priority", "zh-CN", "优先级", "优先级（1=低，2=中，3=高，4=紧急）"),
            // entity.maintenanceticketheader.priority
            new CultureLineSeedItem("entity.maintenanceticketheader.priority", "zh-HK", "优先级_hk", "优先级（1=低，2=中，3=高，4=紧急）"),

            // entity.maintenanceticketheader.workcenter
            new CultureLineSeedItem("entity.maintenanceticketheader.workcenter", "en-US", "工作中心_us", "工作中心"),
            // entity.maintenanceticketheader.workcenter
            new CultureLineSeedItem("entity.maintenanceticketheader.workcenter", "ja-JP", "工作中心_jp", "工作中心"),
            // entity.maintenanceticketheader.workcenter
            new CultureLineSeedItem("entity.maintenanceticketheader.workcenter", "zh-CN", "工作中心", "工作中心"),
            // entity.maintenanceticketheader.workcenter
            new CultureLineSeedItem("entity.maintenanceticketheader.workcenter", "zh-HK", "工作中心_hk", "工作中心"),

            // entity.maintenanceticketheader.assignedtechnician
            new CultureLineSeedItem("entity.maintenanceticketheader.assignedtechnician", "en-US", "指派技师_us", "指派技师（人员编码）"),
            // entity.maintenanceticketheader.assignedtechnician
            new CultureLineSeedItem("entity.maintenanceticketheader.assignedtechnician", "ja-JP", "指派技师_jp", "指派技师（人员编码）"),
            // entity.maintenanceticketheader.assignedtechnician
            new CultureLineSeedItem("entity.maintenanceticketheader.assignedtechnician", "zh-CN", "指派技师", "指派技师（人员编码）"),
            // entity.maintenanceticketheader.assignedtechnician
            new CultureLineSeedItem("entity.maintenanceticketheader.assignedtechnician", "zh-HK", "指派技师_hk", "指派技师（人员编码）"),

            // entity.maintenanceticketheader.maintenancecompany
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecompany", "en-US", "维护单位_us", "维护单位"),
            // entity.maintenanceticketheader.maintenancecompany
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecompany", "ja-JP", "维护单位_jp", "维护单位"),
            // entity.maintenanceticketheader.maintenancecompany
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecompany", "zh-CN", "维护单位", "维护单位"),
            // entity.maintenanceticketheader.maintenancecompany
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecompany", "zh-HK", "维护单位_hk", "维护单位"),

            // entity.maintenanceticketheader.plannedstarttime
            new CultureLineSeedItem("entity.maintenanceticketheader.plannedstarttime", "en-US", "计划开始时间_us", "计划开始时间"),
            // entity.maintenanceticketheader.plannedstarttime
            new CultureLineSeedItem("entity.maintenanceticketheader.plannedstarttime", "ja-JP", "计划开始时间_jp", "计划开始时间"),
            // entity.maintenanceticketheader.plannedstarttime
            new CultureLineSeedItem("entity.maintenanceticketheader.plannedstarttime", "zh-CN", "计划开始时间", "计划开始时间"),
            // entity.maintenanceticketheader.plannedstarttime
            new CultureLineSeedItem("entity.maintenanceticketheader.plannedstarttime", "zh-HK", "计划开始时间_hk", "计划开始时间"),

            // entity.maintenanceticketheader.plannedendtime
            new CultureLineSeedItem("entity.maintenanceticketheader.plannedendtime", "en-US", "计划结束时间_us", "计划结束时间"),
            // entity.maintenanceticketheader.plannedendtime
            new CultureLineSeedItem("entity.maintenanceticketheader.plannedendtime", "ja-JP", "计划结束时间_jp", "计划结束时间"),
            // entity.maintenanceticketheader.plannedendtime
            new CultureLineSeedItem("entity.maintenanceticketheader.plannedendtime", "zh-CN", "计划结束时间", "计划结束时间"),
            // entity.maintenanceticketheader.plannedendtime
            new CultureLineSeedItem("entity.maintenanceticketheader.plannedendtime", "zh-HK", "计划结束时间_hk", "计划结束时间"),

            // entity.maintenanceticketheader.actualstarttime
            new CultureLineSeedItem("entity.maintenanceticketheader.actualstarttime", "en-US", "实际开始时间_us", "实际开始时间"),
            // entity.maintenanceticketheader.actualstarttime
            new CultureLineSeedItem("entity.maintenanceticketheader.actualstarttime", "ja-JP", "实际开始时间_jp", "实际开始时间"),
            // entity.maintenanceticketheader.actualstarttime
            new CultureLineSeedItem("entity.maintenanceticketheader.actualstarttime", "zh-CN", "实际开始时间", "实际开始时间"),
            // entity.maintenanceticketheader.actualstarttime
            new CultureLineSeedItem("entity.maintenanceticketheader.actualstarttime", "zh-HK", "实际开始时间_hk", "实际开始时间"),

            // entity.maintenanceticketheader.actualendtime
            new CultureLineSeedItem("entity.maintenanceticketheader.actualendtime", "en-US", "实际结束时间_us", "实际结束时间"),
            // entity.maintenanceticketheader.actualendtime
            new CultureLineSeedItem("entity.maintenanceticketheader.actualendtime", "ja-JP", "实际结束时间_jp", "实际结束时间"),
            // entity.maintenanceticketheader.actualendtime
            new CultureLineSeedItem("entity.maintenanceticketheader.actualendtime", "zh-CN", "实际结束时间", "实际结束时间"),
            // entity.maintenanceticketheader.actualendtime
            new CultureLineSeedItem("entity.maintenanceticketheader.actualendtime", "zh-HK", "实际结束时间_hk", "实际结束时间"),

            // entity.maintenanceticketheader.faultdescription
            new CultureLineSeedItem("entity.maintenanceticketheader.faultdescription", "en-US", "故障描述_us", "故障描述"),
            // entity.maintenanceticketheader.faultdescription
            new CultureLineSeedItem("entity.maintenanceticketheader.faultdescription", "ja-JP", "故障描述_jp", "故障描述"),
            // entity.maintenanceticketheader.faultdescription
            new CultureLineSeedItem("entity.maintenanceticketheader.faultdescription", "zh-CN", "故障描述", "故障描述"),
            // entity.maintenanceticketheader.faultdescription
            new CultureLineSeedItem("entity.maintenanceticketheader.faultdescription", "zh-HK", "故障描述_hk", "故障描述"),

            // entity.maintenanceticketheader.maintenancecontent
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecontent", "en-US", "维护内容_us", "维护内容"),
            // entity.maintenanceticketheader.maintenancecontent
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecontent", "ja-JP", "维护内容_jp", "维护内容"),
            // entity.maintenanceticketheader.maintenancecontent
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecontent", "zh-CN", "维护内容", "维护内容"),
            // entity.maintenanceticketheader.maintenancecontent
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecontent", "zh-HK", "维护内容_hk", "维护内容"),

            // entity.maintenanceticketheader.solution
            new CultureLineSeedItem("entity.maintenanceticketheader.solution", "en-US", "处理方案_us", "处理方案"),
            // entity.maintenanceticketheader.solution
            new CultureLineSeedItem("entity.maintenanceticketheader.solution", "ja-JP", "处理方案_jp", "处理方案"),
            // entity.maintenanceticketheader.solution
            new CultureLineSeedItem("entity.maintenanceticketheader.solution", "zh-CN", "处理方案", "处理方案"),
            // entity.maintenanceticketheader.solution
            new CultureLineSeedItem("entity.maintenanceticketheader.solution", "zh-HK", "处理方案_hk", "处理方案"),

            // entity.maintenanceticketheader.costcenterid
            new CultureLineSeedItem("entity.maintenanceticketheader.costcenterid", "en-US", "结算成本中心ID_us", "结算成本中心ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.costcenterid
            new CultureLineSeedItem("entity.maintenanceticketheader.costcenterid", "ja-JP", "结算成本中心ID_jp", "结算成本中心ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.costcenterid
            new CultureLineSeedItem("entity.maintenanceticketheader.costcenterid", "zh-CN", "结算成本中心ID", "结算成本中心ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.costcenterid
            new CultureLineSeedItem("entity.maintenanceticketheader.costcenterid", "zh-HK", "结算成本中心ID_hk", "结算成本中心ID（序列化为string以避免Javascript精度问题）"),

            // entity.maintenanceticketheader.costcentercode
            new CultureLineSeedItem("entity.maintenanceticketheader.costcentercode", "en-US", "结算成本中心编码_us", "结算成本中心编码（冗余）"),
            // entity.maintenanceticketheader.costcentercode
            new CultureLineSeedItem("entity.maintenanceticketheader.costcentercode", "ja-JP", "结算成本中心编码_jp", "结算成本中心编码（冗余）"),
            // entity.maintenanceticketheader.costcentercode
            new CultureLineSeedItem("entity.maintenanceticketheader.costcentercode", "zh-CN", "结算成本中心编码", "结算成本中心编码（冗余）"),
            // entity.maintenanceticketheader.costcentercode
            new CultureLineSeedItem("entity.maintenanceticketheader.costcentercode", "zh-HK", "结算成本中心编码_hk", "结算成本中心编码（冗余）"),

            // entity.maintenanceticketheader.costelementid
            new CultureLineSeedItem("entity.maintenanceticketheader.costelementid", "en-US", "成本要素ID_us", "成本要素ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.costelementid
            new CultureLineSeedItem("entity.maintenanceticketheader.costelementid", "ja-JP", "成本要素ID_jp", "成本要素ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.costelementid
            new CultureLineSeedItem("entity.maintenanceticketheader.costelementid", "zh-CN", "成本要素ID", "成本要素ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketheader.costelementid
            new CultureLineSeedItem("entity.maintenanceticketheader.costelementid", "zh-HK", "成本要素ID_hk", "成本要素ID（序列化为string以避免Javascript精度问题）"),

            // entity.maintenanceticketheader.costelementcode
            new CultureLineSeedItem("entity.maintenanceticketheader.costelementcode", "en-US", "成本要素编码_us", "成本要素编码（冗余）"),
            // entity.maintenanceticketheader.costelementcode
            new CultureLineSeedItem("entity.maintenanceticketheader.costelementcode", "ja-JP", "成本要素编码_jp", "成本要素编码（冗余）"),
            // entity.maintenanceticketheader.costelementcode
            new CultureLineSeedItem("entity.maintenanceticketheader.costelementcode", "zh-CN", "成本要素编码", "成本要素编码（冗余）"),
            // entity.maintenanceticketheader.costelementcode
            new CultureLineSeedItem("entity.maintenanceticketheader.costelementcode", "zh-HK", "成本要素编码_hk", "成本要素编码（冗余）"),

            // entity.maintenanceticketheader.totalmaterialcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalmaterialcost", "en-US", "材料成本合计_us", "材料成本合计"),
            // entity.maintenanceticketheader.totalmaterialcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalmaterialcost", "ja-JP", "材料成本合计_jp", "材料成本合计"),
            // entity.maintenanceticketheader.totalmaterialcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalmaterialcost", "zh-CN", "材料成本合计", "材料成本合计"),
            // entity.maintenanceticketheader.totalmaterialcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalmaterialcost", "zh-HK", "材料成本合计_hk", "材料成本合计"),

            // entity.maintenanceticketheader.totallaborcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totallaborcost", "en-US", "人工成本合计_us", "人工成本合计"),
            // entity.maintenanceticketheader.totallaborcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totallaborcost", "ja-JP", "人工成本合计_jp", "人工成本合计"),
            // entity.maintenanceticketheader.totallaborcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totallaborcost", "zh-CN", "人工成本合计", "人工成本合计"),
            // entity.maintenanceticketheader.totallaborcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totallaborcost", "zh-HK", "人工成本合计_hk", "人工成本合计"),

            // entity.maintenanceticketheader.totalothercost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalothercost", "en-US", "其他成本合计_us", "其他成本合计"),
            // entity.maintenanceticketheader.totalothercost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalothercost", "ja-JP", "其他成本合计_jp", "其他成本合计"),
            // entity.maintenanceticketheader.totalothercost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalothercost", "zh-CN", "其他成本合计", "其他成本合计"),
            // entity.maintenanceticketheader.totalothercost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalothercost", "zh-HK", "其他成本合计_hk", "其他成本合计"),

            // entity.maintenanceticketheader.totalcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalcost", "en-US", "总成本_us", "总成本"),
            // entity.maintenanceticketheader.totalcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalcost", "ja-JP", "总成本_jp", "总成本"),
            // entity.maintenanceticketheader.totalcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalcost", "zh-CN", "总成本", "总成本"),
            // entity.maintenanceticketheader.totalcost
            new CultureLineSeedItem("entity.maintenanceticketheader.totalcost", "zh-HK", "总成本_hk", "总成本"),

            // entity.maintenanceticketheader.settlementstatus
            new CultureLineSeedItem("entity.maintenanceticketheader.settlementstatus", "en-US", "结算状态_us", "结算状态（0=未结算，1=部分结算，2=已结算）"),
            // entity.maintenanceticketheader.settlementstatus
            new CultureLineSeedItem("entity.maintenanceticketheader.settlementstatus", "ja-JP", "结算状态_jp", "结算状态（0=未结算，1=部分结算，2=已结算）"),
            // entity.maintenanceticketheader.settlementstatus
            new CultureLineSeedItem("entity.maintenanceticketheader.settlementstatus", "zh-CN", "结算状态", "结算状态（0=未结算，1=部分结算，2=已结算）"),
            // entity.maintenanceticketheader.settlementstatus
            new CultureLineSeedItem("entity.maintenanceticketheader.settlementstatus", "zh-HK", "结算状态_hk", "结算状态（0=未结算，1=部分结算，2=已结算）"),

            // entity.maintenanceticketheader.settlementtime
            new CultureLineSeedItem("entity.maintenanceticketheader.settlementtime", "en-US", "结算时间_us", "结算时间"),
            // entity.maintenanceticketheader.settlementtime
            new CultureLineSeedItem("entity.maintenanceticketheader.settlementtime", "ja-JP", "结算时间_jp", "结算时间"),
            // entity.maintenanceticketheader.settlementtime
            new CultureLineSeedItem("entity.maintenanceticketheader.settlementtime", "zh-CN", "结算时间", "结算时间"),
            // entity.maintenanceticketheader.settlementtime
            new CultureLineSeedItem("entity.maintenanceticketheader.settlementtime", "zh-HK", "结算时间_hk", "结算时间"),

            // entity.maintenanceticketheader.completedat
            new CultureLineSeedItem("entity.maintenanceticketheader.completedat", "en-US", "完工时间_us", "完工时间"),
            // entity.maintenanceticketheader.completedat
            new CultureLineSeedItem("entity.maintenanceticketheader.completedat", "ja-JP", "完工时间_jp", "完工时间"),
            // entity.maintenanceticketheader.completedat
            new CultureLineSeedItem("entity.maintenanceticketheader.completedat", "zh-CN", "完工时间", "完工时间"),
            // entity.maintenanceticketheader.completedat
            new CultureLineSeedItem("entity.maintenanceticketheader.completedat", "zh-HK", "完工时间_hk", "完工时间"),

            // entity.maintenanceticketheader.acceptedbyemployeeid
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedbyemployeeid", "en-US", "验收人员工ID_us", "验收人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.maintenanceticketheader.acceptedbyemployeeid
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedbyemployeeid", "ja-JP", "验收人员工ID_jp", "验收人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.maintenanceticketheader.acceptedbyemployeeid
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedbyemployeeid", "zh-CN", "验收人员工ID", "验收人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.maintenanceticketheader.acceptedbyemployeeid
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedbyemployeeid", "zh-HK", "验收人员工ID_hk", "验收人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.maintenanceticketheader.acceptedbyemployeename
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedbyemployeename", "en-US", "验收人名称_us", "验收人名称（冗余：按 AcceptedByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.maintenanceticketheader.acceptedbyemployeename
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedbyemployeename", "ja-JP", "验收人名称_jp", "验收人名称（冗余：按 AcceptedByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.maintenanceticketheader.acceptedbyemployeename
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedbyemployeename", "zh-CN", "验收人名称", "验收人名称（冗余：按 AcceptedByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.maintenanceticketheader.acceptedbyemployeename
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedbyemployeename", "zh-HK", "验收人名称_hk", "验收人名称（冗余：按 AcceptedByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.maintenanceticketheader.acceptedat
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedat", "en-US", "验收时间_us", "验收时间"),
            // entity.maintenanceticketheader.acceptedat
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedat", "ja-JP", "验收时间_jp", "验收时间"),
            // entity.maintenanceticketheader.acceptedat
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedat", "zh-CN", "验收时间", "验收时间"),
            // entity.maintenanceticketheader.acceptedat
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedat", "zh-HK", "验收时间_hk", "验收时间"),

            // entity.maintenanceticketheader.maintenanceresult
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenanceresult", "en-US", "维护结果_us", "维护结果（0=正常，1=待观察，2=需再次维修，3=已报废）"),
            // entity.maintenanceticketheader.maintenanceresult
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenanceresult", "ja-JP", "维护结果_jp", "维护结果（0=正常，1=待观察，2=需再次维修，3=已报废）"),
            // entity.maintenanceticketheader.maintenanceresult
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenanceresult", "zh-CN", "维护结果", "维护结果（0=正常，1=待观察，2=需再次维修，3=已报废）"),
            // entity.maintenanceticketheader.maintenanceresult
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenanceresult", "zh-HK", "维护结果_hk", "维护结果（0=正常，1=待观察，2=需再次维修，3=已报废）"),

            // entity.maintenanceticketheader.nextmaintenancedate
            new CultureLineSeedItem("entity.maintenanceticketheader.nextmaintenancedate", "en-US", "下次维护日期_us", "下次维护日期"),
            // entity.maintenanceticketheader.nextmaintenancedate
            new CultureLineSeedItem("entity.maintenanceticketheader.nextmaintenancedate", "ja-JP", "下次维护日期_jp", "下次维护日期"),
            // entity.maintenanceticketheader.nextmaintenancedate
            new CultureLineSeedItem("entity.maintenanceticketheader.nextmaintenancedate", "zh-CN", "下次维护日期", "下次维护日期"),
            // entity.maintenanceticketheader.nextmaintenancedate
            new CultureLineSeedItem("entity.maintenanceticketheader.nextmaintenancedate", "zh-HK", "下次维护日期_hk", "下次维护日期"),

            // entity.maintenanceticketheader.maintenancecycledays
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecycledays", "en-US", "维护周期（天）_us", "维护周期（天）"),
            // entity.maintenanceticketheader.maintenancecycledays
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecycledays", "ja-JP", "维护周期（天）_jp", "维护周期（天）"),
            // entity.maintenanceticketheader.maintenancecycledays
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecycledays", "zh-CN", "维护周期（天）", "维护周期（天）"),
            // entity.maintenanceticketheader.maintenancecycledays
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancecycledays", "zh-HK", "维护周期（天）_hk", "维护周期（天）"),

            // entity.maintenanceticketheader.maintenanceimages
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenanceimages", "en-US", "维护图片_us", "维护图片（JSON格式，存储维护图片URL列表）"),
            // entity.maintenanceticketheader.maintenanceimages
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenanceimages", "ja-JP", "维护图片_jp", "维护图片（JSON格式，存储维护图片URL列表）"),
            // entity.maintenanceticketheader.maintenanceimages
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenanceimages", "zh-CN", "维护图片", "维护图片（JSON格式，存储维护图片URL列表）"),
            // entity.maintenanceticketheader.maintenanceimages
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenanceimages", "zh-HK", "维护图片_hk", "维护图片（JSON格式，存储维护图片URL列表）"),

            // entity.maintenanceticketheader.maintenancedocuments
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancedocuments", "en-US", "维护文档_us", "维护文档（JSON格式，存储维护文档ID列表）"),
            // entity.maintenanceticketheader.maintenancedocuments
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancedocuments", "ja-JP", "维护文档_jp", "维护文档（JSON格式，存储维护文档ID列表）"),
            // entity.maintenanceticketheader.maintenancedocuments
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancedocuments", "zh-CN", "维护文档", "维护文档（JSON格式，存储维护文档ID列表）"),
            // entity.maintenanceticketheader.maintenancedocuments
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancedocuments", "zh-HK", "维护文档_hk", "维护文档（JSON格式，存储维护文档ID列表）"),

            // entity.maintenanceticketheader.acceptedsummary
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedsummary", "en-US", "验收总结_us", "验收总结"),
            // entity.maintenanceticketheader.acceptedsummary
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedsummary", "ja-JP", "验收总结_jp", "验收总结"),
            // entity.maintenanceticketheader.acceptedsummary
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedsummary", "zh-CN", "验收总结", "验收总结"),
            // entity.maintenanceticketheader.acceptedsummary
            new CultureLineSeedItem("entity.maintenanceticketheader.acceptedsummary", "zh-HK", "验收总结_hk", "验收总结"),

            // entity.maintenanceticketheader.ishistoryarchived
            new CultureLineSeedItem("entity.maintenanceticketheader.ishistoryarchived", "en-US", "是否已归档履历_us", "是否已归档至维护履历（字典 sys_yes_no；0=否，1=是）"),
            // entity.maintenanceticketheader.ishistoryarchived
            new CultureLineSeedItem("entity.maintenanceticketheader.ishistoryarchived", "ja-JP", "是否已归档履历_jp", "是否已归档至维护履历（字典 sys_yes_no；0=否，1=是）"),
            // entity.maintenanceticketheader.ishistoryarchived
            new CultureLineSeedItem("entity.maintenanceticketheader.ishistoryarchived", "zh-CN", "是否已归档履历", "是否已归档至维护履历（字典 sys_yes_no；0=否，1=是）"),
            // entity.maintenanceticketheader.ishistoryarchived
            new CultureLineSeedItem("entity.maintenanceticketheader.ishistoryarchived", "zh-HK", "是否已归档履历_hk", "是否已归档至维护履历（字典 sys_yes_no；0=否，1=是）"),

            // entity.maintenanceticketheader.maintenancenotification
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancenotification", "en-US", "来源维护通知单_us", "来源维护通知单"),
            // entity.maintenanceticketheader.maintenancenotification
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancenotification", "ja-JP", "来源维护通知单_jp", "来源维护通知单"),
            // entity.maintenanceticketheader.maintenancenotification
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancenotification", "zh-CN", "来源维护通知单", "来源维护通知单"),
            // entity.maintenanceticketheader.maintenancenotification
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancenotification", "zh-HK", "来源维护通知单_hk", "来源维护通知单"),

            // entity.maintenanceticketheader.equipment
            new CultureLineSeedItem("entity.maintenanceticketheader.equipment", "en-US", "设备_us", "设备（主数据）"),
            // entity.maintenanceticketheader.equipment
            new CultureLineSeedItem("entity.maintenanceticketheader.equipment", "ja-JP", "设备_jp", "设备（主数据）"),
            // entity.maintenanceticketheader.equipment
            new CultureLineSeedItem("entity.maintenanceticketheader.equipment", "zh-CN", "设备", "设备（主数据）"),
            // entity.maintenanceticketheader.equipment
            new CultureLineSeedItem("entity.maintenanceticketheader.equipment", "zh-HK", "设备_hk", "设备（主数据）"),

            // entity.maintenanceticketheader.materials
            new CultureLineSeedItem("entity.maintenanceticketheader.materials", "en-US", "领料明细_us", "领料明细"),
            // entity.maintenanceticketheader.materials
            new CultureLineSeedItem("entity.maintenanceticketheader.materials", "ja-JP", "领料明细_jp", "领料明细"),
            // entity.maintenanceticketheader.materials
            new CultureLineSeedItem("entity.maintenanceticketheader.materials", "zh-CN", "领料明细", "领料明细"),
            // entity.maintenanceticketheader.materials
            new CultureLineSeedItem("entity.maintenanceticketheader.materials", "zh-HK", "领料明细_hk", "领料明细"),

            // entity.maintenanceticketheader.labors
            new CultureLineSeedItem("entity.maintenanceticketheader.labors", "en-US", "报工明细_us", "报工明细"),
            // entity.maintenanceticketheader.labors
            new CultureLineSeedItem("entity.maintenanceticketheader.labors", "ja-JP", "报工明细_jp", "报工明细"),
            // entity.maintenanceticketheader.labors
            new CultureLineSeedItem("entity.maintenanceticketheader.labors", "zh-CN", "报工明细", "报工明细"),
            // entity.maintenanceticketheader.labors
            new CultureLineSeedItem("entity.maintenanceticketheader.labors", "zh-HK", "报工明细_hk", "报工明细"),

            // entity.maintenanceticketheader.maintenancehistory
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancehistory", "en-US", "归档后的维护履历_us", "归档后的维护履历（一工单一条）"),
            // entity.maintenanceticketheader.maintenancehistory
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancehistory", "ja-JP", "归档后的维护履历_jp", "归档后的维护履历（一工单一条）"),
            // entity.maintenanceticketheader.maintenancehistory
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancehistory", "zh-CN", "归档后的维护履历", "归档后的维护履历（一工单一条）"),
            // entity.maintenanceticketheader.maintenancehistory
            new CultureLineSeedItem("entity.maintenanceticketheader.maintenancehistory", "zh-HK", "归档后的维护履历_hk", "归档后的维护履历（一工单一条）"),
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
        cultureLine.ResourceGroup = "Maintenance";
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
