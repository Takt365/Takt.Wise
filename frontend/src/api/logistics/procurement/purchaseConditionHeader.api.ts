// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/procurement
// 文件名称：purchaseConditionHeader.api.ts
// 创建时间：2026-10-30
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/procurement 模块 API（自动生成，请勿手改路由常量）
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
  PurchaseConditionHeader,
  PurchaseConditionHeaderCreate,
  PurchaseConditionHeaderQuery,
  PurchaseConditionHeaderUpdate
} from '@/types/logistics/procurement/purchaseConditionHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPurchaseConditionHeaders
 */
const PURCHASE_CONDITION_API_BASE = 'TaktPurchaseConditionHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取采购条件列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PurchaseConditionHeader>>} 分页结果
 */
export function getPurchaseConditionHeaderList(queryDto: PurchaseConditionHeaderQuery): Promise<TaktPagedResult<PurchaseConditionHeader>> {
  return request<TaktPagedResult<PurchaseConditionHeader>>({
    url: `${PURCHASE_CONDITION_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取采购条件
 * @param {string} id 采购条件ID
 * @returns {Promise<PurchaseConditionHeader>} 采购条件DTO
 */
export function getPurchaseConditionHeaderById(id: string): Promise<PurchaseConditionHeader> {
  return request<PurchaseConditionHeader>({
    url: `${PURCHASE_CONDITION_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建采购条件
 * @param {PurchaseConditionHeaderCreate} dto 创建DTO
 * @returns {Promise<PurchaseConditionHeader>} 采购条件DTO
 */
export function createPurchaseConditionHeader(dto: PurchaseConditionHeaderCreate): Promise<PurchaseConditionHeader> {
  return request<PurchaseConditionHeader>({
    url: `${PURCHASE_CONDITION_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新采购条件
 * @param {string} id 采购条件ID
 * @param {PurchaseConditionHeaderUpdate} dto 更新DTO
 * @returns {Promise<PurchaseConditionHeader>} 采购条件DTO
 */
export function updatePurchaseConditionHeader(id: string, dto: PurchaseConditionHeaderUpdate): Promise<PurchaseConditionHeader> {
  return request<PurchaseConditionHeader>({
    url: `${PURCHASE_CONDITION_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除采购条件
 * @param {string} id 采购条件ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseConditionHeaderById(id: string): Promise<void> {
  return request({
    url: `${PURCHASE_CONDITION_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除采购条件
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseConditionHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PURCHASE_CONDITION_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取采购价格选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPurchaseConditionHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PURCHASE_CONDITION_API_BASE}/options`,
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
export function getPurchaseConditionHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_CONDITION_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入采购条件
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPurchaseConditionHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PURCHASE_CONDITION_API_BASE}/import`,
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
 * 导出采购条件
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPurchaseConditionHeader(
  query?: PurchaseConditionHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_CONDITION_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
