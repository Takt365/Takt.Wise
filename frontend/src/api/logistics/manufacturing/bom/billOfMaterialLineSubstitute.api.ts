// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/bom
// 文件名称：billOfMaterialLineSubstitute.api.ts
// 创建时间：2026-08-28
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/bom 模块 API（自动生成，请勿手改路由常量）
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
  BillOfMaterialLineSubstitute,
  BillOfMaterialLineSubstituteCreate,
  BillOfMaterialLineSubstituteObsolete,
  BillOfMaterialLineSubstituteQuery,
  BillOfMaterialLineSubstituteUpdate
} from '@/types/logistics/manufacturing/bom/billOfMaterialLineSubstitute.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktBillOfMaterialLineSubstitutes
 */
const BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE = 'TaktBillOfMaterialLineSubstitutes';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取BOM替代料列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<BillOfMaterialLineSubstitute>>} 分页结果
 */
export function getBillOfMaterialLineSubstituteList(queryDto: BillOfMaterialLineSubstituteQuery): Promise<TaktPagedResult<BillOfMaterialLineSubstitute>> {
  return request<TaktPagedResult<BillOfMaterialLineSubstitute>>({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取BOM替代料
 * @param {string} id BOM替代料ID
 * @returns {Promise<BillOfMaterialLineSubstitute>} BOM替代料DTO
 */
export function getBillOfMaterialLineSubstituteById(id: string): Promise<BillOfMaterialLineSubstitute> {
  return request<BillOfMaterialLineSubstitute>({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建BOM替代料
 * @param {BillOfMaterialLineSubstituteCreate} dto 创建DTO
 * @returns {Promise<BillOfMaterialLineSubstitute>} BOM替代料DTO
 */
export function createBillOfMaterialLineSubstitute(dto: BillOfMaterialLineSubstituteCreate): Promise<BillOfMaterialLineSubstitute> {
  return request<BillOfMaterialLineSubstitute>({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新BOM替代料
 * @param {string} id BOM替代料ID
 * @param {BillOfMaterialLineSubstituteUpdate} dto 更新DTO
 * @returns {Promise<BillOfMaterialLineSubstitute>} BOM替代料DTO
 */
export function updateBillOfMaterialLineSubstitute(id: string, dto: BillOfMaterialLineSubstituteUpdate): Promise<BillOfMaterialLineSubstitute> {
  return request<BillOfMaterialLineSubstitute>({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除BOM替代料
 * @param {string} id BOM替代料ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteBillOfMaterialLineSubstituteById(id: string): Promise<void> {
  return request({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除BOM替代料
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteBillOfMaterialLineSubstituteBatch(ids: string[]): Promise<void> {
  return request({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新BOM替代料作废状态
 * @param {BillOfMaterialLineSubstituteObsolete} dto 作废 DTO
 * @returns {Promise<BillOfMaterialLineSubstitute>} BOM替代料DTO
 */
export function updateBillOfMaterialLineSubstituteObsolete(dto: BillOfMaterialLineSubstituteObsolete): Promise<BillOfMaterialLineSubstitute> {
  return request<BillOfMaterialLineSubstitute>({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取BOM替代料选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getBillOfMaterialLineSubstituteOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/options`,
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
export function getBillOfMaterialLineSubstituteTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入BOM替代料
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importBillOfMaterialLineSubstitute(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/import`,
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
 * 导出BOM替代料
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportBillOfMaterialLineSubstitute(
  query?: BillOfMaterialLineSubstituteQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${BILL_OF_MATERIAL_LINE_SUBSTITUTE_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
