// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/quality/complaint
// 文件名称：customerComplaintHeader.api.ts
// 创建时间：2026-09-04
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
  CustomerComplaintHeader,
  CustomerComplaintHeaderCreate,
  CustomerComplaintHeaderQuery,
  CustomerComplaintHeaderSort,
  CustomerComplaintHeaderStatus,
  CustomerComplaintHeaderUpdate
} from '@/types/logistics/quality/complaint/customerComplaintHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktCustomerComplaintHeaders
 */
const CUSTOMER_COMPLAINT_API_BASE = 'TaktCustomerComplaintHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取客诉主列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<CustomerComplaintHeader>>} 分页结果
 */
export function getCustomerComplaintHeaderList(queryDto: CustomerComplaintHeaderQuery): Promise<TaktPagedResult<CustomerComplaintHeader>> {
  return request<TaktPagedResult<CustomerComplaintHeader>>({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取客诉主
 * @param {string} id 客诉主ID
 * @returns {Promise<CustomerComplaintHeader>} 客诉主DTO
 */
export function getCustomerComplaintHeaderById(id: string): Promise<CustomerComplaintHeader> {
  return request<CustomerComplaintHeader>({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建客诉主
 * @param {CustomerComplaintHeaderCreate} dto 创建DTO
 * @returns {Promise<CustomerComplaintHeader>} 客诉主DTO
 */
export function createCustomerComplaintHeader(dto: CustomerComplaintHeaderCreate): Promise<CustomerComplaintHeader> {
  return request<CustomerComplaintHeader>({
    url: `${CUSTOMER_COMPLAINT_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新客诉主
 * @param {string} id 客诉主ID
 * @param {CustomerComplaintHeaderUpdate} dto 更新DTO
 * @returns {Promise<CustomerComplaintHeader>} 客诉主DTO
 */
export function updateCustomerComplaintHeader(id: string, dto: CustomerComplaintHeaderUpdate): Promise<CustomerComplaintHeader> {
  return request<CustomerComplaintHeader>({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除客诉主
 * @param {string} id 客诉主ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteCustomerComplaintHeaderById(id: string): Promise<void> {
  return request({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除客诉主
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteCustomerComplaintHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新客诉主状态
 * @param {CustomerComplaintHeaderStatus} dto 状态 DTO
 * @returns {Promise<CustomerComplaintHeader>} 客诉主DTO
 */
export function updateCustomerComplaintHeaderStatus(dto: CustomerComplaintHeaderStatus): Promise<CustomerComplaintHeader> {
  return request<CustomerComplaintHeader>({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新客诉主排序
 * @param {CustomerComplaintHeaderSort} dto 排序DTO
 * @returns {Promise<CustomerComplaintHeader>} 客诉主DTO
 */
export function updateCustomerComplaintHeaderSort(dto: CustomerComplaintHeaderSort): Promise<CustomerComplaintHeader> {
  return request<CustomerComplaintHeader>({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/sort`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取客诉主选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getCustomerComplaintHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/options`,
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
export function getCustomerComplaintHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入客诉主
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importCustomerComplaintHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/import`,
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
 * 导出客诉主
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportCustomerComplaintHeader(
  query?: CustomerComplaintHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${CUSTOMER_COMPLAINT_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
