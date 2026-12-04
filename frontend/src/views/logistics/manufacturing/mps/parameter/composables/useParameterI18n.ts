// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mps/parameter/composables
// 文件名称：useParameterI18n.ts
// 功能描述：MPS 参数设置字段清单 + useMpsParameterI18n（字段名映射一次，文案由 entity.mpsparameter.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MpsParameterQuery } from '@/types/logistics/manufacturing/mps/parameter.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMpsParameterI18nSeedData 一致的实体 slug */
export const MPSPARAMETER_ENTITY_SLUG = 'mpsparameter'

/** entity.mpsparameter._self 静态属性（导入组件 entity-i18n-key 等） */
export const MPSPARAMETER_SELF_I18N_KEY = buildEntitySelfI18nKey(MPSPARAMETER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MPSPARAMETER_LIST_FIELDS = [
  'parameterCode',
  'parameterName',
  'defaultBucketType',
  'defaultHorizonPeriods',
  'considerAtp',
  'considerRoughCutCapacity',
  'periodSchemeCode',
  'isDefault',
  'parameterDescription',
  'parameterStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MPSPARAMETER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  parameterCode: 'required',
  parameterName: 'required',
  defaultBucketType: 'select',
  defaultHorizonPeriods: 'select',
  considerAtp: 'select',
  considerRoughCutCapacity: 'select',
  periodSchemeCode: 'optional',
  isDefault: 'select',
  parameterDescription: 'optional',
  parameterStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MpsParameterField = keyof typeof MPSPARAMETER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MPSPARAMETER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'parameterCode',
  'parameterName',
  'periodSchemeCode',
  'parameterDescription',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MpsParameterQuery)[]

export type MpsParameterQueryField =
  | (typeof MPSPARAMETER_QUERY_STRING_FIELDS)[number]
  | 'defaultBucketType' | 'defaultHorizonPeriods' | 'considerAtp' | 'considerRoughCutCapacity' | 'isDefault' | 'parameterStatus'

/** 高级查询抽屉全部字段（含数值） */
export const MPSPARAMETER_QUERY_FIELDS: readonly MpsParameterQueryField[] = [
  ...MPSPARAMETER_QUERY_STRING_FIELDS,
  'defaultBucketType',
  'defaultHorizonPeriods',
  'considerAtp',
  'considerRoughCutCapacity',
  'isDefault',
  'parameterStatus',
]

/**
 * MPS 参数设置字段 i18n：index / MpsParameterForm 统一入口
 */
export function useMpsParameterI18n() {
  const ef = useEntityFieldI18n(MPSPARAMETER_ENTITY_SLUG)

  function ph(field: MpsParameterField): string {
    return ef.placeholder(field, MPSPARAMETER_PLACEHOLDER[field])
  }

  function queryPh(field: MpsParameterQueryField, kind: EntityFieldPlaceholderKind): string {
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
