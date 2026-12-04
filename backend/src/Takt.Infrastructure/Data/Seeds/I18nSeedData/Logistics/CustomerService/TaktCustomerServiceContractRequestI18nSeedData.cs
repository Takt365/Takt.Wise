// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.CustomerService
// 文件名称：TaktCustomerServiceContractRequestI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCustomerServiceContractRequest 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCustomerServiceContractRequest 实体国际化翻译种子（键前缀 entity.customerservicecontractrequest.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCustomerServiceContractRequestI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCustomerServiceContractRequest 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 customerservicecontractrequest 实体翻译...", tenantCode);

        foreach (var item in GetCustomerServiceContractRequestTranslations())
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

        TaktLogger.Information("TaktCustomerServiceContractRequest 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCustomerServiceContractRequest 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.customerservicecontractrequest._self / entity.customerservicecontractrequest.{{field}}；ResourceGroup=CustomerService；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCustomerServiceContractRequestTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.customerservicecontractrequest._self
            new CultureLineSeedItem("entity.customerservicecontractrequest._self", "en-US", "Customer Service Contract Request Information_us", "实体名称"),
            // entity.customerservicecontractrequest._self
            new CultureLineSeedItem("entity.customerservicecontractrequest._self", "ja-JP", "服务请求信息_jp", "实体名称"),
            // entity.customerservicecontractrequest._self
            new CultureLineSeedItem("entity.customerservicecontractrequest._self", "zh-CN", "服务请求信息", "实体名称"),
            // entity.customerservicecontractrequest._self
            new CultureLineSeedItem("entity.customerservicecontractrequest._self", "zh-HK", "服务请求信息_hk", "实体名称"),

            // entity.customerservicecontractrequest.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.servicerequestcode", "en-US", "服务请求单号_us", "服务请求单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务请求单号规则生成并展示，非手输；单据类型菜单：服务请求）"),
            // entity.customerservicecontractrequest.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.servicerequestcode", "ja-JP", "服务请求单号_jp", "服务请求单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务请求单号规则生成并展示，非手输；单据类型菜单：服务请求）"),
            // entity.customerservicecontractrequest.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.servicerequestcode", "zh-CN", "服务请求单号", "服务请求单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务请求单号规则生成并展示，非手输；单据类型菜单：服务请求）"),
            // entity.customerservicecontractrequest.servicerequestcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.servicerequestcode", "zh-HK", "服务请求单号_hk", "服务请求单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务请求单号规则生成并展示，非手输；单据类型菜单：服务请求）"),

            // entity.customerservicecontractrequest.clientcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.clientcode", "en-US", "客户端编码_us", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractrequest.clientcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.clientcode", "ja-JP", "客户端编码_jp", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractrequest.clientcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.clientcode", "zh-CN", "客户端编码", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractrequest.clientcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.clientcode", "zh-HK", "客户端编码_hk", "客户端编码（冗余：按合同 CustomerServiceContractHeader.ClientCode 联动；选项 TaktClients/options；DictValue=ClientCode）"),

            // entity.customerservicecontractrequest.clientname1
            new CultureLineSeedItem("entity.customerservicecontractrequest.clientname1", "en-US", "客户端名称1_us", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),
            // entity.customerservicecontractrequest.clientname1
            new CultureLineSeedItem("entity.customerservicecontractrequest.clientname1", "ja-JP", "客户端名称1_jp", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),
            // entity.customerservicecontractrequest.clientname1
            new CultureLineSeedItem("entity.customerservicecontractrequest.clientname1", "zh-CN", "客户端名称1", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),
            // entity.customerservicecontractrequest.clientname1
            new CultureLineSeedItem("entity.customerservicecontractrequest.clientname1", "zh-HK", "客户端名称1_hk", "客户端名称1（冗余：按合同 CustomerServiceContractHeader.ClientName1 联动）"),

            // entity.customerservicecontractrequest.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractrequest.customerservicecontractheaderid", "en-US", "服务合同主表ID_us", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),
            // entity.customerservicecontractrequest.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractrequest.customerservicecontractheaderid", "ja-JP", "服务合同主表ID_jp", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),
            // entity.customerservicecontractrequest.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractrequest.customerservicecontractheaderid", "zh-CN", "服务合同主表ID", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),
            // entity.customerservicecontractrequest.customerservicecontractheaderid
            new CultureLineSeedItem("entity.customerservicecontractrequest.customerservicecontractheaderid", "zh-HK", "服务合同主表ID_hk", "服务合同主表 ID（选项 TaktCustomerServiceContractHeaders/options；DictValue=Id；业务按合同展开）"),

            // entity.customerservicecontractrequest.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.servicecontractcode", "en-US", "服务合同编码_us", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),
            // entity.customerservicecontractrequest.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.servicecontractcode", "ja-JP", "服务合同编码_jp", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),
            // entity.customerservicecontractrequest.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.servicecontractcode", "zh-CN", "服务合同编码", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),
            // entity.customerservicecontractrequest.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractrequest.servicecontractcode", "zh-HK", "服务合同编码_hk", "服务合同编码（冗余：按 CustomerServiceContractHeaderId 取 ServiceContractCode 联动）"),

            // entity.customerservicecontractrequest.requestdate
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestdate", "en-US", "请求日期_us", "请求日期"),
            // entity.customerservicecontractrequest.requestdate
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestdate", "ja-JP", "请求日期_jp", "请求日期"),
            // entity.customerservicecontractrequest.requestdate
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestdate", "zh-CN", "请求日期", "请求日期"),
            // entity.customerservicecontractrequest.requestdate
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestdate", "zh-HK", "请求日期_hk", "请求日期"),

            // entity.customerservicecontractrequest.expectedservicedate
            new CultureLineSeedItem("entity.customerservicecontractrequest.expectedservicedate", "en-US", "期望服务日期_us", "期望服务日期"),
            // entity.customerservicecontractrequest.expectedservicedate
            new CultureLineSeedItem("entity.customerservicecontractrequest.expectedservicedate", "ja-JP", "期望服务日期_jp", "期望服务日期"),
            // entity.customerservicecontractrequest.expectedservicedate
            new CultureLineSeedItem("entity.customerservicecontractrequest.expectedservicedate", "zh-CN", "期望服务日期", "期望服务日期"),
            // entity.customerservicecontractrequest.expectedservicedate
            new CultureLineSeedItem("entity.customerservicecontractrequest.expectedservicedate", "zh-HK", "期望服务日期_hk", "期望服务日期"),

            // entity.customerservicecontractrequest.requesttype
            new CultureLineSeedItem("entity.customerservicecontractrequest.requesttype", "en-US", "请求类型_us", "请求类型（字典 logistics_request_type；字典组 DictGroup=CS；0=咨询 1=报修 2=投诉 3=安装 4=巡检 5=其他）"),
            // entity.customerservicecontractrequest.requesttype
            new CultureLineSeedItem("entity.customerservicecontractrequest.requesttype", "ja-JP", "请求类型_jp", "请求类型（字典 logistics_request_type；字典组 DictGroup=CS；0=咨询 1=报修 2=投诉 3=安装 4=巡检 5=其他）"),
            // entity.customerservicecontractrequest.requesttype
            new CultureLineSeedItem("entity.customerservicecontractrequest.requesttype", "zh-CN", "请求类型", "请求类型（字典 logistics_request_type；字典组 DictGroup=CS；0=咨询 1=报修 2=投诉 3=安装 4=巡检 5=其他）"),
            // entity.customerservicecontractrequest.requesttype
            new CultureLineSeedItem("entity.customerservicecontractrequest.requesttype", "zh-HK", "请求类型_hk", "请求类型（字典 logistics_request_type；字典组 DictGroup=CS；0=咨询 1=报修 2=投诉 3=安装 4=巡检 5=其他）"),

            // entity.customerservicecontractrequest.sourcechannel
            new CultureLineSeedItem("entity.customerservicecontractrequest.sourcechannel", "en-US", "请求来源_us", "请求来源（字典 logistics_source_channel；字典组 DictGroup=CS；0=电话 1=邮件 2=门户 3=现场 4=其他）"),
            // entity.customerservicecontractrequest.sourcechannel
            new CultureLineSeedItem("entity.customerservicecontractrequest.sourcechannel", "ja-JP", "请求来源_jp", "请求来源（字典 logistics_source_channel；字典组 DictGroup=CS；0=电话 1=邮件 2=门户 3=现场 4=其他）"),
            // entity.customerservicecontractrequest.sourcechannel
            new CultureLineSeedItem("entity.customerservicecontractrequest.sourcechannel", "zh-CN", "请求来源", "请求来源（字典 logistics_source_channel；字典组 DictGroup=CS；0=电话 1=邮件 2=门户 3=现场 4=其他）"),
            // entity.customerservicecontractrequest.sourcechannel
            new CultureLineSeedItem("entity.customerservicecontractrequest.sourcechannel", "zh-HK", "请求来源_hk", "请求来源（字典 logistics_source_channel；字典组 DictGroup=CS；0=电话 1=邮件 2=门户 3=现场 4=其他）"),

            // entity.customerservicecontractrequest.priority
            new CultureLineSeedItem("entity.customerservicecontractrequest.priority", "en-US", "优先级_us", "优先级（字典 sys_priority_level）"),
            // entity.customerservicecontractrequest.priority
            new CultureLineSeedItem("entity.customerservicecontractrequest.priority", "ja-JP", "优先级_jp", "优先级（字典 sys_priority_level）"),
            // entity.customerservicecontractrequest.priority
            new CultureLineSeedItem("entity.customerservicecontractrequest.priority", "zh-CN", "优先级", "优先级（字典 sys_priority_level）"),
            // entity.customerservicecontractrequest.priority
            new CultureLineSeedItem("entity.customerservicecontractrequest.priority", "zh-HK", "优先级_hk", "优先级（字典 sys_priority_level）"),

            // entity.customerservicecontractrequest.requeststatus
            new CultureLineSeedItem("entity.customerservicecontractrequest.requeststatus", "en-US", "请求状态_us", "请求状态（字典 logistics_request_status；字典组 DictGroup=CS；0=草稿 1=已提交 2=处理中 3=已完成 4=已关闭 5=已取消）"),
            // entity.customerservicecontractrequest.requeststatus
            new CultureLineSeedItem("entity.customerservicecontractrequest.requeststatus", "ja-JP", "请求状态_jp", "请求状态（字典 logistics_request_status；字典组 DictGroup=CS；0=草稿 1=已提交 2=处理中 3=已完成 4=已关闭 5=已取消）"),
            // entity.customerservicecontractrequest.requeststatus
            new CultureLineSeedItem("entity.customerservicecontractrequest.requeststatus", "zh-CN", "请求状态", "请求状态（字典 logistics_request_status；字典组 DictGroup=CS；0=草稿 1=已提交 2=处理中 3=已完成 4=已关闭 5=已取消）"),
            // entity.customerservicecontractrequest.requeststatus
            new CultureLineSeedItem("entity.customerservicecontractrequest.requeststatus", "zh-HK", "请求状态_hk", "请求状态（字典 logistics_request_status；字典组 DictGroup=CS；0=草稿 1=已提交 2=处理中 3=已完成 4=已关闭 5=已取消）"),

            // entity.customerservicecontractrequest.requestsubject
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestsubject", "en-US", "请求主题_us", "请求主题"),
            // entity.customerservicecontractrequest.requestsubject
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestsubject", "ja-JP", "请求主题_jp", "请求主题"),
            // entity.customerservicecontractrequest.requestsubject
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestsubject", "zh-CN", "请求主题", "请求主题"),
            // entity.customerservicecontractrequest.requestsubject
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestsubject", "zh-HK", "请求主题_hk", "请求主题"),

            // entity.customerservicecontractrequest.requestdescription
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestdescription", "en-US", "请求描述_us", "请求描述"),
            // entity.customerservicecontractrequest.requestdescription
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestdescription", "ja-JP", "请求描述_jp", "请求描述"),
            // entity.customerservicecontractrequest.requestdescription
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestdescription", "zh-CN", "请求描述", "请求描述"),
            // entity.customerservicecontractrequest.requestdescription
            new CultureLineSeedItem("entity.customerservicecontractrequest.requestdescription", "zh-HK", "请求描述_hk", "请求描述"),

            // entity.customerservicecontractrequest.contactperson
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactperson", "en-US", "联系人_us", "联系人"),
            // entity.customerservicecontractrequest.contactperson
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactperson", "ja-JP", "联系人_jp", "联系人"),
            // entity.customerservicecontractrequest.contactperson
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactperson", "zh-CN", "联系人", "联系人"),
            // entity.customerservicecontractrequest.contactperson
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactperson", "zh-HK", "联系人_hk", "联系人"),

            // entity.customerservicecontractrequest.contactphone
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactphone", "en-US", "联系电话_us", "联系电话"),
            // entity.customerservicecontractrequest.contactphone
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactphone", "ja-JP", "联系电话_jp", "联系电话"),
            // entity.customerservicecontractrequest.contactphone
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactphone", "zh-CN", "联系电话", "联系电话"),
            // entity.customerservicecontractrequest.contactphone
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactphone", "zh-HK", "联系电话_hk", "联系电话"),

            // entity.customerservicecontractrequest.contactemail
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactemail", "en-US", "联系邮箱_us", "联系邮箱"),
            // entity.customerservicecontractrequest.contactemail
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactemail", "ja-JP", "联系邮箱_jp", "联系邮箱"),
            // entity.customerservicecontractrequest.contactemail
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactemail", "zh-CN", "联系邮箱", "联系邮箱"),
            // entity.customerservicecontractrequest.contactemail
            new CultureLineSeedItem("entity.customerservicecontractrequest.contactemail", "zh-HK", "联系邮箱_hk", "联系邮箱"),

            // entity.customerservicecontractrequest.serviceaddress
            new CultureLineSeedItem("entity.customerservicecontractrequest.serviceaddress", "en-US", "服务地址_us", "服务地址"),
            // entity.customerservicecontractrequest.serviceaddress
            new CultureLineSeedItem("entity.customerservicecontractrequest.serviceaddress", "ja-JP", "服务地址_jp", "服务地址"),
            // entity.customerservicecontractrequest.serviceaddress
            new CultureLineSeedItem("entity.customerservicecontractrequest.serviceaddress", "zh-CN", "服务地址", "服务地址"),
            // entity.customerservicecontractrequest.serviceaddress
            new CultureLineSeedItem("entity.customerservicecontractrequest.serviceaddress", "zh-HK", "服务地址_hk", "服务地址"),

            // entity.customerservicecontractrequest.assignedemployeeid
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedemployeeid", "en-US", "受理人员工ID_us", "受理人员工ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractrequest.assignedemployeeid
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedemployeeid", "ja-JP", "受理人员工ID_jp", "受理人员工ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractrequest.assignedemployeeid
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedemployeeid", "zh-CN", "受理人员工ID", "受理人员工ID（序列化为string以避免Javascript精度问题）"),
            // entity.customerservicecontractrequest.assignedemployeeid
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedemployeeid", "zh-HK", "受理人员工ID_hk", "受理人员工ID（序列化为string以避免Javascript精度问题）"),

            // entity.customerservicecontractrequest.assignedemployeename
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedemployeename", "en-US", "受理人姓名_us", "受理人姓名"),
            // entity.customerservicecontractrequest.assignedemployeename
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedemployeename", "ja-JP", "受理人姓名_jp", "受理人姓名"),
            // entity.customerservicecontractrequest.assignedemployeename
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedemployeename", "zh-CN", "受理人姓名", "受理人姓名"),
            // entity.customerservicecontractrequest.assignedemployeename
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedemployeename", "zh-HK", "受理人姓名_hk", "受理人姓名"),

            // entity.customerservicecontractrequest.assignedat
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedat", "en-US", "受理时间_us", "受理时间"),
            // entity.customerservicecontractrequest.assignedat
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedat", "ja-JP", "受理时间_jp", "受理时间"),
            // entity.customerservicecontractrequest.assignedat
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedat", "zh-CN", "受理时间", "受理时间"),
            // entity.customerservicecontractrequest.assignedat
            new CultureLineSeedItem("entity.customerservicecontractrequest.assignedat", "zh-HK", "受理时间_hk", "受理时间"),

            // entity.customerservicecontractrequest.closedat
            new CultureLineSeedItem("entity.customerservicecontractrequest.closedat", "en-US", "关闭时间_us", "关闭时间"),
            // entity.customerservicecontractrequest.closedat
            new CultureLineSeedItem("entity.customerservicecontractrequest.closedat", "ja-JP", "关闭时间_jp", "关闭时间"),
            // entity.customerservicecontractrequest.closedat
            new CultureLineSeedItem("entity.customerservicecontractrequest.closedat", "zh-CN", "关闭时间", "关闭时间"),
            // entity.customerservicecontractrequest.closedat
            new CultureLineSeedItem("entity.customerservicecontractrequest.closedat", "zh-HK", "关闭时间_hk", "关闭时间"),

            // entity.customerservicecontractrequest.sortorder
            new CultureLineSeedItem("entity.customerservicecontractrequest.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractrequest.sortorder
            new CultureLineSeedItem("entity.customerservicecontractrequest.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractrequest.sortorder
            new CultureLineSeedItem("entity.customerservicecontractrequest.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractrequest.sortorder
            new CultureLineSeedItem("entity.customerservicecontractrequest.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.customerservicecontractrequest.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractrequest.customerservicecontractheader", "en-US", "关联服务合同_us", "关联服务合同"),
            // entity.customerservicecontractrequest.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractrequest.customerservicecontractheader", "ja-JP", "关联服务合同_jp", "关联服务合同"),
            // entity.customerservicecontractrequest.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractrequest.customerservicecontractheader", "zh-CN", "关联服务合同", "关联服务合同"),
            // entity.customerservicecontractrequest.customerservicecontractheader
            new CultureLineSeedItem("entity.customerservicecontractrequest.customerservicecontractheader", "zh-HK", "关联服务合同_hk", "关联服务合同"),

            // entity.customerservicecontractrequest.serviceorders
            new CultureLineSeedItem("entity.customerservicecontractrequest.serviceorders", "en-US", "关联服务订单列表_us", "关联服务订单列表（外键在子表 TaktCustomerServiceContractOrder.CustomerServiceContractRequestId）"),
            // entity.customerservicecontractrequest.serviceorders
            new CultureLineSeedItem("entity.customerservicecontractrequest.serviceorders", "ja-JP", "关联服务订单列表_jp", "关联服务订单列表（外键在子表 TaktCustomerServiceContractOrder.CustomerServiceContractRequestId）"),
            // entity.customerservicecontractrequest.serviceorders
            new CultureLineSeedItem("entity.customerservicecontractrequest.serviceorders", "zh-CN", "关联服务订单列表", "关联服务订单列表（外键在子表 TaktCustomerServiceContractOrder.CustomerServiceContractRequestId）"),
            // entity.customerservicecontractrequest.serviceorders
            new CultureLineSeedItem("entity.customerservicecontractrequest.serviceorders", "zh-HK", "关联服务订单列表_hk", "关联服务订单列表（外键在子表 TaktCustomerServiceContractOrder.CustomerServiceContractRequestId）"),

            // entity.customerservicecontractrequest.tickets
            new CultureLineSeedItem("entity.customerservicecontractrequest.tickets", "en-US", "服务工单列表_us", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractRequestId）"),
            // entity.customerservicecontractrequest.tickets
            new CultureLineSeedItem("entity.customerservicecontractrequest.tickets", "ja-JP", "服务工单列表_jp", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractRequestId）"),
            // entity.customerservicecontractrequest.tickets
            new CultureLineSeedItem("entity.customerservicecontractrequest.tickets", "zh-CN", "服务工单列表", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractRequestId）"),
            // entity.customerservicecontractrequest.tickets
            new CultureLineSeedItem("entity.customerservicecontractrequest.tickets", "zh-HK", "服务工单列表_hk", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractRequestId）"),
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
