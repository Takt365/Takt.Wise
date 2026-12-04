// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.DocumentCenter
// 文件名称：TaktDocumentRevisionI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktDocumentRevision 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.DocumentCenter;

/// <summary>
/// TaktDocumentRevision 实体国际化翻译种子（键前缀 entity.documentrevision.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktDocumentRevisionI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktDocumentRevision 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 documentrevision 实体翻译...", tenantCode);

        foreach (var item in GetDocumentRevisionTranslations())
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

        TaktLogger.Information("TaktDocumentRevision 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktDocumentRevision 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.documentrevision._self / entity.documentrevision.{{field}}；ResourceGroup=DocumentCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetDocumentRevisionTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.documentrevision._self
            new CultureLineSeedItem("entity.documentrevision._self", "en-US", "Document Revision Information_us", "实体名称"),
            // entity.documentrevision._self
            new CultureLineSeedItem("entity.documentrevision._self", "ja-JP", "文管文档修订历史信息_jp", "实体名称"),
            // entity.documentrevision._self
            new CultureLineSeedItem("entity.documentrevision._self", "zh-CN", "文管文档修订历史信息", "实体名称"),
            // entity.documentrevision._self
            new CultureLineSeedItem("entity.documentrevision._self", "zh-HK", "文管文档修订历史信息_hk", "实体名称"),

            // entity.documentrevision.documentheaderid
            new CultureLineSeedItem("entity.documentrevision.documentheaderid", "en-US", "文档ID_us", "文档（选项 TaktDocumentHeaders/options；DictValue=Id）"),
            // entity.documentrevision.documentheaderid
            new CultureLineSeedItem("entity.documentrevision.documentheaderid", "ja-JP", "文档ID_jp", "文档（选项 TaktDocumentHeaders/options；DictValue=Id）"),
            // entity.documentrevision.documentheaderid
            new CultureLineSeedItem("entity.documentrevision.documentheaderid", "zh-CN", "文档ID", "文档（选项 TaktDocumentHeaders/options；DictValue=Id）"),
            // entity.documentrevision.documentheaderid
            new CultureLineSeedItem("entity.documentrevision.documentheaderid", "zh-HK", "文档ID_hk", "文档（选项 TaktDocumentHeaders/options；DictValue=Id）"),

            // entity.documentrevision.documentversionid
            new CultureLineSeedItem("entity.documentrevision.documentversionid", "en-US", "文档版本ID_us", "关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）"),
            // entity.documentrevision.documentversionid
            new CultureLineSeedItem("entity.documentrevision.documentversionid", "ja-JP", "文档版本ID_jp", "关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）"),
            // entity.documentrevision.documentversionid
            new CultureLineSeedItem("entity.documentrevision.documentversionid", "zh-CN", "文档版本ID", "关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）"),
            // entity.documentrevision.documentversionid
            new CultureLineSeedItem("entity.documentrevision.documentversionid", "zh-HK", "文档版本ID_hk", "关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）"),

            // entity.documentrevision.linenumber
            new CultureLineSeedItem("entity.documentrevision.linenumber", "en-US", "行号_us", "行号（固定步长=10）"),
            // entity.documentrevision.linenumber
            new CultureLineSeedItem("entity.documentrevision.linenumber", "ja-JP", "行号_jp", "行号（固定步长=10）"),
            // entity.documentrevision.linenumber
            new CultureLineSeedItem("entity.documentrevision.linenumber", "zh-CN", "行号", "行号（固定步长=10）"),
            // entity.documentrevision.linenumber
            new CultureLineSeedItem("entity.documentrevision.linenumber", "zh-HK", "行号_hk", "行号（固定步长=10）"),

            // entity.documentrevision.revisionaction
            new CultureLineSeedItem("entity.documentrevision.revisionaction", "en-US", "修订动作_us", "修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）"),
            // entity.documentrevision.revisionaction
            new CultureLineSeedItem("entity.documentrevision.revisionaction", "ja-JP", "修订动作_jp", "修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）"),
            // entity.documentrevision.revisionaction
            new CultureLineSeedItem("entity.documentrevision.revisionaction", "zh-CN", "修订动作", "修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）"),
            // entity.documentrevision.revisionaction
            new CultureLineSeedItem("entity.documentrevision.revisionaction", "zh-HK", "修订动作_hk", "修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）"),

            // entity.documentrevision.versionno
            new CultureLineSeedItem("entity.documentrevision.versionno", "en-US", "修订后版本号_us", "修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）"),
            // entity.documentrevision.versionno
            new CultureLineSeedItem("entity.documentrevision.versionno", "ja-JP", "修订后版本号_jp", "修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）"),
            // entity.documentrevision.versionno
            new CultureLineSeedItem("entity.documentrevision.versionno", "zh-CN", "修订后版本号", "修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）"),
            // entity.documentrevision.versionno
            new CultureLineSeedItem("entity.documentrevision.versionno", "zh-HK", "修订后版本号_hk", "修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）"),

            // entity.documentrevision.oldcontent
            new CultureLineSeedItem("entity.documentrevision.oldcontent", "en-US", "修订前内容_us", "修订前内容（快照：编辑前 TaktDocumentHeader.DocumentContent；新建时为空）"),
            // entity.documentrevision.oldcontent
            new CultureLineSeedItem("entity.documentrevision.oldcontent", "ja-JP", "修订前内容_jp", "修订前内容（快照：编辑前 TaktDocumentHeader.DocumentContent；新建时为空）"),
            // entity.documentrevision.oldcontent
            new CultureLineSeedItem("entity.documentrevision.oldcontent", "zh-CN", "修订前内容", "修订前内容（快照：编辑前 TaktDocumentHeader.DocumentContent；新建时为空）"),
            // entity.documentrevision.oldcontent
            new CultureLineSeedItem("entity.documentrevision.oldcontent", "zh-HK", "修订前内容_hk", "修订前内容（快照：编辑前 TaktDocumentHeader.DocumentContent；新建时为空）"),

            // entity.documentrevision.newcontent
            new CultureLineSeedItem("entity.documentrevision.newcontent", "en-US", "修订后内容_us", "修订后内容（快照：编辑后 TaktDocumentHeader.DocumentContent）"),
            // entity.documentrevision.newcontent
            new CultureLineSeedItem("entity.documentrevision.newcontent", "ja-JP", "修订后内容_jp", "修订后内容（快照：编辑后 TaktDocumentHeader.DocumentContent）"),
            // entity.documentrevision.newcontent
            new CultureLineSeedItem("entity.documentrevision.newcontent", "zh-CN", "修订后内容", "修订后内容（快照：编辑后 TaktDocumentHeader.DocumentContent）"),
            // entity.documentrevision.newcontent
            new CultureLineSeedItem("entity.documentrevision.newcontent", "zh-HK", "修订后内容_hk", "修订后内容（快照：编辑后 TaktDocumentHeader.DocumentContent）"),

            // entity.documentrevision.revisionnote
            new CultureLineSeedItem("entity.documentrevision.revisionnote", "en-US", "修订说明_us", "修订说明"),
            // entity.documentrevision.revisionnote
            new CultureLineSeedItem("entity.documentrevision.revisionnote", "ja-JP", "修订说明_jp", "修订说明"),
            // entity.documentrevision.revisionnote
            new CultureLineSeedItem("entity.documentrevision.revisionnote", "zh-CN", "修订说明", "修订说明"),
            // entity.documentrevision.revisionnote
            new CultureLineSeedItem("entity.documentrevision.revisionnote", "zh-HK", "修订说明_hk", "修订说明"),

            // entity.documentrevision.changesummary
            new CultureLineSeedItem("entity.documentrevision.changesummary", "en-US", "变更摘要_us", "变更摘要（次要：字段级短说明；正文差异以 OldContent/NewContent 为准；Length=2000）"),
            // entity.documentrevision.changesummary
            new CultureLineSeedItem("entity.documentrevision.changesummary", "ja-JP", "变更摘要_jp", "变更摘要（次要：字段级短说明；正文差异以 OldContent/NewContent 为准；Length=2000）"),
            // entity.documentrevision.changesummary
            new CultureLineSeedItem("entity.documentrevision.changesummary", "zh-CN", "变更摘要", "变更摘要（次要：字段级短说明；正文差异以 OldContent/NewContent 为准；Length=2000）"),
            // entity.documentrevision.changesummary
            new CultureLineSeedItem("entity.documentrevision.changesummary", "zh-HK", "变更摘要_hk", "变更摘要（次要：字段级短说明；正文差异以 OldContent/NewContent 为准；Length=2000）"),

            // entity.documentrevision.revisedby
            new CultureLineSeedItem("entity.documentrevision.revisedby", "en-US", "修订人ID_us", "修订人（选项 TaktUsers/options；DictValue=Id）"),
            // entity.documentrevision.revisedby
            new CultureLineSeedItem("entity.documentrevision.revisedby", "ja-JP", "修订人ID_jp", "修订人（选项 TaktUsers/options；DictValue=Id）"),
            // entity.documentrevision.revisedby
            new CultureLineSeedItem("entity.documentrevision.revisedby", "zh-CN", "修订人ID", "修订人（选项 TaktUsers/options；DictValue=Id）"),
            // entity.documentrevision.revisedby
            new CultureLineSeedItem("entity.documentrevision.revisedby", "zh-HK", "修订人ID_hk", "修订人（选项 TaktUsers/options；DictValue=Id）"),

            // entity.documentrevision.revisedbyname
            new CultureLineSeedItem("entity.documentrevision.revisedbyname", "en-US", "修订人姓名_us", "修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）"),
            // entity.documentrevision.revisedbyname
            new CultureLineSeedItem("entity.documentrevision.revisedbyname", "ja-JP", "修订人姓名_jp", "修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）"),
            // entity.documentrevision.revisedbyname
            new CultureLineSeedItem("entity.documentrevision.revisedbyname", "zh-CN", "修订人姓名", "修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）"),
            // entity.documentrevision.revisedbyname
            new CultureLineSeedItem("entity.documentrevision.revisedbyname", "zh-HK", "修订人姓名_hk", "修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）"),

            // entity.documentrevision.revisedat
            new CultureLineSeedItem("entity.documentrevision.revisedat", "en-US", "修订时间_us", "修订时间"),
            // entity.documentrevision.revisedat
            new CultureLineSeedItem("entity.documentrevision.revisedat", "ja-JP", "修订时间_jp", "修订时间"),
            // entity.documentrevision.revisedat
            new CultureLineSeedItem("entity.documentrevision.revisedat", "zh-CN", "修订时间", "修订时间"),
            // entity.documentrevision.revisedat
            new CultureLineSeedItem("entity.documentrevision.revisedat", "zh-HK", "修订时间_hk", "修订时间"),

            // entity.documentrevision.documentheader
            new CultureLineSeedItem("entity.documentrevision.documentheader", "en-US", "文档_us", "文档（主表）"),
            // entity.documentrevision.documentheader
            new CultureLineSeedItem("entity.documentrevision.documentheader", "ja-JP", "文档_jp", "文档（主表）"),
            // entity.documentrevision.documentheader
            new CultureLineSeedItem("entity.documentrevision.documentheader", "zh-CN", "文档", "文档（主表）"),
            // entity.documentrevision.documentheader
            new CultureLineSeedItem("entity.documentrevision.documentheader", "zh-HK", "文档_hk", "文档（主表）"),

            // entity.documentrevision.documentversion
            new CultureLineSeedItem("entity.documentrevision.documentversion", "en-US", "关联版本_us", "关联版本"),
            // entity.documentrevision.documentversion
            new CultureLineSeedItem("entity.documentrevision.documentversion", "ja-JP", "关联版本_jp", "关联版本"),
            // entity.documentrevision.documentversion
            new CultureLineSeedItem("entity.documentrevision.documentversion", "zh-CN", "关联版本", "关联版本"),
            // entity.documentrevision.documentversion
            new CultureLineSeedItem("entity.documentrevision.documentversion", "zh-HK", "关联版本_hk", "关联版本"),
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
        cultureLine.ResourceGroup = "DocumentCenter";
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
