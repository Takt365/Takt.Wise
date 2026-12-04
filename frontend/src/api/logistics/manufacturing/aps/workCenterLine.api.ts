// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/aps
// 文件名称：workCenterLine.api.ts
// 创建时间：2026-11-26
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
  WorkCenterLine,
  WorkCenterLineCreate,
  WorkCenterLineQuery,
  WorkCenterLineStatus,
  WorkCenterLineUpdate
} from '@/types/logistics/manufacturing/aps/workCenterLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktWorkCenterLines
 */
const WORK_CENTER_LINE_API_BASE = 'TaktWorkCenterLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取工作中心明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<WorkCenterLine>>} 分页结果
 */
export function getWorkCenterLineList(queryDto: WorkCenterLineQuery): Promise<TaktPagedResult<WorkCenterLine>> {
  return request<TaktPagedResult<WorkCenterLine>>({
    url: `${WORK_CENTER_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取工作中心明细
 * @param {string} id 工作中心明细ID
 * @returns {Promise<WorkCenterLine>} 工作中心明细DTO
 */
export function getWorkCenterLineById(id: string): Promise<WorkCenterLine> {
  return request<WorkCenterLine>({
    url: `${WORK_CENTER_LINE_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建工作中心明细
 * @param {WorkCenterLineCreate} dto 创建DTO
 * @returns {Promise<WorkCenterLine>} 工作中心明细DTO
 */
export function createWorkCenterLine(dto: WorkCenterLineCreate): Promise<WorkCenterLine> {
  return request<WorkCenterLine>({
    url: `${WORK_CENTER_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新工作中心明细
 * @param {string} id 工作中心明细ID
 * @param {WorkCenterLineUpdate} dto 更新DTO
 * @returns {Promise<WorkCenterLine>} 工作中心明细DTO
 */
export function updateWorkCenterLine(id: string, dto: WorkCenterLineUpdate): Promise<WorkCenterLine> {
  return request<WorkCenterLine>({
    url: `${WORK_CENTER_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除工作中心明细
 * @param {string} id 工作中心明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteWorkCenterLineById(id: string): Promise<void> {
  return request({
    url: `${WORK_CENTER_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除工作中心明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteWorkCenterLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${WORK_CENTER_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新工作中心明细状态
 * @param {WorkCenterLineStatus} dto 状态 DTO
 * @returns {Promise<WorkCenterLine>} 工作中心明细DTO
 */
export function updateWorkCenterLineStatus(dto: WorkCenterLineStatus): Promise<WorkCenterLine> {
  return request<WorkCenterLine>({
    url: `${WORK_CENTER_LINE_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取工作中心资源选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getWorkCenterLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${WORK_CENTER_LINE_API_BASE}/options`,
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
export function getWorkCenterLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${WORK_CENTER_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入工作中心明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importWorkCenterLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${WORK_CENTER_LINE_API_BASE}/import`,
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
 * 导出工作中心明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportWorkCenterLine(
  query?: WorkCenterLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${WORK_CENTER_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
