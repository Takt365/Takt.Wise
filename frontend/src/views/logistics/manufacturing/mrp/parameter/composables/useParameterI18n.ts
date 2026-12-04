// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mrp/parameter/composables
// 文件名称：useParameterI18n.ts
// 功能描述：MRP 参数设置字段清单 + useMrpParameterI18n（字段名映射一次，文案由 entity.mrpparameter.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MrpParameterQuery } from '@/types/logistics/manufacturing/mrp/parameter.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMrpParameterI18nSeedData 一致的实体 slug */
export const MRPPARAMETER_ENTITY_SLUG = 'mrpparameter'

/** entity.mrpparameter._self 静态属性（导入组件 entity-i18n-key 等） */
export const MRPPARAMETER_SELF_I18N_KEY = buildEntitySelfI18nKey(MRPPARAMETER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MRPPARAMETER_LIST_FIELDS = [
  'parameterCode',
  'parameterName',
  'bomType',
  'maxBomLevel',
  'includeOpenPurchaseOrders',
  'includePlannedOrders',
  'considerSafetyStock',
  'lotSizingType',
  'fixedLotSize',
  'periodSchemeCode',
  'isDefault',
  'parameterDescription',
  'parameterStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MRPPARAMETER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  parameterCode: 'required',
  parameterName: 'required',
  bomType: 'select',
  maxBomLevel: 'select',
  includeOpenPurchaseOrders: 'select',
  includePlannedOrders: 'select',
  considerSafetyStock: 'select',
  lotSizingType: 'select',
  fixedLotSize: 'optional',
  periodSchemeCode: 'optional',
  isDefault: 'select',
  parameterDescription: 'optional',
  parameterStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MrpParameterField = keyof typeof MRPPARAMETER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MRPPARAMETER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'parameterCode',
  'parameterName',
  'periodSchemeCode',
  'parameterDescription',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MrpParameterQuery)[]

export type MrpParameterQueryField =
  | (typeof MRPPARAMETER_QUERY_STRING_FIELDS)[number]
  | 'bomType' | 'maxBomLevel' | 'includeOpenPurchaseOrders' | 'includePlannedOrders' | 'considerSafetyStock' | 'lotSizingType' | 'fixedLotSize' | 'isDefault' | 'parameterStatus'

/** 高级查询抽屉全部字段（含数值） */
export const MRPPARAMETER_QUERY_FIELDS: readonly MrpParameterQueryField[] = [
  ...MRPPARAMETER_QUERY_STRING_FIELDS,
  'bomType',
  'maxBomLevel',
  'includeOpenPurchaseOrders',
  'includePlannedOrders',
  'considerSafetyStock',
  'lotSizingType',
  'fixedLotSize',
  'isDefault',
  'parameterStatus',
]

/**
 * MRP 参数设置字段 i18n：index / MrpParameterForm 统一入口
 */
export function useMrpParameterI18n() {
  const ef = useEntityFieldI18n(MRPPARAMETER_ENTITY_SLUG)

  function ph(field: MrpParameterField): string {
    return ef.placeholder(field, MRPPARAMETER_PLACEHOLDER[field])
  }

  function queryPh(field: MrpParameterQueryField, kind: EntityFieldPlaceholderKind): string {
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
