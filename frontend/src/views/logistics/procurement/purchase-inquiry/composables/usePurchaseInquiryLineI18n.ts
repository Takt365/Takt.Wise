// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/procurement/purchase-inquiry/composables
// 文件名称：usePurchaseInquiryLineI18n.ts
// 功能描述：PurchaseInquiryLine字段清单 + usePurchaseInquiryLineI18n（字段名映射一次，文案由 entity.purchaseinquiryline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { PurchaseInquiryLineQuery } from '@/types/logistics/procurement/purchaseInquiryLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktPurchaseInquiryLineI18nSeedData 一致的实体 slug */
export const PURCHASEINQUIRYLINE_ENTITY_SLUG = 'purchaseinquiryline'

/** entity.purchaseinquiryline._self 静态属性（导入组件 entity-i18n-key 等） */
export const PURCHASEINQUIRYLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(PURCHASEINQUIRYLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PURCHASEINQUIRYLINE_LIST_FIELDS = [
  'purchaseInquiryHeaderId',
  'purchaseInquiryCode',
  'lineNumber',
  'allocationCategory',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'inquiryUnit',
  'inquiryQuantity',
  'purchasePerUnit',
  'quotedUnitPrice',
  'taxCode',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'inquiryAmount',
  'pricingDate',
  'grossWeight',
  'netWeight',
  'weightUnit',
  'volume',
  'volumeUnit',
  'profitCenterCode',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const PURCHASEINQUIRYLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'purchaseInquiryHeaderId',
  'purchaseInquiryCode',
  'lineNumber',
  'allocationCategory',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'inquiryUnit',
  'inquiryQuantity',
  'purchasePerUnit',
  'quotedUnitPrice',
  'taxCode',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'inquiryAmount',
  'pricingDate',
  'grossWeight',
  'netWeight',
  'weightUnit',
  'volume',
  'volumeUnit',
  'profitCenterCode',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const PURCHASEINQUIRYLINE_SUMMARY_SUM_FIELDS = [
  'inquiryQuantity',
  'purchasePerUnit',
  'quotedUnitPrice',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'inquiryAmount',
  'grossWeight',
  'netWeight',
  'volume',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PURCHASEINQUIRYLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  purchaseInquiryCode: 'optional',
  lineNumber: 'select',
  allocationCategory: 'select',
  materialCode: 'optional',
  materialDescription: 'optional',
  materialSpecification: 'optional',
  inquiryUnit: 'select',
  inquiryQuantity: 'select',
  purchasePerUnit: 'select',
  quotedUnitPrice: 'optional',
  taxCode: 'optional',
  taxIncludedAmount: 'select',
  untaxedAmount: 'select',
  taxAmount: 'select',
  inquiryAmount: 'select',
  pricingDate: 'optional',
  grossWeight: 'optional',
  netWeight: 'optional',
  weightUnit: 'optional',
  volume: 'optional',
  volumeUnit: 'optional',
  profitCenterCode: 'optional',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type PurchaseInquiryLineField = keyof typeof PURCHASEINQUIRYLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PURCHASEINQUIRYLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'purchaseInquiryCode',
  'allocationCategory',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'inquiryUnit',
  'taxCode',
  'pricingDateStart',
  'pricingDateEnd',
  'weightUnit',
  'volumeUnit',
  'profitCenterCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof PurchaseInquiryLineQuery)[]

export type PurchaseInquiryLineQueryField =
  | (typeof PURCHASEINQUIRYLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'inquiryQuantity' | 'purchasePerUnit' | 'quotedUnitPrice' | 'taxIncludedAmount' | 'untaxedAmount' | 'taxAmount' | 'inquiryAmount' | 'grossWeight' | 'netWeight' | 'volume' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const PURCHASEINQUIRYLINE_QUERY_FIELDS: readonly PurchaseInquiryLineQueryField[] = [
  ...PURCHASEINQUIRYLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'inquiryQuantity',
  'purchasePerUnit',
  'quotedUnitPrice',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'inquiryAmount',
  'grossWeight',
  'netWeight',
  'volume',
  'isObsolete',
]

/**
 * PurchaseInquiryLine字段 i18n：index / PurchaseInquiryLineForm 统一入口
 */
export function usePurchaseInquiryLineI18n() {
  const ef = useEntityFieldI18n(PURCHASEINQUIRYLINE_ENTITY_SLUG)

  function ph(field: PurchaseInquiryLineField): string {
    return ef.placeholder(field, PURCHASEINQUIRYLINE_PLACEHOLDER[field])
  }

  function queryPh(field: PurchaseInquiryLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
