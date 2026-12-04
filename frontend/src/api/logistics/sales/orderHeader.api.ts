// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/sales
// 文件名称：orderHeader.api.ts
// 创建时间：2026-11-12
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/sales 模块 API（自动生成，请勿手改路由常量）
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
  SalesOrderHeader,
  SalesOrderHeaderCreate,
  SalesOrderHeaderQuery,
  SalesOrderHeaderStatus,
  SalesOrderHeaderUpdate
} from '@/types/logistics/sales/orderHeader.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktSalesOrderHeaders
 */
const SALES_ORDER_HEADER_API_BASE = 'TaktSalesOrderHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取销售订单列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<SalesOrderHeader>>} 分页结果
 */
export function getSalesOrderHeaderList(queryDto: SalesOrderHeaderQuery): Promise<TaktPagedResult<SalesOrderHeader>> {
  return request<TaktPagedResult<SalesOrderHeader>>({
    url: `${SALES_ORDER_HEADER_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取销售订单
 * @param {string} id 销售订单ID
 * @returns {Promise<SalesOrderHeader>} 销售订单DTO
 */
export function getSalesOrderHeaderById(id: string): Promise<SalesOrderHeader> {
  return request<SalesOrderHeader>({
    url: `${SALES_ORDER_HEADER_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建销售订单
 * @param {SalesOrderHeaderCreate} dto 创建DTO
 * @returns {Promise<SalesOrderHeader>} 销售订单DTO
 */
export function createSalesOrderHeader(dto: SalesOrderHeaderCreate): Promise<SalesOrderHeader> {
  return request<SalesOrderHeader>({
    url: `${SALES_ORDER_HEADER_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新销售订单
 * @param {string} id 销售订单ID
 * @param {SalesOrderHeaderUpdate} dto 更新DTO
 * @returns {Promise<SalesOrderHeader>} 销售订单DTO
 */
export function updateSalesOrderHeader(id: string, dto: SalesOrderHeaderUpdate): Promise<SalesOrderHeader> {
  return request<SalesOrderHeader>({
    url: `${SALES_ORDER_HEADER_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除销售订单
 * @param {string} id 销售订单ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteSalesOrderHeaderById(id: string): Promise<void> {
  return request({
    url: `${SALES_ORDER_HEADER_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除销售订单
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteSalesOrderHeaderBatch(ids: string[]): Promise<void> {
  return request({
    url: `${SALES_ORDER_HEADER_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新销售订单状态
 * @param {SalesOrderHeaderStatus} dto 状态 DTO
 * @returns {Promise<SalesOrderHeader>} 销售订单DTO
 */
export function updateSalesOrderHeaderStatus(dto: SalesOrderHeaderStatus): Promise<SalesOrderHeader> {
  return request<SalesOrderHeader>({
    url: `${SALES_ORDER_HEADER_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取销售订单选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getSalesOrderHeaderOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${SALES_ORDER_HEADER_API_BASE}/options`,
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
export function getSalesOrderHeaderTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${SALES_ORDER_HEADER_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入销售订单
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importSalesOrderHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${SALES_ORDER_HEADER_API_BASE}/import`,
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
 * 销售订单金额计算入参
 */
export interface SalesOrderRoundingRequest {
  /** 税码。为空时按 salesOrderHeaderId 读取主表税码 */
  taxCode?: string
  /** 销售订单主键 */
  salesOrderHeaderId?: string
  /** 明细数量、单价、价格单位 */
  lines: Array<{
    orderQuantity: number
    salesPerUnit: number
    salesUnitPrice: number
    isObsolete?: number
  }>
}

/**
 * 销售订单金额计算结果
 */
export interface SalesOrderRoundingResult {
  /** 订单总数量 */
  totalQuantity: number
  /** 订单总金额 */
  totalAmount: number
  /** 税费总金额 */
  taxAmount: number
  /** 实付金额（订单总金额 + 税费总金额） */
  actualAmount: number
  /** 明细金额，顺序与入参一致 */
  lines: Array<{
    untaxedAmount: number
    taxAmount: number
    taxIncludedAmount: number
    salesAmount: number
  }>
}

/**
 * 计算销售订单总数量、总金额、税费总金额及明细金额
 * @param {SalesOrderRoundingRequest} dto 税码与明细数量、单价、价格单位
 * @returns {Promise<SalesOrderRoundingResult>} 计算结果
 */
export function calculateSalesOrderRounding(dto: SalesOrderRoundingRequest): Promise<SalesOrderRoundingResult> {
  return request<SalesOrderRoundingResult>({
    url: 'TaktSales/order',
    method: 'post',
    data: dto,
  });
}

/**
 * 导出销售订单
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportSalesOrderHeader(
  query?: SalesOrderHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${SALES_ORDER_HEADER_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
