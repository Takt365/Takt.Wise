// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/procurement
// 文件名称：purchaseInquiryHeader.api.ts
// 创建时间：2026-11-12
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
  PurchaseInquiryHeader,
  PurchaseInquiryHeaderCreate,
  PurchaseInquiryHeaderQuery,
  PurchaseInquiryHeaderStatus,
  PurchaseInquiryHeaderUpdate
} from '@/types/logistics/procurement/purchaseInquiryHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPurchaseInquiryHeaders
 */
const PURCHASE_INQUIRY_HEADER_API_BASE = 'TaktPurchaseInquiryHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取采购询价列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PurchaseInquiryHeader>>} 分页结果
 */
export function getPurchaseInquiryHeaderList(queryDto: PurchaseInquiryHeaderQuery): Promise<TaktPagedResult<PurchaseInquiryHeader>> {
  return request<TaktPagedResult<PurchaseInquiryHeader>>({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取采购询价
 * @param {string} id 采购询价ID
 * @returns {Promise<PurchaseInquiryHeader>} 采购询价DTO
 */
export function getPurchaseInquiryHeaderById(id: string): Promise<PurchaseInquiryHeader> {
  return request<PurchaseInquiryHeader>({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建采购询价
 * @param {PurchaseInquiryHeaderCreate} dto 创建DTO
 * @returns {Promise<PurchaseInquiryHeader>} 采购询价DTO
 */
export function createPurchaseInquiryHeader(dto: PurchaseInquiryHeaderCreate): Promise<PurchaseInquiryHeader> {
  return request<PurchaseInquiryHeader>({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新采购询价
 * @param {string} id 采购询价ID
 * @param {PurchaseInquiryHeaderUpdate} dto 更新DTO
 * @returns {Promise<PurchaseInquiryHeader>} 采购询价DTO
 */
export function updatePurchaseInquiryHeader(id: string, dto: PurchaseInquiryHeaderUpdate): Promise<PurchaseInquiryHeader> {
  return request<PurchaseInquiryHeader>({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除采购询价
 * @param {string} id 采购询价ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseInquiryHeaderById(id: string): Promise<void> {
  return request({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除采购询价
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseInquiryHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新采购询价状态
 * @param {PurchaseInquiryHeaderStatus} dto 状态 DTO
 * @returns {Promise<PurchaseInquiryHeader>} 采购询价DTO
 */
export function updatePurchaseInquiryHeaderStatus(dto: PurchaseInquiryHeaderStatus): Promise<PurchaseInquiryHeader> {
  return request<PurchaseInquiryHeader>({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取采购询价选项列表（DictValue=Id，ExtValue=PurchaseInquiryCode）
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPurchaseInquiryHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/options`,
    method: 'get',
    params: {
      plantCode,
      keyword
    },
  });
}

/**
 * 采购询价金额计算入参
 */
export interface PurchaseInquiryRoundingRequest {
  /** 税码。为空时按 purchaseInquiryHeaderId 读取主表税码 */
  taxCode?: string
  /** 采购询价主键 */
  purchaseInquiryHeaderId?: string
  /** 明细数量、单价、价格单位 */
  lines: Array<{
    inquiryQuantity: number
    purchasePerUnit: number
    quotedUnitPrice: number
    isObsolete?: number
  }>
}

/**
 * 采购询价金额计算结果
 */
export interface PurchaseInquiryRoundingResult {
  /** 询价总数量 */
  totalQuantity: number
  /** 询价总金额 */
  totalAmount: number
  /** 税费总金额 */
  taxAmount: number
  /** 明细金额，顺序与入参一致 */
  lines: Array<{
    untaxedAmount: number
    taxAmount: number
    taxIncludedAmount: number
    inquiryAmount: number
  }>
}

/**
 * 计算采购询价总数量、总金额、税费总金额及明细金额
 * @param {PurchaseInquiryRoundingRequest} dto 税码与明细数量、单价、价格单位
 * @returns {Promise<PurchaseInquiryRoundingResult>} 计算结果
 */
export function calculatePurchaseInquiryRounding(dto: PurchaseInquiryRoundingRequest): Promise<PurchaseInquiryRoundingResult> {
  return request<PurchaseInquiryRoundingResult>({
    url: 'TaktProcurements/purchase-inquiry',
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
export function getPurchaseInquiryHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入采购询价
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPurchaseInquiryHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/import`,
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
 * 导出采购询价
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPurchaseInquiryHeader(
  query?: PurchaseInquiryHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_INQUIRY_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
