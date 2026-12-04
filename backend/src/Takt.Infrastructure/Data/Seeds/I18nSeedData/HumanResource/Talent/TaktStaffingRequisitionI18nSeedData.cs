// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Talent
// 文件名称：TaktStaffingRequisitionI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktStaffingRequisition 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Talent;

/// <summary>
/// TaktStaffingRequisition 实体国际化翻译种子（键前缀 entity.staffingrequisition.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktStaffingRequisitionI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktStaffingRequisition 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 staffingrequisition 实体翻译...", tenantCode);

        foreach (var item in GetStaffingRequisitionTranslations())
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

        TaktLogger.Information("TaktStaffingRequisition 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktStaffingRequisition 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.staffingrequisition._self / entity.staffingrequisition.{{field}}；ResourceGroup=Talent；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetStaffingRequisitionTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.staffingrequisition._self
            new CultureLineSeedItem("entity.staffingrequisition._self", "en-US", "Staffing Requisition Information_us", "实体名称"),
            // entity.staffingrequisition._self
            new CultureLineSeedItem("entity.staffingrequisition._self", "ja-JP", "用人需求信息_jp", "实体名称"),
            // entity.staffingrequisition._self
            new CultureLineSeedItem("entity.staffingrequisition._self", "zh-CN", "用人需求信息", "实体名称"),
            // entity.staffingrequisition._self
            new CultureLineSeedItem("entity.staffingrequisition._self", "zh-HK", "用人需求信息_hk", "实体名称"),

            // entity.staffingrequisition.reqcode
            new CultureLineSeedItem("entity.staffingrequisition.reqcode", "en-US", "需求单号_us", "需求单号（租户+公司内唯一；自动生成，如 PR-2026-00123；前端表单选择编码规则后自动通过 TaktNumbering 需求单号规则生成并展示，非手输；单据类型菜单：用人需求）"),
            // entity.staffingrequisition.reqcode
            new CultureLineSeedItem("entity.staffingrequisition.reqcode", "ja-JP", "需求单号_jp", "需求单号（租户+公司内唯一；自动生成，如 PR-2026-00123；前端表单选择编码规则后自动通过 TaktNumbering 需求单号规则生成并展示，非手输；单据类型菜单：用人需求）"),
            // entity.staffingrequisition.reqcode
            new CultureLineSeedItem("entity.staffingrequisition.reqcode", "zh-CN", "需求单号", "需求单号（租户+公司内唯一；自动生成，如 PR-2026-00123；前端表单选择编码规则后自动通过 TaktNumbering 需求单号规则生成并展示，非手输；单据类型菜单：用人需求）"),
            // entity.staffingrequisition.reqcode
            new CultureLineSeedItem("entity.staffingrequisition.reqcode", "zh-HK", "需求单号_hk", "需求单号（租户+公司内唯一；自动生成，如 PR-2026-00123；前端表单选择编码规则后自动通过 TaktNumbering 需求单号规则生成并展示，非手输；单据类型菜单：用人需求）"),

            // entity.staffingrequisition.deptid
            new CultureLineSeedItem("entity.staffingrequisition.deptid", "en-US", "申请部门ID_us", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.staffingrequisition.deptid
            new CultureLineSeedItem("entity.staffingrequisition.deptid", "ja-JP", "申请部门ID_jp", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.staffingrequisition.deptid
            new CultureLineSeedItem("entity.staffingrequisition.deptid", "zh-CN", "申请部门ID", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.staffingrequisition.deptid
            new CultureLineSeedItem("entity.staffingrequisition.deptid", "zh-HK", "申请部门ID_hk", "申请部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.staffingrequisition.deptname
            new CultureLineSeedItem("entity.staffingrequisition.deptname", "en-US", "申请部门名称_us", "申请部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.staffingrequisition.deptname
            new CultureLineSeedItem("entity.staffingrequisition.deptname", "ja-JP", "申请部门名称_jp", "申请部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.staffingrequisition.deptname
            new CultureLineSeedItem("entity.staffingrequisition.deptname", "zh-CN", "申请部门名称", "申请部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.staffingrequisition.deptname
            new CultureLineSeedItem("entity.staffingrequisition.deptname", "zh-HK", "申请部门名称_hk", "申请部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),

            // entity.staffingrequisition.postid
            new CultureLineSeedItem("entity.staffingrequisition.postid", "en-US", "申请岗位ID_us", "申请岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.staffingrequisition.postid
            new CultureLineSeedItem("entity.staffingrequisition.postid", "ja-JP", "申请岗位ID_jp", "申请岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.staffingrequisition.postid
            new CultureLineSeedItem("entity.staffingrequisition.postid", "zh-CN", "申请岗位ID", "申请岗位（选项 TaktPosts/options；DictValue=Id）"),
            // entity.staffingrequisition.postid
            new CultureLineSeedItem("entity.staffingrequisition.postid", "zh-HK", "申请岗位ID_hk", "申请岗位（选项 TaktPosts/options；DictValue=Id）"),

            // entity.staffingrequisition.jobgrade
            new CultureLineSeedItem("entity.staffingrequisition.jobgrade", "en-US", "职级_us", "职级（可参照字典 sys_post_level；列存业务码，如 P3/M2）"),
            // entity.staffingrequisition.jobgrade
            new CultureLineSeedItem("entity.staffingrequisition.jobgrade", "ja-JP", "职级_jp", "职级（可参照字典 sys_post_level；列存业务码，如 P3/M2）"),
            // entity.staffingrequisition.jobgrade
            new CultureLineSeedItem("entity.staffingrequisition.jobgrade", "zh-CN", "职级", "职级（可参照字典 sys_post_level；列存业务码，如 P3/M2）"),
            // entity.staffingrequisition.jobgrade
            new CultureLineSeedItem("entity.staffingrequisition.jobgrade", "zh-HK", "职级_hk", "职级（可参照字典 sys_post_level；列存业务码，如 P3/M2）"),

            // entity.staffingrequisition.requestqty
            new CultureLineSeedItem("entity.staffingrequisition.requestqty", "en-US", "需求人数_us", "需求人数（默认 1）"),
            // entity.staffingrequisition.requestqty
            new CultureLineSeedItem("entity.staffingrequisition.requestqty", "ja-JP", "需求人数_jp", "需求人数（默认 1）"),
            // entity.staffingrequisition.requestqty
            new CultureLineSeedItem("entity.staffingrequisition.requestqty", "zh-CN", "需求人数", "需求人数（默认 1）"),
            // entity.staffingrequisition.requestqty
            new CultureLineSeedItem("entity.staffingrequisition.requestqty", "zh-HK", "需求人数_hk", "需求人数（默认 1）"),

            // entity.staffingrequisition.headcounttype
            new CultureLineSeedItem("entity.staffingrequisition.headcounttype", "en-US", "编制类型_us", "编制类型（字典 humanresource_talent_headcount_type；列存 DictValue：formal/dispatch/intern/temp）"),
            // entity.staffingrequisition.headcounttype
            new CultureLineSeedItem("entity.staffingrequisition.headcounttype", "ja-JP", "编制类型_jp", "编制类型（字典 humanresource_talent_headcount_type；列存 DictValue：formal/dispatch/intern/temp）"),
            // entity.staffingrequisition.headcounttype
            new CultureLineSeedItem("entity.staffingrequisition.headcounttype", "zh-CN", "编制类型", "编制类型（字典 humanresource_talent_headcount_type；列存 DictValue：formal/dispatch/intern/temp）"),
            // entity.staffingrequisition.headcounttype
            new CultureLineSeedItem("entity.staffingrequisition.headcounttype", "zh-HK", "编制类型_hk", "编制类型（字典 humanresource_talent_headcount_type；列存 DictValue：formal/dispatch/intern/temp）"),

            // entity.staffingrequisition.reasoncode
            new CultureLineSeedItem("entity.staffingrequisition.reasoncode", "en-US", "需求原因_us", "需求原因（字典 humanresource_talent_staffing_reason_code；列存 DictValue：new_headcount/replacement/expansion/substitute）"),
            // entity.staffingrequisition.reasoncode
            new CultureLineSeedItem("entity.staffingrequisition.reasoncode", "ja-JP", "需求原因_jp", "需求原因（字典 humanresource_talent_staffing_reason_code；列存 DictValue：new_headcount/replacement/expansion/substitute）"),
            // entity.staffingrequisition.reasoncode
            new CultureLineSeedItem("entity.staffingrequisition.reasoncode", "zh-CN", "需求原因", "需求原因（字典 humanresource_talent_staffing_reason_code；列存 DictValue：new_headcount/replacement/expansion/substitute）"),
            // entity.staffingrequisition.reasoncode
            new CultureLineSeedItem("entity.staffingrequisition.reasoncode", "zh-HK", "需求原因_hk", "需求原因（字典 humanresource_talent_staffing_reason_code；列存 DictValue：new_headcount/replacement/expansion/substitute）"),

            // entity.staffingrequisition.replaceemployeeid
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployeeid", "en-US", "替补员工ID_us", "替补员工（选项 TaktEmployeeHeaders/options；离职补充时填原员工，可空，DictValue=Id）"),
            // entity.staffingrequisition.replaceemployeeid
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployeeid", "ja-JP", "替补员工ID_jp", "替补员工（选项 TaktEmployeeHeaders/options；离职补充时填原员工，可空，DictValue=Id）"),
            // entity.staffingrequisition.replaceemployeeid
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployeeid", "zh-CN", "替补员工ID", "替补员工（选项 TaktEmployeeHeaders/options；离职补充时填原员工，可空，DictValue=Id）"),
            // entity.staffingrequisition.replaceemployeeid
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployeeid", "zh-HK", "替补员工ID_hk", "替补员工（选项 TaktEmployeeHeaders/options；离职补充时填原员工，可空，DictValue=Id）"),

            // entity.staffingrequisition.replaceemployeename
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployeename", "en-US", "替补员工名称_us", "替补员工名称（冗余：按 ReplaceEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.staffingrequisition.replaceemployeename
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployeename", "ja-JP", "替补员工名称_jp", "替补员工名称（冗余：按 ReplaceEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.staffingrequisition.replaceemployeename
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployeename", "zh-CN", "替补员工名称", "替补员工名称（冗余：按 ReplaceEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.staffingrequisition.replaceemployeename
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployeename", "zh-HK", "替补员工名称_hk", "替补员工名称（冗余：按 ReplaceEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.staffingrequisition.expectedonboarddate
            new CultureLineSeedItem("entity.staffingrequisition.expectedonboarddate", "en-US", "期望入职日_us", "期望入职日"),
            // entity.staffingrequisition.expectedonboarddate
            new CultureLineSeedItem("entity.staffingrequisition.expectedonboarddate", "ja-JP", "期望入职日_jp", "期望入职日"),
            // entity.staffingrequisition.expectedonboarddate
            new CultureLineSeedItem("entity.staffingrequisition.expectedonboarddate", "zh-CN", "期望入职日", "期望入职日"),
            // entity.staffingrequisition.expectedonboarddate
            new CultureLineSeedItem("entity.staffingrequisition.expectedonboarddate", "zh-HK", "期望入职日_hk", "期望入职日"),

            // entity.staffingrequisition.contracttype
            new CultureLineSeedItem("entity.staffingrequisition.contracttype", "en-US", "合同类型_us", "合同类型（字典 humanresource_talent_staffing_contract_type；列存 DictValue：fixed/indefinite/intern_agreement）"),
            // entity.staffingrequisition.contracttype
            new CultureLineSeedItem("entity.staffingrequisition.contracttype", "ja-JP", "合同类型_jp", "合同类型（字典 humanresource_talent_staffing_contract_type；列存 DictValue：fixed/indefinite/intern_agreement）"),
            // entity.staffingrequisition.contracttype
            new CultureLineSeedItem("entity.staffingrequisition.contracttype", "zh-CN", "合同类型", "合同类型（字典 humanresource_talent_staffing_contract_type；列存 DictValue：fixed/indefinite/intern_agreement）"),
            // entity.staffingrequisition.contracttype
            new CultureLineSeedItem("entity.staffingrequisition.contracttype", "zh-HK", "合同类型_hk", "合同类型（字典 humanresource_talent_staffing_contract_type；列存 DictValue：fixed/indefinite/intern_agreement）"),

            // entity.staffingrequisition.worklocation
            new CultureLineSeedItem("entity.staffingrequisition.worklocation", "en-US", "工作地点_us", "工作地点（如工厂/分公司）"),
            // entity.staffingrequisition.worklocation
            new CultureLineSeedItem("entity.staffingrequisition.worklocation", "ja-JP", "工作地点_jp", "工作地点（如工厂/分公司）"),
            // entity.staffingrequisition.worklocation
            new CultureLineSeedItem("entity.staffingrequisition.worklocation", "zh-CN", "工作地点", "工作地点（如工厂/分公司）"),
            // entity.staffingrequisition.worklocation
            new CultureLineSeedItem("entity.staffingrequisition.worklocation", "zh-HK", "工作地点_hk", "工作地点（如工厂/分公司）"),

            // entity.staffingrequisition.jobdesc
            new CultureLineSeedItem("entity.staffingrequisition.jobdesc", "en-US", "岗位职责_us", "岗位职责"),
            // entity.staffingrequisition.jobdesc
            new CultureLineSeedItem("entity.staffingrequisition.jobdesc", "ja-JP", "岗位职责_jp", "岗位职责"),
            // entity.staffingrequisition.jobdesc
            new CultureLineSeedItem("entity.staffingrequisition.jobdesc", "zh-CN", "岗位职责", "岗位职责"),
            // entity.staffingrequisition.jobdesc
            new CultureLineSeedItem("entity.staffingrequisition.jobdesc", "zh-HK", "岗位职责_hk", "岗位职责"),

            // entity.staffingrequisition.qualification
            new CultureLineSeedItem("entity.staffingrequisition.qualification", "en-US", "任职要求_us", "任职要求（学历/经验/技能）"),
            // entity.staffingrequisition.qualification
            new CultureLineSeedItem("entity.staffingrequisition.qualification", "ja-JP", "任职要求_jp", "任职要求（学历/经验/技能）"),
            // entity.staffingrequisition.qualification
            new CultureLineSeedItem("entity.staffingrequisition.qualification", "zh-CN", "任职要求", "任职要求（学历/经验/技能）"),
            // entity.staffingrequisition.qualification
            new CultureLineSeedItem("entity.staffingrequisition.qualification", "zh-HK", "任职要求_hk", "任职要求（学历/经验/技能）"),

            // entity.staffingrequisition.budgetyear
            new CultureLineSeedItem("entity.staffingrequisition.budgetyear", "en-US", "预算年度_us", "预算年度（用于 headcount 控制）"),
            // entity.staffingrequisition.budgetyear
            new CultureLineSeedItem("entity.staffingrequisition.budgetyear", "ja-JP", "预算年度_jp", "预算年度（用于 headcount 控制）"),
            // entity.staffingrequisition.budgetyear
            new CultureLineSeedItem("entity.staffingrequisition.budgetyear", "zh-CN", "预算年度", "预算年度（用于 headcount 控制）"),
            // entity.staffingrequisition.budgetyear
            new CultureLineSeedItem("entity.staffingrequisition.budgetyear", "zh-HK", "预算年度_hk", "预算年度（用于 headcount 控制）"),

            // entity.staffingrequisition.dept
            new CultureLineSeedItem("entity.staffingrequisition.dept", "en-US", "申请部门_us", "申请部门"),
            // entity.staffingrequisition.dept
            new CultureLineSeedItem("entity.staffingrequisition.dept", "ja-JP", "申请部门_jp", "申请部门"),
            // entity.staffingrequisition.dept
            new CultureLineSeedItem("entity.staffingrequisition.dept", "zh-CN", "申请部门", "申请部门"),
            // entity.staffingrequisition.dept
            new CultureLineSeedItem("entity.staffingrequisition.dept", "zh-HK", "申请部门_hk", "申请部门"),

            // entity.staffingrequisition.post
            new CultureLineSeedItem("entity.staffingrequisition.post", "en-US", "申请岗位_us", "申请岗位"),
            // entity.staffingrequisition.post
            new CultureLineSeedItem("entity.staffingrequisition.post", "ja-JP", "申请岗位_jp", "申请岗位"),
            // entity.staffingrequisition.post
            new CultureLineSeedItem("entity.staffingrequisition.post", "zh-CN", "申请岗位", "申请岗位"),
            // entity.staffingrequisition.post
            new CultureLineSeedItem("entity.staffingrequisition.post", "zh-HK", "申请岗位_hk", "申请岗位"),

            // entity.staffingrequisition.replaceemployee
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployee", "en-US", "替补员工_us", "替补员工"),
            // entity.staffingrequisition.replaceemployee
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployee", "ja-JP", "替补员工_jp", "替补员工"),
            // entity.staffingrequisition.replaceemployee
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployee", "zh-CN", "替补员工", "替补员工"),
            // entity.staffingrequisition.replaceemployee
            new CultureLineSeedItem("entity.staffingrequisition.replaceemployee", "zh-HK", "替补员工_hk", "替补员工"),

            // entity.staffingrequisition.jobpostings
            new CultureLineSeedItem("entity.staffingrequisition.jobpostings", "en-US", "职位发布_us", "职位发布"),
            // entity.staffingrequisition.jobpostings
            new CultureLineSeedItem("entity.staffingrequisition.jobpostings", "ja-JP", "职位发布_jp", "职位发布"),
            // entity.staffingrequisition.jobpostings
            new CultureLineSeedItem("entity.staffingrequisition.jobpostings", "zh-CN", "职位发布", "职位发布"),
            // entity.staffingrequisition.jobpostings
            new CultureLineSeedItem("entity.staffingrequisition.jobpostings", "zh-HK", "职位发布_hk", "职位发布"),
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
        cultureLine.ResourceGroup = "Talent";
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
