// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktTaxConditionI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktTaxCondition 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial;

/// <summary>
/// TaktTaxCondition 实体国际化翻译种子（键前缀 entity.taxcondition.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktTaxConditionI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktTaxCondition 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 taxcondition 实体翻译...", tenantCode);

        foreach (var item in GetTaxConditionTranslations())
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

        TaktLogger.Information("TaktTaxCondition 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktTaxCondition 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.taxcondition._self / entity.taxcondition.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetTaxConditionTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.taxcondition._self
            new CultureLineSeedItem("entity.taxcondition._self", "en-US", "Tax Condition Information_us", "实体名称"),
            // entity.taxcondition._self
            new CultureLineSeedItem("entity.taxcondition._self", "ja-JP", "税务条件信息_jp", "实体名称"),
            // entity.taxcondition._self
            new CultureLineSeedItem("entity.taxcondition._self", "zh-CN", "税务条件信息", "实体名称"),
            // entity.taxcondition._self
            new CultureLineSeedItem("entity.taxcondition._self", "zh-HK", "税务条件信息_hk", "实体名称"),

            // entity.taxcondition.applicationcode
            new CultureLineSeedItem("entity.taxcondition.applicationcode", "en-US", "应用程序_us", "应用程序（字典 accounting_financial_application；DictValue=BA/TX/V 等）"),
            // entity.taxcondition.applicationcode
            new CultureLineSeedItem("entity.taxcondition.applicationcode", "ja-JP", "应用程序_jp", "应用程序（字典 accounting_financial_application；DictValue=BA/TX/V 等）"),
            // entity.taxcondition.applicationcode
            new CultureLineSeedItem("entity.taxcondition.applicationcode", "zh-CN", "应用程序", "应用程序（字典 accounting_financial_application；DictValue=BA/TX/V 等）"),
            // entity.taxcondition.applicationcode
            new CultureLineSeedItem("entity.taxcondition.applicationcode", "zh-HK", "应用程序_hk", "应用程序（字典 accounting_financial_application；DictValue=BA/TX/V 等）"),

            // entity.taxcondition.conditiontype
            new CultureLineSeedItem("entity.taxcondition.conditiontype", "en-US", "条件类型_us", "条件类型（字典 accounting_financial_condition_type；DictValue=条件类型编码；ExtValue=应用程序）"),
            // entity.taxcondition.conditiontype
            new CultureLineSeedItem("entity.taxcondition.conditiontype", "ja-JP", "条件类型_jp", "条件类型（字典 accounting_financial_condition_type；DictValue=条件类型编码；ExtValue=应用程序）"),
            // entity.taxcondition.conditiontype
            new CultureLineSeedItem("entity.taxcondition.conditiontype", "zh-CN", "条件类型", "条件类型（字典 accounting_financial_condition_type；DictValue=条件类型编码；ExtValue=应用程序）"),
            // entity.taxcondition.conditiontype
            new CultureLineSeedItem("entity.taxcondition.conditiontype", "zh-HK", "条件类型_hk", "条件类型（字典 accounting_financial_condition_type；DictValue=条件类型编码；ExtValue=应用程序）"),

            // entity.taxcondition.countrycode
            new CultureLineSeedItem("entity.taxcondition.countrycode", "en-US", "国家_us", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.taxcondition.countrycode
            new CultureLineSeedItem("entity.taxcondition.countrycode", "ja-JP", "国家_jp", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.taxcondition.countrycode
            new CultureLineSeedItem("entity.taxcondition.countrycode", "zh-CN", "国家", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.taxcondition.countrycode
            new CultureLineSeedItem("entity.taxcondition.countrycode", "zh-HK", "国家_hk", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.taxcondition.taxcode
            new CultureLineSeedItem("entity.taxcondition.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.taxcondition.taxcode
            new CultureLineSeedItem("entity.taxcondition.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.taxcondition.taxcode
            new CultureLineSeedItem("entity.taxcondition.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.taxcondition.taxcode
            new CultureLineSeedItem("entity.taxcondition.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.taxcondition.conditionrecordcode
            new CultureLineSeedItem("entity.taxcondition.conditionrecordcode", "en-US", "条件记录号_us", "条件记录号（长度 10；前端表单选择编码规则后自动通过 TaktNumbering 条件记录号规则生成并展示，非手输；单据类型菜单：税务条件）"),
            // entity.taxcondition.conditionrecordcode
            new CultureLineSeedItem("entity.taxcondition.conditionrecordcode", "ja-JP", "条件记录号_jp", "条件记录号（长度 10；前端表单选择编码规则后自动通过 TaktNumbering 条件记录号规则生成并展示，非手输；单据类型菜单：税务条件）"),
            // entity.taxcondition.conditionrecordcode
            new CultureLineSeedItem("entity.taxcondition.conditionrecordcode", "zh-CN", "条件记录号", "条件记录号（长度 10；前端表单选择编码规则后自动通过 TaktNumbering 条件记录号规则生成并展示，非手输；单据类型菜单：税务条件）"),
            // entity.taxcondition.conditionrecordcode
            new CultureLineSeedItem("entity.taxcondition.conditionrecordcode", "zh-HK", "条件记录号_hk", "条件记录号（长度 10；前端表单选择编码规则后自动通过 TaktNumbering 条件记录号规则生成并展示，非手输；单据类型菜单：税务条件）"),

            // entity.taxcondition.sortorder
            new CultureLineSeedItem("entity.taxcondition.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.taxcondition.sortorder
            new CultureLineSeedItem("entity.taxcondition.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.taxcondition.sortorder
            new CultureLineSeedItem("entity.taxcondition.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.taxcondition.sortorder
            new CultureLineSeedItem("entity.taxcondition.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.taxcondition.status
            new CultureLineSeedItem("entity.taxcondition.status", "en-US", "税务条件状态_us", "税务条件状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.taxcondition.status
            new CultureLineSeedItem("entity.taxcondition.status", "ja-JP", "税务条件状态_jp", "税务条件状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.taxcondition.status
            new CultureLineSeedItem("entity.taxcondition.status", "zh-CN", "税务条件状态", "税务条件状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.taxcondition.status
            new CultureLineSeedItem("entity.taxcondition.status", "zh-HK", "税务条件状态_hk", "税务条件状态（字典 sys_normal_disable；1=启用，0=禁用）"),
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
        cultureLine.ResourceGroup = "Financial";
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
