// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/human-resource/attendance
// 文件名称：tripHeader.types.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/attendance 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { TripLineUpdate } from '@/types/human-resource/attendance/tripLine.types';

/**
 * 出差申请主表（一次申请可包含多名出差人员）
 * 对应前端 TaktTripHeaderDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 TripHeader
 * @description 对应后端 TaktTripHeaderDto
 */
export interface TripHeader extends ApprovalDtoBase {
  /**
   * TripHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  tripHeaderId: string;

  /**
   * 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
   */
  tripCode: string;

  /**
   * 部门（选项 TaktDepts/tree-options；DictValue=Id）
   */
  deptId: string;

  /**
   * 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
   */
  deptName?: string;

  /**
   * 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
   */
  tripType: number;

  /**
   * 出差目的地
   */
  destination: string;

  /**
   * 开始日期
   */
  startDate: string;

  /**
   * 结束日期
   */
  endDate: string;

  /**
   * 计划出差天数
   */
  plannedDays: number;

  /**
   * 出差总人数
   */
  totalEmployees: number;

  /**
   * 出差事由
   */
  reason: string;

  /**
   * 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  handlingBy: string;

  /**
   * 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  handlingByName?: string;

  /**
   * 经办时间
   */
  handlingAt?: string;

  /**
   * 经办备注
   */
  handlingComment?: string;

  /**
   * 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
   */
  tripStatus: number;

  /**
   * 出差人员明细列表 （子表：TaktTripLine）
   */
  lines?: TripLine[];

}

/**
 * TripHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 TripHeaderQuery
 * @description 对应后端 TaktTripHeaderQueryDto
 */
export interface TripHeaderQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode?: string;

  /**
   * 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
   */
  tripCode?: string;

  /**
   * 部门（选项 TaktDepts/tree-options；DictValue=Id）
   */
  deptId?: string;

  /**
   * 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
   */
  deptName?: string;

  /**
   * 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
   */
  tripType?: number;

  /**
   * 出差目的地
   */
  destination?: string;

  /**
   * 开始日期（范围查询-开始）
   */
  startDateStart?: string;

  /**
   * 开始日期（范围查询-结束）
   */
  startDateEnd?: string;

  /**
   * 结束日期（范围查询-开始）
   */
  endDateStart?: string;

  /**
   * 结束日期（范围查询-结束）
   */
  endDateEnd?: string;

  /**
   * 计划出差天数
   */
  plannedDays?: number;

  /**
   * 出差总人数
   */
  totalEmployees?: number;

  /**
   * 出差事由
   */
  reason?: string;

  /**
   * 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  handlingBy?: string;

  /**
   * 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  handlingByName?: string;

  /**
   * 经办时间（范围查询-开始）
   */
  handlingAtStart?: string;

  /**
   * 经办时间（范围查询-结束）
   */
  handlingAtEnd?: string;

  /**
   * 经办备注
   */
  handlingComment?: string;

  /**
   * 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
   */
  tripStatus?: number;

  /**
   * 审批状态（字典 sys_approval_status；与 TaktApprovalEntityBase.ApprovalStatus 一致）
   */
  approvalStatus?: number;

  /**
   * 发起人ID
   */
  initiatorId?: string;

  /**
   * 发起时间（范围查询-开始）
   */
  initiatedAtStart?: string;

  /**
   * 发起时间（范围查询-结束）
   */
  initiatedAtEnd?: string;

  /**
   * 最终审批人ID
   */
  approvedBy?: string;

  /**
   * 最终审批时间（范围查询-开始）
   */
  approvedAtStart?: string;

  /**
   * 最终审批时间（范围查询-结束）
   */
  approvedAtEnd?: string;

  /**
   * 流程实例 ID
   */
  flowInstanceId?: string;

  /**
   * 创建时间（范围查询-开始）
   */
  createdAtStart?: string;

  /**
   * 创建时间（范围查询-结束）
   */
  createdAtEnd?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注（模糊查询）
   */
  remark?: string;

}

/**
 * 创建TripHeader DTO
 * 对应前端 TripHeaderCreate
 * @description 对应后端 TaktTripHeaderCreateDto
 */
export interface TripHeaderCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode: string;

  /**
   * 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
   */
  tripCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 部门（选项 TaktDepts/tree-options；DictValue=Id）
   */
  deptId: string;

  /**
   * 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
   */
  deptName?: string;

  /**
   * 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
   */
  tripType: number;

  /**
   * 出差目的地
   */
  destination: string;

  /**
   * 开始日期
   */
  startDate: string;

  /**
   * 结束日期
   */
  endDate: string;

  /**
   * 计划出差天数
   */
  plannedDays: number;

  /**
   * 出差总人数
   */
  totalEmployees: number;

  /**
   * 出差事由
   */
  reason: string;

  /**
   * 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  handlingBy: string;

  /**
   * 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  handlingByName?: string;

  /**
   * 经办时间
   */
  handlingAt?: string;

  /**
   * 经办备注
   */
  handlingComment?: string;

  /**
   * 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
   */
  tripStatus: number;

  /**
   * 出差人员明细列表（子表，级联保存）
   */
  lines?: TripLineCreate[];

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
 * 更新TripHeader DTO
 * 继承 TaktTripHeaderCreateDto，添加 TripHeaderId 字段
 * 对应前端 TripHeaderUpdate
 * @description 对应后端 TaktTripHeaderUpdateDto
 */
export interface TripHeaderUpdate extends TripHeaderCreate {
  /**
   * TripHeaderID（标识要更新的实体）
   */
  tripHeaderId: string;

  /**
   * 出差人员明细列表（子表，级联保存）
   */
  lines?: TripLineUpdate[];

}

/**
 * TripHeader 状态更新 DTO
 * 对应前端 TripHeaderStatus
 * @description 对应后端 TaktTripHeaderStatusDto
 */
export interface TripHeaderStatus {
  /**
   * TripHeaderID
   */
  tripHeaderId: string;

  /**
   * 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
   */
  tripStatus: number;

}

/**
 * TripHeader 导入模板行 DTO
 * 对应前端 TripHeaderTemplate
 * @description 对应后端 TaktTripHeaderTemplateDto
 */
export interface TripHeaderTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
   */
  tripCode?: string;

  /**
   * 部门（选项 TaktDepts/tree-options；DictValue=Id）
   */
  deptId?: string;

  /**
   * 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
   */
  deptName?: string;

  /**
   * 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
   */
  tripType?: number;

  /**
   * 出差目的地
   */
  destination?: string;

  /**
   * 开始日期
   */
  startDate?: string;

  /**
   * 结束日期
   */
  endDate?: string;

  /**
   * 计划出差天数
   */
  plannedDays?: number;

  /**
   * 出差总人数
   */
  totalEmployees?: number;

  /**
   * 出差事由
   */
  reason?: string;

  /**
   * 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  handlingBy?: string;

  /**
   * 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  handlingByName?: string;

  /**
   * 经办时间
   */
  handlingAt?: string;

  /**
   * 经办备注
   */
  handlingComment?: string;

  /**
   * 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
   */
  tripStatus?: number;

  /**
   * 出差人员明细列表（子表，级联保存）
   */
  lines?: TripLineCreate[];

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
 * TripHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 TripHeaderImport
 * @description 对应后端 TaktTripHeaderImportDto
 */
export interface TripHeaderImport {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
   */
  tripCode?: string;

  /**
   * 部门（选项 TaktDepts/tree-options；DictValue=Id）
   */
  deptId?: string;

  /**
   * 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
   */
  deptName?: string;

  /**
   * 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
   */
  tripType?: number;

  /**
   * 出差目的地
   */
  destination?: string;

  /**
   * 开始日期
   */
  startDate?: string;

  /**
   * 结束日期
   */
  endDate?: string;

  /**
   * 计划出差天数
   */
  plannedDays?: number;

  /**
   * 出差总人数
   */
  totalEmployees?: number;

  /**
   * 出差事由
   */
  reason?: string;

  /**
   * 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  handlingBy?: string;

  /**
   * 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  handlingByName?: string;

  /**
   * 经办时间
   */
  handlingAt?: string;

  /**
   * 经办备注
   */
  handlingComment?: string;

  /**
   * 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
   */
  tripStatus?: number;

  /**
   * 出差人员明细列表（子表，级联保存）
   */
  lines?: TripLineCreate[];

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
 * TripHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 TripHeaderExport
 * @description 对应后端 TaktTripHeaderExportDto
 */
export interface TripHeaderExport {
  /**
   * TripHeaderID
   */
  tripHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 出差单号（前端表单选择编码规则后自动通过 TaktNumbering 出差单号规则生成并展示，非手输；单据类型菜单：出差管理）
   */
  tripCode: string;

  /**
   * 部门（选项 TaktDepts/tree-options；DictValue=Id）
   */
  deptId: string;

  /**
   * 部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
   */
  deptName?: string;

  /**
   * 出差类型（字典 humanresource_attendance_trip_type；0=国内出差 1=境外出差 2=其他）
   */
  tripType: number;

  /**
   * 出差目的地
   */
  destination: string;

  /**
   * 开始日期
   */
  startDate: string;

  /**
   * 结束日期
   */
  endDate: string;

  /**
   * 计划出差天数
   */
  plannedDays: number;

  /**
   * 出差总人数
   */
  totalEmployees: number;

  /**
   * 出差事由
   */
  reason: string;

  /**
   * 经办人（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  handlingBy: string;

  /**
   * 经办人名称（冗余：按 HandlingBy 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  handlingByName?: string;

  /**
   * 经办时间
   */
  handlingAt?: string;

  /**
   * 经办备注
   */
  handlingComment?: string;

  /**
   * 出差状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
   */
  tripStatus: number;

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

