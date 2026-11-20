// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Models.Logistics.Manufacturing
// 文件名称：TaktBomTreeDtos.cs
// 创建时间：2026-11-18
// 创建人：Takt365(Cursor AI)
// 功能描述：BOM 树节点。节点由层级与行号确定，深度为层级前导点数。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Shared.Models.Logistics.Manufacturing;

/// <summary>
/// BOM 树节点。同一棵树内节点键为「层级|行号」。
/// </summary>
/// <typeparam name="T">行数据</typeparam>
public sealed class TaktBomTreeNodeDto<T> where T : class
{
    /// <summary>
    /// 层级原文（前导点表示深度，如 1、.1、..2）
    /// </summary>
    public string BomLevel { get; set; } = string.Empty;

    /// <summary>
    /// 行号
    /// </summary>
    public int LineNumber { get; set; }

    /// <summary>
    /// 层级深度。空层级为 int.MaxValue。
    /// </summary>
    public int Depth { get; set; }

    /// <summary>
    /// 节点键（层级|行号）
    /// </summary>
    public string NodeKey { get; set; } = string.Empty;

    /// <summary>
    /// 行数据
    /// </summary>
    public T Item { get; set; } = null!;

    /// <summary>
    /// 子节点。更深一层挂在最近的较浅祖先下。
    /// </summary>
    public List<TaktBomTreeNodeDto<T>> Children { get; set; } = [];
}
