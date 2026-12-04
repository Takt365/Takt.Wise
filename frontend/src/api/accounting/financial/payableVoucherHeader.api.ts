// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/financial
// 文件名称：payableVoucherHeader.api.ts
// 创建时间：2026-11-16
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
  PayableVoucherHeader,
  PayableVoucherHeaderCreate,
  PayableVoucherHeaderQuery,
  PayableVoucherHeaderUpdate
} from '@/types/accounting/financial/payableVoucherHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPayableVoucherHeaders
 */
const PAYABLE_VOUCHER_HEADER_API_BASE = 'TaktPayableVoucherHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取应付凭证列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PayableVoucherHeader>>} 分页结果
 */
export function getPayableVoucherHeaderList(queryDto: PayableVoucherHeaderQuery): Promise<TaktPagedResult<PayableVoucherHeader>> {
  return request<TaktPagedResult<PayableVoucherHeader>>({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取应付凭证
 * @param {string} id 应付凭证ID
 * @returns {Promise<PayableVoucherHeader>} 应付凭证DTO
 */
export function getPayableVoucherHeaderById(id: string): Promise<PayableVoucherHeader> {
  return request<PayableVoucherHeader>({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建应付凭证
 * @param {PayableVoucherHeaderCreate} dto 创建DTO
 * @returns {Promise<PayableVoucherHeader>} 应付凭证DTO
 */
export function createPayableVoucherHeader(dto: PayableVoucherHeaderCreate): Promise<PayableVoucherHeader> {
  return request<PayableVoucherHeader>({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新应付凭证
 * @param {string} id 应付凭证ID
 * @param {PayableVoucherHeaderUpdate} dto 更新DTO
 * @returns {Promise<PayableVoucherHeader>} 应付凭证DTO
 */
export function updatePayableVoucherHeader(id: string, dto: PayableVoucherHeaderUpdate): Promise<PayableVoucherHeader> {
  return request<PayableVoucherHeader>({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除应付凭证
 * @param {string} id 应付凭证ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePayableVoucherHeaderById(id: string): Promise<void> {
  return request({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除应付凭证
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePayableVoucherHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取应付凭证选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPayableVoucherHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}/options`,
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
export function getPayableVoucherHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入应付凭证
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPayableVoucherHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}/import`,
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
 * 导出应付凭证
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPayableVoucherHeader(
  query?: PayableVoucherHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PAYABLE_VOUCHER_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
