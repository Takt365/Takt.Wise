// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/defect
// 文件名称：assyDefectLine.api.ts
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
  AssyDefectLine,
  AssyDefectLineCreate,
  AssyDefectLineObsolete,
  AssyDefectLineQuery,
  AssyDefectLineUpdate
} from '@/types/logistics/manufacturing/defect/assyDefectLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktAssyDefectLines
 */
const ASSY_DEFECT_LINE_API_BASE = 'TaktAssyDefectLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取组立不良明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<AssyDefectLine>>} 分页结果
 */
export function getAssyDefectLineList(queryDto: AssyDefectLineQuery): Promise<TaktPagedResult<AssyDefectLine>> {
  return request<TaktPagedResult<AssyDefectLine>>({
    url: `${ASSY_DEFECT_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取组立不良明细
 * @param {string} id 组立不良明细ID
 * @returns {Promise<AssyDefectLine>} 组立不良明细DTO
 */
export function getAssyDefectLineById(id: string): Promise<AssyDefectLine> {
  return request<AssyDefectLine>({
    url: `${ASSY_DEFECT_LINE_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建组立不良明细
 * @param {AssyDefectLineCreate} dto 创建DTO
 * @returns {Promise<AssyDefectLine>} 组立不良明细DTO
 */
export function createAssyDefectLine(dto: AssyDefectLineCreate): Promise<AssyDefectLine> {
  return request<AssyDefectLine>({
    url: `${ASSY_DEFECT_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新组立不良明细
 * @param {string} id 组立不良明细ID
 * @param {AssyDefectLineUpdate} dto 更新DTO
 * @returns {Promise<AssyDefectLine>} 组立不良明细DTO
 */
export function updateAssyDefectLine(id: string, dto: AssyDefectLineUpdate): Promise<AssyDefectLine> {
  return request<AssyDefectLine>({
    url: `${ASSY_DEFECT_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除组立不良明细
 * @param {string} id 组立不良明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteAssyDefectLineById(id: string): Promise<void> {
  return request({
    url: `${ASSY_DEFECT_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除组立不良明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteAssyDefectLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${ASSY_DEFECT_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新组立不良明细作废状态
 * @param {AssyDefectLineObsolete} dto 作废 DTO
 * @returns {Promise<AssyDefectLine>} 组立不良明细DTO
 */
export function updateAssyDefectLineObsolete(dto: AssyDefectLineObsolete): Promise<AssyDefectLine> {
  return request<AssyDefectLine>({
    url: `${ASSY_DEFECT_LINE_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取组立不良明细选项列表
 * @param {string} plantCode plantCode
 * @param {string} keyword keyword
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getAssyDefectLineOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${ASSY_DEFECT_LINE_API_BASE}/options`,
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
export function getAssyDefectLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${ASSY_DEFECT_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入组立不良明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importAssyDefectLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${ASSY_DEFECT_LINE_API_BASE}/import`,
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
 * 导出组立不良明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportAssyDefectLine(
  query?: AssyDefectLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${ASSY_DEFECT_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
