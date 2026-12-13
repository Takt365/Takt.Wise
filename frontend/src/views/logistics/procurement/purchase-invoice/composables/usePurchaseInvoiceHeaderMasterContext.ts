// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/procurement/purchase-invoice/composables
// 文件名称：usePurchaseInvoiceHeaderMasterContext.ts
// 功能描述：采购发票主表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PurchaseInvoiceHeader } from '@/types/logistics/procurement/purchaseInvoiceHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PurchaseInvoiceHeaderRowRecord = PurchaseInvoiceHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PurchaseInvoiceHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PurchaseInvoiceHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const purchaseInvoiceHeaderMasterContextKey: InjectionKey<PurchaseInvoiceHeaderMasterContext> = Symbol('purchase-invoiceMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {PurchaseInvoiceHeaderMasterContext} 主表上下文
 */
export function providePurchaseInvoiceHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): PurchaseInvoiceHeaderMasterContext {
  const selecmedMasterRow = ref<PurchaseInvoiceHeaderRowRecord | null>(null)
  const ctx: PurchaseInvoiceHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(purchaseInvoiceHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PurchaseInvoiceHeaderMasterContext} 主表上下文
 */
export function usePurchaseInvoiceHeaderMasterContext(): PurchaseInvoiceHeaderMasterContext {
  const ctx = inject(purchaseInvoiceHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePurchaseInvoiceHeaderMasterContext must be used within purchase-invoice index')
  }
  return ctx
}
