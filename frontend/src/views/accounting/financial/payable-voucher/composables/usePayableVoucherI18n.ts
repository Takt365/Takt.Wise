// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/payable-voucher/composables
// 文件名称：usePayableVoucherI18n.ts
// 功能描述：应付凭证主表字段清单 + usePayableVoucherHeaderI18n（字段名映射一次，文案由 entity.payablevoucherheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { PayableVoucherHeaderQuery } from '@/types/accounting/financial/payableVoucherHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktPayableVoucherHeaderI18nSeedData 一致的实体 slug */
export const PAYABLEVOUCHERHEADER_ENTITY_SLUG = 'payablevoucherheader'

/** entity.payablevoucherheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const PAYABLEVOUCHERHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(PAYABLEVOUCHERHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PAYABLEVOUCHERHEADER_LIST_FIELDS = [
  'payableVoucherCode',
  'lineNumber',
  'supplierCode',
  'referenceCode',
  'payableVoucherType',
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
  'headerText',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerAmount',
  'generalLedgerCurrencyCode',
  'paymentTerms',
  'paymentMethod',
  'isVoucherArchived',
  'isReversePosting',
  'assignment',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PAYABLEVOUCHERHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  numberingRuleCode: 'select',
  payableVoucherCode: 'optional',
  lineNumber: 'select',
  supplierCode: 'optional',
  referenceCode: 'optional',
  payableVoucherType: 'select',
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
  headerText: 'optional',
  accountTitleCode: 'optional',
  accountTitleName: 'optional',
  generalLedgerAmount: 'select',
  generalLedgerCurrencyCode: 'select',
  paymentTerms: 'optional',
  paymentMethod: 'optional',
  isVoucherArchived: 'select',
  isReversePosting: 'select',
  assignment: 'optional',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type PayableVoucherHeaderField = keyof typeof PAYABLEVOUCHERHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PAYABLEVOUCHERHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'payableVoucherCode',
  'supplierCode',
  'referenceCode',
  'payableVoucherType',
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
  'assignment',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof PayableVoucherHeaderQuery)[]

export type PayableVoucherHeaderQueryField =
  | (typeof PAYABLEVOUCHERHEADER_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'amount' | 'voucherAmount' | 'taxAmount' | 'generalLedgerAmount' | 'isVoucherArchived' | 'isReversePosting'

/** 高级查询抽屉全部字段（含数值） */
export const PAYABLEVOUCHERHEADER_QUERY_FIELDS: readonly PayableVoucherHeaderQueryField[] = [
  ...PAYABLEVOUCHERHEADER_QUERY_STRING_FIELDS,
  'lineNumber',
  'amount',
  'voucherAmount',
  'taxAmount',
  'generalLedgerAmount',
  'isVoucherArchived',
  'isReversePosting',
]

/**
 * 应付凭证主表字段 i18n：index / PayableVoucherHeaderForm 统一入口
 */
export function usePayableVoucherHeaderI18n() {
  const ef = useEntityFieldI18n(PAYABLEVOUCHERHEADER_ENTITY_SLUG)

  function ph(field: PayableVoucherHeaderField): string {
    return ef.placeholder(field, PAYABLEVOUCHERHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: PayableVoucherHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
