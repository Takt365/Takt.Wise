// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mds/sales-forecast/composables
// 文件名称：useSalesForecastLineI18n.ts
// 功能描述：SalesForecastLine字段清单 + useSalesForecastLineI18n（字段名映射一次，文案由 entity.salesforecastline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { SalesForecastLineQuery } from '@/types/logistics/manufacturing/mds/salesForecastLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktSalesForecastLineI18nSeedData 一致的实体 slug */
export const SALESFORECASTLINE_ENTITY_SLUG = 'salesforecastline'

/** entity.salesforecastline._self 静态属性（导入组件 entity-i18n-key 等） */
export const SALESFORECASTLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(SALESFORECASTLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const SALESFORECASTLINE_LIST_FIELDS = [
  'salesForecastHeaderId',
  'salesForecastCode',
  'lineNumber',
  'fiscalYear',
  'planMonth',
  'versionNo',
  'planQuantity',
  'planQuantityDelta',
  'convertedQuantity',
  'estimatedUnitPrice',
  'estimatedAmount',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const SALESFORECASTLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'salesForecastHeaderId',
  'salesForecastCode',
  'lineNumber',
  'fiscalYear',
  'planMonth',
  'versionNo',
  'planQuantity',
  'planQuantityDelta',
  'convertedQuantity',
  'estimatedUnitPrice',
  'estimatedAmount',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const SALESFORECASTLINE_SUMMARY_SUM_FIELDS = [
  'planMonth',
  'versionNo',
  'planQuantity',
  'planQuantityDelta',
  'convertedQuantity',
  'estimatedUnitPrice',
  'estimatedAmount',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const SALESFORECASTLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  salesForecastCode: 'optional',
  lineNumber: 'select',
  fiscalYear: 'select',
  planMonth: 'select',
  versionNo: 'select',
  planQuantity: 'select',
  planQuantityDelta: 'select',
  convertedQuantity: 'select',
  estimatedUnitPrice: 'select',
  estimatedAmount: 'select',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type SalesForecastLineField = keyof typeof SALESFORECASTLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const SALESFORECASTLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'salesForecastCode',
  'fiscalYear',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof SalesForecastLineQuery)[]

export type SalesForecastLineQueryField =
  | (typeof SALESFORECASTLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'planMonth' | 'versionNo' | 'planQuantity' | 'planQuantityDelta' | 'convertedQuantity' | 'estimatedUnitPrice' | 'estimatedAmount' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const SALESFORECASTLINE_QUERY_FIELDS: readonly SalesForecastLineQueryField[] = [
  ...SALESFORECASTLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'planMonth',
  'versionNo',
  'planQuantity',
  'planQuantityDelta',
  'convertedQuantity',
  'estimatedUnitPrice',
  'estimatedAmount',
  'isObsolete',
]

/**
 * SalesForecastLine字段 i18n：index / SalesForecastLineForm 统一入口
 */
export function useSalesForecastLineI18n() {
  const ef = useEntityFieldI18n(SALESFORECASTLINE_ENTITY_SLUG)

  function ph(field: SalesForecastLineField): string {
    return ef.placeholder(field, SALESFORECASTLINE_PLACEHOLDER[field])
  }

  function queryPh(field: SalesForecastLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
