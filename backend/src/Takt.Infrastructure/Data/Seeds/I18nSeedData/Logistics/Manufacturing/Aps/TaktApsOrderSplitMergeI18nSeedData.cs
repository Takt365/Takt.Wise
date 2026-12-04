// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktApsOrderSplitMergeI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktApsOrderSplitMerge 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktApsOrderSplitMerge 实体国际化翻译种子（键前缀 entity.apsordersplitmerge.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktApsOrderSplitMergeI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktApsOrderSplitMerge 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 apsordersplitmerge 实体翻译...", tenantCode);

        foreach (var item in GetApsOrderSplitMergeTranslations())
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

        TaktLogger.Information("TaktApsOrderSplitMerge 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktApsOrderSplitMerge 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.apsordersplitmerge._self / entity.apsordersplitmerge.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetApsOrderSplitMergeTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.apsordersplitmerge._self
            new CultureLineSeedItem("entity.apsordersplitmerge._self", "en-US", "Aps Order Split Merge Information_us", "实体名称"),
            // entity.apsordersplitmerge._self
            new CultureLineSeedItem("entity.apsordersplitmerge._self", "ja-JP", "APS 订单拆分与合并信息_jp", "实体名称"),
            // entity.apsordersplitmerge._self
            new CultureLineSeedItem("entity.apsordersplitmerge._self", "zh-CN", "APS 订单拆分与合并信息", "实体名称"),
            // entity.apsordersplitmerge._self
            new CultureLineSeedItem("entity.apsordersplitmerge._self", "zh-HK", "APS 订单拆分与合并信息_hk", "实体名称"),

            // entity.apsordersplitmerge.splitmergecode
            new CultureLineSeedItem("entity.apsordersplitmerge.splitmergecode", "en-US", "拆分合并编码_us", "拆分合并编码（租户+公司+工厂内业务唯一）"),
            // entity.apsordersplitmerge.splitmergecode
            new CultureLineSeedItem("entity.apsordersplitmerge.splitmergecode", "ja-JP", "拆分合并编码_jp", "拆分合并编码（租户+公司+工厂内业务唯一）"),
            // entity.apsordersplitmerge.splitmergecode
            new CultureLineSeedItem("entity.apsordersplitmerge.splitmergecode", "zh-CN", "拆分合并编码", "拆分合并编码（租户+公司+工厂内业务唯一）"),
            // entity.apsordersplitmerge.splitmergecode
            new CultureLineSeedItem("entity.apsordersplitmerge.splitmergecode", "zh-HK", "拆分合并编码_hk", "拆分合并编码（租户+公司+工厂内业务唯一）"),

            // entity.apsordersplitmerge.actiontype
            new CultureLineSeedItem("entity.apsordersplitmerge.actiontype", "en-US", "动作类型_us", "动作类型（0=拆分 1=合并）"),
            // entity.apsordersplitmerge.actiontype
            new CultureLineSeedItem("entity.apsordersplitmerge.actiontype", "ja-JP", "动作类型_jp", "动作类型（0=拆分 1=合并）"),
            // entity.apsordersplitmerge.actiontype
            new CultureLineSeedItem("entity.apsordersplitmerge.actiontype", "zh-CN", "动作类型", "动作类型（0=拆分 1=合并）"),
            // entity.apsordersplitmerge.actiontype
            new CultureLineSeedItem("entity.apsordersplitmerge.actiontype", "zh-HK", "动作类型_hk", "动作类型（0=拆分 1=合并）"),

            // entity.apsordersplitmerge.sourceapsordercode
            new CultureLineSeedItem("entity.apsordersplitmerge.sourceapsordercode", "en-US", "来源APS订单编码_us", "来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）"),
            // entity.apsordersplitmerge.sourceapsordercode
            new CultureLineSeedItem("entity.apsordersplitmerge.sourceapsordercode", "ja-JP", "来源APS订单编码_jp", "来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）"),
            // entity.apsordersplitmerge.sourceapsordercode
            new CultureLineSeedItem("entity.apsordersplitmerge.sourceapsordercode", "zh-CN", "来源APS订单编码", "来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）"),
            // entity.apsordersplitmerge.sourceapsordercode
            new CultureLineSeedItem("entity.apsordersplitmerge.sourceapsordercode", "zh-HK", "来源APS订单编码_hk", "来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）"),

            // entity.apsordersplitmerge.resultapsordercodegroup
            new CultureLineSeedItem("entity.apsordersplitmerge.resultapsordercodegroup", "en-US", "结果APS订单编码组_us", "结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）"),
            // entity.apsordersplitmerge.resultapsordercodegroup
            new CultureLineSeedItem("entity.apsordersplitmerge.resultapsordercodegroup", "ja-JP", "结果APS订单编码组_jp", "结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）"),
            // entity.apsordersplitmerge.resultapsordercodegroup
            new CultureLineSeedItem("entity.apsordersplitmerge.resultapsordercodegroup", "zh-CN", "结果APS订单编码组", "结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）"),
            // entity.apsordersplitmerge.resultapsordercodegroup
            new CultureLineSeedItem("entity.apsordersplitmerge.resultapsordercodegroup", "zh-HK", "结果APS订单编码组_hk", "结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）"),

            // entity.apsordersplitmerge.workcentercode
            new CultureLineSeedItem("entity.apsordersplitmerge.workcentercode", "en-US", "工作中心编码_us", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.apsordersplitmerge.workcentercode
            new CultureLineSeedItem("entity.apsordersplitmerge.workcentercode", "ja-JP", "工作中心编码_jp", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.apsordersplitmerge.workcentercode
            new CultureLineSeedItem("entity.apsordersplitmerge.workcentercode", "zh-CN", "工作中心编码", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.apsordersplitmerge.workcentercode
            new CultureLineSeedItem("entity.apsordersplitmerge.workcentercode", "zh-HK", "工作中心编码_hk", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),

            // entity.apsordersplitmerge.sourcequantity
            new CultureLineSeedItem("entity.apsordersplitmerge.sourcequantity", "en-US", "来源数量_us", "来源数量"),
            // entity.apsordersplitmerge.sourcequantity
            new CultureLineSeedItem("entity.apsordersplitmerge.sourcequantity", "ja-JP", "来源数量_jp", "来源数量"),
            // entity.apsordersplitmerge.sourcequantity
            new CultureLineSeedItem("entity.apsordersplitmerge.sourcequantity", "zh-CN", "来源数量", "来源数量"),
            // entity.apsordersplitmerge.sourcequantity
            new CultureLineSeedItem("entity.apsordersplitmerge.sourcequantity", "zh-HK", "来源数量_hk", "来源数量"),

            // entity.apsordersplitmerge.resultquantity
            new CultureLineSeedItem("entity.apsordersplitmerge.resultquantity", "en-US", "结果数量合计_us", "结果数量合计"),
            // entity.apsordersplitmerge.resultquantity
            new CultureLineSeedItem("entity.apsordersplitmerge.resultquantity", "ja-JP", "结果数量合计_jp", "结果数量合计"),
            // entity.apsordersplitmerge.resultquantity
            new CultureLineSeedItem("entity.apsordersplitmerge.resultquantity", "zh-CN", "结果数量合计", "结果数量合计"),
            // entity.apsordersplitmerge.resultquantity
            new CultureLineSeedItem("entity.apsordersplitmerge.resultquantity", "zh-HK", "结果数量合计_hk", "结果数量合计"),

            // entity.apsordersplitmerge.actionat
            new CultureLineSeedItem("entity.apsordersplitmerge.actionat", "en-US", "动作时间_us", "动作时间"),
            // entity.apsordersplitmerge.actionat
            new CultureLineSeedItem("entity.apsordersplitmerge.actionat", "ja-JP", "动作时间_jp", "动作时间"),
            // entity.apsordersplitmerge.actionat
            new CultureLineSeedItem("entity.apsordersplitmerge.actionat", "zh-CN", "动作时间", "动作时间"),
            // entity.apsordersplitmerge.actionat
            new CultureLineSeedItem("entity.apsordersplitmerge.actionat", "zh-HK", "动作时间_hk", "动作时间"),

            // entity.apsordersplitmerge.operatoremployeename
            new CultureLineSeedItem("entity.apsordersplitmerge.operatoremployeename", "en-US", "操作人姓名_us", "操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.apsordersplitmerge.operatoremployeename
            new CultureLineSeedItem("entity.apsordersplitmerge.operatoremployeename", "ja-JP", "操作人姓名_jp", "操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.apsordersplitmerge.operatoremployeename
            new CultureLineSeedItem("entity.apsordersplitmerge.operatoremployeename", "zh-CN", "操作人姓名", "操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.apsordersplitmerge.operatoremployeename
            new CultureLineSeedItem("entity.apsordersplitmerge.operatoremployeename", "zh-HK", "操作人姓名_hk", "操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.apsordersplitmerge.actionreason
            new CultureLineSeedItem("entity.apsordersplitmerge.actionreason", "en-US", "动作原因_us", "动作原因"),
            // entity.apsordersplitmerge.actionreason
            new CultureLineSeedItem("entity.apsordersplitmerge.actionreason", "ja-JP", "动作原因_jp", "动作原因"),
            // entity.apsordersplitmerge.actionreason
            new CultureLineSeedItem("entity.apsordersplitmerge.actionreason", "zh-CN", "动作原因", "动作原因"),
            // entity.apsordersplitmerge.actionreason
            new CultureLineSeedItem("entity.apsordersplitmerge.actionreason", "zh-HK", "动作原因_hk", "动作原因"),

            // entity.apsordersplitmerge.resultmessage
            new CultureLineSeedItem("entity.apsordersplitmerge.resultmessage", "en-US", "结果说明_us", "结果说明"),
            // entity.apsordersplitmerge.resultmessage
            new CultureLineSeedItem("entity.apsordersplitmerge.resultmessage", "ja-JP", "结果说明_jp", "结果说明"),
            // entity.apsordersplitmerge.resultmessage
            new CultureLineSeedItem("entity.apsordersplitmerge.resultmessage", "zh-CN", "结果说明", "结果说明"),
            // entity.apsordersplitmerge.resultmessage
            new CultureLineSeedItem("entity.apsordersplitmerge.resultmessage", "zh-HK", "结果说明_hk", "结果说明"),

            // entity.apsordersplitmerge.splitmergestatus
            new CultureLineSeedItem("entity.apsordersplitmerge.splitmergestatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsordersplitmerge.splitmergestatus
            new CultureLineSeedItem("entity.apsordersplitmerge.splitmergestatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsordersplitmerge.splitmergestatus
            new CultureLineSeedItem("entity.apsordersplitmerge.splitmergestatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsordersplitmerge.splitmergestatus
            new CultureLineSeedItem("entity.apsordersplitmerge.splitmergestatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
