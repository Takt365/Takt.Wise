// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocAckI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopDocAck 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSopDocAck 实体国际化翻译种子（键前缀 entity.sopdocack.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopDocAckI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopDocAck 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopdocack 实体翻译...", tenantCode);

        foreach (var item in GetSopDocAckTranslations())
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

        TaktLogger.Information("TaktSopDocAck 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopDocAck 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopdocack._self / entity.sopdocack.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopDocAckTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopdocack._self
            new CultureLineSeedItem("entity.sopdocack._self", "en-US", "Sop Doc Ack Information_us", "实体名称"),
            // entity.sopdocack._self
            new CultureLineSeedItem("entity.sopdocack._self", "ja-JP", "SOP 确认信息_jp", "实体名称"),
            // entity.sopdocack._self
            new CultureLineSeedItem("entity.sopdocack._self", "zh-CN", "SOP 确认信息", "实体名称"),
            // entity.sopdocack._self
            new CultureLineSeedItem("entity.sopdocack._self", "zh-HK", "SOP 确认信息_hk", "实体名称"),

            // entity.sopdocack.sopdocheaderid
            new CultureLineSeedItem("entity.sopdocack.sopdocheaderid", "en-US", "SOP主档ID_us", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopdocack.sopdocheaderid
            new CultureLineSeedItem("entity.sopdocack.sopdocheaderid", "ja-JP", "SOP主档ID_jp", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopdocack.sopdocheaderid
            new CultureLineSeedItem("entity.sopdocack.sopdocheaderid", "zh-CN", "SOP主档ID", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopdocack.sopdocheaderid
            new CultureLineSeedItem("entity.sopdocack.sopdocheaderid", "zh-HK", "SOP主档ID_hk", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),

            // entity.sopdocack.sopdocrevisionid
            new CultureLineSeedItem("entity.sopdocack.sopdocrevisionid", "en-US", "SOP版本ID_us", "SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopdocack.sopdocrevisionid
            new CultureLineSeedItem("entity.sopdocack.sopdocrevisionid", "ja-JP", "SOP版本ID_jp", "SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopdocack.sopdocrevisionid
            new CultureLineSeedItem("entity.sopdocack.sopdocrevisionid", "zh-CN", "SOP版本ID", "SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopdocack.sopdocrevisionid
            new CultureLineSeedItem("entity.sopdocack.sopdocrevisionid", "zh-HK", "SOP版本ID_hk", "SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),

            // entity.sopdocack.workstationid
            new CultureLineSeedItem("entity.sopdocack.workstationid", "en-US", "工位ID_us", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),
            // entity.sopdocack.workstationid
            new CultureLineSeedItem("entity.sopdocack.workstationid", "ja-JP", "工位ID_jp", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),
            // entity.sopdocack.workstationid
            new CultureLineSeedItem("entity.sopdocack.workstationid", "zh-CN", "工位ID", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),
            // entity.sopdocack.workstationid
            new CultureLineSeedItem("entity.sopdocack.workstationid", "zh-HK", "工位ID_hk", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),

            // entity.sopdocack.acknowledgedby
            new CultureLineSeedItem("entity.sopdocack.acknowledgedby", "en-US", "确认人ID_us", "确认人 ID（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.sopdocack.acknowledgedby
            new CultureLineSeedItem("entity.sopdocack.acknowledgedby", "ja-JP", "确认人ID_jp", "确认人 ID（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.sopdocack.acknowledgedby
            new CultureLineSeedItem("entity.sopdocack.acknowledgedby", "zh-CN", "确认人ID", "确认人 ID（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.sopdocack.acknowledgedby
            new CultureLineSeedItem("entity.sopdocack.acknowledgedby", "zh-HK", "确认人ID_hk", "确认人 ID（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.sopdocack.acknowledgedbyname
            new CultureLineSeedItem("entity.sopdocack.acknowledgedbyname", "en-US", "确认人名称_us", "确认人名称（冗余：按 AcknowledgedBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.sopdocack.acknowledgedbyname
            new CultureLineSeedItem("entity.sopdocack.acknowledgedbyname", "ja-JP", "确认人名称_jp", "确认人名称（冗余：按 AcknowledgedBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.sopdocack.acknowledgedbyname
            new CultureLineSeedItem("entity.sopdocack.acknowledgedbyname", "zh-CN", "确认人名称", "确认人名称（冗余：按 AcknowledgedBy 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.sopdocack.acknowledgedbyname
            new CultureLineSeedItem("entity.sopdocack.acknowledgedbyname", "zh-HK", "确认人名称_hk", "确认人名称（冗余：按 AcknowledgedBy 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.sopdocack.acknowledgedat
            new CultureLineSeedItem("entity.sopdocack.acknowledgedat", "en-US", "确认时间_us", "确认时间"),
            // entity.sopdocack.acknowledgedat
            new CultureLineSeedItem("entity.sopdocack.acknowledgedat", "ja-JP", "确认时间_jp", "确认时间"),
            // entity.sopdocack.acknowledgedat
            new CultureLineSeedItem("entity.sopdocack.acknowledgedat", "zh-CN", "确认时间", "确认时间"),
            // entity.sopdocack.acknowledgedat
            new CultureLineSeedItem("entity.sopdocack.acknowledgedat", "zh-HK", "确认时间_hk", "确认时间"),

            // entity.sopdocack.ackcomment
            new CultureLineSeedItem("entity.sopdocack.ackcomment", "en-US", "确认意见_us", "确认意见"),
            // entity.sopdocack.ackcomment
            new CultureLineSeedItem("entity.sopdocack.ackcomment", "ja-JP", "确认意见_jp", "确认意见"),
            // entity.sopdocack.ackcomment
            new CultureLineSeedItem("entity.sopdocack.ackcomment", "zh-CN", "确认意见", "确认意见"),
            // entity.sopdocack.ackcomment
            new CultureLineSeedItem("entity.sopdocack.ackcomment", "zh-HK", "确认意见_hk", "确认意见"),

            // entity.sopdocack.sopdocheader
            new CultureLineSeedItem("entity.sopdocack.sopdocheader", "en-US", "SOP 主档_us", "SOP 主档"),
            // entity.sopdocack.sopdocheader
            new CultureLineSeedItem("entity.sopdocack.sopdocheader", "ja-JP", "SOP 主档_jp", "SOP 主档"),
            // entity.sopdocack.sopdocheader
            new CultureLineSeedItem("entity.sopdocack.sopdocheader", "zh-CN", "SOP 主档", "SOP 主档"),
            // entity.sopdocack.sopdocheader
            new CultureLineSeedItem("entity.sopdocack.sopdocheader", "zh-HK", "SOP 主档_hk", "SOP 主档"),

            // entity.sopdocack.revision
            new CultureLineSeedItem("entity.sopdocack.revision", "en-US", "SOP 版本_us", "SOP 版本"),
            // entity.sopdocack.revision
            new CultureLineSeedItem("entity.sopdocack.revision", "ja-JP", "SOP 版本_jp", "SOP 版本"),
            // entity.sopdocack.revision
            new CultureLineSeedItem("entity.sopdocack.revision", "zh-CN", "SOP 版本", "SOP 版本"),
            // entity.sopdocack.revision
            new CultureLineSeedItem("entity.sopdocack.revision", "zh-HK", "SOP 版本_hk", "SOP 版本"),

            // entity.sopdocack.workstation
            new CultureLineSeedItem("entity.sopdocack.workstation", "en-US", "工位_us", "工位"),
            // entity.sopdocack.workstation
            new CultureLineSeedItem("entity.sopdocack.workstation", "ja-JP", "工位_jp", "工位"),
            // entity.sopdocack.workstation
            new CultureLineSeedItem("entity.sopdocack.workstation", "zh-CN", "工位", "工位"),
            // entity.sopdocack.workstation
            new CultureLineSeedItem("entity.sopdocack.workstation", "zh-HK", "工位_hk", "工位"),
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
