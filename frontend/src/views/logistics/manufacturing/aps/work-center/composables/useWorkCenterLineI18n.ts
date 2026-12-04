// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/aps/work-center/composables
// 文件名称：useWorkCenterLineI18n.ts
// 功能描述：WorkCenterLine字段清单 + useWorkCenterLineI18n（字段名映射一次，文案由 entity.workcenterline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { WorkCenterLineQuery } from '@/types/logistics/manufacturing/aps/workCenterLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktWorkCenterLineI18nSeedData 一致的实体 slug */
export const WORKCENTERLINE_ENTITY_SLUG = 'workcenterline'

/** entity.workcenterline._self 静态属性（导入组件 entity-i18n-key 等） */
export const WORKCENTERLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(WORKCENTERLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const WORKCENTERLINE_LIST_FIELDS = [
  'workCenterHeaderId',
  'workCenterCode',
  'resourceCode',
  'resourceName',
  'resourceType',
  'parallelCapacity',
  'efficiencyRate',
  'resourceStatus',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const WORKCENTERLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'workCenterHeaderId',
  'workCenterCode',
  'resourceCode',
  'resourceName',
  'resourceType',
  'parallelCapacity',
  'efficiencyRate',
  'resourceStatus',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const WORKCENTERLINE_SUMMARY_SUM_FIELDS = [
  'resourceType',
  'parallelCapacity',
  'efficiencyRate',
  'resourceStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const WORKCENTERLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  workCenterCode: 'select',
  numberingRuleCode: 'select',
  resourceCode: 'optional',
  resourceName: 'required',
  resourceType: 'select',
  parallelCapacity: 'select',
  efficiencyRate: 'select',
  resourceStatus: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type WorkCenterLineField = keyof typeof WORKCENTERLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const WORKCENTERLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'workCenterCode',
  'resourceCode',
  'resourceName',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof WorkCenterLineQuery)[]

export type WorkCenterLineQueryField =
  | (typeof WORKCENTERLINE_QUERY_STRING_FIELDS)[number]
  | 'resourceType' | 'parallelCapacity' | 'efficiencyRate' | 'resourceStatus'

/** 高级查询抽屉全部字段（含数值） */
export const WORKCENTERLINE_QUERY_FIELDS: readonly WorkCenterLineQueryField[] = [
  ...WORKCENTERLINE_QUERY_STRING_FIELDS,
  'resourceType',
  'parallelCapacity',
  'efficiencyRate',
  'resourceStatus',
]

/**
 * WorkCenterLine字段 i18n：index / WorkCenterLineForm 统一入口
 */
export function useWorkCenterLineI18n() {
  const ef = useEntityFieldI18n(WORKCENTERLINE_ENTITY_SLUG)

  function ph(field: WorkCenterLineField): string {
    return ef.placeholder(field, WORKCENTERLINE_PLACEHOLDER[field])
  }

  function queryPh(field: WorkCenterLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
