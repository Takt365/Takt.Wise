// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/accounting/financial/countersign/composables
// 文件名称：useCountersignHeaderMasterContext.ts
// 功能描述：会签单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { CountersignHeader } from '@/types/accounting/financial/countersignHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type CountersignHeaderRowRecord = CountersignHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface CountersignHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<CountersignHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const countersignHeaderMasterContextKey: InjectionKey<CountersignHeaderMasterContext> = Symbol('countersignHeaderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {CountersignHeaderMasterContext} 主表上下文
 */
export function provideCountersignHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): CountersignHeaderMasterContext {
  const selecmedMasterRow = ref<CountersignHeaderRowRecord | null>(null)
  const ctx: CountersignHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(countersignHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {CountersignHeaderMasterContext} 主表上下文
 */
export function useCountersignHeaderMasterContext(): CountersignHeaderMasterContext {
  const ctx = inject(countersignHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useCountersignHeaderMasterContext must be used within countersign index')
  }
  return ctx
}
