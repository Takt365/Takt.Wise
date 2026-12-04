// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRunWizardI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMpsRunWizard 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMpsRunWizard 实体国际化翻译种子（键前缀 entity.mpsrunwizard.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMpsRunWizardI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMpsRunWizard 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mpsrunwizard 实体翻译...", tenantCode);

        foreach (var item in GetMpsRunWizardTranslations())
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

        TaktLogger.Information("TaktMpsRunWizard 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMpsRunWizard 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mpsrunwizard._self / entity.mpsrunwizard.{{field}}；ResourceGroup=Mps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMpsRunWizardTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mpsrunwizard._self
            new CultureLineSeedItem("entity.mpsrunwizard._self", "en-US", "Mps Run Wizard Information_us", "实体名称"),
            // entity.mpsrunwizard._self
            new CultureLineSeedItem("entity.mpsrunwizard._self", "ja-JP", "MPS 运算向导会话信息_jp", "实体名称"),
            // entity.mpsrunwizard._self
            new CultureLineSeedItem("entity.mpsrunwizard._self", "zh-CN", "MPS 运算向导会话信息", "实体名称"),
            // entity.mpsrunwizard._self
            new CultureLineSeedItem("entity.mpsrunwizard._self", "zh-HK", "MPS 运算向导会话信息_hk", "实体名称"),

            // entity.mpsrunwizard.runwizardcode
            new CultureLineSeedItem("entity.mpsrunwizard.runwizardcode", "en-US", "运算会话编码_us", "运算会话编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsrunwizard.runwizardcode
            new CultureLineSeedItem("entity.mpsrunwizard.runwizardcode", "ja-JP", "运算会话编码_jp", "运算会话编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsrunwizard.runwizardcode
            new CultureLineSeedItem("entity.mpsrunwizard.runwizardcode", "zh-CN", "运算会话编码", "运算会话编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsrunwizard.runwizardcode
            new CultureLineSeedItem("entity.mpsrunwizard.runwizardcode", "zh-HK", "运算会话编码_hk", "运算会话编码（租户+公司+工厂内业务唯一）"),

            // entity.mpsrunwizard.mdscode
            new CultureLineSeedItem("entity.mpsrunwizard.mdscode", "en-US", "来源MDS编码_us", "来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）"),
            // entity.mpsrunwizard.mdscode
            new CultureLineSeedItem("entity.mpsrunwizard.mdscode", "ja-JP", "来源MDS编码_jp", "来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）"),
            // entity.mpsrunwizard.mdscode
            new CultureLineSeedItem("entity.mpsrunwizard.mdscode", "zh-CN", "来源MDS编码", "来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）"),
            // entity.mpsrunwizard.mdscode
            new CultureLineSeedItem("entity.mpsrunwizard.mdscode", "zh-HK", "来源MDS编码_hk", "来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）"),

            // entity.mpsrunwizard.mpscode
            new CultureLineSeedItem("entity.mpsrunwizard.mpscode", "en-US", "目标MPS编码_us", "生成/目标 MPS 编码"),
            // entity.mpsrunwizard.mpscode
            new CultureLineSeedItem("entity.mpsrunwizard.mpscode", "ja-JP", "目标MPS编码_jp", "生成/目标 MPS 编码"),
            // entity.mpsrunwizard.mpscode
            new CultureLineSeedItem("entity.mpsrunwizard.mpscode", "zh-CN", "目标MPS编码", "生成/目标 MPS 编码"),
            // entity.mpsrunwizard.mpscode
            new CultureLineSeedItem("entity.mpsrunwizard.mpscode", "zh-HK", "目标MPS编码_hk", "生成/目标 MPS 编码"),

            // entity.mpsrunwizard.parametercode
            new CultureLineSeedItem("entity.mpsrunwizard.parametercode", "en-US", "参数编码_us", "参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）"),
            // entity.mpsrunwizard.parametercode
            new CultureLineSeedItem("entity.mpsrunwizard.parametercode", "ja-JP", "参数编码_jp", "参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）"),
            // entity.mpsrunwizard.parametercode
            new CultureLineSeedItem("entity.mpsrunwizard.parametercode", "zh-CN", "参数编码", "参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）"),
            // entity.mpsrunwizard.parametercode
            new CultureLineSeedItem("entity.mpsrunwizard.parametercode", "zh-HK", "参数编码_hk", "参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）"),

            // entity.mpsrunwizard.periodschemecode
            new CultureLineSeedItem("entity.mpsrunwizard.periodschemecode", "en-US", "周期方案编码_us", "周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）"),
            // entity.mpsrunwizard.periodschemecode
            new CultureLineSeedItem("entity.mpsrunwizard.periodschemecode", "ja-JP", "周期方案编码_jp", "周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）"),
            // entity.mpsrunwizard.periodschemecode
            new CultureLineSeedItem("entity.mpsrunwizard.periodschemecode", "zh-CN", "周期方案编码", "周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）"),
            // entity.mpsrunwizard.periodschemecode
            new CultureLineSeedItem("entity.mpsrunwizard.periodschemecode", "zh-HK", "周期方案编码_hk", "周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）"),

            // entity.mpsrunwizard.planperiodstart
            new CultureLineSeedItem("entity.mpsrunwizard.planperiodstart", "en-US", "计划周期开始_us", "计划周期开始"),
            // entity.mpsrunwizard.planperiodstart
            new CultureLineSeedItem("entity.mpsrunwizard.planperiodstart", "ja-JP", "计划周期开始_jp", "计划周期开始"),
            // entity.mpsrunwizard.planperiodstart
            new CultureLineSeedItem("entity.mpsrunwizard.planperiodstart", "zh-CN", "计划周期开始", "计划周期开始"),
            // entity.mpsrunwizard.planperiodstart
            new CultureLineSeedItem("entity.mpsrunwizard.planperiodstart", "zh-HK", "计划周期开始_hk", "计划周期开始"),

            // entity.mpsrunwizard.planperiodend
            new CultureLineSeedItem("entity.mpsrunwizard.planperiodend", "en-US", "计划周期结束_us", "计划周期结束"),
            // entity.mpsrunwizard.planperiodend
            new CultureLineSeedItem("entity.mpsrunwizard.planperiodend", "ja-JP", "计划周期结束_jp", "计划周期结束"),
            // entity.mpsrunwizard.planperiodend
            new CultureLineSeedItem("entity.mpsrunwizard.planperiodend", "zh-CN", "计划周期结束", "计划周期结束"),
            // entity.mpsrunwizard.planperiodend
            new CultureLineSeedItem("entity.mpsrunwizard.planperiodend", "zh-HK", "计划周期结束_hk", "计划周期结束"),

            // entity.mpsrunwizard.runat
            new CultureLineSeedItem("entity.mpsrunwizard.runat", "en-US", "运算时间_us", "运算时间"),
            // entity.mpsrunwizard.runat
            new CultureLineSeedItem("entity.mpsrunwizard.runat", "ja-JP", "运算时间_jp", "运算时间"),
            // entity.mpsrunwizard.runat
            new CultureLineSeedItem("entity.mpsrunwizard.runat", "zh-CN", "运算时间", "运算时间"),
            // entity.mpsrunwizard.runat
            new CultureLineSeedItem("entity.mpsrunwizard.runat", "zh-HK", "运算时间_hk", "运算时间"),

            // entity.mpsrunwizard.elapsedms
            new CultureLineSeedItem("entity.mpsrunwizard.elapsedms", "en-US", "耗时毫秒_us", "耗时毫秒"),
            // entity.mpsrunwizard.elapsedms
            new CultureLineSeedItem("entity.mpsrunwizard.elapsedms", "ja-JP", "耗时毫秒_jp", "耗时毫秒"),
            // entity.mpsrunwizard.elapsedms
            new CultureLineSeedItem("entity.mpsrunwizard.elapsedms", "zh-CN", "耗时毫秒", "耗时毫秒"),
            // entity.mpsrunwizard.elapsedms
            new CultureLineSeedItem("entity.mpsrunwizard.elapsedms", "zh-HK", "耗时毫秒_hk", "耗时毫秒"),

            // entity.mpsrunwizard.resultstatus
            new CultureLineSeedItem("entity.mpsrunwizard.resultstatus", "en-US", "结果状态_us", "结果状态（0=草稿 1=运算中 2=成功 3=失败）"),
            // entity.mpsrunwizard.resultstatus
            new CultureLineSeedItem("entity.mpsrunwizard.resultstatus", "ja-JP", "结果状态_jp", "结果状态（0=草稿 1=运算中 2=成功 3=失败）"),
            // entity.mpsrunwizard.resultstatus
            new CultureLineSeedItem("entity.mpsrunwizard.resultstatus", "zh-CN", "结果状态", "结果状态（0=草稿 1=运算中 2=成功 3=失败）"),
            // entity.mpsrunwizard.resultstatus
            new CultureLineSeedItem("entity.mpsrunwizard.resultstatus", "zh-HK", "结果状态_hk", "结果状态（0=草稿 1=运算中 2=成功 3=失败）"),

            // entity.mpsrunwizard.linecount
            new CultureLineSeedItem("entity.mpsrunwizard.linecount", "en-US", "明细行数_us", "明细行数"),
            // entity.mpsrunwizard.linecount
            new CultureLineSeedItem("entity.mpsrunwizard.linecount", "ja-JP", "明细行数_jp", "明细行数"),
            // entity.mpsrunwizard.linecount
            new CultureLineSeedItem("entity.mpsrunwizard.linecount", "zh-CN", "明细行数", "明细行数"),
            // entity.mpsrunwizard.linecount
            new CultureLineSeedItem("entity.mpsrunwizard.linecount", "zh-HK", "明细行数_hk", "明细行数"),

            // entity.mpsrunwizard.errormessage
            new CultureLineSeedItem("entity.mpsrunwizard.errormessage", "en-US", "错误信息_us", "错误信息（失败时）"),
            // entity.mpsrunwizard.errormessage
            new CultureLineSeedItem("entity.mpsrunwizard.errormessage", "ja-JP", "错误信息_jp", "错误信息（失败时）"),
            // entity.mpsrunwizard.errormessage
            new CultureLineSeedItem("entity.mpsrunwizard.errormessage", "zh-CN", "错误信息", "错误信息（失败时）"),
            // entity.mpsrunwizard.errormessage
            new CultureLineSeedItem("entity.mpsrunwizard.errormessage", "zh-HK", "错误信息_hk", "错误信息（失败时）"),

            // entity.mpsrunwizard.resultmessage
            new CultureLineSeedItem("entity.mpsrunwizard.resultmessage", "en-US", "结果说明_us", "结果说明"),
            // entity.mpsrunwizard.resultmessage
            new CultureLineSeedItem("entity.mpsrunwizard.resultmessage", "ja-JP", "结果说明_jp", "结果说明"),
            // entity.mpsrunwizard.resultmessage
            new CultureLineSeedItem("entity.mpsrunwizard.resultmessage", "zh-CN", "结果说明", "结果说明"),
            // entity.mpsrunwizard.resultmessage
            new CultureLineSeedItem("entity.mpsrunwizard.resultmessage", "zh-HK", "结果说明_hk", "结果说明"),

            // entity.mpsrunwizard.runwizardstatus
            new CultureLineSeedItem("entity.mpsrunwizard.runwizardstatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsrunwizard.runwizardstatus
            new CultureLineSeedItem("entity.mpsrunwizard.runwizardstatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsrunwizard.runwizardstatus
            new CultureLineSeedItem("entity.mpsrunwizard.runwizardstatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsrunwizard.runwizardstatus
            new CultureLineSeedItem("entity.mpsrunwizard.runwizardstatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
