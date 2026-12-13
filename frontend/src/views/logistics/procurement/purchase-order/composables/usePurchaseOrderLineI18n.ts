// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/procurement/purchase-order/composables
// 文件名称：usePurchaseOrderLineI18n.ts
// 功能描述：PurchaseOrderLine字段清单 + usePurchaseOrderLineI18n（字段名映射一次，文案由 entity.purchaseorderline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { PurchaseOrderLineQuery } from '@/types/logistics/procurement/purchaseOrderLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktPurchaseOrderLineI18nSeedData 一致的实体 slug */
export const PURCHASEORDERLINE_ENTITY_SLUG = 'purchaseorderline'

/** entity.purchaseorderline._self 静态属性（导入组件 entity-i18n-key 等） */
export const PURCHASEORDERLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(PURCHASEORDERLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PURCHASEORDERLINE_LIST_FIELDS = [
  'purchaseOrderHeaderId',
  'purchaseOrderCode',
  'lineNumber',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'supplierMaterialCode',
  'purchaseUnit',
  'orderQuantity',
  'pricingConditionCode',
  'pricingConditionLineNumber',
  'purchaseRequestCode',
  'purchaseRequestLineNumber',
  'requiredArrivalDate',
  'actualArrivalDate',
  'plannedDeliveryTime',
  'minOrderQuantity',
  'receivedQuantity',
  'receivedAmount',
  'paidAmount',
  'purchasePerUnit',
  'purchaseUnitPrice',
  'taxCode',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'purchaseAmount',
  'pricingDate',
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
export const PURCHASEORDERLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'purchaseOrderHeaderId',
  'purchaseOrderCode',
  'lineNumber',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'supplierMaterialCode',
  'purchaseUnit',
  'orderQuantity',
  'pricingConditionCode',
  'pricingConditionLineNumber',
  'purchaseRequestCode',
  'purchaseRequestLineNumber',
  'requiredArrivalDate',
  'actualArrivalDate',
  'plannedDeliveryTime',
  'minOrderQuantity',
  'receivedQuantity',
  'receivedAmount',
  'paidAmount',
  'purchasePerUnit',
  'purchaseUnitPrice',
  'taxCode',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'purchaseAmount',
  'pricingDate',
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
export const PURCHASEORDERLINE_SUMMARY_SUM_FIELDS = [
  'orderQuantity',
  'pricingConditionLineNumber',
  'purchaseRequestLineNumber',
  'plannedDeliveryTime',
  'minOrderQuantity',
  'receivedQuantity',
  'receivedAmount',
  'paidAmount',
  'purchasePerUnit',
  'purchaseUnitPrice',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'purchaseAmount',
  'grossWeight',
  'netWeight',
  'volume',
  'deliveryStatus',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PURCHASEORDERLINE_PLACEHOLDER = {
  plantCode: 'optional',
  purchaseOrderCode: 'optional',
  lineNumber: 'select',
  materialCode: 'optional',
  materialDescription: 'optional',
  materialSpecification: 'optional',
  supplierMaterialCode: 'optional',
  purchaseUnit: 'select',
  orderQuantity: 'select',
  pricingConditionCode: 'optional',
  pricingConditionLineNumber: 'optional',
  purchaseRequestCode: 'optional',
  purchaseRequestLineNumber: 'optional',
  requiredArrivalDate: 'optional',
  actualArrivalDate: 'optional',
  plannedDeliveryTime: 'select',
  minOrderQuantity: 'select',
  receivedQuantity: 'select',
  receivedAmount: 'select',
  paidAmount: 'select',
  purchasePerUnit: 'select',
  purchaseUnitPrice: 'select',
  taxCode: 'optional',
  taxIncludedAmount: 'select',
  untaxedAmount: 'select',
  taxAmount: 'select',
  purchaseAmount: 'select',
  pricingDate: 'optional',
  grossWeight: 'optional',
  netWeight: 'optional',
  weightUnit: 'optional',
  volume: 'optional',
  volumeUnit: 'optional',
  profitCenterCode: 'optional',
  deliveryStatus: 'select',
  isObsolete: 'select',
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type PurchaseOrderLineField = keyof typeof PURCHASEORDERLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PURCHASEORDERLINE_QUERY_STRING_FIELDS = [
  'purchaseOrderCode',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'supplierMaterialCode',
  'purchaseUnit',
  'pricingConditionCode',
  'purchaseRequestCode',
  'requiredArrivalDateStart',
  'requiredArrivalDateEnd',
  'actualArrivalDateStart',
  'actualArrivalDateEnd',
  'taxCode',
  'pricingDateStart',
  'pricingDateEnd',
  'weightUnit',
  'volumeUnit',
  'profitCenterCode',
  'cultureCode',
  'extField',
  'remark',
  'createdAtStart',
  'createdAtEnd',
] as const satisfies readonly (keyof PurchaseOrderLineQuery)[]

export type PurchaseOrderLineQueryField =
  | (typeof PURCHASEORDERLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'orderQuantity' | 'pricingConditionLineNumber' | 'purchaseRequestLineNumber' | 'plannedDeliveryTime' | 'minOrderQuantity' | 'receivedQuantity' | 'receivedAmount' | 'paidAmount' | 'purchasePerUnit' | 'purchaseUnitPrice' | 'taxIncludedAmount' | 'untaxedAmount' | 'taxAmount' | 'purchaseAmount' | 'grossWeight' | 'netWeight' | 'volume' | 'deliveryStatus' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const PURCHASEORDERLINE_QUERY_FIELDS: readonly PurchaseOrderLineQueryField[] = [
  ...PURCHASEORDERLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'orderQuantity',
  'pricingConditionLineNumber',
  'purchaseRequestLineNumber',
  'plannedDeliveryTime',
  'minOrderQuantity',
  'receivedQuantity',
  'receivedAmount',
  'paidAmount',
  'purchasePerUnit',
  'purchaseUnitPrice',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'purchaseAmount',
  'grossWeight',
  'netWeight',
  'volume',
  'deliveryStatus',
  'isObsolete',
]

/**
 * PurchaseOrderLine字段 i18n：index / PurchaseOrderLineForm 统一入口
 */
export function usePurchaseOrderLineI18n() {
  const ef = useEntityFieldI18n(PURCHASEORDERLINE_ENTITY_SLUG)

  function ph(field: PurchaseOrderLineField): string {
    return ef.placeholder(field, PURCHASEORDERLINE_PLACEHOLDER[field])
  }

  function queryPh(field: PurchaseOrderLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
