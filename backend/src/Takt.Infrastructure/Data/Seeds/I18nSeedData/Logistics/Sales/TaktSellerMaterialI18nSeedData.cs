// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktSellerMaterialI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：SellerMaterial 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSellerMaterial 实体国际化翻译种子（键前缀 entity.sellermaterial.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSellerMaterialI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSellerMaterial 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sellermaterial 实体翻译...", tenantCode);

        foreach (var item in GetSellerMaterialTranslations())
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

        TaktLogger.Information("TaktSellerMaterial 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSellerMaterial 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sellermaterial._self / entity.sellermaterial.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSellerMaterialTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sellermaterial._self
            new CultureLineSeedItem("entity.sellermaterial._self", "en-US", "Seller Material Information_us", "实体名称"),
            // entity.sellermaterial._self
            new CultureLineSeedItem("entity.sellermaterial._self", "ja-JP", "Takt销售商物料信息_jp", "实体名称"),
            // entity.sellermaterial._self
            new CultureLineSeedItem("entity.sellermaterial._self", "zh-CN", "Takt销售商物料信息", "实体名称"),
            // entity.sellermaterial._self
            new CultureLineSeedItem("entity.sellermaterial._self", "zh-HK", "Takt销售商物料信息_hk", "实体名称"),

            // entity.sellermaterial.customercode
            new CultureLineSeedItem("entity.sellermaterial.customercode", "en-US", "客户编码_us", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode；可空）"),
            // entity.sellermaterial.customercode
            new CultureLineSeedItem("entity.sellermaterial.customercode", "ja-JP", "客户编码_jp", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode；可空）"),
            // entity.sellermaterial.customercode
            new CultureLineSeedItem("entity.sellermaterial.customercode", "zh-CN", "客户编码", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode；可空）"),
            // entity.sellermaterial.customercode
            new CultureLineSeedItem("entity.sellermaterial.customercode", "zh-HK", "客户编码_hk", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode；可空）"),

            // entity.sellermaterial.customershortname
            new CultureLineSeedItem("entity.sellermaterial.customershortname", "en-US", "客户简称_us", "客户简称（冗余）"),
            // entity.sellermaterial.customershortname
            new CultureLineSeedItem("entity.sellermaterial.customershortname", "ja-JP", "客户简称_jp", "客户简称（冗余）"),
            // entity.sellermaterial.customershortname
            new CultureLineSeedItem("entity.sellermaterial.customershortname", "zh-CN", "客户简称", "客户简称（冗余）"),
            // entity.sellermaterial.customershortname
            new CultureLineSeedItem("entity.sellermaterial.customershortname", "zh-HK", "客户简称_hk", "客户简称（冗余）"),

            // entity.sellermaterial.clientcode
            new CultureLineSeedItem("entity.sellermaterial.clientcode", "en-US", "客户端编码_us", "客户端编码（选项 TaktClients/options；DictValue=ClientCode；可空）"),
            // entity.sellermaterial.clientcode
            new CultureLineSeedItem("entity.sellermaterial.clientcode", "ja-JP", "客户端编码_jp", "客户端编码（选项 TaktClients/options；DictValue=ClientCode；可空）"),
            // entity.sellermaterial.clientcode
            new CultureLineSeedItem("entity.sellermaterial.clientcode", "zh-CN", "客户端编码", "客户端编码（选项 TaktClients/options；DictValue=ClientCode；可空）"),
            // entity.sellermaterial.clientcode
            new CultureLineSeedItem("entity.sellermaterial.clientcode", "zh-HK", "客户端编码_hk", "客户端编码（选项 TaktClients/options；DictValue=ClientCode；可空）"),

            // entity.sellermaterial.clientshortname
            new CultureLineSeedItem("entity.sellermaterial.clientshortname", "en-US", "客户端简称_us", "客户端简称（冗余）"),
            // entity.sellermaterial.clientshortname
            new CultureLineSeedItem("entity.sellermaterial.clientshortname", "ja-JP", "客户端简称_jp", "客户端简称（冗余）"),
            // entity.sellermaterial.clientshortname
            new CultureLineSeedItem("entity.sellermaterial.clientshortname", "zh-CN", "客户端简称", "客户端简称（冗余）"),
            // entity.sellermaterial.clientshortname
            new CultureLineSeedItem("entity.sellermaterial.clientshortname", "zh-HK", "客户端简称_hk", "客户端简称（冗余）"),

            // entity.sellermaterial.materialtype
            new CultureLineSeedItem("entity.sellermaterial.materialtype", "en-US", "物料类型_us", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB/HERS 等；默认 HERS）"),
            // entity.sellermaterial.materialtype
            new CultureLineSeedItem("entity.sellermaterial.materialtype", "ja-JP", "物料类型_jp", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB/HERS 等；默认 HERS）"),
            // entity.sellermaterial.materialtype
            new CultureLineSeedItem("entity.sellermaterial.materialtype", "zh-CN", "物料类型", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB/HERS 等；默认 HERS）"),
            // entity.sellermaterial.materialtype
            new CultureLineSeedItem("entity.sellermaterial.materialtype", "zh-HK", "物料类型_hk", "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB/HERS 等；默认 HERS）"),

            // entity.sellermaterial.materialgroup
            new CultureLineSeedItem("entity.sellermaterial.materialgroup", "en-US", "物料组_us", "物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）"),
            // entity.sellermaterial.materialgroup
            new CultureLineSeedItem("entity.sellermaterial.materialgroup", "ja-JP", "物料组_jp", "物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）"),
            // entity.sellermaterial.materialgroup
            new CultureLineSeedItem("entity.sellermaterial.materialgroup", "zh-CN", "物料组", "物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）"),
            // entity.sellermaterial.materialgroup
            new CultureLineSeedItem("entity.sellermaterial.materialgroup", "zh-HK", "物料组_hk", "物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）"),

            // entity.sellermaterial.internalmaterialcode
            new CultureLineSeedItem("entity.sellermaterial.internalmaterialcode", "en-US", "内部物料编码_us", "内部物料编码（物料编码后缀区分多销售商/多来源，如物料编码+1、+2、+3）"),
            // entity.sellermaterial.internalmaterialcode
            new CultureLineSeedItem("entity.sellermaterial.internalmaterialcode", "ja-JP", "内部物料编码_jp", "内部物料编码（物料编码后缀区分多销售商/多来源，如物料编码+1、+2、+3）"),
            // entity.sellermaterial.internalmaterialcode
            new CultureLineSeedItem("entity.sellermaterial.internalmaterialcode", "zh-CN", "内部物料编码", "内部物料编码（物料编码后缀区分多销售商/多来源，如物料编码+1、+2、+3）"),
            // entity.sellermaterial.internalmaterialcode
            new CultureLineSeedItem("entity.sellermaterial.internalmaterialcode", "zh-HK", "内部物料编码_hk", "内部物料编码（物料编码后缀区分多销售商/多来源，如物料编码+1、+2、+3）"),

            // entity.sellermaterial.materialcode
            new CultureLineSeedItem("entity.sellermaterial.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sellermaterial.materialcode
            new CultureLineSeedItem("entity.sellermaterial.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sellermaterial.materialcode
            new CultureLineSeedItem("entity.sellermaterial.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sellermaterial.materialcode
            new CultureLineSeedItem("entity.sellermaterial.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.sellermaterial.materialdescription
            new CultureLineSeedItem("entity.sellermaterial.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.sellermaterial.materialdescription
            new CultureLineSeedItem("entity.sellermaterial.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.sellermaterial.materialdescription
            new CultureLineSeedItem("entity.sellermaterial.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.sellermaterial.materialdescription
            new CultureLineSeedItem("entity.sellermaterial.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.sellermaterial.code
            new CultureLineSeedItem("entity.sellermaterial.code", "en-US", "销售商物料编码_us", "销售商物料编码（销售商内部的物料编码；前端表单选择编码规则后自动通过 TaktNumbering 销售商物料编码规则生成并展示，非手输；单据类型菜单：销售商物料）"),
            // entity.sellermaterial.code
            new CultureLineSeedItem("entity.sellermaterial.code", "ja-JP", "销售商物料编码_jp", "销售商物料编码（销售商内部的物料编码；前端表单选择编码规则后自动通过 TaktNumbering 销售商物料编码规则生成并展示，非手输；单据类型菜单：销售商物料）"),
            // entity.sellermaterial.code
            new CultureLineSeedItem("entity.sellermaterial.code", "zh-CN", "销售商物料编码", "销售商物料编码（销售商内部的物料编码；前端表单选择编码规则后自动通过 TaktNumbering 销售商物料编码规则生成并展示，非手输；单据类型菜单：销售商物料）"),
            // entity.sellermaterial.code
            new CultureLineSeedItem("entity.sellermaterial.code", "zh-HK", "销售商物料编码_hk", "销售商物料编码（销售商内部的物料编码；前端表单选择编码规则后自动通过 TaktNumbering 销售商物料编码规则生成并展示，非手输；单据类型菜单：销售商物料）"),

            // entity.sellermaterial.description
            new CultureLineSeedItem("entity.sellermaterial.description", "en-US", "销售商物料描述_us", "销售商物料描述"),
            // entity.sellermaterial.description
            new CultureLineSeedItem("entity.sellermaterial.description", "ja-JP", "销售商物料描述_jp", "销售商物料描述"),
            // entity.sellermaterial.description
            new CultureLineSeedItem("entity.sellermaterial.description", "zh-CN", "销售商物料描述", "销售商物料描述"),
            // entity.sellermaterial.description
            new CultureLineSeedItem("entity.sellermaterial.description", "zh-HK", "销售商物料描述_hk", "销售商物料描述"),

            // entity.sellermaterial.specification
            new CultureLineSeedItem("entity.sellermaterial.specification", "en-US", "销售商物料规格_us", "销售商物料规格"),
            // entity.sellermaterial.specification
            new CultureLineSeedItem("entity.sellermaterial.specification", "ja-JP", "销售商物料规格_jp", "销售商物料规格"),
            // entity.sellermaterial.specification
            new CultureLineSeedItem("entity.sellermaterial.specification", "zh-CN", "销售商物料规格", "销售商物料规格"),
            // entity.sellermaterial.specification
            new CultureLineSeedItem("entity.sellermaterial.specification", "zh-HK", "销售商物料规格_hk", "销售商物料规格"),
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
