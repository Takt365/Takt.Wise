// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/procurement
// 文件名称：purchaseRequestHeader.api.ts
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
  PurchaseRequestHeader,
  PurchaseRequestHeaderCreate,
  PurchaseRequestHeaderQuery,
  PurchaseRequestHeaderStatus,
  PurchaseRequestHeaderUpdate
} from '@/types/logistics/procurement/purchaseRequestHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPurchaseRequestHeaders
 */
const PURCHASE_REQUEST_API_BASE = 'TaktPurchaseRequestHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取采购申请列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PurchaseRequestHeader>>} 分页结果
 */
export function getPurchaseRequestHeaderList(queryDto: PurchaseRequestHeaderQuery): Promise<TaktPagedResult<PurchaseRequestHeader>> {
  return request<TaktPagedResult<PurchaseRequestHeader>>({
    url: `${PURCHASE_REQUEST_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取采购申请
 * @param {string} id 采购申请ID
 * @returns {Promise<PurchaseRequestHeader>} 采购申请DTO
 */
export function getPurchaseRequestHeaderById(id: string): Promise<PurchaseRequestHeader> {
  return request<PurchaseRequestHeader>({
    url: `${PURCHASE_REQUEST_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建采购申请
 * @param {PurchaseRequestHeaderCreate} dto 创建DTO
 * @returns {Promise<PurchaseRequestHeader>} 采购申请DTO
 */
export function createPurchaseRequestHeader(dto: PurchaseRequestHeaderCreate): Promise<PurchaseRequestHeader> {
  return request<PurchaseRequestHeader>({
    url: `${PURCHASE_REQUEST_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新采购申请
 * @param {string} id 采购申请ID
 * @param {PurchaseRequestHeaderUpdate} dto 更新DTO
 * @returns {Promise<PurchaseRequestHeader>} 采购申请DTO
 */
export function updatePurchaseRequestHeader(id: string, dto: PurchaseRequestHeaderUpdate): Promise<PurchaseRequestHeader> {
  return request<PurchaseRequestHeader>({
    url: `${PURCHASE_REQUEST_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除采购申请
 * @param {string} id 采购申请ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseRequestHeaderById(id: string): Promise<void> {
  return request({
    url: `${PURCHASE_REQUEST_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除采购申请
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseRequestHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PURCHASE_REQUEST_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新采购申请状态
 * @param {PurchaseRequestHeaderStatus} dto 状态 DTO
 * @returns {Promise<PurchaseRequestHeader>} 采购申请DTO
 */
export function updatePurchaseRequestHeaderStatus(dto: PurchaseRequestHeaderStatus): Promise<PurchaseRequestHeader> {
  return request<PurchaseRequestHeader>({
    url: `${PURCHASE_REQUEST_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取采购申请选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPurchaseRequestHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PURCHASE_REQUEST_API_BASE}/options`,
    method: 'get',
    params: {
      plantCode,
      keyword
    },
  });
}

/**
 * 采购申请金额计算入参
 */
export interface PurchaseRequestRoundingRequest {
  /** 税码。为空时按 purchaseRequestHeaderId 读取主表税码 */
  taxCode?: string
  /** 采购申请主键 */
  purchaseRequestHeaderId?: string
  /** 明细数量、单价、价格单位 */
  lines: Array<{
    requestQuantity: number
    purchasePerUnit: number
    purchaseRequestUnitPrice: number
    isObsolete?: number
  }>
}

/**
 * 采购申请金额计算结果
 */
export interface PurchaseRequestRoundingResult {
  /** 申请总数量 */
  totalQuantity: number
  /** 申请总金额 */
  totalAmount: number
  /** 税费总金额 */
  taxAmount: number
  /** 明细金额，顺序与入参一致 */
  lines: Array<{
    untaxedAmount: number
    taxAmount: number
    taxIncludedAmount: number
    requestAmount: number
  }>
}

/**
 * 计算采购申请总数量、总金额、税费总金额及明细金额
 * @param {PurchaseRequestRoundingRequest} dto 税码与明细数量、单价、价格单位
 * @returns {Promise<PurchaseRequestRoundingResult>} 计算结果
 */
export function calculatePurchaseRequestRounding(dto: PurchaseRequestRoundingRequest): Promise<PurchaseRequestRoundingResult> {
  return request<PurchaseRequestRoundingResult>({
    url: 'TaktProcurements/purchase-request',
    method: 'post',
    data: dto,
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
export function getPurchaseRequestHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_REQUEST_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入采购申请
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPurchaseRequestHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PURCHASE_REQUEST_API_BASE}/import`,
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
 * 导出采购申请
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPurchaseRequestHeader(
  query?: PurchaseRequestHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_REQUEST_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
