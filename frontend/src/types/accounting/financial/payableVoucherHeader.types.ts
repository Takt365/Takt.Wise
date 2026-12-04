// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/financial
// 文件名称：payableVoucherHeader.types.ts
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
import type { PayableVoucherLineUpdate } from '@/types/accounting/financial/payableVoucherLine.types';

/**
 * 应付凭证主表（含分录明细）
 * 对应前端 TaktPayableVoucherHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PayableVoucherHeader
 * @description 对应后端 TaktPayableVoucherHeaderDto
 */
export interface PayableVoucherHeader extends CompanyDtoBase {
  /**
   * PayableVoucherHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  payableVoucherHeaderId: string;

  /**
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）
   */
  payableVoucherCode: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 参照（外部单号/冲销源等；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  payableVoucherType: string;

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
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode: string;

  /**
   * 凭证金额
   */
  voucherAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 税额
   */
  taxAmount: number;

  /**
   * 文本
   */
  headerText?: string;

  /**
   * 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
   */
  accountTitleCode?: string;

  /**
   * 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName?: string;

  /**
   * 总帐金额（计入总账的金额）
   */
  generalLedgerAmount: number;

  /**
   * 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  generalLedgerCurrencyCode: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 凭证已存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived: number;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting: number;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 应付凭证分录明细列表（主子表关系） （子表：TaktPayableVoucherLine）
   */
  payableVoucherLines?: PayableVoucherLine[];

}

/**
 * PayableVoucherHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PayableVoucherHeaderQuery
 * @description 对应后端 TaktPayableVoucherHeaderQueryDto
 */
export interface PayableVoucherHeaderQuery extends TaktPagedQuery {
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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）
   */
  payableVoucherCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 参照（外部单号/冲销源等；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  payableVoucherType?: string;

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
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode?: string;

  /**
   * 凭证金额
   */
  voucherAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 文本
   */
  headerText?: string;

  /**
   * 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
   */
  accountTitleCode?: string;

  /**
   * 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName?: string;

  /**
   * 总帐金额（计入总账的金额）
   */
  generalLedgerAmount?: number;

  /**
   * 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  generalLedgerCurrencyCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 凭证已存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived?: number;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting?: number;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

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
 * 创建PayableVoucherHeader DTO
 * 对应前端 PayableVoucherHeaderCreate
 * @description 对应后端 TaktPayableVoucherHeaderCreateDto
 */
export interface PayableVoucherHeaderCreate {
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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）
   */
  payableVoucherCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 参照（外部单号/冲销源等；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  payableVoucherType: string;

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
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode: string;

  /**
   * 凭证金额
   */
  voucherAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 税额
   */
  taxAmount: number;

  /**
   * 文本
   */
  headerText?: string;

  /**
   * 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
   */
  accountTitleCode?: string;

  /**
   * 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName?: string;

  /**
   * 总帐金额（计入总账的金额）
   */
  generalLedgerAmount: number;

  /**
   * 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  generalLedgerCurrencyCode: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 凭证已存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived: number;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting: number;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 应付凭证分录明细列表（主子表关系）（子表，级联保存）
   */
  payableVoucherLines?: PayableVoucherLineCreate[];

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
 * 更新PayableVoucherHeader DTO
 * 继承 TaktPayableVoucherHeaderCreateDto，添加 PayableVoucherHeaderId 字段
 * 对应前端 PayableVoucherHeaderUpdate
 * @description 对应后端 TaktPayableVoucherHeaderUpdateDto
 */
export interface PayableVoucherHeaderUpdate extends PayableVoucherHeaderCreate {
  /**
   * PayableVoucherHeaderID（标识要更新的实体）
   */
  payableVoucherHeaderId: string;

  /**
   * 应付凭证分录明细列表（主子表关系）（子表，级联保存）
   */
  payableVoucherLines?: PayableVoucherLineUpdate[];

}

/**
 * PayableVoucherHeader 导入模板行 DTO
 * 对应前端 PayableVoucherHeaderTemplate
 * @description 对应后端 TaktPayableVoucherHeaderTemplateDto
 */
export interface PayableVoucherHeaderTemplate {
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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）
   */
  payableVoucherCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 参照（外部单号/冲销源等；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  payableVoucherType?: string;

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
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode?: string;

  /**
   * 凭证金额
   */
  voucherAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 文本
   */
  headerText?: string;

  /**
   * 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
   */
  accountTitleCode?: string;

  /**
   * 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName?: string;

  /**
   * 总帐金额（计入总账的金额）
   */
  generalLedgerAmount?: number;

  /**
   * 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  generalLedgerCurrencyCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 凭证已存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived?: number;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting?: number;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 应付凭证分录明细列表（主子表关系）（子表，级联保存）
   */
  payableVoucherLines?: PayableVoucherLineCreate[];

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
 * PayableVoucherHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PayableVoucherHeaderImport
 * @description 对应后端 TaktPayableVoucherHeaderImportDto
 */
export interface PayableVoucherHeaderImport {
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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）
   */
  payableVoucherCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 参照（外部单号/冲销源等；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  payableVoucherType?: string;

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
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode?: string;

  /**
   * 凭证金额
   */
  voucherAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 文本
   */
  headerText?: string;

  /**
   * 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
   */
  accountTitleCode?: string;

  /**
   * 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName?: string;

  /**
   * 总帐金额（计入总账的金额）
   */
  generalLedgerAmount?: number;

  /**
   * 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  generalLedgerCurrencyCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 凭证已存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived?: number;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting?: number;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 应付凭证分录明细列表（主子表关系）（子表，级联保存）
   */
  payableVoucherLines?: PayableVoucherLineCreate[];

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
 * PayableVoucherHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PayableVoucherHeaderExport
 * @description 对应后端 TaktPayableVoucherHeaderExportDto
 */
export interface PayableVoucherHeaderExport {
  /**
   * PayableVoucherHeaderID
   */
  payableVoucherHeaderId: string;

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
   * 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应付凭证编码规则生成并展示，非手输；单据类型菜单：应付凭证）
   */
  payableVoucherCode: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 参照（外部单号/冲销源等；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  payableVoucherType: string;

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
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode: string;

  /**
   * 凭证金额
   */
  voucherAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 税额
   */
  taxAmount: number;

  /**
   * 文本
   */
  headerText?: string;

  /**
   * 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
   */
  accountTitleCode?: string;

  /**
   * 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName?: string;

  /**
   * 总帐金额（计入总账的金额）
   */
  generalLedgerAmount: number;

  /**
   * 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  generalLedgerCurrencyCode: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 凭证已存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived: number;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting: number;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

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

