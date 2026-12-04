// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：resourceLoad.types.ts
// 创建时间：2026-11-25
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
 * APS 资源负载（公司+工厂级；工作中心日负载快照，供查询与导出）
 * 对应前端 TaktApsResourceLoadDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ApsResourceLoad
 * @description 对应后端 TaktApsResourceLoadDto
 */
export interface ApsResourceLoad extends CompanyDtoBase {
  /**
   * ApsResourceLoadID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  apsResourceLoadId: string;

  /**
   * 资源负载编码（租户+公司+工厂内业务唯一）
   */
  resourceLoadCode: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 负载日期
   */
  loadDate: string;

  /**
   * 可用分钟
   */
  availableMinutes: number;

  /**
   * 已排分钟
   */
  plannedMinutes: number;

  /**
   * 负载率百分比（已排/可用×100；可用为 0 时为 0）
   */
  loadPercent: number;

  /**
   * 关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 对齐）
   */
  scheduleCode?: string;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  resourceLoadStatus: number;

}

/**
 * ApsResourceLoad 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 ApsResourceLoadQuery
 * @description 对应后端 TaktApsResourceLoadQueryDto
 */
export interface ApsResourceLoadQuery extends TaktPagedQuery {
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
   * 资源负载编码（租户+公司+工厂内业务唯一）
   */
  resourceLoadCode?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 负载日期（范围查询-开始）
   */
  loadDateStart?: string;

  /**
   * 负载日期（范围查询-结束）
   */
  loadDateEnd?: string;

  /**
   * 可用分钟
   */
  availableMinutes?: number;

  /**
   * 已排分钟
   */
  plannedMinutes?: number;

  /**
   * 负载率百分比（已排/可用×100；可用为 0 时为 0）
   */
  loadPercent?: number;

  /**
   * 关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 对齐）
   */
  scheduleCode?: string;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload?: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  resourceLoadStatus?: number;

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
 * 创建ApsResourceLoad DTO
 * 对应前端 ApsResourceLoadCreate
 * @description 对应后端 TaktApsResourceLoadCreateDto
 */
export interface ApsResourceLoadCreate {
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
   * 资源负载编码（租户+公司+工厂内业务唯一）
   */
  resourceLoadCode: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 负载日期
   */
  loadDate: string;

  /**
   * 可用分钟
   */
  availableMinutes: number;

  /**
   * 已排分钟
   */
  plannedMinutes: number;

  /**
   * 负载率百分比（已排/可用×100；可用为 0 时为 0）
   */
  loadPercent: number;

  /**
   * 关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 对齐）
   */
  scheduleCode?: string;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  resourceLoadStatus: number;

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
 * 更新ApsResourceLoad DTO
 * 继承 TaktApsResourceLoadCreateDto，添加 ApsResourceLoadId 字段
 * 对应前端 ApsResourceLoadUpdate
 * @description 对应后端 TaktApsResourceLoadUpdateDto
 */
export interface ApsResourceLoadUpdate extends ApsResourceLoadCreate {
  /**
   * ApsResourceLoadID（标识要更新的实体）
   */
  apsResourceLoadId: string;

}

/**
 * ApsResourceLoad 状态更新 DTO
 * 对应前端 ApsResourceLoadStatus
 * @description 对应后端 TaktApsResourceLoadStatusDto
 */
export interface ApsResourceLoadStatus {
  /**
   * ApsResourceLoadID
   */
  apsResourceLoadId: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  resourceLoadStatus: number;

}

/**
 * ApsResourceLoad 导入模板行 DTO
 * 对应前端 ApsResourceLoadTemplate
 * @description 对应后端 TaktApsResourceLoadTemplateDto
 */
export interface ApsResourceLoadTemplate {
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
   * 资源负载编码（租户+公司+工厂内业务唯一）
   */
  resourceLoadCode?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 负载日期
   */
  loadDate?: string;

  /**
   * 可用分钟
   */
  availableMinutes?: number;

  /**
   * 已排分钟
   */
  plannedMinutes?: number;

  /**
   * 负载率百分比（已排/可用×100；可用为 0 时为 0）
   */
  loadPercent?: number;

  /**
   * 关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 对齐）
   */
  scheduleCode?: string;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload?: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  resourceLoadStatus?: number;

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
 * ApsResourceLoad 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 ApsResourceLoadImport
 * @description 对应后端 TaktApsResourceLoadImportDto
 */
export interface ApsResourceLoadImport {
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
   * 资源负载编码（租户+公司+工厂内业务唯一）
   */
  resourceLoadCode?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 负载日期
   */
  loadDate?: string;

  /**
   * 可用分钟
   */
  availableMinutes?: number;

  /**
   * 已排分钟
   */
  plannedMinutes?: number;

  /**
   * 负载率百分比（已排/可用×100；可用为 0 时为 0）
   */
  loadPercent?: number;

  /**
   * 关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 对齐）
   */
  scheduleCode?: string;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload?: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  resourceLoadStatus?: number;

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
 * ApsResourceLoad 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ApsResourceLoadExport
 * @description 对应后端 TaktApsResourceLoadExportDto
 */
export interface ApsResourceLoadExport {
  /**
   * ApsResourceLoadID
   */
  apsResourceLoadId: string;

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
   * 资源负载编码（租户+公司+工厂内业务唯一）
   */
  resourceLoadCode: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 负载日期
   */
  loadDate: string;

  /**
   * 可用分钟
   */
  availableMinutes: number;

  /**
   * 已排分钟
   */
  plannedMinutes: number;

  /**
   * 负载率百分比（已排/可用×100；可用为 0 时为 0）
   */
  loadPercent: number;

  /**
   * 关联排程编码（可空；与 TaktApsScheduleHeader.ScheduleCode 对齐）
   */
  scheduleCode?: string;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  resourceLoadStatus: number;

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

