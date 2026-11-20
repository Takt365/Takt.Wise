// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/human-resource/attendance
// 文件名称：tripLine.types.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/attendance 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 出差申请明细（一次申请可包含多个人员）
 * 对应前端 TaktTripLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 TripLine
 * @description 对应后端 TaktTripLineDto
 */
export interface TripLine extends CompanyDtoBase {
  /**
   * TripLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  tripLineId: string;

  /**
   * 出差申请单（关联 TaktTripHeader.Id，主子表关系）
   */
  tripHeaderId: string;

  /**
   * 出差申请单（关联 TaktTripHeader.Id，主子表关系）
   */
  tripHeaderName?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  employeeHeaderId: string;

  /**
   * 员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  employeeHeaderName?: string;

  /**
   * 员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  employeeName: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 出差主表 （主表：TaktTripHeader）
   */
  tripHeader?: TripHeader;

}


/**
 * TripLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 TripLineQuery
 * @description 对应后端 TaktTripLineQueryDto
 */
export interface TripLineQuery extends TaktPagedQuery {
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
   * 出差申请单（关联 TaktTripHeader.Id，主子表关系）
   */
  tripHeaderId?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  employeeHeaderId?: string;

  /**
   * 员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  employeeName?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * 创建TripLine DTO
 * 对应前端 TripLineCreate
 * @description 对应后端 TaktTripLineCreateDto
 */
export interface TripLineCreate {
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
   * 出差申请单（关联 TaktTripHeader.Id，主子表关系）
   */
  tripHeaderId: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  employeeHeaderId: string;

  /**
   * 员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  employeeName: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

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
 * 更新TripLine DTO
 * 继承 TaktTripLineCreateDto，添加 TripLineId 字段
 * 对应前端 TripLineUpdate
 * @description 对应后端 TaktTripLineUpdateDto
 */
export interface TripLineUpdate extends TripLineCreate {
  /**
   * TripLineID（标识要更新的实体）
   */
  tripLineId: string;

}


/**
 * TripLine 作废/撤销作废 DTO
 * 对应前端 TripLineObsolete
 * @description 对应后端 TaktTripLineObsoleteDto
 */
export interface TripLineObsolete {
  /**
   * TripLineID
   */
  tripLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * TripLine 导入模板行 DTO
 * 对应前端 TripLineTemplate
 * @description 对应后端 TaktTripLineTemplateDto
 */
export interface TripLineTemplate {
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
   * 出差申请单（关联 TaktTripHeader.Id，主子表关系）
   */
  tripHeaderId?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  employeeHeaderId?: string;

  /**
   * 员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  employeeName?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * TripLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 TripLineImport
 * @description 对应后端 TaktTripLineImportDto
 */
export interface TripLineImport {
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
   * 出差申请单（关联 TaktTripHeader.Id，主子表关系）
   */
  tripHeaderId?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  employeeHeaderId?: string;

  /**
   * 员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  employeeName?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * TripLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 TripLineExport
 * @description 对应后端 TaktTripLineExportDto
 */
export interface TripLineExport {
  /**
   * TripLineID
   */
  tripLineId: string;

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
   * 出差申请单（关联 TaktTripHeader.Id，主子表关系）
   */
  tripHeaderId: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  employeeHeaderId: string;

  /**
   * 员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  employeeName: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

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

