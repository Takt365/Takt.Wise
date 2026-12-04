// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastHeaderVersionHelper.cs
// 创建时间：2026-11-02
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测主表计划月份校验与明细数量合计（财年、月份、版本在主表）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities.Logistics.Manufacturing.Mds;
using Takt.Shared.Exceptions;

namespace Takt.Application.Services.Logistics.Manufacturing.Mds;

/// <summary>
/// 销售预测校验。财年、计划月份与计划版本在主表。这里校验计划月份并汇总明细数量。
/// </summary>
public static class TaktSalesForecastHeaderVersionHelper
{
    /// <summary>
    /// 校验计划月份为会计月 1～12
    /// </summary>
    /// <param name="planMonth">计划月份</param>
    /// <exception cref="TaktBusinessException">月份不在 1～12</exception>
    public static void EnsureMonth(int planMonth)
    {
        if (planMonth < 1 || planMonth > 12)
        {
            throw new TaktBusinessException("销售预测计划月份必须为 1～12");
        }
    }

    /// <summary>
    /// 校验主表计划月份为会计月 1～12
    /// </summary>
    /// <param name="header">销售预测主表</param>
    public static void ApplyDeltas(TaktSalesForecastHeader header)
    {
        ArgumentNullException.ThrowIfNull(header);
        EnsureMonth(header.PlanMonth);
    }

    /// <summary>
    /// 未作废明细的预测数量合计
    /// </summary>
    /// <param name="rows">同一销售预测下的明细</param>
    /// <returns>数量合计</returns>
    public static decimal SumQuantity(IEnumerable<TaktSalesForecastLine> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return rows.Where(x => x.IsObsolete == 0).Sum(x => x.PlanQuantity);
    }
}
