// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/financial
// 文件名称：inventoryProvisionHeader.api.ts
// 创建时间：2026-11-12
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
  InventoryProvisionHeader,
  InventoryProvisionHeaderCreate,
  InventoryProvisionHeaderQuery,
  InventoryProvisionHeaderStatus,
  InventoryProvisionHeaderUpdate
} from '@/types/accounting/financial/inventoryProvisionHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktInventoryProvisionHeaders
 */
const INVENTORY_PROVISION_HEADER_API_BASE = 'TaktInventoryProvisionHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取存货跌价准备列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<InventoryProvisionHeader>>} 分页结果
 */
export function getInventoryProvisionHeaderList(queryDto: InventoryProvisionHeaderQuery): Promise<TaktPagedResult<InventoryProvisionHeader>> {
  return request<TaktPagedResult<InventoryProvisionHeader>>({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取存货跌价准备
 * @param {string} id 存货跌价准备ID
 * @returns {Promise<InventoryProvisionHeader>} 存货跌价准备DTO
 */
export function getInventoryProvisionHeaderById(id: string): Promise<InventoryProvisionHeader> {
  return request<InventoryProvisionHeader>({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建存货跌价准备
 * @param {InventoryProvisionHeaderCreate} dto 创建DTO
 * @returns {Promise<InventoryProvisionHeader>} 存货跌价准备DTO
 */
export function createInventoryProvisionHeader(dto: InventoryProvisionHeaderCreate): Promise<InventoryProvisionHeader> {
  return request<InventoryProvisionHeader>({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新存货跌价准备
 * @param {string} id 存货跌价准备ID
 * @param {InventoryProvisionHeaderUpdate} dto 更新DTO
 * @returns {Promise<InventoryProvisionHeader>} 存货跌价准备DTO
 */
export function updateInventoryProvisionHeader(id: string, dto: InventoryProvisionHeaderUpdate): Promise<InventoryProvisionHeader> {
  return request<InventoryProvisionHeader>({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除存货跌价准备
 * @param {string} id 存货跌价准备ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteInventoryProvisionHeaderById(id: string): Promise<void> {
  return request({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除存货跌价准备
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteInventoryProvisionHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新存货跌价准备状态
 * @param {InventoryProvisionHeaderStatus} dto 状态 DTO
 * @returns {Promise<InventoryProvisionHeader>} 存货跌价准备DTO
 */
export function updateInventoryProvisionHeaderStatus(dto: InventoryProvisionHeaderStatus): Promise<InventoryProvisionHeader> {
  return request<InventoryProvisionHeader>({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取存货跌价准备选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getInventoryProvisionHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/options`,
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
export function getInventoryProvisionHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入存货跌价准备
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importInventoryProvisionHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/import`,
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
 * 导出存货跌价准备
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportInventoryProvisionHeader(
  query?: InventoryProvisionHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${INVENTORY_PROVISION_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
