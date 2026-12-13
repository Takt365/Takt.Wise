// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/bom/bill-of-material-item/composables
// 文件名称：useBillOfMaterialLineMasterContext.ts
// 功能描述：物料清单明细实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { BillOfMaterialLine } from '@/types/logistics/manufacturing/bom/billOfMaterialLine.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type BillOfMaterialLineRowRecord = BillOfMaterialLine | Record<string, unknown>

/** 主表选中行上下文 */
export interface BillOfMaterialLineMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<BillOfMaterialLineRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const billOfMaterialLineMasterContextKey: InjectionKey<BillOfMaterialLineMasterContext> = Symbol('bill-of-material-itemMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {BillOfMaterialLineMasterContext} 主表上下文
 */
export function provideBillOfMaterialLineMasterContext(listPeriodRange?: Ref<[string, string] | null>): BillOfMaterialLineMasterContext {
  const selecmedMasterRow = ref<BillOfMaterialLineRowRecord | null>(null)
  const ctx: BillOfMaterialLineMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(billOfMaterialLineMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {BillOfMaterialLineMasterContext} 主表上下文
 */
export function useBillOfMaterialLineMasterContext(): BillOfMaterialLineMasterContext {
  const ctx = inject(billOfMaterialLineMasterContextKey)
  if (!ctx) {
    throw new Error('useBillOfMaterialLineMasterContext must be used within bill-of-material-item index')
  }
  return ctx
}
