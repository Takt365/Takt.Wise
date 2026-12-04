// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/human-resource/performance
// 文件名称：perfPlan.api.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/performance 模块 API（自动生成，请勿手改路由常量）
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
  PerfPlan,
  PerfPlanCreate,
  PerfPlanQuery,
  PerfPlanSort,
  PerfPlanStatus,
  PerfPlanUpdate
} from '@/types/human-resource/performance/perfPlan.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPerfPlans
 */
const PERF_PLAN_API_BASE = 'TaktPerfPlans';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取绩效方案指标列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PerfPlan>>} 分页结果
 */
export function getPerfPlanList(queryDto: PerfPlanQuery): Promise<TaktPagedResult<PerfPlan>> {
  return request<TaktPagedResult<PerfPlan>>({
    url: `${PERF_PLAN_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取绩效方案指标
 * @param {string} id 绩效方案指标ID
 * @returns {Promise<PerfPlan>} 绩效方案指标DTO
 */
export function getPerfPlanById(id: string): Promise<PerfPlan> {
  return request<PerfPlan>({
    url: `${PERF_PLAN_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建绩效方案指标
 * @param {PerfPlanCreate} dto 创建DTO
 * @returns {Promise<PerfPlan>} 绩效方案指标DTO
 */
export function createPerfPlan(dto: PerfPlanCreate): Promise<PerfPlan> {
  return request<PerfPlan>({
    url: `${PERF_PLAN_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新绩效方案指标
 * @param {string} id 绩效方案指标ID
 * @param {PerfPlanUpdate} dto 更新DTO
 * @returns {Promise<PerfPlan>} 绩效方案指标DTO
 */
export function updatePerfPlan(id: string, dto: PerfPlanUpdate): Promise<PerfPlan> {
  return request<PerfPlan>({
    url: `${PERF_PLAN_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除绩效方案指标
 * @param {string} id 绩效方案指标ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePerfPlanById(id: string): Promise<void> {
  return request({
    url: `${PERF_PLAN_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除绩效方案指标
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePerfPlanBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PERF_PLAN_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新绩效方案指标状态
 * @param {PerfPlanStatus} dto 状态 DTO
 * @returns {Promise<PerfPlan>} 绩效方案指标DTO
 */
export function updatePerfPlanStatus(dto: PerfPlanStatus): Promise<PerfPlan> {
  return request<PerfPlan>({
    url: `${PERF_PLAN_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新绩效方案指标排序
 * @param {PerfPlanSort} dto 排序DTO
 * @returns {Promise<PerfPlan>} 绩效方案指标DTO
 */
export function updatePerfPlanSort(dto: PerfPlanSort): Promise<PerfPlan> {
  return request<PerfPlan>({
    url: `${PERF_PLAN_API_BASE}/sort`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取绩效方案指标选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPerfPlanOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${PERF_PLAN_API_BASE}/options`,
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
export function getPerfPlanTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PERF_PLAN_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入绩效方案指标
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPerfPlan(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PERF_PLAN_API_BASE}/import`,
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
 * 导出绩效方案指标
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPerfPlan(
  query?: PerfPlanQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PERF_PLAN_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
