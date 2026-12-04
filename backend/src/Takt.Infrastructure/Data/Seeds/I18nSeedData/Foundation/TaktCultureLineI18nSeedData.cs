// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation
// 文件名称：TaktCultureLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCultureLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCultureLine 实体国际化翻译种子（键前缀 entity.cultureline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCultureLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCultureLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 cultureline 实体翻译...", tenantCode);

        foreach (var item in GetCultureLineTranslations())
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

        TaktLogger.Information("TaktCultureLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCultureLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.cultureline._self / entity.cultureline.{{field}}；ResourceGroup=Foundation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCultureLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.cultureline._self
            new CultureLineSeedItem("entity.cultureline._self", "en-US", "Culture Line Information_us", "实体名称"),
            // entity.cultureline._self
            new CultureLineSeedItem("entity.cultureline._self", "ja-JP", "翻译信息_jp", "实体名称"),
            // entity.cultureline._self
            new CultureLineSeedItem("entity.cultureline._self", "zh-CN", "翻译信息", "实体名称"),
            // entity.cultureline._self
            new CultureLineSeedItem("entity.cultureline._self", "zh-HK", "翻译信息_hk", "实体名称"),

            // entity.cultureline.cultureheaderid
            new CultureLineSeedItem("entity.cultureline.cultureheaderid", "en-US", "文化ID_us", "区域文化（选项 TaktCultureHeaders/options；DictValue=Id）"),
            // entity.cultureline.cultureheaderid
            new CultureLineSeedItem("entity.cultureline.cultureheaderid", "ja-JP", "文化ID_jp", "区域文化（选项 TaktCultureHeaders/options；DictValue=Id）"),
            // entity.cultureline.cultureheaderid
            new CultureLineSeedItem("entity.cultureline.cultureheaderid", "zh-CN", "文化ID", "区域文化（选项 TaktCultureHeaders/options；DictValue=Id）"),
            // entity.cultureline.cultureheaderid
            new CultureLineSeedItem("entity.cultureline.cultureheaderid", "zh-HK", "文化ID_hk", "区域文化（选项 TaktCultureHeaders/options；DictValue=Id）"),

            // entity.cultureline.culturecode
            new CultureLineSeedItem("entity.cultureline.culturecode", "en-US", "区域文化_us", "区域文化编码（选项 TaktCultureHeaders/options，DictValue=CultureCode）"),
            // entity.cultureline.culturecode
            new CultureLineSeedItem("entity.cultureline.culturecode", "ja-JP", "区域文化_jp", "区域文化编码（选项 TaktCultureHeaders/options，DictValue=CultureCode）"),
            // entity.cultureline.culturecode
            new CultureLineSeedItem("entity.cultureline.culturecode", "zh-CN", "区域文化", "区域文化编码（选项 TaktCultureHeaders/options，DictValue=CultureCode）"),
            // entity.cultureline.culturecode
            new CultureLineSeedItem("entity.cultureline.culturecode", "zh-HK", "区域文化_hk", "区域文化编码（选项 TaktCultureHeaders/options，DictValue=CultureCode）"),

            // entity.cultureline.i18nkey
            new CultureLineSeedItem("entity.cultureline.i18nkey", "en-US", "翻译键_us", "翻译键（唯一索引：租户内键+文化唯一，见 ix_culture_line_key_code_unique；varchar Length=140；如 common.confirm）"),
            // entity.cultureline.i18nkey
            new CultureLineSeedItem("entity.cultureline.i18nkey", "ja-JP", "翻译键_jp", "翻译键（唯一索引：租户内键+文化唯一，见 ix_culture_line_key_code_unique；varchar Length=140；如 common.confirm）"),
            // entity.cultureline.i18nkey
            new CultureLineSeedItem("entity.cultureline.i18nkey", "zh-CN", "翻译键", "翻译键（唯一索引：租户内键+文化唯一，见 ix_culture_line_key_code_unique；varchar Length=140；如 common.confirm）"),
            // entity.cultureline.i18nkey
            new CultureLineSeedItem("entity.cultureline.i18nkey", "zh-HK", "翻译键_hk", "翻译键（唯一索引：租户内键+文化唯一，见 ix_culture_line_key_code_unique；varchar Length=140；如 common.confirm）"),

            // entity.cultureline.text
            new CultureLineSeedItem("entity.cultureline.text", "en-US", "翻译文本_us", "翻译文本（该语言下的显示文本）"),
            // entity.cultureline.text
            new CultureLineSeedItem("entity.cultureline.text", "ja-JP", "翻译文本_jp", "翻译文本（该语言下的显示文本）"),
            // entity.cultureline.text
            new CultureLineSeedItem("entity.cultureline.text", "zh-CN", "翻译文本", "翻译文本（该语言下的显示文本）"),
            // entity.cultureline.text
            new CultureLineSeedItem("entity.cultureline.text", "zh-HK", "翻译文本_hk", "翻译文本（该语言下的显示文本）"),

            // entity.cultureline.resourcegroup
            new CultureLineSeedItem("entity.cultureline.resourcegroup", "en-US", "资源分组_us", "资源分组（选项 TaktMenus/tree-options,DictValue=Id）"),
            // entity.cultureline.resourcegroup
            new CultureLineSeedItem("entity.cultureline.resourcegroup", "ja-JP", "资源分组_jp", "资源分组（选项 TaktMenus/tree-options,DictValue=Id）"),
            // entity.cultureline.resourcegroup
            new CultureLineSeedItem("entity.cultureline.resourcegroup", "zh-CN", "资源分组", "资源分组（选项 TaktMenus/tree-options,DictValue=Id）"),
            // entity.cultureline.resourcegroup
            new CultureLineSeedItem("entity.cultureline.resourcegroup", "zh-HK", "资源分组_hk", "资源分组（选项 TaktMenus/tree-options,DictValue=Id）"),

            // entity.cultureline.resourcetype
            new CultureLineSeedItem("entity.cultureline.resourcetype", "en-US", "资源类别_us", "资源类别（字典 sys_resource_type；frontend=前端 backend=后端）"),
            // entity.cultureline.resourcetype
            new CultureLineSeedItem("entity.cultureline.resourcetype", "ja-JP", "资源类别_jp", "资源类别（字典 sys_resource_type；frontend=前端 backend=后端）"),
            // entity.cultureline.resourcetype
            new CultureLineSeedItem("entity.cultureline.resourcetype", "zh-CN", "资源类别", "资源类别（字典 sys_resource_type；frontend=前端 backend=后端）"),
            // entity.cultureline.resourcetype
            new CultureLineSeedItem("entity.cultureline.resourcetype", "zh-HK", "资源类别_hk", "资源类别（字典 sys_resource_type；frontend=前端 backend=后端）"),

            // entity.cultureline.contextnote
            new CultureLineSeedItem("entity.cultureline.contextnote", "en-US", "上下文注释_us", "上下文注释（帮助翻译人员理解使用场景）"),
            // entity.cultureline.contextnote
            new CultureLineSeedItem("entity.cultureline.contextnote", "ja-JP", "上下文注释_jp", "上下文注释（帮助翻译人员理解使用场景）"),
            // entity.cultureline.contextnote
            new CultureLineSeedItem("entity.cultureline.contextnote", "zh-CN", "上下文注释", "上下文注释（帮助翻译人员理解使用场景）"),
            // entity.cultureline.contextnote
            new CultureLineSeedItem("entity.cultureline.contextnote", "zh-HK", "上下文注释_hk", "上下文注释（帮助翻译人员理解使用场景）"),

            // entity.cultureline.cultureheader
            new CultureLineSeedItem("entity.cultureline.cultureheader", "en-US", "文化_us", "文化（多对一关联）"),
            // entity.cultureline.cultureheader
            new CultureLineSeedItem("entity.cultureline.cultureheader", "ja-JP", "文化_jp", "文化（多对一关联）"),
            // entity.cultureline.cultureheader
            new CultureLineSeedItem("entity.cultureline.cultureheader", "zh-CN", "文化", "文化（多对一关联）"),
            // entity.cultureline.cultureheader
            new CultureLineSeedItem("entity.cultureline.cultureheader", "zh-HK", "文化_hk", "文化（多对一关联）"),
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
