// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/human-resource/attendance/trip/composables
// 文件名称：useTripI18n.ts
// 功能描述：出差申请主表字段清单 + useTripHeaderI18n（字段名映射一次，文案由 entity.tripheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { TripHeaderQuery } from '@/types/human-resource/attendance/tripHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktTripHeaderI18nSeedData 一致的实体 slug */
export const TRIPHEADER_ENTITY_SLUG = 'tripheader'

/** entity.tripheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const TRIPHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(TRIPHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const TRIPHEADER_LIST_FIELDS = [
  'tripCode',
  'deptId',
  'deptName',
  'tripType',
  'destination',
  'startDate',
  'endDate',
  'plannedDays',
  'totalEmployees',
  'reason',
  'handlingBy',
  'handlingByName',
  'handlingAt',
  'handlingComment',
  'tripStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const TRIPHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  numberingRuleCode: 'select',
  tripCode: 'optional',
  deptId: 'select',
  deptName: 'optional',
  tripType: 'select',
  destination: 'required',
  startDate: 'select',
  endDate: 'select',
  plannedDays: 'select',
  totalEmployees: 'select',
  reason: 'required',
  handlingBy: 'select',
  handlingByName: 'optional',
  handlingAt: 'optional',
  handlingComment: 'optional',
  tripStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type TripHeaderField = keyof typeof TRIPHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const TRIPHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'tripCode',
  'deptId',
  'deptName',
  'destination',
  'startDateStart',
  'startDateEnd',
  'endDateStart',
  'endDateEnd',
  'reason',
  'handlingBy',
  'handlingByName',
  'handlingAtStart',
  'handlingAtEnd',
  'handlingComment',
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
] as const satisfies readonly (keyof TripHeaderQuery)[]

export type TripHeaderQueryField =
  | (typeof TRIPHEADER_QUERY_STRING_FIELDS)[number]
  | 'tripType' | 'plannedDays' | 'totalEmployees' | 'tripStatus' | 'approvalStatus'

/** 高级查询抽屉全部字段（含数值） */
export const TRIPHEADER_QUERY_FIELDS: readonly TripHeaderQueryField[] = [
  ...TRIPHEADER_QUERY_STRING_FIELDS,
  'tripType',
  'plannedDays',
  'totalEmployees',
  'tripStatus',
  'approvalStatus',
]

/**
 * 出差申请主表字段 i18n：index / TripHeaderForm 统一入口
 */
export function useTripHeaderI18n() {
  const ef = useEntityFieldI18n(TRIPHEADER_ENTITY_SLUG)

  function ph(field: TripHeaderField): string {
    return ef.placeholder(field, TRIPHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: TripHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
