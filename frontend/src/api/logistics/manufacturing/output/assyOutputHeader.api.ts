// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/output
// 文件名称：assyOutputHeader.api.ts
// 创建时间：2026-11-13
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/output 模块 API（自动生成，请勿手改路由常量）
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
  AssyOutputHeader,
  AssyOutputHeaderCreate,
  AssyOutputHeaderQuery,
  AssyOutputHeaderUpdate
} from '@/types/logistics/manufacturing/output/assyOutputHeader.types';
import type {
  string
} from '@/types/logistics/manufacturing/output/string.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktAssyOutputHeaders
 */
const ASSY_OUTPUT_HEADER_API_BASE = 'TaktAssyOutputHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取组立日报列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<AssyOutputHeader>>} 分页结果
 */
export function getAssyOutputHeaderList(queryDto: AssyOutputHeaderQuery): Promise<TaktPagedResult<AssyOutputHeader>> {
  return request<TaktPagedResult<AssyOutputHeader>>({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取组立日报
 * @param {string} id 组立日报ID
 * @returns {Promise<AssyOutputHeader>} 组立日报DTO
 */
export function getAssyOutputHeaderById(id: string): Promise<AssyOutputHeader> {
  return request<AssyOutputHeader>({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 获取组立日报新增时固定的生产时段列表（13 条）
 * @returns {Promise<string[]>} 生产时段字符串列表
 */
export function getAssyOutputHeaderDefaultTimePeriods(): Promise<string[]> {
  return request<string[]>({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/default-time-periods`,
    method: 'get',
  });
}

/**
 * 预览下一组立返工虚拟工单号（RWP+yyMMdd+序号；不落库）
 * @param prodDate 生产日期 YYYY-MM-DD（可选）
 * @returns {Promise<string>} 工单号
 */
export function getAssyOutputHeaderNextReworkProdOrderCode(prodDate?: string): Promise<string> {
  const date = prodDate?.trim()?.slice(0, 10)
  return request<string>({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/next-rework-prod-order-code`,
    method: 'get',
    params: {
      ...(date ? { prodDate: date } : {}),
    },
  })
}

/**
 * 创建组立日报
 * @param {AssyOutputHeaderCreate} dto 创建DTO
 * @returns {Promise<AssyOutputHeader>} 组立日报DTO
 */
export function createAssyOutputHeader(dto: AssyOutputHeaderCreate): Promise<AssyOutputHeader> {
  return request<AssyOutputHeader>({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新组立日报
 * @param {string} id 组立日报ID
 * @param {AssyOutputHeaderUpdate} dto 更新DTO
 * @returns {Promise<AssyOutputHeader>} 组立日报DTO
 */
export function updateAssyOutputHeader(id: string, dto: AssyOutputHeaderUpdate): Promise<AssyOutputHeader> {
  return request<AssyOutputHeader>({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除组立日报
 * @param {string} id 组立日报ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteAssyOutputHeaderById(id: string): Promise<void> {
  return request({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除组立日报
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteAssyOutputHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取组立日报选项列表
 * @param {string} plantCode plantCode
 * @param {string} keyword keyword
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getAssyOutputHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/options`,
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
export function getAssyOutputHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入组立日报
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importAssyOutputHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/import`,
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
 * 导出组立日报
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportAssyOutputHeader(
  query?: AssyOutputHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${ASSY_OUTPUT_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
