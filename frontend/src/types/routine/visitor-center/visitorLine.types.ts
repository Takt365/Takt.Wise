// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/visitor-center
// 文件名称：visitorLine.types.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：routine/visitor-center 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 来访人员子实体（部门、职称、姓名）
 * @description 对应后端 TaktVisitorLineDto
 */
export interface VisitorLine extends CompanyDtoBase {
  /**
   * VisitorLineID
   */
  visitorLineId?: string;

  /**
   * 来访记录 ID
   */
  visitorHeaderId?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 部门
   */
  department?: string;

  /**
   * 职称
   */
  jobTitle?: string;

  /**
   * 来访人员姓名
   */
  companionName?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是）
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
 * VisitorLine 分页查询 DTO
 * @description 对应后端 TaktVisitorLineQueryDto
 */
export interface VisitorLineQuery extends TaktPagedQuery {
  tenantCode?: string;
  companyCode?: string;
  cultureCode?: string;
  plantCode?: string;
  visitorHeaderId?: string;
  department?: string;
  jobTitle?: string;
  companionName?: string;
  isObsolete?: number;
  createdAtStart?: string;
  createdAtEnd?: string;
  extField?: string;
  remark?: string;
}

/**
 * 创建 VisitorLine DTO
 * @description 对应后端 TaktVisitorLineCreateDto
 */
export interface VisitorLineCreate {
  tenantCode?: string;
  companyCode?: string;
  cultureCode?: string;
  plantCode?: string;
  visitorHeaderId?: string;
  lineNumber?: number;
  department: string;
  jobTitle: string;
  companionName: string;
  isObsolete?: number;
  extField?: string;
  remark?: string;
}

/**
 * 更新 VisitorLine DTO
 * @description 对应后端 TaktVisitorLineUpdateDto
 */
export interface VisitorLineUpdate extends VisitorLineCreate {
  visitorLineId: string;
}

/**
 * VisitorLine 导出 DTO
 * @description 对应后端 TaktVisitorLineExportDto
 */
export interface VisitorLineExport {
  visitorLineId: string;
  companyCode: string;
  visitorHeaderId: string;
  department: string;
  jobTitle: string;
  companionName: string;
  extField?: string;
  remark?: string;
  createdAt: string;
}
