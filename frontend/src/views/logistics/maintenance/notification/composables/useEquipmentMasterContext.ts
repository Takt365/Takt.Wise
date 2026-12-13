// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/maintenance/notification/composables
// 文件名称：useEquipmentMasterContext.ts
// 功能描述：工厂设备实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { Equipment } from '@/types/logistics/maintenance/equipment.types'

/** 主表选中行上下文 */
export interface EquipmentMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<Equipment | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const equipmentMasterContextKey: InjectionKey<EquipmentMasterContext> = Symbol('equipmentMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {EquipmentMasterContext} 主表上下文
 */
export function provideEquipmentMasterContext(listPeriodRange?: Ref<[string, string] | null>): EquipmentMasterContext {
  const selecmedMasterRow = ref<Equipment | null>(null)
  const ctx: EquipmentMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(equipmentMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {EquipmentMasterContext} 主表上下文
 */
export function useEquipmentMasterContext(): EquipmentMasterContext {
  const ctx = inject(equipmentMasterContextKey)
  if (!ctx) {
    throw new Error('useEquipmentMasterContext must be used within equipment index')
  }
  return ctx
}
