// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/code/generator/gen-header/composables
// 文件名称：useGenHeaderMasterContext.ts
// 功能描述：代码生成表配置实体 特例：继承组合 4：无关联工厂、无语言主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { GenHeader } from '@/types/code/generator/genHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type GenHeaderRowRecord = GenHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface GenHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<GenHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const genHeaderMasterContextKey: InjectionKey<GenHeaderMasterContext> = Symbol('gen-headerMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {GenHeaderMasterContext} 主表上下文
 */
export function provideGenHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): GenHeaderMasterContext {
  const selecmedMasterRow = ref<GenHeaderRowRecord | null>(null)
  const ctx: GenHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(genHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {GenHeaderMasterContext} 主表上下文
 */
export function useGenHeaderMasterContext(): GenHeaderMasterContext {
  const ctx = inject(genHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useGenHeaderMasterContext must be used within gen-header index')
  }
  return ctx
}
