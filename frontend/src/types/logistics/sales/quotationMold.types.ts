// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：quotationMold.types.ts
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价模具明细类型
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { TaktCompanyEntityBase } from '@/types/common.types';

/** 销售报价模具明细 */
export interface SalesQuotationMold extends TaktCompanyEntityBase {
  salesQuotationMoldId: string;
  salesQuotationHeaderId: string;
  salesQuotationProductId: string;
  salesQuotationCode: string;
  lineNumber: number;
  /** 所属成品行号（模具去重后挂在首个成品行） */
  productLineNumber?: number;
  /** 所属成品物料（展示；不落库） */
  productMaterialCode?: string;
  moldCode: string;
  moldDescription?: string;
  moldQuantity: number;
  moldUnitPrice: number;
  moldAmount: number;
  amortizationQuantity: number;
  unitMoldCost: number;
  /** 核算日期（必填） */
  costingDate: string;
}

/** 模具明细保存行 */
export interface SalesQuotationMoldItem {
  moldCode: string;
  moldDescription?: string;
  moldQuantity: number;
  moldUnitPrice: number;
  moldAmount: number;
  amortizationQuantity: number;
  unitMoldCost: number;
  /** 核算日期（未传则后端用成品行核算日） */
  costingDate?: string;
}

/** 保存模具明细请求 */
export interface SalesQuotationMoldSave {
  salesQuotationProductId: string;
  items: SalesQuotationMoldItem[];
}
