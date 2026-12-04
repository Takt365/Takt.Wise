// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/financial
// 文件名称：voucherLine.api.ts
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
  AccountingVoucherLine,
  AccountingVoucherLineCreate,
  AccountingVoucherLineObsolete,
  AccountingVoucherLineQuery,
  AccountingVoucherLineUpdate
} from '@/types/accounting/financial/voucherLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktAccountingVoucherLines
 */
const ACCOUNTING_VOUCHER_LINE_API_BASE = 'TaktAccountingVoucherLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取会计凭证明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<AccountingVoucherLine>>} 分页结果
 */
export function getAccountingVoucherLineList(queryDto: AccountingVoucherLineQuery): Promise<TaktPagedResult<AccountingVoucherLine>> {
  return request<TaktPagedResult<AccountingVoucherLine>>({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取会计凭证明细
 * @param {string} id 会计凭证明细ID
 * @returns {Promise<AccountingVoucherLine>} 会计凭证明细DTO
 */
export function getAccountingVoucherLineById(id: string): Promise<AccountingVoucherLine> {
  return request<AccountingVoucherLine>({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建会计凭证明细
 * @param {AccountingVoucherLineCreate} dto 创建DTO
 * @returns {Promise<AccountingVoucherLine>} 会计凭证明细DTO
 */
export function createAccountingVoucherLine(dto: AccountingVoucherLineCreate): Promise<AccountingVoucherLine> {
  return request<AccountingVoucherLine>({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新会计凭证明细
 * @param {string} id 会计凭证明细ID
 * @param {AccountingVoucherLineUpdate} dto 更新DTO
 * @returns {Promise<AccountingVoucherLine>} 会计凭证明细DTO
 */
export function updateAccountingVoucherLine(id: string, dto: AccountingVoucherLineUpdate): Promise<AccountingVoucherLine> {
  return request<AccountingVoucherLine>({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除会计凭证明细
 * @param {string} id 会计凭证明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteAccountingVoucherLineById(id: string): Promise<void> {
  return request({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除会计凭证明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteAccountingVoucherLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新会计凭证明细作废状态
 * @param {AccountingVoucherLineObsolete} dto 作废 DTO
 * @returns {Promise<AccountingVoucherLine>} 会计凭证明细DTO
 */
export function updateAccountingVoucherLineObsolete(dto: AccountingVoucherLineObsolete): Promise<AccountingVoucherLine> {
  return request<AccountingVoucherLine>({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取会计凭证明细选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getAccountingVoucherLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/options`,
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
export function getAccountingVoucherLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入会计凭证明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importAccountingVoucherLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/import`,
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
 * 导出会计凭证明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportAccountingVoucherLine(
  query?: AccountingVoucherLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${ACCOUNTING_VOUCHER_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
