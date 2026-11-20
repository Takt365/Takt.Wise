// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/payable-voucher/composables
// 文件名称：usePayableVoucherLineI18n.ts
// 功能描述：PayableVoucherLine字段清单 + usePayableVoucherLineI18n（字段名映射一次，文案由 entity.payablevoucherline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { PayableVoucherLineQuery } from '@/types/accounting/financial/payableVoucherLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktPayableVoucherLineI18nSeedData 一致的实体 slug */
export const PAYABLEVOUCHERLINE_ENTITY_SLUG = 'payablevoucherline'

/** entity.payablevoucherline._self 静态属性（导入组件 entity-i18n-key 等） */
export const PAYABLEVOUCHERLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(PAYABLEVOUCHERLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PAYABLEVOUCHERLINE_LIST_FIELDS = [
  'payableVoucherHeaderId',
  'payableVoucherCode',
  'lineNumber',
  'supplierCode',
  'clearingDate',
  'clearingVoucherCode',
  'assignment',
  'referenceCode',
  'payableVoucherType',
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
  'isVoucherArchived',
  'costCenterCode',
  'profitCenterCode',
  'isReversePosting',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const PAYABLEVOUCHERLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'payableVoucherHeaderId',
  'payableVoucherCode',
  'lineNumber',
  'supplierCode',
  'clearingDate',
  'clearingVoucherCode',
  'assignment',
  'referenceCode',
  'payableVoucherType',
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
  'isVoucherArchived',
  'costCenterCode',
  'profitCenterCode',
  'isReversePosting',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const PAYABLEVOUCHERLINE_SUMMARY_SUM_FIELDS = [
  'amount',
  'voucherAmount',
  'taxAmount',
  'generalLedgerAmount',
  'invoiceReferenceLineNumber',
  'isVoucherArchived',
  'isReversePosting',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PAYABLEVOUCHERLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  payableVoucherCode: 'required',
  lineNumber: 'select',
  supplierCode: 'optional',
  clearingDate: 'optional',
  clearingVoucherCode: 'optional',
  assignment: 'optional',
  referenceCode: 'optional',
  payableVoucherType: 'select',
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
  isVoucherArchived: 'select',
  costCenterCode: 'optional',
  profitCenterCode: 'optional',
  isReversePosting: 'select',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type PayableVoucherLineField = keyof typeof PAYABLEVOUCHERLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PAYABLEVOUCHERLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'payableVoucherCode',
  'supplierCode',
  'clearingDateStart',
  'clearingDateEnd',
  'clearingVoucherCode',
  'assignment',
  'referenceCode',
  'payableVoucherType',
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
  'costCenterCode',
  'profitCenterCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof PayableVoucherLineQuery)[]

export type PayableVoucherLineQueryField =
  | (typeof PAYABLEVOUCHERLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'amount' | 'voucherAmount' | 'taxAmount' | 'generalLedgerAmount' | 'invoiceReferenceLineNumber' | 'isVoucherArchived' | 'isReversePosting' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const PAYABLEVOUCHERLINE_QUERY_FIELDS: readonly PayableVoucherLineQueryField[] = [
  ...PAYABLEVOUCHERLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'amount',
  'voucherAmount',
  'taxAmount',
  'generalLedgerAmount',
  'invoiceReferenceLineNumber',
  'isVoucherArchived',
  'isReversePosting',
  'isObsolete',
]

/**
 * PayableVoucherLine字段 i18n：index / PayableVoucherLineForm 统一入口
 */
export function usePayableVoucherLineI18n() {
  const ef = useEntityFieldI18n(PAYABLEVOUCHERLINE_ENTITY_SLUG)

  function ph(field: PayableVoucherLineField): string {
    return ef.placeholder(field, PAYABLEVOUCHERLINE_PLACEHOLDER[field])
  }

  function queryPh(field: PayableVoucherLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
