// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/human-resource/talent
// 文件名称：staffingRequisition.types.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/talent 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 用人需求（审批单；状态见 <see cref="TaktApprovalEntityBase.ApprovalStatus"/>）
 * 对应前端 TaktStaffingRequisitionDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 StaffingRequisition
 * @description 对应后端 TaktStaffingRequisitionDto
 */
export interface StaffingRequisition extends ApprovalDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 需求单号（ReqCode，租户+公司内唯一；自动生成，如 PR-2026-00123）
   */
  reqCode?: string;

  /**
   * 申请部门ID（DeptID，FK→TaktDept）
   */
  deptId?: string;

  /**
   * 申请岗位ID（PositionID，FK→TaktPost）
   */
  postId?: string;

  /**
   * 职级（JobGrade/Rank，如专员/主任/工程师）
   */
  jobGrade?: string;

  /**
   * 需求人数（RequestQty，默认 1）
   */
  requestQty?: number;

  /**
   * 编制类型（HeadcountType：正式/派遣/实习生/临时）
   */
  headcountType?: string;

  /**
   * 需求原因（ReasonCode：新增编制/离职补充/业务扩大/替岗）
   */
  reasonCode?: string;

  /**
   * 替补员工ID（ReplaceEmpID，离职补充时填原员工，FK→TaktEmployeeHeader，可空）
   */
  replaceEmployeeId?: string;

  /**
   * 期望入职日（ExpectedOnboardDate）
   */
  expectedOnboardDate?: string;

  /**
   * 合同类型（ContractType：固定期/无固定/实习协议）
   */
  contractType?: string;

  /**
   * 工作地点（WorkLocation，如工厂/分公司）
   */
  workLocation?: string;

  /**
   * 岗位职责（JobDesc）
   */
  jobDesc?: string;

  /**
   * 任职要求（Qualification，学历/经验/技能）
   */
  qualification?: string;

  /**
   * 预算年度（BudgetYear，用于 headcount 控制）
   */
  budgetYear?: string;

  /**
   * 职位发布（子表，级联保存）
   */
  jobPostings?: JobPostingCreate[];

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
 * StaffingRequisition 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 StaffingRequisitionExport
 * @description 对应后端 TaktStaffingRequisitionExportDto
 */
export interface StaffingRequisitionExport {
  /**
   * StaffingRequisitionID
   */
  staffingRequisitionId: string;

  /**
   * 需求单号（ReqCode，租户+公司内唯一；自动生成，如 PR-2026-00123）
   */
  reqCode: string;

  /**
   * 申请部门ID（DeptID，FK→TaktDept）
   */
  deptId: string;

  /**
   * 申请岗位ID（PositionID，FK→TaktPost）
   */
  postId: string;

  /**
   * 职级（JobGrade/Rank，如专员/主任/工程师）
   */
  jobGrade?: string;

  /**
   * 需求人数（RequestQty，默认 1）
   */
  requestQty: number;

  /**
   * 编制类型（HeadcountType：正式/派遣/实习生/临时）
   */
  headcountType: string;

  /**
   * 需求原因（ReasonCode：新增编制/离职补充/业务扩大/替岗）
   */
  reasonCode: string;

  /**
   * 替补员工ID（ReplaceEmpID，离职补充时填原员工，FK→TaktEmployeeHeader，可空）
   */
  replaceEmployeeId?: string;

  /**
   * 期望入职日（ExpectedOnboardDate）
   */
  expectedOnboardDate?: string;

  /**
   * 合同类型（ContractType：固定期/无固定/实习协议）
   */
  contractType?: string;

  /**
   * 工作地点（WorkLocation，如工厂/分公司）
   */
  workLocation?: string;

  /**
   * 岗位职责（JobDesc）
   */
  jobDesc?: string;

  /**
   * 任职要求（Qualification，学历/经验/技能）
   */
  qualification?: string;

  /**
   * 预算年度（BudgetYear，用于 headcount 控制）
   */
  budgetYear?: string;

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
 * StaffingRequisitionQuery
 * @description 对应后端 TaktStaffingRequisitionQueryDto
 */
export interface StaffingRequisitionQuery extends TaktPagedQuery {
  /**
   * /// 租户编码 ///
   */
  tenantCode?: string;

  /**
   * /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode） ///
   */
  companyCode?: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode?: string;

  /**
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode） ///
   */
  plantCode?: string;

  /**
   * /// 需求单号（租户+公司内唯一；自动生成，如 PR-2026-00123） ///
   */
  reqCode?: string;

  /**
   * /// 申请部门（关联 TaktDept.Id，选项 TaktDepts/tree-options） ///
   */
  deptId?: string;

  /**
   * /// 申请岗位（选项 TaktPosts/options；DictValue=Id） ///
   */
  postId?: string;

  /**
   * /// 职级（可参照字典 sys_post_level；列存业务码，如 P3/M2） ///
   */
  jobGrade?: string;

  /**
   * /// 需求人数（默认 1） ///
   */
  requestQty?: number;

  /**
   * /// 编制类型（字典 humanresource_talent_headcount_type；列存 DictValue：formal/dispatch/intern/temp） ///
   */
  headcountType?: string;

  /**
   * /// 需求原因（字典 humanresource_talent_staffing_reason_code；列存 DictValue：new_headcount/replacement/expansion/substitute） ///
   */
  reasonCode?: string;

  /**
   * /// 替补员工（选项 TaktEmployeeHeaders/options；离职补充时填原员工，可空，DictValue=Id） ///
   */
  replaceEmployeeId?: string;

  /**
   * /// 期望入职日（范围查询-开始） ///
   */
  expectedOnboardDateStart?: string;

  /**
   * /// 期望入职日（范围查询-结束） ///
   */
  expectedOnboardDateEnd?: string;

  /**
   * /// 合同类型（字典 humanresource_talent_staffing_contract_type；列存 DictValue：fixed/indefinite/intern_agreement） ///
   */
  contractType?: string;

  /**
   * /// 工作地点（如工厂/分公司） ///
   */
  workLocation?: string;

  /**
   * /// 岗位职责 ///
   */
  jobDesc?: string;

  /**
   * /// 任职要求（学历/经验/技能） ///
   */
  qualification?: string;

  /**
   * /// 预算年度（用于 headcount 控制） ///
   */
  budgetYear?: string;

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
 * StaffingRequisitionCreate
 * @description 对应后端 TaktStaffingRequisitionCreateDto
 */
export interface StaffingRequisitionCreate {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入） ///
   */
  plantCode: string;

  /**
   * /// 需求单号（租户+公司内唯一；自动生成，如 PR-2026-00123） ///
   */
  reqCode: string;

  /**
   * /// 申请部门（关联 TaktDept.Id，选项 TaktDepts/tree-options） ///
   */
  deptId: string;

  /**
   * /// 申请岗位（选项 TaktPosts/options；DictValue=Id） ///
   */
  postId: string;

  /**
   * /// 职级（可参照字典 sys_post_level；列存业务码，如 P3/M2） ///
   */
  jobGrade?: string;

  /**
   * /// 需求人数（默认 1） ///
   */
  requestQty: number;

  /**
   * /// 编制类型（字典 humanresource_talent_headcount_type；列存 DictValue：formal/dispatch/intern/temp） ///
   */
  headcountType: string;

  /**
   * /// 需求原因（字典 humanresource_talent_staffing_reason_code；列存 DictValue：new_headcount/replacement/expansion/substitute） ///
   */
  reasonCode: string;

  /**
   * /// 替补员工（选项 TaktEmployeeHeaders/options；离职补充时填原员工，可空，DictValue=Id） ///
   */
  replaceEmployeeId?: string;

  /**
   * /// 期望入职日 ///
   */
  expectedOnboardDate?: string;

  /**
   * /// 合同类型（字典 humanresource_talent_staffing_contract_type；列存 DictValue：fixed/indefinite/intern_agreement） ///
   */
  contractType?: string;

  /**
   * /// 工作地点（如工厂/分公司） ///
   */
  workLocation?: string;

  /**
   * /// 岗位职责 ///
   */
  jobDesc?: string;

  /**
   * /// 任职要求（学历/经验/技能） ///
   */
  qualification?: string;

  /**
   * /// 预算年度（用于 headcount 控制） ///
   */
  budgetYear?: string;

  /**
   * /// 职位发布（子表，级联保存） ///
   */
  jobPostings?: JobPostingCreate[];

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
 * StaffingRequisitionUpdate
 * @description 对应后端 TaktStaffingRequisitionUpdateDto
 */
export interface StaffingRequisitionUpdate extends StaffingRequisitionCreate {
  /**
   * /// StaffingRequisitionID（标识要更新的实体） ///
   */
  staffingRequisitionId: string;

  /**
   * /// 职位发布（子表，级联保存） ///
   */
  jobPostings?: JobPostingUpdate[];
}
