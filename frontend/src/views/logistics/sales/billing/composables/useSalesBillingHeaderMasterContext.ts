// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/sales/billing/composables
// 文件名称：useSalesBillingHeaderMasterContext.ts
// 功能描述：销售开票主表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SalesBillingHeader } from '@/types/logistics/sales/billingHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SalesBillingHeaderRowRecord = SalesBillingHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface SalesBillingHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SalesBillingHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const salesBillingHeaderMasterContextKey: InjectionKey<SalesBillingHeaderMasterContext> = Symbol('billingMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SalesBillingHeaderMasterContext} 主表上下文
 */
export function provideSalesBillingHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): SalesBillingHeaderMasterContext {
  const selecmedMasterRow = ref<SalesBillingHeaderRowRecord | null>(null)
  const ctx: SalesBillingHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(salesBillingHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SalesBillingHeaderMasterContext} 主表上下文
 */
export function useSalesBillingHeaderMasterContext(): SalesBillingHeaderMasterContext {
  const ctx = inject(salesBillingHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useSalesBillingHeaderMasterContext must be used within billing index')
  }
  return ctx
}
