// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/output/pcba-output/composables
// 文件名称：usePcbaOutputHeaderMasterContext.ts
// 功能描述：PCBA日报实体 达成率主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PcbaOutputHeader } from '@/types/logistics/manufacturing/output/pcbaOutputHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PcbaOutputHeaderRowRecord = PcbaOutputHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PcbaOutputHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PcbaOutputHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const pcbaOutputHeaderMasterContextKey: InjectionKey<PcbaOutputHeaderMasterContext> = Symbol('pcba-outputMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {PcbaOutputHeaderMasterContext} 主表上下文
 */
export function providePcbaOutputHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): PcbaOutputHeaderMasterContext {
  const selecmedMasterRow = ref<PcbaOutputHeaderRowRecord | null>(null)
  const ctx: PcbaOutputHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(pcbaOutputHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PcbaOutputHeaderMasterContext} 主表上下文
 */
export function usePcbaOutputHeaderMasterContext(): PcbaOutputHeaderMasterContext {
  const ctx = inject(pcbaOutputHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePcbaOutputHeaderMasterContext must be used within pcba-output index')
  }
  return ctx
}
