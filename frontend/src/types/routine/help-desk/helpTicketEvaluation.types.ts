// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/help-desk
// 文件名称：helpTicketEvaluation.types.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：routine/help-desk 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 工单服务评价（一个工单对应一条评价）
 * 对应前端 TaktHelpTicketEvaluationDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 HelpTicketEvaluation
 * @description 对应后端 TaktHelpTicketEvaluationDto
 */
export interface HelpTicketEvaluation extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 工单 ID
   */
  helpTicketHeaderId?: string;

  /**
   * 综合评分
   */
  score?: number;

  /**
   * 评价内容
   */
  comment?: string;

  /**
   * 评价人 ID
   */
  evaluatorId?: string;

  /**
   * 评价人姓名
   */
  evaluatorName?: string;

  /**
   * 评价时间
   */
  evaluatedAt?: string;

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
 * HelpTicketEvaluation 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 TicketEvaluationExport
 * @description 对应后端 TaktTicketEvaluationExportDto
 */
export interface TicketEvaluationExport {
  /**
   * HelpTicketEvaluationID
   */
  helpTicketEvaluationId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工单 ID
   */
  helpTicketHeaderId: string;

  /**
   * 综合评分
   */
  score: number;

  /**
   * 评价内容
   */
  comment?: string;

  /**
   * 评价人 ID
   */
  evaluatorId: string;

  /**
   * 评价人姓名
   */
  evaluatorName?: string;

  /**
   * 评价时间
   */
  evaluatedAt: string;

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
 * HelpTicketEvaluationQuery
 * @description 对应后端 TaktHelpTicketEvaluationQueryDto
 */
export interface HelpTicketEvaluationQuery extends TaktPagedQuery {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码） ///
   */
  plantCode?: string;

  /**
   * /// 工单 ID（选项 TaktTickets/options；DictValue=Id） ///
   */
  helpTicketHeaderId?: string;

  /**
   * /// 综合评分 ///
   */
  score?: number;

  /**
   * /// 评价内容 ///
   */
  comment?: string;

  /**
   * /// 评价人 ID（选项 TaktUsers/options；DictValue=Id） ///
   */
  evaluatorId?: string;

  /**
   * /// 评价人姓名 ///
   */
  evaluatorName?: string;

  /**
   * /// 评价时间（范围查询-开始） ///
   */
  evaluatedAtStart?: string;

  /**
   * /// 评价时间（范围查询-结束） ///
   */
  evaluatedAtEnd?: string;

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
 * HelpTicketEvaluationCreate
 * @description 对应后端 TaktHelpTicketEvaluationCreateDto
 */
export interface HelpTicketEvaluationCreate {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码） ///
   */
  plantCode: string;

  /**
   * /// 工单 ID（选项 TaktTickets/options；DictValue=Id） ///
   */
  helpTicketHeaderId: string;

  /**
   * /// 综合评分 ///
   */
  score: number;

  /**
   * /// 评价内容 ///
   */
  comment?: string;

  /**
   * /// 评价人 ID（选项 TaktUsers/options；DictValue=Id） ///
   */
  evaluatorId: string;

  /**
   * /// 评价人姓名 ///
   */
  evaluatorName?: string;

  /**
   * /// 评价时间 ///
   */
  evaluatedAt: string;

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
 * HelpTicketEvaluationUpdate
 * @description 对应后端 TaktHelpTicketEvaluationUpdateDto
 */
export interface HelpTicketEvaluationUpdate extends HelpTicketEvaluationCreate {
  /**
   * /// HelpTicketEvaluationID（标识要更新的实体） ///
   */
  helpTicketEvaluationId: string;
}
