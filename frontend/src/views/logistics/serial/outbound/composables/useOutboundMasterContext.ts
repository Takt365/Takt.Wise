// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/serial/outbound/composables
// 文件名称：useOutboundMasterContext.ts
// 功能描述：序列号出库主表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SerialOutboundHeader } from '@/types/logistics/serial/outbound.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SerialOutboundHeaderRowRecord = SerialOutboundHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface SerialOutboundHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SerialOutboundHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const serialOutboundHeaderMasterContextKey: InjectionKey<SerialOutboundHeaderMasterContext> = Symbol('outboundMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SerialOutboundHeaderMasterContext} 主表上下文
 */
export function provideSerialOutboundHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): SerialOutboundHeaderMasterContext {
  const selecmedMasterRow = ref<SerialOutboundHeaderRowRecord | null>(null)
  const ctx: SerialOutboundHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(serialOutboundHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SerialOutboundHeaderMasterContext} 主表上下文
 */
export function useSerialOutboundHeaderMasterContext(): SerialOutboundHeaderMasterContext {
  const ctx = inject(serialOutboundHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useSerialOutboundHeaderMasterContext must be used within outbound index')
  }
  return ctx
}
