// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mps
// 文件名称：standardOperationRate.types.ts
// 创建时间：2026-07-13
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
 * 标准生产稼动率实体 OperationRate 为标准对标目标值；对比参考：达成率(%) = 实际稼动率 ÷ 标准稼动率 × 100%。
 * 对应前端 TaktStandardOperationRateDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 StandardOperationRate
 * @description 对应后端 TaktStandardOperationRateDto
 */
export interface StandardOperationRate extends CompanyDtoBase {

  /**
   * 财务年度编码（如 FY2000、FY2027；日本/香港 FY2027=2026/4/1～2027/3/31）
   */
  financialYear?: string;

  /**
   * 稼动率类型（1=人员，2=SMT设备，3=测试设备，4=包装设备，5=其他）
   */
  operationType?: number;

  /**
   * 稼动率（比例，如 0.85 表示 85%）
   */
  operationRate?: number;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截止日
   */
  validTo?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用，1=启用）
   */
  rateStatus?: number;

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
 * StandardOperationRate 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 StandardOperationRateExport
 * @description 对应后端 TaktStandardOperationRateExportDto
 */
export interface StandardOperationRateExport {
  /**
   * StandardOperationRateID
   */
  standardOperationRateId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（关联 TaktPlant.PlantCode，选项 TaktPlants/options）
   */
  plantCode: string;

  /**
   * 财务年度编码（如 FY2000、FY2027；日本/香港 FY2027=2026/4/1～2027/3/31）
   */
  financialYear: string;

  /**
   * 稼动率类型（1=人员，2=SMT设备，3=测试设备，4=包装设备，5=其他）
   */
  operationType: number;

  /**
   * 稼动率（比例，如 0.85 表示 85%）
   */
  operationRate: number;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日
   */
  validTo?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用，1=启用）
   */
  rateStatus: number;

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
 * StandardOperationRateQuery
 * @description 对应后端 TaktStandardOperationRateQueryDto
 */
export interface StandardOperationRateQuery extends TaktPagedQuery {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=Id） ///
   */
  plantCode?: string;

  /**
   * /// 财务年度编码（如 FY2000、FY2027；日本/香港 FY2027=2026/4/1～2027/3/31） ///
   */
  financialYear?: string;

  /**
   * /// 稼动率类型（1=人员，2=SMT设备，3=测试设备，4=包装设备，5=其他） ///
   */
  operationType?: number;

  /**
   * /// 稼动率（比例，如 0.85 表示 85%） ///
   */
  operationRate?: number;

  /**
   * /// 有效起始日（范围查询-开始） ///
   */
  validFromStart?: string;

  /**
   * /// 有效起始日（范围查询-结束） ///
   */
  validFromEnd?: string;

  /**
   * /// 有效截止日（范围查询-开始） ///
   */
  validToStart?: string;

  /**
   * /// 有效截止日（范围查询-结束） ///
   */
  validToEnd?: string;

  /**
   * /// 状态（字典 sys_normal_disable；0=禁用，1=启用） ///
   */
  rateStatus?: number;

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
 * StandardOperationRateCreate
 * @description 对应后端 TaktStandardOperationRateCreateDto
 */
export interface StandardOperationRateCreate {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=Id） ///
   */
  plantCode: string;

  /**
   * /// 财务年度编码（如 FY2000、FY2027；日本/香港 FY2027=2026/4/1～2027/3/31） ///
   */
  financialYear: string;

  /**
   * /// 稼动率类型（1=人员，2=SMT设备，3=测试设备，4=包装设备，5=其他） ///
   */
  operationType: number;

  /**
   * /// 稼动率（比例，如 0.85 表示 85%） ///
   */
  operationRate: number;

  /**
   * /// 有效起始日 ///
   */
  validFrom: string;

  /**
   * /// 有效截止日 ///
   */
  validTo?: string;

  /**
   * /// 状态（字典 sys_normal_disable；0=禁用，1=启用） ///
   */
  rateStatus: number;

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
 * StandardOperationRateUpdate
 * @description 对应后端 TaktStandardOperationRateUpdateDto
 */
export interface StandardOperationRateUpdate extends StandardOperationRateCreate {
  /**
   * /// StandardOperationRateID（标识要更新的实体） ///
   */
  standardOperationRateId: string;
}
