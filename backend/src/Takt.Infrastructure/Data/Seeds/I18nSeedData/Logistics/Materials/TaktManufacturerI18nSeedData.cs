// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials
// 文件名称：TaktManufacturerI18nSeedData.cs
// 创建时间：2026-08-04
// 创建人：Takt365(Auto Generated)
// 功能描述：Manufacturer 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials;

/// <summary>
/// TaktManufacturer 实体国际化翻译种子（键前缀 entity.manufacturer.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktManufacturerI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktManufacturer 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 manufacturer 实体翻译...", tenantCode);

        foreach (var item in GetManufacturerTranslations())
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

        TaktLogger.Information("TaktManufacturer 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktManufacturer 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.manufacturer._self / entity.manufacturer.{{field}}；ResourceGroup=Materials；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetManufacturerTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.manufacturer._self
            new CultureLineSeedItem("entity.manufacturer._self", "en-US", "Manufacturer Information_us", "实体名称"),
            // entity.manufacturer._self
            new CultureLineSeedItem("entity.manufacturer._self", "ja-JP", "Takt制造商信息_jp", "实体名称"),
            // entity.manufacturer._self
            new CultureLineSeedItem("entity.manufacturer._self", "zh-CN", "Takt制造商信息", "实体名称"),
            // entity.manufacturer._self
            new CultureLineSeedItem("entity.manufacturer._self", "zh-HK", "Takt制造商信息_hk", "实体名称"),

            // entity.manufacturer.code
            new CultureLineSeedItem("entity.manufacturer.code", "en-US", "制造商编码_us", "制造商编码（唯一索引）"),
            // entity.manufacturer.code
            new CultureLineSeedItem("entity.manufacturer.code", "ja-JP", "制造商编码_jp", "制造商编码（唯一索引）"),
            // entity.manufacturer.code
            new CultureLineSeedItem("entity.manufacturer.code", "zh-CN", "制造商编码", "制造商编码（唯一索引）"),
            // entity.manufacturer.code
            new CultureLineSeedItem("entity.manufacturer.code", "zh-HK", "制造商编码_hk", "制造商编码（唯一索引）"),

            // entity.manufacturer.name1
            new CultureLineSeedItem("entity.manufacturer.name1", "en-US", "制造商名称1_us", "制造商名称1"),
            // entity.manufacturer.name1
            new CultureLineSeedItem("entity.manufacturer.name1", "ja-JP", "制造商名称1_jp", "制造商名称1"),
            // entity.manufacturer.name1
            new CultureLineSeedItem("entity.manufacturer.name1", "zh-CN", "制造商名称1", "制造商名称1"),
            // entity.manufacturer.name1
            new CultureLineSeedItem("entity.manufacturer.name1", "zh-HK", "制造商名称1_hk", "制造商名称1"),

            // entity.manufacturer.name2
            new CultureLineSeedItem("entity.manufacturer.name2", "en-US", "制造商名称2_us", "制造商名称2"),
            // entity.manufacturer.name2
            new CultureLineSeedItem("entity.manufacturer.name2", "ja-JP", "制造商名称2_jp", "制造商名称2"),
            // entity.manufacturer.name2
            new CultureLineSeedItem("entity.manufacturer.name2", "zh-CN", "制造商名称2", "制造商名称2"),
            // entity.manufacturer.name2
            new CultureLineSeedItem("entity.manufacturer.name2", "zh-HK", "制造商名称2_hk", "制造商名称2"),

            // entity.manufacturer.shortname
            new CultureLineSeedItem("entity.manufacturer.shortname", "en-US", "制造商简称_us", "制造商简称"),
            // entity.manufacturer.shortname
            new CultureLineSeedItem("entity.manufacturer.shortname", "ja-JP", "制造商简称_jp", "制造商简称"),
            // entity.manufacturer.shortname
            new CultureLineSeedItem("entity.manufacturer.shortname", "zh-CN", "制造商简称", "制造商简称"),
            // entity.manufacturer.shortname
            new CultureLineSeedItem("entity.manufacturer.shortname", "zh-HK", "制造商简称_hk", "制造商简称"),

            // entity.manufacturer.type
            new CultureLineSeedItem("entity.manufacturer.type", "en-US", "制造商类型_us", "制造商类型（字典 logistics_procurement_manufacturer_type；0=OEM，1=ODM，2=CM，3=品牌制造商，4=其他）"),
            // entity.manufacturer.type
            new CultureLineSeedItem("entity.manufacturer.type", "ja-JP", "制造商类型_jp", "制造商类型（字典 logistics_procurement_manufacturer_type；0=OEM，1=ODM，2=CM，3=品牌制造商，4=其他）"),
            // entity.manufacturer.type
            new CultureLineSeedItem("entity.manufacturer.type", "zh-CN", "制造商类型", "制造商类型（字典 logistics_procurement_manufacturer_type；0=OEM，1=ODM，2=CM，3=品牌制造商，4=其他）"),
            // entity.manufacturer.type
            new CultureLineSeedItem("entity.manufacturer.type", "zh-HK", "制造商类型_hk", "制造商类型（字典 logistics_procurement_manufacturer_type；0=OEM，1=ODM，2=CM，3=品牌制造商，4=其他）"),

            // entity.manufacturer.industrysector
            new CultureLineSeedItem("entity.manufacturer.industrysector", "en-US", "行业领域_us", "行业领域（字典 logistics_materials_industry_sector；DictValue=A/C/M/P）"),
            // entity.manufacturer.industrysector
            new CultureLineSeedItem("entity.manufacturer.industrysector", "ja-JP", "行业领域_jp", "行业领域（字典 logistics_materials_industry_sector；DictValue=A/C/M/P）"),
            // entity.manufacturer.industrysector
            new CultureLineSeedItem("entity.manufacturer.industrysector", "zh-CN", "行业领域", "行业领域（字典 logistics_materials_industry_sector；DictValue=A/C/M/P）"),
            // entity.manufacturer.industrysector
            new CultureLineSeedItem("entity.manufacturer.industrysector", "zh-HK", "行业领域_hk", "行业领域（字典 logistics_materials_industry_sector；DictValue=A/C/M/P）"),

            // entity.manufacturer.taxnumber
            new CultureLineSeedItem("entity.manufacturer.taxnumber", "en-US", "制造商标识_us", "制造商标识（税务登记证号/统一社会信用代码）"),
            // entity.manufacturer.taxnumber
            new CultureLineSeedItem("entity.manufacturer.taxnumber", "ja-JP", "制造商标识_jp", "制造商标识（税务登记证号/统一社会信用代码）"),
            // entity.manufacturer.taxnumber
            new CultureLineSeedItem("entity.manufacturer.taxnumber", "zh-CN", "制造商标识", "制造商标识（税务登记证号/统一社会信用代码）"),
            // entity.manufacturer.taxnumber
            new CultureLineSeedItem("entity.manufacturer.taxnumber", "zh-HK", "制造商标识_hk", "制造商标识（税务登记证号/统一社会信用代码）"),

            // entity.manufacturer.registrationcountry
            new CultureLineSeedItem("entity.manufacturer.registrationcountry", "en-US", "注册国家_us", "注册国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.manufacturer.registrationcountry
            new CultureLineSeedItem("entity.manufacturer.registrationcountry", "ja-JP", "注册国家_jp", "注册国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.manufacturer.registrationcountry
            new CultureLineSeedItem("entity.manufacturer.registrationcountry", "zh-CN", "注册国家", "注册国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.manufacturer.registrationcountry
            new CultureLineSeedItem("entity.manufacturer.registrationcountry", "zh-HK", "注册国家_hk", "注册国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.manufacturer.registrationprovince
            new CultureLineSeedItem("entity.manufacturer.registrationprovince", "en-US", "注册省_us", "注册省（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),
            // entity.manufacturer.registrationprovince
            new CultureLineSeedItem("entity.manufacturer.registrationprovince", "ja-JP", "注册省_jp", "注册省（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),
            // entity.manufacturer.registrationprovince
            new CultureLineSeedItem("entity.manufacturer.registrationprovince", "zh-CN", "注册省", "注册省（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),
            // entity.manufacturer.registrationprovince
            new CultureLineSeedItem("entity.manufacturer.registrationprovince", "zh-HK", "注册省_hk", "注册省（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),

            // entity.manufacturer.registrationcity
            new CultureLineSeedItem("entity.manufacturer.registrationcity", "en-US", "注册市_us", "注册市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),
            // entity.manufacturer.registrationcity
            new CultureLineSeedItem("entity.manufacturer.registrationcity", "ja-JP", "注册市_jp", "注册市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),
            // entity.manufacturer.registrationcity
            new CultureLineSeedItem("entity.manufacturer.registrationcity", "zh-CN", "注册市", "注册市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),
            // entity.manufacturer.registrationcity
            new CultureLineSeedItem("entity.manufacturer.registrationcity", "zh-HK", "注册市_hk", "注册市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),

            // entity.manufacturer.registrationaddress1
            new CultureLineSeedItem("entity.manufacturer.registrationaddress1", "en-US", "注册地址1_us", "注册地址1"),
            // entity.manufacturer.registrationaddress1
            new CultureLineSeedItem("entity.manufacturer.registrationaddress1", "ja-JP", "注册地址1_jp", "注册地址1"),
            // entity.manufacturer.registrationaddress1
            new CultureLineSeedItem("entity.manufacturer.registrationaddress1", "zh-CN", "注册地址1", "注册地址1"),
            // entity.manufacturer.registrationaddress1
            new CultureLineSeedItem("entity.manufacturer.registrationaddress1", "zh-HK", "注册地址1_hk", "注册地址1"),

            // entity.manufacturer.registrationaddress2
            new CultureLineSeedItem("entity.manufacturer.registrationaddress2", "en-US", "注册地址2_us", "注册地址2"),
            // entity.manufacturer.registrationaddress2
            new CultureLineSeedItem("entity.manufacturer.registrationaddress2", "ja-JP", "注册地址2_jp", "注册地址2"),
            // entity.manufacturer.registrationaddress2
            new CultureLineSeedItem("entity.manufacturer.registrationaddress2", "zh-CN", "注册地址2", "注册地址2"),
            // entity.manufacturer.registrationaddress2
            new CultureLineSeedItem("entity.manufacturer.registrationaddress2", "zh-HK", "注册地址2_hk", "注册地址2"),

            // entity.manufacturer.phone
            new CultureLineSeedItem("entity.manufacturer.phone", "en-US", "制造商电话_us", "制造商电话"),
            // entity.manufacturer.phone
            new CultureLineSeedItem("entity.manufacturer.phone", "ja-JP", "制造商电话_jp", "制造商电话"),
            // entity.manufacturer.phone
            new CultureLineSeedItem("entity.manufacturer.phone", "zh-CN", "制造商电话", "制造商电话"),
            // entity.manufacturer.phone
            new CultureLineSeedItem("entity.manufacturer.phone", "zh-HK", "制造商电话_hk", "制造商电话"),

            // entity.manufacturer.fax
            new CultureLineSeedItem("entity.manufacturer.fax", "en-US", "制造商传真_us", "制造商传真"),
            // entity.manufacturer.fax
            new CultureLineSeedItem("entity.manufacturer.fax", "ja-JP", "制造商传真_jp", "制造商传真"),
            // entity.manufacturer.fax
            new CultureLineSeedItem("entity.manufacturer.fax", "zh-CN", "制造商传真", "制造商传真"),
            // entity.manufacturer.fax
            new CultureLineSeedItem("entity.manufacturer.fax", "zh-HK", "制造商传真_hk", "制造商传真"),

            // entity.manufacturer.email
            new CultureLineSeedItem("entity.manufacturer.email", "en-US", "制造商邮箱_us", "制造商邮箱"),
            // entity.manufacturer.email
            new CultureLineSeedItem("entity.manufacturer.email", "ja-JP", "制造商邮箱_jp", "制造商邮箱"),
            // entity.manufacturer.email
            new CultureLineSeedItem("entity.manufacturer.email", "zh-CN", "制造商邮箱", "制造商邮箱"),
            // entity.manufacturer.email
            new CultureLineSeedItem("entity.manufacturer.email", "zh-HK", "制造商邮箱_hk", "制造商邮箱"),

            // entity.manufacturer.website
            new CultureLineSeedItem("entity.manufacturer.website", "en-US", "制造商网站_us", "制造商网站"),
            // entity.manufacturer.website
            new CultureLineSeedItem("entity.manufacturer.website", "ja-JP", "制造商网站_jp", "制造商网站"),
            // entity.manufacturer.website
            new CultureLineSeedItem("entity.manufacturer.website", "zh-CN", "制造商网站", "制造商网站"),
            // entity.manufacturer.website
            new CultureLineSeedItem("entity.manufacturer.website", "zh-HK", "制造商网站_hk", "制造商网站"),

            // entity.manufacturer.contactperson
            new CultureLineSeedItem("entity.manufacturer.contactperson", "en-US", "联系人_us", "联系人"),
            // entity.manufacturer.contactperson
            new CultureLineSeedItem("entity.manufacturer.contactperson", "ja-JP", "联系人_jp", "联系人"),
            // entity.manufacturer.contactperson
            new CultureLineSeedItem("entity.manufacturer.contactperson", "zh-CN", "联系人", "联系人"),
            // entity.manufacturer.contactperson
            new CultureLineSeedItem("entity.manufacturer.contactperson", "zh-HK", "联系人_hk", "联系人"),

            // entity.manufacturer.contactphone
            new CultureLineSeedItem("entity.manufacturer.contactphone", "en-US", "联系人电话_us", "联系人电话"),
            // entity.manufacturer.contactphone
            new CultureLineSeedItem("entity.manufacturer.contactphone", "ja-JP", "联系人电话_jp", "联系人电话"),
            // entity.manufacturer.contactphone
            new CultureLineSeedItem("entity.manufacturer.contactphone", "zh-CN", "联系人电话", "联系人电话"),
            // entity.manufacturer.contactphone
            new CultureLineSeedItem("entity.manufacturer.contactphone", "zh-HK", "联系人电话_hk", "联系人电话"),

            // entity.manufacturer.contactemail
            new CultureLineSeedItem("entity.manufacturer.contactemail", "en-US", "联系人邮箱_us", "联系人邮箱"),
            // entity.manufacturer.contactemail
            new CultureLineSeedItem("entity.manufacturer.contactemail", "ja-JP", "联系人邮箱_jp", "联系人邮箱"),
            // entity.manufacturer.contactemail
            new CultureLineSeedItem("entity.manufacturer.contactemail", "zh-CN", "联系人邮箱", "联系人邮箱"),
            // entity.manufacturer.contactemail
            new CultureLineSeedItem("entity.manufacturer.contactemail", "zh-HK", "联系人邮箱_hk", "联系人邮箱"),

            // entity.manufacturer.level
            new CultureLineSeedItem("entity.manufacturer.level", "en-US", "制造商等级_us", "制造商等级（字典 logistics_sales_grade；0=普通，1=优选，2=战略，3=临时）"),
            // entity.manufacturer.level
            new CultureLineSeedItem("entity.manufacturer.level", "ja-JP", "制造商等级_jp", "制造商等级（字典 logistics_sales_grade；0=普通，1=优选，2=战略，3=临时）"),
            // entity.manufacturer.level
            new CultureLineSeedItem("entity.manufacturer.level", "zh-CN", "制造商等级", "制造商等级（字典 logistics_sales_grade；0=普通，1=优选，2=战略，3=临时）"),
            // entity.manufacturer.level
            new CultureLineSeedItem("entity.manufacturer.level", "zh-HK", "制造商等级_hk", "制造商等级（字典 logistics_sales_grade；0=普通，1=优选，2=战略，3=临时）"),

            // entity.manufacturer.qualitycertification
            new CultureLineSeedItem("entity.manufacturer.qualitycertification", "en-US", "质量认证_us", "质量认证（字典 logistics_quality_certification；0=无，1=ISO 9001，2=ISO 14001，3=ISO 45001，4=ISO 22000，5=ISO 27001，6=ISO 20000，7=ISO 50001，8=ISO 13485，9=IATF 16949，10=ISO/IEC 17025，11=GB/T 50430）"),
            // entity.manufacturer.qualitycertification
            new CultureLineSeedItem("entity.manufacturer.qualitycertification", "ja-JP", "质量认证_jp", "质量认证（字典 logistics_quality_certification；0=无，1=ISO 9001，2=ISO 14001，3=ISO 45001，4=ISO 22000，5=ISO 27001，6=ISO 20000，7=ISO 50001，8=ISO 13485，9=IATF 16949，10=ISO/IEC 17025，11=GB/T 50430）"),
            // entity.manufacturer.qualitycertification
            new CultureLineSeedItem("entity.manufacturer.qualitycertification", "zh-CN", "质量认证", "质量认证（字典 logistics_quality_certification；0=无，1=ISO 9001，2=ISO 14001，3=ISO 45001，4=ISO 22000，5=ISO 27001，6=ISO 20000，7=ISO 50001，8=ISO 13485，9=IATF 16949，10=ISO/IEC 17025，11=GB/T 50430）"),
            // entity.manufacturer.qualitycertification
            new CultureLineSeedItem("entity.manufacturer.qualitycertification", "zh-HK", "质量认证_hk", "质量认证（字典 logistics_quality_certification；0=无，1=ISO 9001，2=ISO 14001，3=ISO 45001，4=ISO 22000，5=ISO 27001，6=ISO 20000，7=ISO 50001，8=ISO 13485，9=IATF 16949，10=ISO/IEC 17025，11=GB/T 50430）"),

            // entity.manufacturer.evaluationscore
            new CultureLineSeedItem("entity.manufacturer.evaluationscore", "en-US", "评价分数_us", "评价分数（0-100分）"),
            // entity.manufacturer.evaluationscore
            new CultureLineSeedItem("entity.manufacturer.evaluationscore", "ja-JP", "评价分数_jp", "评价分数（0-100分）"),
            // entity.manufacturer.evaluationscore
            new CultureLineSeedItem("entity.manufacturer.evaluationscore", "zh-CN", "评价分数", "评价分数（0-100分）"),
            // entity.manufacturer.evaluationscore
            new CultureLineSeedItem("entity.manufacturer.evaluationscore", "zh-HK", "评价分数_hk", "评价分数（0-100分）"),

            // entity.manufacturer.sortorder
            new CultureLineSeedItem("entity.manufacturer.sortorder", "en-US", "排序号_us", "排序号（越小越靠前）"),
            // entity.manufacturer.sortorder
            new CultureLineSeedItem("entity.manufacturer.sortorder", "ja-JP", "排序号_jp", "排序号（越小越靠前）"),
            // entity.manufacturer.sortorder
            new CultureLineSeedItem("entity.manufacturer.sortorder", "zh-CN", "排序号", "排序号（越小越靠前）"),
            // entity.manufacturer.sortorder
            new CultureLineSeedItem("entity.manufacturer.sortorder", "zh-HK", "排序号_hk", "排序号（越小越靠前）"),

            // entity.manufacturer.status
            new CultureLineSeedItem("entity.manufacturer.status", "en-US", "制造商状态_us", "制造商状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.manufacturer.status
            new CultureLineSeedItem("entity.manufacturer.status", "ja-JP", "制造商状态_jp", "制造商状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.manufacturer.status
            new CultureLineSeedItem("entity.manufacturer.status", "zh-CN", "制造商状态", "制造商状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.manufacturer.status
            new CultureLineSeedItem("entity.manufacturer.status", "zh-HK", "制造商状态_hk", "制造商状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),

            // entity.manufacturer.materials
            new CultureLineSeedItem("entity.manufacturer.materials", "en-US", "导航属性：制造商物料列表_us", "导航属性：制造商物料列表"),
            // entity.manufacturer.materials
            new CultureLineSeedItem("entity.manufacturer.materials", "ja-JP", "导航属性：制造商物料列表_jp", "导航属性：制造商物料列表"),
            // entity.manufacturer.materials
            new CultureLineSeedItem("entity.manufacturer.materials", "zh-CN", "导航属性：制造商物料列表", "导航属性：制造商物料列表"),
            // entity.manufacturer.materials
            new CultureLineSeedItem("entity.manufacturer.materials", "zh-HK", "导航属性：制造商物料列表_hk", "导航属性：制造商物料列表"),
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
        cultureLine.ResourceGroup = "Materials";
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
