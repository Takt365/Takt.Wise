// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleChangeI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktApsScheduleChange 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps;

/// <summary>
/// TaktApsScheduleChange 实体国际化翻译种子（键前缀 entity.apsschedulechange.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktApsScheduleChangeI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktApsScheduleChange 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 apsschedulechange 实体翻译...", tenantCode);

        foreach (var item in GetApsScheduleChangeTranslations())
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

        TaktLogger.Information("TaktApsScheduleChange 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktApsScheduleChange 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.apsschedulechange._self / entity.apsschedulechange.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetApsScheduleChangeTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.apsschedulechange._self
            new CultureLineSeedItem("entity.apsschedulechange._self", "en-US", "Aps Schedule Change Information_us", "实体名称"),
            // entity.apsschedulechange._self
            new CultureLineSeedItem("entity.apsschedulechange._self", "ja-JP", "APS 排程变更履历信息_jp", "实体名称"),
            // entity.apsschedulechange._self
            new CultureLineSeedItem("entity.apsschedulechange._self", "zh-CN", "APS 排程变更履历信息", "实体名称"),
            // entity.apsschedulechange._self
            new CultureLineSeedItem("entity.apsschedulechange._self", "zh-HK", "APS 排程变更履历信息_hk", "实体名称"),

            // entity.apsschedulechange.apsscheduleheaderid
            new CultureLineSeedItem("entity.apsschedulechange.apsscheduleheaderid", "en-US", "APS排程ID_us", "调整已有明细的数量、时间或优先级"),
            // entity.apsschedulechange.apsscheduleheaderid
            new CultureLineSeedItem("entity.apsschedulechange.apsscheduleheaderid", "ja-JP", "APS排程ID_jp", "调整已有明细的数量、时间或优先级"),
            // entity.apsschedulechange.apsscheduleheaderid
            new CultureLineSeedItem("entity.apsschedulechange.apsscheduleheaderid", "zh-CN", "APS排程ID", "调整已有明细的数量、时间或优先级"),
            // entity.apsschedulechange.apsscheduleheaderid
            new CultureLineSeedItem("entity.apsschedulechange.apsscheduleheaderid", "zh-HK", "APS排程ID_hk", "调整已有明细的数量、时间或优先级"),

            // entity.apsschedulechange.apsschedulelineid
            new CultureLineSeedItem("entity.apsschedulechange.apsschedulelineid", "en-US", "APS排程明细ID_us", "APS 排程明细 ID（插单在审批通过前为 0）"),
            // entity.apsschedulechange.apsschedulelineid
            new CultureLineSeedItem("entity.apsschedulechange.apsschedulelineid", "ja-JP", "APS排程明细ID_jp", "APS 排程明细 ID（插单在审批通过前为 0）"),
            // entity.apsschedulechange.apsschedulelineid
            new CultureLineSeedItem("entity.apsschedulechange.apsschedulelineid", "zh-CN", "APS排程明细ID", "APS 排程明细 ID（插单在审批通过前为 0）"),
            // entity.apsschedulechange.apsschedulelineid
            new CultureLineSeedItem("entity.apsschedulechange.apsschedulelineid", "zh-HK", "APS排程明细ID_hk", "APS 排程明细 ID（插单在审批通过前为 0）"),

            // entity.apsschedulechange.apsschedulecode
            new CultureLineSeedItem("entity.apsschedulechange.apsschedulecode", "en-US", "排程编码_us", "排程编码（冗余：与主表排程编码一致，Length=50）"),
            // entity.apsschedulechange.apsschedulecode
            new CultureLineSeedItem("entity.apsschedulechange.apsschedulecode", "ja-JP", "排程编码_jp", "排程编码（冗余：与主表排程编码一致，Length=50）"),
            // entity.apsschedulechange.apsschedulecode
            new CultureLineSeedItem("entity.apsschedulechange.apsschedulecode", "zh-CN", "排程编码", "排程编码（冗余：与主表排程编码一致，Length=50）"),
            // entity.apsschedulechange.apsschedulecode
            new CultureLineSeedItem("entity.apsschedulechange.apsschedulecode", "zh-HK", "排程编码_hk", "排程编码（冗余：与主表排程编码一致，Length=50）"),

            // entity.apsschedulechange.changekind
            new CultureLineSeedItem("entity.apsschedulechange.changekind", "en-US", "变更类型_us", "变更类型（1=调整 2=插单 3=移除）"),
            // entity.apsschedulechange.changekind
            new CultureLineSeedItem("entity.apsschedulechange.changekind", "ja-JP", "变更类型_jp", "变更类型（1=调整 2=插单 3=移除）"),
            // entity.apsschedulechange.changekind
            new CultureLineSeedItem("entity.apsschedulechange.changekind", "zh-CN", "变更类型", "变更类型（1=调整 2=插单 3=移除）"),
            // entity.apsschedulechange.changekind
            new CultureLineSeedItem("entity.apsschedulechange.changekind", "zh-HK", "变更类型_hk", "变更类型（1=调整 2=插单 3=移除）"),

            // entity.apsschedulechange.previousversionno
            new CultureLineSeedItem("entity.apsschedulechange.previousversionno", "en-US", "变更前版本号_us", "变更前版本号"),
            // entity.apsschedulechange.previousversionno
            new CultureLineSeedItem("entity.apsschedulechange.previousversionno", "ja-JP", "变更前版本号_jp", "变更前版本号"),
            // entity.apsschedulechange.previousversionno
            new CultureLineSeedItem("entity.apsschedulechange.previousversionno", "zh-CN", "变更前版本号", "变更前版本号"),
            // entity.apsschedulechange.previousversionno
            new CultureLineSeedItem("entity.apsschedulechange.previousversionno", "zh-HK", "变更前版本号_hk", "变更前版本号"),

            // entity.apsschedulechange.scheduleversionno
            new CultureLineSeedItem("entity.apsschedulechange.scheduleversionno", "en-US", "变更后版本号_us", "变更后版本号（审批通过后写入主表）"),
            // entity.apsschedulechange.scheduleversionno
            new CultureLineSeedItem("entity.apsschedulechange.scheduleversionno", "ja-JP", "变更后版本号_jp", "变更后版本号（审批通过后写入主表）"),
            // entity.apsschedulechange.scheduleversionno
            new CultureLineSeedItem("entity.apsschedulechange.scheduleversionno", "zh-CN", "变更后版本号", "变更后版本号（审批通过后写入主表）"),
            // entity.apsschedulechange.scheduleversionno
            new CultureLineSeedItem("entity.apsschedulechange.scheduleversionno", "zh-HK", "变更后版本号_hk", "变更后版本号（审批通过后写入主表）"),

            // entity.apsschedulechange.workordercode
            new CultureLineSeedItem("entity.apsschedulechange.workordercode", "en-US", "生产工单编码_us", "生产工单编码"),
            // entity.apsschedulechange.workordercode
            new CultureLineSeedItem("entity.apsschedulechange.workordercode", "ja-JP", "生产工单编码_jp", "生产工单编码"),
            // entity.apsschedulechange.workordercode
            new CultureLineSeedItem("entity.apsschedulechange.workordercode", "zh-CN", "生产工单编码", "生产工单编码"),
            // entity.apsschedulechange.workordercode
            new CultureLineSeedItem("entity.apsschedulechange.workordercode", "zh-HK", "生产工单编码_hk", "生产工单编码"),

            // entity.apsschedulechange.productcode
            new CultureLineSeedItem("entity.apsschedulechange.productcode", "en-US", "产品编码_us", "产品编码（与排程明细产品编码一致，Length=50）"),
            // entity.apsschedulechange.productcode
            new CultureLineSeedItem("entity.apsschedulechange.productcode", "ja-JP", "产品编码_jp", "产品编码（与排程明细产品编码一致，Length=50）"),
            // entity.apsschedulechange.productcode
            new CultureLineSeedItem("entity.apsschedulechange.productcode", "zh-CN", "产品编码", "产品编码（与排程明细产品编码一致，Length=50）"),
            // entity.apsschedulechange.productcode
            new CultureLineSeedItem("entity.apsschedulechange.productcode", "zh-HK", "产品编码_hk", "产品编码（与排程明细产品编码一致，Length=50）"),

            // entity.apsschedulechange.productname
            new CultureLineSeedItem("entity.apsschedulechange.productname", "en-US", "产品名称_us", "产品名称（与排程明细产品名称一致，Length=200）"),
            // entity.apsschedulechange.productname
            new CultureLineSeedItem("entity.apsschedulechange.productname", "ja-JP", "产品名称_jp", "产品名称（与排程明细产品名称一致，Length=200）"),
            // entity.apsschedulechange.productname
            new CultureLineSeedItem("entity.apsschedulechange.productname", "zh-CN", "产品名称", "产品名称（与排程明细产品名称一致，Length=200）"),
            // entity.apsschedulechange.productname
            new CultureLineSeedItem("entity.apsschedulechange.productname", "zh-HK", "产品名称_hk", "产品名称（与排程明细产品名称一致，Length=200）"),

            // entity.apsschedulechange.processcode
            new CultureLineSeedItem("entity.apsschedulechange.processcode", "en-US", "工序编码_us", "工序编码"),
            // entity.apsschedulechange.processcode
            new CultureLineSeedItem("entity.apsschedulechange.processcode", "ja-JP", "工序编码_jp", "工序编码"),
            // entity.apsschedulechange.processcode
            new CultureLineSeedItem("entity.apsschedulechange.processcode", "zh-CN", "工序编码", "工序编码"),
            // entity.apsschedulechange.processcode
            new CultureLineSeedItem("entity.apsschedulechange.processcode", "zh-HK", "工序编码_hk", "工序编码"),

            // entity.apsschedulechange.processname
            new CultureLineSeedItem("entity.apsschedulechange.processname", "en-US", "工序名称_us", "工序名称"),
            // entity.apsschedulechange.processname
            new CultureLineSeedItem("entity.apsschedulechange.processname", "ja-JP", "工序名称_jp", "工序名称"),
            // entity.apsschedulechange.processname
            new CultureLineSeedItem("entity.apsschedulechange.processname", "zh-CN", "工序名称", "工序名称"),
            // entity.apsschedulechange.processname
            new CultureLineSeedItem("entity.apsschedulechange.processname", "zh-HK", "工序名称_hk", "工序名称"),

            // entity.apsschedulechange.previousquantity
            new CultureLineSeedItem("entity.apsschedulechange.previousquantity", "en-US", "变更前数量_us", "变更前数量"),
            // entity.apsschedulechange.previousquantity
            new CultureLineSeedItem("entity.apsschedulechange.previousquantity", "ja-JP", "变更前数量_jp", "变更前数量"),
            // entity.apsschedulechange.previousquantity
            new CultureLineSeedItem("entity.apsschedulechange.previousquantity", "zh-CN", "变更前数量", "变更前数量"),
            // entity.apsschedulechange.previousquantity
            new CultureLineSeedItem("entity.apsschedulechange.previousquantity", "zh-HK", "变更前数量_hk", "变更前数量"),

            // entity.apsschedulechange.planquantity
            new CultureLineSeedItem("entity.apsschedulechange.planquantity", "en-US", "变更后数量_us", "变更后数量"),
            // entity.apsschedulechange.planquantity
            new CultureLineSeedItem("entity.apsschedulechange.planquantity", "ja-JP", "变更后数量_jp", "变更后数量"),
            // entity.apsschedulechange.planquantity
            new CultureLineSeedItem("entity.apsschedulechange.planquantity", "zh-CN", "变更后数量", "变更后数量"),
            // entity.apsschedulechange.planquantity
            new CultureLineSeedItem("entity.apsschedulechange.planquantity", "zh-HK", "变更后数量_hk", "变更后数量"),

            // entity.apsschedulechange.previousplanstarttime
            new CultureLineSeedItem("entity.apsschedulechange.previousplanstarttime", "en-US", "变更前计划开始时间_us", "变更前计划开始时间"),
            // entity.apsschedulechange.previousplanstarttime
            new CultureLineSeedItem("entity.apsschedulechange.previousplanstarttime", "ja-JP", "变更前计划开始时间_jp", "变更前计划开始时间"),
            // entity.apsschedulechange.previousplanstarttime
            new CultureLineSeedItem("entity.apsschedulechange.previousplanstarttime", "zh-CN", "变更前计划开始时间", "变更前计划开始时间"),
            // entity.apsschedulechange.previousplanstarttime
            new CultureLineSeedItem("entity.apsschedulechange.previousplanstarttime", "zh-HK", "变更前计划开始时间_hk", "变更前计划开始时间"),

            // entity.apsschedulechange.planstarttime
            new CultureLineSeedItem("entity.apsschedulechange.planstarttime", "en-US", "变更后计划开始时间_us", "变更后计划开始时间"),
            // entity.apsschedulechange.planstarttime
            new CultureLineSeedItem("entity.apsschedulechange.planstarttime", "ja-JP", "变更后计划开始时间_jp", "变更后计划开始时间"),
            // entity.apsschedulechange.planstarttime
            new CultureLineSeedItem("entity.apsschedulechange.planstarttime", "zh-CN", "变更后计划开始时间", "变更后计划开始时间"),
            // entity.apsschedulechange.planstarttime
            new CultureLineSeedItem("entity.apsschedulechange.planstarttime", "zh-HK", "变更后计划开始时间_hk", "变更后计划开始时间"),

            // entity.apsschedulechange.previousplanendtime
            new CultureLineSeedItem("entity.apsschedulechange.previousplanendtime", "en-US", "变更前计划结束时间_us", "变更前计划结束时间"),
            // entity.apsschedulechange.previousplanendtime
            new CultureLineSeedItem("entity.apsschedulechange.previousplanendtime", "ja-JP", "变更前计划结束时间_jp", "变更前计划结束时间"),
            // entity.apsschedulechange.previousplanendtime
            new CultureLineSeedItem("entity.apsschedulechange.previousplanendtime", "zh-CN", "变更前计划结束时间", "变更前计划结束时间"),
            // entity.apsschedulechange.previousplanendtime
            new CultureLineSeedItem("entity.apsschedulechange.previousplanendtime", "zh-HK", "变更前计划结束时间_hk", "变更前计划结束时间"),

            // entity.apsschedulechange.planendtime
            new CultureLineSeedItem("entity.apsschedulechange.planendtime", "en-US", "变更后计划结束时间_us", "变更后计划结束时间"),
            // entity.apsschedulechange.planendtime
            new CultureLineSeedItem("entity.apsschedulechange.planendtime", "ja-JP", "变更后计划结束时间_jp", "变更后计划结束时间"),
            // entity.apsschedulechange.planendtime
            new CultureLineSeedItem("entity.apsschedulechange.planendtime", "zh-CN", "变更后计划结束时间", "变更后计划结束时间"),
            // entity.apsschedulechange.planendtime
            new CultureLineSeedItem("entity.apsschedulechange.planendtime", "zh-HK", "变更后计划结束时间_hk", "变更后计划结束时间"),

            // entity.apsschedulechange.previouspriority
            new CultureLineSeedItem("entity.apsschedulechange.previouspriority", "en-US", "变更前优先级_us", "变更前优先级（0=普通 1=紧急 2=特急）"),
            // entity.apsschedulechange.previouspriority
            new CultureLineSeedItem("entity.apsschedulechange.previouspriority", "ja-JP", "变更前优先级_jp", "变更前优先级（0=普通 1=紧急 2=特急）"),
            // entity.apsschedulechange.previouspriority
            new CultureLineSeedItem("entity.apsschedulechange.previouspriority", "zh-CN", "变更前优先级", "变更前优先级（0=普通 1=紧急 2=特急）"),
            // entity.apsschedulechange.previouspriority
            new CultureLineSeedItem("entity.apsschedulechange.previouspriority", "zh-HK", "变更前优先级_hk", "变更前优先级（0=普通 1=紧急 2=特急）"),

            // entity.apsschedulechange.priority
            new CultureLineSeedItem("entity.apsschedulechange.priority", "en-US", "变更后优先级_us", "变更后优先级（0=普通 1=紧急 2=特急）"),
            // entity.apsschedulechange.priority
            new CultureLineSeedItem("entity.apsschedulechange.priority", "ja-JP", "变更后优先级_jp", "变更后优先级（0=普通 1=紧急 2=特急）"),
            // entity.apsschedulechange.priority
            new CultureLineSeedItem("entity.apsschedulechange.priority", "zh-CN", "变更后优先级", "变更后优先级（0=普通 1=紧急 2=特急）"),
            // entity.apsschedulechange.priority
            new CultureLineSeedItem("entity.apsschedulechange.priority", "zh-HK", "变更后优先级_hk", "变更后优先级（0=普通 1=紧急 2=特急）"),

            // entity.apsschedulechange.changereason
            new CultureLineSeedItem("entity.apsschedulechange.changereason", "en-US", "变更理由_us", "变更理由（必填；须为说明原因的文字，Length=200）"),
            // entity.apsschedulechange.changereason
            new CultureLineSeedItem("entity.apsschedulechange.changereason", "ja-JP", "变更理由_jp", "变更理由（必填；须为说明原因的文字，Length=200）"),
            // entity.apsschedulechange.changereason
            new CultureLineSeedItem("entity.apsschedulechange.changereason", "zh-CN", "变更理由", "变更理由（必填；须为说明原因的文字，Length=200）"),
            // entity.apsschedulechange.changereason
            new CultureLineSeedItem("entity.apsschedulechange.changereason", "zh-HK", "变更理由_hk", "变更理由（必填；须为说明原因的文字，Length=200）"),

            // entity.apsschedulechange.impactdescription
            new CultureLineSeedItem("entity.apsschedulechange.impactdescription", "en-US", "可能影响_us", "可能影响（必填；须说明对交期、产能或在制的影响，与变更理由不能相同；Length=500）"),
            // entity.apsschedulechange.impactdescription
            new CultureLineSeedItem("entity.apsschedulechange.impactdescription", "ja-JP", "可能影响_jp", "可能影响（必填；须说明对交期、产能或在制的影响，与变更理由不能相同；Length=500）"),
            // entity.apsschedulechange.impactdescription
            new CultureLineSeedItem("entity.apsschedulechange.impactdescription", "zh-CN", "可能影响", "可能影响（必填；须说明对交期、产能或在制的影响，与变更理由不能相同；Length=500）"),
            // entity.apsschedulechange.impactdescription
            new CultureLineSeedItem("entity.apsschedulechange.impactdescription", "zh-HK", "可能影响_hk", "可能影响（必填；须说明对交期、产能或在制的影响，与变更理由不能相同；Length=500）"),

            // entity.apsschedulechange.changedby
            new CultureLineSeedItem("entity.apsschedulechange.changedby", "en-US", "变更人ID_us", "变更人（当前登录用户）"),
            // entity.apsschedulechange.changedby
            new CultureLineSeedItem("entity.apsschedulechange.changedby", "ja-JP", "变更人ID_jp", "变更人（当前登录用户）"),
            // entity.apsschedulechange.changedby
            new CultureLineSeedItem("entity.apsschedulechange.changedby", "zh-CN", "变更人ID", "变更人（当前登录用户）"),
            // entity.apsschedulechange.changedby
            new CultureLineSeedItem("entity.apsschedulechange.changedby", "zh-HK", "变更人ID_hk", "变更人（当前登录用户）"),

            // entity.apsschedulechange.changedbyname
            new CultureLineSeedItem("entity.apsschedulechange.changedbyname", "en-US", "变更人姓名_us", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
            // entity.apsschedulechange.changedbyname
            new CultureLineSeedItem("entity.apsschedulechange.changedbyname", "ja-JP", "变更人姓名_jp", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
            // entity.apsschedulechange.changedbyname
            new CultureLineSeedItem("entity.apsschedulechange.changedbyname", "zh-CN", "变更人姓名", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
            // entity.apsschedulechange.changedbyname
            new CultureLineSeedItem("entity.apsschedulechange.changedbyname", "zh-HK", "变更人姓名_hk", "变更人姓名（冗余：当前登录用户名；校验 2～80）"),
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
        cultureLine.ResourceGroup = "Aps";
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
