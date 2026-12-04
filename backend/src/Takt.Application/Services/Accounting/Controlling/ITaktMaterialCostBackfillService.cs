// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Controlling
// 文件名称：ITaktMaterialCostBackfillService.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：按会计期间新增或重算材料费（汇总利润中心凭证，取 BOM 材料成本计算总材料费与比率；重算覆盖前把旧值完整写入 ExtField）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Application.Services.Accounting.Controlling;

/// <summary>
/// 按会计期间新增或重算材料费
/// </summary>
public interface ITaktMaterialCostBackfillService
{
    /// <summary>
    /// 按会计期间新增材料费：汇总利润中心凭证，取 BOM 材料成本计算总材料费与比率；同键已存在则跳过
    /// </summary>
    /// <param name="periodCode">会计期间（YYYY-MM）</param>
    /// <returns>新增计数</returns>
    Task<TaktMaterialCostBackfillResult> BackfillMaterialCostAsync(string periodCode);

    /// <summary>
    /// 按会计期间重算材料费：口径与新增相同；已有行先把改前、改后完整字段追加到 ExtField 再覆盖，没有的行新增
    /// </summary>
    /// <param name="periodCode">会计期间（YYYY-MM）</param>
    /// <returns>重算计数</returns>
    Task<TaktMaterialCostBackfillResult> RecalculateMaterialCostAsync(string periodCode);
}

/// <summary>
/// 按期间新增材料费的结果
/// </summary>
public sealed class TaktMaterialCostBackfillResult
{
    /// <summary>
    /// 会计期间
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 扫描的利润中心凭证行数
    /// </summary>
    public int ScannedVoucherCount { get; set; }

    /// <summary>
    /// 新增材料费行数
    /// </summary>
    public int InsertedCount { get; set; }

    /// <summary>
    /// 同键已存在、未覆盖的行数（仅新增任务）
    /// </summary>
    public int SkippedExistingCount { get; set; }

    /// <summary>
    /// 重算覆盖的材料费行数
    /// </summary>
    public int UpdatedCount { get; set; }

    /// <summary>
    /// 未匹配到 BOM 材料成本的分组数（单位成本按 0）
    /// </summary>
    public int MissingBomCostCount { get; set; }
}
