// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/profit-center-voucher/composables
// 文件名称：useProfitCenterVoucherI18n.ts
// 功能描述：利润中心凭证 一行对应一个工厂、一张凭证的一个序号字段清单 + useProfitCenterVoucherI18n（字段名映射一次，文案由 entity.profitcentervoucher.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { ProfitCenterVoucherQuery } from '@/types/accounting/financial/profitCenterVoucher.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktProfitCenterVoucherI18nSeedData 一致的实体 slug */
export const PROFITCENTERVOUCHER_ENTITY_SLUG = 'profitcentervoucher'

/** entity.profitcentervoucher._self 静态属性（导入组件 entity-i18n-key 等） */
export const PROFITCENTERVOUCHER_SELF_I18N_KEY = buildEntitySelfI18nKey(PROFITCENTERVOUCHER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PROFITCENTERVOUCHER_LIST_FIELDS = [
  'periodCode',
  'documentDate',
  'postingDate',
  'profitCenterVoucherCode',
  'lineNumber',
  'customerCode',
  'customerName1',
  'supplierCode',
  'supplierName1',
  'profitCenterCode',
  'profitCenterName',
  'modelCode',
  'materialCode',
  'materialDescription',
  'transactionQuantity',
  'baseUnit',
  'transactionCurrencyCode',
  'transactionAmount',
  'referenceVoucherCode',
  'referenceLineNumber',
  'debitCreditIndicator',
  'accountTitleCode',
  'accountTitleName',
  'profitCenterVoucherType',
  'profitCenterVoucherName',
  'prodOrderType',
  'prodOrderCode',
  'materialType',
  'movementType',
  'purchaseOrderCode',
  'purchaseOrderLineNumber',
  'salesOrderCode',
  'salesOrderLineNumber',
  'postedBy',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PROFITCENTERVOUCHER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  periodCode: 'required',
  documentDate: 'select',
  postingDate: 'select',
  profitCenterVoucherCode: 'required',
  lineNumber: 'select',
  customerCode: 'optional',
  customerName1: 'optional',
  supplierCode: 'optional',
  supplierName1: 'optional',
  profitCenterCode: 'select',
  profitCenterName: 'optional',
  modelCode: 'required',
  materialCode: 'select',
  materialDescription: 'optional',
  transactionQuantity: 'select',
  baseUnit: 'select',
  transactionCurrencyCode: 'select',
  transactionAmount: 'select',
  referenceVoucherCode: 'required',
  referenceLineNumber: 'select',
  profitCenterVoucherType: 'select',
  profitCenterVoucherName: 'optional',
  prodOrderType: 'optional',
  prodOrderCode: 'optional',
  materialType: 'select',
  movementType: 'optional',
  purchaseOrderCode: 'optional',
  purchaseOrderLineNumber: 'optional',
  salesOrderCode: 'optional',
  salesOrderLineNumber: 'optional',
  debitCreditIndicator: 'select',
  accountTitleCode: 'select',
  accountTitleName: 'optional',
  postedBy: 'required',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type ProfitCenterVoucherField = keyof typeof PROFITCENTERVOUCHER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PROFITCENTERVOUCHER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'periodCode',
  'documentDateStart',
  'documentDateEnd',
  'postingDateStart',
  'postingDateEnd',
  'profitCenterVoucherCode',
  'customerCode',
  'customerName1',
  'supplierCode',
  'supplierName1',
  'profitCenterCode',
  'profitCenterName',
  'modelCode',
  'materialCode',
  'materialDescription',
  'baseUnit',
  'transactionCurrencyCode',
  'referenceVoucherCode',
  'debitCreditIndicator',
  'accountTitleCode',
  'accountTitleName',
  'profitCenterVoucherType',
  'profitCenterVoucherName',
  'prodOrderType',
  'prodOrderCode',
  'materialType',
  'movementType',
  'purchaseOrderCode',
  'salesOrderCode',
  'postedBy',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof ProfitCenterVoucherQuery)[]

export type ProfitCenterVoucherQueryField =
  | (typeof PROFITCENTERVOUCHER_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'transactionQuantity' | 'transactionAmount' | 'referenceLineNumber' | 'purchaseOrderLineNumber' | 'salesOrderLineNumber'

/** 高级查询抽屉全部字段（含数值） */
export const PROFITCENTERVOUCHER_QUERY_FIELDS: readonly ProfitCenterVoucherQueryField[] = [
  ...PROFITCENTERVOUCHER_QUERY_STRING_FIELDS,
  'lineNumber',
  'transactionQuantity',
  'transactionAmount',
  'referenceLineNumber',
  'purchaseOrderLineNumber',
  'salesOrderLineNumber',
]

/**
 * 利润中心凭证 一行对应一个工厂、一张凭证的一个序号字段 i18n：index / ProfitCenterVoucherForm 统一入口
 */
export function useProfitCenterVoucherI18n() {
  const ef = useEntityFieldI18n(PROFITCENTERVOUCHER_ENTITY_SLUG)

  function ph(field: ProfitCenterVoucherField): string {
    return ef.placeholder(field, PROFITCENTERVOUCHER_PLACEHOLDER[field])
  }

  function queryPh(field: ProfitCenterVoucherQueryField, kind: EntityFieldPlaceholderKind): string {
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
