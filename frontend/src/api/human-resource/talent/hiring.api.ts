// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/human-resource/talent
// 文件名称：talentHiring.api.ts
// 创建时间：2026-06-09
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/talent 模块 API（自动生成，请勿手改路由常量）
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
  TalentHiring,
  TalentHiringCreate,
  TalentHiringQuery,
  TalentHiringUpdate
} from '@/types/human-resource/talent/hiring.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktTalentHirings
 */
const TALENT_HIRING_API_BASE = 'TaktTalentHirings';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取正式录用列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<TalentHiring>>} 分页结果
 */
export function getTalentHiringList(queryDto: TalentHiringQuery): Promise<TaktPagedResult<TalentHiring>> {
  return request<TaktPagedResult<TalentHiring>>({
    url: `${TALENT_HIRING_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取正式录用
 * @param {string} id 正式录用ID
 * @returns {Promise<TalentHiring>} 正式录用DTO
 */
export function getTalentHiringById(id: string): Promise<TalentHiring> {
  return request<TalentHiring>({
    url: `${TALENT_HIRING_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建正式录用
 * @param {TalentHiringCreate} dto 创建DTO
 * @returns {Promise<TalentHiring>} 正式录用DTO
 */
export function createTalentHiring(dto: TalentHiringCreate): Promise<TalentHiring> {
  return request<TalentHiring>({
    url: `${TALENT_HIRING_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新正式录用
 * @param {string} id 正式录用ID
 * @param {TalentHiringUpdate} dto 更新DTO
 * @returns {Promise<TalentHiring>} 正式录用DTO
 */
export function updateTalentHiring(id: string, dto: TalentHiringUpdate): Promise<TalentHiring> {
  return request<TalentHiring>({
    url: `${TALENT_HIRING_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除正式录用
 * @param {string} id 正式录用ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteTalentHiringById(id: string): Promise<void> {
  return request({
    url: `${TALENT_HIRING_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除正式录用
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteTalentHiringBatch(ids: string[]): Promise<void> {
  return request({
    url: `${TALENT_HIRING_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取正式录用选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getTalentHiringOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${TALENT_HIRING_API_BASE}/options`,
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
export function getTalentHiringTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${TALENT_HIRING_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入正式录用
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importTalentHiring(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${TALENT_HIRING_API_BASE}/import`,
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
 * 导出正式录用
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportTalentHiring(
  query?: TalentHiringQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${TALENT_HIRING_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
