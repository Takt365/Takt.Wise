// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/quality/operation
// 文件名称：operationRounding.api.ts
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：品质作业数量计算 API。进货检验、制程检验、出货检验
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request'

/**
 * 检验明细数量入参
 */
export interface OperationRoundingLineRequest {
  /** 抽样数量 */
  sampleQuantity: number
  /** 合格数量 */
  qualifiedQuantity: number
  /** 是否作废（0=否 1=是） */
  isObsolete?: number
}

/**
 * 进货检验数量计算入参
 */
export interface IqcOrderRoundingRequest {
  /** 明细 */
  lines: Array<OperationRoundingLineRequest & { purchaseQuantity: number }>
}

/**
 * 制程检验数量计算入参
 */
export interface IpqcOrderRoundingRequest {
  /** 明细 */
  lines: Array<OperationRoundingLineRequest & { productionQuantity: number }>
}

/**
 * 出货检验数量计算入参
 */
export interface FqcOrderRoundingRequest {
  /** 明细 */
  lines: Array<OperationRoundingLineRequest & { warehouseQuantity: number }>
}

/**
 * 检验明细数量结果
 */
export interface OperationRoundingLineResult {
  /** 不合格数量 */
  unqualifiedQuantity: number
  /** 验退数量 */
  inspectionReturnQuantity: number
}

/**
 * 检验单表头数量结果
 */
export interface OperationRoundingHeaderResult {
  /** 总抽样数量 */
  totalSampleQuantity: number
  /** 总合格数量 */
  totalQualifiedQuantity: number
  /** 总不合格数量 */
  totalUnqualifiedQuantity: number
  /** 总验退数量 */
  totalInspectionReturnQuantity: number
  /** 明细结果，顺序与入参一致 */
  lines: OperationRoundingLineResult[]
}

/**
 * 进货检验数量计算结果
 */
export interface IqcOrderRoundingResult extends OperationRoundingHeaderResult {
  /** 进货总数 */
  totalPurchaseQuantity: number
}

/**
 * 制程检验数量计算结果
 */
export interface IpqcOrderRoundingResult extends OperationRoundingHeaderResult {
  /** 生产总数 */
  totalProductionQuantity: number
}

/**
 * 出货检验数量计算结果
 */
export interface FqcOrderRoundingResult extends OperationRoundingHeaderResult {
  /** 总入库数 */
  totalWarehouseQuantity: number
}

/**
 * 计算进货检验表头合计与明细不合格数量、验退数量
 * @param dto 明细进货数量、抽样数量、合格数量
 * @returns {Promise<IqcOrderRoundingResult>} 计算结果
 */
export function calculateIqcOrderRounding(dto: IqcOrderRoundingRequest): Promise<IqcOrderRoundingResult> {
  return request<IqcOrderRoundingResult>({
    url: 'TaktOperations/iqc-order',
    method: 'post',
    data: dto,
  })
}

/**
 * 计算制程检验表头合计与明细不合格数量、验退数量
 * @param dto 明细生产数量、抽样数量、合格数量
 * @returns {Promise<IpqcOrderRoundingResult>} 计算结果
 */
export function calculateIpqcOrderRounding(dto: IpqcOrderRoundingRequest): Promise<IpqcOrderRoundingResult> {
  return request<IpqcOrderRoundingResult>({
    url: 'TaktOperations/ipqc-order',
    method: 'post',
    data: dto,
  })
}

/**
 * 计算出货检验表头合计与明细不合格数量、验退数量
 * @param dto 明细入库数量、抽样数量、合格数量
 * @returns {Promise<FqcOrderRoundingResult>} 计算结果
 */
export function calculateFqcOrderRounding(dto: FqcOrderRoundingRequest): Promise<FqcOrderRoundingResult> {
  return request<FqcOrderRoundingResult>({
    url: 'TaktOperations/fqc-order',
    method: 'post',
    data: dto,
  })
}
