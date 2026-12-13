// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesQuotationToolingI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesQuotationTooling 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales;

/// <summary>
/// TaktSalesQuotationTooling 实体国际化翻译种子（键前缀 entity.salesquotationtooling.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesQuotationToolingI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesQuotationTooling 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesquotationtooling 实体翻译...", tenantCode);

        foreach (var item in GetSalesQuotationToolingTranslations())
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

        TaktLogger.Information("TaktSalesQuotationTooling 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesQuotationTooling 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesquotationtooling._self / entity.salesquotationtooling.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesQuotationToolingTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesquotationtooling._self
            new CultureLineSeedItem("entity.salesquotationtooling._self", "en-US", "Sales Quotation Tooling Information_us", "实体名称"),
            // entity.salesquotationtooling._self
            new CultureLineSeedItem("entity.salesquotationtooling._self", "ja-JP", "销售报价模具装备明细信息_jp", "实体名称"),
            // entity.salesquotationtooling._self
            new CultureLineSeedItem("entity.salesquotationtooling._self", "zh-CN", "销售报价模具装备明细信息", "实体名称"),
            // entity.salesquotationtooling._self
            new CultureLineSeedItem("entity.salesquotationtooling._self", "zh-HK", "销售报价模具装备明细信息_hk", "实体名称"),

            // entity.salesquotationtooling.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationheaderid", "en-US", "销售报价ID_us", "销售报价主表 Id"),
            // entity.salesquotationtooling.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationheaderid", "ja-JP", "销售报价ID_jp", "销售报价主表 Id"),
            // entity.salesquotationtooling.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationheaderid", "zh-CN", "销售报价ID", "销售报价主表 Id"),
            // entity.salesquotationtooling.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationheaderid", "zh-HK", "销售报价ID_hk", "销售报价主表 Id"),

            // entity.salesquotationtooling.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationproductid", "en-US", "销售报价产品ID_us", "销售报价成品/半成品行 Id"),
            // entity.salesquotationtooling.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationproductid", "ja-JP", "销售报价产品ID_jp", "销售报价成品/半成品行 Id"),
            // entity.salesquotationtooling.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationproductid", "zh-CN", "销售报价产品ID", "销售报价成品/半成品行 Id"),
            // entity.salesquotationtooling.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationproductid", "zh-HK", "销售报价产品ID_hk", "销售报价成品/半成品行 Id"),

            // entity.salesquotationtooling.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationcode", "en-US", "销售报价编码_us", "销售报价编码（冗余）"),
            // entity.salesquotationtooling.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationcode", "ja-JP", "销售报价编码_jp", "销售报价编码（冗余）"),
            // entity.salesquotationtooling.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationcode", "zh-CN", "销售报价编码", "销售报价编码（冗余）"),
            // entity.salesquotationtooling.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationcode", "zh-HK", "销售报价编码_hk", "销售报价编码（冗余）"),

            // entity.salesquotationtooling.linenumber
            new CultureLineSeedItem("entity.salesquotationtooling.linenumber", "en-US", "行号_us", "行号（步长 10）"),
            // entity.salesquotationtooling.linenumber
            new CultureLineSeedItem("entity.salesquotationtooling.linenumber", "ja-JP", "行号_jp", "行号（步长 10）"),
            // entity.salesquotationtooling.linenumber
            new CultureLineSeedItem("entity.salesquotationtooling.linenumber", "zh-CN", "行号", "行号（步长 10）"),
            // entity.salesquotationtooling.linenumber
            new CultureLineSeedItem("entity.salesquotationtooling.linenumber", "zh-HK", "行号_hk", "行号（步长 10）"),

            // entity.salesquotationtooling.toolingcode
            new CultureLineSeedItem("entity.salesquotationtooling.toolingcode", "en-US", "模具装备编码_us", "模具装备编码"),
            // entity.salesquotationtooling.toolingcode
            new CultureLineSeedItem("entity.salesquotationtooling.toolingcode", "ja-JP", "模具装备编码_jp", "模具装备编码"),
            // entity.salesquotationtooling.toolingcode
            new CultureLineSeedItem("entity.salesquotationtooling.toolingcode", "zh-CN", "模具装备编码", "模具装备编码"),
            // entity.salesquotationtooling.toolingcode
            new CultureLineSeedItem("entity.salesquotationtooling.toolingcode", "zh-HK", "模具装备编码_hk", "模具装备编码"),

            // entity.salesquotationtooling.toolingdescription
            new CultureLineSeedItem("entity.salesquotationtooling.toolingdescription", "en-US", "模具装备描述_us", "模具装备描述"),
            // entity.salesquotationtooling.toolingdescription
            new CultureLineSeedItem("entity.salesquotationtooling.toolingdescription", "ja-JP", "模具装备描述_jp", "模具装备描述"),
            // entity.salesquotationtooling.toolingdescription
            new CultureLineSeedItem("entity.salesquotationtooling.toolingdescription", "zh-CN", "模具装备描述", "模具装备描述"),
            // entity.salesquotationtooling.toolingdescription
            new CultureLineSeedItem("entity.salesquotationtooling.toolingdescription", "zh-HK", "模具装备描述_hk", "模具装备描述"),

            // entity.salesquotationtooling.toolingquantity
            new CultureLineSeedItem("entity.salesquotationtooling.toolingquantity", "en-US", "模具装备数量_us", "模具装备数量（套/件）"),
            // entity.salesquotationtooling.toolingquantity
            new CultureLineSeedItem("entity.salesquotationtooling.toolingquantity", "ja-JP", "模具装备数量_jp", "模具装备数量（套/件）"),
            // entity.salesquotationtooling.toolingquantity
            new CultureLineSeedItem("entity.salesquotationtooling.toolingquantity", "zh-CN", "模具装备数量", "模具装备数量（套/件）"),
            // entity.salesquotationtooling.toolingquantity
            new CultureLineSeedItem("entity.salesquotationtooling.toolingquantity", "zh-HK", "模具装备数量_hk", "模具装备数量（套/件）"),

            // entity.salesquotationtooling.toolingunitprice
            new CultureLineSeedItem("entity.salesquotationtooling.toolingunitprice", "en-US", "模具装备单价_us", "模具装备单价"),
            // entity.salesquotationtooling.toolingunitprice
            new CultureLineSeedItem("entity.salesquotationtooling.toolingunitprice", "ja-JP", "模具装备单价_jp", "模具装备单价"),
            // entity.salesquotationtooling.toolingunitprice
            new CultureLineSeedItem("entity.salesquotationtooling.toolingunitprice", "zh-CN", "模具装备单价", "模具装备单价"),
            // entity.salesquotationtooling.toolingunitprice
            new CultureLineSeedItem("entity.salesquotationtooling.toolingunitprice", "zh-HK", "模具装备单价_hk", "模具装备单价"),

            // entity.salesquotationtooling.toolingamount
            new CultureLineSeedItem("entity.salesquotationtooling.toolingamount", "en-US", "模具装备金额_us", "模具装备金额（= 模具装备数量 × 模具装备单价）"),
            // entity.salesquotationtooling.toolingamount
            new CultureLineSeedItem("entity.salesquotationtooling.toolingamount", "ja-JP", "模具装备金额_jp", "模具装备金额（= 模具装备数量 × 模具装备单价）"),
            // entity.salesquotationtooling.toolingamount
            new CultureLineSeedItem("entity.salesquotationtooling.toolingamount", "zh-CN", "模具装备金额", "模具装备金额（= 模具装备数量 × 模具装备单价）"),
            // entity.salesquotationtooling.toolingamount
            new CultureLineSeedItem("entity.salesquotationtooling.toolingamount", "zh-HK", "模具装备金额_hk", "模具装备金额（= 模具装备数量 × 模具装备单价）"),

            // entity.salesquotationtooling.amortizationquantity
            new CultureLineSeedItem("entity.salesquotationtooling.amortizationquantity", "en-US", "分摊产量_us", "分摊产量（预计产量；&gt;0 时单件模具装备费=模具装备金额÷分摊产量；否则用 UnitToolingCost 手填）"),
            // entity.salesquotationtooling.amortizationquantity
            new CultureLineSeedItem("entity.salesquotationtooling.amortizationquantity", "ja-JP", "分摊产量_jp", "分摊产量（预计产量；&gt;0 时单件模具装备费=模具装备金额÷分摊产量；否则用 UnitToolingCost 手填）"),
            // entity.salesquotationtooling.amortizationquantity
            new CultureLineSeedItem("entity.salesquotationtooling.amortizationquantity", "zh-CN", "分摊产量", "分摊产量（预计产量；&gt;0 时单件模具装备费=模具装备金额÷分摊产量；否则用 UnitToolingCost 手填）"),
            // entity.salesquotationtooling.amortizationquantity
            new CultureLineSeedItem("entity.salesquotationtooling.amortizationquantity", "zh-HK", "分摊产量_hk", "分摊产量（预计产量；&gt;0 时单件模具装备费=模具装备金额÷分摊产量；否则用 UnitToolingCost 手填）"),

            // entity.salesquotationtooling.unittoolingcost
            new CultureLineSeedItem("entity.salesquotationtooling.unittoolingcost", "en-US", "单件模具装备费_us", "单件模具装备费（分摊后计入成品成本；汇总写入 Product.ToolingCost）"),
            // entity.salesquotationtooling.unittoolingcost
            new CultureLineSeedItem("entity.salesquotationtooling.unittoolingcost", "ja-JP", "单件模具装备费_jp", "单件模具装备费（分摊后计入成品成本；汇总写入 Product.ToolingCost）"),
            // entity.salesquotationtooling.unittoolingcost
            new CultureLineSeedItem("entity.salesquotationtooling.unittoolingcost", "zh-CN", "单件模具装备费", "单件模具装备费（分摊后计入成品成本；汇总写入 Product.ToolingCost）"),
            // entity.salesquotationtooling.unittoolingcost
            new CultureLineSeedItem("entity.salesquotationtooling.unittoolingcost", "zh-HK", "单件模具装备费_hk", "单件模具装备费（分摊后计入成品成本；汇总写入 Product.ToolingCost）"),

            // entity.salesquotationtooling.costingdate
            new CultureLineSeedItem("entity.salesquotationtooling.costingdate", "en-US", "核算日期_us", "核算日期（快照：来源 BOM 成本行核算日；必填；默认当天）"),
            // entity.salesquotationtooling.costingdate
            new CultureLineSeedItem("entity.salesquotationtooling.costingdate", "ja-JP", "核算日期_jp", "核算日期（快照：来源 BOM 成本行核算日；必填；默认当天）"),
            // entity.salesquotationtooling.costingdate
            new CultureLineSeedItem("entity.salesquotationtooling.costingdate", "zh-CN", "核算日期", "核算日期（快照：来源 BOM 成本行核算日；必填；默认当天）"),
            // entity.salesquotationtooling.costingdate
            new CultureLineSeedItem("entity.salesquotationtooling.costingdate", "zh-HK", "核算日期_hk", "核算日期（快照：来源 BOM 成本行核算日；必填；默认当天）"),

            // entity.salesquotationtooling.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationheader", "en-US", "销售报价主表_us", "销售报价主表"),
            // entity.salesquotationtooling.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationheader", "ja-JP", "销售报价主表_jp", "销售报价主表"),
            // entity.salesquotationtooling.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationheader", "zh-CN", "销售报价主表", "销售报价主表"),
            // entity.salesquotationtooling.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationheader", "zh-HK", "销售报价主表_hk", "销售报价主表"),

            // entity.salesquotationtooling.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationproduct", "en-US", "销售报价成品/半成品行_us", "销售报价成品/半成品行"),
            // entity.salesquotationtooling.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationproduct", "ja-JP", "销售报价成品/半成品行_jp", "销售报价成品/半成品行"),
            // entity.salesquotationtooling.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationproduct", "zh-CN", "销售报价成品/半成品行", "销售报价成品/半成品行"),
            // entity.salesquotationtooling.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationtooling.salesquotationproduct", "zh-HK", "销售报价成品/半成品行_hk", "销售报价成品/半成品行"),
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
        cultureLine.ResourceGroup = "Sales";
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
