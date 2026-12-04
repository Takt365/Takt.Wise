// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/defect
// 文件名称：pcbaInspectionLine.api.ts
// 创建时间：2026-07-09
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
  PcbaInspectionLine,
  PcbaInspectionLineCreate,
  PcbaInspectionLineObsolete,
  PcbaInspectionLineQuery,
  PcbaInspectionLineStatus,
  PcbaInspectionLineUpdate
} from '@/types/logistics/manufacturing/defect/pcbaInspectionLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktPcbaInspectionLines
 */
const PCBA_INSPECTION_DETAIL_API_BASE = 'TaktPcbaInspectionLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取PCBA检查明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<PcbaInspectionLine>>} 分页结果
 */
export function getPcbaInspectionLineList(queryDto: PcbaInspectionLineQuery): Promise<TaktPagedResult<PcbaInspectionLine>> {
  return request<TaktPagedResult<PcbaInspectionLine>>({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取PCBA检查明细
 * @param {string} id PCBA检查明细ID
 * @returns {Promise<PcbaInspectionLine>} PCBA检查明细DTO
 */
export function getPcbaInspectionLineById(id: string): Promise<PcbaInspectionLine> {
  return request<PcbaInspectionLine>({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建PCBA检查明细
 * @param {PcbaInspectionLineCreate} dto 创建DTO
 * @returns {Promise<PcbaInspectionLine>} PCBA检查明细DTO
 */
export function createPcbaInspectionLine(dto: PcbaInspectionLineCreate): Promise<PcbaInspectionLine> {
  return request<PcbaInspectionLine>({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新PCBA检查明细
 * @param {string} id PCBA检查明细ID
 * @param {PcbaInspectionLineUpdate} dto 更新DTO
 * @returns {Promise<PcbaInspectionLine>} PCBA检查明细DTO
 */
export function updatePcbaInspectionLine(id: string, dto: PcbaInspectionLineUpdate): Promise<PcbaInspectionLine> {
  return request<PcbaInspectionLine>({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除PCBA检查明细
 * @param {string} id PCBA检查明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deletePcbaInspectionLineById(id: string): Promise<void> {
  return request({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除PCBA检查明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deletePcbaInspectionLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新PCBA检查明细状态
 * @param {PcbaInspectionLineStatus} dto 状态 DTO
 * @returns {Promise<PcbaInspectionLine>} PCBA检查明细DTO
 */
export function updatePcbaInspectionLineStatus(dto: PcbaInspectionLineStatus): Promise<PcbaInspectionLine> {
  return request<PcbaInspectionLine>({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新PCBA检查明细作废状态
 * @param {PcbaInspectionLineObsolete} dto 作废 DTO
 * @returns {Promise<PcbaInspectionLine>} PCBA检查明细DTO
 */
export function updatePcbaInspectionLineObsolete(dto: PcbaInspectionLineObsolete): Promise<PcbaInspectionLine> {
  return request<PcbaInspectionLine>({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取PCBA检查明细选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getPcbaInspectionLineOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/options`,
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
export function getPcbaInspectionLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入PCBA检查明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importPcbaInspectionLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/import`,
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
 * 导出PCBA检查明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportPcbaInspectionLine(
  query?: PcbaInspectionLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${PCBA_INSPECTION_DETAIL_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
