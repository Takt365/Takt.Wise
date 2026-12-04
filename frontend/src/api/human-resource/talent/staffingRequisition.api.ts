// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/human-resource/talent
// 文件名称：staffingRequisition.api.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/talent 模块 API（自动生成，请勿手改路由常量）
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
  StaffingRequisition,
  StaffingRequisitionCreate,
  StaffingRequisitionQuery,
  StaffingRequisitionUpdate
} from '@/types/human-resource/talent/staffingRequisition.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktStaffingRequisitions
 */
const STAFFING_REQUISITION_API_BASE = 'TaktStaffingRequisitions';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取用人需求列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<StaffingRequisition>>} 分页结果
 */
export function getStaffingRequisitionList(queryDto: StaffingRequisitionQuery): Promise<TaktPagedResult<StaffingRequisition>> {
  return request<TaktPagedResult<StaffingRequisition>>({
    url: `${STAFFING_REQUISITION_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取用人需求
 * @param {string} id 用人需求ID
 * @returns {Promise<StaffingRequisition>} 用人需求DTO
 */
export function getStaffingRequisitionById(id: string): Promise<StaffingRequisition> {
  return request<StaffingRequisition>({
    url: `${STAFFING_REQUISITION_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建用人需求
 * @param {StaffingRequisitionCreate} dto 创建DTO
 * @returns {Promise<StaffingRequisition>} 用人需求DTO
 */
export function createStaffingRequisition(dto: StaffingRequisitionCreate): Promise<StaffingRequisition> {
  return request<StaffingRequisition>({
    url: `${STAFFING_REQUISITION_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新用人需求
 * @param {string} id 用人需求ID
 * @param {StaffingRequisitionUpdate} dto 更新DTO
 * @returns {Promise<StaffingRequisition>} 用人需求DTO
 */
export function updateStaffingRequisition(id: string, dto: StaffingRequisitionUpdate): Promise<StaffingRequisition> {
  return request<StaffingRequisition>({
    url: `${STAFFING_REQUISITION_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除用人需求
 * @param {string} id 用人需求ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteStaffingRequisitionById(id: string): Promise<void> {
  return request({
    url: `${STAFFING_REQUISITION_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除用人需求
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteStaffingRequisitionBatch(ids: string[]): Promise<void> {
  return request({
    url: `${STAFFING_REQUISITION_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取用人需求选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getStaffingRequisitionOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${STAFFING_REQUISITION_API_BASE}/options`,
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
export function getStaffingRequisitionTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${STAFFING_REQUISITION_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入用人需求
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importStaffingRequisition(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${STAFFING_REQUISITION_API_BASE}/import`,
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
 * 导出用人需求
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportStaffingRequisition(
  query?: StaffingRequisitionQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${STAFFING_REQUISITION_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
