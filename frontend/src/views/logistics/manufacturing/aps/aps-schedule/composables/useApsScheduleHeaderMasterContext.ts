// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/aps/aps-schedule/composables
// 文件名称：useApsScheduleHeaderMasterContext.ts
// 功能描述：APS排程主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { ApsScheduleHeader } from '@/types/logistics/manufacturing/aps/apsScheduleHeader.types'

/** 主表选中行上下文 */
export interface ApsScheduleHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<ApsScheduleHeader | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const apsScheduleHeaderMasterContextKey: InjectionKey<ApsScheduleHeaderMasterContext> = Symbol('aps-scheduleMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {ApsScheduleHeaderMasterContext} 主表上下文
 */
export function provideApsScheduleHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): ApsScheduleHeaderMasterContext {
  const selecmedMasterRow = ref<ApsScheduleHeader | null>(null)
  const ctx: ApsScheduleHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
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
    throw new Error('useApsScheduleHeaderMasterContext must be used within aps-schedule index')
  }
  return ctx
}
