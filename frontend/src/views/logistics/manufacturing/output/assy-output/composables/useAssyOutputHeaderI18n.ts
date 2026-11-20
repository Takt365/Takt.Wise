// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/output/assy-output/composables
// 文件名称：useAssyOutputHeaderI18n.ts
// 功能描述：组立日报字段清单 + useAssyOutputHeaderI18n（字段名映射一次，文案由 entity.assyoutputheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { AssyOutputHeaderQuery } from '@/types/logistics/manufacturing/output/assyOutputHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktAssyOutputHeaderI18nSeedData 一致的实体 slug */
export const ASSYOUTPUT_ENTITY_SLUG = 'assyoutputheader'

/** entity.assyoutputheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const ASSYOUTPUT_SELF_I18N_KEY = buildEntitySelfI18nKey(ASSYOUTPUT_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const ASSYOUTPUT_LIST_FIELDS = [
  'prodCategory',
  'prodDate',
  'teamCode',
  'directLabor',
  'indirectLabor',
  'shiftNo',
  'teamLeaderName',
  'prodOrderType',
  'prodOrderCode',
  'modelCode',
  'materialCode',
  'prodBatch',
  'prodOrderQty',
  'serialCode',
  'stdMinutes',
  'stdCapacity',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const ASSYOUTPUT_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  prodCategory: 'select',
  prodDate: 'select',
  teamCode: 'select',
  directLabor: 'select',
  indirectLabor: 'select',
  shiftNo: 'select',
  teamLeaderEmployeeId: 'select',
  teamLeaderName: 'optional',
  prodOrderType: 'optional',
  prodOrderCode: 'select',
  modelCode: 'optional',
  materialCode: 'optional',
  prodBatch: 'optional',
  prodOrderQty: 'optional',
  serialCode: 'optional',
  stdMinutes: 'optional',
  stdCapacity: 'optional',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type AssyOutputHeaderField = keyof typeof ASSYOUTPUT_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const ASSYOUTPUT_QUERY_STRING_FIELDS = [
  'cultureCode',
  'prodCategory',
  'prodDateStart',
  'prodDateEnd',
  'teamCode',
  'teamLeaderEmployeeId',
  'teamLeaderName',
  'prodOrderType',
  'prodOrderCode',
  'modelCode',
  'materialCode',
  'prodBatch',
  'serialCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof AssyOutputHeaderQuery)[]

export type AssyOutputHeaderQueryField =
  | (typeof ASSYOUTPUT_QUERY_STRING_FIELDS)[number]
  | 'directLabor' | 'indirectLabor' | 'shiftNo' | 'prodOrderQty' | 'stdMinutes' | 'stdCapacity'

/** 高级查询抽屉全部字段（含数值） */
export const ASSYOUTPUT_QUERY_FIELDS: readonly AssyOutputHeaderQueryField[] = [
  ...ASSYOUTPUT_QUERY_STRING_FIELDS,
  'directLabor',
  'indirectLabor',
  'shiftNo',
  'prodOrderQty',
  'stdMinutes',
  'stdCapacity',
]

/**
 * 组立日报字段 i18n：index / assy-output-form 统一入口
 */
export function useAssyOutputHeaderI18n() {
  const ef = useEntityFieldI18n(ASSYOUTPUT_ENTITY_SLUG)

  function ph(field: AssyOutputHeaderField): string {
    return ef.placeholder(field, ASSYOUTPUT_PLACEHOLDER[field])
  }

  function queryPh(field: AssyOutputHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
