// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Accounting.Financial
// 文件名称：TaktInventoryProvisionLine.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：存货跌价准备明细（A/B/C 库存 + A 类 1～10 年库龄数量/余额 + 库龄/NRV/最终准备；外键 InventoryProvisionHeaderId）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Accounting.Financial;

/// <summary>
/// 存货跌价准备明细（参照业界跌价明细列：物料分类 + 库存/成本/售价 + A/B/C 库存与比例 +
/// 库龄准备/NRV 准备/最终准备/调整准备 + A 类 1～10 年数量与余额 + B/C 余额；
/// 计量仍服从 IAS 2 / CAS《存货》成本与可变现净值孰低；库龄分档仅作呆滞辅助）
/// </summary>
[SugarTable("takt_accounting_financial_inventory_provision_line", "存货跌价准备明细表")]
[SugarIndex("ix_inventory_provision_line_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_inventory_provision_line_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_inventory_provision_line_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(InventoryProvisionHeaderId), OrderByType.Asc, nameof(LineNumber), OrderByType.Asc, true)]
[SugarIndex("ix_inventory_provision_line_header_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(InventoryProvisionHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_inventory_provision_line_material", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(MaterialCode), OrderByType.Asc, false)]
public class TaktInventoryProvisionLine : TaktCompanyEntityBase
{
    /// <summary>
    /// 存货跌价准备主表ID（主子表关系）
    /// </summary>
    [SugarColumn(ColumnName = "inventory_provision_header_id", ColumnDescription = "跌价准备主表ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 跌价准备编码（冗余，便于查询）
    /// </summary>
    [SugarColumn(ColumnName = "inventory_provision_code", ColumnDescription = "跌价准备编码", ColumnDataType = "varchar", Length = 40, IsNullable = false)]
    public string InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "item_type", ColumnDescription = "物料类型", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? ItemType { get; set; }

    /// <summary>
    /// 产品组（对应对方 Division；与销售产品组同长 Length=2）
    /// </summary>
    [SugarColumn(ColumnName = "division", ColumnDescription = "产品组", ColumnDataType = "nvarchar", Length = 2, IsNullable = true)]
    public string? Division { get; set; }

    /// <summary>
    /// 品类（对应对方 Category）
    /// </summary>
    [SugarColumn(ColumnName = "category", ColumnDescription = "品类", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? Category { get; set; }

    /// <summary>
    /// 机种组（对应对方 Model Group）
    /// </summary>
    [SugarColumn(ColumnName = "model_group", ColumnDescription = "机种组", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? ModelGroup { get; set; }

    /// <summary>
    /// 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? MaterialDescription { get; set; }

    /// <summary>
    /// 机种（对应对方 Model；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "model_code", ColumnDescription = "机种", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? ModelCode { get; set; }

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    [SugarColumn(ColumnName = "valuation", ColumnDescription = "评估类别", ColumnDataType = "nvarchar", Length = 4, IsNullable = false)]
    public string Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    [SugarColumn(ColumnName = "unit_code", ColumnDescription = "计量单位", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? UnitCode { get; set; }

    /// <summary>
    /// 库存数量（对应对方 Inventory Qty；基本单位期末结存）
    /// </summary>
    [SugarColumn(ColumnName = "stock_quantity", ColumnDescription = "库存数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal StockQuantity { get; set; } = 0m;

    /// <summary>
    /// 单位成本（对应对方 Unit Cost）
    /// </summary>
    [SugarColumn(ColumnName = "unit_cost", ColumnDescription = "单位成本", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal UnitCost { get; set; } = 0m;

    /// <summary>
    /// 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
    /// </summary>
    [SugarColumn(ColumnName = "extended_cost", ColumnDescription = "存货成本金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ExtendedCost { get; set; } = 0m;

    /// <summary>
    /// 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
    /// </summary>
    [SugarColumn(ColumnName = "sellable_price", ColumnDescription = "可变现售价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal SellablePrice { get; set; } = 0m;

    /// <summary>
    /// 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
    /// </summary>
    [SugarColumn(ColumnName = "normal_qty", ColumnDescription = "正常库存数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal NormalQty { get; set; } = 0m;

    /// <summary>
    /// B类库存数量（对应对方 B-Stock Qty）
    /// </summary>
    [SugarColumn(ColumnName = "b_stock_qty", ColumnDescription = "B类库存数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal BStockQty { get; set; } = 0m;

    /// <summary>
    /// B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
    /// </summary>
    [SugarColumn(ColumnName = "b_reserve_ratio", ColumnDescription = "B类计提比例", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal BReserveRatio { get; set; } = 0m;

    /// <summary>
    /// C类库存数量（对应对方 C-Stock Qty）
    /// </summary>
    [SugarColumn(ColumnName = "c_stock_qty", ColumnDescription = "C类库存数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal CStockQty { get; set; } = 0m;

    /// <summary>
    /// C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
    /// </summary>
    [SugarColumn(ColumnName = "c_reserve_ratio", ColumnDescription = "C类计提比例", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal CReserveRatio { get; set; } = 0m;

    /// <summary>
    /// 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
    /// </summary>
    [SugarColumn(ColumnName = "aging_reserve", ColumnDescription = "库龄跌价准备", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal AgingReserve { get; set; } = 0m;

    /// <summary>
    /// 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
    /// </summary>
    [SugarColumn(ColumnName = "nrv_reserve", ColumnDescription = "可变现净值跌价准备", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal NrvReserve { get; set; } = 0m;

    /// <summary>
    /// 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
    /// </summary>
    [SugarColumn(ColumnName = "final_reserve", ColumnDescription = "最终跌价准备", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal FinalReserve { get; set; } = 0m;

    /// <summary>
    /// 调整跌价准备（对应对方 Adjustments Reserve）
    /// </summary>
    [SugarColumn(ColumnName = "adjustments_reserve", ColumnDescription = "调整跌价准备", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal AdjustmentsReserve { get; set; } = 0m;

    /// <summary>
    /// B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
    /// </summary>
    [SugarColumn(ColumnName = "b_stock_reserve", ColumnDescription = "B类跌价准备", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal BStockReserve { get; set; } = 0m;

    /// <summary>
    /// C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
    /// </summary>
    [SugarColumn(ColumnName = "c_stock_reserve", ColumnDescription = "C类跌价准备", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal CStockReserve { get; set; } = 0m;

    /// <summary>
    /// 跌价准备合计（对应对方 Total Reserve）
    /// </summary>
    [SugarColumn(ColumnName = "total_reserve", ColumnDescription = "跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalReserve { get; set; } = 0m;

    /// <summary>
    /// 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
    /// </summary>
    [SugarColumn(ColumnName = "current_reserve", ColumnDescription = "现有跌价准备", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal CurrentReserve { get; set; } = 0m;

    /// <summary>
    /// 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
    /// </summary>
    [SugarColumn(ColumnName = "add_reserve_required", ColumnDescription = "应补提跌价准备", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal AddReserveRequired { get; set; } = 0m;

    /// <summary>
    /// A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_1_year", ColumnDescription = "A类1年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty1Year { get; set; } = 0m;

    /// <summary>
    /// A类2年库龄数量（对应对方 A-StockQty(2 Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_2_year", ColumnDescription = "A类2年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty2Year { get; set; } = 0m;

    /// <summary>
    /// A类3年库龄数量（对应对方 A-StockQty(3 Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_3_year", ColumnDescription = "A类3年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty3Year { get; set; } = 0m;

    /// <summary>
    /// A类4年库龄数量（对应对方 A-StockQty(4 Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_4_year", ColumnDescription = "A类4年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty4Year { get; set; } = 0m;

    /// <summary>
    /// A类5年库龄数量（对应对方 A-StockQty(5 Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_5_year", ColumnDescription = "A类5年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty5Year { get; set; } = 0m;

    /// <summary>
    /// A类6年库龄数量（对应对方 A-StockQty(6 Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_6_year", ColumnDescription = "A类6年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty6Year { get; set; } = 0m;

    /// <summary>
    /// A类7年库龄数量（对应对方 A-StockQty(7 Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_7_year", ColumnDescription = "A类7年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty7Year { get; set; } = 0m;

    /// <summary>
    /// A类8年库龄数量（对应对方 A-StockQty(8 Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_8_year", ColumnDescription = "A类8年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty8Year { get; set; } = 0m;

    /// <summary>
    /// A类9年库龄数量（对应对方 A-StockQty(9 Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_9_year", ColumnDescription = "A类9年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty9Year { get; set; } = 0m;

    /// <summary>
    /// A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
    /// </summary>
    [SugarColumn(ColumnName = "a_stock_qty_10_year", ColumnDescription = "A类10年库龄数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AStockQty10Year { get; set; } = 0m;

    /// <summary>
    /// 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
    /// </summary>
    [SugarColumn(ColumnName = "reserve_amount", ColumnDescription = "库龄准备金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ReserveAmount { get; set; } = 0m;

    /// <summary>
    /// A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_1_year", ColumnDescription = "A类1年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance1Year { get; set; } = 0m;

    /// <summary>
    /// A类2年库龄余额（对应对方 A-Balance(2Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_2_year", ColumnDescription = "A类2年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance2Year { get; set; } = 0m;

    /// <summary>
    /// A类3年库龄余额（对应对方 A-Balance(3Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_3_year", ColumnDescription = "A类3年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance3Year { get; set; } = 0m;

    /// <summary>
    /// A类4年库龄余额（对应对方 A-Balance(4Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_4_year", ColumnDescription = "A类4年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance4Year { get; set; } = 0m;

    /// <summary>
    /// A类5年库龄余额（对应对方 A-Balance(5Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_5_year", ColumnDescription = "A类5年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance5Year { get; set; } = 0m;

    /// <summary>
    /// A类6年库龄余额（对应对方 A-Balance(6Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_6_year", ColumnDescription = "A类6年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance6Year { get; set; } = 0m;

    /// <summary>
    /// A类7年库龄余额（对应对方 A-Balance(7Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_7_year", ColumnDescription = "A类7年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance7Year { get; set; } = 0m;

    /// <summary>
    /// A类8年库龄余额（对应对方 A-Balance(8Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_8_year", ColumnDescription = "A类8年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance8Year { get; set; } = 0m;

    /// <summary>
    /// A类9年库龄余额（对应对方 A-Balance(9Year)）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_9_year", ColumnDescription = "A类9年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance9Year { get; set; } = 0m;

    /// <summary>
    /// A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
    /// </summary>
    [SugarColumn(ColumnName = "a_balance_10_year", ColumnDescription = "A类10年库龄余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ABalance10Year { get; set; } = 0m;

    /// <summary>
    /// B类余额（对应对方 B-Balance；B 类库存成本金额）
    /// </summary>
    [SugarColumn(ColumnName = "b_balance", ColumnDescription = "B类余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal BBalance { get; set; } = 0m;

    /// <summary>
    /// C类余额（对应对方 C-Balance；C 类库存成本金额）
    /// </summary>
    [SugarColumn(ColumnName = "c_balance", ColumnDescription = "C类余额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal CBalance { get; set; } = 0m;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    [SugarColumn(ColumnName = "is_obsolete", ColumnDescription = "是否作废", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 存货跌价准备主表
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(InventoryProvisionHeaderId))]
    public TaktInventoryProvisionHeader? InventoryProvisionHeader { get; set; }
}
