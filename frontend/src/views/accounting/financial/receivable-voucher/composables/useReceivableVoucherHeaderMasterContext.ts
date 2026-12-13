// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/accounting/financial/receivable-voucher/composables
// 文件名称：useReceivableVoucherHeaderMasterContext.ts
// 功能描述：应收凭证主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { ReceivableVoucherHeader } from '@/types/accounting/financial/receivableVoucherHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type ReceivableVoucherHeaderRowRecord = ReceivableVoucherHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface ReceivableVoucherHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<ReceivableVoucherHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const receivableVoucherHeaderMasterContextKey: InjectionKey<ReceivableVoucherHeaderMasterContext> = Symbol('receivable-voucherMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {ReceivableVoucherHeaderMasterContext} 主表上下文
 */
export function provideReceivableVoucherHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): ReceivableVoucherHeaderMasterContext {
  const selecmedMasterRow = ref<ReceivableVoucherHeaderRowRecord | null>(null)
  const ctx: ReceivableVoucherHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(receivableVoucherHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {ReceivableVoucherHeaderMasterContext} 主表上下文
 */
export function useReceivableVoucherHeaderMasterContext(): ReceivableVoucherHeaderMasterContext {
  const ctx = inject(receivableVoucherHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useReceivableVoucherHeaderMasterContext must be used within receivable-voucher index')
  }
  return ctx
}
