// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Bom
// 文件名称：TaktBomMaterialCostLine.cs
// 创建时间：2026-07-13
// 创建人：Takt365(Cursor AI)
// 功能描述：BOM 物料成本展开行（产品-组件用量与移动平均价/采购净价快照）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Bom;

/// <summary>
/// BOM 物料成本明细行（业务源数据：先导入/维护明细，再按工厂+产品+核算日聚合写入 TaktBomMaterialCostHeader；与主表按产品编码+核算日期关联，不存主表 Id）
/// <para>软删除：本表业务上永不软删，IsDeleted 恒为 0；计算/回填勿按软删过滤明细。</para>
/// </summary>
[SugarTable("takt_logistics_manufacturing_bom_material_cost_line", "材料成本明细表")]
[SugarIndex("ix_bom_material_cost_line_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_bom_material_cost_line_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex(
    "ix_takt_logistics_manufacturing_bom_material_cost_item_line_unique",
    new[]
    {
        nameof(TenantCode), nameof(CompanyCode), nameof(PlantCode), nameof(BomLevel),
        nameof(BomItemCode), nameof(ProductCode), nameof(LineNumber), nameof(ComponentCode),
        nameof(CostingDate)
    },
    new[]
    {
        OrderByType.Asc, OrderByType.Asc, OrderByType.Asc, OrderByType.Asc,
        OrderByType.Asc, OrderByType.Asc, OrderByType.Asc, OrderByType.Asc,
        OrderByType.Asc
    },
    true)]
[SugarIndex("ix_takt_logistics_manufacturing_bom_material_cost_item_plant_code", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_bom_material_cost_item_product_code", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ProductCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_bom_material_cost_item_component_code", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ComponentCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_bom_material_cost_item_period_code", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_bom_material_cost_item_costing_date", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(CostingDate), OrderByType.Asc, false)]
public class TaktBomMaterialCostLine : TaktCompanyEntityBase
{
    /// <summary>
    /// 层级（BOM 展开层级，如 01/02）
    /// </summary>
    [SugarColumn(ColumnName = "bom_level", ColumnDescription = "层级", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string BomLevel { get; set; } = string.Empty;

    /// <summary>
    /// BOM 项目号（子件行项目号，如 0010）
    /// </summary>
    [SugarColumn(ColumnName = "bom_item_code", ColumnDescription = "BOM项目号", ColumnDataType = "nvarchar", Length = 4, IsNullable = false)]
    public string BomItemCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
    /// </summary>
    [SugarColumn(ColumnName = "product_code", ColumnDescription = "产品编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false, DefaultValue = "10")]
    public int LineNumber { get; set; } = 10;

    /// <summary>
    /// 产品描述
    /// </summary>
    [SugarColumn(ColumnName = "product_description", ColumnDescription = "产品描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// 组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
    /// </summary>
    [SugarColumn(ColumnName = "component_code", ColumnDescription = "组件编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string ComponentCode { get; set; } = string.Empty;

    /// <summary>
    /// 组件描述
    /// </summary>
    [SugarColumn(ColumnName = "component_description", ColumnDescription = "组件描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string ComponentDescription { get; set; } = string.Empty;

    /// <summary>
    /// 组件数量
    /// </summary>
    [SugarColumn(ColumnName = "component_quantity", ColumnDescription = "组件数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal ComponentQuantity { get; set; } = 0;

    /// <summary>
    /// 批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）
    /// </summary>
    [SugarColumn(ColumnName = "batch_indicator", ColumnDescription = "批量标识", ColumnDataType = "nvarchar", Length = 1, IsNullable = true)]
    public string? BatchIndicator { get; set; }

    /// <summary>
    /// 生产相关（空或 X）
    /// </summary>
    [SugarColumn(ColumnName = "production_related", ColumnDescription = "生产相关", ColumnDataType = "nvarchar", Length = 1, IsNullable = true)]
    public string? ProductionRelated { get; set; }

    /// <summary>
    /// PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）
    /// </summary>
    [SugarColumn(ColumnName = "pcb_sect_indicator", ColumnDescription = "PCB SECT标识", ColumnDataType = "nvarchar", Length = 1, IsNullable = true)]
    public string? PcbSectIndicator { get; set; }

    /// <summary>
    /// 采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数
    /// </summary>
    [SugarColumn(ColumnName = "purchase_type", ColumnDescription = "采购类型", ColumnDataType = "nvarchar", Length = 1, IsNullable = false, DefaultValue = "F")]
    public string PurchaseType { get; set; } = "F";

    /// <summary>
    /// 特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）
    /// </summary>
    [SugarColumn(ColumnName = "special_procurement_type", ColumnDescription = "特殊采购类", ColumnDataType = "nvarchar", Length = 50, IsNullable = true)]
    public string? SpecialProcurementType { get; set; }

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_code", ColumnDescription = "利润中心", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）
    /// </summary>
    [SugarColumn(ColumnName = "moving_average_price", ColumnDescription = "移动平均价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal MovingAveragePrice { get; set; } = 0;

    /// <summary>
    /// 移动价格单位
    /// </summary>
    [SugarColumn(ColumnName = "moving_price_unit", ColumnDescription = "移动价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "1000")]
    public int MovingPriceUnit { get; set; } = 1000;

    /// <summary>
    /// 移动货币（字典 accounting_financial_currency_code；默认 CNY）
    /// </summary>
    [SugarColumn(ColumnName = "moving_price_currency_code", ColumnDescription = "移动货币", ColumnDataType = "nvarchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string MovingPriceCurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 标准价格（5 位小数）
    /// </summary>
    [SugarColumn(ColumnName = "standard_price", ColumnDescription = "标准价格", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal StandardPrice { get; set; } = 0;

    /// <summary>
    /// 标准价格单位
    /// </summary>
    [SugarColumn(ColumnName = "standard_price_unit", ColumnDescription = "标准价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "1000")]
    public int StandardPriceUnit { get; set; } = 1000;

    /// <summary>
    /// 标准货币（字典 accounting_financial_currency_code；默认 CNY）
    /// </summary>
    [SugarColumn(ColumnName = "standard_currency_code", ColumnDescription = "标准货币", ColumnDataType = "nvarchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string StandardCurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 采购组织（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    [SugarColumn(ColumnName = "purchase_organization", ColumnDescription = "采购组织", ColumnDataType = "nvarchar", Length = 4, IsNullable = false, DefaultValue = "C100")]
    public string PurchaseOrganization { get; set; } = "C100";

    /// <summary>
    /// 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
    /// </summary>
    [SugarColumn(ColumnName = "supplier_code", ColumnDescription = "供应商", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购组（选项 TaktPurchaseGroups/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "purchase_group", ColumnDescription = "采购组", ColumnDataType = "nvarchar", Length = 3, IsNullable = false)]
    public string PurchaseGroup { get; set; } = string.Empty;

    /// <summary>
    /// 净价（采购价格，5 位小数）
    /// </summary>
    [SugarColumn(ColumnName = "net_purchase_price", ColumnDescription = "净价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal NetPurchasePrice { get; set; } = 0;

    /// <summary>
    /// 采购价格单位
    /// </summary>
    [SugarColumn(ColumnName = "purchase_price_unit", ColumnDescription = "采购价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "1000")]
    public int PurchasePriceUnit { get; set; } = 1000;

    /// <summary>
    /// 采购货币（字典 accounting_financial_currency_code；默认 CNY）
    /// </summary>
    [SugarColumn(ColumnName = "purchase_currency_code", ColumnDescription = "采购货币", ColumnDataType = "nvarchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string PurchaseCurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
    /// </summary>
    [SugarColumn(ColumnName = "period_code", ColumnDescription = "会计期间", ColumnDataType = "varchar", Length = 7, IsNullable = false)]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 核算日期
    /// </summary>
    [SugarColumn(ColumnName = "costing_date", ColumnDescription = "核算日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime CostingDate { get; set; }

    // ========================================
    // 导航属性区域
    // ========================================

    /// <summary>
    /// 材料成本主表（按产品编码+核算日期关联；同工厂。不存主表 Id）
    /// </summary>
    [Navigate(
        NavigateType.ManyToOne,
        nameof(PlantCode) + "," + nameof(ProductCode) + "," + nameof(CostingDate),
        nameof(TaktBomMaterialCostHeader.PlantCode) + "," + nameof(TaktBomMaterialCostHeader.ProductCode) + "," + nameof(TaktBomMaterialCostHeader.CostingDate))]
    public TaktBomMaterialCostHeader? BomMaterialCostHeader { get; set; }
}
