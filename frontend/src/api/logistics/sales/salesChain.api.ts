// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/api/logistics/sales
// 文件名称：salesChain.api.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：销售履约编排 API（发货/POD/开票/应收/核销）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request'

const SALES_CHAIN_API_BASE = '/api/TaktSalesChain'

/**
 * 发货请求
 */
export interface DeliveryFromSalesOrderRequest {
  salesOrderHeaderId: string
  lines?: Array<{ lineNumber: number; quantity: number }>
}

/**
 * 发货结果（含必有 FQC）
 */
export interface DeliveryResult {
  materialDocument: { id?: string; materialDocumentHeaderId?: string; materialDocumentCode?: string; [key: string]: unknown }
  fqcOrder: { id?: string; fqcOrderHeaderId?: string; fqcOrderCode?: string; [key: string]: unknown }
}

/**
 * POD 签收请求
 */
export interface ProofOfDeliveryRequest {
  salesOrderHeaderId?: string
  materialDocumentHeaderId?: string
}

/**
 * 开票结果
 */
export interface BillingFromSalesOrderResult {
  billing: { id?: string; billingDocumentCode?: string; [key: string]: unknown }
}

/**
 * 应收结果
 */
export interface ReceivableFromBillingResult {
  receivableVoucher: { id?: string; receivableVoucherCode?: string; [key: string]: unknown }
}

/**
 * 销售订单发货（物料凭证 601）
 * @param requestBody 发货请求
 * @returns {Promise<DeliveryResult>} 发货结果
 */
export function postDeliveryFromSalesOrder(requestBody: DeliveryFromSalesOrderRequest): Promise<DeliveryResult> {
  return request<DeliveryResult>({
    url: `${SALES_CHAIN_API_BASE}/delivery`,
    method: 'post',
    data: requestBody,
  })
}

/**
 * POD 签收
 * @param requestBody 签收请求
 * @returns {Promise<void>}
 */
export function confirmProofOfDelivery(requestBody: ProofOfDeliveryRequest): Promise<void> {
  return request<void>({
    url: `${SALES_CHAIN_API_BASE}/proof-of-delivery`,
    method: 'post',
    data: requestBody,
  })
}

/**
 * 销售订单生成开票
 * @param salesOrderHeaderId 销售订单主键
 * @returns {Promise<BillingFromSalesOrderResult>} 开票结果
 */
export function createBillingFromSalesOrder(salesOrderHeaderId: string): Promise<BillingFromSalesOrderResult> {
  return request<BillingFromSalesOrderResult>({
    url: `${SALES_CHAIN_API_BASE}/billing-from-order/${salesOrderHeaderId}`,
    method: 'post',
  })
}

/**
 * 销售开票生成应收
 * @param salesBillingHeaderId 销售开票主键
 * @returns {Promise<ReceivableFromBillingResult>} 应收结果
 */
export function createReceivableFromBilling(salesBillingHeaderId: string): Promise<ReceivableFromBillingResult> {
  return request<ReceivableFromBillingResult>({
    url: `${SALES_CHAIN_API_BASE}/receivable-from-billing/${salesBillingHeaderId}`,
    method: 'post',
  })
}

/**
 * 应收核销
 * @param receivableVoucherHeaderId 应收凭证主键
 * @param clearingVoucherCode 核销凭证号（可选）
 * @returns {Promise<void>}
 */
export function clearReceivableVoucher(
  receivableVoucherHeaderId: string,
  clearingVoucherCode?: string
): Promise<void> {
  return request<void>({
    url: `${SALES_CHAIN_API_BASE}/clear-receivable/${receivableVoucherHeaderId}`,
    method: 'post',
    data: { clearingVoucherCode },
  })
}
