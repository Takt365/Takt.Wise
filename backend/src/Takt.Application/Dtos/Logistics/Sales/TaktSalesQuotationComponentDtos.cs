// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesQuotationComponentDtos.cs
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价 BOM 构成组件快照 DTO
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Sales;

/// <summary>
/// 销售报价 BOM 构成组件快照 DTO
/// </summary>
public class TaktSalesQuotationComponentDto : TaktCompanyDtoBase
{
    /// <summary>BOM 构成组件 Id</summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationComponentId { get; set; }

    /// <summary>销售报价主表 Id</summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>销售报价成品/半成品行 Id</summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

    /// <summary>销售报价编码</summary>
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>行号（来自 TaktBomMaterialCostLine.LineNumber）</summary>
    public int LineNumber { get; set; }

    /// <summary>层级（BOM 展开；前导点表示深度）</summary>
    public string BomLevel { get; set; } = string.Empty;

    /// <summary>BOM 项目号（来自 TaktBomMaterialCostLine.BomItemCode）</summary>
    public string BomItemCode { get; set; } = string.Empty;

    /// <summary>组件编码</summary>
    public string ComponentCode { get; set; } = string.Empty;

    /// <summary>组件标识（0=不参与共通/专用；1=共通；2=专用；判定仅采购件 F）</summary>
    public int ComponentShareType { get; set; } = 0;

    /// <summary>所属成品行号（预览归属；不落库）</summary>
    public int ProductLineNumber { get; set; }

    /// <summary>组件描述</summary>
    public string? ComponentDescription { get; set; }

    /// <summary>组件数量</summary>
    public decimal ComponentQuantity { get; set; }

    /// <summary>标准损耗率（百分数；默认 0.5）</summary>
    public decimal ScrapRate { get; set; }

    /// <summary>实际组件数量（含损耗）</summary>
    public decimal ActualComponentQuantity { get; set; }

    /// <summary>批量标识</summary>
    public string? BatchIndicator { get; set; }

    /// <summary>生产相关</summary>
    public string? ProductionRelated { get; set; }

    /// <summary>PCB SECT 标识</summary>
    public string? PcbSectIndicator { get; set; }

    /// <summary>采购类型</summary>
    public string PurchaseType { get; set; } = "F";

    /// <summary>特殊采购类</summary>
    public string? SpecialProcurementType { get; set; }

    /// <summary>利润中心</summary>
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>供应商编码</summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>采购组（快照自 TaktBomMaterialCostLine.PurchaseGroup）</summary>
    public string PurchaseGroup { get; set; } = string.Empty;

    /// <summary>移动平均价</summary>
    public decimal MovingAveragePrice { get; set; }

    /// <summary>移动价格单位</summary>
    public int MovingPriceUnit { get; set; }

    /// <summary>标准价格（暂用移动价兜底）</summary>
    public decimal StandardPrice { get; set; }

    /// <summary>标准价格单位</summary>
    public int StandardPriceUnit { get; set; }

    /// <summary>采购价格（采购净价）</summary>
    public decimal NetPurchasePrice { get; set; }

    /// <summary>采购价格单位</summary>
    public int PurchasePriceUnit { get; set; }

    /// <summary>移动材料成本（含损耗；单件成品）</summary>
    public decimal ComponentMaterialCostMoving { get; set; }

    /// <summary>标准材料成本（含损耗；单件成品）</summary>
    public decimal ComponentMaterialCostStandard { get; set; }

    /// <summary>采购材料成本（含损耗；单件成品）</summary>
    public decimal ComponentMaterialCostPurchase { get; set; }

    /// <summary>BOM 核算日快照（必填；来源 TaktBomMaterialCostLine.CostingDate，写入时直接带入）</summary>
    public DateTime CostingDate { get; set; }
}
