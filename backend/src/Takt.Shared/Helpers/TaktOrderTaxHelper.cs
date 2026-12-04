// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Helpers
// 文件名称：TaktOrderTaxHelper.cs
// 创建时间：2026-12-01
// 创建人：Takt365(Cursor AI)
// 功能描述：订单税码百分比解析与税费计算（字典 accounting_tax_code 的 ExtValue 为整数百分比，如 J2 → 13）
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;

namespace Takt.Shared.Helpers;

/// <summary>
/// 订单税费计算。税率来自字典 accounting_tax_code 的 ExtValue（整数百分比），不在订单上另存税率。
/// </summary>
public static class TaktOrderTaxHelper
{
    /// <summary>
    /// 税码字典类型编码。
    /// </summary>
    public const string AccountingTaxCode = "accounting_tax_code";

    /// <summary>
    /// 把字典扩展值解析为非负整数百分比。
    /// </summary>
    /// <param name="extValue">字典 ExtValue，如 13 表示 13%</param>
    /// <param name="ratePercent">解析成功时的百分比</param>
    /// <returns>可解析且大于等于 0 时为 true</returns>
    public static bool TryParseRatePercent(string? extValue, out int ratePercent)
    {
        ratePercent = 0;
        if (string.IsNullOrWhiteSpace(extValue))
        {
            return false;
        }
        return int.TryParse(extValue.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out ratePercent)
            && ratePercent >= 0;
    }

    /// <summary>
    /// 按百分比计算税费。
    /// </summary>
    /// <param name="untaxedAmount">未税金额</param>
    /// <param name="ratePercent">百分比整数，如 13</param>
    /// <param name="decimalDigits">小数位；表头 2，明细 5</param>
    /// <returns>四舍五入后的税费</returns>
    /// <exception cref="ArgumentOutOfRangeException">decimalDigits 小于 0 或 ratePercent 小于 0</exception>
    public static decimal Calculate(decimal untaxedAmount, int ratePercent, int decimalDigits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(decimalDigits);
        ArgumentOutOfRangeException.ThrowIfNegative(ratePercent);
        return Math.Round(untaxedAmount * ratePercent / 100m, decimalDigits, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 明细税费合计，作为表头税费总金额，保留 2 位小数。
    /// </summary>
    /// <param name="lineTaxAmounts">未作废明细的税费</param>
    /// <returns>税费总金额</returns>
    /// <exception cref="ArgumentNullException">lineTaxAmounts 为空</exception>
    public static decimal Sum(IEnumerable<decimal> lineTaxAmounts)
    {
        ArgumentNullException.ThrowIfNull(lineTaxAmounts);
        var total = 0m;
        foreach (var amount in lineTaxAmounts)
        {
            total += amount;
        }
        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}
