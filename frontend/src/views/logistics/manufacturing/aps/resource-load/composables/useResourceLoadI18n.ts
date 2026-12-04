// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/aps/resource-load/composables
// 文件名称：useResourceLoadI18n.ts
// 功能描述：APS 资源负载字段清单 + useApsResourceLoadI18n（字段名映射一次，文案由 entity.apsresourceload.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { ApsResourceLoadQuery } from '@/types/logistics/manufacturing/aps/resourceLoad.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktApsResourceLoadI18nSeedData 一致的实体 slug */
export const APSRESOURCELOAD_ENTITY_SLUG = 'apsresourceload'

/** entity.apsresourceload._self 静态属性（导入组件 entity-i18n-key 等） */
export const APSRESOURCELOAD_SELF_I18N_KEY = buildEntitySelfI18nKey(APSRESOURCELOAD_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const APSRESOURCELOAD_LIST_FIELDS = [
  'resourceLoadCode',
  'workCenterCode',
  'loadDate',
  'availableMinutes',
  'plannedMinutes',
  'loadPercent',
  'scheduleCode',
  'isOverload',
  'resourceLoadStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const APSRESOURCELOAD_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  resourceLoadCode: 'required',
  workCenterCode: 'select',
  loadDate: 'select',
  availableMinutes: 'select',
  plannedMinutes: 'select',
  loadPercent: 'select',
  scheduleCode: 'optional',
  isOverload: 'select',
  resourceLoadStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type ApsResourceLoadField = keyof typeof APSRESOURCELOAD_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const APSRESOURCELOAD_QUERY_STRING_FIELDS = [
  'cultureCode',
  'resourceLoadCode',
  'workCenterCode',
  'loadDateStart',
  'loadDateEnd',
  'scheduleCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof ApsResourceLoadQuery)[]

export type ApsResourceLoadQueryField =
  | (typeof APSRESOURCELOAD_QUERY_STRING_FIELDS)[number]
  | 'availableMinutes' | 'plannedMinutes' | 'loadPercent' | 'isOverload' | 'resourceLoadStatus'

/** 高级查询抽屉全部字段（含数值） */
export const APSRESOURCELOAD_QUERY_FIELDS: readonly ApsResourceLoadQueryField[] = [
  ...APSRESOURCELOAD_QUERY_STRING_FIELDS,
  'availableMinutes',
  'plannedMinutes',
  'loadPercent',
  'isOverload',
  'resourceLoadStatus',
]

/**
 * APS 资源负载字段 i18n：index / ApsResourceLoadForm 统一入口
 */
export function useApsResourceLoadI18n() {
  const ef = useEntityFieldI18n(APSRESOURCELOAD_ENTITY_SLUG)

  function ph(field: ApsResourceLoadField): string {
    return ef.placeholder(field, APSRESOURCELOAD_PLACEHOLDER[field])
  }

  function queryPh(field: ApsResourceLoadQueryField, kind: EntityFieldPlaceholderKind): string {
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
