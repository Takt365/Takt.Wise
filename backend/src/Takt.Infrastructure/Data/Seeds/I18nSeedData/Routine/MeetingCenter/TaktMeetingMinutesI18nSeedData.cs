// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.MeetingCenter
// 文件名称：TaktMeetingMinutesI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMeetingMinutes 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.MeetingCenter;

/// <summary>
/// TaktMeetingMinutes 实体国际化翻译种子（键前缀 entity.meetingminutes.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMeetingMinutesI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMeetingMinutes 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 meetingminutes 实体翻译...", tenantCode);

        foreach (var item in GetMeetingMinutesTranslations())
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

        TaktLogger.Information("TaktMeetingMinutes 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMeetingMinutes 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.meetingminutes._self / entity.meetingminutes.{{field}}；ResourceGroup=MeetingCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMeetingMinutesTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.meetingminutes._self
            new CultureLineSeedItem("entity.meetingminutes._self", "en-US", "Meeting Minutes Information_us", "实体名称"),
            // entity.meetingminutes._self
            new CultureLineSeedItem("entity.meetingminutes._self", "ja-JP", "会后纪要信息_jp", "实体名称"),
            // entity.meetingminutes._self
            new CultureLineSeedItem("entity.meetingminutes._self", "zh-CN", "会后纪要信息", "实体名称"),
            // entity.meetingminutes._self
            new CultureLineSeedItem("entity.meetingminutes._self", "zh-HK", "会后纪要信息_hk", "实体名称"),

            // entity.meetingminutes.meetingheaderid
            new CultureLineSeedItem("entity.meetingminutes.meetingheaderid", "en-US", "会议ID_us", "会议 ID（选项 TaktMeetingHeaders/options；DictValue=Id）"),
            // entity.meetingminutes.meetingheaderid
            new CultureLineSeedItem("entity.meetingminutes.meetingheaderid", "ja-JP", "会议ID_jp", "会议 ID（选项 TaktMeetingHeaders/options；DictValue=Id）"),
            // entity.meetingminutes.meetingheaderid
            new CultureLineSeedItem("entity.meetingminutes.meetingheaderid", "zh-CN", "会议ID", "会议 ID（选项 TaktMeetingHeaders/options；DictValue=Id）"),
            // entity.meetingminutes.meetingheaderid
            new CultureLineSeedItem("entity.meetingminutes.meetingheaderid", "zh-HK", "会议ID_hk", "会议 ID（选项 TaktMeetingHeaders/options；DictValue=Id）"),

            // entity.meetingminutes.meetingtitle
            new CultureLineSeedItem("entity.meetingminutes.meetingtitle", "en-US", "会议标题_us", "会议标题（冗余字段，便于查询；与主表 TaktMeetingHeader.MeetingTitle 一致）"),
            // entity.meetingminutes.meetingtitle
            new CultureLineSeedItem("entity.meetingminutes.meetingtitle", "ja-JP", "会议标题_jp", "会议标题（冗余字段，便于查询；与主表 TaktMeetingHeader.MeetingTitle 一致）"),
            // entity.meetingminutes.meetingtitle
            new CultureLineSeedItem("entity.meetingminutes.meetingtitle", "zh-CN", "会议标题", "会议标题（冗余字段，便于查询；与主表 TaktMeetingHeader.MeetingTitle 一致）"),
            // entity.meetingminutes.meetingtitle
            new CultureLineSeedItem("entity.meetingminutes.meetingtitle", "zh-HK", "会议标题_hk", "会议标题（冗余字段，便于查询；与主表 TaktMeetingHeader.MeetingTitle 一致）"),

            // entity.meetingminutes.linenumber
            new CultureLineSeedItem("entity.meetingminutes.linenumber", "en-US", "行号_us", "行号（纪要分项序号，固定步长=10；纪要通常为 10）"),
            // entity.meetingminutes.linenumber
            new CultureLineSeedItem("entity.meetingminutes.linenumber", "ja-JP", "行号_jp", "行号（纪要分项序号，固定步长=10；纪要通常为 10）"),
            // entity.meetingminutes.linenumber
            new CultureLineSeedItem("entity.meetingminutes.linenumber", "zh-CN", "行号", "行号（纪要分项序号，固定步长=10；纪要通常为 10）"),
            // entity.meetingminutes.linenumber
            new CultureLineSeedItem("entity.meetingminutes.linenumber", "zh-HK", "行号_hk", "行号（纪要分项序号，固定步长=10；纪要通常为 10）"),

            // entity.meetingminutes.meetingminutes
            new CultureLineSeedItem("entity.meetingminutes.meetingminutes", "en-US", "会议纪要_us", "会议纪要（会后纪要富文本 HTML）"),
            // entity.meetingminutes.meetingminutes
            new CultureLineSeedItem("entity.meetingminutes.meetingminutes", "ja-JP", "会议纪要_jp", "会议纪要（会后纪要富文本 HTML）"),
            // entity.meetingminutes.meetingminutes
            new CultureLineSeedItem("entity.meetingminutes.meetingminutes", "zh-CN", "会议纪要", "会议纪要（会后纪要富文本 HTML）"),
            // entity.meetingminutes.meetingminutes
            new CultureLineSeedItem("entity.meetingminutes.meetingminutes", "zh-HK", "会议纪要_hk", "会议纪要（会后纪要富文本 HTML）"),

            // entity.meetingminutes.meetingsummary
            new CultureLineSeedItem("entity.meetingminutes.meetingsummary", "en-US", "摘要_us", "摘要（纪要列表展示用）"),
            // entity.meetingminutes.meetingsummary
            new CultureLineSeedItem("entity.meetingminutes.meetingsummary", "ja-JP", "摘要_jp", "摘要（纪要列表展示用）"),
            // entity.meetingminutes.meetingsummary
            new CultureLineSeedItem("entity.meetingminutes.meetingsummary", "zh-CN", "摘要", "摘要（纪要列表展示用）"),
            // entity.meetingminutes.meetingsummary
            new CultureLineSeedItem("entity.meetingminutes.meetingsummary", "zh-HK", "摘要_hk", "摘要（纪要列表展示用）"),

            // entity.meetingminutes.recorderid
            new CultureLineSeedItem("entity.meetingminutes.recorderid", "en-US", "记录ID_us", "记录 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.meetingminutes.recorderid
            new CultureLineSeedItem("entity.meetingminutes.recorderid", "ja-JP", "记录ID_jp", "记录 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.meetingminutes.recorderid
            new CultureLineSeedItem("entity.meetingminutes.recorderid", "zh-CN", "记录ID", "记录 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.meetingminutes.recorderid
            new CultureLineSeedItem("entity.meetingminutes.recorderid", "zh-HK", "记录ID_hk", "记录 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.meetingminutes.recordername
            new CultureLineSeedItem("entity.meetingminutes.recordername", "en-US", "记录员_us", "记录员（冗余字段，便于查询；与 TaktUser.UserName 一致）"),
            // entity.meetingminutes.recordername
            new CultureLineSeedItem("entity.meetingminutes.recordername", "ja-JP", "记录员_jp", "记录员（冗余字段，便于查询；与 TaktUser.UserName 一致）"),
            // entity.meetingminutes.recordername
            new CultureLineSeedItem("entity.meetingminutes.recordername", "zh-CN", "记录员", "记录员（冗余字段，便于查询；与 TaktUser.UserName 一致）"),
            // entity.meetingminutes.recordername
            new CultureLineSeedItem("entity.meetingminutes.recordername", "zh-HK", "记录员_hk", "记录员（冗余字段，便于查询；与 TaktUser.UserName 一致）"),

            // entity.meetingminutes.filename
            new CultureLineSeedItem("entity.meetingminutes.filename", "en-US", "文件名称_us", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.meetingminutes.filename
            new CultureLineSeedItem("entity.meetingminutes.filename", "ja-JP", "文件名称_jp", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.meetingminutes.filename
            new CultureLineSeedItem("entity.meetingminutes.filename", "zh-CN", "文件名称", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.meetingminutes.filename
            new CultureLineSeedItem("entity.meetingminutes.filename", "zh-HK", "文件名称_hk", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),

            // entity.meetingminutes.accessurl
            new CultureLineSeedItem("entity.meetingminutes.accessurl", "en-US", "访问地址_us", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.meetingminutes.accessurl
            new CultureLineSeedItem("entity.meetingminutes.accessurl", "ja-JP", "访问地址_jp", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.meetingminutes.accessurl
            new CultureLineSeedItem("entity.meetingminutes.accessurl", "zh-CN", "访问地址", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.meetingminutes.accessurl
            new CultureLineSeedItem("entity.meetingminutes.accessurl", "zh-HK", "访问地址_hk", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),

            // entity.meetingminutes.isobsolete
            new CultureLineSeedItem("entity.meetingminutes.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.meetingminutes.isobsolete
            new CultureLineSeedItem("entity.meetingminutes.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.meetingminutes.isobsolete
            new CultureLineSeedItem("entity.meetingminutes.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.meetingminutes.isobsolete
            new CultureLineSeedItem("entity.meetingminutes.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.meetingminutes.meetingheader
            new CultureLineSeedItem("entity.meetingminutes.meetingheader", "en-US", "会议_us", "会议（主表）"),
            // entity.meetingminutes.meetingheader
            new CultureLineSeedItem("entity.meetingminutes.meetingheader", "ja-JP", "会议_jp", "会议（主表）"),
            // entity.meetingminutes.meetingheader
            new CultureLineSeedItem("entity.meetingminutes.meetingheader", "zh-CN", "会议", "会议（主表）"),
            // entity.meetingminutes.meetingheader
            new CultureLineSeedItem("entity.meetingminutes.meetingheader", "zh-HK", "会议_hk", "会议（主表）"),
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
        cultureLine.ResourceGroup = "MeetingCenter";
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
