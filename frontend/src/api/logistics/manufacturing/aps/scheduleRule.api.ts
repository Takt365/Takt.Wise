// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/aps
// 文件名称：scheduleRule.api.ts
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/aps 模块 API（自动生成，请勿手改路由常量）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request';
import type {
  TaktPagedResult,
  TaktSelectOption
} from '@/types/common.types';
import type {
  ApsScheduleRule,
  ApsScheduleRuleCreate,
  ApsScheduleRuleQuery,
  ApsScheduleRuleStatus,
  ApsScheduleRuleUpdate
} from '@/types/logistics/manufacturing/aps/scheduleRule.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktApsScheduleRules
 */
const APS_SCHEDULE_RULE_API_BASE = 'TaktApsScheduleRules';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取APS排程规则列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<ApsScheduleRule>>} 分页结果
 */
export function getApsScheduleRuleList(queryDto: ApsScheduleRuleQuery): Promise<TaktPagedResult<ApsScheduleRule>> {
  return request<TaktPagedResult<ApsScheduleRule>>({
    url: `${APS_SCHEDULE_RULE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取APS排程规则
 * @param {string} id APS排程规则ID
 * @returns {Promise<ApsScheduleRule>} APS排程规则DTO
 */
export function getApsScheduleRuleById(id: string): Promise<ApsScheduleRule> {
  return request<ApsScheduleRule>({
    url: `${APS_SCHEDULE_RULE_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建APS排程规则
 * @param {ApsScheduleRuleCreate} dto 创建DTO
 * @returns {Promise<ApsScheduleRule>} APS排程规则DTO
 */
export function createApsScheduleRule(dto: ApsScheduleRuleCreate): Promise<ApsScheduleRule> {
  return request<ApsScheduleRule>({
    url: `${APS_SCHEDULE_RULE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新APS排程规则
 * @param {string} id APS排程规则ID
 * @param {ApsScheduleRuleUpdate} dto 更新DTO
 * @returns {Promise<ApsScheduleRule>} APS排程规则DTO
 */
export function updateApsScheduleRule(id: string, dto: ApsScheduleRuleUpdate): Promise<ApsScheduleRule> {
  return request<ApsScheduleRule>({
    url: `${APS_SCHEDULE_RULE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除APS排程规则
 * @param {string} id APS排程规则ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteApsScheduleRuleById(id: string): Promise<void> {
  return request({
    url: `${APS_SCHEDULE_RULE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除APS排程规则
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteApsScheduleRuleBatch(ids: string[]): Promise<void> {
  return request({
    url: `${APS_SCHEDULE_RULE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新APS排程规则状态
 * @param {ApsScheduleRuleStatus} dto 状态 DTO
 * @returns {Promise<ApsScheduleRule>} APS排程规则DTO
 */
export function updateApsScheduleRuleStatus(dto: ApsScheduleRuleStatus): Promise<ApsScheduleRule> {
  return request<ApsScheduleRule>({
    url: `${APS_SCHEDULE_RULE_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取APS排程规则选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getApsScheduleRuleOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${APS_SCHEDULE_RULE_API_BASE}/options`,
    method: 'get',
    params: {
      plantCode,
      keyword
    },
  });
}

// ========================================
// 导入导出
// ========================================

/**
 * 获取导入模板
 * @param {string} sheetName sheetName
 * @param {string} templateName templateName
 * @returns {Promise<Blob>} Excel文件
 */
export function getApsScheduleRuleTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${APS_SCHEDULE_RULE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入APS排程规则
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importApsScheduleRule(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${APS_SCHEDULE_RULE_API_BASE}/import`,
    method: 'post',
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
    params: {
      sheetName
    },
  });
}

/**
 * 导出APS排程规则
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportApsScheduleRule(
  query?: ApsScheduleRuleQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${APS_SCHEDULE_RULE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
