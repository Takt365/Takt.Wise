// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/accounting/financial/accounting-voucher/composables
// 文件名称：useAccountingVoucherHeaderMasterContext.ts
// 功能描述：会计凭证主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { AccountingVoucherHeader } from '@/types/accounting/financial/voucherHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type AccountingVoucherHeaderRowRecord = AccountingVoucherHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface AccountingVoucherHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<AccountingVoucherHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const accountingVoucherHeaderMasterContextKey: InjectionKey<AccountingVoucherHeaderMasterContext> = Symbol('voucherMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {AccountingVoucherHeaderMasterContext} 主表上下文
 */
export function provideAccountingVoucherHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): AccountingVoucherHeaderMasterContext {
  const selecmedMasterRow = ref<AccountingVoucherHeaderRowRecord | null>(null)
  const ctx: AccountingVoucherHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(accountingVoucherHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {AccountingVoucherHeaderMasterContext} 主表上下文
 */
export function useAccountingVoucherHeaderMasterContext(): AccountingVoucherHeaderMasterContext {
  const ctx = inject(accountingVoucherHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useAccountingVoucherHeaderMasterContext must be used within voucher index')
  }
  return ctx
}
