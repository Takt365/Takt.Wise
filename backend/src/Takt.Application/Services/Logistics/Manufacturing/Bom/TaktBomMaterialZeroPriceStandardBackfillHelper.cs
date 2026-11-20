// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Bom
// 文件名称：TaktBomMaterialZeroPriceStandardBackfillHelper.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：BOM 展开行标准价格回填：物料评估 StandardPrice/PriceUnit/CurrencyCode 写入空标准价；履历 ExtField._bk.std
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Text.Json.Nodes;
using Takt.Domain.Entities.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Materials;

namespace Takt.Application.Services.Logistics.Manufacturing.Bom;

/// <summary>
/// BOM 明细标准价格回填（无 I/O）
/// </summary>
public static class TaktBomMaterialZeroPriceStandardBackfillHelper
{
    /// <summary>
    /// 同期间多行时取标准价格更高的一条
    /// </summary>
    /// <param name="prices">物料评估</param>
    /// <returns>按物料编码变体索引</returns>
    public static Dictionary<string, TaktMaterialValuation> IndexByMaterial(IEnumerable<TaktMaterialValuation> prices)
    {
        ArgumentNullException.ThrowIfNull(prices);
        var map = new Dictionary<string, TaktMaterialValuation>(StringComparer.OrdinalIgnoreCase);
        foreach (var price in prices)
        {
            if (price.StandardPrice <= 0m || string.IsNullOrWhiteSpace(price.MaterialCode))
            {
                continue;
            }
            foreach (var key in TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(price.MaterialCode))
            {
                if (!map.TryGetValue(key, out var existing) || price.StandardPrice > existing.StandardPrice)
                {
                    map[key] = price;
                }
            }
        }
        return map;
    }

    /// <summary>
    /// 按组件编码变体取物料评估
    /// </summary>
    /// <param name="index">物料索引</param>
    /// <param name="componentCode">组件编码</param>
    /// <returns>评估行；无则 null</returns>
    public static TaktMaterialValuation? FindForComponent(
        IReadOnlyDictionary<string, TaktMaterialValuation> index,
        string componentCode)
    {
        ArgumentNullException.ThrowIfNull(index);
        foreach (var key in TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(componentCode))
        {
            if (index.TryGetValue(key, out var hit))
            {
                return hit;
            }
        }
        return null;
    }

    /// <summary>
    /// 仅 StandardPrice=0 时写入标准价格/单位/货币；源标准价≤0 不写；并追加 ExtField._bk.std
    /// </summary>
    /// <param name="row">BOM 明细</param>
    /// <param name="valuation">同工厂同会计期间的物料评估</param>
    /// <returns>写入则为 true</returns>
    public static bool ApplyStandardPriceFields(TaktBomMaterialCostLine row, TaktMaterialValuation valuation)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(valuation);
        if (row.StandardPrice != 0m || valuation.StandardPrice <= 0m)
        {
            return false;
        }
        var unit = valuation.PriceUnit <= 0 ? 1 : valuation.PriceUnit;
        var currency = string.IsNullOrWhiteSpace(valuation.CurrencyCode)
            ? "CNY"
            : valuation.CurrencyCode.Trim().ToUpperInvariant();
        var nextPrice = TaktBomMaterialCostLineCostHelper.RoundCost(valuation.StandardPrice);
        if (nextPrice <= 0m)
        {
            return false;
        }
        var oldUnit = row.StandardPriceUnit <= 0 ? 1 : row.StandardPriceUnit;
        var oldCurrency = row.StandardCurrencyCode?.Trim() ?? string.Empty;
        if (row.StandardPrice == nextPrice
            && oldUnit == unit
            && string.Equals(oldCurrency, currency, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        row.StandardPrice = nextPrice;
        row.StandardPriceUnit = unit;
        row.StandardCurrencyCode = currency;
        var period = TaktBomMaterialZeroPriceMovingBackfillHelper.NormalizeValuationPeriod(valuation.PeriodCode);
        var entry = new JsonObject
        {
            ["at"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
            ["component_code"] = row.ComponentCode?.Trim() ?? string.Empty,
            ["material_code"] = valuation.MaterialCode?.Trim() ?? string.Empty,
            ["period_code"] = period,
            ["old_standard_price"] = 0m,
            ["old_standard_price_unit"] = oldUnit,
            ["old_standard_currency_code"] = oldCurrency,
            ["standard_price"] = row.StandardPrice,
            ["standard_price_unit"] = unit,
            ["standard_currency_code"] = currency,
        };
        row.ExtField = TaktBomExtFieldBackfillHistoryHelper.Append(
            row.ExtField,
            TaktBomExtFieldBackfillHistoryHelper.ScopeStd,
            entry);
        return true;
    }
}
