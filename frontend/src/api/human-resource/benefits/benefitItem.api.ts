// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/human-resource/benefits
// 文件名称：benefitItem.api.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/benefits 模块 API（自动生成，请勿手改路由常量）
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
  BenefitItem,
  BenefitItemCreate,
  BenefitItemQuery,
  BenefitItemSort,
  BenefitItemStatus,
  BenefitItemUpdate
} from '@/types/human-resource/benefits/benefitItem.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktBenefitItems
 */
const BENEFIT_ITEM_API_BASE = 'TaktBenefitItems';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取福利项目列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<BenefitItem>>} 分页结果
 */
export function getBenefitItemList(queryDto: BenefitItemQuery): Promise<TaktPagedResult<BenefitItem>> {
  return request<TaktPagedResult<BenefitItem>>({
    url: `${BENEFIT_ITEM_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取福利项目
 * @param {string} id 福利项目ID
 * @returns {Promise<BenefitItem>} 福利项目DTO
 */
export function getBenefitItemById(id: string): Promise<BenefitItem> {
  return request<BenefitItem>({
    url: `${BENEFIT_ITEM_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建福利项目
 * @param {BenefitItemCreate} dto 创建DTO
 * @returns {Promise<BenefitItem>} 福利项目DTO
 */
export function createBenefitItem(dto: BenefitItemCreate): Promise<BenefitItem> {
  return request<BenefitItem>({
    url: `${BENEFIT_ITEM_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新福利项目
 * @param {string} id 福利项目ID
 * @param {BenefitItemUpdate} dto 更新DTO
 * @returns {Promise<BenefitItem>} 福利项目DTO
 */
export function updateBenefitItem(id: string, dto: BenefitItemUpdate): Promise<BenefitItem> {
  return request<BenefitItem>({
    url: `${BENEFIT_ITEM_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除福利项目
 * @param {string} id 福利项目ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteBenefitItemById(id: string): Promise<void> {
  return request({
    url: `${BENEFIT_ITEM_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除福利项目
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteBenefitItemBatch(ids: string[]): Promise<void> {
  return request({
    url: `${BENEFIT_ITEM_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新福利项目状态
 * @param {BenefitItemStatus} dto 状态 DTO
 * @returns {Promise<BenefitItem>} 福利项目DTO
 */
export function updateBenefitItemStatus(dto: BenefitItemStatus): Promise<BenefitItem> {
  return request<BenefitItem>({
    url: `${BENEFIT_ITEM_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新福利项目排序
 * @param {BenefitItemSort} dto 排序DTO
 * @returns {Promise<BenefitItem>} 福利项目DTO
 */
export function updateBenefitItemSort(dto: BenefitItemSort): Promise<BenefitItem> {
  return request<BenefitItem>({
    url: `${BENEFIT_ITEM_API_BASE}/sort`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取福利项目选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getBenefitItemOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${BENEFIT_ITEM_API_BASE}/options`,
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
export function getBenefitItemTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${BENEFIT_ITEM_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入福利项目
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importBenefitItem(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${BENEFIT_ITEM_API_BASE}/import`,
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
 * 导出福利项目
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportBenefitItem(
  query?: BenefitItemQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${BENEFIT_ITEM_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
