// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/serial
// 文件名称：outboundLine.api.ts
// 创建时间：2026-07-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/serial 模块 API（自动生成，请勿手改路由常量）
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
  SerialOutboundLine,
  SerialOutboundLineCreate,
  SerialOutboundLineObsolete,
  SerialOutboundLineQuery,
  SerialOutboundLineUpdate
} from '@/types/logistics/serial/outboundLine.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktSerialOutboundLines
 */
const SERIAL_OUTBOUND_ITEM_API_BASE = 'TaktSerialOutboundLines';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取序列号出库明细列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<SerialOutboundLine>>} 分页结果
 */
export function getSerialOutboundLineList(queryDto: SerialOutboundLineQuery): Promise<TaktPagedResult<SerialOutboundLine>> {
  return request<TaktPagedResult<SerialOutboundLine>>({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取序列号出库明细
 * @param {string} id 序列号出库明细ID
 * @returns {Promise<SerialOutboundLine>} 序列号出库明细DTO
 */
export function getSerialOutboundLineById(id: string): Promise<SerialOutboundLine> {
  return request<SerialOutboundLine>({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建序列号出库明细
 * @param {SerialOutboundLineCreate} dto 创建DTO
 * @returns {Promise<SerialOutboundLine>} 序列号出库明细DTO
 */
export function createSerialOutboundLine(dto: SerialOutboundLineCreate): Promise<SerialOutboundLine> {
  return request<SerialOutboundLine>({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新序列号出库明细
 * @param {string} id 序列号出库明细ID
 * @param {SerialOutboundLineUpdate} dto 更新DTO
 * @returns {Promise<SerialOutboundLine>} 序列号出库明细DTO
 */
export function updateSerialOutboundLine(id: string, dto: SerialOutboundLineUpdate): Promise<SerialOutboundLine> {
  return request<SerialOutboundLine>({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除序列号出库明细
 * @param {string} id 序列号出库明细ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteSerialOutboundLineById(id: string): Promise<void> {
  return request({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除序列号出库明细
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteSerialOutboundLineBatch(ids: string[]): Promise<void> {
  return request({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新序列号出库明细作废状态
 * @param {SerialOutboundLineObsolete} dto 作废 DTO
 * @returns {Promise<SerialOutboundLine>} 序列号出库明细DTO
 */
export function updateSerialOutboundLineObsolete(dto: SerialOutboundLineObsolete): Promise<SerialOutboundLine> {
  return request<SerialOutboundLine>({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/obsolete`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取产品序列号出库明细选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getSerialOutboundLineOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/options`,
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
export function getSerialOutboundLineTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入序列号出库明细
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importSerialOutboundLine(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/import`,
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
 * 导出序列号出库明细
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportSerialOutboundLine(
  query?: SerialOutboundLineQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${SERIAL_OUTBOUND_ITEM_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
