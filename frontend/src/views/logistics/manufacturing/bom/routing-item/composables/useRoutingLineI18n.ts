// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/bom/routing-item/composables
// 文件名称：useRoutingLineI18n.ts
// 功能描述：工艺路线明细表实体字段清单 + useRoutingLineI18n（字段名映射一次，文案由 entity.routingline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { RoutingLineQuery } from '@/types/logistics/manufacturing/bom/routingLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktRoutingLineI18nSeedData 一致的实体 slug */
export const ROUTINGITEM_ENTITY_SLUG = 'routingline'

/** entity.routingline._self 静态属性（导入组件 entity-i18n-key 等） */
export const ROUTINGITEM_SELF_I18N_KEY = buildEntitySelfI18nKey(ROUTINGITEM_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const ROUTINGITEM_LIST_FIELDS = [
  'routingHeaderId',
  'routingCode',
  'lineNumber',
  'baseUnit',
  'baseQuantity',
  'standardMinutes',
  'timeUnit',
  'standardShorts',
  'pointsUnit',
  'pointsToMinutesRate',
  'convertedMinutes',
  'setupMinutes',
  'teardownMinutes',
  'isInspection',
  'processDescription',
  'processSegmentType',
  'extJson',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const ROUTINGITEM_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  routingHeaderId: 'required',
  routingCode: 'required',
  lineNumber: 'select',
  baseUnit: 'select',
  baseQuantity: 'select',
  standardMinutes: 'select',
  timeUnit: 'select',
  standardShorts: 'select',
  pointsUnit: 'select',
  pointsToMinutesRate: 'select',
  convertedMinutes: 'select',
  setupMinutes: 'select',
  teardownMinutes: 'select',
  isInspection: 'select',
  processDescription: 'optional',
  processSegmentType: 'select',
  extJson: 'optional',
  isObsolete: 'select',
  extField: 'optional',
  remark: 'optional',
  plantCode: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type RoutingLineField = keyof typeof ROUTINGITEM_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const ROUTINGITEM_QUERY_STRING_FIELDS = [
  'cultureCode',
  'routingHeaderId',
  'routingCode',
  'baseUnit',
  'timeUnit',
  'pointsUnit',
  'pointsToMinutesRate',
  'processDescription',
  'extJson',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof RoutingLineQuery)[]

export type RoutingLineQueryField =
  | (typeof ROUTINGITEM_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'baseQuantity' | 'standardMinutes' | 'standardShorts' | 'convertedMinutes' | 'setupMinutes' | 'teardownMinutes' | 'isInspection' | 'processSegmentType' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const ROUTINGITEM_QUERY_FIELDS: readonly RoutingLineQueryField[] = [
  ...ROUTINGITEM_QUERY_STRING_FIELDS,
  'lineNumber',
  'baseQuantity',
  'standardMinutes',
  'standardShorts',
  'convertedMinutes',
  'setupMinutes',
  'teardownMinutes',
  'isInspection',
  'processSegmentType',
  'isObsolete',
]

/**
 * 工艺路线明细表实体字段 i18n：index / routingHeader-item-form 统一入口
 */
export function useRoutingLineI18n() {
  const ef = useEntityFieldI18n(ROUTINGITEM_ENTITY_SLUG)

  function ph(field: RoutingLineField): string {
    return ef.placeholder(field, ROUTINGITEM_PLACEHOLDER[field])
  }

  function queryPh(field: RoutingLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
