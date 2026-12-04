// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/maintenance
// 文件名称：maintenanceTicketLabor.api.ts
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
  MaintenanceTicketLabor,
  MaintenanceTicketLaborCreate,
  MaintenanceTicketLaborObsolete,
  MaintenanceTicketLaborQuery,
  MaintenanceTicketLaborStatus,
  MaintenanceTicketLaborUpdate
} from '@/types/logistics/maintenance/maintenanceTicketLabor.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMaintenanceTicketLabors
 */
const MAINTENANCE_TICKET_LABOR_API_BASE = 'TaktMaintenanceTicketLabors';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取维护工单报工列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MaintenanceTicketLabor>>} 分页结果
 */
export function getMaintenanceTicketLaborList(queryDto: MaintenanceTicketLaborQuery): Promise<TaktPagedResult<MaintenanceTicketLabor>> {
  return request<TaktPagedResult<MaintenanceTicketLabor>>({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取维护工单报工
 * @param {string} id 维护工单报工ID
 * @returns {Promise<MaintenanceTicketLabor>} 维护工单报工DTO
 */
export function getMaintenanceTicketLaborById(id: string): Promise<MaintenanceTicketLabor> {
  return request<MaintenanceTicketLabor>({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建维护工单报工
 * @param {MaintenanceTicketLaborCreate} dto 创建DTO
 * @returns {Promise<MaintenanceTicketLabor>} 维护工单报工DTO
 */
export function createMaintenanceTicketLabor(dto: MaintenanceTicketLaborCreate): Promise<MaintenanceTicketLabor> {
  return request<MaintenanceTicketLabor>({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新维护工单报工
 * @param {string} id 维护工单报工ID
 * @param {MaintenanceTicketLaborUpdate} dto 更新DTO
 * @returns {Promise<MaintenanceTicketLabor>} 维护工单报工DTO
 */
export function updateMaintenanceTicketLabor(id: string, dto: MaintenanceTicketLaborUpdate): Promise<MaintenanceTicketLabor> {
  return request<MaintenanceTicketLabor>({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除维护工单报工
 * @param {string} id 维护工单报工ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaintenanceTicketLaborById(id: string): Promise<void> {
  return request({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除维护工单报工
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaintenanceTicketLaborBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新维护工单报工状态
 * @param {MaintenanceTicketLaborStatus} dto 状态 DTO
 * @returns {Promise<MaintenanceTicketLabor>} 维护工单报工DTO
 */
export function updateMaintenanceTicketLaborStatus(dto: MaintenanceTicketLaborStatus): Promise<MaintenanceTicketLabor> {
  return request<MaintenanceTicketLabor>({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新维护工单报工作废状态
 * @param {MaintenanceTicketLaborObsolete} dto 作废 DTO
 * @returns {Promise<MaintenanceTicketLabor>} 维护工单报工DTO
 */
export function updateMaintenanceTicketLaborObsolete(dto: MaintenanceTicketLaborObsolete): Promise<MaintenanceTicketLabor> {
  return request<MaintenanceTicketLabor>({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取维护工单报工选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMaintenanceTicketLaborOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/options`,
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
export function getMaintenanceTicketLaborTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入维护工单报工
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMaintenanceTicketLabor(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/import`,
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
 * 导出维护工单报工
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMaintenanceTicketLabor(
  query?: MaintenanceTicketLaborQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MAINTENANCE_TICKET_LABOR_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
