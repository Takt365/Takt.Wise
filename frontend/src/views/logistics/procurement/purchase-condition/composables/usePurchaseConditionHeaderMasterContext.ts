// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/procurement/purchase-condition/composables
// 文件名称：usePurchaseConditionHeaderMasterContext.ts
// 功能描述：采购条件实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PurchaseConditionHeader } from '@/types/logistics/procurement/purchaseConditionHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PurchaseConditionHeaderRowRecord = PurchaseConditionHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PurchaseConditionHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PurchaseConditionHeaderRowRecord | null>
}

const purchaseConditionHeaderMasterContextKey: InjectionKey<PurchaseConditionHeaderMasterContext> = Symbol('purchase-conditionMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {PurchaseConditionHeaderMasterContext} 主表上下文
 */
export function providePurchaseConditionHeaderMasterContext(): PurchaseConditionHeaderMasterContext {
  const selecmedMasterRow = ref<PurchaseConditionHeaderRowRecord | null>(null)
  const ctx: PurchaseConditionHeaderMasterContext = { selecmedMasterRow }
  provide(purchaseConditionHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PurchaseConditionHeaderMasterContext} 主表上下文
 */
export function usePurchaseConditionHeaderMasterContext(): PurchaseConditionHeaderMasterContext {
  const ctx = inject(purchaseConditionHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePurchaseConditionHeaderMasterContext must be used within purchase-condition index')
  }
  return ctx
}
