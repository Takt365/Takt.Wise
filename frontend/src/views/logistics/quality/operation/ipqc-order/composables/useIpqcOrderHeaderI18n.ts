// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/quality/operation/ipqc-order/composables
// 文件名称：useIpqcOrderHeaderI18n.ts
// 功能描述：IPQC制程检验单实体字段清单 + useIpqcOrderHeaderI18n（字段名映射一次，文案由 entity.ipqcorderheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { IpqcOrderHeaderQuery } from '@/types/logistics/quality/operation/ipqcOrderHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktIpqcOrderHeaderI18nSeedData 一致的实体 slug */
export const IPQCORDER_ENTITY_SLUG = 'ipqcorderheader'

/** entity.ipqcorderheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const IPQCORDER_SELF_I18N_KEY = buildEntitySelfI18nKey(IPQCORDER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const IPQCORDER_LIST_FIELDS = [
  'sourceCode',
  'inspectionDate',
  'ipqcOrderCode',
  'processCode',
  'processName',
  'totalProductionQuantity',
  'totalSampleQuantity',
  'totalQualifiedQuantity',
  'totalUnqualifiedQuantity',
  'totalInspectionReturnQuantity',
  'judgeByEmployeeName',
  'judgeDate',
  'judgeDescription',
  'judgeStatus',
  'remark',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const IPQCORDER_PLACEHOLDER = {
  plantCode: 'optional',
  cultureCode: 'optional',
  sourceCode: 'select',
  processCode: 'required',
  processName: 'required',
  inspectionDate: 'select',
  totalProductionQuantity: 'optional',
  totalSampleQuantity: 'optional',
  totalQualifiedQuantity: 'optional',
  totalUnqualifiedQuantity: 'optional',
  totalInspectionReturnQuantity: 'optional',
  judgeByEmployeeName: 'optional',
  judgeDate: 'select',
  judgeDescription: 'optional',
  judgeStatus: 'select',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type IpqcOrderHeaderField = keyof typeof IPQCORDER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const IPQCORDER_QUERY_STRING_FIELDS = [

] as const satisfies readonly (keyof IpqcOrderHeaderQuery)[]

export type IpqcOrderHeaderQueryField = (typeof IPQCORDER_QUERY_STRING_FIELDS)[number]

/** 高级查询抽屉全部字段（含数值） */
export const IPQCORDER_QUERY_FIELDS: readonly IpqcOrderHeaderQueryField[] = [...IPQCORDER_QUERY_STRING_FIELDS]

/**
 * IPQC制程检验单实体字段 i18n：index / ipqc-order-form 统一入口
 */
export function useIpqcOrderHeaderI18n() {
  const ef = useEntityFieldI18n(IPQCORDER_ENTITY_SLUG)

  function ph(field: IpqcOrderHeaderField): string {
    return ef.placeholder(field, IPQCORDER_PLACEHOLDER[field])
  }

  function queryPh(field: IpqcOrderHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
    return ef.queryPlaceholder(field, kind)
  }

  return {
    t: ef.t,
    label: ef.label,
    queryLabel: ef.queryLabel,
    queryPh,
    self: ef.self,
    ph,
  }
}
