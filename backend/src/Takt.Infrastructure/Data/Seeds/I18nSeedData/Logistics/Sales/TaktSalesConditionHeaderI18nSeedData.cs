// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSalesConditionHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesConditionHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSalesConditionHeader 实体国际化翻译种子（键前缀 entity.salesconditionheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesConditionHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesConditionHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesconditionheader 实体翻译...", tenantCode);

        foreach (var item in GetSalesConditionHeaderTranslations())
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

        TaktLogger.Information("TaktSalesConditionHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesConditionHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesconditionheader._self / entity.salesconditionheader.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesConditionHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesconditionheader._self
            new CultureLineSeedItem("entity.salesconditionheader._self", "en-US", "Sales Condition Header Information_us", "实体名称"),
            // entity.salesconditionheader._self
            new CultureLineSeedItem("entity.salesconditionheader._self", "ja-JP", "Takt销售条件信息_jp", "实体名称"),
            // entity.salesconditionheader._self
            new CultureLineSeedItem("entity.salesconditionheader._self", "zh-CN", "Takt销售条件信息", "实体名称"),
            // entity.salesconditionheader._self
            new CultureLineSeedItem("entity.salesconditionheader._self", "zh-HK", "Takt销售条件信息_hk", "实体名称"),

            // entity.salesconditionheader.salesconditioncode
            new CultureLineSeedItem("entity.salesconditionheader.salesconditioncode", "en-US", "定价条件编码_us", "定价条件编码（租户+公司+工厂内唯一；长度 20；前缀 44 + 8 位序号；创建时由规则 LG-SLS-PRC 生成，非手输）"),
            // entity.salesconditionheader.salesconditioncode
            new CultureLineSeedItem("entity.salesconditionheader.salesconditioncode", "ja-JP", "定价条件编码_jp", "定价条件编码（租户+公司+工厂内唯一；长度 20；前缀 44 + 8 位序号；创建时由规则 LG-SLS-PRC 生成，非手输）"),
            // entity.salesconditionheader.salesconditioncode
            new CultureLineSeedItem("entity.salesconditionheader.salesconditioncode", "zh-CN", "定价条件编码", "定价条件编码（租户+公司+工厂内唯一；长度 20；前缀 44 + 8 位序号；创建时由规则 LG-SLS-PRC 生成，非手输）"),
            // entity.salesconditionheader.salesconditioncode
            new CultureLineSeedItem("entity.salesconditionheader.salesconditioncode", "zh-HK", "定价条件编码_hk", "定价条件编码（租户+公司+工厂内唯一；长度 20；前缀 44 + 8 位序号；创建时由规则 LG-SLS-PRC 生成，非手输）"),

            // entity.salesconditionheader.pricetype
            new CultureLineSeedItem("entity.salesconditionheader.pricetype", "en-US", "条件类型_us", "条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）"),
            // entity.salesconditionheader.pricetype
            new CultureLineSeedItem("entity.salesconditionheader.pricetype", "ja-JP", "条件类型_jp", "条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）"),
            // entity.salesconditionheader.pricetype
            new CultureLineSeedItem("entity.salesconditionheader.pricetype", "zh-CN", "条件类型", "条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）"),
            // entity.salesconditionheader.pricetype
            new CultureLineSeedItem("entity.salesconditionheader.pricetype", "zh-HK", "条件类型_hk", "条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）"),

            // entity.salesconditionheader.customercode
            new CultureLineSeedItem("entity.salesconditionheader.customercode", "en-US", "客户_us", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesconditionheader.customercode
            new CultureLineSeedItem("entity.salesconditionheader.customercode", "ja-JP", "客户_jp", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesconditionheader.customercode
            new CultureLineSeedItem("entity.salesconditionheader.customercode", "zh-CN", "客户", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.salesconditionheader.customercode
            new CultureLineSeedItem("entity.salesconditionheader.customercode", "zh-HK", "客户_hk", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.salesconditionheader.materialcode
            new CultureLineSeedItem("entity.salesconditionheader.materialcode", "en-US", "物料_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),
            // entity.salesconditionheader.materialcode
            new CultureLineSeedItem("entity.salesconditionheader.materialcode", "ja-JP", "物料_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),
            // entity.salesconditionheader.materialcode
            new CultureLineSeedItem("entity.salesconditionheader.materialcode", "zh-CN", "物料", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),
            // entity.salesconditionheader.materialcode
            new CultureLineSeedItem("entity.salesconditionheader.materialcode", "zh-HK", "物料_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）"),

            // entity.salesconditionheader.materialdescription
            new CultureLineSeedItem("entity.salesconditionheader.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesconditionheader.materialdescription
            new CultureLineSeedItem("entity.salesconditionheader.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesconditionheader.materialdescription
            new CultureLineSeedItem("entity.salesconditionheader.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.salesconditionheader.materialdescription
            new CultureLineSeedItem("entity.salesconditionheader.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.salesconditionheader.salesgroup
            new CultureLineSeedItem("entity.salesconditionheader.salesgroup", "en-US", "销售组_us", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.salesconditionheader.salesgroup
            new CultureLineSeedItem("entity.salesconditionheader.salesgroup", "ja-JP", "销售组_jp", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.salesconditionheader.salesgroup
            new CultureLineSeedItem("entity.salesconditionheader.salesgroup", "zh-CN", "销售组", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.salesconditionheader.salesgroup
            new CultureLineSeedItem("entity.salesconditionheader.salesgroup", "zh-HK", "销售组_hk", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),

            // entity.salesconditionheader.taxcode
            new CultureLineSeedItem("entity.salesconditionheader.taxcode", "en-US", "税码_us", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.salesconditionheader.taxcode
            new CultureLineSeedItem("entity.salesconditionheader.taxcode", "ja-JP", "税码_jp", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.salesconditionheader.taxcode
            new CultureLineSeedItem("entity.salesconditionheader.taxcode", "zh-CN", "税码", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.salesconditionheader.taxcode
            new CultureLineSeedItem("entity.salesconditionheader.taxcode", "zh-HK", "税码_hk", "税码（选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.salesconditionheader.grbasedinvoiceinspection
            new CultureLineSeedItem("entity.salesconditionheader.grbasedinvoiceinspection", "en-US", "基于收货的发票检验_us", "基于收货的发票检验（字典 sys_yes_no；0=否 1=是）"),
            // entity.salesconditionheader.grbasedinvoiceinspection
            new CultureLineSeedItem("entity.salesconditionheader.grbasedinvoiceinspection", "ja-JP", "基于收货的发票检验_jp", "基于收货的发票检验（字典 sys_yes_no；0=否 1=是）"),
            // entity.salesconditionheader.grbasedinvoiceinspection
            new CultureLineSeedItem("entity.salesconditionheader.grbasedinvoiceinspection", "zh-CN", "基于收货的发票检验", "基于收货的发票检验（字典 sys_yes_no；0=否 1=是）"),
            // entity.salesconditionheader.grbasedinvoiceinspection
            new CultureLineSeedItem("entity.salesconditionheader.grbasedinvoiceinspection", "zh-HK", "基于收货的发票检验_hk", "基于收货的发票检验（字典 sys_yes_no；0=否 1=是）"),

            // entity.salesconditionheader.pricingdatecontrol
            new CultureLineSeedItem("entity.salesconditionheader.pricingdatecontrol", "en-US", "定价日期控制_us", "定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）"),
            // entity.salesconditionheader.pricingdatecontrol
            new CultureLineSeedItem("entity.salesconditionheader.pricingdatecontrol", "ja-JP", "定价日期控制_jp", "定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）"),
            // entity.salesconditionheader.pricingdatecontrol
            new CultureLineSeedItem("entity.salesconditionheader.pricingdatecontrol", "zh-CN", "定价日期控制", "定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）"),
            // entity.salesconditionheader.pricingdatecontrol
            new CultureLineSeedItem("entity.salesconditionheader.pricingdatecontrol", "zh-HK", "定价日期控制_hk", "定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）"),

            // entity.salesconditionheader.validfrom
            new CultureLineSeedItem("entity.salesconditionheader.validfrom", "en-US", "有效起始日_us", "有效起始日"),
            // entity.salesconditionheader.validfrom
            new CultureLineSeedItem("entity.salesconditionheader.validfrom", "ja-JP", "有效起始日_jp", "有效起始日"),
            // entity.salesconditionheader.validfrom
            new CultureLineSeedItem("entity.salesconditionheader.validfrom", "zh-CN", "有效起始日", "有效起始日"),
            // entity.salesconditionheader.validfrom
            new CultureLineSeedItem("entity.salesconditionheader.validfrom", "zh-HK", "有效起始日_hk", "有效起始日"),

            // entity.salesconditionheader.validto
            new CultureLineSeedItem("entity.salesconditionheader.validto", "en-US", "有效截至日_us", "有效截至日"),
            // entity.salesconditionheader.validto
            new CultureLineSeedItem("entity.salesconditionheader.validto", "ja-JP", "有效截至日_jp", "有效截至日"),
            // entity.salesconditionheader.validto
            new CultureLineSeedItem("entity.salesconditionheader.validto", "zh-CN", "有效截至日", "有效截至日"),
            // entity.salesconditionheader.validto
            new CultureLineSeedItem("entity.salesconditionheader.validto", "zh-HK", "有效截至日_hk", "有效截至日"),

            // entity.salesconditionheader.salesquotationheaderid
            new CultureLineSeedItem("entity.salesconditionheader.salesquotationheaderid", "en-US", "来源销售报价ID_us", "来源销售报价 ID（选项 TaktSalesQuotationHeaders/options；DictValue=Id；对应采购侧来源询价）"),
            // entity.salesconditionheader.salesquotationheaderid
            new CultureLineSeedItem("entity.salesconditionheader.salesquotationheaderid", "ja-JP", "来源销售报价ID_jp", "来源销售报价 ID（选项 TaktSalesQuotationHeaders/options；DictValue=Id；对应采购侧来源询价）"),
            // entity.salesconditionheader.salesquotationheaderid
            new CultureLineSeedItem("entity.salesconditionheader.salesquotationheaderid", "zh-CN", "来源销售报价ID", "来源销售报价 ID（选项 TaktSalesQuotationHeaders/options；DictValue=Id；对应采购侧来源询价）"),
            // entity.salesconditionheader.salesquotationheaderid
            new CultureLineSeedItem("entity.salesconditionheader.salesquotationheaderid", "zh-HK", "来源销售报价ID_hk", "来源销售报价 ID（选项 TaktSalesQuotationHeaders/options；DictValue=Id；对应采购侧来源询价）"),

            // entity.salesconditionheader.salesquotationcode
            new CultureLineSeedItem("entity.salesconditionheader.salesquotationcode", "en-US", "来源销售报价编码_us", "来源销售报价编码（冗余）"),
            // entity.salesconditionheader.salesquotationcode
            new CultureLineSeedItem("entity.salesconditionheader.salesquotationcode", "ja-JP", "来源销售报价编码_jp", "来源销售报价编码（冗余）"),
            // entity.salesconditionheader.salesquotationcode
            new CultureLineSeedItem("entity.salesconditionheader.salesquotationcode", "zh-CN", "来源销售报价编码", "来源销售报价编码（冗余）"),
            // entity.salesconditionheader.salesquotationcode
            new CultureLineSeedItem("entity.salesconditionheader.salesquotationcode", "zh-HK", "来源销售报价编码_hk", "来源销售报价编码（冗余）"),

            // entity.salesconditionheader.variablekey
            new CultureLineSeedItem("entity.salesconditionheader.variablekey", "en-US", "可变关键字_us", "可变关键字"),
            // entity.salesconditionheader.variablekey
            new CultureLineSeedItem("entity.salesconditionheader.variablekey", "ja-JP", "可变关键字_jp", "可变关键字"),
            // entity.salesconditionheader.variablekey
            new CultureLineSeedItem("entity.salesconditionheader.variablekey", "zh-CN", "可变关键字", "可变关键字"),
            // entity.salesconditionheader.variablekey
            new CultureLineSeedItem("entity.salesconditionheader.variablekey", "zh-HK", "可变关键字_hk", "可变关键字"),

            // entity.salesconditionheader.lines
            new CultureLineSeedItem("entity.salesconditionheader.lines", "en-US", "定价条件行列表_us", "定价条件行列表（主子表关系）"),
            // entity.salesconditionheader.lines
            new CultureLineSeedItem("entity.salesconditionheader.lines", "ja-JP", "定价条件行列表_jp", "定价条件行列表（主子表关系）"),
            // entity.salesconditionheader.lines
            new CultureLineSeedItem("entity.salesconditionheader.lines", "zh-CN", "定价条件行列表", "定价条件行列表（主子表关系）"),
            // entity.salesconditionheader.lines
            new CultureLineSeedItem("entity.salesconditionheader.lines", "zh-HK", "定价条件行列表_hk", "定价条件行列表（主子表关系）"),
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
