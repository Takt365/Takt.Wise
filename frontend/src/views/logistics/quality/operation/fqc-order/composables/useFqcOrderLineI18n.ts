// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/quality/operation/fqc-order/composables
// 文件名称：useFqcOrderLineI18n.ts
// 功能描述：FqcOrderLine字段清单 + useFqcOrderLineI18n（字段名映射一次，文案由 entity.fqcorderline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { FqcOrderLineQuery } from '@/types/logistics/quality/operation/fqcOrderLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktFqcOrderLineI18nSeedData 一致的实体 slug */
export const FQCORDERITEM_ENTITY_SLUG = 'fqcorderline'

/** entity.fqcorderline._self 静态属性（导入组件 entity-i18n-key 等） */
export const FQCORDERITEM_SELF_I18N_KEY = buildEntitySelfI18nKey(FQCORDERITEM_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const FQCORDERITEM_LIST_FIELDS = [
  'fqcOrderCode',
  'lineNumber',
  'materialCode',
  'materialDescription',
  'prodBatch',
  'warehouseQuantity',
  'standardCode',
  'samplingSchemeCode',
  'inspectionMethod',
  'sampleQuantity',
  'qualifiedQuantity',
  'unqualifiedQuantity',
  'inspectionReturnQuantity',
  'sampleSerialCode',
  'inspectionDescription',
  'inspectorBy',
  'inspectionDate',
  'judgeStatus',
  'isObsolete',
  'remark',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const FQCORDERITEM_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'fqcOrderCode',
  'lineNumber',
  'materialCode',
  'materialDescription',
  'prodBatch',
  'warehouseQuantity',
  'standardCode',
  'samplingSchemeCode',
  'inspectionMethod',
  'sampleQuantity',
  'qualifiedQuantity',
  'unqualifiedQuantity',
  'inspectionReturnQuantity',
  'sampleSerialCode',
  'inspectionDescription',
  'inspectorBy',
  'inspectionDate',
  'judgeStatus',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const FQCORDERITEM_SUMMARY_SUM_FIELDS = [
  'warehouseQuantity',
  'inspectionMethod',
  'sampleQuantity',
  'qualifiedQuantity',
  'unqualifiedQuantity',
  'inspectionReturnQuantity',
  'judgeStatus',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const FQCORDERITEM_PLACEHOLDER = {

} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type FqcOrderLineField = keyof typeof FQCORDERITEM_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const FQCORDERITEM_QUERY_STRING_FIELDS = [

] as const satisfies readonly (keyof FqcOrderLineQuery)[]

export type FqcOrderLineQueryField = (typeof FQCORDERITEM_QUERY_STRING_FIELDS)[number]

/** 高级查询抽屉全部字段（含数值） */
export const FQCORDERITEM_QUERY_FIELDS: readonly FqcOrderLineQueryField[] = [...FQCORDERITEM_QUERY_STRING_FIELDS]

/**
 * FqcOrderLine字段 i18n：index / fqc-order-item-form 统一入口
 */
export function useFqcOrderLineI18n() {
  const ef = useEntityFieldI18n(FQCORDERITEM_ENTITY_SLUG)

  function ph(field: FqcOrderLineField): string {
    return ef.placeholder(field, FQCORDERITEM_PLACEHOLDER[field])
  }

  function queryPh(field: FqcOrderLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
