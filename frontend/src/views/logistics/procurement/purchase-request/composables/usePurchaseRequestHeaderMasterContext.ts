// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/procurement/purchase-request/composables
// 文件名称：usePurchaseRequestHeaderMasterContext.ts
// 功能描述：采购申请实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PurchaseRequestHeader } from '@/types/logistics/procurement/purchaseRequestHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PurchaseRequestHeaderRowRecord = PurchaseRequestHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PurchaseRequestHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PurchaseRequestHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const purchaseRequestHeaderMasterContextKey: InjectionKey<PurchaseRequestHeaderMasterContext> = Symbol('purchase-requestMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {PurchaseRequestHeaderMasterContext} 主表上下文
 */
export function providePurchaseRequestHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): PurchaseRequestHeaderMasterContext {
  const selecmedMasterRow = ref<PurchaseRequestHeaderRowRecord | null>(null)
  const ctx: PurchaseRequestHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(purchaseRequestHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PurchaseRequestHeaderMasterContext} 主表上下文
 */
export function usePurchaseRequestHeaderMasterContext(): PurchaseRequestHeaderMasterContext {
  const ctx = inject(purchaseRequestHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePurchaseRequestHeaderMasterContext must be used within purchase-request index')
  }
  return ctx
}
