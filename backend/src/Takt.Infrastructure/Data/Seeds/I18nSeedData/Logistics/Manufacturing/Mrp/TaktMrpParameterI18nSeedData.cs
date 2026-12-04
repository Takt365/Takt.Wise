// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpParameterI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMrpParameter 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktMrpParameter 实体国际化翻译种子（键前缀 entity.mrpparameter.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMrpParameterI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMrpParameter 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mrpparameter 实体翻译...", tenantCode);

        foreach (var item in GetMrpParameterTranslations())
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

        TaktLogger.Information("TaktMrpParameter 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMrpParameter 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mrpparameter._self / entity.mrpparameter.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMrpParameterTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mrpparameter._self
            new CultureLineSeedItem("entity.mrpparameter._self", "en-US", "Mrp Parameter Information_us", "实体名称"),
            // entity.mrpparameter._self
            new CultureLineSeedItem("entity.mrpparameter._self", "ja-JP", "MRP 参数设置信息_jp", "实体名称"),
            // entity.mrpparameter._self
            new CultureLineSeedItem("entity.mrpparameter._self", "zh-CN", "MRP 参数设置信息", "实体名称"),
            // entity.mrpparameter._self
            new CultureLineSeedItem("entity.mrpparameter._self", "zh-HK", "MRP 参数设置信息_hk", "实体名称"),

            // entity.mrpparameter.parametercode
            new CultureLineSeedItem("entity.mrpparameter.parametercode", "en-US", "参数编码_us", "参数编码（租户+公司+工厂内业务唯一）"),
            // entity.mrpparameter.parametercode
            new CultureLineSeedItem("entity.mrpparameter.parametercode", "ja-JP", "参数编码_jp", "参数编码（租户+公司+工厂内业务唯一）"),
            // entity.mrpparameter.parametercode
            new CultureLineSeedItem("entity.mrpparameter.parametercode", "zh-CN", "参数编码", "参数编码（租户+公司+工厂内业务唯一）"),
            // entity.mrpparameter.parametercode
            new CultureLineSeedItem("entity.mrpparameter.parametercode", "zh-HK", "参数编码_hk", "参数编码（租户+公司+工厂内业务唯一）"),

            // entity.mrpparameter.parametername
            new CultureLineSeedItem("entity.mrpparameter.parametername", "en-US", "参数名称_us", "参数名称"),
            // entity.mrpparameter.parametername
            new CultureLineSeedItem("entity.mrpparameter.parametername", "ja-JP", "参数名称_jp", "参数名称"),
            // entity.mrpparameter.parametername
            new CultureLineSeedItem("entity.mrpparameter.parametername", "zh-CN", "参数名称", "参数名称"),
            // entity.mrpparameter.parametername
            new CultureLineSeedItem("entity.mrpparameter.parametername", "zh-HK", "参数名称_hk", "参数名称"),

            // entity.mrpparameter.bomtype
            new CultureLineSeedItem("entity.mrpparameter.bomtype", "en-US", "BOM类型_us", "BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）"),
            // entity.mrpparameter.bomtype
            new CultureLineSeedItem("entity.mrpparameter.bomtype", "ja-JP", "BOM类型_jp", "BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）"),
            // entity.mrpparameter.bomtype
            new CultureLineSeedItem("entity.mrpparameter.bomtype", "zh-CN", "BOM类型", "BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）"),
            // entity.mrpparameter.bomtype
            new CultureLineSeedItem("entity.mrpparameter.bomtype", "zh-HK", "BOM类型_hk", "BOM 类型（字典 logistics_manufacturing_bom_type；默认 2=制造）"),

            // entity.mrpparameter.maxbomlevel
            new CultureLineSeedItem("entity.mrpparameter.maxbomlevel", "en-US", "最大展开层级_us", "BOM 最大展开层级（1～30；默认 20）"),
            // entity.mrpparameter.maxbomlevel
            new CultureLineSeedItem("entity.mrpparameter.maxbomlevel", "ja-JP", "最大展开层级_jp", "BOM 最大展开层级（1～30；默认 20）"),
            // entity.mrpparameter.maxbomlevel
            new CultureLineSeedItem("entity.mrpparameter.maxbomlevel", "zh-CN", "最大展开层级", "BOM 最大展开层级（1～30；默认 20）"),
            // entity.mrpparameter.maxbomlevel
            new CultureLineSeedItem("entity.mrpparameter.maxbomlevel", "zh-HK", "最大展开层级_hk", "BOM 最大展开层级（1～30；默认 20）"),

            // entity.mrpparameter.includeopenpurchaseorders
            new CultureLineSeedItem("entity.mrpparameter.includeopenpurchaseorders", "en-US", "计入开放采购订单_us", "计入开放采购订单（字典 sys_yes_no；0=否 1=是）"),
            // entity.mrpparameter.includeopenpurchaseorders
            new CultureLineSeedItem("entity.mrpparameter.includeopenpurchaseorders", "ja-JP", "计入开放采购订单_jp", "计入开放采购订单（字典 sys_yes_no；0=否 1=是）"),
            // entity.mrpparameter.includeopenpurchaseorders
            new CultureLineSeedItem("entity.mrpparameter.includeopenpurchaseorders", "zh-CN", "计入开放采购订单", "计入开放采购订单（字典 sys_yes_no；0=否 1=是）"),
            // entity.mrpparameter.includeopenpurchaseorders
            new CultureLineSeedItem("entity.mrpparameter.includeopenpurchaseorders", "zh-HK", "计入开放采购订单_hk", "计入开放采购订单（字典 sys_yes_no；0=否 1=是）"),

            // entity.mrpparameter.includeplannedorders
            new CultureLineSeedItem("entity.mrpparameter.includeplannedorders", "en-US", "计入计划订单_us", "计入计划订单（字典 sys_yes_no；0=否 1=是）"),
            // entity.mrpparameter.includeplannedorders
            new CultureLineSeedItem("entity.mrpparameter.includeplannedorders", "ja-JP", "计入计划订单_jp", "计入计划订单（字典 sys_yes_no；0=否 1=是）"),
            // entity.mrpparameter.includeplannedorders
            new CultureLineSeedItem("entity.mrpparameter.includeplannedorders", "zh-CN", "计入计划订单", "计入计划订单（字典 sys_yes_no；0=否 1=是）"),
            // entity.mrpparameter.includeplannedorders
            new CultureLineSeedItem("entity.mrpparameter.includeplannedorders", "zh-HK", "计入计划订单_hk", "计入计划订单（字典 sys_yes_no；0=否 1=是）"),

            // entity.mrpparameter.considersafetystock
            new CultureLineSeedItem("entity.mrpparameter.considersafetystock", "en-US", "考虑安全库存_us", "考虑安全库存（字典 sys_yes_no；0=否 1=是）"),
            // entity.mrpparameter.considersafetystock
            new CultureLineSeedItem("entity.mrpparameter.considersafetystock", "ja-JP", "考虑安全库存_jp", "考虑安全库存（字典 sys_yes_no；0=否 1=是）"),
            // entity.mrpparameter.considersafetystock
            new CultureLineSeedItem("entity.mrpparameter.considersafetystock", "zh-CN", "考虑安全库存", "考虑安全库存（字典 sys_yes_no；0=否 1=是）"),
            // entity.mrpparameter.considersafetystock
            new CultureLineSeedItem("entity.mrpparameter.considersafetystock", "zh-HK", "考虑安全库存_hk", "考虑安全库存（字典 sys_yes_no；0=否 1=是）"),

            // entity.mrpparameter.lotsizingtype
            new CultureLineSeedItem("entity.mrpparameter.lotsizingtype", "en-US", "批量规则类型_us", "批量规则类型（0=按需订货 1=固定批量 2=周期批量）"),
            // entity.mrpparameter.lotsizingtype
            new CultureLineSeedItem("entity.mrpparameter.lotsizingtype", "ja-JP", "批量规则类型_jp", "批量规则类型（0=按需订货 1=固定批量 2=周期批量）"),
            // entity.mrpparameter.lotsizingtype
            new CultureLineSeedItem("entity.mrpparameter.lotsizingtype", "zh-CN", "批量规则类型", "批量规则类型（0=按需订货 1=固定批量 2=周期批量）"),
            // entity.mrpparameter.lotsizingtype
            new CultureLineSeedItem("entity.mrpparameter.lotsizingtype", "zh-HK", "批量规则类型_hk", "批量规则类型（0=按需订货 1=固定批量 2=周期批量）"),

            // entity.mrpparameter.fixedlotsize
            new CultureLineSeedItem("entity.mrpparameter.fixedlotsize", "en-US", "固定批量_us", "固定批量（LotSizingType=1 时有效）"),
            // entity.mrpparameter.fixedlotsize
            new CultureLineSeedItem("entity.mrpparameter.fixedlotsize", "ja-JP", "固定批量_jp", "固定批量（LotSizingType=1 时有效）"),
            // entity.mrpparameter.fixedlotsize
            new CultureLineSeedItem("entity.mrpparameter.fixedlotsize", "zh-CN", "固定批量", "固定批量（LotSizingType=1 时有效）"),
            // entity.mrpparameter.fixedlotsize
            new CultureLineSeedItem("entity.mrpparameter.fixedlotsize", "zh-HK", "固定批量_hk", "固定批量（LotSizingType=1 时有效）"),

            // entity.mrpparameter.periodschemecode
            new CultureLineSeedItem("entity.mrpparameter.periodschemecode", "en-US", "默认周期方案编码_us", "默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）"),
            // entity.mrpparameter.periodschemecode
            new CultureLineSeedItem("entity.mrpparameter.periodschemecode", "ja-JP", "默认周期方案编码_jp", "默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）"),
            // entity.mrpparameter.periodschemecode
            new CultureLineSeedItem("entity.mrpparameter.periodschemecode", "zh-CN", "默认周期方案编码", "默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）"),
            // entity.mrpparameter.periodschemecode
            new CultureLineSeedItem("entity.mrpparameter.periodschemecode", "zh-HK", "默认周期方案编码_hk", "默认周期方案编码（选项 TaktMrpPeriodSchemes/options；DictValue=PeriodSchemeCode）"),

            // entity.mrpparameter.isdefault
            new CultureLineSeedItem("entity.mrpparameter.isdefault", "en-US", "是否工厂默认_us", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),
            // entity.mrpparameter.isdefault
            new CultureLineSeedItem("entity.mrpparameter.isdefault", "ja-JP", "是否工厂默认_jp", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),
            // entity.mrpparameter.isdefault
            new CultureLineSeedItem("entity.mrpparameter.isdefault", "zh-CN", "是否工厂默认", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),
            // entity.mrpparameter.isdefault
            new CultureLineSeedItem("entity.mrpparameter.isdefault", "zh-HK", "是否工厂默认_hk", "是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）"),

            // entity.mrpparameter.parameterdescription
            new CultureLineSeedItem("entity.mrpparameter.parameterdescription", "en-US", "参数说明_us", "参数说明"),
            // entity.mrpparameter.parameterdescription
            new CultureLineSeedItem("entity.mrpparameter.parameterdescription", "ja-JP", "参数说明_jp", "参数说明"),
            // entity.mrpparameter.parameterdescription
            new CultureLineSeedItem("entity.mrpparameter.parameterdescription", "zh-CN", "参数说明", "参数说明"),
            // entity.mrpparameter.parameterdescription
            new CultureLineSeedItem("entity.mrpparameter.parameterdescription", "zh-HK", "参数说明_hk", "参数说明"),

            // entity.mrpparameter.parameterstatus
            new CultureLineSeedItem("entity.mrpparameter.parameterstatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mrpparameter.parameterstatus
            new CultureLineSeedItem("entity.mrpparameter.parameterstatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mrpparameter.parameterstatus
            new CultureLineSeedItem("entity.mrpparameter.parameterstatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mrpparameter.parameterstatus
            new CultureLineSeedItem("entity.mrpparameter.parameterstatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
