// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mrp/period-scheme/composables
// 文件名称：usePeriodSchemeI18n.ts
// 功能描述：MRP 周期方案字段清单 + useMrpPeriodSchemeI18n（字段名映射一次，文案由 entity.mrpperiodscheme.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MrpPeriodSchemeQuery } from '@/types/logistics/manufacturing/mrp/periodScheme.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMrpPeriodSchemeI18nSeedData 一致的实体 slug */
export const MRPPERIODSCHEME_ENTITY_SLUG = 'mrpperiodscheme'

/** entity.mrpperiodscheme._self 静态属性（导入组件 entity-i18n-key 等） */
export const MRPPERIODSCHEME_SELF_I18N_KEY = buildEntitySelfI18nKey(MRPPERIODSCHEME_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MRPPERIODSCHEME_LIST_FIELDS = [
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
export const MRPPERIODSCHEME_PLACEHOLDER = {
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
export type MrpPeriodSchemeField = keyof typeof MRPPERIODSCHEME_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MRPPERIODSCHEME_QUERY_STRING_FIELDS = [
  'cultureCode',
  'periodSchemeCode',
  'periodSchemeName',
  'schemeDescription',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MrpPeriodSchemeQuery)[]

export type MrpPeriodSchemeQueryField =
  | (typeof MRPPERIODSCHEME_QUERY_STRING_FIELDS)[number]
  | 'bucketType' | 'horizonPeriods' | 'horizonDays' | 'anchorType' | 'isDefault' | 'periodSchemeStatus'

/** 高级查询抽屉全部字段（含数值） */
export const MRPPERIODSCHEME_QUERY_FIELDS: readonly MrpPeriodSchemeQueryField[] = [
  ...MRPPERIODSCHEME_QUERY_STRING_FIELDS,
  'bucketType',
  'horizonPeriods',
  'horizonDays',
  'anchorType',
  'isDefault',
  'periodSchemeStatus',
]

/**
 * MRP 周期方案字段 i18n：index / MrpPeriodSchemeForm 统一入口
 */
export function useMrpPeriodSchemeI18n() {
  const ef = useEntityFieldI18n(MRPPERIODSCHEME_ENTITY_SLUG)

  function ph(field: MrpPeriodSchemeField): string {
    return ef.placeholder(field, MRPPERIODSCHEME_PLACEHOLDER[field])
  }

  function queryPh(field: MrpPeriodSchemeQueryField, kind: EntityFieldPlaceholderKind): string {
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
