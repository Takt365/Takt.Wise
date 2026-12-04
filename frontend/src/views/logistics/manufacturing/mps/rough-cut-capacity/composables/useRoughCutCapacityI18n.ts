// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mps/rough-cut-capacity/composables
// 文件名称：useRoughCutCapacityI18n.ts
// 功能描述：MPS 粗能力计划字段清单 + useMpsRoughCutCapacityI18n（字段名映射一次，文案由 entity.mpsroughcutcapacity.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MpsRoughCutCapacityQuery } from '@/types/logistics/manufacturing/mps/roughCutCapacity.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMpsRoughCutCapacityI18nSeedData 一致的实体 slug */
export const MPSROUGHCUTCAPACITY_ENTITY_SLUG = 'mpsroughcutcapacity'

/** entity.mpsroughcutcapacity._self 静态属性（导入组件 entity-i18n-key 等） */
export const MPSROUGHCUTCAPACITY_SELF_I18N_KEY = buildEntitySelfI18nKey(MPSROUGHCUTCAPACITY_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MPSROUGHCUTCAPACITY_LIST_FIELDS = [
  'roughCutCapacityCode',
  'mpsCode',
  'workCenterCode',
  'bucketStart',
  'bucketEnd',
  'requiredMinutes',
  'availableMinutes',
  'loadPercent',
  'isOverload',
  'roughCutCapacityStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MPSROUGHCUTCAPACITY_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  roughCutCapacityCode: 'required',
  mpsCode: 'select',
  workCenterCode: 'select',
  bucketStart: 'select',
  bucketEnd: 'select',
  requiredMinutes: 'select',
  availableMinutes: 'select',
  loadPercent: 'select',
  isOverload: 'select',
  roughCutCapacityStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MpsRoughCutCapacityField = keyof typeof MPSROUGHCUTCAPACITY_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MPSROUGHCUTCAPACITY_QUERY_STRING_FIELDS = [
  'cultureCode',
  'roughCutCapacityCode',
  'mpsCode',
  'workCenterCode',
  'bucketStartStart',
  'bucketStartEnd',
  'bucketEndStart',
  'bucketEndEnd',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MpsRoughCutCapacityQuery)[]

export type MpsRoughCutCapacityQueryField =
  | (typeof MPSROUGHCUTCAPACITY_QUERY_STRING_FIELDS)[number]
  | 'requiredMinutes' | 'availableMinutes' | 'loadPercent' | 'isOverload' | 'roughCutCapacityStatus'

/** 高级查询抽屉全部字段（含数值） */
export const MPSROUGHCUTCAPACITY_QUERY_FIELDS: readonly MpsRoughCutCapacityQueryField[] = [
  ...MPSROUGHCUTCAPACITY_QUERY_STRING_FIELDS,
  'requiredMinutes',
  'availableMinutes',
  'loadPercent',
  'isOverload',
  'roughCutCapacityStatus',
]

/**
 * MPS 粗能力计划字段 i18n：index / MpsRoughCutCapacityForm 统一入口
 */
export function useMpsRoughCutCapacityI18n() {
  const ef = useEntityFieldI18n(MPSROUGHCUTCAPACITY_ENTITY_SLUG)

  function ph(field: MpsRoughCutCapacityField): string {
    return ef.placeholder(field, MPSROUGHCUTCAPACITY_PLACEHOLDER[field])
  }

  function queryPh(field: MpsRoughCutCapacityQueryField, kind: EntityFieldPlaceholderKind): string {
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
