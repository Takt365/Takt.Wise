// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/defect/pcba-repair/composables
// 文件名称：usePcbaRepairHeaderMasterContext.ts
// 功能描述：PCBA改修日报实体 不良率主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PcbaRepairHeader } from '@/types/logistics/manufacturing/defect/pcbaRepairHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PcbaRepairHeaderRowRecord = PcbaRepairHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PcbaRepairHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PcbaRepairHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const pcbaRepairHeaderMasterContextKey: InjectionKey<PcbaRepairHeaderMasterContext> = Symbol('pcba-repairMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {PcbaRepairHeaderMasterContext} 主表上下文
 */
export function providePcbaRepairHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): PcbaRepairHeaderMasterContext {
  const selecmedMasterRow = ref<PcbaRepairHeaderRowRecord | null>(null)
  const ctx: PcbaRepairHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(pcbaRepairHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PcbaRepairHeaderMasterContext} 主表上下文
 */
export function usePcbaRepairHeaderMasterContext(): PcbaRepairHeaderMasterContext {
  const ctx = inject(pcbaRepairHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePcbaRepairHeaderMasterContext must be used within pcba-repair index')
  }
  return ctx
}
