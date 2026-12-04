// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：quotationOperation.types.ts
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价工序快照类型
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { TaktCompanyEntityBase } from '@/types/common.types';

/** 销售报价工序快照 */
export interface SalesQuotationOperation extends TaktCompanyEntityBase {
  salesQuotationOperationId: string;
  salesQuotationHeaderId: string;
  salesQuotationProductId: string;
  salesQuotationCode: string;
  lineNumber: number;
  /** 所属成品行号（预览归属） */
  productLineNumber?: number;
  /** 所属成品物料（展示） */
  productMaterialCode?: string;
  /** 工艺路线编码（快照自动生成：成品物料 + 工作中心） */
  routingCode: string;
  workCenter: string;
  operationDesc?: string;
  standardMinutes: number;
  standardShorts: number;
  convertedMinutes: number;
  /** 核算日期（必填） */
  costingDate: string;
}
