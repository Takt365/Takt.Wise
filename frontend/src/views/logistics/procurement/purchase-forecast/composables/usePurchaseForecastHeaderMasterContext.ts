// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/procurement/purchase-forecast/composables
// 文件名称：usePurchaseForecastHeaderMasterContext.ts
// 功能描述：采购预测实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PurchaseForecastHeader } from '@/types/logistics/procurement/purchaseForecastHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PurchaseForecastHeaderRowRecord = PurchaseForecastHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PurchaseForecastHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PurchaseForecastHeaderRowRecord | null>
}

const purchaseForecastHeaderMasterContextKey: InjectionKey<PurchaseForecastHeaderMasterContext> = Symbol('purchase-forecastMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {PurchaseForecastHeaderMasterContext} 主表上下文
 */
export function providePurchaseForecastHeaderMasterContext(): PurchaseForecastHeaderMasterContext {
  const selecmedMasterRow = ref<PurchaseForecastHeaderRowRecord | null>(null)
  const ctx: PurchaseForecastHeaderMasterContext = { selecmedMasterRow }
  provide(purchaseForecastHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PurchaseForecastHeaderMasterContext} 主表上下文
 */
export function usePurchaseForecastHeaderMasterContext(): PurchaseForecastHeaderMasterContext {
  const ctx = inject(purchaseForecastHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePurchaseForecastHeaderMasterContext must be used within purchase-forecast index')
  }
  return ctx
}
