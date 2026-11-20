// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/procurement/purchase-forecast/composables
// 文件名称：usePurchaseForecastI18n.ts
// 功能描述：采购预测实体字段清单 + usePurchaseForecastHeaderI18n（字段名映射一次，文案由 entity.purchaseforecastheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { PurchaseForecastHeaderQuery } from '@/types/logistics/procurement/purchaseForecastHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktPurchaseForecastHeaderI18nSeedData 一致的实体 slug */
export const PURCHASEFORECASTHEADER_ENTITY_SLUG = 'purchaseforecastheader'

/** entity.purchaseforecastheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const PURCHASEFORECASTHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(PURCHASEFORECASTHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PURCHASEFORECASTHEADER_LIST_FIELDS = [
  'purchaseForecastCode',
  'planDate',
  'sendDate',
  'sendVersionNo',
  'salesProduct',
  'productCategoryCode',
  'profitCenterCode',
  'modelCode',
  'materialCode',
  'materialDescription',
  'supplierCode',
  'supplierName1',
  'plannerGroupCode',
  'plannerGroupName',
  'totalQuantity',
  'totalAmount',
  'convertedQuantity',
  'convertedAmount',
  'plannedDeliveryTime',
  'minOrderQuantity',
  'planStatus',
  'convertedStatus',
  'planDescription',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PURCHASEFORECASTHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  numberingRuleCode: 'select',
  purchaseForecastCode: 'optional',
  planDate: 'select',
  sendDate: 'select',
  sendVersionNo: 'select',
  salesProduct: 'required',
  productCategoryCode: 'select',
  profitCenterCode: 'optional',
  modelCode: 'optional',
  materialCode: 'select',
  materialDescription: 'optional',
  supplierCode: 'optional',
  supplierName1: 'optional',
  plannerGroupCode: 'optional',
  plannerGroupName: 'optional',
  totalQuantity: 'select',
  totalAmount: 'select',
  convertedQuantity: 'select',
  convertedAmount: 'select',
  plannedDeliveryTime: 'optional',
  minOrderQuantity: 'optional',
  planStatus: 'select',
  convertedStatus: 'select',
  planDescription: 'optional',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type PurchaseForecastHeaderField = keyof typeof PURCHASEFORECASTHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PURCHASEFORECASTHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'purchaseForecastCode',
  'planDateStart',
  'planDateEnd',
  'sendDateStart',
  'sendDateEnd',
  'salesProduct',
  'productCategoryCode',
  'profitCenterCode',
  'modelCode',
  'materialCode',
  'materialDescription',
  'supplierCode',
  'supplierName1',
  'plannerGroupCode',
  'plannerGroupName',
  'planDescription',
  'initiatorId',
  'initiatedAtStart',
  'initiatedAtEnd',
  'approvedBy',
  'approvedAtStart',
  'approvedAtEnd',
  'flowInstanceId',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof PurchaseForecastHeaderQuery)[]

export type PurchaseForecastHeaderQueryField =
  | (typeof PURCHASEFORECASTHEADER_QUERY_STRING_FIELDS)[number]
  | 'sendVersionNo' | 'totalQuantity' | 'totalAmount' | 'convertedQuantity' | 'convertedAmount' | 'plannedDeliveryTime' | 'minOrderQuantity' | 'planStatus' | 'convertedStatus' | 'approvalStatus'

/** 高级查询抽屉全部字段（含数值） */
export const PURCHASEFORECASTHEADER_QUERY_FIELDS: readonly PurchaseForecastHeaderQueryField[] = [
  ...PURCHASEFORECASTHEADER_QUERY_STRING_FIELDS,
  'sendVersionNo',
  'totalQuantity',
  'totalAmount',
  'convertedQuantity',
  'convertedAmount',
  'plannedDeliveryTime',
  'minOrderQuantity',
  'planStatus',
  'convertedStatus',
  'approvalStatus',
]

/**
 * Takt采购预测实体字段 i18n：index / PurchaseForecastHeaderForm 统一入口
 */
export function usePurchaseForecastHeaderI18n() {
  const ef = useEntityFieldI18n(PURCHASEFORECASTHEADER_ENTITY_SLUG)

  function ph(field: PurchaseForecastHeaderField): string {
    return ef.placeholder(field, PURCHASEFORECASTHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: PurchaseForecastHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
