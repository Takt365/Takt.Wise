// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mps
// 文件名称：parameter.types.ts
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
 * MPS 参数设置（公司+工厂级；供运算向导与计划维护默认加载）
 * 对应前端 TaktMpsParameterDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MpsParameter
 * @description 对应后端 TaktMpsParameterDto
 */
export interface MpsParameter extends CompanyDtoBase {
  /**
   * MpsParameterID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  mpsParameterId: string;

  /**
   * 参数编码（租户+公司+工厂内业务唯一）
   */
  parameterCode: string;

  /**
   * 参数名称
   */
  parameterName: string;

  /**
   * 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
   */
  defaultBucketType: number;

  /**
   * 默认展望期桶数（1～120；默认 12）
   */
  defaultHorizonPeriods: number;

  /**
   * 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
   */
  considerAtp: number;

  /**
   * 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
   */
  considerRoughCutCapacity: number;

  /**
   * 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
   */
  isDefault: number;

  /**
   * 参数说明
   */
  parameterDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  parameterStatus: number;

}

/**
 * MpsParameter 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MpsParameterQuery
 * @description 对应后端 TaktMpsParameterQueryDto
 */
export interface MpsParameterQuery extends TaktPagedQuery {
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
   * 参数编码（租户+公司+工厂内业务唯一）
   */
  parameterCode?: string;

  /**
   * 参数名称
   */
  parameterName?: string;

  /**
   * 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
   */
  defaultBucketType?: number;

  /**
   * 默认展望期桶数（1～120；默认 12）
   */
  defaultHorizonPeriods?: number;

  /**
   * 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
   */
  considerAtp?: number;

  /**
   * 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
   */
  considerRoughCutCapacity?: number;

  /**
   * 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
   */
  isDefault?: number;

  /**
   * 参数说明
   */
  parameterDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  parameterStatus?: number;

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
 * 创建MpsParameter DTO
 * 对应前端 MpsParameterCreate
 * @description 对应后端 TaktMpsParameterCreateDto
 */
export interface MpsParameterCreate {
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
   * 参数编码（租户+公司+工厂内业务唯一）
   */
  parameterCode: string;

  /**
   * 参数名称
   */
  parameterName: string;

  /**
   * 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
   */
  defaultBucketType: number;

  /**
   * 默认展望期桶数（1～120；默认 12）
   */
  defaultHorizonPeriods: number;

  /**
   * 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
   */
  considerAtp: number;

  /**
   * 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
   */
  considerRoughCutCapacity: number;

  /**
   * 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
   */
  isDefault: number;

  /**
   * 参数说明
   */
  parameterDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  parameterStatus: number;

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
 * 更新MpsParameter DTO
 * 继承 TaktMpsParameterCreateDto，添加 MpsParameterId 字段
 * 对应前端 MpsParameterUpdate
 * @description 对应后端 TaktMpsParameterUpdateDto
 */
export interface MpsParameterUpdate extends MpsParameterCreate {
  /**
   * MpsParameterID（标识要更新的实体）
   */
  mpsParameterId: string;

}

/**
 * MpsParameter 状态更新 DTO
 * 对应前端 MpsParameterStatus
 * @description 对应后端 TaktMpsParameterStatusDto
 */
export interface MpsParameterStatus {
  /**
   * MpsParameterID
   */
  mpsParameterId: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  parameterStatus: number;

}

/**
 * MpsParameter 导入模板行 DTO
 * 对应前端 MpsParameterTemplate
 * @description 对应后端 TaktMpsParameterTemplateDto
 */
export interface MpsParameterTemplate {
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
   * 参数编码（租户+公司+工厂内业务唯一）
   */
  parameterCode?: string;

  /**
   * 参数名称
   */
  parameterName?: string;

  /**
   * 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
   */
  defaultBucketType?: number;

  /**
   * 默认展望期桶数（1～120；默认 12）
   */
  defaultHorizonPeriods?: number;

  /**
   * 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
   */
  considerAtp?: number;

  /**
   * 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
   */
  considerRoughCutCapacity?: number;

  /**
   * 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
   */
  isDefault?: number;

  /**
   * 参数说明
   */
  parameterDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  parameterStatus?: number;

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
 * MpsParameter 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MpsParameterImport
 * @description 对应后端 TaktMpsParameterImportDto
 */
export interface MpsParameterImport {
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
   * 参数编码（租户+公司+工厂内业务唯一）
   */
  parameterCode?: string;

  /**
   * 参数名称
   */
  parameterName?: string;

  /**
   * 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
   */
  defaultBucketType?: number;

  /**
   * 默认展望期桶数（1～120；默认 12）
   */
  defaultHorizonPeriods?: number;

  /**
   * 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
   */
  considerAtp?: number;

  /**
   * 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
   */
  considerRoughCutCapacity?: number;

  /**
   * 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
   */
  isDefault?: number;

  /**
   * 参数说明
   */
  parameterDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  parameterStatus?: number;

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
 * MpsParameter 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MpsParameterExport
 * @description 对应后端 TaktMpsParameterExportDto
 */
export interface MpsParameterExport {
  /**
   * MpsParameterID
   */
  mpsParameterId: string;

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
   * 参数编码（租户+公司+工厂内业务唯一）
   */
  parameterCode: string;

  /**
   * 参数名称
   */
  parameterName: string;

  /**
   * 默认时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 对齐）
   */
  defaultBucketType: number;

  /**
   * 默认展望期桶数（1～120；默认 12）
   */
  defaultHorizonPeriods: number;

  /**
   * 计算可承诺量 ATP（字典 sys_yes_no；0=否 1=是）
   */
  considerAtp: number;

  /**
   * 执行粗能力校验（字典 sys_yes_no；0=否 1=是）
   */
  considerRoughCutCapacity: number;

  /**
   * 默认周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是；同工厂仅允许一条默认）
   */
  isDefault: number;

  /**
   * 参数说明
   */
  parameterDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  parameterStatus: number;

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

