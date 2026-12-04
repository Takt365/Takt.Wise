// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mps/run-wizard/composables
// 文件名称：useRunWizardI18n.ts
// 功能描述：MPS 运算向导会话字段清单 + useMpsRunWizardI18n（字段名映射一次，文案由 entity.mpsrunwizard.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MpsRunWizardQuery } from '@/types/logistics/manufacturing/mps/runWizard.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMpsRunWizardI18nSeedData 一致的实体 slug */
export const MPSRUNWIZARD_ENTITY_SLUG = 'mpsrunwizard'

/** entity.mpsrunwizard._self 静态属性（导入组件 entity-i18n-key 等） */
export const MPSRUNWIZARD_SELF_I18N_KEY = buildEntitySelfI18nKey(MPSRUNWIZARD_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MPSRUNWIZARD_LIST_FIELDS = [
  'runWizardCode',
  'mdsCode',
  'mpsCode',
  'parameterCode',
  'periodSchemeCode',
  'planPeriodStart',
  'planPeriodEnd',
  'runAt',
  'elapsedMs',
  'resultStatus',
  'lineCount',
  'errorMessage',
  'resultMessage',
  'runWizardStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MPSRUNWIZARD_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  runWizardCode: 'required',
  mdsCode: 'optional',
  mpsCode: 'optional',
  parameterCode: 'optional',
  periodSchemeCode: 'optional',
  planPeriodStart: 'optional',
  planPeriodEnd: 'optional',
  runAt: 'select',
  elapsedMs: 'select',
  resultStatus: 'select',
  lineCount: 'select',
  errorMessage: 'optional',
  resultMessage: 'optional',
  runWizardStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MpsRunWizardField = keyof typeof MPSRUNWIZARD_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MPSRUNWIZARD_QUERY_STRING_FIELDS = [
  'cultureCode',
  'runWizardCode',
  'mdsCode',
  'mpsCode',
  'parameterCode',
  'periodSchemeCode',
  'planPeriodStartStart',
  'planPeriodStartEnd',
  'planPeriodEndStart',
  'planPeriodEndEnd',
  'runAtStart',
  'runAtEnd',
  'errorMessage',
  'resultMessage',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MpsRunWizardQuery)[]

export type MpsRunWizardQueryField =
  | (typeof MPSRUNWIZARD_QUERY_STRING_FIELDS)[number]
  | 'elapsedMs' | 'resultStatus' | 'lineCount' | 'runWizardStatus'

/** 高级查询抽屉全部字段（含数值） */
export const MPSRUNWIZARD_QUERY_FIELDS: readonly MpsRunWizardQueryField[] = [
  ...MPSRUNWIZARD_QUERY_STRING_FIELDS,
  'elapsedMs',
  'resultStatus',
  'lineCount',
  'runWizardStatus',
]

/**
 * MPS 运算向导会话字段 i18n：index / MpsRunWizardForm 统一入口
 */
export function useMpsRunWizardI18n() {
  const ef = useEntityFieldI18n(MPSRUNWIZARD_ENTITY_SLUG)

  function ph(field: MpsRunWizardField): string {
    return ef.placeholder(field, MPSRUNWIZARD_PLACEHOLDER[field])
  }

  function queryPh(field: MpsRunWizardQueryField, kind: EntityFieldPlaceholderKind): string {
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
