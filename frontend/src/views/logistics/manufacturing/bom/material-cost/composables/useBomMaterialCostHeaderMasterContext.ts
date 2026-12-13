// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/bom/material-cost/composables
// 文件名称：useBomMaterialCostHeaderMasterContext.ts
// 功能描述：BOM 物料成本汇总表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { BomMaterialCostHeader } from '@/types/logistics/manufacturing/bom/materialCostHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type BomMaterialCostHeaderRowRecord = BomMaterialCostHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface BomMaterialCostHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<BomMaterialCostHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const bomMaterialCostHeaderMasterContextKey: InjectionKey<BomMaterialCostHeaderMasterContext> = Symbol('material-costMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {BomMaterialCostHeaderMasterContext} 主表上下文
 */
export function provideBomMaterialCostHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): BomMaterialCostHeaderMasterContext {
  const selecmedMasterRow = ref<BomMaterialCostHeaderRowRecord | null>(null)
  const ctx: BomMaterialCostHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(bomMaterialCostHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {BomMaterialCostHeaderMasterContext} 主表上下文
 */
export function useBomMaterialCostHeaderMasterContext(): BomMaterialCostHeaderMasterContext {
  const ctx = inject(bomMaterialCostHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useBomMaterialCostHeaderMasterContext must be used within material-cost index')
  }
  return ctx
}
