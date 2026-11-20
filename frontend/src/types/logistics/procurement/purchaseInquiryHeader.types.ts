// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：purchaseInquiryHeader.types.ts
// 创建时间：2026-11-12
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/procurement 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 采购询价实体
 * 对应前端 TaktPurchaseInquiryHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PurchaseInquiryHeader
 * @description 对应后端 TaktPurchaseInquiryHeaderDto
 */
export interface PurchaseInquiryHeader extends CompanyDtoBase {
  /**
   * PurchaseInquiryHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseInquiryHeaderId: string;

  /**
   * 采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）
   */
  purchaseInquiryCode: string;

  /**
   * 询价日期
   */
  inquiryDate: string;

  /**
   * 报价截止日期
   */
  quoteDeadlineDate?: string;

  /**
   * 询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  inquiryEmployeeId?: string;

  /**
   * 询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  inquiryEmployeeName?: string;

  /**
   * 询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode: string;

  /**
   * 询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1: string;

  /**
   * 采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）
   */
  purchaseInquiryType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate: number;

  /**
   * 税费
   */
  taxAmount: number;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）
   */
  paymentMode: string;

  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）
   */
  chainScheme: number;

  /**
   * 询价总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 询价总金额
   */
  totalAmount: number;

  /**
   * 已转价格数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转价格金额
   */
  convertedAmount: number;

  /**
   * 询价原因
   */
  inquiryReason?: string;

  /**
   * 询价状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  inquiryStatus: number;

  /**
   * 转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

  /**
   * 采购询价明细列表（主子表关系） （子表：TaktPurchaseInquiryLine）
   */
  lines?: PurchaseInquiryLine[];

}


/**
 * PurchaseInquiryHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseInquiryHeaderQuery
 * @description 对应后端 TaktPurchaseInquiryHeaderQueryDto
 */
export interface PurchaseInquiryHeaderQuery extends TaktPagedQuery {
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
   * 采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）
   */
  purchaseInquiryCode?: string;

  /**
   * 询价日期（范围查询-开始）
   */
  inquiryDateStart?: string;

  /**
   * 询价日期（范围查询-结束）
   */
  inquiryDateEnd?: string;

  /**
   * 报价截止日期（范围查询-开始）
   */
  quoteDeadlineDateStart?: string;

  /**
   * 报价截止日期（范围查询-结束）
   */
  quoteDeadlineDateEnd?: string;

  /**
   * 询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  inquiryEmployeeId?: string;

  /**
   * 询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  inquiryEmployeeName?: string;

  /**
   * 询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode?: string;

  /**
   * 询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）
   */
  purchaseInquiryType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate?: number;

  /**
   * 税费
   */
  taxAmount?: number;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）
   */
  paymentMode?: string;

  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）
   */
  chainScheme?: number;

  /**
   * 询价总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 询价总金额
   */
  totalAmount?: number;

  /**
   * 已转价格数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转价格金额
   */
  convertedAmount?: number;

  /**
   * 询价原因
   */
  inquiryReason?: string;

  /**
   * 询价状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;
  inquiryStatus?: number;

  /**
   * 转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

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
 * 创建PurchaseInquiryHeader DTO
 * 对应前端 PurchaseInquiryHeaderCreate
 * @description 对应后端 TaktPurchaseInquiryHeaderCreateDto
 */
export interface PurchaseInquiryHeaderCreate {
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
   * 采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）
   */
  purchaseInquiryCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 询价日期
   */
  inquiryDate: string;

  /**
   * 报价截止日期
   */
  quoteDeadlineDate?: string;

  /**
   * 询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  inquiryEmployeeId?: string;

  /**
   * 询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  inquiryEmployeeName?: string;

  /**
   * 询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode: string;

  /**
   * 询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1: string;

  /**
   * 采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）
   */
  purchaseInquiryType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate: number;

  /**
   * 税费
   */
  taxAmount: number;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）
   */
  paymentMode: string;

  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）
   */
  chainScheme: number;

  /**
   * 询价总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 询价总金额
   */
  totalAmount: number;

  /**
   * 已转价格数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转价格金额
   */
  convertedAmount: number;

  /**
   * 询价原因
   */
  inquiryReason?: string;

  /**
   * 询价状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  inquiryStatus: number;

  /**
   * 转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

  /**
   * 采购询价明细列表（主子表关系）（子表，级联保存）
   */
  lines?: PurchaseInquiryLineCreate[];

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
 * 更新PurchaseInquiryHeader DTO
 * 继承 TaktPurchaseInquiryHeaderCreateDto，添加 PurchaseInquiryHeaderId 字段
 * 对应前端 PurchaseInquiryHeaderUpdate
 * @description 对应后端 TaktPurchaseInquiryHeaderUpdateDto
 */
export interface PurchaseInquiryHeaderUpdate extends PurchaseInquiryHeaderCreate {
  /**
   * PurchaseInquiryHeaderID（标识要更新的实体）
   */
  purchaseInquiryHeaderId: string;

  /**
   * 采购询价明细列表（主子表关系）（子表，级联保存）
   */
  lines?: any;

}


/**
 * PurchaseInquiryHeader 状态更新 DTO
 * 对应前端 PurchaseInquiryHeaderStatus
 * @description 对应后端 TaktPurchaseInquiryHeaderStatusDto
 */
export interface PurchaseInquiryHeaderStatus {
  /**
   * PurchaseInquiryHeaderID
   */
  purchaseInquiryHeaderId: string;

  /**
   * 询价状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  inquiryStatus: number;

}


/**
 * PurchaseInquiryHeader 导入模板行 DTO
 * 对应前端 PurchaseInquiryHeaderTemplate
 * @description 对应后端 TaktPurchaseInquiryHeaderTemplateDto
 */
export interface PurchaseInquiryHeaderTemplate {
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
   * 采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）
   */
  purchaseInquiryCode?: string;

  /**
   * 询价日期
   */
  inquiryDate?: string;

  /**
   * 报价截止日期
   */
  quoteDeadlineDate?: string;

  /**
   * 询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  inquiryEmployeeId?: string;

  /**
   * 询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  inquiryEmployeeName?: string;

  /**
   * 询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode?: string;

  /**
   * 询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）
   */
  purchaseInquiryType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate?: number;

  /**
   * 税费
   */
  taxAmount?: number;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）
   */
  paymentMode?: string;

  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）
   */
  chainScheme?: number;

  /**
   * 询价总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 询价总金额
   */
  totalAmount?: number;

  /**
   * 已转价格数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转价格金额
   */
  convertedAmount?: number;

  /**
   * 询价原因
   */
  inquiryReason?: string;

  /**
   * 询价状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;
  inquiryStatus?: number;

  /**
   * 转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

  /**
   * 采购询价明细列表（主子表关系）（子表，级联保存）
   */
  lines?: PurchaseInquiryLineCreate[];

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
 * PurchaseInquiryHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseInquiryHeaderImport
 * @description 对应后端 TaktPurchaseInquiryHeaderImportDto
 */
export interface PurchaseInquiryHeaderImport {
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
   * 采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）
   */
  purchaseInquiryCode?: string;

  /**
   * 询价日期
   */
  inquiryDate?: string;

  /**
   * 报价截止日期
   */
  quoteDeadlineDate?: string;

  /**
   * 询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  inquiryEmployeeId?: string;

  /**
   * 询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  inquiryEmployeeName?: string;

  /**
   * 询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode?: string;

  /**
   * 询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）
   */
  purchaseInquiryType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate?: number;

  /**
   * 税费
   */
  taxAmount?: number;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）
   */
  paymentMode?: string;

  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）
   */
  chainScheme?: number;

  /**
   * 询价总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 询价总金额
   */
  totalAmount?: number;

  /**
   * 已转价格数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转价格金额
   */
  convertedAmount?: number;

  /**
   * 询价原因
   */
  inquiryReason?: string;

  /**
   * 询价状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;
  inquiryStatus?: number;

  /**
   * 转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

  /**
   * 采购询价明细列表（主子表关系）（子表，级联保存）
   */
  lines?: PurchaseInquiryLineCreate[];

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
 * PurchaseInquiryHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseInquiryHeaderExport
 * @description 对应后端 TaktPurchaseInquiryHeaderExportDto
 */
export interface PurchaseInquiryHeaderExport {
  /**
   * PurchaseInquiryHeaderID
   */
  purchaseInquiryHeaderId: string;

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
   * 采购询价编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购询价编码规则生成并展示，非手输；单据类型菜单：采购询价）
   */
  purchaseInquiryCode: string;

  /**
   * 询价日期
   */
  inquiryDate: string;

  /**
   * 报价截止日期
   */
  quoteDeadlineDate?: string;

  /**
   * 询价人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  inquiryEmployeeId?: string;

  /**
   * 询价人名称（冗余：按 InquiryEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  inquiryEmployeeName?: string;

  /**
   * 询价供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode: string;

  /**
   * 询价供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1: string;

  /**
   * 采购询价类型（字典 logistics_order_type；字典组 DictGroup=P；与采购订单/申请共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；询价默认 A-AN）
   */
  purchaseInquiryType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；字典组 DictGroup=M；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate: number;

  /**
   * 税费
   */
  taxAmount: number;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外）
   */
  paymentMode: string;

  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一含报销，2=方案二仅 PO）
   */
  chainScheme: number;

  /**
   * 询价总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 询价总金额
   */
  totalAmount: number;

  /**
   * 已转价格数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转价格金额
   */
  convertedAmount: number;

  /**
   * 询价原因
   */
  inquiryReason?: string;

  /**
   * 询价状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  inquiryStatus: number;

  /**
   * 转价格状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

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

