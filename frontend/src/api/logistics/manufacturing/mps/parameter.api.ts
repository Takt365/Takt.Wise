// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/mps
// 文件名称：parameter.api.ts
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
  MpsParameter,
  MpsParameterCreate,
  MpsParameterQuery,
  MpsParameterStatus,
  MpsParameterUpdate
} from '@/types/logistics/manufacturing/mps/parameter.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMpsParameters
 */
const MPS_PARAMETER_API_BASE = 'TaktMpsParameters';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取MPS参数设置列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MpsParameter>>} 分页结果
 */
export function getMpsParameterList(queryDto: MpsParameterQuery): Promise<TaktPagedResult<MpsParameter>> {
  return request<TaktPagedResult<MpsParameter>>({
    url: `${MPS_PARAMETER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取MPS参数设置
 * @param {string} id MPS参数设置ID
 * @returns {Promise<MpsParameter>} MPS参数设置DTO
 */
export function getMpsParameterById(id: string): Promise<MpsParameter> {
  return request<MpsParameter>({
    url: `${MPS_PARAMETER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建MPS参数设置
 * @param {MpsParameterCreate} dto 创建DTO
 * @returns {Promise<MpsParameter>} MPS参数设置DTO
 */
export function createMpsParameter(dto: MpsParameterCreate): Promise<MpsParameter> {
  return request<MpsParameter>({
    url: `${MPS_PARAMETER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新MPS参数设置
 * @param {string} id MPS参数设置ID
 * @param {MpsParameterUpdate} dto 更新DTO
 * @returns {Promise<MpsParameter>} MPS参数设置DTO
 */
export function updateMpsParameter(id: string, dto: MpsParameterUpdate): Promise<MpsParameter> {
  return request<MpsParameter>({
    url: `${MPS_PARAMETER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除MPS参数设置
 * @param {string} id MPS参数设置ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMpsParameterById(id: string): Promise<void> {
  return request({
    url: `${MPS_PARAMETER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除MPS参数设置
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMpsParameterBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MPS_PARAMETER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新MPS参数设置状态
 * @param {MpsParameterStatus} dto 状态 DTO
 * @returns {Promise<MpsParameter>} MPS参数设置DTO
 */
export function updateMpsParameterStatus(dto: MpsParameterStatus): Promise<MpsParameter> {
  return request<MpsParameter>({
    url: `${MPS_PARAMETER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取MPS参数设置选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMpsParameterOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MPS_PARAMETER_API_BASE}/options`,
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
export function getMpsParameterTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MPS_PARAMETER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入MPS参数设置
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMpsParameter(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MPS_PARAMETER_API_BASE}/import`,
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
 * 导出MPS参数设置
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMpsParameter(
  query?: MpsParameterQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MPS_PARAMETER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
