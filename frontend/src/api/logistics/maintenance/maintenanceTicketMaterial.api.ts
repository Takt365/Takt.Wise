// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/maintenance
// 文件名称：ticketMaterial.api.ts
// 创建时间：2026-11-10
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
  MaintenanceTicketMaterial,
  MaintenanceTicketMaterialCreate,
  MaintenanceTicketMaterialObsolete,
  MaintenanceTicketMaterialQuery,
  MaintenanceTicketMaterialStatus,
  MaintenanceTicketMaterialUpdate
} from '@/types/logistics/maintenance/maintenanceTicketMaterial.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMaintenanceTicketMaterials
 */
const MAINTENANCE_TICKET_MATERIAL_API_BASE = 'TaktMaintenanceTicketMaterials';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取维护工单领料列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MaintenanceTicketMaterial>>} 分页结果
 */
export function getMaintenanceTicketMaterialList(queryDto: MaintenanceTicketMaterialQuery): Promise<TaktPagedResult<MaintenanceTicketMaterial>> {
  return request<TaktPagedResult<MaintenanceTicketMaterial>>({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取维护工单领料
 * @param {string} id 维护工单领料ID
 * @returns {Promise<MaintenanceTicketMaterial>} 维护工单领料DTO
 */
export function getMaintenanceTicketMaterialById(id: string): Promise<MaintenanceTicketMaterial> {
  return request<MaintenanceTicketMaterial>({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建维护工单领料
 * @param {MaintenanceTicketMaterialCreate} dto 创建DTO
 * @returns {Promise<MaintenanceTicketMaterial>} 维护工单领料DTO
 */
export function createMaintenanceTicketMaterial(dto: MaintenanceTicketMaterialCreate): Promise<MaintenanceTicketMaterial> {
  return request<MaintenanceTicketMaterial>({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新维护工单领料
 * @param {string} id 维护工单领料ID
 * @param {MaintenanceTicketMaterialUpdate} dto 更新DTO
 * @returns {Promise<MaintenanceTicketMaterial>} 维护工单领料DTO
 */
export function updateMaintenanceTicketMaterial(id: string, dto: MaintenanceTicketMaterialUpdate): Promise<MaintenanceTicketMaterial> {
  return request<MaintenanceTicketMaterial>({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除维护工单领料
 * @param {string} id 维护工单领料ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaintenanceTicketMaterialById(id: string): Promise<void> {
  return request({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除维护工单领料
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaintenanceTicketMaterialBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新维护工单领料状态
 * @param {MaintenanceTicketMaterialStatus} dto 状态 DTO
 * @returns {Promise<MaintenanceTicketMaterial>} 维护工单领料DTO
 */
export function updateMaintenanceTicketMaterialStatus(dto: MaintenanceTicketMaterialStatus): Promise<MaintenanceTicketMaterial> {
  return request<MaintenanceTicketMaterial>({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新维护工单领料作废状态
 * @param {MaintenanceTicketMaterialObsolete} dto 作废 DTO
 * @returns {Promise<MaintenanceTicketMaterial>} 维护工单领料DTO
 */
export function updateMaintenanceTicketMaterialObsolete(dto: MaintenanceTicketMaterialObsolete): Promise<MaintenanceTicketMaterial> {
  return request<MaintenanceTicketMaterial>({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取维护工单领料选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMaintenanceTicketMaterialOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/options`,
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
export function getMaintenanceTicketMaterialTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入维护工单领料
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMaintenanceTicketMaterial(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/import`,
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
 * 导出维护工单领料
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMaintenanceTicketMaterial(
  query?: MaintenanceTicketMaterialQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MAINTENANCE_TICKET_MATERIAL_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
