// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesBillingHeaderDtos.cs
// 创建时间：2026-11-09
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesBillingHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSalesBillingHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Sales;

// ========================================
// SalesBillingHeader 响应 DTO
// ========================================

/// <summary>
/// Takt销售开票主表实体（公司级）
/// 对应前端 TaktSalesBillingHeaderDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSalesBillingHeaderDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SalesBillingHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesBillingHeaderId { get; set; }

    /// <summary>
    /// 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
    /// </summary>
    public string BillingDocumentCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票类型
    /// </summary>
    public string? BillingType { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票类别
    /// </summary>
    public string? BillingCategory { get; set; } = string.Empty;

    /// <summary>
    /// SD 凭证类别
    /// </summary>
    public string? DocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售组织
    /// </summary>
    public string? SalesOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 分销渠道
    /// </summary>
    public string? DistributionChannel { get; set; } = string.Empty;

    /// <summary>
    /// 定价过程
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 单据条件号
    /// </summary>
    public string? ConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 装运条件（字典 logistics_sales_shipping_conditions）
    /// </summary>
    public string? ShippingConditions { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票日期
    /// </summary>
    public DateTime BillingDate { get; set; }

    /// <summary>
    /// 客户组
    /// </summary>
    public string? CustomerGroup { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件
    /// </summary>
    public string? Incoterms1 { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件(部分2)（最长 28，故 Length=28）
    /// </summary>
    public string? Incoterms2 { get; set; } = string.Empty;

    /// <summary>
    /// 过账状态
    /// </summary>
    public string? PostingStatus { get; set; } = string.Empty;

    /// <summary>
    /// 会计汇率
    /// </summary>
    public decimal? AccountingExchangeRate { get; set; }

    /// <summary>
    /// 付款条件
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 客户分配帐户组别
    /// </summary>
    public string? AccountAssignmentGroup { get; set; } = string.Empty;

    /// <summary>
    /// 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? CountryCode { get; set; } = string.Empty;

    /// <summary>
    /// 净价值
    /// </summary>
    public decimal NetAmount { get; set; }

    /// <summary>
    /// 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? PayerCode { get; set; } = string.Empty;

    /// <summary>
    /// 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 统计货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string? StatisticsCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 外贸数据编号
    /// </summary>
    public string? ForeignTradeCode { get; set; } = string.Empty;

    /// <summary>
    /// 已取消的开票凭证
    /// </summary>
    public string? CancelledBillingDocument { get; set; } = string.Empty;

    /// <summary>
    /// 发票清单类型
    /// </summary>
    public string? InvoiceListType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 定价的层次类型
    /// </summary>
    public string? PricingHierarchyType { get; set; } = string.Empty;

    /// <summary>
    /// 贸易伙伴
    /// </summary>
    public string? TradingPartner { get; set; } = string.Empty;

    /// <summary>
    /// 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? TaxDepartureCountry { get; set; } = string.Empty;

    /// <summary>
    /// 组织销售税编号
    /// </summary>
    public string? OrganizationSalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 国家销售税编号
    /// </summary>
    public string? CountrySalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 参考（最长 16，故 Length=16）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 已被取消
    /// </summary>
    public string? CancelledFlag { get; set; } = string.Empty;

    /// <summary>
    /// 换算日期
    /// </summary>
    public DateTime? ExchangeRateDate { get; set; }

    /// <summary>
    /// 付款参考（最长 30，故 Length=30）
    /// </summary>
    public string? PaymentReference { get; set; } = string.Empty;

    /// <summary>
    /// 冲销原因
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（当前登录用户对应的 EmployeeCode）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 销售开票明细列表（主子表关系）
    /// （子表：TaktSalesBillingLine）
    /// </summary>
    public List<TaktSalesBillingLineDto>? Lines { get; set; }

}

// ========================================
// SalesBillingHeader 查询 DTO
// ========================================

/// <summary>
/// SalesBillingHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSalesBillingHeaderQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 租户编码
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
    /// </summary>
    public string? BillingDocumentCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票类型
    /// </summary>
    public string? BillingType { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票类别
    /// </summary>
    public string? BillingCategory { get; set; } = string.Empty;

    /// <summary>
    /// SD 凭证类别
    /// </summary>
    public string? DocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售组织
    /// </summary>
    public string? SalesOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 分销渠道
    /// </summary>
    public string? DistributionChannel { get; set; } = string.Empty;

    /// <summary>
    /// 定价过程
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 单据条件号
    /// </summary>
    public string? ConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 装运条件（字典 logistics_sales_shipping_conditions）
    /// </summary>
    public string? ShippingConditions { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票日期（范围查询-开始）
    /// </summary>
    public DateTime? BillingDateStart { get; set; }

    /// <summary>
    /// 出具发票日期（范围查询-结束）
    /// </summary>
    public DateTime? BillingDateEnd { get; set; }

    /// <summary>
    /// 客户组
    /// </summary>
    public string? CustomerGroup { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件
    /// </summary>
    public string? Incoterms1 { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件(部分2)（最长 28，故 Length=28）
    /// </summary>
    public string? Incoterms2 { get; set; } = string.Empty;

    /// <summary>
    /// 过账状态
    /// </summary>
    public string? PostingStatus { get; set; } = string.Empty;

    /// <summary>
    /// 会计汇率
    /// </summary>
    public decimal? AccountingExchangeRate { get; set; }

    /// <summary>
    /// 付款条件
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 客户分配帐户组别
    /// </summary>
    public string? AccountAssignmentGroup { get; set; } = string.Empty;

    /// <summary>
    /// 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? CountryCode { get; set; } = string.Empty;

    /// <summary>
    /// 净价值
    /// </summary>
    public decimal? NetAmount { get; set; }

    /// <summary>
    /// 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? PayerCode { get; set; } = string.Empty;

    /// <summary>
    /// 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 统计货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string? StatisticsCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 外贸数据编号
    /// </summary>
    public string? ForeignTradeCode { get; set; } = string.Empty;

    /// <summary>
    /// 已取消的开票凭证
    /// </summary>
    public string? CancelledBillingDocument { get; set; } = string.Empty;

    /// <summary>
    /// 发票清单类型
    /// </summary>
    public string? InvoiceListType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 定价的层次类型
    /// </summary>
    public string? PricingHierarchyType { get; set; } = string.Empty;

    /// <summary>
    /// 贸易伙伴
    /// </summary>
    public string? TradingPartner { get; set; } = string.Empty;

    /// <summary>
    /// 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? TaxDepartureCountry { get; set; } = string.Empty;

    /// <summary>
    /// 组织销售税编号
    /// </summary>
    public string? OrganizationSalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 国家销售税编号
    /// </summary>
    public string? CountrySalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 参考（最长 16，故 Length=16）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 已被取消
    /// </summary>
    public string? CancelledFlag { get; set; } = string.Empty;

    /// <summary>
    /// 换算日期（范围查询-开始）
    /// </summary>
    public DateTime? ExchangeRateDateStart { get; set; }

    /// <summary>
    /// 换算日期（范围查询-结束）
    /// </summary>
    public DateTime? ExchangeRateDateEnd { get; set; }

    /// <summary>
    /// 付款参考（最长 30，故 Length=30）
    /// </summary>
    public string? PaymentReference { get; set; } = string.Empty;

    /// <summary>
    /// 冲销原因
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（当前登录用户对应的 EmployeeCode）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间（范围查询-开始）
    /// </summary>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间（范围查询-结束）
    /// </summary>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注（模糊查询）
    /// </summary>
    public string? Remark { get; set; }
}

// ========================================
// 创建SalesBillingHeader DTO
// ========================================

/// <summary>
/// 创建SalesBillingHeader DTO
/// </summary>
public class TaktSalesBillingHeaderCreateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
    /// </summary>
    [Required(ErrorMessage = "开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）不能为空")]
    public string BillingDocumentCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 开票类型
    /// </summary>
    public string? BillingType { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票类别
    /// </summary>
    public string? BillingCategory { get; set; } = string.Empty;

    /// <summary>
    /// SD 凭证类别
    /// </summary>
    public string? DocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code）
    /// </summary>
    [Required(ErrorMessage = "凭证货币（字典 accounting_financial_currency_code）不能为空")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售组织
    /// </summary>
    public string? SalesOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 分销渠道
    /// </summary>
    public string? DistributionChannel { get; set; } = string.Empty;

    /// <summary>
    /// 定价过程
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 单据条件号
    /// </summary>
    public string? ConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 装运条件（字典 logistics_sales_shipping_conditions）
    /// </summary>
    public string? ShippingConditions { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票日期
    /// </summary>
    public DateTime BillingDate { get; set; }

    /// <summary>
    /// 客户组
    /// </summary>
    public string? CustomerGroup { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件
    /// </summary>
    public string? Incoterms1 { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件(部分2)（最长 28，故 Length=28）
    /// </summary>
    public string? Incoterms2 { get; set; } = string.Empty;

    /// <summary>
    /// 过账状态
    /// </summary>
    public string? PostingStatus { get; set; } = string.Empty;

    /// <summary>
    /// 会计汇率
    /// </summary>
    public decimal? AccountingExchangeRate { get; set; }

    /// <summary>
    /// 付款条件
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 客户分配帐户组别
    /// </summary>
    public string? AccountAssignmentGroup { get; set; } = string.Empty;

    /// <summary>
    /// 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? CountryCode { get; set; } = string.Empty;

    /// <summary>
    /// 净价值
    /// </summary>
    public decimal NetAmount { get; set; }

    /// <summary>
    /// 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? PayerCode { get; set; } = string.Empty;

    /// <summary>
    /// 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    [Required(ErrorMessage = "售达方（选项 TaktCustomers/options；DictValue=CustomerCode）不能为空")]
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 统计货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string? StatisticsCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 外贸数据编号
    /// </summary>
    public string? ForeignTradeCode { get; set; } = string.Empty;

    /// <summary>
    /// 已取消的开票凭证
    /// </summary>
    public string? CancelledBillingDocument { get; set; } = string.Empty;

    /// <summary>
    /// 发票清单类型
    /// </summary>
    public string? InvoiceListType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 定价的层次类型
    /// </summary>
    public string? PricingHierarchyType { get; set; } = string.Empty;

    /// <summary>
    /// 贸易伙伴
    /// </summary>
    public string? TradingPartner { get; set; } = string.Empty;

    /// <summary>
    /// 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? TaxDepartureCountry { get; set; } = string.Empty;

    /// <summary>
    /// 组织销售税编号
    /// </summary>
    public string? OrganizationSalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 国家销售税编号
    /// </summary>
    public string? CountrySalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 参考（最长 16，故 Length=16）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 已被取消
    /// </summary>
    public string? CancelledFlag { get; set; } = string.Empty;

    /// <summary>
    /// 换算日期
    /// </summary>
    public DateTime? ExchangeRateDate { get; set; }

    /// <summary>
    /// 付款参考（最长 30，故 Length=30）
    /// </summary>
    public string? PaymentReference { get; set; } = string.Empty;

    /// <summary>
    /// 冲销原因
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（当前登录用户对应的 EmployeeCode）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 销售开票明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesBillingLineCreateDto>? Lines { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

}

// ========================================
// 更新SalesBillingHeader DTO
// ========================================

/// <summary>
/// 更新SalesBillingHeader DTO
/// 继承 TaktSalesBillingHeaderCreateDto，添加 SalesBillingHeaderId 字段
/// </summary>
public class TaktSalesBillingHeaderUpdateDto : TaktSalesBillingHeaderCreateDto
{
    /// <summary>
    /// SalesBillingHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesBillingHeaderId { get; set; }

    /// <summary>
    /// 销售开票明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public new List<TaktSalesBillingLineUpdateDto>? Lines { get; set; }

}

// ========================================
// SalesBillingHeader 状态 DTO
// ========================================

/// <summary>
/// SalesBillingHeader 状态更新 DTO
/// </summary>
public class TaktSalesBillingHeaderStatusDto
{
    /// <summary>
    /// SalesBillingHeaderID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesBillingHeaderId { get; set; }

    /// <summary>
    /// 过账状态
    /// </summary>
    [Required(ErrorMessage = "过账状态不能为空")]
    public string PostingStatus { get; set; } = string.Empty;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SalesBillingHeader 导入模板行 DTO
/// </summary>
public class TaktSalesBillingHeaderTemplateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
    /// </summary>
    public string? BillingDocumentCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票类型
    /// </summary>
    public string? BillingType { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票类别
    /// </summary>
    public string? BillingCategory { get; set; } = string.Empty;

    /// <summary>
    /// SD 凭证类别
    /// </summary>
    public string? DocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售组织
    /// </summary>
    public string? SalesOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 分销渠道
    /// </summary>
    public string? DistributionChannel { get; set; } = string.Empty;

    /// <summary>
    /// 定价过程
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 单据条件号
    /// </summary>
    public string? ConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 装运条件（字典 logistics_sales_shipping_conditions）
    /// </summary>
    public string? ShippingConditions { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票日期
    /// </summary>
    public DateTime? BillingDate { get; set; }

    /// <summary>
    /// 客户组
    /// </summary>
    public string? CustomerGroup { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件
    /// </summary>
    public string? Incoterms1 { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件(部分2)（最长 28，故 Length=28）
    /// </summary>
    public string? Incoterms2 { get; set; } = string.Empty;

    /// <summary>
    /// 过账状态
    /// </summary>
    public string? PostingStatus { get; set; } = string.Empty;

    /// <summary>
    /// 会计汇率
    /// </summary>
    public decimal? AccountingExchangeRate { get; set; }

    /// <summary>
    /// 付款条件
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 客户分配帐户组别
    /// </summary>
    public string? AccountAssignmentGroup { get; set; } = string.Empty;

    /// <summary>
    /// 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? CountryCode { get; set; } = string.Empty;

    /// <summary>
    /// 净价值
    /// </summary>
    public decimal? NetAmount { get; set; }

    /// <summary>
    /// 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? PayerCode { get; set; } = string.Empty;

    /// <summary>
    /// 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 统计货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string? StatisticsCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 外贸数据编号
    /// </summary>
    public string? ForeignTradeCode { get; set; } = string.Empty;

    /// <summary>
    /// 已取消的开票凭证
    /// </summary>
    public string? CancelledBillingDocument { get; set; } = string.Empty;

    /// <summary>
    /// 发票清单类型
    /// </summary>
    public string? InvoiceListType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 定价的层次类型
    /// </summary>
    public string? PricingHierarchyType { get; set; } = string.Empty;

    /// <summary>
    /// 贸易伙伴
    /// </summary>
    public string? TradingPartner { get; set; } = string.Empty;

    /// <summary>
    /// 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? TaxDepartureCountry { get; set; } = string.Empty;

    /// <summary>
    /// 组织销售税编号
    /// </summary>
    public string? OrganizationSalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 国家销售税编号
    /// </summary>
    public string? CountrySalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 参考（最长 16，故 Length=16）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 已被取消
    /// </summary>
    public string? CancelledFlag { get; set; } = string.Empty;

    /// <summary>
    /// 换算日期
    /// </summary>
    public DateTime? ExchangeRateDate { get; set; }

    /// <summary>
    /// 付款参考（最长 30，故 Length=30）
    /// </summary>
    public string? PaymentReference { get; set; } = string.Empty;

    /// <summary>
    /// 冲销原因
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（当前登录用户对应的 EmployeeCode）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 销售开票明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesBillingLineCreateDto>? Lines { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

/// <summary>
/// SalesBillingHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSalesBillingHeaderImportDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
    /// </summary>
    public string? BillingDocumentCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票类型
    /// </summary>
    public string? BillingType { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票类别
    /// </summary>
    public string? BillingCategory { get; set; } = string.Empty;

    /// <summary>
    /// SD 凭证类别
    /// </summary>
    public string? DocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售组织
    /// </summary>
    public string? SalesOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 分销渠道
    /// </summary>
    public string? DistributionChannel { get; set; } = string.Empty;

    /// <summary>
    /// 定价过程
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 单据条件号
    /// </summary>
    public string? ConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 装运条件（字典 logistics_sales_shipping_conditions）
    /// </summary>
    public string? ShippingConditions { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票日期
    /// </summary>
    public DateTime? BillingDate { get; set; }

    /// <summary>
    /// 客户组
    /// </summary>
    public string? CustomerGroup { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件
    /// </summary>
    public string? Incoterms1 { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件(部分2)（最长 28，故 Length=28）
    /// </summary>
    public string? Incoterms2 { get; set; } = string.Empty;

    /// <summary>
    /// 过账状态
    /// </summary>
    public string? PostingStatus { get; set; } = string.Empty;

    /// <summary>
    /// 会计汇率
    /// </summary>
    public decimal? AccountingExchangeRate { get; set; }

    /// <summary>
    /// 付款条件
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 客户分配帐户组别
    /// </summary>
    public string? AccountAssignmentGroup { get; set; } = string.Empty;

    /// <summary>
    /// 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? CountryCode { get; set; } = string.Empty;

    /// <summary>
    /// 净价值
    /// </summary>
    public decimal? NetAmount { get; set; }

    /// <summary>
    /// 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? PayerCode { get; set; } = string.Empty;

    /// <summary>
    /// 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 统计货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string? StatisticsCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 外贸数据编号
    /// </summary>
    public string? ForeignTradeCode { get; set; } = string.Empty;

    /// <summary>
    /// 已取消的开票凭证
    /// </summary>
    public string? CancelledBillingDocument { get; set; } = string.Empty;

    /// <summary>
    /// 发票清单类型
    /// </summary>
    public string? InvoiceListType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 定价的层次类型
    /// </summary>
    public string? PricingHierarchyType { get; set; } = string.Empty;

    /// <summary>
    /// 贸易伙伴
    /// </summary>
    public string? TradingPartner { get; set; } = string.Empty;

    /// <summary>
    /// 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? TaxDepartureCountry { get; set; } = string.Empty;

    /// <summary>
    /// 组织销售税编号
    /// </summary>
    public string? OrganizationSalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 国家销售税编号
    /// </summary>
    public string? CountrySalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 参考（最长 16，故 Length=16）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 已被取消
    /// </summary>
    public string? CancelledFlag { get; set; } = string.Empty;

    /// <summary>
    /// 换算日期
    /// </summary>
    public DateTime? ExchangeRateDate { get; set; }

    /// <summary>
    /// 付款参考（最长 30，故 Length=30）
    /// </summary>
    public string? PaymentReference { get; set; } = string.Empty;

    /// <summary>
    /// 冲销原因
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（当前登录用户对应的 EmployeeCode）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 销售开票明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesBillingLineCreateDto>? Lines { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

// ========================================
// 导出 DTO
// ========================================

/// <summary>
/// SalesBillingHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSalesBillingHeaderExportDto
{
    /// <summary>
    /// SalesBillingHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesBillingHeaderId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
    /// </summary>
    public string BillingDocumentCode { get; set; } = string.Empty;

    /// <summary>
    /// 开票类型
    /// </summary>
    public string? BillingType { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票类别
    /// </summary>
    public string? BillingCategory { get; set; } = string.Empty;

    /// <summary>
    /// SD 凭证类别
    /// </summary>
    public string? DocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售组织
    /// </summary>
    public string? SalesOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 分销渠道
    /// </summary>
    public string? DistributionChannel { get; set; } = string.Empty;

    /// <summary>
    /// 定价过程
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 单据条件号
    /// </summary>
    public string? ConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 装运条件（字典 logistics_sales_shipping_conditions）
    /// </summary>
    public string? ShippingConditions { get; set; } = string.Empty;

    /// <summary>
    /// 出具发票日期
    /// </summary>
    public DateTime BillingDate { get; set; }

    /// <summary>
    /// 客户组
    /// </summary>
    public string? CustomerGroup { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件
    /// </summary>
    public string? Incoterms1 { get; set; } = string.Empty;

    /// <summary>
    /// 国际贸易条件(部分2)（最长 28，故 Length=28）
    /// </summary>
    public string? Incoterms2 { get; set; } = string.Empty;

    /// <summary>
    /// 过账状态
    /// </summary>
    public string? PostingStatus { get; set; } = string.Empty;

    /// <summary>
    /// 会计汇率
    /// </summary>
    public decimal? AccountingExchangeRate { get; set; }

    /// <summary>
    /// 付款条件
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 客户分配帐户组别
    /// </summary>
    public string? AccountAssignmentGroup { get; set; } = string.Empty;

    /// <summary>
    /// 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? CountryCode { get; set; } = string.Empty;

    /// <summary>
    /// 净价值
    /// </summary>
    public decimal NetAmount { get; set; }

    /// <summary>
    /// 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? PayerCode { get; set; } = string.Empty;

    /// <summary>
    /// 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 统计货币（字典 accounting_financial_currency_code）
    /// </summary>
    public string? StatisticsCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 外贸数据编号
    /// </summary>
    public string? ForeignTradeCode { get; set; } = string.Empty;

    /// <summary>
    /// 已取消的开票凭证
    /// </summary>
    public string? CancelledBillingDocument { get; set; } = string.Empty;

    /// <summary>
    /// 发票清单类型
    /// </summary>
    public string? InvoiceListType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 定价的层次类型
    /// </summary>
    public string? PricingHierarchyType { get; set; } = string.Empty;

    /// <summary>
    /// 贸易伙伴
    /// </summary>
    public string? TradingPartner { get; set; } = string.Empty;

    /// <summary>
    /// 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
    /// </summary>
    public string? TaxDepartureCountry { get; set; } = string.Empty;

    /// <summary>
    /// 组织销售税编号
    /// </summary>
    public string? OrganizationSalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 国家销售税编号
    /// </summary>
    public string? CountrySalesTaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// 参考（最长 16，故 Length=16）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 已被取消
    /// </summary>
    public string? CancelledFlag { get; set; } = string.Empty;

    /// <summary>
    /// 换算日期
    /// </summary>
    public DateTime? ExchangeRateDate { get; set; }

    /// <summary>
    /// 付款参考（最长 30，故 Length=30）
    /// </summary>
    public string? PaymentReference { get; set; } = string.Empty;

    /// <summary>
    /// 冲销原因
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（当前登录用户对应的 EmployeeCode）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
