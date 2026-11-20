// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.CustomerService
// 文件名称：TaktCustomerServiceContractOrderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：CustomerServiceContractOrder 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCustomerServiceContractOrder 实体国际化翻译种子（键前缀 entity.customerservicecontractorder.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCustomerServiceContractOrderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCustomerServiceContractOrder 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 customerservicecontractorder 实体翻译...", tenantCode);

        foreach (var item in GetCustomerServiceContractOrderTranslations())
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

        TaktLogger.Information("TaktCustomerServiceContractOrder 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCustomerServiceContractOrder 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.customerservicecontractorder._self / entity.customerservicecontractorder.{{field}}；ResourceGroup=CustomerService；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCustomerServiceContractOrderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.customerservicecontractorder._self
            new CultureLineSeedItem("entity.customerservicecontractorder._self", "en-US", "Customer Service Contract Order Information_us", "实体名称"),
            // entity.customerservicecontractorder._self
            new CultureLineSeedItem("entity.customerservicecontractorder._self", "ja-JP", "服务订单信息_jp", "实体名称"),
            // entity.customerservicecontractorder._self
            new CultureLineSeedItem("entity.customerservicecontractorder._self", "zh-CN", "服务订单信息", "实体名称"),
            // entity.customerservicecontractorder._self
            new CultureLineSeedItem("entity.customerservicecontractorder._self", "zh-HK", "服务订单信息_hk", "实体名称"),

            // entity.customerservicecontractorder.serviceordercode
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceordercode", "en-US", "服务订单编码_us", "服务订单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务订单编码规则生成并展示，非手输；单据类型菜单：服务订单）"),
            // entity.customerservicecontractorder.serviceordercode
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceordercode", "ja-JP", "服务订单编码_jp", "服务订单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务订单编码规则生成并展示，非手输；单据类型菜单：服务订单）"),
            // entity.customerservicecontractorder.serviceordercode
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceordercode", "zh-CN", "服务订单编码", "服务订单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务订单编码规则生成并展示，非手输；单据类型菜单：服务订单）"),
            // entity.customerservicecontractorder.serviceordercode
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceordercode", "zh-HK", "服务订单编码_hk", "服务订单编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务订单编码规则生成并展示，非手输；单据类型菜单：服务订单）"),

            // entity.customerservicecontractorder.clientcode
            new CultureLineSeedItem("entity.customerservicecontractorder.clientcode", "en-US", "客户端编码_us", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractorder.clientcode
            new CultureLineSeedItem("entity.customerservicecontractorder.clientcode", "ja-JP", "客户端编码_jp", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractorder.clientcode
            new CultureLineSeedItem("entity.customerservicecontractorder.clientcode", "zh-CN", "客户端编码", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractorder.clientcode
            new CultureLineSeedItem("entity.customerservicecontractorder.clientcode", "zh-HK", "客户端编码_hk", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),

            // entity.customerservicecontractorder.clientname1
            new CultureLineSeedItem("entity.customerservicecontractorder.clientname1", "en-US", "客户端名称1_us", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),
            // entity.customerservicecontractorder.clientname1
            new CultureLineSeedItem("entity.customerservicecontractorder.clientname1", "ja-JP", "客户端名称1_jp", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),
            // entity.customerservicecontractorder.clientname1
            new CultureLineSeedItem("entity.customerservicecontractorder.clientname1", "zh-CN", "客户端名称1", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),
            // entity.customerservicecontractorder.clientname1
            new CultureLineSeedItem("entity.customerservicecontractorder.clientname1", "zh-HK", "客户端名称1_hk", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),

            // entity.customerservicecontractorder.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractheaderid", "en-US", "服务合同主表ID_us", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),
            // entity.customerservicecontractorder.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractheaderid", "ja-JP", "服务合同主表ID_jp", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),
            // entity.customerservicecontractorder.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractheaderid", "zh-CN", "服务合同主表ID", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),
            // entity.customerservicecontractorder.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractheaderid", "zh-HK", "服务合同主表ID_hk", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),

            // entity.customerservicecontractorder.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractorder.servicecontractcode", "en-US", "服务合同编码_us", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),
            // entity.customerservicecontractorder.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractorder.servicecontractcode", "ja-JP", "服务合同编码_jp", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),
            // entity.customerservicecontractorder.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractorder.servicecontractcode", "zh-CN", "服务合同编码", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),
            // entity.customerservicecontractorder.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractorder.servicecontractcode", "zh-HK", "服务合同编码_hk", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),

            // entity.customerservicecontractorder.customerservicecontractrequestid
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractrequestid", "en-US", "关联服务请求ID_us", "关联服务请求ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractorder.customerservicecontractrequestid
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractrequestid", "ja-JP", "关联服务请求ID_jp", "关联服务请求ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractorder.customerservicecontractrequestid
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractrequestid", "zh-CN", "关联服务请求ID", "关联服务请求ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractorder.customerservicecontractrequestid
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractrequestid", "zh-HK", "关联服务请求ID_hk", "关联服务请求ID（序列化为string以避免Javascript精度问题）"),

            // entity.customerservicecontractorder.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractorder.servicerequestcode", "en-US", "关联服务请求单号_us", "关联服务请求单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customerservicecontractorder.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractorder.servicerequestcode", "ja-JP", "关联服务请求单号_jp", "关联服务请求单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customerservicecontractorder.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractorder.servicerequestcode", "zh-CN", "关联服务请求单号", "关联服务请求单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customerservicecontractorder.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractorder.servicerequestcode", "zh-HK", "关联服务请求单号_hk", "关联服务请求单号（冗余：按对应 Id 取主数据名称联动）"),

            // entity.customerservicecontractorder.orderdate
            new CultureLineSeedItem("entity.customerservicecontractorder.orderdate", "en-US", "订单日期_us", "订单日期"),
            // entity.customerservicecontractorder.orderdate
            new CultureLineSeedItem("entity.customerservicecontractorder.orderdate", "ja-JP", "订单日期_jp", "订单日期"),
            // entity.customerservicecontractorder.orderdate
            new CultureLineSeedItem("entity.customerservicecontractorder.orderdate", "zh-CN", "订单日期", "订单日期"),
            // entity.customerservicecontractorder.orderdate
            new CultureLineSeedItem("entity.customerservicecontractorder.orderdate", "zh-HK", "订单日期_hk", "订单日期"),

            // entity.customerservicecontractorder.ordertype
            new CultureLineSeedItem("entity.customerservicecontractorder.ordertype", "en-US", "订单类型_us", "订单类型（字典 logistics_order_type；字典组 DictGroup=CS；0=现场服务 1=远程支持 2=备件更换 3=安装调试 4=其他）"),
            // entity.customerservicecontractorder.ordertype
            new CultureLineSeedItem("entity.customerservicecontractorder.ordertype", "ja-JP", "订单类型_jp", "订单类型（字典 logistics_order_type；字典组 DictGroup=CS；0=现场服务 1=远程支持 2=备件更换 3=安装调试 4=其他）"),
            // entity.customerservicecontractorder.ordertype
            new CultureLineSeedItem("entity.customerservicecontractorder.ordertype", "zh-CN", "订单类型", "订单类型（字典 logistics_order_type；字典组 DictGroup=CS；0=现场服务 1=远程支持 2=备件更换 3=安装调试 4=其他）"),
            // entity.customerservicecontractorder.ordertype
            new CultureLineSeedItem("entity.customerservicecontractorder.ordertype", "zh-HK", "订单类型_hk", "订单类型（字典 logistics_order_type；字典组 DictGroup=CS；0=现场服务 1=远程支持 2=备件更换 3=安装调试 4=其他）"),

            // entity.customerservicecontractorder.orderstatus
            new CultureLineSeedItem("entity.customerservicecontractorder.orderstatus", "en-US", "订单状态_us", "订单状态（字典 logistics_order_status；字典组 DictGroup=CS；0=草稿 1=已确认 2=执行中 3=已完成 4=已结算 5=已取消）"),
            // entity.customerservicecontractorder.orderstatus
            new CultureLineSeedItem("entity.customerservicecontractorder.orderstatus", "ja-JP", "订单状态_jp", "订单状态（字典 logistics_order_status；字典组 DictGroup=CS；0=草稿 1=已确认 2=执行中 3=已完成 4=已结算 5=已取消）"),
            // entity.customerservicecontractorder.orderstatus
            new CultureLineSeedItem("entity.customerservicecontractorder.orderstatus", "zh-CN", "订单状态", "订单状态（字典 logistics_order_status；字典组 DictGroup=CS；0=草稿 1=已确认 2=执行中 3=已完成 4=已结算 5=已取消）"),
            // entity.customerservicecontractorder.orderstatus
            new CultureLineSeedItem("entity.customerservicecontractorder.orderstatus", "zh-HK", "订单状态_hk", "订单状态（字典 logistics_order_status；字典组 DictGroup=CS；0=草稿 1=已确认 2=执行中 3=已完成 4=已结算 5=已取消）"),

            // entity.customerservicecontractorder.totalamount
            new CultureLineSeedItem("entity.customerservicecontractorder.totalamount", "en-US", "订单总金额_us", "订单总金额"),
            // entity.customerservicecontractorder.totalamount
            new CultureLineSeedItem("entity.customerservicecontractorder.totalamount", "ja-JP", "订单总金额_jp", "订单总金额"),
            // entity.customerservicecontractorder.totalamount
            new CultureLineSeedItem("entity.customerservicecontractorder.totalamount", "zh-CN", "订单总金额", "订单总金额"),
            // entity.customerservicecontractorder.totalamount
            new CultureLineSeedItem("entity.customerservicecontractorder.totalamount", "zh-HK", "订单总金额_hk", "订单总金额"),

            // entity.customerservicecontractorder.discountamount
            new CultureLineSeedItem("entity.customerservicecontractorder.discountamount", "en-US", "折扣金额_us", "折扣金额"),
            // entity.customerservicecontractorder.discountamount
            new CultureLineSeedItem("entity.customerservicecontractorder.discountamount", "ja-JP", "折扣金额_jp", "折扣金额"),
            // entity.customerservicecontractorder.discountamount
            new CultureLineSeedItem("entity.customerservicecontractorder.discountamount", "zh-CN", "折扣金额", "折扣金额"),
            // entity.customerservicecontractorder.discountamount
            new CultureLineSeedItem("entity.customerservicecontractorder.discountamount", "zh-HK", "折扣金额_hk", "折扣金额"),

            // entity.customerservicecontractorder.taxamount
            new CultureLineSeedItem("entity.customerservicecontractorder.taxamount", "en-US", "税费_us", "税费"),
            // entity.customerservicecontractorder.taxamount
            new CultureLineSeedItem("entity.customerservicecontractorder.taxamount", "ja-JP", "税费_jp", "税费"),
            // entity.customerservicecontractorder.taxamount
            new CultureLineSeedItem("entity.customerservicecontractorder.taxamount", "zh-CN", "税费", "税费"),
            // entity.customerservicecontractorder.taxamount
            new CultureLineSeedItem("entity.customerservicecontractorder.taxamount", "zh-HK", "税费_hk", "税费"),

            // entity.customerservicecontractorder.actualamount
            new CultureLineSeedItem("entity.customerservicecontractorder.actualamount", "en-US", "订单实付金额_us", "订单实付金额"),
            // entity.customerservicecontractorder.actualamount
            new CultureLineSeedItem("entity.customerservicecontractorder.actualamount", "ja-JP", "订单实付金额_jp", "订单实付金额"),
            // entity.customerservicecontractorder.actualamount
            new CultureLineSeedItem("entity.customerservicecontractorder.actualamount", "zh-CN", "订单实付金额", "订单实付金额"),
            // entity.customerservicecontractorder.actualamount
            new CultureLineSeedItem("entity.customerservicecontractorder.actualamount", "zh-HK", "订单实付金额_hk", "订单实付金额"),

            // entity.customerservicecontractorder.currencycode
            new CultureLineSeedItem("entity.customerservicecontractorder.currencycode", "en-US", "结算币种代码_us", "结算币种代码"),
            // entity.customerservicecontractorder.currencycode
            new CultureLineSeedItem("entity.customerservicecontractorder.currencycode", "ja-JP", "结算币种代码_jp", "结算币种代码"),
            // entity.customerservicecontractorder.currencycode
            new CultureLineSeedItem("entity.customerservicecontractorder.currencycode", "zh-CN", "结算币种代码", "结算币种代码"),
            // entity.customerservicecontractorder.currencycode
            new CultureLineSeedItem("entity.customerservicecontractorder.currencycode", "zh-HK", "结算币种代码_hk", "结算币种代码"),

            // entity.customerservicecontractorder.plannedstartdate
            new CultureLineSeedItem("entity.customerservicecontractorder.plannedstartdate", "en-US", "计划开始日期_us", "计划开始日期"),
            // entity.customerservicecontractorder.plannedstartdate
            new CultureLineSeedItem("entity.customerservicecontractorder.plannedstartdate", "ja-JP", "计划开始日期_jp", "计划开始日期"),
            // entity.customerservicecontractorder.plannedstartdate
            new CultureLineSeedItem("entity.customerservicecontractorder.plannedstartdate", "zh-CN", "计划开始日期", "计划开始日期"),
            // entity.customerservicecontractorder.plannedstartdate
            new CultureLineSeedItem("entity.customerservicecontractorder.plannedstartdate", "zh-HK", "计划开始日期_hk", "计划开始日期"),

            // entity.customerservicecontractorder.plannedenddate
            new CultureLineSeedItem("entity.customerservicecontractorder.plannedenddate", "en-US", "计划结束日期_us", "计划结束日期"),
            // entity.customerservicecontractorder.plannedenddate
            new CultureLineSeedItem("entity.customerservicecontractorder.plannedenddate", "ja-JP", "计划结束日期_jp", "计划结束日期"),
            // entity.customerservicecontractorder.plannedenddate
            new CultureLineSeedItem("entity.customerservicecontractorder.plannedenddate", "zh-CN", "计划结束日期", "计划结束日期"),
            // entity.customerservicecontractorder.plannedenddate
            new CultureLineSeedItem("entity.customerservicecontractorder.plannedenddate", "zh-HK", "计划结束日期_hk", "计划结束日期"),

            // entity.customerservicecontractorder.actualstartdate
            new CultureLineSeedItem("entity.customerservicecontractorder.actualstartdate", "en-US", "实际开始日期_us", "实际开始日期"),
            // entity.customerservicecontractorder.actualstartdate
            new CultureLineSeedItem("entity.customerservicecontractorder.actualstartdate", "ja-JP", "实际开始日期_jp", "实际开始日期"),
            // entity.customerservicecontractorder.actualstartdate
            new CultureLineSeedItem("entity.customerservicecontractorder.actualstartdate", "zh-CN", "实际开始日期", "实际开始日期"),
            // entity.customerservicecontractorder.actualstartdate
            new CultureLineSeedItem("entity.customerservicecontractorder.actualstartdate", "zh-HK", "实际开始日期_hk", "实际开始日期"),

            // entity.customerservicecontractorder.actualenddate
            new CultureLineSeedItem("entity.customerservicecontractorder.actualenddate", "en-US", "实际结束日期_us", "实际结束日期"),
            // entity.customerservicecontractorder.actualenddate
            new CultureLineSeedItem("entity.customerservicecontractorder.actualenddate", "ja-JP", "实际结束日期_jp", "实际结束日期"),
            // entity.customerservicecontractorder.actualenddate
            new CultureLineSeedItem("entity.customerservicecontractorder.actualenddate", "zh-CN", "实际结束日期", "实际结束日期"),
            // entity.customerservicecontractorder.actualenddate
            new CultureLineSeedItem("entity.customerservicecontractorder.actualenddate", "zh-HK", "实际结束日期_hk", "实际结束日期"),

            // entity.customerservicecontractorder.serviceemployeeid
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceemployeeid", "en-US", "服务负责人员工ID_us", "服务负责人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.customerservicecontractorder.serviceemployeeid
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceemployeeid", "ja-JP", "服务负责人员工ID_jp", "服务负责人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.customerservicecontractorder.serviceemployeeid
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceemployeeid", "zh-CN", "服务负责人员工ID", "服务负责人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.customerservicecontractorder.serviceemployeeid
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceemployeeid", "zh-HK", "服务负责人员工ID_hk", "服务负责人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.customerservicecontractorder.serviceemployeename
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceemployeename", "en-US", "服务负责人名称_us", "服务负责人名称（冗余：按 ServiceEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.customerservicecontractorder.serviceemployeename
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceemployeename", "ja-JP", "服务负责人名称_jp", "服务负责人名称（冗余：按 ServiceEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.customerservicecontractorder.serviceemployeename
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceemployeename", "zh-CN", "服务负责人名称", "服务负责人名称（冗余：按 ServiceEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.customerservicecontractorder.serviceemployeename
            new CultureLineSeedItem("entity.customerservicecontractorder.serviceemployeename", "zh-HK", "服务负责人名称_hk", "服务负责人名称（冗余：按 ServiceEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.customerservicecontractorder.sortorder
            new CultureLineSeedItem("entity.customerservicecontractorder.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractorder.sortorder
            new CultureLineSeedItem("entity.customerservicecontractorder.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractorder.sortorder
            new CultureLineSeedItem("entity.customerservicecontractorder.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractorder.sortorder
            new CultureLineSeedItem("entity.customerservicecontractorder.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.customerservicecontractorder.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractheader", "en-US", "关联服务合同_us", "关联服务合同"),
            // entity.customerservicecontractorder.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractheader", "ja-JP", "关联服务合同_jp", "关联服务合同"),
            // entity.customerservicecontractorder.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractheader", "zh-CN", "关联服务合同", "关联服务合同"),
            // entity.customerservicecontractorder.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractheader", "zh-HK", "关联服务合同_hk", "关联服务合同"),

            // entity.customerservicecontractorder.customerservicecontractrequest
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractrequest", "en-US", "关联服务请求_us", "关联服务请求"),
            // entity.customerservicecontractorder.customerservicecontractrequest
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractrequest", "ja-JP", "关联服务请求_jp", "关联服务请求"),
            // entity.customerservicecontractorder.customerservicecontractrequest
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractrequest", "zh-CN", "关联服务请求", "关联服务请求"),
            // entity.customerservicecontractorder.customerservicecontractrequest
            new CultureLineSeedItem("entity.customerservicecontractorder.customerservicecontractrequest", "zh-HK", "关联服务请求_hk", "关联服务请求"),

            // entity.customerservicecontractorder.tickets
            new CultureLineSeedItem("entity.customerservicecontractorder.tickets", "en-US", "服务工单列表_us", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractOrderId）"),
            // entity.customerservicecontractorder.tickets
            new CultureLineSeedItem("entity.customerservicecontractorder.tickets", "ja-JP", "服务工单列表_jp", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractOrderId）"),
            // entity.customerservicecontractorder.tickets
            new CultureLineSeedItem("entity.customerservicecontractorder.tickets", "zh-CN", "服务工单列表", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractOrderId）"),
            // entity.customerservicecontractorder.tickets
            new CultureLineSeedItem("entity.customerservicecontractorder.tickets", "zh-HK", "服务工单列表_hk", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractOrderId）"),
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
