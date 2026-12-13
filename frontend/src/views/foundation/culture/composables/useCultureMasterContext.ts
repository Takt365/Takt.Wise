// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/foundation/culture/composables
// 文件名称：useCultureMasterContext.ts
// 功能描述：区域文化实体 定义系统支持的多语言区域文化主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { CultureHeader } from '@/types/foundation/cultureHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type CultureRowRecord = CultureHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface CultureMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<CultureRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const cultureHeaderMasterContextKey: InjectionKey<CultureMasterContext> = Symbol('cultureHeaderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {CultureMasterContext} 主表上下文
 */
export function provideCultureMasterContext(listPeriodRange?: Ref<[string, string] | null>): CultureMasterContext {
  const selecmedMasterRow = ref<CultureRowRecord | null>(null)
  const ctx: CultureMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(cultureHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {CultureMasterContext} 主表上下文
 */
export function useCultureMasterContext(): CultureMasterContext {
  const ctx = inject(cultureHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useCultureMasterContext must be used within culture index')
  }
  return ctx
}
