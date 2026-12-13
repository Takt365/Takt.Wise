// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/sales
// 文件名称：quotation.api.ts
// 创建时间：2026-09-04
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
  SalesQuotationConvertToOrder,
  SalesQuotationHeader,
  SalesQuotationHeaderCreate,
  SalesQuotationHeaderQuery,
  SalesQuotationHeaderStatus,
  SalesQuotationHeaderUpdate,
  SalesQuotationMaterialBreakdown,
  SalesQuotationModelBreakdown,
  SalesQuotationProductProfit,
  SalesQuotationQuery
} from '@/types/logistics/sales/quotationHeader.types';
import type { SalesQuotationComponent } from '@/types/logistics/sales/quotationComponent.types';
import type { SalesQuotationOperation } from '@/types/logistics/sales/quotationOperation.types';
import type {
  SalesQuotationTooling,
  SalesQuotationToolingSave,
} from '@/types/logistics/sales/quotationTooling.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktSalesQuotationHeaders
 */
const SALES_QUOTATION_API_BASE = 'TaktSalesQuotationHeaders';

// ========================================
// 基础 CRUD
// ========================================

/**
 * 获取销售报价列表（分页）
 * @param {any} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<SalesQuotationHeader>>} 分页结果
 */
export function getSalesQuotationList(queryDto: SalesQuotationQuery): Promise<TaktPagedResult<SalesQuotationHeader>> {
  return request<TaktPagedResult<SalesQuotationHeader>>({
    url: `${SALES_QUOTATION_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取销售报价
 * @param {string} id 销售报价ID
 * @returns {Promise<SalesQuotationHeader>} 销售报价DTO
 */
export function getSalesQuotationById(id: string): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}/{id:long}`,
    method: 'get',
    params: {
      id
    },
  });
}

/**
 * 创建销售报价
 * @param {SalesQuotationHeaderCreate} dto 创建DTO
 * @returns {Promise<SalesQuotationHeader>} 销售报价DTO
 */
export function createSalesQuotationHeader(dto: SalesQuotationHeaderCreate): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新销售报价
 * @param {string} id 销售报价ID
 * @param {SalesQuotationHeaderUpdate} dto 更新DTO
 * @returns {Promise<SalesQuotationHeader>} 销售报价DTO
 */
export function updateSalesQuotationHeader(id: string, dto: SalesQuotationHeaderUpdate): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * BOM 驱动重算销售报价成本
 * @param {string} id 销售报价主表 Id
 * @returns {Promise<SalesQuotationHeader>} 重算后的报价
 */
export function recalculateSalesQuotationCost(id: string): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}/${id}/recalculate-cost`,
    method: 'post',
  });
}

/**
 * 按成品/半成品行获取 BOM 构成组件快照
 * @param {string} productId 成品/半成品行 Id
 * @returns {Promise<SalesQuotationComponent[]>} BOM 构成组件
 */
export function getSalesQuotationComponentsByProductId(productId: string): Promise<SalesQuotationComponent[]> {
  return request<SalesQuotationComponent[]>({
    url: `${SALES_QUOTATION_API_BASE}/components`,
    method: 'get',
    params: { productId },
  });
}

/**
 * 按成品行获取工序快照
 * @param {string} productId 成品行 Id
 * @returns {Promise<SalesQuotationOperation[]>} 工序列表
 */
export function getSalesQuotationOperationsByProductId(productId: string): Promise<SalesQuotationOperation[]> {
  return request<SalesQuotationOperation[]>({
    url: `${SALES_QUOTATION_API_BASE}/operations`,
    method: 'get',
    params: { productId },
  });
}

/**
 * 按工厂物料预览上月 BOM 构成、标准工时与模具装备清单
 * @param params 物料、工厂与费率
 * @param params.materialCode 物料编码
 * @param params.plantCode 工厂代码
 * @param params.laborHourRate 人工小时费率
 * @param params.manufacturingHourRate 制造小时费率
 * @returns {Promise<SalesQuotationMaterialBreakdown>} 构成、工序、模具装备
 */
/**
 * 按机种预览上月成品/半成品；includeBomDetails=true 时再带 BOM/工序/模具装备
 * @param params 机种、工厂、费率；includeBomDetails 默认 true
 * @returns {Promise<SalesQuotationModelBreakdown>} 成品行、组件、工序、模具装备
 */
export function previewSalesQuotationModelBreakdown(params: {
  modelCode: string
  plantCode: string
  laborHourRate?: number
  manufacturingHourRate?: number
  /** false=仅成品行（选机种）；true=切到构成/工序/模具装备后再拉 */
  includeBomDetails?: boolean
  /** 构成页码（从 1） */
  componentPageIndex?: number
  /** 构成每页大小 */
  componentPageSize?: number
  /** true=仅采购件 F 判定行（共通/专用详情） */
  shareJudgmentOnly?: boolean
}): Promise<SalesQuotationModelBreakdown> {
  return request<SalesQuotationModelBreakdown>({
    url: `${SALES_QUOTATION_API_BASE}/model-breakdown`,
    method: 'get',
    params,
  });
}

export function previewSalesQuotationMaterialBreakdown(params: {
  materialCode: string
  plantCode: string
  laborHourRate?: number
  manufacturingHourRate?: number
}): Promise<SalesQuotationMaterialBreakdown> {
  return request<SalesQuotationMaterialBreakdown>({
    url: `${SALES_QUOTATION_API_BASE}/material-breakdown`,
    method: 'get',
    params,
  });
}

/**
 * 按成品行获取模具装备明细
 * @param {string} productId 成品行 Id
 * @returns {Promise<SalesQuotationTooling[]>} 模具装备明细
 */
export function getSalesQuotationToolingsByProductId(productId: string): Promise<SalesQuotationTooling[]> {
  return request<SalesQuotationTooling[]>({
    url: `${SALES_QUOTATION_API_BASE}/toolings`,
    method: 'get',
    params: { productId },
  });
}

/**
 * 保存成品行模具装备明细并重算
 * @param {SalesQuotationToolingSave} dto 模具装备明细
 * @returns {Promise<SalesQuotationHeader>} 报价主表
 */
export function saveSalesQuotationToolings(dto: SalesQuotationToolingSave): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}/toolings`,
    method: 'put',
    data: dto,
  });
}

/**
 * 更新产品行利润率并重算（汇总写入 Product）
 * @param {SalesQuotationProductProfit} dto 利润率
 * @returns {Promise<SalesQuotationHeader>} 报价主表
 */
export function updateSalesQuotationProductProfitRate(dto: SalesQuotationProductProfit): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}/profit-rate`,
    method: 'put',
    data: dto,
  });
}

/**
 * 提交销售报价审批
 * @param {string} id 报价主表 Id
 * @returns {Promise<SalesQuotationHeader>} 报价主表
 */
export function submitSalesQuotationForApproval(id: string): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}/${id}/submit`,
    method: 'post',
  });
}

/**
 * 客户确认销售报价
 * @param {string} id 报价主表 Id
 * @returns {Promise<SalesQuotationHeader>} 报价主表
 */
export function confirmSalesQuotation(id: string): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}/${id}/confirm`,
    method: 'post',
  });
}

/**
 * 报价转销售订单
 * @param {SalesQuotationConvertToOrder} dto 转单参数
 * @returns {Promise<SalesQuotationHeader>} 报价主表
 */
export function convertSalesQuotationToOrder(dto: SalesQuotationConvertToOrder): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}/convert-to-order`,
    method: 'post',
    data: dto,
  });
}

/**
 * 删除销售报价
 * @param {string} id 销售报价ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteSalesQuotationById(id: string): Promise<void> {
  return request({
    url: `${SALES_QUOTATION_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除销售报价
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteSalesQuotationBatch(ids: string[]): Promise<void> {
  return request({
    url: `${SALES_QUOTATION_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 更新销售报价状态
 * @param {SalesQuotationHeaderStatus} dto 状态 DTO
 * @returns {Promise<SalesQuotationHeader>} 销售报价DTO
 */
export function updateSalesQuotationStatus(dto: SalesQuotationHeaderStatus): Promise<SalesQuotationHeader> {
  return request<SalesQuotationHeader>({
    url: `${SALES_QUOTATION_API_BASE}/status`,
    method: 'put',
    data: dto,
  });
}

// ========================================
// 选项
// ========================================

/**
 * 获取销售报价选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getSalesQuotationOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${SALES_QUOTATION_API_BASE}/options`,
    method: 'get',
    params: {
      plantCode,
      keyword
    },
  });
}

/**
 * 销售报价金额计算入参
 */
export interface SalesQuotationRoundingRequest {
  /** 税码。为空时按 salesQuotationHeaderId 读取主表税码 */
  taxCode?: string
  /** 销售报价主键 */
  salesQuotationHeaderId?: string
  /** 主表折扣金额 */
  discountAmount?: number
  /** 明细数量、单价、折扣 */
  lines: Array<{
    quotationQuantity: number
    salesPerUnit: number
    quotationUnitPrice: number
    quotationUnitPriceMoving?: number
    quotationUnitPriceStandard?: number
    quotationUnitPricePurchase?: number
    discountRate?: number
    discountAmount?: number
    isObsolete?: number
  }>
}

/**
 * 销售报价金额计算结果
 */
export interface SalesQuotationRoundingResult {
  /** 报价总数量 */
  totalQuantity: number
  /** 税费总金额 */
  taxAmount: number
  /** 移动报价总金额 */
  totalAmountMoving: number
  /** 移动报价实付金额 */
  actualAmountMoving: number
  /** 标准报价总金额 */
  totalAmountStandard: number
  /** 标准报价实付金额 */
  actualAmountStandard: number
  /** 采购报价总金额 */
  totalAmountPurchase: number
  /** 采购报价实付金额 */
  actualAmountPurchase: number
  /** 明细金额，顺序与入参一致 */
  lines: Array<{
    discountAmount: number
    untaxedAmount: number
    taxAmount: number
    taxIncludedAmount: number
    quotationAmountMoving: number
    quotationAmountStandard: number
    quotationAmountPurchase: number
  }>
}

/**
 * 计算销售报价总数量、税费总金额、三套报价金额及明细金额
 * @param {SalesQuotationRoundingRequest} dto 税码、主表折扣与明细数量、单价、折扣
 * @returns {Promise<SalesQuotationRoundingResult>} 计算结果
 */
export function calculateSalesQuotationRounding(dto: SalesQuotationRoundingRequest): Promise<SalesQuotationRoundingResult> {
  return request<SalesQuotationRoundingResult>({
    url: 'TaktSales/quotation',
    method: 'post',
    data: dto,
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
export function getSalesQuotationTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${SALES_QUOTATION_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入销售报价
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importSalesQuotationHeader(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);
  
  return request({
    url: `${SALES_QUOTATION_API_BASE}/import`,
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
 * 导出销售报价
 * @param {any} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportSalesQuotationHeader(
  query?: SalesQuotationHeaderQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${SALES_QUOTATION_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
