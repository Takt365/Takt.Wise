// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/manufacturing/mrp/material-requirements-planning/composables
// 文件名称：useMaterialRequirementsPlanningHeaderMasterContext.ts
// 功能描述：物料需求计划 MRP 头表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { MaterialRequirementsPlanningHeader } from '@/types/logistics/manufacturing/mrp/materialRequirementsPlanningHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type MaterialRequirementsPlanningHeaderRowRecord = MaterialRequirementsPlanningHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface MaterialRequirementsPlanningHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<MaterialRequirementsPlanningHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const materialRequirementsPlanningHeaderMasterContextKey: InjectionKey<MaterialRequirementsPlanningHeaderMasterContext> = Symbol('material-requirements-planningMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {MaterialRequirementsPlanningHeaderMasterContext} 主表上下文
 */
export function provideMaterialRequirementsPlanningHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): MaterialRequirementsPlanningHeaderMasterContext {
  const selecmedMasterRow = ref<MaterialRequirementsPlanningHeaderRowRecord | null>(null)
  const ctx: MaterialRequirementsPlanningHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(materialRequirementsPlanningHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {MaterialRequirementsPlanningHeaderMasterContext} 主表上下文
 */
export function useMaterialRequirementsPlanningHeaderMasterContext(): MaterialRequirementsPlanningHeaderMasterContext {
  const ctx = inject(materialRequirementsPlanningHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useMaterialRequirementsPlanningHeaderMasterContext must be used within material-requirements-planning index')
  }
  return ctx
}
