// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/complaint/customer-satisfaction-survey/composables
// 文件名称：useCustomerSatisfactionSurveyHeaderMasterContext.ts
// 功能描述：客户满意度调查表主表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { CustomerSatisfactionSurveyHeader } from '@/types/logistics/quality/complaint/customerSatisfactionSurveyHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type CustomerSatisfactionSurveyHeaderRowRecord = CustomerSatisfactionSurveyHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface CustomerSatisfactionSurveyHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<CustomerSatisfactionSurveyHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const customerSatisfactionSurveyHeaderMasterContextKey: InjectionKey<CustomerSatisfactionSurveyHeaderMasterContext> = Symbol('customer-satisfaction-surveyMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {CustomerSatisfactionSurveyHeaderMasterContext} 主表上下文
 */
export function provideCustomerSatisfactionSurveyHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): CustomerSatisfactionSurveyHeaderMasterContext {
  const selecmedMasterRow = ref<CustomerSatisfactionSurveyHeaderRowRecord | null>(null)
  const ctx: CustomerSatisfactionSurveyHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(customerSatisfactionSurveyHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {CustomerSatisfactionSurveyHeaderMasterContext} 主表上下文
 */
export function useCustomerSatisfactionSurveyHeaderMasterContext(): CustomerSatisfactionSurveyHeaderMasterContext {
  const ctx = inject(customerSatisfactionSurveyHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useCustomerSatisfactionSurveyHeaderMasterContext must be used within customer-satisfaction-survey index')
  }
  return ctx
}
