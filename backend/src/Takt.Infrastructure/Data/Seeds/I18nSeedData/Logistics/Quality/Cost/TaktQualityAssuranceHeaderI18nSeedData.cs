// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost
// 文件名称：TaktQualityAssuranceHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktQualityAssuranceHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktQualityAssuranceHeader 实体国际化翻译种子（键前缀 entity.qualityassuranceheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktQualityAssuranceHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktQualityAssuranceHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 qualityassuranceheader 实体翻译...", tenantCode);

        foreach (var item in GetQualityAssuranceHeaderTranslations())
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

        TaktLogger.Information("TaktQualityAssuranceHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktQualityAssuranceHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.qualityassuranceheader._self / entity.qualityassuranceheader.{{field}}；ResourceGroup=Cost；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetQualityAssuranceHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.qualityassuranceheader._self
            new CultureLineSeedItem("entity.qualityassuranceheader._self", "en-US", "Quality Assurance Header Information_us", "实体名称"),
            // entity.qualityassuranceheader._self
            new CultureLineSeedItem("entity.qualityassuranceheader._self", "ja-JP", "品质业务主表信息_jp", "实体名称"),
            // entity.qualityassuranceheader._self
            new CultureLineSeedItem("entity.qualityassuranceheader._self", "zh-CN", "品质业务主表信息", "实体名称"),
            // entity.qualityassuranceheader._self
            new CultureLineSeedItem("entity.qualityassuranceheader._self", "zh-HK", "品质业务主表信息_hk", "实体名称"),

            // entity.qualityassuranceheader.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassuranceheader.qualityassurancecode", "en-US", "品质业务编码_us", "品质业务编码(租户+公司+工厂内唯一，如:QO-2026-0001)（前端表单选择编码规则后自动通过 TaktNumbering 品质业务编码规则生成并展示，非手输；单据类型菜单：品质保证）"),
            // entity.qualityassuranceheader.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassuranceheader.qualityassurancecode", "ja-JP", "品质业务编码_jp", "品质业务编码(租户+公司+工厂内唯一，如:QO-2026-0001)（前端表单选择编码规则后自动通过 TaktNumbering 品质业务编码规则生成并展示，非手输；单据类型菜单：品质保证）"),
            // entity.qualityassuranceheader.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassuranceheader.qualityassurancecode", "zh-CN", "品质业务编码", "品质业务编码(租户+公司+工厂内唯一，如:QO-2026-0001)（前端表单选择编码规则后自动通过 TaktNumbering 品质业务编码规则生成并展示，非手输；单据类型菜单：品质保证）"),
            // entity.qualityassuranceheader.qualityassurancecode
            new CultureLineSeedItem("entity.qualityassuranceheader.qualityassurancecode", "zh-HK", "品质业务编码_hk", "品质业务编码(租户+公司+工厂内唯一，如:QO-2026-0001)（前端表单选择编码规则后自动通过 TaktNumbering 品质业务编码规则生成并展示，非手输；单据类型菜单：品质保证）"),

            // entity.qualityassuranceheader.assurancemonth
            new CultureLineSeedItem("entity.qualityassuranceheader.assurancemonth", "en-US", "业务年月_us", "业务年月(格式:2026-05)"),
            // entity.qualityassuranceheader.assurancemonth
            new CultureLineSeedItem("entity.qualityassuranceheader.assurancemonth", "ja-JP", "业务年月_jp", "业务年月(格式:2026-05)"),
            // entity.qualityassuranceheader.assurancemonth
            new CultureLineSeedItem("entity.qualityassuranceheader.assurancemonth", "zh-CN", "业务年月", "业务年月(格式:2026-05)"),
            // entity.qualityassuranceheader.assurancemonth
            new CultureLineSeedItem("entity.qualityassuranceheader.assurancemonth", "zh-HK", "业务年月_hk", "业务年月(格式:2026-05)"),

            // entity.qualityassuranceheader.customername1
            new CultureLineSeedItem("entity.qualityassuranceheader.customername1", "en-US", "客户名称1_us", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.qualityassuranceheader.customername1
            new CultureLineSeedItem("entity.qualityassuranceheader.customername1", "ja-JP", "客户名称1_jp", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.qualityassuranceheader.customername1
            new CultureLineSeedItem("entity.qualityassuranceheader.customername1", "zh-CN", "客户名称1", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),
            // entity.qualityassuranceheader.customername1
            new CultureLineSeedItem("entity.qualityassuranceheader.customername1", "zh-HK", "客户名称1_hk", "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）"),

            // entity.qualityassuranceheader.debitnotecode
            new CultureLineSeedItem("entity.qualityassuranceheader.debitnotecode", "en-US", "Debit Note No_us", "Debit Note No"),
            // entity.qualityassuranceheader.debitnotecode
            new CultureLineSeedItem("entity.qualityassuranceheader.debitnotecode", "ja-JP", "Debit Note No_jp", "Debit Note No"),
            // entity.qualityassuranceheader.debitnotecode
            new CultureLineSeedItem("entity.qualityassuranceheader.debitnotecode", "zh-CN", "Debit Note No", "Debit Note No"),
            // entity.qualityassuranceheader.debitnotecode
            new CultureLineSeedItem("entity.qualityassuranceheader.debitnotecode", "zh-HK", "Debit Note No_hk", "Debit Note No"),

            // entity.qualityassuranceheader.recordgroupcode
            new CultureLineSeedItem("entity.qualityassuranceheader.recordgroupcode", "en-US", "记录组编码_us", "记录组编码（选项 TaktCostGroups/options?costGroupCategory=1；DictValue=CostGroupCode）"),
            // entity.qualityassuranceheader.recordgroupcode
            new CultureLineSeedItem("entity.qualityassuranceheader.recordgroupcode", "ja-JP", "记录组编码_jp", "记录组编码（选项 TaktCostGroups/options?costGroupCategory=1；DictValue=CostGroupCode）"),
            // entity.qualityassuranceheader.recordgroupcode
            new CultureLineSeedItem("entity.qualityassuranceheader.recordgroupcode", "zh-CN", "记录组编码", "记录组编码（选项 TaktCostGroups/options?costGroupCategory=1；DictValue=CostGroupCode）"),
            // entity.qualityassuranceheader.recordgroupcode
            new CultureLineSeedItem("entity.qualityassuranceheader.recordgroupcode", "zh-HK", "记录组编码_hk", "记录组编码（选项 TaktCostGroups/options?costGroupCategory=1；DictValue=CostGroupCode）"),

            // entity.qualityassuranceheader.recordgroupname
            new CultureLineSeedItem("entity.qualityassuranceheader.recordgroupname", "en-US", "记录组名称_us", "记录组名称（冗余：按 RecordGroupCode 取 TaktCostGroups.CostGroupName 联动）"),
            // entity.qualityassuranceheader.recordgroupname
            new CultureLineSeedItem("entity.qualityassuranceheader.recordgroupname", "ja-JP", "记录组名称_jp", "记录组名称（冗余：按 RecordGroupCode 取 TaktCostGroups.CostGroupName 联动）"),
            // entity.qualityassuranceheader.recordgroupname
            new CultureLineSeedItem("entity.qualityassuranceheader.recordgroupname", "zh-CN", "记录组名称", "记录组名称（冗余：按 RecordGroupCode 取 TaktCostGroups.CostGroupName 联动）"),
            // entity.qualityassuranceheader.recordgroupname
            new CultureLineSeedItem("entity.qualityassuranceheader.recordgroupname", "zh-HK", "记录组名称_hk", "记录组名称（冗余：按 RecordGroupCode 取 TaktCostGroups.CostGroupName 联动）"),

            // entity.qualityassuranceheader.totalqualitycost
            new CultureLineSeedItem("entity.qualityassuranceheader.totalqualitycost", "en-US", "质量总成本_us", "质量总成本(元,自动计算 = 各子表费用合计)"),
            // entity.qualityassuranceheader.totalqualitycost
            new CultureLineSeedItem("entity.qualityassuranceheader.totalqualitycost", "ja-JP", "质量总成本_jp", "质量总成本(元,自动计算 = 各子表费用合计)"),
            // entity.qualityassuranceheader.totalqualitycost
            new CultureLineSeedItem("entity.qualityassuranceheader.totalqualitycost", "zh-CN", "质量总成本", "质量总成本(元,自动计算 = 各子表费用合计)"),
            // entity.qualityassuranceheader.totalqualitycost
            new CultureLineSeedItem("entity.qualityassuranceheader.totalqualitycost", "zh-HK", "质量总成本_hk", "质量总成本(元,自动计算 = 各子表费用合计)"),

            // entity.qualityassuranceheader.currencycode
            new CultureLineSeedItem("entity.qualityassuranceheader.currencycode", "en-US", "成本币种_us", "成本币种(CNY/USD/JPY等)"),
            // entity.qualityassuranceheader.currencycode
            new CultureLineSeedItem("entity.qualityassuranceheader.currencycode", "ja-JP", "成本币种_jp", "成本币种(CNY/USD/JPY等)"),
            // entity.qualityassuranceheader.currencycode
            new CultureLineSeedItem("entity.qualityassuranceheader.currencycode", "zh-CN", "成本币种", "成本币种(CNY/USD/JPY等)"),
            // entity.qualityassuranceheader.currencycode
            new CultureLineSeedItem("entity.qualityassuranceheader.currencycode", "zh-HK", "成本币种_hk", "成本币种(CNY/USD/JPY等)"),

            // entity.qualityassuranceheader.incomingitems
            new CultureLineSeedItem("entity.qualityassuranceheader.incomingitems", "en-US", "来料检验费用明细列表_us", "来料检验费用明细列表"),
            // entity.qualityassuranceheader.incomingitems
            new CultureLineSeedItem("entity.qualityassuranceheader.incomingitems", "ja-JP", "来料检验费用明细列表_jp", "来料检验费用明细列表"),
            // entity.qualityassuranceheader.incomingitems
            new CultureLineSeedItem("entity.qualityassuranceheader.incomingitems", "zh-CN", "来料检验费用明细列表", "来料检验费用明细列表"),
            // entity.qualityassuranceheader.incomingitems
            new CultureLineSeedItem("entity.qualityassuranceheader.incomingitems", "zh-HK", "来料检验费用明细列表_hk", "来料检验费用明细列表"),

            // entity.qualityassuranceheader.firstarticleitems
            new CultureLineSeedItem("entity.qualityassuranceheader.firstarticleitems", "en-US", "初期/定期检定费用明细列表_us", "初期/定期检定费用明细列表"),
            // entity.qualityassuranceheader.firstarticleitems
            new CultureLineSeedItem("entity.qualityassuranceheader.firstarticleitems", "ja-JP", "初期/定期检定费用明细列表_jp", "初期/定期检定费用明细列表"),
            // entity.qualityassuranceheader.firstarticleitems
            new CultureLineSeedItem("entity.qualityassuranceheader.firstarticleitems", "zh-CN", "初期/定期检定费用明细列表", "初期/定期检定费用明细列表"),
            // entity.qualityassuranceheader.firstarticleitems
            new CultureLineSeedItem("entity.qualityassuranceheader.firstarticleitems", "zh-HK", "初期/定期检定费用明细列表_hk", "初期/定期检定费用明细列表"),

            // entity.qualityassuranceheader.calibrationitems
            new CultureLineSeedItem("entity.qualityassuranceheader.calibrationitems", "en-US", "设备校正费用明细列表_us", "设备校正费用明细列表"),
            // entity.qualityassuranceheader.calibrationitems
            new CultureLineSeedItem("entity.qualityassuranceheader.calibrationitems", "ja-JP", "设备校正费用明细列表_jp", "设备校正费用明细列表"),
            // entity.qualityassuranceheader.calibrationitems
            new CultureLineSeedItem("entity.qualityassuranceheader.calibrationitems", "zh-CN", "设备校正费用明细列表", "设备校正费用明细列表"),
            // entity.qualityassuranceheader.calibrationitems
            new CultureLineSeedItem("entity.qualityassuranceheader.calibrationitems", "zh-HK", "设备校正费用明细列表_hk", "设备校正费用明细列表"),

            // entity.qualityassuranceheader.otheritems
            new CultureLineSeedItem("entity.qualityassuranceheader.otheritems", "en-US", "其他通常业务费用明细列表_us", "其他通常业务费用明细列表"),
            // entity.qualityassuranceheader.otheritems
            new CultureLineSeedItem("entity.qualityassuranceheader.otheritems", "ja-JP", "其他通常业务费用明细列表_jp", "其他通常业务费用明细列表"),
            // entity.qualityassuranceheader.otheritems
            new CultureLineSeedItem("entity.qualityassuranceheader.otheritems", "zh-CN", "其他通常业务费用明细列表", "其他通常业务费用明细列表"),
            // entity.qualityassuranceheader.otheritems
            new CultureLineSeedItem("entity.qualityassuranceheader.otheritems", "zh-HK", "其他通常业务费用明细列表_hk", "其他通常业务费用明细列表"),

            // entity.qualityassuranceheader.outgoingitems
            new CultureLineSeedItem("entity.qualityassuranceheader.outgoingitems", "en-US", "出货检验费用明细列表_us", "出货检验费用明细列表"),
            // entity.qualityassuranceheader.outgoingitems
            new CultureLineSeedItem("entity.qualityassuranceheader.outgoingitems", "ja-JP", "出货检验费用明细列表_jp", "出货检验费用明细列表"),
            // entity.qualityassuranceheader.outgoingitems
            new CultureLineSeedItem("entity.qualityassuranceheader.outgoingitems", "zh-CN", "出货检验费用明细列表", "出货检验费用明细列表"),
            // entity.qualityassuranceheader.outgoingitems
            new CultureLineSeedItem("entity.qualityassuranceheader.outgoingitems", "zh-HK", "出货检验费用明细列表_hk", "出货检验费用明细列表"),

            // entity.qualityassuranceheader.reliabilityitems
            new CultureLineSeedItem("entity.qualityassuranceheader.reliabilityitems", "en-US", "信赖性评价/ORT费用明细列表_us", "信赖性评价/ORT费用明细列表"),
            // entity.qualityassuranceheader.reliabilityitems
            new CultureLineSeedItem("entity.qualityassuranceheader.reliabilityitems", "ja-JP", "信赖性评价/ORT费用明细列表_jp", "信赖性评价/ORT费用明细列表"),
            // entity.qualityassuranceheader.reliabilityitems
            new CultureLineSeedItem("entity.qualityassuranceheader.reliabilityitems", "zh-CN", "信赖性评价/ORT费用明细列表", "信赖性评价/ORT费用明细列表"),
            // entity.qualityassuranceheader.reliabilityitems
            new CultureLineSeedItem("entity.qualityassuranceheader.reliabilityitems", "zh-HK", "信赖性评价/ORT费用明细列表_hk", "信赖性评价/ORT费用明细列表"),

            // entity.qualityassuranceheader.customerresponseitems
            new CultureLineSeedItem("entity.qualityassuranceheader.customerresponseitems", "en-US", "顾客品质要求对应费用明细列表_us", "顾客品质要求对应费用明细列表"),
            // entity.qualityassuranceheader.customerresponseitems
            new CultureLineSeedItem("entity.qualityassuranceheader.customerresponseitems", "ja-JP", "顾客品质要求对应费用明细列表_jp", "顾客品质要求对应费用明细列表"),
            // entity.qualityassuranceheader.customerresponseitems
            new CultureLineSeedItem("entity.qualityassuranceheader.customerresponseitems", "zh-CN", "顾客品质要求对应费用明细列表", "顾客品质要求对应费用明细列表"),
            // entity.qualityassuranceheader.customerresponseitems
            new CultureLineSeedItem("entity.qualityassuranceheader.customerresponseitems", "zh-HK", "顾客品质要求对应费用明细列表_hk", "顾客品质要求对应费用明细列表"),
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
