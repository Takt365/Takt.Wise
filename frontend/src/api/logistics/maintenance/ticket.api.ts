// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/maintenance
// 文件名称：ticket.api.ts
// 创建时间：2026-07-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/maintenance 模块 API（自动生成，请勿手改路由常量）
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
  MaintenanceTicketHeader,
  MaintenanceTicketHeaderCreate,
  MaintenanceTicketHeaderQuery,
  MaintenanceTicketHeaderStatus,
  MaintenanceTicketHeaderUpdate
} from '@/types/logistics/maintenance/ticket.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMaintenanceTicketHeaders
 */
const MAINTENANCE_TICKET_HEADER_API_BASE = 'TaktMaintenanceTicketHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取维护工单列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MaintenanceTicketHeader>>} 分页结果
 */
export function getMaintenanceTicketHeaderList(queryDto: MaintenanceTicketHeaderQuery): Promise<TaktPagedResult<MaintenanceTicketHeader>> {
  return request<TaktPagedResult<MaintenanceTicketHeader>>({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取维护工单
 * @param {string} id 维护工单ID
 * @returns {Promise<MaintenanceTicketHeader>} 维护工单DTO
 */
export function getMaintenanceTicketHeaderById(id: string): Promise<MaintenanceTicketHeader> {
  return request<MaintenanceTicketHeader>({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建维护工单
 * @param {MaintenanceTicketHeaderCreate} dto 创建DTO
 * @returns {Promise<MaintenanceTicketHeader>} 维护工单DTO
 */
export function createMaintenanceTicketHeader(dto: MaintenanceTicketHeaderCreate): Promise<MaintenanceTicketHeader> {
  return request<MaintenanceTicketHeader>({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新维护工单
 * @param {string} id 维护工单ID
 * @param {MaintenanceTicketHeaderUpdate} dto 更新DTO
 * @returns {Promise<MaintenanceTicketHeader>} 维护工单DTO
 */
export function updateMaintenanceTicketHeader(id: string, dto: MaintenanceTicketHeaderUpdate): Promise<MaintenanceTicketHeader> {
  return request<MaintenanceTicketHeader>({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除维护工单
 * @param {string} id 维护工单ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaintenanceTicketHeaderById(id: string): Promise<void> {
  return request({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除维护工单
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaintenanceTicketHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新维护工单状态
 * @param {MaintenanceTicketHeaderStatus} dto 状态 DTO
 * @returns {Promise<MaintenanceTicketHeader>} 维护工单DTO
 */
export function updateMaintenanceTicketHeaderStatus(dto: MaintenanceTicketHeaderStatus): Promise<MaintenanceTicketHeader> {
  return request<MaintenanceTicketHeader>({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取维护工单选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMaintenanceTicketHeaderOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/options`,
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
export function getMaintenanceTicketHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入维护工单
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMaintenanceTicketHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/import`,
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
 * 导出维护工单
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMaintenanceTicketHeader(
  query?: MaintenanceTicketHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MAINTENANCE_TICKET_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
