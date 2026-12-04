// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/aps
// 文件名称：parameter.api.ts
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/aps 模块 API（自动生成，请勿手改路由常量）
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
  ApsParameter,
  ApsParameterCreate,
  ApsParameterQuery,
  ApsParameterStatus,
  ApsParameterUpdate
} from '@/types/logistics/manufacturing/aps/parameter.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktApsParameters
 */
const APS_PARAMETER_API_BASE = 'TaktApsParameters';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取APS参数设置列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<ApsParameter>>} 分页结果
 */
export function getApsParameterList(queryDto: ApsParameterQuery): Promise<TaktPagedResult<ApsParameter>> {
  return request<TaktPagedResult<ApsParameter>>({
    url: `${APS_PARAMETER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取APS参数设置
 * @param {string} id APS参数设置ID
 * @returns {Promise<ApsParameter>} APS参数设置DTO
 */
export function getApsParameterById(id: string): Promise<ApsParameter> {
  return request<ApsParameter>({
    url: `${APS_PARAMETER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建APS参数设置
 * @param {ApsParameterCreate} dto 创建DTO
 * @returns {Promise<ApsParameter>} APS参数设置DTO
 */
export function createApsParameter(dto: ApsParameterCreate): Promise<ApsParameter> {
  return request<ApsParameter>({
    url: `${APS_PARAMETER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新APS参数设置
 * @param {string} id APS参数设置ID
 * @param {ApsParameterUpdate} dto 更新DTO
 * @returns {Promise<ApsParameter>} APS参数设置DTO
 */
export function updateApsParameter(id: string, dto: ApsParameterUpdate): Promise<ApsParameter> {
  return request<ApsParameter>({
    url: `${APS_PARAMETER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除APS参数设置
 * @param {string} id APS参数设置ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteApsParameterById(id: string): Promise<void> {
  return request({
    url: `${APS_PARAMETER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除APS参数设置
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteApsParameterBatch(ids: string[]): Promise<void> {
  return request({
    url: `${APS_PARAMETER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新APS参数设置状态
 * @param {ApsParameterStatus} dto 状态 DTO
 * @returns {Promise<ApsParameter>} APS参数设置DTO
 */
export function updateApsParameterStatus(dto: ApsParameterStatus): Promise<ApsParameter> {
  return request<ApsParameter>({
    url: `${APS_PARAMETER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取APS参数设置选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getApsParameterOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${APS_PARAMETER_API_BASE}/options`,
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
export function getApsParameterTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${APS_PARAMETER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入APS参数设置
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importApsParameter(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${APS_PARAMETER_API_BASE}/import`,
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
 * 导出APS参数设置
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportApsParameter(
  query?: ApsParameterQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${APS_PARAMETER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
