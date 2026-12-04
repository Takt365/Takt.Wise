// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Identity
// 文件名称：TaktRoleMenuI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktRoleMenu 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktRoleMenu 实体国际化翻译种子（键前缀 entity.rolemenu.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktRoleMenuI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktRoleMenu 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 rolemenu 实体翻译...", tenantCode);

        foreach (var item in GetRoleMenuTranslations())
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

        TaktLogger.Information("TaktRoleMenu 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktRoleMenu 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.rolemenu._self / entity.rolemenu.{{field}}；ResourceGroup=Identity；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetRoleMenuTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.rolemenu._self
            new CultureLineSeedItem("entity.rolemenu._self", "en-US", "Role Menu Information_us", "实体名称"),
            // entity.rolemenu._self
            new CultureLineSeedItem("entity.rolemenu._self", "ja-JP", "角色-菜单关联信息_jp", "实体名称"),
            // entity.rolemenu._self
            new CultureLineSeedItem("entity.rolemenu._self", "zh-CN", "角色-菜单关联信息", "实体名称"),
            // entity.rolemenu._self
            new CultureLineSeedItem("entity.rolemenu._self", "zh-HK", "角色-菜单关联信息_hk", "实体名称"),

            // entity.rolemenu.roleid
            new CultureLineSeedItem("entity.rolemenu.roleid", "en-US", "角色ID_us", "角色ID"),
            // entity.rolemenu.roleid
            new CultureLineSeedItem("entity.rolemenu.roleid", "ja-JP", "角色ID_jp", "角色ID"),
            // entity.rolemenu.roleid
            new CultureLineSeedItem("entity.rolemenu.roleid", "zh-CN", "角色ID", "角色ID"),
            // entity.rolemenu.roleid
            new CultureLineSeedItem("entity.rolemenu.roleid", "zh-HK", "角色ID_hk", "角色ID"),

            // entity.rolemenu.menuid
            new CultureLineSeedItem("entity.rolemenu.menuid", "en-US", "菜单ID_us", "菜单ID"),
            // entity.rolemenu.menuid
            new CultureLineSeedItem("entity.rolemenu.menuid", "ja-JP", "菜单ID_jp", "菜单ID"),
            // entity.rolemenu.menuid
            new CultureLineSeedItem("entity.rolemenu.menuid", "zh-CN", "菜单ID", "菜单ID"),
            // entity.rolemenu.menuid
            new CultureLineSeedItem("entity.rolemenu.menuid", "zh-HK", "菜单ID_hk", "菜单ID"),

            // entity.rolemenu.role
            new CultureLineSeedItem("entity.rolemenu.role", "en-US", "角色_us", "角色（多对一）"),
            // entity.rolemenu.role
            new CultureLineSeedItem("entity.rolemenu.role", "ja-JP", "角色_jp", "角色（多对一）"),
            // entity.rolemenu.role
            new CultureLineSeedItem("entity.rolemenu.role", "zh-CN", "角色", "角色（多对一）"),
            // entity.rolemenu.role
            new CultureLineSeedItem("entity.rolemenu.role", "zh-HK", "角色_hk", "角色（多对一）"),

            // entity.rolemenu.menu
            new CultureLineSeedItem("entity.rolemenu.menu", "en-US", "菜单_us", "菜单（多对一）"),
            // entity.rolemenu.menu
            new CultureLineSeedItem("entity.rolemenu.menu", "ja-JP", "菜单_jp", "菜单（多对一）"),
            // entity.rolemenu.menu
            new CultureLineSeedItem("entity.rolemenu.menu", "zh-CN", "菜单", "菜单（多对一）"),
            // entity.rolemenu.menu
            new CultureLineSeedItem("entity.rolemenu.menu", "zh-HK", "菜单_hk", "菜单（多对一）"),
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
