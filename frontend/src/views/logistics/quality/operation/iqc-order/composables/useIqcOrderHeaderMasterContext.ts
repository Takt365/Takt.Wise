// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/logistics/quality/operation/iqc-order/composables
// 文件名称：useIqcOrderHeaderMasterContext.ts
// 功能描述：IQC进货检验单实体主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { IqcOrderHeader } from '@/types/logistics/quality/operation/iqcOrderHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type IqcOrderHeaderRowRecord = IqcOrderHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface IqcOrderHeaderMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<IqcOrderHeaderRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const iqcOrderHeaderMasterContextKey: InjectionKey<IqcOrderHeaderMasterContext> = Symbol('iqc-orderMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {IqcOrderHeaderMasterContext} 主表上下文
 */
export function provideIqcOrderHeaderMasterContext(listPeriodRange?: Ref<[string, string] | null>): IqcOrderHeaderMasterContext {
  const selecmedMasterRow = ref<IqcOrderHeaderRowRecord | null>(null)
  const ctx: IqcOrderHeaderMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(iqcOrderHeaderMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {IqcOrderHeaderMasterContext} 主表上下文
 */
export function useIqcOrderHeaderMasterContext(): IqcOrderHeaderMasterContext {
  const ctx = inject(iqcOrderHeaderMasterContextKey)
  if (!ctx) {
    throw new Error('useIqcOrderHeaderMasterContext must be used within iqc-order index')
  }
  return ctx
}
