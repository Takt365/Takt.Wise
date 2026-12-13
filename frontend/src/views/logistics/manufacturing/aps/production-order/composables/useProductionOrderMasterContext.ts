// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/output/production-order/composables
// 文件名称：useProductionOrderMasterContext.ts
// 功能描述：生产工单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { ProductionOrder } from '@/types/logistics/manufacturing/aps/productionOrder.types'

/** 主表选中行上下文 */
export interface ProductionOrderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<ProductionOrder | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const productionOrderMasterContextKey: InjectionKey<ProductionOrderMasterContext> = Symbol('production-orderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {ProductionOrderMasterContext} 主表上下文
 */
export function provideProductionOrderMasterContext(listPeriodRange?: Ref<[string, string] | null>): ProductionOrderMasterContext {
  const selecmedMasterRow = ref<ProductionOrder | null>(null)
  const ctx: ProductionOrderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(productionOrderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {ProductionOrderMasterContext} 主表上下文
 */
export function useProductionOrderMasterContext(): ProductionOrderMasterContext {
  const ctx = inject(productionOrderMasterContextKey)
  if (!ctx) {
    throw new Error('useProductionOrderMasterContext must be used within production-order index')
  }
  return ctx
}
