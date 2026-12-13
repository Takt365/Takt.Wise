// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/operation/iqc-order-item/composables
// 文件名称：useIqcOrderLineMasterContext.ts
// 功能描述：IQC进货检验单明细实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { IqcOrderLine } from '@/types/logistics/quality/operation/iqcOrderLine.types'

/** 主表选中行上下文 */
export interface IqcOrderLineMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<IqcOrderLine | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const iqcOrderLineMasterContextKey: InjectionKey<IqcOrderLineMasterContext> = Symbol('iqc-order-itemMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {IqcOrderLineMasterContext} 主表上下文
 */
export function provideIqcOrderLineMasterContext(listPeriodRange?: Ref<[string, string] | null>): IqcOrderLineMasterContext {
  const selecmedMasterRow = ref<IqcOrderLine | null>(null)
  const ctx: IqcOrderLineMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(iqcOrderLineMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {IqcOrderLineMasterContext} 主表上下文
 */
export function useIqcOrderLineMasterContext(): IqcOrderLineMasterContext {
  const ctx = inject(iqcOrderLineMasterContextKey)
  if (!ctx) {
    throw new Error('useIqcOrderLineMasterContext must be used within iqc-order-item index')
  }
  return ctx
}
