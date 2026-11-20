// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/materials/warehouse/composables
// 文件名称：useWarehouseI18n.ts
// 功能描述：仓库主数据主表实体字段清单 + useWarehouseHeaderI18n（字段名映射一次，文案由 entity.warehouseheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { WarehouseHeaderQuery } from '@/types/logistics/materials/warehouseHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktWarehouseHeaderI18nSeedData 一致的实体 slug */
export const WAREHOUSEHEADER_ENTITY_SLUG = 'warehouseheader'

/** entity.warehouseheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const WAREHOUSEHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(WAREHOUSEHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const WAREHOUSEHEADER_LIST_FIELDS = [
  'warehouseCode',
  'warehouseName',
  'warehouseShortName',
  'address',
  'contactPerson',
  'contactPhone',
  'managerUserId',
  'managerUserName',
  'isVirtual',
  'warehouseType',
  'isBuiltIn',
  'warehouseStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const WAREHOUSEHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  warehouseCode: 'required',
  warehouseName: 'required',
  warehouseShortName: 'optional',
  address: 'optional',
  contactPerson: 'optional',
  contactPhone: 'optional',
  managerUserId: 'optional',
  managerUserName: 'optional',
  isVirtual: 'select',
  warehouseType: 'select',
  isBuiltIn: 'select',
  warehouseStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type WarehouseHeaderField = keyof typeof WAREHOUSEHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const WAREHOUSEHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'warehouseCode',
  'warehouseName',
  'warehouseShortName',
  'address',
  'contactPerson',
  'contactPhone',
  'managerUserId',
  'managerUserName',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof WarehouseHeaderQuery)[]

export type WarehouseHeaderQueryField =
  | (typeof WAREHOUSEHEADER_QUERY_STRING_FIELDS)[number]
  | 'isVirtual' | 'warehouseType' | 'isBuiltIn' | 'warehouseStatus'

/** 高级查询抽屉全部字段（含数值） */
export const WAREHOUSEHEADER_QUERY_FIELDS: readonly WarehouseHeaderQueryField[] = [
  ...WAREHOUSEHEADER_QUERY_STRING_FIELDS,
  'isVirtual',
  'warehouseType',
  'isBuiltIn',
  'warehouseStatus',
]

/**
 * Takt仓库主数据主表实体字段 i18n：index / WarehouseHeaderForm 统一入口
 */
export function useWarehouseHeaderI18n() {
  const ef = useEntityFieldI18n(WAREHOUSEHEADER_ENTITY_SLUG)

  function ph(field: WarehouseHeaderField): string {
    return ef.placeholder(field, WAREHOUSEHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: WarehouseHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
