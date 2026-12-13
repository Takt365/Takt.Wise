// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/sales/condition-item/composables
// 文件名称：useConditionItemMasterContext.ts
// 功能描述：销售条件行实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SalesConditionLine } from '@/types/logistics/sales/conditionLine.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SalesConditionLineRowRecord = SalesConditionLine | Record<string, unknown>

/** 主表选中行上下文 */
export interface SalesConditionLineMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SalesConditionLineRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const salesConditionLineMasterContextKey: InjectionKey<SalesConditionLineMasterContext> = Symbol('price-itemMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SalesConditionLineMasterContext} 主表上下文
 */
export function provideSalesConditionLineMasterContext(listPeriodRange?: Ref<[string, string] | null>): SalesConditionLineMasterContext {
  const selecmedMasterRow = ref<SalesConditionLineRowRecord | null>(null)
  const ctx: SalesConditionLineMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(salesConditionLineMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SalesConditionLineMasterContext} 主表上下文
 */
export function useSalesConditionLineMasterContext(): SalesConditionLineMasterContext {
  const ctx = inject(salesConditionLineMasterContextKey)
  if (!ctx) {
    throw new Error('useSalesConditionLineMasterContext must be used within price-item index')
  }
  return ctx
}
