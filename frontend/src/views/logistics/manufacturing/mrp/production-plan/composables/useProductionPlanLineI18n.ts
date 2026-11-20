// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mrp/production-plan/composables
// 文件名称：useProductionPlanLineI18n.ts
// 功能描述：ProductionPlanLine字段清单 + useProductionPlanLineI18n（字段名映射一次，文案由 entity.productionplanline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { ProductionPlanLineQuery } from '@/types/logistics/manufacturing/mrp/productionPlanLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktProductionPlanLineI18nSeedData 一致的实体 slug */
export const PRODUCTIONPLANITEM_ENTITY_SLUG = 'productionplanline'

/** entity.productionplanline._self 静态属性（导入组件 entity-i18n-key 等） */
export const PRODUCTIONPLANITEM_SELF_I18N_KEY = buildEntitySelfI18nKey(PRODUCTIONPLANITEM_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const PRODUCTIONPLANITEM_LIST_FIELDS = [
  'productionPlanCode',
  'lineNumber',
  'salesForecastHeaderId',
  'salesForecastCode',
  'salesForecastLineNumber',
  'materialRequirementsPlanningLineId',
  'materialCode',
  'plannedBatch',
  'materialDescription',
  'materialSpecification',
  'modelCode',
  'modelName',
  'planUnit',
  'planQuantity',
  'plannedStartDate',
  'plannedEndDate',
  'convertedQuantity',
  'estimatedUnitCost',
  'estimatedAmount',
  'isObsolete',
  'remark',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const PRODUCTIONPLANITEM_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'productionPlanCode',
  'lineNumber',
  'salesForecastHeaderId',
  'salesForecastCode',
  'salesForecastLineNumber',
  'materialRequirementsPlanningLineId',
  'materialCode',
  'plannedBatch',
  'materialDescription',
  'materialSpecification',
  'modelCode',
  'modelName',
  'planUnit',
  'planQuantity',
  'plannedStartDate',
  'plannedEndDate',
  'convertedQuantity',
  'estimatedUnitCost',
  'estimatedAmount',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const PRODUCTIONPLANITEM_SUMMARY_SUM_FIELDS = [
  'salesForecastLineNumber',
  'planQuantity',
  'convertedQuantity',
  'estimatedUnitCost',
  'estimatedAmount',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const PRODUCTIONPLANITEM_PLACEHOLDER = {

} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type ProductionPlanLineField = keyof typeof PRODUCTIONPLANITEM_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const PRODUCTIONPLANITEM_QUERY_STRING_FIELDS = [

] as const satisfies readonly (keyof ProductionPlanLineQuery)[]

export type ProductionPlanLineQueryField = (typeof PRODUCTIONPLANITEM_QUERY_STRING_FIELDS)[number]

/** 高级查询抽屉全部字段（含数值） */
export const PRODUCTIONPLANITEM_QUERY_FIELDS: readonly ProductionPlanLineQueryField[] = [...PRODUCTIONPLANITEM_QUERY_STRING_FIELDS]

/**
 * ProductionPlanLine字段 i18n：index / production-plan-item-form 统一入口
 */
export function useProductionPlanLineI18n() {
  const ef = useEntityFieldI18n(PRODUCTIONPLANITEM_ENTITY_SLUG)

  function ph(field: ProductionPlanLineField): string {
    return ef.placeholder(field, PRODUCTIONPLANITEM_PLACEHOLDER[field])
  }

  function queryPh(field: ProductionPlanLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
