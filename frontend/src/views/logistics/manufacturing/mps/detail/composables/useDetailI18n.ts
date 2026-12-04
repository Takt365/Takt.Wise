// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mps/detail/composables
// 文件名称：useDetailI18n.ts
// 功能描述：MPS 明细字段清单 + useMpsDetailI18n（字段名映射一次，文案由 entity.mpsdetail.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MpsDetailQuery } from '@/types/logistics/manufacturing/mps/detail.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMpsDetailI18nSeedData 一致的实体 slug */
export const MPSDETAIL_ENTITY_SLUG = 'mpsdetail'

/** entity.mpsdetail._self 静态属性（导入组件 entity-i18n-key 等） */
export const MPSDETAIL_SELF_I18N_KEY = buildEntitySelfI18nKey(MPSDETAIL_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MPSDETAIL_LIST_FIELDS = [
  'detailCode',
  'mpsCode',
  'lineNumber',
  'materialCode',
  'plannedBatch',
  'bucketStart',
  'bucketEnd',
  'grossRequirement',
  'netRequirement',
  'plannedOrderQuantity',
  'atpQuantity',
  'unitOfMeasure',
  'detailStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MPSDETAIL_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  detailCode: 'required',
  mpsCode: 'required',
  lineNumber: 'select',
  materialCode: 'select',
  plannedBatch: 'optional',
  bucketStart: 'select',
  bucketEnd: 'select',
  grossRequirement: 'select',
  netRequirement: 'select',
  plannedOrderQuantity: 'select',
  atpQuantity: 'select',
  unitOfMeasure: 'select',
  detailStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MpsDetailField = keyof typeof MPSDETAIL_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MPSDETAIL_QUERY_STRING_FIELDS = [
  'cultureCode',
  'detailCode',
  'mpsCode',
  'materialCode',
  'plannedBatch',
  'bucketStartStart',
  'bucketStartEnd',
  'bucketEndStart',
  'bucketEndEnd',
  'unitOfMeasure',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MpsDetailQuery)[]

export type MpsDetailQueryField =
  | (typeof MPSDETAIL_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'grossRequirement' | 'netRequirement' | 'plannedOrderQuantity' | 'atpQuantity' | 'detailStatus'

/** 高级查询抽屉全部字段（含数值） */
export const MPSDETAIL_QUERY_FIELDS: readonly MpsDetailQueryField[] = [
  ...MPSDETAIL_QUERY_STRING_FIELDS,
  'lineNumber',
  'grossRequirement',
  'netRequirement',
  'plannedOrderQuantity',
  'atpQuantity',
  'detailStatus',
]

/**
 * MPS 明细字段 i18n：index / MpsDetailForm 统一入口
 */
export function useMpsDetailI18n() {
  const ef = useEntityFieldI18n(MPSDETAIL_ENTITY_SLUG)

  function ph(field: MpsDetailField): string {
    return ef.placeholder(field, MPSDETAIL_PLACEHOLDER[field])
  }

  function queryPh(field: MpsDetailQueryField, kind: EntityFieldPlaceholderKind): string {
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
