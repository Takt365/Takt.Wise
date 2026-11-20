// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesQuotationOperationI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesQuotationOperation 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSalesQuotationOperation 实体国际化翻译种子（键前缀 entity.salesquotationoperation.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesQuotationOperationI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesQuotationOperation 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesquotationoperation 实体翻译...", tenantCode);

        foreach (var item in GetSalesQuotationOperationTranslations())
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

        TaktLogger.Information("TaktSalesQuotationOperation 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesQuotationOperation 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesquotationoperation._self / entity.salesquotationoperation.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesQuotationOperationTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesquotationoperation._self
            new CultureLineSeedItem("entity.salesquotationoperation._self", "en-US", "Sales Quotation Operation Information_us", "实体名称"),
            // entity.salesquotationoperation._self
            new CultureLineSeedItem("entity.salesquotationoperation._self", "ja-JP", "销售报价工序快照信息_jp", "实体名称"),
            // entity.salesquotationoperation._self
            new CultureLineSeedItem("entity.salesquotationoperation._self", "zh-CN", "销售报价工序快照信息", "实体名称"),
            // entity.salesquotationoperation._self
            new CultureLineSeedItem("entity.salesquotationoperation._self", "zh-HK", "销售报价工序快照信息_hk", "实体名称"),

            // entity.salesquotationoperation.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationheaderid", "en-US", "销售报价ID_us", "销售报价主表 Id"),
            // entity.salesquotationoperation.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationheaderid", "ja-JP", "销售报价ID_jp", "销售报价主表 Id"),
            // entity.salesquotationoperation.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationheaderid", "zh-CN", "销售报价ID", "销售报价主表 Id"),
            // entity.salesquotationoperation.salesquotationheaderid
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationheaderid", "zh-HK", "销售报价ID_hk", "销售报价主表 Id"),

            // entity.salesquotationoperation.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationproductid", "en-US", "销售报价产品ID_us", "销售报价成品/半成品行 Id"),
            // entity.salesquotationoperation.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationproductid", "ja-JP", "销售报价产品ID_jp", "销售报价成品/半成品行 Id"),
            // entity.salesquotationoperation.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationproductid", "zh-CN", "销售报价产品ID", "销售报价成品/半成品行 Id"),
            // entity.salesquotationoperation.salesquotationproductid
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationproductid", "zh-HK", "销售报价产品ID_hk", "销售报价成品/半成品行 Id"),

            // entity.salesquotationoperation.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationcode", "en-US", "销售报价编码_us", "销售报价编码（冗余）"),
            // entity.salesquotationoperation.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationcode", "ja-JP", "销售报价编码_jp", "销售报价编码（冗余）"),
            // entity.salesquotationoperation.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationcode", "zh-CN", "销售报价编码", "销售报价编码（冗余）"),
            // entity.salesquotationoperation.salesquotationcode
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationcode", "zh-HK", "销售报价编码_hk", "销售报价编码（冗余）"),

            // entity.salesquotationoperation.linenumber
            new CultureLineSeedItem("entity.salesquotationoperation.linenumber", "en-US", "行号_us", "行号（步长 10）"),
            // entity.salesquotationoperation.linenumber
            new CultureLineSeedItem("entity.salesquotationoperation.linenumber", "ja-JP", "行号_jp", "行号（步长 10）"),
            // entity.salesquotationoperation.linenumber
            new CultureLineSeedItem("entity.salesquotationoperation.linenumber", "zh-CN", "行号", "行号（步长 10）"),
            // entity.salesquotationoperation.linenumber
            new CultureLineSeedItem("entity.salesquotationoperation.linenumber", "zh-HK", "行号_hk", "行号（步长 10）"),

            // entity.salesquotationoperation.routingcode
            new CultureLineSeedItem("entity.salesquotationoperation.routingcode", "en-US", "工艺路线编码_us", "工艺路线编码（快照；无路由时为空）"),
            // entity.salesquotationoperation.routingcode
            new CultureLineSeedItem("entity.salesquotationoperation.routingcode", "ja-JP", "工艺路线编码_jp", "工艺路线编码（快照；无路由时为空）"),
            // entity.salesquotationoperation.routingcode
            new CultureLineSeedItem("entity.salesquotationoperation.routingcode", "zh-CN", "工艺路线编码", "工艺路线编码（快照；无路由时为空）"),
            // entity.salesquotationoperation.routingcode
            new CultureLineSeedItem("entity.salesquotationoperation.routingcode", "zh-HK", "工艺路线编码_hk", "工艺路线编码（快照；无路由时为空）"),

            // entity.salesquotationoperation.workcenter
            new CultureLineSeedItem("entity.salesquotationoperation.workcenter", "en-US", "工作中心_us", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.salesquotationoperation.workcenter
            new CultureLineSeedItem("entity.salesquotationoperation.workcenter", "ja-JP", "工作中心_jp", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.salesquotationoperation.workcenter
            new CultureLineSeedItem("entity.salesquotationoperation.workcenter", "zh-CN", "工作中心", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.salesquotationoperation.workcenter
            new CultureLineSeedItem("entity.salesquotationoperation.workcenter", "zh-HK", "工作中心_hk", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),

            // entity.salesquotationoperation.operationdesc
            new CultureLineSeedItem("entity.salesquotationoperation.operationdesc", "en-US", "工序描述_us", "工序描述"),
            // entity.salesquotationoperation.operationdesc
            new CultureLineSeedItem("entity.salesquotationoperation.operationdesc", "ja-JP", "工序描述_jp", "工序描述"),
            // entity.salesquotationoperation.operationdesc
            new CultureLineSeedItem("entity.salesquotationoperation.operationdesc", "zh-CN", "工序描述", "工序描述"),
            // entity.salesquotationoperation.operationdesc
            new CultureLineSeedItem("entity.salesquotationoperation.operationdesc", "zh-HK", "工序描述_hk", "工序描述"),

            // entity.salesquotationoperation.standardminutes
            new CultureLineSeedItem("entity.salesquotationoperation.standardminutes", "en-US", "标准工时_us", "标准工时（分钟）"),
            // entity.salesquotationoperation.standardminutes
            new CultureLineSeedItem("entity.salesquotationoperation.standardminutes", "ja-JP", "标准工时_jp", "标准工时（分钟）"),
            // entity.salesquotationoperation.standardminutes
            new CultureLineSeedItem("entity.salesquotationoperation.standardminutes", "zh-CN", "标准工时", "标准工时（分钟）"),
            // entity.salesquotationoperation.standardminutes
            new CultureLineSeedItem("entity.salesquotationoperation.standardminutes", "zh-HK", "标准工时_hk", "标准工时（分钟）"),

            // entity.salesquotationoperation.standardshorts
            new CultureLineSeedItem("entity.salesquotationoperation.standardshorts", "en-US", "标准点数_us", "标准点数"),
            // entity.salesquotationoperation.standardshorts
            new CultureLineSeedItem("entity.salesquotationoperation.standardshorts", "ja-JP", "标准点数_jp", "标准点数"),
            // entity.salesquotationoperation.standardshorts
            new CultureLineSeedItem("entity.salesquotationoperation.standardshorts", "zh-CN", "标准点数", "标准点数"),
            // entity.salesquotationoperation.standardshorts
            new CultureLineSeedItem("entity.salesquotationoperation.standardshorts", "zh-HK", "标准点数_hk", "标准点数"),

            // entity.salesquotationoperation.convertedminutes
            new CultureLineSeedItem("entity.salesquotationoperation.convertedminutes", "en-US", "转换工时_us", "转换后标准工时（分钟）"),
            // entity.salesquotationoperation.convertedminutes
            new CultureLineSeedItem("entity.salesquotationoperation.convertedminutes", "ja-JP", "转换工时_jp", "转换后标准工时（分钟）"),
            // entity.salesquotationoperation.convertedminutes
            new CultureLineSeedItem("entity.salesquotationoperation.convertedminutes", "zh-CN", "转换工时", "转换后标准工时（分钟）"),
            // entity.salesquotationoperation.convertedminutes
            new CultureLineSeedItem("entity.salesquotationoperation.convertedminutes", "zh-HK", "转换工时_hk", "转换后标准工时（分钟）"),

            // entity.salesquotationoperation.laborcost
            new CultureLineSeedItem("entity.salesquotationoperation.laborcost", "en-US", "人工费_us", "人工费（本工序；分钟小时 × Header.LaborHourRate）"),
            // entity.salesquotationoperation.laborcost
            new CultureLineSeedItem("entity.salesquotationoperation.laborcost", "ja-JP", "人工费_jp", "人工费（本工序；分钟小时 × Header.LaborHourRate）"),
            // entity.salesquotationoperation.laborcost
            new CultureLineSeedItem("entity.salesquotationoperation.laborcost", "zh-CN", "人工费", "人工费（本工序；分钟小时 × Header.LaborHourRate）"),
            // entity.salesquotationoperation.laborcost
            new CultureLineSeedItem("entity.salesquotationoperation.laborcost", "zh-HK", "人工费_hk", "人工费（本工序；分钟小时 × Header.LaborHourRate）"),

            // entity.salesquotationoperation.manufacturingcost
            new CultureLineSeedItem("entity.salesquotationoperation.manufacturingcost", "en-US", "制造费_us", "制造费（本工序；分钟小时 × Header.ManufacturingHourRate）"),
            // entity.salesquotationoperation.manufacturingcost
            new CultureLineSeedItem("entity.salesquotationoperation.manufacturingcost", "ja-JP", "制造费_jp", "制造费（本工序；分钟小时 × Header.ManufacturingHourRate）"),
            // entity.salesquotationoperation.manufacturingcost
            new CultureLineSeedItem("entity.salesquotationoperation.manufacturingcost", "zh-CN", "制造费", "制造费（本工序；分钟小时 × Header.ManufacturingHourRate）"),
            // entity.salesquotationoperation.manufacturingcost
            new CultureLineSeedItem("entity.salesquotationoperation.manufacturingcost", "zh-HK", "制造费_hk", "制造费（本工序；分钟小时 × Header.ManufacturingHourRate）"),

            // entity.salesquotationoperation.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationheader", "en-US", "销售报价主表_us", "销售报价主表"),
            // entity.salesquotationoperation.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationheader", "ja-JP", "销售报价主表_jp", "销售报价主表"),
            // entity.salesquotationoperation.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationheader", "zh-CN", "销售报价主表", "销售报价主表"),
            // entity.salesquotationoperation.salesquotationheader
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationheader", "zh-HK", "销售报价主表_hk", "销售报价主表"),

            // entity.salesquotationoperation.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationproduct", "en-US", "销售报价成品/半成品行_us", "销售报价成品/半成品行"),
            // entity.salesquotationoperation.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationproduct", "ja-JP", "销售报价成品/半成品行_jp", "销售报价成品/半成品行"),
            // entity.salesquotationoperation.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationproduct", "zh-CN", "销售报价成品/半成品行", "销售报价成品/半成品行"),
            // entity.salesquotationoperation.salesquotationproduct
            new CultureLineSeedItem("entity.salesquotationoperation.salesquotationproduct", "zh-HK", "销售报价成品/半成品行_hk", "销售报价成品/半成品行"),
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
