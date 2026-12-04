// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Organization
// 文件名称：TaktPostI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPost 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Organization;

/// <summary>
/// TaktPost 实体国际化翻译种子（键前缀 entity.post.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPostI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPost 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 post 实体翻译...", tenantCode);

        foreach (var item in GetPostTranslations())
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

        TaktLogger.Information("TaktPost 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPost 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.post._self / entity.post.{{field}}；ResourceGroup=Organization；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPostTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.post._self
            new CultureLineSeedItem("entity.post._self", "en-US", "Post Information_us", "实体名称"),
            // entity.post._self
            new CultureLineSeedItem("entity.post._self", "ja-JP", "岗位信息_jp", "实体名称"),
            // entity.post._self
            new CultureLineSeedItem("entity.post._self", "zh-CN", "岗位信息", "实体名称"),
            // entity.post._self
            new CultureLineSeedItem("entity.post._self", "zh-HK", "岗位信息_hk", "实体名称"),

            // entity.post.code
            new CultureLineSeedItem("entity.post.code", "en-US", "岗位编码_us", "岗位编码（唯一索引：租户+公司内唯一，见 ix_post_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 岗位编码规则生成并展示，非手输；单据类型菜单：岗位管理）"),
            // entity.post.code
            new CultureLineSeedItem("entity.post.code", "ja-JP", "岗位编码_jp", "岗位编码（唯一索引：租户+公司内唯一，见 ix_post_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 岗位编码规则生成并展示，非手输；单据类型菜单：岗位管理）"),
            // entity.post.code
            new CultureLineSeedItem("entity.post.code", "zh-CN", "岗位编码", "岗位编码（唯一索引：租户+公司内唯一，见 ix_post_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 岗位编码规则生成并展示，非手输；单据类型菜单：岗位管理）"),
            // entity.post.code
            new CultureLineSeedItem("entity.post.code", "zh-HK", "岗位编码_hk", "岗位编码（唯一索引：租户+公司内唯一，见 ix_post_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 岗位编码规则生成并展示，非手输；单据类型菜单：岗位管理）"),

            // entity.post.name
            new CultureLineSeedItem("entity.post.name", "en-US", "岗位名称_us", "岗位名称"),
            // entity.post.name
            new CultureLineSeedItem("entity.post.name", "ja-JP", "岗位名称_jp", "岗位名称"),
            // entity.post.name
            new CultureLineSeedItem("entity.post.name", "zh-CN", "岗位名称", "岗位名称"),
            // entity.post.name
            new CultureLineSeedItem("entity.post.name", "zh-HK", "岗位名称_hk", "岗位名称"),

            // entity.post.deptid
            new CultureLineSeedItem("entity.post.deptid", "en-US", "所属部门ID_us", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),
            // entity.post.deptid
            new CultureLineSeedItem("entity.post.deptid", "ja-JP", "所属部门ID_jp", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),
            // entity.post.deptid
            new CultureLineSeedItem("entity.post.deptid", "zh-CN", "所属部门ID", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),
            // entity.post.deptid
            new CultureLineSeedItem("entity.post.deptid", "zh-HK", "所属部门ID_hk", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),

            // entity.post.deptname
            new CultureLineSeedItem("entity.post.deptname", "en-US", "所属部门名称_us", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),
            // entity.post.deptname
            new CultureLineSeedItem("entity.post.deptname", "ja-JP", "所属部门名称_jp", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),
            // entity.post.deptname
            new CultureLineSeedItem("entity.post.deptname", "zh-CN", "所属部门名称", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),
            // entity.post.deptname
            new CultureLineSeedItem("entity.post.deptname", "zh-HK", "所属部门名称_hk", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),

            // entity.post.category
            new CultureLineSeedItem("entity.post.category", "en-US", "岗位类别_us", "岗位类别（字典 sys_post_category；列存 DictValue：MGT=管理岗 PRO=专业岗 ENG=技术岗 SUP=支持岗 OPS=操作岗）"),
            // entity.post.category
            new CultureLineSeedItem("entity.post.category", "ja-JP", "岗位类别_jp", "岗位类别（字典 sys_post_category；列存 DictValue：MGT=管理岗 PRO=专业岗 ENG=技术岗 SUP=支持岗 OPS=操作岗）"),
            // entity.post.category
            new CultureLineSeedItem("entity.post.category", "zh-CN", "岗位类别", "岗位类别（字典 sys_post_category；列存 DictValue：MGT=管理岗 PRO=专业岗 ENG=技术岗 SUP=支持岗 OPS=操作岗）"),
            // entity.post.category
            new CultureLineSeedItem("entity.post.category", "zh-HK", "岗位类别_hk", "岗位类别（字典 sys_post_category；列存 DictValue：MGT=管理岗 PRO=专业岗 ENG=技术岗 SUP=支持岗 OPS=操作岗）"),

            // entity.post.level
            new CultureLineSeedItem("entity.post.level", "en-US", "岗位职级_us", "岗位职级（字典 sys_post_level；列存 DictValue：P1~P4 专业序列 M1~M5 管理序列）"),
            // entity.post.level
            new CultureLineSeedItem("entity.post.level", "ja-JP", "岗位职级_jp", "岗位职级（字典 sys_post_level；列存 DictValue：P1~P4 专业序列 M1~M5 管理序列）"),
            // entity.post.level
            new CultureLineSeedItem("entity.post.level", "zh-CN", "岗位职级", "岗位职级（字典 sys_post_level；列存 DictValue：P1~P4 专业序列 M1~M5 管理序列）"),
            // entity.post.level
            new CultureLineSeedItem("entity.post.level", "zh-HK", "岗位职级_hk", "岗位职级（字典 sys_post_level；列存 DictValue：P1~P4 专业序列 M1~M5 管理序列）"),

            // entity.post.headcount
            new CultureLineSeedItem("entity.post.headcount", "en-US", "编制人数_us", "编制人数"),
            // entity.post.headcount
            new CultureLineSeedItem("entity.post.headcount", "ja-JP", "编制人数_jp", "编制人数"),
            // entity.post.headcount
            new CultureLineSeedItem("entity.post.headcount", "zh-CN", "编制人数", "编制人数"),
            // entity.post.headcount
            new CultureLineSeedItem("entity.post.headcount", "zh-HK", "编制人数_hk", "编制人数"),

            // entity.post.currentcount
            new CultureLineSeedItem("entity.post.currentcount", "en-US", "当前在职人数_us", "当前在职人数"),
            // entity.post.currentcount
            new CultureLineSeedItem("entity.post.currentcount", "ja-JP", "当前在职人数_jp", "当前在职人数"),
            // entity.post.currentcount
            new CultureLineSeedItem("entity.post.currentcount", "zh-CN", "当前在职人数", "当前在职人数"),
            // entity.post.currentcount
            new CultureLineSeedItem("entity.post.currentcount", "zh-HK", "当前在职人数_hk", "当前在职人数"),

            // entity.post.responsibilities
            new CultureLineSeedItem("entity.post.responsibilities", "en-US", "岗位职责_us", "岗位职责"),
            // entity.post.responsibilities
            new CultureLineSeedItem("entity.post.responsibilities", "ja-JP", "岗位职责_jp", "岗位职责"),
            // entity.post.responsibilities
            new CultureLineSeedItem("entity.post.responsibilities", "zh-CN", "岗位职责", "岗位职责"),
            // entity.post.responsibilities
            new CultureLineSeedItem("entity.post.responsibilities", "zh-HK", "岗位职责_hk", "岗位职责"),

            // entity.post.requirements
            new CultureLineSeedItem("entity.post.requirements", "en-US", "任职要求_us", "任职要求"),
            // entity.post.requirements
            new CultureLineSeedItem("entity.post.requirements", "ja-JP", "任职要求_jp", "任职要求"),
            // entity.post.requirements
            new CultureLineSeedItem("entity.post.requirements", "zh-CN", "任职要求", "任职要求"),
            // entity.post.requirements
            new CultureLineSeedItem("entity.post.requirements", "zh-HK", "任职要求_hk", "任职要求"),

            // entity.post.educationrequired
            new CultureLineSeedItem("entity.post.educationrequired", "en-US", "学历要求_us", "学历要求（字典 humanresource_personnel_education_level；1=高中及以下 2=大专 3=本科 4=硕士 5=博士）"),
            // entity.post.educationrequired
            new CultureLineSeedItem("entity.post.educationrequired", "ja-JP", "学历要求_jp", "学历要求（字典 humanresource_personnel_education_level；1=高中及以下 2=大专 3=本科 4=硕士 5=博士）"),
            // entity.post.educationrequired
            new CultureLineSeedItem("entity.post.educationrequired", "zh-CN", "学历要求", "学历要求（字典 humanresource_personnel_education_level；1=高中及以下 2=大专 3=本科 4=硕士 5=博士）"),
            // entity.post.educationrequired
            new CultureLineSeedItem("entity.post.educationrequired", "zh-HK", "学历要求_hk", "学历要求（字典 humanresource_personnel_education_level；1=高中及以下 2=大专 3=本科 4=硕士 5=博士）"),

            // entity.post.experienceyears
            new CultureLineSeedItem("entity.post.experienceyears", "en-US", "工作经验要求（年）_us", "工作经验要求（年）"),
            // entity.post.experienceyears
            new CultureLineSeedItem("entity.post.experienceyears", "ja-JP", "工作经验要求（年）_jp", "工作经验要求（年）"),
            // entity.post.experienceyears
            new CultureLineSeedItem("entity.post.experienceyears", "zh-CN", "工作经验要求（年）", "工作经验要求（年）"),
            // entity.post.experienceyears
            new CultureLineSeedItem("entity.post.experienceyears", "zh-HK", "工作经验要求（年）_hk", "工作经验要求（年）"),

            // entity.post.salarymin
            new CultureLineSeedItem("entity.post.salarymin", "en-US", "薪资范围（最低）_us", "薪资范围（最低）"),
            // entity.post.salarymin
            new CultureLineSeedItem("entity.post.salarymin", "ja-JP", "薪资范围（最低）_jp", "薪资范围（最低）"),
            // entity.post.salarymin
            new CultureLineSeedItem("entity.post.salarymin", "zh-CN", "薪资范围（最低）", "薪资范围（最低）"),
            // entity.post.salarymin
            new CultureLineSeedItem("entity.post.salarymin", "zh-HK", "薪资范围（最低）_hk", "薪资范围（最低）"),

            // entity.post.salarymax
            new CultureLineSeedItem("entity.post.salarymax", "en-US", "薪资范围（最高）_us", "薪资范围（最高）"),
            // entity.post.salarymax
            new CultureLineSeedItem("entity.post.salarymax", "ja-JP", "薪资范围（最高）_jp", "薪资范围（最高）"),
            // entity.post.salarymax
            new CultureLineSeedItem("entity.post.salarymax", "zh-CN", "薪资范围（最高）", "薪资范围（最高）"),
            // entity.post.salarymax
            new CultureLineSeedItem("entity.post.salarymax", "zh-HK", "薪资范围（最高）_hk", "薪资范围（最高）"),

            // entity.post.isbuiltin
            new CultureLineSeedItem("entity.post.isbuiltin", "en-US", "内置_us", "内置（字典 sys_yes_no；0=否 1=是；种子岗位为内置，不允许删除）"),
            // entity.post.isbuiltin
            new CultureLineSeedItem("entity.post.isbuiltin", "ja-JP", "内置_jp", "内置（字典 sys_yes_no；0=否 1=是；种子岗位为内置，不允许删除）"),
            // entity.post.isbuiltin
            new CultureLineSeedItem("entity.post.isbuiltin", "zh-CN", "内置", "内置（字典 sys_yes_no；0=否 1=是；种子岗位为内置，不允许删除）"),
            // entity.post.isbuiltin
            new CultureLineSeedItem("entity.post.isbuiltin", "zh-HK", "内置_hk", "内置（字典 sys_yes_no；0=否 1=是；种子岗位为内置，不允许删除）"),

            // entity.post.description
            new CultureLineSeedItem("entity.post.description", "en-US", "岗位描述_us", "岗位描述"),
            // entity.post.description
            new CultureLineSeedItem("entity.post.description", "ja-JP", "岗位描述_jp", "岗位描述"),
            // entity.post.description
            new CultureLineSeedItem("entity.post.description", "zh-CN", "岗位描述", "岗位描述"),
            // entity.post.description
            new CultureLineSeedItem("entity.post.description", "zh-HK", "岗位描述_hk", "岗位描述"),

            // entity.post.sortorder
            new CultureLineSeedItem("entity.post.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.post.sortorder
            new CultureLineSeedItem("entity.post.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.post.sortorder
            new CultureLineSeedItem("entity.post.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.post.sortorder
            new CultureLineSeedItem("entity.post.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.post.status
            new CultureLineSeedItem("entity.post.status", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
            // entity.post.status
            new CultureLineSeedItem("entity.post.status", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
            // entity.post.status
            new CultureLineSeedItem("entity.post.status", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
            // entity.post.status
            new CultureLineSeedItem("entity.post.status", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),

            // entity.post.employeeposts
            new CultureLineSeedItem("entity.post.employeeposts", "en-US", "员工岗位关联_us", "员工岗位关联（RBAC，表 takt_human_resource_organization_employeepost）"),
            // entity.post.employeeposts
            new CultureLineSeedItem("entity.post.employeeposts", "ja-JP", "员工岗位关联_jp", "员工岗位关联（RBAC，表 takt_human_resource_organization_employeepost）"),
            // entity.post.employeeposts
            new CultureLineSeedItem("entity.post.employeeposts", "zh-CN", "员工岗位关联", "员工岗位关联（RBAC，表 takt_human_resource_organization_employeepost）"),
            // entity.post.employeeposts
            new CultureLineSeedItem("entity.post.employeeposts", "zh-HK", "员工岗位关联_hk", "员工岗位关联（RBAC，表 takt_human_resource_organization_employeepost）"),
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
        cultureLine.ResourceGroup = "Organization";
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
