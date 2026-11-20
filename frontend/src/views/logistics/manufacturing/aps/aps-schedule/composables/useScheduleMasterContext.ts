// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/aps/aps-schedule/composables
// 文件名称：useScheduleMasterContext.ts
// 功能描述：APS排程主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { ApsScheduleHeader } from '@/types/logistics/manufacturing/aps/schedule.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type ApsScheduleHeaderRowRecord = ApsScheduleHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface ApsScheduleHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<ApsScheduleHeaderRowRecord | null>
}

const apsScheduleHeaderMasterContextKey: InjectionKey<ApsScheduleHeaderMasterContext> = Symbol('scheduleMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {ApsScheduleHeaderMasterContext} 主表上下文
 */
export function provideApsScheduleHeaderMasterContext(): ApsScheduleHeaderMasterContext {
  const selecmedMasterRow = ref<ApsScheduleHeaderRowRecord | null>(null)
  const ctx: ApsScheduleHeaderMasterContext = { selecmedMasterRow }
  provide(apsScheduleHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {ApsScheduleHeaderMasterContext} 主表上下文
 */
export function useApsScheduleHeaderMasterContext(): ApsScheduleHeaderMasterContext {
  const ctx = inject(apsScheduleHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useApsScheduleHeaderMasterContext must be used within schedule index')
  }
  return ctx
}
