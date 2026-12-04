// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement
// 文件名称：TaktSupplierI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSupplier 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Procurement;

/// <summary>
/// TaktSupplier 实体国际化翻译种子（键前缀 entity.supplier.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSupplierI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSupplier 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 supplier 实体翻译...", tenantCode);

        foreach (var item in GetSupplierTranslations())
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

        TaktLogger.Information("TaktSupplier 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSupplier 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.supplier._self / entity.supplier.{{field}}；ResourceGroup=Procurement；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSupplierTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.supplier._self
            new CultureLineSeedItem("entity.supplier._self", "en-US", "Supplier Information_us", "实体名称"),
            // entity.supplier._self
            new CultureLineSeedItem("entity.supplier._self", "ja-JP", "供货商信息_jp", "实体名称"),
            // entity.supplier._self
            new CultureLineSeedItem("entity.supplier._self", "zh-CN", "供货商信息", "实体名称"),
            // entity.supplier._self
            new CultureLineSeedItem("entity.supplier._self", "zh-HK", "供货商信息_hk", "实体名称"),

            // entity.supplier.code
            new CultureLineSeedItem("entity.supplier.code", "en-US", "供应商_us", "供应商（按账户组自动取号：H10 国内、H20 国外、H30 转厂、H40 杂项、H90 专用；均为前缀 + 4 位序号）"),
            // entity.supplier.code
            new CultureLineSeedItem("entity.supplier.code", "ja-JP", "供应商_jp", "供应商（按账户组自动取号：H10 国内、H20 国外、H30 转厂、H40 杂项、H90 专用；均为前缀 + 4 位序号）"),
            // entity.supplier.code
            new CultureLineSeedItem("entity.supplier.code", "zh-CN", "供应商", "供应商（按账户组自动取号：H10 国内、H20 国外、H30 转厂、H40 杂项、H90 专用；均为前缀 + 4 位序号）"),
            // entity.supplier.code
            new CultureLineSeedItem("entity.supplier.code", "zh-HK", "供应商_hk", "供应商（按账户组自动取号：H10 国内、H20 国外、H30 转厂、H40 杂项、H90 专用；均为前缀 + 4 位序号）"),

            // entity.supplier.accountgroup
            new CultureLineSeedItem("entity.supplier.accountgroup", "en-US", "账户组_us", "账户组（字典 logistics_procurement_supplier_account_group；H10=国内 H20=国外 H30=转厂 H40=杂项 H90=专用）"),
            // entity.supplier.accountgroup
            new CultureLineSeedItem("entity.supplier.accountgroup", "ja-JP", "账户组_jp", "账户组（字典 logistics_procurement_supplier_account_group；H10=国内 H20=国外 H30=转厂 H40=杂项 H90=专用）"),
            // entity.supplier.accountgroup
            new CultureLineSeedItem("entity.supplier.accountgroup", "zh-CN", "账户组", "账户组（字典 logistics_procurement_supplier_account_group；H10=国内 H20=国外 H30=转厂 H40=杂项 H90=专用）"),
            // entity.supplier.accountgroup
            new CultureLineSeedItem("entity.supplier.accountgroup", "zh-HK", "账户组_hk", "账户组（字典 logistics_procurement_supplier_account_group；H10=国内 H20=国外 H30=转厂 H40=杂项 H90=专用）"),

            // entity.supplier.title
            new CultureLineSeedItem("entity.supplier.title", "en-US", "称谓_us", "称谓（字典 logistics_sales_customer_title；1=公司 2=先生 3=夫人 4=先生和夫人）"),
            // entity.supplier.title
            new CultureLineSeedItem("entity.supplier.title", "ja-JP", "称谓_jp", "称谓（字典 logistics_sales_customer_title；1=公司 2=先生 3=夫人 4=先生和夫人）"),
            // entity.supplier.title
            new CultureLineSeedItem("entity.supplier.title", "zh-CN", "称谓", "称谓（字典 logistics_sales_customer_title；1=公司 2=先生 3=夫人 4=先生和夫人）"),
            // entity.supplier.title
            new CultureLineSeedItem("entity.supplier.title", "zh-HK", "称谓_hk", "称谓（字典 logistics_sales_customer_title；1=公司 2=先生 3=夫人 4=先生和夫人）"),

            // entity.supplier.name1
            new CultureLineSeedItem("entity.supplier.name1", "en-US", "名称 1_us", "名称 1"),
            // entity.supplier.name1
            new CultureLineSeedItem("entity.supplier.name1", "ja-JP", "名称 1_jp", "名称 1"),
            // entity.supplier.name1
            new CultureLineSeedItem("entity.supplier.name1", "zh-CN", "名称 1", "名称 1"),
            // entity.supplier.name1
            new CultureLineSeedItem("entity.supplier.name1", "zh-HK", "名称 1_hk", "名称 1"),

            // entity.supplier.name2
            new CultureLineSeedItem("entity.supplier.name2", "en-US", "名称 2_us", "名称 2"),
            // entity.supplier.name2
            new CultureLineSeedItem("entity.supplier.name2", "ja-JP", "名称 2_jp", "名称 2"),
            // entity.supplier.name2
            new CultureLineSeedItem("entity.supplier.name2", "zh-CN", "名称 2", "名称 2"),
            // entity.supplier.name2
            new CultureLineSeedItem("entity.supplier.name2", "zh-HK", "名称 2_hk", "名称 2"),

            // entity.supplier.name3
            new CultureLineSeedItem("entity.supplier.name3", "en-US", "名称 3_us", "名称 3"),
            // entity.supplier.name3
            new CultureLineSeedItem("entity.supplier.name3", "ja-JP", "名称 3_jp", "名称 3"),
            // entity.supplier.name3
            new CultureLineSeedItem("entity.supplier.name3", "zh-CN", "名称 3", "名称 3"),
            // entity.supplier.name3
            new CultureLineSeedItem("entity.supplier.name3", "zh-HK", "名称 3_hk", "名称 3"),

            // entity.supplier.name4
            new CultureLineSeedItem("entity.supplier.name4", "en-US", "名称 4_us", "名称 4"),
            // entity.supplier.name4
            new CultureLineSeedItem("entity.supplier.name4", "ja-JP", "名称 4_jp", "名称 4"),
            // entity.supplier.name4
            new CultureLineSeedItem("entity.supplier.name4", "zh-CN", "名称 4", "名称 4"),
            // entity.supplier.name4
            new CultureLineSeedItem("entity.supplier.name4", "zh-HK", "名称 4_hk", "名称 4"),

            // entity.supplier.shortname
            new CultureLineSeedItem("entity.supplier.shortname", "en-US", "简称_us", "简称"),
            // entity.supplier.shortname
            new CultureLineSeedItem("entity.supplier.shortname", "ja-JP", "简称_jp", "简称"),
            // entity.supplier.shortname
            new CultureLineSeedItem("entity.supplier.shortname", "zh-CN", "简称", "简称"),
            // entity.supplier.shortname
            new CultureLineSeedItem("entity.supplier.shortname", "zh-HK", "简称_hk", "简称"),

            // entity.supplier.countrycode
            new CultureLineSeedItem("entity.supplier.countrycode", "en-US", "国家_us", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.supplier.countrycode
            new CultureLineSeedItem("entity.supplier.countrycode", "ja-JP", "国家_jp", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.supplier.countrycode
            new CultureLineSeedItem("entity.supplier.countrycode", "zh-CN", "国家", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.supplier.countrycode
            new CultureLineSeedItem("entity.supplier.countrycode", "zh-HK", "国家_hk", "国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.supplier.regioncode
            new CultureLineSeedItem("entity.supplier.regioncode", "en-US", "地区_us", "地区（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),
            // entity.supplier.regioncode
            new CultureLineSeedItem("entity.supplier.regioncode", "ja-JP", "地区_jp", "地区（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),
            // entity.supplier.regioncode
            new CultureLineSeedItem("entity.supplier.regioncode", "zh-CN", "地区", "地区（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),
            // entity.supplier.regioncode
            new CultureLineSeedItem("entity.supplier.regioncode", "zh-HK", "地区_hk", "地区（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=2）"),

            // entity.supplier.citycode
            new CultureLineSeedItem("entity.supplier.citycode", "en-US", "城市_us", "城市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),
            // entity.supplier.citycode
            new CultureLineSeedItem("entity.supplier.citycode", "ja-JP", "城市_jp", "城市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),
            // entity.supplier.citycode
            new CultureLineSeedItem("entity.supplier.citycode", "zh-CN", "城市", "城市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),
            // entity.supplier.citycode
            new CultureLineSeedItem("entity.supplier.citycode", "zh-HK", "城市_hk", "城市（选项 TaktAdminDivisions/options；DictValue=DivisionCode；建议 Level=3）"),

            // entity.supplier.addr1
            new CultureLineSeedItem("entity.supplier.addr1", "en-US", "地址1_us", "地址1"),
            // entity.supplier.addr1
            new CultureLineSeedItem("entity.supplier.addr1", "ja-JP", "地址1_jp", "地址1"),
            // entity.supplier.addr1
            new CultureLineSeedItem("entity.supplier.addr1", "zh-CN", "地址1", "地址1"),
            // entity.supplier.addr1
            new CultureLineSeedItem("entity.supplier.addr1", "zh-HK", "地址1_hk", "地址1"),

            // entity.supplier.addr2
            new CultureLineSeedItem("entity.supplier.addr2", "en-US", "地址2_us", "地址2（含门牌，短字符串 40 不够）"),
            // entity.supplier.addr2
            new CultureLineSeedItem("entity.supplier.addr2", "ja-JP", "地址2_jp", "地址2（含门牌，短字符串 40 不够）"),
            // entity.supplier.addr2
            new CultureLineSeedItem("entity.supplier.addr2", "zh-CN", "地址2", "地址2（含门牌，短字符串 40 不够）"),
            // entity.supplier.addr2
            new CultureLineSeedItem("entity.supplier.addr2", "zh-HK", "地址2_hk", "地址2（含门牌，短字符串 40 不够）"),

            // entity.supplier.postalcode
            new CultureLineSeedItem("entity.supplier.postalcode", "en-US", "邮政编码_us", "邮政编码"),
            // entity.supplier.postalcode
            new CultureLineSeedItem("entity.supplier.postalcode", "ja-JP", "邮政编码_jp", "邮政编码"),
            // entity.supplier.postalcode
            new CultureLineSeedItem("entity.supplier.postalcode", "zh-CN", "邮政编码", "邮政编码"),
            // entity.supplier.postalcode
            new CultureLineSeedItem("entity.supplier.postalcode", "zh-HK", "邮政编码_hk", "邮政编码"),

            // entity.supplier.phone1
            new CultureLineSeedItem("entity.supplier.phone1", "en-US", "电话号码1_us", "电话号码1"),
            // entity.supplier.phone1
            new CultureLineSeedItem("entity.supplier.phone1", "ja-JP", "电话号码1_jp", "电话号码1"),
            // entity.supplier.phone1
            new CultureLineSeedItem("entity.supplier.phone1", "zh-CN", "电话号码1", "电话号码1"),
            // entity.supplier.phone1
            new CultureLineSeedItem("entity.supplier.phone1", "zh-HK", "电话号码1_hk", "电话号码1"),

            // entity.supplier.phone2
            new CultureLineSeedItem("entity.supplier.phone2", "en-US", "电话号码2_us", "电话号码2"),
            // entity.supplier.phone2
            new CultureLineSeedItem("entity.supplier.phone2", "ja-JP", "电话号码2_jp", "电话号码2"),
            // entity.supplier.phone2
            new CultureLineSeedItem("entity.supplier.phone2", "zh-CN", "电话号码2", "电话号码2"),
            // entity.supplier.phone2
            new CultureLineSeedItem("entity.supplier.phone2", "zh-HK", "电话号码2_hk", "电话号码2"),

            // entity.supplier.faxnumber
            new CultureLineSeedItem("entity.supplier.faxnumber", "en-US", "传真号码_us", "传真号码"),
            // entity.supplier.faxnumber
            new CultureLineSeedItem("entity.supplier.faxnumber", "ja-JP", "传真号码_jp", "传真号码"),
            // entity.supplier.faxnumber
            new CultureLineSeedItem("entity.supplier.faxnumber", "zh-CN", "传真号码", "传真号码"),
            // entity.supplier.faxnumber
            new CultureLineSeedItem("entity.supplier.faxnumber", "zh-HK", "传真号码_hk", "传真号码"),

            // entity.supplier.customercode
            new CultureLineSeedItem("entity.supplier.customercode", "en-US", "客户_us", "客户（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.supplier.customercode
            new CultureLineSeedItem("entity.supplier.customercode", "ja-JP", "客户_jp", "客户（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.supplier.customercode
            new CultureLineSeedItem("entity.supplier.customercode", "zh-CN", "客户", "客户（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.supplier.customercode
            new CultureLineSeedItem("entity.supplier.customercode", "zh-HK", "客户_hk", "客户（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.supplier.tradingpartner
            new CultureLineSeedItem("entity.supplier.tradingpartner", "en-US", "贸易伙伴_us", "贸易伙伴"),
            // entity.supplier.tradingpartner
            new CultureLineSeedItem("entity.supplier.tradingpartner", "ja-JP", "贸易伙伴_jp", "贸易伙伴"),
            // entity.supplier.tradingpartner
            new CultureLineSeedItem("entity.supplier.tradingpartner", "zh-CN", "贸易伙伴", "贸易伙伴"),
            // entity.supplier.tradingpartner
            new CultureLineSeedItem("entity.supplier.tradingpartner", "zh-HK", "贸易伙伴_hk", "贸易伙伴"),

            // entity.supplier.authorizationgroup
            new CultureLineSeedItem("entity.supplier.authorizationgroup", "en-US", "权限组_us", "权限组"),
            // entity.supplier.authorizationgroup
            new CultureLineSeedItem("entity.supplier.authorizationgroup", "ja-JP", "权限组_jp", "权限组"),
            // entity.supplier.authorizationgroup
            new CultureLineSeedItem("entity.supplier.authorizationgroup", "zh-CN", "权限组", "权限组"),
            // entity.supplier.authorizationgroup
            new CultureLineSeedItem("entity.supplier.authorizationgroup", "zh-HK", "权限组_hk", "权限组"),

            // entity.supplier.groupkey
            new CultureLineSeedItem("entity.supplier.groupkey", "en-US", "组代码_us", "组代码"),
            // entity.supplier.groupkey
            new CultureLineSeedItem("entity.supplier.groupkey", "ja-JP", "组代码_jp", "组代码"),
            // entity.supplier.groupkey
            new CultureLineSeedItem("entity.supplier.groupkey", "zh-CN", "组代码", "组代码"),
            // entity.supplier.groupkey
            new CultureLineSeedItem("entity.supplier.groupkey", "zh-HK", "组代码_hk", "组代码"),

            // entity.supplier.type
            new CultureLineSeedItem("entity.supplier.type", "en-US", "供应商类型_us", "供应商类型（字典 logistics_sales_customer_category；0=企业客户 1=个人客户 2=政府机构 3=其他）"),
            // entity.supplier.type
            new CultureLineSeedItem("entity.supplier.type", "ja-JP", "供应商类型_jp", "供应商类型（字典 logistics_sales_customer_category；0=企业客户 1=个人客户 2=政府机构 3=其他）"),
            // entity.supplier.type
            new CultureLineSeedItem("entity.supplier.type", "zh-CN", "供应商类型", "供应商类型（字典 logistics_sales_customer_category；0=企业客户 1=个人客户 2=政府机构 3=其他）"),
            // entity.supplier.type
            new CultureLineSeedItem("entity.supplier.type", "zh-HK", "供应商类型_hk", "供应商类型（字典 logistics_sales_customer_category；0=企业客户 1=个人客户 2=政府机构 3=其他）"),

            // entity.supplier.enterprisenature
            new CultureLineSeedItem("entity.supplier.enterprisenature", "en-US", "企业性质_us", "企业性质（字典 sys_enterprise_nature）"),
            // entity.supplier.enterprisenature
            new CultureLineSeedItem("entity.supplier.enterprisenature", "ja-JP", "企业性质_jp", "企业性质（字典 sys_enterprise_nature）"),
            // entity.supplier.enterprisenature
            new CultureLineSeedItem("entity.supplier.enterprisenature", "zh-CN", "企业性质", "企业性质（字典 sys_enterprise_nature）"),
            // entity.supplier.enterprisenature
            new CultureLineSeedItem("entity.supplier.enterprisenature", "zh-HK", "企业性质_hk", "企业性质（字典 sys_enterprise_nature）"),

            // entity.supplier.industryattribute
            new CultureLineSeedItem("entity.supplier.industryattribute", "en-US", "行业属性_us", "行业属性（字典 sys_industry_attribute）"),
            // entity.supplier.industryattribute
            new CultureLineSeedItem("entity.supplier.industryattribute", "ja-JP", "行业属性_jp", "行业属性（字典 sys_industry_attribute）"),
            // entity.supplier.industryattribute
            new CultureLineSeedItem("entity.supplier.industryattribute", "zh-CN", "行业属性", "行业属性（字典 sys_industry_attribute）"),
            // entity.supplier.industryattribute
            new CultureLineSeedItem("entity.supplier.industryattribute", "zh-HK", "行业属性_hk", "行业属性（字典 sys_industry_attribute）"),

            // entity.supplier.creditinfonumber
            new CultureLineSeedItem("entity.supplier.creditinfonumber", "en-US", "信用信息号_us", "信用信息号"),
            // entity.supplier.creditinfonumber
            new CultureLineSeedItem("entity.supplier.creditinfonumber", "ja-JP", "信用信息号_jp", "信用信息号"),
            // entity.supplier.creditinfonumber
            new CultureLineSeedItem("entity.supplier.creditinfonumber", "zh-CN", "信用信息号", "信用信息号"),
            // entity.supplier.creditinfonumber
            new CultureLineSeedItem("entity.supplier.creditinfonumber", "zh-HK", "信用信息号_hk", "信用信息号"),

            // entity.supplier.bankcountrycode
            new CultureLineSeedItem("entity.supplier.bankcountrycode", "en-US", "银行国家代码_us", "银行国家代码（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.supplier.bankcountrycode
            new CultureLineSeedItem("entity.supplier.bankcountrycode", "ja-JP", "银行国家代码_jp", "银行国家代码（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.supplier.bankcountrycode
            new CultureLineSeedItem("entity.supplier.bankcountrycode", "zh-CN", "银行国家代码", "银行国家代码（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.supplier.bankcountrycode
            new CultureLineSeedItem("entity.supplier.bankcountrycode", "zh-HK", "银行国家代码_hk", "银行国家代码（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.supplier.bankcode
            new CultureLineSeedItem("entity.supplier.bankcode", "en-US", "银行代码_us", "银行代码（选项 TaktBanks/options；DictValue=BankCode）"),
            // entity.supplier.bankcode
            new CultureLineSeedItem("entity.supplier.bankcode", "ja-JP", "银行代码_jp", "银行代码（选项 TaktBanks/options；DictValue=BankCode）"),
            // entity.supplier.bankcode
            new CultureLineSeedItem("entity.supplier.bankcode", "zh-CN", "银行代码", "银行代码（选项 TaktBanks/options；DictValue=BankCode）"),
            // entity.supplier.bankcode
            new CultureLineSeedItem("entity.supplier.bankcode", "zh-HK", "银行代码_hk", "银行代码（选项 TaktBanks/options；DictValue=BankCode）"),

            // entity.supplier.bankaccount
            new CultureLineSeedItem("entity.supplier.bankaccount", "en-US", "银行账户_us", "银行账户"),
            // entity.supplier.bankaccount
            new CultureLineSeedItem("entity.supplier.bankaccount", "ja-JP", "银行账户_jp", "银行账户"),
            // entity.supplier.bankaccount
            new CultureLineSeedItem("entity.supplier.bankaccount", "zh-CN", "银行账户", "银行账户"),
            // entity.supplier.bankaccount
            new CultureLineSeedItem("entity.supplier.bankaccount", "zh-HK", "银行账户_hk", "银行账户"),

            // entity.supplier.accountholder
            new CultureLineSeedItem("entity.supplier.accountholder", "en-US", "科目持有者_us", "科目持有者"),
            // entity.supplier.accountholder
            new CultureLineSeedItem("entity.supplier.accountholder", "ja-JP", "科目持有者_jp", "科目持有者"),
            // entity.supplier.accountholder
            new CultureLineSeedItem("entity.supplier.accountholder", "zh-CN", "科目持有者", "科目持有者"),
            // entity.supplier.accountholder
            new CultureLineSeedItem("entity.supplier.accountholder", "zh-HK", "科目持有者_hk", "科目持有者"),

            // entity.supplier.bankchargebearercode
            new CultureLineSeedItem("entity.supplier.bankchargebearercode", "en-US", "指令码_us", "指令码"),
            // entity.supplier.bankchargebearercode
            new CultureLineSeedItem("entity.supplier.bankchargebearercode", "ja-JP", "指令码_jp", "指令码"),
            // entity.supplier.bankchargebearercode
            new CultureLineSeedItem("entity.supplier.bankchargebearercode", "zh-CN", "指令码", "指令码"),
            // entity.supplier.bankchargebearercode
            new CultureLineSeedItem("entity.supplier.bankchargebearercode", "zh-HK", "指令码_hk", "指令码"),

            // entity.supplier.reconciliationaccount
            new CultureLineSeedItem("entity.supplier.reconciliationaccount", "en-US", "统驭科目_us", "统驭科目（选项 TaktAccountTitles/options?reconciliationOnly=true&amp;auxiliaryType=K；DictValue=AccountTitleCode）"),
            // entity.supplier.reconciliationaccount
            new CultureLineSeedItem("entity.supplier.reconciliationaccount", "ja-JP", "统驭科目_jp", "统驭科目（选项 TaktAccountTitles/options?reconciliationOnly=true&amp;auxiliaryType=K；DictValue=AccountTitleCode）"),
            // entity.supplier.reconciliationaccount
            new CultureLineSeedItem("entity.supplier.reconciliationaccount", "zh-CN", "统驭科目", "统驭科目（选项 TaktAccountTitles/options?reconciliationOnly=true&amp;auxiliaryType=K；DictValue=AccountTitleCode）"),
            // entity.supplier.reconciliationaccount
            new CultureLineSeedItem("entity.supplier.reconciliationaccount", "zh-HK", "统驭科目_hk", "统驭科目（选项 TaktAccountTitles/options?reconciliationOnly=true&amp;auxiliaryType=K；DictValue=AccountTitleCode）"),

            // entity.supplier.headofficeaccountcode
            new CultureLineSeedItem("entity.supplier.headofficeaccountcode", "en-US", "总部_us", "总部"),
            // entity.supplier.headofficeaccountcode
            new CultureLineSeedItem("entity.supplier.headofficeaccountcode", "ja-JP", "总部_jp", "总部"),
            // entity.supplier.headofficeaccountcode
            new CultureLineSeedItem("entity.supplier.headofficeaccountcode", "zh-CN", "总部", "总部"),
            // entity.supplier.headofficeaccountcode
            new CultureLineSeedItem("entity.supplier.headofficeaccountcode", "zh-HK", "总部_hk", "总部"),

            // entity.supplier.planninggroup
            new CultureLineSeedItem("entity.supplier.planninggroup", "en-US", "计划组_us", "计划组"),
            // entity.supplier.planninggroup
            new CultureLineSeedItem("entity.supplier.planninggroup", "ja-JP", "计划组_jp", "计划组"),
            // entity.supplier.planninggroup
            new CultureLineSeedItem("entity.supplier.planninggroup", "zh-CN", "计划组", "计划组"),
            // entity.supplier.planninggroup
            new CultureLineSeedItem("entity.supplier.planninggroup", "zh-HK", "计划组_hk", "计划组"),

            // entity.supplier.paymentterms
            new CultureLineSeedItem("entity.supplier.paymentterms", "en-US", "付款条件_us", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),
            // entity.supplier.paymentterms
            new CultureLineSeedItem("entity.supplier.paymentterms", "ja-JP", "付款条件_jp", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),
            // entity.supplier.paymentterms
            new CultureLineSeedItem("entity.supplier.paymentterms", "zh-CN", "付款条件", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),
            // entity.supplier.paymentterms
            new CultureLineSeedItem("entity.supplier.paymentterms", "zh-HK", "付款条件_hk", "付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等）"),

            // entity.supplier.doubleinvoicecheck
            new CultureLineSeedItem("entity.supplier.doubleinvoicecheck", "en-US", "检查双重发票_us", "检查双重发票（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.doubleinvoicecheck
            new CultureLineSeedItem("entity.supplier.doubleinvoicecheck", "ja-JP", "检查双重发票_jp", "检查双重发票（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.doubleinvoicecheck
            new CultureLineSeedItem("entity.supplier.doubleinvoicecheck", "zh-CN", "检查双重发票", "检查双重发票（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.doubleinvoicecheck
            new CultureLineSeedItem("entity.supplier.doubleinvoicecheck", "zh-HK", "检查双重发票_hk", "检查双重发票（字典 sys_yes_no；0=否 1=是）"),

            // entity.supplier.paymentmethod
            new CultureLineSeedItem("entity.supplier.paymentmethod", "en-US", "付款方式_us", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.supplier.paymentmethod
            new CultureLineSeedItem("entity.supplier.paymentmethod", "ja-JP", "付款方式_jp", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.supplier.paymentmethod
            new CultureLineSeedItem("entity.supplier.paymentmethod", "zh-CN", "付款方式", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),
            // entity.supplier.paymentmethod
            new CultureLineSeedItem("entity.supplier.paymentmethod", "zh-HK", "付款方式_hk", "付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）"),

            // entity.supplier.paymentblock
            new CultureLineSeedItem("entity.supplier.paymentblock", "en-US", "付款冻结_us", "付款冻结（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.paymentblock
            new CultureLineSeedItem("entity.supplier.paymentblock", "ja-JP", "付款冻结_jp", "付款冻结（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.paymentblock
            new CultureLineSeedItem("entity.supplier.paymentblock", "zh-CN", "付款冻结", "付款冻结（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.paymentblock
            new CultureLineSeedItem("entity.supplier.paymentblock", "zh-HK", "付款冻结_hk", "付款冻结（字典 sys_yes_no；0=否 1=是）"),

            // entity.supplier.housebank
            new CultureLineSeedItem("entity.supplier.housebank", "en-US", "开户行_us", "开户行（选项 TaktBanks/options；DictValue=BankCode）"),
            // entity.supplier.housebank
            new CultureLineSeedItem("entity.supplier.housebank", "ja-JP", "开户行_jp", "开户行（选项 TaktBanks/options；DictValue=BankCode）"),
            // entity.supplier.housebank
            new CultureLineSeedItem("entity.supplier.housebank", "zh-CN", "开户行", "开户行（选项 TaktBanks/options；DictValue=BankCode）"),
            // entity.supplier.housebank
            new CultureLineSeedItem("entity.supplier.housebank", "zh-HK", "开户行_hk", "开户行（选项 TaktBanks/options；DictValue=BankCode）"),

            // entity.supplier.clearingwithcustomer
            new CultureLineSeedItem("entity.supplier.clearingwithcustomer", "en-US", "客商对冲_us", "在客户和供应商之间清算（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.clearingwithcustomer
            new CultureLineSeedItem("entity.supplier.clearingwithcustomer", "ja-JP", "客商对冲_jp", "在客户和供应商之间清算（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.clearingwithcustomer
            new CultureLineSeedItem("entity.supplier.clearingwithcustomer", "zh-CN", "客商对冲", "在客户和供应商之间清算（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.clearingwithcustomer
            new CultureLineSeedItem("entity.supplier.clearingwithcustomer", "zh-HK", "客商对冲_hk", "在客户和供应商之间清算（字典 sys_yes_no；0=否 1=是）"),

            // entity.supplier.accountingclerk
            new CultureLineSeedItem("entity.supplier.accountingclerk", "en-US", "会计职员_us", "会计职员"),
            // entity.supplier.accountingclerk
            new CultureLineSeedItem("entity.supplier.accountingclerk", "ja-JP", "会计职员_jp", "会计职员"),
            // entity.supplier.accountingclerk
            new CultureLineSeedItem("entity.supplier.accountingclerk", "zh-CN", "会计职员", "会计职员"),
            // entity.supplier.accountingclerk
            new CultureLineSeedItem("entity.supplier.accountingclerk", "zh-HK", "会计职员_hk", "会计职员"),

            // entity.supplier.ouraccountatsupplier
            new CultureLineSeedItem("entity.supplier.ouraccountatsupplier", "en-US", "社内供应商_us", "我们带有供应商的帐目号"),
            // entity.supplier.ouraccountatsupplier
            new CultureLineSeedItem("entity.supplier.ouraccountatsupplier", "ja-JP", "社内供应商_jp", "我们带有供应商的帐目号"),
            // entity.supplier.ouraccountatsupplier
            new CultureLineSeedItem("entity.supplier.ouraccountatsupplier", "zh-CN", "社内供应商", "我们带有供应商的帐目号"),
            // entity.supplier.ouraccountatsupplier
            new CultureLineSeedItem("entity.supplier.ouraccountatsupplier", "zh-HK", "社内供应商_hk", "我们带有供应商的帐目号"),

            // entity.supplier.contactperson
            new CultureLineSeedItem("entity.supplier.contactperson", "en-US", "供应商联系人_us", "供应商联系人"),
            // entity.supplier.contactperson
            new CultureLineSeedItem("entity.supplier.contactperson", "ja-JP", "供应商联系人_jp", "供应商联系人"),
            // entity.supplier.contactperson
            new CultureLineSeedItem("entity.supplier.contactperson", "zh-CN", "供应商联系人", "供应商联系人"),
            // entity.supplier.contactperson
            new CultureLineSeedItem("entity.supplier.contactperson", "zh-HK", "供应商联系人_hk", "供应商联系人"),

            // entity.supplier.contactphone
            new CultureLineSeedItem("entity.supplier.contactphone", "en-US", "供应商联系电话_us", "供应商联系电话"),
            // entity.supplier.contactphone
            new CultureLineSeedItem("entity.supplier.contactphone", "ja-JP", "供应商联系电话_jp", "供应商联系电话"),
            // entity.supplier.contactphone
            new CultureLineSeedItem("entity.supplier.contactphone", "zh-CN", "供应商联系电话", "供应商联系电话"),
            // entity.supplier.contactphone
            new CultureLineSeedItem("entity.supplier.contactphone", "zh-HK", "供应商联系电话_hk", "供应商联系电话"),

            // entity.supplier.contactemail
            new CultureLineSeedItem("entity.supplier.contactemail", "en-US", "供应商联系邮件_us", "供应商联系邮件（邮箱地址短字符串 40 不够）"),
            // entity.supplier.contactemail
            new CultureLineSeedItem("entity.supplier.contactemail", "ja-JP", "供应商联系邮件_jp", "供应商联系邮件（邮箱地址短字符串 40 不够）"),
            // entity.supplier.contactemail
            new CultureLineSeedItem("entity.supplier.contactemail", "zh-CN", "供应商联系邮件", "供应商联系邮件（邮箱地址短字符串 40 不够）"),
            // entity.supplier.contactemail
            new CultureLineSeedItem("entity.supplier.contactemail", "zh-HK", "供应商联系邮件_hk", "供应商联系邮件（邮箱地址短字符串 40 不够）"),

            // entity.supplier.withholdingtaxcountry
            new CultureLineSeedItem("entity.supplier.withholdingtaxcountry", "en-US", "代扣所得税国家_us", "代扣所得税国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.supplier.withholdingtaxcountry
            new CultureLineSeedItem("entity.supplier.withholdingtaxcountry", "ja-JP", "代扣所得税国家_jp", "代扣所得税国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.supplier.withholdingtaxcountry
            new CultureLineSeedItem("entity.supplier.withholdingtaxcountry", "zh-CN", "代扣所得税国家", "代扣所得税国家（字典 sys_country_code；DictValue=ISO alpha-2）"),
            // entity.supplier.withholdingtaxcountry
            new CultureLineSeedItem("entity.supplier.withholdingtaxcountry", "zh-HK", "代扣所得税国家_hk", "代扣所得税国家（字典 sys_country_code；DictValue=ISO alpha-2）"),

            // entity.supplier.withholdingtaxtype
            new CultureLineSeedItem("entity.supplier.withholdingtaxtype", "en-US", "预扣税类型_us", "预扣税类型（选项 TaktTaxCodes/options；DictValue=TaxCode；选中后回填预扣税代码）"),
            // entity.supplier.withholdingtaxtype
            new CultureLineSeedItem("entity.supplier.withholdingtaxtype", "ja-JP", "预扣税类型_jp", "预扣税类型（选项 TaktTaxCodes/options；DictValue=TaxCode；选中后回填预扣税代码）"),
            // entity.supplier.withholdingtaxtype
            new CultureLineSeedItem("entity.supplier.withholdingtaxtype", "zh-CN", "预扣税类型", "预扣税类型（选项 TaktTaxCodes/options；DictValue=TaxCode；选中后回填预扣税代码）"),
            // entity.supplier.withholdingtaxtype
            new CultureLineSeedItem("entity.supplier.withholdingtaxtype", "zh-HK", "预扣税类型_hk", "预扣税类型（选项 TaktTaxCodes/options；DictValue=TaxCode；选中后回填预扣税代码）"),

            // entity.supplier.withholdingtaxcode
            new CultureLineSeedItem("entity.supplier.withholdingtaxcode", "en-US", "预扣税代码_us", "预扣税代码（由预扣税类型 WithholdingTaxType 回填；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.supplier.withholdingtaxcode
            new CultureLineSeedItem("entity.supplier.withholdingtaxcode", "ja-JP", "预扣税代码_jp", "预扣税代码（由预扣税类型 WithholdingTaxType 回填；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.supplier.withholdingtaxcode
            new CultureLineSeedItem("entity.supplier.withholdingtaxcode", "zh-CN", "预扣税代码", "预扣税代码（由预扣税类型 WithholdingTaxType 回填；选项 TaktTaxCodes/options；DictValue=TaxCode）"),
            // entity.supplier.withholdingtaxcode
            new CultureLineSeedItem("entity.supplier.withholdingtaxcode", "zh-HK", "预扣税代码_hk", "预扣税代码（由预扣税类型 WithholdingTaxType 回填；选项 TaktTaxCodes/options；DictValue=TaxCode）"),

            // entity.supplier.purchasingorganization
            new CultureLineSeedItem("entity.supplier.purchasingorganization", "en-US", "采购组织_us", "采购组织（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.supplier.purchasingorganization
            new CultureLineSeedItem("entity.supplier.purchasingorganization", "ja-JP", "采购组织_jp", "采购组织（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.supplier.purchasingorganization
            new CultureLineSeedItem("entity.supplier.purchasingorganization", "zh-CN", "采购组织", "采购组织（选项 TaktPlants/options；DictValue=PlantCode）"),
            // entity.supplier.purchasingorganization
            new CultureLineSeedItem("entity.supplier.purchasingorganization", "zh-HK", "采购组织_hk", "采购组织（选项 TaktPlants/options；DictValue=PlantCode）"),

            // entity.supplier.ordercurrencycode
            new CultureLineSeedItem("entity.supplier.ordercurrencycode", "en-US", "订单货币_us", "订单货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),
            // entity.supplier.ordercurrencycode
            new CultureLineSeedItem("entity.supplier.ordercurrencycode", "ja-JP", "订单货币_jp", "订单货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),
            // entity.supplier.ordercurrencycode
            new CultureLineSeedItem("entity.supplier.ordercurrencycode", "zh-CN", "订单货币", "订单货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),
            // entity.supplier.ordercurrencycode
            new CultureLineSeedItem("entity.supplier.ordercurrencycode", "zh-HK", "订单货币_hk", "订单货币（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）"),

            // entity.supplier.incoterms1
            new CultureLineSeedItem("entity.supplier.incoterms1", "en-US", "国际贸易条款1_us", "国际贸易条款1（字典 logistics_sales_incoterms1；CFR/CIF/…/FOB 等；默认 FOB）"),
            // entity.supplier.incoterms1
            new CultureLineSeedItem("entity.supplier.incoterms1", "ja-JP", "国际贸易条款1_jp", "国际贸易条款1（字典 logistics_sales_incoterms1；CFR/CIF/…/FOB 等；默认 FOB）"),
            // entity.supplier.incoterms1
            new CultureLineSeedItem("entity.supplier.incoterms1", "zh-CN", "国际贸易条款1", "国际贸易条款1（字典 logistics_sales_incoterms1；CFR/CIF/…/FOB 等；默认 FOB）"),
            // entity.supplier.incoterms1
            new CultureLineSeedItem("entity.supplier.incoterms1", "zh-HK", "国际贸易条款1_hk", "国际贸易条款1（字典 logistics_sales_incoterms1；CFR/CIF/…/FOB 等；默认 FOB）"),

            // entity.supplier.incoterms2
            new CultureLineSeedItem("entity.supplier.incoterms2", "en-US", "国际贸易条款2_us", "国际贸易条款2（地点说明）"),
            // entity.supplier.incoterms2
            new CultureLineSeedItem("entity.supplier.incoterms2", "ja-JP", "国际贸易条款2_jp", "国际贸易条款2（地点说明）"),
            // entity.supplier.incoterms2
            new CultureLineSeedItem("entity.supplier.incoterms2", "zh-CN", "国际贸易条款2", "国际贸易条款2（地点说明）"),
            // entity.supplier.incoterms2
            new CultureLineSeedItem("entity.supplier.incoterms2", "zh-HK", "国际贸易条款2_hk", "国际贸易条款2（地点说明）"),

            // entity.supplier.pricingdatecontrol
            new CultureLineSeedItem("entity.supplier.pricingdatecontrol", "en-US", "定价日期控制_us", "定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）"),
            // entity.supplier.pricingdatecontrol
            new CultureLineSeedItem("entity.supplier.pricingdatecontrol", "ja-JP", "定价日期控制_jp", "定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）"),
            // entity.supplier.pricingdatecontrol
            new CultureLineSeedItem("entity.supplier.pricingdatecontrol", "zh-CN", "定价日期控制", "定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）"),
            // entity.supplier.pricingdatecontrol
            new CultureLineSeedItem("entity.supplier.pricingdatecontrol", "zh-HK", "定价日期控制_hk", "定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）"),

            // entity.supplier.grbasedinvoiceinspection
            new CultureLineSeedItem("entity.supplier.grbasedinvoiceinspection", "en-US", "基于收货的发票校验_us", "基于收货的发票校验（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.grbasedinvoiceinspection
            new CultureLineSeedItem("entity.supplier.grbasedinvoiceinspection", "ja-JP", "基于收货的发票校验_jp", "基于收货的发票校验（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.grbasedinvoiceinspection
            new CultureLineSeedItem("entity.supplier.grbasedinvoiceinspection", "zh-CN", "基于收货的发票校验", "基于收货的发票校验（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.grbasedinvoiceinspection
            new CultureLineSeedItem("entity.supplier.grbasedinvoiceinspection", "zh-HK", "基于收货的发票校验_hk", "基于收货的发票校验（字典 sys_yes_no；0=否 1=是）"),

            // entity.supplier.evaluatedreceiptsettlement
            new CultureLineSeedItem("entity.supplier.evaluatedreceiptsettlement", "en-US", "自动评估GRR结算交货_us", "自动评估GRR结算交货（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.evaluatedreceiptsettlement
            new CultureLineSeedItem("entity.supplier.evaluatedreceiptsettlement", "ja-JP", "自动评估GRR结算交货_jp", "自动评估GRR结算交货（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.evaluatedreceiptsettlement
            new CultureLineSeedItem("entity.supplier.evaluatedreceiptsettlement", "zh-CN", "自动评估GRR结算交货", "自动评估GRR结算交货（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.evaluatedreceiptsettlement
            new CultureLineSeedItem("entity.supplier.evaluatedreceiptsettlement", "zh-HK", "自动评估GRR结算交货_hk", "自动评估GRR结算交货（字典 sys_yes_no；0=否 1=是）"),

            // entity.supplier.returnersflag
            new CultureLineSeedItem("entity.supplier.returnersflag", "en-US", "自动评估GR结算保留_us", "自动评估GR结算保留（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.returnersflag
            new CultureLineSeedItem("entity.supplier.returnersflag", "ja-JP", "自动评估GR结算保留_jp", "自动评估GR结算保留（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.returnersflag
            new CultureLineSeedItem("entity.supplier.returnersflag", "zh-CN", "自动评估GR结算保留", "自动评估GR结算保留（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.returnersflag
            new CultureLineSeedItem("entity.supplier.returnersflag", "zh-HK", "自动评估GR结算保留_hk", "自动评估GR结算保留（字典 sys_yes_no；0=否 1=是）"),

            // entity.supplier.automaticpurchaseorder
            new CultureLineSeedItem("entity.supplier.automaticpurchaseorder", "en-US", "自动建立采购订单_us", "自动建立采购订单（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.automaticpurchaseorder
            new CultureLineSeedItem("entity.supplier.automaticpurchaseorder", "ja-JP", "自动建立采购订单_jp", "自动建立采购订单（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.automaticpurchaseorder
            new CultureLineSeedItem("entity.supplier.automaticpurchaseorder", "zh-CN", "自动建立采购订单", "自动建立采购订单（字典 sys_yes_no；0=否 1=是）"),
            // entity.supplier.automaticpurchaseorder
            new CultureLineSeedItem("entity.supplier.automaticpurchaseorder", "zh-HK", "自动建立采购订单_hk", "自动建立采购订单（字典 sys_yes_no；0=否 1=是）"),

            // entity.supplier.purchasegroup
            new CultureLineSeedItem("entity.supplier.purchasegroup", "en-US", "采购组_us", "采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),
            // entity.supplier.purchasegroup
            new CultureLineSeedItem("entity.supplier.purchasegroup", "ja-JP", "采购组_jp", "采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),
            // entity.supplier.purchasegroup
            new CultureLineSeedItem("entity.supplier.purchasegroup", "zh-CN", "采购组", "采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),
            // entity.supplier.purchasegroup
            new CultureLineSeedItem("entity.supplier.purchasegroup", "zh-HK", "采购组_hk", "采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),

            // entity.supplier.taxnumber1
            new CultureLineSeedItem("entity.supplier.taxnumber1", "en-US", "税号1_us", "税号1"),
            // entity.supplier.taxnumber1
            new CultureLineSeedItem("entity.supplier.taxnumber1", "ja-JP", "税号1_jp", "税号1"),
            // entity.supplier.taxnumber1
            new CultureLineSeedItem("entity.supplier.taxnumber1", "zh-CN", "税号1", "税号1"),
            // entity.supplier.taxnumber1
            new CultureLineSeedItem("entity.supplier.taxnumber1", "zh-HK", "税号1_hk", "税号1"),

            // entity.supplier.taxnumber2
            new CultureLineSeedItem("entity.supplier.taxnumber2", "en-US", "税号2_us", "税号2"),
            // entity.supplier.taxnumber2
            new CultureLineSeedItem("entity.supplier.taxnumber2", "ja-JP", "税号2_jp", "税号2"),
            // entity.supplier.taxnumber2
            new CultureLineSeedItem("entity.supplier.taxnumber2", "zh-CN", "税号2", "税号2"),
            // entity.supplier.taxnumber2
            new CultureLineSeedItem("entity.supplier.taxnumber2", "zh-HK", "税号2_hk", "税号2"),

            // entity.supplier.taxnumber3
            new CultureLineSeedItem("entity.supplier.taxnumber3", "en-US", "税号3_us", "税号3（来源主数据最长 60）"),
            // entity.supplier.taxnumber3
            new CultureLineSeedItem("entity.supplier.taxnumber3", "ja-JP", "税号3_jp", "税号3（来源主数据最长 60）"),
            // entity.supplier.taxnumber3
            new CultureLineSeedItem("entity.supplier.taxnumber3", "zh-CN", "税号3", "税号3（来源主数据最长 60）"),
            // entity.supplier.taxnumber3
            new CultureLineSeedItem("entity.supplier.taxnumber3", "zh-HK", "税号3_hk", "税号3（来源主数据最长 60）"),

            // entity.supplier.creditlevel
            new CultureLineSeedItem("entity.supplier.creditlevel", "en-US", "信用等级_us", "信用等级（字典 logistics_credit_rating；0=无 1=A级 2=AA级 3=AAA级 4=B级 5=C级）"),
            // entity.supplier.creditlevel
            new CultureLineSeedItem("entity.supplier.creditlevel", "ja-JP", "信用等级_jp", "信用等级（字典 logistics_credit_rating；0=无 1=A级 2=AA级 3=AAA级 4=B级 5=C级）"),
            // entity.supplier.creditlevel
            new CultureLineSeedItem("entity.supplier.creditlevel", "zh-CN", "信用等级", "信用等级（字典 logistics_credit_rating；0=无 1=A级 2=AA级 3=AAA级 4=B级 5=C级）"),
            // entity.supplier.creditlevel
            new CultureLineSeedItem("entity.supplier.creditlevel", "zh-HK", "信用等级_hk", "信用等级（字典 logistics_credit_rating；0=无 1=A级 2=AA级 3=AAA级 4=B级 5=C级）"),

            // entity.supplier.level
            new CultureLineSeedItem("entity.supplier.level", "en-US", "供应商等级_us", "供应商等级（字典 logistics_customer_level；0=普通 1=重要 2=VIP 3=战略）"),
            // entity.supplier.level
            new CultureLineSeedItem("entity.supplier.level", "ja-JP", "供应商等级_jp", "供应商等级（字典 logistics_customer_level；0=普通 1=重要 2=VIP 3=战略）"),
            // entity.supplier.level
            new CultureLineSeedItem("entity.supplier.level", "zh-CN", "供应商等级", "供应商等级（字典 logistics_customer_level；0=普通 1=重要 2=VIP 3=战略）"),
            // entity.supplier.level
            new CultureLineSeedItem("entity.supplier.level", "zh-HK", "供应商等级_hk", "供应商等级（字典 logistics_customer_level；0=普通 1=重要 2=VIP 3=战略）"),

            // entity.supplier.sortorder
            new CultureLineSeedItem("entity.supplier.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.supplier.sortorder
            new CultureLineSeedItem("entity.supplier.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.supplier.sortorder
            new CultureLineSeedItem("entity.supplier.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.supplier.sortorder
            new CultureLineSeedItem("entity.supplier.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.supplier.status
            new CultureLineSeedItem("entity.supplier.status", "en-US", "供货商状态_us", "供货商状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.supplier.status
            new CultureLineSeedItem("entity.supplier.status", "ja-JP", "供货商状态_jp", "供货商状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.supplier.status
            new CultureLineSeedItem("entity.supplier.status", "zh-CN", "供货商状态", "供货商状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.supplier.status
            new CultureLineSeedItem("entity.supplier.status", "zh-HK", "供货商状态_hk", "供货商状态（字典 sys_normal_disable；1=启用，0=禁用）"),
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
        cultureLine.ResourceGroup = "Procurement";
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
