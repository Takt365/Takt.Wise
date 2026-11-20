// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/materials/material-valuation/composables
// 文件名称：useMaterialValuationI18n.ts
// 功能描述：物料评估实体 <para>业务唯一键字段清单 + useMaterialValuationI18n（字段名映射一次，文案由 entity.materialvaluation.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MaterialValuationQuery } from '@/types/logistics/materials/materialValuation.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMaterialValuationI18nSeedData 一致的实体 slug */
export const MATERIALVALUATION_ENTITY_SLUG = 'materialvaluation'

/** entity.materialvaluation._self 静态属性（导入组件 entity-i18n-key 等） */
export const MATERIALVALUATION_SELF_I18N_KEY = buildEntitySelfI18nKey(MATERIALVALUATION_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MATERIALVALUATION_LIST_FIELDS = [
  'periodCode',
  'materialCode',
  'materialDescription',
  'totalStock',
  'totalValue',
  'priceControl',
  'movingAveragePrice',
  'standardPrice',
  'priceUnit',
  'currencyCode',
  'valuationCategory',
  'priorPeriodTotalStock',
  'priorPeriodTotalValue',
  'priorPeriodPriceControl',
  'priorPeriodMovingAveragePrice',
  'priorPeriodStandardPrice',
  'priorPeriodPriceUnit',
  'priorPeriodValuationCategory',
  'priorYearTotalStock',
  'priorYearTotalValue',
  'priorYearPriceControl',
  'priorYearMovingAveragePrice',
  'priorYearStandardPrice',
  'priorYearPriceUnit',
  'priorYearValuationCategory',
  'lastPriceChangeDate',
  'productCostingCode',
  'costEstimateCode',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MATERIALVALUATION_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  periodCode: 'required',
  materialCode: 'select',
  materialDescription: 'optional',
  totalStock: 'select',
  totalValue: 'select',
  priceControl: 'select',
  movingAveragePrice: 'select',
  standardPrice: 'select',
  priceUnit: 'select',
  currencyCode: 'select',
  valuationCategory: 'select',
  priorPeriodTotalStock: 'select',
  priorPeriodTotalValue: 'select',
  priorPeriodPriceControl: 'optional',
  priorPeriodMovingAveragePrice: 'select',
  priorPeriodStandardPrice: 'select',
  priorPeriodPriceUnit: 'select',
  priorPeriodValuationCategory: 'optional',
  priorYearTotalStock: 'select',
  priorYearTotalValue: 'select',
  priorYearPriceControl: 'optional',
  priorYearMovingAveragePrice: 'select',
  priorYearStandardPrice: 'select',
  priorYearPriceUnit: 'select',
  priorYearValuationCategory: 'optional',
  lastPriceChangeDate: 'optional',
  productCostingCode: 'optional',
  costEstimateCode: 'optional',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MaterialValuationField = keyof typeof MATERIALVALUATION_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MATERIALVALUATION_QUERY_STRING_FIELDS = [
  'cultureCode',
  'periodCode',
  'materialCode',
  'materialDescription',
  'priceControl',
  'currencyCode',
  'valuationCategory',
  'priorPeriodPriceControl',
  'priorPeriodValuationCategory',
  'priorYearPriceControl',
  'priorYearValuationCategory',
  'lastPriceChangeDateStart',
  'lastPriceChangeDateEnd',
  'productCostingCode',
  'costEstimateCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MaterialValuationQuery)[]

export type MaterialValuationQueryField =
  | (typeof MATERIALVALUATION_QUERY_STRING_FIELDS)[number]
  | 'totalStock' | 'totalValue' | 'movingAveragePrice' | 'standardPrice' | 'priceUnit' | 'priorPeriodTotalStock' | 'priorPeriodTotalValue' | 'priorPeriodMovingAveragePrice' | 'priorPeriodStandardPrice' | 'priorPeriodPriceUnit' | 'priorYearTotalStock' | 'priorYearTotalValue' | 'priorYearMovingAveragePrice' | 'priorYearStandardPrice' | 'priorYearPriceUnit'

/** 高级查询抽屉全部字段（含数值） */
export const MATERIALVALUATION_QUERY_FIELDS: readonly MaterialValuationQueryField[] = [
  ...MATERIALVALUATION_QUERY_STRING_FIELDS,
  'totalStock',
  'totalValue',
  'movingAveragePrice',
  'standardPrice',
  'priceUnit',
  'priorPeriodTotalStock',
  'priorPeriodTotalValue',
  'priorPeriodMovingAveragePrice',
  'priorPeriodStandardPrice',
  'priorPeriodPriceUnit',
  'priorYearTotalStock',
  'priorYearTotalValue',
  'priorYearMovingAveragePrice',
  'priorYearStandardPrice',
  'priorYearPriceUnit',
]

/**
 * 物料评估实体 <para>业务唯一键字段 i18n：index / MaterialValuationForm 统一入口
 */
export function useMaterialValuationI18n() {
  const ef = useEntityFieldI18n(MATERIALVALUATION_ENTITY_SLUG)

  function ph(field: MaterialValuationField): string {
    return ef.placeholder(field, MATERIALVALUATION_PLACEHOLDER[field])
  }

  function queryPh(field: MaterialValuationQueryField, kind: EntityFieldPlaceholderKind): string {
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
