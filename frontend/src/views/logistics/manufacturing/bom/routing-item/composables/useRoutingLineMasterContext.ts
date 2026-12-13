// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/bom/routing-item/composables
// 文件名称：useRoutingLineMasterContext.ts
// 功能描述：工艺路线明细表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { RoutingLine } from '@/types/logistics/manufacturing/bom/routingLine.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type RoutingLineRowRecord = RoutingLine | Record<string, unknown>

/** 主表选中行上下文 */
export interface RoutingLineMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<RoutingLineRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const routingLineMasterContextKey: InjectionKey<RoutingLineMasterContext> = Symbol('routingHeader-itemMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {RoutingLineMasterContext} 主表上下文
 */
export function provideRoutingLineMasterContext(listPeriodRange?: Ref<[string, string] | null>): RoutingLineMasterContext {
  const selecmedMasterRow = ref<RoutingLineRowRecord | null>(null)
  const ctx: RoutingLineMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(routingLineMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {RoutingLineMasterContext} 主表上下文
 */
export function useRoutingLineMasterContext(): RoutingLineMasterContext {
  const ctx = inject(routingLineMasterContextKey)
  if (!ctx) {
    throw new Error('useRoutingLineMasterContext must be used within routingHeader-item index')
  }
  return ctx
}
