// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/accounting/financial/inventory-provision/composables
// 文件名称：useInventoryProvisionI18n.ts
// 功能描述：存货跌价准备计提单据主表字段清单 + useInventoryProvisionHeaderI18n（字段名映射一次，文案由 entity.inventoryprovisionheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { InventoryProvisionHeaderQuery } from '@/types/accounting/financial/inventoryProvisionHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktInventoryProvisionHeaderI18nSeedData 一致的实体 slug */
export const INVENTORYPROVISIONHEADER_ENTITY_SLUG = 'inventoryprovisionheader'

/** entity.inventoryprovisionheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const INVENTORYPROVISIONHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(INVENTORYPROVISIONHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const INVENTORYPROVISIONHEADER_LIST_FIELDS = [
  'inventoryProvisionCode',
  'inventoryProvisionTitle',
  'periodCode',
  'provisionDate',
  'measurementBasis',
  'provisionScope',
  'currencyCode',
  'totalExtendedCost',
  'totalAgingReserve',
  'totalNrvReserve',
  'totalFinalReserve',
  'totalAdjustmentsReserve',
  'totalBStockReserve',
  'totalCStockReserve',
  'totalReserve',
  'totalCurrentReserve',
  'totalAddReserveRequired',
  'inventoryProvisionStatus',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const INVENTORYPROVISIONHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  numberingRuleCode: 'select',
  inventoryProvisionCode: 'optional',
  inventoryProvisionTitle: 'required',
  periodCode: 'required',
  provisionDate: 'select',
  measurementBasis: 'select',
  provisionScope: 'select',
  currencyCode: 'select',
  totalExtendedCost: 'select',
  totalAgingReserve: 'select',
  totalNrvReserve: 'select',
  totalFinalReserve: 'select',
  totalAdjustmentsReserve: 'select',
  totalBStockReserve: 'select',
  totalCStockReserve: 'select',
  totalReserve: 'select',
  totalCurrentReserve: 'select',
  totalAddReserveRequired: 'select',
  inventoryProvisionStatus: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type InventoryProvisionHeaderField = keyof typeof INVENTORYPROVISIONHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const INVENTORYPROVISIONHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'inventoryProvisionCode',
  'inventoryProvisionTitle',
  'periodCode',
  'provisionDateStart',
  'provisionDateEnd',
  'currencyCode',
  'initiatorId',
  'initiatedAtStart',
  'initiatedAtEnd',
  'approvedBy',
  'approvedAtStart',
  'approvedAtEnd',
  'flowInstanceId',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof InventoryProvisionHeaderQuery)[]

export type InventoryProvisionHeaderQueryField =
  | (typeof INVENTORYPROVISIONHEADER_QUERY_STRING_FIELDS)[number]
  | 'measurementBasis' | 'provisionScope' | 'totalExtendedCost' | 'totalAgingReserve' | 'totalNrvReserve' | 'totalFinalReserve' | 'totalAdjustmentsReserve' | 'totalBStockReserve' | 'totalCStockReserve' | 'totalReserve' | 'totalCurrentReserve' | 'totalAddReserveRequired' | 'inventoryProvisionStatus' | 'approvalStatus'

/** 高级查询抽屉全部字段（含数值） */
export const INVENTORYPROVISIONHEADER_QUERY_FIELDS: readonly InventoryProvisionHeaderQueryField[] = [
  ...INVENTORYPROVISIONHEADER_QUERY_STRING_FIELDS,
  'measurementBasis',
  'provisionScope',
  'totalExtendedCost',
  'totalAgingReserve',
  'totalNrvReserve',
  'totalFinalReserve',
  'totalAdjustmentsReserve',
  'totalBStockReserve',
  'totalCStockReserve',
  'totalReserve',
  'totalCurrentReserve',
  'totalAddReserveRequired',
  'inventoryProvisionStatus',
  'approvalStatus',
]

/**
 * 存货跌价准备计提单据主表字段 i18n：index / InventoryProvisionHeaderForm 统一入口
 */
export function useInventoryProvisionHeaderI18n() {
  const ef = useEntityFieldI18n(INVENTORYPROVISIONHEADER_ENTITY_SLUG)

  function ph(field: InventoryProvisionHeaderField): string {
    return ef.placeholder(field, INVENTORYPROVISIONHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: InventoryProvisionHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
