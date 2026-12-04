// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mps
// 文件名称：runWizard.types.ts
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
 * MPS 运算向导会话（公司+工厂级；一次 MDS→MPS 运算的参数与结果快照）
 * 对应前端 TaktMpsRunWizardDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MpsRunWizard
 * @description 对应后端 TaktMpsRunWizardDto
 */
export interface MpsRunWizard extends CompanyDtoBase {
  /**
   * MpsRunWizardID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  mpsRunWizardId: string;

  /**
   * 运算会话编码（租户+公司+工厂内业务唯一）
   */
  runWizardCode: string;

  /**
   * 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
   */
  mdsCode?: string;

  /**
   * 生成/目标 MPS 编码
   */
  mpsCode?: string;

  /**
   * 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 计划周期开始
   */
  planPeriodStart?: string;

  /**
   * 计划周期结束
   */
  planPeriodEnd?: string;

  /**
   * 运算时间
   */
  runAt: string;

  /**
   * 耗时毫秒
   */
  elapsedMs: number;

  /**
   * 结果状态（0=草稿 1=运算中 2=成功 3=失败）
   */
  resultStatus: number;

  /**
   * 明细行数
   */
  lineCount: number;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  runWizardStatus: number;

}

/**
 * MpsRunWizard 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MpsRunWizardQuery
 * @description 对应后端 TaktMpsRunWizardQueryDto
 */
export interface MpsRunWizardQuery extends TaktPagedQuery {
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
   * 运算会话编码（租户+公司+工厂内业务唯一）
   */
  runWizardCode?: string;

  /**
   * 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
   */
  mdsCode?: string;

  /**
   * 生成/目标 MPS 编码
   */
  mpsCode?: string;

  /**
   * 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 计划周期开始（范围查询-开始）
   */
  planPeriodStartStart?: string;

  /**
   * 计划周期开始（范围查询-结束）
   */
  planPeriodStartEnd?: string;

  /**
   * 计划周期结束（范围查询-开始）
   */
  planPeriodEndStart?: string;

  /**
   * 计划周期结束（范围查询-结束）
   */
  planPeriodEndEnd?: string;

  /**
   * 运算时间（范围查询-开始）
   */
  runAtStart?: string;

  /**
   * 运算时间（范围查询-结束）
   */
  runAtEnd?: string;

  /**
   * 耗时毫秒
   */
  elapsedMs?: number;

  /**
   * 结果状态（0=草稿 1=运算中 2=成功 3=失败）
   */
  resultStatus?: number;

  /**
   * 明细行数
   */
  lineCount?: number;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  runWizardStatus?: number;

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
 * 创建MpsRunWizard DTO
 * 对应前端 MpsRunWizardCreate
 * @description 对应后端 TaktMpsRunWizardCreateDto
 */
export interface MpsRunWizardCreate {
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
   * 运算会话编码（租户+公司+工厂内业务唯一）
   */
  runWizardCode: string;

  /**
   * 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
   */
  mdsCode?: string;

  /**
   * 生成/目标 MPS 编码
   */
  mpsCode?: string;

  /**
   * 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 计划周期开始
   */
  planPeriodStart?: string;

  /**
   * 计划周期结束
   */
  planPeriodEnd?: string;

  /**
   * 运算时间
   */
  runAt: string;

  /**
   * 耗时毫秒
   */
  elapsedMs: number;

  /**
   * 结果状态（0=草稿 1=运算中 2=成功 3=失败）
   */
  resultStatus: number;

  /**
   * 明细行数
   */
  lineCount: number;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  runWizardStatus: number;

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
 * 更新MpsRunWizard DTO
 * 继承 TaktMpsRunWizardCreateDto，添加 MpsRunWizardId 字段
 * 对应前端 MpsRunWizardUpdate
 * @description 对应后端 TaktMpsRunWizardUpdateDto
 */
export interface MpsRunWizardUpdate extends MpsRunWizardCreate {
  /**
   * MpsRunWizardID（标识要更新的实体）
   */
  mpsRunWizardId: string;

}

/**
 * MpsRunWizard 状态更新 DTO
 * 对应前端 MpsRunWizardStatus
 * @description 对应后端 TaktMpsRunWizardStatusDto
 */
export interface MpsRunWizardStatus {
  /**
   * MpsRunWizardID
   */
  mpsRunWizardId: string;

  /**
   * 结果状态（0=草稿 1=运算中 2=成功 3=失败）
   */
  resultStatus: number;

}

/**
 * MpsRunWizard 导入模板行 DTO
 * 对应前端 MpsRunWizardTemplate
 * @description 对应后端 TaktMpsRunWizardTemplateDto
 */
export interface MpsRunWizardTemplate {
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
   * 运算会话编码（租户+公司+工厂内业务唯一）
   */
  runWizardCode?: string;

  /**
   * 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
   */
  mdsCode?: string;

  /**
   * 生成/目标 MPS 编码
   */
  mpsCode?: string;

  /**
   * 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 计划周期开始
   */
  planPeriodStart?: string;

  /**
   * 计划周期结束
   */
  planPeriodEnd?: string;

  /**
   * 运算时间
   */
  runAt?: string;

  /**
   * 耗时毫秒
   */
  elapsedMs?: number;

  /**
   * 结果状态（0=草稿 1=运算中 2=成功 3=失败）
   */
  resultStatus?: number;

  /**
   * 明细行数
   */
  lineCount?: number;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  runWizardStatus?: number;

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
 * MpsRunWizard 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MpsRunWizardImport
 * @description 对应后端 TaktMpsRunWizardImportDto
 */
export interface MpsRunWizardImport {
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
   * 运算会话编码（租户+公司+工厂内业务唯一）
   */
  runWizardCode?: string;

  /**
   * 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
   */
  mdsCode?: string;

  /**
   * 生成/目标 MPS 编码
   */
  mpsCode?: string;

  /**
   * 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 计划周期开始
   */
  planPeriodStart?: string;

  /**
   * 计划周期结束
   */
  planPeriodEnd?: string;

  /**
   * 运算时间
   */
  runAt?: string;

  /**
   * 耗时毫秒
   */
  elapsedMs?: number;

  /**
   * 结果状态（0=草稿 1=运算中 2=成功 3=失败）
   */
  resultStatus?: number;

  /**
   * 明细行数
   */
  lineCount?: number;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  runWizardStatus?: number;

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
 * MpsRunWizard 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MpsRunWizardExport
 * @description 对应后端 TaktMpsRunWizardExportDto
 */
export interface MpsRunWizardExport {
  /**
   * MpsRunWizardID
   */
  mpsRunWizardId: string;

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
   * 运算会话编码（租户+公司+工厂内业务唯一）
   */
  runWizardCode: string;

  /**
   * 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
   */
  mdsCode?: string;

  /**
   * 生成/目标 MPS 编码
   */
  mpsCode?: string;

  /**
   * 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
   */
  periodSchemeCode?: string;

  /**
   * 计划周期开始
   */
  planPeriodStart?: string;

  /**
   * 计划周期结束
   */
  planPeriodEnd?: string;

  /**
   * 运算时间
   */
  runAt: string;

  /**
   * 耗时毫秒
   */
  elapsedMs: number;

  /**
   * 结果状态（0=草稿 1=运算中 2=成功 3=失败）
   */
  resultStatus: number;

  /**
   * 明细行数
   */
  lineCount: number;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  runWizardStatus: number;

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

