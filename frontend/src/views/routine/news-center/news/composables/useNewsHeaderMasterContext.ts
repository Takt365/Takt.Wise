// ========================================
// 项目名称：节拍智控 · TaktWise (TDF)
// 命名空间：@/views/routine/news-center/news-comment/composables
// 文件名称：useNewsHeaderMasterContext.ts
// 功能描述：新闻中心主实体 支持分类、置顶、推荐、社交统计主表选中行上下文（供右侧明细面板读取）
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// ========================================

import type { InjectionKey, Ref } from 'vue'
import type { NewsHeader } from '@/types/routine/news-center/newsHeader.types'

/** 表格行类型（与 index 列表行、TaktSingleTable slot record 一致） */
export type NewsRowRecord = NewsHeader | Record<string, unknown>

/** 主表选中行上下文 */
export interface NewsMasterContext {
  /** 当前选中的主表行（右侧明细依赖） */
  selecmedMasterRow: Ref<NewsRowRecord | null>
  /** 主表查询栏期间；子表查询使用同一年月区间 */
  listPeriodRange?: Ref<[string, string] | null>
}

const newsMasterContextKey: InjectionKey<NewsMasterContext> = Symbol('newsMasterContext')

/**
 * 在主表页 provide 选中行上下文
 * @param listPeriodRange 主表查询栏期间；传入后子表按同一区间查询
 * @returns {NewsMasterContext} 主表上下文
 */
export function provideNewsMasterContext(listPeriodRange?: Ref<[string, string] | null>): NewsMasterContext {
  const selecmedMasterRow = ref<NewsRowRecord | null>(null)
  const ctx: NewsMasterContext = { selecmedMasterRow, listPeriodRange }
  provide(newsMasterContextKey, ctx)
  return ctx
}

/**
 * 在明细面板 inject 主表选中行
 * @returns {NewsMasterContext} 主表上下文
 */
export function useNewsHeaderMasterContext(): NewsMasterContext {
  const ctx = inject(newsMasterContextKey)
  if (!ctx) {
    throw new Error('useNewsHeaderMasterContext must be used within news index')
  }
  return ctx
}
