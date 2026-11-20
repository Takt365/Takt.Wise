// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mds/sales-forecast/composables
// 文件名称：useSalesForecastI18n.ts
// 功能描述：销售预测实体字段清单 + useSalesForecastHeaderI18n（字段名映射一次，文案由 entity.salesforecastheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { SalesForecastHeaderQuery } from '@/types/logistics/manufacturing/mds/salesForecastHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktSalesForecastHeaderI18nSeedData 一致的实体 slug */
export const SALESFORECASTHEADER_ENTITY_SLUG = 'salesforecastheader'

/** entity.salesforecastheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const SALESFORECASTHEADER_SELF_I18N_KEY = buildEntitySelfI18nKey(SALESFORECASTHEADER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const SALESFORECASTHEADER_LIST_FIELDS = [
  'salesForecastCode',
  'planDate',
  'receiveDate',
  'receiveVersionNo',
  'salesProduct',
  'productCategoryCode',
  'profitCenterCode',
  'modelCode',
  'materialCode',
  'materialDescription',
  'plannedBatch',
  'customerCode',
  'customerName1',
  'plannerGroupCode',
  'plannerGroupName',
  'totalQuantity',
  'totalAmount',
  'convertedQuantity',
  'convertedAmount',
  'plannedProductionTime',
  'planStatus',
  'convertedStatus',
  'planDescription',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const SALESFORECASTHEADER_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  numberingRuleCode: 'select',
  salesForecastCode: 'optional',
  planDate: 'select',
  receiveDate: 'select',
  receiveVersionNo: 'select',
  salesProduct: 'required',
  productCategoryCode: 'select',
  profitCenterCode: 'optional',
  modelCode: 'optional',
  materialCode: 'select',
  materialDescription: 'optional',
  plannedBatch: 'optional',
  customerCode: 'optional',
  customerName1: 'optional',
  plannerGroupCode: 'optional',
  plannerGroupName: 'optional',
  totalQuantity: 'select',
  totalAmount: 'select',
  convertedQuantity: 'select',
  convertedAmount: 'select',
  plannedProductionTime: 'optional',
  planStatus: 'select',
  convertedStatus: 'select',
  planDescription: 'optional',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type SalesForecastHeaderField = keyof typeof SALESFORECASTHEADER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const SALESFORECASTHEADER_QUERY_STRING_FIELDS = [
  'cultureCode',
  'salesForecastCode',
  'planDateStart',
  'planDateEnd',
  'receiveDateStart',
  'receiveDateEnd',
  'salesProduct',
  'productCategoryCode',
  'profitCenterCode',
  'modelCode',
  'materialCode',
  'materialDescription',
  'plannedBatch',
  'customerCode',
  'customerName1',
  'plannerGroupCode',
  'plannerGroupName',
  'planDescription',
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
] as const satisfies readonly (keyof SalesForecastHeaderQuery)[]

export type SalesForecastHeaderQueryField =
  | (typeof SALESFORECASTHEADER_QUERY_STRING_FIELDS)[number]
  | 'receiveVersionNo' | 'totalQuantity' | 'totalAmount' | 'convertedQuantity' | 'convertedAmount' | 'plannedProductionTime' | 'planStatus' | 'convertedStatus' | 'approvalStatus'

/** 高级查询抽屉全部字段（含数值） */
export const SALESFORECASTHEADER_QUERY_FIELDS: readonly SalesForecastHeaderQueryField[] = [
  ...SALESFORECASTHEADER_QUERY_STRING_FIELDS,
  'receiveVersionNo',
  'totalQuantity',
  'totalAmount',
  'convertedQuantity',
  'convertedAmount',
  'plannedProductionTime',
  'planStatus',
  'convertedStatus',
  'approvalStatus',
]

/**
 * Takt销售预测实体字段 i18n：index / SalesForecastHeaderForm 统一入口
 */
export function useSalesForecastHeaderI18n() {
  const ef = useEntityFieldI18n(SALESFORECASTHEADER_ENTITY_SLUG)

  function ph(field: SalesForecastHeaderField): string {
    return ef.placeholder(field, SALESFORECASTHEADER_PLACEHOLDER[field])
  }

  function queryPh(field: SalesForecastHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
