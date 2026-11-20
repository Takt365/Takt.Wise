// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.CustomerService
// 文件名称：TaktCustomerServiceContractHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：CustomerServiceContractHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCustomerServiceContractHeader 实体国际化翻译种子（键前缀 entity.customerservicecontractheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCustomerServiceContractHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCustomerServiceContractHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 customerservicecontractheader 实体翻译...", tenantCode);

        foreach (var item in GetCustomerServiceContractHeaderTranslations())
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

        TaktLogger.Information("TaktCustomerServiceContractHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCustomerServiceContractHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.customerservicecontractheader._self / entity.customerservicecontractheader.{{field}}；ResourceGroup=CustomerService；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCustomerServiceContractHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.customerservicecontractheader._self
            new CultureLineSeedItem("entity.customerservicecontractheader._self", "en-US", "Customer Service Contract Header Information_us", "实体名称"),
            // entity.customerservicecontractheader._self
            new CultureLineSeedItem("entity.customerservicecontractheader._self", "ja-JP", "服务合同主表信息_jp", "实体名称"),
            // entity.customerservicecontractheader._self
            new CultureLineSeedItem("entity.customerservicecontractheader._self", "zh-CN", "服务合同主表信息", "实体名称"),
            // entity.customerservicecontractheader._self
            new CultureLineSeedItem("entity.customerservicecontractheader._self", "zh-HK", "服务合同主表信息_hk", "实体名称"),

            // entity.customerservicecontractheader.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractheader.servicecontractcode", "en-US", "服务合同编码_us", "服务合同编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务合同编码规则生成并展示，非手输；单据类型菜单：服务合同）"),
            // entity.customerservicecontractheader.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractheader.servicecontractcode", "ja-JP", "服务合同编码_jp", "服务合同编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务合同编码规则生成并展示，非手输；单据类型菜单：服务合同）"),
            // entity.customerservicecontractheader.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractheader.servicecontractcode", "zh-CN", "服务合同编码", "服务合同编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务合同编码规则生成并展示，非手输；单据类型菜单：服务合同）"),
            // entity.customerservicecontractheader.servicecontractcode
            new CultureLineSeedItem("entity.customerservicecontractheader.servicecontractcode", "zh-HK", "服务合同编码_hk", "服务合同编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 服务合同编码规则生成并展示，非手输；单据类型菜单：服务合同）"),

            // entity.customerservicecontractheader.contractname
            new CultureLineSeedItem("entity.customerservicecontractheader.contractname", "en-US", "合同名称_us", "合同名称"),
            // entity.customerservicecontractheader.contractname
            new CultureLineSeedItem("entity.customerservicecontractheader.contractname", "ja-JP", "合同名称_jp", "合同名称"),
            // entity.customerservicecontractheader.contractname
            new CultureLineSeedItem("entity.customerservicecontractheader.contractname", "zh-CN", "合同名称", "合同名称"),
            // entity.customerservicecontractheader.contractname
            new CultureLineSeedItem("entity.customerservicecontractheader.contractname", "zh-HK", "合同名称_hk", "合同名称"),

            // entity.customerservicecontractheader.clientcode
            new CultureLineSeedItem("entity.customerservicecontractheader.clientcode", "en-US", "客户端编码_us", "客户端编码（选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractheader.clientcode
            new CultureLineSeedItem("entity.customerservicecontractheader.clientcode", "ja-JP", "客户端编码_jp", "客户端编码（选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractheader.clientcode
            new CultureLineSeedItem("entity.customerservicecontractheader.clientcode", "zh-CN", "客户端编码", "客户端编码（选项 TaktClients/options；DictValue=ClientCode）"),
            // entity.customerservicecontractheader.clientcode
            new CultureLineSeedItem("entity.customerservicecontractheader.clientcode", "zh-HK", "客户端编码_hk", "客户端编码（选项 TaktClients/options；DictValue=ClientCode）"),

            // entity.customerservicecontractheader.clientname1
            new CultureLineSeedItem("entity.customerservicecontractheader.clientname1", "en-US", "客户端名称1_us", "客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）"),
            // entity.customerservicecontractheader.clientname1
            new CultureLineSeedItem("entity.customerservicecontractheader.clientname1", "ja-JP", "客户端名称1_jp", "客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）"),
            // entity.customerservicecontractheader.clientname1
            new CultureLineSeedItem("entity.customerservicecontractheader.clientname1", "zh-CN", "客户端名称1", "客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）"),
            // entity.customerservicecontractheader.clientname1
            new CultureLineSeedItem("entity.customerservicecontractheader.clientname1", "zh-HK", "客户端名称1_hk", "客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）"),

            // entity.customerservicecontractheader.contracttype
            new CultureLineSeedItem("entity.customerservicecontractheader.contracttype", "en-US", "合同类型_us", "合同类型（字典 logistics_contract_type；字典组 DictGroup=CS；0=维保 1=单次 2=框架 3=SLA 4=其他）"),
            // entity.customerservicecontractheader.contracttype
            new CultureLineSeedItem("entity.customerservicecontractheader.contracttype", "ja-JP", "合同类型_jp", "合同类型（字典 logistics_contract_type；字典组 DictGroup=CS；0=维保 1=单次 2=框架 3=SLA 4=其他）"),
            // entity.customerservicecontractheader.contracttype
            new CultureLineSeedItem("entity.customerservicecontractheader.contracttype", "zh-CN", "合同类型", "合同类型（字典 logistics_contract_type；字典组 DictGroup=CS；0=维保 1=单次 2=框架 3=SLA 4=其他）"),
            // entity.customerservicecontractheader.contracttype
            new CultureLineSeedItem("entity.customerservicecontractheader.contracttype", "zh-HK", "合同类型_hk", "合同类型（字典 logistics_contract_type；字典组 DictGroup=CS；0=维保 1=单次 2=框架 3=SLA 4=其他）"),

            // entity.customerservicecontractheader.contractstatus
            new CultureLineSeedItem("entity.customerservicecontractheader.contractstatus", "en-US", "合同状态_us", "合同状态（字典 logistics_contract_status；字典组 DictGroup=CS；0=草稿 1=生效 2=暂停 3=到期 4=终止）"),
            // entity.customerservicecontractheader.contractstatus
            new CultureLineSeedItem("entity.customerservicecontractheader.contractstatus", "ja-JP", "合同状态_jp", "合同状态（字典 logistics_contract_status；字典组 DictGroup=CS；0=草稿 1=生效 2=暂停 3=到期 4=终止）"),
            // entity.customerservicecontractheader.contractstatus
            new CultureLineSeedItem("entity.customerservicecontractheader.contractstatus", "zh-CN", "合同状态", "合同状态（字典 logistics_contract_status；字典组 DictGroup=CS；0=草稿 1=生效 2=暂停 3=到期 4=终止）"),
            // entity.customerservicecontractheader.contractstatus
            new CultureLineSeedItem("entity.customerservicecontractheader.contractstatus", "zh-HK", "合同状态_hk", "合同状态（字典 logistics_contract_status；字典组 DictGroup=CS；0=草稿 1=生效 2=暂停 3=到期 4=终止）"),

            // entity.customerservicecontractheader.signdate
            new CultureLineSeedItem("entity.customerservicecontractheader.signdate", "en-US", "签订日期_us", "签订日期"),
            // entity.customerservicecontractheader.signdate
            new CultureLineSeedItem("entity.customerservicecontractheader.signdate", "ja-JP", "签订日期_jp", "签订日期"),
            // entity.customerservicecontractheader.signdate
            new CultureLineSeedItem("entity.customerservicecontractheader.signdate", "zh-CN", "签订日期", "签订日期"),
            // entity.customerservicecontractheader.signdate
            new CultureLineSeedItem("entity.customerservicecontractheader.signdate", "zh-HK", "签订日期_hk", "签订日期"),

            // entity.customerservicecontractheader.effectivedate
            new CultureLineSeedItem("entity.customerservicecontractheader.effectivedate", "en-US", "生效日期_us", "生效日期"),
            // entity.customerservicecontractheader.effectivedate
            new CultureLineSeedItem("entity.customerservicecontractheader.effectivedate", "ja-JP", "生效日期_jp", "生效日期"),
            // entity.customerservicecontractheader.effectivedate
            new CultureLineSeedItem("entity.customerservicecontractheader.effectivedate", "zh-CN", "生效日期", "生效日期"),
            // entity.customerservicecontractheader.effectivedate
            new CultureLineSeedItem("entity.customerservicecontractheader.effectivedate", "zh-HK", "生效日期_hk", "生效日期"),

            // entity.customerservicecontractheader.expirydate
            new CultureLineSeedItem("entity.customerservicecontractheader.expirydate", "en-US", "到期日期_us", "到期日期"),
            // entity.customerservicecontractheader.expirydate
            new CultureLineSeedItem("entity.customerservicecontractheader.expirydate", "ja-JP", "到期日期_jp", "到期日期"),
            // entity.customerservicecontractheader.expirydate
            new CultureLineSeedItem("entity.customerservicecontractheader.expirydate", "zh-CN", "到期日期", "到期日期"),
            // entity.customerservicecontractheader.expirydate
            new CultureLineSeedItem("entity.customerservicecontractheader.expirydate", "zh-HK", "到期日期_hk", "到期日期"),

            // entity.customerservicecontractheader.contractamount
            new CultureLineSeedItem("entity.customerservicecontractheader.contractamount", "en-US", "合同金额_us", "合同金额"),
            // entity.customerservicecontractheader.contractamount
            new CultureLineSeedItem("entity.customerservicecontractheader.contractamount", "ja-JP", "合同金额_jp", "合同金额"),
            // entity.customerservicecontractheader.contractamount
            new CultureLineSeedItem("entity.customerservicecontractheader.contractamount", "zh-CN", "合同金额", "合同金额"),
            // entity.customerservicecontractheader.contractamount
            new CultureLineSeedItem("entity.customerservicecontractheader.contractamount", "zh-HK", "合同金额_hk", "合同金额"),

            // entity.customerservicecontractheader.currencycode
            new CultureLineSeedItem("entity.customerservicecontractheader.currencycode", "en-US", "结算币种代码_us", "结算币种代码"),
            // entity.customerservicecontractheader.currencycode
            new CultureLineSeedItem("entity.customerservicecontractheader.currencycode", "ja-JP", "结算币种代码_jp", "结算币种代码"),
            // entity.customerservicecontractheader.currencycode
            new CultureLineSeedItem("entity.customerservicecontractheader.currencycode", "zh-CN", "结算币种代码", "结算币种代码"),
            // entity.customerservicecontractheader.currencycode
            new CultureLineSeedItem("entity.customerservicecontractheader.currencycode", "zh-HK", "结算币种代码_hk", "结算币种代码"),

            // entity.customerservicecontractheader.paymentterms
            new CultureLineSeedItem("entity.customerservicecontractheader.paymentterms", "en-US", "付款条件_us", "付款条件（字典 accounting_payment_terms；DictValue=PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）"),
            // entity.customerservicecontractheader.paymentterms
            new CultureLineSeedItem("entity.customerservicecontractheader.paymentterms", "ja-JP", "付款条件_jp", "付款条件（字典 accounting_payment_terms；DictValue=PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）"),
            // entity.customerservicecontractheader.paymentterms
            new CultureLineSeedItem("entity.customerservicecontractheader.paymentterms", "zh-CN", "付款条件", "付款条件（字典 accounting_payment_terms；DictValue=PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）"),
            // entity.customerservicecontractheader.paymentterms
            new CultureLineSeedItem("entity.customerservicecontractheader.paymentterms", "zh-HK", "付款条件_hk", "付款条件（字典 accounting_payment_terms；DictValue=PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）"),

            // entity.customerservicecontractheader.servicescope
            new CultureLineSeedItem("entity.customerservicecontractheader.servicescope", "en-US", "服务范围描述_us", "服务范围描述"),
            // entity.customerservicecontractheader.servicescope
            new CultureLineSeedItem("entity.customerservicecontractheader.servicescope", "ja-JP", "服务范围描述_jp", "服务范围描述"),
            // entity.customerservicecontractheader.servicescope
            new CultureLineSeedItem("entity.customerservicecontractheader.servicescope", "zh-CN", "服务范围描述", "服务范围描述"),
            // entity.customerservicecontractheader.servicescope
            new CultureLineSeedItem("entity.customerservicecontractheader.servicescope", "zh-HK", "服务范围描述_hk", "服务范围描述"),

            // entity.customerservicecontractheader.slaresponsehours
            new CultureLineSeedItem("entity.customerservicecontractheader.slaresponsehours", "en-US", "SLA响应时限（小时）_us", "SLA 响应时限（小时）"),
            // entity.customerservicecontractheader.slaresponsehours
            new CultureLineSeedItem("entity.customerservicecontractheader.slaresponsehours", "ja-JP", "SLA响应时限（小时）_jp", "SLA 响应时限（小时）"),
            // entity.customerservicecontractheader.slaresponsehours
            new CultureLineSeedItem("entity.customerservicecontractheader.slaresponsehours", "zh-CN", "SLA响应时限（小时）", "SLA 响应时限（小时）"),
            // entity.customerservicecontractheader.slaresponsehours
            new CultureLineSeedItem("entity.customerservicecontractheader.slaresponsehours", "zh-HK", "SLA响应时限（小时）_hk", "SLA 响应时限（小时）"),

            // entity.customerservicecontractheader.slaresolvehours
            new CultureLineSeedItem("entity.customerservicecontractheader.slaresolvehours", "en-US", "SLA解决时限（小时）_us", "SLA 解决时限（小时）"),
            // entity.customerservicecontractheader.slaresolvehours
            new CultureLineSeedItem("entity.customerservicecontractheader.slaresolvehours", "ja-JP", "SLA解决时限（小时）_jp", "SLA 解决时限（小时）"),
            // entity.customerservicecontractheader.slaresolvehours
            new CultureLineSeedItem("entity.customerservicecontractheader.slaresolvehours", "zh-CN", "SLA解决时限（小时）", "SLA 解决时限（小时）"),
            // entity.customerservicecontractheader.slaresolvehours
            new CultureLineSeedItem("entity.customerservicecontractheader.slaresolvehours", "zh-HK", "SLA解决时限（小时）_hk", "SLA 解决时限（小时）"),

            // entity.customerservicecontractheader.accountmanageremployeeid
            new CultureLineSeedItem("entity.customerservicecontractheader.accountmanageremployeeid", "en-US", "客户经理员工ID_us", "客户经理（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.customerservicecontractheader.accountmanageremployeeid
            new CultureLineSeedItem("entity.customerservicecontractheader.accountmanageremployeeid", "ja-JP", "客户经理员工ID_jp", "客户经理（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.customerservicecontractheader.accountmanageremployeeid
            new CultureLineSeedItem("entity.customerservicecontractheader.accountmanageremployeeid", "zh-CN", "客户经理员工ID", "客户经理（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.customerservicecontractheader.accountmanageremployeeid
            new CultureLineSeedItem("entity.customerservicecontractheader.accountmanageremployeeid", "zh-HK", "客户经理员工ID_hk", "客户经理（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.customerservicecontractheader.accountmanageremployeename
            new CultureLineSeedItem("entity.customerservicecontractheader.accountmanageremployeename", "en-US", "客户经理名称_us", "客户经理名称（冗余：按 AccountManagerEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.customerservicecontractheader.accountmanageremployeename
            new CultureLineSeedItem("entity.customerservicecontractheader.accountmanageremployeename", "ja-JP", "客户经理名称_jp", "客户经理名称（冗余：按 AccountManagerEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.customerservicecontractheader.accountmanageremployeename
            new CultureLineSeedItem("entity.customerservicecontractheader.accountmanageremployeename", "zh-CN", "客户经理名称", "客户经理名称（冗余：按 AccountManagerEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.customerservicecontractheader.accountmanageremployeename
            new CultureLineSeedItem("entity.customerservicecontractheader.accountmanageremployeename", "zh-HK", "客户经理名称_hk", "客户经理名称（冗余：按 AccountManagerEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.customerservicecontractheader.sortorder
            new CultureLineSeedItem("entity.customerservicecontractheader.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractheader.sortorder
            new CultureLineSeedItem("entity.customerservicecontractheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractheader.sortorder
            new CultureLineSeedItem("entity.customerservicecontractheader.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.customerservicecontractheader.sortorder
            new CultureLineSeedItem("entity.customerservicecontractheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.customerservicecontractheader.serviceorders
            new CultureLineSeedItem("entity.customerservicecontractheader.serviceorders", "en-US", "服务订单列表_us", "服务订单列表（外键在子表 TaktCustomerServiceContractOrder.CustomerServiceContractHeaderId）"),
            // entity.customerservicecontractheader.serviceorders
            new CultureLineSeedItem("entity.customerservicecontractheader.serviceorders", "ja-JP", "服务订单列表_jp", "服务订单列表（外键在子表 TaktCustomerServiceContractOrder.CustomerServiceContractHeaderId）"),
            // entity.customerservicecontractheader.serviceorders
            new CultureLineSeedItem("entity.customerservicecontractheader.serviceorders", "zh-CN", "服务订单列表", "服务订单列表（外键在子表 TaktCustomerServiceContractOrder.CustomerServiceContractHeaderId）"),
            // entity.customerservicecontractheader.serviceorders
            new CultureLineSeedItem("entity.customerservicecontractheader.serviceorders", "zh-HK", "服务订单列表_hk", "服务订单列表（外键在子表 TaktCustomerServiceContractOrder.CustomerServiceContractHeaderId）"),

            // entity.customerservicecontractheader.servicerequests
            new CultureLineSeedItem("entity.customerservicecontractheader.servicerequests", "en-US", "服务请求列表_us", "服务请求列表（外键在子表 TaktCustomerServiceContractRequest.CustomerServiceContractHeaderId）"),
            // entity.customerservicecontractheader.servicerequests
            new CultureLineSeedItem("entity.customerservicecontractheader.servicerequests", "ja-JP", "服务请求列表_jp", "服务请求列表（外键在子表 TaktCustomerServiceContractRequest.CustomerServiceContractHeaderId）"),
            // entity.customerservicecontractheader.servicerequests
            new CultureLineSeedItem("entity.customerservicecontractheader.servicerequests", "zh-CN", "服务请求列表", "服务请求列表（外键在子表 TaktCustomerServiceContractRequest.CustomerServiceContractHeaderId）"),
            // entity.customerservicecontractheader.servicerequests
            new CultureLineSeedItem("entity.customerservicecontractheader.servicerequests", "zh-HK", "服务请求列表_hk", "服务请求列表（外键在子表 TaktCustomerServiceContractRequest.CustomerServiceContractHeaderId）"),

            // entity.customerservicecontractheader.tickets
            new CultureLineSeedItem("entity.customerservicecontractheader.tickets", "en-US", "服务工单列表_us", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractHeaderId）"),
            // entity.customerservicecontractheader.tickets
            new CultureLineSeedItem("entity.customerservicecontractheader.tickets", "ja-JP", "服务工单列表_jp", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractHeaderId）"),
            // entity.customerservicecontractheader.tickets
            new CultureLineSeedItem("entity.customerservicecontractheader.tickets", "zh-CN", "服务工单列表", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractHeaderId）"),
            // entity.customerservicecontractheader.tickets
            new CultureLineSeedItem("entity.customerservicecontractheader.tickets", "zh-HK", "服务工单列表_hk", "服务工单列表（外键在子表 TaktCustomerServiceContractTicket.CustomerServiceContractHeaderId）"),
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
