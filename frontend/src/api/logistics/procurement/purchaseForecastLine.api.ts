// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/procurement
// 文件名称：purchaseForecastLine.api.ts
// 创建时间：2026-11-10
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
  PurchaseForecastLine,
  PurchaseForecastLineCreate,
  PurchaseForecastLineObsolete,
  PurchaseForecastLineQuery,
  PurchaseForecastLineUpdate
} from '@/types/logistics/procurement/purchaseForecastLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPurchaseForecastLines
 */
const PURCHASE_FORECAST_LINE_API_BASE = 'TaktPurchaseForecastLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取采购预测明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PurchaseForecastLine>>} 分页结果
 */
export function getPurchaseForecastLineList(queryDto: PurchaseForecastLineQuery): Promise<TaktPagedResult<PurchaseForecastLine>> {
  return request<TaktPagedResult<PurchaseForecastLine>>({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取采购预测明细
 * @param {string} id 采购预测明细ID
 * @returns {Promise<PurchaseForecastLine>} 采购预测明细DTO
 */
export function getPurchaseForecastLineById(id: string): Promise<PurchaseForecastLine> {
  return request<PurchaseForecastLine>({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建采购预测明细
 * @param {PurchaseForecastLineCreate} dto 创建DTO
 * @returns {Promise<PurchaseForecastLine>} 采购预测明细DTO
 */
export function createPurchaseForecastLine(dto: PurchaseForecastLineCreate): Promise<PurchaseForecastLine> {
  return request<PurchaseForecastLine>({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新采购预测明细
 * @param {string} id 采购预测明细ID
 * @param {PurchaseForecastLineUpdate} dto 更新DTO
 * @returns {Promise<PurchaseForecastLine>} 采购预测明细DTO
 */
export function updatePurchaseForecastLine(id: string, dto: PurchaseForecastLineUpdate): Promise<PurchaseForecastLine> {
  return request<PurchaseForecastLine>({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除采购预测明细
 * @param {string} id 采购预测明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseForecastLineById(id: string): Promise<void> {
  return request({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除采购预测明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseForecastLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新采购预测明细作废状态
 * @param {PurchaseForecastLineObsolete} dto 作废 DTO
 * @returns {Promise<PurchaseForecastLine>} 采购预测明细DTO
 */
export function updatePurchaseForecastLineObsolete(dto: PurchaseForecastLineObsolete): Promise<PurchaseForecastLine> {
  return request<PurchaseForecastLine>({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取采购预测明细选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPurchaseForecastLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/options`,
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
export function getPurchaseForecastLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入采购预测明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPurchaseForecastLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/import`,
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
 * 导出采购预测明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPurchaseForecastLine(
  query?: PurchaseForecastLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_FORECAST_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
