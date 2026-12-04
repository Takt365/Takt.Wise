// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/sales/gross-profit/composables
// 文件名称：useGrossProfitI18n.ts
// 功能描述：销售毛利表 一行对应一个工厂、一个会计期间、一个成品物料字段清单 + useSalesGrossProfitI18n（字段名映射一次，文案由 entity.salesgrossprofit.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { SalesGrossProfitQuery } from '@/types/logistics/sales/grossProfit.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktSalesGrossProfitI18nSeedData 一致的实体 slug */
export const SALESGROSSPROFIT_ENTITY_SLUG = 'salesgrossprofit'

/** entity.salesgrossprofit._self 静态属性（导入组件 entity-i18n-key 等） */
export const SALESGROSSPROFIT_SELF_I18N_KEY = buildEntitySelfI18nKey(SALESGROSSPROFIT_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const SALESGROSSPROFIT_LIST_FIELDS = [
  'periodCode',
  'materialCode',
  'materialDescription',
  'modelCode',
  'materialType',
  'discontinuedStatus',
  'originalFobAmount',
  'originalCurrencyCode',
  'localFobAmount',
  'localCurrencyCode',
  'localMovingPrice',
  'priceUnit',
  'exchangeRate',
  'localGrossProfitAmount',
  'localGrossProfitRate',
  'originalFobLocalAmount',
  'originalGrossProfitAmount',
  'originalGrossProfitRate',
  'combinedGrossProfitAmount',
  'combinedGrossProfitRate',
  'previousGrossProfitAmount',
  'periodChangeAmount',
  'bomCost',
  'currentMonthFcQuantity',
  'remainingFcQuantity',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const SALESGROSSPROFIT_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  periodCode: 'required',
  materialCode: 'required',
  materialDescription: 'optional',
  modelCode: 'required',
  materialType: 'select',
  discontinuedStatus: 'select',
  originalFobAmount: 'select',
  originalCurrencyCode: 'select',
  localFobAmount: 'select',
  localCurrencyCode: 'select',
  localMovingPrice: 'select',
  priceUnit: 'select',
  exchangeRate: 'select',
  localGrossProfitAmount: 'select',
  localGrossProfitRate: 'select',
  originalFobLocalAmount: 'select',
  originalGrossProfitAmount: 'select',
  originalGrossProfitRate: 'select',
  combinedGrossProfitAmount: 'select',
  combinedGrossProfitRate: 'select',
  previousGrossProfitAmount: 'select',
  periodChangeAmount: 'select',
  bomCost: 'select',
  currentMonthFcQuantity: 'select',
  remainingFcQuantity: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type SalesGrossProfitField = keyof typeof SALESGROSSPROFIT_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const SALESGROSSPROFIT_QUERY_STRING_FIELDS = [
  'cultureCode',
  'periodCode',
  'materialCode',
  'materialDescription',
  'modelCode',
  'materialType',
  'discontinuedStatus',
  'originalCurrencyCode',
  'localCurrencyCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof SalesGrossProfitQuery)[]

export type SalesGrossProfitQueryField =
  | (typeof SALESGROSSPROFIT_QUERY_STRING_FIELDS)[number]
  | 'originalFobAmount' | 'localFobAmount' | 'localMovingPrice' | 'priceUnit' | 'exchangeRate' | 'localGrossProfitAmount' | 'localGrossProfitRate' | 'originalFobLocalAmount' | 'originalGrossProfitAmount' | 'originalGrossProfitRate' | 'combinedGrossProfitAmount' | 'combinedGrossProfitRate' | 'previousGrossProfitAmount' | 'periodChangeAmount' | 'bomCost' | 'currentMonthFcQuantity' | 'remainingFcQuantity'

/** 高级查询抽屉全部字段（含数值） */
export const SALESGROSSPROFIT_QUERY_FIELDS: readonly SalesGrossProfitQueryField[] = [
  ...SALESGROSSPROFIT_QUERY_STRING_FIELDS,
  'originalFobAmount',
  'localFobAmount',
  'localMovingPrice',
  'priceUnit',
  'exchangeRate',
  'localGrossProfitAmount',
  'localGrossProfitRate',
  'originalFobLocalAmount',
  'originalGrossProfitAmount',
  'originalGrossProfitRate',
  'combinedGrossProfitAmount',
  'combinedGrossProfitRate',
  'previousGrossProfitAmount',
  'periodChangeAmount',
  'bomCost',
  'currentMonthFcQuantity',
  'remainingFcQuantity',
]

/**
 * 销售毛利表 一行对应一个工厂、一个会计期间、一个成品物料字段 i18n：index / SalesGrossProfitForm 统一入口
 */
export function useSalesGrossProfitI18n() {
  const ef = useEntityFieldI18n(SALESGROSSPROFIT_ENTITY_SLUG)

  function ph(field: SalesGrossProfitField): string {
    return ef.placeholder(field, SALESGROSSPROFIT_PLACEHOLDER[field])
  }

  function queryPh(field: SalesGrossProfitQueryField, kind: EntityFieldPlaceholderKind): string {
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
