// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/accounting/financial/inventory-provision/composables
// 文件名称：useInventoryProvisionHeaderMasterContext.ts
// 功能描述：存货跌价准备计提单据主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { InventoryProvisionHeader } from '@/types/accounting/financial/inventoryProvisionHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type InventoryProvisionHeaderRowRecord = InventoryProvisionHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface InventoryProvisionHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<InventoryProvisionHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const inventoryProvisionHeaderMasterContextKey: InjectionKey<InventoryProvisionHeaderMasterContext> = Symbol('inventory-provisionMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {InventoryProvisionHeaderMasterContext} 主表上下文
 */
export function provideInventoryProvisionHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): InventoryProvisionHeaderMasterContext {
  const selecmedMasterRow = ref<InventoryProvisionHeaderRowRecord | null>(null)
  const ctx: InventoryProvisionHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(inventoryProvisionHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {InventoryProvisionHeaderMasterContext} 主表上下文
 */
export function useInventoryProvisionHeaderMasterContext(): InventoryProvisionHeaderMasterContext {
  const ctx = inject(inventoryProvisionHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useInventoryProvisionHeaderMasterContext must be used within inventory-provision index')
  }
  return ctx
}
