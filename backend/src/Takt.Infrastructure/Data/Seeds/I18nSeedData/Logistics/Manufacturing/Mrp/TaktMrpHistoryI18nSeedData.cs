// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpHistoryI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMrpHistory 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp;

/// <summary>
/// TaktMrpHistory 实体国际化翻译种子（键前缀 entity.mrphistory.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMrpHistoryI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMrpHistory 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mrphistory 实体翻译...", tenantCode);

        foreach (var item in GetMrpHistoryTranslations())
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

        TaktLogger.Information("TaktMrpHistory 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMrpHistory 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mrphistory._self / entity.mrphistory.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMrpHistoryTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mrphistory._self
            new CultureLineSeedItem("entity.mrphistory._self", "en-US", "Mrp History Information_us", "实体名称"),
            // entity.mrphistory._self
            new CultureLineSeedItem("entity.mrphistory._self", "ja-JP", "MRP 历史记录信息_jp", "实体名称"),
            // entity.mrphistory._self
            new CultureLineSeedItem("entity.mrphistory._self", "zh-CN", "MRP 历史记录信息", "实体名称"),
            // entity.mrphistory._self
            new CultureLineSeedItem("entity.mrphistory._self", "zh-HK", "MRP 历史记录信息_hk", "实体名称"),

            // entity.mrphistory.historycode
            new CultureLineSeedItem("entity.mrphistory.historycode", "en-US", "历史编码_us", "历史编码（同次运算唯一业务码）"),
            // entity.mrphistory.historycode
            new CultureLineSeedItem("entity.mrphistory.historycode", "ja-JP", "历史编码_jp", "历史编码（同次运算唯一业务码）"),
            // entity.mrphistory.historycode
            new CultureLineSeedItem("entity.mrphistory.historycode", "zh-CN", "历史编码", "历史编码（同次运算唯一业务码）"),
            // entity.mrphistory.historycode
            new CultureLineSeedItem("entity.mrphistory.historycode", "zh-HK", "历史编码_hk", "历史编码（同次运算唯一业务码）"),

            // entity.mrphistory.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.mrphistory.materialrequirementsplanningheaderid", "en-US", "MRP头表ID_us", "MRP 头表 ID"),
            // entity.mrphistory.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.mrphistory.materialrequirementsplanningheaderid", "ja-JP", "MRP头表ID_jp", "MRP 头表 ID"),
            // entity.mrphistory.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.mrphistory.materialrequirementsplanningheaderid", "zh-CN", "MRP头表ID", "MRP 头表 ID"),
            // entity.mrphistory.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.mrphistory.materialrequirementsplanningheaderid", "zh-HK", "MRP头表ID_hk", "MRP 头表 ID"),

            // entity.mrphistory.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.mrphistory.materialrequirementsplanningcode", "en-US", "MRP编码_us", "MRP 编码（冗余）"),
            // entity.mrphistory.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.mrphistory.materialrequirementsplanningcode", "ja-JP", "MRP编码_jp", "MRP 编码（冗余）"),
            // entity.mrphistory.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.mrphistory.materialrequirementsplanningcode", "zh-CN", "MRP编码", "MRP 编码（冗余）"),
            // entity.mrphistory.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.mrphistory.materialrequirementsplanningcode", "zh-HK", "MRP编码_hk", "MRP 编码（冗余）"),

            // entity.mrphistory.mpscode
            new CultureLineSeedItem("entity.mrphistory.mpscode", "en-US", "来源MPS编码_us", "来源 MPS 编码（冗余）"),
            // entity.mrphistory.mpscode
            new CultureLineSeedItem("entity.mrphistory.mpscode", "ja-JP", "来源MPS编码_jp", "来源 MPS 编码（冗余）"),
            // entity.mrphistory.mpscode
            new CultureLineSeedItem("entity.mrphistory.mpscode", "zh-CN", "来源MPS编码", "来源 MPS 编码（冗余）"),
            // entity.mrphistory.mpscode
            new CultureLineSeedItem("entity.mrphistory.mpscode", "zh-HK", "来源MPS编码_hk", "来源 MPS 编码（冗余）"),

            // entity.mrphistory.actiontype
            new CultureLineSeedItem("entity.mrphistory.actiontype", "en-US", "动作类型_us", "动作类型（0=运算 1=发布）"),
            // entity.mrphistory.actiontype
            new CultureLineSeedItem("entity.mrphistory.actiontype", "ja-JP", "动作类型_jp", "动作类型（0=运算 1=发布）"),
            // entity.mrphistory.actiontype
            new CultureLineSeedItem("entity.mrphistory.actiontype", "zh-CN", "动作类型", "动作类型（0=运算 1=发布）"),
            // entity.mrphistory.actiontype
            new CultureLineSeedItem("entity.mrphistory.actiontype", "zh-HK", "动作类型_hk", "动作类型（0=运算 1=发布）"),

            // entity.mrphistory.runat
            new CultureLineSeedItem("entity.mrphistory.runat", "en-US", "运算时间_us", "运算开始时间"),
            // entity.mrphistory.runat
            new CultureLineSeedItem("entity.mrphistory.runat", "ja-JP", "运算时间_jp", "运算开始时间"),
            // entity.mrphistory.runat
            new CultureLineSeedItem("entity.mrphistory.runat", "zh-CN", "运算时间", "运算开始时间"),
            // entity.mrphistory.runat
            new CultureLineSeedItem("entity.mrphistory.runat", "zh-HK", "运算时间_hk", "运算开始时间"),

            // entity.mrphistory.elapsedms
            new CultureLineSeedItem("entity.mrphistory.elapsedms", "en-US", "耗时毫秒_us", "耗时毫秒"),
            // entity.mrphistory.elapsedms
            new CultureLineSeedItem("entity.mrphistory.elapsedms", "ja-JP", "耗时毫秒_jp", "耗时毫秒"),
            // entity.mrphistory.elapsedms
            new CultureLineSeedItem("entity.mrphistory.elapsedms", "zh-CN", "耗时毫秒", "耗时毫秒"),
            // entity.mrphistory.elapsedms
            new CultureLineSeedItem("entity.mrphistory.elapsedms", "zh-HK", "耗时毫秒_hk", "耗时毫秒"),

            // entity.mrphistory.resultstatus
            new CultureLineSeedItem("entity.mrphistory.resultstatus", "en-US", "结果状态_us", "结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）"),
            // entity.mrphistory.resultstatus
            new CultureLineSeedItem("entity.mrphistory.resultstatus", "ja-JP", "结果状态_jp", "结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）"),
            // entity.mrphistory.resultstatus
            new CultureLineSeedItem("entity.mrphistory.resultstatus", "zh-CN", "结果状态", "结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）"),
            // entity.mrphistory.resultstatus
            new CultureLineSeedItem("entity.mrphistory.resultstatus", "zh-HK", "结果状态_hk", "结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）"),

            // entity.mrphistory.linecount
            new CultureLineSeedItem("entity.mrphistory.linecount", "en-US", "明细行数_us", "明细行数"),
            // entity.mrphistory.linecount
            new CultureLineSeedItem("entity.mrphistory.linecount", "ja-JP", "明细行数_jp", "明细行数"),
            // entity.mrphistory.linecount
            new CultureLineSeedItem("entity.mrphistory.linecount", "zh-CN", "明细行数", "明细行数"),
            // entity.mrphistory.linecount
            new CultureLineSeedItem("entity.mrphistory.linecount", "zh-HK", "明细行数_hk", "明细行数"),

            // entity.mrphistory.bomtype
            new CultureLineSeedItem("entity.mrphistory.bomtype", "en-US", "BOM类型_us", "BOM 类型（快照）"),
            // entity.mrphistory.bomtype
            new CultureLineSeedItem("entity.mrphistory.bomtype", "ja-JP", "BOM类型_jp", "BOM 类型（快照）"),
            // entity.mrphistory.bomtype
            new CultureLineSeedItem("entity.mrphistory.bomtype", "zh-CN", "BOM类型", "BOM 类型（快照）"),
            // entity.mrphistory.bomtype
            new CultureLineSeedItem("entity.mrphistory.bomtype", "zh-HK", "BOM类型_hk", "BOM 类型（快照）"),

            // entity.mrphistory.maxbomlevel
            new CultureLineSeedItem("entity.mrphistory.maxbomlevel", "en-US", "最大展开层级_us", "最大展开层级（快照）"),
            // entity.mrphistory.maxbomlevel
            new CultureLineSeedItem("entity.mrphistory.maxbomlevel", "ja-JP", "最大展开层级_jp", "最大展开层级（快照）"),
            // entity.mrphistory.maxbomlevel
            new CultureLineSeedItem("entity.mrphistory.maxbomlevel", "zh-CN", "最大展开层级", "最大展开层级（快照）"),
            // entity.mrphistory.maxbomlevel
            new CultureLineSeedItem("entity.mrphistory.maxbomlevel", "zh-HK", "最大展开层级_hk", "最大展开层级（快照）"),

            // entity.mrphistory.includeopenpurchaseorders
            new CultureLineSeedItem("entity.mrphistory.includeopenpurchaseorders", "en-US", "计入开放采购订单_us", "计入开放采购订单（快照；字典 sys_yes_no）"),
            // entity.mrphistory.includeopenpurchaseorders
            new CultureLineSeedItem("entity.mrphistory.includeopenpurchaseorders", "ja-JP", "计入开放采购订单_jp", "计入开放采购订单（快照；字典 sys_yes_no）"),
            // entity.mrphistory.includeopenpurchaseorders
            new CultureLineSeedItem("entity.mrphistory.includeopenpurchaseorders", "zh-CN", "计入开放采购订单", "计入开放采购订单（快照；字典 sys_yes_no）"),
            // entity.mrphistory.includeopenpurchaseorders
            new CultureLineSeedItem("entity.mrphistory.includeopenpurchaseorders", "zh-HK", "计入开放采购订单_hk", "计入开放采购订单（快照；字典 sys_yes_no）"),

            // entity.mrphistory.includeplannedorders
            new CultureLineSeedItem("entity.mrphistory.includeplannedorders", "en-US", "计入计划订单_us", "计入计划订单（快照；字典 sys_yes_no）"),
            // entity.mrphistory.includeplannedorders
            new CultureLineSeedItem("entity.mrphistory.includeplannedorders", "ja-JP", "计入计划订单_jp", "计入计划订单（快照；字典 sys_yes_no）"),
            // entity.mrphistory.includeplannedorders
            new CultureLineSeedItem("entity.mrphistory.includeplannedorders", "zh-CN", "计入计划订单", "计入计划订单（快照；字典 sys_yes_no）"),
            // entity.mrphistory.includeplannedorders
            new CultureLineSeedItem("entity.mrphistory.includeplannedorders", "zh-HK", "计入计划订单_hk", "计入计划订单（快照；字典 sys_yes_no）"),

            // entity.mrphistory.parametercode
            new CultureLineSeedItem("entity.mrphistory.parametercode", "en-US", "参数编码_us", "参数编码（运算时采用的参数，可空）"),
            // entity.mrphistory.parametercode
            new CultureLineSeedItem("entity.mrphistory.parametercode", "ja-JP", "参数编码_jp", "参数编码（运算时采用的参数，可空）"),
            // entity.mrphistory.parametercode
            new CultureLineSeedItem("entity.mrphistory.parametercode", "zh-CN", "参数编码", "参数编码（运算时采用的参数，可空）"),
            // entity.mrphistory.parametercode
            new CultureLineSeedItem("entity.mrphistory.parametercode", "zh-HK", "参数编码_hk", "参数编码（运算时采用的参数，可空）"),

            // entity.mrphistory.periodschemecode
            new CultureLineSeedItem("entity.mrphistory.periodschemecode", "en-US", "周期方案编码_us", "周期方案编码（快照，可空）"),
            // entity.mrphistory.periodschemecode
            new CultureLineSeedItem("entity.mrphistory.periodschemecode", "ja-JP", "周期方案编码_jp", "周期方案编码（快照，可空）"),
            // entity.mrphistory.periodschemecode
            new CultureLineSeedItem("entity.mrphistory.periodschemecode", "zh-CN", "周期方案编码", "周期方案编码（快照，可空）"),
            // entity.mrphistory.periodschemecode
            new CultureLineSeedItem("entity.mrphistory.periodschemecode", "zh-HK", "周期方案编码_hk", "周期方案编码（快照，可空）"),

            // entity.mrphistory.errormessage
            new CultureLineSeedItem("entity.mrphistory.errormessage", "en-US", "错误信息_us", "错误信息（失败时）"),
            // entity.mrphistory.errormessage
            new CultureLineSeedItem("entity.mrphistory.errormessage", "ja-JP", "错误信息_jp", "错误信息（失败时）"),
            // entity.mrphistory.errormessage
            new CultureLineSeedItem("entity.mrphistory.errormessage", "zh-CN", "错误信息", "错误信息（失败时）"),
            // entity.mrphistory.errormessage
            new CultureLineSeedItem("entity.mrphistory.errormessage", "zh-HK", "错误信息_hk", "错误信息（失败时）"),

            // entity.mrphistory.resultmessage
            new CultureLineSeedItem("entity.mrphistory.resultmessage", "en-US", "结果说明_us", "结果说明"),
            // entity.mrphistory.resultmessage
            new CultureLineSeedItem("entity.mrphistory.resultmessage", "ja-JP", "结果说明_jp", "结果说明"),
            // entity.mrphistory.resultmessage
            new CultureLineSeedItem("entity.mrphistory.resultmessage", "zh-CN", "结果说明", "结果说明"),
            // entity.mrphistory.resultmessage
            new CultureLineSeedItem("entity.mrphistory.resultmessage", "zh-HK", "结果说明_hk", "结果说明"),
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
        cultureLine.ResourceGroup = "Mrp";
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
