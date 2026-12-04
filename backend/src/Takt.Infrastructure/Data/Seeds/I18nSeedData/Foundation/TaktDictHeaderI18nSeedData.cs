// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation
// 文件名称：TaktDictHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktDictHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation;

/// <summary>
/// TaktDictHeader 实体国际化翻译种子（键前缀 entity.dictheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktDictHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktDictHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 dictheader 实体翻译...", tenantCode);

        foreach (var item in GetDictHeaderTranslations())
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

        TaktLogger.Information("TaktDictHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktDictHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.dictheader._self / entity.dictheader.{{field}}；ResourceGroup=Foundation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetDictHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.dictheader._self
            new CultureLineSeedItem("entity.dictheader._self", "en-US", "Dict Header Information_us", "实体名称"),
            // entity.dictheader._self
            new CultureLineSeedItem("entity.dictheader._self", "ja-JP", "字典类型信息_jp", "实体名称"),
            // entity.dictheader._self
            new CultureLineSeedItem("entity.dictheader._self", "zh-CN", "字典类型信息", "实体名称"),
            // entity.dictheader._self
            new CultureLineSeedItem("entity.dictheader._self", "zh-HK", "字典类型信息_hk", "实体名称"),

            // entity.dictheader.code
            new CultureLineSeedItem("entity.dictheader.code", "en-US", "字典类型编码_us", "字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，varchar Length=140；如 accounting_controlling_cost_center_type）"),
            // entity.dictheader.code
            new CultureLineSeedItem("entity.dictheader.code", "ja-JP", "字典类型编码_jp", "字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，varchar Length=140；如 accounting_controlling_cost_center_type）"),
            // entity.dictheader.code
            new CultureLineSeedItem("entity.dictheader.code", "zh-CN", "字典类型编码", "字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，varchar Length=140；如 accounting_controlling_cost_center_type）"),
            // entity.dictheader.code
            new CultureLineSeedItem("entity.dictheader.code", "zh-HK", "字典类型编码_hk", "字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，varchar Length=140；如 accounting_controlling_cost_center_type）"),

            // entity.dictheader.name
            new CultureLineSeedItem("entity.dictheader.name", "en-US", "字典类型名称_us", "字典类型名称（如：订单状态、用户类型）"),
            // entity.dictheader.name
            new CultureLineSeedItem("entity.dictheader.name", "ja-JP", "字典类型名称_jp", "字典类型名称（如：订单状态、用户类型）"),
            // entity.dictheader.name
            new CultureLineSeedItem("entity.dictheader.name", "zh-CN", "字典类型名称", "字典类型名称（如：订单状态、用户类型）"),
            // entity.dictheader.name
            new CultureLineSeedItem("entity.dictheader.name", "zh-HK", "字典类型名称_hk", "字典类型名称（如：订单状态、用户类型）"),

            // entity.dictheader.datasource
            new CultureLineSeedItem("entity.dictheader.datasource", "en-US", "数据源_us", "数据源（字典 sys_data_source；0=系统表 1=SQL查询）"),
            // entity.dictheader.datasource
            new CultureLineSeedItem("entity.dictheader.datasource", "ja-JP", "数据源_jp", "数据源（字典 sys_data_source；0=系统表 1=SQL查询）"),
            // entity.dictheader.datasource
            new CultureLineSeedItem("entity.dictheader.datasource", "zh-CN", "数据源", "数据源（字典 sys_data_source；0=系统表 1=SQL查询）"),
            // entity.dictheader.datasource
            new CultureLineSeedItem("entity.dictheader.datasource", "zh-HK", "数据源_hk", "数据源（字典 sys_data_source；0=系统表 1=SQL查询）"),

            // entity.dictheader.dictscript
            new CultureLineSeedItem("entity.dictheader.dictscript", "en-US", "SQL脚本_us", "SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder"),
            // entity.dictheader.dictscript
            new CultureLineSeedItem("entity.dictheader.dictscript", "ja-JP", "SQL脚本_jp", "SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder"),
            // entity.dictheader.dictscript
            new CultureLineSeedItem("entity.dictheader.dictscript", "zh-CN", "SQL脚本", "SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder"),
            // entity.dictheader.dictscript
            new CultureLineSeedItem("entity.dictheader.dictscript", "zh-HK", "SQL脚本_hk", "SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder"),

            // entity.dictheader.isbuiltin
            new CultureLineSeedItem("entity.dictheader.isbuiltin", "en-US", "内置_us", "内置（字典 sys_yes_no；0=否 1=是）"),
            // entity.dictheader.isbuiltin
            new CultureLineSeedItem("entity.dictheader.isbuiltin", "ja-JP", "内置_jp", "内置（字典 sys_yes_no；0=否 1=是）"),
            // entity.dictheader.isbuiltin
            new CultureLineSeedItem("entity.dictheader.isbuiltin", "zh-CN", "内置", "内置（字典 sys_yes_no；0=否 1=是）"),
            // entity.dictheader.isbuiltin
            new CultureLineSeedItem("entity.dictheader.isbuiltin", "zh-HK", "内置_hk", "内置（字典 sys_yes_no；0=否 1=是）"),

            // entity.dictheader.sortorder
            new CultureLineSeedItem("entity.dictheader.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.dictheader.sortorder
            new CultureLineSeedItem("entity.dictheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.dictheader.sortorder
            new CultureLineSeedItem("entity.dictheader.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.dictheader.sortorder
            new CultureLineSeedItem("entity.dictheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.dictheader.dictstatus
            new CultureLineSeedItem("entity.dictheader.dictstatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；1=启用 0=禁用）"),
            // entity.dictheader.dictstatus
            new CultureLineSeedItem("entity.dictheader.dictstatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；1=启用 0=禁用）"),
            // entity.dictheader.dictstatus
            new CultureLineSeedItem("entity.dictheader.dictstatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；1=启用 0=禁用）"),
            // entity.dictheader.dictstatus
            new CultureLineSeedItem("entity.dictheader.dictstatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；1=启用 0=禁用）"),

            // entity.dictheader.lines
            new CultureLineSeedItem("entity.dictheader.lines", "en-US", "字典数据列表_us", "字典数据列表（一对多关联）"),
            // entity.dictheader.lines
            new CultureLineSeedItem("entity.dictheader.lines", "ja-JP", "字典数据列表_jp", "字典数据列表（一对多关联）"),
            // entity.dictheader.lines
            new CultureLineSeedItem("entity.dictheader.lines", "zh-CN", "字典数据列表", "字典数据列表（一对多关联）"),
            // entity.dictheader.lines
            new CultureLineSeedItem("entity.dictheader.lines", "zh-HK", "字典数据列表_hk", "字典数据列表（一对多关联）"),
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
        cultureLine.ResourceGroup = "Foundation";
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
