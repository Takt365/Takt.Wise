// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mps
// 文件名称：release.types.ts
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
 * MPS 下达（公司+工厂级；下达动作履历）
 * 对应前端 TaktMpsReleaseDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MpsRelease
 * @description 对应后端 TaktMpsReleaseDto
 */
export interface MpsRelease extends CompanyDtoBase {
  /**
   * MpsReleaseID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  mpsReleaseId: string;

  /**
   * 下达编码（租户+公司+工厂内业务唯一）
   */
  releaseCode: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode: string;

  /**
   * 下达目标类型（0=MRP 1=计划订单）
   */
  targetType: number;

  /**
   * 下达时间
   */
  releasedAt: string;

  /**
   * 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  releasedByEmployeeName?: string;

  /**
   * 下达行数
   */
  lineCount: number;

  /**
   * 结果状态（0=失败 1=成功）
   */
  resultStatus: number;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  releaseStatus: number;

}

/**
 * MpsRelease 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MpsReleaseQuery
 * @description 对应后端 TaktMpsReleaseQueryDto
 */
export interface MpsReleaseQuery extends TaktPagedQuery {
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
   * 下达编码（租户+公司+工厂内业务唯一）
   */
  releaseCode?: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode?: string;

  /**
   * 下达目标类型（0=MRP 1=计划订单）
   */
  targetType?: number;

  /**
   * 下达时间（范围查询-开始）
   */
  releasedAtStart?: string;

  /**
   * 下达时间（范围查询-结束）
   */
  releasedAtEnd?: string;

  /**
   * 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  releasedByEmployeeName?: string;

  /**
   * 下达行数
   */
  lineCount?: number;

  /**
   * 结果状态（0=失败 1=成功）
   */
  resultStatus?: number;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  releaseStatus?: number;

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
 * 创建MpsRelease DTO
 * 对应前端 MpsReleaseCreate
 * @description 对应后端 TaktMpsReleaseCreateDto
 */
export interface MpsReleaseCreate {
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
   * 下达编码（租户+公司+工厂内业务唯一）
   */
  releaseCode: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode: string;

  /**
   * 下达目标类型（0=MRP 1=计划订单）
   */
  targetType: number;

  /**
   * 下达时间
   */
  releasedAt: string;

  /**
   * 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  releasedByEmployeeName?: string;

  /**
   * 下达行数
   */
  lineCount: number;

  /**
   * 结果状态（0=失败 1=成功）
   */
  resultStatus: number;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  releaseStatus: number;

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
 * 更新MpsRelease DTO
 * 继承 TaktMpsReleaseCreateDto，添加 MpsReleaseId 字段
 * 对应前端 MpsReleaseUpdate
 * @description 对应后端 TaktMpsReleaseUpdateDto
 */
export interface MpsReleaseUpdate extends MpsReleaseCreate {
  /**
   * MpsReleaseID（标识要更新的实体）
   */
  mpsReleaseId: string;

}

/**
 * MpsRelease 状态更新 DTO
 * 对应前端 MpsReleaseStatus
 * @description 对应后端 TaktMpsReleaseStatusDto
 */
export interface MpsReleaseStatus {
  /**
   * MpsReleaseID
   */
  mpsReleaseId: string;

  /**
   * 结果状态（0=失败 1=成功）
   */
  resultStatus: number;

}

/**
 * MpsRelease 导入模板行 DTO
 * 对应前端 MpsReleaseTemplate
 * @description 对应后端 TaktMpsReleaseTemplateDto
 */
export interface MpsReleaseTemplate {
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
   * 下达编码（租户+公司+工厂内业务唯一）
   */
  releaseCode?: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode?: string;

  /**
   * 下达目标类型（0=MRP 1=计划订单）
   */
  targetType?: number;

  /**
   * 下达时间
   */
  releasedAt?: string;

  /**
   * 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  releasedByEmployeeName?: string;

  /**
   * 下达行数
   */
  lineCount?: number;

  /**
   * 结果状态（0=失败 1=成功）
   */
  resultStatus?: number;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  releaseStatus?: number;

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
 * MpsRelease 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MpsReleaseImport
 * @description 对应后端 TaktMpsReleaseImportDto
 */
export interface MpsReleaseImport {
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
   * 下达编码（租户+公司+工厂内业务唯一）
   */
  releaseCode?: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode?: string;

  /**
   * 下达目标类型（0=MRP 1=计划订单）
   */
  targetType?: number;

  /**
   * 下达时间
   */
  releasedAt?: string;

  /**
   * 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  releasedByEmployeeName?: string;

  /**
   * 下达行数
   */
  lineCount?: number;

  /**
   * 结果状态（0=失败 1=成功）
   */
  resultStatus?: number;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  releaseStatus?: number;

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
 * MpsRelease 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MpsReleaseExport
 * @description 对应后端 TaktMpsReleaseExportDto
 */
export interface MpsReleaseExport {
  /**
   * MpsReleaseID
   */
  mpsReleaseId: string;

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
   * 下达编码（租户+公司+工厂内业务唯一）
   */
  releaseCode: string;

  /**
   * MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
   */
  mpsCode: string;

  /**
   * 下达目标类型（0=MRP 1=计划订单）
   */
  targetType: number;

  /**
   * 下达时间
   */
  releasedAt: string;

  /**
   * 下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  releasedByEmployeeName?: string;

  /**
   * 下达行数
   */
  lineCount: number;

  /**
   * 结果状态（0=失败 1=成功）
   */
  resultStatus: number;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  releaseStatus: number;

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

