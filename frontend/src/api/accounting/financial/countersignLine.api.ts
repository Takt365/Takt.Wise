// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/financial
// 文件名称：countersignLine.api.ts
// 创建时间：2026-07-09
// 创建人：Takt365(Auto Generated)
// 功能描述：accounting/financial 模块 API（自动生成，请勿手改路由常量）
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
  CountersignLine,
  CountersignLineCreate,
  CountersignLineObsolete,
  CountersignLineQuery,
  CountersignLineUpdate
} from '@/types/accounting/financial/countersignLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktCountersignLines
 */
const COUNTERSIGN_DETAIL_API_BASE = 'TaktCountersignLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取会签明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<CountersignLine>>} 分页结果
 */
export function getCountersignLineList(queryDto: CountersignLineQuery): Promise<TaktPagedResult<CountersignLine>> {
  return request<TaktPagedResult<CountersignLine>>({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取会签明细
 * @param {string} id 会签明细ID
 * @returns {Promise<CountersignLine>} 会签明细DTO
 */
export function getCountersignLineById(id: string): Promise<CountersignLine> {
  return request<CountersignLine>({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建会签明细
 * @param {CountersignLineCreate} dto 创建DTO
 * @returns {Promise<CountersignLine>} 会签明细DTO
 */
export function createCountersignLine(dto: CountersignLineCreate): Promise<CountersignLine> {
  return request<CountersignLine>({
    url: `${COUNTERSIGN_DETAIL_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新会签明细
 * @param {string} id 会签明细ID
 * @param {CountersignLineUpdate} dto 更新DTO
 * @returns {Promise<CountersignLine>} 会签明细DTO
 */
export function updateCountersignLine(id: string, dto: CountersignLineUpdate): Promise<CountersignLine> {
  return request<CountersignLine>({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除会签明细
 * @param {string} id 会签明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteCountersignLineById(id: string): Promise<void> {
  return request({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除会签明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteCountersignLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新会签明细作废状态
 * @param {CountersignLineObsolete} dto 作废 DTO
 * @returns {Promise<CountersignLine>} 会签明细DTO
 */
export function updateCountersignLineObsolete(dto: CountersignLineObsolete): Promise<CountersignLine> {
  return request<CountersignLine>({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取会签明细选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getCountersignLineOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/options`,
    method: 'get',
    params: {
      
      ...(plant ? { plantCode: plant } : {}),
      ...(kw ? { keyword: kw } : {}),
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
export function getCountersignLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入会签明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importCountersignLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/import`,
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
 * 导出会签明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportCountersignLine(
  query?: CountersignLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${COUNTERSIGN_DETAIL_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
