// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/accounting-voucher/composables
// 文件名称：useVoucherI18n.ts
// 功能描述：会计凭证主表字段清单 + useAccountingVoucherHeaderI18n（字段名映射一次，文案由 entity.accountingvoucherheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { AccountingVoucherHeaderQuery } from '@/types/accounting/financial/voucherHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktAccountingVoucherHeaderI18nSeedData 一致的实体 slug */
export const ACCOUNTINGVOUCHERHEADER_ENTITY_SLUG = 'accountingvoucherheader'

/** entity.accountingvoucherheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const ACCOUNTINGVOUCHERHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(ACCOUNTINGVOUCHERHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const ACCOUNTINGVOUCHERHEADER_LIST_FIELDS = [
  'accountingVoucherCode',
  'accountingVoucherType',
  'controllingAreaCode',
  'periodCode',
  'documentDate',
  'postingDate',
  'voucherAmount',
  'voucherCurrencyCode',
  'exchangeRate',
  'exchangeRateType',
  'referenceCode',
  'headerText',
  'amount',
  'baseCurrencyCode',
  'isCalculateTax',
  'isTaxDetailChanged',
  'isReversal',
  'reversalReason',
  'reversalIndicator',
  'reversalAbout',
  'referenceTransaction',
  'fieldReferenceKey',
  'transactionCode',
  'postedBy',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const ACCOUNTINGVOUCHERHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  numberingRuleCode: 'select',
  accountingVoucherCode: 'optional',
  accountingVoucherType: 'select',
  controllingAreaCode: 'optional',
  periodCode: 'required',
  documentDate: 'select',
  postingDate: 'select',
  voucherAmount: 'select',
  voucherCurrencyCode: 'select',
  exchangeRate: 'select',
  exchangeRateType: 'select',
  referenceCode: 'optional',
  headerText: 'optional',
  amount: 'select',
  baseCurrencyCode: 'select',
  isCalculateTax: 'select',
  isTaxDetailChanged: 'select',
  isReversal: 'select',
  reversalReason: 'optional',
  reversalIndicator: 'optional',
  reversalAbout: 'optional',
  referenceTransaction: 'optional',
  fieldReferenceKey: 'optional',
  transactionCode: 'optional',
  postedBy: 'optional',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type AccountingVoucherHeaderField = keyof typeof ACCOUNTINGVOUCHERHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const ACCOUNTINGVOUCHERHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'accountingVoucherCode',
  'accountingVoucherType',
  'controllingAreaCode',
  'periodCode',
  'documentDateStart',
  'documentDateEnd',
  'postingDateStart',
  'postingDateEnd',
  'voucherCurrencyCode',
  'exchangeRateType',
  'referenceCode',
  'headerText',
  'baseCurrencyCode',
  'reversalReason',
  'reversalIndicator',
  'reversalAbout',
  'referenceTransaction',
  'fieldReferenceKey',
  'transactionCode',
  'postedBy',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof AccountingVoucherHeaderQuery)[]

export type AccountingVoucherHeaderQueryField =
  | (typeof ACCOUNTINGVOUCHERHEADER_QUERY_STRING_FIELDS)[number]
  | 'voucherAmount' | 'exchangeRate' | 'amount' | 'isCalculateTax' | 'isTaxDetailChanged' | 'isReversal'

/** 高级查询抽屉全部字段（含数值） */
export const ACCOUNTINGVOUCHERHEADER_QUERY_FIELDS: readonly AccountingVoucherHeaderQueryField[] = [
  ...ACCOUNTINGVOUCHERHEADER_QUERY_STRING_FIELDS,
  'voucherAmount',
  'exchangeRate',
  'amount',
  'isCalculateTax',
  'isTaxDetailChanged',
  'isReversal',
]

/**
 * 会计凭证主表字段 i18n：index / AccountingVoucherHeaderForm 统一入口
 */
export function useAccountingVoucherHeaderI18n() {
  const ef = useEntityFieldI18n(ACCOUNTINGVOUCHERHEADER_ENTITY_SLUG)

  function ph(field: AccountingVoucherHeaderField): string {
    return ef.placeholder(field, ACCOUNTINGVOUCHERHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: AccountingVoucherHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
