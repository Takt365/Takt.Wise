// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：billingHeader.types.ts
// 创建时间：2026-11-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/sales 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { SalesBillingLineUpdate } from '@/types/logistics/sales/billingLine.types';

/**
 * Takt销售开票主表实体（公司级）
 * 对应前端 TaktSalesBillingHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SalesBillingHeader
 * @description 对应后端 TaktSalesBillingHeaderDto
 */
export interface SalesBillingHeader extends CompanyDtoBase {
  /**
   * SalesBillingHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  salesBillingHeaderId: string;

  /**
   * 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
   */
  billingDocumentCode: string;

  /**
   * 开票类型
   */
  billingType?: string;

  /**
   * 出具发票类别
   */
  billingCategory?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 凭证货币（字典 accounting_financial_currency_code）
   */
  currencyCode: string;

  /**
   * 销售组织
   */
  salesOrganization?: string;

  /**
   * 分销渠道
   */
  distributionChannel?: string;

  /**
   * 定价过程
   */
  pricingProcedure?: string;

  /**
   * 单据条件号
   */
  conditionCode?: string;

  /**
   * 装运条件（字典 logistics_sales_shipping_conditions）
   */
  shippingConditions?: string;

  /**
   * 出具发票日期
   */
  billingDate: string;

  /**
   * 客户组
   */
  customerGroup?: string;

  /**
   * 国际贸易条件
   */
  incoterms1?: string;

  /**
   * 国际贸易条件(部分2)（最长 28，故 Length=28）
   */
  incoterms2?: string;

  /**
   * 过账状态
   */
  postingStatus?: string;

  /**
   * 会计汇率
   */
  accountingExchangeRate?: number;

  /**
   * 付款条件
   */
  paymentTerms?: string;

  /**
   * 客户分配帐户组别
   */
  accountAssignmentGroup?: string;

  /**
   * 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  countryCode?: string;

  /**
   * 净价值
   */
  netAmount: number;

  /**
   * 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  payerCode?: string;

  /**
   * 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode: string;

  /**
   * 统计货币（字典 accounting_financial_currency_code）
   */
  statisticsCurrencyCode?: string;

  /**
   * 外贸数据编号
   */
  foreignTradeCode?: string;

  /**
   * 已取消的开票凭证
   */
  cancelledBillingDocument?: string;

  /**
   * 发票清单类型
   */
  invoiceListType?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 定价的层次类型
   */
  pricingHierarchyType?: string;

  /**
   * 贸易伙伴
   */
  tradingPartner?: string;

  /**
   * 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  taxDepartureCountry?: string;

  /**
   * 组织销售税编号
   */
  organizationSalesTaxNumber?: string;

  /**
   * 国家销售税编号
   */
  countrySalesTaxNumber?: string;

  /**
   * 参考（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 已被取消
   */
  cancelledFlag?: string;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

  /**
   * 付款参考（最长 30，故 Length=30）
   */
  paymentReference?: string;

  /**
   * 冲销原因
   */
  reversalReason?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 销售开票明细列表（主子表关系） （子表：TaktSalesBillingLine）
   */
  lines?: SalesBillingLine[];

}

/**
 * SalesBillingHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SalesBillingHeaderQuery
 * @description 对应后端 TaktSalesBillingHeaderQueryDto
 */
export interface SalesBillingHeaderQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode?: string;

  /**
   * 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
   */
  billingDocumentCode?: string;

  /**
   * 开票类型
   */
  billingType?: string;

  /**
   * 出具发票类别
   */
  billingCategory?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 凭证货币（字典 accounting_financial_currency_code）
   */
  currencyCode?: string;

  /**
   * 销售组织
   */
  salesOrganization?: string;

  /**
   * 分销渠道
   */
  distributionChannel?: string;

  /**
   * 定价过程
   */
  pricingProcedure?: string;

  /**
   * 单据条件号
   */
  conditionCode?: string;

  /**
   * 装运条件（字典 logistics_sales_shipping_conditions）
   */
  shippingConditions?: string;

  /**
   * 出具发票日期（范围查询-开始）
   */
  billingDateStart?: string;

  /**
   * 出具发票日期（范围查询-结束）
   */
  billingDateEnd?: string;

  /**
   * 客户组
   */
  customerGroup?: string;

  /**
   * 国际贸易条件
   */
  incoterms1?: string;

  /**
   * 国际贸易条件(部分2)（最长 28，故 Length=28）
   */
  incoterms2?: string;

  /**
   * 过账状态
   */
  postingStatus?: string;

  /**
   * 会计汇率
   */
  accountingExchangeRate?: number;

  /**
   * 付款条件
   */
  paymentTerms?: string;

  /**
   * 客户分配帐户组别
   */
  accountAssignmentGroup?: string;

  /**
   * 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  countryCode?: string;

  /**
   * 净价值
   */
  netAmount?: number;

  /**
   * 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  payerCode?: string;

  /**
   * 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 统计货币（字典 accounting_financial_currency_code）
   */
  statisticsCurrencyCode?: string;

  /**
   * 外贸数据编号
   */
  foreignTradeCode?: string;

  /**
   * 已取消的开票凭证
   */
  cancelledBillingDocument?: string;

  /**
   * 发票清单类型
   */
  invoiceListType?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 定价的层次类型
   */
  pricingHierarchyType?: string;

  /**
   * 贸易伙伴
   */
  tradingPartner?: string;

  /**
   * 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  taxDepartureCountry?: string;

  /**
   * 组织销售税编号
   */
  organizationSalesTaxNumber?: string;

  /**
   * 国家销售税编号
   */
  countrySalesTaxNumber?: string;

  /**
   * 参考（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 已被取消
   */
  cancelledFlag?: string;

  /**
   * 换算日期（范围查询-开始）
   */
  exchangeRateDateStart?: string;

  /**
   * 换算日期（范围查询-结束）
   */
  exchangeRateDateEnd?: string;

  /**
   * 付款参考（最长 30，故 Length=30）
   */
  paymentReference?: string;

  /**
   * 冲销原因
   */
  reversalReason?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 创建时间（范围查询-开始）
   */
  createdAtStart?: string;

  /**
   * 创建时间（范围查询-结束）
   */
  createdAtEnd?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注（模糊查询）
   */
  remark?: string;

}

/**
 * 创建SalesBillingHeader DTO
 * 对应前端 SalesBillingHeaderCreate
 * @description 对应后端 TaktSalesBillingHeaderCreateDto
 */
export interface SalesBillingHeaderCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode: string;

  /**
   * 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
   */
  billingDocumentCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 开票类型
   */
  billingType?: string;

  /**
   * 出具发票类别
   */
  billingCategory?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 凭证货币（字典 accounting_financial_currency_code）
   */
  currencyCode: string;

  /**
   * 销售组织
   */
  salesOrganization?: string;

  /**
   * 分销渠道
   */
  distributionChannel?: string;

  /**
   * 定价过程
   */
  pricingProcedure?: string;

  /**
   * 单据条件号
   */
  conditionCode?: string;

  /**
   * 装运条件（字典 logistics_sales_shipping_conditions）
   */
  shippingConditions?: string;

  /**
   * 出具发票日期
   */
  billingDate: string;

  /**
   * 客户组
   */
  customerGroup?: string;

  /**
   * 国际贸易条件
   */
  incoterms1?: string;

  /**
   * 国际贸易条件(部分2)（最长 28，故 Length=28）
   */
  incoterms2?: string;

  /**
   * 过账状态
   */
  postingStatus?: string;

  /**
   * 会计汇率
   */
  accountingExchangeRate?: number;

  /**
   * 付款条件
   */
  paymentTerms?: string;

  /**
   * 客户分配帐户组别
   */
  accountAssignmentGroup?: string;

  /**
   * 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  countryCode?: string;

  /**
   * 净价值
   */
  netAmount: number;

  /**
   * 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  payerCode?: string;

  /**
   * 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode: string;

  /**
   * 统计货币（字典 accounting_financial_currency_code）
   */
  statisticsCurrencyCode?: string;

  /**
   * 外贸数据编号
   */
  foreignTradeCode?: string;

  /**
   * 已取消的开票凭证
   */
  cancelledBillingDocument?: string;

  /**
   * 发票清单类型
   */
  invoiceListType?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 定价的层次类型
   */
  pricingHierarchyType?: string;

  /**
   * 贸易伙伴
   */
  tradingPartner?: string;

  /**
   * 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  taxDepartureCountry?: string;

  /**
   * 组织销售税编号
   */
  organizationSalesTaxNumber?: string;

  /**
   * 国家销售税编号
   */
  countrySalesTaxNumber?: string;

  /**
   * 参考（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 已被取消
   */
  cancelledFlag?: string;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

  /**
   * 付款参考（最长 30，故 Length=30）
   */
  paymentReference?: string;

  /**
   * 冲销原因
   */
  reversalReason?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 销售开票明细列表（主子表关系）（子表，级联保存）
   */
  lines?: SalesBillingLineCreate[];

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * 更新SalesBillingHeader DTO
 * 继承 TaktSalesBillingHeaderCreateDto，添加 SalesBillingHeaderId 字段
 * 对应前端 SalesBillingHeaderUpdate
 * @description 对应后端 TaktSalesBillingHeaderUpdateDto
 */
export interface SalesBillingHeaderUpdate extends SalesBillingHeaderCreate {
  /**
   * SalesBillingHeaderID（标识要更新的实体）
   */
  salesBillingHeaderId: string;

  /**
   * 销售开票明细列表（主子表关系）（子表，级联保存）
   */
  lines?: SalesBillingLineUpdate[];

}

/**
 * SalesBillingHeader 状态更新 DTO
 * 对应前端 SalesBillingHeaderStatus
 * @description 对应后端 TaktSalesBillingHeaderStatusDto
 */
export interface SalesBillingHeaderStatus {
  /**
   * SalesBillingHeaderID
   */
  salesBillingHeaderId: string;

  /**
   * 过账状态
   */
  postingStatus: string;

}

/**
 * SalesBillingHeader 导入模板行 DTO
 * 对应前端 SalesBillingHeaderTemplate
 * @description 对应后端 TaktSalesBillingHeaderTemplateDto
 */
export interface SalesBillingHeaderTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
   */
  billingDocumentCode?: string;

  /**
   * 开票类型
   */
  billingType?: string;

  /**
   * 出具发票类别
   */
  billingCategory?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 凭证货币（字典 accounting_financial_currency_code）
   */
  currencyCode?: string;

  /**
   * 销售组织
   */
  salesOrganization?: string;

  /**
   * 分销渠道
   */
  distributionChannel?: string;

  /**
   * 定价过程
   */
  pricingProcedure?: string;

  /**
   * 单据条件号
   */
  conditionCode?: string;

  /**
   * 装运条件（字典 logistics_sales_shipping_conditions）
   */
  shippingConditions?: string;

  /**
   * 出具发票日期
   */
  billingDate?: string;

  /**
   * 客户组
   */
  customerGroup?: string;

  /**
   * 国际贸易条件
   */
  incoterms1?: string;

  /**
   * 国际贸易条件(部分2)（最长 28，故 Length=28）
   */
  incoterms2?: string;

  /**
   * 过账状态
   */
  postingStatus?: string;

  /**
   * 会计汇率
   */
  accountingExchangeRate?: number;

  /**
   * 付款条件
   */
  paymentTerms?: string;

  /**
   * 客户分配帐户组别
   */
  accountAssignmentGroup?: string;

  /**
   * 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  countryCode?: string;

  /**
   * 净价值
   */
  netAmount?: number;

  /**
   * 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  payerCode?: string;

  /**
   * 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 统计货币（字典 accounting_financial_currency_code）
   */
  statisticsCurrencyCode?: string;

  /**
   * 外贸数据编号
   */
  foreignTradeCode?: string;

  /**
   * 已取消的开票凭证
   */
  cancelledBillingDocument?: string;

  /**
   * 发票清单类型
   */
  invoiceListType?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 定价的层次类型
   */
  pricingHierarchyType?: string;

  /**
   * 贸易伙伴
   */
  tradingPartner?: string;

  /**
   * 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  taxDepartureCountry?: string;

  /**
   * 组织销售税编号
   */
  organizationSalesTaxNumber?: string;

  /**
   * 国家销售税编号
   */
  countrySalesTaxNumber?: string;

  /**
   * 参考（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 已被取消
   */
  cancelledFlag?: string;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

  /**
   * 付款参考（最长 30，故 Length=30）
   */
  paymentReference?: string;

  /**
   * 冲销原因
   */
  reversalReason?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 销售开票明细列表（主子表关系）（子表，级联保存）
   */
  lines?: SalesBillingLineCreate[];

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * SalesBillingHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SalesBillingHeaderImport
 * @description 对应后端 TaktSalesBillingHeaderImportDto
 */
export interface SalesBillingHeaderImport {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
   */
  billingDocumentCode?: string;

  /**
   * 开票类型
   */
  billingType?: string;

  /**
   * 出具发票类别
   */
  billingCategory?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 凭证货币（字典 accounting_financial_currency_code）
   */
  currencyCode?: string;

  /**
   * 销售组织
   */
  salesOrganization?: string;

  /**
   * 分销渠道
   */
  distributionChannel?: string;

  /**
   * 定价过程
   */
  pricingProcedure?: string;

  /**
   * 单据条件号
   */
  conditionCode?: string;

  /**
   * 装运条件（字典 logistics_sales_shipping_conditions）
   */
  shippingConditions?: string;

  /**
   * 出具发票日期
   */
  billingDate?: string;

  /**
   * 客户组
   */
  customerGroup?: string;

  /**
   * 国际贸易条件
   */
  incoterms1?: string;

  /**
   * 国际贸易条件(部分2)（最长 28，故 Length=28）
   */
  incoterms2?: string;

  /**
   * 过账状态
   */
  postingStatus?: string;

  /**
   * 会计汇率
   */
  accountingExchangeRate?: number;

  /**
   * 付款条件
   */
  paymentTerms?: string;

  /**
   * 客户分配帐户组别
   */
  accountAssignmentGroup?: string;

  /**
   * 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  countryCode?: string;

  /**
   * 净价值
   */
  netAmount?: number;

  /**
   * 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  payerCode?: string;

  /**
   * 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 统计货币（字典 accounting_financial_currency_code）
   */
  statisticsCurrencyCode?: string;

  /**
   * 外贸数据编号
   */
  foreignTradeCode?: string;

  /**
   * 已取消的开票凭证
   */
  cancelledBillingDocument?: string;

  /**
   * 发票清单类型
   */
  invoiceListType?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 定价的层次类型
   */
  pricingHierarchyType?: string;

  /**
   * 贸易伙伴
   */
  tradingPartner?: string;

  /**
   * 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  taxDepartureCountry?: string;

  /**
   * 组织销售税编号
   */
  organizationSalesTaxNumber?: string;

  /**
   * 国家销售税编号
   */
  countrySalesTaxNumber?: string;

  /**
   * 参考（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 已被取消
   */
  cancelledFlag?: string;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

  /**
   * 付款参考（最长 30，故 Length=30）
   */
  paymentReference?: string;

  /**
   * 冲销原因
   */
  reversalReason?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 销售开票明细列表（主子表关系）（子表，级联保存）
   */
  lines?: SalesBillingLineCreate[];

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * SalesBillingHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SalesBillingHeaderExport
 * @description 对应后端 TaktSalesBillingHeaderExportDto
 */
export interface SalesBillingHeaderExport {
  /**
   * SalesBillingHeaderID
   */
  salesBillingHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 开票凭证（前端表单选择编码规则后自动通过 TaktNumbering 开票凭证规则生成并展示，非手输；单据类型菜单：销售开票）
   */
  billingDocumentCode: string;

  /**
   * 开票类型
   */
  billingType?: string;

  /**
   * 出具发票类别
   */
  billingCategory?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 凭证货币（字典 accounting_financial_currency_code）
   */
  currencyCode: string;

  /**
   * 销售组织
   */
  salesOrganization?: string;

  /**
   * 分销渠道
   */
  distributionChannel?: string;

  /**
   * 定价过程
   */
  pricingProcedure?: string;

  /**
   * 单据条件号
   */
  conditionCode?: string;

  /**
   * 装运条件（字典 logistics_sales_shipping_conditions）
   */
  shippingConditions?: string;

  /**
   * 出具发票日期
   */
  billingDate: string;

  /**
   * 客户组
   */
  customerGroup?: string;

  /**
   * 国际贸易条件
   */
  incoterms1?: string;

  /**
   * 国际贸易条件(部分2)（最长 28，故 Length=28）
   */
  incoterms2?: string;

  /**
   * 过账状态
   */
  postingStatus?: string;

  /**
   * 会计汇率
   */
  accountingExchangeRate?: number;

  /**
   * 付款条件
   */
  paymentTerms?: string;

  /**
   * 客户分配帐户组别
   */
  accountAssignmentGroup?: string;

  /**
   * 目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  countryCode?: string;

  /**
   * 净价值
   */
  netAmount: number;

  /**
   * 付款方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  payerCode?: string;

  /**
   * 售达方（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode: string;

  /**
   * 统计货币（字典 accounting_financial_currency_code）
   */
  statisticsCurrencyCode?: string;

  /**
   * 外贸数据编号
   */
  foreignTradeCode?: string;

  /**
   * 已取消的开票凭证
   */
  cancelledBillingDocument?: string;

  /**
   * 发票清单类型
   */
  invoiceListType?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 定价的层次类型
   */
  pricingHierarchyType?: string;

  /**
   * 贸易伙伴
   */
  tradingPartner?: string;

  /**
   * 征税国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  taxDepartureCountry?: string;

  /**
   * 组织销售税编号
   */
  organizationSalesTaxNumber?: string;

  /**
   * 国家销售税编号
   */
  countrySalesTaxNumber?: string;

  /**
   * 参考（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 已被取消
   */
  cancelledFlag?: string;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

  /**
   * 付款参考（最长 30，故 Length=30）
   */
  paymentReference?: string;

  /**
   * 冲销原因
   */
  reversalReason?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建时间
   */
  createdAt: string;

}

