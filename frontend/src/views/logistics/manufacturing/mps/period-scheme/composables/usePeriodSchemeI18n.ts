// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mps/period-scheme/composables
// 文件名称：usePeriodSchemeI18n.ts
// 功能描述：MPS 周期方案字段清单 + useMpsPeriodSchemeI18n（字段名映射一次，文案由 entity.mpsperiodscheme.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MpsPeriodSchemeQuery } from '@/types/logistics/manufacturing/mps/periodScheme.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMpsPeriodSchemeI18nSeedData 一致的实体 slug */
export const MPSPERIODSCHEME_ENTITY_SLUG = 'mpsperiodscheme'

/** entity.mpsperiodscheme._self 静态属性（导入组件 entity-i18n-key 等） */
export const MPSPERIODSCHEME_SELF_I18N_KEY = buildEntitySelfI18nKey(MPSPERIODSCHEME_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MPSPERIODSCHEME_LIST_FIELDS = [
  'periodSchemeCode',
  'periodSchemeName',
  'bucketType',
  'horizonPeriods',
  'horizonDays',
  'anchorType',
  'isDefault',
  'schemeDescription',
  'periodSchemeStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MPSPERIODSCHEME_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  periodSchemeCode: 'required',
  periodSchemeName: 'required',
  bucketType: 'select',
  horizonPeriods: 'select',
  horizonDays: 'optional',
  anchorType: 'select',
  isDefault: 'select',
  schemeDescription: 'optional',
  periodSchemeStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MpsPeriodSchemeField = keyof typeof MPSPERIODSCHEME_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MPSPERIODSCHEME_QUERY_STRING_FIELDS = [
  'cultureCode',
  'periodSchemeCode',
  'periodSchemeName',
  'schemeDescription',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MpsPeriodSchemeQuery)[]

export type MpsPeriodSchemeQueryField =
  | (typeof MPSPERIODSCHEME_QUERY_STRING_FIELDS)[number]
  | 'bucketType' | 'horizonPeriods' | 'horizonDays' | 'anchorType' | 'isDefault' | 'periodSchemeStatus'

/** 高级查询抽屉全部字段（含数值） */
export const MPSPERIODSCHEME_QUERY_FIELDS: readonly MpsPeriodSchemeQueryField[] = [
  ...MPSPERIODSCHEME_QUERY_STRING_FIELDS,
  'bucketType',
  'horizonPeriods',
  'horizonDays',
  'anchorType',
  'isDefault',
  'periodSchemeStatus',
]

/**
 * MPS 周期方案字段 i18n：index / MpsPeriodSchemeForm 统一入口
 */
export function useMpsPeriodSchemeI18n() {
  const ef = useEntityFieldI18n(MPSPERIODSCHEME_ENTITY_SLUG)

  function ph(field: MpsPeriodSchemeField): string {
    return ef.placeholder(field, MPSPERIODSCHEME_PLACEHOLDER[field])
  }

  function queryPh(field: MpsPeriodSchemeQueryField, kind: EntityFieldPlaceholderKind): string {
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
