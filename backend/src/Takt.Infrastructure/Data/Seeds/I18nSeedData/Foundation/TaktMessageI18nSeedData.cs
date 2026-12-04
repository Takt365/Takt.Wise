// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation
// 文件名称：TaktMessageI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMessage 实体字段国际化种子（已对齐前端 locales：src/locales/foundation/message）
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
/// TaktMessage 实体国际化翻译种子（键前缀 entity.message.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMessageI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMessage 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 message 实体翻译...", tenantCode);

        foreach (var item in GetMessageTranslations())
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

        TaktLogger.Information("TaktMessage 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMessage 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.message._self / entity.message.{{field}}；ResourceGroup=Foundation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMessageTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.message._self
            new CultureLineSeedItem("entity.message._self", "en-US", "Message Information_us", "实体名称"),
            // entity.message._self
            new CultureLineSeedItem("entity.message._self", "ja-JP", "在线消息信息_jp", "实体名称"),
            // entity.message._self
            new CultureLineSeedItem("entity.message._self", "zh-CN", "在线消息信息", "实体名称"),
            // entity.message._self
            new CultureLineSeedItem("entity.message._self", "zh-HK", "在线消息信息_hk", "实体名称"),

            // entity.message.fromuserid
            new CultureLineSeedItem("entity.message.fromuserid", "en-US", "发送者用户ID_us", "发送者用户（选项 TaktUsers/options；DictValue=Id）"),
            // entity.message.fromuserid
            new CultureLineSeedItem("entity.message.fromuserid", "ja-JP", "发送者用户ID_jp", "发送者用户（选项 TaktUsers/options；DictValue=Id）"),
            // entity.message.fromuserid
            new CultureLineSeedItem("entity.message.fromuserid", "zh-CN", "发送者用户ID", "发送者用户（选项 TaktUsers/options；DictValue=Id）"),
            // entity.message.fromuserid
            new CultureLineSeedItem("entity.message.fromuserid", "zh-HK", "发送者用户ID_hk", "发送者用户（选项 TaktUsers/options；DictValue=Id）"),

            // entity.message.fromusername
            new CultureLineSeedItem("entity.message.fromusername", "en-US", "发送者用户名_us", "发送者用户名（冗余：按 FromUserId 取 TaktUser.UserName 联动）"),
            // entity.message.fromusername
            new CultureLineSeedItem("entity.message.fromusername", "ja-JP", "发送者用户名_jp", "发送者用户名（冗余：按 FromUserId 取 TaktUser.UserName 联动）"),
            // entity.message.fromusername
            new CultureLineSeedItem("entity.message.fromusername", "zh-CN", "发送者用户名", "发送者用户名（冗余：按 FromUserId 取 TaktUser.UserName 联动）"),
            // entity.message.fromusername
            new CultureLineSeedItem("entity.message.fromusername", "zh-HK", "发送者用户名_hk", "发送者用户名（冗余：按 FromUserId 取 TaktUser.UserName 联动）"),

            // entity.message.touserid
            new CultureLineSeedItem("entity.message.touserid", "en-US", "接收者用户ID_us", "接收者用户（选项 TaktUsers/options；DictValue=Id）"),
            // entity.message.touserid
            new CultureLineSeedItem("entity.message.touserid", "ja-JP", "接收者用户ID_jp", "接收者用户（选项 TaktUsers/options；DictValue=Id）"),
            // entity.message.touserid
            new CultureLineSeedItem("entity.message.touserid", "zh-CN", "接收者用户ID", "接收者用户（选项 TaktUsers/options；DictValue=Id）"),
            // entity.message.touserid
            new CultureLineSeedItem("entity.message.touserid", "zh-HK", "接收者用户ID_hk", "接收者用户（选项 TaktUsers/options；DictValue=Id）"),

            // entity.message.tousername
            new CultureLineSeedItem("entity.message.tousername", "en-US", "接收者用户名_us", "接收者用户名（冗余：按 ToUserId 取 TaktUser.UserName 联动）"),
            // entity.message.tousername
            new CultureLineSeedItem("entity.message.tousername", "ja-JP", "接收者用户名_jp", "接收者用户名（冗余：按 ToUserId 取 TaktUser.UserName 联动）"),
            // entity.message.tousername
            new CultureLineSeedItem("entity.message.tousername", "zh-CN", "接收者用户名", "接收者用户名（冗余：按 ToUserId 取 TaktUser.UserName 联动）"),
            // entity.message.tousername
            new CultureLineSeedItem("entity.message.tousername", "zh-HK", "接收者用户名_hk", "接收者用户名（冗余：按 ToUserId 取 TaktUser.UserName 联动）"),

            // entity.message.title
            new CultureLineSeedItem("entity.message.title", "en-US", "消息标题_us", "消息标题"),
            // entity.message.title
            new CultureLineSeedItem("entity.message.title", "ja-JP", "消息标题_jp", "消息标题"),
            // entity.message.title
            new CultureLineSeedItem("entity.message.title", "zh-CN", "消息标题", "消息标题"),
            // entity.message.title
            new CultureLineSeedItem("entity.message.title", "zh-HK", "消息标题_hk", "消息标题"),

            // entity.message.content
            new CultureLineSeedItem("entity.message.content", "en-US", "消息内容_us", "消息内容"),
            // entity.message.content
            new CultureLineSeedItem("entity.message.content", "ja-JP", "消息内容_jp", "消息内容"),
            // entity.message.content
            new CultureLineSeedItem("entity.message.content", "zh-CN", "消息内容", "消息内容"),
            // entity.message.content
            new CultureLineSeedItem("entity.message.content", "zh-HK", "消息内容_hk", "消息内容"),

            // entity.message.type
            new CultureLineSeedItem("entity.message.type", "en-US", "消息类型_us", "消息类型（字典 sys_message_type 的 DictValue，如 text、system、multimedia）"),
            // entity.message.type
            new CultureLineSeedItem("entity.message.type", "ja-JP", "消息类型_jp", "消息类型（字典 sys_message_type 的 DictValue，如 text、system、multimedia）"),
            // entity.message.type
            new CultureLineSeedItem("entity.message.type", "zh-CN", "消息类型", "消息类型（字典 sys_message_type 的 DictValue，如 text、system、multimedia）"),
            // entity.message.type
            new CultureLineSeedItem("entity.message.type", "zh-HK", "消息类型_hk", "消息类型（字典 sys_message_type 的 DictValue，如 text、system、multimedia）"),

            // entity.message.group
            new CultureLineSeedItem("entity.message.group", "en-US", "消息分组_us", "消息分组（字典 sys_message_group 的 DictValue，如 collaboration、message、reminder）"),
            // entity.message.group
            new CultureLineSeedItem("entity.message.group", "ja-JP", "消息分组_jp", "消息分组（字典 sys_message_group 的 DictValue，如 collaboration、message、reminder）"),
            // entity.message.group
            new CultureLineSeedItem("entity.message.group", "zh-CN", "消息分组", "消息分组（字典 sys_message_group 的 DictValue，如 collaboration、message、reminder）"),
            // entity.message.group
            new CultureLineSeedItem("entity.message.group", "zh-HK", "消息分组_hk", "消息分组（字典 sys_message_group 的 DictValue，如 collaboration、message、reminder）"),

            // entity.message.readtime
            new CultureLineSeedItem("entity.message.readtime", "en-US", "读取时间_us", "读取时间"),
            // entity.message.readtime
            new CultureLineSeedItem("entity.message.readtime", "ja-JP", "读取时间_jp", "读取时间"),
            // entity.message.readtime
            new CultureLineSeedItem("entity.message.readtime", "zh-CN", "读取时间", "读取时间"),
            // entity.message.readtime
            new CultureLineSeedItem("entity.message.readtime", "zh-HK", "读取时间_hk", "读取时间"),

            // entity.message.sendtime
            new CultureLineSeedItem("entity.message.sendtime", "en-US", "发送时间_us", "发送时间"),
            // entity.message.sendtime
            new CultureLineSeedItem("entity.message.sendtime", "ja-JP", "发送时间_jp", "发送时间"),
            // entity.message.sendtime
            new CultureLineSeedItem("entity.message.sendtime", "zh-CN", "发送时间", "发送时间"),
            // entity.message.sendtime
            new CultureLineSeedItem("entity.message.sendtime", "zh-HK", "发送时间_hk", "发送时间"),

            // entity.message.iscc
            new CultureLineSeedItem("entity.message.iscc", "en-US", "抄送_us", "抄送（0=否，1=是）"),
            // entity.message.iscc
            new CultureLineSeedItem("entity.message.iscc", "ja-JP", "抄送_jp", "抄送（0=否，1=是）"),
            // entity.message.iscc
            new CultureLineSeedItem("entity.message.iscc", "zh-CN", "抄送", "抄送（0=否，1=是）"),
            // entity.message.iscc
            new CultureLineSeedItem("entity.message.iscc", "zh-HK", "抄送_hk", "抄送（0=否，1=是）"),

            // entity.message.filename
            new CultureLineSeedItem("entity.message.filename", "en-US", "文件名称_us", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.message.filename
            new CultureLineSeedItem("entity.message.filename", "ja-JP", "文件名称_jp", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.message.filename
            new CultureLineSeedItem("entity.message.filename", "zh-CN", "文件名称", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.message.filename
            new CultureLineSeedItem("entity.message.filename", "zh-HK", "文件名称_hk", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),

            // entity.message.accessurl
            new CultureLineSeedItem("entity.message.accessurl", "en-US", "访问地址_us", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.message.accessurl
            new CultureLineSeedItem("entity.message.accessurl", "ja-JP", "访问地址_jp", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.message.accessurl
            new CultureLineSeedItem("entity.message.accessurl", "zh-CN", "访问地址", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.message.accessurl
            new CultureLineSeedItem("entity.message.accessurl", "zh-HK", "访问地址_hk", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),

            // entity.message.extdata
            new CultureLineSeedItem("entity.message.extdata", "en-US", "消息扩展数据_us", "消息扩展数据（JSON）"),
            // entity.message.extdata
            new CultureLineSeedItem("entity.message.extdata", "ja-JP", "消息扩展数据_jp", "消息扩展数据（JSON）"),
            // entity.message.extdata
            new CultureLineSeedItem("entity.message.extdata", "zh-CN", "消息扩展数据", "消息扩展数据（JSON）"),
            // entity.message.extdata
            new CultureLineSeedItem("entity.message.extdata", "zh-HK", "消息扩展数据_hk", "消息扩展数据（JSON）"),

            // entity.message.readstatus
            new CultureLineSeedItem("entity.message.readstatus", "en-US", "读取状态_us", "读取状态（0=未读 1=已读）"),
            // entity.message.readstatus
            new CultureLineSeedItem("entity.message.readstatus", "ja-JP", "读取状态_jp", "读取状态（0=未读 1=已读）"),
            // entity.message.readstatus
            new CultureLineSeedItem("entity.message.readstatus", "zh-CN", "读取状态", "读取状态（0=未读 1=已读）"),
            // entity.message.readstatus
            new CultureLineSeedItem("entity.message.readstatus", "zh-HK", "读取状态_hk", "读取状态（0=未读 1=已读）"),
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
