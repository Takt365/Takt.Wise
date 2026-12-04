// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/mps
// 文件名称：masterProductionScheduleLine.api.ts
// 创建时间：2026-07-13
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
  MasterProductionScheduleLine,
  MasterProductionScheduleLineCreate,
  MasterProductionScheduleLineQuery,
  MasterProductionScheduleLineUpdate
} from '@/types/logistics/manufacturing/mps/masterProductionScheduleLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMasterProductionScheduleLines
 */
const MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE = 'TaktMasterProductionScheduleLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取主生产计划MPS行列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MasterProductionScheduleLine>>} 分页结果
 */
export function getMasterProductionScheduleLineList(queryDto: MasterProductionScheduleLineQuery): Promise<TaktPagedResult<MasterProductionScheduleLine>> {
  return request<TaktPagedResult<MasterProductionScheduleLine>>({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取主生产计划MPS行
 * @param {string} id 主生产计划MPS行ID
 * @returns {Promise<MasterProductionScheduleLine>} 主生产计划MPS行DTO
 */
export function getMasterProductionScheduleLineById(id: string): Promise<MasterProductionScheduleLine> {
  return request<MasterProductionScheduleLine>({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建主生产计划MPS行
 * @param {MasterProductionScheduleLineCreate} dto 创建DTO
 * @returns {Promise<MasterProductionScheduleLine>} 主生产计划MPS行DTO
 */
export function createMasterProductionScheduleLine(dto: MasterProductionScheduleLineCreate): Promise<MasterProductionScheduleLine> {
  return request<MasterProductionScheduleLine>({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新主生产计划MPS行
 * @param {string} id 主生产计划MPS行ID
 * @param {MasterProductionScheduleLineUpdate} dto 更新DTO
 * @returns {Promise<MasterProductionScheduleLine>} 主生产计划MPS行DTO
 */
export function updateMasterProductionScheduleLine(id: string, dto: MasterProductionScheduleLineUpdate): Promise<MasterProductionScheduleLine> {
  return request<MasterProductionScheduleLine>({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除主生产计划MPS行
 * @param {string} id 主生产计划MPS行ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMasterProductionScheduleLineById(id: string): Promise<void> {
  return request({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除主生产计划MPS行
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMasterProductionScheduleLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取主生产计划MPS行选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMasterProductionScheduleLineOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}/options`,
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
export function getMasterProductionScheduleLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入主生产计划MPS行
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMasterProductionScheduleLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}/import`,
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
 * 导出主生产计划MPS行
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMasterProductionScheduleLine(
  query?: MasterProductionScheduleLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MASTER_PRODUCTION_SCHEDULE_LINE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
