// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/operation/fqc-order/composables
// 文件名称：useFqcOrderHeaderMasterContext.ts
// 功能描述：FQC出货检验单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { FqcOrderHeader } from '@/types/logistics/quality/operation/fqcOrderHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type FqcOrderHeaderRowRecord = FqcOrderHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface FqcOrderHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<FqcOrderHeaderRowRecord | null>
}

const fqcOrderHeaderMasterContextKey: InjectionKey<FqcOrderHeaderMasterContext> = Symbol('fqc-orderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {FqcOrderHeaderMasterContext} 主表上下文
 */
export function provideFqcOrderHeaderMasterContext(): FqcOrderHeaderMasterContext {
  const selecmedMasterRow = ref<FqcOrderHeaderRowRecord | null>(null)
  const ctx: FqcOrderHeaderMasterContext = { selecmedMasterRow }
  provide(fqcOrderHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {FqcOrderHeaderMasterContext} 主表上下文
 */
export function useFqcOrderHeaderMasterContext(): FqcOrderHeaderMasterContext {
  const ctx = inject(fqcOrderHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useFqcOrderHeaderMasterContext must be used within fqc-order index')
  }
  return ctx
}
