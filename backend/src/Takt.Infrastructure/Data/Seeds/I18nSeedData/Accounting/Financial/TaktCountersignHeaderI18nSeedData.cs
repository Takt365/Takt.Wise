// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktCountersignHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCountersignHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCountersignHeader 实体国际化翻译种子（键前缀 entity.countersignheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCountersignHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCountersignHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 countersignheader 实体翻译...", tenantCode);

        foreach (var item in GetCountersignHeaderTranslations())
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

        TaktLogger.Information("TaktCountersignHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCountersignHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.countersignheader._self / entity.countersignheader.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCountersignHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.countersignheader._self
            new CultureLineSeedItem("entity.countersignheader._self", "en-US", "Countersign Header Information_us", "实体名称"),
            // entity.countersignheader._self
            new CultureLineSeedItem("entity.countersignheader._self", "ja-JP", "会签单信息_jp", "实体名称"),
            // entity.countersignheader._self
            new CultureLineSeedItem("entity.countersignheader._self", "zh-CN", "会签单信息", "实体名称"),
            // entity.countersignheader._self
            new CultureLineSeedItem("entity.countersignheader._self", "zh-HK", "会签单信息_hk", "实体名称"),

            // entity.countersignheader.countersigncode
            new CultureLineSeedItem("entity.countersignheader.countersigncode", "en-US", "会签编码_us", "会签编码（前端表单选择编码规则后自动通过 TaktNumbering 会签编码规则生成并展示，非手输；单据类型菜单：会签管理）"),
            // entity.countersignheader.countersigncode
            new CultureLineSeedItem("entity.countersignheader.countersigncode", "ja-JP", "会签编码_jp", "会签编码（前端表单选择编码规则后自动通过 TaktNumbering 会签编码规则生成并展示，非手输；单据类型菜单：会签管理）"),
            // entity.countersignheader.countersigncode
            new CultureLineSeedItem("entity.countersignheader.countersigncode", "zh-CN", "会签编码", "会签编码（前端表单选择编码规则后自动通过 TaktNumbering 会签编码规则生成并展示，非手输；单据类型菜单：会签管理）"),
            // entity.countersignheader.countersigncode
            new CultureLineSeedItem("entity.countersignheader.countersigncode", "zh-HK", "会签编码_hk", "会签编码（前端表单选择编码规则后自动通过 TaktNumbering 会签编码规则生成并展示，非手输；单据类型菜单：会签管理）"),

            // entity.countersignheader.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.countersignheader.purchaseinquiryheaderid", "en-US", "来源采购询价ID_us", "来源采购询价（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),
            // entity.countersignheader.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.countersignheader.purchaseinquiryheaderid", "ja-JP", "来源采购询价ID_jp", "来源采购询价（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),
            // entity.countersignheader.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.countersignheader.purchaseinquiryheaderid", "zh-CN", "来源采购询价ID", "来源采购询价（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),
            // entity.countersignheader.purchaseinquiryheaderid
            new CultureLineSeedItem("entity.countersignheader.purchaseinquiryheaderid", "zh-HK", "来源采购询价ID_hk", "来源采购询价（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）"),

            // entity.countersignheader.purchaseinquirycode
            new CultureLineSeedItem("entity.countersignheader.purchaseinquirycode", "en-US", "来源采购询价编码_us", "来源采购询价编码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.PurchaseInquiryCode 联动）"),
            // entity.countersignheader.purchaseinquirycode
            new CultureLineSeedItem("entity.countersignheader.purchaseinquirycode", "ja-JP", "来源采购询价编码_jp", "来源采购询价编码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.PurchaseInquiryCode 联动）"),
            // entity.countersignheader.purchaseinquirycode
            new CultureLineSeedItem("entity.countersignheader.purchaseinquirycode", "zh-CN", "来源采购询价编码", "来源采购询价编码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.PurchaseInquiryCode 联动）"),
            // entity.countersignheader.purchaseinquirycode
            new CultureLineSeedItem("entity.countersignheader.purchaseinquirycode", "zh-HK", "来源采购询价编码_hk", "来源采购询价编码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.PurchaseInquiryCode 联动）"),

            // entity.countersignheader.businesstype
            new CultureLineSeedItem("entity.countersignheader.businesstype", "en-US", "会签业务类型_us", "会签业务类型（字典 accounting_financial_countersign_business_type：inquiry/pr/expense/standalone）"),
            // entity.countersignheader.businesstype
            new CultureLineSeedItem("entity.countersignheader.businesstype", "ja-JP", "会签业务类型_jp", "会签业务类型（字典 accounting_financial_countersign_business_type：inquiry/pr/expense/standalone）"),
            // entity.countersignheader.businesstype
            new CultureLineSeedItem("entity.countersignheader.businesstype", "zh-CN", "会签业务类型", "会签业务类型（字典 accounting_financial_countersign_business_type：inquiry/pr/expense/standalone）"),
            // entity.countersignheader.businesstype
            new CultureLineSeedItem("entity.countersignheader.businesstype", "zh-HK", "会签业务类型_hk", "会签业务类型（字典 accounting_financial_countersign_business_type：inquiry/pr/expense/standalone）"),

            // entity.countersignheader.businesskey
            new CultureLineSeedItem("entity.countersignheader.businesskey", "en-US", "会签业务键_us", "会签业务键（如 inquiry:123、pr:456、expense:789）"),
            // entity.countersignheader.businesskey
            new CultureLineSeedItem("entity.countersignheader.businesskey", "ja-JP", "会签业务键_jp", "会签业务键（如 inquiry:123、pr:456、expense:789）"),
            // entity.countersignheader.businesskey
            new CultureLineSeedItem("entity.countersignheader.businesskey", "zh-CN", "会签业务键", "会签业务键（如 inquiry:123、pr:456、expense:789）"),
            // entity.countersignheader.businesskey
            new CultureLineSeedItem("entity.countersignheader.businesskey", "zh-HK", "会签业务键_hk", "会签业务键（如 inquiry:123、pr:456、expense:789）"),

            // entity.countersignheader.stepno
            new CultureLineSeedItem("entity.countersignheader.stepno", "en-US", "会签步骤序号_us", "会签步骤序号（询价=1，PR=2，报销=3）"),
            // entity.countersignheader.stepno
            new CultureLineSeedItem("entity.countersignheader.stepno", "ja-JP", "会签步骤序号_jp", "会签步骤序号（询价=1，PR=2，报销=3）"),
            // entity.countersignheader.stepno
            new CultureLineSeedItem("entity.countersignheader.stepno", "zh-CN", "会签步骤序号", "会签步骤序号（询价=1，PR=2，报销=3）"),
            // entity.countersignheader.stepno
            new CultureLineSeedItem("entity.countersignheader.stepno", "zh-HK", "会签步骤序号_hk", "会签步骤序号（询价=1，PR=2，报销=3）"),

            // entity.countersignheader.countersigndepts
            new CultureLineSeedItem("entity.countersignheader.countersigndepts", "en-US", "会签部门_us", "会签部门（选项 TaktDepts/tree-options；DictValue=Id；多选 JSON）"),
            // entity.countersignheader.countersigndepts
            new CultureLineSeedItem("entity.countersignheader.countersigndepts", "ja-JP", "会签部门_jp", "会签部门（选项 TaktDepts/tree-options；DictValue=Id；多选 JSON）"),
            // entity.countersignheader.countersigndepts
            new CultureLineSeedItem("entity.countersignheader.countersigndepts", "zh-CN", "会签部门", "会签部门（选项 TaktDepts/tree-options；DictValue=Id；多选 JSON）"),
            // entity.countersignheader.countersigndepts
            new CultureLineSeedItem("entity.countersignheader.countersigndepts", "zh-HK", "会签部门_hk", "会签部门（选项 TaktDepts/tree-options；DictValue=Id；多选 JSON）"),

            // entity.countersignheader.financedept
            new CultureLineSeedItem("entity.countersignheader.financedept", "en-US", "财务部门_us", "财务部门 JSON"),
            // entity.countersignheader.financedept
            new CultureLineSeedItem("entity.countersignheader.financedept", "ja-JP", "财务部门_jp", "财务部门 JSON"),
            // entity.countersignheader.financedept
            new CultureLineSeedItem("entity.countersignheader.financedept", "zh-CN", "财务部门", "财务部门 JSON"),
            // entity.countersignheader.financedept
            new CultureLineSeedItem("entity.countersignheader.financedept", "zh-HK", "财务部门_hk", "财务部门 JSON"),

            // entity.countersignheader.budgetreviewcomment
            new CultureLineSeedItem("entity.countersignheader.budgetreviewcomment", "en-US", "预算审核意见_us", "预算审核意见"),
            // entity.countersignheader.budgetreviewcomment
            new CultureLineSeedItem("entity.countersignheader.budgetreviewcomment", "ja-JP", "预算审核意见_jp", "预算审核意见"),
            // entity.countersignheader.budgetreviewcomment
            new CultureLineSeedItem("entity.countersignheader.budgetreviewcomment", "zh-CN", "预算审核意见", "预算审核意见"),
            // entity.countersignheader.budgetreviewcomment
            new CultureLineSeedItem("entity.countersignheader.budgetreviewcomment", "zh-HK", "预算审核意见_hk", "预算审核意见"),

            // entity.countersignheader.executiveoffice
            new CultureLineSeedItem("entity.countersignheader.executiveoffice", "en-US", "总经室_us", "总经室 JSON"),
            // entity.countersignheader.executiveoffice
            new CultureLineSeedItem("entity.countersignheader.executiveoffice", "ja-JP", "总经室_jp", "总经室 JSON"),
            // entity.countersignheader.executiveoffice
            new CultureLineSeedItem("entity.countersignheader.executiveoffice", "zh-CN", "总经室", "总经室 JSON"),
            // entity.countersignheader.executiveoffice
            new CultureLineSeedItem("entity.countersignheader.executiveoffice", "zh-HK", "总经室_hk", "总经室 JSON"),

            // entity.countersignheader.applicantby
            new CultureLineSeedItem("entity.countersignheader.applicantby", "en-US", "申请人ID_us", "申请人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.countersignheader.applicantby
            new CultureLineSeedItem("entity.countersignheader.applicantby", "ja-JP", "申请人ID_jp", "申请人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.countersignheader.applicantby
            new CultureLineSeedItem("entity.countersignheader.applicantby", "zh-CN", "申请人ID", "申请人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.countersignheader.applicantby
            new CultureLineSeedItem("entity.countersignheader.applicantby", "zh-HK", "申请人ID_hk", "申请人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.countersignheader.applicantname
            new CultureLineSeedItem("entity.countersignheader.applicantname", "en-US", "申请人名称_us", "申请人名称（冗余：按 ApplicantBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.countersignheader.applicantname
            new CultureLineSeedItem("entity.countersignheader.applicantname", "ja-JP", "申请人名称_jp", "申请人名称（冗余：按 ApplicantBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.countersignheader.applicantname
            new CultureLineSeedItem("entity.countersignheader.applicantname", "zh-CN", "申请人名称", "申请人名称（冗余：按 ApplicantBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.countersignheader.applicantname
            new CultureLineSeedItem("entity.countersignheader.applicantname", "zh-HK", "申请人名称_hk", "申请人名称（冗余：按 ApplicantBy 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.countersignheader.applicationdeptid
            new CultureLineSeedItem("entity.countersignheader.applicationdeptid", "en-US", "申请部门ID_us", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.countersignheader.applicationdeptid
            new CultureLineSeedItem("entity.countersignheader.applicationdeptid", "ja-JP", "申请部门ID_jp", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.countersignheader.applicationdeptid
            new CultureLineSeedItem("entity.countersignheader.applicationdeptid", "zh-CN", "申请部门ID", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.countersignheader.applicationdeptid
            new CultureLineSeedItem("entity.countersignheader.applicationdeptid", "zh-HK", "申请部门ID_hk", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.countersignheader.applicationdeptname
            new CultureLineSeedItem("entity.countersignheader.applicationdeptname", "en-US", "申请部门名称_us", "申请部门名称（冗余：按 ApplicationDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.countersignheader.applicationdeptname
            new CultureLineSeedItem("entity.countersignheader.applicationdeptname", "ja-JP", "申请部门名称_jp", "申请部门名称（冗余：按 ApplicationDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.countersignheader.applicationdeptname
            new CultureLineSeedItem("entity.countersignheader.applicationdeptname", "zh-CN", "申请部门名称", "申请部门名称（冗余：按 ApplicationDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.countersignheader.applicationdeptname
            new CultureLineSeedItem("entity.countersignheader.applicationdeptname", "zh-HK", "申请部门名称_hk", "申请部门名称（冗余：按 ApplicationDeptId 取 TaktDept.DeptName1 联动）"),

            // entity.countersignheader.costbearerdeptid
            new CultureLineSeedItem("entity.countersignheader.costbearerdeptid", "en-US", "经费负担部门ID_us", "经费负担部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.countersignheader.costbearerdeptid
            new CultureLineSeedItem("entity.countersignheader.costbearerdeptid", "ja-JP", "经费负担部门ID_jp", "经费负担部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.countersignheader.costbearerdeptid
            new CultureLineSeedItem("entity.countersignheader.costbearerdeptid", "zh-CN", "经费负担部门ID", "经费负担部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.countersignheader.costbearerdeptid
            new CultureLineSeedItem("entity.countersignheader.costbearerdeptid", "zh-HK", "经费负担部门ID_hk", "经费负担部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.countersignheader.costbearerdeptname
            new CultureLineSeedItem("entity.countersignheader.costbearerdeptname", "en-US", "经费负担部门名称_us", "经费负担部门名称（冗余：按 CostBearerDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.countersignheader.costbearerdeptname
            new CultureLineSeedItem("entity.countersignheader.costbearerdeptname", "ja-JP", "经费负担部门名称_jp", "经费负担部门名称（冗余：按 CostBearerDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.countersignheader.costbearerdeptname
            new CultureLineSeedItem("entity.countersignheader.costbearerdeptname", "zh-CN", "经费负担部门名称", "经费负担部门名称（冗余：按 CostBearerDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.countersignheader.costbearerdeptname
            new CultureLineSeedItem("entity.countersignheader.costbearerdeptname", "zh-HK", "经费负担部门名称_hk", "经费负担部门名称（冗余：按 CostBearerDeptId 取 TaktDept.DeptName1 联动）"),

            // entity.countersignheader.isbudget
            new CultureLineSeedItem("entity.countersignheader.isbudget", "en-US", "预算否_us", "预算否（字典 sys_yes_no）"),
            // entity.countersignheader.isbudget
            new CultureLineSeedItem("entity.countersignheader.isbudget", "ja-JP", "预算否_jp", "预算否（字典 sys_yes_no）"),
            // entity.countersignheader.isbudget
            new CultureLineSeedItem("entity.countersignheader.isbudget", "zh-CN", "预算否", "预算否（字典 sys_yes_no）"),
            // entity.countersignheader.isbudget
            new CultureLineSeedItem("entity.countersignheader.isbudget", "zh-HK", "预算否_hk", "预算否（字典 sys_yes_no）"),

            // entity.countersignheader.budgetitemid
            new CultureLineSeedItem("entity.countersignheader.budgetitemid", "en-US", "预算项目ID_us", "预算项目（选项 TaktBudgetActuals/options；DictValue=Id）"),
            // entity.countersignheader.budgetitemid
            new CultureLineSeedItem("entity.countersignheader.budgetitemid", "ja-JP", "预算项目ID_jp", "预算项目（选项 TaktBudgetActuals/options；DictValue=Id）"),
            // entity.countersignheader.budgetitemid
            new CultureLineSeedItem("entity.countersignheader.budgetitemid", "zh-CN", "预算项目ID", "预算项目（选项 TaktBudgetActuals/options；DictValue=Id）"),
            // entity.countersignheader.budgetitemid
            new CultureLineSeedItem("entity.countersignheader.budgetitemid", "zh-HK", "预算项目ID_hk", "预算项目（选项 TaktBudgetActuals/options；DictValue=Id）"),

            // entity.countersignheader.budgetitem
            new CultureLineSeedItem("entity.countersignheader.budgetitem", "en-US", "预算项目名称_us", "预算项目名称（冗余：按 BudgetItemId 取 TaktBudgetActual.BudgetItemName 联动）"),
            // entity.countersignheader.budgetitem
            new CultureLineSeedItem("entity.countersignheader.budgetitem", "ja-JP", "预算项目名称_jp", "预算项目名称（冗余：按 BudgetItemId 取 TaktBudgetActual.BudgetItemName 联动）"),
            // entity.countersignheader.budgetitem
            new CultureLineSeedItem("entity.countersignheader.budgetitem", "zh-CN", "预算项目名称", "预算项目名称（冗余：按 BudgetItemId 取 TaktBudgetActual.BudgetItemName 联动）"),
            // entity.countersignheader.budgetitem
            new CultureLineSeedItem("entity.countersignheader.budgetitem", "zh-HK", "预算项目名称_hk", "预算项目名称（冗余：按 BudgetItemId 取 TaktBudgetActual.BudgetItemName 联动）"),

            // entity.countersignheader.budgetamount
            new CultureLineSeedItem("entity.countersignheader.budgetamount", "en-US", "预算金额_us", "预算金额（按 BudgetItemId 取 TaktBudgetActual.BudgetAmount 联动）"),
            // entity.countersignheader.budgetamount
            new CultureLineSeedItem("entity.countersignheader.budgetamount", "ja-JP", "预算金额_jp", "预算金额（按 BudgetItemId 取 TaktBudgetActual.BudgetAmount 联动）"),
            // entity.countersignheader.budgetamount
            new CultureLineSeedItem("entity.countersignheader.budgetamount", "zh-CN", "预算金额", "预算金额（按 BudgetItemId 取 TaktBudgetActual.BudgetAmount 联动）"),
            // entity.countersignheader.budgetamount
            new CultureLineSeedItem("entity.countersignheader.budgetamount", "zh-HK", "预算金额_hk", "预算金额（按 BudgetItemId 取 TaktBudgetActual.BudgetAmount 联动）"),

            // entity.countersignheader.applicationamount
            new CultureLineSeedItem("entity.countersignheader.applicationamount", "en-US", "申请金额_us", "申请金额"),
            // entity.countersignheader.applicationamount
            new CultureLineSeedItem("entity.countersignheader.applicationamount", "ja-JP", "申请金额_jp", "申请金额"),
            // entity.countersignheader.applicationamount
            new CultureLineSeedItem("entity.countersignheader.applicationamount", "zh-CN", "申请金额", "申请金额"),
            // entity.countersignheader.applicationamount
            new CultureLineSeedItem("entity.countersignheader.applicationamount", "zh-HK", "申请金额_hk", "申请金额"),

            // entity.countersignheader.countersigntitle
            new CultureLineSeedItem("entity.countersignheader.countersigntitle", "en-US", "标题_us", "标题"),
            // entity.countersignheader.countersigntitle
            new CultureLineSeedItem("entity.countersignheader.countersigntitle", "ja-JP", "标题_jp", "标题"),
            // entity.countersignheader.countersigntitle
            new CultureLineSeedItem("entity.countersignheader.countersigntitle", "zh-CN", "标题", "标题"),
            // entity.countersignheader.countersigntitle
            new CultureLineSeedItem("entity.countersignheader.countersigntitle", "zh-HK", "标题_hk", "标题"),

            // entity.countersignheader.applicationreason
            new CultureLineSeedItem("entity.countersignheader.applicationreason", "en-US", "申请原因_us", "申请原因"),
            // entity.countersignheader.applicationreason
            new CultureLineSeedItem("entity.countersignheader.applicationreason", "ja-JP", "申请原因_jp", "申请原因"),
            // entity.countersignheader.applicationreason
            new CultureLineSeedItem("entity.countersignheader.applicationreason", "zh-CN", "申请原因", "申请原因"),
            // entity.countersignheader.applicationreason
            new CultureLineSeedItem("entity.countersignheader.applicationreason", "zh-HK", "申请原因_hk", "申请原因"),

            // entity.countersignheader.budgetusagedescription
            new CultureLineSeedItem("entity.countersignheader.budgetusagedescription", "en-US", "预算使用说明_us", "预算使用说明"),
            // entity.countersignheader.budgetusagedescription
            new CultureLineSeedItem("entity.countersignheader.budgetusagedescription", "ja-JP", "预算使用说明_jp", "预算使用说明"),
            // entity.countersignheader.budgetusagedescription
            new CultureLineSeedItem("entity.countersignheader.budgetusagedescription", "zh-CN", "预算使用说明", "预算使用说明"),
            // entity.countersignheader.budgetusagedescription
            new CultureLineSeedItem("entity.countersignheader.budgetusagedescription", "zh-HK", "预算使用说明_hk", "预算使用说明"),

            // entity.countersignheader.targetandexpectedbenefit
            new CultureLineSeedItem("entity.countersignheader.targetandexpectedbenefit", "en-US", "目标与预期效益_us", "目标与预期效益"),
            // entity.countersignheader.targetandexpectedbenefit
            new CultureLineSeedItem("entity.countersignheader.targetandexpectedbenefit", "ja-JP", "目标与预期效益_jp", "目标与预期效益"),
            // entity.countersignheader.targetandexpectedbenefit
            new CultureLineSeedItem("entity.countersignheader.targetandexpectedbenefit", "zh-CN", "目标与预期效益", "目标与预期效益"),
            // entity.countersignheader.targetandexpectedbenefit
            new CultureLineSeedItem("entity.countersignheader.targetandexpectedbenefit", "zh-HK", "目标与预期效益_hk", "目标与预期效益"),

            // entity.countersignheader.filename
            new CultureLineSeedItem("entity.countersignheader.filename", "en-US", "文件名称_us", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.countersignheader.filename
            new CultureLineSeedItem("entity.countersignheader.filename", "ja-JP", "文件名称_jp", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.countersignheader.filename
            new CultureLineSeedItem("entity.countersignheader.filename", "zh-CN", "文件名称", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.countersignheader.filename
            new CultureLineSeedItem("entity.countersignheader.filename", "zh-HK", "文件名称_hk", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),

            // entity.countersignheader.accessurl
            new CultureLineSeedItem("entity.countersignheader.accessurl", "en-US", "访问地址_us", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.countersignheader.accessurl
            new CultureLineSeedItem("entity.countersignheader.accessurl", "ja-JP", "访问地址_jp", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.countersignheader.accessurl
            new CultureLineSeedItem("entity.countersignheader.accessurl", "zh-CN", "访问地址", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.countersignheader.accessurl
            new CultureLineSeedItem("entity.countersignheader.accessurl", "zh-HK", "访问地址_hk", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),

            // entity.countersignheader.countersignstatus
            new CultureLineSeedItem("entity.countersignheader.countersignstatus", "en-US", "会签单状态_us", "会签单状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.countersignheader.countersignstatus
            new CultureLineSeedItem("entity.countersignheader.countersignstatus", "ja-JP", "会签单状态_jp", "会签单状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.countersignheader.countersignstatus
            new CultureLineSeedItem("entity.countersignheader.countersignstatus", "zh-CN", "会签单状态", "会签单状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.countersignheader.countersignstatus
            new CultureLineSeedItem("entity.countersignheader.countersignstatus", "zh-HK", "会签单状态_hk", "会签单状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),

            // entity.countersignheader.countersignlines
            new CultureLineSeedItem("entity.countersignheader.countersignlines", "en-US", "会签明细列表_us", "会签明细列表（主子表关系）"),
            // entity.countersignheader.countersignlines
            new CultureLineSeedItem("entity.countersignheader.countersignlines", "ja-JP", "会签明细列表_jp", "会签明细列表（主子表关系）"),
            // entity.countersignheader.countersignlines
            new CultureLineSeedItem("entity.countersignheader.countersignlines", "zh-CN", "会签明细列表", "会签明细列表（主子表关系）"),
            // entity.countersignheader.countersignlines
            new CultureLineSeedItem("entity.countersignheader.countersignlines", "zh-HK", "会签明细列表_hk", "会签明细列表（主子表关系）"),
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
