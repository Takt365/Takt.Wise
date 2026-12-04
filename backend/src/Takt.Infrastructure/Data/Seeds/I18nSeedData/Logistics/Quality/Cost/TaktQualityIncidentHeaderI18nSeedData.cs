// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost
// 文件名称：TaktQualityIncidentHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktQualityIncidentHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost;

/// <summary>
/// TaktQualityIncidentHeader 实体国际化翻译种子（键前缀 entity.qualityincidentheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktQualityIncidentHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktQualityIncidentHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 qualityincidentheader 实体翻译...", tenantCode);

        foreach (var item in GetQualityIncidentHeaderTranslations())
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

        TaktLogger.Information("TaktQualityIncidentHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktQualityIncidentHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.qualityincidentheader._self / entity.qualityincidentheader.{{field}}；ResourceGroup=Cost；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetQualityIncidentHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.qualityincidentheader._self
            new CultureLineSeedItem("entity.qualityincidentheader._self", "en-US", "Quality Incident Header Information_us", "实体名称"),
            // entity.qualityincidentheader._self
            new CultureLineSeedItem("entity.qualityincidentheader._self", "ja-JP", "品质事故主表信息_jp", "实体名称"),
            // entity.qualityincidentheader._self
            new CultureLineSeedItem("entity.qualityincidentheader._self", "zh-CN", "品质事故主表信息", "实体名称"),
            // entity.qualityincidentheader._self
            new CultureLineSeedItem("entity.qualityincidentheader._self", "zh-HK", "品质事故主表信息_hk", "实体名称"),

            // entity.qualityincidentheader.qualityincidentcode
            new CultureLineSeedItem("entity.qualityincidentheader.qualityincidentcode", "en-US", "品质事故编码_us", "品质事故编码(租户+公司+工厂内唯一，如:QI-2026-0001)（前端表单选择编码规则后自动通过 TaktNumbering 品质事故编码规则生成并展示，非手输；单据类型菜单：品质事故）"),
            // entity.qualityincidentheader.qualityincidentcode
            new CultureLineSeedItem("entity.qualityincidentheader.qualityincidentcode", "ja-JP", "品质事故编码_jp", "品质事故编码(租户+公司+工厂内唯一，如:QI-2026-0001)（前端表单选择编码规则后自动通过 TaktNumbering 品质事故编码规则生成并展示，非手输；单据类型菜单：品质事故）"),
            // entity.qualityincidentheader.qualityincidentcode
            new CultureLineSeedItem("entity.qualityincidentheader.qualityincidentcode", "zh-CN", "品质事故编码", "品质事故编码(租户+公司+工厂内唯一，如:QI-2026-0001)（前端表单选择编码规则后自动通过 TaktNumbering 品质事故编码规则生成并展示，非手输；单据类型菜单：品质事故）"),
            // entity.qualityincidentheader.qualityincidentcode
            new CultureLineSeedItem("entity.qualityincidentheader.qualityincidentcode", "zh-HK", "品质事故编码_hk", "品质事故编码(租户+公司+工厂内唯一，如:QI-2026-0001)（前端表单选择编码规则后自动通过 TaktNumbering 品质事故编码规则生成并展示，非手输；单据类型菜单：品质事故）"),

            // entity.qualityincidentheader.incidentdate
            new CultureLineSeedItem("entity.qualityincidentheader.incidentdate", "en-US", "事故日期_us", "事故日期"),
            // entity.qualityincidentheader.incidentdate
            new CultureLineSeedItem("entity.qualityincidentheader.incidentdate", "ja-JP", "事故日期_jp", "事故日期"),
            // entity.qualityincidentheader.incidentdate
            new CultureLineSeedItem("entity.qualityincidentheader.incidentdate", "zh-CN", "事故日期", "事故日期"),
            // entity.qualityincidentheader.incidentdate
            new CultureLineSeedItem("entity.qualityincidentheader.incidentdate", "zh-HK", "事故日期_hk", "事故日期"),

            // entity.qualityincidentheader.indirectmanpowercostperminute
            new CultureLineSeedItem("entity.qualityincidentheader.indirectmanpowercostperminute", "en-US", "间接人员费率_us", "间接人员费率(元/分钟)"),
            // entity.qualityincidentheader.indirectmanpowercostperminute
            new CultureLineSeedItem("entity.qualityincidentheader.indirectmanpowercostperminute", "ja-JP", "间接人员费率_jp", "间接人员费率(元/分钟)"),
            // entity.qualityincidentheader.indirectmanpowercostperminute
            new CultureLineSeedItem("entity.qualityincidentheader.indirectmanpowercostperminute", "zh-CN", "间接人员费率", "间接人员费率(元/分钟)"),
            // entity.qualityincidentheader.indirectmanpowercostperminute
            new CultureLineSeedItem("entity.qualityincidentheader.indirectmanpowercostperminute", "zh-HK", "间接人员费率_hk", "间接人员费率(元/分钟)"),

            // entity.qualityincidentheader.model
            new CultureLineSeedItem("entity.qualityincidentheader.model", "en-US", "机种_us", "机种/产品型号"),
            // entity.qualityincidentheader.model
            new CultureLineSeedItem("entity.qualityincidentheader.model", "ja-JP", "机种_jp", "机种/产品型号"),
            // entity.qualityincidentheader.model
            new CultureLineSeedItem("entity.qualityincidentheader.model", "zh-CN", "机种", "机种/产品型号"),
            // entity.qualityincidentheader.model
            new CultureLineSeedItem("entity.qualityincidentheader.model", "zh-HK", "机种_hk", "机种/产品型号"),

            // entity.qualityincidentheader.incidentreason
            new CultureLineSeedItem("entity.qualityincidentheader.incidentreason", "en-US", "事故内容_us", "事故内容(废弃原因)"),
            // entity.qualityincidentheader.incidentreason
            new CultureLineSeedItem("entity.qualityincidentheader.incidentreason", "ja-JP", "事故内容_jp", "事故内容(废弃原因)"),
            // entity.qualityincidentheader.incidentreason
            new CultureLineSeedItem("entity.qualityincidentheader.incidentreason", "zh-CN", "事故内容", "事故内容(废弃原因)"),
            // entity.qualityincidentheader.incidentreason
            new CultureLineSeedItem("entity.qualityincidentheader.incidentreason", "zh-HK", "事故内容_hk", "事故内容(废弃原因)"),

            // entity.qualityincidentheader.scrapgroupcode
            new CultureLineSeedItem("entity.qualityincidentheader.scrapgroupcode", "en-US", "废弃组编码_us", "废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）"),
            // entity.qualityincidentheader.scrapgroupcode
            new CultureLineSeedItem("entity.qualityincidentheader.scrapgroupcode", "ja-JP", "废弃组编码_jp", "废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）"),
            // entity.qualityincidentheader.scrapgroupcode
            new CultureLineSeedItem("entity.qualityincidentheader.scrapgroupcode", "zh-CN", "废弃组编码", "废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）"),
            // entity.qualityincidentheader.scrapgroupcode
            new CultureLineSeedItem("entity.qualityincidentheader.scrapgroupcode", "zh-HK", "废弃组编码_hk", "废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）"),

            // entity.qualityincidentheader.scrapgroupname
            new CultureLineSeedItem("entity.qualityincidentheader.scrapgroupname", "en-US", "废弃组名称_us", "废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）"),
            // entity.qualityincidentheader.scrapgroupname
            new CultureLineSeedItem("entity.qualityincidentheader.scrapgroupname", "ja-JP", "废弃组名称_jp", "废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）"),
            // entity.qualityincidentheader.scrapgroupname
            new CultureLineSeedItem("entity.qualityincidentheader.scrapgroupname", "zh-CN", "废弃组名称", "废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）"),
            // entity.qualityincidentheader.scrapgroupname
            new CultureLineSeedItem("entity.qualityincidentheader.scrapgroupname", "zh-HK", "废弃组名称_hk", "废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）"),

            // entity.qualityincidentheader.totalscrapquantity
            new CultureLineSeedItem("entity.qualityincidentheader.totalscrapquantity", "en-US", "废弃总数_us", "废弃总数(自动计算 = 各子表废弃数量合计)"),
            // entity.qualityincidentheader.totalscrapquantity
            new CultureLineSeedItem("entity.qualityincidentheader.totalscrapquantity", "ja-JP", "废弃总数_jp", "废弃总数(自动计算 = 各子表废弃数量合计)"),
            // entity.qualityincidentheader.totalscrapquantity
            new CultureLineSeedItem("entity.qualityincidentheader.totalscrapquantity", "zh-CN", "废弃总数", "废弃总数(自动计算 = 各子表废弃数量合计)"),
            // entity.qualityincidentheader.totalscrapquantity
            new CultureLineSeedItem("entity.qualityincidentheader.totalscrapquantity", "zh-HK", "废弃总数_hk", "废弃总数(自动计算 = 各子表废弃数量合计)"),

            // entity.qualityincidentheader.totalscrapcost
            new CultureLineSeedItem("entity.qualityincidentheader.totalscrapcost", "en-US", "总废弃费用_us", "总废弃费用(元,自动计算 = 各子表费用合计)"),
            // entity.qualityincidentheader.totalscrapcost
            new CultureLineSeedItem("entity.qualityincidentheader.totalscrapcost", "ja-JP", "总废弃费用_jp", "总废弃费用(元,自动计算 = 各子表费用合计)"),
            // entity.qualityincidentheader.totalscrapcost
            new CultureLineSeedItem("entity.qualityincidentheader.totalscrapcost", "zh-CN", "总废弃费用", "总废弃费用(元,自动计算 = 各子表费用合计)"),
            // entity.qualityincidentheader.totalscrapcost
            new CultureLineSeedItem("entity.qualityincidentheader.totalscrapcost", "zh-HK", "总废弃费用_hk", "总废弃费用(元,自动计算 = 各子表费用合计)"),

            // entity.qualityincidentheader.currencycode
            new CultureLineSeedItem("entity.qualityincidentheader.currencycode", "en-US", "成本币种_us", "成本币种(CNY/USD/JPY等)"),
            // entity.qualityincidentheader.currencycode
            new CultureLineSeedItem("entity.qualityincidentheader.currencycode", "ja-JP", "成本币种_jp", "成本币种(CNY/USD/JPY等)"),
            // entity.qualityincidentheader.currencycode
            new CultureLineSeedItem("entity.qualityincidentheader.currencycode", "zh-CN", "成本币种", "成本币种(CNY/USD/JPY等)"),
            // entity.qualityincidentheader.currencycode
            new CultureLineSeedItem("entity.qualityincidentheader.currencycode", "zh-HK", "成本币种_hk", "成本币种(CNY/USD/JPY等)"),

            // entity.qualityincidentheader.incidentitems
            new CultureLineSeedItem("entity.qualityincidentheader.incidentitems", "en-US", "事故明细列表_us", "事故明细列表"),
            // entity.qualityincidentheader.incidentitems
            new CultureLineSeedItem("entity.qualityincidentheader.incidentitems", "ja-JP", "事故明细列表_jp", "事故明细列表"),
            // entity.qualityincidentheader.incidentitems
            new CultureLineSeedItem("entity.qualityincidentheader.incidentitems", "zh-CN", "事故明细列表", "事故明细列表"),
            // entity.qualityincidentheader.incidentitems
            new CultureLineSeedItem("entity.qualityincidentheader.incidentitems", "zh-HK", "事故明细列表_hk", "事故明细列表"),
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
        cultureLine.ResourceGroup = "Cost";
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
