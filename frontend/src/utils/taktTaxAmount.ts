// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/utils
// 文件名称：taktTaxAmount.ts
// 创建时间：2026-12-01
// 创建人：Takt365(Cursor AI)
// 功能描述：按税码百分比计算税费，与后端 TaktOrderTaxHelper.Calculate 对齐（未税 × 百分比 / 100）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

/**
 * 按整数百分比计算税费
 * @param {number} untaxedAmount 未税金额；非有限数按 0
 * @param {number} ratePercent 百分比整数，如 13 表示 13%；负数或非有限数按 0
 * @param {number} decimalDigits 小数位，表头 2、明细 5
 * @returns {number} 四舍五入后的税费
 */
export function taktTaxAmount(untaxedAmount: number, ratePercent: number, decimalDigits = 2): number {
  const base = Number.isFinite(untaxedAmount) ? untaxedAmount : 0
  const rate = Number.isFinite(ratePercent) && ratePercent > 0 ? ratePercent : 0
  const digits = Number.isFinite(decimalDigits) && decimalDigits >= 0 ? Math.trunc(decimalDigits) : 2
  const factor = 10 ** digits
  return Math.round((base * rate / 100) * factor) / factor
}
