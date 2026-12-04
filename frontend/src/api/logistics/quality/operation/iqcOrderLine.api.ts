// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/quality/operation
// 文件名称：iqcOrderLine.api.ts
// 创建时间：2026-07-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/quality/operation 模块 API（自动生成，请勿手改路由常量）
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
  IqcOrderLine,
  IqcOrderLineCreate,
  IqcOrderLineObsolete,
  IqcOrderLineQuery,
  IqcOrderLineStatus,
  IqcOrderLineUpdate
} from '@/types/logistics/quality/operation/iqcOrderLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktIqcOrderLines
 */
const IQC_ORDER_ITEM_API_BASE = 'TaktIqcOrderLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取进货检验单明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<IqcOrderLine>>} 分页结果
 */
export function getIqcOrderLineList(queryDto: IqcOrderLineQuery): Promise<TaktPagedResult<IqcOrderLine>> {
  return request<TaktPagedResult<IqcOrderLine>>({
    url: `${IQC_ORDER_ITEM_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取进货检验单明细
 * @param {string} id 进货检验单明细ID
 * @returns {Promise<IqcOrderLine>} 进货检验单明细DTO
 */
export function getIqcOrderLineById(id: string): Promise<IqcOrderLine> {
  return request<IqcOrderLine>({
    url: `${IQC_ORDER_ITEM_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建进货检验单明细
 * @param {IqcOrderLineCreate} dto 创建DTO
 * @returns {Promise<IqcOrderLine>} 进货检验单明细DTO
 */
export function createIqcOrderLine(dto: IqcOrderLineCreate): Promise<IqcOrderLine> {
  return request<IqcOrderLine>({
    url: `${IQC_ORDER_ITEM_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新进货检验单明细
 * @param {string} id 进货检验单明细ID
 * @param {IqcOrderLineUpdate} dto 更新DTO
 * @returns {Promise<IqcOrderLine>} 进货检验单明细DTO
 */
export function updateIqcOrderLine(id: string, dto: IqcOrderLineUpdate): Promise<IqcOrderLine> {
  return request<IqcOrderLine>({
    url: `${IQC_ORDER_ITEM_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除进货检验单明细
 * @param {string} id 进货检验单明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteIqcOrderLineById(id: string): Promise<void> {
  return request({
    url: `${IQC_ORDER_ITEM_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除进货检验单明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteIqcOrderLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${IQC_ORDER_ITEM_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新进货检验单明细状态
 * @param {IqcOrderLineStatus} dto 状态 DTO
 * @returns {Promise<IqcOrderLine>} 进货检验单明细DTO
 */
export function updateIqcOrderLineStatus(dto: IqcOrderLineStatus): Promise<IqcOrderLine> {
  return request<IqcOrderLine>({
    url: `${IQC_ORDER_ITEM_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新进货检验单明细作废状态
 * @param {IqcOrderLineObsolete} dto 作废 DTO
 * @returns {Promise<IqcOrderLine>} 进货检验单明细DTO
 */
export function updateIqcOrderLineObsolete(dto: IqcOrderLineObsolete): Promise<IqcOrderLine> {
  return request<IqcOrderLine>({
    url: `${IQC_ORDER_ITEM_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取进货检验单明细选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getIqcOrderLineOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${IQC_ORDER_ITEM_API_BASE}/options`,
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
export function getIqcOrderLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${IQC_ORDER_ITEM_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入进货检验单明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importIqcOrderLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${IQC_ORDER_ITEM_API_BASE}/import`,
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
 * 导出进货检验单明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportIqcOrderLine(
  query?: IqcOrderLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${IQC_ORDER_ITEM_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
