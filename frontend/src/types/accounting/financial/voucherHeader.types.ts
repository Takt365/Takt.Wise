// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/financial
// 文件名称：voucherHeader.types.ts
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：accounting/financial 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { AccountingVoucherLineUpdate } from '@/types/accounting/financial/voucherLine.types';

/**
 * 会计凭证主表（含分录明细）
 * 对应前端 TaktAccountingVoucherHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 AccountingVoucherHeader
 * @description 对应后端 TaktAccountingVoucherHeaderDto
 */
export interface AccountingVoucherHeader extends CompanyDtoBase {
  /**
   * AccountingVoucherHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  accountingVoucherHeaderId: string;

  /**
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
   */
  accountingVoucherCode: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  accountingVoucherType: string;

  /**
   * 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
   */
  controllingAreaCode?: string;

  /**
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate: string;

  /**
   * 过帐日期
   */
  postingDate: string;

  /**
   * 凭证金额
   */
  voucherAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 汇率（对本位币；本币凭证为 1）
   */
  exchangeRate: number;

  /**
   * 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
   */
  exchangeRateType: string;

  /**
   * 参照（Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本
   */
  headerText?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode: string;

  /**
   * 计算税额（字典 sys_yes_no；0=否 1=是）
   */
  isCalculateTax: number;

  /**
   * 税细目更改（字典 sys_yes_no；0=否 1=是）
   */
  isTaxDetailChanged: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal: number;

  /**
   * 冲销原因（Length=2）
   */
  reversalReason?: string;

  /**
   * 冲销标识（Length=40）
   */
  reversalIndicator?: string;

  /**
   * 冲销关于（Length=40）
   */
  reversalAbout?: string;

  /**
   * 参考交易（Length=40）
   */
  referenceTransaction?: string;

  /**
   * 字段参考关键（Length=40）
   */
  fieldReferenceKey?: string;

  /**
   * TCode（Length=40）
   */
  transactionCode?: string;

  /**
   * 过账人（Length=40）
   */
  postedBy?: string;

  /**
   * 会计凭证分录明细列表（主子表关系） （子表：TaktAccountingVoucherLine）
   */
  accountingVoucherLines?: AccountingVoucherLine[];

}

/**
 * AccountingVoucherHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 AccountingVoucherHeaderQuery
 * @description 对应后端 TaktAccountingVoucherHeaderQueryDto
 */
export interface AccountingVoucherHeaderQuery extends TaktPagedQuery {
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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
   */
  accountingVoucherCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  accountingVoucherType?: string;

  /**
   * 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
   */
  controllingAreaCode?: string;

  /**
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode?: string;

  /**
   * 凭证日期（业务制单日）（范围查询-开始）
   */
  documentDateStart?: string;

  /**
   * 凭证日期（业务制单日）（范围查询-结束）
   */
  documentDateEnd?: string;

  /**
   * 过帐日期（范围查询-开始）
   */
  postingDateStart?: string;

  /**
   * 过帐日期（范围查询-结束）
   */
  postingDateEnd?: string;

  /**
   * 凭证金额
   */
  voucherAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 汇率（对本位币；本币凭证为 1）
   */
  exchangeRate?: number;

  /**
   * 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
   */
  exchangeRateType?: string;

  /**
   * 参照（Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本
   */
  headerText?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode?: string;

  /**
   * 计算税额（字典 sys_yes_no；0=否 1=是）
   */
  isCalculateTax?: number;

  /**
   * 税细目更改（字典 sys_yes_no；0=否 1=是）
   */
  isTaxDetailChanged?: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal?: number;

  /**
   * 冲销原因（Length=2）
   */
  reversalReason?: string;

  /**
   * 冲销标识（Length=40）
   */
  reversalIndicator?: string;

  /**
   * 冲销关于（Length=40）
   */
  reversalAbout?: string;

  /**
   * 参考交易（Length=40）
   */
  referenceTransaction?: string;

  /**
   * 字段参考关键（Length=40）
   */
  fieldReferenceKey?: string;

  /**
   * TCode（Length=40）
   */
  transactionCode?: string;

  /**
   * 过账人（Length=40）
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
 * 创建AccountingVoucherHeader DTO
 * 对应前端 AccountingVoucherHeaderCreate
 * @description 对应后端 TaktAccountingVoucherHeaderCreateDto
 */
export interface AccountingVoucherHeaderCreate {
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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
   */
  accountingVoucherCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  accountingVoucherType: string;

  /**
   * 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
   */
  controllingAreaCode?: string;

  /**
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate: string;

  /**
   * 过帐日期
   */
  postingDate: string;

  /**
   * 凭证金额
   */
  voucherAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 汇率（对本位币；本币凭证为 1）
   */
  exchangeRate: number;

  /**
   * 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
   */
  exchangeRateType: string;

  /**
   * 参照（Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本
   */
  headerText?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode: string;

  /**
   * 计算税额（字典 sys_yes_no；0=否 1=是）
   */
  isCalculateTax: number;

  /**
   * 税细目更改（字典 sys_yes_no；0=否 1=是）
   */
  isTaxDetailChanged: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal: number;

  /**
   * 冲销原因（Length=2）
   */
  reversalReason?: string;

  /**
   * 冲销标识（Length=40）
   */
  reversalIndicator?: string;

  /**
   * 冲销关于（Length=40）
   */
  reversalAbout?: string;

  /**
   * 参考交易（Length=40）
   */
  referenceTransaction?: string;

  /**
   * 字段参考关键（Length=40）
   */
  fieldReferenceKey?: string;

  /**
   * TCode（Length=40）
   */
  transactionCode?: string;

  /**
   * 过账人（Length=40）
   */
  postedBy?: string;

  /**
   * 会计凭证分录明细列表（主子表关系）（子表，级联保存）
   */
  accountingVoucherLines?: AccountingVoucherLineCreate[];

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
 * 更新AccountingVoucherHeader DTO
 * 继承 TaktAccountingVoucherHeaderCreateDto，添加 AccountingVoucherHeaderId 字段
 * 对应前端 AccountingVoucherHeaderUpdate
 * @description 对应后端 TaktAccountingVoucherHeaderUpdateDto
 */
export interface AccountingVoucherHeaderUpdate extends AccountingVoucherHeaderCreate {
  /**
   * AccountingVoucherHeaderID（标识要更新的实体）
   */
  accountingVoucherHeaderId: string;

  /**
   * 会计凭证分录明细列表（主子表关系）（子表，级联保存）
   */
  accountingVoucherLines?: AccountingVoucherLineUpdate[];

}

/**
 * AccountingVoucherHeader 导入模板行 DTO
 * 对应前端 AccountingVoucherHeaderTemplate
 * @description 对应后端 TaktAccountingVoucherHeaderTemplateDto
 */
export interface AccountingVoucherHeaderTemplate {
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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
   */
  accountingVoucherCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  accountingVoucherType?: string;

  /**
   * 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
   */
  controllingAreaCode?: string;

  /**
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode?: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate?: string;

  /**
   * 过帐日期
   */
  postingDate?: string;

  /**
   * 凭证金额
   */
  voucherAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 汇率（对本位币；本币凭证为 1）
   */
  exchangeRate?: number;

  /**
   * 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
   */
  exchangeRateType?: string;

  /**
   * 参照（Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本
   */
  headerText?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode?: string;

  /**
   * 计算税额（字典 sys_yes_no；0=否 1=是）
   */
  isCalculateTax?: number;

  /**
   * 税细目更改（字典 sys_yes_no；0=否 1=是）
   */
  isTaxDetailChanged?: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal?: number;

  /**
   * 冲销原因（Length=2）
   */
  reversalReason?: string;

  /**
   * 冲销标识（Length=40）
   */
  reversalIndicator?: string;

  /**
   * 冲销关于（Length=40）
   */
  reversalAbout?: string;

  /**
   * 参考交易（Length=40）
   */
  referenceTransaction?: string;

  /**
   * 字段参考关键（Length=40）
   */
  fieldReferenceKey?: string;

  /**
   * TCode（Length=40）
   */
  transactionCode?: string;

  /**
   * 过账人（Length=40）
   */
  postedBy?: string;

  /**
   * 会计凭证分录明细列表（主子表关系）（子表，级联保存）
   */
  accountingVoucherLines?: AccountingVoucherLineCreate[];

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
 * AccountingVoucherHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 AccountingVoucherHeaderImport
 * @description 对应后端 TaktAccountingVoucherHeaderImportDto
 */
export interface AccountingVoucherHeaderImport {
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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
   */
  accountingVoucherCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  accountingVoucherType?: string;

  /**
   * 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
   */
  controllingAreaCode?: string;

  /**
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode?: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate?: string;

  /**
   * 过帐日期
   */
  postingDate?: string;

  /**
   * 凭证金额
   */
  voucherAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 汇率（对本位币；本币凭证为 1）
   */
  exchangeRate?: number;

  /**
   * 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
   */
  exchangeRateType?: string;

  /**
   * 参照（Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本
   */
  headerText?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode?: string;

  /**
   * 计算税额（字典 sys_yes_no；0=否 1=是）
   */
  isCalculateTax?: number;

  /**
   * 税细目更改（字典 sys_yes_no；0=否 1=是）
   */
  isTaxDetailChanged?: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal?: number;

  /**
   * 冲销原因（Length=2）
   */
  reversalReason?: string;

  /**
   * 冲销标识（Length=40）
   */
  reversalIndicator?: string;

  /**
   * 冲销关于（Length=40）
   */
  reversalAbout?: string;

  /**
   * 参考交易（Length=40）
   */
  referenceTransaction?: string;

  /**
   * 字段参考关键（Length=40）
   */
  fieldReferenceKey?: string;

  /**
   * TCode（Length=40）
   */
  transactionCode?: string;

  /**
   * 过账人（Length=40）
   */
  postedBy?: string;

  /**
   * 会计凭证分录明细列表（主子表关系）（子表，级联保存）
   */
  accountingVoucherLines?: AccountingVoucherLineCreate[];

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
 * AccountingVoucherHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 AccountingVoucherHeaderExport
 * @description 对应后端 TaktAccountingVoucherHeaderExportDto
 */
export interface AccountingVoucherHeaderExport {
  /**
   * AccountingVoucherHeaderID
   */
  accountingVoucherHeaderId: string;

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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
   */
  accountingVoucherCode: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  accountingVoucherType: string;

  /**
   * 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
   */
  controllingAreaCode?: string;

  /**
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate: string;

  /**
   * 过帐日期
   */
  postingDate: string;

  /**
   * 凭证金额
   */
  voucherAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 汇率（对本位币；本币凭证为 1）
   */
  exchangeRate: number;

  /**
   * 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
   */
  exchangeRateType: string;

  /**
   * 参照（Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本
   */
  headerText?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode: string;

  /**
   * 计算税额（字典 sys_yes_no；0=否 1=是）
   */
  isCalculateTax: number;

  /**
   * 税细目更改（字典 sys_yes_no；0=否 1=是）
   */
  isTaxDetailChanged: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal: number;

  /**
   * 冲销原因（Length=2）
   */
  reversalReason?: string;

  /**
   * 冲销标识（Length=40）
   */
  reversalIndicator?: string;

  /**
   * 冲销关于（Length=40）
   */
  reversalAbout?: string;

  /**
   * 参考交易（Length=40）
   */
  referenceTransaction?: string;

  /**
   * 字段参考关键（Length=40）
   */
  fieldReferenceKey?: string;

  /**
   * TCode（Length=40）
   */
  transactionCode?: string;

  /**
   * 过账人（Length=40）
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

