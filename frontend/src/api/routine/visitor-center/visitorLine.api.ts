// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/routine/visitor-center
// 文件名称：visitorLine.api.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：routine/visitor-center 模块 API（自动生成，请勿手改路由常量）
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
  VisitorLine,
  VisitorLineCreate,
  VisitorLineQuery,
  VisitorLineUpdate
} from '@/types/routine/visitor-center/visitorLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktVisitorLines
 */
const VISITOR_LINE_API_BASE = 'TaktVisitorLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取来访人员列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<VisitorLine>>} 分页结果
 */
export function getVisitorLineList(queryDto: VisitorLineQuery): Promise<TaktPagedResult<VisitorLine>> {
  return request<TaktPagedResult<VisitorLine>>({
    url: `${VISITOR_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取来访人员
 * @param {string} id 来访人员ID
 * @returns {Promise<VisitorLine>} 来访人员DTO
 */
export function getVisitorLineById(id: string): Promise<VisitorLine> {
  return request<VisitorLine>({
    url: `${VISITOR_LINE_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建来访人员
 * @param {VisitorLineCreate} dto 创建DTO
 * @returns {Promise<VisitorLine>} 来访人员DTO
 */
export function createVisitorLine(dto: VisitorLineCreate): Promise<VisitorLine> {
  return request<VisitorLine>({
    url: `${VISITOR_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新来访人员
 * @param {string} id 来访人员ID
 * @param {VisitorLineUpdate} dto 更新DTO
 * @returns {Promise<VisitorLine>} 来访人员DTO
 */
export function updateVisitorLine(id: string, dto: VisitorLineUpdate): Promise<VisitorLine> {
  return request<VisitorLine>({
    url: `${VISITOR_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除来访人员
 * @param {string} id 来访人员ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteVisitorLineById(id: string): Promise<void> {
  return request({
    url: `${VISITOR_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除来访人员
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteVisitorLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${VISITOR_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取来访人员选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getVisitorLineOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${VISITOR_LINE_API_BASE}/options`,
    method: 'get',
    params: {
      
      ...(plant ? { plantCode: plant } : {}),
      ...(kw ? { keyword: kw } : {}),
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
export function getVisitorLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${VISITOR_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入来访人员
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importVisitorLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${VISITOR_LINE_API_BASE}/import`,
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
 * 导出来访人员
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportVisitorLine(
  query?: VisitorLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${VISITOR_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
