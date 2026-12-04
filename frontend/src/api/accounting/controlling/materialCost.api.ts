// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/accounting/controlling
// 文件名称：materialCost.api.ts
// 创建时间：2026-12-03
// 创建人：Takt365(Auto Generated)
// 功能描述：accounting/controlling 模块 API（自动生成，请勿手改路由常量）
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
  MaterialCost,
  MaterialCostCreate,
  MaterialCostQuery,
  MaterialCostUpdate
} from '@/types/accounting/controlling/materialCost.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMaterialCosts
 */
const MATERIAL_COST_API_BASE = 'TaktMaterialCosts';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取材料费列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MaterialCost>>} 分页结果
 */
export function getMaterialCostList(queryDto: MaterialCostQuery): Promise<TaktPagedResult<MaterialCost>> {
  return request<TaktPagedResult<MaterialCost>>({
    url: `${MATERIAL_COST_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取材料费
 * @param {string} id 材料费ID
 * @returns {Promise<MaterialCost>} 材料费DTO
 */
export function getMaterialCostById(id: string): Promise<MaterialCost> {
  return request<MaterialCost>({
    url: `${MATERIAL_COST_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建材料费
 * @param {MaterialCostCreate} dto 创建DTO
 * @returns {Promise<MaterialCost>} 材料费DTO
 */
export function createMaterialCost(dto: MaterialCostCreate): Promise<MaterialCost> {
  return request<MaterialCost>({
    url: `${MATERIAL_COST_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新材料费
 * @param {string} id 材料费ID
 * @param {MaterialCostUpdate} dto 更新DTO
 * @returns {Promise<MaterialCost>} 材料费DTO
 */
export function updateMaterialCost(id: string, dto: MaterialCostUpdate): Promise<MaterialCost> {
  return request<MaterialCost>({
    url: `${MATERIAL_COST_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除材料费
 * @param {string} id 材料费ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaterialCostById(id: string): Promise<void> {
  return request({
    url: `${MATERIAL_COST_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除材料费
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaterialCostBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MATERIAL_COST_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取材料费选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMaterialCostOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MATERIAL_COST_API_BASE}/options`,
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
export function getMaterialCostTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MATERIAL_COST_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入材料费
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMaterialCost(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MATERIAL_COST_API_BASE}/import`,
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
 * 导出材料费
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMaterialCost(
  query?: MaterialCostQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MATERIAL_COST_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
