// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/utils/workflow
// 文件名称：flowFormMode.ts
// 创建时间：2026-03-12
// 创建人：Takt365(Cursor AI)
// 功能描述：流程表单运行时形态（Form_Draft / Form_Approval / Form_View）；与 09-workflow §2.1 对齐
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

/**
 * 流程表单逻辑形态（同一 TaktFlowForm + FrmData，非三套独立定义）
 */
export type TaktFlowFormMode = 'draft' | 'approval' | 'view'

/** 流程实例状态（对齐 sys_flow_status / TaktFlowInstanceStatus） */
export const TAKT_FLOW_INSTANCE_STATUS = {
  Running: 0,
  Completed: 1,
  Rejected: 2,
  Suspended: 3,
  Terminated: 4,
  Draft: 5
} as const

/**
 * 按实例状态与页面上下文解析表单形态
 * @param instanceStatus 实例状态 int
 * @param context start/edit→Draft 可编；todo→Approval；detail→按状态（终态 View）
 * @returns {TaktFlowFormMode} draft | approval | view
 */
export function resolveFlowFormMode(
  instanceStatus: number | string | null | undefined,
  context: 'start' | 'todo' | 'detail' | 'edit' = 'detail'
): TaktFlowFormMode {
  if (context === 'todo') {
    return 'approval'
  }
  if (context === 'start') {
    return 'draft'
  }
  const status = typeof instanceStatus === 'string' ? Number(instanceStatus) : Number(instanceStatus)
  if (Number.isNaN(status)) {
    return 'view'
  }
  if (status === TAKT_FLOW_INSTANCE_STATUS.Draft) {
    return 'draft'
  }
  if (
    status === TAKT_FLOW_INSTANCE_STATUS.Completed
    || status === TAKT_FLOW_INSTANCE_STATUS.Rejected
    || status === TAKT_FLOW_INSTANCE_STATUS.Terminated
  ) {
    return 'view'
  }
  // Running / Suspended：详情只读预览；edit 入口仅草稿开放，此处兜底 view
  if (context === 'edit') {
    return status === TAKT_FLOW_INSTANCE_STATUS.Draft ? 'draft' : 'view'
  }
  if (status === TAKT_FLOW_INSTANCE_STATUS.Running) {
    return 'approval'
  }
  return 'view'
}

/**
 * 表单字段是否可编辑（仅 Form_Draft）
 * @param mode 表单形态
 * @returns {boolean} 是否可编辑
 */
export function isFlowFormEditable(mode: TaktFlowFormMode): boolean {
  return mode === 'draft'
}

/**
 * 是否只读展示（Form_Approval / Form_View）
 * @param mode 表单形态
 * @returns {boolean} 是否只读
 */
export function isFlowFormReadonly(mode: TaktFlowFormMode): boolean {
  return mode !== 'draft'
}
