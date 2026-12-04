// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/materials
// 文件名称：materialValuation.api.ts
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/materials 模块 API（自动生成，请勿手改路由常量）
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
  MaterialValuation,
  MaterialValuationCreate,
  MaterialValuationQuery,
  MaterialValuationUpdate
} from '@/types/logistics/materials/materialValuation.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMaterialValuations
 */
const MATERIAL_VALUATION_API_BASE = 'TaktMaterialValuations';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取物料评估列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MaterialValuation>>} 分页结果
 */
export function getMaterialValuationList(queryDto: MaterialValuationQuery): Promise<TaktPagedResult<MaterialValuation>> {
  return request<TaktPagedResult<MaterialValuation>>({
    url: `${MATERIAL_VALUATION_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取物料评估
 * @param {string} id 物料评估ID
 * @returns {Promise<MaterialValuation>} 物料评估DTO
 */
export function getMaterialValuationById(id: string): Promise<MaterialValuation> {
  return request<MaterialValuation>({
    url: `${MATERIAL_VALUATION_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建物料评估
 * @param {MaterialValuationCreate} dto 创建DTO
 * @returns {Promise<MaterialValuation>} 物料评估DTO
 */
export function createMaterialValuation(dto: MaterialValuationCreate): Promise<MaterialValuation> {
  return request<MaterialValuation>({
    url: `${MATERIAL_VALUATION_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新物料评估
 * @param {string} id 物料评估ID
 * @param {MaterialValuationUpdate} dto 更新DTO
 * @returns {Promise<MaterialValuation>} 物料评估DTO
 */
export function updateMaterialValuation(id: string, dto: MaterialValuationUpdate): Promise<MaterialValuation> {
  return request<MaterialValuation>({
    url: `${MATERIAL_VALUATION_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除物料评估
 * @param {string} id 物料评估ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaterialValuationById(id: string): Promise<void> {
  return request({
    url: `${MATERIAL_VALUATION_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除物料评估
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaterialValuationBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MATERIAL_VALUATION_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取物料评估选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMaterialValuationOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MATERIAL_VALUATION_API_BASE}/options`,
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
export function getMaterialValuationTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MATERIAL_VALUATION_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入物料评估
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMaterialValuation(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MATERIAL_VALUATION_API_BASE}/import`,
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
 * 导出物料评估
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMaterialValuation(
  query?: MaterialValuationQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MATERIAL_VALUATION_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
