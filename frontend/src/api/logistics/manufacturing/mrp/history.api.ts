// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/mrp
// 文件名称：history.api.ts
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mrp 模块 API（自动生成，请勿手改路由常量）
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
  MrpHistory,
  MrpHistoryCreate,
  MrpHistoryQuery,
  MrpHistoryStatus,
  MrpHistoryUpdate
} from '@/types/logistics/manufacturing/mrp/history.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMrpHistories
 */
const MRP_HISTORY_API_BASE = 'TaktMrpHistories';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取MRP历史记录列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MrpHistory>>} 分页结果
 */
export function getMrpHistoryList(queryDto: MrpHistoryQuery): Promise<TaktPagedResult<MrpHistory>> {
  return request<TaktPagedResult<MrpHistory>>({
    url: `${MRP_HISTORY_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取MRP历史记录
 * @param {string} id MRP历史记录ID
 * @returns {Promise<MrpHistory>} MRP历史记录DTO
 */
export function getMrpHistoryById(id: string): Promise<MrpHistory> {
  return request<MrpHistory>({
    url: `${MRP_HISTORY_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建MRP历史记录
 * @param {MrpHistoryCreate} dto 创建DTO
 * @returns {Promise<MrpHistory>} MRP历史记录DTO
 */
export function createMrpHistory(dto: MrpHistoryCreate): Promise<MrpHistory> {
  return request<MrpHistory>({
    url: `${MRP_HISTORY_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新MRP历史记录
 * @param {string} id MRP历史记录ID
 * @param {MrpHistoryUpdate} dto 更新DTO
 * @returns {Promise<MrpHistory>} MRP历史记录DTO
 */
export function updateMrpHistory(id: string, dto: MrpHistoryUpdate): Promise<MrpHistory> {
  return request<MrpHistory>({
    url: `${MRP_HISTORY_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除MRP历史记录
 * @param {string} id MRP历史记录ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMrpHistoryById(id: string): Promise<void> {
  return request({
    url: `${MRP_HISTORY_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除MRP历史记录
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMrpHistoryBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MRP_HISTORY_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新MRP历史记录状态
 * @param {MrpHistoryStatus} dto 状态 DTO
 * @returns {Promise<MrpHistory>} MRP历史记录DTO
 */
export function updateMrpHistoryStatus(dto: MrpHistoryStatus): Promise<MrpHistory> {
  return request<MrpHistory>({
    url: `${MRP_HISTORY_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取MRP历史记录选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMrpHistoryOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MRP_HISTORY_API_BASE}/options`,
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
export function getMrpHistoryTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MRP_HISTORY_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入MRP历史记录
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMrpHistory(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MRP_HISTORY_API_BASE}/import`,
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
 * 导出MRP历史记录
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMrpHistory(
  query?: MrpHistoryQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MRP_HISTORY_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
