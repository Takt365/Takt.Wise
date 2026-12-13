// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/mps/master-production-schedule/composables
// 文件名称：useMasterProductionScheduleHeaderMasterContext.ts
// 功能描述：主生产计划 MPS 头表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { MasterProductionScheduleHeader } from '@/types/logistics/manufacturing/mps/masterProductionScheduleHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type MasterProductionScheduleHeaderRowRecord = MasterProductionScheduleHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface MasterProductionScheduleHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<MasterProductionScheduleHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const masterProductionScheduleHeaderMasterContextKey: InjectionKey<MasterProductionScheduleHeaderMasterContext> = Symbol('master-production-scheduleMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {MasterProductionScheduleHeaderMasterContext} 主表上下文
 */
export function provideMasterProductionScheduleHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): MasterProductionScheduleHeaderMasterContext {
  const selecmedMasterRow = ref<MasterProductionScheduleHeaderRowRecord | null>(null)
  const ctx: MasterProductionScheduleHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(masterProductionScheduleHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {MasterProductionScheduleHeaderMasterContext} 主表上下文
 */
export function useMasterProductionScheduleHeaderMasterContext(): MasterProductionScheduleHeaderMasterContext {
  const ctx = inject(masterProductionScheduleHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useMasterProductionScheduleHeaderMasterContext must be used within master-production-schedule index')
  }
  return ctx
}
