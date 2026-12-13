// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/cost/issue/composables
// 文件名称：useIssueMasterContext.ts
// 功能描述：品质问题应对主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { QualityIssueHeader } from '@/types/logistics/quality/cost/issueHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type QualityIssueHeaderRowRecord = QualityIssueHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface QualityIssueMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<QualityIssueHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const qualityIssueMasterContextKey: InjectionKey<QualityIssueMasterContext> = Symbol('issueMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {QualityIssueMasterContext} 主表上下文
 */
export function provideQualityIssueMasterContext(listPeriodRange?: Ref<[string, string] | null>): QualityIssueMasterContext {
  const selecmedMasterRow = ref<QualityIssueHeaderRowRecord | null>(null)
  const ctx: QualityIssueMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(qualityIssueMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {QualityIssueMasterContext} 主表上下文
 */
export function useQualityIssueMasterContext(): QualityIssueMasterContext {
  const ctx = inject(qualityIssueMasterContextKey)
  if (!ctx) {
    throw new Error('useQualityIssueMasterContext must be used within issue index')
  }
  return ctx
}
