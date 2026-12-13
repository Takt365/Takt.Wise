// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/accounting/financial/general-ledger-voucher/composables
// 文件名称：useGeneralLedgerVoucherHeaderMasterContext.ts
// 功能描述：总账凭证主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { GeneralLedgerVoucherHeader } from '@/types/accounting/financial/generalLedgerVoucherHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type GeneralLedgerVoucherHeaderRowRecord = GeneralLedgerVoucherHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface GeneralLedgerVoucherHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<GeneralLedgerVoucherHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const generalLedgerVoucherHeaderMasterContextKey: InjectionKey<GeneralLedgerVoucherHeaderMasterContext> = Symbol('general-ledger-voucherMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {GeneralLedgerVoucherHeaderMasterContext} 主表上下文
 */
export function provideGeneralLedgerVoucherHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): GeneralLedgerVoucherHeaderMasterContext {
  const selecmedMasterRow = ref<GeneralLedgerVoucherHeaderRowRecord | null>(null)
  const ctx: GeneralLedgerVoucherHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(generalLedgerVoucherHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {GeneralLedgerVoucherHeaderMasterContext} 主表上下文
 */
export function useGeneralLedgerVoucherHeaderMasterContext(): GeneralLedgerVoucherHeaderMasterContext {
  const ctx = inject(generalLedgerVoucherHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useGeneralLedgerVoucherHeaderMasterContext must be used within general-ledger-voucher index')
  }
  return ctx
}
