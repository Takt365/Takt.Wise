// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/bom/routing/composables
// 文件名称：useRoutingHeaderMasterContext.ts
// 功能描述：工艺路线主表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { RoutingHeader } from '@/types/logistics/manufacturing/bom/routingHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type RoutingHeaderRowRecord = RoutingHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface RoutingHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<RoutingHeaderRowRecord | null>
}

const routingHeaderMasterContextKey: InjectionKey<RoutingHeaderMasterContext> = Symbol('routingHeaderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {RoutingHeaderMasterContext} 主表上下文
 */
export function provideRoutingHeaderMasterContext(): RoutingHeaderMasterContext {
  const selecmedMasterRow = ref<RoutingHeaderRowRecord | null>(null)
  const ctx: RoutingHeaderMasterContext = { selecmedMasterRow }
  provide(routingHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {RoutingHeaderMasterContext} 主表上下文
 */
export function useRoutingHeaderMasterContext(): RoutingHeaderMasterContext {
  const ctx = inject(routingHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useRoutingHeaderMasterContext must be used within routingHeader index')
  }
  return ctx
}
