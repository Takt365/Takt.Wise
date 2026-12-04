// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/aps/order-split-merge/composables
// 文件名称：useOrderSplitMergeI18n.ts
// 功能描述：APS 订单拆分与合并字段清单 + useApsOrderSplitMergeI18n（字段名映射一次，文案由 entity.apsordersplitmerge.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { ApsOrderSplitMergeQuery } from '@/types/logistics/manufacturing/aps/orderSplitMerge.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktApsOrderSplitMergeI18nSeedData 一致的实体 slug */
export const APSORDERSPLITMERGE_ENTITY_SLUG = 'apsordersplitmerge'

/** entity.apsordersplitmerge._self 静态属性（导入组件 entity-i18n-key 等） */
export const APSORDERSPLITMERGE_SELF_I18N_KEY = buildEntitySelfI18nKey(APSORDERSPLITMERGE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const APSORDERSPLITMERGE_LIST_FIELDS = [
  'splitMergeCode',
  'actionType',
  'sourceApsOrderCode',
  'resultApsOrderCodeGroup',
  'workCenterCode',
  'sourceQuantity',
  'resultQuantity',
  'actionAt',
  'operatorEmployeeName',
  'actionReason',
  'resultMessage',
  'splitMergeStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const APSORDERSPLITMERGE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  splitMergeCode: 'required',
  actionType: 'select',
  sourceApsOrderCode: 'select',
  resultApsOrderCodeGroup: 'optional',
  workCenterCode: 'optional',
  sourceQuantity: 'select',
  resultQuantity: 'select',
  actionAt: 'select',
  operatorEmployeeName: 'optional',
  actionReason: 'optional',
  resultMessage: 'optional',
  splitMergeStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type ApsOrderSplitMergeField = keyof typeof APSORDERSPLITMERGE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const APSORDERSPLITMERGE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'splitMergeCode',
  'sourceApsOrderCode',
  'resultApsOrderCodeGroup',
  'workCenterCode',
  'actionAtStart',
  'actionAtEnd',
  'operatorEmployeeName',
  'actionReason',
  'resultMessage',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof ApsOrderSplitMergeQuery)[]

export type ApsOrderSplitMergeQueryField =
  | (typeof APSORDERSPLITMERGE_QUERY_STRING_FIELDS)[number]
  | 'actionType' | 'sourceQuantity' | 'resultQuantity' | 'splitMergeStatus'

/** 高级查询抽屉全部字段（含数值） */
export const APSORDERSPLITMERGE_QUERY_FIELDS: readonly ApsOrderSplitMergeQueryField[] = [
  ...APSORDERSPLITMERGE_QUERY_STRING_FIELDS,
  'actionType',
  'sourceQuantity',
  'resultQuantity',
  'splitMergeStatus',
]

/**
 * APS 订单拆分与合并字段 i18n：index / ApsOrderSplitMergeForm 统一入口
 */
export function useApsOrderSplitMergeI18n() {
  const ef = useEntityFieldI18n(APSORDERSPLITMERGE_ENTITY_SLUG)

  function ph(field: ApsOrderSplitMergeField): string {
    return ef.placeholder(field, APSORDERSPLITMERGE_PLACEHOLDER[field])
  }

  function queryPh(field: ApsOrderSplitMergeQueryField, kind: EntityFieldPlaceholderKind): string {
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
