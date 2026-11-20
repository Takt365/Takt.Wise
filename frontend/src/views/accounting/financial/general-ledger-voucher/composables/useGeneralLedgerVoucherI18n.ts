// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/general-ledger-voucher/composables
// 文件名称：useGeneralLedgerVoucherI18n.ts
// 功能描述：总账凭证主表字段清单 + useGeneralLedgerVoucherHeaderI18n（字段名映射一次，文案由 entity.generalledgervoucherheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { GeneralLedgerVoucherHeaderQuery } from '@/types/accounting/financial/generalLedgerVoucherHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktGeneralLedgerVoucherHeaderI18nSeedData 一致的实体 slug */
export const GENERALLEDGERVOUCHERHEADER_ENTITY_SLUG = 'generalledgervoucherheader'

/** entity.generalledgervoucherheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const GENERALLEDGERVOUCHERHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(GENERALLEDGERVOUCHERHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const GENERALLEDGERVOUCHERHEADER_LIST_FIELDS = [
  'generalLedgerVoucherCode',
  'lineNumber',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerAmount',
  'generalLedgerCurrencyCode',
  'assignment',
  'referenceCode',
  'generalLedgerVoucherType',
  'controllingAreaCode',
  'periodCode',
  'documentDate',
  'postingDate',
  'debitCreditIndicator',
  'taxCode',
  'amount',
  'baseCurrencyCode',
  'voucherAmount',
  'voucherCurrencyCode',
  'taxAmount',
  'headerText',
  'isReversePosting',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const GENERALLEDGERVOUCHERHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  numberingRuleCode: 'select',
  generalLedgerVoucherCode: 'optional',
  lineNumber: 'select',
  accountTitleCode: 'optional',
  accountTitleName: 'optional',
  generalLedgerAmount: 'select',
  generalLedgerCurrencyCode: 'select',
  assignment: 'optional',
  referenceCode: 'optional',
  generalLedgerVoucherType: 'select',
  controllingAreaCode: 'optional',
  periodCode: 'required',
  documentDate: 'select',
  postingDate: 'select',
  debitCreditIndicator: 'optional',
  taxCode: 'optional',
  amount: 'select',
  baseCurrencyCode: 'select',
  voucherAmount: 'select',
  voucherCurrencyCode: 'select',
  taxAmount: 'select',
  headerText: 'optional',
  isReversePosting: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type GeneralLedgerVoucherHeaderField = keyof typeof GENERALLEDGERVOUCHERHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const GENERALLEDGERVOUCHERHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'generalLedgerVoucherCode',
  'accountTitleCode',
  'accountTitleName',
  'generalLedgerCurrencyCode',
  'assignment',
  'referenceCode',
  'generalLedgerVoucherType',
  'controllingAreaCode',
  'periodCode',
  'documentDateStart',
  'documentDateEnd',
  'postingDateStart',
  'postingDateEnd',
  'debitCreditIndicator',
  'taxCode',
  'baseCurrencyCode',
  'voucherCurrencyCode',
  'headerText',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof GeneralLedgerVoucherHeaderQuery)[]

export type GeneralLedgerVoucherHeaderQueryField =
  | (typeof GENERALLEDGERVOUCHERHEADER_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'generalLedgerAmount' | 'amount' | 'voucherAmount' | 'taxAmount' | 'isReversePosting'

/** 高级查询抽屉全部字段（含数值） */
export const GENERALLEDGERVOUCHERHEADER_QUERY_FIELDS: readonly GeneralLedgerVoucherHeaderQueryField[] = [
  ...GENERALLEDGERVOUCHERHEADER_QUERY_STRING_FIELDS,
  'lineNumber',
  'generalLedgerAmount',
  'amount',
  'voucherAmount',
  'taxAmount',
  'isReversePosting',
]

/**
 * 总账凭证主表字段 i18n：index / GeneralLedgerVoucherHeaderForm 统一入口
 */
export function useGeneralLedgerVoucherHeaderI18n() {
  const ef = useEntityFieldI18n(GENERALLEDGERVOUCHERHEADER_ENTITY_SLUG)

  function ph(field: GeneralLedgerVoucherHeaderField): string {
    return ef.placeholder(field, GENERALLEDGERVOUCHERHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: GeneralLedgerVoucherHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
