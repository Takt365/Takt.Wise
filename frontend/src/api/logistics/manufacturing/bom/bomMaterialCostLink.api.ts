// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/bom
// 文件名称：bomMaterialCostLink.api.ts
// 创建时间：2026-11-18
// 创建人：Takt365(Cursor AI)
// 功能描述：材料成本机种选项、产品选项与 BOM 树（TaktBomMaterialCosts）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request'
import type { TaktSelectOption } from '@/types/common.types'
import type { BomMaterialCostTreeNode } from '@/types/logistics/manufacturing/bom/bomMaterialCostLink.types'

/** API 路由前缀（对应 TaktBomMaterialCostsController） */
const BOM_MATERIAL_COST_LINK_API_BASE = 'TaktBomMaterialCosts'

/**
 * 机种选项
 * @param plantCode 工厂
 * @param keyword 编码或名称
 * @returns 机种选项
 */
export function getBomMaterialCostModelOptions(plantCode: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${BOM_MATERIAL_COST_LINK_API_BASE}/model-options`,
    method: 'get',
    params: { plantCode, keyword },
  })
}

/**
 * 产品选项（须机种）
 * @param plantCode 工厂
 * @param modelCode 机种
 * @param keyword 编码或描述
 * @returns 产品选项
 */
export function getBomMaterialCostProductOptions(
  plantCode: string,
  modelCode: string,
  keyword?: string,
): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${BOM_MATERIAL_COST_LINK_API_BASE}/product-options`,
    method: 'get',
    params: { plantCode, modelCode, keyword },
  })
}

/**
 * 产品 BOM 树
 * @param plantCode 工厂
 * @param productCode 产品编码
 * @param modelCode 机种
 * @returns 树根
 */
export function getBomMaterialCostTree(
  plantCode: string,
  productCode: string,
  modelCode?: string,
): Promise<BomMaterialCostTreeNode[]> {
  return request<BomMaterialCostTreeNode[]>({
    url: `${BOM_MATERIAL_COST_LINK_API_BASE}/tree`,
    method: 'get',
    params: { plantCode, productCode, modelCode },
  })
}
