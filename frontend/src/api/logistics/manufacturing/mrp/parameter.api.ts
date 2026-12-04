// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/mrp
// 文件名称：parameter.api.ts
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mrp 模块 API（自动生成，请勿手改路由常量）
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
  MrpParameter,
  MrpParameterCreate,
  MrpParameterQuery,
  MrpParameterStatus,
  MrpParameterUpdate
} from '@/types/logistics/manufacturing/mrp/parameter.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMrpParameters
 */
const MRP_PARAMETER_API_BASE = 'TaktMrpParameters';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取MRP参数设置列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MrpParameter>>} 分页结果
 */
export function getMrpParameterList(queryDto: MrpParameterQuery): Promise<TaktPagedResult<MrpParameter>> {
  return request<TaktPagedResult<MrpParameter>>({
    url: `${MRP_PARAMETER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取MRP参数设置
 * @param {string} id MRP参数设置ID
 * @returns {Promise<MrpParameter>} MRP参数设置DTO
 */
export function getMrpParameterById(id: string): Promise<MrpParameter> {
  return request<MrpParameter>({
    url: `${MRP_PARAMETER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建MRP参数设置
 * @param {MrpParameterCreate} dto 创建DTO
 * @returns {Promise<MrpParameter>} MRP参数设置DTO
 */
export function createMrpParameter(dto: MrpParameterCreate): Promise<MrpParameter> {
  return request<MrpParameter>({
    url: `${MRP_PARAMETER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新MRP参数设置
 * @param {string} id MRP参数设置ID
 * @param {MrpParameterUpdate} dto 更新DTO
 * @returns {Promise<MrpParameter>} MRP参数设置DTO
 */
export function updateMrpParameter(id: string, dto: MrpParameterUpdate): Promise<MrpParameter> {
  return request<MrpParameter>({
    url: `${MRP_PARAMETER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除MRP参数设置
 * @param {string} id MRP参数设置ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMrpParameterById(id: string): Promise<void> {
  return request({
    url: `${MRP_PARAMETER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除MRP参数设置
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMrpParameterBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MRP_PARAMETER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新MRP参数设置状态
 * @param {MrpParameterStatus} dto 状态 DTO
 * @returns {Promise<MrpParameter>} MRP参数设置DTO
 */
export function updateMrpParameterStatus(dto: MrpParameterStatus): Promise<MrpParameter> {
  return request<MrpParameter>({
    url: `${MRP_PARAMETER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取MRP参数设置选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMrpParameterOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MRP_PARAMETER_API_BASE}/options`,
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
export function getMrpParameterTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MRP_PARAMETER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入MRP参数设置
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMrpParameter(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MRP_PARAMETER_API_BASE}/import`,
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
 * 导出MRP参数设置
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMrpParameter(
  query?: MrpParameterQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MRP_PARAMETER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
