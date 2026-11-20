// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/mds/sales-forecast/composables
// 文件名称：useSalesForecastHeaderMasterContext.ts
// 功能描述：销售预测实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SalesForecastHeader } from '@/types/logistics/manufacturing/mds/salesForecastHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SalesForecastHeaderRowRecord = SalesForecastHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface SalesForecastHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SalesForecastHeaderRowRecord | null>
}

const salesForecastHeaderMasterContextKey: InjectionKey<SalesForecastHeaderMasterContext> = Symbol('sales-forecastMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {SalesForecastHeaderMasterContext} 主表上下文
 */
export function provideSalesForecastHeaderMasterContext(): SalesForecastHeaderMasterContext {
  const selecmedMasterRow = ref<SalesForecastHeaderRowRecord | null>(null)
  const ctx: SalesForecastHeaderMasterContext = { selecmedMasterRow }
  provide(salesForecastHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SalesForecastHeaderMasterContext} 主表上下文
 */
export function useSalesForecastHeaderMasterContext(): SalesForecastHeaderMasterContext {
  const ctx = inject(salesForecastHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useSalesForecastHeaderMasterContext must be used within sales-forecast index')
  }
  return ctx
}
