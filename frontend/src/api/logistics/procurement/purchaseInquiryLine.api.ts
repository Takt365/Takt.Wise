// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/procurement
// 文件名称：purchaseInquiryLine.api.ts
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
  PurchaseInquiryLine,
  PurchaseInquiryLineCreate,
  PurchaseInquiryLineObsolete,
  PurchaseInquiryLineQuery,
  PurchaseInquiryLineUpdate
} from '@/types/logistics/procurement/purchaseInquiryLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPurchaseInquiryLines
 */
const PURCHASE_INQUIRY_LINE_API_BASE = 'TaktPurchaseInquiryLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取采购询价明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PurchaseInquiryLine>>} 分页结果
 */
export function getPurchaseInquiryLineList(queryDto: PurchaseInquiryLineQuery): Promise<TaktPagedResult<PurchaseInquiryLine>> {
  return request<TaktPagedResult<PurchaseInquiryLine>>({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取采购询价明细
 * @param {string} id 采购询价明细ID
 * @returns {Promise<PurchaseInquiryLine>} 采购询价明细DTO
 */
export function getPurchaseInquiryLineById(id: string): Promise<PurchaseInquiryLine> {
  return request<PurchaseInquiryLine>({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建采购询价明细
 * @param {PurchaseInquiryLineCreate} dto 创建DTO
 * @returns {Promise<PurchaseInquiryLine>} 采购询价明细DTO
 */
export function createPurchaseInquiryLine(dto: PurchaseInquiryLineCreate): Promise<PurchaseInquiryLine> {
  return request<PurchaseInquiryLine>({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新采购询价明细
 * @param {string} id 采购询价明细ID
 * @param {PurchaseInquiryLineUpdate} dto 更新DTO
 * @returns {Promise<PurchaseInquiryLine>} 采购询价明细DTO
 */
export function updatePurchaseInquiryLine(id: string, dto: PurchaseInquiryLineUpdate): Promise<PurchaseInquiryLine> {
  return request<PurchaseInquiryLine>({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除采购询价明细
 * @param {string} id 采购询价明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseInquiryLineById(id: string): Promise<void> {
  return request({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除采购询价明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePurchaseInquiryLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新采购询价明细作废状态
 * @param {PurchaseInquiryLineObsolete} dto 作废 DTO
 * @returns {Promise<PurchaseInquiryLine>} 采购询价明细DTO
 */
export function updatePurchaseInquiryLineObsolete(dto: PurchaseInquiryLineObsolete): Promise<PurchaseInquiryLine> {
  return request<PurchaseInquiryLine>({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取采购询价明细选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPurchaseInquiryLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/options`,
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
export function getPurchaseInquiryLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入采购询价明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPurchaseInquiryLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/import`,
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
 * 导出采购询价明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPurchaseInquiryLine(
  query?: PurchaseInquiryLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PURCHASE_INQUIRY_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
