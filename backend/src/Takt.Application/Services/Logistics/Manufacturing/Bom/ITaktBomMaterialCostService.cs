// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Bom
// 文件名称：ITaktBomMaterialCostService.cs
// 创建时间：2026-11-18
// 创建人：Takt365(Cursor AI)
// 功能描述：材料成本机种选项、产品选项与 BOM 树（独立于主表、明细 CRUD）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Bom;

/// <summary>
/// 材料成本机种、产品与 BOM 树。机种变更后产品选项只返回该机种；树按产品最新核算日展开。
/// </summary>
public interface ITaktBomMaterialCostService
{
    /// <summary>
    /// 机种选项（成本头 ModelCode 去重；DictValue=ModelCode）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="keyword">编码或名称</param>
    /// <returns>机种选项</returns>
    Task<List<TaktSelectOption>> GetBomMaterialCostModelOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 产品选项（须机种；DictValue=ProductCode，ExtValue=ModelCode）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="modelCode">机种；空则返回空列表</param>
    /// <param name="keyword">编码或描述</param>
    /// <returns>产品选项</returns>
    Task<List<TaktSelectOption>> GetBomMaterialCostProductOptionsAsync(string? plantCode = null, string? modelCode = null, string? keyword = null);

    /// <summary>
    /// BOM 树（产品为根，组件按层级与行号建树）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="productCode">产品编码</param>
    /// <param name="modelCode">机种；可空</param>
    /// <returns>树根；无数据时为空列表</returns>
    Task<List<TaktBomMaterialCostTreeNodeDto>> GetBomMaterialCostTreeAsync(string? plantCode = null, string? productCode = null, string? modelCode = null);

    /// <summary>
    /// 解析取数月份：上月有成本头用上月，否则用最大核算日所在月
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="modelCode">机种；可空</param>
    /// <param name="productCode">产品；可空</param>
    /// <returns>月份窗口；无数据时为 null</returns>
    Task<TaktBomMaterialCostMonthWindowDto?> ResolveBomMaterialCostOptionMonthAsync(string? plantCode, string? modelCode = null, string? productCode = null);
}
