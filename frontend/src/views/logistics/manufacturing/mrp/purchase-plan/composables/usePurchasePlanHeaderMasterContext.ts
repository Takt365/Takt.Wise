// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/mrp/purchase-plan/composables
// 文件名称：usePurchasePlanHeaderMasterContext.ts
// 功能描述：采购计划实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PurchasePlanHeader } from '@/types/logistics/manufacturing/mrp/purchasePlanHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PurchasePlanHeaderRowRecord = PurchasePlanHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PurchasePlanHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PurchasePlanHeaderRowRecord | null>
}

const purchasePlanHeaderMasterContextKey: InjectionKey<PurchasePlanHeaderMasterContext> = Symbol('purchase-planMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {PurchasePlanHeaderMasterContext} 主表上下文
 */
export function providePurchasePlanHeaderMasterContext(): PurchasePlanHeaderMasterContext {
  const selecmedMasterRow = ref<PurchasePlanHeaderRowRecord | null>(null)
  const ctx: PurchasePlanHeaderMasterContext = { selecmedMasterRow }
  provide(purchasePlanHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PurchasePlanHeaderMasterContext} 主表上下文
 */
export function usePurchasePlanHeaderMasterContext(): PurchasePlanHeaderMasterContext {
  const ctx = inject(purchasePlanHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePurchasePlanHeaderMasterContext must be used within purchase-plan index')
  }
  return ctx
}
