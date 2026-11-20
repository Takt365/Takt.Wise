// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/defect
// 文件名称：assyDefectLine.types.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/defect 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 组立不良明细实体
 * 对应前端 TaktAssyDefectLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 AssyDefectLine
 * @description 对应后端 TaktAssyDefectLineDto
 */
export interface AssyDefectLine extends CompanyDtoBase {
  /**
   * AssyDefectLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  assyDefectLineId: string;

  /**
   * 组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）
   */
  assyDefectHeaderId: string;

  /**
   * 组立不良日报名称（填充字段）
   */
  assyDefectHeaderName?: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode: string;

  /**
   * 生实实绩（冗余字段,便于统计/查询）
   */
  prodActualQty: number;

  /**
   * 无不良数量（冗余字段,便于统计/查询）
   */
  goodQuantity: number;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）
   */
  defectCategory?: string;

  /**
   * 不良数量
   */
  defectQty: number;

  /**
   * 累计不良
   */
  cumulativeDefectQty: number;

  /**
   * 随机卡号
   */
  randomCardCode?: string;

  /**
   * 发生工程
   */
  occurrenceEngineering?: string;

  /**
   * 测试步骤
   */
  testStep?: string;

  /**
   * 不良症状
   */
  defectSymptom?: string;

  /**
   * 不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）
   */
  defectLocation?: string;

  /**
   * 不良原因
   */
  defectReason?: string;

  /**
   * 修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  repairOperatorName?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 组立不良日报（主表） （主表：TaktAssyDefectHeader）
   */
  assyDefectHeader?: AssyDefectHeader;

}


/**
 * AssyDefectLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 AssyDefectLineQuery
 * @description 对应后端 TaktAssyDefectLineQueryDto
 */
export interface AssyDefectLineQuery extends TaktPagedQuery {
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
   * 组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）
   */
  assyDefectHeaderId?: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode?: string;

  /**
   * 生实实绩（冗余字段,便于统计/查询）
   */
  prodActualQty?: number;

  /**
   * 无不良数量（冗余字段,便于统计/查询）
   */
  goodQuantity?: number;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）
   */
  defectCategory?: string;

  /**
   * 不良数量
   */
  defectQty?: number;

  /**
   * 累计不良
   */
  cumulativeDefectQty?: number;

  /**
   * 随机卡号
   */
  randomCardCode?: string;

  /**
   * 发生工程
   */
  occurrenceEngineering?: string;

  /**
   * 测试步骤
   */
  testStep?: string;

  /**
   * 不良症状
   */
  defectSymptom?: string;

  /**
   * 不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）
   */
  defectLocation?: string;

  /**
   * 不良原因
   */
  defectReason?: string;

  /**
   * 修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  repairOperatorName?: string;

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
 * 创建AssyDefectLine DTO
 * 对应前端 AssyDefectLineCreate
 * @description 对应后端 TaktAssyDefectLineCreateDto
 */
export interface AssyDefectLineCreate {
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
   * 组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）
   */
  assyDefectHeaderId: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode: string;

  /**
   * 生实实绩（冗余字段,便于统计/查询）
   */
  prodActualQty: number;

  /**
   * 无不良数量（冗余字段,便于统计/查询）
   */
  goodQuantity: number;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）
   */
  defectCategory?: string;

  /**
   * 不良数量
   */
  defectQty: number;

  /**
   * 累计不良
   */
  cumulativeDefectQty: number;

  /**
   * 随机卡号
   */
  randomCardCode?: string;

  /**
   * 发生工程
   */
  occurrenceEngineering?: string;

  /**
   * 测试步骤
   */
  testStep?: string;

  /**
   * 不良症状
   */
  defectSymptom?: string;

  /**
   * 不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）
   */
  defectLocation?: string;

  /**
   * 不良原因
   */
  defectReason?: string;

  /**
   * 修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  repairOperatorName?: string;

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
 * 更新AssyDefectLine DTO
 * 继承 TaktAssyDefectLineCreateDto，添加 AssyDefectLineId 字段
 * 对应前端 AssyDefectLineUpdate
 * @description 对应后端 TaktAssyDefectLineUpdateDto
 */
export interface AssyDefectLineUpdate extends AssyDefectLineCreate {
  /**
   * AssyDefectLineID（标识要更新的实体）
   */
  assyDefectLineId: string;

}


/**
 * AssyDefectLine 作废/撤销作废 DTO
 * 对应前端 AssyDefectLineObsolete
 * @description 对应后端 TaktAssyDefectLineObsoleteDto
 */
export interface AssyDefectLineObsolete {
  /**
   * AssyDefectLineID
   */
  assyDefectLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * AssyDefectLine 导入模板行 DTO
 * 对应前端 AssyDefectLineTemplate
 * @description 对应后端 TaktAssyDefectLineTemplateDto
 */
export interface AssyDefectLineTemplate {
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
   * 组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）
   */
  assyDefectHeaderId?: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode?: string;

  /**
   * 生实实绩（冗余字段,便于统计/查询）
   */
  prodActualQty?: number;

  /**
   * 无不良数量（冗余字段,便于统计/查询）
   */
  goodQuantity?: number;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）
   */
  defectCategory?: string;

  /**
   * 不良数量
   */
  defectQty?: number;

  /**
   * 累计不良
   */
  cumulativeDefectQty?: number;

  /**
   * 随机卡号
   */
  randomCardCode?: string;

  /**
   * 发生工程
   */
  occurrenceEngineering?: string;

  /**
   * 测试步骤
   */
  testStep?: string;

  /**
   * 不良症状
   */
  defectSymptom?: string;

  /**
   * 不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）
   */
  defectLocation?: string;

  /**
   * 不良原因
   */
  defectReason?: string;

  /**
   * 修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  repairOperatorName?: string;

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
 * AssyDefectLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 AssyDefectLineImport
 * @description 对应后端 TaktAssyDefectLineImportDto
 */
export interface AssyDefectLineImport {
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
   * 组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）
   */
  assyDefectHeaderId?: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode?: string;

  /**
   * 生实实绩（冗余字段,便于统计/查询）
   */
  prodActualQty?: number;

  /**
   * 无不良数量（冗余字段,便于统计/查询）
   */
  goodQuantity?: number;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）
   */
  defectCategory?: string;

  /**
   * 不良数量
   */
  defectQty?: number;

  /**
   * 累计不良
   */
  cumulativeDefectQty?: number;

  /**
   * 随机卡号
   */
  randomCardCode?: string;

  /**
   * 发生工程
   */
  occurrenceEngineering?: string;

  /**
   * 测试步骤
   */
  testStep?: string;

  /**
   * 不良症状
   */
  defectSymptom?: string;

  /**
   * 不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）
   */
  defectLocation?: string;

  /**
   * 不良原因
   */
  defectReason?: string;

  /**
   * 修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  repairOperatorName?: string;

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
 * AssyDefectLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 AssyDefectLineExport
 * @description 对应后端 TaktAssyDefectLineExportDto
 */
export interface AssyDefectLineExport {
  /**
   * AssyDefectLineID
   */
  assyDefectLineId: string;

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
   * 组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）
   */
  assyDefectHeaderId: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode: string;

  /**
   * 生实实绩（冗余字段,便于统计/查询）
   */
  prodActualQty: number;

  /**
   * 无不良数量（冗余字段,便于统计/查询）
   */
  goodQuantity: number;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）
   */
  defectCategory?: string;

  /**
   * 不良数量
   */
  defectQty: number;

  /**
   * 累计不良
   */
  cumulativeDefectQty: number;

  /**
   * 随机卡号
   */
  randomCardCode?: string;

  /**
   * 发生工程
   */
  occurrenceEngineering?: string;

  /**
   * 测试步骤
   */
  testStep?: string;

  /**
   * 不良症状
   */
  defectSymptom?: string;

  /**
   * 不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）
   */
  defectLocation?: string;

  /**
   * 不良原因
   */
  defectReason?: string;

  /**
   * 修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  repairOperatorName?: string;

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

