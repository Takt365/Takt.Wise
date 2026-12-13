// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/sales/condition/composables
// 文件名称：useSalesConditionMasterContext.ts
// 功能描述：销售条件实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SalesConditionHeader } from '@/types/logistics/sales/conditionHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SalesConditionRowRecord = SalesConditionHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface SalesConditionMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SalesConditionRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const salesConditionMasterContextKey: InjectionKey<SalesConditionMasterContext> = Symbol('conditionMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SalesConditionMasterContext} 主表上下文
 */
export function provideSalesConditionMasterContext(listPeriodRange?: Ref<[string, string] | null>): SalesConditionMasterContext {
  const selecmedMasterRow = ref<SalesConditionRowRecord | null>(null)
  const ctx: SalesConditionMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(salesConditionMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SalesConditionMasterContext} 主表上下文
 */
export function useSalesConditionMasterContext(): SalesConditionMasterContext {
  const ctx = inject(salesConditionMasterContextKey)
  if (!ctx) {
    throw new Error('useSalesConditionMasterContext must be used within condition index')
  }
  return ctx
}
