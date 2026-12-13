// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/human-resource/talent/hiring/composables
// 文件名称：useOfferMasterContext.ts
// 功能描述：正式录用主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { TalentHiring } from '@/types/human-resource/talent/hiring.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type TalentHiringRowRecord = TalentHiring | Record<string, unknown>

/** 主表选中行上下文 */
export interface TalentHiringMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<TalentHiringRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const talentHiringMasterContextKey: InjectionKey<TalentHiringMasterContext> = Symbol('offerMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {TalentHiringMasterContext} 主表上下文
 */
export function provideTalentHiringMasterContext(listPeriodRange?: Ref<[string, string] | null>): TalentHiringMasterContext {
  const selecmedMasterRow = ref<TalentHiringRowRecord | null>(null)
  const ctx: TalentHiringMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(talentHiringMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {TalentHiringMasterContext} 主表上下文
 */
export function useTalentHiringMasterContext(): TalentHiringMasterContext {
  const ctx = inject(talentHiringMasterContextKey)
  if (!ctx) {
    throw new Error('useTalentHiringMasterContext must be used within offer index')
  }
  return ctx
}
