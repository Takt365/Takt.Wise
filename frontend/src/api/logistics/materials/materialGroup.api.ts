// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/materials
// 文件名称：materialGroup.api.ts
// 创建时间：2026-11-11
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
  MaterialGroup,
  MaterialGroupCreate,
  MaterialGroupQuery,
  MaterialGroupSort,
  MaterialGroupUpdate
} from '@/types/logistics/materials/materialGroup.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMaterialGroups
 */
const MATERIAL_GROUP_API_BASE = 'TaktMaterialGroups';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取物料组主数据列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MaterialGroup>>} 分页结果
 */
export function getMaterialGroupList(queryDto: MaterialGroupQuery): Promise<TaktPagedResult<MaterialGroup>> {
  return request<TaktPagedResult<MaterialGroup>>({
    url: `${MATERIAL_GROUP_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取物料组主数据
 * @param {string} id 物料组主数据ID
 * @returns {Promise<MaterialGroup>} 物料组主数据DTO
 */
export function getMaterialGroupById(id: string): Promise<MaterialGroup> {
  return request<MaterialGroup>({
    url: `${MATERIAL_GROUP_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建物料组主数据
 * @param {MaterialGroupCreate} dto 创建DTO
 * @returns {Promise<MaterialGroup>} 物料组主数据DTO
 */
export function createMaterialGroup(dto: MaterialGroupCreate): Promise<MaterialGroup> {
  return request<MaterialGroup>({
    url: `${MATERIAL_GROUP_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新物料组主数据
 * @param {string} id 物料组主数据ID
 * @param {MaterialGroupUpdate} dto 更新DTO
 * @returns {Promise<MaterialGroup>} 物料组主数据DTO
 */
export function updateMaterialGroup(id: string, dto: MaterialGroupUpdate): Promise<MaterialGroup> {
  return request<MaterialGroup>({
    url: `${MATERIAL_GROUP_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除物料组主数据
 * @param {string} id 物料组主数据ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaterialGroupById(id: string): Promise<void> {
  return request({
    url: `${MATERIAL_GROUP_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除物料组主数据
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMaterialGroupBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MATERIAL_GROUP_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新物料组主数据排序
 * @param {MaterialGroupSort} dto 排序DTO
 * @returns {Promise<MaterialGroup>} 物料组主数据DTO
 */
export function updateMaterialGroupSort(dto: MaterialGroupSort): Promise<MaterialGroup> {
  return request<MaterialGroup>({
    url: `${MATERIAL_GROUP_API_BASE}/sort`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取物料组主数据选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMaterialGroupOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MATERIAL_GROUP_API_BASE}/options`,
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
export function getMaterialGroupTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MATERIAL_GROUP_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入物料组主数据
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMaterialGroup(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MATERIAL_GROUP_API_BASE}/import`,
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
 * 导出物料组主数据
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMaterialGroup(
  query?: MaterialGroupQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MATERIAL_GROUP_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
