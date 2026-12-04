// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/sales
// 文件名称：grossProfit.api.ts
// 创建时间：2026-12-03
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/sales 模块 API（自动生成，请勿手改路由常量）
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
  SalesGrossProfit,
  SalesGrossProfitCreate,
  SalesGrossProfitQuery,
  SalesGrossProfitStatus,
  SalesGrossProfitUpdate
} from '@/types/logistics/sales/grossProfit.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktSalesGrossProfits
 */
const SALES_GROSS_PROFIT_API_BASE = 'TaktSalesGrossProfits';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取销售毛利列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<SalesGrossProfit>>} 分页结果
 */
export function getSalesGrossProfitList(queryDto: SalesGrossProfitQuery): Promise<TaktPagedResult<SalesGrossProfit>> {
  return request<TaktPagedResult<SalesGrossProfit>>({
    url: `${SALES_GROSS_PROFIT_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取销售毛利
 * @param {string} id 销售毛利ID
 * @returns {Promise<SalesGrossProfit>} 销售毛利DTO
 */
export function getSalesGrossProfitById(id: string): Promise<SalesGrossProfit> {
  return request<SalesGrossProfit>({
    url: `${SALES_GROSS_PROFIT_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建销售毛利
 * @param {SalesGrossProfitCreate} dto 创建DTO
 * @returns {Promise<SalesGrossProfit>} 销售毛利DTO
 */
export function createSalesGrossProfit(dto: SalesGrossProfitCreate): Promise<SalesGrossProfit> {
  return request<SalesGrossProfit>({
    url: `${SALES_GROSS_PROFIT_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新销售毛利
 * @param {string} id 销售毛利ID
 * @param {SalesGrossProfitUpdate} dto 更新DTO
 * @returns {Promise<SalesGrossProfit>} 销售毛利DTO
 */
export function updateSalesGrossProfit(id: string, dto: SalesGrossProfitUpdate): Promise<SalesGrossProfit> {
  return request<SalesGrossProfit>({
    url: `${SALES_GROSS_PROFIT_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除销售毛利
 * @param {string} id 销售毛利ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteSalesGrossProfitById(id: string): Promise<void> {
  return request({
    url: `${SALES_GROSS_PROFIT_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除销售毛利
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteSalesGrossProfitBatch(ids: string[]): Promise<void> {
  return request({
    url: `${SALES_GROSS_PROFIT_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新销售毛利状态
 * @param {SalesGrossProfitStatus} dto 状态 DTO
 * @returns {Promise<SalesGrossProfit>} 销售毛利DTO
 */
export function updateSalesGrossProfitStatus(dto: SalesGrossProfitStatus): Promise<SalesGrossProfit> {
  return request<SalesGrossProfit>({
    url: `${SALES_GROSS_PROFIT_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取销售毛利选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getSalesGrossProfitOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${SALES_GROSS_PROFIT_API_BASE}/options`,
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
export function getSalesGrossProfitTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${SALES_GROSS_PROFIT_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入销售毛利
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importSalesGrossProfit(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${SALES_GROSS_PROFIT_API_BASE}/import`,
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
 * 导出销售毛利
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportSalesGrossProfit(
  query?: SalesGrossProfitQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${SALES_GROSS_PROFIT_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
