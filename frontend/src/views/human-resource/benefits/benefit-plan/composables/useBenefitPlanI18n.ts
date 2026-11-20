// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/human-resource/benefits/benefit-plan/composables
// 文件名称：useBenefitPlanI18n.ts
// 功能描述：员工福利方案字段清单 + useBenefitPlanI18n（字段名映射一次，文案由 entity.benefitplan.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { BenefitPlanQuery } from '@/types/human-resource/benefits/benefitPlan.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktBenefitPlanI18nSeedData 一致的实体 slug */
export const BENEFITPLAN_ENTITY_SLUG = 'benefitplan'

/** entity.benefitplan._self 静态属性（导入组件 entity-i18n-key 等） */
export const BENEFITPLAN_SELF_I18N_KEY = buildEntitySelfI18nKey(BENEFITPLAN_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const BENEFITPLAN_LIST_FIELDS = [
  'employeeHeaderId',
  'employeeName',
  'benefitItemId',
  'benefitItemName',
  'planCode',
  'enrollmentDate',
  'expiryDate',
  'benefitPlanStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const BENEFITPLAN_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  employeeHeaderId: 'select',
  employeeName: 'required',
  benefitItemId: 'select',
  planCode: 'required',
  enrollmentDate: 'select',
  expiryDate: 'optional',
  benefitPlanStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type BenefitPlanField = keyof typeof BENEFITPLAN_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const BENEFITPLAN_QUERY_STRING_FIELDS = [
  'cultureCode',
  'employeeHeaderId',
  'employeeName',
  'benefitItemId',
  'planCode',
  'enrollmentDateStart',
  'enrollmentDateEnd',
  'expiryDateStart',
  'expiryDateEnd',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof BenefitPlanQuery)[]

export type BenefitPlanQueryField =
  | (typeof BENEFITPLAN_QUERY_STRING_FIELDS)[number]
  | 'benefitPlanStatus'

/** 高级查询抽屉全部字段（含数值） */
export const BENEFITPLAN_QUERY_FIELDS: readonly BenefitPlanQueryField[] = [
  ...BENEFITPLAN_QUERY_STRING_FIELDS,
  'benefitPlanStatus',
]

/**
 * 员工福利方案字段 i18n：index / benefit-plan-form 统一入口
 */
export function useBenefitPlanI18n() {
  const ef = useEntityFieldI18n(BENEFITPLAN_ENTITY_SLUG)

  function ph(field: BenefitPlanField): string {
    return ef.placeholder(field, BENEFITPLAN_PLACEHOLDER[field])
  }

  function queryPh(field: BenefitPlanQueryField, kind: EntityFieldPlaceholderKind): string {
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
