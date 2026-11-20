// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/quality/operation/iqc-order/composables
// 文件名称：useIqcOrderLineI18n.ts
// 功能描述：IqcOrderLine字段清单 + useIqcOrderLineI18n（字段名映射一次，文案由 entity.iqcorderline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { IqcOrderLineQuery } from '@/types/logistics/quality/operation/iqcOrderLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktIqcOrderLineI18nSeedData 一致的实体 slug */
export const IQCORDERITEM_ENTITY_SLUG = 'iqcorderline'

/** entity.iqcorderline._self 静态属性（导入组件 entity-i18n-key 等） */
export const IQCORDERITEM_SELF_I18N_KEY = buildEntitySelfI18nKey(IQCORDERITEM_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const IQCORDERITEM_LIST_FIELDS = [
  'iqcOrderHeaderId',
  'iqcOrderCode',
  'lineNumber',
  'materialCode',
  'materialDescription',
  'prodBatch',
  'purchaseQuantity',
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
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const IQCORDERITEM_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'iqcOrderHeaderId',
  'iqcOrderCode',
  'lineNumber',
  'materialCode',
  'materialDescription',
  'prodBatch',
  'purchaseQuantity',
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
export const IQCORDERITEM_SUMMARY_SUM_FIELDS = [
  'purchaseQuantity',
  'inspectionMethod',
  'sampleQuantity',
  'qualifiedQuantity',
  'unqualifiedQuantity',
  'inspectionReturnQuantity',
  'judgeStatus',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const IQCORDERITEM_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  lineNumber: 'select',
  materialCode: 'select',
  materialDescription: 'optional',
  prodBatch: 'optional',
  purchaseQuantity: 'select',
  standardCode: 'select',
  samplingSchemeCode: 'select',
  inspectionMethod: 'select',
  sampleQuantity: 'select',
  qualifiedQuantity: 'select',
  unqualifiedQuantity: 'select',
  inspectionReturnQuantity: 'select',
  sampleSerialCode: 'optional',
  inspectionDescription: 'optional',
  inspectorBy: 'required',
  inspectionDate: 'select',
  judgeStatus: 'select',
  isObsolete: 'select',
  defectHandlings: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type IqcOrderLineField = keyof typeof IQCORDERITEM_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const IQCORDERITEM_QUERY_STRING_FIELDS = [
  'iqcOrderCode',
  'materialCode',
  'materialDescription',
  'prodBatch',
  'standardCode',
  'samplingSchemeCode',
  'sampleSerialCode',
  'inspectionDescription',
  'inspectorBy',
  'inspectionDateStart',
  'inspectionDateEnd',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof IqcOrderLineQuery)[]

export type IqcOrderLineQueryField =
  | (typeof IQCORDERITEM_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'purchaseQuantity' | 'inspectionMethod' | 'sampleQuantity' | 'qualifiedQuantity' | 'unqualifiedQuantity' | 'inspectionReturnQuantity' | 'judgeStatus' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const IQCORDERITEM_QUERY_FIELDS: readonly IqcOrderLineQueryField[] = [
  ...IQCORDERITEM_QUERY_STRING_FIELDS,
  'lineNumber',
  'purchaseQuantity',
  'inspectionMethod',
  'sampleQuantity',
  'qualifiedQuantity',
  'unqualifiedQuantity',
  'inspectionReturnQuantity',
  'judgeStatus',
  'isObsolete',
]

/**
 * IqcOrderLine字段 i18n：index / iqc-order-item-form 统一入口
 */
export function useIqcOrderLineI18n() {
  const ef = useEntityFieldI18n(IQCORDERITEM_ENTITY_SLUG)

  function ph(field: IqcOrderLineField): string {
    return ef.placeholder(field, IQCORDERITEM_PLACEHOLDER[field])
  }

  function queryPh(field: IqcOrderLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
