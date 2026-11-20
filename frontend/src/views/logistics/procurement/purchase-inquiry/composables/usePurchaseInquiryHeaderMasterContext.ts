// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/procurement/purchase-inquiry/composables
// 文件名称：usePurchaseInquiryHeaderMasterContext.ts
// 功能描述：采购询价实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PurchaseInquiryHeader } from '@/types/logistics/procurement/purchaseInquiryHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PurchaseInquiryHeaderRowRecord = PurchaseInquiryHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PurchaseInquiryHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PurchaseInquiryHeaderRowRecord | null>
}

const purchaseInquiryHeaderMasterContextKey: InjectionKey<PurchaseInquiryHeaderMasterContext> = Symbol('purchase-inquiryMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {PurchaseInquiryHeaderMasterContext} 主表上下文
 */
export function providePurchaseInquiryHeaderMasterContext(): PurchaseInquiryHeaderMasterContext {
  const selecmedMasterRow = ref<PurchaseInquiryHeaderRowRecord | null>(null)
  const ctx: PurchaseInquiryHeaderMasterContext = { selecmedMasterRow }
  provide(purchaseInquiryHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PurchaseInquiryHeaderMasterContext} 主表上下文
 */
export function usePurchaseInquiryHeaderMasterContext(): PurchaseInquiryHeaderMasterContext {
  const ctx = inject(purchaseInquiryHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePurchaseInquiryHeaderMasterContext must be used within purchase-inquiry index')
  }
  return ctx
}
