// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/financial
// 文件名称：purchaseSalesInventory.api.ts
// 创建时间：2026-11-10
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
  PurchaseSalesInventory,
  PurchaseSalesInventoryCreate,
  PurchaseSalesInventoryQuery,
  PurchaseSalesInventorySort,
  PurchaseSalesInventoryStatus,
  PurchaseSalesInventoryUpdate
} from '@/types/accounting/financial/purchaseSalesInventory.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPurchaseSalesInventories
 */
const PURCHASE_SALES_INVENTORY_API_BASE = 'TaktPurchaseSalesInventories';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取进销存列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PurchaseSalesInventory>>} 分页结果
 */
export function getPurchaseSalesInventoryList(queryDto: PurchaseSalesInventoryQuery): Promise<TaktPagedResult<PurchaseSalesInventory>> {
  return request<TaktPagedResult<PurchaseSalesInventory>>({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取进销存
 * @param {string} id 进销存ID
 * @returns {Promise<PurchaseSalesInventory>} 进销存DTO
 */
export function getPurchaseSalesInventoryById(id: string): Promise<PurchaseSalesInventory> {
  return request<PurchaseSalesInventory>({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建进销存
 * @param {PurchaseSalesInventoryCreate} dto 创建DTO
 * @returns {Promise<PurchaseSalesInventory>} 进销存DTO
 */
export function createPurchaseSalesInventory(dto: PurchaseSalesInventoryCreate): Promise<PurchaseSalesInventory> {
  return request<PurchaseSalesInventory>({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新进销存
 * @param {string} id 进销存ID
 * @param {PurchaseSalesInventoryUpdate} dto 更新DTO
 * @returns {Promise<PurchaseSalesInventory>} 进销存DTO
 */
export function updatePurchaseSalesInventory(id: string, dto: PurchaseSalesInventoryUpdate): Promise<PurchaseSalesInventory> {
  return request<PurchaseSalesInventory>({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除进销存
 * @param {string} id 进销存ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseSalesInventoryById(id: string): Promise<void> {
  return request({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除进销存
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseSalesInventoryBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新进销存状态
 * @param {PurchaseSalesInventoryStatus} dto 状态 DTO
 * @returns {Promise<PurchaseSalesInventory>} 进销存DTO
 */
export function updatePurchaseSalesInventoryStatus(dto: PurchaseSalesInventoryStatus): Promise<PurchaseSalesInventory> {
  return request<PurchaseSalesInventory>({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新进销存排序
 * @param {PurchaseSalesInventorySort} dto 排序DTO
 * @returns {Promise<PurchaseSalesInventory>} 进销存DTO
 */
export function updatePurchaseSalesInventorySort(dto: PurchaseSalesInventorySort): Promise<PurchaseSalesInventory> {
  return request<PurchaseSalesInventory>({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/sort`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取进销存选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPurchaseSalesInventoryOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/options`,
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
export function getPurchaseSalesInventoryTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入进销存
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPurchaseSalesInventory(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/import`,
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
 * 导出进销存
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPurchaseSalesInventory(
  query?: PurchaseSalesInventoryQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_SALES_INVENTORY_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
