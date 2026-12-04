// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/financial
// 文件名称：voucherHeader.api.ts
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
  AccountingVoucherHeader,
  AccountingVoucherHeaderCreate,
  AccountingVoucherHeaderQuery,
  AccountingVoucherHeaderUpdate
} from '@/types/accounting/financial/voucherHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktAccountingVoucherHeaders
 */
const ACCOUNTING_VOUCHER_HEADER_API_BASE = 'TaktAccountingVoucherHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取会计凭证列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<AccountingVoucherHeader>>} 分页结果
 */
export function getAccountingVoucherHeaderList(queryDto: AccountingVoucherHeaderQuery): Promise<TaktPagedResult<AccountingVoucherHeader>> {
  return request<TaktPagedResult<AccountingVoucherHeader>>({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取会计凭证
 * @param {string} id 会计凭证ID
 * @returns {Promise<AccountingVoucherHeader>} 会计凭证DTO
 */
export function getAccountingVoucherHeaderById(id: string): Promise<AccountingVoucherHeader> {
  return request<AccountingVoucherHeader>({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建会计凭证
 * @param {AccountingVoucherHeaderCreate} dto 创建DTO
 * @returns {Promise<AccountingVoucherHeader>} 会计凭证DTO
 */
export function createAccountingVoucherHeader(dto: AccountingVoucherHeaderCreate): Promise<AccountingVoucherHeader> {
  return request<AccountingVoucherHeader>({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新会计凭证
 * @param {string} id 会计凭证ID
 * @param {AccountingVoucherHeaderUpdate} dto 更新DTO
 * @returns {Promise<AccountingVoucherHeader>} 会计凭证DTO
 */
export function updateAccountingVoucherHeader(id: string, dto: AccountingVoucherHeaderUpdate): Promise<AccountingVoucherHeader> {
  return request<AccountingVoucherHeader>({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除会计凭证
 * @param {string} id 会计凭证ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteAccountingVoucherHeaderById(id: string): Promise<void> {
  return request({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除会计凭证
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteAccountingVoucherHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取会计凭证选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getAccountingVoucherHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}/options`,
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
export function getAccountingVoucherHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入会计凭证
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importAccountingVoucherHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}/import`,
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
 * 导出会计凭证
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportAccountingVoucherHeader(
  query?: AccountingVoucherHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${ACCOUNTING_VOUCHER_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
