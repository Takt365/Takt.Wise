// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/procurement
// 文件名称：purchaseConditionLine.api.ts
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
  PurchaseConditionLine,
  PurchaseConditionLineCreate,
  PurchaseConditionLineObsolete,
  PurchaseConditionLineQuery,
  PurchaseConditionLineUpdate
} from '@/types/logistics/procurement/purchaseConditionLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPurchaseConditionLines
 */
const PURCHASE_CONDITION_ITEM_API_BASE = 'TaktPurchaseConditionLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取采购条件行列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PurchaseConditionLine>>} 分页结果
 */
export function getPurchaseConditionLineList(queryDto: PurchaseConditionLineQuery): Promise<TaktPagedResult<PurchaseConditionLine>> {
  return request<TaktPagedResult<PurchaseConditionLine>>({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取采购条件行
 * @param {string} id 采购条件行ID
 * @returns {Promise<PurchaseConditionLine>} 采购条件行DTO
 */
export function getPurchaseConditionLineById(id: string): Promise<PurchaseConditionLine> {
  return request<PurchaseConditionLine>({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建采购条件行
 * @param {PurchaseConditionLineCreate} dto 创建DTO
 * @returns {Promise<PurchaseConditionLine>} 采购条件行DTO
 */
export function createPurchaseConditionLine(dto: PurchaseConditionLineCreate): Promise<PurchaseConditionLine> {
  return request<PurchaseConditionLine>({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新采购条件行
 * @param {string} id 采购条件行ID
 * @param {PurchaseConditionLineUpdate} dto 更新DTO
 * @returns {Promise<PurchaseConditionLine>} 采购条件行DTO
 */
export function updatePurchaseConditionLine(id: string, dto: PurchaseConditionLineUpdate): Promise<PurchaseConditionLine> {
  return request<PurchaseConditionLine>({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除采购条件行
 * @param {string} id 采购条件行ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseConditionLineById(id: string): Promise<void> {
  return request({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除采购条件行
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseConditionLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新采购条件行作废状态
 * @param {PurchaseConditionLineObsolete} dto 作废 DTO
 * @returns {Promise<PurchaseConditionLine>} 采购条件行DTO
 */
export function updatePurchaseConditionLineObsolete(dto: PurchaseConditionLineObsolete): Promise<PurchaseConditionLine> {
  return request<PurchaseConditionLine>({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取采购条件行选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPurchaseConditionLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/options`,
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
export function getPurchaseConditionLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入采购条件行
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPurchaseConditionLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/import`,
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
 * 导出采购条件行
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPurchaseConditionLine(
  query?: PurchaseConditionLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_CONDITION_ITEM_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
