// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/operation/ipqc-order/composables
// 文件名称：useIpqcOrderHeaderMasterContext.ts
// 功能描述：IPQC制程检验单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { IpqcOrderHeader } from '@/types/logistics/quality/operation/ipqcOrderHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type IpqcOrderHeaderRowRecord = IpqcOrderHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface IpqcOrderHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<IpqcOrderHeaderRowRecord | null>
}

const ipqcOrderHeaderMasterContextKey: InjectionKey<IpqcOrderHeaderMasterContext> = Symbol('ipqc-orderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {IpqcOrderHeaderMasterContext} 主表上下文
 */
export function provideIpqcOrderHeaderMasterContext(): IpqcOrderHeaderMasterContext {
  const selecmedMasterRow = ref<IpqcOrderHeaderRowRecord | null>(null)
  const ctx: IpqcOrderHeaderMasterContext = { selecmedMasterRow }
  provide(ipqcOrderHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {IpqcOrderHeaderMasterContext} 主表上下文
 */
export function useIpqcOrderHeaderMasterContext(): IpqcOrderHeaderMasterContext {
  const ctx = inject(ipqcOrderHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useIpqcOrderHeaderMasterContext must be used within ipqc-order index')
  }
  return ctx
}
