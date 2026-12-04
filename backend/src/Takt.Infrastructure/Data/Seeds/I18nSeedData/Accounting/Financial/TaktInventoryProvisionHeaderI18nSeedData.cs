// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktInventoryProvisionHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktInventoryProvisionHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktInventoryProvisionHeader 实体国际化翻译种子（键前缀 entity.inventoryprovisionheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktInventoryProvisionHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktInventoryProvisionHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 inventoryprovisionheader 实体翻译...", tenantCode);

        foreach (var item in GetInventoryProvisionHeaderTranslations())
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

        TaktLogger.Information("TaktInventoryProvisionHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktInventoryProvisionHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.inventoryprovisionheader._self / entity.inventoryprovisionheader.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetInventoryProvisionHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.inventoryprovisionheader._self
            new CultureLineSeedItem("entity.inventoryprovisionheader._self", "en-US", "Inventory Provision Header Information_us", "实体名称"),
            // entity.inventoryprovisionheader._self
            new CultureLineSeedItem("entity.inventoryprovisionheader._self", "ja-JP", "存货跌价准备计提单据主表信息_jp", "实体名称"),
            // entity.inventoryprovisionheader._self
            new CultureLineSeedItem("entity.inventoryprovisionheader._self", "zh-CN", "存货跌价准备计提单据主表信息", "实体名称"),
            // entity.inventoryprovisionheader._self
            new CultureLineSeedItem("entity.inventoryprovisionheader._self", "zh-HK", "存货跌价准备计提单据主表信息_hk", "实体名称"),

            // entity.inventoryprovisionheader.inventoryprovisioncode
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisioncode", "en-US", "跌价准备编码_us", "跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）"),
            // entity.inventoryprovisionheader.inventoryprovisioncode
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisioncode", "ja-JP", "跌价准备编码_jp", "跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）"),
            // entity.inventoryprovisionheader.inventoryprovisioncode
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisioncode", "zh-CN", "跌价准备编码", "跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）"),
            // entity.inventoryprovisionheader.inventoryprovisioncode
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisioncode", "zh-HK", "跌价准备编码_hk", "跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）"),

            // entity.inventoryprovisionheader.inventoryprovisiontitle
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisiontitle", "en-US", "跌价准备标题_us", "跌价准备标题"),
            // entity.inventoryprovisionheader.inventoryprovisiontitle
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisiontitle", "ja-JP", "跌价准备标题_jp", "跌价准备标题"),
            // entity.inventoryprovisionheader.inventoryprovisiontitle
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisiontitle", "zh-CN", "跌价准备标题", "跌价准备标题"),
            // entity.inventoryprovisionheader.inventoryprovisiontitle
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisiontitle", "zh-HK", "跌价准备标题_hk", "跌价准备标题"),

            // entity.inventoryprovisionheader.periodcode
            new CultureLineSeedItem("entity.inventoryprovisionheader.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；Length=7；资产负债表日所属期间）"),
            // entity.inventoryprovisionheader.periodcode
            new CultureLineSeedItem("entity.inventoryprovisionheader.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；Length=7；资产负债表日所属期间）"),
            // entity.inventoryprovisionheader.periodcode
            new CultureLineSeedItem("entity.inventoryprovisionheader.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；Length=7；资产负债表日所属期间）"),
            // entity.inventoryprovisionheader.periodcode
            new CultureLineSeedItem("entity.inventoryprovisionheader.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；Length=7；资产负债表日所属期间）"),

            // entity.inventoryprovisionheader.provisiondate
            new CultureLineSeedItem("entity.inventoryprovisionheader.provisiondate", "en-US", "计提日期_us", "计提日期（资产负债表日 / 跌价准备确认日）"),
            // entity.inventoryprovisionheader.provisiondate
            new CultureLineSeedItem("entity.inventoryprovisionheader.provisiondate", "ja-JP", "计提日期_jp", "计提日期（资产负债表日 / 跌价准备确认日）"),
            // entity.inventoryprovisionheader.provisiondate
            new CultureLineSeedItem("entity.inventoryprovisionheader.provisiondate", "zh-CN", "计提日期", "计提日期（资产负债表日 / 跌价准备确认日）"),
            // entity.inventoryprovisionheader.provisiondate
            new CultureLineSeedItem("entity.inventoryprovisionheader.provisiondate", "zh-HK", "计提日期_hk", "计提日期（资产负债表日 / 跌价准备确认日）"),

            // entity.inventoryprovisionheader.measurementbasis
            new CultureLineSeedItem("entity.inventoryprovisionheader.measurementbasis", "en-US", "计量基础_us", "计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）"),
            // entity.inventoryprovisionheader.measurementbasis
            new CultureLineSeedItem("entity.inventoryprovisionheader.measurementbasis", "ja-JP", "计量基础_jp", "计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）"),
            // entity.inventoryprovisionheader.measurementbasis
            new CultureLineSeedItem("entity.inventoryprovisionheader.measurementbasis", "zh-CN", "计量基础", "计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）"),
            // entity.inventoryprovisionheader.measurementbasis
            new CultureLineSeedItem("entity.inventoryprovisionheader.measurementbasis", "zh-HK", "计量基础_hk", "计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）"),

            // entity.inventoryprovisionheader.provisionscope
            new CultureLineSeedItem("entity.inventoryprovisionheader.provisionscope", "en-US", "计提范围_us", "计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）"),
            // entity.inventoryprovisionheader.provisionscope
            new CultureLineSeedItem("entity.inventoryprovisionheader.provisionscope", "ja-JP", "计提范围_jp", "计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）"),
            // entity.inventoryprovisionheader.provisionscope
            new CultureLineSeedItem("entity.inventoryprovisionheader.provisionscope", "zh-CN", "计提范围", "计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）"),
            // entity.inventoryprovisionheader.provisionscope
            new CultureLineSeedItem("entity.inventoryprovisionheader.provisionscope", "zh-HK", "计提范围_hk", "计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）"),

            // entity.inventoryprovisionheader.currencycode
            new CultureLineSeedItem("entity.inventoryprovisionheader.currencycode", "en-US", "币种_us", "币种（字典 accounting_financial_currency_code；ISO 4217）"),
            // entity.inventoryprovisionheader.currencycode
            new CultureLineSeedItem("entity.inventoryprovisionheader.currencycode", "ja-JP", "币种_jp", "币种（字典 accounting_financial_currency_code；ISO 4217）"),
            // entity.inventoryprovisionheader.currencycode
            new CultureLineSeedItem("entity.inventoryprovisionheader.currencycode", "zh-CN", "币种", "币种（字典 accounting_financial_currency_code；ISO 4217）"),
            // entity.inventoryprovisionheader.currencycode
            new CultureLineSeedItem("entity.inventoryprovisionheader.currencycode", "zh-HK", "币种_hk", "币种（字典 accounting_financial_currency_code；ISO 4217）"),

            // entity.inventoryprovisionheader.totalextendedcost
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalextendedcost", "en-US", "存货成本金额合计_us", "存货成本金额合计（明细 ExtendedCost 汇总）"),
            // entity.inventoryprovisionheader.totalextendedcost
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalextendedcost", "ja-JP", "存货成本金额合计_jp", "存货成本金额合计（明细 ExtendedCost 汇总）"),
            // entity.inventoryprovisionheader.totalextendedcost
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalextendedcost", "zh-CN", "存货成本金额合计", "存货成本金额合计（明细 ExtendedCost 汇总）"),
            // entity.inventoryprovisionheader.totalextendedcost
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalextendedcost", "zh-HK", "存货成本金额合计_hk", "存货成本金额合计（明细 ExtendedCost 汇总）"),

            // entity.inventoryprovisionheader.totalagingreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalagingreserve", "en-US", "库龄跌价准备合计_us", "库龄跌价准备合计（明细 AgingReserve 汇总）"),
            // entity.inventoryprovisionheader.totalagingreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalagingreserve", "ja-JP", "库龄跌价准备合计_jp", "库龄跌价准备合计（明细 AgingReserve 汇总）"),
            // entity.inventoryprovisionheader.totalagingreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalagingreserve", "zh-CN", "库龄跌价准备合计", "库龄跌价准备合计（明细 AgingReserve 汇总）"),
            // entity.inventoryprovisionheader.totalagingreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalagingreserve", "zh-HK", "库龄跌价准备合计_hk", "库龄跌价准备合计（明细 AgingReserve 汇总）"),

            // entity.inventoryprovisionheader.totalnrvreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalnrvreserve", "en-US", "可变现净值跌价准备合计_us", "可变现净值跌价准备合计（明细 NrvReserve 汇总）"),
            // entity.inventoryprovisionheader.totalnrvreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalnrvreserve", "ja-JP", "可变现净值跌价准备合计_jp", "可变现净值跌价准备合计（明细 NrvReserve 汇总）"),
            // entity.inventoryprovisionheader.totalnrvreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalnrvreserve", "zh-CN", "可变现净值跌价准备合计", "可变现净值跌价准备合计（明细 NrvReserve 汇总）"),
            // entity.inventoryprovisionheader.totalnrvreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalnrvreserve", "zh-HK", "可变现净值跌价准备合计_hk", "可变现净值跌价准备合计（明细 NrvReserve 汇总）"),

            // entity.inventoryprovisionheader.totalfinalreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalfinalreserve", "en-US", "最终跌价准备合计_us", "最终跌价准备合计（明细 FinalReserve 汇总）"),
            // entity.inventoryprovisionheader.totalfinalreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalfinalreserve", "ja-JP", "最终跌价准备合计_jp", "最终跌价准备合计（明细 FinalReserve 汇总）"),
            // entity.inventoryprovisionheader.totalfinalreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalfinalreserve", "zh-CN", "最终跌价准备合计", "最终跌价准备合计（明细 FinalReserve 汇总）"),
            // entity.inventoryprovisionheader.totalfinalreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalfinalreserve", "zh-HK", "最终跌价准备合计_hk", "最终跌价准备合计（明细 FinalReserve 汇总）"),

            // entity.inventoryprovisionheader.totaladjustmentsreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totaladjustmentsreserve", "en-US", "调整跌价准备合计_us", "调整跌价准备合计（明细 AdjustmentsReserve 汇总）"),
            // entity.inventoryprovisionheader.totaladjustmentsreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totaladjustmentsreserve", "ja-JP", "调整跌价准备合计_jp", "调整跌价准备合计（明细 AdjustmentsReserve 汇总）"),
            // entity.inventoryprovisionheader.totaladjustmentsreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totaladjustmentsreserve", "zh-CN", "调整跌价准备合计", "调整跌价准备合计（明细 AdjustmentsReserve 汇总）"),
            // entity.inventoryprovisionheader.totaladjustmentsreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totaladjustmentsreserve", "zh-HK", "调整跌价准备合计_hk", "调整跌价准备合计（明细 AdjustmentsReserve 汇总）"),

            // entity.inventoryprovisionheader.totalbstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalbstockreserve", "en-US", "B类跌价准备合计_us", "B类跌价准备合计（明细 BStockReserve 汇总）"),
            // entity.inventoryprovisionheader.totalbstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalbstockreserve", "ja-JP", "B类跌价准备合计_jp", "B类跌价准备合计（明细 BStockReserve 汇总）"),
            // entity.inventoryprovisionheader.totalbstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalbstockreserve", "zh-CN", "B类跌价准备合计", "B类跌价准备合计（明细 BStockReserve 汇总）"),
            // entity.inventoryprovisionheader.totalbstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalbstockreserve", "zh-HK", "B类跌价准备合计_hk", "B类跌价准备合计（明细 BStockReserve 汇总）"),

            // entity.inventoryprovisionheader.totalcstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalcstockreserve", "en-US", "C类跌价准备合计_us", "C类跌价准备合计（明细 CStockReserve 汇总）"),
            // entity.inventoryprovisionheader.totalcstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalcstockreserve", "ja-JP", "C类跌价准备合计_jp", "C类跌价准备合计（明细 CStockReserve 汇总）"),
            // entity.inventoryprovisionheader.totalcstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalcstockreserve", "zh-CN", "C类跌价准备合计", "C类跌价准备合计（明细 CStockReserve 汇总）"),
            // entity.inventoryprovisionheader.totalcstockreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalcstockreserve", "zh-HK", "C类跌价准备合计_hk", "C类跌价准备合计（明细 CStockReserve 汇总）"),

            // entity.inventoryprovisionheader.totalreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalreserve", "en-US", "跌价准备合计_us", "跌价准备合计（明细 TotalReserve 汇总）"),
            // entity.inventoryprovisionheader.totalreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalreserve", "ja-JP", "跌价准备合计_jp", "跌价准备合计（明细 TotalReserve 汇总）"),
            // entity.inventoryprovisionheader.totalreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalreserve", "zh-CN", "跌价准备合计", "跌价准备合计（明细 TotalReserve 汇总）"),
            // entity.inventoryprovisionheader.totalreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalreserve", "zh-HK", "跌价准备合计_hk", "跌价准备合计（明细 TotalReserve 汇总）"),

            // entity.inventoryprovisionheader.totalcurrentreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalcurrentreserve", "en-US", "现有跌价准备合计_us", "现有跌价准备合计（明细 CurrentReserve 汇总）"),
            // entity.inventoryprovisionheader.totalcurrentreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalcurrentreserve", "ja-JP", "现有跌价准备合计_jp", "现有跌价准备合计（明细 CurrentReserve 汇总）"),
            // entity.inventoryprovisionheader.totalcurrentreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalcurrentreserve", "zh-CN", "现有跌价准备合计", "现有跌价准备合计（明细 CurrentReserve 汇总）"),
            // entity.inventoryprovisionheader.totalcurrentreserve
            new CultureLineSeedItem("entity.inventoryprovisionheader.totalcurrentreserve", "zh-HK", "现有跌价准备合计_hk", "现有跌价准备合计（明细 CurrentReserve 汇总）"),

            // entity.inventoryprovisionheader.totaladdreserverequired
            new CultureLineSeedItem("entity.inventoryprovisionheader.totaladdreserverequired", "en-US", "应补提跌价准备合计_us", "应补提跌价准备合计（明细 AddReserveRequired 汇总）"),
            // entity.inventoryprovisionheader.totaladdreserverequired
            new CultureLineSeedItem("entity.inventoryprovisionheader.totaladdreserverequired", "ja-JP", "应补提跌价准备合计_jp", "应补提跌价准备合计（明细 AddReserveRequired 汇总）"),
            // entity.inventoryprovisionheader.totaladdreserverequired
            new CultureLineSeedItem("entity.inventoryprovisionheader.totaladdreserverequired", "zh-CN", "应补提跌价准备合计", "应补提跌价准备合计（明细 AddReserveRequired 汇总）"),
            // entity.inventoryprovisionheader.totaladdreserverequired
            new CultureLineSeedItem("entity.inventoryprovisionheader.totaladdreserverequired", "zh-HK", "应补提跌价准备合计_hk", "应补提跌价准备合计（明细 AddReserveRequired 汇总）"),

            // entity.inventoryprovisionheader.inventoryprovisionstatus
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisionstatus", "en-US", "跌价准备状态_us", "跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.inventoryprovisionheader.inventoryprovisionstatus
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisionstatus", "ja-JP", "跌价准备状态_jp", "跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.inventoryprovisionheader.inventoryprovisionstatus
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisionstatus", "zh-CN", "跌价准备状态", "跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),
            // entity.inventoryprovisionheader.inventoryprovisionstatus
            new CultureLineSeedItem("entity.inventoryprovisionheader.inventoryprovisionstatus", "zh-HK", "跌价准备状态_hk", "跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）"),

            // entity.inventoryprovisionheader.lines
            new CultureLineSeedItem("entity.inventoryprovisionheader.lines", "en-US", "存货跌价准备明细列表_us", "存货跌价准备明细列表（主子表关系）"),
            // entity.inventoryprovisionheader.lines
            new CultureLineSeedItem("entity.inventoryprovisionheader.lines", "ja-JP", "存货跌价准备明细列表_jp", "存货跌价准备明细列表（主子表关系）"),
            // entity.inventoryprovisionheader.lines
            new CultureLineSeedItem("entity.inventoryprovisionheader.lines", "zh-CN", "存货跌价准备明细列表", "存货跌价准备明细列表（主子表关系）"),
            // entity.inventoryprovisionheader.lines
            new CultureLineSeedItem("entity.inventoryprovisionheader.lines", "zh-HK", "存货跌价准备明细列表_hk", "存货跌价准备明细列表（主子表关系）"),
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
