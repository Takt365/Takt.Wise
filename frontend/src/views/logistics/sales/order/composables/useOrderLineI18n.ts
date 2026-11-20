// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/sales/order/composables
// 文件名称：useOrderLineI18n.ts
// 功能描述：SalesOrderLine字段清单 + useSalesOrderLineI18n（字段名映射一次，文案由 entity.salesorderline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { SalesOrderLineQuery } from '@/types/logistics/sales/orderLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktSalesOrderLineI18nSeedData 一致的实体 slug */
export const SALESORDERLINE_ENTITY_SLUG = 'salesorderline'

/** entity.salesorderline._self 静态属性（导入组件 entity-i18n-key 等） */
export const SALESORDERLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(SALESORDERLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const SALESORDERLINE_LIST_FIELDS = [
  'salesOrderHeaderId',
  'salesOrderHeaderName',
  'salesOrderCode',
  'lineNumber',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'salesUnit',
  'orderQuantity',
  'pricingConditionCode',
  'pricingConditionLineNumber',
  'targetQuantity',
  'shippedQuantity',
  'salesPerUnit',
  'salesUnitPrice',
  'discountRate',
  'discountAmount',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'salesAmount',
  'grossWeight',
  'netWeight',
  'weightUnit',
  'volume',
  'volumeUnit',
  'profitCenterCode',
  'deliveryStatus',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const SALESORDERLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'salesOrderHeaderId',
  'salesOrderHeaderName',
  'salesOrderCode',
  'lineNumber',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'salesUnit',
  'orderQuantity',
  'pricingConditionCode',
  'pricingConditionLineNumber',
  'targetQuantity',
  'shippedQuantity',
  'salesPerUnit',
  'salesUnitPrice',
  'discountRate',
  'discountAmount',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'salesAmount',
  'grossWeight',
  'netWeight',
  'weightUnit',
  'volume',
  'volumeUnit',
  'profitCenterCode',
  'deliveryStatus',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const SALESORDERLINE_SUMMARY_SUM_FIELDS = [
  'orderQuantity',
  'targetQuantity',
  'shippedQuantity',
  'salesPerUnit',
  'salesUnitPrice',
  'discountRate',
  'discountAmount',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'salesAmount',
  'grossWeight',
  'netWeight',
  'volume',
  'deliveryStatus',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const SALESORDERLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  salesOrderCode: 'optional',
  lineNumber: 'select',
  materialCode: 'select',
  materialDescription: 'optional',
  materialSpecification: 'optional',
  salesUnit: 'select',
  orderQuantity: 'select',
  pricingConditionCode: 'optional',
  pricingConditionLineNumber: 'optional',
  targetQuantity: 'select',
  shippedQuantity: 'select',
  salesPerUnit: 'select',
  salesUnitPrice: 'select',
  discountRate: 'select',
  discountAmount: 'select',
  taxIncludedAmount: 'select',
  untaxedAmount: 'select',
  taxAmount: 'select',
  salesAmount: 'select',
  grossWeight: 'optional',
  netWeight: 'optional',
  weightUnit: 'optional',
  volume: 'optional',
  volumeUnit: 'optional',
  profitCenterCode: 'optional',
  deliveryStatus: 'select',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type SalesOrderLineField = keyof typeof SALESORDERLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const SALESORDERLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'salesOrderCode',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'salesUnit',
  'pricingConditionCode',
  'weightUnit',
  'volumeUnit',
  'profitCenterCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof SalesOrderLineQuery)[]

export type SalesOrderLineQueryField =
  | (typeof SALESORDERLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'pricingConditionLineNumber' | 'orderQuantity' | 'targetQuantity' | 'shippedQuantity' | 'salesPerUnit' | 'salesUnitPrice' | 'discountRate' | 'discountAmount' | 'taxIncludedAmount' | 'untaxedAmount' | 'taxAmount' | 'salesAmount' | 'grossWeight' | 'netWeight' | 'volume' | 'deliveryStatus' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const SALESORDERLINE_QUERY_FIELDS: readonly SalesOrderLineQueryField[] = [
  ...SALESORDERLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'pricingConditionLineNumber',
  'orderQuantity',
  'targetQuantity',
  'shippedQuantity',
  'salesPerUnit',
  'salesUnitPrice',
  'discountRate',
  'discountAmount',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'salesAmount',
  'grossWeight',
  'netWeight',
  'volume',
  'deliveryStatus',
  'isObsolete',
]

/**
 * SalesOrderLine字段 i18n：index / SalesOrderLineForm 统一入口
 */
export function useSalesOrderLineI18n() {
  const ef = useEntityFieldI18n(SALESORDERLINE_ENTITY_SLUG)

  function ph(field: SalesOrderLineField): string {
    return ef.placeholder(field, SALESORDERLINE_PLACEHOLDER[field])
  }

  function queryPh(field: SalesOrderLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
