// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mrp/production-plan/composables
// 文件名称：useProductionPlanHeaderI18n.ts
// 功能描述：生产计划实体字段清单 + useProductionPlanHeaderI18n（字段名映射一次，文案由 entity.productionplanheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { ProductionPlanHeaderQuery } from '@/types/logistics/manufacturing/mrp/productionPlanHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktProductionPlanHeaderI18nSeedData 一致的实体 slug */
export const PRODUCTIONPLAN_ENTITY_SLUG = 'productionplanheader'

/** entity.productionplanheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const PRODUCTIONPLAN_SELF_I18N_KEY = buildEntitySelfI18nKey(PRODUCTIONPLAN_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PRODUCTIONPLAN_LIST_FIELDS = [
  'productionPlanCode',
  'materialRequirementsPlanningHeaderId',
  'materialRequirementsPlanningCode',
  'salesForecastHeaderId',
  'salesForecastCode',
  'planDate',
  'planPeriodStart',
  'planPeriodEnd',
  'plannerGroupCode',
  'planBy',
  'totalQuantity',
  'totalAmount',
  'convertedQuantity',
  'convertedAmount',
  'plannedProductionTime',
  'minOrderQuantity',
  'planStatus',
  'convertedStatus',
  'planDescription',
  'remark',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PRODUCTIONPLAN_PLACEHOLDER = {
  plannedProductionTime: 'optional',
  minOrderQuantity: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type ProductionPlanHeaderField = keyof typeof PRODUCTIONPLAN_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PRODUCTIONPLAN_QUERY_STRING_FIELDS = [

] as const satisfies readonly (keyof ProductionPlanHeaderQuery)[]

export type ProductionPlanHeaderQueryField =
  | (typeof PRODUCTIONPLAN_QUERY_STRING_FIELDS)[number]
  | 'plannedProductionTime'
  | 'minOrderQuantity'

/** 高级查询抽屉全部字段（含数值） */
export const PRODUCTIONPLAN_QUERY_FIELDS: readonly ProductionPlanHeaderQueryField[] = [
  ...PRODUCTIONPLAN_QUERY_STRING_FIELDS,
  'plannedProductionTime',
  'minOrderQuantity',
]

/**
 * Takt生产计划实体字段 i18n：index / production-plan-form 统一入口
 */
export function useProductionPlanHeaderI18n() {
  const ef = useEntityFieldI18n(PRODUCTIONPLAN_ENTITY_SLUG)

  function ph(field: ProductionPlanHeaderField): string {
    return ef.placeholder(field, PRODUCTIONPLAN_PLACEHOLDER[field])
  }

  function queryPh(field: ProductionPlanHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
