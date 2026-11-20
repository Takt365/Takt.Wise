// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseRequestHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseRequestHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement;

/// <summary>
/// TaktPurchaseRequestHeader 实体国际化翻译种子（键前缀 entity.purchaserequestheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseRequestHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseRequestHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaserequestheader 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseRequestHeaderTranslations())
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

        TaktLogger.Information("TaktPurchaseRequestHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseRequestHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaserequestheader._self / entity.purchaserequestheader.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseRequestHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaserequestheader._self
            new CultureLineSeedItem("entity.purchaserequestheader._self", "en-US", "Purchase Request Header Information_us", "实体名称"),
            // entity.purchaserequestheader._self
            new CultureLineSeedItem("entity.purchaserequestheader._self", "ja-JP", "Takt采购申请信息_jp", "实体名称"),
            // entity.purchaserequestheader._self
            new CultureLineSeedItem("entity.purchaserequestheader._self", "zh-CN", "Takt采购申请信息", "实体名称"),
            // entity.purchaserequestheader._self
            new CultureLineSeedItem("entity.purchaserequestheader._self", "zh-HK", "Takt采购申请信息_hk", "实体名称"),

            // entity.purchaserequestheader.purchaserequestcode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaserequestcode", "en-US", "采购申请编码_us", "采购申请编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购申请编码规则生成并展示，非手输；单据类型菜单：采购申请）"),
            // entity.purchaserequestheader.purchaserequestcode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaserequestcode", "ja-JP", "采购申请编码_jp", "采购申请编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购申请编码规则生成并展示，非手输；单据类型菜单：采购申请）"),
            // entity.purchaserequestheader.purchaserequestcode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaserequestcode", "zh-CN", "采购申请编码", "采购申请编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购申请编码规则生成并展示，非手输；单据类型菜单：采购申请）"),
            // entity.purchaserequestheader.purchaserequestcode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaserequestcode", "zh-HK", "采购申请编码_hk", "采购申请编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购申请编码规则生成并展示，非手输；单据类型菜单：采购申请）"),

            // entity.purchaserequestheader.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseinquiryheaderid", "en-US", "来源采购询价ID_us", "来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseinquiryheaderid", "ja-JP", "来源采购询价ID_jp", "来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseinquiryheaderid", "zh-CN", "来源采购询价ID", "来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseinquiryheaderid", "zh-HK", "来源采购询价ID_hk", "来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),

            // entity.purchaserequestheader.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseinquirycode", "en-US", "来源采购询价编码_us", "来源采购询价编码（冗余）"),
            // entity.purchaserequestheader.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseinquirycode", "ja-JP", "来源采购询价编码_jp", "来源采购询价编码（冗余）"),
            // entity.purchaserequestheader.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseinquirycode", "zh-CN", "来源采购询价编码", "来源采购询价编码（冗余）"),
            // entity.purchaserequestheader.purchaseinquirycode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseinquirycode", "zh-HK", "来源采购询价编码_hk", "来源采购询价编码（冗余）"),

            // entity.purchaserequestheader.purchaseconditionheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseconditionheaderid", "en-US", "来源采购条件ID_us", "来源采购条件 ID（选项 TaktPurchaseConditionHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.purchaseconditionheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseconditionheaderid", "ja-JP", "来源采购条件ID_jp", "来源采购条件 ID（选项 TaktPurchaseConditionHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.purchaseconditionheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseconditionheaderid", "zh-CN", "来源采购条件ID", "来源采购条件 ID（选项 TaktPurchaseConditionHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.purchaseconditionheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseconditionheaderid", "zh-HK", "来源采购条件ID_hk", "来源采购条件 ID（选项 TaktPurchaseConditionHeaders/options；DictValue=Id）"),

            // entity.purchaserequestheader.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseconditioncode", "en-US", "来源采购条件编码_us", "来源采购条件编码（冗余，与采购条件 PurchaseConditionCode 一致）"),
            // entity.purchaserequestheader.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseconditioncode", "ja-JP", "来源采购条件编码_jp", "来源采购条件编码（冗余，与采购条件 PurchaseConditionCode 一致）"),
            // entity.purchaserequestheader.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseconditioncode", "zh-CN", "来源采购条件编码", "来源采购条件编码（冗余，与采购条件 PurchaseConditionCode 一致）"),
            // entity.purchaserequestheader.purchaseconditioncode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseconditioncode", "zh-HK", "来源采购条件编码_hk", "来源采购条件编码（冗余，与采购条件 PurchaseConditionCode 一致）"),

            // entity.purchaserequestheader.purchaseplanheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseplanheaderid", "en-US", "来源采购计划ID_us", "来源采购计划 ID（MRP 下推，关联 TaktPurchasePlanHeader.Id）"),
            // entity.purchaserequestheader.purchaseplanheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseplanheaderid", "ja-JP", "来源采购计划ID_jp", "来源采购计划 ID（MRP 下推，关联 TaktPurchasePlanHeader.Id）"),
            // entity.purchaserequestheader.purchaseplanheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseplanheaderid", "zh-CN", "来源采购计划ID", "来源采购计划 ID（MRP 下推，关联 TaktPurchasePlanHeader.Id）"),
            // entity.purchaserequestheader.purchaseplanheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseplanheaderid", "zh-HK", "来源采购计划ID_hk", "来源采购计划 ID（MRP 下推，关联 TaktPurchasePlanHeader.Id）"),

            // entity.purchaserequestheader.purchaseplancode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseplancode", "en-US", "来源采购计划编码_us", "来源采购计划编码（冗余）"),
            // entity.purchaserequestheader.purchaseplancode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseplancode", "ja-JP", "来源采购计划编码_jp", "来源采购计划编码（冗余）"),
            // entity.purchaserequestheader.purchaseplancode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseplancode", "zh-CN", "来源采购计划编码", "来源采购计划编码（冗余）"),
            // entity.purchaserequestheader.purchaseplancode
            new CultureLineSeedItem("entity.purchaserequestheader.purchaseplancode", "zh-HK", "来源采购计划编码_hk", "来源采购计划编码（冗余）"),

            // entity.purchaserequestheader.chainscheme
            new CultureLineSeedItem("entity.purchaserequestheader.chainscheme", "en-US", "采购链路方案_us", "采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）"),
            // entity.purchaserequestheader.chainscheme
            new CultureLineSeedItem("entity.purchaserequestheader.chainscheme", "ja-JP", "采购链路方案_jp", "采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）"),
            // entity.purchaserequestheader.chainscheme
            new CultureLineSeedItem("entity.purchaserequestheader.chainscheme", "zh-CN", "采购链路方案", "采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）"),
            // entity.purchaserequestheader.chainscheme
            new CultureLineSeedItem("entity.purchaserequestheader.chainscheme", "zh-HK", "采购链路方案_hk", "采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）"),

            // entity.purchaserequestheader.podecision
            new CultureLineSeedItem("entity.purchaserequestheader.podecision", "en-US", "PO生成决策_us", "PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）"),
            // entity.purchaserequestheader.podecision
            new CultureLineSeedItem("entity.purchaserequestheader.podecision", "ja-JP", "PO生成决策_jp", "PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）"),
            // entity.purchaserequestheader.podecision
            new CultureLineSeedItem("entity.purchaserequestheader.podecision", "zh-CN", "PO生成决策", "PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）"),
            // entity.purchaserequestheader.podecision
            new CultureLineSeedItem("entity.purchaserequestheader.podecision", "zh-HK", "PO生成决策_hk", "PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）"),

            // entity.purchaserequestheader.countersignheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.countersignheaderid", "en-US", "PR会签单ID_us", "PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.countersignheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.countersignheaderid", "ja-JP", "PR会签单ID_jp", "PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.countersignheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.countersignheaderid", "zh-CN", "PR会签单ID", "PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.countersignheaderid
            new CultureLineSeedItem("entity.purchaserequestheader.countersignheaderid", "zh-HK", "PR会签单ID_hk", "PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）"),

            // entity.purchaserequestheader.countersigncode
            new CultureLineSeedItem("entity.purchaserequestheader.countersigncode", "en-US", "PR会签编码_us", "PR 会签编码（冗余）"),
            // entity.purchaserequestheader.countersigncode
            new CultureLineSeedItem("entity.purchaserequestheader.countersigncode", "ja-JP", "PR会签编码_jp", "PR 会签编码（冗余）"),
            // entity.purchaserequestheader.countersigncode
            new CultureLineSeedItem("entity.purchaserequestheader.countersigncode", "zh-CN", "PR会签编码", "PR 会签编码（冗余）"),
            // entity.purchaserequestheader.countersigncode
            new CultureLineSeedItem("entity.purchaserequestheader.countersigncode", "zh-HK", "PR会签编码_hk", "PR 会签编码（冗余）"),

            // entity.purchaserequestheader.requestdate
            new CultureLineSeedItem("entity.purchaserequestheader.requestdate", "en-US", "申请日期_us", "申请日期"),
            // entity.purchaserequestheader.requestdate
            new CultureLineSeedItem("entity.purchaserequestheader.requestdate", "ja-JP", "申请日期_jp", "申请日期"),
            // entity.purchaserequestheader.requestdate
            new CultureLineSeedItem("entity.purchaserequestheader.requestdate", "zh-CN", "申请日期", "申请日期"),
            // entity.purchaserequestheader.requestdate
            new CultureLineSeedItem("entity.purchaserequestheader.requestdate", "zh-HK", "申请日期_hk", "申请日期"),

            // entity.purchaserequestheader.requiredarrivaldate
            new CultureLineSeedItem("entity.purchaserequestheader.requiredarrivaldate", "en-US", "要求到货日期_us", "要求到货日期"),
            // entity.purchaserequestheader.requiredarrivaldate
            new CultureLineSeedItem("entity.purchaserequestheader.requiredarrivaldate", "ja-JP", "要求到货日期_jp", "要求到货日期"),
            // entity.purchaserequestheader.requiredarrivaldate
            new CultureLineSeedItem("entity.purchaserequestheader.requiredarrivaldate", "zh-CN", "要求到货日期", "要求到货日期"),
            // entity.purchaserequestheader.requiredarrivaldate
            new CultureLineSeedItem("entity.purchaserequestheader.requiredarrivaldate", "zh-HK", "要求到货日期_hk", "要求到货日期"),

            // entity.purchaserequestheader.requestemployeeid
            new CultureLineSeedItem("entity.purchaserequestheader.requestemployeeid", "en-US", "申请人员工ID_us", "申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.requestemployeeid
            new CultureLineSeedItem("entity.purchaserequestheader.requestemployeeid", "ja-JP", "申请人员工ID_jp", "申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.requestemployeeid
            new CultureLineSeedItem("entity.purchaserequestheader.requestemployeeid", "zh-CN", "申请人员工ID", "申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.purchaserequestheader.requestemployeeid
            new CultureLineSeedItem("entity.purchaserequestheader.requestemployeeid", "zh-HK", "申请人员工ID_hk", "申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.purchaserequestheader.requestemployeename
            new CultureLineSeedItem("entity.purchaserequestheader.requestemployeename", "en-US", "申请人名称_us", "申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.purchaserequestheader.requestemployeename
            new CultureLineSeedItem("entity.purchaserequestheader.requestemployeename", "ja-JP", "申请人名称_jp", "申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.purchaserequestheader.requestemployeename
            new CultureLineSeedItem("entity.purchaserequestheader.requestemployeename", "zh-CN", "申请人名称", "申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.purchaserequestheader.requestemployeename
            new CultureLineSeedItem("entity.purchaserequestheader.requestemployeename", "zh-HK", "申请人名称_hk", "申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.purchaserequestheader.suppliercode
            new CultureLineSeedItem("entity.purchaserequestheader.suppliercode", "en-US", "供应商编码_us", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）"),
            // entity.purchaserequestheader.suppliercode
            new CultureLineSeedItem("entity.purchaserequestheader.suppliercode", "ja-JP", "供应商编码_jp", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）"),
            // entity.purchaserequestheader.suppliercode
            new CultureLineSeedItem("entity.purchaserequestheader.suppliercode", "zh-CN", "供应商编码", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）"),
            // entity.purchaserequestheader.suppliercode
            new CultureLineSeedItem("entity.purchaserequestheader.suppliercode", "zh-HK", "供应商编码_hk", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）"),

            // entity.purchaserequestheader.suppliername1
            new CultureLineSeedItem("entity.purchaserequestheader.suppliername1", "en-US", "供应商名称1_us", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaserequestheader.suppliername1
            new CultureLineSeedItem("entity.purchaserequestheader.suppliername1", "ja-JP", "供应商名称1_jp", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaserequestheader.suppliername1
            new CultureLineSeedItem("entity.purchaserequestheader.suppliername1", "zh-CN", "供应商名称1", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),
            // entity.purchaserequestheader.suppliername1
            new CultureLineSeedItem("entity.purchaserequestheader.suppliername1", "zh-HK", "供应商名称1_hk", "供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）"),

            // entity.purchaserequestheader.purchaserequesttype
            new CultureLineSeedItem("entity.purchaserequestheader.purchaserequesttype", "en-US", "采购申请类型_us", "采购申请类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）"),
            // entity.purchaserequestheader.purchaserequesttype
            new CultureLineSeedItem("entity.purchaserequestheader.purchaserequesttype", "ja-JP", "采购申请类型_jp", "采购申请类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）"),
            // entity.purchaserequestheader.purchaserequesttype
            new CultureLineSeedItem("entity.purchaserequestheader.purchaserequesttype", "zh-CN", "采购申请类型", "采购申请类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）"),
            // entity.purchaserequestheader.purchaserequesttype
            new CultureLineSeedItem("entity.purchaserequestheader.purchaserequesttype", "zh-HK", "采购申请类型_hk", "采购申请类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）"),

            // entity.purchaserequestheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaserequestheader.pricingprocedure", "en-US", "定价过程_us", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),
            // entity.purchaserequestheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaserequestheader.pricingprocedure", "ja-JP", "定价过程_jp", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),
            // entity.purchaserequestheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaserequestheader.pricingprocedure", "zh-CN", "定价过程", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),
            // entity.purchaserequestheader.pricingprocedure
            new CultureLineSeedItem("entity.purchaserequestheader.pricingprocedure", "zh-HK", "定价过程_hk", "定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）"),

            // entity.purchaserequestheader.pricingconditioncode
            new CultureLineSeedItem("entity.purchaserequestheader.pricingconditioncode", "en-US", "定价条件编码_us", "定价条件编码"),
            // entity.purchaserequestheader.pricingconditioncode
            new CultureLineSeedItem("entity.purchaserequestheader.pricingconditioncode", "ja-JP", "定价条件编码_jp", "定价条件编码"),
            // entity.purchaserequestheader.pricingconditioncode
            new CultureLineSeedItem("entity.purchaserequestheader.pricingconditioncode", "zh-CN", "定价条件编码", "定价条件编码"),
            // entity.purchaserequestheader.pricingconditioncode
            new CultureLineSeedItem("entity.purchaserequestheader.pricingconditioncode", "zh-HK", "定价条件编码_hk", "定价条件编码"),

            // entity.purchaserequestheader.currencycode
            new CultureLineSeedItem("entity.purchaserequestheader.currencycode", "en-US", "结算币种_us", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.purchaserequestheader.currencycode
            new CultureLineSeedItem("entity.purchaserequestheader.currencycode", "ja-JP", "结算币种_jp", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.purchaserequestheader.currencycode
            new CultureLineSeedItem("entity.purchaserequestheader.currencycode", "zh-CN", "结算币种", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),
            // entity.purchaserequestheader.currencycode
            new CultureLineSeedItem("entity.purchaserequestheader.currencycode", "zh-HK", "结算币种_hk", "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）"),

            // entity.purchaserequestheader.taxcode
            new CultureLineSeedItem("entity.purchaserequestheader.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaserequestheader.taxcode
            new CultureLineSeedItem("entity.purchaserequestheader.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaserequestheader.taxcode
            new CultureLineSeedItem("entity.purchaserequestheader.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.purchaserequestheader.taxcode
            new CultureLineSeedItem("entity.purchaserequestheader.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.purchaserequestheader.taxrate
            new CultureLineSeedItem("entity.purchaserequestheader.taxrate", "en-US", "税率_us", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),
            // entity.purchaserequestheader.taxrate
            new CultureLineSeedItem("entity.purchaserequestheader.taxrate", "ja-JP", "税率_jp", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),
            // entity.purchaserequestheader.taxrate
            new CultureLineSeedItem("entity.purchaserequestheader.taxrate", "zh-CN", "税率", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),
            // entity.purchaserequestheader.taxrate
            new CultureLineSeedItem("entity.purchaserequestheader.taxrate", "zh-HK", "税率_hk", "税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）"),

            // entity.purchaserequestheader.taxamount
            new CultureLineSeedItem("entity.purchaserequestheader.taxamount", "en-US", "税费_us", "税费（精确到分）"),
            // entity.purchaserequestheader.taxamount
            new CultureLineSeedItem("entity.purchaserequestheader.taxamount", "ja-JP", "税费_jp", "税费（精确到分）"),
            // entity.purchaserequestheader.taxamount
            new CultureLineSeedItem("entity.purchaserequestheader.taxamount", "zh-CN", "税费", "税费（精确到分）"),
            // entity.purchaserequestheader.taxamount
            new CultureLineSeedItem("entity.purchaserequestheader.taxamount", "zh-HK", "税费_hk", "税费（精确到分）"),

            // entity.purchaserequestheader.totalquantity
            new CultureLineSeedItem("entity.purchaserequestheader.totalquantity", "en-US", "申请总数量_us", "申请总数量（基本单位数量）"),
            // entity.purchaserequestheader.totalquantity
            new CultureLineSeedItem("entity.purchaserequestheader.totalquantity", "ja-JP", "申请总数量_jp", "申请总数量（基本单位数量）"),
            // entity.purchaserequestheader.totalquantity
            new CultureLineSeedItem("entity.purchaserequestheader.totalquantity", "zh-CN", "申请总数量", "申请总数量（基本单位数量）"),
            // entity.purchaserequestheader.totalquantity
            new CultureLineSeedItem("entity.purchaserequestheader.totalquantity", "zh-HK", "申请总数量_hk", "申请总数量（基本单位数量）"),

            // entity.purchaserequestheader.totalamount
            new CultureLineSeedItem("entity.purchaserequestheader.totalamount", "en-US", "申请总金额_us", "申请总金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaserequestheader.totalamount
            new CultureLineSeedItem("entity.purchaserequestheader.totalamount", "ja-JP", "申请总金额_jp", "申请总金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaserequestheader.totalamount
            new CultureLineSeedItem("entity.purchaserequestheader.totalamount", "zh-CN", "申请总金额", "申请总金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaserequestheader.totalamount
            new CultureLineSeedItem("entity.purchaserequestheader.totalamount", "zh-HK", "申请总金额_hk", "申请总金额（精确到分，存储为整数，单位为分）"),

            // entity.purchaserequestheader.convertedquantity
            new CultureLineSeedItem("entity.purchaserequestheader.convertedquantity", "en-US", "已转订单数量_us", "已转订单数量（基本单位数量）"),
            // entity.purchaserequestheader.convertedquantity
            new CultureLineSeedItem("entity.purchaserequestheader.convertedquantity", "ja-JP", "已转订单数量_jp", "已转订单数量（基本单位数量）"),
            // entity.purchaserequestheader.convertedquantity
            new CultureLineSeedItem("entity.purchaserequestheader.convertedquantity", "zh-CN", "已转订单数量", "已转订单数量（基本单位数量）"),
            // entity.purchaserequestheader.convertedquantity
            new CultureLineSeedItem("entity.purchaserequestheader.convertedquantity", "zh-HK", "已转订单数量_hk", "已转订单数量（基本单位数量）"),

            // entity.purchaserequestheader.convertedamount
            new CultureLineSeedItem("entity.purchaserequestheader.convertedamount", "en-US", "已转订单金额_us", "已转订单金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaserequestheader.convertedamount
            new CultureLineSeedItem("entity.purchaserequestheader.convertedamount", "ja-JP", "已转订单金额_jp", "已转订单金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaserequestheader.convertedamount
            new CultureLineSeedItem("entity.purchaserequestheader.convertedamount", "zh-CN", "已转订单金额", "已转订单金额（精确到分，存储为整数，单位为分）"),
            // entity.purchaserequestheader.convertedamount
            new CultureLineSeedItem("entity.purchaserequestheader.convertedamount", "zh-HK", "已转订单金额_hk", "已转订单金额（精确到分，存储为整数，单位为分）"),

            // entity.purchaserequestheader.requestreason
            new CultureLineSeedItem("entity.purchaserequestheader.requestreason", "en-US", "申请原因_us", "申请原因"),
            // entity.purchaserequestheader.requestreason
            new CultureLineSeedItem("entity.purchaserequestheader.requestreason", "ja-JP", "申请原因_jp", "申请原因"),
            // entity.purchaserequestheader.requestreason
            new CultureLineSeedItem("entity.purchaserequestheader.requestreason", "zh-CN", "申请原因", "申请原因"),
            // entity.purchaserequestheader.requestreason
            new CultureLineSeedItem("entity.purchaserequestheader.requestreason", "zh-HK", "申请原因_hk", "申请原因"),

                        // entity.purchaserequestheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaserequestheader.planneddeliverytime", "en-US", "计划交货时间_us", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaserequestheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaserequestheader.planneddeliverytime", "ja-JP", "计划交货时间_jp", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaserequestheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaserequestheader.planneddeliverytime", "zh-CN", "计划交货时间", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaserequestheader.planneddeliverytime
            new CultureLineSeedItem("entity.purchaserequestheader.planneddeliverytime", "zh-HK", "计划交货时间_hk", "计划交货时间（天数，整数；默认 30）"),
            // entity.purchaserequestheader.minorderquantity
            new CultureLineSeedItem("entity.purchaserequestheader.minorderquantity", "en-US", "最小起订量_us", "最小起订量（基本单位数量）"),
            // entity.purchaserequestheader.minorderquantity
            new CultureLineSeedItem("entity.purchaserequestheader.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（基本单位数量）"),
            // entity.purchaserequestheader.minorderquantity
            new CultureLineSeedItem("entity.purchaserequestheader.minorderquantity", "zh-CN", "最小起订量", "最小起订量（基本单位数量）"),
            // entity.purchaserequestheader.minorderquantity
            new CultureLineSeedItem("entity.purchaserequestheader.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（基本单位数量）"),
// entity.purchaserequestheader.requeststatus
            new CultureLineSeedItem("entity.purchaserequestheader.requeststatus", "en-US", "申请状态_us", "申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.purchaserequestheader.requeststatus
            new CultureLineSeedItem("entity.purchaserequestheader.requeststatus", "ja-JP", "申请状态_jp", "申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.purchaserequestheader.requeststatus
            new CultureLineSeedItem("entity.purchaserequestheader.requeststatus", "zh-CN", "申请状态", "申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.purchaserequestheader.requeststatus
            new CultureLineSeedItem("entity.purchaserequestheader.requeststatus", "zh-HK", "申请状态_hk", "申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),

            // entity.purchaserequestheader.convertedstatus
            new CultureLineSeedItem("entity.purchaserequestheader.convertedstatus", "en-US", "转订单状态_us", "转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaserequestheader.convertedstatus
            new CultureLineSeedItem("entity.purchaserequestheader.convertedstatus", "ja-JP", "转订单状态_jp", "转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaserequestheader.convertedstatus
            new CultureLineSeedItem("entity.purchaserequestheader.convertedstatus", "zh-CN", "转订单状态", "转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaserequestheader.convertedstatus
            new CultureLineSeedItem("entity.purchaserequestheader.convertedstatus", "zh-HK", "转订单状态_hk", "转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),

            // entity.purchaserequestheader.lines
            new CultureLineSeedItem("entity.purchaserequestheader.lines", "en-US", "采购申请明细列表_us", "采购申请明细列表（主子表关系，一个申请可以有多个明细）"),
            // entity.purchaserequestheader.lines
            new CultureLineSeedItem("entity.purchaserequestheader.lines", "ja-JP", "采购申请明细列表_jp", "采购申请明细列表（主子表关系，一个申请可以有多个明细）"),
            // entity.purchaserequestheader.lines
            new CultureLineSeedItem("entity.purchaserequestheader.lines", "zh-CN", "采购申请明细列表", "采购申请明细列表（主子表关系，一个申请可以有多个明细）"),
            // entity.purchaserequestheader.lines
            new CultureLineSeedItem("entity.purchaserequestheader.lines", "zh-HK", "采购申请明细列表_hk", "采购申请明细列表（主子表关系，一个申请可以有多个明细）"),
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
        cultureLine.ResourceGroup = "Procurement";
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
