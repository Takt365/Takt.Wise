// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/human-resource/attendance
// 文件名称：tripHeader.api.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/attendance 模块 API（自动生成，请勿手改路由常量）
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
  TripHeader,
  TripHeaderCreate,
  TripHeaderQuery,
  TripHeaderStatus,
  TripHeaderUpdate
} from '@/types/human-resource/attendance/tripHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktTripHeaders
 */
const TRIP_HEADER_API_BASE = 'TaktTripHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取出差信息列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<TripHeader>>} 分页结果
 */
export function getTripHeaderList(queryDto: TripHeaderQuery): Promise<TaktPagedResult<TripHeader>> {
  return request<TaktPagedResult<TripHeader>>({
    url: `${TRIP_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取出差信息
 * @param {string} id 出差信息ID
 * @returns {Promise<TripHeader>} 出差信息DTO
 */
export function getTripHeaderById(id: string): Promise<TripHeader> {
  return request<TripHeader>({
    url: `${TRIP_HEADER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建出差信息
 * @param {TripHeaderCreate} dto 创建DTO
 * @returns {Promise<TripHeader>} 出差信息DTO
 */
export function createTripHeader(dto: TripHeaderCreate): Promise<TripHeader> {
  return request<TripHeader>({
    url: `${TRIP_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新出差信息
 * @param {string} id 出差信息ID
 * @param {TripHeaderUpdate} dto 更新DTO
 * @returns {Promise<TripHeader>} 出差信息DTO
 */
export function updateTripHeader(id: string, dto: TripHeaderUpdate): Promise<TripHeader> {
  return request<TripHeader>({
    url: `${TRIP_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除出差信息
 * @param {string} id 出差信息ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteTripHeaderById(id: string): Promise<void> {
  return request({
    url: `${TRIP_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除出差信息
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteTripHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${TRIP_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新出差信息状态
 * @param {TripHeaderStatus} dto 状态 DTO
 * @returns {Promise<TripHeader>} 出差信息DTO
 */
export function updateTripHeaderStatus(dto: TripHeaderStatus): Promise<TripHeader> {
  return request<TripHeader>({
    url: `${TRIP_HEADER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取出差信息选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getTripHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${TRIP_HEADER_API_BASE}/options`,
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
export function getTripHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${TRIP_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入出差信息
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importTripHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${TRIP_HEADER_API_BASE}/import`,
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
 * 导出出差信息
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportTripHeader(
  query?: TripHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${TRIP_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
