// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/financial
// 文件名称：generalLedgerVoucherLine.api.ts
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
  GeneralLedgerVoucherLine,
  GeneralLedgerVoucherLineCreate,
  GeneralLedgerVoucherLineObsolete,
  GeneralLedgerVoucherLineQuery,
  GeneralLedgerVoucherLineUpdate
} from '@/types/accounting/financial/generalLedgerVoucherLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktGeneralLedgerVoucherLines
 */
const GENERAL_LEDGER_VOUCHER_LINE_API_BASE = 'TaktGeneralLedgerVoucherLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取总账凭证明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<GeneralLedgerVoucherLine>>} 分页结果
 */
export function getGeneralLedgerVoucherLineList(queryDto: GeneralLedgerVoucherLineQuery): Promise<TaktPagedResult<GeneralLedgerVoucherLine>> {
  return request<TaktPagedResult<GeneralLedgerVoucherLine>>({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取总账凭证明细
 * @param {string} id 总账凭证明细ID
 * @returns {Promise<GeneralLedgerVoucherLine>} 总账凭证明细DTO
 */
export function getGeneralLedgerVoucherLineById(id: string): Promise<GeneralLedgerVoucherLine> {
  return request<GeneralLedgerVoucherLine>({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建总账凭证明细
 * @param {GeneralLedgerVoucherLineCreate} dto 创建DTO
 * @returns {Promise<GeneralLedgerVoucherLine>} 总账凭证明细DTO
 */
export function createGeneralLedgerVoucherLine(dto: GeneralLedgerVoucherLineCreate): Promise<GeneralLedgerVoucherLine> {
  return request<GeneralLedgerVoucherLine>({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新总账凭证明细
 * @param {string} id 总账凭证明细ID
 * @param {GeneralLedgerVoucherLineUpdate} dto 更新DTO
 * @returns {Promise<GeneralLedgerVoucherLine>} 总账凭证明细DTO
 */
export function updateGeneralLedgerVoucherLine(id: string, dto: GeneralLedgerVoucherLineUpdate): Promise<GeneralLedgerVoucherLine> {
  return request<GeneralLedgerVoucherLine>({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除总账凭证明细
 * @param {string} id 总账凭证明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteGeneralLedgerVoucherLineById(id: string): Promise<void> {
  return request({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除总账凭证明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteGeneralLedgerVoucherLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新总账凭证明细作废状态
 * @param {GeneralLedgerVoucherLineObsolete} dto 作废 DTO
 * @returns {Promise<GeneralLedgerVoucherLine>} 总账凭证明细DTO
 */
export function updateGeneralLedgerVoucherLineObsolete(dto: GeneralLedgerVoucherLineObsolete): Promise<GeneralLedgerVoucherLine> {
  return request<GeneralLedgerVoucherLine>({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取总账凭证明细选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getGeneralLedgerVoucherLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/options`,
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
export function getGeneralLedgerVoucherLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入总账凭证明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importGeneralLedgerVoucherLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/import`,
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
 * 导出总账凭证明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportGeneralLedgerVoucherLine(
  query?: GeneralLedgerVoucherLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${GENERAL_LEDGER_VOUCHER_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
