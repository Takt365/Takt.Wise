// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/quality/operation/fqc-order-item/composables
// 文件名称：useFqcOrderLineI18n.ts
// 功能描述：FQC出货检验单明细实体字段清单 + useFqcOrderLineI18n（字段名映射一次，文案由 entity.fqcorderline.* 种子动态解析）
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
  'fqcOrderHeaderId',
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
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const FQCORDERITEM_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  companyDefaultCulture: 'optional',
  fqcOrderHeaderId: 'select',
  fqcOrderCode: 'required',
  lineNumber: 'select',
  materialCode: 'select',
  materialDescription: 'optional',
  prodBatch: 'optional',
  warehouseQuantity: 'select',
  standardCode: 'select',
  samplingSchemeCode: 'select',
  inspectionMethod: 'select',
  sampleQuantity: 'select',
  qualifiedQuantity: 'select',
  unqualifiedQuantity: 'select',
  inspectionReturnQuantity: 'select',
  sampleSerialCode: 'optional',
  inspectionDescription: 'optional',
  inspectorBy: 'select',
  inspectionDate: 'select',
  judgeStatus: 'select',
  isObsolete: 'select',
  extField: 'optional',
  remark: 'optional',
  plantCode: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type FqcOrderLineField = keyof typeof FQCORDERITEM_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const FQCORDERITEM_QUERY_STRING_FIELDS = [
  'fqcOrderHeaderId',
  'fqcOrderCode',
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
] as const satisfies readonly (keyof FqcOrderLineQuery)[]

export type FqcOrderLineQueryField =
  | (typeof FQCORDERITEM_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'warehouseQuantity' | 'inspectionMethod' | 'sampleQuantity' | 'qualifiedQuantity' | 'unqualifiedQuantity' | 'inspectionReturnQuantity' | 'judgeStatus' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const FQCORDERITEM_QUERY_FIELDS: readonly FqcOrderLineQueryField[] = [
  ...FQCORDERITEM_QUERY_STRING_FIELDS,
  'lineNumber',
  'warehouseQuantity',
  'inspectionMethod',
  'sampleQuantity',
  'qualifiedQuantity',
  'unqualifiedQuantity',
  'inspectionReturnQuantity',
  'judgeStatus',
  'isObsolete',
]

/**
 * FQC出货检验单明细实体字段 i18n：index / fqc-order-item-form 统一入口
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
