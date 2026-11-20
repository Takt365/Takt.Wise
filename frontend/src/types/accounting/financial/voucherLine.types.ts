// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/financial
// 文件名称：voucherLine.types.ts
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

/**
 * 会计凭证分录明细（借贷标识与金额）
 * 对应前端 TaktAccountingVoucherLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 AccountingVoucherLine
 * @description 对应后端 TaktAccountingVoucherLineDto
 */
export interface AccountingVoucherLine extends CompanyDtoBase {
  /**
   * AccountingVoucherLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  accountingVoucherLineId: string;

  /**
   * 会计凭证主表 ID（主子表关系）
   */
  accountingVoucherHeaderId: string;

  /**
   * 会计凭证主表 名称（填充字段）
   */
  accountingVoucherHeaderName?: string;

  /**
   * 凭证编号（与会计凭证主表凭证编码一致；Length=40）
   */
  accountingVoucherCode: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清算分录日期（清帐凭证上的分录日期；未清帐为空）
   */
  clearingEntryDate?: string;

  /**
   * 清帐凭证（完成清帐的会计凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator: string;

  /**
   * 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
   */
  accountType: string;

  /**
   * 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
   */
  accountTitleCode: string;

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
   * 凭证金额（按凭证抬头币种计）
   */
  voucherAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 本币金额（公司本位币）
   */
  amount: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode: string;

  /**
   * 是否BS（字典 sys_yes_no；0=否 1=是）
   */
  isBs: number;

  /**
   * 是否PL（字典 sys_yes_no；0=否 1=是）
   */
  isPl: number;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode?: string;

  /**
   * 数量
   */
  quantity: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  baseUnit?: string;

  /**
   * 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
   */
  customerCode?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 发票参考号（Length=40）
   */
  invoiceReferenceCode?: string;

  /**
   * 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 净额
   */
  netAmount: number;

  /**
   * 税金
   */
  taxAmount: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
   */
  costElementCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 会计凭证主表 （主表：TaktAccountingVoucherHeader）
   */
  accountingVoucherHeader?: AccountingVoucherHeader;

}


/**
 * AccountingVoucherLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 AccountingVoucherLineQuery
 * @description 对应后端 TaktAccountingVoucherLineQueryDto
 */
export interface AccountingVoucherLineQuery extends TaktPagedQuery {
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
   * 会计凭证主表 ID（主子表关系）
   */
  accountingVoucherHeaderId?: string;

  /**
   * 凭证编号（与会计凭证主表凭证编码一致；Length=40）
   */
  accountingVoucherCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 清帐日期（未清帐为空）（范围查询-开始）
   */
  clearingDateStart?: string;

  /**
   * 清帐日期（未清帐为空）（范围查询-结束）
   */
  clearingDateEnd?: string;

  /**
   * 清算分录日期（清帐凭证上的分录日期；未清帐为空）（范围查询-开始）
   */
  clearingEntryDateStart?: string;

  /**
   * 清算分录日期（清帐凭证上的分录日期；未清帐为空）（范围查询-结束）
   */
  clearingEntryDateEnd?: string;

  /**
   * 清帐凭证（完成清帐的会计凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
   */
  accountType?: string;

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
   * 凭证金额（按凭证抬头币种计）
   */
  voucherAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode?: string;

  /**
   * 是否BS（字典 sys_yes_no；0=否 1=是）
   */
  isBs?: number;

  /**
   * 是否PL（字典 sys_yes_no；0=否 1=是）
   */
  isPl?: number;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode?: string;

  /**
   * 数量
   */
  quantity?: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  baseUnit?: string;

  /**
   * 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
   */
  customerCode?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 发票参考号（Length=40）
   */
  invoiceReferenceCode?: string;

  /**
   * 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 净额
   */
  netAmount?: number;

  /**
   * 税金
   */
  taxAmount?: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
   */
  costElementCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * 创建AccountingVoucherLine DTO
 * 对应前端 AccountingVoucherLineCreate
 * @description 对应后端 TaktAccountingVoucherLineCreateDto
 */
export interface AccountingVoucherLineCreate {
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
   * 会计凭证主表 ID（主子表关系）
   */
  accountingVoucherHeaderId: string;

  /**
   * 凭证编号（与会计凭证主表凭证编码一致；Length=40）
   */
  accountingVoucherCode: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清算分录日期（清帐凭证上的分录日期；未清帐为空）
   */
  clearingEntryDate?: string;

  /**
   * 清帐凭证（完成清帐的会计凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator: string;

  /**
   * 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
   */
  accountType: string;

  /**
   * 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
   */
  accountTitleCode: string;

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
   * 凭证金额（按凭证抬头币种计）
   */
  voucherAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 本币金额（公司本位币）
   */
  amount: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode: string;

  /**
   * 是否BS（字典 sys_yes_no；0=否 1=是）
   */
  isBs: number;

  /**
   * 是否PL（字典 sys_yes_no；0=否 1=是）
   */
  isPl: number;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode?: string;

  /**
   * 数量
   */
  quantity: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  baseUnit?: string;

  /**
   * 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
   */
  customerCode?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 发票参考号（Length=40）
   */
  invoiceReferenceCode?: string;

  /**
   * 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 净额
   */
  netAmount: number;

  /**
   * 税金
   */
  taxAmount: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
   */
  costElementCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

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
 * 更新AccountingVoucherLine DTO
 * 继承 TaktAccountingVoucherLineCreateDto，添加 AccountingVoucherLineId 字段
 * 对应前端 AccountingVoucherLineUpdate
 * @description 对应后端 TaktAccountingVoucherLineUpdateDto
 */
export interface AccountingVoucherLineUpdate extends AccountingVoucherLineCreate {
  /**
   * AccountingVoucherLineID（标识要更新的实体）
   */
  accountingVoucherLineId: string;

}


/**
 * AccountingVoucherLine 作废/撤销作废 DTO
 * 对应前端 AccountingVoucherLineObsolete
 * @description 对应后端 TaktAccountingVoucherLineObsoleteDto
 */
export interface AccountingVoucherLineObsolete {
  /**
   * AccountingVoucherLineID
   */
  accountingVoucherLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * AccountingVoucherLine 导入模板行 DTO
 * 对应前端 AccountingVoucherLineTemplate
 * @description 对应后端 TaktAccountingVoucherLineTemplateDto
 */
export interface AccountingVoucherLineTemplate {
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
   * 会计凭证主表 ID（主子表关系）
   */
  accountingVoucherHeaderId?: string;

  /**
   * 凭证编号（与会计凭证主表凭证编码一致；Length=40）
   */
  accountingVoucherCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清算分录日期（清帐凭证上的分录日期；未清帐为空）
   */
  clearingEntryDate?: string;

  /**
   * 清帐凭证（完成清帐的会计凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
   */
  accountType?: string;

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
   * 凭证金额（按凭证抬头币种计）
   */
  voucherAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode?: string;

  /**
   * 是否BS（字典 sys_yes_no；0=否 1=是）
   */
  isBs?: number;

  /**
   * 是否PL（字典 sys_yes_no；0=否 1=是）
   */
  isPl?: number;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode?: string;

  /**
   * 数量
   */
  quantity?: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  baseUnit?: string;

  /**
   * 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
   */
  customerCode?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 发票参考号（Length=40）
   */
  invoiceReferenceCode?: string;

  /**
   * 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 净额
   */
  netAmount?: number;

  /**
   * 税金
   */
  taxAmount?: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
   */
  costElementCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * AccountingVoucherLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 AccountingVoucherLineImport
 * @description 对应后端 TaktAccountingVoucherLineImportDto
 */
export interface AccountingVoucherLineImport {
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
   * 会计凭证主表 ID（主子表关系）
   */
  accountingVoucherHeaderId?: string;

  /**
   * 凭证编号（与会计凭证主表凭证编码一致；Length=40）
   */
  accountingVoucherCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清算分录日期（清帐凭证上的分录日期；未清帐为空）
   */
  clearingEntryDate?: string;

  /**
   * 清帐凭证（完成清帐的会计凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
   */
  accountType?: string;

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
   * 凭证金额（按凭证抬头币种计）
   */
  voucherAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 本币金额（公司本位币）
   */
  amount?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode?: string;

  /**
   * 是否BS（字典 sys_yes_no；0=否 1=是）
   */
  isBs?: number;

  /**
   * 是否PL（字典 sys_yes_no；0=否 1=是）
   */
  isPl?: number;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode?: string;

  /**
   * 数量
   */
  quantity?: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  baseUnit?: string;

  /**
   * 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
   */
  customerCode?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 发票参考号（Length=40）
   */
  invoiceReferenceCode?: string;

  /**
   * 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 净额
   */
  netAmount?: number;

  /**
   * 税金
   */
  taxAmount?: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
   */
  costElementCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * AccountingVoucherLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 AccountingVoucherLineExport
 * @description 对应后端 TaktAccountingVoucherLineExportDto
 */
export interface AccountingVoucherLineExport {
  /**
   * AccountingVoucherLineID
   */
  accountingVoucherLineId: string;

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
   * 会计凭证主表 ID（主子表关系）
   */
  accountingVoucherHeaderId: string;

  /**
   * 凭证编号（与会计凭证主表凭证编码一致；Length=40）
   */
  accountingVoucherCode: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清算分录日期（清帐凭证上的分录日期；未清帐为空）
   */
  clearingEntryDate?: string;

  /**
   * 清帐凭证（完成清帐的会计凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator: string;

  /**
   * 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
   */
  accountType: string;

  /**
   * 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
   */
  accountTitleCode: string;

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
   * 凭证金额（按凭证抬头币种计）
   */
  voucherAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 本币金额（公司本位币）
   */
  amount: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  baseCurrencyCode: string;

  /**
   * 是否BS（字典 sys_yes_no；0=否 1=是）
   */
  isBs: number;

  /**
   * 是否PL（字典 sys_yes_no；0=否 1=是）
   */
  isPl: number;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode?: string;

  /**
   * 数量
   */
  quantity: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  baseUnit?: string;

  /**
   * 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
   */
  customerCode?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
   */
  paymentTerms?: string;

  /**
   * 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
   */
  paymentMethod?: string;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 发票参考号（Length=40）
   */
  invoiceReferenceCode?: string;

  /**
   * 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

  /**
   * 净额
   */
  netAmount: number;

  /**
   * 税金
   */
  taxAmount: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
   */
  costElementCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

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

