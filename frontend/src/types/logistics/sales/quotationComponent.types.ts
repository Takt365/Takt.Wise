// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：quotationComponent.types.ts
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价 BOM 构成组件快照类型（挂成品/半成品行）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { CompanyDtoBase } from '@/types/common.types'

/**
 * 销售报价 BOM 构成组件快照
 */
export interface SalesQuotationComponent extends CompanyDtoBase {
  salesQuotationComponentId: string
  salesQuotationHeaderId: string
  salesQuotationProductId: string
  salesQuotationCode: string
  lineNumber: number
  /** 层级（BOM 展开；前导点表示深度） */
  bomLevel?: string
  /** BOM 项目号（来自材料成本明细 BomItemCode） */
  bomItemCode?: string
  componentCode: string
  /** 组件标识（1=共通 2=专用） */
  componentShareType?: number
  /** 所属成品行号（预览归属） */
  productLineNumber?: number
  /** 所属成品物料（展示） */
  productMaterialCode?: string
  componentDescription?: string
  componentQuantity: number
  /** 标准损耗率（百分数；默认 0.5） */
  scrapRate: number
  /** 实际组件数量（含损耗） */
  actualComponentQuantity: number
  batchIndicator?: string
  productionRelated?: string
  pcbSectIndicator?: string
  purchaseType: string
  specialProcurementType?: string
  profitCenterCode: string
  supplierCode: string
  purchaseGroup: string
  movingAveragePrice: number
  movingPriceUnit: number
  standardPrice: number
  standardPriceUnit: number
  netPurchasePrice: number
  purchasePriceUnit: number
  componentMaterialCostMoving: number
  componentMaterialCostStandard: number
  componentMaterialCostPurchase: number
  /** BOM 核算日快照（必填；来源 BOM，写入时直接带入） */
  costingDate: string
}
