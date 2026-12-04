// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/routine/document-center
// 文件名称：documentRevision.api.ts
// 创建时间：2026-11-09
// 创建人：Takt365(Auto Generated)
// 功能描述：routine/document-center 模块 API（自动生成，请勿手改路由常量）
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
  DocumentRevision,
  DocumentRevisionCreate,
  DocumentRevisionQuery,
  DocumentRevisionUpdate
} from '@/types/routine/document-center/documentRevision.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktDocumentRevisions
 */
const DOCUMENT_REVISION_API_BASE = 'TaktDocumentRevisions';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取文管文档修订历史列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<DocumentRevision>>} 分页结果
 */
export function getDocumentRevisionList(queryDto: DocumentRevisionQuery): Promise<TaktPagedResult<DocumentRevision>> {
  return request<TaktPagedResult<DocumentRevision>>({
    url: `${DOCUMENT_REVISION_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取文管文档修订历史
 * @param {string} id 文管文档修订历史ID
 * @returns {Promise<DocumentRevision>} 文管文档修订历史DTO
 */
export function getDocumentRevisionById(id: string): Promise<DocumentRevision> {
  return request<DocumentRevision>({
    url: `${DOCUMENT_REVISION_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建文管文档修订历史
 * @param {DocumentRevisionCreate} dto 创建DTO
 * @returns {Promise<DocumentRevision>} 文管文档修订历史DTO
 */
export function createDocumentRevision(dto: DocumentRevisionCreate): Promise<DocumentRevision> {
  return request<DocumentRevision>({
    url: `${DOCUMENT_REVISION_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新文管文档修订历史
 * @param {string} id 文管文档修订历史ID
 * @param {DocumentRevisionUpdate} dto 更新DTO
 * @returns {Promise<DocumentRevision>} 文管文档修订历史DTO
 */
export function updateDocumentRevision(id: string, dto: DocumentRevisionUpdate): Promise<DocumentRevision> {
  return request<DocumentRevision>({
    url: `${DOCUMENT_REVISION_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除文管文档修订历史
 * @param {string} id 文管文档修订历史ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteDocumentRevisionById(id: string): Promise<void> {
  return request({
    url: `${DOCUMENT_REVISION_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除文管文档修订历史
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteDocumentRevisionBatch(ids: string[]): Promise<void> {
  return request({
    url: `${DOCUMENT_REVISION_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取文管文档修订历史选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getDocumentRevisionOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${DOCUMENT_REVISION_API_BASE}/options`,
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
export function getDocumentRevisionTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${DOCUMENT_REVISION_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入文管文档修订历史
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importDocumentRevision(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${DOCUMENT_REVISION_API_BASE}/import`,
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
 * 导出文管文档修订历史
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportDocumentRevision(
  query?: DocumentRevisionQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${DOCUMENT_REVISION_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
