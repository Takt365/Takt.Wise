// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/procurement/purchase-order/composables
// 文件名称：usePurchaseOrderHeaderMasterContext.ts
// 功能描述：Takt采购订单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PurchaseOrderHeader } from '@/types/logistics/procurement/purchaseOrderHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PurchaseOrderHeaderRowRecord = PurchaseOrderHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PurchaseOrderHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PurchaseOrderHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const purchaseOrderHeaderMasterContextKey: InjectionKey<PurchaseOrderHeaderMasterContext> = Symbol('purchase-orderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {PurchaseOrderHeaderMasterContext} 主表上下文
 */
export function providePurchaseOrderHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): PurchaseOrderHeaderMasterContext {
  const selecmedMasterRow = ref<PurchaseOrderHeaderRowRecord | null>(null)
  const ctx: PurchaseOrderHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(purchaseOrderHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PurchaseOrderHeaderMasterContext} 主表上下文
 */
export function usePurchaseOrderHeaderMasterContext(): PurchaseOrderHeaderMasterContext {
  const ctx = inject(purchaseOrderHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePurchaseOrderHeaderMasterContext must be used within purchase-order index')
  }
  return ctx
}
