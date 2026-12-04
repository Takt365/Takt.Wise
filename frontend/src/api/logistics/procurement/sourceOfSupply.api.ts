// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/procurement
// 文件名称：sourceOfSupply.api.ts
// 创建时间：2026-11-12
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/procurement 模块 API（自动生成，请勿手改路由常量）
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
  SourceOfSupply,
  SourceOfSupplyCreate,
  SourceOfSupplyQuery,
  SourceOfSupplyUpdate
} from '@/types/logistics/procurement/sourceOfSupply.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktSourceOfSupplies
 */
const SOURCE_OF_SUPPLY_API_BASE = 'TaktSourceOfSupplies';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取货源清单列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<SourceOfSupply>>} 分页结果
 */
export function getSourceOfSupplyList(queryDto: SourceOfSupplyQuery): Promise<TaktPagedResult<SourceOfSupply>> {
  return request<TaktPagedResult<SourceOfSupply>>({
    url: `${SOURCE_OF_SUPPLY_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取货源清单
 * @param {string} id 货源清单ID
 * @returns {Promise<SourceOfSupply>} 货源清单DTO
 */
export function getSourceOfSupplyById(id: string): Promise<SourceOfSupply> {
  return request<SourceOfSupply>({
    url: `${SOURCE_OF_SUPPLY_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建货源清单
 * @param {SourceOfSupplyCreate} dto 创建DTO
 * @returns {Promise<SourceOfSupply>} 货源清单DTO
 */
export function createSourceOfSupply(dto: SourceOfSupplyCreate): Promise<SourceOfSupply> {
  return request<SourceOfSupply>({
    url: `${SOURCE_OF_SUPPLY_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新货源清单
 * @param {string} id 货源清单ID
 * @param {SourceOfSupplyUpdate} dto 更新DTO
 * @returns {Promise<SourceOfSupply>} 货源清单DTO
 */
export function updateSourceOfSupply(id: string, dto: SourceOfSupplyUpdate): Promise<SourceOfSupply> {
  return request<SourceOfSupply>({
    url: `${SOURCE_OF_SUPPLY_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除货源清单
 * @param {string} id 货源清单ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteSourceOfSupplyById(id: string): Promise<void> {
  return request({
    url: `${SOURCE_OF_SUPPLY_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除货源清单
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteSourceOfSupplyBatch(ids: string[]): Promise<void> {
  return request({
    url: `${SOURCE_OF_SUPPLY_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取货源清单清单选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getSourceOfSupplyOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${SOURCE_OF_SUPPLY_API_BASE}/options`,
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
export function getSourceOfSupplyTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${SOURCE_OF_SUPPLY_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入货源清单
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importSourceOfSupply(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${SOURCE_OF_SUPPLY_API_BASE}/import`,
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
 * 导出货源清单
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportSourceOfSupply(
  query?: SourceOfSupplyQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${SOURCE_OF_SUPPLY_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
