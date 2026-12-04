// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/quality/complaint
// 文件名称：supplierEvaluationHeader.api.ts
// 创建时间：2026-07-23
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/quality/complaint 模块 API（自动生成，请勿手改路由常量）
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
  SupplierEvaluationHeader,
  SupplierEvaluationHeaderCreate,
  SupplierEvaluationHeaderQuery,
  SupplierEvaluationHeaderSort,
  SupplierEvaluationHeaderStatus,
  SupplierEvaluationHeaderUpdate
} from '@/types/logistics/quality/complaint/supplierEvaluationHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktSupplierEvaluationHeaders
 */
const SUPPLIER_EVALUATION_API_BASE = 'TaktSupplierEvaluationHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取供应商评价考核列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<SupplierEvaluationHeader>>} 分页结果
 */
export function getSupplierEvaluationHeaderList(queryDto: SupplierEvaluationHeaderQuery): Promise<TaktPagedResult<SupplierEvaluationHeader>> {
  return request<TaktPagedResult<SupplierEvaluationHeader>>({
    url: `${SUPPLIER_EVALUATION_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取供应商评价考核
 * @param {string} id 供应商评价考核ID
 * @returns {Promise<SupplierEvaluationHeader>} 供应商评价考核DTO
 */
export function getSupplierEvaluationHeaderById(id: string): Promise<SupplierEvaluationHeader> {
  return request<SupplierEvaluationHeader>({
    url: `${SUPPLIER_EVALUATION_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建供应商评价考核
 * @param {SupplierEvaluationHeaderCreate} dto 创建DTO
 * @returns {Promise<SupplierEvaluationHeader>} 供应商评价考核DTO
 */
export function createSupplierEvaluationHeader(dto: SupplierEvaluationHeaderCreate): Promise<SupplierEvaluationHeader> {
  return request<SupplierEvaluationHeader>({
    url: `${SUPPLIER_EVALUATION_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新供应商评价考核
 * @param {string} id 供应商评价考核ID
 * @param {SupplierEvaluationHeaderUpdate} dto 更新DTO
 * @returns {Promise<SupplierEvaluationHeader>} 供应商评价考核DTO
 */
export function updateSupplierEvaluationHeader(id: string, dto: SupplierEvaluationHeaderUpdate): Promise<SupplierEvaluationHeader> {
  return request<SupplierEvaluationHeader>({
    url: `${SUPPLIER_EVALUATION_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除供应商评价考核
 * @param {string} id 供应商评价考核ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteSupplierEvaluationHeaderById(id: string): Promise<void> {
  return request({
    url: `${SUPPLIER_EVALUATION_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除供应商评价考核
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteSupplierEvaluationHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${SUPPLIER_EVALUATION_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新供应商评价考核状态
 * @param {SupplierEvaluationHeaderStatus} dto 状态 DTO
 * @returns {Promise<SupplierEvaluationHeader>} 供应商评价考核DTO
 */
export function updateSupplierEvaluationHeaderStatus(dto: SupplierEvaluationHeaderStatus): Promise<SupplierEvaluationHeader> {
  return request<SupplierEvaluationHeader>({
    url: `${SUPPLIER_EVALUATION_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新供应商评价考核排序
 * @param {SupplierEvaluationHeaderSort} dto 排序DTO
 * @returns {Promise<SupplierEvaluationHeader>} 供应商评价考核DTO
 */
export function updateSupplierEvaluationHeaderSort(dto: SupplierEvaluationHeaderSort): Promise<SupplierEvaluationHeader> {
  return request<SupplierEvaluationHeader>({
    url: `${SUPPLIER_EVALUATION_API_BASE}/sort`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取供应商评价考核选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getSupplierEvaluationHeaderOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${SUPPLIER_EVALUATION_API_BASE}/options`,
    method: 'get',
    params: {
      
      ...(plant ? { plantCode: plant } : {}),
      ...(kw ? { keyword: kw } : {}),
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
export function getSupplierEvaluationHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${SUPPLIER_EVALUATION_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入供应商评价考核
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importSupplierEvaluationHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${SUPPLIER_EVALUATION_API_BASE}/import`,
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
 * 导出供应商评价考核
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportSupplierEvaluationHeader(
  query?: SupplierEvaluationHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${SUPPLIER_EVALUATION_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
