// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/cost/incident/composables
// 文件名称：useIncidentMasterContext.ts
// 功能描述：品质事故主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { QualityIncidentHeader } from '@/types/logistics/quality/cost/incident.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type QualityIncidentHeaderRowRecord = QualityIncidentHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface QualityIncidentHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<QualityIncidentHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const qualityIncidentHeaderMasterContextKey: InjectionKey<QualityIncidentHeaderMasterContext> = Symbol('incidentMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {QualityIncidentHeaderMasterContext} 主表上下文
 */
export function provideQualityIncidentHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): QualityIncidentHeaderMasterContext {
  const selecmedMasterRow = ref<QualityIncidentHeaderRowRecord | null>(null)
  const ctx: QualityIncidentHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(qualityIncidentHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {QualityIncidentHeaderMasterContext} 主表上下文
 */
export function useQualityIncidentHeaderMasterContext(): QualityIncidentHeaderMasterContext {
  const ctx = inject(qualityIncidentHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useQualityIncidentHeaderMasterContext must be used within incident index')
  }
  return ctx
}
