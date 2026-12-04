// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/human-resource/benefits
// 文件名称：benefitPlan.api.ts
// 创建时间：2026-08-28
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
  BenefitPlan,
  BenefitPlanCreate,
  BenefitPlanQuery,
  BenefitPlanStatus,
  BenefitPlanUpdate
} from '@/types/human-resource/benefits/benefitPlan.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktBenefitPlans
 */
const BENEFIT_PLAN_API_BASE = 'TaktBenefitPlans';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取员工福利方案列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<BenefitPlan>>} 分页结果
 */
export function getBenefitPlanList(queryDto: BenefitPlanQuery): Promise<TaktPagedResult<BenefitPlan>> {
  return request<TaktPagedResult<BenefitPlan>>({
    url: `${BENEFIT_PLAN_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取员工福利方案
 * @param {string} id 员工福利方案ID
 * @returns {Promise<BenefitPlan>} 员工福利方案DTO
 */
export function getBenefitPlanById(id: string): Promise<BenefitPlan> {
  return request<BenefitPlan>({
    url: `${BENEFIT_PLAN_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 创建员工福利方案
 * @param {BenefitPlanCreate} dto 创建DTO
 * @returns {Promise<BenefitPlan>} 员工福利方案DTO
 */
export function createBenefitPlan(dto: BenefitPlanCreate): Promise<BenefitPlan> {
  return request<BenefitPlan>({
    url: `${BENEFIT_PLAN_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新员工福利方案
 * @param {string} id 员工福利方案ID
 * @param {BenefitPlanUpdate} dto 更新DTO
 * @returns {Promise<BenefitPlan>} 员工福利方案DTO
 */
export function updateBenefitPlan(id: string, dto: BenefitPlanUpdate): Promise<BenefitPlan> {
  return request<BenefitPlan>({
    url: `${BENEFIT_PLAN_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除员工福利方案
 * @param {string} id 员工福利方案ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteBenefitPlanById(id: string): Promise<void> {
  return request({
    url: `${BENEFIT_PLAN_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除员工福利方案
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteBenefitPlanBatch(ids: string[]): Promise<void> {
  return request({
    url: `${BENEFIT_PLAN_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新员工福利方案状态
 * @param {BenefitPlanStatus} dto 状态 DTO
 * @returns {Promise<BenefitPlan>} 员工福利方案DTO
 */
export function updateBenefitPlanStatus(dto: BenefitPlanStatus): Promise<BenefitPlan> {
  return request<BenefitPlan>({
    url: `${BENEFIT_PLAN_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取员工福利方案选项列表
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getBenefitPlanOptions(
  plantCode?: string,
  keyword?: string
): Promise<TaktSelectOption[]> {
  const plant = plantCode?.trim()
  const kw = keyword?.trim()
  return request<TaktSelectOption[]>({
    url: `${BENEFIT_PLAN_API_BASE}/options`,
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
export function getBenefitPlanTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${BENEFIT_PLAN_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入员工福利方案
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importBenefitPlan(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${BENEFIT_PLAN_API_BASE}/import`,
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
 * 导出员工福利方案
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportBenefitPlan(
  query?: BenefitPlanQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${BENEFIT_PLAN_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
