// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/mds
// 文件名称：salesForecastHeader.api.ts
// 创建时间：2026-12-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mds 模块 API（自动生成，请勿手改路由常量）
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
  SalesForecastHeader,
  SalesForecastHeaderCreate,
  SalesForecastHeaderQuery,
  SalesForecastHeaderStatus,
  SalesForecastHeaderUpdate
} from '@/types/logistics/manufacturing/mds/salesForecastHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktSalesForecastHeaders
 */
const SALES_FORECAST_HEADER_API_BASE = 'TaktSalesForecastHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取销售预测列表（分页）
 * @param {SalesForecastHeaderQuery} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<SalesForecastHeader>>} 分页结果
 */
export function getSalesForecastHeaderList(queryDto: SalesForecastHeaderQuery): Promise<TaktPagedResult<SalesForecastHeader>> {
  return request<TaktPagedResult<SalesForecastHeader>>({
    url: `${SALES_FORECAST_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取销售预测
 * @param {string} id 销售预测ID
 * @returns {Promise<SalesForecastHeader>} 销售预测DTO
 */
export function getSalesForecastHeaderById(id: string): Promise<SalesForecastHeader> {
  return request<SalesForecastHeader>({
    url: `${SALES_FORECAST_HEADER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建销售预测
 * @param {SalesForecastHeaderCreate} dto 创建DTO
 * @returns {Promise<SalesForecastHeader>} 销售预测DTO
 */
export function createSalesForecastHeader(dto: SalesForecastHeaderCreate): Promise<SalesForecastHeader> {
  return request<SalesForecastHeader>({
    url: `${SALES_FORECAST_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新销售预测
 * @param {string} id 销售预测ID
 * @param {SalesForecastHeaderUpdate} dto 更新DTO
 * @returns {Promise<SalesForecastHeader>} 销售预测DTO
 */
export function updateSalesForecastHeader(id: string, dto: SalesForecastHeaderUpdate): Promise<SalesForecastHeader> {
  return request<SalesForecastHeader>({
    url: `${SALES_FORECAST_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除销售预测
 * @param {string} id 销售预测ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteSalesForecastHeaderById(id: string): Promise<void> {
  return request({
    url: `${SALES_FORECAST_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除销售预测
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteSalesForecastHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${SALES_FORECAST_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新销售预测状态
 * @param {SalesForecastHeaderStatus} dto 状态 DTO
 * @returns {Promise<SalesForecastHeader>} 销售预测DTO
 */
export function updateSalesForecastHeaderStatus(dto: SalesForecastHeaderStatus): Promise<SalesForecastHeader> {
  return request<SalesForecastHeader>({
    url: `${SALES_FORECAST_HEADER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取销售计划选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getSalesForecastHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${SALES_FORECAST_HEADER_API_BASE}/options`,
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
export function getSalesForecastHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${SALES_FORECAST_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入销售预测
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importSalesForecastHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${SALES_FORECAST_HEADER_API_BASE}/import`,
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
 * 导出销售预测
 * @param {SalesForecastHeaderQuery} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportSalesForecastHeader(
  query?: SalesForecastHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${SALES_FORECAST_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
