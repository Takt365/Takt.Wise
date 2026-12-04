// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/mps
// 文件名称：roughCutCapacity.api.ts
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mps 模块 API（自动生成，请勿手改路由常量）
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
  MpsRoughCutCapacity,
  MpsRoughCutCapacityCreate,
  MpsRoughCutCapacityQuery,
  MpsRoughCutCapacityStatus,
  MpsRoughCutCapacityUpdate
} from '@/types/logistics/manufacturing/mps/roughCutCapacity.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMpsRoughCutCapacities
 */
const MPS_ROUGH_CUT_CAPACITY_API_BASE = 'TaktMpsRoughCutCapacities';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取MPS粗能力计划列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MpsRoughCutCapacity>>} 分页结果
 */
export function getMpsRoughCutCapacityList(queryDto: MpsRoughCutCapacityQuery): Promise<TaktPagedResult<MpsRoughCutCapacity>> {
  return request<TaktPagedResult<MpsRoughCutCapacity>>({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取MPS粗能力计划
 * @param {string} id MPS粗能力计划ID
 * @returns {Promise<MpsRoughCutCapacity>} MPS粗能力计划DTO
 */
export function getMpsRoughCutCapacityById(id: string): Promise<MpsRoughCutCapacity> {
  return request<MpsRoughCutCapacity>({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建MPS粗能力计划
 * @param {MpsRoughCutCapacityCreate} dto 创建DTO
 * @returns {Promise<MpsRoughCutCapacity>} MPS粗能力计划DTO
 */
export function createMpsRoughCutCapacity(dto: MpsRoughCutCapacityCreate): Promise<MpsRoughCutCapacity> {
  return request<MpsRoughCutCapacity>({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新MPS粗能力计划
 * @param {string} id MPS粗能力计划ID
 * @param {MpsRoughCutCapacityUpdate} dto 更新DTO
 * @returns {Promise<MpsRoughCutCapacity>} MPS粗能力计划DTO
 */
export function updateMpsRoughCutCapacity(id: string, dto: MpsRoughCutCapacityUpdate): Promise<MpsRoughCutCapacity> {
  return request<MpsRoughCutCapacity>({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除MPS粗能力计划
 * @param {string} id MPS粗能力计划ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMpsRoughCutCapacityById(id: string): Promise<void> {
  return request({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除MPS粗能力计划
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMpsRoughCutCapacityBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新MPS粗能力计划状态
 * @param {MpsRoughCutCapacityStatus} dto 状态 DTO
 * @returns {Promise<MpsRoughCutCapacity>} MPS粗能力计划DTO
 */
export function updateMpsRoughCutCapacityStatus(dto: MpsRoughCutCapacityStatus): Promise<MpsRoughCutCapacity> {
  return request<MpsRoughCutCapacity>({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取MPS粗能力计划选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMpsRoughCutCapacityOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/options`,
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
export function getMpsRoughCutCapacityTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入MPS粗能力计划
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMpsRoughCutCapacity(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/import`,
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
 * 导出MPS粗能力计划
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMpsRoughCutCapacity(
  query?: MpsRoughCutCapacityQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MPS_ROUGH_CUT_CAPACITY_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
