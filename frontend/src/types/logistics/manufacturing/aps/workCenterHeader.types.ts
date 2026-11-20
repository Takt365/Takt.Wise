// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：workCenterHeader.types.ts
// 创建时间：2026-11-10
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
 * 工作中心（WC；PlantCode 对齐 TaktCalendar.RelatedPlant）
 * 对应前端 TaktWorkCenterHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 WorkCenterHeader
 * @description 对应后端 TaktWorkCenterHeaderDto
 */
export interface WorkCenterHeader extends CompanyDtoBase {
  /**
   * WorkCenterID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  workCenterHeaderId: string;

  /**
   * 工作中心编码
   */
  workCenterCode: string;

  /**
   * 工作中心描述
   */
  workCenterDescription: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus: number;

  /**
   * 工作中心明细列表 （子表：TaktWorkCenterLine）
   */
  lines?: WorkCenterLine[];

}


/**
 * WorkCenter 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 WorkCenterHeaderQuery
 * @description 对应后端 TaktWorkCenterHeaderQueryDto
 */
export interface WorkCenterHeaderQuery extends TaktPagedQuery {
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
   * 工作中心编码
   */
  workCenterCode?: string;

  /**
   * 工作中心描述
   */
  workCenterDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus?: number;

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
 * 创建WorkCenter DTO
 * 对应前端 WorkCenterHeaderCreate
 * @description 对应后端 TaktWorkCenterHeaderCreateDto
 */
export interface WorkCenterHeaderCreate {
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
   * 工作中心编码
   */
  workCenterCode: string;

  /**
   * 工作中心描述
   */
  workCenterDescription: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus: number;

  /**
   * 工作中心明细列表（子表，级联保存）
   */
  lines?: WorkCenterLineCreate[];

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
 * 更新WorkCenter DTO
 * 继承 TaktWorkCenterHeaderCreateDto，添加 WorkCenterHeaderId 字段
 * 对应前端 WorkCenterHeaderUpdate
 * @description 对应后端 TaktWorkCenterHeaderUpdateDto
 */
export interface WorkCenterHeaderUpdate extends WorkCenterHeaderCreate {
  /**
   * WorkCenterID（标识要更新的实体）
   */
  workCenterHeaderId: string;

  /**
   * 工作中心明细列表（子表，级联保存）
   */
  lines?: any;

}


/**
 * WorkCenter 状态更新 DTO
 * 对应前端 WorkCenterHeaderStatus
 * @description 对应后端 TaktWorkCenterHeaderStatusDto
 */
export interface WorkCenterHeaderStatus {
  /**
   * WorkCenterID
   */
  workCenterHeaderId: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus: number;

}


/**
 * WorkCenter 导入模板行 DTO
 * 对应前端 WorkCenterHeaderTemplate
 * @description 对应后端 TaktWorkCenterHeaderTemplateDto
 */
export interface WorkCenterHeaderTemplate {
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
   * 工作中心编码
   */
  workCenterCode?: string;

  /**
   * 工作中心描述
   */
  workCenterDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus?: number;

  /**
   * 工作中心明细列表（子表，级联保存）
   */
  lines?: WorkCenterLineCreate[];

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
 * WorkCenter 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 WorkCenterHeaderImport
 * @description 对应后端 TaktWorkCenterHeaderImportDto
 */
export interface WorkCenterHeaderImport {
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
   * 工作中心编码
   */
  workCenterCode?: string;

  /**
   * 工作中心描述
   */
  workCenterDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus?: number;

  /**
   * 工作中心明细列表（子表，级联保存）
   */
  lines?: WorkCenterLineCreate[];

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
 * WorkCenter 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 WorkCenterHeaderExport
 * @description 对应后端 TaktWorkCenterHeaderExportDto
 */
export interface WorkCenterHeaderExport {
  /**
   * WorkCenterID
   */
  workCenterHeaderId: string;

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
   * 工作中心编码
   */
  workCenterCode: string;

  /**
   * 工作中心描述
   */
  workCenterDescription: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus: number;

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

