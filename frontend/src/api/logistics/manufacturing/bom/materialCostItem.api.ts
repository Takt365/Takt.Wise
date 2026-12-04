// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/bom
// 文件名称：materialCostItem.api.ts
// 创建时间：2026-08-11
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
  BomMaterialCostLine,
  BomMaterialCostLineCreate,
  BomMaterialCostLineQuery,
  BomMaterialCostLineUpdate
} from '@/types/logistics/manufacturing/bom/materialCostItem.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktBomMaterialCostLines
 */
const BOM_MATERIAL_COST_ITEM_API_BASE = 'TaktBomMaterialCostLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取材料成本明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<BomMaterialCostLine>>} 分页结果
 */
export function getBomMaterialCostLineList(queryDto: BomMaterialCostLineQuery): Promise<TaktPagedResult<BomMaterialCostLine>> {
  return request<TaktPagedResult<BomMaterialCostLine>>({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取材料成本明细
 * @param {string} id 材料成本明细ID
 * @returns {Promise<BomMaterialCostLine>} 材料成本明细DTO
 */
export function getBomMaterialCostLineById(id: string): Promise<BomMaterialCostLine> {
  return request<BomMaterialCostLine>({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建材料成本明细
 * @param {BomMaterialCostLineCreate} dto 创建DTO
 * @returns {Promise<BomMaterialCostLine>} 材料成本明细DTO
 */
export function createBomMaterialCostLine(dto: BomMaterialCostLineCreate): Promise<BomMaterialCostLine> {
  return request<BomMaterialCostLine>({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新材料成本明细
 * @param {string} id 材料成本明细ID
 * @param {BomMaterialCostLineUpdate} dto 更新DTO
 * @returns {Promise<BomMaterialCostLine>} 材料成本明细DTO
 */
export function updateBomMaterialCostLine(id: string, dto: BomMaterialCostLineUpdate): Promise<BomMaterialCostLine> {
  return request<BomMaterialCostLine>({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除材料成本明细
 * @param {string} id 材料成本明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteBomMaterialCostLineById(id: string): Promise<void> {
  return request({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除材料成本明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteBomMaterialCostLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取材料成本选项列表（按产品编码去重，可选按工厂过滤）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getBomMaterialCostLineOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}/options`,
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
export function getBomMaterialCostLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入材料成本明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importBomMaterialCostLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}/import`,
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
 * 导出材料成本明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportBomMaterialCostLine(
  query?: BomMaterialCostLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${BOM_MATERIAL_COST_ITEM_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
