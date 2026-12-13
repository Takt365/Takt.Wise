// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/complaint/supplier-evaluation/composables
// 文件名称：useSupplierEvaluationHeaderMasterContext.ts
// 功能描述：供应商评价考核主表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { SupplierEvaluationHeader } from '@/types/logistics/quality/complaint/supplierEvaluationHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type SupplierEvaluationHeaderRowRecord = SupplierEvaluationHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface SupplierEvaluationHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<SupplierEvaluationHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const supplierEvaluationHeaderMasterContextKey: InjectionKey<SupplierEvaluationHeaderMasterContext> = Symbol('supplier-evaluationMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {SupplierEvaluationHeaderMasterContext} 主表上下文
 */
export function provideSupplierEvaluationHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): SupplierEvaluationHeaderMasterContext {
  const selecmedMasterRow = ref<SupplierEvaluationHeaderRowRecord | null>(null)
  const ctx: SupplierEvaluationHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(supplierEvaluationHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {SupplierEvaluationHeaderMasterContext} 主表上下文
 */
export function useSupplierEvaluationHeaderMasterContext(): SupplierEvaluationHeaderMasterContext {
  const ctx = inject(supplierEvaluationHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useSupplierEvaluationHeaderMasterContext must be used within supplier-evaluation index')
  }
  return ctx
}
