// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/views/human-resource/talent/hiring/composables
// 文件名称：useOfferI18n.ts
// 功能描述：正式录用字段清单 + useTalentHiringI18n（字段名映射一次，文案由 entity.talenthiring.* 种子动态解析）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { TalentHiringQuery } from '@/types/human-resource/talent/hiring.types'
import { buildEntitySelfI18nKey } from '@/utils/taktEntityI18n'
import { useEntityFieldI18n, type EntityFieldPlaceholderKind } from '@/composables/useEntityFieldI18n'

/** 与 TaktTalentHiringI18nSeedData 一致的实体 slug */
export const TALENTOFFER_ENTITY_SLUG = 'talenthiring'

/** entity.talenthiring._self 静态属性（导入组件 entity-i18n-key 等） */
export const TALENTOFFER_SELF_I18N_KEY = buildEntitySelfI18nKey(TALENTOFFER_ENTITY_SLUG)

/** 列表业务列（不含主键） */
export const TALENTOFFER_LIST_FIELDS = [
  'hiringCode',
  'hireDate',
  'employeeHeaderId',
  'deptId',
  'deptName',
  'postId',
  'postName',
  'reason',
  'remark',
] as const

/** 表单控件默认占位类型（仅 UI/校验语义，不含 i18n 键） */
export const TALENTOFFER_PLACEHOLDER = {

} as const satisfies Record<string, EntityFieldPlaceholderKind>

/** 表单 ph() 可接受的字段（与 PLACEHOLDER 键一致，避免与 LIST_FIELDS 导航列混用） */
export type TalentHiringField = keyof typeof TALENTOFFER_PLACEHOLDER

/** 高级查询可 trim 的字符串字段 */
export const TALENTOFFER_QUERY_STRING_FIELDS = [

] as const satisfies readonly (keyof TalentHiringQuery)[]

export type TalentHiringQueryField = (typeof TALENTOFFER_QUERY_STRING_FIELDS)[number]

/** 高级查询抽屉全部字段（含数值） */
export const TALENTOFFER_QUERY_FIELDS: readonly TalentHiringQueryField[] = [...TALENTOFFER_QUERY_STRING_FIELDS]

/**
 * 正式录用字段 i18n：index / offer-form 统一入口
 */
export function useTalentHiringI18n() {
  const ef = useEntityFieldI18n(TALENTOFFER_ENTITY_SLUG)

  function ph(field: TalentHiringField): string {
    return ef.placeholder(field, TALENTOFFER_PLACEHOLDER[field])
  }

  function queryPh(field: TalentHiringQueryField, kind: EntityFieldPlaceholderKind): string {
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
