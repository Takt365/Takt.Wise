// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/workflow
// 文件名称：flowTask.types.ts
// 创建时间：2026-06-09
// 创建人：Takt365(Auto Generated)
// 功能描述：workflow 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 流程用户任务实体
 * 对应前端 TaktFlowTaskDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 FlowTask
 * @description 对应后端 TaktFlowTaskDto
 */
export interface FlowTask extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 流程实例 ID
   */
  instanceId?: string;

  /**
   * 任务定义键（设计器节点 nodeId）
   */
  taskDefinitionKey?: string;

  /**
   * 任务名称
   */
  taskName?: string;

  /**
   * 办理人 ID
   */
  assigneeUserId?: string;

  /**
   * 办理人姓名
   */
  assigneeUserName?: string;

  /**
   * 任务所有者 ID（转办前原办理人）
   */
  ownerUserId?: string;

  /**
   * 任务状态
   */
  taskStatus?: number;

  /**
   * 会签类型
   */
  signType?: number;

  /**
   * 优先级
   */
  priority?: number;

  /**
   * 是否加签任务
   */
  isAddSign?: number;

  /**
   * 加签记录 ID（TaktFlowAddSign）
   */
  addSignId?: string;

  /**
   * 多实例序号
   */
  sortOrder?: number;

  /**
   * 扩展字段JSON
   */
  ExtField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * FlowTask 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 FlowTaskExport
 * @description 对应后端 TaktFlowTaskExportDto
 */
export interface FlowTaskExport {
  /**
   * FlowTaskID
   */
  flowTaskId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 流程实例 ID
   */
  instanceId: string;

  /**
   * 任务定义键（设计器节点 nodeId）
   */
  taskDefinitionKey: string;

  /**
   * 任务名称
   */
  taskName?: string;

  /**
   * 办理人 ID
   */
  assigneeUserId: string;

  /**
   * 办理人姓名
   */
  assigneeUserName?: string;

  /**
   * 任务所有者 ID（转办前原办理人）
   */
  ownerUserId?: string;

  /**
   * 任务状态
   */
  taskStatus: number;

  /**
   * 会签类型
   */
  signType: number;

  /**
   * 优先级
   */
  priority: number;

  /**
   * 到期时间
   */
  dueDate?: string;

  /**
   * 认领时间
   */
  claimTime?: string;

  /**
   * 办结时间
   */
  completedAt?: string;

  /**
   * 是否加签任务
   */
  isAddSign: number;

  /**
   * 加签记录 ID（TaktFlowAddSign）
   */
  addSignId?: string;

  /**
   * 多实例序号
   */
  sortOrder: number;

  /**
   * 审批意见
   */
  comment?: string;

  /**
   * 扩展字段JSON
   */
  ExtField?: string;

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
 * FlowTaskQuery
 * @description 对应后端 TaktFlowTaskQueryDto
 */
export interface FlowTaskQuery extends TaktPagedQuery {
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
   * /// 流程实例 ID（选项 TaktFlowInstances/options；DictValue=Id） ///
   */
  instanceId?: string;

  /**
   * /// 任务定义键（设计器 nodeId；与实例 CurrentActivityId 一致） ///
   */
  taskDefinitionKey?: string;

  /**
   * /// 任务名称（冗余字段，便于查询） ///
   */
  taskName?: string;

  /**
   * /// 办理人 ID（选项 TaktUsers/options；DictValue=Id） ///
   */
  assigneeUserId?: string;

  /**
   * /// 办理人姓名（冗余：按 AssigneeUserId 取 TaktUser.UserName 联动） ///
   */
  assigneeUserName?: string;

  /**
   * /// 任务所有者 ID（选项 TaktUsers/options；DictValue=Id；转办前原办理人） ///
   */
  ownerUserId?: string;

  /**
   * /// 任务所有者姓名（冗余：按 OwnerUserId 取 TaktUser.UserName 联动） ///
   */
  ownerUserName?: string;

  /**
   * /// 会签类型（字典 sys_flow_sign_type；1=或签 2=会签） ///
   */
  signType?: number;

  /**
   * /// 优先级 ///
   */
  priority?: number;

  /**
   * /// 到期时间（范围查询-开始） ///
   */
  dueDateStart?: string;

  /**
   * /// 到期时间（范围查询-结束） ///
   */
  dueDateEnd?: string;

  /**
   * /// 认领时间（范围查询-开始） ///
   */
  claimTimeStart?: string;

  /**
   * /// 认领时间（范围查询-结束） ///
   */
  claimTimeEnd?: string;

  /**
   * /// 办结时间（范围查询-开始） ///
   */
  completedAtStart?: string;

  /**
   * /// 办结时间（范围查询-结束） ///
   */
  completedAtEnd?: string;

  /**
   * /// 是否加签任务（字典 sys_yes_no；0=否 1=是） ///
   */
  isAddSign?: number;

  /**
   * /// 加签记录 ID（选项 TaktFlowAddSigns/options；DictValue=Id） ///
   */
  addSignId?: string;

  /**
   * /// 审批意见 ///
   */
  comment?: string;

  /**
   * /// 多实例序号 ///
   */
  sortOrder?: number;

  /**
   * /// 任务状态（字典 sys_flow_task_status；0=待办 1=已完成 2=已取消） ///
   */
  taskStatus?: number;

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
 * FlowTaskCreate
 * @description 对应后端 TaktFlowTaskCreateDto
 */
export interface FlowTaskCreate {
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
   * /// 流程实例 ID（选项 TaktFlowInstances/options；DictValue=Id） ///
   */
  instanceId: string;

  /**
   * /// 任务定义键（设计器 nodeId；与实例 CurrentActivityId 一致） ///
   */
  taskDefinitionKey: string;

  /**
   * /// 任务名称（冗余字段，便于查询） ///
   */
  taskName?: string;

  /**
   * /// 办理人 ID（选项 TaktUsers/options；DictValue=Id） ///
   */
  assigneeUserId: string;

  /**
   * /// 办理人姓名（冗余：按 AssigneeUserId 取 TaktUser.UserName 联动） ///
   */
  assigneeUserName?: string;

  /**
   * /// 任务所有者 ID（选项 TaktUsers/options；DictValue=Id；转办前原办理人） ///
   */
  ownerUserId?: string;

  /**
   * /// 任务所有者姓名（冗余：按 OwnerUserId 取 TaktUser.UserName 联动） ///
   */
  ownerUserName?: string;

  /**
   * /// 会签类型（字典 sys_flow_sign_type；1=或签 2=会签） ///
   */
  signType: number;

  /**
   * /// 优先级 ///
   */
  priority: number;

  /**
   * /// 到期时间 ///
   */
  dueDate?: string;

  /**
   * /// 认领时间 ///
   */
  claimTime?: string;

  /**
   * /// 办结时间 ///
   */
  completedAt?: string;

  /**
   * /// 是否加签任务（字典 sys_yes_no；0=否 1=是） ///
   */
  isAddSign: number;

  /**
   * /// 加签记录 ID（选项 TaktFlowAddSigns/options；DictValue=Id） ///
   */
  addSignId?: string;

  /**
   * /// 审批意见 ///
   */
  comment?: string;

  /**
   * /// 任务状态（字典 sys_flow_task_status；0=待办 1=已完成 2=已取消） ///
   */
  taskStatus: number;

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
 * FlowTaskUpdate
 * @description 对应后端 TaktFlowTaskUpdateDto
 */
export interface FlowTaskUpdate extends FlowTaskCreate {
  /**
   * /// FlowTaskID（标识要更新的实体） ///
   */
  flowTaskId: string;
}
