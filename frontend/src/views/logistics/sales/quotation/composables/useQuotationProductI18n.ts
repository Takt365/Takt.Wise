// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/sales/quotation/composables
// 文件名称：useQuotationItemI18n.ts
// 功能描述：SalesQuotationProduct字段清单 + useSalesQuotationProductI18n（字段名映射一次，文案由 entity.salesquotationproduct.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { SalesQuotationProductQuery } from '@/types/logistics/sales/quotationProduct.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktSalesQuotationProductI18nSeedData 一致的实体 slug */
export const SALESQUOTATIONPRODUCT_ENTITY_SLUG = 'salesquotationproduct'

/** entity.salesquotationproduct._self 静态属性（导入组件 entity-i18n-key 等） */
export const SALESQUOTATIONPRODUCT_SELF_I18N_KEY = buildEntitySelfI18nKey(SALESQUOTATIONPRODUCT_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const SALESQUOTATIONPRODUCT_LIST_FIELDS = [
  'salesQuotationHeaderId',
  'salesQuotationCode',
  'lineNumber',
  'modelCode',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'hsCode',
  'salesUnit',
  'quotationQuantity',
  'salesPerUnit',
  'quotationUnitPrice',
  'quotationUnitPriceMoving',
  'quotationUnitPriceStandard',
  'quotationUnitPricePurchase',
  'stdMinutes',
  'stdShorts',
  'materialCostMoving',
  'materialCostStandard',
  'materialCostPurchase',
  'laborCost',
  'manufacturingCost',
  'packagingCost',
  'transportationCost',
  'customsCost',
  'moldCost',
  'developmentCost',
  'managementCost',
  'riskCost',
  'unitCostMoving',
  'unitCostStandard',
  'unitCostPurchase',
  'profitRate',
  'profitAmountMoving',
  'profitAmountStandard',
  'profitAmountPurchase',
  'suggestedUnitPriceMoving',
  'suggestedUnitPriceStandard',
  'suggestedUnitPricePurchase',
  'costingDate',
  'isPriceOverridden',
  'discountRate',
  'discountAmount',
  'taxCode',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'quotationAmountMoving',
  'quotationAmountStandard',
  'quotationAmountPurchase',
  'pricingDate',
  'grossWeight',
  'netWeight',
  'weightUnit',
  'volume',
  'volumeUnit',
  'profitCenterCode',
  'isObsolete',
] as const

/** 明细右栏 panel 默认展示列（不含主键 id；含 action） */
export const SALESQUOTATIONPRODUCT_DEFAULT_VISIBLE_COLUMN_KEYS = [
  'lineNumber',
  'modelCode',
  'materialCode',
  'materialDescription',
  'hsCode',
  'salesUnit',
  'quotationQuantity',
  'quotationUnitPrice',
  'quotationUnitPriceMoving',
  'quotationUnitPriceStandard',
  'quotationUnitPricePurchase',
  'stdMinutes',
  'stdShorts',
  'materialCostMoving',
  'materialCostStandard',
  'materialCostPurchase',
  'laborCost',
  'manufacturingCost',
  'packagingCost',
  'transportationCost',
  'customsCost',
  'moldCost',
  'developmentCost',
  'managementCost',
  'riskCost',
  'unitCostMoving',
  'unitCostStandard',
  'unitCostPurchase',
  'profitRate',
  'profitAmountMoving',
  'profitAmountStandard',
  'profitAmountPurchase',
  'suggestedUnitPriceMoving',
  'suggestedUnitPriceStandard',
  'suggestedUnitPricePurchase',
  'quotationAmountMoving',
  'quotationAmountStandard',
  'quotationAmountPurchase',
  'costingDate',
  'action',
] as const

/** 明细右栏 panel 合计列（当前页 dataSource 数值字段求和） */
export const SALESQUOTATIONPRODUCT_SUMMARY_SUM_FIELDS = [
  'quotationQuantity',
  'salesPerUnit',
  'quotationUnitPrice',
  'stdMinutes',
  'stdShorts',
  'materialCostMoving',
  'materialCostStandard',
  'materialCostPurchase',
  'laborCost',
  'manufacturingCost',
  'packagingCost',
  'transportationCost',
  'customsCost',
  'moldCost',
  'developmentCost',
  'managementCost',
  'riskCost',
  'unitCostMoving',
  'unitCostStandard',
  'unitCostPurchase',
  'profitAmountMoving',
  'profitAmountStandard',
  'profitAmountPurchase',
  'discountRate',
  'discountAmount',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'quotationAmountMoving',
  'quotationAmountStandard',
  'quotationAmountPurchase',
  'grossWeight',
  'netWeight',
  'volume',
  'isObsolete',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const SALESQUOTATIONPRODUCT_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  lineNumber: 'optional',
  modelCode: 'select',
  materialCode: 'select',
  materialDescription: 'optional',
  materialSpecification: 'optional',
  hsCode: 'required',
  salesUnit: 'select',
  quotationQuantity: 'select',
  salesPerUnit: 'select',
  quotationUnitPrice: 'select',
  packagingCost: 'select',
  transportationCost: 'select',
  customsCost: 'select',
  moldCost: 'select',
  developmentCost: 'select',
  managementCost: 'select',
  riskCost: 'select',
  discountRate: 'select',
  discountAmount: 'select',
  taxCode: 'optional',
  taxIncludedAmount: 'select',
  untaxedAmount: 'select',
  taxAmount: 'select',
  quotationAmountMoving: 'select',
  quotationAmountStandard: 'select',
  quotationAmountPurchase: 'select',
  pricingDate: 'optional',
  grossWeight: 'optional',
  netWeight: 'optional',
  weightUnit: 'optional',
  volume: 'optional',
  volumeUnit: 'optional',
  profitCenterCode: 'optional',
  isObsolete: 'select',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type SalesQuotationProductField = keyof typeof SALESQUOTATIONPRODUCT_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const SALESQUOTATIONPRODUCT_QUERY_STRING_FIELDS = [
  'cultureCode',
  'salesQuotationCode',
  'materialCode',
  'materialDescription',
  'materialSpecification',
  'hsCode',
  'salesUnit',
  'taxCode',
  'pricingDateStart',
  'pricingDateEnd',
  'weightUnit',
  'volumeUnit',
  'profitCenterCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof SalesQuotationProductQuery)[]

export type SalesQuotationProductQueryField =
  | (typeof SALESQUOTATIONPRODUCT_QUERY_STRING_FIELDS)[number]
  | 'lineNumber' | 'quotationQuantity' | 'salesPerUnit' | 'quotationUnitPrice' | 'discountRate' | 'discountAmount' | 'taxIncludedAmount' | 'untaxedAmount' | 'taxAmount' | 'quotationAmountMoving' | 'quotationAmountStandard' | 'quotationAmountPurchase' | 'grossWeight' | 'netWeight' | 'volume' | 'isObsolete'

/** 高级查询抽屉全部字段（含数值） */
export const SALESQUOTATIONPRODUCT_QUERY_FIELDS: readonly SalesQuotationProductQueryField[] = [
  ...SALESQUOTATIONPRODUCT_QUERY_STRING_FIELDS,
  'lineNumber',
  'quotationQuantity',
  'salesPerUnit',
  'quotationUnitPrice',
  'discountRate',
  'discountAmount',
  'taxIncludedAmount',
  'untaxedAmount',
  'taxAmount',
  'quotationAmountMoving',
  'quotationAmountStandard',
  'quotationAmountPurchase',
  'grossWeight',
  'netWeight',
  'volume',
  'isObsolete',
]

/**
 * SalesQuotationProduct字段 i18n：index / quotation-item-form 统一入口
 */
export function useSalesQuotationProductI18n() {
  const ef = useEntityFieldI18n(SALESQUOTATIONPRODUCT_ENTITY_SLUG)

  function ph(field: SalesQuotationProductField): string {
    return ef.placeholder(field, SALESQUOTATIONPRODUCT_PLACEHOLDER[field])
  }

  function queryPh(field: SalesQuotationProductQueryField, kind: EntityFieldPlaceholderKind): string {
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
