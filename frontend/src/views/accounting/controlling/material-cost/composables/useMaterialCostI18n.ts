// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/controlling/material-cost/composables
// 文件名称：useMaterialCostI18n.ts
// 功能描述：材料费表 一行对应一个工厂、一个会计期间、一个客户、一个利润中心、一个机种、一个物料字段清单 + useMaterialCostI18n（字段名映射一次，文案由 entity.materialcost.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MaterialCostQuery } from '@/types/accounting/controlling/totalMaterialCost.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMaterialCostI18nSeedData 一致的实体 slug */
export const MATERIALCOST_ENTITY_SLUG = 'materialcost'

/** entity.materialcost._self 静态属性（导入组件 entity-i18n-key 等） */
export const MATERIALCOST_SELF_I18N_KEY = buildEntitySelfI18nKey(MATERIALCOST_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MATERIALCOST_LIST_FIELDS = [
  'periodCode',
  'customerCode',
  'profitCenterCode',
  'modelCode',
  'materialCode',
  'materialDescription',
  'materialType',
  'discontinuedStatus',
  'transactionQuantity',
  'transactionAmount',
  'unitBomCost',
  'totalMaterialCost',
  'materialCostRate',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MATERIALCOST_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  periodCode: 'required',
  customerCode: 'required',
  profitCenterCode: 'required',
  modelCode: 'required',
  materialCode: 'required',
  materialDescription: 'optional',
  materialType: 'select',
  discontinuedStatus: 'select',
  transactionQuantity: 'select',
  transactionAmount: 'select',
  unitBomCost: 'select',
  totalMaterialCost: 'select',
  materialCostRate: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MaterialCostField = keyof typeof MATERIALCOST_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MATERIALCOST_QUERY_STRING_FIELDS = [
  'cultureCode',
  'periodCode',
  'customerCode',
  'profitCenterCode',
  'modelCode',
  'materialCode',
  'materialDescription',
  'materialType',
  'discontinuedStatus',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MaterialCostQuery)[]

export type MaterialCostQueryField =
  | (typeof MATERIALCOST_QUERY_STRING_FIELDS)[number]
  | 'transactionQuantity' | 'transactionAmount' | 'unitBomCost' | 'totalMaterialCost' | 'materialCostRate'

/** 高级查询抽屉全部字段（含数值） */
export const MATERIALCOST_QUERY_FIELDS: readonly MaterialCostQueryField[] = [
  ...MATERIALCOST_QUERY_STRING_FIELDS,
  'transactionQuantity',
  'transactionAmount',
  'unitBomCost',
  'totalMaterialCost',
  'materialCostRate',
]

/**
 * 材料费表 一行对应一个工厂、一个会计期间、一个客户、一个利润中心、一个机种、一个物料字段 i18n：index / MaterialCostForm 统一入口
 */
export function useMaterialCostI18n() {
  const ef = useEntityFieldI18n(MATERIALCOST_ENTITY_SLUG)

  function ph(field: MaterialCostField): string {
    return ef.placeholder(field, MATERIALCOST_PLACEHOLDER[field])
  }

  function queryPh(field: MaterialCostQueryField, kind: EntityFieldPlaceholderKind): string {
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
