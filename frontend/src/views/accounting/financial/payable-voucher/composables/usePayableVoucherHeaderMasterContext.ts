// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/accounting/financial/payable-voucher/composables
// 文件名称：usePayableVoucherHeaderMasterContext.ts
// 功能描述：应付凭证主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { PayableVoucherHeader } from '@/types/accounting/financial/payableVoucherHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type PayableVoucherHeaderRowRecord = PayableVoucherHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface PayableVoucherHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<PayableVoucherHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const payableVoucherHeaderMasterContextKey: InjectionKey<PayableVoucherHeaderMasterContext> = Symbol('payable-voucherMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {PayableVoucherHeaderMasterContext} 主表上下文
 */
export function providePayableVoucherHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): PayableVoucherHeaderMasterContext {
  const selecmedMasterRow = ref<PayableVoucherHeaderRowRecord | null>(null)
  const ctx: PayableVoucherHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(payableVoucherHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {PayableVoucherHeaderMasterContext} 主表上下文
 */
export function usePayableVoucherHeaderMasterContext(): PayableVoucherHeaderMasterContext {
  const ctx = inject(payableVoucherHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('usePayableVoucherHeaderMasterContext must be used within payable-voucher index')
  }
  return ctx
}
