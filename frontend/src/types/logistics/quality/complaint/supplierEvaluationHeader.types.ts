// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/quality/complaint
// 文件名称：supplierEvaluationHeader.types.ts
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
 * 供应商评价考核主表实体
 * 对应前端 TaktSupplierEvaluationHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SupplierEvaluationHeader
 * @description 对应后端 TaktSupplierEvaluationHeaderDto
 */
export interface SupplierEvaluationHeader extends CompanyDtoBase {

  /**
   * 整改跟进状态（字典 logistics_quality_rectification_status）
   */
  rectificationStatus?: number;

  /**
   * 评价项目明细列表（主子表关系）（子表，级联保存）
   */
  items?: SupplierEvaluationLineCreate[];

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
 * SupplierEvaluationHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SupplierEvaluationHeaderExport
 * @description 对应后端 TaktSupplierEvaluationHeaderExportDto
 */
export interface SupplierEvaluationHeaderExport {
  /**
   * SupplierEvaluationHeaderID
   */
  supplierEvaluationHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 评价表编码（组合唯一索引）
   */
  supplierEvaluationCode: string;

  /**
   * 供应商 ID（选项 TaktSuppliers/options；DictValue=Id）
   */
  supplierId: string;

  /**
   * 供应商名称
   */
  supplierName1: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 评价日期
   */
  evaluationDate: string;

  /**
   * 评价周期（字典 logistics_quality_period）
   */
  evaluationPeriod: number;

  /**
   * 评价类型（0=常规评价，1=准入评价，2=年度评审，3=专项评价）
   */
  evaluationType: number;

  /**
   * 评价组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=4；DictValue=ComplaintGroupCode）
   */
  evaluatorByGroupCode?: string;

  /**
   * 评价组名称（冗余：按 EvaluatorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）
   */
  evaluatorByGroupName?: string;

  /**
   * 评价部门（选项 TaktDepts/tree-options；DictValue=DeptCode）
   */
  evaluationDept?: string;

  /**
   * 总体评级（字典 logistics_quality_supplier_rating）
   */
  overallRating: number;

  /**
   * 综合评分（0-100分）
   */
  totalScore?: number;

  /**
   * 质量评分（0-100分）
   */
  qualityScore?: number;

  /**
   * 交付评分（0-100分）
   */
  deliveryScore?: number;

  /**
   * 价格评分（0-100分）
   */
  priceScore?: number;

  /**
   * 服务评分（0-100分）
   */
  serviceScore?: number;

  /**
   * 技术能力评分（0-100分）
   */
  technicalScore?: number;

  /**
   * 主要优点
   */
  mainStrengths?: string;

  /**
   * 主要问题/不足
   */
  mainIssues?: string;

  /**
   * 改进要求/建议
   */
  improvementRequirements?: string;

  /**
   * 考核结论（字典 logistics_quality_evaluation_conclusion）
   */
  evaluationConclusion: number;

  /**
   * 整改期限（要求完成日期）
   */
  rectificationDeadline?: string;

  /**
   * 附件 （JSON列表形式，由TaktFile 统一上传到服务器）
   */
  attachments?: string;

  /**
   * 评价状态（字典 logistics_quality_evaluation_status）
   */
  evaluationStatus: number;

  /**
   * 关联工厂（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 排序号（越小越靠前）
   */
  sortOrder: number;

  /**
   * 整改跟进状态（字典 logistics_quality_rectification_status）
   */
  rectificationStatus: number;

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
 * SupplierEvaluationHeaderQuery
 * @description 对应后端 TaktSupplierEvaluationHeaderQueryDto
 */
export interface SupplierEvaluationHeaderQuery extends TaktPagedQuery {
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
   * /// 评价表编码（组合唯一索引） ///
   */
  supplierEvaluationCode?: string;

  /**
   * /// 供应商 ID（选项 TaktSuppliers/options；DictValue=Id） ///
   */
  supplierId?: string;

  /**
   * /// 供应商名称 ///
   */
  supplierName1?: string;

  /**
   * /// 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode） ///
   */
  supplierCode?: string;

  /**
   * /// 评价日期（范围查询-开始） ///
   */
  evaluationDateStart?: string;

  /**
   * /// 评价日期（范围查询-结束） ///
   */
  evaluationDateEnd?: string;

  /**
   * /// 评价周期（字典 logistics_quality_period） ///
   */
  evaluationPeriod?: number;

  /**
   * /// 评价类型（0=常规评价，1=准入评价，2=年度评审，3=专项评价） ///
   */
  evaluationType?: number;

  /**
   * /// 评价组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=4；DictValue=ComplaintGroupCode） ///
   */
  evaluatorByGroupCode?: string;

  /**
   * /// 评价组名称（冗余：按 EvaluatorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动） ///
   */
  evaluatorByGroupName?: string;

  /**
   * /// 评价部门（选项 TaktDepts/tree-options；DictValue=DeptCode） ///
   */
  evaluationDeptName?: string;

  /**
   * /// 总体评级（字典 logistics_quality_supplier_rating） ///
   */
  overallRating?: number;

  /**
   * /// 综合评分（0-100分） ///
   */
  totalScore?: number;

  /**
   * /// 质量评分（0-100分） ///
   */
  qualityScore?: number;

  /**
   * /// 交付评分（0-100分） ///
   */
  deliveryScore?: number;

  /**
   * /// 价格评分（0-100分） ///
   */
  priceScore?: number;

  /**
   * /// 服务评分（0-100分） ///
   */
  serviceScore?: number;

  /**
   * /// 技术能力评分（0-100分） ///
   */
  technicalScore?: number;

  /**
   * /// 主要优点 ///
   */
  mainStrengths?: string;

  /**
   * /// 主要问题/不足 ///
   */
  mainIssues?: string;

  /**
   * /// 改进要求/建议 ///
   */
  improvementRequirements?: string;

  /**
   * /// 考核结论（字典 logistics_quality_evaluation_conclusion） ///
   */
  evaluationConclusion?: number;

  /**
   * /// 整改期限（要求完成日期）（范围查询-开始） ///
   */
  rectificationDeadlineStart?: string;

  /**
   * /// 整改期限（要求完成日期）（范围查询-结束） ///
   */
  rectificationDeadlineEnd?: string;

  /**
   * /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器） ///
   */
  attachments?: string;

  /**
   * /// 评价状态（字典 logistics_quality_evaluation_status） ///
   */
  evaluationStatus?: number;

  /**
   * /// 排序号（回填）（越小越靠前） ///
   */
  sortOrder?: number;

  /**
   * /// 整改跟进状态（字典 logistics_quality_rectification_status） ///
   */
  rectificationStatus?: number;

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
 * SupplierEvaluationHeaderCreate
 * @description 对应后端 TaktSupplierEvaluationHeaderCreateDto
 */
export interface SupplierEvaluationHeaderCreate {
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
   * /// 评价表编码（组合唯一索引） ///
   */
  supplierEvaluationCode: string;

  /**
   * /// 供应商 ID（选项 TaktSuppliers/options；DictValue=Id） ///
   */
  supplierId: string;

  /**
   * /// 供应商名称 ///
   */
  supplierName1: string;

  /**
   * /// 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode） ///
   */
  supplierCode?: string;

  /**
   * /// 评价日期 ///
   */
  evaluationDate: string;

  /**
   * /// 评价周期（字典 logistics_quality_period） ///
   */
  evaluationPeriod: number;

  /**
   * /// 评价类型（0=常规评价，1=准入评价，2=年度评审，3=专项评价） ///
   */
  evaluationType: number;

  /**
   * /// 评价组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=4；DictValue=ComplaintGroupCode） ///
   */
  evaluatorByGroupCode?: string;

  /**
   * /// 评价组名称（冗余：按 EvaluatorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动） ///
   */
  evaluatorByGroupName?: string;

  /**
   * /// 评价部门（选项 TaktDepts/tree-options；DictValue=DeptCode） ///
   */
  evaluationDeptName?: string;

  /**
   * /// 总体评级（字典 logistics_quality_supplier_rating） ///
   */
  overallRating: number;

  /**
   * /// 综合评分（0-100分） ///
   */
  totalScore?: number;

  /**
   * /// 质量评分（0-100分） ///
   */
  qualityScore?: number;

  /**
   * /// 交付评分（0-100分） ///
   */
  deliveryScore?: number;

  /**
   * /// 价格评分（0-100分） ///
   */
  priceScore?: number;

  /**
   * /// 服务评分（0-100分） ///
   */
  serviceScore?: number;

  /**
   * /// 技术能力评分（0-100分） ///
   */
  technicalScore?: number;

  /**
   * /// 主要优点 ///
   */
  mainStrengths?: string;

  /**
   * /// 主要问题/不足 ///
   */
  mainIssues?: string;

  /**
   * /// 改进要求/建议 ///
   */
  improvementRequirements?: string;

  /**
   * /// 考核结论（字典 logistics_quality_evaluation_conclusion） ///
   */
  evaluationConclusion: number;

  /**
   * /// 整改期限（要求完成日期） ///
   */
  rectificationDeadline?: string;

  /**
   * /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器） ///
   */
  attachments?: string;

  /**
   * /// 评价状态（字典 logistics_quality_evaluation_status） ///
   */
  evaluationStatus: number;

  /**
   * /// 整改跟进状态（字典 logistics_quality_rectification_status） ///
   */
  rectificationStatus: number;

  /**
   * /// 评价项目明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: SupplierEvaluationLineCreate[];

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
 * SupplierEvaluationHeaderUpdate
 * @description 对应后端 TaktSupplierEvaluationHeaderUpdateDto
 */
export interface SupplierEvaluationHeaderUpdate extends SupplierEvaluationHeaderCreate {
  /**
   * /// SupplierEvaluationHeaderID（标识要更新的实体） ///
   */
  supplierEvaluationHeaderId: string;

  /**
   * /// 评价项目明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: SupplierEvaluationLineUpdate[];
}
