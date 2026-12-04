// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/visitor-center
// 文件名称：visitorHeader.types.ts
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
import type {
  VisitorLineCreate,
  VisitorLineUpdate
} from '@/types/routine/visitor-center/visitorLine.types';

/**
 * 来访接待主实体（来访公司及参访起止时间）
 * @description 对应后端 TaktVisitorHeaderDto
 */
export interface VisitorHeader extends CompanyDtoBase {
  /**
   * VisitorID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  visitorHeaderId: string;

  /**
   * 来访公司名称
   */
  visitorCompanyName?: string;

  /**
   * 参访开始时间
   */
  visitStartTime?: string;

  /**
   * 参访结束时间
   */
  visitEndTime?: string;

  /**
   * 来访人员列表（子表）
   */
  lines?: VisitorLineCreate[];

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
 * VisitorHeader 分页查询 DTO
 * @description 对应后端 TaktVisitorHeaderQueryDto
 */
export interface VisitorQuery extends TaktPagedQuery {
  tenantCode?: string;
  companyCode?: string;
  cultureCode?: string;
  plantCode?: string;
  visitorCompanyName?: string;
  visitStartTimeStart?: string;
  visitStartTimeEnd?: string;
  visitEndTimeStart?: string;
  visitEndTimeEnd?: string;
  createdAtStart?: string;
  createdAtEnd?: string;
  extField?: string;
  remark?: string;
}

/**
 * 创建 VisitorHeader DTO
 * @description 对应后端 TaktVisitorHeaderCreateDto
 */
export interface VisitorCreate {
  tenantCode?: string;
  companyCode?: string;
  cultureCode?: string;
  plantCode?: string;
  visitorCompanyName: string;
  visitStartTime?: string;
  visitEndTime?: string;
  lines?: VisitorLineCreate[];
  extField?: string;
  remark?: string;
}

/**
 * 更新 VisitorHeader DTO
 * @description 对应后端 TaktVisitorHeaderUpdateDto
 */
export interface VisitorUpdate extends VisitorCreate {
  visitorHeaderId: string;
  lines?: VisitorLineUpdate[];
}

/**
 * VisitorHeader 导出 DTO
 * @description 对应后端 TaktVisitorHeaderExportDto
 */
export interface VisitorExport {
  visitorHeaderId: string;
  companyCode: string;
  visitorCompanyName: string;
  visitStartTime: string;
  visitEndTime: string;
  extField?: string;
  remark?: string;
  createdAt: string;
}

/**
 * VisitorHeaderQuery
 * @description 对应后端 TaktVisitorHeaderQueryDto
 */
export interface VisitorHeaderQuery extends TaktPagedQuery {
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
   * /// 来访公司名称 ///
   */
  visitorCompanyName?: string;

  /**
   * /// 参访开始时间（范围查询-开始） ///
   */
  visitStartTimeStart?: string;

  /**
   * /// 参访开始时间（范围查询-结束） ///
   */
  visitStartTimeEnd?: string;

  /**
   * /// 参访结束时间（范围查询-开始） ///
   */
  visitEndTimeStart?: string;

  /**
   * /// 参访结束时间（范围查询-结束） ///
   */
  visitEndTimeEnd?: string;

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
 * VisitorHeaderCreate
 * @description 对应后端 TaktVisitorHeaderCreateDto
 */
export interface VisitorHeaderCreate {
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
   * /// 来访公司名称 ///
   */
  visitorCompanyName: string;

  /**
   * /// 参访开始时间 ///
   */
  visitStartTime: string;

  /**
   * /// 参访结束时间 ///
   */
  visitEndTime: string;

  /**
   * /// 来访人员列表（子表，级联保存） ///
   */
  lines?: VisitorLineCreate[];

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
 * VisitorHeaderUpdate
 * @description 对应后端 TaktVisitorHeaderUpdateDto
 */
export interface VisitorHeaderUpdate extends VisitorHeaderCreate {
  /**
   * /// VisitorID（标识要更新的实体） ///
   */
  visitorHeaderId: string;

  /**
   * /// 来访人员列表（子表，级联保存） ///
   */
  lines?: VisitorLineUpdate[];
}
