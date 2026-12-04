// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/mps
// 文件名称：detail.api.ts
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
  MpsDetail,
  MpsDetailCreate,
  MpsDetailQuery,
  MpsDetailStatus,
  MpsDetailUpdate
} from '@/types/logistics/manufacturing/mps/detail.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMpsDetails
 */
const MPS_DETAIL_API_BASE = 'TaktMpsDetails';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取MPS明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MpsDetail>>} 分页结果
 */
export function getMpsDetailList(queryDto: MpsDetailQuery): Promise<TaktPagedResult<MpsDetail>> {
  return request<TaktPagedResult<MpsDetail>>({
    url: `${MPS_DETAIL_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取MPS明细
 * @param {string} id MPS明细ID
 * @returns {Promise<MpsDetail>} MPS明细DTO
 */
export function getMpsDetailById(id: string): Promise<MpsDetail> {
  return request<MpsDetail>({
    url: `${MPS_DETAIL_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建MPS明细
 * @param {MpsDetailCreate} dto 创建DTO
 * @returns {Promise<MpsDetail>} MPS明细DTO
 */
export function createMpsDetail(dto: MpsDetailCreate): Promise<MpsDetail> {
  return request<MpsDetail>({
    url: `${MPS_DETAIL_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新MPS明细
 * @param {string} id MPS明细ID
 * @param {MpsDetailUpdate} dto 更新DTO
 * @returns {Promise<MpsDetail>} MPS明细DTO
 */
export function updateMpsDetail(id: string, dto: MpsDetailUpdate): Promise<MpsDetail> {
  return request<MpsDetail>({
    url: `${MPS_DETAIL_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除MPS明细
 * @param {string} id MPS明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMpsDetailById(id: string): Promise<void> {
  return request({
    url: `${MPS_DETAIL_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除MPS明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMpsDetailBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MPS_DETAIL_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新MPS明细状态
 * @param {MpsDetailStatus} dto 状态 DTO
 * @returns {Promise<MpsDetail>} MPS明细DTO
 */
export function updateMpsDetailStatus(dto: MpsDetailStatus): Promise<MpsDetail> {
  return request<MpsDetail>({
    url: `${MPS_DETAIL_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取MPS明细选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMpsDetailOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MPS_DETAIL_API_BASE}/options`,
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
export function getMpsDetailTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MPS_DETAIL_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入MPS明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMpsDetail(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MPS_DETAIL_API_BASE}/import`,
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
 * 导出MPS明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMpsDetail(
  query?: MpsDetailQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MPS_DETAIL_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
