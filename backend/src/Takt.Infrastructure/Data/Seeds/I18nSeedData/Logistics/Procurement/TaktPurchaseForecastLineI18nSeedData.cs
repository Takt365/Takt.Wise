// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktPurchaseForecastLineI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseForecastLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement;

/// <summary>
/// TaktPurchaseForecastLine 实体国际化翻译种子（键前缀 entity.purchaseforecastline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchaseForecastLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchaseForecastLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseforecastline 实体翻译...", tenantCode);

        foreach (var item in GetPurchaseForecastLineTranslations())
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

        TaktLogger.Information("TaktPurchaseForecastLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchaseForecastLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseforecastline._self / entity.purchaseforecastline.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchaseForecastLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseforecastline._self
            new CultureLineSeedItem("entity.purchaseforecastline._self", "en-US", "Purchase Forecast Line Information_us", "实体名称"),
            // entity.purchaseforecastline._self
            new CultureLineSeedItem("entity.purchaseforecastline._self", "ja-JP", "Takt采购预测明细信息_jp", "实体名称"),
            // entity.purchaseforecastline._self
            new CultureLineSeedItem("entity.purchaseforecastline._self", "zh-CN", "Takt采购预测明细信息", "实体名称"),
            // entity.purchaseforecastline._self
            new CultureLineSeedItem("entity.purchaseforecastline._self", "zh-HK", "Takt采购预测明细信息_hk", "实体名称"),

            // entity.purchaseforecastline.purchaseforecastheaderid
            new CultureLineSeedItem("entity.purchaseforecastline.purchaseforecastheaderid", "en-US", "采购预测ID_us", "采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseforecastline.purchaseforecastheaderid
            new CultureLineSeedItem("entity.purchaseforecastline.purchaseforecastheaderid", "ja-JP", "采购预测ID_jp", "采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseforecastline.purchaseforecastheaderid
            new CultureLineSeedItem("entity.purchaseforecastline.purchaseforecastheaderid", "zh-CN", "采购预测ID", "采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseforecastline.purchaseforecastheaderid
            new CultureLineSeedItem("entity.purchaseforecastline.purchaseforecastheaderid", "zh-HK", "采购预测ID_hk", "采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.purchaseforecastline.purchaseforecastcode
            new CultureLineSeedItem("entity.purchaseforecastline.purchaseforecastcode", "en-US", "采购预测编码_us", "采购预测编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseforecastline.purchaseforecastcode
            new CultureLineSeedItem("entity.purchaseforecastline.purchaseforecastcode", "ja-JP", "采购预测编码_jp", "采购预测编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseforecastline.purchaseforecastcode
            new CultureLineSeedItem("entity.purchaseforecastline.purchaseforecastcode", "zh-CN", "采购预测编码", "采购预测编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseforecastline.purchaseforecastcode
            new CultureLineSeedItem("entity.purchaseforecastline.purchaseforecastcode", "zh-HK", "采购预测编码_hk", "采购预测编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.purchaseforecastline.linenumber
            new CultureLineSeedItem("entity.purchaseforecastline.linenumber", "en-US", "行号_us", "行号（固定步长=10）"),
            // entity.purchaseforecastline.linenumber
            new CultureLineSeedItem("entity.purchaseforecastline.linenumber", "ja-JP", "行号_jp", "行号（固定步长=10）"),
            // entity.purchaseforecastline.linenumber
            new CultureLineSeedItem("entity.purchaseforecastline.linenumber", "zh-CN", "行号", "行号（固定步长=10）"),
            // entity.purchaseforecastline.linenumber
            new CultureLineSeedItem("entity.purchaseforecastline.linenumber", "zh-HK", "行号_hk", "行号（固定步长=10）"),

            // entity.purchaseforecastline.fiscalyear
            new CultureLineSeedItem("entity.purchaseforecastline.fiscalyear", "en-US", "财年_us", "财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）"),
            // entity.purchaseforecastline.fiscalyear
            new CultureLineSeedItem("entity.purchaseforecastline.fiscalyear", "ja-JP", "财年_jp", "财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）"),
            // entity.purchaseforecastline.fiscalyear
            new CultureLineSeedItem("entity.purchaseforecastline.fiscalyear", "zh-CN", "财年", "财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）"),
            // entity.purchaseforecastline.fiscalyear
            new CultureLineSeedItem("entity.purchaseforecastline.fiscalyear", "zh-HK", "财年_hk", "财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）"),

            // entity.purchaseforecastline.planmonth
            new CultureLineSeedItem("entity.purchaseforecastline.planmonth", "en-US", "计划月份_us", "计划月份（1～12）"),
            // entity.purchaseforecastline.planmonth
            new CultureLineSeedItem("entity.purchaseforecastline.planmonth", "ja-JP", "计划月份_jp", "计划月份（1～12）"),
            // entity.purchaseforecastline.planmonth
            new CultureLineSeedItem("entity.purchaseforecastline.planmonth", "zh-CN", "计划月份", "计划月份（1～12）"),
            // entity.purchaseforecastline.planmonth
            new CultureLineSeedItem("entity.purchaseforecastline.planmonth", "zh-HK", "计划月份_hk", "计划月份（1～12）"),

            // entity.purchaseforecastline.planquantity001
            new CultureLineSeedItem("entity.purchaseforecastline.planquantity001", "en-US", "计划数量版本001_us", "计划数量版本001"),
            // entity.purchaseforecastline.planquantity001
            new CultureLineSeedItem("entity.purchaseforecastline.planquantity001", "ja-JP", "计划数量版本001_jp", "计划数量版本001"),
            // entity.purchaseforecastline.planquantity001
            new CultureLineSeedItem("entity.purchaseforecastline.planquantity001", "zh-CN", "计划数量版本001", "计划数量版本001"),
            // entity.purchaseforecastline.planquantity001
            new CultureLineSeedItem("entity.purchaseforecastline.planquantity001", "zh-HK", "计划数量版本001_hk", "计划数量版本001"),

            // entity.purchaseforecastline.planquantity002
            new CultureLineSeedItem("entity.purchaseforecastline.planquantity002", "en-US", "计划数量版本002_us", "计划数量版本002"),
            // entity.purchaseforecastline.planquantity002
            new CultureLineSeedItem("entity.purchaseforecastline.planquantity002", "ja-JP", "计划数量版本002_jp", "计划数量版本002"),
            // entity.purchaseforecastline.planquantity002
            new CultureLineSeedItem("entity.purchaseforecastline.planquantity002", "zh-CN", "计划数量版本002", "计划数量版本002"),
            // entity.purchaseforecastline.planquantity002
            new CultureLineSeedItem("entity.purchaseforecastline.planquantity002", "zh-HK", "计划数量版本002_hk", "计划数量版本002"),

            // entity.purchaseforecastline.planquantitydelta
            new CultureLineSeedItem("entity.purchaseforecastline.planquantitydelta", "en-US", "计划增减_us", "计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）"),
            // entity.purchaseforecastline.planquantitydelta
            new CultureLineSeedItem("entity.purchaseforecastline.planquantitydelta", "ja-JP", "计划增减_jp", "计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）"),
            // entity.purchaseforecastline.planquantitydelta
            new CultureLineSeedItem("entity.purchaseforecastline.planquantitydelta", "zh-CN", "计划增减", "计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）"),
            // entity.purchaseforecastline.planquantitydelta
            new CultureLineSeedItem("entity.purchaseforecastline.planquantitydelta", "zh-HK", "计划增减_hk", "计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）"),

            // entity.purchaseforecastline.convertedquantity
            new CultureLineSeedItem("entity.purchaseforecastline.convertedquantity", "en-US", "已转采购数量_us", "已转采购数量（基本单位数量）"),
            // entity.purchaseforecastline.convertedquantity
            new CultureLineSeedItem("entity.purchaseforecastline.convertedquantity", "ja-JP", "已转采购数量_jp", "已转采购数量（基本单位数量）"),
            // entity.purchaseforecastline.convertedquantity
            new CultureLineSeedItem("entity.purchaseforecastline.convertedquantity", "zh-CN", "已转采购数量", "已转采购数量（基本单位数量）"),
            // entity.purchaseforecastline.convertedquantity
            new CultureLineSeedItem("entity.purchaseforecastline.convertedquantity", "zh-HK", "已转采购数量_hk", "已转采购数量（基本单位数量）"),

            // entity.purchaseforecastline.estimatedunitprice
            new CultureLineSeedItem("entity.purchaseforecastline.estimatedunitprice", "en-US", "预计单价_us", "预计单价"),
            // entity.purchaseforecastline.estimatedunitprice
            new CultureLineSeedItem("entity.purchaseforecastline.estimatedunitprice", "ja-JP", "预计单价_jp", "预计单价"),
            // entity.purchaseforecastline.estimatedunitprice
            new CultureLineSeedItem("entity.purchaseforecastline.estimatedunitprice", "zh-CN", "预计单价", "预计单价"),
            // entity.purchaseforecastline.estimatedunitprice
            new CultureLineSeedItem("entity.purchaseforecastline.estimatedunitprice", "zh-HK", "预计单价_hk", "预计单价"),

            // entity.purchaseforecastline.estimatedamount
            new CultureLineSeedItem("entity.purchaseforecastline.estimatedamount", "en-US", "预计金额_us", "预计金额"),
            // entity.purchaseforecastline.estimatedamount
            new CultureLineSeedItem("entity.purchaseforecastline.estimatedamount", "ja-JP", "预计金额_jp", "预计金额"),
            // entity.purchaseforecastline.estimatedamount
            new CultureLineSeedItem("entity.purchaseforecastline.estimatedamount", "zh-CN", "预计金额", "预计金额"),
            // entity.purchaseforecastline.estimatedamount
            new CultureLineSeedItem("entity.purchaseforecastline.estimatedamount", "zh-HK", "预计金额_hk", "预计金额"),

            // entity.purchaseforecastline.isobsolete
            new CultureLineSeedItem("entity.purchaseforecastline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseforecastline.isobsolete
            new CultureLineSeedItem("entity.purchaseforecastline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseforecastline.isobsolete
            new CultureLineSeedItem("entity.purchaseforecastline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.purchaseforecastline.isobsolete
            new CultureLineSeedItem("entity.purchaseforecastline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
        cultureLine.ResourceGroup = "Procurement";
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
