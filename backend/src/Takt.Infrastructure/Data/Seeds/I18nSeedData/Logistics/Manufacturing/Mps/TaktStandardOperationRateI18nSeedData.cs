// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps
// 文件名称：TaktStandardOperationRateI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：StandardOperationRate 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktStandardOperationRate 实体国际化翻译种子（键前缀 entity.standardoperationrate.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktStandardOperationRateI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktStandardOperationRate 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 standardoperationrate 实体翻译...", tenantCode);

        foreach (var item in GetStandardOperationRateTranslations())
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

        TaktLogger.Information("TaktStandardOperationRate 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktStandardOperationRate 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.standardoperationrate._self / entity.standardoperationrate.{{field}}；ResourceGroup=Mps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetStandardOperationRateTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.standardoperationrate._self
            new CultureLineSeedItem("entity.standardoperationrate._self", "en-US", "Standard Operation Rate Information_us", "实体名称"),
            // entity.standardoperationrate._self
            new CultureLineSeedItem("entity.standardoperationrate._self", "ja-JP", "标准生产稼动率信息_jp", "实体名称"),
            // entity.standardoperationrate._self
            new CultureLineSeedItem("entity.standardoperationrate._self", "zh-CN", "标准生产稼动率信息", "实体名称"),
            // entity.standardoperationrate._self
            new CultureLineSeedItem("entity.standardoperationrate._self", "zh-HK", "标准生产稼动率信息_hk", "实体名称"),

            // entity.standardoperationrate.financialyear
            new CultureLineSeedItem("entity.standardoperationrate.financialyear", "en-US", "财务年度_us", "财务年度编码（如 FY2000、FY2027；日本/香港 FY2027=2026/4/1～2027/3/31）"),
            // entity.standardoperationrate.financialyear
            new CultureLineSeedItem("entity.standardoperationrate.financialyear", "ja-JP", "财务年度_jp", "财务年度编码（如 FY2000、FY2027；日本/香港 FY2027=2026/4/1～2027/3/31）"),
            // entity.standardoperationrate.financialyear
            new CultureLineSeedItem("entity.standardoperationrate.financialyear", "zh-CN", "财务年度", "财务年度编码（如 FY2000、FY2027；日本/香港 FY2027=2026/4/1～2027/3/31）"),
            // entity.standardoperationrate.financialyear
            new CultureLineSeedItem("entity.standardoperationrate.financialyear", "zh-HK", "财务年度_hk", "财务年度编码（如 FY2000、FY2027；日本/香港 FY2027=2026/4/1～2027/3/31）"),

            // entity.standardoperationrate.operationtype
            new CultureLineSeedItem("entity.standardoperationrate.operationtype", "en-US", "稼动率类型_us", "稼动率类型（1=人员，2=SMT设备，3=测试设备，4=包装设备，5=其他）"),
            // entity.standardoperationrate.operationtype
            new CultureLineSeedItem("entity.standardoperationrate.operationtype", "ja-JP", "稼动率类型_jp", "稼动率类型（1=人员，2=SMT设备，3=测试设备，4=包装设备，5=其他）"),
            // entity.standardoperationrate.operationtype
            new CultureLineSeedItem("entity.standardoperationrate.operationtype", "zh-CN", "稼动率类型", "稼动率类型（1=人员，2=SMT设备，3=测试设备，4=包装设备，5=其他）"),
            // entity.standardoperationrate.operationtype
            new CultureLineSeedItem("entity.standardoperationrate.operationtype", "zh-HK", "稼动率类型_hk", "稼动率类型（1=人员，2=SMT设备，3=测试设备，4=包装设备，5=其他）"),

            // entity.standardoperationrate.operationrate
            new CultureLineSeedItem("entity.standardoperationrate.operationrate", "en-US", "稼动率_us", "稼动率（比例，如 0.85 表示 85%）"),
            // entity.standardoperationrate.operationrate
            new CultureLineSeedItem("entity.standardoperationrate.operationrate", "ja-JP", "稼动率_jp", "稼动率（比例，如 0.85 表示 85%）"),
            // entity.standardoperationrate.operationrate
            new CultureLineSeedItem("entity.standardoperationrate.operationrate", "zh-CN", "稼动率", "稼动率（比例，如 0.85 表示 85%）"),
            // entity.standardoperationrate.operationrate
            new CultureLineSeedItem("entity.standardoperationrate.operationrate", "zh-HK", "稼动率_hk", "稼动率（比例，如 0.85 表示 85%）"),

            // entity.standardoperationrate.effectivedate
            new CultureLineSeedItem("entity.standardoperationrate.effectivedate", "en-US", "生效日期_us", "生效日期"),
            // entity.standardoperationrate.effectivedate
            new CultureLineSeedItem("entity.standardoperationrate.effectivedate", "ja-JP", "生效日期_jp", "生效日期"),
            // entity.standardoperationrate.effectivedate
            new CultureLineSeedItem("entity.standardoperationrate.effectivedate", "zh-CN", "生效日期", "生效日期"),
            // entity.standardoperationrate.effectivedate
            new CultureLineSeedItem("entity.standardoperationrate.effectivedate", "zh-HK", "生效日期_hk", "生效日期"),

            // entity.standardoperationrate.expirydate
            new CultureLineSeedItem("entity.standardoperationrate.expirydate", "en-US", "失效日期_us", "失效日期"),
            // entity.standardoperationrate.expirydate
            new CultureLineSeedItem("entity.standardoperationrate.expirydate", "ja-JP", "失效日期_jp", "失效日期"),
            // entity.standardoperationrate.expirydate
            new CultureLineSeedItem("entity.standardoperationrate.expirydate", "zh-CN", "失效日期", "失效日期"),
            // entity.standardoperationrate.expirydate
            new CultureLineSeedItem("entity.standardoperationrate.expirydate", "zh-HK", "失效日期_hk", "失效日期"),

            // entity.standardoperationrate.ratestatus
            new CultureLineSeedItem("entity.standardoperationrate.ratestatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用，1=启用）"),
            // entity.standardoperationrate.ratestatus
            new CultureLineSeedItem("entity.standardoperationrate.ratestatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用，1=启用）"),
            // entity.standardoperationrate.ratestatus
            new CultureLineSeedItem("entity.standardoperationrate.ratestatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用，1=启用）"),
            // entity.standardoperationrate.ratestatus
            new CultureLineSeedItem("entity.standardoperationrate.ratestatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用，1=启用）"),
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
