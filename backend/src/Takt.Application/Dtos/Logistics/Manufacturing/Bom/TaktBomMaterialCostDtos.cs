// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Bom
// 文件名称：TaktBomMaterialCostDtos.cs
// 创建时间：2026-11-18
// 创建人：Takt365(Cursor AI)
// 功能描述：材料成本机种/产品选项与 BOM 树 DTO（独立于主表、明细 CRUD）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Application.Dtos.Logistics.Manufacturing.Bom;

/// <summary>
/// 材料成本机种/产品选项查询（工厂必填；产品选项须再传机种）
/// </summary>
public class TaktBomMaterialCostOptionQueryDto
{
    /// <summary>
    /// 工厂代码（空则返回空列表）
    /// </summary>
    public string? PlantCode { get; set; }

    /// <summary>
    /// 机种编码（产品选项必填；空则产品选项返回空列表）
    /// </summary>
    public string? ModelCode { get; set; }

    /// <summary>
    /// 产品编码（树查询必填）
    /// </summary>
    public string? ProductCode { get; set; }

    /// <summary>
    /// 远程搜索关键字（机种：编码/名称；产品：编码/描述；可空）
    /// </summary>
    public string? Keyword { get; set; }
}

/// <summary>
/// 材料成本取数月份。上月有未删除成本头时用上月，否则用该范围内最大核算日所在月。
/// </summary>
public class TaktBomMaterialCostMonthWindowDto
{
    /// <summary>
    /// 月初（含）
    /// </summary>
    public DateTime MonthStart { get; set; }

    /// <summary>
    /// 下月初（不含）
    /// </summary>
    public DateTime MonthEndExclusive { get; set; }

    /// <summary>
    /// 会计期间 yyyy-MM
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;
}

/// <summary>
/// 材料成本 BOM 树节点（产品为根，组件按层级与行号挂到最近的较浅祖先）
/// </summary>
public class TaktBomMaterialCostTreeNodeDto
{
    /// <summary>
    /// 节点键（产品根为产品编码；组件为「层级|行号」）
    /// </summary>
    public string NodeKey { get; set; } = string.Empty;

    /// <summary>
    /// 层级原文（产品根为空）
    /// </summary>
    public string BomLevel { get; set; } = string.Empty;

    /// <summary>
    /// 行号（产品根为 0）
    /// </summary>
    public int LineNumber { get; set; }

    /// <summary>
    /// 层级深度（产品根为 0）
    /// </summary>
    public int Depth { get; set; }

    /// <summary>
    /// BOM 项目号
    /// </summary>
    public string BomItemCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码
    /// </summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 组件编码（产品根等于产品编码）
    /// </summary>
    public string ComponentCode { get; set; } = string.Empty;

    /// <summary>
    /// 组件描述（产品根为产品描述）
    /// </summary>
    public string ComponentDescription { get; set; } = string.Empty;

    /// <summary>
    /// 组件数量（产品根为 0）
    /// </summary>
    public decimal ComponentQuantity { get; set; }

    /// <summary>
    /// 是否叶子
    /// </summary>
    public bool IsLeaf { get; set; }

    /// <summary>
    /// 子节点
    /// </summary>
    public List<TaktBomMaterialCostTreeNodeDto> Children { get; set; } = [];
}
