// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/sales/order/composables
// 文件名称：useSalesOrderHeaderMasterContext.ts
// 功能描述：销售订单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SalesOrderHeader } from '@/types/logistics/sales/orderHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SalesOrderHeaderRowRecord = SalesOrderHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface SalesOrderHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SalesOrderHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const salesOrderHeaderMasterContextKey: InjectionKey<SalesOrderHeaderMasterContext> = Symbol('orderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SalesOrderHeaderMasterContext} 主表上下文
 */
export function provideSalesOrderHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): SalesOrderHeaderMasterContext {
  const selecmedMasterRow = ref<SalesOrderHeaderRowRecord | null>(null)
  const ctx: SalesOrderHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(salesOrderHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SalesOrderHeaderMasterContext} 主表上下文
 */
export function useSalesOrderHeaderMasterContext(): SalesOrderHeaderMasterContext {
  const ctx = inject(salesOrderHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useSalesOrderHeaderMasterContext must be used within order index')
  }
  return ctx
}
