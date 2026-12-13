// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/output/assy-output/composables
// 文件名称：useAssyOutputHeaderMasterContext.ts
// 功能描述：组立日报主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { AssyOutputHeader } from '@/types/logistics/manufacturing/output/assyOutputHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type AssyOutputHeaderRowRecord = AssyOutputHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface AssyOutputHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<AssyOutputHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const assyOutputHeaderMasterContextKey: InjectionKey<AssyOutputHeaderMasterContext> = Symbol('assy-outputMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {AssyOutputHeaderMasterContext} 主表上下文
 */
export function provideAssyOutputHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): AssyOutputHeaderMasterContext {
  const selecmedMasterRow = ref<AssyOutputHeaderRowRecord | null>(null)
  const ctx: AssyOutputHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(assyOutputHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {AssyOutputHeaderMasterContext} 主表上下文
 */
export function useAssyOutputHeaderMasterContext(): AssyOutputHeaderMasterContext {
  const ctx = inject(assyOutputHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useAssyOutputHeaderMasterContext must be used within assy-output index')
  }
  return ctx
}
