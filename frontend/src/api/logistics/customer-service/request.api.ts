// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/customer-service
// 文件名称：request.api.ts
// 创建时间：2026-08-28
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/customer-service 模块 API（自动生成，请勿手改路由常量）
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
  CustomerServiceContractRequest,
  CustomerServiceContractRequestCreate,
  CustomerServiceContractRequestQuery,
  CustomerServiceContractRequestStatus,
  CustomerServiceContractRequestUpdate,
  CustomerServiceRequestQuery,
  CustomerServiceRequestSort
} from '@/types/logistics/customer-service/request.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktCustomerServiceContractRequests
 */
const CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE = 'TaktCustomerServiceContractRequests';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取服务请求列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<CustomerServiceContractRequest>>} 分页结果
 */
export function getCustomerServiceRequestList(queryDto: CustomerServiceRequestQuery): Promise<TaktPagedResult<CustomerServiceContractRequest>> {
  return request<TaktPagedResult<CustomerServiceContractRequest>>({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取服务请求
 * @param {string} id 服务请求ID
 * @returns {Promise<CustomerServiceContractRequest>} 服务请求DTO
 */
export function getCustomerServiceRequestById(id: string): Promise<CustomerServiceContractRequest> {
  return request<CustomerServiceContractRequest>({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建服务请求
 * @param {CustomerServiceContractRequestCreate} dto 创建DTO
 * @returns {Promise<CustomerServiceContractRequest>} 服务请求DTO
 */
export function createCustomerServiceContractRequest(dto: CustomerServiceContractRequestCreate): Promise<CustomerServiceContractRequest> {
  return request<CustomerServiceContractRequest>({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新服务请求
 * @param {string} id 服务请求ID
 * @param {CustomerServiceContractRequestUpdate} dto 更新DTO
 * @returns {Promise<CustomerServiceContractRequest>} 服务请求DTO
 */
export function updateCustomerServiceContractRequest(id: string, dto: CustomerServiceContractRequestUpdate): Promise<CustomerServiceContractRequest> {
  return request<CustomerServiceContractRequest>({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除服务请求
 * @param {string} id 服务请求ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteCustomerServiceRequestById(id: string): Promise<void> {
  return request({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除服务请求
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteCustomerServiceRequestBatch(ids: string[]): Promise<void> {
  return request({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新服务请求状态
 * @param {CustomerServiceContractRequestStatus} dto 状态 DTO
 * @returns {Promise<CustomerServiceContractRequest>} 服务请求DTO
 */
export function updateCustomerServiceRequestStatus(dto: CustomerServiceContractRequestStatus): Promise<CustomerServiceContractRequest> {
  return request<CustomerServiceContractRequest>({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新服务请求排序
 * @param {CustomerServiceRequestSort} dto 排序DTO
 * @returns {Promise<CustomerServiceContractRequest>} 服务请求DTO
 */
export function updateCustomerServiceRequestSort(dto: CustomerServiceRequestSort): Promise<CustomerServiceContractRequest> {
  return request<CustomerServiceContractRequest>({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/sort`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取服务请求选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getCustomerServiceRequestOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/options`,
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
export function getCustomerServiceRequestTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入服务请求
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importCustomerServiceContractRequest(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/import`,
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
 * 导出服务请求
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportCustomerServiceContractRequest(
  query?: CustomerServiceContractRequestQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${CUSTOMER_SERVICE_CONTRACT_REQUEST_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
