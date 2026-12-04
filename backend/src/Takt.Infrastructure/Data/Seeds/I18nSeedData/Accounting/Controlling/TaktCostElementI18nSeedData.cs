// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Controlling
// 文件名称：TaktCostElementI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCostElement 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Controlling;

/// <summary>
/// TaktCostElement 实体国际化翻译种子（键前缀 entity.costelement.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCostElementI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCostElement 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 costelement 实体翻译...", tenantCode);

        foreach (var item in GetCostElementTranslations())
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

        TaktLogger.Information("TaktCostElement 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCostElement 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.costelement._self / entity.costelement.{{field}}；ResourceGroup=Controlling；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCostElementTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.costelement._self
            new CultureLineSeedItem("entity.costelement._self", "en-US", "Cost Element Information_us", "实体名称"),
            // entity.costelement._self
            new CultureLineSeedItem("entity.costelement._self", "ja-JP", "成本要素信息_jp", "实体名称"),
            // entity.costelement._self
            new CultureLineSeedItem("entity.costelement._self", "zh-CN", "成本要素信息", "实体名称"),
            // entity.costelement._self
            new CultureLineSeedItem("entity.costelement._self", "zh-HK", "成本要素信息_hk", "实体名称"),

            // entity.costelement.code
            new CultureLineSeedItem("entity.costelement.code", "en-US", "成本要素编码_us", "成本要素编码（20位，租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 成本要素编码规则生成并展示，非手输；单据类型菜单：成本要素）"),
            // entity.costelement.code
            new CultureLineSeedItem("entity.costelement.code", "ja-JP", "成本要素编码_jp", "成本要素编码（20位，租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 成本要素编码规则生成并展示，非手输；单据类型菜单：成本要素）"),
            // entity.costelement.code
            new CultureLineSeedItem("entity.costelement.code", "zh-CN", "成本要素编码", "成本要素编码（20位，租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 成本要素编码规则生成并展示，非手输；单据类型菜单：成本要素）"),
            // entity.costelement.code
            new CultureLineSeedItem("entity.costelement.code", "zh-HK", "成本要素编码_hk", "成本要素编码（20位，租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 成本要素编码规则生成并展示，非手输；单据类型菜单：成本要素）"),

            // entity.costelement.name
            new CultureLineSeedItem("entity.costelement.name", "en-US", "成本要素名称_us", "成本要素名称"),
            // entity.costelement.name
            new CultureLineSeedItem("entity.costelement.name", "ja-JP", "成本要素名称_jp", "成本要素名称"),
            // entity.costelement.name
            new CultureLineSeedItem("entity.costelement.name", "zh-CN", "成本要素名称", "成本要素名称"),
            // entity.costelement.name
            new CultureLineSeedItem("entity.costelement.name", "zh-HK", "成本要素名称_hk", "成本要素名称"),

            // entity.costelement.type
            new CultureLineSeedItem("entity.costelement.type", "en-US", "成本要素类型_us", "成本要素类型（字典 accounting_controlling_cost_element_type；0=初级，1=次级）"),
            // entity.costelement.type
            new CultureLineSeedItem("entity.costelement.type", "ja-JP", "成本要素类型_jp", "成本要素类型（字典 accounting_controlling_cost_element_type；0=初级，1=次级）"),
            // entity.costelement.type
            new CultureLineSeedItem("entity.costelement.type", "zh-CN", "成本要素类型", "成本要素类型（字典 accounting_controlling_cost_element_type；0=初级，1=次级）"),
            // entity.costelement.type
            new CultureLineSeedItem("entity.costelement.type", "zh-HK", "成本要素类型_hk", "成本要素类型（字典 accounting_controlling_cost_element_type；0=初级，1=次级）"),

            // entity.costelement.category
            new CultureLineSeedItem("entity.costelement.category", "en-US", "成本要素类别_us", "成本要素类别（字典 accounting_controlling_cost_element_category-KATYP，整型存 1/3/4/11…）"),
            // entity.costelement.category
            new CultureLineSeedItem("entity.costelement.category", "ja-JP", "成本要素类别_jp", "成本要素类别（字典 accounting_controlling_cost_element_category-KATYP，整型存 1/3/4/11…）"),
            // entity.costelement.category
            new CultureLineSeedItem("entity.costelement.category", "zh-CN", "成本要素类别", "成本要素类别（字典 accounting_controlling_cost_element_category-KATYP，整型存 1/3/4/11…）"),
            // entity.costelement.category
            new CultureLineSeedItem("entity.costelement.category", "zh-HK", "成本要素类别_hk", "成本要素类别（字典 accounting_controlling_cost_element_category-KATYP，整型存 1/3/4/11…）"),

            // entity.costelement.parentid
            new CultureLineSeedItem("entity.costelement.parentid", "en-US", "父级ID_us", "父级 ID"),
            // entity.costelement.parentid
            new CultureLineSeedItem("entity.costelement.parentid", "ja-JP", "父级ID_jp", "父级 ID"),
            // entity.costelement.parentid
            new CultureLineSeedItem("entity.costelement.parentid", "zh-CN", "父级ID", "父级 ID"),
            // entity.costelement.parentid
            new CultureLineSeedItem("entity.costelement.parentid", "zh-HK", "父级ID_hk", "父级 ID"),

            // entity.costelement.level
            new CultureLineSeedItem("entity.costelement.level", "en-US", "成本要素层级_us", "成本要素层级"),
            // entity.costelement.level
            new CultureLineSeedItem("entity.costelement.level", "ja-JP", "成本要素层级_jp", "成本要素层级"),
            // entity.costelement.level
            new CultureLineSeedItem("entity.costelement.level", "zh-CN", "成本要素层级", "成本要素层级"),
            // entity.costelement.level
            new CultureLineSeedItem("entity.costelement.level", "zh-HK", "成本要素层级_hk", "成本要素层级"),

            // entity.costelement.validfrom
            new CultureLineSeedItem("entity.costelement.validfrom", "en-US", "有效起始日_us", "有效起始日"),
            // entity.costelement.validfrom
            new CultureLineSeedItem("entity.costelement.validfrom", "ja-JP", "有效起始日_jp", "有效起始日"),
            // entity.costelement.validfrom
            new CultureLineSeedItem("entity.costelement.validfrom", "zh-CN", "有效起始日", "有效起始日"),
            // entity.costelement.validfrom
            new CultureLineSeedItem("entity.costelement.validfrom", "zh-HK", "有效起始日_hk", "有效起始日"),

            // entity.costelement.validto
            new CultureLineSeedItem("entity.costelement.validto", "en-US", "有效截止日_us", "有效截止日"),
            // entity.costelement.validto
            new CultureLineSeedItem("entity.costelement.validto", "ja-JP", "有效截止日_jp", "有效截止日"),
            // entity.costelement.validto
            new CultureLineSeedItem("entity.costelement.validto", "zh-CN", "有效截止日", "有效截止日"),
            // entity.costelement.validto
            new CultureLineSeedItem("entity.costelement.validto", "zh-HK", "有效截止日_hk", "有效截止日"),

            // entity.costelement.sortorder
            new CultureLineSeedItem("entity.costelement.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.costelement.sortorder
            new CultureLineSeedItem("entity.costelement.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.costelement.sortorder
            new CultureLineSeedItem("entity.costelement.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.costelement.sortorder
            new CultureLineSeedItem("entity.costelement.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.costelement.status
            new CultureLineSeedItem("entity.costelement.status", "en-US", "成本要素状态_us", "成本要素状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.costelement.status
            new CultureLineSeedItem("entity.costelement.status", "ja-JP", "成本要素状态_jp", "成本要素状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.costelement.status
            new CultureLineSeedItem("entity.costelement.status", "zh-CN", "成本要素状态", "成本要素状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.costelement.status
            new CultureLineSeedItem("entity.costelement.status", "zh-HK", "成本要素状态_hk", "成本要素状态（字典 sys_normal_disable；1=启用，0=禁用）"),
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
        cultureLine.ResourceGroup = "Controlling";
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
