// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/defect/assy-defect/composables
// 文件名称：useAssyDefectHeaderMasterContext.ts
// 功能描述：组立不良日报实体 不良率主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { AssyDefectHeader } from '@/types/logistics/manufacturing/defect/assyDefectHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type AssyDefectHeaderRowRecord = AssyDefectHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface AssyDefectHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<AssyDefectHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const assyDefectHeaderMasterContextKey: InjectionKey<AssyDefectHeaderMasterContext> = Symbol('assy-defectMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {AssyDefectHeaderMasterContext} 主表上下文
 */
export function provideAssyDefectHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): AssyDefectHeaderMasterContext {
  const selecmedMasterRow = ref<AssyDefectHeaderRowRecord | null>(null)
  const ctx: AssyDefectHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(assyDefectHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {AssyDefectHeaderMasterContext} 主表上下文
 */
export function useAssyDefectHeaderMasterContext(): AssyDefectHeaderMasterContext {
  const ctx = inject(assyDefectHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useAssyDefectHeaderMasterContext must be used within assy-defect index')
  }
  return ctx
}
