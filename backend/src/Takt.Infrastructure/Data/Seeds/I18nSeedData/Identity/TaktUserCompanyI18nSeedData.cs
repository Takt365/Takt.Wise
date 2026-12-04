// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Identity
// 文件名称：TaktUserCompanyI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktUserCompany 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktUserCompany 实体国际化翻译种子（键前缀 entity.usercompany.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktUserCompanyI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktUserCompany 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 usercompany 实体翻译...", tenantCode);

        foreach (var item in GetUserCompanyTranslations())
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

        TaktLogger.Information("TaktUserCompany 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktUserCompany 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.usercompany._self / entity.usercompany.{{field}}；ResourceGroup=Identity；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetUserCompanyTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.usercompany._self
            new CultureLineSeedItem("entity.usercompany._self", "en-US", "User Company Information_us", "实体名称"),
            // entity.usercompany._self
            new CultureLineSeedItem("entity.usercompany._self", "ja-JP", "用户公司关联信息_jp", "实体名称"),
            // entity.usercompany._self
            new CultureLineSeedItem("entity.usercompany._self", "zh-CN", "用户公司关联信息", "实体名称"),
            // entity.usercompany._self
            new CultureLineSeedItem("entity.usercompany._self", "zh-HK", "用户公司关联信息_hk", "实体名称"),

            // entity.usercompany.userid
            new CultureLineSeedItem("entity.usercompany.userid", "en-US", "用户ID_us", "用户ID"),
            // entity.usercompany.userid
            new CultureLineSeedItem("entity.usercompany.userid", "ja-JP", "用户ID_jp", "用户ID"),
            // entity.usercompany.userid
            new CultureLineSeedItem("entity.usercompany.userid", "zh-CN", "用户ID", "用户ID"),
            // entity.usercompany.userid
            new CultureLineSeedItem("entity.usercompany.userid", "zh-HK", "用户ID_hk", "用户ID"),

            // entity.usercompany.isdefault
            new CultureLineSeedItem("entity.usercompany.isdefault", "en-US", "默认公司_us", "是否默认登录公司（字典 sys_yes_no；1=是 0=否） 同一用户在同一租户下仅应有一条为 1；登录时由 TaktAuthService 按 IsDefault=1 解析默认公司 演示种子 TaktUserCompanySeedData 为所有用户关联全部公司，默认登录公司为 <c>2300</c>"),
            // entity.usercompany.isdefault
            new CultureLineSeedItem("entity.usercompany.isdefault", "ja-JP", "默认公司_jp", "是否默认登录公司（字典 sys_yes_no；1=是 0=否） 同一用户在同一租户下仅应有一条为 1；登录时由 TaktAuthService 按 IsDefault=1 解析默认公司 演示种子 TaktUserCompanySeedData 为所有用户关联全部公司，默认登录公司为 <c>2300</c>"),
            // entity.usercompany.isdefault
            new CultureLineSeedItem("entity.usercompany.isdefault", "zh-CN", "默认公司", "是否默认登录公司（字典 sys_yes_no；1=是 0=否） 同一用户在同一租户下仅应有一条为 1；登录时由 TaktAuthService 按 IsDefault=1 解析默认公司 演示种子 TaktUserCompanySeedData 为所有用户关联全部公司，默认登录公司为 <c>2300</c>"),
            // entity.usercompany.isdefault
            new CultureLineSeedItem("entity.usercompany.isdefault", "zh-HK", "默认公司_hk", "是否默认登录公司（字典 sys_yes_no；1=是 0=否） 同一用户在同一租户下仅应有一条为 1；登录时由 TaktAuthService 按 IsDefault=1 解析默认公司 演示种子 TaktUserCompanySeedData 为所有用户关联全部公司，默认登录公司为 <c>2300</c>"),

            // entity.usercompany.user
            new CultureLineSeedItem("entity.usercompany.user", "en-US", "用户_us", "用户（多对一）"),
            // entity.usercompany.user
            new CultureLineSeedItem("entity.usercompany.user", "ja-JP", "用户_jp", "用户（多对一）"),
            // entity.usercompany.user
            new CultureLineSeedItem("entity.usercompany.user", "zh-CN", "用户", "用户（多对一）"),
            // entity.usercompany.user
            new CultureLineSeedItem("entity.usercompany.user", "zh-HK", "用户_hk", "用户（多对一）"),

            // entity.usercompany.company
            new CultureLineSeedItem("entity.usercompany.company", "en-US", "可访问公司_us", "可访问公司（多对一，按 CompanyCode 关联）"),
            // entity.usercompany.company
            new CultureLineSeedItem("entity.usercompany.company", "ja-JP", "可访问公司_jp", "可访问公司（多对一，按 CompanyCode 关联）"),
            // entity.usercompany.company
            new CultureLineSeedItem("entity.usercompany.company", "zh-CN", "可访问公司", "可访问公司（多对一，按 CompanyCode 关联）"),
            // entity.usercompany.company
            new CultureLineSeedItem("entity.usercompany.company", "zh-HK", "可访问公司_hk", "可访问公司（多对一，按 CompanyCode 关联）"),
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
