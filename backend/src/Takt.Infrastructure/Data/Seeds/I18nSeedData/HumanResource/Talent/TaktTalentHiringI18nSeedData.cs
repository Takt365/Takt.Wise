// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Talent
// 文件名称：TaktTalentHiringI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktTalentHiring 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktTalentHiring 实体国际化翻译种子（键前缀 entity.talenthiring.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktTalentHiringI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktTalentHiring 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 talenthiring 实体翻译...", tenantCode);

        foreach (var item in GetTalentHiringTranslations())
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

        TaktLogger.Information("TaktTalentHiring 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktTalentHiring 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.talenthiring._self / entity.talenthiring.{{field}}；ResourceGroup=Talent；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetTalentHiringTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.talenthiring._self
            new CultureLineSeedItem("entity.talenthiring._self", "en-US", "Talent Hiring Information_us", "实体名称"),
            // entity.talenthiring._self
            new CultureLineSeedItem("entity.talenthiring._self", "ja-JP", "正式录用信息_jp", "实体名称"),
            // entity.talenthiring._self
            new CultureLineSeedItem("entity.talenthiring._self", "zh-CN", "正式录用信息", "实体名称"),
            // entity.talenthiring._self
            new CultureLineSeedItem("entity.talenthiring._self", "zh-HK", "正式录用信息_hk", "实体名称"),

            // entity.talenthiring.jobpostingid
            new CultureLineSeedItem("entity.talenthiring.jobpostingid", "en-US", "职位发布ID_us", "职位发布（选项 TaktJobPostings/options；DictValue=Id）"),
            // entity.talenthiring.jobpostingid
            new CultureLineSeedItem("entity.talenthiring.jobpostingid", "ja-JP", "职位发布ID_jp", "职位发布（选项 TaktJobPostings/options；DictValue=Id）"),
            // entity.talenthiring.jobpostingid
            new CultureLineSeedItem("entity.talenthiring.jobpostingid", "zh-CN", "职位发布ID", "职位发布（选项 TaktJobPostings/options；DictValue=Id）"),
            // entity.talenthiring.jobpostingid
            new CultureLineSeedItem("entity.talenthiring.jobpostingid", "zh-HK", "职位发布ID_hk", "职位发布（选项 TaktJobPostings/options；DictValue=Id）"),

            // entity.talenthiring.hiringcode
            new CultureLineSeedItem("entity.talenthiring.hiringcode", "en-US", "正式录用编码_us", "正式录用编码（租户+公司内业务编码；前端表单选择编码规则后自动通过 TaktNumbering 正式录用编码规则生成并展示，非手输；单据类型菜单：正式录用）"),
            // entity.talenthiring.hiringcode
            new CultureLineSeedItem("entity.talenthiring.hiringcode", "ja-JP", "正式录用编码_jp", "正式录用编码（租户+公司内业务编码；前端表单选择编码规则后自动通过 TaktNumbering 正式录用编码规则生成并展示，非手输；单据类型菜单：正式录用）"),
            // entity.talenthiring.hiringcode
            new CultureLineSeedItem("entity.talenthiring.hiringcode", "zh-CN", "正式录用编码", "正式录用编码（租户+公司内业务编码；前端表单选择编码规则后自动通过 TaktNumbering 正式录用编码规则生成并展示，非手输；单据类型菜单：正式录用）"),
            // entity.talenthiring.hiringcode
            new CultureLineSeedItem("entity.talenthiring.hiringcode", "zh-HK", "正式录用编码_hk", "正式录用编码（租户+公司内业务编码；前端表单选择编码规则后自动通过 TaktNumbering 正式录用编码规则生成并展示，非手输；单据类型菜单：正式录用）"),

            // entity.talenthiring.hiredate
            new CultureLineSeedItem("entity.talenthiring.hiredate", "en-US", "正式录用日期_us", "正式录用日期"),
            // entity.talenthiring.hiredate
            new CultureLineSeedItem("entity.talenthiring.hiredate", "ja-JP", "正式录用日期_jp", "正式录用日期"),
            // entity.talenthiring.hiredate
            new CultureLineSeedItem("entity.talenthiring.hiredate", "zh-CN", "正式录用日期", "正式录用日期"),
            // entity.talenthiring.hiredate
            new CultureLineSeedItem("entity.talenthiring.hiredate", "zh-HK", "正式录用日期_hk", "正式录用日期"),

            // entity.talenthiring.employeeid
            new CultureLineSeedItem("entity.talenthiring.employeeid", "en-US", "关联员工ID_us", "关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）"),
            // entity.talenthiring.employeeid
            new CultureLineSeedItem("entity.talenthiring.employeeid", "ja-JP", "关联员工ID_jp", "关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）"),
            // entity.talenthiring.employeeid
            new CultureLineSeedItem("entity.talenthiring.employeeid", "zh-CN", "关联员工ID", "关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）"),
            // entity.talenthiring.employeeid
            new CultureLineSeedItem("entity.talenthiring.employeeid", "zh-HK", "关联员工ID_hk", "关联员工（选项 TaktEmployeeHeaders/options；录用通过并建档后回填，可空，DictValue=Id）"),

            // entity.talenthiring.employeename
            new CultureLineSeedItem("entity.talenthiring.employeename", "en-US", "员工名称_us", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.talenthiring.employeename
            new CultureLineSeedItem("entity.talenthiring.employeename", "ja-JP", "员工名称_jp", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.talenthiring.employeename
            new CultureLineSeedItem("entity.talenthiring.employeename", "zh-CN", "员工名称", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.talenthiring.employeename
            new CultureLineSeedItem("entity.talenthiring.employeename", "zh-HK", "员工名称_hk", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.talenthiring.deptid
            new CultureLineSeedItem("entity.talenthiring.deptid", "en-US", "录用部门ID_us", "录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.talenthiring.deptid
            new CultureLineSeedItem("entity.talenthiring.deptid", "ja-JP", "录用部门ID_jp", "录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.talenthiring.deptid
            new CultureLineSeedItem("entity.talenthiring.deptid", "zh-CN", "录用部门ID", "录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),
            // entity.talenthiring.deptid
            new CultureLineSeedItem("entity.talenthiring.deptid", "zh-HK", "录用部门ID_hk", "录用部门（关联 TaktDept.Id，选项 TaktDepts/tree-options）"),

            // entity.talenthiring.deptname
            new CultureLineSeedItem("entity.talenthiring.deptname", "en-US", "录用部门名称_us", "录用部门名称"),
            // entity.talenthiring.deptname
            new CultureLineSeedItem("entity.talenthiring.deptname", "ja-JP", "录用部门名称_jp", "录用部门名称"),
            // entity.talenthiring.deptname
            new CultureLineSeedItem("entity.talenthiring.deptname", "zh-CN", "录用部门名称", "录用部门名称"),
            // entity.talenthiring.deptname
            new CultureLineSeedItem("entity.talenthiring.deptname", "zh-HK", "录用部门名称_hk", "录用部门名称"),

            // entity.talenthiring.postid
            new CultureLineSeedItem("entity.talenthiring.postid", "en-US", "录用岗位ID_us", "录用岗位（选项 TaktPosts/options，可空，DictValue=Id）"),
            // entity.talenthiring.postid
            new CultureLineSeedItem("entity.talenthiring.postid", "ja-JP", "录用岗位ID_jp", "录用岗位（选项 TaktPosts/options，可空，DictValue=Id）"),
            // entity.talenthiring.postid
            new CultureLineSeedItem("entity.talenthiring.postid", "zh-CN", "录用岗位ID", "录用岗位（选项 TaktPosts/options，可空，DictValue=Id）"),
            // entity.talenthiring.postid
            new CultureLineSeedItem("entity.talenthiring.postid", "zh-HK", "录用岗位ID_hk", "录用岗位（选项 TaktPosts/options，可空，DictValue=Id）"),

            // entity.talenthiring.postname
            new CultureLineSeedItem("entity.talenthiring.postname", "en-US", "录用岗位名称_us", "录用岗位名称"),
            // entity.talenthiring.postname
            new CultureLineSeedItem("entity.talenthiring.postname", "ja-JP", "录用岗位名称_jp", "录用岗位名称"),
            // entity.talenthiring.postname
            new CultureLineSeedItem("entity.talenthiring.postname", "zh-CN", "录用岗位名称", "录用岗位名称"),
            // entity.talenthiring.postname
            new CultureLineSeedItem("entity.talenthiring.postname", "zh-HK", "录用岗位名称_hk", "录用岗位名称"),

            // entity.talenthiring.reason
            new CultureLineSeedItem("entity.talenthiring.reason", "en-US", "正式录用说明_us", "正式录用说明"),
            // entity.talenthiring.reason
            new CultureLineSeedItem("entity.talenthiring.reason", "ja-JP", "正式录用说明_jp", "正式录用说明"),
            // entity.talenthiring.reason
            new CultureLineSeedItem("entity.talenthiring.reason", "zh-CN", "正式录用说明", "正式录用说明"),
            // entity.talenthiring.reason
            new CultureLineSeedItem("entity.talenthiring.reason", "zh-HK", "正式录用说明_hk", "正式录用说明"),

            // entity.talenthiring.jobposting
            new CultureLineSeedItem("entity.talenthiring.jobposting", "en-US", "职位发布_us", "职位发布"),
            // entity.talenthiring.jobposting
            new CultureLineSeedItem("entity.talenthiring.jobposting", "ja-JP", "职位发布_jp", "职位发布"),
            // entity.talenthiring.jobposting
            new CultureLineSeedItem("entity.talenthiring.jobposting", "zh-CN", "职位发布", "职位发布"),
            // entity.talenthiring.jobposting
            new CultureLineSeedItem("entity.talenthiring.jobposting", "zh-HK", "职位发布_hk", "职位发布"),

            // entity.talenthiring.employeeonboardings
            new CultureLineSeedItem("entity.talenthiring.employeeonboardings", "en-US", "入职待办_us", "入职待办"),
            // entity.talenthiring.employeeonboardings
            new CultureLineSeedItem("entity.talenthiring.employeeonboardings", "ja-JP", "入职待办_jp", "入职待办"),
            // entity.talenthiring.employeeonboardings
            new CultureLineSeedItem("entity.talenthiring.employeeonboardings", "zh-CN", "入职待办", "入职待办"),
            // entity.talenthiring.employeeonboardings
            new CultureLineSeedItem("entity.talenthiring.employeeonboardings", "zh-HK", "入职待办_hk", "入职待办"),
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
