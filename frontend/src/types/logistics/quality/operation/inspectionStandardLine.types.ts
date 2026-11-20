// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/quality/operation
// 文件名称：inspectionStandardLine.types.ts
// 创建时间：2026-07-09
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
 * 检验标准明细实体
 * 对应前端 TaktInspectionStandardLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 InspectionStandardLine
 * @description 对应后端 TaktInspectionStandardLineDto
 */
export interface InspectionStandardLine extends CompanyDtoBase {
  /**
   * InspectionStandardLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  inspectionStandardLineId: string;

  /**
   * 检验标准 ID（关联 TaktInspectionStandardHeader.Id，选项 TaktInspectionStandardHeaders/options）
   */
  inspectionStandardHeaderId: string;

  /**
   * 检验标准 名称（填充字段）
   */
  inspectionStandardHeaderName?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 检验项目编码
   */
  itemCode: string;

  /**
   * 检验项目名称
   */
  itemName: string;

  /**
   * 检验项目类型（字典 logistics_quality_inspection_item_type）
   */
  itemType: number;

  /**
   * 缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）
   */
  defectLevel: string;

  /**
   * 检验方式（字典 logistics_quality_inspection_mode）
   */
  inspectionMode: number;

  /**
   * 检验标准值
   */
  standardValue: string;

  /**
   * 检验上限值
   */
  upperLimit: string;

  /**
   * 检验下限值
   */
  lowerLimit: string;

  /**
   * 检验工具（手输名称）
   */
  inspectionTool: string;

  /**
   * 检验方法说明
   */
  inspectionMethodDescription: string;

  /**
   * 接收标准（AC值）
   */
  acceptanceCriteria: string;

  /**
   * 拒收标准（RE值）
   */
  rejectionCriteria: string;

  /**
   * 是否合格判定项目（字典 sys_yes_no）
   */
  isQualifiedBasis: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 检验标准（主表） （主表：TaktInspectionStandardHeader）
   */
  standard?: InspectionStandardHeader;

}


/**
 * InspectionStandardLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 InspectionStandardLineQuery
 * @description 对应后端 TaktInspectionStandardLineQueryDto
 */
export interface InspectionStandardLineQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司代码
   */
  companyCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码）
   */
  plantCode?: string;

  /**
   * 检验标准 ID（关联 TaktInspectionStandardHeader.Id，选项 TaktInspectionStandardHeaders/options）
   */
  inspectionStandardHeaderId?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 检验项目编码
   */
  itemCode?: string;

  /**
   * 检验项目名称
   */
  itemName?: string;

  /**
   * 检验项目类型（字典 logistics_quality_inspection_item_type）
   */
  itemType?: number;

  /**
   * 缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）
   */
  defectLevel?: string;

  /**
   * 检验方式（字典 logistics_quality_inspection_mode）
   */
  inspectionMode?: number;

  /**
   * 检验标准值
   */
  standardValue?: string;

  /**
   * 检验上限值
   */
  upperLimit?: string;

  /**
   * 检验下限值
   */
  lowerLimit?: string;

  /**
   * 检验工具（手输名称）
   */
  inspectionTool?: string;

  /**
   * 检验方法说明
   */
  inspectionMethodDescription?: string;

  /**
   * 接收标准（AC值）
   */
  acceptanceCriteria?: string;

  /**
   * 拒收标准（RE值）
   */
  rejectionCriteria?: string;

  /**
   * 是否合格判定项目（字典 sys_yes_no）
   */
  isQualifiedBasis?: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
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
 * 创建InspectionStandardLine DTO
 * 对应前端 InspectionStandardLineCreate
 * @description 对应后端 TaktInspectionStandardLineCreateDto
 */
export interface InspectionStandardLineCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码）
   */
  plantCode: string;

  /**
   * 当前公司区域文化 BCP47（登录或公司切换注入，须与 takt_company.default_culture 一致，用于写入校验）
   */
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 检验标准 ID（关联 TaktInspectionStandardHeader.Id，选项 TaktInspectionStandardHeaders/options）
   */
  inspectionStandardHeaderId: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 检验项目编码
   */
  itemCode: string;

  /**
   * 检验项目名称
   */
  itemName: string;

  /**
   * 检验项目类型（字典 logistics_quality_inspection_item_type）
   */
  itemType: number;

  /**
   * 缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）
   */
  defectLevel: string;

  /**
   * 检验方式（字典 logistics_quality_inspection_mode）
   */
  inspectionMode: number;

  /**
   * 检验标准值
   */
  standardValue: string;

  /**
   * 检验上限值
   */
  upperLimit: string;

  /**
   * 检验下限值
   */
  lowerLimit: string;

  /**
   * 检验工具（手输名称）
   */
  inspectionTool: string;

  /**
   * 检验方法说明
   */
  inspectionMethodDescription: string;

  /**
   * 接收标准（AC值）
   */
  acceptanceCriteria: string;

  /**
   * 拒收标准（RE值）
   */
  rejectionCriteria: string;

  /**
   * 是否合格判定项目（字典 sys_yes_no）
   */
  isQualifiedBasis: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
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
 * 更新InspectionStandardLine DTO
 * 继承 TaktInspectionStandardLineCreateDto，添加 InspectionStandardLineId 字段
 * 对应前端 InspectionStandardLineUpdate
 * @description 对应后端 TaktInspectionStandardLineUpdateDto
 */
export interface InspectionStandardLineUpdate extends InspectionStandardLineCreate {
  /**
   * InspectionStandardLineID（标识要更新的实体）
   */
  inspectionStandardLineId: string;

}


/**
 * InspectionStandardLine 作废/撤销作废 DTO
 * 对应前端 InspectionStandardLineObsolete
 * @description 对应后端 TaktInspectionStandardLineObsoleteDto
 */
export interface InspectionStandardLineObsolete {
  /**
   * InspectionStandardLineID
   */
  inspectionStandardLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * InspectionStandardLine 导入模板行 DTO
 * 对应前端 InspectionStandardLineTemplate
 * @description 对应后端 TaktInspectionStandardLineTemplateDto
 */
export interface InspectionStandardLineTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码）
   */
  plantCode?: string;

  /**
   * 检验标准 ID（关联 TaktInspectionStandardHeader.Id，选项 TaktInspectionStandardHeaders/options）
   */
  inspectionStandardHeaderId?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 检验项目编码
   */
  itemCode?: string;

  /**
   * 检验项目名称
   */
  itemName?: string;

  /**
   * 检验项目类型（字典 logistics_quality_inspection_item_type）
   */
  itemType?: number;

  /**
   * 缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）
   */
  defectLevel?: string;

  /**
   * 检验方式（字典 logistics_quality_inspection_mode）
   */
  inspectionMode?: number;

  /**
   * 检验标准值
   */
  standardValue?: string;

  /**
   * 检验上限值
   */
  upperLimit?: string;

  /**
   * 检验下限值
   */
  lowerLimit?: string;

  /**
   * 检验工具（手输名称）
   */
  inspectionTool?: string;

  /**
   * 检验方法说明
   */
  inspectionMethodDescription?: string;

  /**
   * 接收标准（AC值）
   */
  acceptanceCriteria?: string;

  /**
   * 拒收标准（RE值）
   */
  rejectionCriteria?: string;

  /**
   * 是否合格判定项目（字典 sys_yes_no）
   */
  isQualifiedBasis?: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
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
 * InspectionStandardLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 InspectionStandardLineImport
 * @description 对应后端 TaktInspectionStandardLineImportDto
 */
export interface InspectionStandardLineImport {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码）
   */
  plantCode?: string;

  /**
   * 当前公司区域文化 BCP47（登录或公司切换注入，须与 takt_company.default_culture 一致，用于写入校验）
   */
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 检验标准 ID（关联 TaktInspectionStandardHeader.Id，选项 TaktInspectionStandardHeaders/options）
   */
  inspectionStandardHeaderId?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 检验项目编码
   */
  itemCode?: string;

  /**
   * 检验项目名称
   */
  itemName?: string;

  /**
   * 检验项目类型（字典 logistics_quality_inspection_item_type）
   */
  itemType?: number;

  /**
   * 缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）
   */
  defectLevel?: string;

  /**
   * 检验方式（字典 logistics_quality_inspection_mode）
   */
  inspectionMode?: number;

  /**
   * 检验标准值
   */
  standardValue?: string;

  /**
   * 检验上限值
   */
  upperLimit?: string;

  /**
   * 检验下限值
   */
  lowerLimit?: string;

  /**
   * 检验工具（手输名称）
   */
  inspectionTool?: string;

  /**
   * 检验方法说明
   */
  inspectionMethodDescription?: string;

  /**
   * 接收标准（AC值）
   */
  acceptanceCriteria?: string;

  /**
   * 拒收标准（RE值）
   */
  rejectionCriteria?: string;

  /**
   * 是否合格判定项目（字典 sys_yes_no）
   */
  isQualifiedBasis?: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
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
 * InspectionStandardLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 InspectionStandardLineExport
 * @description 对应后端 TaktInspectionStandardLineExportDto
 */
export interface InspectionStandardLineExport {
  /**
   * InspectionStandardLineID
   */
  inspectionStandardLineId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 检验标准 ID（关联 TaktInspectionStandardHeader.Id，选项 TaktInspectionStandardHeaders/options）
   */
  inspectionStandardHeaderId: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 检验项目编码
   */
  itemCode: string;

  /**
   * 检验项目名称
   */
  itemName: string;

  /**
   * 检验项目类型（字典 logistics_quality_inspection_item_type）
   */
  itemType: number;

  /**
   * 缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）
   */
  defectLevel: string;

  /**
   * 检验方式（字典 logistics_quality_inspection_mode）
   */
  inspectionMode: number;

  /**
   * 检验标准值
   */
  standardValue: string;

  /**
   * 检验上限值
   */
  upperLimit: string;

  /**
   * 检验下限值
   */
  lowerLimit: string;

  /**
   * 检验工具（手输名称）
   */
  inspectionTool: string;

  /**
   * 检验方法说明
   */
  inspectionMethodDescription: string;

  /**
   * 接收标准（AC值）
   */
  acceptanceCriteria: string;

  /**
   * 拒收标准（RE值）
   */
  rejectionCriteria: string;

  /**
   * 是否合格判定项目（字典 sys_yes_no）
   */
  isQualifiedBasis: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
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

