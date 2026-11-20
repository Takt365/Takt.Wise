// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/operation/ipqc-order-item/composables
// 文件名称：useIpqcOrderLineMasterContext.ts
// 功能描述：IPQC制程检验单明细实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { IpqcOrderLine } from '@/types/logistics/quality/operation/ipqcOrderLine.types'

/** 主表选中行上下文 */
export interface IpqcOrderLineMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<IpqcOrderLine | null>
}

const ipqcOrderLineMasterContextKey: InjectionKey<IpqcOrderLineMasterContext> = Symbol('ipqc-order-itemMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {IpqcOrderLineMasterContext} 主表上下文
 */
export function provideIpqcOrderLineMasterContext(): IpqcOrderLineMasterContext {
  const selecmedMasterRow = ref<IpqcOrderLine | null>(null)
  const ctx: IpqcOrderLineMasterContext = { selecmedMasterRow }
  provide(ipqcOrderLineMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {IpqcOrderLineMasterContext} 主表上下文
 */
export function useIpqcOrderLineMasterContext(): IpqcOrderLineMasterContext {
  const ctx = inject(ipqcOrderLineMasterContextKey)
  if (!ctx) {
    throw new Error('useIpqcOrderLineMasterContext must be used within ipqc-order-item index')
  }
  return ctx
}
