// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：parameter.types.ts
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/aps 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * APS 参数设置（公司+工厂级；供高级排程默认加载）
 * 对应前端 TaktApsParameterDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ApsParameter
 * @description 对应后端 TaktApsParameterDto
 */
export interface ApsParameter extends CompanyDtoBase {
  /**
   * ApsParameterID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  apsParameterId: string;

  /**
   * 参数编码（租户+公司+工厂内业务唯一）
   */
  parameterCode: string;

  /**
   * 参数名称
   */
  parameterName: string;

  /**
   * 默认展望天数（1～365；默认 14）
   */
  defaultHorizonDays: number;

  /**
   * 允许资源过载（字典 sys_yes_no；0=否 1=是）
   */
  allowOverload: number;

  /**
   * 考虑换型时间（字典 sys_yes_no；0=否 1=是）
   */
  considerChangeover: number;

  /**
   * 正向排程（字典 sys_yes_no；1=正向 0=逆向）
   */
  forwardScheduling: number;

  /**
   * 单订单最大拆分数（1～99；默认 10）
   */
  maxSplitCount: number;

  /**
   * 默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）
   */
  scheduleRuleCode?: string;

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
 * ApsParameter 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 ApsParameterQuery
 * @description 对应后端 TaktApsParameterQueryDto
 */
export interface ApsParameterQuery extends TaktPagedQuery {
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
   * 默认展望天数（1～365；默认 14）
   */
  defaultHorizonDays?: number;

  /**
   * 允许资源过载（字典 sys_yes_no；0=否 1=是）
   */
  allowOverload?: number;

  /**
   * 考虑换型时间（字典 sys_yes_no；0=否 1=是）
   */
  considerChangeover?: number;

  /**
   * 正向排程（字典 sys_yes_no；1=正向 0=逆向）
   */
  forwardScheduling?: number;

  /**
   * 单订单最大拆分数（1～99；默认 10）
   */
  maxSplitCount?: number;

  /**
   * 默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）
   */
  scheduleRuleCode?: string;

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
 * 创建ApsParameter DTO
 * 对应前端 ApsParameterCreate
 * @description 对应后端 TaktApsParameterCreateDto
 */
export interface ApsParameterCreate {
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
   * 默认展望天数（1～365；默认 14）
   */
  defaultHorizonDays: number;

  /**
   * 允许资源过载（字典 sys_yes_no；0=否 1=是）
   */
  allowOverload: number;

  /**
   * 考虑换型时间（字典 sys_yes_no；0=否 1=是）
   */
  considerChangeover: number;

  /**
   * 正向排程（字典 sys_yes_no；1=正向 0=逆向）
   */
  forwardScheduling: number;

  /**
   * 单订单最大拆分数（1～99；默认 10）
   */
  maxSplitCount: number;

  /**
   * 默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）
   */
  scheduleRuleCode?: string;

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
 * 更新ApsParameter DTO
 * 继承 TaktApsParameterCreateDto，添加 ApsParameterId 字段
 * 对应前端 ApsParameterUpdate
 * @description 对应后端 TaktApsParameterUpdateDto
 */
export interface ApsParameterUpdate extends ApsParameterCreate {
  /**
   * ApsParameterID（标识要更新的实体）
   */
  apsParameterId: string;

}

/**
 * ApsParameter 状态更新 DTO
 * 对应前端 ApsParameterStatus
 * @description 对应后端 TaktApsParameterStatusDto
 */
export interface ApsParameterStatus {
  /**
   * ApsParameterID
   */
  apsParameterId: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  parameterStatus: number;

}

/**
 * ApsParameter 导入模板行 DTO
 * 对应前端 ApsParameterTemplate
 * @description 对应后端 TaktApsParameterTemplateDto
 */
export interface ApsParameterTemplate {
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
   * 默认展望天数（1～365；默认 14）
   */
  defaultHorizonDays?: number;

  /**
   * 允许资源过载（字典 sys_yes_no；0=否 1=是）
   */
  allowOverload?: number;

  /**
   * 考虑换型时间（字典 sys_yes_no；0=否 1=是）
   */
  considerChangeover?: number;

  /**
   * 正向排程（字典 sys_yes_no；1=正向 0=逆向）
   */
  forwardScheduling?: number;

  /**
   * 单订单最大拆分数（1～99；默认 10）
   */
  maxSplitCount?: number;

  /**
   * 默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）
   */
  scheduleRuleCode?: string;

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
 * ApsParameter 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 ApsParameterImport
 * @description 对应后端 TaktApsParameterImportDto
 */
export interface ApsParameterImport {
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
   * 默认展望天数（1～365；默认 14）
   */
  defaultHorizonDays?: number;

  /**
   * 允许资源过载（字典 sys_yes_no；0=否 1=是）
   */
  allowOverload?: number;

  /**
   * 考虑换型时间（字典 sys_yes_no；0=否 1=是）
   */
  considerChangeover?: number;

  /**
   * 正向排程（字典 sys_yes_no；1=正向 0=逆向）
   */
  forwardScheduling?: number;

  /**
   * 单订单最大拆分数（1～99；默认 10）
   */
  maxSplitCount?: number;

  /**
   * 默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）
   */
  scheduleRuleCode?: string;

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
 * ApsParameter 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ApsParameterExport
 * @description 对应后端 TaktApsParameterExportDto
 */
export interface ApsParameterExport {
  /**
   * ApsParameterID
   */
  apsParameterId: string;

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
   * 默认展望天数（1～365；默认 14）
   */
  defaultHorizonDays: number;

  /**
   * 允许资源过载（字典 sys_yes_no；0=否 1=是）
   */
  allowOverload: number;

  /**
   * 考虑换型时间（字典 sys_yes_no；0=否 1=是）
   */
  considerChangeover: number;

  /**
   * 正向排程（字典 sys_yes_no；1=正向 0=逆向）
   */
  forwardScheduling: number;

  /**
   * 单订单最大拆分数（1～99；默认 10）
   */
  maxSplitCount: number;

  /**
   * 默认排程规则编码（选项 TaktApsScheduleRules/options；DictValue=ScheduleRuleCode）
   */
  scheduleRuleCode?: string;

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

