// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/quality/complaint
// 文件名称：supplierEvaluationLine.types.ts
// 创建时间：2026-07-23
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/quality/complaint 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 供应商评价考核项目明细实体
 * 对应前端 TaktSupplierEvaluationLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SupplierEvaluationLine
 * @description 对应后端 TaktSupplierEvaluationLineDto
 */
export interface SupplierEvaluationLine extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）
   */
  supplierEvaluationHeaderId?: string;

  /**
   * 评价表编码（冗余字段，便于查询）
   */
  supplierEvaluationCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 评价类别类型（字典 logistics_quality_evaluation_category）
   */
  categoryType?: number;

  /**
   * 评价项目名称
   */
  itemName?: string;

  /**
   * 评价项目说明
   */
  itemDescription?: string;

  /**
   * 权重（%）
   */
  weight?: number;

  /**
   * 评分标准
   */
  scoringStandard?: string;

  /**
   * 评分（0-100分）
   */
  score?: number;

  /**
   * 评级（字典 logistics_quality_supplier_rating）
   */
  ratingLevel?: number;

  /**
   * 评价说明/事实依据
   */
  evaluationComment?: string;

  /**
   * 存在问题
   */
  existingIssues?: string;

  /**
   * 改进要求
   */
  improvementRequirement?: string;

  /**
   * 整改要求（0=无需整改，1=限期整改，2=重点整改）
   */
  rectificationRequired?: number;

  /**
   * 整改期限
   */
  rectificationDeadline?: string;

  /**
   * 整改状态（字典 logistics_quality_rectification_status）
   */
  rectificationStatus?: number;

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
 * SupplierEvaluationLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SupplierEvaluationLineExport
 * @description 对应后端 TaktSupplierEvaluationLineExportDto
 */
export interface SupplierEvaluationLineExport {
  /**
   * SupplierEvaluationLineID
   */
  supplierEvaluationLineId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）
   */
  supplierEvaluationHeaderId: string;

  /**
   * 评价表编码（冗余字段，便于查询）
   */
  supplierEvaluationCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 评价类别类型（字典 logistics_quality_evaluation_category）
   */
  categoryType: number;

  /**
   * 评价项目名称
   */
  itemName: string;

  /**
   * 评价项目说明
   */
  itemDescription?: string;

  /**
   * 权重（%）
   */
  weight: number;

  /**
   * 评分标准
   */
  scoringStandard?: string;

  /**
   * 评分（0-100分）
   */
  score?: number;

  /**
   * 评级（字典 logistics_quality_supplier_rating）
   */
  ratingLevel?: number;

  /**
   * 评价说明/事实依据
   */
  evaluationComment?: string;

  /**
   * 存在问题
   */
  existingIssues?: string;

  /**
   * 改进要求
   */
  improvementRequirement?: string;

  /**
   * 整改要求（0=无需整改，1=限期整改，2=重点整改）
   */
  rectificationRequired: number;

  /**
   * 整改期限
   */
  rectificationDeadline?: string;

  /**
   * 整改状态（字典 logistics_quality_rectification_status）
   */
  rectificationStatus: number;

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

/**
 * SupplierEvaluationLineQuery
 * @description 对应后端 TaktSupplierEvaluationLineQueryDto
 */
export interface SupplierEvaluationLineQuery extends TaktPagedQuery {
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
   * /// 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id） ///
   */
  supplierEvaluationHeaderId?: string;

  /**
   * /// 评价表编码（冗余字段，便于查询） ///
   */
  supplierEvaluationCode?: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber?: number;

  /**
   * /// 评价类别类型（字典 logistics_quality_evaluation_category） ///
   */
  categoryType?: number;

  /**
   * /// 评价项目名称 ///
   */
  itemName?: string;

  /**
   * /// 评价项目说明 ///
   */
  itemDescription?: string;

  /**
   * /// 权重（%） ///
   */
  weight?: number;

  /**
   * /// 评分标准 ///
   */
  scoringStandard?: string;

  /**
   * /// 评分（0-100分） ///
   */
  score?: number;

  /**
   * /// 评级（字典 logistics_quality_supplier_rating） ///
   */
  ratingLevel?: number;

  /**
   * /// 评价说明/事实依据 ///
   */
  evaluationComment?: string;

  /**
   * /// 存在问题 ///
   */
  existingIssues?: string;

  /**
   * /// 改进要求 ///
   */
  improvementRequirement?: string;

  /**
   * /// 整改要求（0=无需整改，1=限期整改，2=重点整改） ///
   */
  rectificationRequired?: number;

  /**
   * /// 整改期限（范围查询-开始） ///
   */
  rectificationDeadlineStart?: string;

  /**
   * /// 整改期限（范围查询-结束） ///
   */
  rectificationDeadlineEnd?: string;

  /**
   * /// 整改状态（字典 logistics_quality_rectification_status） ///
   */
  rectificationStatus?: number;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废） ///
   */
  isObsolete?: number;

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
 * SupplierEvaluationLineCreate
 * @description 对应后端 TaktSupplierEvaluationLineCreateDto
 */
export interface SupplierEvaluationLineCreate {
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
   * /// 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id） ///
   */
  supplierEvaluationHeaderId: string;

  /**
   * /// 评价表编码（冗余字段，便于查询） ///
   */
  supplierEvaluationCode: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber: number;

  /**
   * /// 评价类别类型（字典 logistics_quality_evaluation_category） ///
   */
  categoryType: number;

  /**
   * /// 评价项目名称 ///
   */
  itemName: string;

  /**
   * /// 评价项目说明 ///
   */
  itemDescription?: string;

  /**
   * /// 权重（%） ///
   */
  weight: number;

  /**
   * /// 评分标准 ///
   */
  scoringStandard?: string;

  /**
   * /// 评分（0-100分） ///
   */
  score?: number;

  /**
   * /// 评级（字典 logistics_quality_supplier_rating） ///
   */
  ratingLevel?: number;

  /**
   * /// 评价说明/事实依据 ///
   */
  evaluationComment?: string;

  /**
   * /// 存在问题 ///
   */
  existingIssues?: string;

  /**
   * /// 改进要求 ///
   */
  improvementRequirement?: string;

  /**
   * /// 整改要求（0=无需整改，1=限期整改，2=重点整改） ///
   */
  rectificationRequired: number;

  /**
   * /// 整改期限 ///
   */
  rectificationDeadline?: string;

  /**
   * /// 整改状态（字典 logistics_quality_rectification_status） ///
   */
  rectificationStatus: number;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废） ///
   */
  isObsolete: number;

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
 * SupplierEvaluationLineUpdate
 * @description 对应后端 TaktSupplierEvaluationLineUpdateDto
 */
export interface SupplierEvaluationLineUpdate extends SupplierEvaluationLineCreate {
  /**
   * /// SupplierEvaluationLineID（标识要更新的实体） ///
   */
  supplierEvaluationLineId: string;
}
