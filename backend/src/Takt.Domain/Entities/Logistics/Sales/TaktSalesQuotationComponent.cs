#nullable enable
// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Sales
// 文件名称：TaktSalesQuotationComponent.cs
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价 BOM 构成组件快照（Header→Product→Component；来源 TaktBomMaterialCostLine）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Sales;

/// <summary>
/// 销售报价 BOM 构成组件快照（仅材料组件；由重算写入，只读展示；工时汇总在成品行 TaktSalesQuotationProduct）
/// <para>业务唯一键：Tenant+Company+SalesQuotationProductId+BomLevel+BomItemCode+LineNumber+ComponentCode（对齐 TaktBomMaterialCostLine 业务键；同成品快照核算日相同）。</para>
/// </summary>
[SugarTable("takt_logistics_sales_quotation_component", "销售报价构成组件表")]
[SugarIndex("ix_sales_quotation_component_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_component_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_component_header", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesQuotationHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_sales_quotation_component_product", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SalesQuotationProductId), OrderByType.Asc, false)]
[SugarIndex(
    "ix_sales_quotation_component_unique",
    new[]
    {
        nameof(TenantCode), nameof(CompanyCode), nameof(SalesQuotationProductId),
        nameof(BomLevel), nameof(BomItemCode), nameof(LineNumber), nameof(ComponentCode),
    },
    new[]
    {
        OrderByType.Asc, OrderByType.Asc, OrderByType.Asc,
        OrderByType.Asc, OrderByType.Asc, OrderByType.Asc, OrderByType.Asc,
    },
    true)]
public class TaktSalesQuotationComponent : TaktCompanyEntityBase
{
    /// <summary>
    /// 销售报价主表 Id
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_header_id", ColumnDescription = "销售报价ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价成品/半成品行 Id（TaktSalesQuotationProduct）
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_product_id", ColumnDescription = "销售报价产品ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

    /// <summary>
    /// 销售报价编码（冗余）
    /// </summary>
    [SugarColumn(ColumnName = "sales_quotation_code", ColumnDescription = "销售报价编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（直接带入 TaktBomMaterialCostLine.LineNumber；步长 10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 层级（快照自 TaktBomMaterialCostLine.BomLevel；前导点表示展开深度，如 1、.1、..2）
    /// </summary>
    [SugarColumn(ColumnName = "bom_level", ColumnDescription = "层级", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string BomLevel { get; set; } = string.Empty;

    /// <summary>
    /// BOM 项目号（快照自 TaktBomMaterialCostLine.BomItemCode，如 0010；与层级+行号+组件编码组成业务唯一键）
    /// </summary>
    [SugarColumn(ColumnName = "bom_item_code", ColumnDescription = "BOM项目号", ColumnDataType = "nvarchar", Length = 4, IsNullable = false, DefaultValue = "")]
    public string BomItemCode { get; set; } = string.Empty;

    /// <summary>
    /// 组件编码（BOM 子件；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [SugarColumn(ColumnName = "component_code", ColumnDescription = "组件编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string ComponentCode { get; set; } = string.Empty;

    /// <summary>
    /// 组件标识（整棵 BOM 树均落库；0=不参与共通/专用；1=共通；2=专用。判定仅采购件 F：批量空+生产相关=X+PCB空+采购=F+特殊采购空；≥2 成品含同编码=共通）
    /// </summary>
    [SugarColumn(ColumnName = "component_share_type", ColumnDescription = "组件标识", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ComponentShareType { get; set; } = 0;

    /// <summary>
    /// 组件描述
    /// </summary>
    [SugarColumn(ColumnName = "component_description", ColumnDescription = "组件描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? ComponentDescription { get; set; }

    /// <summary>
    /// 组件数量
    /// </summary>
    [SugarColumn(ColumnName = "component_quantity", ColumnDescription = "组件数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ComponentQuantity { get; set; } = 0;

    /// <summary>
    /// 标准损耗率（0-100，百分数；材料默认 0.5；与 TaktBillOfMaterialLine.ScrapRate 同语义）
    /// </summary>
    [SugarColumn(ColumnName = "scrap_rate", ColumnDescription = "标准损耗率", ColumnDataType = "decimal", Length = 5, DecimalDigits = 2, IsNullable = false, DefaultValue = "0.5")]
    public decimal ScrapRate { get; set; } = 0.5m;

    /// <summary>
    /// 实际组件数量（组件数量 × (1 + 标准损耗率/100)）
    /// </summary>
    [SugarColumn(ColumnName = "actual_component_quantity", ColumnDescription = "实际组件数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ActualComponentQuantity { get; set; } = 0;

    /// <summary>
    /// 批量标识（空才参与成本合计；X 排除；快照自 TaktBomMaterialCostLine.BatchIndicator）
    /// </summary>
    [SugarColumn(ColumnName = "batch_indicator", ColumnDescription = "批量标识", ColumnDataType = "nvarchar", Length = 1, IsNullable = true)]
    public string? BatchIndicator { get; set; }

    /// <summary>
    /// 生产相关（空或 X；快照自 TaktBomMaterialCostLine.ProductionRelated）
    /// </summary>
    [SugarColumn(ColumnName = "production_related", ColumnDescription = "生产相关", ColumnDataType = "nvarchar", Length = 1, IsNullable = true)]
    public string? ProductionRelated { get; set; }

    /// <summary>
    /// PCB SECT 标识（空才可参与成本合计；非空排除；快照自 TaktBomMaterialCostLine.PcbSectIndicator）
    /// </summary>
    [SugarColumn(ColumnName = "pcb_sect_indicator", ColumnDescription = "PCB SECT标识", ColumnDataType = "nvarchar", Length = 1, IsNullable = true)]
    public string? PcbSectIndicator { get; set; }

    /// <summary>
    /// 采购类型（F=外部采购，E=自制生产；快照自 TaktBomMaterialCostLine.PurchaseType）
    /// </summary>
    [SugarColumn(ColumnName = "purchase_type", ColumnDescription = "采购类型", ColumnDataType = "nvarchar", Length = 1, IsNullable = false, DefaultValue = "F")]
    public string PurchaseType { get; set; } = "F";

    /// <summary>
    /// 特殊采购类（空才参与成本合计；有值排除；Length=50 与 TaktBomMaterialCostLine.SpecialProcurementType 同长）
    /// </summary>
    [SugarColumn(ColumnName = "special_procurement_type", ColumnDescription = "特殊采购类", ColumnDataType = "nvarchar", Length = 50, IsNullable = true)]
    public string? SpecialProcurementType { get; set; }

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；快照自 TaktBomMaterialCostLine.ProfitCenterCode）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_code", ColumnDescription = "利润中心", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；快照自 TaktBomMaterialCostLine.SupplierCode）
    /// </summary>
    [SugarColumn(ColumnName = "supplier_code", ColumnDescription = "供应商", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购组（选项 TaktPurchaseGroups/options；DictValue=Id；快照自 TaktBomMaterialCostLine.PurchaseGroup）
    /// </summary>
    [SugarColumn(ColumnName = "purchase_group", ColumnDescription = "采购组", ColumnDataType = "nvarchar", Length = 3, IsNullable = false)]
    public string PurchaseGroup { get; set; } = string.Empty;

    /// <summary>
    /// 移动平均价快照
    /// </summary>
    [SugarColumn(ColumnName = "moving_average_price", ColumnDescription = "移动平均价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal MovingAveragePrice { get; set; } = 0;

    /// <summary>
    /// 移动价格单位（默认 0；重算时 ≤0 按 1 换算）
    /// </summary>
    [SugarColumn(ColumnName = "moving_price_unit", ColumnDescription = "移动价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int MovingPriceUnit { get; set; } = 0;

    /// <summary>
    /// 标准价格（BOM 暂无独立标准价列时重算用移动平均价兜底写入）
    /// </summary>
    [SugarColumn(ColumnName = "standard_price", ColumnDescription = "标准价格", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal StandardPrice { get; set; } = 0;

    /// <summary>
    /// 标准价格单位（字典 logistics_materials_price_unit_param；与标准价格成对；默认 0；重算时 ≤0 按 1 换算）
    /// </summary>
    [SugarColumn(ColumnName = "standard_price_unit", ColumnDescription = "标准价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int StandardPriceUnit { get; set; } = 0;

    /// <summary>
    /// 采购价格快照（采购净价）
    /// </summary>
    [SugarColumn(ColumnName = "net_purchase_price", ColumnDescription = "采购价格", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal NetPurchasePrice { get; set; } = 0;

    /// <summary>
    /// 采购价格单位（默认 0；重算时 ≤0 按 1 换算）
    /// </summary>
    [SugarColumn(ColumnName = "purchase_price_unit", ColumnDescription = "采购价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int PurchasePriceUnit { get; set; } = 0;

    /// <summary>
    /// 移动材料成本（含损耗；单件成品）
    /// </summary>
    [SugarColumn(ColumnName = "component_material_cost_moving", ColumnDescription = "移动材料成本", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ComponentMaterialCostMoving { get; set; } = 0;

    /// <summary>
    /// 标准材料成本（含损耗；单件成品）
    /// </summary>
    [SugarColumn(ColumnName = "component_material_cost_standard", ColumnDescription = "标准材料成本", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ComponentMaterialCostStandard { get; set; } = 0;

    /// <summary>
    /// 采购材料成本（含损耗；单件成品）
    /// </summary>
    [SugarColumn(ColumnName = "component_material_cost_purchase", ColumnDescription = "采购材料成本", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ComponentMaterialCostPurchase { get; set; } = 0;

    /// <summary>
    /// BOM 核算日快照（必填；来源 TaktBomMaterialCostLine.CostingDate，BOM 核算日永不为空，写入时直接带入）
    /// </summary>
    [SugarColumn(ColumnName = "costing_date", ColumnDescription = "核算日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime CostingDate { get; set; }

    /// <summary>
    /// 销售报价主表
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(SalesQuotationHeaderId))]
    public TaktSalesQuotationHeader? SalesQuotationHeader { get; set; }

    /// <summary>
    /// 销售报价成品/半成品行
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(SalesQuotationProductId))]
    public TaktSalesQuotationProduct? SalesQuotationProduct { get; set; }
}
