// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/logistics/manufacturing/mps/master-production-schedule/composables
// 文件名称：useMasterProductionScheduleHeaderI18n.ts
// 功能描述：主生产计划 MPS 头表字段清单 + useMasterProductionScheduleHeaderI18n（字段名映射一次，文案由 entity.masterproductionscheduleheader.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MasterProductionScheduleHeaderQuery } from '@/types/logistics/manufacturing/mps/masterProductionScheduleHeader.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktMasterProductionScheduleHeaderHeaderI18nSeedData 一致的实体 slug */
export const MASTERPRODUCTIONSCHEDULE_ENTITY_SLUG = 'masterproductionscheduleheader'

/** entity.masterproductionscheduleheader._self 静态属性（导入组件 entity-i18n-key 等） */
export const MASTERPRODUCTIONSCHEDULE_SELF_I18N_KEY = buildEntitySelfI18nKey(MASTERPRODUCTIONSCHEDULE_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const MASTERPRODUCTIONSCHEDULE_LIST_FIELDS = [
  'mpsCode',
  'masterDemandScheduleHeaderId',
  'mdsCode',
  'planPeriodStart',
  'planPeriodEnd',
  'bucketType',
  'scheduleStatus',
  'remark',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const MASTERPRODUCTIONSCHEDULE_PLACEHOLDER = {

} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type MasterProductionScheduleHeaderField = keyof typeof MASTERPRODUCTIONSCHEDULE_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const MASTERPRODUCTIONSCHEDULE_QUERY_STRING_FIELDS = [

] as const satisfies readonly (keyof MasterProductionScheduleHeaderQuery)[]

export type MasterProductionScheduleHeaderQueryField = (typeof MASTERPRODUCTIONSCHEDULE_QUERY_STRING_FIELDS)[number]

/** 高级查询抽屉全部字段（含数值） */
export const MASTERPRODUCTIONSCHEDULE_QUERY_FIELDS: readonly MasterProductionScheduleHeaderQueryField[] = [...MASTERPRODUCTIONSCHEDULE_QUERY_STRING_FIELDS]

/**
 * 主生产计划 MPS 头表字段 i18n：index / master-production-schedule-form 统一入口
 */
export function useMasterProductionScheduleHeaderI18n() {
  const ef = useEntityFieldI18n(MASTERPRODUCTIONSCHEDULE_ENTITY_SLUG)

  function ph(field: MasterProductionScheduleHeaderField): string {
    return ef.placeholder(field, MASTERPRODUCTIONSCHEDULE_PLACEHOLDER[field])
  }

  function queryPh(field: MasterProductionScheduleHeaderQueryField, kind: EntityFieldPlaceholderKind): string {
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
