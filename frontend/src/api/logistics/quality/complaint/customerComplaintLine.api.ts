// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/quality/complaint
// 文件名称：customerComplaintLine.api.ts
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
  CustomerComplaintLine,
  CustomerComplaintLineCreate,
  CustomerComplaintLineObsolete,
  CustomerComplaintLineQuery,
  CustomerComplaintLineStatus,
  CustomerComplaintLineUpdate
} from '@/types/logistics/quality/complaint/customerComplaintLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktCustomerComplaintLines
 */
const CUSTOMER_COMPLAINT_ITEM_API_BASE = 'TaktCustomerComplaintLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取客诉明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<CustomerComplaintLine>>} 分页结果
 */
export function getCustomerComplaintLineList(queryDto: CustomerComplaintLineQuery): Promise<TaktPagedResult<CustomerComplaintLine>> {
  return request<TaktPagedResult<CustomerComplaintLine>>({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取客诉明细
 * @param {string} id 客诉明细ID
 * @returns {Promise<CustomerComplaintLine>} 客诉明细DTO
 */
export function getCustomerComplaintLineById(id: string): Promise<CustomerComplaintLine> {
  return request<CustomerComplaintLine>({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建客诉明细
 * @param {CustomerComplaintLineCreate} dto 创建DTO
 * @returns {Promise<CustomerComplaintLine>} 客诉明细DTO
 */
export function createCustomerComplaintLine(dto: CustomerComplaintLineCreate): Promise<CustomerComplaintLine> {
  return request<CustomerComplaintLine>({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新客诉明细
 * @param {string} id 客诉明细ID
 * @param {CustomerComplaintLineUpdate} dto 更新DTO
 * @returns {Promise<CustomerComplaintLine>} 客诉明细DTO
 */
export function updateCustomerComplaintLine(id: string, dto: CustomerComplaintLineUpdate): Promise<CustomerComplaintLine> {
  return request<CustomerComplaintLine>({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除客诉明细
 * @param {string} id 客诉明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteCustomerComplaintLineById(id: string): Promise<void> {
  return request({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除客诉明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteCustomerComplaintLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新客诉明细状态
 * @param {CustomerComplaintLineStatus} dto 状态 DTO
 * @returns {Promise<CustomerComplaintLine>} 客诉明细DTO
 */
export function updateCustomerComplaintLineStatus(dto: CustomerComplaintLineStatus): Promise<CustomerComplaintLine> {
  return request<CustomerComplaintLine>({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新客诉明细作废状态
 * @param {CustomerComplaintLineObsolete} dto 作废 DTO
 * @returns {Promise<CustomerComplaintLine>} 客诉明细DTO
 */
export function updateCustomerComplaintLineObsolete(dto: CustomerComplaintLineObsolete): Promise<CustomerComplaintLine> {
  return request<CustomerComplaintLine>({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取客诉明细选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getCustomerComplaintLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/options`,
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
export function getCustomerComplaintLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入客诉明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importCustomerComplaintLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/import`,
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
 * 导出客诉明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportCustomerComplaintLine(
  query?: CustomerComplaintLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${CUSTOMER_COMPLAINT_ITEM_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
