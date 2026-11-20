// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/engineering-change/source-ec/composables
// 文件名称：useSourceEcHeaderMasterContext.ts
// 功能描述：设变来源明细列表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SourceEcHeader } from '@/types/logistics/manufacturing/engineering-change/sourceEcHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SourceEcHeaderRowRecord = SourceEcHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface SourceEcHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SourceEcHeaderRowRecord | null>
}

const sourceEcHeaderMasterContextKey: InjectionKey<SourceEcHeaderMasterContext> = Symbol('source-ecMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {SourceEcHeaderMasterContext} 主表上下文
 */
export function provideSourceEcHeaderMasterContext(): SourceEcHeaderMasterContext {
  const selecmedMasterRow = ref<SourceEcHeaderRowRecord | null>(null)
  const ctx: SourceEcHeaderMasterContext = { selecmedMasterRow }
  provide(sourceEcHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SourceEcHeaderMasterContext} 主表上下文
 */
export function useSourceEcHeaderMasterContext(): SourceEcHeaderMasterContext {
  const ctx = inject(sourceEcHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useSourceEcHeaderMasterContext must be used within source-ec index')
  }
  return ctx
}
