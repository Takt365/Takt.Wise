// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocStepI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopDocStep 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSopDocStep 实体国际化翻译种子（键前缀 entity.sopdocstep.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopDocStepI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopDocStep 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopdocstep 实体翻译...", tenantCode);

        foreach (var item in GetSopDocStepTranslations())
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

        TaktLogger.Information("TaktSopDocStep 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopDocStep 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopdocstep._self / entity.sopdocstep.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopDocStepTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopdocstep._self
            new CultureLineSeedItem("entity.sopdocstep._self", "en-US", "Sop Doc Step Information_us", "实体名称"),
            // entity.sopdocstep._self
            new CultureLineSeedItem("entity.sopdocstep._self", "ja-JP", "SOP 工步信息_jp", "实体名称"),
            // entity.sopdocstep._self
            new CultureLineSeedItem("entity.sopdocstep._self", "zh-CN", "SOP 工步信息", "实体名称"),
            // entity.sopdocstep._self
            new CultureLineSeedItem("entity.sopdocstep._self", "zh-HK", "SOP 工步信息_hk", "实体名称"),

            // entity.sopdocstep.sopdoccontentid
            new CultureLineSeedItem("entity.sopdocstep.sopdoccontentid", "en-US", "正文ID_us", "正文 ID（选项 TaktSopDocContents/options；DictValue=Id）"),
            // entity.sopdocstep.sopdoccontentid
            new CultureLineSeedItem("entity.sopdocstep.sopdoccontentid", "ja-JP", "正文ID_jp", "正文 ID（选项 TaktSopDocContents/options；DictValue=Id）"),
            // entity.sopdocstep.sopdoccontentid
            new CultureLineSeedItem("entity.sopdocstep.sopdoccontentid", "zh-CN", "正文ID", "正文 ID（选项 TaktSopDocContents/options；DictValue=Id）"),
            // entity.sopdocstep.sopdoccontentid
            new CultureLineSeedItem("entity.sopdocstep.sopdoccontentid", "zh-HK", "正文ID_hk", "正文 ID（选项 TaktSopDocContents/options；DictValue=Id）"),

            // entity.sopdocstep.stepno
            new CultureLineSeedItem("entity.sopdocstep.stepno", "en-US", "工步序号_us", "工步序号"),
            // entity.sopdocstep.stepno
            new CultureLineSeedItem("entity.sopdocstep.stepno", "ja-JP", "工步序号_jp", "工步序号"),
            // entity.sopdocstep.stepno
            new CultureLineSeedItem("entity.sopdocstep.stepno", "zh-CN", "工步序号", "工步序号"),
            // entity.sopdocstep.stepno
            new CultureLineSeedItem("entity.sopdocstep.stepno", "zh-HK", "工步序号_hk", "工步序号"),

            // entity.sopdocstep.steptitle
            new CultureLineSeedItem("entity.sopdocstep.steptitle", "en-US", "工步标题_us", "工步标题"),
            // entity.sopdocstep.steptitle
            new CultureLineSeedItem("entity.sopdocstep.steptitle", "ja-JP", "工步标题_jp", "工步标题"),
            // entity.sopdocstep.steptitle
            new CultureLineSeedItem("entity.sopdocstep.steptitle", "zh-CN", "工步标题", "工步标题"),
            // entity.sopdocstep.steptitle
            new CultureLineSeedItem("entity.sopdocstep.steptitle", "zh-HK", "工步标题_hk", "工步标题"),

            // entity.sopdocstep.stepdescription
            new CultureLineSeedItem("entity.sopdocstep.stepdescription", "en-US", "作业说明_us", "作业说明"),
            // entity.sopdocstep.stepdescription
            new CultureLineSeedItem("entity.sopdocstep.stepdescription", "ja-JP", "作业说明_jp", "作业说明"),
            // entity.sopdocstep.stepdescription
            new CultureLineSeedItem("entity.sopdocstep.stepdescription", "zh-CN", "作业说明", "作业说明"),
            // entity.sopdocstep.stepdescription
            new CultureLineSeedItem("entity.sopdocstep.stepdescription", "zh-HK", "作业说明_hk", "作业说明"),

            // entity.sopdocstep.safetyalert
            new CultureLineSeedItem("entity.sopdocstep.safetyalert", "en-US", "安全警示_us", "安全警示"),
            // entity.sopdocstep.safetyalert
            new CultureLineSeedItem("entity.sopdocstep.safetyalert", "ja-JP", "安全警示_jp", "安全警示"),
            // entity.sopdocstep.safetyalert
            new CultureLineSeedItem("entity.sopdocstep.safetyalert", "zh-CN", "安全警示", "安全警示"),
            // entity.sopdocstep.safetyalert
            new CultureLineSeedItem("entity.sopdocstep.safetyalert", "zh-HK", "安全警示_hk", "安全警示"),

            // entity.sopdocstep.safetypopuprequired
            new CultureLineSeedItem("entity.sopdocstep.safetypopuprequired", "en-US", "弹窗_us", "弹窗（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocstep.safetypopuprequired
            new CultureLineSeedItem("entity.sopdocstep.safetypopuprequired", "ja-JP", "弹窗_jp", "弹窗（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocstep.safetypopuprequired
            new CultureLineSeedItem("entity.sopdocstep.safetypopuprequired", "zh-CN", "弹窗", "弹窗（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocstep.safetypopuprequired
            new CultureLineSeedItem("entity.sopdocstep.safetypopuprequired", "zh-HK", "弹窗_hk", "弹窗（字典 sys_yes_no；0=否，1=是）"),

            // entity.sopdocstep.content
            new CultureLineSeedItem("entity.sopdocstep.content", "en-US", "正文_us", "正文"),
            // entity.sopdocstep.content
            new CultureLineSeedItem("entity.sopdocstep.content", "ja-JP", "正文_jp", "正文"),
            // entity.sopdocstep.content
            new CultureLineSeedItem("entity.sopdocstep.content", "zh-CN", "正文", "正文"),
            // entity.sopdocstep.content
            new CultureLineSeedItem("entity.sopdocstep.content", "zh-HK", "正文_hk", "正文"),

            // entity.sopdocstep.medialist
            new CultureLineSeedItem("entity.sopdocstep.medialist", "en-US", "多媒体_us", "多媒体"),
            // entity.sopdocstep.medialist
            new CultureLineSeedItem("entity.sopdocstep.medialist", "ja-JP", "多媒体_jp", "多媒体"),
            // entity.sopdocstep.medialist
            new CultureLineSeedItem("entity.sopdocstep.medialist", "zh-CN", "多媒体", "多媒体"),
            // entity.sopdocstep.medialist
            new CultureLineSeedItem("entity.sopdocstep.medialist", "zh-HK", "多媒体_hk", "多媒体"),

            // entity.sopdocstep.checkitems
            new CultureLineSeedItem("entity.sopdocstep.checkitems", "en-US", "检验项目_us", "检验项目"),
            // entity.sopdocstep.checkitems
            new CultureLineSeedItem("entity.sopdocstep.checkitems", "ja-JP", "检验项目_jp", "检验项目"),
            // entity.sopdocstep.checkitems
            new CultureLineSeedItem("entity.sopdocstep.checkitems", "zh-CN", "检验项目", "检验项目"),
            // entity.sopdocstep.checkitems
            new CultureLineSeedItem("entity.sopdocstep.checkitems", "zh-HK", "检验项目_hk", "检验项目"),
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
