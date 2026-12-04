// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：scheduleRule.types.ts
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
 * APS 排程规则（公司+工厂级；供参数设置与高级排程引用）
 * 对应前端 TaktApsScheduleRuleDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ApsScheduleRule
 * @description 对应后端 TaktApsScheduleRuleDto
 */
export interface ApsScheduleRule extends CompanyDtoBase {
  /**
   * ApsScheduleRuleID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  apsScheduleRuleId: string;

  /**
   * 排程规则编码（租户+公司+工厂内业务唯一）
   */
  scheduleRuleCode: string;

  /**
   * 排程规则名称
   */
  scheduleRuleName: string;

  /**
   * 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
   */
  priorityStrategy: number;

  /**
   * 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
   */
  tieBreakStrategy: number;

  /**
   * 优先同工作中心（字典 sys_yes_no；0=否 1=是）
   */
  preferSameWorkCenter: number;

  /**
   * 日负载上限百分比（1～200；默认 100）
   */
  maxDailyLoadPercent: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault: number;

  /**
   * 规则说明
   */
  ruleDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  scheduleRuleStatus: number;

}

/**
 * ApsScheduleRule 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 ApsScheduleRuleQuery
 * @description 对应后端 TaktApsScheduleRuleQueryDto
 */
export interface ApsScheduleRuleQuery extends TaktPagedQuery {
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
   * 排程规则编码（租户+公司+工厂内业务唯一）
   */
  scheduleRuleCode?: string;

  /**
   * 排程规则名称
   */
  scheduleRuleName?: string;

  /**
   * 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
   */
  priorityStrategy?: number;

  /**
   * 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
   */
  tieBreakStrategy?: number;

  /**
   * 优先同工作中心（字典 sys_yes_no；0=否 1=是）
   */
  preferSameWorkCenter?: number;

  /**
   * 日负载上限百分比（1～200；默认 100）
   */
  maxDailyLoadPercent?: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault?: number;

  /**
   * 规则说明
   */
  ruleDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  scheduleRuleStatus?: number;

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
 * 创建ApsScheduleRule DTO
 * 对应前端 ApsScheduleRuleCreate
 * @description 对应后端 TaktApsScheduleRuleCreateDto
 */
export interface ApsScheduleRuleCreate {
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
   * 排程规则编码（租户+公司+工厂内业务唯一）
   */
  scheduleRuleCode: string;

  /**
   * 排程规则名称
   */
  scheduleRuleName: string;

  /**
   * 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
   */
  priorityStrategy: number;

  /**
   * 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
   */
  tieBreakStrategy: number;

  /**
   * 优先同工作中心（字典 sys_yes_no；0=否 1=是）
   */
  preferSameWorkCenter: number;

  /**
   * 日负载上限百分比（1～200；默认 100）
   */
  maxDailyLoadPercent: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault: number;

  /**
   * 规则说明
   */
  ruleDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  scheduleRuleStatus: number;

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
 * 更新ApsScheduleRule DTO
 * 继承 TaktApsScheduleRuleCreateDto，添加 ApsScheduleRuleId 字段
 * 对应前端 ApsScheduleRuleUpdate
 * @description 对应后端 TaktApsScheduleRuleUpdateDto
 */
export interface ApsScheduleRuleUpdate extends ApsScheduleRuleCreate {
  /**
   * ApsScheduleRuleID（标识要更新的实体）
   */
  apsScheduleRuleId: string;

}

/**
 * ApsScheduleRule 状态更新 DTO
 * 对应前端 ApsScheduleRuleStatus
 * @description 对应后端 TaktApsScheduleRuleStatusDto
 */
export interface ApsScheduleRuleStatus {
  /**
   * ApsScheduleRuleID
   */
  apsScheduleRuleId: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  scheduleRuleStatus: number;

}

/**
 * ApsScheduleRule 导入模板行 DTO
 * 对应前端 ApsScheduleRuleTemplate
 * @description 对应后端 TaktApsScheduleRuleTemplateDto
 */
export interface ApsScheduleRuleTemplate {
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
   * 排程规则编码（租户+公司+工厂内业务唯一）
   */
  scheduleRuleCode?: string;

  /**
   * 排程规则名称
   */
  scheduleRuleName?: string;

  /**
   * 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
   */
  priorityStrategy?: number;

  /**
   * 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
   */
  tieBreakStrategy?: number;

  /**
   * 优先同工作中心（字典 sys_yes_no；0=否 1=是）
   */
  preferSameWorkCenter?: number;

  /**
   * 日负载上限百分比（1～200；默认 100）
   */
  maxDailyLoadPercent?: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault?: number;

  /**
   * 规则说明
   */
  ruleDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  scheduleRuleStatus?: number;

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
 * ApsScheduleRule 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 ApsScheduleRuleImport
 * @description 对应后端 TaktApsScheduleRuleImportDto
 */
export interface ApsScheduleRuleImport {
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
   * 排程规则编码（租户+公司+工厂内业务唯一）
   */
  scheduleRuleCode?: string;

  /**
   * 排程规则名称
   */
  scheduleRuleName?: string;

  /**
   * 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
   */
  priorityStrategy?: number;

  /**
   * 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
   */
  tieBreakStrategy?: number;

  /**
   * 优先同工作中心（字典 sys_yes_no；0=否 1=是）
   */
  preferSameWorkCenter?: number;

  /**
   * 日负载上限百分比（1～200；默认 100）
   */
  maxDailyLoadPercent?: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault?: number;

  /**
   * 规则说明
   */
  ruleDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  scheduleRuleStatus?: number;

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
 * ApsScheduleRule 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ApsScheduleRuleExport
 * @description 对应后端 TaktApsScheduleRuleExportDto
 */
export interface ApsScheduleRuleExport {
  /**
   * ApsScheduleRuleID
   */
  apsScheduleRuleId: string;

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
   * 排程规则编码（租户+公司+工厂内业务唯一）
   */
  scheduleRuleCode: string;

  /**
   * 排程规则名称
   */
  scheduleRuleName: string;

  /**
   * 优先级策略（0=交期优先 1=产能优先 2=换型最少 3=先进先出）
   */
  priorityStrategy: number;

  /**
   * 平手打破策略（0=订单号 1=数量大优先 2=数量小优先）
   */
  tieBreakStrategy: number;

  /**
   * 优先同工作中心（字典 sys_yes_no；0=否 1=是）
   */
  preferSameWorkCenter: number;

  /**
   * 日负载上限百分比（1～200；默认 100）
   */
  maxDailyLoadPercent: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault: number;

  /**
   * 规则说明
   */
  ruleDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  scheduleRuleStatus: number;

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

