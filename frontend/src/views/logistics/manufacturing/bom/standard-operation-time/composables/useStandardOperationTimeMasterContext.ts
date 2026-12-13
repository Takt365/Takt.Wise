// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/bom/standard-operation-time/composables
// 文件名称：useStandardOperationTimeMasterContext.ts
// 功能描述：标准工时实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { StandardOperationTime } from '@/types/logistics/manufacturing/bom/standardOperationTime.types'

/** 主表选中行上下文 */
export interface StandardOperationTimeMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<StandardOperationTime | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const standardOperationTimeMasterContextKey: InjectionKey<StandardOperationTimeMasterContext> = Symbol('standard-operation-timeMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {StandardOperationTimeMasterContext} 主表上下文
 */
export function provideStandardOperationTimeMasterContext(listPeriodRange?: Ref<[string, string] | null>): StandardOperationTimeMasterContext {
  const selecmedMasterRow = ref<StandardOperationTime | null>(null)
  const ctx: StandardOperationTimeMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(standardOperationTimeMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {StandardOperationTimeMasterContext} 主表上下文
 */
export function useStandardOperationTimeMasterContext(): StandardOperationTimeMasterContext {
  const ctx = inject(standardOperationTimeMasterContextKey)
  if (!ctx) {
    throw new Error('useStandardOperationTimeMasterContext must be used within standard-operation-time index')
  }
  return ctx
}
