// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/aps/work-center/composables
// 文件名称：useWorkCenterHeaderMasterContext.ts
// 功能描述：工作中心主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { WorkCenterHeader } from '@/types/logistics/manufacturing/aps/workCenterHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type WorkCenterHeaderRowRecord = WorkCenterHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface WorkCenterHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<WorkCenterHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const workCenterHeaderMasterContextKey: InjectionKey<WorkCenterHeaderMasterContext> = Symbol('work-centerMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {WorkCenterHeaderMasterContext} 主表上下文
 */
export function provideWorkCenterHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): WorkCenterHeaderMasterContext {
  const selecmedMasterRow = ref<WorkCenterHeaderRowRecord | null>(null)
  const ctx: WorkCenterHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(workCenterHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {WorkCenterHeaderMasterContext} 主表上下文
 */
export function useWorkCenterHeaderMasterContext(): WorkCenterHeaderMasterContext {
  const ctx = inject(workCenterHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useWorkCenterHeaderMasterContext must be used within work-center index')
  }
  return ctx
}
