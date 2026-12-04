// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/procurement
// 文件名称：purchaseRequestLine.api.ts
// 创建时间：2026-09-04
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
  PurchaseRequestLine,
  PurchaseRequestLineCreate,
  PurchaseRequestLineObsolete,
  PurchaseRequestLineQuery,
  PurchaseRequestLineUpdate
} from '@/types/logistics/procurement/purchaseRequestLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPurchaseRequestLines
 */
const PURCHASE_REQUEST_ITEM_API_BASE = 'TaktPurchaseRequestLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取采购申请明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PurchaseRequestLine>>} 分页结果
 */
export function getPurchaseRequestLineList(queryDto: PurchaseRequestLineQuery): Promise<TaktPagedResult<PurchaseRequestLine>> {
  return request<TaktPagedResult<PurchaseRequestLine>>({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取采购申请明细
 * @param {string} id 采购申请明细ID
 * @returns {Promise<PurchaseRequestLine>} 采购申请明细DTO
 */
export function getPurchaseRequestLineById(id: string): Promise<PurchaseRequestLine> {
  return request<PurchaseRequestLine>({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建采购申请明细
 * @param {PurchaseRequestLineCreate} dto 创建DTO
 * @returns {Promise<PurchaseRequestLine>} 采购申请明细DTO
 */
export function createPurchaseRequestLine(dto: PurchaseRequestLineCreate): Promise<PurchaseRequestLine> {
  return request<PurchaseRequestLine>({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新采购申请明细
 * @param {string} id 采购申请明细ID
 * @param {PurchaseRequestLineUpdate} dto 更新DTO
 * @returns {Promise<PurchaseRequestLine>} 采购申请明细DTO
 */
export function updatePurchaseRequestLine(id: string, dto: PurchaseRequestLineUpdate): Promise<PurchaseRequestLine> {
  return request<PurchaseRequestLine>({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除采购申请明细
 * @param {string} id 采购申请明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseRequestLineById(id: string): Promise<void> {
  return request({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除采购申请明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseRequestLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新采购申请明细作废状态
 * @param {PurchaseRequestLineObsolete} dto 作废 DTO
 * @returns {Promise<PurchaseRequestLine>} 采购申请明细DTO
 */
export function updatePurchaseRequestLineObsolete(dto: PurchaseRequestLineObsolete): Promise<PurchaseRequestLine> {
  return request<PurchaseRequestLine>({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取采购申请明细选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPurchaseRequestLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/options`,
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
export function getPurchaseRequestLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入采购申请明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPurchaseRequestLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/import`,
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
 * 导出采购申请明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPurchaseRequestLine(
  query?: PurchaseRequestLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_REQUEST_ITEM_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
