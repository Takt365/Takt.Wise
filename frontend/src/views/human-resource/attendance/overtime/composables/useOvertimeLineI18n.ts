// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/human-resource/attendance/overtimeHeader/composables
// 文件名称：useOvertimeLineI18n.ts
// 功能描述：OvertimeLine字段清单 + useOvertimeLineI18n（字段名映射一次，文案由 entity.overtimeline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { OvertimeLineQuery } from '@/types/human-resource/attendance/overtimeLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktOvertimeLineI18nSeedData 一致的实体 slug */
export const OVERTIMEITEM_ENTITY_SLUG = 'overtimeline'

/** entity.overtimeline._self 静态属性（导入组件 entity-i18n-key 等） */
export const OVERTIMEITEM_SELF_I18N_KEY = buildEntitySelfI18nKey(OVERTIMEITEM_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const OVERTIMEITEM_LIST_FIELDS = [
  'overtimeHeaderId',
  'overtimeHeaderName',
  'lineNumber',
  'employeeHeaderId',
  'employeeName',
  'plannedHours',
  'actualStartTime',
  'actualEndTime',
  'actualHours',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const OVERTIMEITEM_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'overtimeHeaderId',
  'overtimeHeaderName',
  'lineNumber',
  'employeeHeaderId',
  'employeeName',
  'plannedHours',
  'actualStartTime',
  'actualEndTime',
  'actualHours',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const OVERTIMEITEM_SUMMARY_SUM_FIELDS = [
  'plannedHours',
  'actualHours',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const OVERTIMEITEM_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  lineNumber: 'select',
  employeeHeaderId: 'select',
  employeeName: 'required',
  plannedHours: 'select',
  actualStartTime: 'optional',
  actualEndTime: 'optional',
  actualHours: 'optional',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type OvertimeLineField = keyof typeof OVERTIMEITEM_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const OVERTIMEITEM_QUERY_STRING_FIELDS = [
  'employeeHeaderId',
  'employeeName',
  'actualStartTimeStart',
  'actualStartTimeEnd',
  'actualEndTimeStart',
  'actualEndTimeEnd',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof OvertimeLineQuery)[]

export type OvertimeLineQueryField =
  | (typeof OVERTIMEITEM_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'plannedHours' | 'actualHours' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const OVERTIMEITEM_QUERY_FIELDS: readonly OvertimeLineQueryField[] = [
  ...OVERTIMEITEM_QUERY_STRING_FIELDS,
  'lineNumber',
  'plannedHours',
  'actualHours',
  'isObsolete',
]

/**
 * OvertimeLine字段 i18n：index / overtimeHeader-item-form 统一入口
 */
export function useOvertimeLineI18n() {
  const ef = useEntityFieldI18n(OVERTIMEITEM_ENTITY_SLUG)

  function ph(field: OvertimeLineField): string {
    return ef.placeholder(field, OVERTIMEITEM_PLACEHOLDER[field])
  }

  function queryPh(field: OvertimeLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
