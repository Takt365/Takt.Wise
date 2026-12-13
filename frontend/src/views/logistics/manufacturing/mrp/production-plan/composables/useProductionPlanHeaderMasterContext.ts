// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/mrp/production-plan/composables
// 文件名称：useProductionPlanHeaderMasterContext.ts
// 功能描述：生产计划实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { ProductionPlanHeader } from '@/types/logistics/manufacturing/mrp/productionPlanHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type ProductionPlanHeaderRowRecord = ProductionPlanHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface ProductionPlanHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<ProductionPlanHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const productionPlanHeaderMasterContextKey: InjectionKey<ProductionPlanHeaderMasterContext> = Symbol('production-planMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {ProductionPlanHeaderMasterContext} 主表上下文
 */
export function provideProductionPlanHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): ProductionPlanHeaderMasterContext {
  const selecmedMasterRow = ref<ProductionPlanHeaderRowRecord | null>(null)
  const ctx: ProductionPlanHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(productionPlanHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {ProductionPlanHeaderMasterContext} 主表上下文
 */
export function useProductionPlanHeaderMasterContext(): ProductionPlanHeaderMasterContext {
  const ctx = inject(productionPlanHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useProductionPlanHeaderMasterContext must be used within production-plan index')
  }
  return ctx
}
