// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.CustomerService
// 文件名称：TaktCustomerServiceContractTicketI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：CustomerServiceContractTicket 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.CustomerService;

/// <summary>
/// TaktCustomerServiceContractTicket 实体国际化翻译种子（键前缀 entity.customerservicecontractticket.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCustomerServiceContractTicketI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCustomerServiceContractTicket 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 customerservicecontractticket 实体翻译...", tenantCode);

        foreach (var item in GetCustomerServiceContractTicketTranslations())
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

        TaktLogger.Information("TaktCustomerServiceContractTicket 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCustomerServiceContractTicket 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.customerservicecontractticket._self / entity.customerservicecontractticket.{{field}}；ResourceGroup=CustomerService；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCustomerServiceContractTicketTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.customerservicecontractticket._self
            new CultureLineSeedItem("entity.customerservicecontractticket._self", "en-US", "Customer Service Contract Ticket Information_us", "实体名称"),
            // entity.customerservicecontractticket._self
            new CultureLineSeedItem("entity.customerservicecontractticket._self", "ja-JP", "服务工单信息_jp", "实体名称"),
            // entity.customerservicecontractticket._self
            new CultureLineSeedItem("entity.customerservicecontractticket._self", "zh-CN", "服务工单信息", "实体名称"),
            // entity.customerservicecontractticket._self
            new CultureLineSeedItem("entity.customerservicecontractticket._self", "zh-HK", "服务工单信息_hk", "实体名称"),

            // entity.customerservicecontractticket.serviceticketcode
            new CultureLineSeedItem("entity.customerservicecontractticket.serviceticketcode", "en-US", "服务工单编码_us", "服务工单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务工单编码规则生成并展示，非手输；单据类型菜单：服务工单）"),
            // entity.customerservicecontractticket.serviceticketcode
            new CultureLineSeedItem("entity.customerservicecontractticket.serviceticketcode", "ja-JP", "服务工单编码_jp", "服务工单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务工单编码规则生成并展示，非手输；单据类型菜单：服务工单）"),
            // entity.customerservicecontractticket.serviceticketcode
            new CultureLineSeedItem("entity.customerservicecontractticket.serviceticketcode", "zh-CN", "服务工单编码", "服务工单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务工单编码规则生成并展示，非手输；单据类型菜单：服务工单）"),
            // entity.customerservicecontractticket.serviceticketcode
            new CultureLineSeedItem("entity.customerservicecontractticket.serviceticketcode", "zh-HK", "服务工单编码_hk", "服务工单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务工单编码规则生成并展示，非手输；单据类型菜单：服务工单）"),

            // entity.customerservicecontractticket.clientcode
            new CultureLineSeedItem("entity.customerservicecontractticket.clientcode", "en-US", "客户端编码_us", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractticket.clientcode
            new CultureLineSeedItem("entity.customerservicecontractticket.clientcode", "ja-JP", "客户端编码_jp", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractticket.clientcode
            new CultureLineSeedItem("entity.customerservicecontractticket.clientcode", "zh-CN", "客户端编码", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractticket.clientcode
            new CultureLineSeedItem("entity.customerservicecontractticket.clientcode", "zh-HK", "客户端编码_hk", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),

            // entity.customerservicecontractticket.clientname1
            new CultureLineSeedItem("entity.customerservicecontractticket.clientname1", "en-US", "客户端名称1_us", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),
            // entity.customerservicecontractticket.clientname1
            new CultureLineSeedItem("entity.customerservicecontractticket.clientname1", "ja-JP", "客户端名称1_jp", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),
            // entity.customerservicecontractticket.clientname1
            new CultureLineSeedItem("entity.customerservicecontractticket.clientname1", "zh-CN", "客户端名称1", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),
            // entity.customerservicecontractticket.clientname1
            new CultureLineSeedItem("entity.customerservicecontractticket.clientname1", "zh-HK", "客户端名称1_hk", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),

            // entity.customerservicecontractticket.customerservicecontractrequestid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractrequestid", "en-US", "关联服务请求ID_us", "关联服务请求ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractticket.customerservicecontractrequestid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractrequestid", "ja-JP", "关联服务请求ID_jp", "关联服务请求ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractticket.customerservicecontractrequestid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractrequestid", "zh-CN", "关联服务请求ID", "关联服务请求ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractticket.customerservicecontractrequestid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractrequestid", "zh-HK", "关联服务请求ID_hk", "关联服务请求ID（序列化为string以避免Javascript精度问题）"),

            // entity.customerservicecontractticket.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractticket.servicerequestcode", "en-US", "关联服务请求单号_us", "关联服务请求单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customerservicecontractticket.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractticket.servicerequestcode", "ja-JP", "关联服务请求单号_jp", "关联服务请求单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customerservicecontractticket.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractticket.servicerequestcode", "zh-CN", "关联服务请求单号", "关联服务请求单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customerservicecontractticket.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractticket.servicerequestcode", "zh-HK", "关联服务请求单号_hk", "关联服务请求单号（冗余：按对应 Id 取主数据名称联动）"),

            // entity.customerservicecontractticket.customerservicecontractorderid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractorderid", "en-US", "关联服务订单ID_us", "关联服务订单ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractticket.customerservicecontractorderid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractorderid", "ja-JP", "关联服务订单ID_jp", "关联服务订单ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractticket.customerservicecontractorderid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractorderid", "zh-CN", "关联服务订单ID", "关联服务订单ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractticket.customerservicecontractorderid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractorderid", "zh-HK", "关联服务订单ID_hk", "关联服务订单ID（序列化为string以避免Javascript精度问题）"),

            // entity.customerservicecontractticket.serviceordercode
            new CultureLineSeedItem("entity.customerservicecontractticket.serviceordercode", "en-US", "关联服务订单编码_us", "关联服务订单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customerservicecontractticket.serviceordercode
            new CultureLineSeedItem("entity.customerservicecontractticket.serviceordercode", "ja-JP", "关联服务订单编码_jp", "关联服务订单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customerservicecontractticket.serviceordercode
            new CultureLineSeedItem("entity.customerservicecontractticket.serviceordercode", "zh-CN", "关联服务订单编码", "关联服务订单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customerservicecontractticket.serviceordercode
            new CultureLineSeedItem("entity.customerservicecontractticket.serviceordercode", "zh-HK", "关联服务订单编码_hk", "关联服务订单编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.customerservicecontractticket.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractheaderid", "en-US", "服务合同主表ID_us", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),
            // entity.customerservicecontractticket.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractheaderid", "ja-JP", "服务合同主表ID_jp", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),
            // entity.customerservicecontractticket.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractheaderid", "zh-CN", "服务合同主表ID", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),
            // entity.customerservicecontractticket.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractheaderid", "zh-HK", "服务合同主表ID_hk", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),

            // entity.customerservicecontractticket.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractticket.servicecontractcode", "en-US", "服务合同编码_us", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),
            // entity.customerservicecontractticket.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractticket.servicecontractcode", "ja-JP", "服务合同编码_jp", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),
            // entity.customerservicecontractticket.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractticket.servicecontractcode", "zh-CN", "服务合同编码", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),
            // entity.customerservicecontractticket.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractticket.servicecontractcode", "zh-HK", "服务合同编码_hk", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),

            // entity.customerservicecontractticket.tickettype
            new CultureLineSeedItem("entity.customerservicecontractticket.tickettype", "en-US", "工单类型_us", "工单类型（字典 logistics_ticket_type；字典组 DictGroup=CS；0=维修 1=巡检 2=安装 3=升级 4=其他）"),
            // entity.customerservicecontractticket.tickettype
            new CultureLineSeedItem("entity.customerservicecontractticket.tickettype", "ja-JP", "工单类型_jp", "工单类型（字典 logistics_ticket_type；字典组 DictGroup=CS；0=维修 1=巡检 2=安装 3=升级 4=其他）"),
            // entity.customerservicecontractticket.tickettype
            new CultureLineSeedItem("entity.customerservicecontractticket.tickettype", "zh-CN", "工单类型", "工单类型（字典 logistics_ticket_type；字典组 DictGroup=CS；0=维修 1=巡检 2=安装 3=升级 4=其他）"),
            // entity.customerservicecontractticket.tickettype
            new CultureLineSeedItem("entity.customerservicecontractticket.tickettype", "zh-HK", "工单类型_hk", "工单类型（字典 logistics_ticket_type；字典组 DictGroup=CS；0=维修 1=巡检 2=安装 3=升级 4=其他）"),

            // entity.customerservicecontractticket.priority
            new CultureLineSeedItem("entity.customerservicecontractticket.priority", "en-US", "优先级_us", "优先级（字典 sys_priority_level）"),
            // entity.customerservicecontractticket.priority
            new CultureLineSeedItem("entity.customerservicecontractticket.priority", "ja-JP", "优先级_jp", "优先级（字典 sys_priority_level）"),
            // entity.customerservicecontractticket.priority
            new CultureLineSeedItem("entity.customerservicecontractticket.priority", "zh-CN", "优先级", "优先级（字典 sys_priority_level）"),
            // entity.customerservicecontractticket.priority
            new CultureLineSeedItem("entity.customerservicecontractticket.priority", "zh-HK", "优先级_hk", "优先级（字典 sys_priority_level）"),

            // entity.customerservicecontractticket.ticketstatus
            new CultureLineSeedItem("entity.customerservicecontractticket.ticketstatus", "en-US", "工单状态_us", "工单状态（字典 sys_ticket_status；0=新建，1=已分配，2=处理中，3=待确认，4=已完成，5=已关闭，6=已取消）"),
            // entity.customerservicecontractticket.ticketstatus
            new CultureLineSeedItem("entity.customerservicecontractticket.ticketstatus", "ja-JP", "工单状态_jp", "工单状态（字典 sys_ticket_status；0=新建，1=已分配，2=处理中，3=待确认，4=已完成，5=已关闭，6=已取消）"),
            // entity.customerservicecontractticket.ticketstatus
            new CultureLineSeedItem("entity.customerservicecontractticket.ticketstatus", "zh-CN", "工单状态", "工单状态（字典 sys_ticket_status；0=新建，1=已分配，2=处理中，3=待确认，4=已完成，5=已关闭，6=已取消）"),
            // entity.customerservicecontractticket.ticketstatus
            new CultureLineSeedItem("entity.customerservicecontractticket.ticketstatus", "zh-HK", "工单状态_hk", "工单状态（字典 sys_ticket_status；0=新建，1=已分配，2=处理中，3=待确认，4=已完成，5=已关闭，6=已取消）"),

            // entity.customerservicecontractticket.ticketsubject
            new CultureLineSeedItem("entity.customerservicecontractticket.ticketsubject", "en-US", "工单主题_us", "工单主题"),
            // entity.customerservicecontractticket.ticketsubject
            new CultureLineSeedItem("entity.customerservicecontractticket.ticketsubject", "ja-JP", "工单主题_jp", "工单主题"),
            // entity.customerservicecontractticket.ticketsubject
            new CultureLineSeedItem("entity.customerservicecontractticket.ticketsubject", "zh-CN", "工单主题", "工单主题"),
            // entity.customerservicecontractticket.ticketsubject
            new CultureLineSeedItem("entity.customerservicecontractticket.ticketsubject", "zh-HK", "工单主题_hk", "工单主题"),

            // entity.customerservicecontractticket.faultdescription
            new CultureLineSeedItem("entity.customerservicecontractticket.faultdescription", "en-US", "故障描述_us", "故障/问题描述"),
            // entity.customerservicecontractticket.faultdescription
            new CultureLineSeedItem("entity.customerservicecontractticket.faultdescription", "ja-JP", "故障描述_jp", "故障/问题描述"),
            // entity.customerservicecontractticket.faultdescription
            new CultureLineSeedItem("entity.customerservicecontractticket.faultdescription", "zh-CN", "故障描述", "故障/问题描述"),
            // entity.customerservicecontractticket.faultdescription
            new CultureLineSeedItem("entity.customerservicecontractticket.faultdescription", "zh-HK", "故障描述_hk", "故障/问题描述"),

            // entity.customerservicecontractticket.solutiondescription
            new CultureLineSeedItem("entity.customerservicecontractticket.solutiondescription", "en-US", "处理方案_us", "处理方案/解决说明"),
            // entity.customerservicecontractticket.solutiondescription
            new CultureLineSeedItem("entity.customerservicecontractticket.solutiondescription", "ja-JP", "处理方案_jp", "处理方案/解决说明"),
            // entity.customerservicecontractticket.solutiondescription
            new CultureLineSeedItem("entity.customerservicecontractticket.solutiondescription", "zh-CN", "处理方案", "处理方案/解决说明"),
            // entity.customerservicecontractticket.solutiondescription
            new CultureLineSeedItem("entity.customerservicecontractticket.solutiondescription", "zh-HK", "处理方案_hk", "处理方案/解决说明"),

            // entity.customerservicecontractticket.servicelocation
            new CultureLineSeedItem("entity.customerservicecontractticket.servicelocation", "en-US", "服务地点_us", "服务地点"),
            // entity.customerservicecontractticket.servicelocation
            new CultureLineSeedItem("entity.customerservicecontractticket.servicelocation", "ja-JP", "服务地点_jp", "服务地点"),
            // entity.customerservicecontractticket.servicelocation
            new CultureLineSeedItem("entity.customerservicecontractticket.servicelocation", "zh-CN", "服务地点", "服务地点"),
            // entity.customerservicecontractticket.servicelocation
            new CultureLineSeedItem("entity.customerservicecontractticket.servicelocation", "zh-HK", "服务地点_hk", "服务地点"),

            // entity.customerservicecontractticket.assignedemployeeid
            new CultureLineSeedItem("entity.customerservicecontractticket.assignedemployeeid", "en-US", "指派服务人员工ID_us", "指派服务人员工ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractticket.assignedemployeeid
            new CultureLineSeedItem("entity.customerservicecontractticket.assignedemployeeid", "ja-JP", "指派服务人员工ID_jp", "指派服务人员工ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractticket.assignedemployeeid
            new CultureLineSeedItem("entity.customerservicecontractticket.assignedemployeeid", "zh-CN", "指派服务人员工ID", "指派服务人员工ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractticket.assignedemployeeid
            new CultureLineSeedItem("entity.customerservicecontractticket.assignedemployeeid", "zh-HK", "指派服务人员工ID_hk", "指派服务人员工ID（序列化为string以避免Javascript精度问题）"),

            // entity.customerservicecontractticket.assignedemployeename
            new CultureLineSeedItem("entity.customerservicecontractticket.assignedemployeename", "en-US", "指派服务人员姓名_us", "指派服务人员姓名"),
            // entity.customerservicecontractticket.assignedemployeename
            new CultureLineSeedItem("entity.customerservicecontractticket.assignedemployeename", "ja-JP", "指派服务人员姓名_jp", "指派服务人员姓名"),
            // entity.customerservicecontractticket.assignedemployeename
            new CultureLineSeedItem("entity.customerservicecontractticket.assignedemployeename", "zh-CN", "指派服务人员姓名", "指派服务人员姓名"),
            // entity.customerservicecontractticket.assignedemployeename
            new CultureLineSeedItem("entity.customerservicecontractticket.assignedemployeename", "zh-HK", "指派服务人员姓名_hk", "指派服务人员姓名"),

            // entity.customerservicecontractticket.scheduledstarttime
            new CultureLineSeedItem("entity.customerservicecontractticket.scheduledstarttime", "en-US", "计划开始时间_us", "计划开始时间"),
            // entity.customerservicecontractticket.scheduledstarttime
            new CultureLineSeedItem("entity.customerservicecontractticket.scheduledstarttime", "ja-JP", "计划开始时间_jp", "计划开始时间"),
            // entity.customerservicecontractticket.scheduledstarttime
            new CultureLineSeedItem("entity.customerservicecontractticket.scheduledstarttime", "zh-CN", "计划开始时间", "计划开始时间"),
            // entity.customerservicecontractticket.scheduledstarttime
            new CultureLineSeedItem("entity.customerservicecontractticket.scheduledstarttime", "zh-HK", "计划开始时间_hk", "计划开始时间"),

            // entity.customerservicecontractticket.scheduledendtime
            new CultureLineSeedItem("entity.customerservicecontractticket.scheduledendtime", "en-US", "计划结束时间_us", "计划结束时间"),
            // entity.customerservicecontractticket.scheduledendtime
            new CultureLineSeedItem("entity.customerservicecontractticket.scheduledendtime", "ja-JP", "计划结束时间_jp", "计划结束时间"),
            // entity.customerservicecontractticket.scheduledendtime
            new CultureLineSeedItem("entity.customerservicecontractticket.scheduledendtime", "zh-CN", "计划结束时间", "计划结束时间"),
            // entity.customerservicecontractticket.scheduledendtime
            new CultureLineSeedItem("entity.customerservicecontractticket.scheduledendtime", "zh-HK", "计划结束时间_hk", "计划结束时间"),

            // entity.customerservicecontractticket.actualstarttime
            new CultureLineSeedItem("entity.customerservicecontractticket.actualstarttime", "en-US", "实际开始时间_us", "实际开始时间"),
            // entity.customerservicecontractticket.actualstarttime
            new CultureLineSeedItem("entity.customerservicecontractticket.actualstarttime", "ja-JP", "实际开始时间_jp", "实际开始时间"),
            // entity.customerservicecontractticket.actualstarttime
            new CultureLineSeedItem("entity.customerservicecontractticket.actualstarttime", "zh-CN", "实际开始时间", "实际开始时间"),
            // entity.customerservicecontractticket.actualstarttime
            new CultureLineSeedItem("entity.customerservicecontractticket.actualstarttime", "zh-HK", "实际开始时间_hk", "实际开始时间"),

            // entity.customerservicecontractticket.actualendtime
            new CultureLineSeedItem("entity.customerservicecontractticket.actualendtime", "en-US", "实际结束时间_us", "实际结束时间"),
            // entity.customerservicecontractticket.actualendtime
            new CultureLineSeedItem("entity.customerservicecontractticket.actualendtime", "ja-JP", "实际结束时间_jp", "实际结束时间"),
            // entity.customerservicecontractticket.actualendtime
            new CultureLineSeedItem("entity.customerservicecontractticket.actualendtime", "zh-CN", "实际结束时间", "实际结束时间"),
            // entity.customerservicecontractticket.actualendtime
            new CultureLineSeedItem("entity.customerservicecontractticket.actualendtime", "zh-HK", "实际结束时间_hk", "实际结束时间"),

            // entity.customerservicecontractticket.acceptanceresult
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptanceresult", "en-US", "验收结果_us", "验收结果（0=不合格，1=合格，2=部分合格）"),
            // entity.customerservicecontractticket.acceptanceresult
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptanceresult", "ja-JP", "验收结果_jp", "验收结果（0=不合格，1=合格，2=部分合格）"),
            // entity.customerservicecontractticket.acceptanceresult
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptanceresult", "zh-CN", "验收结果", "验收结果（0=不合格，1=合格，2=部分合格）"),
            // entity.customerservicecontractticket.acceptanceresult
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptanceresult", "zh-HK", "验收结果_hk", "验收结果（0=不合格，1=合格，2=部分合格）"),

            // entity.customerservicecontractticket.acceptedbyemployeeid
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedbyemployeeid", "en-US", "验收人员工ID_us", "验收人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.customerservicecontractticket.acceptedbyemployeeid
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedbyemployeeid", "ja-JP", "验收人员工ID_jp", "验收人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.customerservicecontractticket.acceptedbyemployeeid
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedbyemployeeid", "zh-CN", "验收人员工ID", "验收人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.customerservicecontractticket.acceptedbyemployeeid
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedbyemployeeid", "zh-HK", "验收人员工ID_hk", "验收人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.customerservicecontractticket.acceptedbyemployeename
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedbyemployeename", "en-US", "验收人名称_us", "验收人名称（冗余：按 AcceptedByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.customerservicecontractticket.acceptedbyemployeename
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedbyemployeename", "ja-JP", "验收人名称_jp", "验收人名称（冗余：按 AcceptedByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.customerservicecontractticket.acceptedbyemployeename
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedbyemployeename", "zh-CN", "验收人名称", "验收人名称（冗余：按 AcceptedByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.customerservicecontractticket.acceptedbyemployeename
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedbyemployeename", "zh-HK", "验收人名称_hk", "验收人名称（冗余：按 AcceptedByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.customerservicecontractticket.acceptedat
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedat", "en-US", "验收时间_us", "验收时间"),
            // entity.customerservicecontractticket.acceptedat
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedat", "ja-JP", "验收时间_jp", "验收时间"),
            // entity.customerservicecontractticket.acceptedat
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedat", "zh-CN", "验收时间", "验收时间"),
            // entity.customerservicecontractticket.acceptedat
            new CultureLineSeedItem("entity.customerservicecontractticket.acceptedat", "zh-HK", "验收时间_hk", "验收时间"),

            // entity.customerservicecontractticket.sortorder
            new CultureLineSeedItem("entity.customerservicecontractticket.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractticket.sortorder
            new CultureLineSeedItem("entity.customerservicecontractticket.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractticket.sortorder
            new CultureLineSeedItem("entity.customerservicecontractticket.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractticket.sortorder
            new CultureLineSeedItem("entity.customerservicecontractticket.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.customerservicecontractticket.customerservicecontractrequest
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractrequest", "en-US", "关联服务请求_us", "关联服务请求"),
            // entity.customerservicecontractticket.customerservicecontractrequest
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractrequest", "ja-JP", "关联服务请求_jp", "关联服务请求"),
            // entity.customerservicecontractticket.customerservicecontractrequest
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractrequest", "zh-CN", "关联服务请求", "关联服务请求"),
            // entity.customerservicecontractticket.customerservicecontractrequest
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractrequest", "zh-HK", "关联服务请求_hk", "关联服务请求"),

            // entity.customerservicecontractticket.customerservicecontractorder
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractorder", "en-US", "关联服务订单_us", "关联服务订单"),
            // entity.customerservicecontractticket.customerservicecontractorder
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractorder", "ja-JP", "关联服务订单_jp", "关联服务订单"),
            // entity.customerservicecontractticket.customerservicecontractorder
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractorder", "zh-CN", "关联服务订单", "关联服务订单"),
            // entity.customerservicecontractticket.customerservicecontractorder
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractorder", "zh-HK", "关联服务订单_hk", "关联服务订单"),

            // entity.customerservicecontractticket.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractheader", "en-US", "关联服务合同_us", "关联服务合同"),
            // entity.customerservicecontractticket.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractheader", "ja-JP", "关联服务合同_jp", "关联服务合同"),
            // entity.customerservicecontractticket.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractheader", "zh-CN", "关联服务合同", "关联服务合同"),
            // entity.customerservicecontractticket.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractticket.customerservicecontractheader", "zh-HK", "关联服务合同_hk", "关联服务合同"),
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
        cultureLine.ResourceGroup = "CustomerService";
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
