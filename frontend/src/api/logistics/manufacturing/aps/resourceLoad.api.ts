// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/aps
// 文件名称：resourceLoad.api.ts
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
  ApsResourceLoad,
  ApsResourceLoadCreate,
  ApsResourceLoadQuery,
  ApsResourceLoadStatus,
  ApsResourceLoadUpdate
} from '@/types/logistics/manufacturing/aps/resourceLoad.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktApsResourceLoads
 */
const APS_RESOURCE_LOAD_API_BASE = 'TaktApsResourceLoads';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取APS资源负载列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<ApsResourceLoad>>} 分页结果
 */
export function getApsResourceLoadList(queryDto: ApsResourceLoadQuery): Promise<TaktPagedResult<ApsResourceLoad>> {
  return request<TaktPagedResult<ApsResourceLoad>>({
    url: `${APS_RESOURCE_LOAD_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取APS资源负载
 * @param {string} id APS资源负载ID
 * @returns {Promise<ApsResourceLoad>} APS资源负载DTO
 */
export function getApsResourceLoadById(id: string): Promise<ApsResourceLoad> {
  return request<ApsResourceLoad>({
    url: `${APS_RESOURCE_LOAD_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建APS资源负载
 * @param {ApsResourceLoadCreate} dto 创建DTO
 * @returns {Promise<ApsResourceLoad>} APS资源负载DTO
 */
export function createApsResourceLoad(dto: ApsResourceLoadCreate): Promise<ApsResourceLoad> {
  return request<ApsResourceLoad>({
    url: `${APS_RESOURCE_LOAD_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新APS资源负载
 * @param {string} id APS资源负载ID
 * @param {ApsResourceLoadUpdate} dto 更新DTO
 * @returns {Promise<ApsResourceLoad>} APS资源负载DTO
 */
export function updateApsResourceLoad(id: string, dto: ApsResourceLoadUpdate): Promise<ApsResourceLoad> {
  return request<ApsResourceLoad>({
    url: `${APS_RESOURCE_LOAD_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除APS资源负载
 * @param {string} id APS资源负载ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteApsResourceLoadById(id: string): Promise<void> {
  return request({
    url: `${APS_RESOURCE_LOAD_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除APS资源负载
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteApsResourceLoadBatch(ids: string[]): Promise<void> {
  return request({
    url: `${APS_RESOURCE_LOAD_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新APS资源负载状态
 * @param {ApsResourceLoadStatus} dto 状态 DTO
 * @returns {Promise<ApsResourceLoad>} APS资源负载DTO
 */
export function updateApsResourceLoadStatus(dto: ApsResourceLoadStatus): Promise<ApsResourceLoad> {
  return request<ApsResourceLoad>({
    url: `${APS_RESOURCE_LOAD_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取APS资源负载选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getApsResourceLoadOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${APS_RESOURCE_LOAD_API_BASE}/options`,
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
export function getApsResourceLoadTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${APS_RESOURCE_LOAD_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入APS资源负载
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importApsResourceLoad(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${APS_RESOURCE_LOAD_API_BASE}/import`,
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
 * 导出APS资源负载
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportApsResourceLoad(
  query?: ApsResourceLoadQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${APS_RESOURCE_LOAD_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
