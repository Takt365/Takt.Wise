// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/defect
// 文件名称：assyDefectHeader.api.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/defect 模块 API（自动生成，请勿手改路由常量）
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
  AssyDefectHeader,
  AssyDefectHeaderCreate,
  AssyDefectHeaderQuery,
  AssyDefectHeaderUpdate
} from '@/types/logistics/manufacturing/defect/assyDefectHeader.types';
import type {
  AssyDefectHeaderStat
} from '@/types/logistics/manufacturing/defect/assyDefectHeaderStat.types';
import type {
  DefectStatQuery
} from '@/types/logistics/manufacturing/defect/defectStatQuery.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktAssyDefectHeaders
 */
const ASSY_DEFECT_HEADER_API_BASE = 'TaktAssyDefectHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取组立不良日报列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<AssyDefectHeader>>} 分页结果
 */
export function getAssyDefectHeaderList(queryDto: AssyDefectHeaderQuery): Promise<TaktPagedResult<AssyDefectHeader>> {
  return request<TaktPagedResult<AssyDefectHeader>>({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 获取组立不良统计（数据看板 defect-stat）
 * @param {DefectStatQuery} queryDto 查询 DTO
 * @returns {Promise<AssyDefectHeaderStat>} 组立不良统计
 */
export function getAssyDefectHeaderStat(queryDto: DefectStatQuery): Promise<AssyDefectHeaderStat> {
  return request<AssyDefectHeaderStat>({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/defect-stat`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取组立不良日报
 * @param {string} id 组立不良日报ID
 * @returns {Promise<AssyDefectHeader>} 组立不良日报DTO
 */
export function getAssyDefectHeaderById(id: string): Promise<AssyDefectHeader> {
  return request<AssyDefectHeader>({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建组立不良日报
 * @param {AssyDefectHeaderCreate} dto 创建DTO
 * @returns {Promise<AssyDefectHeader>} 组立不良日报DTO
 */
export function createAssyDefectHeader(dto: AssyDefectHeaderCreate): Promise<AssyDefectHeader> {
  return request<AssyDefectHeader>({
    url: `${ASSY_DEFECT_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新组立不良日报
 * @param {string} id 组立不良日报ID
 * @param {AssyDefectHeaderUpdate} dto 更新DTO
 * @returns {Promise<AssyDefectHeader>} 组立不良日报DTO
 */
export function updateAssyDefectHeader(id: string, dto: AssyDefectHeaderUpdate): Promise<AssyDefectHeader> {
  return request<AssyDefectHeader>({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除组立不良日报
 * @param {string} id 组立不良日报ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteAssyDefectHeaderById(id: string): Promise<void> {
  return request({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除组立不良日报
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteAssyDefectHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取组立不良日报选项列表
 * @param {string} plantCode plantCode
 * @param {string} keyword keyword
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getAssyDefectHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/options`,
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
export function getAssyDefectHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入组立不良日报
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importAssyDefectHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/import`,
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
 * 导出组立不良日报
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportAssyDefectHeader(
  query?: AssyDefectHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${ASSY_DEFECT_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
