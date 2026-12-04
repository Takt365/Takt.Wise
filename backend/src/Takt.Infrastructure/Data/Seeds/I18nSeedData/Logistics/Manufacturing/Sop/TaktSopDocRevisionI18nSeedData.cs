// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocRevisionI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopDocRevision 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSopDocRevision 实体国际化翻译种子（键前缀 entity.sopdocrevision.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopDocRevisionI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopDocRevision 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopdocrevision 实体翻译...", tenantCode);

        foreach (var item in GetSopDocRevisionTranslations())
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

        TaktLogger.Information("TaktSopDocRevision 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopDocRevision 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopdocrevision._self / entity.sopdocrevision.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopDocRevisionTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopdocrevision._self
            new CultureLineSeedItem("entity.sopdocrevision._self", "en-US", "Sop Doc Revision Information_us", "实体名称"),
            // entity.sopdocrevision._self
            new CultureLineSeedItem("entity.sopdocrevision._self", "ja-JP", "SOP 版本信息_jp", "实体名称"),
            // entity.sopdocrevision._self
            new CultureLineSeedItem("entity.sopdocrevision._self", "zh-CN", "SOP 版本信息", "实体名称"),
            // entity.sopdocrevision._self
            new CultureLineSeedItem("entity.sopdocrevision._self", "zh-HK", "SOP 版本信息_hk", "实体名称"),

            // entity.sopdocrevision.sopdocheaderid
            new CultureLineSeedItem("entity.sopdocrevision.sopdocheaderid", "en-US", "SOP文档头ID_us", "SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopdocrevision.sopdocheaderid
            new CultureLineSeedItem("entity.sopdocrevision.sopdocheaderid", "ja-JP", "SOP文档头ID_jp", "SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopdocrevision.sopdocheaderid
            new CultureLineSeedItem("entity.sopdocrevision.sopdocheaderid", "zh-CN", "SOP文档头ID", "SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopdocrevision.sopdocheaderid
            new CultureLineSeedItem("entity.sopdocrevision.sopdocheaderid", "zh-HK", "SOP文档头ID_hk", "SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),

            // entity.sopdocrevision.revision
            new CultureLineSeedItem("entity.sopdocrevision.revision", "en-US", "版本号_us", "版本号（主版本.次版本，如 1.0、A.01）"),
            // entity.sopdocrevision.revision
            new CultureLineSeedItem("entity.sopdocrevision.revision", "ja-JP", "版本号_jp", "版本号（主版本.次版本，如 1.0、A.01）"),
            // entity.sopdocrevision.revision
            new CultureLineSeedItem("entity.sopdocrevision.revision", "zh-CN", "版本号", "版本号（主版本.次版本，如 1.0、A.01）"),
            // entity.sopdocrevision.revision
            new CultureLineSeedItem("entity.sopdocrevision.revision", "zh-HK", "版本号_hk", "版本号（主版本.次版本，如 1.0、A.01）"),

            // entity.sopdocrevision.fileurl
            new CultureLineSeedItem("entity.sopdocrevision.fileurl", "en-US", "受控PDF URL_us", "受控 PDF URL"),
            // entity.sopdocrevision.fileurl
            new CultureLineSeedItem("entity.sopdocrevision.fileurl", "ja-JP", "受控PDF URL_jp", "受控 PDF URL"),
            // entity.sopdocrevision.fileurl
            new CultureLineSeedItem("entity.sopdocrevision.fileurl", "zh-CN", "受控PDF URL", "受控 PDF URL"),
            // entity.sopdocrevision.fileurl
            new CultureLineSeedItem("entity.sopdocrevision.fileurl", "zh-HK", "受控PDF URL_hk", "受控 PDF URL"),

            // entity.sopdocrevision.changedesc
            new CultureLineSeedItem("entity.sopdocrevision.changedesc", "en-US", "变更说明_us", "变更说明"),
            // entity.sopdocrevision.changedesc
            new CultureLineSeedItem("entity.sopdocrevision.changedesc", "ja-JP", "变更说明_jp", "变更说明"),
            // entity.sopdocrevision.changedesc
            new CultureLineSeedItem("entity.sopdocrevision.changedesc", "zh-CN", "变更说明", "变更说明"),
            // entity.sopdocrevision.changedesc
            new CultureLineSeedItem("entity.sopdocrevision.changedesc", "zh-HK", "变更说明_hk", "变更说明"),

            // entity.sopdocrevision.ecnid
            new CultureLineSeedItem("entity.sopdocrevision.ecnid", "en-US", "ECN主表ID_us", "关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）"),
            // entity.sopdocrevision.ecnid
            new CultureLineSeedItem("entity.sopdocrevision.ecnid", "ja-JP", "ECN主表ID_jp", "关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）"),
            // entity.sopdocrevision.ecnid
            new CultureLineSeedItem("entity.sopdocrevision.ecnid", "zh-CN", "ECN主表ID", "关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）"),
            // entity.sopdocrevision.ecnid
            new CultureLineSeedItem("entity.sopdocrevision.ecnid", "zh-HK", "ECN主表ID_hk", "关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）"),

            // entity.sopdocrevision.islocked
            new CultureLineSeedItem("entity.sopdocrevision.islocked", "en-US", "是否锁定_us", "是否锁定（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocrevision.islocked
            new CultureLineSeedItem("entity.sopdocrevision.islocked", "ja-JP", "是否锁定_jp", "是否锁定（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocrevision.islocked
            new CultureLineSeedItem("entity.sopdocrevision.islocked", "zh-CN", "是否锁定", "是否锁定（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocrevision.islocked
            new CultureLineSeedItem("entity.sopdocrevision.islocked", "zh-HK", "是否锁定_hk", "是否锁定（字典 sys_yes_no；0=否，1=是）"),

            // entity.sopdocrevision.forceleaderack
            new CultureLineSeedItem("entity.sopdocrevision.forceleaderack", "en-US", "是否强制班组长确认_us", "是否强制班组长确认（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocrevision.forceleaderack
            new CultureLineSeedItem("entity.sopdocrevision.forceleaderack", "ja-JP", "是否强制班组长确认_jp", "是否强制班组长确认（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocrevision.forceleaderack
            new CultureLineSeedItem("entity.sopdocrevision.forceleaderack", "zh-CN", "是否强制班组长确认", "是否强制班组长确认（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopdocrevision.forceleaderack
            new CultureLineSeedItem("entity.sopdocrevision.forceleaderack", "zh-HK", "是否强制班组长确认_hk", "是否强制班组长确认（字典 sys_yes_no；0=否，1=是）"),

            // entity.sopdocrevision.revisionstatus
            new CultureLineSeedItem("entity.sopdocrevision.revisionstatus", "en-US", "版本状态_us", "版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）"),
            // entity.sopdocrevision.revisionstatus
            new CultureLineSeedItem("entity.sopdocrevision.revisionstatus", "ja-JP", "版本状态_jp", "版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）"),
            // entity.sopdocrevision.revisionstatus
            new CultureLineSeedItem("entity.sopdocrevision.revisionstatus", "zh-CN", "版本状态", "版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）"),
            // entity.sopdocrevision.revisionstatus
            new CultureLineSeedItem("entity.sopdocrevision.revisionstatus", "zh-HK", "版本状态_hk", "版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）"),

            // entity.sopdocrevision.effectiverule
            new CultureLineSeedItem("entity.sopdocrevision.effectiverule", "en-US", "生效规则_us", "生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）"),
            // entity.sopdocrevision.effectiverule
            new CultureLineSeedItem("entity.sopdocrevision.effectiverule", "ja-JP", "生效规则_jp", "生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）"),
            // entity.sopdocrevision.effectiverule
            new CultureLineSeedItem("entity.sopdocrevision.effectiverule", "zh-CN", "生效规则", "生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）"),
            // entity.sopdocrevision.effectiverule
            new CultureLineSeedItem("entity.sopdocrevision.effectiverule", "zh-HK", "生效规则_hk", "生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）"),

            // entity.sopdocrevision.sopdocheader
            new CultureLineSeedItem("entity.sopdocrevision.sopdocheader", "en-US", "SOP 文档头_us", "SOP 文档头"),
            // entity.sopdocrevision.sopdocheader
            new CultureLineSeedItem("entity.sopdocrevision.sopdocheader", "ja-JP", "SOP 文档头_jp", "SOP 文档头"),
            // entity.sopdocrevision.sopdocheader
            new CultureLineSeedItem("entity.sopdocrevision.sopdocheader", "zh-CN", "SOP 文档头", "SOP 文档头"),
            // entity.sopdocrevision.sopdocheader
            new CultureLineSeedItem("entity.sopdocrevision.sopdocheader", "zh-HK", "SOP 文档头_hk", "SOP 文档头"),

            // entity.sopdocrevision.contents
            new CultureLineSeedItem("entity.sopdocrevision.contents", "en-US", "多语言正文_us", "多语言正文"),
            // entity.sopdocrevision.contents
            new CultureLineSeedItem("entity.sopdocrevision.contents", "ja-JP", "多语言正文_jp", "多语言正文"),
            // entity.sopdocrevision.contents
            new CultureLineSeedItem("entity.sopdocrevision.contents", "zh-CN", "多语言正文", "多语言正文"),
            // entity.sopdocrevision.contents
            new CultureLineSeedItem("entity.sopdocrevision.contents", "zh-HK", "多语言正文_hk", "多语言正文"),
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
