// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/mds/master-demand-schedule/composables
// 文件名称：useMasterDemandScheduleHeaderMasterContext.ts
// 功能描述：主需求计划 MDS 头表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { MasterDemandScheduleHeader } from '@/types/logistics/manufacturing/mds/masterDemandScheduleHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type MasterDemandScheduleHeaderRowRecord = MasterDemandScheduleHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface MasterDemandScheduleHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<MasterDemandScheduleHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const masterDemandScheduleHeaderMasterContextKey: InjectionKey<MasterDemandScheduleHeaderMasterContext> = Symbol('master-demand-scheduleMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {MasterDemandScheduleHeaderMasterContext} 主表上下文
 */
export function provideMasterDemandScheduleHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): MasterDemandScheduleHeaderMasterContext {
  const selecmedMasterRow = ref<MasterDemandScheduleHeaderRowRecord | null>(null)
  const ctx: MasterDemandScheduleHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(masterDemandScheduleHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {MasterDemandScheduleHeaderMasterContext} 主表上下文
 */
export function useMasterDemandScheduleHeaderMasterContext(): MasterDemandScheduleHeaderMasterContext {
  const ctx = inject(masterDemandScheduleHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useMasterDemandScheduleHeaderMasterContext must be used within master-demand-schedule index')
  }
  return ctx
}
