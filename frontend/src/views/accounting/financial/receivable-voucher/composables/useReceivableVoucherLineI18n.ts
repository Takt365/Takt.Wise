// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/receivable-voucher/composables
// 文件名称：useReceivableVoucherLineI18n.ts
// 功能描述：ReceivableVoucherLine字段清单 + useReceivableVoucherLineI18n（字段名映射一次，文案由 entity.receivablevoucherline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { ReceivableVoucherLineQuery } from '@/types/accounting/financial/receivableVoucherLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktReceivableVoucherLineI18nSeedData 一致的实体 slug */
export const RECEIVABLEVOUCHERLINE_ENTITY_SLUG = 'receivablevoucherline'

/** entity.receivablevoucherline._self 静态属性（导入组件 entity-i18n-key 等） */
export const RECEIVABLEVOUCHERLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(RECEIVABLEVOUCHERLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const RECEIVABLEVOUCHERLINE_LIST_FIELDS = [
  'receivableVoucherHeaderId',
  'receivableVoucherCode',
  'lineNumber',
  'customerCode',
  'clearingDate',
  'clearingVoucherCode',
  'assignment',
  'referenceCode',
  'receivableVoucherType',
  'debitCreditIndicator',
  'amount',
  'baseCurrencyCode',
  'voucherAmount',
  'voucherCurrencyCode',
  'taxCode',
  'taxAmount',
  'lineText',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerAmount',
  'generalLedgerCurrencyCode',
  'paymentTerms',
  'paymentMethod',
  'invoiceReferenceCode',
  'invoiceReferenceLineNumber',
  'billingVoucherCode',
  'costCenterCode',
  'profitCenterCode',
  'isReversePosting',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const RECEIVABLEVOUCHERLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'receivableVoucherHeaderId',
  'receivableVoucherCode',
  'lineNumber',
  'customerCode',
  'clearingDate',
  'clearingVoucherCode',
  'assignment',
  'referenceCode',
  'receivableVoucherType',
  'debitCreditIndicator',
  'amount',
  'baseCurrencyCode',
  'voucherAmount',
  'voucherCurrencyCode',
  'taxCode',
  'taxAmount',
  'lineText',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerAmount',
  'generalLedgerCurrencyCode',
  'paymentTerms',
  'paymentMethod',
  'invoiceReferenceCode',
  'invoiceReferenceLineNumber',
  'billingVoucherCode',
  'costCenterCode',
  'profitCenterCode',
  'isReversePosting',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const RECEIVABLEVOUCHERLINE_SUMMARY_SUM_FIELDS = [
  'amount',
  'voucherAmount',
  'taxAmount',
  'generalLedgerAmount',
  'invoiceReferenceLineNumber',
  'isReversePosting',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const RECEIVABLEVOUCHERLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  receivableVoucherCode: 'required',
  lineNumber: 'select',
  customerCode: 'optional',
  clearingDate: 'optional',
  clearingVoucherCode: 'optional',
  assignment: 'optional',
  referenceCode: 'optional',
  receivableVoucherType: 'select',
  debitCreditIndicator: 'select',
  amount: 'select',
  baseCurrencyCode: 'select',
  voucherAmount: 'select',
  voucherCurrencyCode: 'select',
  taxCode: 'optional',
  taxAmount: 'select',
  lineText: 'optional',
  accountTitleCode: 'select',
  accountTitleName: 'optional',
  generalLedgerAmount: 'select',
  generalLedgerCurrencyCode: 'select',
  paymentTerms: 'optional',
  paymentMethod: 'optional',
  invoiceReferenceCode: 'optional',
  invoiceReferenceLineNumber: 'optional',
  billingVoucherCode: 'optional',
  costCenterCode: 'optional',
  profitCenterCode: 'optional',
  isReversePosting: 'select',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type ReceivableVoucherLineField = keyof typeof RECEIVABLEVOUCHERLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const RECEIVABLEVOUCHERLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'receivableVoucherCode',
  'customerCode',
  'clearingDateStart',
  'clearingDateEnd',
  'clearingVoucherCode',
  'assignment',
  'referenceCode',
  'receivableVoucherType',
  'debitCreditIndicator',
  'baseCurrencyCode',
  'voucherCurrencyCode',
  'taxCode',
  'lineText',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerCurrencyCode',
  'paymentTerms',
  'paymentMethod',
  'invoiceReferenceCode',
  'billingVoucherCode',
  'costCenterCode',
  'profitCenterCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof ReceivableVoucherLineQuery)[]

export type ReceivableVoucherLineQueryField =
  | (typeof RECEIVABLEVOUCHERLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'amount' | 'voucherAmount' | 'taxAmount' | 'generalLedgerAmount' | 'invoiceReferenceLineNumber' | 'isReversePosting' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const RECEIVABLEVOUCHERLINE_QUERY_FIELDS: readonly ReceivableVoucherLineQueryField[] = [
  ...RECEIVABLEVOUCHERLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'amount',
  'voucherAmount',
  'taxAmount',
  'generalLedgerAmount',
  'invoiceReferenceLineNumber',
  'isReversePosting',
  'isObsolete',
]

/**
 * ReceivableVoucherLine字段 i18n：index / ReceivableVoucherLineForm 统一入口
 */
export function useReceivableVoucherLineI18n() {
  const ef = useEntityFieldI18n(RECEIVABLEVOUCHERLINE_ENTITY_SLUG)

  function ph(field: ReceivableVoucherLineField): string {
    return ef.placeholder(field, RECEIVABLEVOUCHERLINE_PLACEHOLDER[field])
  }

  function queryPh(field: ReceivableVoucherLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
