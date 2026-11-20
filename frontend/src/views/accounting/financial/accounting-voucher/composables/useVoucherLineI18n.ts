// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/accounting-voucher/composables
// 文件名称：useVoucherLineI18n.ts
// 功能描述：AccountingVoucherLine字段清单 + useAccountingVoucherLineI18n（字段名映射一次，文案由 entity.accountingvoucherline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { AccountingVoucherLineQuery } from '@/types/accounting/financial/voucherLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktAccountingVoucherLineI18nSeedData 一致的实体 slug */
export const ACCOUNTINGVOUCHERLINE_ENTITY_SLUG = 'accountingvoucherline'

/** entity.accountingvoucherline._self 静态属性（导入组件 entity-i18n-key 等） */
export const ACCOUNTINGVOUCHERLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(ACCOUNTINGVOUCHERLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const ACCOUNTINGVOUCHERLINE_LIST_FIELDS = [
  'accountingVoucherHeaderId',
  'accountingVoucherCode',
  'lineNumber',
  'clearingDate',
  'clearingEntryDate',
  'clearingVoucherCode',
  'debitCreditIndicator',
  'accountType',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerAmount',
  'generalLedgerCurrencyCode',
  'voucherAmount',
  'voucherCurrencyCode',
  'amount',
  'baseCurrencyCode',
  'isBs',
  'isPl',
  'materialCode',
  'quantity',
  'baseUnit',
  'customerCode',
  'supplierCode',
  'paymentTerms',
  'paymentMethod',
  'lineText',
  'invoiceReferenceCode',
  'taxCode',
  'netAmount',
  'taxAmount',
  'costCenterCode',
  'profitCenterCode',
  'costElementCode',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const ACCOUNTINGVOUCHERLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'accountingVoucherHeaderId',
  'accountingVoucherCode',
  'lineNumber',
  'clearingDate',
  'clearingEntryDate',
  'clearingVoucherCode',
  'debitCreditIndicator',
  'accountType',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerAmount',
  'generalLedgerCurrencyCode',
  'voucherAmount',
  'voucherCurrencyCode',
  'amount',
  'baseCurrencyCode',
  'isBs',
  'isPl',
  'materialCode',
  'quantity',
  'baseUnit',
  'customerCode',
  'supplierCode',
  'paymentTerms',
  'paymentMethod',
  'lineText',
  'invoiceReferenceCode',
  'taxCode',
  'netAmount',
  'taxAmount',
  'costCenterCode',
  'profitCenterCode',
  'costElementCode',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const ACCOUNTINGVOUCHERLINE_SUMMARY_SUM_FIELDS = [
  'generalLedgerAmount',
  'voucherAmount',
  'amount',
  'isBs',
  'isPl',
  'quantity',
  'netAmount',
  'taxAmount',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const ACCOUNTINGVOUCHERLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  accountingVoucherCode: 'required',
  lineNumber: 'select',
  clearingDate: 'optional',
  clearingEntryDate: 'optional',
  clearingVoucherCode: 'optional',
  debitCreditIndicator: 'select',
  accountType: 'select',
  accountTitleCode: 'select',
  accountTitleName: 'optional',
  generalLedgerAmount: 'select',
  generalLedgerCurrencyCode: 'select',
  voucherAmount: 'select',
  voucherCurrencyCode: 'select',
  amount: 'select',
  baseCurrencyCode: 'select',
  isBs: 'select',
  isPl: 'select',
  materialCode: 'optional',
  quantity: 'select',
  baseUnit: 'optional',
  customerCode: 'optional',
  supplierCode: 'optional',
  paymentTerms: 'optional',
  paymentMethod: 'optional',
  lineText: 'optional',
  invoiceReferenceCode: 'optional',
  taxCode: 'optional',
  netAmount: 'select',
  taxAmount: 'select',
  costCenterCode: 'optional',
  profitCenterCode: 'optional',
  costElementCode: 'optional',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type AccountingVoucherLineField = keyof typeof ACCOUNTINGVOUCHERLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const ACCOUNTINGVOUCHERLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'accountingVoucherCode',
  'clearingDateStart',
  'clearingDateEnd',
  'clearingEntryDateStart',
  'clearingEntryDateEnd',
  'clearingVoucherCode',
  'debitCreditIndicator',
  'accountType',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerCurrencyCode',
  'voucherCurrencyCode',
  'baseCurrencyCode',
  'materialCode',
  'baseUnit',
  'customerCode',
  'supplierCode',
  'paymentTerms',
  'paymentMethod',
  'lineText',
  'invoiceReferenceCode',
  'taxCode',
  'costCenterCode',
  'profitCenterCode',
  'costElementCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof AccountingVoucherLineQuery)[]

export type AccountingVoucherLineQueryField =
  | (typeof ACCOUNTINGVOUCHERLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'generalLedgerAmount' | 'voucherAmount' | 'amount' | 'isBs' | 'isPl' | 'quantity' | 'netAmount' | 'taxAmount' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const ACCOUNTINGVOUCHERLINE_QUERY_FIELDS: readonly AccountingVoucherLineQueryField[] = [
  ...ACCOUNTINGVOUCHERLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'generalLedgerAmount',
  'voucherAmount',
  'amount',
  'isBs',
  'isPl',
  'quantity',
  'netAmount',
  'taxAmount',
  'isObsolete',
]

/**
 * AccountingVoucherLine字段 i18n：index / AccountingVoucherLineForm 统一入口
 */
export function useAccountingVoucherLineI18n() {
  const ef = useEntityFieldI18n(ACCOUNTINGVOUCHERLINE_ENTITY_SLUG)

  function ph(field: AccountingVoucherLineField): string {
    return ef.placeholder(field, ACCOUNTINGVOUCHERLINE_PLACEHOLDER[field])
  }

  function queryPh(field: AccountingVoucherLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
