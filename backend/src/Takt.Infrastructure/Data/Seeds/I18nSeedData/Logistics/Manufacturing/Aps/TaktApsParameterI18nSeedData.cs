// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktApsParameterI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktApsParameter 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktApsParameter 实体国际化翻译种子（键前缀 entity.apsparameter.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktApsParameterI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktApsParameter 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 apsparameter 实体翻译...", tenantCode);

        foreach (var item in GetApsParameterTranslations())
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

        TaktLogger.Information("TaktApsParameter 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktApsParameter 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.apsparameter._self / entity.apsparameter.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetApsParameterTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.apsparameter._self
            new CultureLineSeedItem("entity.apsparameter._self", "en-US", "Aps Parameter Information_us", "实体名称"),
            // entity.apsparameter._self
            new CultureLineSeedItem("entity.apsparameter._self", "ja-JP", "APS 参数设置信息_jp", "实体名称"),
            // entity.apsparameter._self
            new CultureLineSeedItem("entity.apsparameter._self", "zh-CN", "APS 参数设置信息", "实体名称"),
            // entity.apsparameter._self
            new CultureLineSeedItem("entity.apsparameter._self", "zh-HK", "APS 参数设置信息_hk", "实体名称"),

            // entity.apsparameter.parametercode
            new CultureLineSeedItem("entity.apsparameter.parametercode", "en-US", "参数编码_us", "参数编码（租户+公司+工厂内业务唯一）"),
            // entity.apsparameter.parametercode
            new CultureLineSeedItem("entity.apsparameter.parametercode", "ja-JP", "参数编码_jp", "参数编码（租户+公司+工厂内业务唯一）"),
            // entity.apsparameter.parametercode
            new CultureLineSeedItem("entity.apsparameter.parametercode", "zh-CN", "参数编码", "参数编码（租户+公司+工厂内业务唯一）"),
            // entity.apsparameter.parametercode
            new CultureLineSeedItem("entity.apsparameter.parametercode", "zh-HK", "参数编码_hk", "参数编码（租户+公司+工厂内业务唯一）"),

            // entity.apsparameter.parametername
            new CultureLineSeedItem("entity.apsparameter.parametername", "en-US", "参数名称_us", "参数名称"),
            // entity.apsparameter.parametername
            new CultureLineSeedItem("entity.apsparameter.parametername", "ja-JP", "参数名称_jp", "参数名称"),
            // entity.apsparameter.parametername
            new CultureLineSeedItem("entity.apsparameter.parametername", "zh-CN", "参数名称", "参数名称"),
            // entity.apsparameter.parametername
            new CultureLineSeedItem("entity.apsparameter.parametername", "zh-HK", "参数名称_hk", "参数名称"),

            // entity.apsparameter.defaulthorizondays
            new CultureLineSeedItem("entity.apsparameter.defaulthorizondays", "en-US", "默认展望天数_us", "默认展望天数（1～365；默认 14）"),
            // entity.apsparameter.defaulthorizondays
            new CultureLineSeedItem("entity.apsparameter.defaulthorizondays", "ja-JP", "默认展望天数_jp", "默认展望天数（1～365；默认 14）"),
            // entity.apsparameter.defaulthorizondays
            new CultureLineSeedItem("entity.apsparameter.defaulthorizondays", "zh-CN", "默认展望天数", "默认展望天数（1～365；默认 14）"),
            // entity.apsparameter.defaulthorizondays
            new CultureLineSeedItem("entity.apsparameter.defaulthorizondays", "zh-HK", "默认展望天数_hk", "默认展望天数（1～365；默认 14）"),

            // entity.apsparameter.allowoverload
            new CultureLineSeedItem("entity.apsparameter.allowoverload", "en-US", "允许资源过载_us", "允许资源过载（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsparameter.allowoverload
            new CultureLineSeedItem("entity.apsparameter.allowoverload", "ja-JP", "允许资源过载_jp", "允许资源过载（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsparameter.allowoverload
            new CultureLineSeedItem("entity.apsparameter.allowoverload", "zh-CN", "允许资源过载", "允许资源过载（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsparameter.allowoverload
            new CultureLineSeedItem("entity.apsparameter.allowoverload", "zh-HK", "允许资源过载_hk", "允许资源过载（字典 sys_yes_no；0=否 1=是）"),

            // entity.apsparameter.considerchangeover
            new CultureLineSeedItem("entity.apsparameter.considerchangeover", "en-US", "考虑换型时间_us", "考虑换型时间（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsparameter.considerchangeover
            new CultureLineSeedItem("entity.apsparameter.considerchangeover", "ja-JP", "考虑换型时间_jp", "考虑换型时间（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsparameter.considerchangeover
            new CultureLineSeedItem("entity.apsparameter.considerchangeover", "zh-CN", "考虑换型时间", "考虑换型时间（字典 sys_yes_no；0=否 1=是）"),
            // entity.apsparameter.considerchangeover
            new CultureLineSeedItem("entity.apsparameter.considerchangeover", "zh-HK", "考虑换型时间_hk", "考虑换型时间（字典 sys_yes_no；0=否 1=是）"),

            // entity.apsparameter.forwardscheduling
            new CultureLineSeedItem("entity.apsparameter.forwardscheduling", "en-US", "正向排程_us", "正向排程（字典 sys_yes_no；1=正向 0=逆向）"),
            // entity.apsparameter.forwardscheduling
            new CultureLineSeedItem("entity.apsparameter.forwardscheduling", "ja-JP", "正向排程_jp", "正向排程（字典 sys_yes_no；1=正向 0=逆向）"),
            // entity.apsparameter.forwardscheduling
            new CultureLineSeedItem("entity.apsparameter.forwardscheduling", "zh-CN", "正向排程", "正向排程（字典 sys_yes_no；1=正向 0=逆向）"),
            // entity.apsparameter.forwardscheduling
            new CultureLineSeedItem("entity.apsparameter.forwardscheduling", "zh-HK", "正向排程_hk", "正向排程（字典 sys_yes_no；1=正向 0=逆向）"),

            // entity.apsparameter.maxsplitcount
            new CultureLineSeedItem("entity.apsparameter.maxsplitcount", "en-US", "单订单最大拆分数_us", "单订单最大拆分数（1～99；默认 10）"),
            // entity.apsparameter.maxsplitcount
            new CultureLineSeedItem("entity.apsparameter.maxsplitcount", "ja-JP", "单订单最大拆分数_jp", "单订单最大拆分数（1～99；默认 10）"),
            // entity.apsparameter.maxsplitcount
            new CultureLineSeedItem("entity.apsparameter.maxsplitcount", "zh-CN", "单订单最大拆分数", "单订单最大拆分数（1～99；默认 10）"),
            // entity.apsparameter.maxsplitcount
            new CultureLineSeedItem("entity.apsparameter.maxsplitcount", "zh-HK", "单订单最大拆分数_hk", "单订单最大拆分数（1～99；默认 10）"),

            // entity.apsparameter.schedulerulecode
            new CultureLineSeedItem("entity.apsparameter.schedulerulecode", "en-US", "默认排程规则编码_us", "默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）"),
            // entity.apsparameter.schedulerulecode
            new CultureLineSeedItem("entity.apsparameter.schedulerulecode", "ja-JP", "默认排程规则编码_jp", "默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）"),
            // entity.apsparameter.schedulerulecode
            new CultureLineSeedItem("entity.apsparameter.schedulerulecode", "zh-CN", "默认排程规则编码", "默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）"),
            // entity.apsparameter.schedulerulecode
            new CultureLineSeedItem("entity.apsparameter.schedulerulecode", "zh-HK", "默认排程规则编码_hk", "默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）"),

            // entity.apsparameter.isdefault
            new CultureLineSeedItem("entity.apsparameter.isdefault", "en-US", "是否工厂默认_us", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),
            // entity.apsparameter.isdefault
            new CultureLineSeedItem("entity.apsparameter.isdefault", "ja-JP", "是否工厂默认_jp", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),
            // entity.apsparameter.isdefault
            new CultureLineSeedItem("entity.apsparameter.isdefault", "zh-CN", "是否工厂默认", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),
            // entity.apsparameter.isdefault
            new CultureLineSeedItem("entity.apsparameter.isdefault", "zh-HK", "是否工厂默认_hk", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),

            // entity.apsparameter.parameterdescription
            new CultureLineSeedItem("entity.apsparameter.parameterdescription", "en-US", "参数说明_us", "参数说明"),
            // entity.apsparameter.parameterdescription
            new CultureLineSeedItem("entity.apsparameter.parameterdescription", "ja-JP", "参数说明_jp", "参数说明"),
            // entity.apsparameter.parameterdescription
            new CultureLineSeedItem("entity.apsparameter.parameterdescription", "zh-CN", "参数说明", "参数说明"),
            // entity.apsparameter.parameterdescription
            new CultureLineSeedItem("entity.apsparameter.parameterdescription", "zh-HK", "参数说明_hk", "参数说明"),

            // entity.apsparameter.parameterstatus
            new CultureLineSeedItem("entity.apsparameter.parameterstatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsparameter.parameterstatus
            new CultureLineSeedItem("entity.apsparameter.parameterstatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsparameter.parameterstatus
            new CultureLineSeedItem("entity.apsparameter.parameterstatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.apsparameter.parameterstatus
            new CultureLineSeedItem("entity.apsparameter.parameterstatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
