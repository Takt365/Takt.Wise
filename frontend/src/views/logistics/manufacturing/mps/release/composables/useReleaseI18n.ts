// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mps/release/composables
// 文件名称：useReleaseI18n.ts
// 功能描述：MPS 下达字段清单 + useMpsReleaseI18n（字段名映射一次，文案由 entity.mpsrelease.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MpsReleaseQuery } from '@/types/logistics/manufacturing/mps/release.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMpsReleaseI18nSeedData 一致的实体 slug */
export const MPSRELEASE_ENTITY_SLUG = 'mpsrelease'

/** entity.mpsrelease._self 静态属性（导入组件 entity-i18n-key 等） */
export const MPSRELEASE_SELF_I18N_KEY = buildEntitySelfI18nKey(MPSRELEASE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MPSRELEASE_LIST_FIELDS = [
  'releaseCode',
  'mpsCode',
  'targetType',
  'releasedAt',
  'releasedByEmployeeName',
  'lineCount',
  'resultStatus',
  'resultMessage',
  'releaseStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MPSRELEASE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  releaseCode: 'required',
  mpsCode: 'select',
  targetType: 'select',
  releasedAt: 'select',
  releasedByEmployeeName: 'optional',
  lineCount: 'select',
  resultStatus: 'select',
  resultMessage: 'optional',
  releaseStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MpsReleaseField = keyof typeof MPSRELEASE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MPSRELEASE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'releaseCode',
  'mpsCode',
  'releasedAtStart',
  'releasedAtEnd',
  'releasedByEmployeeName',
  'resultMessage',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MpsReleaseQuery)[]

export type MpsReleaseQueryField =
  | (typeof MPSRELEASE_QUERY_STRING_FIELDS)[number]
  | 'targetType' | 'lineCount' | 'resultStatus' | 'releaseStatus'

/** 高级查询抽屉全部字段（含数值） */
export const MPSRELEASE_QUERY_FIELDS: readonly MpsReleaseQueryField[] = [
  ...MPSRELEASE_QUERY_STRING_FIELDS,
  'targetType',
  'lineCount',
  'resultStatus',
  'releaseStatus',
]

/**
 * MPS 下达字段 i18n：index / MpsReleaseForm 统一入口
 */
export function useMpsReleaseI18n() {
  const ef = useEntityFieldI18n(MPSRELEASE_ENTITY_SLUG)

  function ph(field: MpsReleaseField): string {
    return ef.placeholder(field, MPSRELEASE_PLACEHOLDER[field])
  }

  function queryPh(field: MpsReleaseQueryField, kind: EntityFieldPlaceholderKind): string {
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
