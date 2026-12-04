// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocStepMediaI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopDocStepMedia 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop;

/// <summary>
/// TaktSopDocStepMedia 实体国际化翻译种子（键前缀 entity.sopdocstepmedia.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopDocStepMediaI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopDocStepMedia 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopdocstepmedia 实体翻译...", tenantCode);

        foreach (var item in GetSopDocStepMediaTranslations())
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

        TaktLogger.Information("TaktSopDocStepMedia 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopDocStepMedia 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopdocstepmedia._self / entity.sopdocstepmedia.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopDocStepMediaTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopdocstepmedia._self
            new CultureLineSeedItem("entity.sopdocstepmedia._self", "en-US", "Sop Doc Step Media Information_us", "实体名称"),
            // entity.sopdocstepmedia._self
            new CultureLineSeedItem("entity.sopdocstepmedia._self", "ja-JP", "SOP 工步多媒体信息_jp", "实体名称"),
            // entity.sopdocstepmedia._self
            new CultureLineSeedItem("entity.sopdocstepmedia._self", "zh-CN", "SOP 工步多媒体信息", "实体名称"),
            // entity.sopdocstepmedia._self
            new CultureLineSeedItem("entity.sopdocstepmedia._self", "zh-HK", "SOP 工步多媒体信息_hk", "实体名称"),

            // entity.sopdocstepmedia.sopdocstepid
            new CultureLineSeedItem("entity.sopdocstepmedia.sopdocstepid", "en-US", "工步ID_us", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopdocstepmedia.sopdocstepid
            new CultureLineSeedItem("entity.sopdocstepmedia.sopdocstepid", "ja-JP", "工步ID_jp", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopdocstepmedia.sopdocstepid
            new CultureLineSeedItem("entity.sopdocstepmedia.sopdocstepid", "zh-CN", "工步ID", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopdocstepmedia.sopdocstepid
            new CultureLineSeedItem("entity.sopdocstepmedia.sopdocstepid", "zh-HK", "工步ID_hk", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),

            // entity.sopdocstepmedia.mediatype
            new CultureLineSeedItem("entity.sopdocstepmedia.mediatype", "en-US", "媒体类型_us", "媒体类型（字典 logistics_sop_media_type；1=图片JPG/PNG，2=视频MP4，3=PDF，4=3D轻量化）"),
            // entity.sopdocstepmedia.mediatype
            new CultureLineSeedItem("entity.sopdocstepmedia.mediatype", "ja-JP", "媒体类型_jp", "媒体类型（字典 logistics_sop_media_type；1=图片JPG/PNG，2=视频MP4，3=PDF，4=3D轻量化）"),
            // entity.sopdocstepmedia.mediatype
            new CultureLineSeedItem("entity.sopdocstepmedia.mediatype", "zh-CN", "媒体类型", "媒体类型（字典 logistics_sop_media_type；1=图片JPG/PNG，2=视频MP4，3=PDF，4=3D轻量化）"),
            // entity.sopdocstepmedia.mediatype
            new CultureLineSeedItem("entity.sopdocstepmedia.mediatype", "zh-HK", "媒体类型_hk", "媒体类型（字典 logistics_sop_media_type；1=图片JPG/PNG，2=视频MP4，3=PDF，4=3D轻量化）"),

            // entity.sopdocstepmedia.fileurl
            new CultureLineSeedItem("entity.sopdocstepmedia.fileurl", "en-US", "文件URL_us", "文件 URL"),
            // entity.sopdocstepmedia.fileurl
            new CultureLineSeedItem("entity.sopdocstepmedia.fileurl", "ja-JP", "文件URL_jp", "文件 URL"),
            // entity.sopdocstepmedia.fileurl
            new CultureLineSeedItem("entity.sopdocstepmedia.fileurl", "zh-CN", "文件URL", "文件 URL"),
            // entity.sopdocstepmedia.fileurl
            new CultureLineSeedItem("entity.sopdocstepmedia.fileurl", "zh-HK", "文件URL_hk", "文件 URL"),

            // entity.sopdocstepmedia.fileext
            new CultureLineSeedItem("entity.sopdocstepmedia.fileext", "en-US", "文件扩展名_us", "文件扩展名（jpg/png/mp4/pdf/glb 等）"),
            // entity.sopdocstepmedia.fileext
            new CultureLineSeedItem("entity.sopdocstepmedia.fileext", "ja-JP", "文件扩展名_jp", "文件扩展名（jpg/png/mp4/pdf/glb 等）"),
            // entity.sopdocstepmedia.fileext
            new CultureLineSeedItem("entity.sopdocstepmedia.fileext", "zh-CN", "文件扩展名", "文件扩展名（jpg/png/mp4/pdf/glb 等）"),
            // entity.sopdocstepmedia.fileext
            new CultureLineSeedItem("entity.sopdocstepmedia.fileext", "zh-HK", "文件扩展名_hk", "文件扩展名（jpg/png/mp4/pdf/glb 等）"),

            // entity.sopdocstepmedia.sortorder
            new CultureLineSeedItem("entity.sopdocstepmedia.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.sopdocstepmedia.sortorder
            new CultureLineSeedItem("entity.sopdocstepmedia.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.sopdocstepmedia.sortorder
            new CultureLineSeedItem("entity.sopdocstepmedia.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.sopdocstepmedia.sortorder
            new CultureLineSeedItem("entity.sopdocstepmedia.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.sopdocstepmedia.step
            new CultureLineSeedItem("entity.sopdocstepmedia.step", "en-US", "工步_us", "工步"),
            // entity.sopdocstepmedia.step
            new CultureLineSeedItem("entity.sopdocstepmedia.step", "ja-JP", "工步_jp", "工步"),
            // entity.sopdocstepmedia.step
            new CultureLineSeedItem("entity.sopdocstepmedia.step", "zh-CN", "工步", "工步"),
            // entity.sopdocstepmedia.step
            new CultureLineSeedItem("entity.sopdocstepmedia.step", "zh-HK", "工步_hk", "工步"),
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
        cultureLine.ResourceGroup = "Sop";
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
