// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/api/logistics/procurement
// 文件名称：procurementChain.api.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：采购履约编排 API（收货/IQC/三单匹配/应付/核销）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request'

const PROCUREMENT_CHAIN_API_BASE = '/api/TaktProcurementChain'

/**
 * 收货请求
 */
export interface GoodsReceiptFromPurchaseOrderRequest {
  purchaseOrderHeaderId: string
  lines?: Array<{ lineNumber: number; quantity: number }>
}

/**
 * 收货结果（需检验物料时自动带 iqcOrder）
 */
export interface GoodsReceiptResult {
  materialDocument: { id?: string; materialDocumentHeaderId?: string; materialDocumentCode?: string; [key: string]: unknown }
  iqcOrder?: { id?: string; iqcOrderHeaderId?: string; iqcOrderCode?: string; [key: string]: unknown } | null
}

/**
 * IQC 生成结果
 */
export interface IqcFromGoodsReceiptResult {
  iqcOrder: { id?: string; iqcOrderCode?: string; [key: string]: unknown }
}

/**
 * 三单匹配行
 */
export interface ThreeWayMatchLine {
  lineNumber: number
  materialCode: string
  poQuantity: number
  goodsReceiptQuantity: number
  invoiceQuantity: number
  poAmount: number
  invoiceAmount: number
  qtyVariance: number
  amountVariance: number
  lineMatchStatus: string
}

/**
 * 三单匹配结果
 */
export interface ThreeWayMatchResult {
  purchaseOrderCode: string
  matchStatus: string
  lines: ThreeWayMatchLine[]
}

/**
 * 应付生成结果
 */
export interface PayableFromInvoiceResult {
  payableVoucher: { id?: string; payableVoucherCode?: string; [key: string]: unknown }
}

/**
 * 采购订单收货（物料凭证 101）
 * @param request 收货请求
 * @returns {Promise<GoodsReceiptResult>} 收货结果
 */
export function postGoodsReceiptFromPurchaseOrder(
  requestBody: GoodsReceiptFromPurchaseOrderRequest
): Promise<GoodsReceiptResult> {
  return request<GoodsReceiptResult>({
    url: `${PROCUREMENT_CHAIN_API_BASE}/goods-receipt`,
    method: 'post',
    data: requestBody,
  })
}

/**
 * 按收货凭证生成 IQC
 * @param materialDocumentHeaderId 物料凭证主键
 * @returns {Promise<IqcFromGoodsReceiptResult>} IQC 结果
 */
export function createIqcFromGoodsReceipt(materialDocumentHeaderId: string): Promise<IqcFromGoodsReceiptResult> {
  return request<IqcFromGoodsReceiptResult>({
    url: `${PROCUREMENT_CHAIN_API_BASE}/iqc-from-goods-receipt/${materialDocumentHeaderId}`,
    method: 'post',
  })
}

/**
 * 三单匹配
 * @param purchaseOrderCode 采购订单编码
 * @returns {Promise<ThreeWayMatchResult>} 匹配结果
 */
export function matchThreeWay(purchaseOrderCode: string): Promise<ThreeWayMatchResult> {
  return request<ThreeWayMatchResult>({
    url: `${PROCUREMENT_CHAIN_API_BASE}/three-way-match`,
    method: 'get',
    params: { purchaseOrderCode },
  })
}

/**
 * 采购发票生成应付
 * @param purchaseInvoiceHeaderId 采购发票主键
 * @returns {Promise<PayableFromInvoiceResult>} 应付结果
 */
export function createPayableFromPurchaseInvoice(
  purchaseInvoiceHeaderId: string
): Promise<PayableFromInvoiceResult> {
  return request<PayableFromInvoiceResult>({
    url: `${PROCUREMENT_CHAIN_API_BASE}/payable-from-invoice/${purchaseInvoiceHeaderId}`,
    method: 'post',
  })
}

/**
 * 应付核销
 * @param payableVoucherHeaderId 应付凭证主键
 * @param clearingVoucherCode 核销凭证号（可选）
 * @returns {Promise<void>}
 */
export function clearPayableVoucher(
  payableVoucherHeaderId: string,
  clearingVoucherCode?: string
): Promise<void> {
  return request<void>({
    url: `${PROCUREMENT_CHAIN_API_BASE}/clear-payable/${payableVoucherHeaderId}`,
    method: 'post',
    data: { clearingVoucherCode },
  })
}
