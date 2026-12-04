// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsParameterI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMpsParameter 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMpsParameter 实体国际化翻译种子（键前缀 entity.mpsparameter.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMpsParameterI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMpsParameter 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mpsparameter 实体翻译...", tenantCode);

        foreach (var item in GetMpsParameterTranslations())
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

        TaktLogger.Information("TaktMpsParameter 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMpsParameter 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mpsparameter._self / entity.mpsparameter.{{field}}；ResourceGroup=Mps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMpsParameterTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mpsparameter._self
            new CultureLineSeedItem("entity.mpsparameter._self", "en-US", "Mps Parameter Information_us", "实体名称"),
            // entity.mpsparameter._self
            new CultureLineSeedItem("entity.mpsparameter._self", "ja-JP", "MPS 参数设置信息_jp", "实体名称"),
            // entity.mpsparameter._self
            new CultureLineSeedItem("entity.mpsparameter._self", "zh-CN", "MPS 参数设置信息", "实体名称"),
            // entity.mpsparameter._self
            new CultureLineSeedItem("entity.mpsparameter._self", "zh-HK", "MPS 参数设置信息_hk", "实体名称"),

            // entity.mpsparameter.parametercode
            new CultureLineSeedItem("entity.mpsparameter.parametercode", "en-US", "参数编码_us", "参数编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsparameter.parametercode
            new CultureLineSeedItem("entity.mpsparameter.parametercode", "ja-JP", "参数编码_jp", "参数编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsparameter.parametercode
            new CultureLineSeedItem("entity.mpsparameter.parametercode", "zh-CN", "参数编码", "参数编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsparameter.parametercode
            new CultureLineSeedItem("entity.mpsparameter.parametercode", "zh-HK", "参数编码_hk", "参数编码（租户+公司+工厂内业务唯一）"),

            // entity.mpsparameter.parametername
            new CultureLineSeedItem("entity.mpsparameter.parametername", "en-US", "参数名称_us", "参数名称"),
            // entity.mpsparameter.parametername
            new CultureLineSeedItem("entity.mpsparameter.parametername", "ja-JP", "参数名称_jp", "参数名称"),
            // entity.mpsparameter.parametername
            new CultureLineSeedItem("entity.mpsparameter.parametername", "zh-CN", "参数名称", "参数名称"),
            // entity.mpsparameter.parametername
            new CultureLineSeedItem("entity.mpsparameter.parametername", "zh-HK", "参数名称_hk", "参数名称"),

            // entity.mpsparameter.defaultbuckettype
            new CultureLineSeedItem("entity.mpsparameter.defaultbuckettype", "en-US", "默认时间桶粒度_us", "默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）"),
            // entity.mpsparameter.defaultbuckettype
            new CultureLineSeedItem("entity.mpsparameter.defaultbuckettype", "ja-JP", "默认时间桶粒度_jp", "默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）"),
            // entity.mpsparameter.defaultbuckettype
            new CultureLineSeedItem("entity.mpsparameter.defaultbuckettype", "zh-CN", "默认时间桶粒度", "默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）"),
            // entity.mpsparameter.defaultbuckettype
            new CultureLineSeedItem("entity.mpsparameter.defaultbuckettype", "zh-HK", "默认时间桶粒度_hk", "默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）"),

            // entity.mpsparameter.defaulthorizonperiods
            new CultureLineSeedItem("entity.mpsparameter.defaulthorizonperiods", "en-US", "默认展望期桶数_us", "默认展望期桶数（1～120；默认 12）"),
            // entity.mpsparameter.defaulthorizonperiods
            new CultureLineSeedItem("entity.mpsparameter.defaulthorizonperiods", "ja-JP", "默认展望期桶数_jp", "默认展望期桶数（1～120；默认 12）"),
            // entity.mpsparameter.defaulthorizonperiods
            new CultureLineSeedItem("entity.mpsparameter.defaulthorizonperiods", "zh-CN", "默认展望期桶数", "默认展望期桶数（1～120；默认 12）"),
            // entity.mpsparameter.defaulthorizonperiods
            new CultureLineSeedItem("entity.mpsparameter.defaulthorizonperiods", "zh-HK", "默认展望期桶数_hk", "默认展望期桶数（1～120；默认 12）"),

            // entity.mpsparameter.consideratp
            new CultureLineSeedItem("entity.mpsparameter.consideratp", "en-US", "计算可承诺量ATP_us", "计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsparameter.consideratp
            new CultureLineSeedItem("entity.mpsparameter.consideratp", "ja-JP", "计算可承诺量ATP_jp", "计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsparameter.consideratp
            new CultureLineSeedItem("entity.mpsparameter.consideratp", "zh-CN", "计算可承诺量ATP", "计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsparameter.consideratp
            new CultureLineSeedItem("entity.mpsparameter.consideratp", "zh-HK", "计算可承诺量ATP_hk", "计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）"),

            // entity.mpsparameter.considerroughcutcapacity
            new CultureLineSeedItem("entity.mpsparameter.considerroughcutcapacity", "en-US", "执行粗能力校验_us", "执行粗能力校验（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsparameter.considerroughcutcapacity
            new CultureLineSeedItem("entity.mpsparameter.considerroughcutcapacity", "ja-JP", "执行粗能力校验_jp", "执行粗能力校验（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsparameter.considerroughcutcapacity
            new CultureLineSeedItem("entity.mpsparameter.considerroughcutcapacity", "zh-CN", "执行粗能力校验", "执行粗能力校验（字典 sys_yes_no；0=否 1=是）"),
            // entity.mpsparameter.considerroughcutcapacity
            new CultureLineSeedItem("entity.mpsparameter.considerroughcutcapacity", "zh-HK", "执行粗能力校验_hk", "执行粗能力校验（字典 sys_yes_no；0=否 1=是）"),

            // entity.mpsparameter.periodschemecode
            new CultureLineSeedItem("entity.mpsparameter.periodschemecode", "en-US", "默认周期方案编码_us", "默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）"),
            // entity.mpsparameter.periodschemecode
            new CultureLineSeedItem("entity.mpsparameter.periodschemecode", "ja-JP", "默认周期方案编码_jp", "默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）"),
            // entity.mpsparameter.periodschemecode
            new CultureLineSeedItem("entity.mpsparameter.periodschemecode", "zh-CN", "默认周期方案编码", "默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）"),
            // entity.mpsparameter.periodschemecode
            new CultureLineSeedItem("entity.mpsparameter.periodschemecode", "zh-HK", "默认周期方案编码_hk", "默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）"),

            // entity.mpsparameter.isdefault
            new CultureLineSeedItem("entity.mpsparameter.isdefault", "en-US", "是否工厂默认_us", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),
            // entity.mpsparameter.isdefault
            new CultureLineSeedItem("entity.mpsparameter.isdefault", "ja-JP", "是否工厂默认_jp", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),
            // entity.mpsparameter.isdefault
            new CultureLineSeedItem("entity.mpsparameter.isdefault", "zh-CN", "是否工厂默认", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),
            // entity.mpsparameter.isdefault
            new CultureLineSeedItem("entity.mpsparameter.isdefault", "zh-HK", "是否工厂默认_hk", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),

            // entity.mpsparameter.parameterdescription
            new CultureLineSeedItem("entity.mpsparameter.parameterdescription", "en-US", "参数说明_us", "参数说明"),
            // entity.mpsparameter.parameterdescription
            new CultureLineSeedItem("entity.mpsparameter.parameterdescription", "ja-JP", "参数说明_jp", "参数说明"),
            // entity.mpsparameter.parameterdescription
            new CultureLineSeedItem("entity.mpsparameter.parameterdescription", "zh-CN", "参数说明", "参数说明"),
            // entity.mpsparameter.parameterdescription
            new CultureLineSeedItem("entity.mpsparameter.parameterdescription", "zh-HK", "参数说明_hk", "参数说明"),

            // entity.mpsparameter.parameterstatus
            new CultureLineSeedItem("entity.mpsparameter.parameterstatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsparameter.parameterstatus
            new CultureLineSeedItem("entity.mpsparameter.parameterstatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsparameter.parameterstatus
            new CultureLineSeedItem("entity.mpsparameter.parameterstatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsparameter.parameterstatus
            new CultureLineSeedItem("entity.mpsparameter.parameterstatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
