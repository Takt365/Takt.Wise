// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/materials
// 文件名称：warehouseHeader.api.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/materials 模块 API（自动生成，请勿手改路由常量）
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
  WarehouseHeader,
  WarehouseHeaderCreate,
  WarehouseHeaderQuery,
  WarehouseHeaderSort,
  WarehouseHeaderStatus,
  WarehouseHeaderUpdate
} from '@/types/logistics/materials/warehouseHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktWarehouseHeaders
 */
const WAREHOUSE_HEADER_API_BASE = 'TaktWarehouseHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取仓库主数据列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<WarehouseHeader>>} 分页结果
 */
export function getWarehouseHeaderList(queryDto: WarehouseHeaderQuery): Promise<TaktPagedResult<WarehouseHeader>> {
  return request<TaktPagedResult<WarehouseHeader>>({
    url: `${WAREHOUSE_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取仓库主数据
 * @param {string} id 仓库主数据ID
 * @returns {Promise<WarehouseHeader>} 仓库主数据DTO
 */
export function getWarehouseHeaderById(id: string): Promise<WarehouseHeader> {
  return request<WarehouseHeader>({
    url: `${WAREHOUSE_HEADER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建仓库主数据
 * @param {WarehouseHeaderCreate} dto 创建DTO
 * @returns {Promise<WarehouseHeader>} 仓库主数据DTO
 */
export function createWarehouseHeader(dto: WarehouseHeaderCreate): Promise<WarehouseHeader> {
  return request<WarehouseHeader>({
    url: `${WAREHOUSE_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新仓库主数据
 * @param {string} id 仓库主数据ID
 * @param {WarehouseHeaderUpdate} dto 更新DTO
 * @returns {Promise<WarehouseHeader>} 仓库主数据DTO
 */
export function updateWarehouseHeader(id: string, dto: WarehouseHeaderUpdate): Promise<WarehouseHeader> {
  return request<WarehouseHeader>({
    url: `${WAREHOUSE_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除仓库主数据
 * @param {string} id 仓库主数据ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteWarehouseHeaderById(id: string): Promise<void> {
  return request({
    url: `${WAREHOUSE_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除仓库主数据
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteWarehouseHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${WAREHOUSE_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新仓库主数据状态
 * @param {WarehouseHeaderStatus} dto 状态 DTO
 * @returns {Promise<WarehouseHeader>} 仓库主数据DTO
 */
export function updateWarehouseHeaderStatus(dto: WarehouseHeaderStatus): Promise<WarehouseHeader> {
  return request<WarehouseHeader>({
    url: `${WAREHOUSE_HEADER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新仓库主数据排序
 * @param {WarehouseHeaderSort} dto 排序DTO
 * @returns {Promise<WarehouseHeader>} 仓库主数据DTO
 */
export function updateWarehouseHeaderSort(dto: WarehouseHeaderSort): Promise<WarehouseHeader> {
  return request<WarehouseHeader>({
    url: `${WAREHOUSE_HEADER_API_BASE}/sort`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取仓库主数据选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getWarehouseHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${WAREHOUSE_HEADER_API_BASE}/options`,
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
export function getWarehouseHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${WAREHOUSE_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入仓库主数据
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importWarehouseHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${WAREHOUSE_HEADER_API_BASE}/import`,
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
 * 导出仓库主数据
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportWarehouseHeader(
  query?: WarehouseHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${WAREHOUSE_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
