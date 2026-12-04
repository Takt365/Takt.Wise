// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/output
// 文件名称：assyOutputLine.api.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/output 模块 API（自动生成，请勿手改路由常量）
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
  AssyOutputLine,
  AssyOutputLineCreate,
  AssyOutputLineObsolete,
  AssyOutputLineQuery,
  AssyOutputLineUpdate
} from '@/types/logistics/manufacturing/output/assyOutputLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktAssyOutputLines
 */
const ASSY_OUTPUT_LINE_API_BASE = 'TaktAssyOutputLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取组立日报明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<AssyOutputLine>>} 分页结果
 */
export function getAssyOutputLineList(queryDto: AssyOutputLineQuery): Promise<TaktPagedResult<AssyOutputLine>> {
  return request<TaktPagedResult<AssyOutputLine>>({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取组立日报明细
 * @param {string} id 组立日报明细ID
 * @returns {Promise<AssyOutputLine>} 组立日报明细DTO
 */
export function getAssyOutputLineById(id: string): Promise<AssyOutputLine> {
  return request<AssyOutputLine>({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建组立日报明细
 * @param {AssyOutputLineCreate} dto 创建DTO
 * @returns {Promise<AssyOutputLine>} 组立日报明细DTO
 */
export function createAssyOutputLine(dto: AssyOutputLineCreate): Promise<AssyOutputLine> {
  return request<AssyOutputLine>({
    url: `${ASSY_OUTPUT_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新组立日报明细
 * @param {string} id 组立日报明细ID
 * @param {AssyOutputLineUpdate} dto 更新DTO
 * @returns {Promise<AssyOutputLine>} 组立日报明细DTO
 */
export function updateAssyOutputLine(id: string, dto: AssyOutputLineUpdate): Promise<AssyOutputLine> {
  return request<AssyOutputLine>({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除组立日报明细
 * @param {string} id 组立日报明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteAssyOutputLineById(id: string): Promise<void> {
  return request({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除组立日报明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteAssyOutputLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新组立日报明细作废状态
 * @param {AssyOutputLineObsolete} dto 作废 DTO
 * @returns {Promise<AssyOutputLine>} 组立日报明细DTO
 */
export function updateAssyOutputLineObsolete(dto: AssyOutputLineObsolete): Promise<AssyOutputLine> {
  return request<AssyOutputLine>({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取组立日报明细选项列表
 * @param {string} plantCode plantCode
 * @param {string} keyword keyword
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getAssyOutputLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/options`,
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
export function getAssyOutputLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入组立日报明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importAssyOutputLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/import`,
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
 * 导出组立日报明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportAssyOutputLine(
  query?: AssyOutputLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${ASSY_OUTPUT_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
