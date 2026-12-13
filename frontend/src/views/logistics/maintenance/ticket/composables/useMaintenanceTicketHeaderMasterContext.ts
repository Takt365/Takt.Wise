// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/maintenance/ticket/composables
// 文件名称：useMaintenanceTicketHeaderMasterContext.ts
// 功能描述：维护工单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { MaintenanceTicketHeader } from '@/types/logistics/maintenance/ticket.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type MaintenanceTicketHeaderRowRecord = MaintenanceTicketHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface MaintenanceTicketHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<MaintenanceTicketHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const maintenanceTicketHeaderMasterContextKey: InjectionKey<MaintenanceTicketHeaderMasterContext> = Symbol('work-orderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {MaintenanceTicketHeaderMasterContext} 主表上下文
 */
export function provideMaintenanceTicketHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): MaintenanceTicketHeaderMasterContext {
  const selecmedMasterRow = ref<MaintenanceTicketHeaderRowRecord | null>(null)
  const ctx: MaintenanceTicketHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(maintenanceTicketHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {MaintenanceTicketHeaderMasterContext} 主表上下文
 */
export function useMaintenanceTicketHeaderMasterContext(): MaintenanceTicketHeaderMasterContext {
  const ctx = inject(maintenanceTicketHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useMaintenanceTicketHeaderMasterContext must be used within work-order index')
  }
  return ctx
}
