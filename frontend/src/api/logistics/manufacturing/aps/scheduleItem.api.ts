// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/aps
// 文件名称：scheduleItem.api.ts
// 创建时间：2026-07-24
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/aps 模块 API（自动生成，请勿手改路由常量）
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
  ApsScheduleLine,
  ApsScheduleLineCreate,
  ApsScheduleLineObsolete,
  ApsScheduleLineQuery,
  ApsScheduleLineStatus,
  ApsScheduleLineUpdate
} from '@/types/logistics/manufacturing/aps/scheduleItem.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktApsScheduleLines
 */
const APS_SCHEDULE_ITEM_API_BASE = 'TaktApsScheduleLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取APS排程明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<ApsScheduleLine>>} 分页结果
 */
export function getApsScheduleLineList(queryDto: ApsScheduleLineQuery): Promise<TaktPagedResult<ApsScheduleLine>> {
  return request<TaktPagedResult<ApsScheduleLine>>({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取APS排程明细
 * @param {string} id APS排程明细ID
 * @returns {Promise<ApsScheduleLine>} APS排程明细DTO
 */
export function getApsScheduleLineById(id: string): Promise<ApsScheduleLine> {
  return request<ApsScheduleLine>({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建APS排程明细
 * @param {ApsScheduleLineCreate} dto 创建DTO
 * @returns {Promise<ApsScheduleLine>} APS排程明细DTO
 */
export function createApsScheduleLine(dto: ApsScheduleLineCreate): Promise<ApsScheduleLine> {
  return request<ApsScheduleLine>({
    url: `${APS_SCHEDULE_ITEM_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新APS排程明细
 * @param {string} id APS排程明细ID
 * @param {ApsScheduleLineUpdate} dto 更新DTO
 * @returns {Promise<ApsScheduleLine>} APS排程明细DTO
 */
export function updateApsScheduleLine(id: string, dto: ApsScheduleLineUpdate): Promise<ApsScheduleLine> {
  return request<ApsScheduleLine>({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除APS排程明细
 * @param {string} id APS排程明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteApsScheduleLineById(id: string): Promise<void> {
  return request({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除APS排程明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteApsScheduleLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新APS排程明细状态
 * @param {ApsScheduleLineStatus} dto 状态 DTO
 * @returns {Promise<ApsScheduleLine>} APS排程明细DTO
 */
export function updateApsScheduleLineStatus(dto: ApsScheduleLineStatus): Promise<ApsScheduleLine> {
  return request<ApsScheduleLine>({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新APS排程明细作废状态
 * @param {ApsScheduleLineObsolete} dto 作废 DTO
 * @returns {Promise<ApsScheduleLine>} APS排程明细DTO
 */
export function updateApsScheduleLineObsolete(dto: ApsScheduleLineObsolete): Promise<ApsScheduleLine> {
  return request<ApsScheduleLine>({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取APS排程明细选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getApsScheduleLineOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/options`,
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
export function getApsScheduleLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入APS排程明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importApsScheduleLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/import`,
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
 * 导出APS排程明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportApsScheduleLine(
  query?: ApsScheduleLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${APS_SCHEDULE_ITEM_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
