// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/output
// 文件名称：pcbaOutputHeader.api.ts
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
  OutputProductionStatQuery,
  PcbaOutputHeaderQuery
} from '@/types/logistics/manufacturing/output/outputProductionStatQuery.types';
import type {
  PcbaOutputHeader,
  PcbaOutputHeaderCreate,
  PcbaOutputHeaderUpdate
} from '@/types/logistics/manufacturing/output/pcbaOutputHeader.types';
import type {
  PcbaOutputHeaderProductionStat
} from '@/types/logistics/manufacturing/output/pcbaOutputHeaderProductionStat.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPcbaOutputHeaders
 */
const PCBA_OUTPUT_HEADER_API_BASE = 'TaktPcbaOutputHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取PCBA日报列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PcbaOutputHeader>>} 分页结果
 */
export function getPcbaOutputHeaderList(queryDto: PcbaOutputHeaderQuery): Promise<TaktPagedResult<PcbaOutputHeader>> {
  return request<TaktPagedResult<PcbaOutputHeader>>({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 获取 PCBA 生产统计（数据看板 production-stat）
 * @param {OutputProductionStatQuery} queryDto 查询 DTO
 * @returns {Promise<PcbaOutputHeaderProductionStat>} PCBA 生产统计
 */
export function getPcbaOutputHeaderProductionStat(queryDto: OutputProductionStatQuery): Promise<PcbaOutputHeaderProductionStat> {
  return request<PcbaOutputHeaderProductionStat>({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/production-stat`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取PCBA日报
 * @param {string} id PCBA日报ID
 * @returns {Promise<PcbaOutputHeader>} PCBA日报DTO
 */
export function getPcbaOutputHeaderById(id: string): Promise<PcbaOutputHeader> {
  return request<PcbaOutputHeader>({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建PCBA日报
 * @param {PcbaOutputHeaderCreate} dto 创建DTO
 * @returns {Promise<PcbaOutputHeader>} PCBA日报DTO
 */
export function createPcbaOutputHeader(dto: PcbaOutputHeaderCreate): Promise<PcbaOutputHeader> {
  return request<PcbaOutputHeader>({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新PCBA日报
 * @param {string} id PCBA日报ID
 * @param {PcbaOutputHeaderUpdate} dto 更新DTO
 * @returns {Promise<PcbaOutputHeader>} PCBA日报DTO
 */
export function updatePcbaOutputHeader(id: string, dto: PcbaOutputHeaderUpdate): Promise<PcbaOutputHeader> {
  return request<PcbaOutputHeader>({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除PCBA日报
 * @param {string} id PCBA日报ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePcbaOutputHeaderById(id: string): Promise<void> {
  return request({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除PCBA日报
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePcbaOutputHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取PCBA日报选项列表
 * @param {string} plantCode plantCode
 * @param {string} keyword keyword
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPcbaOutputHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/options`,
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
export function getPcbaOutputHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入PCBA日报
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPcbaOutputHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/import`,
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
 * 导出PCBA日报
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPcbaOutputHeader(
  query?: PcbaOutputHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PCBA_OUTPUT_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
