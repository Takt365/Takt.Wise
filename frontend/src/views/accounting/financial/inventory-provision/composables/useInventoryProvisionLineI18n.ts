// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/inventory-provision/composables
// 文件名称：useInventoryProvisionLineI18n.ts
// 功能描述：InventoryProvisionLine字段清单 + useInventoryProvisionLineI18n（字段名映射一次，文案由 entity.inventoryprovisionline.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { InventoryProvisionLineQuery } from '@/types/accounting/financial/inventoryProvisionLine.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktInventoryProvisionLineI18nSeedData 一致的实体 slug */
export const INVENTORYPROVISIONLINE_ENTITY_SLUG = 'inventoryprovisionline'

/** entity.inventoryprovisionline._self 静态属性（导入组件 entity-i18n-key 等） */
export const INVENTORYPROVISIONLINE_SELF_I18N_KEY = buildEntitySelfI18nKey(INVENTORYPROVISIONLINE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const INVENTORYPROVISIONLINE_LIST_FIELDS = [
  'inventoryProvisionHeaderId',
  'inventoryProvisionCode',
  'lineNumber',
  'itemType',
  'division',
  'category',
  'modelGroup',
  'materialCode',
  'materialDescription',
  'modelCode',
  'valuation',
  'unitCode',
  'stockQuantity',
  'unitCost',
  'extendedCost',
  'sellablePrice',
  'normalQty',
  'bStockQty',
  'bReserveRatio',
  'cStockQty',
  'cReserveRatio',
  'agingReserve',
  'nrvReserve',
  'finalReserve',
  'adjustmentsReserve',
  'bStockReserve',
  'cStockReserve',
  'totalReserve',
  'currentReserve',
  'addReserveRequired',
  'aStockQty1Year',
  'aStockQty2Year',
  'aStockQty3Year',
  'aStockQty4Year',
  'aStockQty5Year',
  'aStockQty6Year',
  'aStockQty7Year',
  'aStockQty8Year',
  'aStockQty9Year',
  'aStockQty10Year',
  'reserveAmount',
  'aBalance1Year',
  'aBalance2Year',
  'aBalance3Year',
  'aBalance4Year',
  'aBalance5Year',
  'aBalance6Year',
  'aBalance7Year',
  'aBalance8Year',
  'aBalance9Year',
  'aBalance10Year',
  'bBalance',
  'cBalance',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const INVENTORYPROVISIONLINE_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'inventoryProvisionHeaderId',
  'inventoryProvisionCode',
  'lineNumber',
  'itemType',
  'division',
  'category',
  'modelGroup',
  'materialCode',
  'materialDescription',
  'modelCode',
  'valuation',
  'unitCode',
  'stockQuantity',
  'unitCost',
  'extendedCost',
  'sellablePrice',
  'normalQty',
  'bStockQty',
  'bReserveRatio',
  'cStockQty',
  'cReserveRatio',
  'agingReserve',
  'nrvReserve',
  'finalReserve',
  'adjustmentsReserve',
  'bStockReserve',
  'cStockReserve',
  'totalReserve',
  'currentReserve',
  'addReserveRequired',
  'aStockQty1Year',
  'aStockQty2Year',
  'aStockQty3Year',
  'aStockQty4Year',
  'aStockQty5Year',
  'aStockQty6Year',
  'aStockQty7Year',
  'aStockQty8Year',
  'aStockQty9Year',
  'aStockQty10Year',
  'reserveAmount',
  'aBalance1Year',
  'aBalance2Year',
  'aBalance3Year',
  'aBalance4Year',
  'aBalance5Year',
  'aBalance6Year',
  'aBalance7Year',
  'aBalance8Year',
  'aBalance9Year',
  'aBalance10Year',
  'bBalance',
  'cBalance',
  'isObsolete',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const INVENTORYPROVISIONLINE_SUMMARY_SUM_FIELDS = [
  'stockQuantity',
  'unitCost',
  'extendedCost',
  'sellablePrice',
  'normalQty',
  'bStockQty',
  'bReserveRatio',
  'cStockQty',
  'cReserveRatio',
  'agingReserve',
  'nrvReserve',
  'finalReserve',
  'adjustmentsReserve',
  'bStockReserve',
  'cStockReserve',
  'totalReserve',
  'currentReserve',
  'addReserveRequired',
  'aStockQty1Year',
  'aStockQty2Year',
  'aStockQty3Year',
  'aStockQty4Year',
  'aStockQty5Year',
  'aStockQty6Year',
  'aStockQty7Year',
  'aStockQty8Year',
  'aStockQty9Year',
  'aStockQty10Year',
  'reserveAmount',
  'aBalance1Year',
  'aBalance2Year',
  'aBalance3Year',
  'aBalance4Year',
  'aBalance5Year',
  'aBalance6Year',
  'aBalance7Year',
  'aBalance8Year',
  'aBalance9Year',
  'aBalance10Year',
  'bBalance',
  'cBalance',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const INVENTORYPROVISIONLINE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  inventoryProvisionCode: 'optional',
  lineNumber: 'select',
  itemType: 'optional',
  division: 'optional',
  category: 'optional',
  modelGroup: 'optional',
  materialCode: 'select',
  materialDescription: 'optional',
  modelCode: 'optional',
  valuation: 'select',
  unitCode: 'optional',
  stockQuantity: 'select',
  unitCost: 'select',
  extendedCost: 'select',
  sellablePrice: 'select',
  normalQty: 'select',
  bStockQty: 'select',
  bReserveRatio: 'select',
  cStockQty: 'select',
  cReserveRatio: 'select',
  agingReserve: 'select',
  nrvReserve: 'select',
  finalReserve: 'select',
  adjustmentsReserve: 'select',
  bStockReserve: 'select',
  cStockReserve: 'select',
  totalReserve: 'select',
  currentReserve: 'select',
  addReserveRequired: 'select',
  aStockQty1Year: 'select',
  aStockQty2Year: 'select',
  aStockQty3Year: 'select',
  aStockQty4Year: 'select',
  aStockQty5Year: 'select',
  aStockQty6Year: 'select',
  aStockQty7Year: 'select',
  aStockQty8Year: 'select',
  aStockQty9Year: 'select',
  aStockQty10Year: 'select',
  reserveAmount: 'select',
  aBalance1Year: 'select',
  aBalance2Year: 'select',
  aBalance3Year: 'select',
  aBalance4Year: 'select',
  aBalance5Year: 'select',
  aBalance6Year: 'select',
  aBalance7Year: 'select',
  aBalance8Year: 'select',
  aBalance9Year: 'select',
  aBalance10Year: 'select',
  bBalance: 'select',
  cBalance: 'select',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type InventoryProvisionLineField = keyof typeof INVENTORYPROVISIONLINE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const INVENTORYPROVISIONLINE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'inventoryProvisionCode',
  'itemType',
  'division',
  'category',
  'modelGroup',
  'materialCode',
  'materialDescription',
  'modelCode',
  'valuation',
  'unitCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof InventoryProvisionLineQuery)[]

export type InventoryProvisionLineQueryField =
  | (typeof INVENTORYPROVISIONLINE_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'stockQuantity' | 'unitCost' | 'extendedCost' | 'sellablePrice' | 'normalQty' | 'bStockQty' | 'bReserveRatio' | 'cStockQty' | 'cReserveRatio' | 'agingReserve' | 'nrvReserve' | 'finalReserve' | 'adjustmentsReserve' | 'bStockReserve' | 'cStockReserve' | 'totalReserve' | 'currentReserve' | 'addReserveRequired' | 'aStockQty1Year' | 'aStockQty2Year' | 'aStockQty3Year' | 'aStockQty4Year' | 'aStockQty5Year' | 'aStockQty6Year' | 'aStockQty7Year' | 'aStockQty8Year' | 'aStockQty9Year' | 'aStockQty10Year' | 'reserveAmount' | 'aBalance1Year' | 'aBalance2Year' | 'aBalance3Year' | 'aBalance4Year' | 'aBalance5Year' | 'aBalance6Year' | 'aBalance7Year' | 'aBalance8Year' | 'aBalance9Year' | 'aBalance10Year' | 'bBalance' | 'cBalance' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const INVENTORYPROVISIONLINE_QUERY_FIELDS: readonly InventoryProvisionLineQueryField[] = [
  ...INVENTORYPROVISIONLINE_QUERY_STRING_FIELDS,
  'lineNumber',
  'stockQuantity',
  'unitCost',
  'extendedCost',
  'sellablePrice',
  'normalQty',
  'bStockQty',
  'bReserveRatio',
  'cStockQty',
  'cReserveRatio',
  'agingReserve',
  'nrvReserve',
  'finalReserve',
  'adjustmentsReserve',
  'bStockReserve',
  'cStockReserve',
  'totalReserve',
  'currentReserve',
  'addReserveRequired',
  'aStockQty1Year',
  'aStockQty2Year',
  'aStockQty3Year',
  'aStockQty4Year',
  'aStockQty5Year',
  'aStockQty6Year',
  'aStockQty7Year',
  'aStockQty8Year',
  'aStockQty9Year',
  'aStockQty10Year',
  'reserveAmount',
  'aBalance1Year',
  'aBalance2Year',
  'aBalance3Year',
  'aBalance4Year',
  'aBalance5Year',
  'aBalance6Year',
  'aBalance7Year',
  'aBalance8Year',
  'aBalance9Year',
  'aBalance10Year',
  'bBalance',
  'cBalance',
  'isObsolete',
]

/**
 * InventoryProvisionLine字段 i18n：index / InventoryProvisionLineForm 统一入口
 */
export function useInventoryProvisionLineI18n() {
  const ef = useEntityFieldI18n(INVENTORYPROVISIONLINE_ENTITY_SLUG)

  function ph(field: InventoryProvisionLineField): string {
    return ef.placeholder(field, INVENTORYPROVISIONLINE_PLACEHOLDER[field])
  }

  function queryPh(field: InventoryProvisionLineQueryField, kind: EntityFieldPlaceholderKind): string {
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
