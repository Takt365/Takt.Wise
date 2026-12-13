// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/materials/warehouse/composables
// 文件名称：useWarehouseHeaderMasterContext.ts
// 功能描述：仓库主数据主表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { WarehouseHeader } from '@/types/logistics/materials/warehouseHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type WarehouseHeaderRowRecord = WarehouseHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface WarehouseHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<WarehouseHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const warehouseHeaderMasterContextKey: InjectionKey<WarehouseHeaderMasterContext> = Symbol('warehouseMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {WarehouseHeaderMasterContext} 主表上下文
 */
export function provideWarehouseHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): WarehouseHeaderMasterContext {
  const selecmedMasterRow = ref<WarehouseHeaderRowRecord | null>(null)
  const ctx: WarehouseHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(warehouseHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {WarehouseHeaderMasterContext} 主表上下文
 */
export function useWarehouseHeaderMasterContext(): WarehouseHeaderMasterContext {
  const ctx = inject(warehouseHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useWarehouseHeaderMasterContext must be used within warehouse index')
  }
  return ctx
}
