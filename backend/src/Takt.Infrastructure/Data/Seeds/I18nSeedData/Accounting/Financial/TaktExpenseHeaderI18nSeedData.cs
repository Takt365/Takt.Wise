// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktExpenseHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktExpenseHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial;

/// <summary>
/// TaktExpenseHeader 实体国际化翻译种子（键前缀 entity.expenseheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktExpenseHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktExpenseHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 expenseheader 实体翻译...", tenantCode);

        foreach (var item in GetExpenseHeaderTranslations())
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

        TaktLogger.Information("TaktExpenseHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktExpenseHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.expenseheader._self / entity.expenseheader.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetExpenseHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.expenseheader._self
            new CultureLineSeedItem("entity.expenseheader._self", "en-US", "Expense Header Information_us", "实体名称"),
            // entity.expenseheader._self
            new CultureLineSeedItem("entity.expenseheader._self", "ja-JP", "费用单信息_jp", "实体名称"),
            // entity.expenseheader._self
            new CultureLineSeedItem("entity.expenseheader._self", "zh-CN", "费用单信息", "实体名称"),
            // entity.expenseheader._self
            new CultureLineSeedItem("entity.expenseheader._self", "zh-HK", "费用单信息_hk", "实体名称"),

            // entity.expenseheader.expensecode
            new CultureLineSeedItem("entity.expenseheader.expensecode", "en-US", "费用单编码_us", "费用单编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 费用单编码规则生成并展示，非手输；单据类型菜单：费用管理）"),
            // entity.expenseheader.expensecode
            new CultureLineSeedItem("entity.expenseheader.expensecode", "ja-JP", "费用单编码_jp", "费用单编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 费用单编码规则生成并展示，非手输；单据类型菜单：费用管理）"),
            // entity.expenseheader.expensecode
            new CultureLineSeedItem("entity.expenseheader.expensecode", "zh-CN", "费用单编码", "费用单编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 费用单编码规则生成并展示，非手输；单据类型菜单：费用管理）"),
            // entity.expenseheader.expensecode
            new CultureLineSeedItem("entity.expenseheader.expensecode", "zh-HK", "费用单编码_hk", "费用单编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 费用单编码规则生成并展示，非手输；单据类型菜单：费用管理）"),

            // entity.expenseheader.expensetitle
            new CultureLineSeedItem("entity.expenseheader.expensetitle", "en-US", "费用标题_us", "费用标题"),
            // entity.expenseheader.expensetitle
            new CultureLineSeedItem("entity.expenseheader.expensetitle", "ja-JP", "费用标题_jp", "费用标题"),
            // entity.expenseheader.expensetitle
            new CultureLineSeedItem("entity.expenseheader.expensetitle", "zh-CN", "费用标题", "费用标题"),
            // entity.expenseheader.expensetitle
            new CultureLineSeedItem("entity.expenseheader.expensetitle", "zh-HK", "费用标题_hk", "费用标题"),

            // entity.expenseheader.expensetype
            new CultureLineSeedItem("entity.expenseheader.expensetype", "en-US", "费用类型_us", "费用类型（字典 accounting_financial_expense_type：1=月结供应商除原材料外的费用，2=月结供应商货款及公司其他费用，3=杂项购置费用）"),
            // entity.expenseheader.expensetype
            new CultureLineSeedItem("entity.expenseheader.expensetype", "ja-JP", "费用类型_jp", "费用类型（字典 accounting_financial_expense_type：1=月结供应商除原材料外的费用，2=月结供应商货款及公司其他费用，3=杂项购置费用）"),
            // entity.expenseheader.expensetype
            new CultureLineSeedItem("entity.expenseheader.expensetype", "zh-CN", "费用类型", "费用类型（字典 accounting_financial_expense_type：1=月结供应商除原材料外的费用，2=月结供应商货款及公司其他费用，3=杂项购置费用）"),
            // entity.expenseheader.expensetype
            new CultureLineSeedItem("entity.expenseheader.expensetype", "zh-HK", "费用类型_hk", "费用类型（字典 accounting_financial_expense_type：1=月结供应商除原材料外的费用，2=月结供应商货款及公司其他费用，3=杂项购置费用）"),

            // entity.expenseheader.suppliercode
            new CultureLineSeedItem("entity.expenseheader.suppliercode", "en-US", "供应商编码_us", "供应商编码（选项 TaktSuppliers/options；整单唯一，DictValue=Id）"),
            // entity.expenseheader.suppliercode
            new CultureLineSeedItem("entity.expenseheader.suppliercode", "ja-JP", "供应商编码_jp", "供应商编码（选项 TaktSuppliers/options；整单唯一，DictValue=Id）"),
            // entity.expenseheader.suppliercode
            new CultureLineSeedItem("entity.expenseheader.suppliercode", "zh-CN", "供应商编码", "供应商编码（选项 TaktSuppliers/options；整单唯一，DictValue=Id）"),
            // entity.expenseheader.suppliercode
            new CultureLineSeedItem("entity.expenseheader.suppliercode", "zh-HK", "供应商编码_hk", "供应商编码（选项 TaktSuppliers/options；整单唯一，DictValue=Id）"),

            // entity.expenseheader.suppliername1
            new CultureLineSeedItem("entity.expenseheader.suppliername1", "en-US", "供应商名称1_us", "供应商名称（整单唯一）"),
            // entity.expenseheader.suppliername1
            new CultureLineSeedItem("entity.expenseheader.suppliername1", "ja-JP", "供应商名称1_jp", "供应商名称（整单唯一）"),
            // entity.expenseheader.suppliername1
            new CultureLineSeedItem("entity.expenseheader.suppliername1", "zh-CN", "供应商名称1", "供应商名称（整单唯一）"),
            // entity.expenseheader.suppliername1
            new CultureLineSeedItem("entity.expenseheader.suppliername1", "zh-HK", "供应商名称1_hk", "供应商名称（整单唯一）"),

            // entity.expenseheader.applicantby
            new CultureLineSeedItem("entity.expenseheader.applicantby", "en-US", "申请人ID_us", "申请人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.expenseheader.applicantby
            new CultureLineSeedItem("entity.expenseheader.applicantby", "ja-JP", "申请人ID_jp", "申请人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.expenseheader.applicantby
            new CultureLineSeedItem("entity.expenseheader.applicantby", "zh-CN", "申请人ID", "申请人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.expenseheader.applicantby
            new CultureLineSeedItem("entity.expenseheader.applicantby", "zh-HK", "申请人ID_hk", "申请人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.expenseheader.applicantname
            new CultureLineSeedItem("entity.expenseheader.applicantname", "en-US", "申请人名称_us", "申请人名称（冗余：按 ApplicantBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.expenseheader.applicantname
            new CultureLineSeedItem("entity.expenseheader.applicantname", "ja-JP", "申请人名称_jp", "申请人名称（冗余：按 ApplicantBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.expenseheader.applicantname
            new CultureLineSeedItem("entity.expenseheader.applicantname", "zh-CN", "申请人名称", "申请人名称（冗余：按 ApplicantBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.expenseheader.applicantname
            new CultureLineSeedItem("entity.expenseheader.applicantname", "zh-HK", "申请人名称_hk", "申请人名称（冗余：按 ApplicantBy 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.expenseheader.applicationdeptid
            new CultureLineSeedItem("entity.expenseheader.applicationdeptid", "en-US", "申请部门ID_us", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.expenseheader.applicationdeptid
            new CultureLineSeedItem("entity.expenseheader.applicationdeptid", "ja-JP", "申请部门ID_jp", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.expenseheader.applicationdeptid
            new CultureLineSeedItem("entity.expenseheader.applicationdeptid", "zh-CN", "申请部门ID", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.expenseheader.applicationdeptid
            new CultureLineSeedItem("entity.expenseheader.applicationdeptid", "zh-HK", "申请部门ID_hk", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.expenseheader.applicationdeptname
            new CultureLineSeedItem("entity.expenseheader.applicationdeptname", "en-US", "申请部门名称_us", "申请部门名称（冗余：按 ApplicationDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.expenseheader.applicationdeptname
            new CultureLineSeedItem("entity.expenseheader.applicationdeptname", "ja-JP", "申请部门名称_jp", "申请部门名称（冗余：按 ApplicationDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.expenseheader.applicationdeptname
            new CultureLineSeedItem("entity.expenseheader.applicationdeptname", "zh-CN", "申请部门名称", "申请部门名称（冗余：按 ApplicationDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.expenseheader.applicationdeptname
            new CultureLineSeedItem("entity.expenseheader.applicationdeptname", "zh-HK", "申请部门名称_hk", "申请部门名称（冗余：按 ApplicationDeptId 取 TaktDept.DeptName1 联动）"),

            // entity.expenseheader.costbearerdeptid
            new CultureLineSeedItem("entity.expenseheader.costbearerdeptid", "en-US", "经费负担部门ID_us", "经费负担部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.expenseheader.costbearerdeptid
            new CultureLineSeedItem("entity.expenseheader.costbearerdeptid", "ja-JP", "经费负担部门ID_jp", "经费负担部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.expenseheader.costbearerdeptid
            new CultureLineSeedItem("entity.expenseheader.costbearerdeptid", "zh-CN", "经费负担部门ID", "经费负担部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.expenseheader.costbearerdeptid
            new CultureLineSeedItem("entity.expenseheader.costbearerdeptid", "zh-HK", "经费负担部门ID_hk", "经费负担部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.expenseheader.costbearerdeptname
            new CultureLineSeedItem("entity.expenseheader.costbearerdeptname", "en-US", "经费负担部门名称_us", "经费负担部门名称（冗余：按 CostBearerDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.expenseheader.costbearerdeptname
            new CultureLineSeedItem("entity.expenseheader.costbearerdeptname", "ja-JP", "经费负担部门名称_jp", "经费负担部门名称（冗余：按 CostBearerDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.expenseheader.costbearerdeptname
            new CultureLineSeedItem("entity.expenseheader.costbearerdeptname", "zh-CN", "经费负担部门名称", "经费负担部门名称（冗余：按 CostBearerDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.expenseheader.costbearerdeptname
            new CultureLineSeedItem("entity.expenseheader.costbearerdeptname", "zh-HK", "经费负担部门名称_hk", "经费负担部门名称（冗余：按 CostBearerDeptId 取 TaktDept.DeptName1 联动）"),

            // entity.expenseheader.costcenter
            new CultureLineSeedItem("entity.expenseheader.costcenter", "en-US", "成本中心_us", "成本中心（关联 TaktCostCenter.CostCenterCode，选项 TaktCostCenters/tree-options）"),
            // entity.expenseheader.costcenter
            new CultureLineSeedItem("entity.expenseheader.costcenter", "ja-JP", "成本中心_jp", "成本中心（关联 TaktCostCenter.CostCenterCode，选项 TaktCostCenters/tree-options）"),
            // entity.expenseheader.costcenter
            new CultureLineSeedItem("entity.expenseheader.costcenter", "zh-CN", "成本中心", "成本中心（关联 TaktCostCenter.CostCenterCode，选项 TaktCostCenters/tree-options）"),
            // entity.expenseheader.costcenter
            new CultureLineSeedItem("entity.expenseheader.costcenter", "zh-HK", "成本中心_hk", "成本中心（关联 TaktCostCenter.CostCenterCode，选项 TaktCostCenters/tree-options）"),

            // entity.expenseheader.countersignheaderid
            new CultureLineSeedItem("entity.expenseheader.countersignheaderid", "en-US", "关联会签单ID_us", "关联会签单（选项 TaktCountersignHeaders/options；DictValue=Id）"),
            // entity.expenseheader.countersignheaderid
            new CultureLineSeedItem("entity.expenseheader.countersignheaderid", "ja-JP", "关联会签单ID_jp", "关联会签单（选项 TaktCountersignHeaders/options；DictValue=Id）"),
            // entity.expenseheader.countersignheaderid
            new CultureLineSeedItem("entity.expenseheader.countersignheaderid", "zh-CN", "关联会签单ID", "关联会签单（选项 TaktCountersignHeaders/options；DictValue=Id）"),
            // entity.expenseheader.countersignheaderid
            new CultureLineSeedItem("entity.expenseheader.countersignheaderid", "zh-HK", "关联会签单ID_hk", "关联会签单（选项 TaktCountersignHeaders/options；DictValue=Id）"),

            // entity.expenseheader.purchaseordercode
            new CultureLineSeedItem("entity.expenseheader.purchaseordercode", "en-US", "来源采购订单编码_us", "来源采购订单编码（选项 TaktPurchaseOrderHeaders/options；采购链路自动生成时写入，DictValue=Id）"),
            // entity.expenseheader.purchaseordercode
            new CultureLineSeedItem("entity.expenseheader.purchaseordercode", "ja-JP", "来源采购订单编码_jp", "来源采购订单编码（选项 TaktPurchaseOrderHeaders/options；采购链路自动生成时写入，DictValue=Id）"),
            // entity.expenseheader.purchaseordercode
            new CultureLineSeedItem("entity.expenseheader.purchaseordercode", "zh-CN", "来源采购订单编码", "来源采购订单编码（选项 TaktPurchaseOrderHeaders/options；采购链路自动生成时写入，DictValue=Id）"),
            // entity.expenseheader.purchaseordercode
            new CultureLineSeedItem("entity.expenseheader.purchaseordercode", "zh-HK", "来源采购订单编码_hk", "来源采购订单编码（选项 TaktPurchaseOrderHeaders/options；采购链路自动生成时写入，DictValue=Id）"),

            // entity.expenseheader.purchaserequestcode
            new CultureLineSeedItem("entity.expenseheader.purchaserequestcode", "en-US", "来源采购申请编码_us", "来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；采购链路自动生成时写入，DictValue=Id）"),
            // entity.expenseheader.purchaserequestcode
            new CultureLineSeedItem("entity.expenseheader.purchaserequestcode", "ja-JP", "来源采购申请编码_jp", "来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；采购链路自动生成时写入，DictValue=Id）"),
            // entity.expenseheader.purchaserequestcode
            new CultureLineSeedItem("entity.expenseheader.purchaserequestcode", "zh-CN", "来源采购申请编码", "来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；采购链路自动生成时写入，DictValue=Id）"),
            // entity.expenseheader.purchaserequestcode
            new CultureLineSeedItem("entity.expenseheader.purchaserequestcode", "zh-HK", "来源采购申请编码_hk", "来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；采购链路自动生成时写入，DictValue=Id）"),

            // entity.expenseheader.expenseamount
            new CultureLineSeedItem("entity.expenseheader.expenseamount", "en-US", "费用金额_us", "费用金额"),
            // entity.expenseheader.expenseamount
            new CultureLineSeedItem("entity.expenseheader.expenseamount", "ja-JP", "费用金额_jp", "费用金额"),
            // entity.expenseheader.expenseamount
            new CultureLineSeedItem("entity.expenseheader.expenseamount", "zh-CN", "费用金额", "费用金额"),
            // entity.expenseheader.expenseamount
            new CultureLineSeedItem("entity.expenseheader.expenseamount", "zh-HK", "费用金额_hk", "费用金额"),

            // entity.expenseheader.taxrate
            new CultureLineSeedItem("entity.expenseheader.taxrate", "en-US", "税率_us", "税率（字典 accounting_tax_rate；整单统一税率）"),
            // entity.expenseheader.taxrate
            new CultureLineSeedItem("entity.expenseheader.taxrate", "ja-JP", "税率_jp", "税率（字典 accounting_tax_rate；整单统一税率）"),
            // entity.expenseheader.taxrate
            new CultureLineSeedItem("entity.expenseheader.taxrate", "zh-CN", "税率", "税率（字典 accounting_tax_rate；整单统一税率）"),
            // entity.expenseheader.taxrate
            new CultureLineSeedItem("entity.expenseheader.taxrate", "zh-HK", "税率_hk", "税率（字典 accounting_tax_rate；整单统一税率）"),

            // entity.expenseheader.taxamount
            new CultureLineSeedItem("entity.expenseheader.taxamount", "en-US", "税额_us", "税额（整单合计）"),
            // entity.expenseheader.taxamount
            new CultureLineSeedItem("entity.expenseheader.taxamount", "ja-JP", "税额_jp", "税额（整单合计）"),
            // entity.expenseheader.taxamount
            new CultureLineSeedItem("entity.expenseheader.taxamount", "zh-CN", "税额", "税额（整单合计）"),
            // entity.expenseheader.taxamount
            new CultureLineSeedItem("entity.expenseheader.taxamount", "zh-HK", "税额_hk", "税额（整单合计）"),

            // entity.expenseheader.expensedate
            new CultureLineSeedItem("entity.expenseheader.expensedate", "en-US", "费用发生日期_us", "费用发生日期"),
            // entity.expenseheader.expensedate
            new CultureLineSeedItem("entity.expenseheader.expensedate", "ja-JP", "费用发生日期_jp", "费用发生日期"),
            // entity.expenseheader.expensedate
            new CultureLineSeedItem("entity.expenseheader.expensedate", "zh-CN", "费用发生日期", "费用发生日期"),
            // entity.expenseheader.expensedate
            new CultureLineSeedItem("entity.expenseheader.expensedate", "zh-HK", "费用发生日期_hk", "费用发生日期"),

            // entity.expenseheader.applicationreason
            new CultureLineSeedItem("entity.expenseheader.applicationreason", "en-US", "申请原因_us", "申请原因"),
            // entity.expenseheader.applicationreason
            new CultureLineSeedItem("entity.expenseheader.applicationreason", "ja-JP", "申请原因_jp", "申请原因"),
            // entity.expenseheader.applicationreason
            new CultureLineSeedItem("entity.expenseheader.applicationreason", "zh-CN", "申请原因", "申请原因"),
            // entity.expenseheader.applicationreason
            new CultureLineSeedItem("entity.expenseheader.applicationreason", "zh-HK", "申请原因_hk", "申请原因"),

            // entity.expenseheader.filename
            new CultureLineSeedItem("entity.expenseheader.filename", "en-US", "文件名称_us", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.expenseheader.filename
            new CultureLineSeedItem("entity.expenseheader.filename", "ja-JP", "文件名称_jp", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.expenseheader.filename
            new CultureLineSeedItem("entity.expenseheader.filename", "zh-CN", "文件名称", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.expenseheader.filename
            new CultureLineSeedItem("entity.expenseheader.filename", "zh-HK", "文件名称_hk", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),

            // entity.expenseheader.accessurl
            new CultureLineSeedItem("entity.expenseheader.accessurl", "en-US", "访问地址_us", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.expenseheader.accessurl
            new CultureLineSeedItem("entity.expenseheader.accessurl", "ja-JP", "访问地址_jp", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.expenseheader.accessurl
            new CultureLineSeedItem("entity.expenseheader.accessurl", "zh-CN", "访问地址", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.expenseheader.accessurl
            new CultureLineSeedItem("entity.expenseheader.accessurl", "zh-HK", "访问地址_hk", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),

            // entity.expenseheader.expensestatus
            new CultureLineSeedItem("entity.expenseheader.expensestatus", "en-US", "费用单状态_us", "费用单状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.expenseheader.expensestatus
            new CultureLineSeedItem("entity.expenseheader.expensestatus", "ja-JP", "费用单状态_jp", "费用单状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.expenseheader.expensestatus
            new CultureLineSeedItem("entity.expenseheader.expensestatus", "zh-CN", "费用单状态", "费用单状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.expenseheader.expensestatus
            new CultureLineSeedItem("entity.expenseheader.expensestatus", "zh-HK", "费用单状态_hk", "费用单状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),

            // entity.expenseheader.expenselines
            new CultureLineSeedItem("entity.expenseheader.expenselines", "en-US", "费用明细列表_us", "费用明细列表（主子表关系）"),
            // entity.expenseheader.expenselines
            new CultureLineSeedItem("entity.expenseheader.expenselines", "ja-JP", "费用明细列表_jp", "费用明细列表（主子表关系）"),
            // entity.expenseheader.expenselines
            new CultureLineSeedItem("entity.expenseheader.expenselines", "zh-CN", "费用明细列表", "费用明细列表（主子表关系）"),
            // entity.expenseheader.expenselines
            new CultureLineSeedItem("entity.expenseheader.expenselines", "zh-HK", "费用明细列表_hk", "费用明细列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Financial";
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
