// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/procurement/purchase-order/composables
// 文件名称：usePurchaseOrderI18n.ts
// 功能描述：采购订单实体字段清单 + usePurchaseOrderHeaderI18n（字段名映射一次，文案由 entity.purchaseorderheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { PurchaseOrderHeaderQuery } from '@/types/logistics/procurement/purchaseOrderHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktPurchaseOrderHeaderI18nSeedData 一致的实体 slug */
export const PURCHASEORDERHEADER_ENTITY_SLUG = 'purchaseorderheader'

/** entity.purchaseorderheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const PURCHASEORDERHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(PURCHASEORDERHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PURCHASEORDERHEADER_LIST_FIELDS = [
  'purchaseOrderCode',
  'supplierCode',
  'supplierName1',
  'orderDate',
  'purchaseGroup',
  'purchaseOrderType',
  'paymentTerms',
  'pricingProcedure',
  'totalQuantity',
  'totalAmount',
  'discountAmount',
  'currencyCode',
  'exchangeRate',
  'taxCode',
  'taxRate',
  'taxAmount',
  'actualAmount',
  'paymentMethod',
  'deliveryMethod',
  'deliveryAddress',
  'orderStatus',
  'deliveryStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PURCHASEORDERHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  numberingRuleCode: 'select',
  purchaseOrderCode: 'optional',
  supplierCode: 'select',
  supplierName1: 'optional',
  orderDate: 'select',
  purchaseGroup: 'optional',
  purchaseOrderType: 'optional',
  paymentTerms: 'optional',
  pricingProcedure: 'optional',
  totalQuantity: 'select',
  totalAmount: 'select',
  discountAmount: 'select',
  currencyCode: 'select',
  exchangeRate: 'select',
  taxCode: 'optional',
  taxRate: 'select',
  taxAmount: 'select',
  actualAmount: 'select',
  paymentMethod: 'select',
  deliveryMethod: 'select',
  deliveryAddress: 'optional',
  orderStatus: 'select',
  deliveryStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type PurchaseOrderHeaderField = keyof typeof PURCHASEORDERHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PURCHASEORDERHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'purchaseOrderCode',
  'supplierCode',
  'supplierName1',
  'orderDateStart',
  'orderDateEnd',
  'purchaseGroup',
  'purchaseOrderType',
  'paymentTerms',
  'pricingProcedure',
  'currencyCode',
  'taxCode',
  'deliveryAddress',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof PurchaseOrderHeaderQuery)[]

export type PurchaseOrderHeaderQueryField =
  | (typeof PURCHASEORDERHEADER_QUERY_STRING_FIELDS)[number]
  | 'totalQuantity' | 'totalAmount' | 'discountAmount' | 'exchangeRate' | 'taxRate' | 'taxAmount' | 'actualAmount' | 'paymentMethod' | 'deliveryMethod' | 'orderStatus' | 'deliveryStatus'

/** 高级查询抽屉全部字段（含数值） */
export const PURCHASEORDERHEADER_QUERY_FIELDS: readonly PurchaseOrderHeaderQueryField[] = [
  ...PURCHASEORDERHEADER_QUERY_STRING_FIELDS,
  'totalQuantity',
  'totalAmount',
  'discountAmount',
  'exchangeRate',
  'taxRate',
  'taxAmount',
  'actualAmount',
  'paymentMethod',
  'deliveryMethod',
  'orderStatus',
  'deliveryStatus',
]

/**
 * Takt采购订单实体字段 i18n：index / PurchaseOrderHeaderForm 统一入口
 */
export function usePurchaseOrderHeaderI18n() {
  const ef = useEntityFieldI18n(PURCHASEORDERHEADER_ENTITY_SLUG)

  function ph(field: PurchaseOrderHeaderField): string {
    return ef.placeholder(field, PURCHASEORDERHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: PurchaseOrderHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
