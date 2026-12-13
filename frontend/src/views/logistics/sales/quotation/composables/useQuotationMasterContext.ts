// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/sales/quotation/composables
// 文件名称：useQuotationMasterContext.ts
// 功能描述：销售报价实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SalesQuotationHeader } from '@/types/logistics/sales/quotationHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SalesQuotationRowRecord = SalesQuotationHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface SalesQuotationMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SalesQuotationRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const salesQuotationMasterContextKey: InjectionKey<SalesQuotationMasterContext> = Symbol('quotationMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SalesQuotationMasterContext} 主表上下文
 */
export function provideSalesQuotationMasterContext(listPeriodRange?: Ref<[string, string] | null>): SalesQuotationMasterContext {
  const selecmedMasterRow = ref<SalesQuotationRowRecord | null>(null)
  const ctx: SalesQuotationMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(salesQuotationMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SalesQuotationMasterContext} 主表上下文
 */
export function useSalesQuotationMasterContext(): SalesQuotationMasterContext {
  const ctx = inject(salesQuotationMasterContextKey)
  if (!ctx) {
    throw new Error('useSalesQuotationMasterContext must be used within quotation index')
  }
  return ctx
}
