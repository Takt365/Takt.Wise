// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/engineering-change/ec-te/composables
// 文件名称：useSourceEcHeaderInputFields.ts
// 功能描述：来源设变录入列表字段（与 TaktSourceEcHeader / TaktEcTeSourceEcHeaderInputItemDto 对齐）+ 复用 entity.sourceecheader.* i18n
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { EcTeSourceEcHeaderInputItem } from '@/types/logistics/manufacturing/engineering-change/ecTeSourceInput.types'
import {
  useSourceEcHeaderI18n,
  type SourceEcHeaderField,
} from '@/views/logistics/manufacturing/engineering-change/source-ec/composables/useSourceEcHeaderI18n'

/** 未导入列表列：TaktSourceEcHeader 主表字段（与后端 SourceEcCode 等一致，禁止 No 后缀） */
export const SOURCE_EC_INPUT_SOURCE_FIELDS = [
  'sourceEcCode',
  'sourceModel',
  'sourceTitle',
  'sourceStatus',
  'sourceIssueDate',
] as const satisfies readonly SourceEcHeaderField[]

/** 录入列表扩展列（列表 DTO 聚合字段，非 TaktSourceEcHeader 实体列） */
export const SOURCE_EC_INPUT_EXTRA_FIELDS = ['detailCount'] as const

export type SourceEcHeaderInputSourceField = (typeof SOURCE_EC_INPUT_SOURCE_FIELDS)[number]
export type SourceEcHeaderInputExtraField = (typeof SOURCE_EC_INPUT_EXTRA_FIELDS)[number]
export type SourceEcHeaderInputListField = SourceEcHeaderInputSourceField | SourceEcHeaderInputExtraField

/**
 * 来源设变录入：复用设变来源 entity.sourceecheader.* 字段 i18n
 */
export function useSourceEcHeaderInputI18n() {
  return useSourceEcHeaderI18n()
}

/**
 * 读取来源设变录入列表行字段
 * @param record 行数据
 * @param field 字段名
 * @returns 字段值
 */
export function getSourceEcHeaderInputField(
  record: EcTeSourceEcHeaderInputItem,
  field: SourceEcHeaderInputListField,
): unknown {
  return record?.[field as keyof EcTeSourceEcHeaderInputItem]
}
