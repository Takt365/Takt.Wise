// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/financial
// 文件名称：receivableVoucherLine.api.ts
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
  ReceivableVoucherLine,
  ReceivableVoucherLineCreate,
  ReceivableVoucherLineObsolete,
  ReceivableVoucherLineQuery,
  ReceivableVoucherLineUpdate
} from '@/types/accounting/financial/receivableVoucherLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktReceivableVoucherLines
 */
const RECEIVABLE_VOUCHER_LINE_API_BASE = 'TaktReceivableVoucherLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取应收凭证明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<ReceivableVoucherLine>>} 分页结果
 */
export function getReceivableVoucherLineList(queryDto: ReceivableVoucherLineQuery): Promise<TaktPagedResult<ReceivableVoucherLine>> {
  return request<TaktPagedResult<ReceivableVoucherLine>>({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取应收凭证明细
 * @param {string} id 应收凭证明细ID
 * @returns {Promise<ReceivableVoucherLine>} 应收凭证明细DTO
 */
export function getReceivableVoucherLineById(id: string): Promise<ReceivableVoucherLine> {
  return request<ReceivableVoucherLine>({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建应收凭证明细
 * @param {ReceivableVoucherLineCreate} dto 创建DTO
 * @returns {Promise<ReceivableVoucherLine>} 应收凭证明细DTO
 */
export function createReceivableVoucherLine(dto: ReceivableVoucherLineCreate): Promise<ReceivableVoucherLine> {
  return request<ReceivableVoucherLine>({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新应收凭证明细
 * @param {string} id 应收凭证明细ID
 * @param {ReceivableVoucherLineUpdate} dto 更新DTO
 * @returns {Promise<ReceivableVoucherLine>} 应收凭证明细DTO
 */
export function updateReceivableVoucherLine(id: string, dto: ReceivableVoucherLineUpdate): Promise<ReceivableVoucherLine> {
  return request<ReceivableVoucherLine>({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除应收凭证明细
 * @param {string} id 应收凭证明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteReceivableVoucherLineById(id: string): Promise<void> {
  return request({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除应收凭证明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteReceivableVoucherLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新应收凭证明细作废状态
 * @param {ReceivableVoucherLineObsolete} dto 作废 DTO
 * @returns {Promise<ReceivableVoucherLine>} 应收凭证明细DTO
 */
export function updateReceivableVoucherLineObsolete(dto: ReceivableVoucherLineObsolete): Promise<ReceivableVoucherLine> {
  return request<ReceivableVoucherLine>({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取应收凭证明细选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getReceivableVoucherLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/options`,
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
export function getReceivableVoucherLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入应收凭证明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importReceivableVoucherLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/import`,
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
 * 导出应收凭证明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportReceivableVoucherLine(
  query?: ReceivableVoucherLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${RECEIVABLE_VOUCHER_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
