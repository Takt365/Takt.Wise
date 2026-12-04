// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mps
// 文件名称：roughCutCapacity.types.ts
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mps 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * MPS 粗能力计划（公司+工厂级；RCCP 结果行）
 * 对应前端 TaktMpsRoughCutCapacityDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MpsRoughCutCapacity
 * @description 对应后端 TaktMpsRoughCutCapacityDto
 */
export interface MpsRoughCutCapacity extends CompanyDtoBase {
  /**
   * MpsRoughCutCapacityID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  mpsRoughCutCapacityId: string;

  /**
   * 粗能力编码（租户+公司+工厂内业务唯一）
   */
  roughCutCapacityCode: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 时间桶开始
   */
  bucketStart: string;

  /**
   * 时间桶结束
   */
  bucketEnd: string;

  /**
   * 需求分钟
   */
  requiredMinutes: number;

  /**
   * 可用分钟
   */
  availableMinutes: number;

  /**
   * 负载率百分比（需求/可用×100）
   */
  loadPercent: number;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  roughCutCapacityStatus: number;

}

/**
 * MpsRoughCutCapacity 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MpsRoughCutCapacityQuery
 * @description 对应后端 TaktMpsRoughCutCapacityQueryDto
 */
export interface MpsRoughCutCapacityQuery extends TaktPagedQuery {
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
   * 粗能力编码（租户+公司+工厂内业务唯一）
   */
  roughCutCapacityCode?: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 时间桶开始（范围查询-开始）
   */
  bucketStartStart?: string;

  /**
   * 时间桶开始（范围查询-结束）
   */
  bucketStartEnd?: string;

  /**
   * 时间桶结束（范围查询-开始）
   */
  bucketEndStart?: string;

  /**
   * 时间桶结束（范围查询-结束）
   */
  bucketEndEnd?: string;

  /**
   * 需求分钟
   */
  requiredMinutes?: number;

  /**
   * 可用分钟
   */
  availableMinutes?: number;

  /**
   * 负载率百分比（需求/可用×100）
   */
  loadPercent?: number;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload?: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  roughCutCapacityStatus?: number;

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
 * 创建MpsRoughCutCapacity DTO
 * 对应前端 MpsRoughCutCapacityCreate
 * @description 对应后端 TaktMpsRoughCutCapacityCreateDto
 */
export interface MpsRoughCutCapacityCreate {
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
   * 粗能力编码（租户+公司+工厂内业务唯一）
   */
  roughCutCapacityCode: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 时间桶开始
   */
  bucketStart: string;

  /**
   * 时间桶结束
   */
  bucketEnd: string;

  /**
   * 需求分钟
   */
  requiredMinutes: number;

  /**
   * 可用分钟
   */
  availableMinutes: number;

  /**
   * 负载率百分比（需求/可用×100）
   */
  loadPercent: number;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  roughCutCapacityStatus: number;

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
 * 更新MpsRoughCutCapacity DTO
 * 继承 TaktMpsRoughCutCapacityCreateDto，添加 MpsRoughCutCapacityId 字段
 * 对应前端 MpsRoughCutCapacityUpdate
 * @description 对应后端 TaktMpsRoughCutCapacityUpdateDto
 */
export interface MpsRoughCutCapacityUpdate extends MpsRoughCutCapacityCreate {
  /**
   * MpsRoughCutCapacityID（标识要更新的实体）
   */
  mpsRoughCutCapacityId: string;

}

/**
 * MpsRoughCutCapacity 状态更新 DTO
 * 对应前端 MpsRoughCutCapacityStatus
 * @description 对应后端 TaktMpsRoughCutCapacityStatusDto
 */
export interface MpsRoughCutCapacityStatus {
  /**
   * MpsRoughCutCapacityID
   */
  mpsRoughCutCapacityId: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  roughCutCapacityStatus: number;

}

/**
 * MpsRoughCutCapacity 导入模板行 DTO
 * 对应前端 MpsRoughCutCapacityTemplate
 * @description 对应后端 TaktMpsRoughCutCapacityTemplateDto
 */
export interface MpsRoughCutCapacityTemplate {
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
   * 粗能力编码（租户+公司+工厂内业务唯一）
   */
  roughCutCapacityCode?: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 时间桶开始
   */
  bucketStart?: string;

  /**
   * 时间桶结束
   */
  bucketEnd?: string;

  /**
   * 需求分钟
   */
  requiredMinutes?: number;

  /**
   * 可用分钟
   */
  availableMinutes?: number;

  /**
   * 负载率百分比（需求/可用×100）
   */
  loadPercent?: number;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload?: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  roughCutCapacityStatus?: number;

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
 * MpsRoughCutCapacity 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MpsRoughCutCapacityImport
 * @description 对应后端 TaktMpsRoughCutCapacityImportDto
 */
export interface MpsRoughCutCapacityImport {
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
   * 粗能力编码（租户+公司+工厂内业务唯一）
   */
  roughCutCapacityCode?: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 时间桶开始
   */
  bucketStart?: string;

  /**
   * 时间桶结束
   */
  bucketEnd?: string;

  /**
   * 需求分钟
   */
  requiredMinutes?: number;

  /**
   * 可用分钟
   */
  availableMinutes?: number;

  /**
   * 负载率百分比（需求/可用×100）
   */
  loadPercent?: number;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload?: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  roughCutCapacityStatus?: number;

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
 * MpsRoughCutCapacity 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MpsRoughCutCapacityExport
 * @description 对应后端 TaktMpsRoughCutCapacityExportDto
 */
export interface MpsRoughCutCapacityExport {
  /**
   * MpsRoughCutCapacityID
   */
  mpsRoughCutCapacityId: string;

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
   * 粗能力编码（租户+公司+工厂内业务唯一）
   */
  roughCutCapacityCode: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 时间桶开始
   */
  bucketStart: string;

  /**
   * 时间桶结束
   */
  bucketEnd: string;

  /**
   * 需求分钟
   */
  requiredMinutes: number;

  /**
   * 可用分钟
   */
  availableMinutes: number;

  /**
   * 负载率百分比（需求/可用×100）
   */
  loadPercent: number;

  /**
   * 是否过载（字典 sys_yes_no；0=否 1=是）
   */
  isOverload: number;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  roughCutCapacityStatus: number;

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

