// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：quotationTooling.types.ts
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价模具装备明细类型
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { TaktCompanyEntityBase } from '@/types/common.types';

/** 销售报价模具装备明细 */
export interface SalesQuotationTooling extends TaktCompanyEntityBase {
  salesQuotationToolingId: string;
  salesQuotationHeaderId: string;
  salesQuotationProductId: string;
  salesQuotationCode: string;
  lineNumber: number;
  /** 所属成品行号（模具装备去重后挂在首个成品行） */
  productLineNumber?: number;
  /** 所属成品物料（展示；不落库） */
  productMaterialCode?: string;
  toolingCode: string;
  toolingDescription?: string;
  toolingQuantity: number;
  toolingUnitPrice: number;
  toolingAmount: number;
  amortizationQuantity: number;
  unitToolingCost: number;
  /** 核算日期（必填） */
  costingDate: string;
}

/** 模具装备明细保存行 */
export interface SalesQuotationToolingItem {
  toolingCode: string;
  toolingDescription?: string;
  toolingQuantity: number;
  toolingUnitPrice: number;
  toolingAmount: number;
  amortizationQuantity: number;
  unitToolingCost: number;
  /** 核算日期（未传则后端用成品行核算日） */
  costingDate?: string;
}

/** 保存模具装备明细请求 */
export interface SalesQuotationToolingSave {
  salesQuotationProductId: string;
  items: SalesQuotationToolingItem[];
}
