// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsPeriodSchemeI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMpsPeriodScheme 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMpsPeriodScheme 实体国际化翻译种子（键前缀 entity.mpsperiodscheme.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMpsPeriodSchemeI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMpsPeriodScheme 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mpsperiodscheme 实体翻译...", tenantCode);

        foreach (var item in GetMpsPeriodSchemeTranslations())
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

        TaktLogger.Information("TaktMpsPeriodScheme 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMpsPeriodScheme 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mpsperiodscheme._self / entity.mpsperiodscheme.{{field}}；ResourceGroup=Mps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMpsPeriodSchemeTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mpsperiodscheme._self
            new CultureLineSeedItem("entity.mpsperiodscheme._self", "en-US", "Mps Period Scheme Information_us", "实体名称"),
            // entity.mpsperiodscheme._self
            new CultureLineSeedItem("entity.mpsperiodscheme._self", "ja-JP", "MPS 周期方案信息_jp", "实体名称"),
            // entity.mpsperiodscheme._self
            new CultureLineSeedItem("entity.mpsperiodscheme._self", "zh-CN", "MPS 周期方案信息", "实体名称"),
            // entity.mpsperiodscheme._self
            new CultureLineSeedItem("entity.mpsperiodscheme._self", "zh-HK", "MPS 周期方案信息_hk", "实体名称"),

            // entity.mpsperiodscheme.periodschemecode
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemecode", "en-US", "周期方案编码_us", "周期方案编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsperiodscheme.periodschemecode
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemecode", "ja-JP", "周期方案编码_jp", "周期方案编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsperiodscheme.periodschemecode
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemecode", "zh-CN", "周期方案编码", "周期方案编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsperiodscheme.periodschemecode
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemecode", "zh-HK", "周期方案编码_hk", "周期方案编码（租户+公司+工厂内业务唯一）"),

            // entity.mpsperiodscheme.periodschemename
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemename", "en-US", "周期方案名称_us", "周期方案名称"),
            // entity.mpsperiodscheme.periodschemename
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemename", "ja-JP", "周期方案名称_jp", "周期方案名称"),
            // entity.mpsperiodscheme.periodschemename
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemename", "zh-CN", "周期方案名称", "周期方案名称"),
            // entity.mpsperiodscheme.periodschemename
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemename", "zh-HK", "周期方案名称_hk", "周期方案名称"),

            // entity.mpsperiodscheme.buckettype
            new CultureLineSeedItem("entity.mpsperiodscheme.buckettype", "en-US", "时间桶粒度_us", "时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）"),
            // entity.mpsperiodscheme.buckettype
            new CultureLineSeedItem("entity.mpsperiodscheme.buckettype", "ja-JP", "时间桶粒度_jp", "时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）"),
            // entity.mpsperiodscheme.buckettype
            new CultureLineSeedItem("entity.mpsperiodscheme.buckettype", "zh-CN", "时间桶粒度", "时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）"),
            // entity.mpsperiodscheme.buckettype
            new CultureLineSeedItem("entity.mpsperiodscheme.buckettype", "zh-HK", "时间桶粒度_hk", "时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）"),

            // entity.mpsperiodscheme.horizonperiods
            new CultureLineSeedItem("entity.mpsperiodscheme.horizonperiods", "en-US", "展望期桶数_us", "展望期桶数（时间桶个数；默认 12）"),
            // entity.mpsperiodscheme.horizonperiods
            new CultureLineSeedItem("entity.mpsperiodscheme.horizonperiods", "ja-JP", "展望期桶数_jp", "展望期桶数（时间桶个数；默认 12）"),
            // entity.mpsperiodscheme.horizonperiods
            new CultureLineSeedItem("entity.mpsperiodscheme.horizonperiods", "zh-CN", "展望期桶数", "展望期桶数（时间桶个数；默认 12）"),
            // entity.mpsperiodscheme.horizonperiods
            new CultureLineSeedItem("entity.mpsperiodscheme.horizonperiods", "zh-HK", "展望期桶数_hk", "展望期桶数（时间桶个数；默认 12）"),

            // entity.mpsperiodscheme.horizondays
            new CultureLineSeedItem("entity.mpsperiodscheme.horizondays", "en-US", "展望天数_us", "展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）"),
            // entity.mpsperiodscheme.horizondays
            new CultureLineSeedItem("entity.mpsperiodscheme.horizondays", "ja-JP", "展望天数_jp", "展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）"),
            // entity.mpsperiodscheme.horizondays
            new CultureLineSeedItem("entity.mpsperiodscheme.horizondays", "zh-CN", "展望天数", "展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）"),
            // entity.mpsperiodscheme.horizondays
            new CultureLineSeedItem("entity.mpsperiodscheme.horizondays", "zh-HK", "展望天数_hk", "展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）"),

            // entity.mpsperiodscheme.anchortype
            new CultureLineSeedItem("entity.mpsperiodscheme.anchortype", "en-US", "锚定方式_us", "锚定方式（0=今天 1=计划周期开始日）"),
            // entity.mpsperiodscheme.anchortype
            new CultureLineSeedItem("entity.mpsperiodscheme.anchortype", "ja-JP", "锚定方式_jp", "锚定方式（0=今天 1=计划周期开始日）"),
            // entity.mpsperiodscheme.anchortype
            new CultureLineSeedItem("entity.mpsperiodscheme.anchortype", "zh-CN", "锚定方式", "锚定方式（0=今天 1=计划周期开始日）"),
            // entity.mpsperiodscheme.anchortype
            new CultureLineSeedItem("entity.mpsperiodscheme.anchortype", "zh-HK", "锚定方式_hk", "锚定方式（0=今天 1=计划周期开始日）"),

            // entity.mpsperiodscheme.isdefault
            new CultureLineSeedItem("entity.mpsperiodscheme.isdefault", "en-US", "是否工厂默认_us", "是否工厂默认（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsperiodscheme.isdefault
            new CultureLineSeedItem("entity.mpsperiodscheme.isdefault", "ja-JP", "是否工厂默认_jp", "是否工厂默认（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsperiodscheme.isdefault
            new CultureLineSeedItem("entity.mpsperiodscheme.isdefault", "zh-CN", "是否工厂默认", "是否工厂默认（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsperiodscheme.isdefault
            new CultureLineSeedItem("entity.mpsperiodscheme.isdefault", "zh-HK", "是否工厂默认_hk", "是否工厂默认（字典 sys_yes_no；0=否 1=是）"),

            // entity.mpsperiodscheme.schemedescription
            new CultureLineSeedItem("entity.mpsperiodscheme.schemedescription", "en-US", "方案说明_us", "方案说明"),
            // entity.mpsperiodscheme.schemedescription
            new CultureLineSeedItem("entity.mpsperiodscheme.schemedescription", "ja-JP", "方案说明_jp", "方案说明"),
            // entity.mpsperiodscheme.schemedescription
            new CultureLineSeedItem("entity.mpsperiodscheme.schemedescription", "zh-CN", "方案说明", "方案说明"),
            // entity.mpsperiodscheme.schemedescription
            new CultureLineSeedItem("entity.mpsperiodscheme.schemedescription", "zh-HK", "方案说明_hk", "方案说明"),

            // entity.mpsperiodscheme.periodschemestatus
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemestatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsperiodscheme.periodschemestatus
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemestatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsperiodscheme.periodschemestatus
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemestatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsperiodscheme.periodschemestatus
            new CultureLineSeedItem("entity.mpsperiodscheme.periodschemestatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
