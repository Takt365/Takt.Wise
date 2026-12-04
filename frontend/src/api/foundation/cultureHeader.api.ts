// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/foundation
// 文件名称：cultureHeader.api.ts
// 创建时间：2026-08-12
// 创建人：Takt365(Auto Generated)
// 功能描述：foundation 模块 API（自动生成，请勿手改路由常量）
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
  CultureHeader,
  CultureHeaderCreate,
  CultureHeaderQuery,
  CultureHeaderUpdate,
  CultureQuery,
  CultureSort
} from '@/types/foundation/cultureHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktCultureHeaders
 */
const CULTURE_API_BASE = 'TaktCultureHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取区域列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<CultureHeader>>} 分页结果
 */
export function getCultureList(queryDto: CultureQuery): Promise<TaktPagedResult<CultureHeader>> {
  return request<TaktPagedResult<CultureHeader>>({
    url: `${CULTURE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取区域
 * @param {string} id 区域ID
 * @returns {Promise<CultureHeader>} 区域DTO
 */
export function getCultureById(id: string): Promise<CultureHeader> {
  return request<CultureHeader>({
    url: `${CULTURE_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建区域
 * @param {CultureHeaderCreate} dto 创建DTO
 * @returns {Promise<CultureHeader>} 区域DTO
 */
export function createCultureHeader(dto: CultureHeaderCreate): Promise<CultureHeader> {
  return request<CultureHeader>({
    url: `${CULTURE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新区域
 * @param {string} id 区域ID
 * @param {CultureHeaderUpdate} dto 更新DTO
 * @returns {Promise<CultureHeader>} 区域DTO
 */
export function updateCultureHeader(id: string, dto: CultureHeaderUpdate): Promise<CultureHeader> {
  return request<CultureHeader>({
    url: `${CULTURE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除区域
 * @param {string} id 区域ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteCultureById(id: string): Promise<void> {
  return request({
    url: `${CULTURE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除区域
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteCultureBatch(ids: string[]): Promise<void> {
  return request({
    url: `${CULTURE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新区域排序
 * @param {CultureSort} dto 排序DTO
 * @returns {Promise<CultureHeader>} 区域DTO
 */
export function updateCultureSort(dto: CultureSort): Promise<CultureHeader> {
  return request<CultureHeader>({
    url: `${CULTURE_API_BASE}/sort`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取语言切换选项列表（仅启用，TaktSelectOption）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getCultureOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${CULTURE_API_BASE}/options`,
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
export function getCultureTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${CULTURE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入区域
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importCultureHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${CULTURE_API_BASE}/import`,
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
 * 导出区域
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportCultureHeader(
  query?: CultureHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${CULTURE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
