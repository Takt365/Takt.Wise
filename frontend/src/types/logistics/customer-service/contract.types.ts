// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/customer-service
// 文件名称：contract.types.ts
// 创建时间：2026-08-11
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/customer-service 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 服务合同实体
 * 对应前端 TaktCustomerServiceContractHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 CustomerServiceContractHeader
 * @description 对应后端 TaktCustomerServiceContractHeaderDto
 */
export interface CustomerServiceContractHeader extends CompanyDtoBase {
  /**
   * CustomerServiceContractID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  customerServiceContractHeaderId: string;

  /**
   * 工厂代码
   */
  plantCode: string;

  /**
   * 服务合同编码（组合唯一索引）
   */
  serviceContractCode: string;

  /**
   * 合同名称
   */
  contractName: string;

  /**
   * 客户端编码（选项 TaktClients/options；DictValue=ClientCode）
   */
  clientCode: string;

  /**
   * 客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）
   */
  clientName1: string;

  /**
   * 合同类型（0=维保，1=单次，2=框架，3=SLA，4=其他）
   */
  contractType: number;

  /**
   * 合同状态（0=草稿，1=生效，2=暂停，3=到期，4=终止）
   */
  contractStatus: number;

  /**
   * 签订日期
   */
  signDate?: string;

  /**
   * 生效日期
   */
  effectiveDate: string;

  /**
   * 到期日期
   */
  expiryDate?: string;

  /**
   * 合同金额
   */
  contractAmount: number;

  /**
   * 结算币种代码
   */
  currencyCode: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictGroup=CS；PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）
   */
  paymentTerms: string;

  /**
   * 服务范围描述
   */
  serviceScope?: string;

  /**
   * SLA 响应时限（小时）
   */
  slaResponseHours: number;

  /**
   * SLA 解决时限（小时）
   */
  slaResolveHours: number;

  /**
   * 客户经理（人员代码）
   */
  accountManager?: string;

  /**
   * 排序号（越小越靠前）
   */
  sortOrder: number;

}


/**
 * CustomerServiceContractHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 CustomerServiceContractHeaderQuery
 * @description 对应后端 TaktCustomerServiceContractHeaderQueryDto
 */
export interface CustomerServiceContractHeaderQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司代码
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码
   */
  plantCode?: string;

  /**
   * 服务合同编码（组合唯一索引）
   */
  serviceContractCode?: string;

  /**
   * 合同名称
   */
  contractName?: string;

  /**
   * 客户端编码（选项 TaktClients/options；DictValue=ClientCode）
   */
  clientCode?: string;

  /**
   * 客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）
   */
  clientName1?: string;

  /**
   * 合同类型（0=维保，1=单次，2=框架，3=SLA，4=其他）
   */
  contractType?: number;

  /**
   * 合同状态（0=草稿，1=生效，2=暂停，3=到期，4=终止）
   */
  contractStatus?: number;

  /**
   * 签订日期（范围查询-开始）
   */
  signDateStart?: string;

  /**
   * 签订日期（范围查询-结束）
   */
  signDateEnd?: string;

  /**
   * 生效日期（范围查询-开始）
   */
  effectiveDateStart?: string;

  /**
   * 生效日期（范围查询-结束）
   */
  effectiveDateEnd?: string;

  /**
   * 到期日期（范围查询-开始）
   */
  expiryDateStart?: string;

  /**
   * 到期日期（范围查询-结束）
   */
  expiryDateEnd?: string;

  /**
   * 合同金额
   */
  contractAmount?: number;

  /**
   * 结算币种代码
   */
  currencyCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictGroup=CS；PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）
   */
  paymentTerms?: string;

  /**
   * 服务范围描述
   */
  serviceScope?: string;

  /**
   * SLA 响应时限（小时）
   */
  slaResponseHours?: number;

  /**
   * SLA 解决时限（小时）
   */
  slaResolveHours?: number;

  /**
   * 客户经理（人员代码）
   */
  accountManager?: string;

  /**
   * 排序号（越小越靠前）
   */
  sortOrder?: number;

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
 * 创建CustomerServiceContractHeader DTO
 * 对应前端 CustomerServiceContractHeaderCreate
 * @description 对应后端 TaktCustomerServiceContractHeaderCreateDto
 */
export interface CustomerServiceContractHeaderCreate {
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
   * 工厂代码
   */
  plantCode: string;

  /**
   * 服务合同编码（组合唯一索引）
   */
  serviceContractCode: string;

  /**
   * 合同名称
   */
  contractName: string;

  /**
   * 客户端编码（选项 TaktClients/options；DictValue=ClientCode）
   */
  clientCode: string;

  /**
   * 客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）
   */
  clientName1: string;

  /**
   * 合同类型（0=维保，1=单次，2=框架，3=SLA，4=其他）
   */
  contractType: number;

  /**
   * 合同状态（0=草稿，1=生效，2=暂停，3=到期，4=终止）
   */
  contractStatus: number;

  /**
   * 签订日期
   */
  signDate?: string;

  /**
   * 生效日期
   */
  effectiveDate: string;

  /**
   * 到期日期
   */
  expiryDate?: string;

  /**
   * 合同金额
   */
  contractAmount: number;

  /**
   * 结算币种代码
   */
  currencyCode: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictGroup=CS；PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）
   */
  paymentTerms: string;

  /**
   * 服务范围描述
   */
  serviceScope?: string;

  /**
   * SLA 响应时限（小时）
   */
  slaResponseHours: number;

  /**
   * SLA 解决时限（小时）
   */
  slaResolveHours: number;

  /**
   * 客户经理（人员代码）
   */
  accountManager?: string;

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
 * 更新CustomerServiceContractHeader DTO
 * 继承 TaktCustomerServiceContractHeaderCreateDto，添加 CustomerServiceContractHeaderId 字段
 * 对应前端 CustomerServiceContractHeaderUpdate
 * @description 对应后端 TaktCustomerServiceContractHeaderUpdateDto
 */
export interface CustomerServiceContractHeaderUpdate extends CustomerServiceContractHeaderCreate {
  /**
   * CustomerServiceContractID（标识要更新的实体）
   */
  customerServiceContractHeaderId: string;

}


/**
 * CustomerServiceContractHeader 状态更新 DTO
 * 对应前端 CustomerServiceContractStatus
 * @description 对应后端 TaktCustomerServiceContractStatusDto
 */
export interface CustomerServiceContractStatus {
  /**
   * CustomerServiceContractID
   */
  customerServiceContractHeaderId: string;

  /**
   * 合同状态（0=草稿，1=生效，2=暂停，3=到期，4=终止）
   */
  contractStatus: number;

}


/**
 * CustomerServiceContractHeader 排序更新 DTO
 * 对应前端 CustomerServiceContractSort
 * @description 对应后端 TaktCustomerServiceContractSortDto
 */
export interface CustomerServiceContractSort {
  /**
   * CustomerServiceContractID
   */
  customerServiceContractHeaderId: string;

  /**
   * 排序号（越小越靠前）
   */
  sortOrder: number;

}


/**
 * CustomerServiceContractHeader 导入模板行 DTO
 * 对应前端 CustomerServiceContractTemplate
 * @description 对应后端 TaktCustomerServiceContractHeaderTemplateDto
 */
export interface CustomerServiceContractTemplate {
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
   * 工厂代码
   */
  plantCode?: string;

  /**
   * 服务合同编码（组合唯一索引）
   */
  serviceContractCode?: string;

  /**
   * 合同名称
   */
  contractName?: string;

  /**
   * 客户端编码（选项 TaktClients/options；DictValue=ClientCode）
   */
  clientCode?: string;

  /**
   * 客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）
   */
  clientName1?: string;

  /**
   * 合同类型（0=维保，1=单次，2=框架，3=SLA，4=其他）
   */
  contractType?: number;

  /**
   * 合同状态（0=草稿，1=生效，2=暂停，3=到期，4=终止）
   */
  contractStatus?: number;

  /**
   * 签订日期
   */
  signDate?: string;

  /**
   * 生效日期
   */
  effectiveDate?: string;

  /**
   * 到期日期
   */
  expiryDate?: string;

  /**
   * 合同金额
   */
  contractAmount?: number;

  /**
   * 结算币种代码
   */
  currencyCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictGroup=CS；PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）
   */
  paymentTerms?: string;

  /**
   * 服务范围描述
   */
  serviceScope?: string;

  /**
   * SLA 响应时限（小时）
   */
  slaResponseHours?: number;

  /**
   * SLA 解决时限（小时）
   */
  slaResolveHours?: number;

  /**
   * 客户经理（人员代码）
   */
  accountManager?: string;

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
 * CustomerServiceContractHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 CustomerServiceContractImport
 * @description 对应后端 TaktCustomerServiceContractHeaderImportDto
 */
export interface CustomerServiceContractImport {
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
   * 工厂代码
   */
  plantCode?: string;

  /**
   * 服务合同编码（组合唯一索引）
   */
  serviceContractCode?: string;

  /**
   * 合同名称
   */
  contractName?: string;

  /**
   * 客户端编码（选项 TaktClients/options；DictValue=ClientCode）
   */
  clientCode?: string;

  /**
   * 客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）
   */
  clientName1?: string;

  /**
   * 合同类型（0=维保，1=单次，2=框架，3=SLA，4=其他）
   */
  contractType?: number;

  /**
   * 合同状态（0=草稿，1=生效，2=暂停，3=到期，4=终止）
   */
  contractStatus?: number;

  /**
   * 签订日期
   */
  signDate?: string;

  /**
   * 生效日期
   */
  effectiveDate?: string;

  /**
   * 到期日期
   */
  expiryDate?: string;

  /**
   * 合同金额
   */
  contractAmount?: number;

  /**
   * 结算币种代码
   */
  currencyCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictGroup=CS；PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）
   */
  paymentTerms?: string;

  /**
   * 服务范围描述
   */
  serviceScope?: string;

  /**
   * SLA 响应时限（小时）
   */
  slaResponseHours?: number;

  /**
   * SLA 解决时限（小时）
   */
  slaResolveHours?: number;

  /**
   * 客户经理（人员代码）
   */
  accountManager?: string;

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
 * CustomerServiceContractHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 CustomerServiceContractExport
 * @description 对应后端 TaktCustomerServiceContractHeaderExportDto
 */
export interface CustomerServiceContractExport {
  /**
   * CustomerServiceContractID
   */
  customerServiceContractHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码
   */
  plantCode: string;

  /**
   * 服务合同编码（组合唯一索引）
   */
  serviceContractCode: string;

  /**
   * 合同名称
   */
  contractName: string;

  /**
   * 客户端编码（选项 TaktClients/options；DictValue=ClientCode）
   */
  clientCode: string;

  /**
   * 客户端名称1（冗余：按 ClientCode 取 TaktClient.ClientName1 联动）
   */
  clientName1: string;

  /**
   * 合同类型（0=维保，1=单次，2=框架，3=SLA，4=其他）
   */
  contractType: number;

  /**
   * 合同状态（0=草稿，1=生效，2=暂停，3=到期，4=终止）
   */
  contractStatus: number;

  /**
   * 签订日期
   */
  signDate?: string;

  /**
   * 生效日期
   */
  effectiveDate: string;

  /**
   * 到期日期
   */
  expiryDate?: string;

  /**
   * 合同金额
   */
  contractAmount: number;

  /**
   * 结算币种代码
   */
  currencyCode: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictGroup=CS；PREPAY/POSTPAY/NET30/NET60/NET90/NET120/NET180/OTHER）
   */
  paymentTerms: string;

  /**
   * 服务范围描述
   */
  serviceScope?: string;

  /**
   * SLA 响应时限（小时）
   */
  slaResponseHours: number;

  /**
   * SLA 解决时限（小时）
   */
  slaResolveHours: number;

  /**
   * 客户经理（人员代码）
   */
  accountManager?: string;

  /**
   * 排序号（越小越靠前）
   */
  sortOrder: number;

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

