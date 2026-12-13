// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：workCenterLine.types.ts
// 创建时间：2026-11-26
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/aps 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 工作中心资源（设备/人员/模具装备等）
 * 对应前端 TaktWorkCenterLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 WorkCenterLine
 * @description 对应后端 TaktWorkCenterLineDto
 */
export interface WorkCenterLine extends CompanyDtoBase {
  /**
   * WorkCenterLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  workCenterLineId: string;

  /**
   * 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
   */
  workCenterHeaderId: string;

  /**
   * 工作中心 名称（填充字段）
   */
  workCenterHeaderName?: string;

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  resourceCode: string;

  /**
   * 资源名称
   */
  resourceName: string;

  /**
   * 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
   */
  resourceType: number;

  /**
   * 并行能力（可同时加工任务数）
   */
  parallelCapacity: number;

  /**
   * 效率系数（1.0=标准）
   */
  efficiencyRate: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  resourceStatus: number;

}

/**
 * WorkCenterLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 WorkCenterLineQuery
 * @description 对应后端 TaktWorkCenterLineQueryDto
 */
export interface WorkCenterLineQuery extends TaktPagedQuery {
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
   * 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
   */
  workCenterHeaderId?: string;

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  resourceCode?: string;

  /**
   * 资源名称
   */
  resourceName?: string;

  /**
   * 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
   */
  resourceType?: number;

  /**
   * 并行能力（可同时加工任务数）
   */
  parallelCapacity?: number;

  /**
   * 效率系数（1.0=标准）
   */
  efficiencyRate?: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  resourceStatus?: number;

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
 * 创建WorkCenterLine DTO
 * 对应前端 WorkCenterLineCreate
 * @description 对应后端 TaktWorkCenterLineCreateDto
 */
export interface WorkCenterLineCreate {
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
   * 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
   */
  workCenterHeaderId: string;

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  resourceCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 资源名称
   */
  resourceName: string;

  /**
   * 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
   */
  resourceType: number;

  /**
   * 并行能力（可同时加工任务数）
   */
  parallelCapacity: number;

  /**
   * 效率系数（1.0=标准）
   */
  efficiencyRate: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  resourceStatus: number;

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
 * 更新WorkCenterLine DTO
 * 继承 TaktWorkCenterLineCreateDto，添加 WorkCenterLineId 字段
 * 对应前端 WorkCenterLineUpdate
 * @description 对应后端 TaktWorkCenterLineUpdateDto
 */
export interface WorkCenterLineUpdate extends WorkCenterLineCreate {
  /**
   * WorkCenterLineID（标识要更新的实体）
   */
  workCenterLineId: string;

}

/**
 * WorkCenterLine 状态更新 DTO
 * 对应前端 WorkCenterLineStatus
 * @description 对应后端 TaktWorkCenterLineStatusDto
 */
export interface WorkCenterLineStatus {
  /**
   * WorkCenterLineID
   */
  workCenterLineId: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  resourceStatus: number;

}

/**
 * WorkCenterLine 导入模板行 DTO
 * 对应前端 WorkCenterLineTemplate
 * @description 对应后端 TaktWorkCenterLineTemplateDto
 */
export interface WorkCenterLineTemplate {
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
   * 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
   */
  workCenterHeaderId?: string;

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  resourceCode?: string;

  /**
   * 资源名称
   */
  resourceName?: string;

  /**
   * 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
   */
  resourceType?: number;

  /**
   * 并行能力（可同时加工任务数）
   */
  parallelCapacity?: number;

  /**
   * 效率系数（1.0=标准）
   */
  efficiencyRate?: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  resourceStatus?: number;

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
 * WorkCenterLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 WorkCenterLineImport
 * @description 对应后端 TaktWorkCenterLineImportDto
 */
export interface WorkCenterLineImport {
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
   * 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
   */
  workCenterHeaderId?: string;

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  resourceCode?: string;

  /**
   * 资源名称
   */
  resourceName?: string;

  /**
   * 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
   */
  resourceType?: number;

  /**
   * 并行能力（可同时加工任务数）
   */
  parallelCapacity?: number;

  /**
   * 效率系数（1.0=标准）
   */
  efficiencyRate?: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  resourceStatus?: number;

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
 * WorkCenterLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 WorkCenterLineExport
 * @description 对应后端 TaktWorkCenterLineExportDto
 */
export interface WorkCenterLineExport {
  /**
   * WorkCenterLineID
   */
  workCenterLineId: string;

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
   * 工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）
   */
  workCenterHeaderId: string;

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  resourceCode: string;

  /**
   * 资源名称
   */
  resourceName: string;

  /**
   * 资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）
   */
  resourceType: number;

  /**
   * 并行能力（可同时加工任务数）
   */
  parallelCapacity: number;

  /**
   * 效率系数（1.0=标准）
   */
  efficiencyRate: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  resourceStatus: number;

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

