// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Maintenance
// 文件名称：TaktMaintenanceTicketLaborI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMaintenanceTicketLabor 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Maintenance;

/// <summary>
/// TaktMaintenanceTicketLabor 实体国际化翻译种子（键前缀 entity.maintenanceticketlabor.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMaintenanceTicketLaborI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMaintenanceTicketLabor 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 maintenanceticketlabor 实体翻译...", tenantCode);

        foreach (var item in GetMaintenanceTicketLaborTranslations())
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

        TaktLogger.Information("TaktMaintenanceTicketLabor 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMaintenanceTicketLabor 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.maintenanceticketlabor._self / entity.maintenanceticketlabor.{{field}}；ResourceGroup=Maintenance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMaintenanceTicketLaborTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.maintenanceticketlabor._self
            new CultureLineSeedItem("entity.maintenanceticketlabor._self", "en-US", "Maintenance Ticket Labor Information_us", "实体名称"),
            // entity.maintenanceticketlabor._self
            new CultureLineSeedItem("entity.maintenanceticketlabor._self", "ja-JP", "维护工单报工明细信息_jp", "实体名称"),
            // entity.maintenanceticketlabor._self
            new CultureLineSeedItem("entity.maintenanceticketlabor._self", "zh-CN", "维护工单报工明细信息", "实体名称"),
            // entity.maintenanceticketlabor._self
            new CultureLineSeedItem("entity.maintenanceticketlabor._self", "zh-HK", "维护工单报工明细信息_hk", "实体名称"),

            // entity.maintenanceticketlabor.maintenanceticketheaderid
            new CultureLineSeedItem("entity.maintenanceticketlabor.maintenanceticketheaderid", "en-US", "维护工单ID_us", "维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketlabor.maintenanceticketheaderid
            new CultureLineSeedItem("entity.maintenanceticketlabor.maintenanceticketheaderid", "ja-JP", "维护工单ID_jp", "维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketlabor.maintenanceticketheaderid
            new CultureLineSeedItem("entity.maintenanceticketlabor.maintenanceticketheaderid", "zh-CN", "维护工单ID", "维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketlabor.maintenanceticketheaderid
            new CultureLineSeedItem("entity.maintenanceticketlabor.maintenanceticketheaderid", "zh-HK", "维护工单ID_hk", "维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）"),

            // entity.maintenanceticketlabor.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketlabor.ticketcode", "en-US", "维护工单号_us", "维护工单号（冗余）"),
            // entity.maintenanceticketlabor.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketlabor.ticketcode", "ja-JP", "维护工单号_jp", "维护工单号（冗余）"),
            // entity.maintenanceticketlabor.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketlabor.ticketcode", "zh-CN", "维护工单号", "维护工单号（冗余）"),
            // entity.maintenanceticketlabor.ticketcode
            new CultureLineSeedItem("entity.maintenanceticketlabor.ticketcode", "zh-HK", "维护工单号_hk", "维护工单号（冗余）"),

            // entity.maintenanceticketlabor.linenumber
            new CultureLineSeedItem("entity.maintenanceticketlabor.linenumber", "en-US", "行号_us", "行号（步长10：10/20/30…）"),
            // entity.maintenanceticketlabor.linenumber
            new CultureLineSeedItem("entity.maintenanceticketlabor.linenumber", "ja-JP", "行号_jp", "行号（步长10：10/20/30…）"),
            // entity.maintenanceticketlabor.linenumber
            new CultureLineSeedItem("entity.maintenanceticketlabor.linenumber", "zh-CN", "行号", "行号（步长10：10/20/30…）"),
            // entity.maintenanceticketlabor.linenumber
            new CultureLineSeedItem("entity.maintenanceticketlabor.linenumber", "zh-HK", "行号_hk", "行号（步长10：10/20/30…）"),

            // entity.maintenanceticketlabor.employeeid
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeeid", "en-US", "员工ID_us", "员工ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketlabor.employeeid
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeeid", "ja-JP", "员工ID_jp", "员工ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketlabor.employeeid
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeeid", "zh-CN", "员工ID", "员工ID（序列化为string以避免Javascript精度问题）"),
            // entity.maintenanceticketlabor.employeeid
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeeid", "zh-HK", "员工ID_hk", "员工ID（序列化为string以避免Javascript精度问题）"),

            // entity.maintenanceticketlabor.employeecode
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeecode", "en-US", "员工编码_us", "员工编码"),
            // entity.maintenanceticketlabor.employeecode
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeecode", "ja-JP", "员工编码_jp", "员工编码"),
            // entity.maintenanceticketlabor.employeecode
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeecode", "zh-CN", "员工编码", "员工编码"),
            // entity.maintenanceticketlabor.employeecode
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeecode", "zh-HK", "员工编码_hk", "员工编码"),

            // entity.maintenanceticketlabor.employeename
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeename", "en-US", "员工姓名_us", "员工姓名（冗余）"),
            // entity.maintenanceticketlabor.employeename
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeename", "ja-JP", "员工姓名_jp", "员工姓名（冗余）"),
            // entity.maintenanceticketlabor.employeename
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeename", "zh-CN", "员工姓名", "员工姓名（冗余）"),
            // entity.maintenanceticketlabor.employeename
            new CultureLineSeedItem("entity.maintenanceticketlabor.employeename", "zh-HK", "员工姓名_hk", "员工姓名（冗余）"),

            // entity.maintenanceticketlabor.workdate
            new CultureLineSeedItem("entity.maintenanceticketlabor.workdate", "en-US", "报工日期_us", "报工日期"),
            // entity.maintenanceticketlabor.workdate
            new CultureLineSeedItem("entity.maintenanceticketlabor.workdate", "ja-JP", "报工日期_jp", "报工日期"),
            // entity.maintenanceticketlabor.workdate
            new CultureLineSeedItem("entity.maintenanceticketlabor.workdate", "zh-CN", "报工日期", "报工日期"),
            // entity.maintenanceticketlabor.workdate
            new CultureLineSeedItem("entity.maintenanceticketlabor.workdate", "zh-HK", "报工日期_hk", "报工日期"),

            // entity.maintenanceticketlabor.starttime
            new CultureLineSeedItem("entity.maintenanceticketlabor.starttime", "en-US", "开始时间_us", "开始时间"),
            // entity.maintenanceticketlabor.starttime
            new CultureLineSeedItem("entity.maintenanceticketlabor.starttime", "ja-JP", "开始时间_jp", "开始时间"),
            // entity.maintenanceticketlabor.starttime
            new CultureLineSeedItem("entity.maintenanceticketlabor.starttime", "zh-CN", "开始时间", "开始时间"),
            // entity.maintenanceticketlabor.starttime
            new CultureLineSeedItem("entity.maintenanceticketlabor.starttime", "zh-HK", "开始时间_hk", "开始时间"),

            // entity.maintenanceticketlabor.endtime
            new CultureLineSeedItem("entity.maintenanceticketlabor.endtime", "en-US", "结束时间_us", "结束时间"),
            // entity.maintenanceticketlabor.endtime
            new CultureLineSeedItem("entity.maintenanceticketlabor.endtime", "ja-JP", "结束时间_jp", "结束时间"),
            // entity.maintenanceticketlabor.endtime
            new CultureLineSeedItem("entity.maintenanceticketlabor.endtime", "zh-CN", "结束时间", "结束时间"),
            // entity.maintenanceticketlabor.endtime
            new CultureLineSeedItem("entity.maintenanceticketlabor.endtime", "zh-HK", "结束时间_hk", "结束时间"),

            // entity.maintenanceticketlabor.workhours
            new CultureLineSeedItem("entity.maintenanceticketlabor.workhours", "en-US", "工时_us", "工时（小时）"),
            // entity.maintenanceticketlabor.workhours
            new CultureLineSeedItem("entity.maintenanceticketlabor.workhours", "ja-JP", "工时_jp", "工时（小时）"),
            // entity.maintenanceticketlabor.workhours
            new CultureLineSeedItem("entity.maintenanceticketlabor.workhours", "zh-CN", "工时", "工时（小时）"),
            // entity.maintenanceticketlabor.workhours
            new CultureLineSeedItem("entity.maintenanceticketlabor.workhours", "zh-HK", "工时_hk", "工时（小时）"),

            // entity.maintenanceticketlabor.hourlyrate
            new CultureLineSeedItem("entity.maintenanceticketlabor.hourlyrate", "en-US", "小时费率_us", "小时费率"),
            // entity.maintenanceticketlabor.hourlyrate
            new CultureLineSeedItem("entity.maintenanceticketlabor.hourlyrate", "ja-JP", "小时费率_jp", "小时费率"),
            // entity.maintenanceticketlabor.hourlyrate
            new CultureLineSeedItem("entity.maintenanceticketlabor.hourlyrate", "zh-CN", "小时费率", "小时费率"),
            // entity.maintenanceticketlabor.hourlyrate
            new CultureLineSeedItem("entity.maintenanceticketlabor.hourlyrate", "zh-HK", "小时费率_hk", "小时费率"),

            // entity.maintenanceticketlabor.laborcost
            new CultureLineSeedItem("entity.maintenanceticketlabor.laborcost", "en-US", "人工成本_us", "人工成本"),
            // entity.maintenanceticketlabor.laborcost
            new CultureLineSeedItem("entity.maintenanceticketlabor.laborcost", "ja-JP", "人工成本_jp", "人工成本"),
            // entity.maintenanceticketlabor.laborcost
            new CultureLineSeedItem("entity.maintenanceticketlabor.laborcost", "zh-CN", "人工成本", "人工成本"),
            // entity.maintenanceticketlabor.laborcost
            new CultureLineSeedItem("entity.maintenanceticketlabor.laborcost", "zh-HK", "人工成本_hk", "人工成本"),

            // entity.maintenanceticketlabor.operationdescription
            new CultureLineSeedItem("entity.maintenanceticketlabor.operationdescription", "en-US", "作业描述_us", "作业描述"),
            // entity.maintenanceticketlabor.operationdescription
            new CultureLineSeedItem("entity.maintenanceticketlabor.operationdescription", "ja-JP", "作业描述_jp", "作业描述"),
            // entity.maintenanceticketlabor.operationdescription
            new CultureLineSeedItem("entity.maintenanceticketlabor.operationdescription", "zh-CN", "作业描述", "作业描述"),
            // entity.maintenanceticketlabor.operationdescription
            new CultureLineSeedItem("entity.maintenanceticketlabor.operationdescription", "zh-HK", "作业描述_hk", "作业描述"),

            // entity.maintenanceticketlabor.confirmationstatus
            new CultureLineSeedItem("entity.maintenanceticketlabor.confirmationstatus", "en-US", "报工确认状态_us", "报工确认状态（0=待确认，1=已确认）"),
            // entity.maintenanceticketlabor.confirmationstatus
            new CultureLineSeedItem("entity.maintenanceticketlabor.confirmationstatus", "ja-JP", "报工确认状态_jp", "报工确认状态（0=待确认，1=已确认）"),
            // entity.maintenanceticketlabor.confirmationstatus
            new CultureLineSeedItem("entity.maintenanceticketlabor.confirmationstatus", "zh-CN", "报工确认状态", "报工确认状态（0=待确认，1=已确认）"),
            // entity.maintenanceticketlabor.confirmationstatus
            new CultureLineSeedItem("entity.maintenanceticketlabor.confirmationstatus", "zh-HK", "报工确认状态_hk", "报工确认状态（0=待确认，1=已确认）"),

            // entity.maintenanceticketlabor.confirmedat
            new CultureLineSeedItem("entity.maintenanceticketlabor.confirmedat", "en-US", "确认时间_us", "确认时间"),
            // entity.maintenanceticketlabor.confirmedat
            new CultureLineSeedItem("entity.maintenanceticketlabor.confirmedat", "ja-JP", "确认时间_jp", "确认时间"),
            // entity.maintenanceticketlabor.confirmedat
            new CultureLineSeedItem("entity.maintenanceticketlabor.confirmedat", "zh-CN", "确认时间", "确认时间"),
            // entity.maintenanceticketlabor.confirmedat
            new CultureLineSeedItem("entity.maintenanceticketlabor.confirmedat", "zh-HK", "确认时间_hk", "确认时间"),

            // entity.maintenanceticketlabor.isobsolete
            new CultureLineSeedItem("entity.maintenanceticketlabor.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.maintenanceticketlabor.isobsolete
            new CultureLineSeedItem("entity.maintenanceticketlabor.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.maintenanceticketlabor.isobsolete
            new CultureLineSeedItem("entity.maintenanceticketlabor.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.maintenanceticketlabor.isobsolete
            new CultureLineSeedItem("entity.maintenanceticketlabor.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.maintenanceticketlabor.maintenanceticketheader
            new CultureLineSeedItem("entity.maintenanceticketlabor.maintenanceticketheader", "en-US", "维护工单_us", "维护工单（主表）"),
            // entity.maintenanceticketlabor.maintenanceticketheader
            new CultureLineSeedItem("entity.maintenanceticketlabor.maintenanceticketheader", "ja-JP", "维护工单_jp", "维护工单（主表）"),
            // entity.maintenanceticketlabor.maintenanceticketheader
            new CultureLineSeedItem("entity.maintenanceticketlabor.maintenanceticketheader", "zh-CN", "维护工单", "维护工单（主表）"),
            // entity.maintenanceticketlabor.maintenanceticketheader
            new CultureLineSeedItem("entity.maintenanceticketlabor.maintenanceticketheader", "zh-HK", "维护工单_hk", "维护工单（主表）"),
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
        cultureLine.ResourceGroup = "Maintenance";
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
