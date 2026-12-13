// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/sop/revision/composables
// 文件名称：useDocMasterContext.ts
// 功能描述：SOP 文档头实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SopDocHeader } from '@/types/logistics/manufacturing/sop/docHeader.types'

/** 主表选中行上下文 */
export interface SopDocMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SopDocHeader | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const sopDocMasterContextKey: InjectionKey<SopDocMasterContext> = Symbol('docMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SopDocMasterContext} 主表上下文
 */
export function provideSopDocMasterContext(listPeriodRange?: Ref<[string, string] | null>): SopDocMasterContext {
  const selecmedMasterRow = ref<SopDocHeader | null>(null)
  const ctx: SopDocMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(sopDocMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SopDocMasterContext} 主表上下文
 */
export function useSopDocMasterContext(): SopDocMasterContext {
  const ctx = inject(sopDocMasterContextKey)
  if (!ctx) {
    throw new Error('useSopDocMasterContext must be used within doc index')
  }
  return ctx
}
