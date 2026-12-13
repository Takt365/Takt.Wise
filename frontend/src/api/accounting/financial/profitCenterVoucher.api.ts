// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/financial
// 文件名称：profitCenterVoucher.api.ts
// 创建时间：2026-12-12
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
  ProfitCenterVoucher,
  ProfitCenterVoucherCreate,
  ProfitCenterVoucherQuery,
  ProfitCenterVoucherUpdate
} from '@/types/accounting/financial/profitCenterVoucher.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktProfitCenterVouchers
 */
const PROFIT_CENTER_VOUCHER_API_BASE = 'TaktProfitCenterVouchers';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取利润中心凭证列表（分页）
 * @param {ProfitCenterVoucherQuery} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<ProfitCenterVoucher>>} 分页结果
 */
export function getProfitCenterVoucherList(queryDto: ProfitCenterVoucherQuery): Promise<TaktPagedResult<ProfitCenterVoucher>> {
  return request<TaktPagedResult<ProfitCenterVoucher>>({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取利润中心凭证
 * @param {string} id 利润中心凭证ID
 * @returns {Promise<ProfitCenterVoucher>} 利润中心凭证DTO
 */
export function getProfitCenterVoucherById(id: string): Promise<ProfitCenterVoucher> {
  return request<ProfitCenterVoucher>({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建利润中心凭证
 * @param {ProfitCenterVoucherCreate} dto 创建DTO
 * @returns {Promise<ProfitCenterVoucher>} 利润中心凭证DTO
 */
export function createProfitCenterVoucher(dto: ProfitCenterVoucherCreate): Promise<ProfitCenterVoucher> {
  return request<ProfitCenterVoucher>({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新利润中心凭证
 * @param {string} id 利润中心凭证ID
 * @param {ProfitCenterVoucherUpdate} dto 更新DTO
 * @returns {Promise<ProfitCenterVoucher>} 利润中心凭证DTO
 */
export function updateProfitCenterVoucher(id: string, dto: ProfitCenterVoucherUpdate): Promise<ProfitCenterVoucher> {
  return request<ProfitCenterVoucher>({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除利润中心凭证
 * @param {string} id 利润中心凭证ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteProfitCenterVoucherById(id: string): Promise<void> {
  return request({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除利润中心凭证
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteProfitCenterVoucherBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取利润中心凭证选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getProfitCenterVoucherOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}/options`,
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
export function getProfitCenterVoucherTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入利润中心凭证
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importProfitCenterVoucher(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}/import`,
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
 * 导出利润中心凭证
 * @param {ProfitCenterVoucherQuery} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportProfitCenterVoucher(
  query?: ProfitCenterVoucherQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PROFIT_CENTER_VOUCHER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
