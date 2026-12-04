// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Identity
// 文件名称：TaktRoleI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktRole 实体字段国际化种子（已对齐前端 locales：src/locales/identity/role）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Identity;

/// <summary>
/// TaktRole 实体国际化翻译种子（键前缀 entity.role.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktRoleI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktRole 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 role 实体翻译...", tenantCode);

        foreach (var item in GetRoleTranslations())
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

        TaktLogger.Information("TaktRole 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktRole 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.role._self / entity.role.{{field}}；ResourceGroup=Identity；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetRoleTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.role._self
            new CultureLineSeedItem("entity.role._self", "en-US", "Role Information_us", "实体名称"),
            // entity.role._self
            new CultureLineSeedItem("entity.role._self", "ja-JP", "角色信息_jp", "实体名称"),
            // entity.role._self
            new CultureLineSeedItem("entity.role._self", "zh-CN", "角色信息", "实体名称"),
            // entity.role._self
            new CultureLineSeedItem("entity.role._self", "zh-HK", "角色信息_hk", "实体名称"),

            // entity.role.code
            new CultureLineSeedItem("entity.role.code", "en-US", "角色编码_us", "角色编码（唯一索引：租户内唯一，见 ix_role_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 角色编码规则生成并展示，非手输；单据类型菜单：角色管理）"),
            // entity.role.code
            new CultureLineSeedItem("entity.role.code", "ja-JP", "角色编码_jp", "角色编码（唯一索引：租户内唯一，见 ix_role_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 角色编码规则生成并展示，非手输；单据类型菜单：角色管理）"),
            // entity.role.code
            new CultureLineSeedItem("entity.role.code", "zh-CN", "角色编码", "角色编码（唯一索引：租户内唯一，见 ix_role_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 角色编码规则生成并展示，非手输；单据类型菜单：角色管理）"),
            // entity.role.code
            new CultureLineSeedItem("entity.role.code", "zh-HK", "角色编码_hk", "角色编码（唯一索引：租户内唯一，见 ix_role_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 角色编码规则生成并展示，非手输；单据类型菜单：角色管理）"),

            // entity.role.name
            new CultureLineSeedItem("entity.role.name", "en-US", "角色名称_us", "角色名称"),
            // entity.role.name
            new CultureLineSeedItem("entity.role.name", "ja-JP", "角色名称_jp", "角色名称"),
            // entity.role.name
            new CultureLineSeedItem("entity.role.name", "zh-CN", "角色名称", "角色名称"),
            // entity.role.name
            new CultureLineSeedItem("entity.role.name", "zh-HK", "角色名称_hk", "角色名称"),

            // entity.role.datascope
            new CultureLineSeedItem("entity.role.datascope", "en-US", "数据权限范围_us", "数据权限范围（字典 sys_data_scope：0=全部数据，1=本部门，2=本部门及以下，3=仅本人，4=自定义）"),
            // entity.role.datascope
            new CultureLineSeedItem("entity.role.datascope", "ja-JP", "数据权限范围_jp", "数据权限范围（字典 sys_data_scope：0=全部数据，1=本部门，2=本部门及以下，3=仅本人，4=自定义）"),
            // entity.role.datascope
            new CultureLineSeedItem("entity.role.datascope", "zh-CN", "数据权限范围", "数据权限范围（字典 sys_data_scope：0=全部数据，1=本部门，2=本部门及以下，3=仅本人，4=自定义）"),
            // entity.role.datascope
            new CultureLineSeedItem("entity.role.datascope", "zh-HK", "数据权限范围_hk", "数据权限范围（字典 sys_data_scope：0=全部数据，1=本部门，2=本部门及以下，3=仅本人，4=自定义）"),

            // entity.role.isbuiltin
            new CultureLineSeedItem("entity.role.isbuiltin", "en-US", "内置_us", "内置（字典 sys_yes_no；种子角色为内置，不允许删除）"),
            // entity.role.isbuiltin
            new CultureLineSeedItem("entity.role.isbuiltin", "ja-JP", "内置_jp", "内置（字典 sys_yes_no；种子角色为内置，不允许删除）"),
            // entity.role.isbuiltin
            new CultureLineSeedItem("entity.role.isbuiltin", "zh-CN", "内置", "内置（字典 sys_yes_no；种子角色为内置，不允许删除）"),
            // entity.role.isbuiltin
            new CultureLineSeedItem("entity.role.isbuiltin", "zh-HK", "内置_hk", "内置（字典 sys_yes_no；种子角色为内置，不允许删除）"),

            // entity.role.description
            new CultureLineSeedItem("entity.role.description", "en-US", "角色描述_us", "角色描述"),
            // entity.role.description
            new CultureLineSeedItem("entity.role.description", "ja-JP", "角色描述_jp", "角色描述"),
            // entity.role.description
            new CultureLineSeedItem("entity.role.description", "zh-CN", "角色描述", "角色描述"),
            // entity.role.description
            new CultureLineSeedItem("entity.role.description", "zh-HK", "角色描述_hk", "角色描述"),

            // entity.role.sortorder
            new CultureLineSeedItem("entity.role.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.role.sortorder
            new CultureLineSeedItem("entity.role.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.role.sortorder
            new CultureLineSeedItem("entity.role.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.role.sortorder
            new CultureLineSeedItem("entity.role.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.role.status
            new CultureLineSeedItem("entity.role.status", "en-US", "状态_us", "状态（字典 sys_normal_disable）"),
            // entity.role.status
            new CultureLineSeedItem("entity.role.status", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable）"),
            // entity.role.status
            new CultureLineSeedItem("entity.role.status", "zh-CN", "状态", "状态（字典 sys_normal_disable）"),
            // entity.role.status
            new CultureLineSeedItem("entity.role.status", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable）"),

            // entity.role.menus
            new CultureLineSeedItem("entity.role.menus", "en-US", "角色菜单权限关联_us", "角色菜单权限关联（RBAC，表 takt_identity_role_menu）"),
            // entity.role.menus
            new CultureLineSeedItem("entity.role.menus", "ja-JP", "角色菜单权限关联_jp", "角色菜单权限关联（RBAC，表 takt_identity_role_menu）"),
            // entity.role.menus
            new CultureLineSeedItem("entity.role.menus", "zh-CN", "角色菜单权限关联", "角色菜单权限关联（RBAC，表 takt_identity_role_menu）"),
            // entity.role.menus
            new CultureLineSeedItem("entity.role.menus", "zh-HK", "角色菜单权限关联_hk", "角色菜单权限关联（RBAC，表 takt_identity_role_menu）"),

            // entity.role.companies
            new CultureLineSeedItem("entity.role.companies", "en-US", "角色可访问公司关联_us", "角色可访问公司关联（RBAC，表 takt_identity_role_company）"),
            // entity.role.companies
            new CultureLineSeedItem("entity.role.companies", "ja-JP", "角色可访问公司关联_jp", "角色可访问公司关联（RBAC，表 takt_identity_role_company）"),
            // entity.role.companies
            new CultureLineSeedItem("entity.role.companies", "zh-CN", "角色可访问公司关联", "角色可访问公司关联（RBAC，表 takt_identity_role_company）"),
            // entity.role.companies
            new CultureLineSeedItem("entity.role.companies", "zh-HK", "角色可访问公司关联_hk", "角色可访问公司关联（RBAC，表 takt_identity_role_company）"),

            // entity.role.depts
            new CultureLineSeedItem("entity.role.depts", "en-US", "自定义数据权限关联部门_us", "自定义数据权限关联部门（RBAC，表 takt_human_resource_organization_roledept）"),
            // entity.role.depts
            new CultureLineSeedItem("entity.role.depts", "ja-JP", "自定义数据权限关联部门_jp", "自定义数据权限关联部门（RBAC，表 takt_human_resource_organization_roledept）"),
            // entity.role.depts
            new CultureLineSeedItem("entity.role.depts", "zh-CN", "自定义数据权限关联部门", "自定义数据权限关联部门（RBAC，表 takt_human_resource_organization_roledept）"),
            // entity.role.depts
            new CultureLineSeedItem("entity.role.depts", "zh-HK", "自定义数据权限关联部门_hk", "自定义数据权限关联部门（RBAC，表 takt_human_resource_organization_roledept）"),

            // entity.role.userroles
            new CultureLineSeedItem("entity.role.userroles", "en-US", "拥有该角色的用户关联_us", "拥有该角色的用户关联（RBAC，表 takt_identity_user_role）"),
            // entity.role.userroles
            new CultureLineSeedItem("entity.role.userroles", "ja-JP", "拥有该角色的用户关联_jp", "拥有该角色的用户关联（RBAC，表 takt_identity_user_role）"),
            // entity.role.userroles
            new CultureLineSeedItem("entity.role.userroles", "zh-CN", "拥有该角色的用户关联", "拥有该角色的用户关联（RBAC，表 takt_identity_user_role）"),
            // entity.role.userroles
            new CultureLineSeedItem("entity.role.userroles", "zh-HK", "拥有该角色的用户关联_hk", "拥有该角色的用户关联（RBAC，表 takt_identity_user_role）"),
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
        cultureLine.ResourceGroup = "Identity";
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
