// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/general-ledger-voucher/composables
// 文件名称：useGeneralLedgerVoucherLineI18n.ts
// 功能描述：GeneralLedgerVoucherLine字段清单 + useGeneralLedgerVoucherLineI18n（字段名映射一次，文案由 entity.generalledgervoucherline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { GeneralLedgerVoucherLineQuery } from '@/types/accounting/financial/generalLedgerVoucherLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktGeneralLedgerVoucherLineI18nSeedData 一致的实体 slug */
export const GENERALLEDGERVOUCHERLINE_ENTITY_SLUG = 'generalledgervoucherline'

/** entity.generalledgervoucherline._self 静态属性（导入组件 entity-i18n-key 等） */
export const GENERALLEDGERVOUCHERLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(GENERALLEDGERVOUCHERLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const GENERALLEDGERVOUCHERLINE_LIST_FIELDS = [
  'generalLedgerVoucherHeaderId',
  'generalLedgerVoucherCode',
  'lineNumber',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerAmount',
  'generalLedgerCurrencyCode',
  'clearingDate',
  'clearingVoucherCode',
  'assignment',
  'referenceCode',
  'generalLedgerVoucherType',
  'debitCreditIndicator',
  'taxCode',
  'amount',
  'baseCurrencyCode',
  'foreignAmount',
  'voucherCurrencyCode',
  'taxAmount',
  'lineText',
  'isOpenItem',
  'isReversalClearing',
  'isReversal',
  'isVoucherArchived',
  'costCenterCode',
  'profitCenterCode',
  'isReversePosting',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const GENERALLEDGERVOUCHERLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'generalLedgerVoucherHeaderId',
  'generalLedgerVoucherCode',
  'lineNumber',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerAmount',
  'generalLedgerCurrencyCode',
  'clearingDate',
  'clearingVoucherCode',
  'assignment',
  'referenceCode',
  'generalLedgerVoucherType',
  'debitCreditIndicator',
  'taxCode',
  'amount',
  'baseCurrencyCode',
  'foreignAmount',
  'voucherCurrencyCode',
  'taxAmount',
  'lineText',
  'isOpenItem',
  'isReversalClearing',
  'isReversal',
  'isVoucherArchived',
  'costCenterCode',
  'profitCenterCode',
  'isReversePosting',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const GENERALLEDGERVOUCHERLINE_SUMMARY_SUM_FIELDS = [
  'generalLedgerAmount',
  'amount',
  'foreignAmount',
  'taxAmount',
  'isOpenItem',
  'isReversalClearing',
  'isReversal',
  'isVoucherArchived',
  'isReversePosting',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const GENERALLEDGERVOUCHERLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  generalLedgerVoucherCode: 'required',
  lineNumber: 'select',
  accountTitleCode: 'select',
  accountTitleName: 'optional',
  generalLedgerAmount: 'select',
  generalLedgerCurrencyCode: 'select',
  clearingDate: 'optional',
  clearingVoucherCode: 'optional',
  assignment: 'optional',
  referenceCode: 'optional',
  generalLedgerVoucherType: 'select',
  debitCreditIndicator: 'select',
  taxCode: 'optional',
  amount: 'select',
  baseCurrencyCode: 'select',
  foreignAmount: 'select',
  voucherCurrencyCode: 'select',
  taxAmount: 'select',
  lineText: 'optional',
  isOpenItem: 'select',
  isReversalClearing: 'select',
  isReversal: 'select',
  isVoucherArchived: 'select',
  costCenterCode: 'optional',
  profitCenterCode: 'optional',
  isReversePosting: 'select',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type GeneralLedgerVoucherLineField = keyof typeof GENERALLEDGERVOUCHERLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const GENERALLEDGERVOUCHERLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'generalLedgerVoucherCode',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerCurrencyCode',
  'clearingDateStart',
  'clearingDateEnd',
  'clearingVoucherCode',
  'assignment',
  'referenceCode',
  'generalLedgerVoucherType',
  'debitCreditIndicator',
  'taxCode',
  'baseCurrencyCode',
  'voucherCurrencyCode',
  'lineText',
  'costCenterCode',
  'profitCenterCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof GeneralLedgerVoucherLineQuery)[]

export type GeneralLedgerVoucherLineQueryField =
  | (typeof GENERALLEDGERVOUCHERLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'generalLedgerAmount' | 'amount' | 'foreignAmount' | 'taxAmount' | 'isOpenItem' | 'isReversalClearing' | 'isReversal' | 'isVoucherArchived' | 'isReversePosting' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const GENERALLEDGERVOUCHERLINE_QUERY_FIELDS: readonly GeneralLedgerVoucherLineQueryField[] = [
  ...GENERALLEDGERVOUCHERLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'generalLedgerAmount',
  'amount',
  'foreignAmount',
  'taxAmount',
  'isOpenItem',
  'isReversalClearing',
  'isReversal',
  'isVoucherArchived',
  'isReversePosting',
  'isObsolete',
]

/**
 * GeneralLedgerVoucherLine字段 i18n：index / GeneralLedgerVoucherLineForm 统一入口
 */
export function useGeneralLedgerVoucherLineI18n() {
  const ef = useEntityFieldI18n(GENERALLEDGERVOUCHERLINE_ENTITY_SLUG)

  function ph(field: GeneralLedgerVoucherLineField): string {
    return ef.placeholder(field, GENERALLEDGERVOUCHERLINE_PLACEHOLDER[field])
  }

  function queryPh(field: GeneralLedgerVoucherLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
