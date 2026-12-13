// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/defect/pcba-inspection/composables
// 文件名称：usePcbaInspectionHeaderMasterContext.ts
// 功能描述：PCBA检查日报实体 不良率主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PcbaInspectionHeader } from '@/types/logistics/manufacturing/defect/pcbaInspectionHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PcbaInspectionHeaderRowRecord = PcbaInspectionHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PcbaInspectionHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PcbaInspectionHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const pcbaInspectionHeaderMasterContextKey: InjectionKey<PcbaInspectionHeaderMasterContext> = Symbol('pcba-inspectionMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {PcbaInspectionHeaderMasterContext} 主表上下文
 */
export function providePcbaInspectionHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): PcbaInspectionHeaderMasterContext {
  const selecmedMasterRow = ref<PcbaInspectionHeaderRowRecord | null>(null)
  const ctx: PcbaInspectionHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(pcbaInspectionHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PcbaInspectionHeaderMasterContext} 主表上下文
 */
export function usePcbaInspectionHeaderMasterContext(): PcbaInspectionHeaderMasterContext {
  const ctx = inject(pcbaInspectionHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePcbaInspectionHeaderMasterContext must be used within pcba-inspection index')
  }
  return ctx
}
