// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：TaktSalesQuotationBomCostHelper.cs
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价 BOM 驱动成本纯计算（标准/移动/采购三套材料费、工时换算费率）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Manufacturing.Bom;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售报价 BOM 成本计算辅助（无状态）
/// </summary>
public static class TaktSalesQuotationBomCostHelper
{
    /// <summary>材料价类型：移动平均价</summary>
    public const int MaterialPriceTypeMoving = 1;

    /// <summary>材料价类型：采购净价</summary>
    public const int MaterialPriceTypePurchase = 2;

    /// <summary>材料价类型：标准价（BOM 暂无独立标准价时用移动价兜底）</summary>
    public const int MaterialPriceTypeStandard = 3;

    /// <summary>材料标准损耗率默认值（百分数；0.5 = 0.5%）</summary>
    public const decimal DefaultScrapRatePercent = 0.5m;

    /// <summary>
    /// 按材料价类型计算单行材料成本（仅参与 BOM 合计资格行；未含损耗）
    /// </summary>
    /// <param name="row">BOM 成本行</param>
    /// <param name="materialPriceType">材料价类型</param>
    /// <returns>行材料成本</returns>
    public static decimal CalculateMaterialLineCost(TaktBomMaterialCostLine row, int materialPriceType)
    {
        ArgumentNullException.ThrowIfNull(row);
        return materialPriceType switch
        {
            MaterialPriceTypePurchase => TaktBomMaterialCostLineCostHelper.CalculateLinePurchaseCost(row),
            MaterialPriceTypeStandard => CalculateLineStandardCost(row),
            _ => TaktBomMaterialCostLineCostHelper.CalculateLineCost(row),
        };
    }

    /// <summary>
    /// 标准价行材料成本（未含损耗；BOM 无标准价列时用移动平均价÷移动价格单位）
    /// </summary>
    /// <param name="row">BOM 成本行</param>
    /// <returns>行标准价材料成本</returns>
    public static decimal CalculateLineStandardCost(TaktBomMaterialCostLine row)
    {
        ArgumentNullException.ThrowIfNull(row);
        // BOM 主数据暂无独立标准价：与移动价同口径兜底
        return TaktBomMaterialCostLineCostHelper.CalculateLineCost(row);
    }

    /// <summary>
    /// 规范化标准损耗率（百分数；&lt;0 按 0）
    /// </summary>
    /// <param name="scrapRatePercent">损耗率百分数</param>
    /// <returns>规范化后的损耗率</returns>
    public static decimal NormalizeScrapRatePercent(decimal scrapRatePercent)
    {
        return scrapRatePercent < 0m ? 0m : scrapRatePercent;
    }

    /// <summary>
    /// 按标准损耗率计算实际组件数量（组件数量 × (1 + 损耗率/100)）
    /// </summary>
    /// <param name="componentQuantity">组件数量</param>
    /// <param name="scrapRatePercent">标准损耗率百分数</param>
    /// <returns>实际组件数量</returns>
    public static decimal CalculateActualComponentQuantity(decimal componentQuantity, decimal scrapRatePercent)
    {
        var rate = NormalizeScrapRatePercent(scrapRatePercent);
        return TaktBomMaterialCostLineCostHelper.RoundCost(componentQuantity * (1m + rate / 100m));
    }

    /// <summary>
    /// 按标准损耗率放大材料行成本（成本 × (1 + 损耗率/100)）
    /// </summary>
    /// <param name="baseMaterialCost">未含损耗的材料成本</param>
    /// <param name="scrapRatePercent">标准损耗率百分数</param>
    /// <returns>含损耗材料成本</returns>
    public static decimal ApplyScrapRateToMaterialCost(decimal baseMaterialCost, decimal scrapRatePercent)
    {
        var rate = NormalizeScrapRatePercent(scrapRatePercent);
        return TaktBomMaterialCostLineCostHelper.RoundCost(baseMaterialCost * (1m + rate / 100m));
    }

    /// <summary>
    /// 模具装备金额（数量 × 单价）
    /// </summary>
    /// <param name="toolingQuantity">模具装备数量</param>
    /// <param name="toolingUnitPrice">模具装备单价</param>
    /// <returns>模具装备金额</returns>
    public static decimal CalculateToolingAmount(decimal toolingQuantity, decimal toolingUnitPrice)
    {
        return TaktBomMaterialCostLineCostHelper.RoundCost(toolingQuantity * toolingUnitPrice);
    }

    /// <summary>
    /// 单件模具装备费：分摊产量&gt;0 时 = 金额÷产量；否则用手填 unitToolingCost
    /// </summary>
    /// <param name="toolingAmount">模具装备金额</param>
    /// <param name="amortizationQuantity">分摊产量</param>
    /// <param name="unitToolingCost">手填单件模具装备费</param>
    /// <returns>单件模具装备费</returns>
    public static decimal ResolveUnitToolingCost(decimal toolingAmount, decimal amortizationQuantity, decimal unitToolingCost)
    {
        if (amortizationQuantity > 0m)
        {
            return TaktBomMaterialCostLineCostHelper.RoundCost(toolingAmount / amortizationQuantity);
        }
        return TaktBomMaterialCostLineCostHelper.RoundCost(unitToolingCost < 0m ? 0m : unitToolingCost);
    }

    /// <summary>
    /// 按材料价类型从三套金额中选用
    /// </summary>
    /// <param name="materialPriceType">材料价类型</param>
    /// <param name="standard">标准价金额</param>
    /// <param name="moving">移动价金额</param>
    /// <param name="purchase">采购价金额</param>
    /// <returns>选用金额</returns>
    public static decimal PickByMaterialPriceType(int materialPriceType, decimal standard, decimal moving, decimal purchase)
    {
        return materialPriceType switch
        {
            MaterialPriceTypePurchase => purchase,
            MaterialPriceTypeStandard => standard,
            _ => moving,
        };
    }

    /// <summary>
    /// 分钟换算小时后 × 费率
    /// </summary>
    /// <param name="minutes">标准工时（分钟）</param>
    /// <param name="hourRate">元/小时</param>
    /// <returns>费用</returns>
    public static decimal CalculateCostFromMinutes(decimal minutes, decimal hourRate)
    {
        if (minutes <= 0m || hourRate == 0m)
        {
            return 0m;
        }
        return TaktBomMaterialCostLineCostHelper.RoundCost((minutes / 60m) * hourRate);
    }

    /// <summary>
    /// 合成单件成本（材料+人工+制造+包装+运输+报关+模具装备+开发+管理+风险）
    /// </summary>
    /// <param name="materialCost">材料费</param>
    /// <param name="laborCost">人工费</param>
    /// <param name="manufacturingCost">制造费</param>
    /// <param name="packagingCost">包装费</param>
    /// <param name="transportationCost">运输费</param>
    /// <param name="customsCost">报关费</param>
    /// <param name="toolingCost">模具装备费</param>
    /// <param name="developmentCost">开发费</param>
    /// <param name="managementCost">管理费</param>
    /// <param name="riskCost">风险费</param>
    /// <returns>单件成本</returns>
    public static decimal ComposeUnitCost(
        decimal materialCost,
        decimal laborCost,
        decimal manufacturingCost,
        decimal packagingCost,
        decimal transportationCost,
        decimal customsCost,
        decimal toolingCost,
        decimal developmentCost,
        decimal managementCost,
        decimal riskCost)
    {
        return TaktBomMaterialCostLineCostHelper.RoundCost(
            materialCost
            + laborCost
            + manufacturingCost
            + packagingCost
            + transportationCost
            + customsCost
            + toolingCost
            + developmentCost
            + managementCost
            + riskCost);
    }
}
