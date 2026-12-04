// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mps
// 文件名称：detail.types.ts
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
 * MPS 明细（公司+工厂级；计划维护行的查询/导出平铺视图数据）
 * 对应前端 TaktMpsDetailDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MpsDetail
 * @description 对应后端 TaktMpsDetailDto
 */
export interface MpsDetail extends CompanyDtoBase {
  /**
   * MpsDetailID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  mpsDetailId: string;

  /**
   * 明细编码（租户+公司+工厂内业务唯一）
   */
  detailCode: string;

  /**
   * MPS 编码
   */
  mpsCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 时间桶开始
   */
  bucketStart: string;

  /**
   * 时间桶结束
   */
  bucketEnd: string;

  /**
   * 毛需求数量
   */
  grossRequirement: number;

  /**
   * 净需求数量
   */
  netRequirement: number;

  /**
   * 计划订单数量
   */
  plannedOrderQuantity: number;

  /**
   * 可承诺量 ATP
   */
  atpQuantity: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
   */
  unitOfMeasure: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  detailStatus: number;

}

/**
 * MpsDetail 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MpsDetailQuery
 * @description 对应后端 TaktMpsDetailQueryDto
 */
export interface MpsDetailQuery extends TaktPagedQuery {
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
   * 明细编码（租户+公司+工厂内业务唯一）
   */
  detailCode?: string;

  /**
   * MPS 编码
   */
  mpsCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 时间桶开始（范围查询-开始）
   */
  bucketStartStart?: string;

  /**
   * 时间桶开始（范围查询-结束）
   */
  bucketStartEnd?: string;

  /**
   * 时间桶结束（范围查询-开始）
   */
  bucketEndStart?: string;

  /**
   * 时间桶结束（范围查询-结束）
   */
  bucketEndEnd?: string;

  /**
   * 毛需求数量
   */
  grossRequirement?: number;

  /**
   * 净需求数量
   */
  netRequirement?: number;

  /**
   * 计划订单数量
   */
  plannedOrderQuantity?: number;

  /**
   * 可承诺量 ATP
   */
  atpQuantity?: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
   */
  unitOfMeasure?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  detailStatus?: number;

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
 * 创建MpsDetail DTO
 * 对应前端 MpsDetailCreate
 * @description 对应后端 TaktMpsDetailCreateDto
 */
export interface MpsDetailCreate {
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
   * 明细编码（租户+公司+工厂内业务唯一）
   */
  detailCode: string;

  /**
   * MPS 编码
   */
  mpsCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 时间桶开始
   */
  bucketStart: string;

  /**
   * 时间桶结束
   */
  bucketEnd: string;

  /**
   * 毛需求数量
   */
  grossRequirement: number;

  /**
   * 净需求数量
   */
  netRequirement: number;

  /**
   * 计划订单数量
   */
  plannedOrderQuantity: number;

  /**
   * 可承诺量 ATP
   */
  atpQuantity: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
   */
  unitOfMeasure: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  detailStatus: number;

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
 * 更新MpsDetail DTO
 * 继承 TaktMpsDetailCreateDto，添加 MpsDetailId 字段
 * 对应前端 MpsDetailUpdate
 * @description 对应后端 TaktMpsDetailUpdateDto
 */
export interface MpsDetailUpdate extends MpsDetailCreate {
  /**
   * MpsDetailID（标识要更新的实体）
   */
  mpsDetailId: string;

}

/**
 * MpsDetail 状态更新 DTO
 * 对应前端 MpsDetailStatus
 * @description 对应后端 TaktMpsDetailStatusDto
 */
export interface MpsDetailStatus {
  /**
   * MpsDetailID
   */
  mpsDetailId: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  detailStatus: number;

}

/**
 * MpsDetail 导入模板行 DTO
 * 对应前端 MpsDetailTemplate
 * @description 对应后端 TaktMpsDetailTemplateDto
 */
export interface MpsDetailTemplate {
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
   * 明细编码（租户+公司+工厂内业务唯一）
   */
  detailCode?: string;

  /**
   * MPS 编码
   */
  mpsCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 时间桶开始
   */
  bucketStart?: string;

  /**
   * 时间桶结束
   */
  bucketEnd?: string;

  /**
   * 毛需求数量
   */
  grossRequirement?: number;

  /**
   * 净需求数量
   */
  netRequirement?: number;

  /**
   * 计划订单数量
   */
  plannedOrderQuantity?: number;

  /**
   * 可承诺量 ATP
   */
  atpQuantity?: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
   */
  unitOfMeasure?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  detailStatus?: number;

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
 * MpsDetail 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MpsDetailImport
 * @description 对应后端 TaktMpsDetailImportDto
 */
export interface MpsDetailImport {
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
   * 明细编码（租户+公司+工厂内业务唯一）
   */
  detailCode?: string;

  /**
   * MPS 编码
   */
  mpsCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 时间桶开始
   */
  bucketStart?: string;

  /**
   * 时间桶结束
   */
  bucketEnd?: string;

  /**
   * 毛需求数量
   */
  grossRequirement?: number;

  /**
   * 净需求数量
   */
  netRequirement?: number;

  /**
   * 计划订单数量
   */
  plannedOrderQuantity?: number;

  /**
   * 可承诺量 ATP
   */
  atpQuantity?: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
   */
  unitOfMeasure?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  detailStatus?: number;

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
 * MpsDetail 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MpsDetailExport
 * @description 对应后端 TaktMpsDetailExportDto
 */
export interface MpsDetailExport {
  /**
   * MpsDetailID
   */
  mpsDetailId: string;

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
   * 明细编码（租户+公司+工厂内业务唯一）
   */
  detailCode: string;

  /**
   * MPS 编码
   */
  mpsCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 时间桶开始
   */
  bucketStart: string;

  /**
   * 时间桶结束
   */
  bucketEnd: string;

  /**
   * 毛需求数量
   */
  grossRequirement: number;

  /**
   * 净需求数量
   */
  netRequirement: number;

  /**
   * 计划订单数量
   */
  plannedOrderQuantity: number;

  /**
   * 可承诺量 ATP
   */
  atpQuantity: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
   */
  unitOfMeasure: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  detailStatus: number;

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

