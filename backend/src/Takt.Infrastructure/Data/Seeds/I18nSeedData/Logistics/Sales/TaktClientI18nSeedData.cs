// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Sales
// 文件名称：TaktClientI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：Client 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktClient 实体国际化翻译种子（键前缀 entity.client.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktClientI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktClient 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 client 实体翻译...", tenantCode);

        foreach (var item in GetClientTranslations())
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

        TaktLogger.Information("TaktClient 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktClient 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.client._self / entity.client.{{field}}；ResourceGroup=Sales；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetClientTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.client._self
            new CultureLineSeedItem("entity.client._self", "en-US", "Client Information_us", "实体名称"),
            // entity.client._self
            new CultureLineSeedItem("entity.client._self", "ja-JP", "Takt客户端信息信息_jp", "实体名称"),
            // entity.client._self
            new CultureLineSeedItem("entity.client._self", "zh-CN", "Takt客户端信息信息", "实体名称"),
            // entity.client._self
            new CultureLineSeedItem("entity.client._self", "zh-HK", "Takt客户端信息信息_hk", "实体名称"),

            // entity.client.code
            new CultureLineSeedItem("entity.client.code", "en-US", "客户端编码_us", "客户端编码（与租户、公司、销售组织共同唯一；前缀 CA + 5 位序号；创建时由规则 LG-CLT 生成，非手输）"),
            // entity.client.code
            new CultureLineSeedItem("entity.client.code", "ja-JP", "客户端编码_jp", "客户端编码（与租户、公司、销售组织共同唯一；前缀 CA + 5 位序号；创建时由规则 LG-CLT 生成，非手输）"),
            // entity.client.code
            new CultureLineSeedItem("entity.client.code", "zh-CN", "客户端编码", "客户端编码（与租户、公司、销售组织共同唯一；前缀 CA + 5 位序号；创建时由规则 LG-CLT 生成，非手输）"),
            // entity.client.code
            new CultureLineSeedItem("entity.client.code", "zh-HK", "客户端编码_hk", "客户端编码（与租户、公司、销售组织共同唯一；前缀 CA + 5 位序号；创建时由规则 LG-CLT 生成，非手输）"),

            // entity.client.accountgroup
            new CultureLineSeedItem("entity.client.accountgroup", "en-US", "科目组_us", "科目组"),
            // entity.client.accountgroup
            new CultureLineSeedItem("entity.client.accountgroup", "ja-JP", "科目组_jp", "科目组"),
            // entity.client.accountgroup
            new CultureLineSeedItem("entity.client.accountgroup", "zh-CN", "科目组", "科目组"),
            // entity.client.accountgroup
            new CultureLineSeedItem("entity.client.accountgroup", "zh-HK", "科目组_hk", "科目组"),

            // entity.client.salesorganization
            new CultureLineSeedItem("entity.client.salesorganization", "en-US", "销售组织_us", "销售组织（选项 TaktCompanies/options；DictValue=CompanyCode）"),
            // entity.client.salesorganization
            new CultureLineSeedItem("entity.client.salesorganization", "ja-JP", "销售组织_jp", "销售组织（选项 TaktCompanies/options；DictValue=CompanyCode）"),
            // entity.client.salesorganization
            new CultureLineSeedItem("entity.client.salesorganization", "zh-CN", "销售组织", "销售组织（选项 TaktCompanies/options；DictValue=CompanyCode）"),
            // entity.client.salesorganization
            new CultureLineSeedItem("entity.client.salesorganization", "zh-HK", "销售组织_hk", "销售组织（选项 TaktCompanies/options；DictValue=CompanyCode）"),

            // entity.client.distributionchannel
            new CultureLineSeedItem("entity.client.distributionchannel", "en-US", "分销渠道_us", "分销渠道"),
            // entity.client.distributionchannel
            new CultureLineSeedItem("entity.client.distributionchannel", "ja-JP", "分销渠道_jp", "分销渠道"),
            // entity.client.distributionchannel
            new CultureLineSeedItem("entity.client.distributionchannel", "zh-CN", "分销渠道", "分销渠道"),
            // entity.client.distributionchannel
            new CultureLineSeedItem("entity.client.distributionchannel", "zh-HK", "分销渠道_hk", "分销渠道"),

            // entity.client.productgroup
            new CultureLineSeedItem("entity.client.productgroup", "en-US", "产品组_us", "产品组"),
            // entity.client.productgroup
            new CultureLineSeedItem("entity.client.productgroup", "ja-JP", "产品组_jp", "产品组"),
            // entity.client.productgroup
            new CultureLineSeedItem("entity.client.productgroup", "zh-CN", "产品组", "产品组"),
            // entity.client.productgroup
            new CultureLineSeedItem("entity.client.productgroup", "zh-HK", "产品组_hk", "产品组"),

            // entity.client.title
            new CultureLineSeedItem("entity.client.title", "en-US", "称谓_us", "称谓（字典 logistics_sales_client_title；1=公司 2=先生 3=夫人 4=先生和夫人）"),
            // entity.client.title
            new CultureLineSeedItem("entity.client.title", "ja-JP", "称谓_jp", "称谓（字典 logistics_sales_client_title；1=公司 2=先生 3=夫人 4=先生和夫人）"),
            // entity.client.title
            new CultureLineSeedItem("entity.client.title", "zh-CN", "称谓", "称谓（字典 logistics_sales_client_title；1=公司 2=先生 3=夫人 4=先生和夫人）"),
            // entity.client.title
            new CultureLineSeedItem("entity.client.title", "zh-HK", "称谓_hk", "称谓（字典 logistics_sales_client_title；1=公司 2=先生 3=夫人 4=先生和夫人）"),

            // entity.client.name1
            new CultureLineSeedItem("entity.client.name1", "en-US", "名称1_us", "名称1"),
            // entity.client.name1
            new CultureLineSeedItem("entity.client.name1", "ja-JP", "名称1_jp", "名称1"),
            // entity.client.name1
            new CultureLineSeedItem("entity.client.name1", "zh-CN", "名称1", "名称1"),
            // entity.client.name1
            new CultureLineSeedItem("entity.client.name1", "zh-HK", "名称1_hk", "名称1"),

            // entity.client.name2
            new CultureLineSeedItem("entity.client.name2", "en-US", "名称2_us", "名称2"),
            // entity.client.name2
            new CultureLineSeedItem("entity.client.name2", "ja-JP", "名称2_jp", "名称2"),
            // entity.client.name2
            new CultureLineSeedItem("entity.client.name2", "zh-CN", "名称2", "名称2"),
            // entity.client.name2
            new CultureLineSeedItem("entity.client.name2", "zh-HK", "名称2_hk", "名称2"),

            // entity.client.name3
            new CultureLineSeedItem("entity.client.name3", "en-US", "名称3_us", "名称3"),
            // entity.client.name3
            new CultureLineSeedItem("entity.client.name3", "ja-JP", "名称3_jp", "名称3"),
            // entity.client.name3
            new CultureLineSeedItem("entity.client.name3", "zh-CN", "名称3", "名称3"),
            // entity.client.name3
            new CultureLineSeedItem("entity.client.name3", "zh-HK", "名称3_hk", "名称3"),

            // entity.client.name4
            new CultureLineSeedItem("entity.client.name4", "en-US", "名称4_us", "名称4"),
            // entity.client.name4
            new CultureLineSeedItem("entity.client.name4", "ja-JP", "名称4_jp", "名称4"),
            // entity.client.name4
            new CultureLineSeedItem("entity.client.name4", "zh-CN", "名称4", "名称4"),
            // entity.client.name4
            new CultureLineSeedItem("entity.client.name4", "zh-HK", "名称4_hk", "名称4"),

            // entity.client.shortname
            new CultureLineSeedItem("entity.client.shortname", "en-US", "简称_us", "简称"),
            // entity.client.shortname
            new CultureLineSeedItem("entity.client.shortname", "ja-JP", "简称_jp", "简称"),
            // entity.client.shortname
            new CultureLineSeedItem("entity.client.shortname", "zh-CN", "简称", "简称"),
            // entity.client.shortname
            new CultureLineSeedItem("entity.client.shortname", "zh-HK", "简称_hk", "简称"),

            // entity.client.registrationcountry
            new CultureLineSeedItem("entity.client.registrationcountry", "en-US", "注册国家_us", "注册国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.client.registrationcountry
            new CultureLineSeedItem("entity.client.registrationcountry", "ja-JP", "注册国家_jp", "注册国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.client.registrationcountry
            new CultureLineSeedItem("entity.client.registrationcountry", "zh-CN", "注册国家", "注册国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.client.registrationcountry
            new CultureLineSeedItem("entity.client.registrationcountry", "zh-HK", "注册国家_hk", "注册国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.client.registrationregion
            new CultureLineSeedItem("entity.client.registrationregion", "en-US", "注册地区_us", "注册地区（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),
            // entity.client.registrationregion
            new CultureLineSeedItem("entity.client.registrationregion", "ja-JP", "注册地区_jp", "注册地区（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),
            // entity.client.registrationregion
            new CultureLineSeedItem("entity.client.registrationregion", "zh-CN", "注册地区", "注册地区（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),
            // entity.client.registrationregion
            new CultureLineSeedItem("entity.client.registrationregion", "zh-HK", "注册地区_hk", "注册地区（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),

            // entity.client.registrationcity
            new CultureLineSeedItem("entity.client.registrationcity", "en-US", "注册城市_us", "注册城市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),
            // entity.client.registrationcity
            new CultureLineSeedItem("entity.client.registrationcity", "ja-JP", "注册城市_jp", "注册城市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),
            // entity.client.registrationcity
            new CultureLineSeedItem("entity.client.registrationcity", "zh-CN", "注册城市", "注册城市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),
            // entity.client.registrationcity
            new CultureLineSeedItem("entity.client.registrationcity", "zh-HK", "注册城市_hk", "注册城市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),

            // entity.client.addr1
            new CultureLineSeedItem("entity.client.addr1", "en-US", "地址1_us", "地址1（含门牌，短字符串 40 不够）"),
            // entity.client.addr1
            new CultureLineSeedItem("entity.client.addr1", "ja-JP", "地址1_jp", "地址1（含门牌，短字符串 40 不够）"),
            // entity.client.addr1
            new CultureLineSeedItem("entity.client.addr1", "zh-CN", "地址1", "地址1（含门牌，短字符串 40 不够）"),
            // entity.client.addr1
            new CultureLineSeedItem("entity.client.addr1", "zh-HK", "地址1_hk", "地址1（含门牌，短字符串 40 不够）"),

            // entity.client.addr2
            new CultureLineSeedItem("entity.client.addr2", "en-US", "地址2_us", "地址2（含门牌，短字符串 40 不够）"),
            // entity.client.addr2
            new CultureLineSeedItem("entity.client.addr2", "ja-JP", "地址2_jp", "地址2（含门牌，短字符串 40 不够）"),
            // entity.client.addr2
            new CultureLineSeedItem("entity.client.addr2", "zh-CN", "地址2", "地址2（含门牌，短字符串 40 不够）"),
            // entity.client.addr2
            new CultureLineSeedItem("entity.client.addr2", "zh-HK", "地址2_hk", "地址2（含门牌，短字符串 40 不够）"),

            // entity.client.addr3
            new CultureLineSeedItem("entity.client.addr3", "en-US", "地址3_us", "地址3（含门牌，短字符串 40 不够）"),
            // entity.client.addr3
            new CultureLineSeedItem("entity.client.addr3", "ja-JP", "地址3_jp", "地址3（含门牌，短字符串 40 不够）"),
            // entity.client.addr3
            new CultureLineSeedItem("entity.client.addr3", "zh-CN", "地址3", "地址3（含门牌，短字符串 40 不够）"),
            // entity.client.addr3
            new CultureLineSeedItem("entity.client.addr3", "zh-HK", "地址3_hk", "地址3（含门牌，短字符串 40 不够）"),

            // entity.client.addr4
            new CultureLineSeedItem("entity.client.addr4", "en-US", "地址4_us", "地址4（含门牌，短字符串 40 不够）"),
            // entity.client.addr4
            new CultureLineSeedItem("entity.client.addr4", "ja-JP", "地址4_jp", "地址4（含门牌，短字符串 40 不够）"),
            // entity.client.addr4
            new CultureLineSeedItem("entity.client.addr4", "zh-CN", "地址4", "地址4（含门牌，短字符串 40 不够）"),
            // entity.client.addr4
            new CultureLineSeedItem("entity.client.addr4", "zh-HK", "地址4_hk", "地址4（含门牌，短字符串 40 不够）"),

            // entity.client.addr5
            new CultureLineSeedItem("entity.client.addr5", "en-US", "地址5_us", "地址5（含门牌，短字符串 40 不够）"),
            // entity.client.addr5
            new CultureLineSeedItem("entity.client.addr5", "ja-JP", "地址5_jp", "地址5（含门牌，短字符串 40 不够）"),
            // entity.client.addr5
            new CultureLineSeedItem("entity.client.addr5", "zh-CN", "地址5", "地址5（含门牌，短字符串 40 不够）"),
            // entity.client.addr5
            new CultureLineSeedItem("entity.client.addr5", "zh-HK", "地址5_hk", "地址5（含门牌，短字符串 40 不够）"),

            // entity.client.postalcode
            new CultureLineSeedItem("entity.client.postalcode", "en-US", "邮政编码_us", "邮政编码"),
            // entity.client.postalcode
            new CultureLineSeedItem("entity.client.postalcode", "ja-JP", "邮政编码_jp", "邮政编码"),
            // entity.client.postalcode
            new CultureLineSeedItem("entity.client.postalcode", "zh-CN", "邮政编码", "邮政编码"),
            // entity.client.postalcode
            new CultureLineSeedItem("entity.client.postalcode", "zh-HK", "邮政编码_hk", "邮政编码"),

            // entity.client.phone1
            new CultureLineSeedItem("entity.client.phone1", "en-US", "电话1_us", "电话1"),
            // entity.client.phone1
            new CultureLineSeedItem("entity.client.phone1", "ja-JP", "电话1_jp", "电话1"),
            // entity.client.phone1
            new CultureLineSeedItem("entity.client.phone1", "zh-CN", "电话1", "电话1"),
            // entity.client.phone1
            new CultureLineSeedItem("entity.client.phone1", "zh-HK", "电话1_hk", "电话1"),

            // entity.client.phone2
            new CultureLineSeedItem("entity.client.phone2", "en-US", "电话2_us", "电话2"),
            // entity.client.phone2
            new CultureLineSeedItem("entity.client.phone2", "ja-JP", "电话2_jp", "电话2"),
            // entity.client.phone2
            new CultureLineSeedItem("entity.client.phone2", "zh-CN", "电话2", "电话2"),
            // entity.client.phone2
            new CultureLineSeedItem("entity.client.phone2", "zh-HK", "电话2_hk", "电话2"),

            // entity.client.faxnumber
            new CultureLineSeedItem("entity.client.faxnumber", "en-US", "传真_us", "传真"),
            // entity.client.faxnumber
            new CultureLineSeedItem("entity.client.faxnumber", "ja-JP", "传真_jp", "传真"),
            // entity.client.faxnumber
            new CultureLineSeedItem("entity.client.faxnumber", "zh-CN", "传真", "传真"),
            // entity.client.faxnumber
            new CultureLineSeedItem("entity.client.faxnumber", "zh-HK", "传真_hk", "传真"),

            // entity.client.suppliercode
            new CultureLineSeedItem("entity.client.suppliercode", "en-US", "供应商_us", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.client.suppliercode
            new CultureLineSeedItem("entity.client.suppliercode", "ja-JP", "供应商_jp", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.client.suppliercode
            new CultureLineSeedItem("entity.client.suppliercode", "zh-CN", "供应商", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.client.suppliercode
            new CultureLineSeedItem("entity.client.suppliercode", "zh-HK", "供应商_hk", "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.client.tradingpartner
            new CultureLineSeedItem("entity.client.tradingpartner", "en-US", "贸易伙伴_us", "贸易伙伴（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.client.tradingpartner
            new CultureLineSeedItem("entity.client.tradingpartner", "ja-JP", "贸易伙伴_jp", "贸易伙伴（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.client.tradingpartner
            new CultureLineSeedItem("entity.client.tradingpartner", "zh-CN", "贸易伙伴", "贸易伙伴（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.client.tradingpartner
            new CultureLineSeedItem("entity.client.tradingpartner", "zh-HK", "贸易伙伴_hk", "贸易伙伴（选项 TaktPlants/options；DictValue=PlantCode）"),

            // entity.client.taxnumber1
            new CultureLineSeedItem("entity.client.taxnumber1", "en-US", "税号1_us", "税号1"),
            // entity.client.taxnumber1
            new CultureLineSeedItem("entity.client.taxnumber1", "ja-JP", "税号1_jp", "税号1"),
            // entity.client.taxnumber1
            new CultureLineSeedItem("entity.client.taxnumber1", "zh-CN", "税号1", "税号1"),
            // entity.client.taxnumber1
            new CultureLineSeedItem("entity.client.taxnumber1", "zh-HK", "税号1_hk", "税号1"),

            // entity.client.taxnumber2
            new CultureLineSeedItem("entity.client.taxnumber2", "en-US", "税号2_us", "税号2"),
            // entity.client.taxnumber2
            new CultureLineSeedItem("entity.client.taxnumber2", "ja-JP", "税号2_jp", "税号2"),
            // entity.client.taxnumber2
            new CultureLineSeedItem("entity.client.taxnumber2", "zh-CN", "税号2", "税号2"),
            // entity.client.taxnumber2
            new CultureLineSeedItem("entity.client.taxnumber2", "zh-HK", "税号2_hk", "税号2"),

            // entity.client.taxnumber3
            new CultureLineSeedItem("entity.client.taxnumber3", "en-US", "税号3_us", "税号3（来源主数据最长 60）"),
            // entity.client.taxnumber3
            new CultureLineSeedItem("entity.client.taxnumber3", "ja-JP", "税号3_jp", "税号3（来源主数据最长 60）"),
            // entity.client.taxnumber3
            new CultureLineSeedItem("entity.client.taxnumber3", "zh-CN", "税号3", "税号3（来源主数据最长 60）"),
            // entity.client.taxnumber3
            new CultureLineSeedItem("entity.client.taxnumber3", "zh-HK", "税号3_hk", "税号3（来源主数据最长 60）"),

            // entity.client.bankcountrycode
            new CultureLineSeedItem("entity.client.bankcountrycode", "en-US", "银行国家_us", "银行国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.client.bankcountrycode
            new CultureLineSeedItem("entity.client.bankcountrycode", "ja-JP", "银行国家_jp", "银行国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.client.bankcountrycode
            new CultureLineSeedItem("entity.client.bankcountrycode", "zh-CN", "银行国家", "银行国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.client.bankcountrycode
            new CultureLineSeedItem("entity.client.bankcountrycode", "zh-HK", "银行国家_hk", "银行国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.client.bankcode
            new CultureLineSeedItem("entity.client.bankcode", "en-US", "银行代码_us", "银行代码（选项 TaktBanks/options；DictValue=BankCode）"),
            // entity.client.bankcode
            new CultureLineSeedItem("entity.client.bankcode", "ja-JP", "银行代码_jp", "银行代码（选项 TaktBanks/options；DictValue=BankCode）"),
            // entity.client.bankcode
            new CultureLineSeedItem("entity.client.bankcode", "zh-CN", "银行代码", "银行代码（选项 TaktBanks/options；DictValue=BankCode）"),
            // entity.client.bankcode
            new CultureLineSeedItem("entity.client.bankcode", "zh-HK", "银行代码_hk", "银行代码（选项 TaktBanks/options；DictValue=BankCode）"),

            // entity.client.bankaccount
            new CultureLineSeedItem("entity.client.bankaccount", "en-US", "银行账户_us", "银行账户"),
            // entity.client.bankaccount
            new CultureLineSeedItem("entity.client.bankaccount", "ja-JP", "银行账户_jp", "银行账户"),
            // entity.client.bankaccount
            new CultureLineSeedItem("entity.client.bankaccount", "zh-CN", "银行账户", "银行账户"),
            // entity.client.bankaccount
            new CultureLineSeedItem("entity.client.bankaccount", "zh-HK", "银行账户_hk", "银行账户"),

            // entity.client.bankaccountholder
            new CultureLineSeedItem("entity.client.bankaccountholder", "en-US", "账户持有人_us", "账户持有人"),
            // entity.client.bankaccountholder
            new CultureLineSeedItem("entity.client.bankaccountholder", "ja-JP", "账户持有人_jp", "账户持有人"),
            // entity.client.bankaccountholder
            new CultureLineSeedItem("entity.client.bankaccountholder", "zh-CN", "账户持有人", "账户持有人"),
            // entity.client.bankaccountholder
            new CultureLineSeedItem("entity.client.bankaccountholder", "zh-HK", "账户持有人_hk", "账户持有人"),

            // entity.client.category
            new CultureLineSeedItem("entity.client.category", "en-US", "客户端分类_us", "客户端分类（字典 logistics_sales_client_category；0=企业客户 1=个人客户 2=政府机构 3=其他）"),
            // entity.client.category
            new CultureLineSeedItem("entity.client.category", "ja-JP", "客户端分类_jp", "客户端分类（字典 logistics_sales_client_category；0=企业客户 1=个人客户 2=政府机构 3=其他）"),
            // entity.client.category
            new CultureLineSeedItem("entity.client.category", "zh-CN", "客户端分类", "客户端分类（字典 logistics_sales_client_category；0=企业客户 1=个人客户 2=政府机构 3=其他）"),
            // entity.client.category
            new CultureLineSeedItem("entity.client.category", "zh-HK", "客户端分类_hk", "客户端分类（字典 logistics_sales_client_category；0=企业客户 1=个人客户 2=政府机构 3=其他）"),

            // entity.client.enterprisenature
            new CultureLineSeedItem("entity.client.enterprisenature", "en-US", "企业性质_us", "企业性质（字典 sys_enterprise_nature）"),
            // entity.client.enterprisenature
            new CultureLineSeedItem("entity.client.enterprisenature", "ja-JP", "企业性质_jp", "企业性质（字典 sys_enterprise_nature）"),
            // entity.client.enterprisenature
            new CultureLineSeedItem("entity.client.enterprisenature", "zh-CN", "企业性质", "企业性质（字典 sys_enterprise_nature）"),
            // entity.client.enterprisenature
            new CultureLineSeedItem("entity.client.enterprisenature", "zh-HK", "企业性质_hk", "企业性质（字典 sys_enterprise_nature）"),

            // entity.client.industryattribute
            new CultureLineSeedItem("entity.client.industryattribute", "en-US", "行业属性_us", "行业属性（字典 sys_industry_attribute）"),
            // entity.client.industryattribute
            new CultureLineSeedItem("entity.client.industryattribute", "ja-JP", "行业属性_jp", "行业属性（字典 sys_industry_attribute）"),
            // entity.client.industryattribute
            new CultureLineSeedItem("entity.client.industryattribute", "zh-CN", "行业属性", "行业属性（字典 sys_industry_attribute）"),
            // entity.client.industryattribute
            new CultureLineSeedItem("entity.client.industryattribute", "zh-HK", "行业属性_hk", "行业属性（字典 sys_industry_attribute）"),

            // entity.client.reconciliationaccount
            new CultureLineSeedItem("entity.client.reconciliationaccount", "en-US", "统驭科目_us", "统驭科目（选项 TaktAccountTitles/options?reconciliationOnly=true&amp;auxiliaryType=D；DictValue=AccountTitleCode）"),
            // entity.client.reconciliationaccount
            new CultureLineSeedItem("entity.client.reconciliationaccount", "ja-JP", "统驭科目_jp", "统驭科目（选项 TaktAccountTitles/options?reconciliationOnly=true&amp;auxiliaryType=D；DictValue=AccountTitleCode）"),
            // entity.client.reconciliationaccount
            new CultureLineSeedItem("entity.client.reconciliationaccount", "zh-CN", "统驭科目", "统驭科目（选项 TaktAccountTitles/options?reconciliationOnly=true&amp;auxiliaryType=D；DictValue=AccountTitleCode）"),
            // entity.client.reconciliationaccount
            new CultureLineSeedItem("entity.client.reconciliationaccount", "zh-HK", "统驭科目_hk", "统驭科目（选项 TaktAccountTitles/options?reconciliationOnly=true&amp;auxiliaryType=D；DictValue=AccountTitleCode）"),

            // entity.client.paymentterms
            new CultureLineSeedItem("entity.client.paymentterms", "en-US", "付款条件_us", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),
            // entity.client.paymentterms
            new CultureLineSeedItem("entity.client.paymentterms", "ja-JP", "付款条件_jp", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),
            // entity.client.paymentterms
            new CultureLineSeedItem("entity.client.paymentterms", "zh-CN", "付款条件", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),
            // entity.client.paymentterms
            new CultureLineSeedItem("entity.client.paymentterms", "zh-HK", "付款条件_hk", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),

            // entity.client.paymentmethod
            new CultureLineSeedItem("entity.client.paymentmethod", "en-US", "付款方式_us", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.client.paymentmethod
            new CultureLineSeedItem("entity.client.paymentmethod", "ja-JP", "付款方式_jp", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.client.paymentmethod
            new CultureLineSeedItem("entity.client.paymentmethod", "zh-CN", "付款方式", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.client.paymentmethod
            new CultureLineSeedItem("entity.client.paymentmethod", "zh-HK", "付款方式_hk", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),

            // entity.client.salesdistrict
            new CultureLineSeedItem("entity.client.salesdistrict", "en-US", "销售地区_us", "销售地区"),
            // entity.client.salesdistrict
            new CultureLineSeedItem("entity.client.salesdistrict", "ja-JP", "销售地区_jp", "销售地区"),
            // entity.client.salesdistrict
            new CultureLineSeedItem("entity.client.salesdistrict", "zh-CN", "销售地区", "销售地区"),
            // entity.client.salesdistrict
            new CultureLineSeedItem("entity.client.salesdistrict", "zh-HK", "销售地区_hk", "销售地区"),

            // entity.client.salesdepartment
            new CultureLineSeedItem("entity.client.salesdepartment", "en-US", "销售部门_us", "销售部门（选项 TaktDepts/options；DictValue=DeptCode）"),
            // entity.client.salesdepartment
            new CultureLineSeedItem("entity.client.salesdepartment", "ja-JP", "销售部门_jp", "销售部门（选项 TaktDepts/options；DictValue=DeptCode）"),
            // entity.client.salesdepartment
            new CultureLineSeedItem("entity.client.salesdepartment", "zh-CN", "销售部门", "销售部门（选项 TaktDepts/options；DictValue=DeptCode）"),
            // entity.client.salesdepartment
            new CultureLineSeedItem("entity.client.salesdepartment", "zh-HK", "销售部门_hk", "销售部门（选项 TaktDepts/options；DictValue=DeptCode）"),

            // entity.client.salesgroup
            new CultureLineSeedItem("entity.client.salesgroup", "en-US", "销售组_us", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.client.salesgroup
            new CultureLineSeedItem("entity.client.salesgroup", "ja-JP", "销售组_jp", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.client.salesgroup
            new CultureLineSeedItem("entity.client.salesgroup", "zh-CN", "销售组", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),
            // entity.client.salesgroup
            new CultureLineSeedItem("entity.client.salesgroup", "zh-HK", "销售组_hk", "销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）"),

            // entity.client.currencycode
            new CultureLineSeedItem("entity.client.currencycode", "en-US", "货币_us", "货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),
            // entity.client.currencycode
            new CultureLineSeedItem("entity.client.currencycode", "ja-JP", "货币_jp", "货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),
            // entity.client.currencycode
            new CultureLineSeedItem("entity.client.currencycode", "zh-CN", "货币", "货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),
            // entity.client.currencycode
            new CultureLineSeedItem("entity.client.currencycode", "zh-HK", "货币_hk", "货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),

            // entity.client.customerpricingprocedure
            new CultureLineSeedItem("entity.client.customerpricingprocedure", "en-US", "客户定价过程_us", "客户定价过程（字典 logistics_sales_customer_pricing_procedure；DictValue=1/2/3；默认 1）"),
            // entity.client.customerpricingprocedure
            new CultureLineSeedItem("entity.client.customerpricingprocedure", "ja-JP", "客户定价过程_jp", "客户定价过程（字典 logistics_sales_customer_pricing_procedure；DictValue=1/2/3；默认 1）"),
            // entity.client.customerpricingprocedure
            new CultureLineSeedItem("entity.client.customerpricingprocedure", "zh-CN", "客户定价过程", "客户定价过程（字典 logistics_sales_customer_pricing_procedure；DictValue=1/2/3；默认 1）"),
            // entity.client.customerpricingprocedure
            new CultureLineSeedItem("entity.client.customerpricingprocedure", "zh-HK", "客户定价过程_hk", "客户定价过程（字典 logistics_sales_customer_pricing_procedure；DictValue=1/2/3；默认 1）"),

            // entity.client.shippingconditions
            new CultureLineSeedItem("entity.client.shippingconditions", "en-US", "装运条件_us", "装运条件（字典 logistics_sales_shipping_conditions；DictValue=Z1～Z3）"),
            // entity.client.shippingconditions
            new CultureLineSeedItem("entity.client.shippingconditions", "ja-JP", "装运条件_jp", "装运条件（字典 logistics_sales_shipping_conditions；DictValue=Z1～Z3）"),
            // entity.client.shippingconditions
            new CultureLineSeedItem("entity.client.shippingconditions", "zh-CN", "装运条件", "装运条件（字典 logistics_sales_shipping_conditions；DictValue=Z1～Z3）"),
            // entity.client.shippingconditions
            new CultureLineSeedItem("entity.client.shippingconditions", "zh-HK", "装运条件_hk", "装运条件（字典 logistics_sales_shipping_conditions；DictValue=Z1～Z3）"),

            // entity.client.deliveringplant
            new CultureLineSeedItem("entity.client.deliveringplant", "en-US", "交货工厂_us", "交货工厂（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.client.deliveringplant
            new CultureLineSeedItem("entity.client.deliveringplant", "ja-JP", "交货工厂_jp", "交货工厂（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.client.deliveringplant
            new CultureLineSeedItem("entity.client.deliveringplant", "zh-CN", "交货工厂", "交货工厂（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.client.deliveringplant
            new CultureLineSeedItem("entity.client.deliveringplant", "zh-HK", "交货工厂_hk", "交货工厂（选项 TaktPlants/options；DictValue=PlantCode）"),

            // entity.client.incoterms1
            new CultureLineSeedItem("entity.client.incoterms1", "en-US", "国际贸易条款1_us", "国际贸易条款1（字典 logistics_sales_incoterms1；CFR/CIF/…/FOB 等；默认 FOB）"),
            // entity.client.incoterms1
            new CultureLineSeedItem("entity.client.incoterms1", "ja-JP", "国际贸易条款1_jp", "国际贸易条款1（字典 logistics_sales_incoterms1；CFR/CIF/…/FOB 等；默认 FOB）"),
            // entity.client.incoterms1
            new CultureLineSeedItem("entity.client.incoterms1", "zh-CN", "国际贸易条款1", "国际贸易条款1（字典 logistics_sales_incoterms1；CFR/CIF/…/FOB 等；默认 FOB）"),
            // entity.client.incoterms1
            new CultureLineSeedItem("entity.client.incoterms1", "zh-HK", "国际贸易条款1_hk", "国际贸易条款1（字典 logistics_sales_incoterms1；CFR/CIF/…/FOB 等；默认 FOB）"),

            // entity.client.incoterms2
            new CultureLineSeedItem("entity.client.incoterms2", "en-US", "国际贸易条款2_us", "国际贸易条款2（地点说明）"),
            // entity.client.incoterms2
            new CultureLineSeedItem("entity.client.incoterms2", "ja-JP", "国际贸易条款2_jp", "国际贸易条款2（地点说明）"),
            // entity.client.incoterms2
            new CultureLineSeedItem("entity.client.incoterms2", "zh-CN", "国际贸易条款2", "国际贸易条款2（地点说明）"),
            // entity.client.incoterms2
            new CultureLineSeedItem("entity.client.incoterms2", "zh-HK", "国际贸易条款2_hk", "国际贸易条款2（地点说明）"),

            // entity.client.accountassignmentgroup
            new CultureLineSeedItem("entity.client.accountassignmentgroup", "en-US", "帐户分配组_us", "帐户分配组（字典 logistics_sales_account_assignment_group；DictValue=01/02/03/Y1～Y4/Z0～ZD）"),
            // entity.client.accountassignmentgroup
            new CultureLineSeedItem("entity.client.accountassignmentgroup", "ja-JP", "帐户分配组_jp", "帐户分配组（字典 logistics_sales_account_assignment_group；DictValue=01/02/03/Y1～Y4/Z0～ZD）"),
            // entity.client.accountassignmentgroup
            new CultureLineSeedItem("entity.client.accountassignmentgroup", "zh-CN", "帐户分配组", "帐户分配组（字典 logistics_sales_account_assignment_group；DictValue=01/02/03/Y1～Y4/Z0～ZD）"),
            // entity.client.accountassignmentgroup
            new CultureLineSeedItem("entity.client.accountassignmentgroup", "zh-HK", "帐户分配组_hk", "帐户分配组（字典 logistics_sales_account_assignment_group；DictValue=01/02/03/Y1～Y4/Z0～ZD）"),

            // entity.client.taxclassification
            new CultureLineSeedItem("entity.client.taxclassification", "en-US", "税分类_us", "税分类（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.client.taxclassification
            new CultureLineSeedItem("entity.client.taxclassification", "ja-JP", "税分类_jp", "税分类（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.client.taxclassification
            new CultureLineSeedItem("entity.client.taxclassification", "zh-CN", "税分类", "税分类（选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.client.taxclassification
            new CultureLineSeedItem("entity.client.taxclassification", "zh-HK", "税分类_hk", "税分类（选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.client.contact
            new CultureLineSeedItem("entity.client.contact", "en-US", "客户端联系人_us", "客户端联系人"),
            // entity.client.contact
            new CultureLineSeedItem("entity.client.contact", "ja-JP", "客户端联系人_jp", "客户端联系人"),
            // entity.client.contact
            new CultureLineSeedItem("entity.client.contact", "zh-CN", "客户端联系人", "客户端联系人"),
            // entity.client.contact
            new CultureLineSeedItem("entity.client.contact", "zh-HK", "客户端联系人_hk", "客户端联系人"),

            // entity.client.phone
            new CultureLineSeedItem("entity.client.phone", "en-US", "客户端联系电话_us", "客户端联系电话"),
            // entity.client.phone
            new CultureLineSeedItem("entity.client.phone", "ja-JP", "客户端联系电话_jp", "客户端联系电话"),
            // entity.client.phone
            new CultureLineSeedItem("entity.client.phone", "zh-CN", "客户端联系电话", "客户端联系电话"),
            // entity.client.phone
            new CultureLineSeedItem("entity.client.phone", "zh-HK", "客户端联系电话_hk", "客户端联系电话"),

            // entity.client.email
            new CultureLineSeedItem("entity.client.email", "en-US", "客户端联系邮件_us", "客户端联系邮件（邮箱地址短字符串 40 不够）"),
            // entity.client.email
            new CultureLineSeedItem("entity.client.email", "ja-JP", "客户端联系邮件_jp", "客户端联系邮件（邮箱地址短字符串 40 不够）"),
            // entity.client.email
            new CultureLineSeedItem("entity.client.email", "zh-CN", "客户端联系邮件", "客户端联系邮件（邮箱地址短字符串 40 不够）"),
            // entity.client.email
            new CultureLineSeedItem("entity.client.email", "zh-HK", "客户端联系邮件_hk", "客户端联系邮件（邮箱地址短字符串 40 不够）"),

            // entity.client.creditlevel
            new CultureLineSeedItem("entity.client.creditlevel", "en-US", "信用等级_us", "信用等级（字典 logistics_credit_rating；0=无 1=A级 2=AA级 3=AAA级 4=B级 5=C级）"),
            // entity.client.creditlevel
            new CultureLineSeedItem("entity.client.creditlevel", "ja-JP", "信用等级_jp", "信用等级（字典 logistics_credit_rating；0=无 1=A级 2=AA级 3=AAA级 4=B级 5=C级）"),
            // entity.client.creditlevel
            new CultureLineSeedItem("entity.client.creditlevel", "zh-CN", "信用等级", "信用等级（字典 logistics_credit_rating；0=无 1=A级 2=AA级 3=AAA级 4=B级 5=C级）"),
            // entity.client.creditlevel
            new CultureLineSeedItem("entity.client.creditlevel", "zh-HK", "信用等级_hk", "信用等级（字典 logistics_credit_rating；0=无 1=A级 2=AA级 3=AAA级 4=B级 5=C级）"),

            // entity.client.level
            new CultureLineSeedItem("entity.client.level", "en-US", "客户端等级_us", "客户端等级（字典 logistics_sales_client_level；0=普通 1=重要 2=VIP 3=战略）"),
            // entity.client.level
            new CultureLineSeedItem("entity.client.level", "ja-JP", "客户端等级_jp", "客户端等级（字典 logistics_sales_client_level；0=普通 1=重要 2=VIP 3=战略）"),
            // entity.client.level
            new CultureLineSeedItem("entity.client.level", "zh-CN", "客户端等级", "客户端等级（字典 logistics_sales_client_level；0=普通 1=重要 2=VIP 3=战略）"),
            // entity.client.level
            new CultureLineSeedItem("entity.client.level", "zh-HK", "客户端等级_hk", "客户端等级（字典 logistics_sales_client_level；0=普通 1=重要 2=VIP 3=战略）"),

            // entity.client.sortorder
            new CultureLineSeedItem("entity.client.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.client.sortorder
            new CultureLineSeedItem("entity.client.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.client.sortorder
            new CultureLineSeedItem("entity.client.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.client.sortorder
            new CultureLineSeedItem("entity.client.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.client.status
            new CultureLineSeedItem("entity.client.status", "en-US", "客户端状态_us", "客户端状态（字典 sys_normal_disable）"),
            // entity.client.status
            new CultureLineSeedItem("entity.client.status", "ja-JP", "客户端状态_jp", "客户端状态（字典 sys_normal_disable）"),
            // entity.client.status
            new CultureLineSeedItem("entity.client.status", "zh-CN", "客户端状态", "客户端状态（字典 sys_normal_disable）"),
            // entity.client.status
            new CultureLineSeedItem("entity.client.status", "zh-HK", "客户端状态_hk", "客户端状态（字典 sys_normal_disable）"),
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
