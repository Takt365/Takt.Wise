// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/human-resource/personnel/employee-reassignment/composables
// 文件名称：useEmployeeHeaderMasterContext.ts
// 功能描述：员工实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { EmployeeHeader } from '@/types/human-resource/personnel/employeeHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type EmployeeHeaderRowRecord = EmployeeHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface EmployeeHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<EmployeeHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const employeeMasterContextKey: InjectionKey<EmployeeHeaderMasterContext> = Symbol('employeeMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {EmployeeHeaderMasterContext} 主表上下文
 */
export function provideEmployeeHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): EmployeeHeaderMasterContext {
  const selecmedMasterRow = ref<EmployeeHeaderRowRecord | null>(null)
  const ctx: EmployeeHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(employeeMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {EmployeeHeaderMasterContext} 主表上下文
 */
export function useEmployeeHeaderMasterContext(): EmployeeHeaderMasterContext {
  const ctx = inject(employeeMasterContextKey)
  if (!ctx) {
    throw new Error('useEmployeeHeaderMasterContext must be used within employee index')
  }
  return ctx
}
