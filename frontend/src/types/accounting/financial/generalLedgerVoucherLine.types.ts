// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/financial
// 文件名称：generalLedgerVoucherLine.types.ts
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
 * 总账凭证分录明细（借贷标识与金额）
 * 对应前端 TaktGeneralLedgerVoucherLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 GeneralLedgerVoucherLine
 * @description 对应后端 TaktGeneralLedgerVoucherLineDto
 */
export interface GeneralLedgerVoucherLine extends CompanyDtoBase {
  /**
   * GeneralLedgerVoucherLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  generalLedgerVoucherLineId: string;

  /**
   * 总账凭证主表 ID（主子表关系）
   */
  generalLedgerVoucherHeaderId: string;

  /**
   * 总账凭证主表 名称（填充字段）
   */
  generalLedgerVoucherHeaderName?: string;

  /**
   * 凭证编号（与总账凭证主表凭证编码一致；Length=40）
   */
  generalLedgerVoucherCode: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber: number;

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
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清帐凭证（完成清帐的凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 参照（外部单号；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  generalLedgerVoucherType: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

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
  foreignAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 税额
   */
  taxAmount: number;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 未清项目（字典 sys_yes_no；0=否 1=是）
   */
  isOpenItem: number;

  /**
   * 冲销清帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversalClearing: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal: number;

  /**
   * 凭证存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 总账凭证主表 （主表：TaktGeneralLedgerVoucherHeader）
   */
  generalLedgerVoucherHeader?: GeneralLedgerVoucherHeader;

}


/**
 * GeneralLedgerVoucherLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 GeneralLedgerVoucherLineQuery
 * @description 对应后端 TaktGeneralLedgerVoucherLineQueryDto
 */
export interface GeneralLedgerVoucherLineQuery extends TaktPagedQuery {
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
   * 总账凭证主表 ID（主子表关系）
   */
  generalLedgerVoucherHeaderId?: string;

  /**
   * 凭证编号（与总账凭证主表凭证编码一致；Length=40）
   */
  generalLedgerVoucherCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber?: number;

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
   * 清帐日期（未清帐为空）（范围查询-开始）
   */
  clearingDateStart?: string;

  /**
   * 清帐日期（未清帐为空）（范围查询-结束）
   */
  clearingDateEnd?: string;

  /**
   * 清帐凭证（完成清帐的凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 参照（外部单号；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  generalLedgerVoucherType?: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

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
  foreignAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 未清项目（字典 sys_yes_no；0=否 1=是）
   */
  isOpenItem?: number;

  /**
   * 冲销清帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversalClearing?: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal?: number;

  /**
   * 凭证存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived?: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting?: number;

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
 * 创建GeneralLedgerVoucherLine DTO
 * 对应前端 GeneralLedgerVoucherLineCreate
 * @description 对应后端 TaktGeneralLedgerVoucherLineCreateDto
 */
export interface GeneralLedgerVoucherLineCreate {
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
   * 总账凭证主表 ID（主子表关系）
   */
  generalLedgerVoucherHeaderId: string;

  /**
   * 凭证编号（与总账凭证主表凭证编码一致；Length=40）
   */
  generalLedgerVoucherCode: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber: number;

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
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清帐凭证（完成清帐的凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 参照（外部单号；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  generalLedgerVoucherType: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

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
  foreignAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 税额
   */
  taxAmount: number;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 未清项目（字典 sys_yes_no；0=否 1=是）
   */
  isOpenItem: number;

  /**
   * 冲销清帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversalClearing: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal: number;

  /**
   * 凭证存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting: number;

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
 * 更新GeneralLedgerVoucherLine DTO
 * 继承 TaktGeneralLedgerVoucherLineCreateDto，添加 GeneralLedgerVoucherLineId 字段
 * 对应前端 GeneralLedgerVoucherLineUpdate
 * @description 对应后端 TaktGeneralLedgerVoucherLineUpdateDto
 */
export interface GeneralLedgerVoucherLineUpdate extends GeneralLedgerVoucherLineCreate {
  /**
   * GeneralLedgerVoucherLineID（标识要更新的实体）
   */
  generalLedgerVoucherLineId: string;

}


/**
 * GeneralLedgerVoucherLine 作废/撤销作废 DTO
 * 对应前端 GeneralLedgerVoucherLineObsolete
 * @description 对应后端 TaktGeneralLedgerVoucherLineObsoleteDto
 */
export interface GeneralLedgerVoucherLineObsolete {
  /**
   * GeneralLedgerVoucherLineID
   */
  generalLedgerVoucherLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * GeneralLedgerVoucherLine 导入模板行 DTO
 * 对应前端 GeneralLedgerVoucherLineTemplate
 * @description 对应后端 TaktGeneralLedgerVoucherLineTemplateDto
 */
export interface GeneralLedgerVoucherLineTemplate {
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
   * 总账凭证主表 ID（主子表关系）
   */
  generalLedgerVoucherHeaderId?: string;

  /**
   * 凭证编号（与总账凭证主表凭证编码一致；Length=40）
   */
  generalLedgerVoucherCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber?: number;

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
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清帐凭证（完成清帐的凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 参照（外部单号；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  generalLedgerVoucherType?: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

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
  foreignAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 未清项目（字典 sys_yes_no；0=否 1=是）
   */
  isOpenItem?: number;

  /**
   * 冲销清帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversalClearing?: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal?: number;

  /**
   * 凭证存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived?: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting?: number;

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
 * GeneralLedgerVoucherLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 GeneralLedgerVoucherLineImport
 * @description 对应后端 TaktGeneralLedgerVoucherLineImportDto
 */
export interface GeneralLedgerVoucherLineImport {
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
   * 总账凭证主表 ID（主子表关系）
   */
  generalLedgerVoucherHeaderId?: string;

  /**
   * 凭证编号（与总账凭证主表凭证编码一致；Length=40）
   */
  generalLedgerVoucherCode?: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber?: number;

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
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清帐凭证（完成清帐的凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 参照（外部单号；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  generalLedgerVoucherType?: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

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
  foreignAmount?: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 未清项目（字典 sys_yes_no；0=否 1=是）
   */
  isOpenItem?: number;

  /**
   * 冲销清帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversalClearing?: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal?: number;

  /**
   * 凭证存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived?: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting?: number;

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
 * GeneralLedgerVoucherLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 GeneralLedgerVoucherLineExport
 * @description 对应后端 TaktGeneralLedgerVoucherLineExportDto
 */
export interface GeneralLedgerVoucherLineExport {
  /**
   * GeneralLedgerVoucherLineID
   */
  generalLedgerVoucherLineId: string;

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
   * 总账凭证主表 ID（主子表关系）
   */
  generalLedgerVoucherHeaderId: string;

  /**
   * 凭证编号（与总账凭证主表凭证编码一致；Length=40）
   */
  generalLedgerVoucherCode: string;

  /**
   * 行项目（项号/序号，固定步长=10）
   */
  lineNumber: number;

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
   * 清帐日期（未清帐为空）
   */
  clearingDate?: string;

  /**
   * 清帐凭证（完成清帐的凭证编码；Length=40）
   */
  clearingVoucherCode?: string;

  /**
   * 分配（Length=40）
   */
  assignment?: string;

  /**
   * 参照（外部单号；Length=40）
   */
  referenceCode?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
   */
  generalLedgerVoucherType: string;

  /**
   * 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
   */
  debitCreditIndicator: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
   */
  taxCode?: string;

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
  foreignAmount: number;

  /**
   * 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  voucherCurrencyCode: string;

  /**
   * 税额
   */
  taxAmount: number;

  /**
   * 文本
   */
  lineText?: string;

  /**
   * 未清项目（字典 sys_yes_no；0=否 1=是）
   */
  isOpenItem: number;

  /**
   * 冲销清帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversalClearing: number;

  /**
   * 冲销标记（字典 sys_yes_no；0=否 1=是）
   */
  isReversal: number;

  /**
   * 凭证存档（字典 sys_yes_no；0=否 1=是）
   */
  isVoucherArchived: number;

  /**
   * 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
   */
  costCenterCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
   */
  profitCenterCode?: string;

  /**
   * 反记帐（字典 sys_yes_no；0=否 1=是）
   */
  isReversePosting: number;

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

