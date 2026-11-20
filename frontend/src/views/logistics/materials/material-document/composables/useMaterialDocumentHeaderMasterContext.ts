// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/materials/material-document/composables
// 文件名称：useMaterialDocumentHeaderMasterContext.ts
// 功能描述：物料凭证主表实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { MaterialDocumentHeader } from '@/types/logistics/materials/materialDocumentHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type MaterialDocumentHeaderRowRecord = MaterialDocumentHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface MaterialDocumentHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<MaterialDocumentHeaderRowRecord | null>
}

const materialDocumentHeaderMasterContextKey: InjectionKey<MaterialDocumentHeaderMasterContext> = Symbol('material-documentMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @returns {MaterialDocumentHeaderMasterContext} 主表上下文
 */
export function provideMaterialDocumentHeaderMasterContext(): MaterialDocumentHeaderMasterContext {
  const selecmedMasterRow = ref<MaterialDocumentHeaderRowRecord | null>(null)
  const ctx: MaterialDocumentHeaderMasterContext = { selecmedMasterRow }
  provide(materialDocumentHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {MaterialDocumentHeaderMasterContext} 主表上下文
 */
export function useMaterialDocumentHeaderMasterContext(): MaterialDocumentHeaderMasterContext {
  const ctx = inject(materialDocumentHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useMaterialDocumentHeaderMasterContext must be used within material-document index')
  }
  return ctx
}
