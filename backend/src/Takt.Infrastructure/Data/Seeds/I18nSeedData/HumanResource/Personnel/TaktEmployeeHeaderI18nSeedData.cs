// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel
// 文件名称：TaktEmployeeHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEmployeeHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel;

/// <summary>
/// TaktEmployeeHeader 实体国际化翻译种子（键前缀 entity.employeeheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEmployeeHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEmployeeHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 employeeheader 实体翻译...", tenantCode);

        foreach (var item in GetEmployeeHeaderTranslations())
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

        TaktLogger.Information("TaktEmployeeHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEmployeeHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.employeeheader._self / entity.employeeheader.{{field}}；ResourceGroup=Personnel；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEmployeeHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.employeeheader._self
            new CultureLineSeedItem("entity.employeeheader._self", "en-US", "Employee Header Information_us", "实体名称"),
            // entity.employeeheader._self
            new CultureLineSeedItem("entity.employeeheader._self", "ja-JP", "员工信息_jp", "实体名称"),
            // entity.employeeheader._self
            new CultureLineSeedItem("entity.employeeheader._self", "zh-CN", "员工信息", "实体名称"),
            // entity.employeeheader._self
            new CultureLineSeedItem("entity.employeeheader._self", "zh-HK", "员工信息_hk", "实体名称"),

            // entity.employeeheader.employeecode
            new CultureLineSeedItem("entity.employeeheader.employeecode", "en-US", "员工编码_us", "员工编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 员工编码规则生成并展示，非手输；单据类型菜单：员工档案）"),
            // entity.employeeheader.employeecode
            new CultureLineSeedItem("entity.employeeheader.employeecode", "ja-JP", "员工编码_jp", "员工编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 员工编码规则生成并展示，非手输；单据类型菜单：员工档案）"),
            // entity.employeeheader.employeecode
            new CultureLineSeedItem("entity.employeeheader.employeecode", "zh-CN", "员工编码", "员工编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 员工编码规则生成并展示，非手输；单据类型菜单：员工档案）"),
            // entity.employeeheader.employeecode
            new CultureLineSeedItem("entity.employeeheader.employeecode", "zh-HK", "员工编码_hk", "员工编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 员工编码规则生成并展示，非手输；单据类型菜单：员工档案）"),

            // entity.employeeheader.employeename
            new CultureLineSeedItem("entity.employeeheader.employeename", "en-US", "姓名_us", "姓名（2–80 位）"),
            // entity.employeeheader.employeename
            new CultureLineSeedItem("entity.employeeheader.employeename", "ja-JP", "姓名_jp", "姓名（2–80 位）"),
            // entity.employeeheader.employeename
            new CultureLineSeedItem("entity.employeeheader.employeename", "zh-CN", "姓名", "姓名（2–80 位）"),
            // entity.employeeheader.employeename
            new CultureLineSeedItem("entity.employeeheader.employeename", "zh-HK", "姓名_hk", "姓名（2–80 位）"),

            // entity.employeeheader.gender
            new CultureLineSeedItem("entity.employeeheader.gender", "en-US", "性别_us", "性别（字典 sys_user_gender；0=未知 1=男 2=女）"),
            // entity.employeeheader.gender
            new CultureLineSeedItem("entity.employeeheader.gender", "ja-JP", "性别_jp", "性别（字典 sys_user_gender；0=未知 1=男 2=女）"),
            // entity.employeeheader.gender
            new CultureLineSeedItem("entity.employeeheader.gender", "zh-CN", "性别", "性别（字典 sys_user_gender；0=未知 1=男 2=女）"),
            // entity.employeeheader.gender
            new CultureLineSeedItem("entity.employeeheader.gender", "zh-HK", "性别_hk", "性别（字典 sys_user_gender；0=未知 1=男 2=女）"),

            // entity.employeeheader.birthdate
            new CultureLineSeedItem("entity.employeeheader.birthdate", "en-US", "出生日期_us", "出生日期（人事档案必填）"),
            // entity.employeeheader.birthdate
            new CultureLineSeedItem("entity.employeeheader.birthdate", "ja-JP", "出生日期_jp", "出生日期（人事档案必填）"),
            // entity.employeeheader.birthdate
            new CultureLineSeedItem("entity.employeeheader.birthdate", "zh-CN", "出生日期", "出生日期（人事档案必填）"),
            // entity.employeeheader.birthdate
            new CultureLineSeedItem("entity.employeeheader.birthdate", "zh-HK", "出生日期_hk", "出生日期（人事档案必填）"),

            // entity.employeeheader.idcardcode
            new CultureLineSeedItem("entity.employeeheader.idcardcode", "en-US", "身份证号_us", "身份证号（人事档案必填）"),
            // entity.employeeheader.idcardcode
            new CultureLineSeedItem("entity.employeeheader.idcardcode", "ja-JP", "身份证号_jp", "身份证号（人事档案必填）"),
            // entity.employeeheader.idcardcode
            new CultureLineSeedItem("entity.employeeheader.idcardcode", "zh-CN", "身份证号", "身份证号（人事档案必填）"),
            // entity.employeeheader.idcardcode
            new CultureLineSeedItem("entity.employeeheader.idcardcode", "zh-HK", "身份证号_hk", "身份证号（人事档案必填）"),

            // entity.employeeheader.mobile
            new CultureLineSeedItem("entity.employeeheader.mobile", "en-US", "手机号码_us", "手机号码（人事档案必填）"),
            // entity.employeeheader.mobile
            new CultureLineSeedItem("entity.employeeheader.mobile", "ja-JP", "手机号码_jp", "手机号码（人事档案必填）"),
            // entity.employeeheader.mobile
            new CultureLineSeedItem("entity.employeeheader.mobile", "zh-CN", "手机号码", "手机号码（人事档案必填）"),
            // entity.employeeheader.mobile
            new CultureLineSeedItem("entity.employeeheader.mobile", "zh-HK", "手机号码_hk", "手机号码（人事档案必填）"),

            // entity.employeeheader.email
            new CultureLineSeedItem("entity.employeeheader.email", "en-US", "电子邮箱_us", "电子邮箱"),
            // entity.employeeheader.email
            new CultureLineSeedItem("entity.employeeheader.email", "ja-JP", "电子邮箱_jp", "电子邮箱"),
            // entity.employeeheader.email
            new CultureLineSeedItem("entity.employeeheader.email", "zh-CN", "电子邮箱", "电子邮箱"),
            // entity.employeeheader.email
            new CultureLineSeedItem("entity.employeeheader.email", "zh-HK", "电子邮箱_hk", "电子邮箱"),

            // entity.employeeheader.nativeplace
            new CultureLineSeedItem("entity.employeeheader.nativeplace", "en-US", "籍贯_us", "籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）"),
            // entity.employeeheader.nativeplace
            new CultureLineSeedItem("entity.employeeheader.nativeplace", "ja-JP", "籍贯_jp", "籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）"),
            // entity.employeeheader.nativeplace
            new CultureLineSeedItem("entity.employeeheader.nativeplace", "zh-CN", "籍贯", "籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）"),
            // entity.employeeheader.nativeplace
            new CultureLineSeedItem("entity.employeeheader.nativeplace", "zh-HK", "籍贯_hk", "籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）"),

            // entity.employeeheader.ethnicity
            new CultureLineSeedItem("entity.employeeheader.ethnicity", "en-US", "民族_us", "民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）"),
            // entity.employeeheader.ethnicity
            new CultureLineSeedItem("entity.employeeheader.ethnicity", "ja-JP", "民族_jp", "民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）"),
            // entity.employeeheader.ethnicity
            new CultureLineSeedItem("entity.employeeheader.ethnicity", "zh-CN", "民族", "民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）"),
            // entity.employeeheader.ethnicity
            new CultureLineSeedItem("entity.employeeheader.ethnicity", "zh-HK", "民族_hk", "民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）"),

            // entity.employeeheader.politicalaffiliation
            new CultureLineSeedItem("entity.employeeheader.politicalaffiliation", "en-US", "政治面貌_us", "政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）"),
            // entity.employeeheader.politicalaffiliation
            new CultureLineSeedItem("entity.employeeheader.politicalaffiliation", "ja-JP", "政治面貌_jp", "政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）"),
            // entity.employeeheader.politicalaffiliation
            new CultureLineSeedItem("entity.employeeheader.politicalaffiliation", "zh-CN", "政治面貌", "政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）"),
            // entity.employeeheader.politicalaffiliation
            new CultureLineSeedItem("entity.employeeheader.politicalaffiliation", "zh-HK", "政治面貌_hk", "政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）"),

            // entity.employeeheader.maritalstatus
            new CultureLineSeedItem("entity.employeeheader.maritalstatus", "en-US", "婚姻状况_us", "婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）"),
            // entity.employeeheader.maritalstatus
            new CultureLineSeedItem("entity.employeeheader.maritalstatus", "ja-JP", "婚姻状况_jp", "婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）"),
            // entity.employeeheader.maritalstatus
            new CultureLineSeedItem("entity.employeeheader.maritalstatus", "zh-CN", "婚姻状况", "婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）"),
            // entity.employeeheader.maritalstatus
            new CultureLineSeedItem("entity.employeeheader.maritalstatus", "zh-HK", "婚姻状况_hk", "婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）"),

            // entity.employeeheader.employeestatus
            new CultureLineSeedItem("entity.employeeheader.employeestatus", "en-US", "员工状态_us", "员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）"),
            // entity.employeeheader.employeestatus
            new CultureLineSeedItem("entity.employeeheader.employeestatus", "ja-JP", "员工状态_jp", "员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）"),
            // entity.employeeheader.employeestatus
            new CultureLineSeedItem("entity.employeeheader.employeestatus", "zh-CN", "员工状态", "员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）"),
            // entity.employeeheader.employeestatus
            new CultureLineSeedItem("entity.employeeheader.employeestatus", "zh-HK", "员工状态_hk", "员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）"),

            // entity.employeeheader.isbuiltin
            new CultureLineSeedItem("entity.employeeheader.isbuiltin", "en-US", "内置_us", "内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）"),
            // entity.employeeheader.isbuiltin
            new CultureLineSeedItem("entity.employeeheader.isbuiltin", "ja-JP", "内置_jp", "内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）"),
            // entity.employeeheader.isbuiltin
            new CultureLineSeedItem("entity.employeeheader.isbuiltin", "zh-CN", "内置", "内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）"),
            // entity.employeeheader.isbuiltin
            new CultureLineSeedItem("entity.employeeheader.isbuiltin", "zh-HK", "内置_hk", "内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）"),

            // entity.employeeheader.avatar
            new CultureLineSeedItem("entity.employeeheader.avatar", "en-US", "头像URL_us", "头像URL（展示用；档案附件明细见 EmployeeAttachments）"),
            // entity.employeeheader.avatar
            new CultureLineSeedItem("entity.employeeheader.avatar", "ja-JP", "头像URL_jp", "头像URL（展示用；档案附件明细见 EmployeeAttachments）"),
            // entity.employeeheader.avatar
            new CultureLineSeedItem("entity.employeeheader.avatar", "zh-CN", "头像URL", "头像URL（展示用；档案附件明细见 EmployeeAttachments）"),
            // entity.employeeheader.avatar
            new CultureLineSeedItem("entity.employeeheader.avatar", "zh-HK", "头像URL_hk", "头像URL（展示用；档案附件明细见 EmployeeAttachments）"),

            // entity.employeeheader.employeedepts
            new CultureLineSeedItem("entity.employeeheader.employeedepts", "en-US", "员工部门关联_us", "员工部门关联（RBAC，表 takt_human_resource_organization_employeedept）"),
            // entity.employeeheader.employeedepts
            new CultureLineSeedItem("entity.employeeheader.employeedepts", "ja-JP", "员工部门关联_jp", "员工部门关联（RBAC，表 takt_human_resource_organization_employeedept）"),
            // entity.employeeheader.employeedepts
            new CultureLineSeedItem("entity.employeeheader.employeedepts", "zh-CN", "员工部门关联", "员工部门关联（RBAC，表 takt_human_resource_organization_employeedept）"),
            // entity.employeeheader.employeedepts
            new CultureLineSeedItem("entity.employeeheader.employeedepts", "zh-HK", "员工部门关联_hk", "员工部门关联（RBAC，表 takt_human_resource_organization_employeedept）"),

            // entity.employeeheader.employeeposts
            new CultureLineSeedItem("entity.employeeheader.employeeposts", "en-US", "员工岗位关联_us", "员工岗位关联（RBAC，表 takt_human_resource_organization_employeepost）"),
            // entity.employeeheader.employeeposts
            new CultureLineSeedItem("entity.employeeheader.employeeposts", "ja-JP", "员工岗位关联_jp", "员工岗位关联（RBAC，表 takt_human_resource_organization_employeepost）"),
            // entity.employeeheader.employeeposts
            new CultureLineSeedItem("entity.employeeheader.employeeposts", "zh-CN", "员工岗位关联", "员工岗位关联（RBAC，表 takt_human_resource_organization_employeepost）"),
            // entity.employeeheader.employeeposts
            new CultureLineSeedItem("entity.employeeheader.employeeposts", "zh-HK", "员工岗位关联_hk", "员工岗位关联（RBAC，表 takt_human_resource_organization_employeepost）"),

            // entity.employeeheader.employeeaddresses
            new CultureLineSeedItem("entity.employeeheader.employeeaddresses", "en-US", "员工地址_us", "员工地址（家庭/工作/常住）"),
            // entity.employeeheader.employeeaddresses
            new CultureLineSeedItem("entity.employeeheader.employeeaddresses", "ja-JP", "员工地址_jp", "员工地址（家庭/工作/常住）"),
            // entity.employeeheader.employeeaddresses
            new CultureLineSeedItem("entity.employeeheader.employeeaddresses", "zh-CN", "员工地址", "员工地址（家庭/工作/常住）"),
            // entity.employeeheader.employeeaddresses
            new CultureLineSeedItem("entity.employeeheader.employeeaddresses", "zh-HK", "员工地址_hk", "员工地址（家庭/工作/常住）"),

            // entity.employeeheader.employeeeducations
            new CultureLineSeedItem("entity.employeeheader.employeeeducations", "en-US", "教育经历_us", "教育经历（含最高学历 IsHighest）"),
            // entity.employeeheader.employeeeducations
            new CultureLineSeedItem("entity.employeeheader.employeeeducations", "ja-JP", "教育经历_jp", "教育经历（含最高学历 IsHighest）"),
            // entity.employeeheader.employeeeducations
            new CultureLineSeedItem("entity.employeeheader.employeeeducations", "zh-CN", "教育经历", "教育经历（含最高学历 IsHighest）"),
            // entity.employeeheader.employeeeducations
            new CultureLineSeedItem("entity.employeeheader.employeeeducations", "zh-HK", "教育经历_hk", "教育经历（含最高学历 IsHighest）"),

            // entity.employeeheader.employeefamilies
            new CultureLineSeedItem("entity.employeeheader.employeefamilies", "en-US", "家庭成员_us", "家庭成员（含紧急联系人 IsEmergencyContact）"),
            // entity.employeeheader.employeefamilies
            new CultureLineSeedItem("entity.employeeheader.employeefamilies", "ja-JP", "家庭成员_jp", "家庭成员（含紧急联系人 IsEmergencyContact）"),
            // entity.employeeheader.employeefamilies
            new CultureLineSeedItem("entity.employeeheader.employeefamilies", "zh-CN", "家庭成员", "家庭成员（含紧急联系人 IsEmergencyContact）"),
            // entity.employeeheader.employeefamilies
            new CultureLineSeedItem("entity.employeeheader.employeefamilies", "zh-HK", "家庭成员_hk", "家庭成员（含紧急联系人 IsEmergencyContact）"),

            // entity.employeeheader.employeeexperiences
            new CultureLineSeedItem("entity.employeeheader.employeeexperiences", "en-US", "外部工作经历_us", "外部工作经历"),
            // entity.employeeheader.employeeexperiences
            new CultureLineSeedItem("entity.employeeheader.employeeexperiences", "ja-JP", "外部工作经历_jp", "外部工作经历"),
            // entity.employeeheader.employeeexperiences
            new CultureLineSeedItem("entity.employeeheader.employeeexperiences", "zh-CN", "外部工作经历", "外部工作经历"),
            // entity.employeeheader.employeeexperiences
            new CultureLineSeedItem("entity.employeeheader.employeeexperiences", "zh-HK", "外部工作经历_hk", "外部工作经历"),

            // entity.employeeheader.employeeskills
            new CultureLineSeedItem("entity.employeeheader.employeeskills", "en-US", "技能与证书_us", "技能与证书"),
            // entity.employeeheader.employeeskills
            new CultureLineSeedItem("entity.employeeheader.employeeskills", "ja-JP", "技能与证书_jp", "技能与证书"),
            // entity.employeeheader.employeeskills
            new CultureLineSeedItem("entity.employeeheader.employeeskills", "zh-CN", "技能与证书", "技能与证书"),
            // entity.employeeheader.employeeskills
            new CultureLineSeedItem("entity.employeeheader.employeeskills", "zh-HK", "技能与证书_hk", "技能与证书"),

            // entity.employeeheader.employeecontracts
            new CultureLineSeedItem("entity.employeeheader.employeecontracts", "en-US", "劳动合同_us", "劳动合同"),
            // entity.employeeheader.employeecontracts
            new CultureLineSeedItem("entity.employeeheader.employeecontracts", "ja-JP", "劳动合同_jp", "劳动合同"),
            // entity.employeeheader.employeecontracts
            new CultureLineSeedItem("entity.employeeheader.employeecontracts", "zh-CN", "劳动合同", "劳动合同"),
            // entity.employeeheader.employeecontracts
            new CultureLineSeedItem("entity.employeeheader.employeecontracts", "zh-HK", "劳动合同_hk", "劳动合同"),

            // entity.employeeheader.employeejoineds
            new CultureLineSeedItem("entity.employeeheader.employeejoineds", "en-US", "入职上岗办理_us", "入职上岗办理（实际上岗日/试用/转正/部门岗位）"),
            // entity.employeeheader.employeejoineds
            new CultureLineSeedItem("entity.employeeheader.employeejoineds", "ja-JP", "入职上岗办理_jp", "入职上岗办理（实际上岗日/试用/转正/部门岗位）"),
            // entity.employeeheader.employeejoineds
            new CultureLineSeedItem("entity.employeeheader.employeejoineds", "zh-CN", "入职上岗办理", "入职上岗办理（实际上岗日/试用/转正/部门岗位）"),
            // entity.employeeheader.employeejoineds
            new CultureLineSeedItem("entity.employeeheader.employeejoineds", "zh-HK", "入职上岗办理_hk", "入职上岗办理（实际上岗日/试用/转正/部门岗位）"),

            // entity.employeeheader.employeeonboardings
            new CultureLineSeedItem("entity.employeeheader.employeeonboardings", "en-US", "入职待办_us", "入职待办"),
            // entity.employeeheader.employeeonboardings
            new CultureLineSeedItem("entity.employeeheader.employeeonboardings", "ja-JP", "入职待办_jp", "入职待办"),
            // entity.employeeheader.employeeonboardings
            new CultureLineSeedItem("entity.employeeheader.employeeonboardings", "zh-CN", "入职待办", "入职待办"),
            // entity.employeeheader.employeeonboardings
            new CultureLineSeedItem("entity.employeeheader.employeeonboardings", "zh-HK", "入职待办_hk", "入职待办"),

            // entity.employeeheader.employeereassignments
            new CultureLineSeedItem("entity.employeeheader.employeereassignments", "en-US", "调动记录_us", "调动记录"),
            // entity.employeeheader.employeereassignments
            new CultureLineSeedItem("entity.employeeheader.employeereassignments", "ja-JP", "调动记录_jp", "调动记录"),
            // entity.employeeheader.employeereassignments
            new CultureLineSeedItem("entity.employeeheader.employeereassignments", "zh-CN", "调动记录", "调动记录"),
            // entity.employeeheader.employeereassignments
            new CultureLineSeedItem("entity.employeeheader.employeereassignments", "zh-HK", "调动记录_hk", "调动记录"),

            // entity.employeeheader.employeeresignations
            new CultureLineSeedItem("entity.employeeheader.employeeresignations", "en-US", "离职办理_us", "离职办理"),
            // entity.employeeheader.employeeresignations
            new CultureLineSeedItem("entity.employeeheader.employeeresignations", "ja-JP", "离职办理_jp", "离职办理"),
            // entity.employeeheader.employeeresignations
            new CultureLineSeedItem("entity.employeeheader.employeeresignations", "zh-CN", "离职办理", "离职办理"),
            // entity.employeeheader.employeeresignations
            new CultureLineSeedItem("entity.employeeheader.employeeresignations", "zh-HK", "离职办理_hk", "离职办理"),

            // entity.employeeheader.employeeattachments
            new CultureLineSeedItem("entity.employeeheader.employeeattachments", "en-US", "档案附件_us", "档案附件"),
            // entity.employeeheader.employeeattachments
            new CultureLineSeedItem("entity.employeeheader.employeeattachments", "ja-JP", "档案附件_jp", "档案附件"),
            // entity.employeeheader.employeeattachments
            new CultureLineSeedItem("entity.employeeheader.employeeattachments", "zh-CN", "档案附件", "档案附件"),
            // entity.employeeheader.employeeattachments
            new CultureLineSeedItem("entity.employeeheader.employeeattachments", "zh-HK", "档案附件_hk", "档案附件"),

            // entity.employeeheader.employeedelegations
            new CultureLineSeedItem("entity.employeeheader.employeedelegations", "en-US", "员工代理_us", "员工代理（被代理人视角；外键 OriginalEmployeeHeaderId）"),
            // entity.employeeheader.employeedelegations
            new CultureLineSeedItem("entity.employeeheader.employeedelegations", "ja-JP", "员工代理_jp", "员工代理（被代理人视角；外键 OriginalEmployeeHeaderId）"),
            // entity.employeeheader.employeedelegations
            new CultureLineSeedItem("entity.employeeheader.employeedelegations", "zh-CN", "员工代理", "员工代理（被代理人视角；外键 OriginalEmployeeHeaderId）"),
            // entity.employeeheader.employeedelegations
            new CultureLineSeedItem("entity.employeeheader.employeedelegations", "zh-HK", "员工代理_hk", "员工代理（被代理人视角；外键 OriginalEmployeeHeaderId）"),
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
        cultureLine.ResourceGroup = "Personnel";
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
