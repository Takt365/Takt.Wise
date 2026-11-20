// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/cost/assurance/composables
// 文件名称：useAssuranceMasterContext.ts
// 功能描述：品质业务主表主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { QualityAssuranceHeader } from '@/types/logistics/quality/cost/assuranceHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type QualityAssuranceHeaderRowRecord = QualityAssuranceHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface QualityAssuranceMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<QualityAssuranceHeaderRowRecord | null>
}

const qualityAssuranceMasterContextKey: InjectionKey<QualityAssuranceMasterContext> = Symbol('assuranceMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {QualityAssuranceMasterContext} 主表上下文
 */
export function provideQualityAssuranceMasterContext(): QualityAssuranceMasterContext {
  const selecmedMasterRow = ref<QualityAssuranceHeaderRowRecord | null>(null)
  const ctx: QualityAssuranceMasterContext = { selecmedMasterRow }
  provide(qualityAssuranceMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {QualityAssuranceMasterContext} 主表上下文
 */
export function useQualityAssuranceMasterContext(): QualityAssuranceMasterContext {
  const ctx = inject(qualityAssuranceMasterContextKey)
  if (!ctx) {
    throw new Error('useQualityAssuranceMasterContext must be used within assurance index')
  }
  return ctx
}
