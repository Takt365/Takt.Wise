// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mrp/history/composables
// 文件名称：useHistoryI18n.ts
// 功能描述：MRP 历史记录字段清单 + useMrpHistoryI18n（字段名映射一次，文案由 entity.mrphistory.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MrpHistoryQuery } from '@/types/logistics/manufacturing/mrp/history.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMrpHistoryI18nSeedData 一致的实体 slug */
export const MRPHISTORY_ENTITY_SLUG = 'mrphistory'

/** entity.mrphistory._self 静态属性（导入组件 entity-i18n-key 等） */
export const MRPHISTORY_SELF_I18N_KEY = buildEntitySelfI18nKey(MRPHISTORY_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MRPHISTORY_LIST_FIELDS = [
  'historyCode',
  'materialRequirementsPlanningHeaderId',
  'materialRequirementsPlanningCode',
  'mpsCode',
  'actionType',
  'runAt',
  'elapsedMs',
  'resultStatus',
  'lineCount',
  'bomType',
  'maxBomLevel',
  'includeOpenPurchaseOrders',
  'includePlannedOrders',
  'parameterCode',
  'periodSchemeCode',
  'errorMessage',
  'resultMessage',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MRPHISTORY_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  historyCode: 'required',
  materialRequirementsPlanningHeaderId: 'required',
  materialRequirementsPlanningCode: 'optional',
  mpsCode: 'optional',
  actionType: 'select',
  runAt: 'select',
  elapsedMs: 'select',
  resultStatus: 'select',
  lineCount: 'select',
  bomType: 'optional',
  maxBomLevel: 'optional',
  includeOpenPurchaseOrders: 'optional',
  includePlannedOrders: 'optional',
  parameterCode: 'optional',
  periodSchemeCode: 'optional',
  errorMessage: 'optional',
  resultMessage: 'optional',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MrpHistoryField = keyof typeof MRPHISTORY_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MRPHISTORY_QUERY_STRING_FIELDS = [
  'cultureCode',
  'historyCode',
  'materialRequirementsPlanningHeaderId',
  'materialRequirementsPlanningCode',
  'mpsCode',
  'runAtStart',
  'runAtEnd',
  'parameterCode',
  'periodSchemeCode',
  'errorMessage',
  'resultMessage',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MrpHistoryQuery)[]

export type MrpHistoryQueryField =
  | (typeof MRPHISTORY_QUERY_STRING_FIELDS)[number]
  | 'actionType' | 'elapsedMs' | 'resultStatus' | 'lineCount' | 'bomType' | 'maxBomLevel' | 'includeOpenPurchaseOrders' | 'includePlannedOrders'

/** 高级查询抽屉全部字段（含数值） */
export const MRPHISTORY_QUERY_FIELDS: readonly MrpHistoryQueryField[] = [
  ...MRPHISTORY_QUERY_STRING_FIELDS,
  'actionType',
  'elapsedMs',
  'resultStatus',
  'lineCount',
  'bomType',
  'maxBomLevel',
  'includeOpenPurchaseOrders',
  'includePlannedOrders',
]

/**
 * MRP 历史记录字段 i18n：index / MrpHistoryForm 统一入口
 */
export function useMrpHistoryI18n() {
  const ef = useEntityFieldI18n(MRPHISTORY_ENTITY_SLUG)

  function ph(field: MrpHistoryField): string {
    return ef.placeholder(field, MRPHISTORY_PLACEHOLDER[field])
  }

  function queryPh(field: MrpHistoryQueryField, kind: EntityFieldPlaceholderKind): string {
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
