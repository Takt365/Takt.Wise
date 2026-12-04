// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRoughCutCapacityI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMpsRoughCutCapacity 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps;

/// <summary>
/// TaktMpsRoughCutCapacity 实体国际化翻译种子（键前缀 entity.mpsroughcutcapacity.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMpsRoughCutCapacityI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMpsRoughCutCapacity 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mpsroughcutcapacity 实体翻译...", tenantCode);

        foreach (var item in GetMpsRoughCutCapacityTranslations())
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

        TaktLogger.Information("TaktMpsRoughCutCapacity 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMpsRoughCutCapacity 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mpsroughcutcapacity._self / entity.mpsroughcutcapacity.{{field}}；ResourceGroup=Mps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMpsRoughCutCapacityTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mpsroughcutcapacity._self
            new CultureLineSeedItem("entity.mpsroughcutcapacity._self", "en-US", "Mps Rough Cut Capacity Information_us", "实体名称"),
            // entity.mpsroughcutcapacity._self
            new CultureLineSeedItem("entity.mpsroughcutcapacity._self", "ja-JP", "MPS 粗能力计划信息_jp", "实体名称"),
            // entity.mpsroughcutcapacity._self
            new CultureLineSeedItem("entity.mpsroughcutcapacity._self", "zh-CN", "MPS 粗能力计划信息", "实体名称"),
            // entity.mpsroughcutcapacity._self
            new CultureLineSeedItem("entity.mpsroughcutcapacity._self", "zh-HK", "MPS 粗能力计划信息_hk", "实体名称"),

            // entity.mpsroughcutcapacity.roughcutcapacitycode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.roughcutcapacitycode", "en-US", "粗能力编码_us", "粗能力编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsroughcutcapacity.roughcutcapacitycode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.roughcutcapacitycode", "ja-JP", "粗能力编码_jp", "粗能力编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsroughcutcapacity.roughcutcapacitycode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.roughcutcapacitycode", "zh-CN", "粗能力编码", "粗能力编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsroughcutcapacity.roughcutcapacitycode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.roughcutcapacitycode", "zh-HK", "粗能力编码_hk", "粗能力编码（租户+公司+工厂内业务唯一）"),

            // entity.mpsroughcutcapacity.mpscode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.mpscode", "en-US", "MPS编码_us", "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）"),
            // entity.mpsroughcutcapacity.mpscode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.mpscode", "ja-JP", "MPS编码_jp", "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）"),
            // entity.mpsroughcutcapacity.mpscode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.mpscode", "zh-CN", "MPS编码", "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）"),
            // entity.mpsroughcutcapacity.mpscode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.mpscode", "zh-HK", "MPS编码_hk", "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）"),

            // entity.mpsroughcutcapacity.workcentercode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.workcentercode", "en-US", "工作中心编码_us", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.mpsroughcutcapacity.workcentercode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.workcentercode", "ja-JP", "工作中心编码_jp", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.mpsroughcutcapacity.workcentercode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.workcentercode", "zh-CN", "工作中心编码", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.mpsroughcutcapacity.workcentercode
            new CultureLineSeedItem("entity.mpsroughcutcapacity.workcentercode", "zh-HK", "工作中心编码_hk", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),

            // entity.mpsroughcutcapacity.bucketstart
            new CultureLineSeedItem("entity.mpsroughcutcapacity.bucketstart", "en-US", "时间桶开始_us", "时间桶开始"),
            // entity.mpsroughcutcapacity.bucketstart
            new CultureLineSeedItem("entity.mpsroughcutcapacity.bucketstart", "ja-JP", "时间桶开始_jp", "时间桶开始"),
            // entity.mpsroughcutcapacity.bucketstart
            new CultureLineSeedItem("entity.mpsroughcutcapacity.bucketstart", "zh-CN", "时间桶开始", "时间桶开始"),
            // entity.mpsroughcutcapacity.bucketstart
            new CultureLineSeedItem("entity.mpsroughcutcapacity.bucketstart", "zh-HK", "时间桶开始_hk", "时间桶开始"),

            // entity.mpsroughcutcapacity.bucketend
            new CultureLineSeedItem("entity.mpsroughcutcapacity.bucketend", "en-US", "时间桶结束_us", "时间桶结束"),
            // entity.mpsroughcutcapacity.bucketend
            new CultureLineSeedItem("entity.mpsroughcutcapacity.bucketend", "ja-JP", "时间桶结束_jp", "时间桶结束"),
            // entity.mpsroughcutcapacity.bucketend
            new CultureLineSeedItem("entity.mpsroughcutcapacity.bucketend", "zh-CN", "时间桶结束", "时间桶结束"),
            // entity.mpsroughcutcapacity.bucketend
            new CultureLineSeedItem("entity.mpsroughcutcapacity.bucketend", "zh-HK", "时间桶结束_hk", "时间桶结束"),

            // entity.mpsroughcutcapacity.requiredminutes
            new CultureLineSeedItem("entity.mpsroughcutcapacity.requiredminutes", "en-US", "需求分钟_us", "需求分钟"),
            // entity.mpsroughcutcapacity.requiredminutes
            new CultureLineSeedItem("entity.mpsroughcutcapacity.requiredminutes", "ja-JP", "需求分钟_jp", "需求分钟"),
            // entity.mpsroughcutcapacity.requiredminutes
            new CultureLineSeedItem("entity.mpsroughcutcapacity.requiredminutes", "zh-CN", "需求分钟", "需求分钟"),
            // entity.mpsroughcutcapacity.requiredminutes
            new CultureLineSeedItem("entity.mpsroughcutcapacity.requiredminutes", "zh-HK", "需求分钟_hk", "需求分钟"),

            // entity.mpsroughcutcapacity.availableminutes
            new CultureLineSeedItem("entity.mpsroughcutcapacity.availableminutes", "en-US", "可用分钟_us", "可用分钟"),
            // entity.mpsroughcutcapacity.availableminutes
            new CultureLineSeedItem("entity.mpsroughcutcapacity.availableminutes", "ja-JP", "可用分钟_jp", "可用分钟"),
            // entity.mpsroughcutcapacity.availableminutes
            new CultureLineSeedItem("entity.mpsroughcutcapacity.availableminutes", "zh-CN", "可用分钟", "可用分钟"),
            // entity.mpsroughcutcapacity.availableminutes
            new CultureLineSeedItem("entity.mpsroughcutcapacity.availableminutes", "zh-HK", "可用分钟_hk", "可用分钟"),

            // entity.mpsroughcutcapacity.loadpercent
            new CultureLineSeedItem("entity.mpsroughcutcapacity.loadpercent", "en-US", "负载率百分比_us", "负载率百分比（需求/可用×100）"),
            // entity.mpsroughcutcapacity.loadpercent
            new CultureLineSeedItem("entity.mpsroughcutcapacity.loadpercent", "ja-JP", "负载率百分比_jp", "负载率百分比（需求/可用×100）"),
            // entity.mpsroughcutcapacity.loadpercent
            new CultureLineSeedItem("entity.mpsroughcutcapacity.loadpercent", "zh-CN", "负载率百分比", "负载率百分比（需求/可用×100）"),
            // entity.mpsroughcutcapacity.loadpercent
            new CultureLineSeedItem("entity.mpsroughcutcapacity.loadpercent", "zh-HK", "负载率百分比_hk", "负载率百分比（需求/可用×100）"),

            // entity.mpsroughcutcapacity.isoverload
            new CultureLineSeedItem("entity.mpsroughcutcapacity.isoverload", "en-US", "是否过载_us", "是否过载（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsroughcutcapacity.isoverload
            new CultureLineSeedItem("entity.mpsroughcutcapacity.isoverload", "ja-JP", "是否过载_jp", "是否过载（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsroughcutcapacity.isoverload
            new CultureLineSeedItem("entity.mpsroughcutcapacity.isoverload", "zh-CN", "是否过载", "是否过载（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsroughcutcapacity.isoverload
            new CultureLineSeedItem("entity.mpsroughcutcapacity.isoverload", "zh-HK", "是否过载_hk", "是否过载（字典 sys_yes_no；0=否 1=是）"),

            // entity.mpsroughcutcapacity.roughcutcapacitystatus
            new CultureLineSeedItem("entity.mpsroughcutcapacity.roughcutcapacitystatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsroughcutcapacity.roughcutcapacitystatus
            new CultureLineSeedItem("entity.mpsroughcutcapacity.roughcutcapacitystatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsroughcutcapacity.roughcutcapacitystatus
            new CultureLineSeedItem("entity.mpsroughcutcapacity.roughcutcapacitystatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsroughcutcapacity.roughcutcapacitystatus
            new CultureLineSeedItem("entity.mpsroughcutcapacity.roughcutcapacitystatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
        cultureLine.ResourceGroup = "Mps";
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
