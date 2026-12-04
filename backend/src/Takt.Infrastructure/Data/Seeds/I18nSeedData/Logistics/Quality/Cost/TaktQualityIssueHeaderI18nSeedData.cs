// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost
// 文件名称：TaktQualityIssueHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktQualityIssueHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktQualityIssueHeader 实体国际化翻译种子（键前缀 entity.qualityissueheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktQualityIssueHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktQualityIssueHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 qualityissueheader 实体翻译...", tenantCode);

        foreach (var item in GetQualityIssueHeaderTranslations())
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

        TaktLogger.Information("TaktQualityIssueHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktQualityIssueHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.qualityissueheader._self / entity.qualityissueheader.{{field}}；ResourceGroup=Cost；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetQualityIssueHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.qualityissueheader._self
            new CultureLineSeedItem("entity.qualityissueheader._self", "en-US", "Quality Issue Header Information_us", "实体名称"),
            // entity.qualityissueheader._self
            new CultureLineSeedItem("entity.qualityissueheader._self", "ja-JP", "品质问题应对主表信息_jp", "实体名称"),
            // entity.qualityissueheader._self
            new CultureLineSeedItem("entity.qualityissueheader._self", "zh-CN", "品质问题应对主表信息", "实体名称"),
            // entity.qualityissueheader._self
            new CultureLineSeedItem("entity.qualityissueheader._self", "zh-HK", "品质问题应对主表信息_hk", "实体名称"),

            // entity.qualityissueheader.qualityissuecode
            new CultureLineSeedItem("entity.qualityissueheader.qualityissuecode", "en-US", "品质问题编码_us", "品质问题编码（租户+公司+工厂内唯一，如：QF-2026-0001；前端表单选择编码规则后自动通过 TaktNumbering 品质问题编码规则生成并展示，非手输；单据类型菜单：品质问题）"),
            // entity.qualityissueheader.qualityissuecode
            new CultureLineSeedItem("entity.qualityissueheader.qualityissuecode", "ja-JP", "品质问题编码_jp", "品质问题编码（租户+公司+工厂内唯一，如：QF-2026-0001；前端表单选择编码规则后自动通过 TaktNumbering 品质问题编码规则生成并展示，非手输；单据类型菜单：品质问题）"),
            // entity.qualityissueheader.qualityissuecode
            new CultureLineSeedItem("entity.qualityissueheader.qualityissuecode", "zh-CN", "品质问题编码", "品质问题编码（租户+公司+工厂内唯一，如：QF-2026-0001；前端表单选择编码规则后自动通过 TaktNumbering 品质问题编码规则生成并展示，非手输；单据类型菜单：品质问题）"),
            // entity.qualityissueheader.qualityissuecode
            new CultureLineSeedItem("entity.qualityissueheader.qualityissuecode", "zh-HK", "品质问题编码_hk", "品质问题编码（租户+公司+工厂内唯一，如：QF-2026-0001；前端表单选择编码规则后自动通过 TaktNumbering 品质问题编码规则生成并展示，非手输；单据类型菜单：品质问题）"),

            // entity.qualityissueheader.issuedate
            new CultureLineSeedItem("entity.qualityissueheader.issuedate", "en-US", "问题日期_us", "问题日期"),
            // entity.qualityissueheader.issuedate
            new CultureLineSeedItem("entity.qualityissueheader.issuedate", "ja-JP", "问题日期_jp", "问题日期"),
            // entity.qualityissueheader.issuedate
            new CultureLineSeedItem("entity.qualityissueheader.issuedate", "zh-CN", "问题日期", "问题日期"),
            // entity.qualityissueheader.issuedate
            new CultureLineSeedItem("entity.qualityissueheader.issuedate", "zh-HK", "问题日期_hk", "问题日期"),

            // entity.qualityissueheader.model
            new CultureLineSeedItem("entity.qualityissueheader.model", "en-US", "机种_us", "机种/产品型号"),
            // entity.qualityissueheader.model
            new CultureLineSeedItem("entity.qualityissueheader.model", "ja-JP", "机种_jp", "机种/产品型号"),
            // entity.qualityissueheader.model
            new CultureLineSeedItem("entity.qualityissueheader.model", "zh-CN", "机种", "机种/产品型号"),
            // entity.qualityissueheader.model
            new CultureLineSeedItem("entity.qualityissueheader.model", "zh-HK", "机种_hk", "机种/产品型号"),

            // entity.qualityissueheader.lot
            new CultureLineSeedItem("entity.qualityissueheader.lot", "en-US", "批次号_us", "批次号/Lot No"),
            // entity.qualityissueheader.lot
            new CultureLineSeedItem("entity.qualityissueheader.lot", "ja-JP", "批次号_jp", "批次号/Lot No"),
            // entity.qualityissueheader.lot
            new CultureLineSeedItem("entity.qualityissueheader.lot", "zh-CN", "批次号", "批次号/Lot No"),
            // entity.qualityissueheader.lot
            new CultureLineSeedItem("entity.qualityissueheader.lot", "zh-HK", "批次号_hk", "批次号/Lot No"),

            // entity.qualityissueheader.qualityproblemsresponse
            new CultureLineSeedItem("entity.qualityissueheader.qualityproblemsresponse", "en-US", "品质问题应对_us", "品质问题应对摘要(汇总说明)"),
            // entity.qualityissueheader.qualityproblemsresponse
            new CultureLineSeedItem("entity.qualityissueheader.qualityproblemsresponse", "ja-JP", "品质问题应对_jp", "品质问题应对摘要(汇总说明)"),
            // entity.qualityissueheader.qualityproblemsresponse
            new CultureLineSeedItem("entity.qualityissueheader.qualityproblemsresponse", "zh-CN", "品质问题应对", "品质问题应对摘要(汇总说明)"),
            // entity.qualityissueheader.qualityproblemsresponse
            new CultureLineSeedItem("entity.qualityissueheader.qualityproblemsresponse", "zh-HK", "品质问题应对_hk", "品质问题应对摘要(汇总说明)"),

            // entity.qualityissueheader.reworkduetodefects
            new CultureLineSeedItem("entity.qualityissueheader.reworkduetodefects", "en-US", "不良改修应对_us", "不良改修应对摘要(汇总说明)"),
            // entity.qualityissueheader.reworkduetodefects
            new CultureLineSeedItem("entity.qualityissueheader.reworkduetodefects", "ja-JP", "不良改修应对_jp", "不良改修应对摘要(汇总说明)"),
            // entity.qualityissueheader.reworkduetodefects
            new CultureLineSeedItem("entity.qualityissueheader.reworkduetodefects", "zh-CN", "不良改修应对", "不良改修应对摘要(汇总说明)"),
            // entity.qualityissueheader.reworkduetodefects
            new CultureLineSeedItem("entity.qualityissueheader.reworkduetodefects", "zh-HK", "不良改修应对_hk", "不良改修应对摘要(汇总说明)"),

            // entity.qualityissueheader.needrework
            new CultureLineSeedItem("entity.qualityissueheader.needrework", "en-US", "是否需要不良改修应对_us", "是否需要不良改修应对(Y/N)"),
            // entity.qualityissueheader.needrework
            new CultureLineSeedItem("entity.qualityissueheader.needrework", "ja-JP", "是否需要不良改修应对_jp", "是否需要不良改修应对(Y/N)"),
            // entity.qualityissueheader.needrework
            new CultureLineSeedItem("entity.qualityissueheader.needrework", "zh-CN", "是否需要不良改修应对", "是否需要不良改修应对(Y/N)"),
            // entity.qualityissueheader.needrework
            new CultureLineSeedItem("entity.qualityissueheader.needrework", "zh-HK", "是否需要不良改修应对_hk", "是否需要不良改修应对(Y/N)"),

            // entity.qualityissueheader.totaltimeminutes
            new CultureLineSeedItem("entity.qualityissueheader.totaltimeminutes", "en-US", "总时间_us", "总时间(分钟,自动计算 = 各子表时间合计)"),
            // entity.qualityissueheader.totaltimeminutes
            new CultureLineSeedItem("entity.qualityissueheader.totaltimeminutes", "ja-JP", "总时间_jp", "总时间(分钟,自动计算 = 各子表时间合计)"),
            // entity.qualityissueheader.totaltimeminutes
            new CultureLineSeedItem("entity.qualityissueheader.totaltimeminutes", "zh-CN", "总时间", "总时间(分钟,自动计算 = 各子表时间合计)"),
            // entity.qualityissueheader.totaltimeminutes
            new CultureLineSeedItem("entity.qualityissueheader.totaltimeminutes", "zh-HK", "总时间_hk", "总时间(分钟,自动计算 = 各子表时间合计)"),

            // entity.qualityissueheader.totalcost
            new CultureLineSeedItem("entity.qualityissueheader.totalcost", "en-US", "总费用_us", "总费用(元,自动计算 = 各子表费用合计)"),
            // entity.qualityissueheader.totalcost
            new CultureLineSeedItem("entity.qualityissueheader.totalcost", "ja-JP", "总费用_jp", "总费用(元,自动计算 = 各子表费用合计)"),
            // entity.qualityissueheader.totalcost
            new CultureLineSeedItem("entity.qualityissueheader.totalcost", "zh-CN", "总费用", "总费用(元,自动计算 = 各子表费用合计)"),
            // entity.qualityissueheader.totalcost
            new CultureLineSeedItem("entity.qualityissueheader.totalcost", "zh-HK", "总费用_hk", "总费用(元,自动计算 = 各子表费用合计)"),

            // entity.qualityissueheader.currencycode
            new CultureLineSeedItem("entity.qualityissueheader.currencycode", "en-US", "成本币种_us", "成本币种（CNY/USD/JPY等）"),
            // entity.qualityissueheader.currencycode
            new CultureLineSeedItem("entity.qualityissueheader.currencycode", "ja-JP", "成本币种_jp", "成本币种（CNY/USD/JPY等）"),
            // entity.qualityissueheader.currencycode
            new CultureLineSeedItem("entity.qualityissueheader.currencycode", "zh-CN", "成本币种", "成本币种（CNY/USD/JPY等）"),
            // entity.qualityissueheader.currencycode
            new CultureLineSeedItem("entity.qualityissueheader.currencycode", "zh-HK", "成本币种_hk", "成本币种（CNY/USD/JPY等）"),

            // entity.qualityissueheader.meetingitems
            new CultureLineSeedItem("entity.qualityissueheader.meetingitems", "en-US", "会议/调查/试验费用明细列表_us", "会议/调查/试验费用明细列表"),
            // entity.qualityissueheader.meetingitems
            new CultureLineSeedItem("entity.qualityissueheader.meetingitems", "ja-JP", "会议/调查/试验费用明细列表_jp", "会议/调查/试验费用明细列表"),
            // entity.qualityissueheader.meetingitems
            new CultureLineSeedItem("entity.qualityissueheader.meetingitems", "zh-CN", "会议/调查/试验费用明细列表", "会议/调查/试验费用明细列表"),
            // entity.qualityissueheader.meetingitems
            new CultureLineSeedItem("entity.qualityissueheader.meetingitems", "zh-HK", "会议/调查/试验费用明细列表_hk", "会议/调查/试验费用明细列表"),

            // entity.qualityissueheader.assyreworkitems
            new CultureLineSeedItem("entity.qualityissueheader.assyreworkitems", "en-US", "组装不良改修应对明细列表_us", "组装不良改修应对明细列表"),
            // entity.qualityissueheader.assyreworkitems
            new CultureLineSeedItem("entity.qualityissueheader.assyreworkitems", "ja-JP", "组装不良改修应对明细列表_jp", "组装不良改修应对明细列表"),
            // entity.qualityissueheader.assyreworkitems
            new CultureLineSeedItem("entity.qualityissueheader.assyreworkitems", "zh-CN", "组装不良改修应对明细列表", "组装不良改修应对明细列表"),
            // entity.qualityissueheader.assyreworkitems
            new CultureLineSeedItem("entity.qualityissueheader.assyreworkitems", "zh-HK", "组装不良改修应对明细列表_hk", "组装不良改修应对明细列表"),

            // entity.qualityissueheader.pcbareworkitems
            new CultureLineSeedItem("entity.qualityissueheader.pcbareworkitems", "en-US", "PCBA不良改修应对明细列表_us", "PCBA不良改修应对明细列表"),
            // entity.qualityissueheader.pcbareworkitems
            new CultureLineSeedItem("entity.qualityissueheader.pcbareworkitems", "ja-JP", "PCBA不良改修应对明细列表_jp", "PCBA不良改修应对明细列表"),
            // entity.qualityissueheader.pcbareworkitems
            new CultureLineSeedItem("entity.qualityissueheader.pcbareworkitems", "zh-CN", "PCBA不良改修应对明细列表", "PCBA不良改修应对明细列表"),
            // entity.qualityissueheader.pcbareworkitems
            new CultureLineSeedItem("entity.qualityissueheader.pcbareworkitems", "zh-HK", "PCBA不良改修应对明细列表_hk", "PCBA不良改修应对明细列表"),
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
