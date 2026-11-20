// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/receivable-voucher/composables
// 文件名称：useReceivableVoucherI18n.ts
// 功能描述：应收凭证主表字段清单 + useReceivableVoucherHeaderI18n（字段名映射一次，文案由 entity.receivablevoucherheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { ReceivableVoucherHeaderQuery } from '@/types/accounting/financial/receivableVoucherHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktReceivableVoucherHeaderI18nSeedData 一致的实体 slug */
export const RECEIVABLEVOUCHERHEADER_ENTITY_SLUG = 'receivablevoucherheader'

/** entity.receivablevoucherheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const RECEIVABLEVOUCHERHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(RECEIVABLEVOUCHERHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const RECEIVABLEVOUCHERHEADER_LIST_FIELDS = [
  'receivableVoucherCode',
  'lineNumber',
  'customerCode',
  'referenceCode',
  'receivableVoucherType',
  'controllingAreaCode',
  'periodCode',
  'documentDate',
  'postingDate',
  'debitCreditIndicator',
  'amount',
  'baseCurrencyCode',
  'voucherAmount',
  'voucherCurrencyCode',
  'taxCode',
  'taxAmount',
  'valuationDifference',
  'headerText',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerAmount',
  'generalLedgerCurrencyCode',
  'paymentTerms',
  'paymentMethod',
  'invoiceReferenceCode',
  'invoiceReferenceLineNumber',
  'billingVoucherCode',
  'isReversePosting',
  'assignment',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const RECEIVABLEVOUCHERHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  numberingRuleCode: 'select',
  receivableVoucherCode: 'optional',
  lineNumber: 'select',
  customerCode: 'optional',
  referenceCode: 'optional',
  receivableVoucherType: 'select',
  controllingAreaCode: 'optional',
  periodCode: 'required',
  documentDate: 'select',
  postingDate: 'select',
  debitCreditIndicator: 'optional',
  amount: 'select',
  baseCurrencyCode: 'select',
  voucherAmount: 'select',
  voucherCurrencyCode: 'select',
  taxCode: 'optional',
  taxAmount: 'select',
  valuationDifference: 'select',
  headerText: 'optional',
  accountTitleCode: 'optional',
  accountTitleName: 'optional',
  generalLedgerAmount: 'select',
  generalLedgerCurrencyCode: 'select',
  paymentTerms: 'optional',
  paymentMethod: 'optional',
  invoiceReferenceCode: 'optional',
  invoiceReferenceLineNumber: 'optional',
  billingVoucherCode: 'optional',
  isReversePosting: 'select',
  assignment: 'optional',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type ReceivableVoucherHeaderField = keyof typeof RECEIVABLEVOUCHERHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const RECEIVABLEVOUCHERHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'receivableVoucherCode',
  'customerCode',
  'referenceCode',
  'receivableVoucherType',
  'controllingAreaCode',
  'periodCode',
  'documentDateStart',
  'documentDateEnd',
  'postingDateStart',
  'postingDateEnd',
  'debitCreditIndicator',
  'baseCurrencyCode',
  'voucherCurrencyCode',
  'taxCode',
  'headerText',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerCurrencyCode',
  'paymentTerms',
  'paymentMethod',
  'invoiceReferenceCode',
  'billingVoucherCode',
  'assignment',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof ReceivableVoucherHeaderQuery)[]

export type ReceivableVoucherHeaderQueryField =
  | (typeof RECEIVABLEVOUCHERHEADER_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'amount' | 'voucherAmount' | 'taxAmount' | 'valuationDifference' | 'generalLedgerAmount' | 'invoiceReferenceLineNumber' | 'isReversePosting'

/** 高级查询抽屉全部字段（含数值） */
export const RECEIVABLEVOUCHERHEADER_QUERY_FIELDS: readonly ReceivableVoucherHeaderQueryField[] = [
  ...RECEIVABLEVOUCHERHEADER_QUERY_STRING_FIELDS,
  'lineNumber',
  'amount',
  'voucherAmount',
  'taxAmount',
  'valuationDifference',
  'generalLedgerAmount',
  'invoiceReferenceLineNumber',
  'isReversePosting',
]

/**
 * 应收凭证主表字段 i18n：index / ReceivableVoucherHeaderForm 统一入口
 */
export function useReceivableVoucherHeaderI18n() {
  const ef = useEntityFieldI18n(RECEIVABLEVOUCHERHEADER_ENTITY_SLUG)

  function ph(field: ReceivableVoucherHeaderField): string {
    return ef.placeholder(field, RECEIVABLEVOUCHERHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: ReceivableVoucherHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
    return ef.queryPlaceholder(field, kind)
  }

  return {
    t: ef.t,
    label: ef.label,
    queryLabel: ef.queryLabel,
    queryPh,
    self: ef.self,
    ph,
  }
}
