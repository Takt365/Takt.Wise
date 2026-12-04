// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/quality/operation
// 文件名称：inspectionStandardHeader.types.ts
// 创建时间：2026-06-30
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/quality/operation 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 检验标准实体（IQC/IPQC/FQC通用）
 * 对应前端 TaktInspectionStandardHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 InspectionStandardHeader
 * @description 对应后端 TaktInspectionStandardHeaderDto
 */
export interface InspectionStandardHeader extends CompanyDtoBase {

  /**
   * 检验标准编码（唯一索引）
   */
  standardCode?: string;

  /**
   * 检验标准名称
   */
  standardName?: string;

  /**
   * 检验类型（字典 logistics_quality_inspection_type）
   */
  inspectionType?: number;

  /**
   * 物料类别编码
   */
  materialCategoryCode?: string;

  /**
   * 物料类别名称
   */
  materialCategoryName?: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options，DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode?: string;

  /**
   * 抽样方案名称
   */
  samplingSchemeName?: string;

  /**
   * 检验标准描述
   */
  standardDescription?: string;

  /**
   * 检验标准状态（字典 logistics_quality_standard_status）
   */
  standardStatus?: number;

  /**
   * 检验标准明细列表（主子表关系）（子表，级联保存）
   */
  items?: InspectionStandardLineCreate[];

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
 * InspectionStandardHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 InspectionStandardHeaderExport
 * @description 对应后端 TaktInspectionStandardHeaderExportDto
 */
export interface InspectionStandardHeaderExport {
  /**
   * InspectionStandardHeaderID
   */
  inspectionStandardHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 检验标准编码（唯一索引）
   */
  standardCode: string;

  /**
   * 检验标准名称
   */
  standardName: string;

  /**
   * 检验类型（字典 logistics_quality_inspection_type）
   */
  inspectionType: number;

  /**
   * 物料类别编码
   */
  materialCategoryCode: string;

  /**
   * 物料类别名称
   */
  materialCategoryName: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options，DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode?: string;

  /**
   * 抽样方案名称
   */
  samplingSchemeName?: string;

  /**
   * 检验标准描述
   */
  standardDescription?: string;

  /**
   * 检验标准状态（字典 logistics_quality_standard_status）
   */
  standardStatus: number;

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
 * InspectionStandardHeaderQuery
 * @description 对应后端 TaktInspectionStandardHeaderQueryDto
 */
export interface InspectionStandardHeaderQuery extends TaktPagedQuery {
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
   * /// 检验标准编码（唯一索引） ///
   */
  standardCode?: string;

  /**
   * /// 检验标准名称 ///
   */
  standardName?: string;

  /**
   * /// 检验类型（字典 logistics_quality_inspection_type） ///
   */
  inspectionType?: number;

  /**
   * /// 物料类别编码 ///
   */
  materialCategoryCode?: string;

  /**
   * /// 物料类别名称 ///
   */
  materialCategoryName?: string;

  /**
   * /// 抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode） ///
   */
  samplingSchemeCode?: string;

  /**
   * /// 抽样方案名称 ///
   */
  samplingSchemeName?: string;

  /**
   * /// 检验标准描述 ///
   */
  standardDescription?: string;

  /**
   * /// 检验标准状态（字典 logistics_quality_standard_status） ///
   */
  standardStatus?: number;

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
 * InspectionStandardHeaderCreate
 * @description 对应后端 TaktInspectionStandardHeaderCreateDto
 */
export interface InspectionStandardHeaderCreate {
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
   * /// 检验标准编码（唯一索引） ///
   */
  standardCode: string;

  /**
   * /// 检验标准名称 ///
   */
  standardName: string;

  /**
   * /// 检验类型（字典 logistics_quality_inspection_type） ///
   */
  inspectionType: number;

  /**
   * /// 物料类别编码 ///
   */
  materialCategoryCode: string;

  /**
   * /// 物料类别名称 ///
   */
  materialCategoryName: string;

  /**
   * /// 抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode） ///
   */
  samplingSchemeCode?: string;

  /**
   * /// 抽样方案名称 ///
   */
  samplingSchemeName?: string;

  /**
   * /// 检验标准描述 ///
   */
  standardDescription?: string;

  /**
   * /// 检验标准状态（字典 logistics_quality_standard_status） ///
   */
  standardStatus: number;

  /**
   * /// 检验标准明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: InspectionStandardLineCreate[];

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
 * InspectionStandardHeaderUpdate
 * @description 对应后端 TaktInspectionStandardHeaderUpdateDto
 */
export interface InspectionStandardHeaderUpdate extends InspectionStandardHeaderCreate {
  /**
   * /// InspectionStandardHeaderID（标识要更新的实体） ///
   */
  inspectionStandardHeaderId: string;

  /**
   * /// 检验标准明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: InspectionStandardLineUpdate[];
}
