// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/quality/cost
// 文件名称：issueMeeting.api.ts
// 创建时间：2026-07-23
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/quality/cost 模块 API（自动生成，请勿手改路由常量）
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
  QualityIssueMeeting,
  QualityIssueMeetingCreate,
  QualityIssueMeetingObsolete,
  QualityIssueMeetingQuery,
  QualityIssueMeetingUpdate
} from '@/types/logistics/quality/cost/issueMeeting.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktQualityIssueMeetings
 */
const QUALITY_ISSUE_MEETING_API_BASE = 'TaktQualityIssueMeetings';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取质量问题会议调查试验费用明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<QualityIssueMeeting>>} 分页结果
 */
export function getQualityIssueMeetingList(queryDto: QualityIssueMeetingQuery): Promise<TaktPagedResult<QualityIssueMeeting>> {
  return request<TaktPagedResult<QualityIssueMeeting>>({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取质量问题会议调查试验费用明细
 * @param {string} id 质量问题会议调查试验费用明细ID
 * @returns {Promise<QualityIssueMeeting>} 质量问题会议调查试验费用明细DTO
 */
export function getQualityIssueMeetingById(id: string): Promise<QualityIssueMeeting> {
  return request<QualityIssueMeeting>({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建质量问题会议调查试验费用明细
 * @param {QualityIssueMeetingCreate} dto 创建DTO
 * @returns {Promise<QualityIssueMeeting>} 质量问题会议调查试验费用明细DTO
 */
export function createQualityIssueMeeting(dto: QualityIssueMeetingCreate): Promise<QualityIssueMeeting> {
  return request<QualityIssueMeeting>({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新质量问题会议调查试验费用明细
 * @param {string} id 质量问题会议调查试验费用明细ID
 * @param {QualityIssueMeetingUpdate} dto 更新DTO
 * @returns {Promise<QualityIssueMeeting>} 质量问题会议调查试验费用明细DTO
 */
export function updateQualityIssueMeeting(id: string, dto: QualityIssueMeetingUpdate): Promise<QualityIssueMeeting> {
  return request<QualityIssueMeeting>({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除质量问题会议调查试验费用明细
 * @param {string} id 质量问题会议调查试验费用明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteQualityIssueMeetingById(id: string): Promise<void> {
  return request({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除质量问题会议调查试验费用明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteQualityIssueMeetingBatch(ids: string[]): Promise<void> {
  return request({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新质量问题会议调查试验费用明细作废状态
 * @param {QualityIssueMeetingObsolete} dto 作废 DTO
 * @returns {Promise<QualityIssueMeeting>} 质量问题会议调查试验费用明细DTO
 */
export function updateQualityIssueMeetingObsolete(dto: QualityIssueMeetingObsolete): Promise<QualityIssueMeeting> {
  return request<QualityIssueMeeting>({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取质量问题会议调查试验费用明细选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getQualityIssueMeetingOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/options`,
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
export function getQualityIssueMeetingTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入质量问题会议调查试验费用明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importQualityIssueMeeting(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/import`,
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
 * 导出质量问题会议调查试验费用明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportQualityIssueMeeting(
  query?: QualityIssueMeetingQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${QUALITY_ISSUE_MEETING_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
