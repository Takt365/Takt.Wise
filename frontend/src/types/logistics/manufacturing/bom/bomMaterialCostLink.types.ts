// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/bom
// 文件名称：bomMaterialCostLink.types.ts
// 创建时间：2026-11-18
// 创建人：Takt365(Cursor AI)
// 功能描述：材料成本机种/产品选项与 BOM 树类型
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

/**
 * 材料成本 BOM 树节点
 */
export interface BomMaterialCostTreeNode {
  /** 节点键 */
  nodeKey: string
  /** 层级 */
  bomLevel: string
  /** 行号 */
  lineNumber: number
  /** 深度 */
  depth: number
  /** BOM 项目号 */
  bomItemCode: string
  /** 产品编码 */
  productCode: string
  /** 组件编码 */
  componentCode: string
  /** 组件描述 */
  componentDescription: string
  /** 组件数量 */
  componentQuantity: number
  /** 是否叶子 */
  isLeaf: boolean
  /** 子节点 */
  children: BomMaterialCostTreeNode[]
}
