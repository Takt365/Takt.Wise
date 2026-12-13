// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/routine/document-center/document/composables
// 文件名称：useDocumentHeaderMasterContext.ts
// 功能描述：文管中心主实体 支持制度、流程、模板等文档的分类、版本与权限控制主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { DocumentHeader } from '@/types/routine/document-center/documentHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type DocumentHeaderRowRecord = DocumentHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface DocumentHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<DocumentHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const documentMasterContextKey: InjectionKey<DocumentHeaderMasterContext> = Symbol('documentMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {DocumentHeaderMasterContext} 主表上下文
 */
export function provideDocumentHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): DocumentHeaderMasterContext {
  const selecmedMasterRow = ref<DocumentHeaderRowRecord | null>(null)
  const ctx: DocumentHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(documentMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {DocumentHeaderMasterContext} 主表上下文
 */
export function useDocumentHeaderMasterContext(): DocumentHeaderMasterContext {
  const ctx = inject(documentMasterContextKey)
  if (!ctx) {
    throw new Error('useDocumentHeaderMasterContext must be used within document index')
  }
  return ctx
}
