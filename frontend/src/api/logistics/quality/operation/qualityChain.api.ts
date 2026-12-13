// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/api/logistics/quality/operation
// 文件名称：qualityChain.api.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：品质编排 API（工单→IPQC、销售订单→FQC）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request'

const QUALITY_CHAIN_API_BASE = '/api/TaktQualityChain'

/**
 * 工单生成 IPQC 请求
 */
export interface IpqcFromProductionOrderRequest {
  productionOrderId: string
  processCode?: string
  processName?: string
}

/**
 * IPQC 生成结果
 */
export interface IpqcFromProductionOrderResult {
  ipqcOrder: { id?: string; ipqcOrderCode?: string; [key: string]: unknown }
}

/**
 * FQC 生成结果
 */
export interface FqcFromSalesOrderResult {
  fqcOrder: { id?: string; fqcOrderCode?: string; [key: string]: unknown }
}

/**
 * 生产工单生成 IPQC
 * @param requestBody 请求
 * @returns {Promise<IpqcFromProductionOrderResult>}
 */
export function createIpqcFromProductionOrder(
  requestBody: IpqcFromProductionOrderRequest
): Promise<IpqcFromProductionOrderResult> {
  return request<IpqcFromProductionOrderResult>({
    url: `${QUALITY_CHAIN_API_BASE}/ipqc-from-production-order`,
    method: 'post',
    data: requestBody,
  })
}

/**
 * 销售订单生成 FQC
 * @param salesOrderHeaderId 销售订单主键
 * @returns {Promise<FqcFromSalesOrderResult>}
 */
export function createFqcFromSalesOrder(salesOrderHeaderId: string): Promise<FqcFromSalesOrderResult> {
  return request<FqcFromSalesOrderResult>({
    url: `${QUALITY_CHAIN_API_BASE}/fqc-from-sales-order/${salesOrderHeaderId}`,
    method: 'post',
  })
}
