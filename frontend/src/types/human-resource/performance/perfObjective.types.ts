// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/human-resource/performance
// 文件名称：perfObjective.types.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/performance 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 员工绩效目标
 * 对应前端 TaktPerfObjectiveDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 PerfObjective
 * @description 对应后端 TaktPerfObjectiveDto
 */
export interface PerfObjective extends ApprovalDtoBase {

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * PerfObjective 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PerfObjectiveExport
 * @description 对应后端 TaktPerfObjectiveExportDto
 */
export interface PerfObjectiveExport {
  /**
   * PerfObjectiveID
   */
  perfObjectiveId: string;

  /**
   * 员工 ID
   */
  employeeHeaderId: string;

  /**
   * 员工姓名
   */
  employeeName: string;

  /**
   * 方案指标 ID
   */
  perfPlanId: string;

  /**
   * 目标周期（如 2026-Q1、2026-Annual）
   */
  objectivePeriod: string;

  /**
   * 目标描述
   */
  objectiveDescription: string;

  /**
   * 目标值
   */
  targetValue: number;

  /**
   * 实际完成值
   */
  actualValue: number;

  /**
   * 完成百分比（%）
   */
  completionPercentage: number;

  /**
   * 目标权重（%）
   */
  objectiveWeight: number;

  /**
   * 开始日期
   */
  startDate: string;

  /**
   * 截止日期
   */
  dueDate: string;

  /**
   * 目标达成说明
   */
  achievementNotes: string;

  /**
   * 业务状态（0=待确认 1=进行中 2=已完成）
   */
  objectiveStatus: number;

  /**
   * 关联工厂
   */
  plantCode?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建时间
   */
  createdAt: string;

}

/**
 * PerfObjectiveQuery
 * @description 对应后端 TaktPerfObjectiveQueryDto
 */
export interface PerfObjectiveQuery extends TaktPagedQuery {
  /**
   * /// 租户编码 ///
   */
  tenantCode?: string;

  /**
   * /// 公司代码 ///
   */
  companyCode?: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode?: string;

  /**
   * /// 员工 ID ///
   */
  employeeHeaderId?: string;

  /**
   * /// 员工姓名 ///
   */
  employeeName?: string;

  /**
   * /// 方案指标 ID ///
   */
  perfPlanId?: string;

  /**
   * /// 目标周期（如 2026-Q1、2026-Annual） ///
   */
  objectivePeriod?: string;

  /**
   * /// 目标描述 ///
   */
  objectiveDescription?: string;

  /**
   * /// 目标值 ///
   */
  targetValue?: number;

  /**
   * /// 实际完成值 ///
   */
  actualValue?: number;

  /**
   * /// 完成百分比（%） ///
   */
  completionPercentage?: number;

  /**
   * /// 目标权重（%） ///
   */
  objectiveWeight?: number;

  /**
   * /// 开始日期（范围查询-开始） ///
   */
  startDateStart?: string;

  /**
   * /// 开始日期（范围查询-结束） ///
   */
  startDateEnd?: string;

  /**
   * /// 截止日期（范围查询-开始） ///
   */
  dueDateStart?: string;

  /**
   * /// 截止日期（范围查询-结束） ///
   */
  dueDateEnd?: string;

  /**
   * /// 目标达成说明 ///
   */
  achievementNotes?: string;

  /**
   * /// 关联工厂 ///
   */
  plantCode?: string;

  /**
   * /// 业务状态（0=待确认 1=进行中 2=已完成） ///
   */
  objectiveStatus?: number;

  /**
   * /// 审批状态（字典 sys_approval_status；与 TaktApprovalEntityBase.ApprovalStatus 一致） ///
   */
  approvalStatus?: number;

  /**
   * /// 发起人ID ///
   */
  initiatorId?: string;

  /**
   * /// 发起时间（范围查询-开始） ///
   */
  initiatedAtStart?: string;

  /**
   * /// 发起时间（范围查询-结束） ///
   */
  initiatedAtEnd?: string;

  /**
   * /// 最终审批人ID ///
   */
  approvedBy?: string;

  /**
   * /// 最终审批时间（范围查询-开始） ///
   */
  approvedAtStart?: string;

  /**
   * /// 最终审批时间（范围查询-结束） ///
   */
  approvedAtEnd?: string;

  /**
   * /// 流程实例 ID ///
   */
  flowInstanceId?: string;

  /**
   * /// 创建时间（范围查询-开始） ///
   */
  createdAtStart?: string;

  /**
   * /// 创建时间（范围查询-结束） ///
   */
  createdAtEnd?: string;

  /**
   * /// 扩展字段JSON ///
   */
  extField?: string;

  /**
   * /// 备注（模糊查询） ///
   */
  remark?: string;
}

/**
 * PerfObjectiveCreate
 * @description 对应后端 TaktPerfObjectiveCreateDto
 */
export interface PerfObjectiveCreate {
  /**
   * /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code） ///
   */
  tenantCode: string;

  /**
   * /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode） ///
   */
  companyCode: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode: string;

  /**
   * /// 员工 ID ///
   */
  employeeHeaderId: string;

  /**
   * /// 员工姓名 ///
   */
  employeeName: string;

  /**
   * /// 方案指标 ID ///
   */
  perfPlanId: string;

  /**
   * /// 目标周期（如 2026-Q1、2026-Annual） ///
   */
  objectivePeriod: string;

  /**
   * /// 目标描述 ///
   */
  objectiveDescription: string;

  /**
   * /// 目标值 ///
   */
  targetValue: number;

  /**
   * /// 实际完成值 ///
   */
  actualValue: number;

  /**
   * /// 完成百分比（%） ///
   */
  completionPercentage: number;

  /**
   * /// 目标权重（%） ///
   */
  objectiveWeight: number;

  /**
   * /// 开始日期 ///
   */
  startDate: string;

  /**
   * /// 截止日期 ///
   */
  dueDate: string;

  /**
   * /// 目标达成说明 ///
   */
  achievementNotes: string;

  /**
   * /// 关联工厂 ///
   */
  plantCode: string;

  /**
   * /// 业务状态（0=待确认 1=进行中 2=已完成） ///
   */
  objectiveStatus: number;

  /**
   * /// 扩展字段JSON ///
   */
  extField?: string;

  /**
   * /// 备注 ///
   */
  remark?: string;
}

/**
 * PerfObjectiveUpdate
 * @description 对应后端 TaktPerfObjectiveUpdateDto
 */
export interface PerfObjectiveUpdate extends PerfObjectiveCreate {
  /**
   * /// PerfObjectiveID（标识要更新的实体） ///
   */
  perfObjectiveId: string;
}
