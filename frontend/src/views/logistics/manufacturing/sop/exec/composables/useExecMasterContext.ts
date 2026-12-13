// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/sop/exec/composables
// 文件名称：useExecMasterContext.ts
// 功能描述：SOP 工位执行追溯实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SopExecHeader } from '@/types/logistics/manufacturing/sop/execHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SopExecRowRecord = SopExecHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface SopExecMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SopExecRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const sopExecMasterContextKey: InjectionKey<SopExecMasterContext> = Symbol('execMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SopExecMasterContext} 主表上下文
 */
export function provideSopExecMasterContext(listPeriodRange?: Ref<[string, string] | null>): SopExecMasterContext {
  const selecmedMasterRow = ref<SopExecRowRecord | null>(null)
  const ctx: SopExecMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(sopExecMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SopExecMasterContext} 主表上下文
 */
export function useSopExecMasterContext(): SopExecMasterContext {
  const ctx = inject(sopExecMasterContextKey)
  if (!ctx) {
    throw new Error('useSopExecMasterContext must be used within exec index')
  }
  return ctx
}
