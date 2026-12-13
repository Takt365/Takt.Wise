// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/sop/sop-step-check-item/composables
// 文件名称：useStepMasterContext.ts
// 功能描述：SOP 工步实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SopDocStep } from '@/types/logistics/manufacturing/sop/step.types'

/** 主表选中行上下文 */
export interface SopStepMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SopDocStep | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const sopStepMasterContextKey: InjectionKey<SopStepMasterContext> = Symbol('stepMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SopStepMasterContext} 主表上下文
 */
export function provideSopStepMasterContext(listPeriodRange?: Ref<[string, string] | null>): SopStepMasterContext {
  const selecmedMasterRow = ref<SopDocStep | null>(null)
  const ctx: SopStepMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(sopStepMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SopStepMasterContext} 主表上下文
 */
export function useSopStepMasterContext(): SopStepMasterContext {
  const ctx = inject(sopStepMasterContextKey)
  if (!ctx) {
    throw new Error('useSopStepMasterContext must be used within step index')
  }
  return ctx
}
