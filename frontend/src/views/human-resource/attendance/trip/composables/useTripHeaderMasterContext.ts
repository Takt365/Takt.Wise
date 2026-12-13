// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/human-resource/attendance/trip/composables
// 文件名称：useTripHeaderMasterContext.ts
// 功能描述：出差申请主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { TripHeader } from '@/types/human-resource/attendance/tripHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type TripHeaderRowRecord = TripHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface TripHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<TripHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const tripHeaderMasterContextKey: InjectionKey<TripHeaderMasterContext> = Symbol('tripMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {TripHeaderMasterContext} 主表上下文
 */
export function provideTripHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): TripHeaderMasterContext {
  const selecmedMasterRow = ref<TripHeaderRowRecord | null>(null)
  const ctx: TripHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(tripHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {TripHeaderMasterContext} 主表上下文
 */
export function useTripHeaderMasterContext(): TripHeaderMasterContext {
  const ctx = inject(tripHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useTripHeaderMasterContext must be used within trip index')
  }
  return ctx
}
