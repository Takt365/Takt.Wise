// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/bom/bill-of-material/composables
// 文件名称：useBillOfMaterialHeaderMasterContext.ts
// 功能描述：物料清单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { BillOfMaterialHeader } from '@/types/logistics/manufacturing/bom/billOfMaterialHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type BillOfMaterialHeaderRowRecord = BillOfMaterialHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface BillOfMaterialHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<BillOfMaterialHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const billOfMaterialHeaderMasterContextKey: InjectionKey<BillOfMaterialHeaderMasterContext> = Symbol('bill-of-materialMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {BillOfMaterialHeaderMasterContext} 主表上下文
 */
export function provideBillOfMaterialHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): BillOfMaterialHeaderMasterContext {
  const selecmedMasterRow = ref<BillOfMaterialHeaderRowRecord | null>(null)
  const ctx: BillOfMaterialHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(billOfMaterialHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {BillOfMaterialHeaderMasterContext} 主表上下文
 */
export function useBillOfMaterialHeaderMasterContext(): BillOfMaterialHeaderMasterContext {
  const ctx = inject(billOfMaterialHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useBillOfMaterialHeaderMasterContext must be used within bill-of-material index')
  }
  return ctx
}
