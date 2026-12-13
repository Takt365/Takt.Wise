// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/complaint/customer-complaint/composables
// 文件名称：useCustomerComplaintHeaderMasterContext.ts
// 功能描述：客诉主表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { CustomerComplaintHeader } from '@/types/logistics/quality/complaint/customerComplaintHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type CustomerComplaintHeaderRowRecord = CustomerComplaintHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface CustomerComplaintHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<CustomerComplaintHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const customerComplaintHeaderMasterContextKey: InjectionKey<CustomerComplaintHeaderMasterContext> = Symbol('customer-complaintMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {CustomerComplaintHeaderMasterContext} 主表上下文
 */
export function provideCustomerComplaintHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): CustomerComplaintHeaderMasterContext {
  const selecmedMasterRow = ref<CustomerComplaintHeaderRowRecord | null>(null)
  const ctx: CustomerComplaintHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(customerComplaintHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {CustomerComplaintHeaderMasterContext} 主表上下文
 */
export function useCustomerComplaintHeaderMasterContext(): CustomerComplaintHeaderMasterContext {
  const ctx = inject(customerComplaintHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useCustomerComplaintHeaderMasterContext must be used within customer-complaint index')
  }
  return ctx
}
