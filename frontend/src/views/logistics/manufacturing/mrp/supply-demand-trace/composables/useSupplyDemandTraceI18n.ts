// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mrp/supply-demand-trace/composables
// 文件名称：useSupplyDemandTraceI18n.ts
// 功能描述：MRP 供需追溯行字段清单 + useMrpSupplyDemandTraceI18n（字段名映射一次，文案由 entity.mrpsupplydemandtrace.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MrpSupplyDemandTraceQuery } from '@/types/logistics/manufacturing/mrp/supplyDemandTrace.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMrpSupplyDemandTraceI18nSeedData 一致的实体 slug */
export const MRPSUPPLYDEMANDTRACE_ENTITY_SLUG = 'mrpsupplydemandtrace'

/** entity.mrpsupplydemandtrace._self 静态属性（导入组件 entity-i18n-key 等） */
export const MRPSUPPLYDEMANDTRACE_SELF_I18N_KEY = buildEntitySelfI18nKey(MRPSUPPLYDEMANDTRACE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MRPSUPPLYDEMANDTRACE_LIST_FIELDS = [
  'traceCode',
  'materialRequirementsPlanningHeaderId',
  'materialRequirementsPlanningCode',
  'materialRequirementsPlanningLineId',
  'materialCode',
  'materialDescription',
  'parentMaterialCode',
  'bomLevel',
  'requirementDate',
  'plannedBatch',
  'demandType',
  'demandSourceCode',
  'demandQuantity',
  'supplyType',
  'supplySourceCode',
  'supplyQuantity',
  'peggingQuantity',
  'grossRequirement',
  'onHandQuantity',
  'scheduledReceipts',
  'netRequirement',
  'procurementType',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MRPSUPPLYDEMANDTRACE_PLACEHOLDER = {
  tenantCode: 'optional',
  companyCode: 'optional',
  cultureCode: 'optional',
  plantCode: 'optional',
  traceCode: 'required',
  materialRequirementsPlanningHeaderId: 'required',
  materialRequirementsPlanningCode: 'optional',
  materialRequirementsPlanningLineId: 'optional',
  materialCode: 'required',
  materialDescription: 'optional',
  parentMaterialCode: 'optional',
  bomLevel: 'select',
  requirementDate: 'select',
  plannedBatch: 'optional',
  demandType: 'select',
  demandSourceCode: 'optional',
  demandQuantity: 'select',
  supplyType: 'select',
  supplySourceCode: 'optional',
  supplyQuantity: 'select',
  peggingQuantity: 'select',
  grossRequirement: 'select',
  onHandQuantity: 'select',
  scheduledReceipts: 'select',
  netRequirement: 'select',
  procurementType: 'select',
  extField: 'optional',
  remark: 'optional',
} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MrpSupplyDemandTraceField = keyof typeof MRPSUPPLYDEMANDTRACE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MRPSUPPLYDEMANDTRACE_QUERY_STRING_FIELDS = [
  'cultureCode',
  'traceCode',
  'materialRequirementsPlanningHeaderId',
  'materialRequirementsPlanningCode',
  'materialRequirementsPlanningLineId',
  'materialCode',
  'materialDescription',
  'parentMaterialCode',
  'requirementDateStart',
  'requirementDateEnd',
  'plannedBatch',
  'demandSourceCode',
  'supplySourceCode',
  'createdAtStart',
  'createdAtEnd',
  'extField',
  'remark',
] as const satisfies readonly (keyof MrpSupplyDemandTraceQuery)[]

export type MrpSupplyDemandTraceQueryField =
  | (typeof MRPSUPPLYDEMANDTRACE_QUERY_STRING_FIELDS)[number]
  | 'bomLevel' | 'demandType' | 'demandQuantity' | 'supplyType' | 'supplyQuantity' | 'peggingQuantity' | 'grossRequirement' | 'onHandQuantity' | 'scheduledReceipts' | 'netRequirement' | 'procurementType'

/** 高级查询抽屉全部字段（含数值） */
export const MRPSUPPLYDEMANDTRACE_QUERY_FIELDS: readonly MrpSupplyDemandTraceQueryField[] = [
  ...MRPSUPPLYDEMANDTRACE_QUERY_STRING_FIELDS,
  'bomLevel',
  'demandType',
  'demandQuantity',
  'supplyType',
  'supplyQuantity',
  'peggingQuantity',
  'grossRequirement',
  'onHandQuantity',
  'scheduledReceipts',
  'netRequirement',
  'procurementType',
]

/**
 * MRP 供需追溯行字段 i18n：index / MrpSupplyDemandTraceForm 统一入口
 */
export function useMrpSupplyDemandTraceI18n() {
  const ef = useEntityFieldI18n(MRPSUPPLYDEMANDTRACE_ENTITY_SLUG)

  function ph(field: MrpSupplyDemandTraceField): string {
    return ef.placeholder(field, MRPSUPPLYDEMANDTRACE_PLACEHOLDER[field])
  }

  function queryPh(field: MrpSupplyDemandTraceQueryField, kind: EntityFieldPlaceholderKind): string {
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
