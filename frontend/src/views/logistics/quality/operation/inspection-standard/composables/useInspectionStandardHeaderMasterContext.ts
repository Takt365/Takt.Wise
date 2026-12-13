// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/operation/inspection-standard/composables
// 文件名称：useInspectionStandardHeaderMasterContext.ts
// 功能描述：检验标准实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { InspectionStandardHeader } from '@/types/logistics/quality/operation/inspectionStandardHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type InspectionStandardHeaderRowRecord = InspectionStandardHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface InspectionStandardHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<InspectionStandardHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const inspectionStandardHeaderMasterContextKey: InjectionKey<InspectionStandardHeaderMasterContext> = Symbol('inspection-standardMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {InspectionStandardHeaderMasterContext} 主表上下文
 */
export function provideInspectionStandardHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): InspectionStandardHeaderMasterContext {
  const selecmedMasterRow = ref<InspectionStandardHeaderRowRecord | null>(null)
  const ctx: InspectionStandardHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(inspectionStandardHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {InspectionStandardHeaderMasterContext} 主表上下文
 */
export function useInspectionStandardHeaderMasterContext(): InspectionStandardHeaderMasterContext {
  const ctx = inject(inspectionStandardHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useInspectionStandardHeaderMasterContext must be used within inspection-standard index')
  }
  return ctx
}
