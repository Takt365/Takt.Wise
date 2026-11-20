// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/bom/material-cost/composables
// 文件名称：useMaterialCostMasterContext.ts
// 功能描述：左机种→中产品→右明细选中上下文（实体未拆分）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { BomMaterialCostHeader, BomMaterialCostHeaderModelGroup } from '@/types/logistics/manufacturing/bom/materialCost.types'

/** 产品子表行（仍为 TaktBomMaterialCostHeader 产品维度行） */
export type BomMaterialCostHeaderRowRecord = BomMaterialCostHeader | Record<string, unknown>

/** 机种聚合主表行 */
export type BomMaterialCostHeaderModelGroupRecord = BomMaterialCostHeaderModelGroup | Record<string, unknown>

/** 三层关联选中上下文 */
export interface BomMaterialCostHeaderMasterContext {
  /** 机种维度主表选中（工厂+机种+核算期间） */
  selecmedModelGroup: Ref<BomMaterialCostHeaderModelGroupRecord | null>
  /** 产品子表选中（产品月成本行） */
  selecmedProductRow: Ref<BomMaterialCostHeaderRowRecord | null>
}

const bomMaterialCostHeaderMasterContextKey: InjectionKey<BomMaterialCostHeaderMasterContext> = Symbol('material-costMasterContext')

/**
 * 在汇总页 provide 三层选中上下文
 * @returns {BomMaterialCostHeaderMasterContext} 上下文
 */
export function provideBomMaterialCostHeaderMasterContext(): BomMaterialCostHeaderMasterContext {
  const selecmedModelGroup = ref<BomMaterialCostHeaderModelGroupRecord | null>(null)
  const selecmedProductRow = ref<BomMaterialCostHeaderRowRecord | null>(null)
  const ctx: BomMaterialCostHeaderMasterContext = { selecmedModelGroup, selecmedProductRow }
  provide(bomMaterialCostHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在子表面板 inject 选中上下文
 * @returns {BomMaterialCostHeaderMasterContext} 上下文
 */
export function useBomMaterialCostHeaderMasterContext(): BomMaterialCostHeaderMasterContext {
  const ctx = inject(bomMaterialCostHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useBomMaterialCostHeaderMasterContext must be used within material-cost index')
  }
  return ctx
}
