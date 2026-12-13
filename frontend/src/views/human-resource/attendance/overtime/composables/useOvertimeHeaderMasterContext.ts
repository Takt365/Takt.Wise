// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/human-resource/attendance/overtimeHeader/composables
// 文件名称：useOvertimeHeaderMasterContext.ts
// 功能描述：加班申请主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { OvertimeHeader } from '@/types/human-resource/attendance/overtimeHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type OvertimeHeaderRowRecord = OvertimeHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface OvertimeHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<OvertimeHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const overtimeHeaderMasterContextKey: InjectionKey<OvertimeHeaderMasterContext> = Symbol('overtimeHeaderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {OvertimeHeaderMasterContext} 主表上下文
 */
export function provideOvertimeHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): OvertimeHeaderMasterContext {
  const selecmedMasterRow = ref<OvertimeHeaderRowRecord | null>(null)
  const ctx: OvertimeHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(overtimeHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {OvertimeHeaderMasterContext} 主表上下文
 */
export function useOvertimeHeaderMasterContext(): OvertimeHeaderMasterContext {
  const ctx = inject(overtimeHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useOvertimeHeaderMasterContext must be used within overtimeHeader index')
  }
  return ctx
}
