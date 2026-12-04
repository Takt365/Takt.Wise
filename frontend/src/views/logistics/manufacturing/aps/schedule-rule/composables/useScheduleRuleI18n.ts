// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/aps/schedule-rule/composables
// 文件名称：useScheduleRuleI18n.ts
// 功能描述：APS 排程规则字段清单 + useApsScheduleRuleI18n（字段名映射一次，文案由 entity.apsschedulerule.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { ApsScheduleRuleQuery } from '@/types/logistics/manufacturing/aps/scheduleRule.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktApsScheduleRuleI18nSeedData 一致的实体 slug */
export const APSSCHEDULERULE_ENTITY_SLUG = 'apsschedulerule'

/** entity.apsschedulerule._self 静态属性（导入组件 entity-i18n-key 等） */
export const APSSCHEDULERULE_SELF_I18N_KEY = buildEntitySelfI18nKey(APSSCHEDULERULE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const APSSCHEDULERULE_LIST_FIELDS = [
  'scheduleRuleCode',
  'scheduleRuleName',
  'priorityStrategy',
  'tieBreakStrategy',
  'preferSameWorkCenter',
  'maxDailyLoadPercent',
  'isDefault',
  'ruleDescription',
  'scheduleRuleStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const APSSCHEDULERULE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  scheduleRuleCode: 'required',
  scheduleRuleName: 'required',
  priorityStrategy: 'select',
  tieBreakStrategy: 'select',
  preferSameWorkCenter: 'select',
  maxDailyLoadPercent: 'select',
  isDefault: 'select',
  ruleDescription: 'optional',
  scheduleRuleStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type ApsScheduleRuleField = keyof typeof APSSCHEDULERULE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const APSSCHEDULERULE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'scheduleRuleCode',
  'scheduleRuleName',
  'ruleDescription',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof ApsScheduleRuleQuery)[]

export type ApsScheduleRuleQueryField =
  | (typeof APSSCHEDULERULE_QUERY_STRING_FIELDS)[number]
  | 'priorityStrategy' | 'tieBreakStrategy' | 'preferSameWorkCenter' | 'maxDailyLoadPercent' | 'isDefault' | 'scheduleRuleStatus'

/** 高级查询抽屉全部字段（含数值） */
export const APSSCHEDULERULE_QUERY_FIELDS: readonly ApsScheduleRuleQueryField[] = [
  ...APSSCHEDULERULE_QUERY_STRING_FIELDS,
  'priorityStrategy',
  'tieBreakStrategy',
  'preferSameWorkCenter',
  'maxDailyLoadPercent',
  'isDefault',
  'scheduleRuleStatus',
]

/**
 * APS 排程规则字段 i18n：index / ApsScheduleRuleForm 统一入口
 */
export function useApsScheduleRuleI18n() {
  const ef = useEntityFieldI18n(APSSCHEDULERULE_ENTITY_SLUG)

  function ph(field: ApsScheduleRuleField): string {
    return ef.placeholder(field, APSSCHEDULERULE_PLACEHOLDER[field])
  }

  function queryPh(field: ApsScheduleRuleQueryField, kind: EntityFieldPlaceholderKind): string {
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
