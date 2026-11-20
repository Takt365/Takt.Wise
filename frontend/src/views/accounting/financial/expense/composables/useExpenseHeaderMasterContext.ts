// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/accounting/financial/expense/composables
// 文件名称：useExpenseHeaderMasterContext.ts
// 功能描述：费用单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { ExpenseHeader } from '@/types/accounting/financial/expenseHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type ExpenseHeaderRowRecord = ExpenseHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface ExpenseHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<ExpenseHeaderRowRecord | null>
}

const expenseHeaderMasterContextKey: InjectionKey<ExpenseHeaderMasterContext> = Symbol('expenseMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {ExpenseHeaderMasterContext} 主表上下文
 */
export function provideExpenseHeaderMasterContext(): ExpenseHeaderMasterContext {
  const selecmedMasterRow = ref<ExpenseHeaderRowRecord | null>(null)
  const ctx: ExpenseHeaderMasterContext = { selecmedMasterRow }
  provide(expenseHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {ExpenseHeaderMasterContext} 主表上下文
 */
export function useExpenseHeaderMasterContext(): ExpenseHeaderMasterContext {
  const ctx = inject(expenseHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useExpenseHeaderMasterContext must be used within expense index')
  }
  return ctx
}
