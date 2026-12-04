// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Helpers
// 文件名称：TaktBomTreeHelper.cs
// 创建时间：2026-11-18
// 创建人：Takt365(Cursor AI)
// 功能描述：BOM 树通用构建。节点由层级与行号确定；先按行号再按层级排序，深度更大的行挂到最近的较浅祖先。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Shared.Models.Logistics.Manufacturing;

namespace Takt.Shared.Helpers;

/// <summary>
/// BOM 树（层级 + 行号）。空层级深度为 int.MaxValue，排序靠后。
/// </summary>
public static class TaktBomTreeHelper
{
    /// <summary>
    /// 层级前导点数（1→0，.1→1，..2→2）。空层级返回 int.MaxValue。
    /// </summary>
    /// <param name="bomLevel">层级</param>
    /// <returns>深度</returns>
    public static int ParseBomLevelDotDepth(string? bomLevel)
    {
        if (string.IsNullOrWhiteSpace(bomLevel))
        {
            return int.MaxValue;
        }
        var text = bomLevel.Trim();
        var depth = 0;
        while (depth < text.Length && text[depth] == '.')
        {
            depth++;
        }
        return depth;
    }

    /// <summary>
    /// 层级去掉前导点后的数字（.1→1，01→1）。非数字或空层级返回 int.MaxValue。
    /// </summary>
    /// <param name="bomLevel">层级</param>
    /// <returns>数字键</returns>
    public static int ParseBomLevelNumericPart(string? bomLevel)
    {
        if (string.IsNullOrWhiteSpace(bomLevel))
        {
            return int.MaxValue;
        }
        var text = bomLevel.Trim();
        var start = 0;
        while (start < text.Length && text[start] == '.')
        {
            start++;
        }
        if (start >= text.Length)
        {
            return int.MaxValue;
        }
        var end = start;
        while (end < text.Length && char.IsDigit(text[end]))
        {
            end++;
        }
        if (end == start)
        {
            return int.MaxValue;
        }
        return int.TryParse(
            text.AsSpan(start, end - start),
            System.Globalization.NumberStyles.Integer,
            System.Globalization.CultureInfo.InvariantCulture,
            out var number)
            ? number
            : int.MaxValue;
    }

    /// <summary>
    /// 同一棵树内的节点键（层级|行号）
    /// </summary>
    /// <param name="bomLevel">层级</param>
    /// <param name="lineNumber">行号</param>
    /// <returns>节点键</returns>
    public static string NodeKey(string? bomLevel, int lineNumber)
    {
        return $"{bomLevel?.Trim() ?? string.Empty}|{lineNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
    }

    /// <summary>
    /// 行比较：行号，再层级深度，再层级数字，再层级原文。
    /// </summary>
    /// <param name="lineNumberA">行号 A</param>
    /// <param name="bomLevelA">层级 A</param>
    /// <param name="lineNumberB">行号 B</param>
    /// <param name="bomLevelB">层级 B</param>
    /// <returns>比较结果</returns>
    public static int CompareLineAndLevel(int lineNumberA, string? bomLevelA, int lineNumberB, string? bomLevelB)
    {
        var lineDiff = lineNumberA.CompareTo(lineNumberB);
        if (lineDiff != 0)
        {
            return lineDiff;
        }
        var depthDiff = ParseBomLevelDotDepth(bomLevelA).CompareTo(ParseBomLevelDotDepth(bomLevelB));
        if (depthDiff != 0)
        {
            return depthDiff;
        }
        var numericDiff = ParseBomLevelNumericPart(bomLevelA).CompareTo(ParseBomLevelNumericPart(bomLevelB));
        if (numericDiff != 0)
        {
            return numericDiff;
        }
        return string.Compare(
            bomLevelA?.Trim() ?? string.Empty,
            bomLevelB?.Trim() ?? string.Empty,
            StringComparison.Ordinal);
    }

    /// <summary>
    /// 报价构成默认排序键比较：产品编码 → 行号 → 层级 → BOM 项目号。
    /// </summary>
    /// <param name="productCodeA">产品编码 A</param>
    /// <param name="lineNumberA">行号 A</param>
    /// <param name="bomLevelA">层级 A</param>
    /// <param name="bomItemCodeA">BOM 项目号 A</param>
    /// <param name="productCodeB">产品编码 B</param>
    /// <param name="lineNumberB">行号 B</param>
    /// <param name="bomLevelB">层级 B</param>
    /// <param name="bomItemCodeB">BOM 项目号 B</param>
    /// <returns>比较结果</returns>
    public static int CompareProductLineLevelBomItem(
        string? productCodeA,
        int lineNumberA,
        string? bomLevelA,
        string? bomItemCodeA,
        string? productCodeB,
        int lineNumberB,
        string? bomLevelB,
        string? bomItemCodeB)
    {
        var productDiff = string.Compare(
            productCodeA?.Trim() ?? string.Empty,
            productCodeB?.Trim() ?? string.Empty,
            StringComparison.OrdinalIgnoreCase);
        if (productDiff != 0)
        {
            return productDiff;
        }
        var lineLevelDiff = CompareLineAndLevel(lineNumberA, bomLevelA, lineNumberB, bomLevelB);
        if (lineLevelDiff != 0)
        {
            return lineLevelDiff;
        }
        return string.Compare(
            bomItemCodeA?.Trim() ?? string.Empty,
            bomItemCodeB?.Trim() ?? string.Empty,
            StringComparison.Ordinal);
    }

    /// <summary>
    /// 按层级与行号构建树。先排序，再把更深的行挂到最近的较浅祖先下。
    /// </summary>
    /// <typeparam name="T">行数据</typeparam>
    /// <param name="rows">同一棵树的行</param>
    /// <param name="bomLevel">层级</param>
    /// <param name="lineNumber">行号</param>
    /// <returns>根节点</returns>
    /// <exception cref="ArgumentNullException">rows、bomLevel 或 lineNumber 为空</exception>
    public static IReadOnlyList<TaktBomTreeNodeDto<T>> Build<T>(
        IEnumerable<T> rows,
        Func<T, string?> bomLevel,
        Func<T, int> lineNumber) where T : class
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(bomLevel);
        ArgumentNullException.ThrowIfNull(lineNumber);
        var ordered = rows
            .OrderBy(item => lineNumber(item))
            .ThenBy(item => ParseBomLevelDotDepth(bomLevel(item)))
            .ThenBy(item => ParseBomLevelNumericPart(bomLevel(item)))
            .ThenBy(item => bomLevel(item)?.Trim() ?? string.Empty, StringComparer.Ordinal)
            .ToList();
        var roots = new List<TaktBomTreeNodeDto<T>>();
        var stack = new List<TaktBomTreeNodeDto<T>>();
        foreach (var item in ordered)
        {
            var level = bomLevel(item)?.Trim() ?? string.Empty;
            var line = lineNumber(item);
            var depth = ParseBomLevelDotDepth(level);
            while (stack.Count > 0 && stack[^1].Depth >= depth)
            {
                stack.RemoveAt(stack.Count - 1);
            }
            var node = new TaktBomTreeNodeDto<T>
            {
                BomLevel = level,
                LineNumber = line,
                Depth = depth,
                NodeKey = NodeKey(level, line),
                Item = item,
            };
            if (stack.Count == 0)
            {
                roots.Add(node);
            }
            else
            {
                stack[^1].Children.Add(node);
            }
            stack.Add(node);
        }
        return roots;
    }

    /// <summary>
    /// 先序展开（父节点后紧跟其子树），供表格按树顺序输出。
    /// </summary>
    /// <typeparam name="T">行数据</typeparam>
    /// <param name="roots">根节点</param>
    /// <returns>先序节点</returns>
    /// <exception cref="ArgumentNullException">roots 为空</exception>
    public static IReadOnlyList<TaktBomTreeNodeDto<T>> FlattenPreorder<T>(
        IEnumerable<TaktBomTreeNodeDto<T>> roots) where T : class
    {
        ArgumentNullException.ThrowIfNull(roots);
        var list = new List<TaktBomTreeNodeDto<T>>();
        var stack = new Stack<TaktBomTreeNodeDto<T>>();
        foreach (var root in roots.Reverse())
        {
            stack.Push(root);
        }
        while (stack.Count > 0)
        {
            var node = stack.Pop();
            list.Add(node);
            for (var index = node.Children.Count - 1; index >= 0; index--)
            {
                stack.Push(node.Children[index]);
            }
        }
        return list;
    }
}
