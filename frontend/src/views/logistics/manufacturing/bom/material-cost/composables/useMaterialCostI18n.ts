// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/bom/material-cost/composables
// 文件名称：useMaterialCostI18n.ts
// 功能描述：BOM 物料成本汇总表字段清单 + useBomMaterialCostHeaderI18n（字段名映射一次，文案由 entity.bommaterialcostheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { BomMaterialCostHeaderQuery } from '@/types/logistics/manufacturing/bom/materialCostHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktBomMaterialCostHeaderI18nSeedData 一致的实体 slug */
export const BOMMATERIALCOSTHEADER_ENTITY_SLUG = 'bommaterialcostheader'

/** entity.bommaterialcostheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const BOMMATERIALCOSTHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(BOMMATERIALCOSTHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const BOMMATERIALCOSTHEADER_LIST_FIELDS = [
  'modelCode',
  'modelMonthlyAverageCost',
  'materialType',
  'productCode',
  'productDescription',
  'productMonthlyCost',
  'productMonthlyCalculation',
  'latestPurchaseCost',
  'standardCost',
  'currencyCode',
  'periodCode',
  'costingDate',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const BOMMATERIALCOSTHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  modelCode: 'required',
  modelMonthlyAverageCost: 'select',
  materialType: 'select',
  productCode: 'select',
  productDescription: 'optional',
  productMonthlyCost: 'select',
  productMonthlyCalculation: 'select',
  latestPurchaseCost: 'select',
  standardCost: 'select',
  currencyCode: 'select',
  periodCode: 'select',
  costingDate: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type BomMaterialCostHeaderField = keyof typeof BOMMATERIALCOSTHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const BOMMATERIALCOSTHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'modelCode',
  'materialType',
  'productCode',
  'productDescription',
  'currencyCode',
  'periodCode',
  'costingDateStart',
  'costingDateEnd',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof BomMaterialCostHeaderQuery)[]

export type BomMaterialCostHeaderQueryField =
  | (typeof BOMMATERIALCOSTHEADER_QUERY_STRING_FIELDS)[number]
  | 'modelMonthlyAverageCost' | 'productMonthlyCost' | 'productMonthlyCalculation' | 'latestPurchaseCost' | 'standardCost'

/** 高级查询抽屉全部字段（含数值） */
export const BOMMATERIALCOSTHEADER_QUERY_FIELDS: readonly BomMaterialCostHeaderQueryField[] = [
  ...BOMMATERIALCOSTHEADER_QUERY_STRING_FIELDS,
  'modelMonthlyAverageCost',
  'productMonthlyCost',
  'productMonthlyCalculation',
  'latestPurchaseCost',
  'standardCost',
]

/**
 * BOM 物料成本汇总表字段 i18n：index / BomMaterialCostHeaderForm 统一入口
 */
export function useBomMaterialCostHeaderI18n() {
  const ef = useEntityFieldI18n(BOMMATERIALCOSTHEADER_ENTITY_SLUG)

  function ph(field: BomMaterialCostHeaderField): string {
    return ef.placeholder(field, BOMMATERIALCOSTHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: BomMaterialCostHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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

/** 材料成本页沿用的字段清单别名 */
export const BOMMATERIALCOST_LIST_FIELDS = BOMMATERIALCOSTHEADER_LIST_FIELDS

/** 材料成本页沿用的查询字符串字段别名 */
export const BOMMATERIALCOST_QUERY_STRING_FIELDS = BOMMATERIALCOSTHEADER_QUERY_STRING_FIELDS

/** 材料成本页沿用的查询字段别名 */
export const BOMMATERIALCOST_QUERY_FIELDS = BOMMATERIALCOSTHEADER_QUERY_FIELDS

/** 材料成本页沿用的实体自称键别名 */
export const BOMMATERIALCOST_SELF_I18N_KEY = BOMMATERIALCOSTHEADER_SELF_I18N_KEY
