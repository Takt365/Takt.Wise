// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.MeetingCenter
// 文件名称：TaktMeetingHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMeetingHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMeetingHeader 实体国际化翻译种子（键前缀 entity.meetingheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMeetingHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMeetingHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 meetingheader 实体翻译...", tenantCode);

        foreach (var item in GetMeetingHeaderTranslations())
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

        TaktLogger.Information("TaktMeetingHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMeetingHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.meetingheader._self / entity.meetingheader.{{field}}；ResourceGroup=MeetingCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMeetingHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.meetingheader._self
            new CultureLineSeedItem("entity.meetingheader._self", "en-US", "Meeting Header Information_us", "实体名称"),
            // entity.meetingheader._self
            new CultureLineSeedItem("entity.meetingheader._self", "ja-JP", "会议中心主信息_jp", "实体名称"),
            // entity.meetingheader._self
            new CultureLineSeedItem("entity.meetingheader._self", "zh-CN", "会议中心主信息", "实体名称"),
            // entity.meetingheader._self
            new CultureLineSeedItem("entity.meetingheader._self", "zh-HK", "会议中心主信息_hk", "实体名称"),

            // entity.meetingheader.meetingcode
            new CultureLineSeedItem("entity.meetingheader.meetingcode", "en-US", "会议编码_us", "会议编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会议编码规则生成并展示，非手输；单据类型菜单：会议中心）"),
            // entity.meetingheader.meetingcode
            new CultureLineSeedItem("entity.meetingheader.meetingcode", "ja-JP", "会议编码_jp", "会议编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会议编码规则生成并展示，非手输；单据类型菜单：会议中心）"),
            // entity.meetingheader.meetingcode
            new CultureLineSeedItem("entity.meetingheader.meetingcode", "zh-CN", "会议编码", "会议编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会议编码规则生成并展示，非手输；单据类型菜单：会议中心）"),
            // entity.meetingheader.meetingcode
            new CultureLineSeedItem("entity.meetingheader.meetingcode", "zh-HK", "会议编码_hk", "会议编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会议编码规则生成并展示，非手输；单据类型菜单：会议中心）"),

            // entity.meetingheader.meetingtitle
            new CultureLineSeedItem("entity.meetingheader.meetingtitle", "en-US", "会议标题_us", "会议标题"),
            // entity.meetingheader.meetingtitle
            new CultureLineSeedItem("entity.meetingheader.meetingtitle", "ja-JP", "会议标题_jp", "会议标题"),
            // entity.meetingheader.meetingtitle
            new CultureLineSeedItem("entity.meetingheader.meetingtitle", "zh-CN", "会议标题", "会议标题"),
            // entity.meetingheader.meetingtitle
            new CultureLineSeedItem("entity.meetingheader.meetingtitle", "zh-HK", "会议标题_hk", "会议标题"),

            // entity.meetingheader.meetingtype
            new CultureLineSeedItem("entity.meetingheader.meetingtype", "en-US", "会议类型_us", "会议类型（字典 routine_meeting_center_type；0=内部 1=外部 2=视频 3=混合）"),
            // entity.meetingheader.meetingtype
            new CultureLineSeedItem("entity.meetingheader.meetingtype", "ja-JP", "会议类型_jp", "会议类型（字典 routine_meeting_center_type；0=内部 1=外部 2=视频 3=混合）"),
            // entity.meetingheader.meetingtype
            new CultureLineSeedItem("entity.meetingheader.meetingtype", "zh-CN", "会议类型", "会议类型（字典 routine_meeting_center_type；0=内部 1=外部 2=视频 3=混合）"),
            // entity.meetingheader.meetingtype
            new CultureLineSeedItem("entity.meetingheader.meetingtype", "zh-HK", "会议类型_hk", "会议类型（字典 routine_meeting_center_type；0=内部 1=外部 2=视频 3=混合）"),

            // entity.meetingheader.starttime
            new CultureLineSeedItem("entity.meetingheader.starttime", "en-US", "开始时间_us", "开始时间"),
            // entity.meetingheader.starttime
            new CultureLineSeedItem("entity.meetingheader.starttime", "ja-JP", "开始时间_jp", "开始时间"),
            // entity.meetingheader.starttime
            new CultureLineSeedItem("entity.meetingheader.starttime", "zh-CN", "开始时间", "开始时间"),
            // entity.meetingheader.starttime
            new CultureLineSeedItem("entity.meetingheader.starttime", "zh-HK", "开始时间_hk", "开始时间"),

            // entity.meetingheader.endtime
            new CultureLineSeedItem("entity.meetingheader.endtime", "en-US", "结束时间_us", "结束时间"),
            // entity.meetingheader.endtime
            new CultureLineSeedItem("entity.meetingheader.endtime", "ja-JP", "结束时间_jp", "结束时间"),
            // entity.meetingheader.endtime
            new CultureLineSeedItem("entity.meetingheader.endtime", "zh-CN", "结束时间", "结束时间"),
            // entity.meetingheader.endtime
            new CultureLineSeedItem("entity.meetingheader.endtime", "zh-HK", "结束时间_hk", "结束时间"),

            // entity.meetingheader.location
            new CultureLineSeedItem("entity.meetingheader.location", "en-US", "会议地点_us", "会议地点（线下会议室名称或地址）"),
            // entity.meetingheader.location
            new CultureLineSeedItem("entity.meetingheader.location", "ja-JP", "会议地点_jp", "会议地点（线下会议室名称或地址）"),
            // entity.meetingheader.location
            new CultureLineSeedItem("entity.meetingheader.location", "zh-CN", "会议地点", "会议地点（线下会议室名称或地址）"),
            // entity.meetingheader.location
            new CultureLineSeedItem("entity.meetingheader.location", "zh-HK", "会议地点_hk", "会议地点（线下会议室名称或地址）"),

            // entity.meetingheader.meetinglink
            new CultureLineSeedItem("entity.meetingheader.meetinglink", "en-US", "会议链接_us", "会议链接（线上会议 URL）"),
            // entity.meetingheader.meetinglink
            new CultureLineSeedItem("entity.meetingheader.meetinglink", "ja-JP", "会议链接_jp", "会议链接（线上会议 URL）"),
            // entity.meetingheader.meetinglink
            new CultureLineSeedItem("entity.meetingheader.meetinglink", "zh-CN", "会议链接", "会议链接（线上会议 URL）"),
            // entity.meetingheader.meetinglink
            new CultureLineSeedItem("entity.meetingheader.meetinglink", "zh-HK", "会议链接_hk", "会议链接（线上会议 URL）"),

            // entity.meetingheader.meetingagenda
            new CultureLineSeedItem("entity.meetingheader.meetingagenda", "en-US", "会议议程_us", "会议议程（会前）"),
            // entity.meetingheader.meetingagenda
            new CultureLineSeedItem("entity.meetingheader.meetingagenda", "ja-JP", "会议议程_jp", "会议议程（会前）"),
            // entity.meetingheader.meetingagenda
            new CultureLineSeedItem("entity.meetingheader.meetingagenda", "zh-CN", "会议议程", "会议议程（会前）"),
            // entity.meetingheader.meetingagenda
            new CultureLineSeedItem("entity.meetingheader.meetingagenda", "zh-HK", "会议议程_hk", "会议议程（会前）"),

            // entity.meetingheader.meetingtags
            new CultureLineSeedItem("entity.meetingheader.meetingtags", "en-US", "标签_us", "标签（逗号分隔或 JSON 数组存储）"),
            // entity.meetingheader.meetingtags
            new CultureLineSeedItem("entity.meetingheader.meetingtags", "ja-JP", "标签_jp", "标签（逗号分隔或 JSON 数组存储）"),
            // entity.meetingheader.meetingtags
            new CultureLineSeedItem("entity.meetingheader.meetingtags", "zh-CN", "标签", "标签（逗号分隔或 JSON 数组存储）"),
            // entity.meetingheader.meetingtags
            new CultureLineSeedItem("entity.meetingheader.meetingtags", "zh-HK", "标签_hk", "标签（逗号分隔或 JSON 数组存储）"),

            // entity.meetingheader.organizerid
            new CultureLineSeedItem("entity.meetingheader.organizerid", "en-US", "组织人ID_us", "组织人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.meetingheader.organizerid
            new CultureLineSeedItem("entity.meetingheader.organizerid", "ja-JP", "组织人ID_jp", "组织人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.meetingheader.organizerid
            new CultureLineSeedItem("entity.meetingheader.organizerid", "zh-CN", "组织人ID", "组织人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.meetingheader.organizerid
            new CultureLineSeedItem("entity.meetingheader.organizerid", "zh-HK", "组织人ID_hk", "组织人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.meetingheader.organizername
            new CultureLineSeedItem("entity.meetingheader.organizername", "en-US", "组织人姓名_us", "组织人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.meetingheader.organizername
            new CultureLineSeedItem("entity.meetingheader.organizername", "ja-JP", "组织人姓名_jp", "组织人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.meetingheader.organizername
            new CultureLineSeedItem("entity.meetingheader.organizername", "zh-CN", "组织人姓名", "组织人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.meetingheader.organizername
            new CultureLineSeedItem("entity.meetingheader.organizername", "zh-HK", "组织人姓名_hk", "组织人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.meetingheader.deptid
            new CultureLineSeedItem("entity.meetingheader.deptid", "en-US", "主办部门ID_us", "主办部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.meetingheader.deptid
            new CultureLineSeedItem("entity.meetingheader.deptid", "ja-JP", "主办部门ID_jp", "主办部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.meetingheader.deptid
            new CultureLineSeedItem("entity.meetingheader.deptid", "zh-CN", "主办部门ID", "主办部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.meetingheader.deptid
            new CultureLineSeedItem("entity.meetingheader.deptid", "zh-HK", "主办部门ID_hk", "主办部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.meetingheader.deptname
            new CultureLineSeedItem("entity.meetingheader.deptname", "en-US", "主办部门名称_us", "主办部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.meetingheader.deptname
            new CultureLineSeedItem("entity.meetingheader.deptname", "ja-JP", "主办部门名称_jp", "主办部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.meetingheader.deptname
            new CultureLineSeedItem("entity.meetingheader.deptname", "zh-CN", "主办部门名称", "主办部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.meetingheader.deptname
            new CultureLineSeedItem("entity.meetingheader.deptname", "zh-HK", "主办部门名称_hk", "主办部门名称（冗余：按对应 Id 取主数据名称联动）"),

            // entity.meetingheader.maxattendees
            new CultureLineSeedItem("entity.meetingheader.maxattendees", "en-US", "最大参会人数_us", "最大参会人数（0 表示不限）"),
            // entity.meetingheader.maxattendees
            new CultureLineSeedItem("entity.meetingheader.maxattendees", "ja-JP", "最大参会人数_jp", "最大参会人数（0 表示不限）"),
            // entity.meetingheader.maxattendees
            new CultureLineSeedItem("entity.meetingheader.maxattendees", "zh-CN", "最大参会人数", "最大参会人数（0 表示不限）"),
            // entity.meetingheader.maxattendees
            new CultureLineSeedItem("entity.meetingheader.maxattendees", "zh-HK", "最大参会人数_hk", "最大参会人数（0 表示不限）"),

            // entity.meetingheader.reminderminutes
            new CultureLineSeedItem("entity.meetingheader.reminderminutes", "en-US", "提前提醒分钟数_us", "提前提醒分钟数（0 表示不提醒）"),
            // entity.meetingheader.reminderminutes
            new CultureLineSeedItem("entity.meetingheader.reminderminutes", "ja-JP", "提前提醒分钟数_jp", "提前提醒分钟数（0 表示不提醒）"),
            // entity.meetingheader.reminderminutes
            new CultureLineSeedItem("entity.meetingheader.reminderminutes", "zh-CN", "提前提醒分钟数", "提前提醒分钟数（0 表示不提醒）"),
            // entity.meetingheader.reminderminutes
            new CultureLineSeedItem("entity.meetingheader.reminderminutes", "zh-HK", "提前提醒分钟数_hk", "提前提醒分钟数（0 表示不提醒）"),

            // entity.meetingheader.meetingroomid
            new CultureLineSeedItem("entity.meetingheader.meetingroomid", "en-US", "会议室ID_us", "会议室 ID（选项 TaktMeetingRooms/options；DictValue=Id）"),
            // entity.meetingheader.meetingroomid
            new CultureLineSeedItem("entity.meetingheader.meetingroomid", "ja-JP", "会议室ID_jp", "会议室 ID（选项 TaktMeetingRooms/options；DictValue=Id）"),
            // entity.meetingheader.meetingroomid
            new CultureLineSeedItem("entity.meetingheader.meetingroomid", "zh-CN", "会议室ID", "会议室 ID（选项 TaktMeetingRooms/options；DictValue=Id）"),
            // entity.meetingheader.meetingroomid
            new CultureLineSeedItem("entity.meetingheader.meetingroomid", "zh-HK", "会议室ID_hk", "会议室 ID（选项 TaktMeetingRooms/options；DictValue=Id）"),

            // entity.meetingheader.meetingroomname
            new CultureLineSeedItem("entity.meetingheader.meetingroomname", "en-US", "会议室名称_us", "会议室名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.meetingheader.meetingroomname
            new CultureLineSeedItem("entity.meetingheader.meetingroomname", "ja-JP", "会议室名称_jp", "会议室名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.meetingheader.meetingroomname
            new CultureLineSeedItem("entity.meetingheader.meetingroomname", "zh-CN", "会议室名称", "会议室名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.meetingheader.meetingroomname
            new CultureLineSeedItem("entity.meetingheader.meetingroomname", "zh-HK", "会议室名称_hk", "会议室名称（冗余：按对应 Id 取主数据名称联动）"),

            // entity.meetingheader.meetingstatus
            new CultureLineSeedItem("entity.meetingheader.meetingstatus", "en-US", "会议状态_us", "会议状态（字典 routine_meeting_center_status；0=草稿 1=已排期 2=进行中 3=已结束 4=已取消）"),
            // entity.meetingheader.meetingstatus
            new CultureLineSeedItem("entity.meetingheader.meetingstatus", "ja-JP", "会议状态_jp", "会议状态（字典 routine_meeting_center_status；0=草稿 1=已排期 2=进行中 3=已结束 4=已取消）"),
            // entity.meetingheader.meetingstatus
            new CultureLineSeedItem("entity.meetingheader.meetingstatus", "zh-CN", "会议状态", "会议状态（字典 routine_meeting_center_status；0=草稿 1=已排期 2=进行中 3=已结束 4=已取消）"),
            // entity.meetingheader.meetingstatus
            new CultureLineSeedItem("entity.meetingheader.meetingstatus", "zh-HK", "会议状态_hk", "会议状态（字典 routine_meeting_center_status；0=草稿 1=已排期 2=进行中 3=已结束 4=已取消）"),

            // entity.meetingheader.attendees
            new CultureLineSeedItem("entity.meetingheader.attendees", "en-US", "参与人列表_us", "参与人列表（主子表关系）"),
            // entity.meetingheader.attendees
            new CultureLineSeedItem("entity.meetingheader.attendees", "ja-JP", "参与人列表_jp", "参与人列表（主子表关系）"),
            // entity.meetingheader.attendees
            new CultureLineSeedItem("entity.meetingheader.attendees", "zh-CN", "参与人列表", "参与人列表（主子表关系）"),
            // entity.meetingheader.attendees
            new CultureLineSeedItem("entity.meetingheader.attendees", "zh-HK", "参与人列表_hk", "参与人列表（主子表关系）"),

            // entity.meetingheader.minutes
            new CultureLineSeedItem("entity.meetingheader.minutes", "en-US", "会议纪要列表_us", "会议纪要列表（主子表关系）"),
            // entity.meetingheader.minutes
            new CultureLineSeedItem("entity.meetingheader.minutes", "ja-JP", "会议纪要列表_jp", "会议纪要列表（主子表关系）"),
            // entity.meetingheader.minutes
            new CultureLineSeedItem("entity.meetingheader.minutes", "zh-CN", "会议纪要列表", "会议纪要列表（主子表关系）"),
            // entity.meetingheader.minutes
            new CultureLineSeedItem("entity.meetingheader.minutes", "zh-HK", "会议纪要列表_hk", "会议纪要列表（主子表关系）"),

            // entity.meetingheader.notifications
            new CultureLineSeedItem("entity.meetingheader.notifications", "en-US", "会议通知投递记录_us", "会议通知投递记录（主子表关系）"),
            // entity.meetingheader.notifications
            new CultureLineSeedItem("entity.meetingheader.notifications", "ja-JP", "会议通知投递记录_jp", "会议通知投递记录（主子表关系）"),
            // entity.meetingheader.notifications
            new CultureLineSeedItem("entity.meetingheader.notifications", "zh-CN", "会议通知投递记录", "会议通知投递记录（主子表关系）"),
            // entity.meetingheader.notifications
            new CultureLineSeedItem("entity.meetingheader.notifications", "zh-HK", "会议通知投递记录_hk", "会议通知投递记录（主子表关系）"),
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
