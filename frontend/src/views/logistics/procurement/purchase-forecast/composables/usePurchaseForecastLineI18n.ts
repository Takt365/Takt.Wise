// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/procurement/purchase-forecast/composables
// 文件名称：usePurchaseForecastLineI18n.ts
// 功能描述：PurchaseForecastLine字段清单 + usePurchaseForecastLineI18n（字段名映射一次，文案由 entity.purchaseforecastline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { PurchaseForecastLineQuery } from '@/types/logistics/procurement/purchaseForecastLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktPurchaseForecastLineI18nSeedData 一致的实体 slug */
export const PURCHASEFORECASTLINE_ENTITY_SLUG = 'purchaseforecastline'

/** entity.purchaseforecastline._self 静态属性（导入组件 entity-i18n-key 等） */
export const PURCHASEFORECASTLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(PURCHASEFORECASTLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PURCHASEFORECASTLINE_LIST_FIELDS = [
  'purchaseForecastHeaderId',
  'purchaseForecastCode',
  'lineNumber',
  'fiscalYear',
  'planMonth',
  'planQuantity001',
  'planQuantity002',
  'planQuantityDelta',
  'convertedQuantity',
  'estimatedUnitPrice',
  'estimatedAmount',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const PURCHASEFORECASTLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'purchaseForecastHeaderId',
  'purchaseForecastCode',
  'lineNumber',
  'fiscalYear',
  'planMonth',
  'planQuantity001',
  'planQuantity002',
  'planQuantityDelta',
  'convertedQuantity',
  'estimatedUnitPrice',
  'estimatedAmount',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const PURCHASEFORECASTLINE_SUMMARY_SUM_FIELDS = [
  'planMonth',
  'planQuantity001',
  'planQuantity002',
  'planQuantityDelta',
  'convertedQuantity',
  'estimatedUnitPrice',
  'estimatedAmount',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PURCHASEFORECASTLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  purchaseForecastCode: 'optional',
  lineNumber: 'select',
  fiscalYear: 'select',
  planMonth: 'select',
  planQuantity001: 'select',
  planQuantity002: 'select',
  planQuantityDelta: 'select',
  convertedQuantity: 'select',
  estimatedUnitPrice: 'select',
  estimatedAmount: 'select',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type PurchaseForecastLineField = keyof typeof PURCHASEFORECASTLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PURCHASEFORECASTLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'purchaseForecastCode',
  'fiscalYear',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof PurchaseForecastLineQuery)[]

export type PurchaseForecastLineQueryField =
  | (typeof PURCHASEFORECASTLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'planMonth' | 'planQuantity001' | 'planQuantity002' | 'planQuantityDelta' | 'convertedQuantity' | 'estimatedUnitPrice' | 'estimatedAmount' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const PURCHASEFORECASTLINE_QUERY_FIELDS: readonly PurchaseForecastLineQueryField[] = [
  ...PURCHASEFORECASTLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'planMonth',
  'planQuantity001',
  'planQuantity002',
  'planQuantityDelta',
  'convertedQuantity',
  'estimatedUnitPrice',
  'estimatedAmount',
  'isObsolete',
]

/**
 * PurchaseForecastLine字段 i18n：index / PurchaseForecastLineForm 统一入口
 */
export function usePurchaseForecastLineI18n() {
  const ef = useEntityFieldI18n(PURCHASEFORECASTLINE_ENTITY_SLUG)

  function ph(field: PurchaseForecastLineField): string {
    return ef.placeholder(field, PURCHASEFORECASTLINE_PLACEHOLDER[field])
  }

  function queryPh(field: PurchaseForecastLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
