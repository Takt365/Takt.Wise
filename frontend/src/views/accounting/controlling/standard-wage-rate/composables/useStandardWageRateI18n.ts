// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/controlling/standard-wage-rate/composables
// 文件名称：useStandardWageRateI18n.ts
// 功能描述：标准工资率实体 直接工资率 =字段清单 + useStandardWageRateI18n（字段名映射一次，文案由 entity.standardwagerate.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { StandardWageRateQuery } from '@/types/accounting/controlling/standardWageRate.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktStandardWageRateI18nSeedData 一致的实体 slug */
export const STANDARDWAGERATE_ENTITY_SLUG = 'standardwagerate'

/** entity.standardwagerate._self 静态属性（导入组件 entity-i18n-key 等） */
export const STANDARDWAGERATE_SELF_I18N_KEY = buildEntitySelfI18nKey(STANDARDWAGERATE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const STANDARDWAGERATE_LIST_FIELDS = [
  'yearMonth',
  'workingDays',
  'salesAmount',
  'directLaborCount',
  'directLaborWage',
  'directOvertimeHours',
  'directOvertimeTotal',
  'directLaborCost',
  'directWageRate',
  'indirectLaborCount',
  'indirectLaborWage',
  'indirectOvertimeHours',
  'indirectOvertimeTotal',
  'indirectLaborCost',
  'indirectWageRate',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const STANDARDWAGERATE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  yearMonth: 'required',
  workingDays: 'select',
  salesAmount: 'select',
  directLaborCount: 'select',
  directLaborWage: 'select',
  directOvertimeHours: 'select',
  directOvertimeTotal: 'select',
  directLaborCost: 'select',
  directWageRate: 'select',
  indirectLaborCount: 'select',
  indirectLaborWage: 'select',
  indirectOvertimeHours: 'select',
  indirectOvertimeTotal: 'select',
  indirectLaborCost: 'select',
  indirectWageRate: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type StandardWageRateField = keyof typeof STANDARDWAGERATE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const STANDARDWAGERATE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'yearMonth',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof StandardWageRateQuery)[]

export type StandardWageRateQueryField =
  | (typeof STANDARDWAGERATE_QUERY_STRING_FIELDS)[number]
  | 'workingDays' | 'salesAmount' | 'directLaborCount' | 'directLaborWage' | 'directOvertimeHours' | 'directOvertimeTotal' | 'directLaborCost' | 'directWageRate' | 'indirectLaborCount' | 'indirectLaborWage' | 'indirectOvertimeHours' | 'indirectOvertimeTotal' | 'indirectLaborCost' | 'indirectWageRate'

/** 高级查询抽屉全部字段（含数值） */
export const STANDARDWAGERATE_QUERY_FIELDS: readonly StandardWageRateQueryField[] = [
  ...STANDARDWAGERATE_QUERY_STRING_FIELDS,
  'workingDays',
  'salesAmount',
  'directLaborCount',
  'directLaborWage',
  'directOvertimeHours',
  'directOvertimeTotal',
  'directLaborCost',
  'directWageRate',
  'indirectLaborCount',
  'indirectLaborWage',
  'indirectOvertimeHours',
  'indirectOvertimeTotal',
  'indirectLaborCost',
  'indirectWageRate',
]

/**
 * 标准工资率实体 直接工资率 =字段 i18n：index / StandardWageRateForm 统一入口
 */
export function useStandardWageRateI18n() {
  const ef = useEntityFieldI18n(STANDARDWAGERATE_ENTITY_SLUG)

  function ph(field: StandardWageRateField): string {
    return ef.placeholder(field, STANDARDWAGERATE_PLACEHOLDER[field])
  }

  function queryPh(field: StandardWageRateQueryField, kind: EntityFieldPlaceholderKind): string {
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
