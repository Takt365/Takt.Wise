// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/utils
// 文件名称：taktBomTree.ts
// 创建时间：2026-11-18
// 创建人：Takt365(Cursor AI)
// 功能描述：BOM 树。与后端 TaktBomTreeHelper 对齐：节点由层级与行号确定，先按行号再按层级排序，更深的行挂到最近的较浅祖先。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

/** 空层级深度，与后端 int.MaxValue 一致 */
export const TAKT_BOM_LEVEL_UNKNOWN_DEPTH = 2147483647

/**
 * BOM 树节点
 * @template T 行数据
 */
export interface TaktBomTreeNode<T> {
  /** 层级原文 */
  bomLevel: string
  /** 行号 */
  lineNumber: number
  /** 层级深度。空层级为 TAKT_BOM_LEVEL_UNKNOWN_DEPTH */
  depth: number
  /** 节点键（层级|行号） */
  nodeKey: string
  /** 行数据 */
  item: T
  /** 子节点 */
  children: TaktBomTreeNode<T>[]
}

/**
 * 层级前导点数（1→0，.1→1，..2→2）。空层级返回 TAKT_BOM_LEVEL_UNKNOWN_DEPTH。
 * @param bomLevel 层级
 * @returns 深度
 */
export function taktBomLevelDepth(bomLevel: string | null | undefined): number {
  const text = (bomLevel ?? '').trim()
  if (!text) {
    return TAKT_BOM_LEVEL_UNKNOWN_DEPTH
  }
  let depth = 0
  while (depth < text.length && text[depth] === '.') {
    depth += 1
  }
  return depth
}

/**
 * 层级去掉前导点后的数字（.1→1，01→1）。非数字或空层级返回 TAKT_BOM_LEVEL_UNKNOWN_DEPTH。
 * @param bomLevel 层级
 * @returns 数字键
 */
export function taktBomLevelNumeric(bomLevel: string | null | undefined): number {
  const text = (bomLevel ?? '').trim()
  if (!text) {
    return TAKT_BOM_LEVEL_UNKNOWN_DEPTH
  }
  let start = 0
  while (start < text.length && text[start] === '.') {
    start += 1
  }
  if (start >= text.length) {
    return TAKT_BOM_LEVEL_UNKNOWN_DEPTH
  }
  let end = start
  while (end < text.length && text[end] >= '0' && text[end] <= '9') {
    end += 1
  }
  if (end === start) {
    return TAKT_BOM_LEVEL_UNKNOWN_DEPTH
  }
  const number = Number.parseInt(text.slice(start, end), 10)
  return Number.isFinite(number) ? number : TAKT_BOM_LEVEL_UNKNOWN_DEPTH
}

/**
 * 节点键（层级|行号）
 * @param bomLevel 层级
 * @param lineNumber 行号
 * @returns 节点键
 */
export function taktBomTreeNodeKey(bomLevel: string | null | undefined, lineNumber: number): string {
  return `${(bomLevel ?? '').trim()}|${Number.isFinite(lineNumber) ? lineNumber : 0}`
}

/**
 * 行比较：行号，再层级深度，再层级数字，再层级原文。
 * @param lineNumberA 行号 A
 * @param bomLevelA 层级 A
 * @param lineNumberB 行号 B
 * @param bomLevelB 层级 B
 * @returns 比较结果
 */
export function taktCompareBomLineAndLevel(
  lineNumberA: number,
  bomLevelA: string | null | undefined,
  lineNumberB: number,
  bomLevelB: string | null | undefined,
): number {
  const lineDiff = lineNumberA - lineNumberB
  if (lineDiff !== 0) {
    return lineDiff
  }
  const depthDiff = taktBomLevelDepth(bomLevelA) - taktBomLevelDepth(bomLevelB)
  if (depthDiff !== 0) {
    return depthDiff
  }
  const numericDiff = taktBomLevelNumeric(bomLevelA) - taktBomLevelNumeric(bomLevelB)
  if (numericDiff !== 0) {
    return numericDiff
  }
  return (bomLevelA ?? '').trim().localeCompare((bomLevelB ?? '').trim())
}

/**
 * 报价构成默认排序：产品编码 → 行号 → 层级 → BOM 项目号（与后端 TaktBomTreeHelper.CompareProductLineLevelBomItem 对齐）
 * @param productCodeA 产品编码 A
 * @param lineNumberA 行号 A
 * @param bomLevelA 层级 A
 * @param bomItemCodeA BOM 项目号 A
 * @param productCodeB 产品编码 B
 * @param lineNumberB 行号 B
 * @param bomLevelB 层级 B
 * @param bomItemCodeB BOM 项目号 B
 * @returns 比较结果
 */
export function taktCompareProductLineLevelBomItem(
  productCodeA: string | null | undefined,
  lineNumberA: number,
  bomLevelA: string | null | undefined,
  bomItemCodeA: string | null | undefined,
  productCodeB: string | null | undefined,
  lineNumberB: number,
  bomLevelB: string | null | undefined,
  bomItemCodeB: string | null | undefined,
): number {
  const productDiff = (productCodeA ?? '').trim().localeCompare((productCodeB ?? '').trim(), undefined, { sensitivity: 'accent' })
  if (productDiff !== 0) {
    return productDiff
  }
  const lineLevelDiff = taktCompareBomLineAndLevel(lineNumberA, bomLevelA, lineNumberB, bomLevelB)
  if (lineLevelDiff !== 0) {
    return lineLevelDiff
  }
  return (bomItemCodeA ?? '').trim().localeCompare((bomItemCodeB ?? '').trim())
}

/**
 * 按层级与行号构建树。rows 为空数组时返回空根列表。
 * @template T 行数据
 * @param rows 同一棵树的行
 * @param bomLevel 层级
 * @param lineNumber 行号
 * @returns 根节点
 */
export function taktBuildBomTree<T>(
  rows: readonly T[] | null | undefined,
  bomLevel: (item: T) => string | null | undefined,
  lineNumber: (item: T) => number,
): TaktBomTreeNode<T>[] {
  if (rows == null) {
    throw new Error('rows 不能为空')
  }
  if (bomLevel == null || lineNumber == null) {
    throw new Error('bomLevel 与 lineNumber 不能为空')
  }
  const ordered = [...rows].sort((left, right) => taktCompareBomLineAndLevel(
    lineNumber(left),
    bomLevel(left),
    lineNumber(right),
    bomLevel(right),
  ))
  const roots: TaktBomTreeNode<T>[] = []
  const stack: TaktBomTreeNode<T>[] = []
  ordered.forEach((item) => {
    const level = (bomLevel(item) ?? '').trim()
    const line = Number(lineNumber(item))
    const safeLine = Number.isFinite(line) ? line : 0
    const depth = taktBomLevelDepth(level)
    while (stack.length > 0 && stack[stack.length - 1].depth >= depth) {
      stack.pop()
    }
    const node: TaktBomTreeNode<T> = {
      bomLevel: level,
      lineNumber: safeLine,
      depth,
      nodeKey: taktBomTreeNodeKey(level, safeLine),
      item,
      children: [],
    }
    if (stack.length === 0) {
      roots.push(node)
    } else {
      stack[stack.length - 1].children.push(node)
    }
    stack.push(node)
  })
  return roots
}

/**
 * 先序展开（父节点后紧跟其子树）
 * @template T 行数据
 * @param roots 根节点
 * @returns 先序节点，不含嵌套 children 的再递归由调用方使用原节点
 */
export function taktFlattenBomTree<T>(roots: readonly TaktBomTreeNode<T>[] | null | undefined): TaktBomTreeNode<T>[] {
  if (roots == null) {
    throw new Error('roots 不能为空')
  }
  const list: TaktBomTreeNode<T>[] = []
  const stack = [...roots].reverse()
  while (stack.length > 0) {
    const node = stack.pop()
    if (!node) {
      break
    }
    list.push(node)
    for (let index = node.children.length - 1; index >= 0; index -= 1) {
      stack.push(node.children[index])
    }
  }
  return list
}
