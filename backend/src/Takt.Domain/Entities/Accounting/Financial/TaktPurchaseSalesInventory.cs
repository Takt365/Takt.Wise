// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Accounting.Financial
// 文件名称：TaktPurchaseSalesInventory.cs
// 创建时间：2026-07-18
// 创建人：Takt365(Cursor AI)
// 功能描述：进销存表（国际通用存货数量金额账：期初/入出库/销货销退/领退料/调拨/调整/期末 + 净额 + 采购/工单明细 + 差异；IAS 2 / CAS《存货》）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Accounting.Financial;

/// <summary>
/// 进销存表（存货数量金额账；IAS 2 Inventories / CAS《企业会计准则第1号——存货》成本流转）
/// 主勾稽：期末量/额 = 期初 + 本期入库 − 本期出库；
/// 入库可拆采购入库/工单入库；出库可拆销货/领料/调拨出/调整出等；
/// 净量/净额为对应方向轧差；差异列用于采购/生产/销货/其他成本差异分析。
/// 唯一键：租户 + 公司 + 工厂 + 期间 + 物料 + 评估类 + 库存地点
/// </summary>
[SugarTable("takt_accounting_financial_purchase_sales_inventory", "进销存表")]
[SugarIndex("ix_purchase_sales_inventory_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_purchase_sales_inventory_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_accounting_financial_psi_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Asc, nameof(MaterialCode), OrderByType.Asc, nameof(Valuation), OrderByType.Asc, nameof(WarehouseCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_accounting_financial_psi_period", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Desc, false)]
[SugarIndex("ix_takt_accounting_financial_psi_material", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(MaterialCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_accounting_financial_psi_warehouse", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(WarehouseCode), OrderByType.Asc, false)]
public class TaktPurchaseSalesInventory : TaktCompanyEntityBase
{
    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    [SugarColumn(ColumnName = "period_code", ColumnDescription = "会计期间", ColumnDataType = "varchar", Length = 7, IsNullable = false)]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    [SugarColumn(ColumnName = "unit_code", ColumnDescription = "计量单位", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? UnitCode { get; set; }

    /// <summary>
    /// 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
    /// </summary>
    [SugarColumn(ColumnName = "warehouse_code", ColumnDescription = "库存地点", ColumnDataType = "nvarchar", Length = 4, IsNullable = false)]
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "warehouse_description", ColumnDescription = "库存地点描述", ColumnDataType = "nvarchar", Length = 80, IsNullable = true)]
    public string? WarehouseDescription { get; set; }

    /// <summary>
    /// 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "bin_location", ColumnDescription = "库位", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? BinLocation { get; set; }

    /// <summary>
    /// 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center", ColumnDescription = "利润中心", ColumnDataType = "nvarchar", Length = 10, IsNullable = true)]
    public string? ProfitCenter { get; set; }

    /// <summary>
    /// 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    [SugarColumn(ColumnName = "valuation", ColumnDescription = "评估类", ColumnDataType = "nvarchar", Length = 4, IsNullable = false)]
    public string Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 评估类描述（冗余：按 Valuation 取字典标签联动）
    /// </summary>
    [SugarColumn(ColumnName = "valuation_description", ColumnDescription = "评估类描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? ValuationDescription { get; set; }

    /// <summary>
    /// 期初库存量
    /// </summary>
    [SugarColumn(ColumnName = "opening_qty", ColumnDescription = "期初库存量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal OpeningQty { get; set; } = 0m;

    /// <summary>
    /// 期初库存额（IAS 2 / CAS 成本口径）
    /// </summary>
    [SugarColumn(ColumnName = "opening_amount", ColumnDescription = "期初库存额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal OpeningAmount { get; set; } = 0m;

    /// <summary>
    /// 本期入库量（各类入库合计）
    /// </summary>
    [SugarColumn(ColumnName = "inbound_qty", ColumnDescription = "本期入库量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal InboundQty { get; set; } = 0m;

    /// <summary>
    /// 本期入库额
    /// </summary>
    [SugarColumn(ColumnName = "inbound_amount", ColumnDescription = "本期入库额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal InboundAmount { get; set; } = 0m;

    /// <summary>
    /// 本期出库量（各类出库合计）
    /// </summary>
    [SugarColumn(ColumnName = "outbound_qty", ColumnDescription = "本期出库量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal OutboundQty { get; set; } = 0m;

    /// <summary>
    /// 本期出库额（结转成本合计）
    /// </summary>
    [SugarColumn(ColumnName = "outbound_amount", ColumnDescription = "本期出库额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal OutboundAmount { get; set; } = 0m;

    /// <summary>
    /// 本期销货量
    /// </summary>
    [SugarColumn(ColumnName = "sales_qty", ColumnDescription = "本期销货量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal SalesQty { get; set; } = 0m;

    /// <summary>
    /// 本期销货额（销货出库结转成本）
    /// </summary>
    [SugarColumn(ColumnName = "sales_amount", ColumnDescription = "本期销货额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal SalesAmount { get; set; } = 0m;

    /// <summary>
    /// 本期销退量
    /// </summary>
    [SugarColumn(ColumnName = "sales_return_qty", ColumnDescription = "本期销退量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal SalesReturnQty { get; set; } = 0m;

    /// <summary>
    /// 本期销退额
    /// </summary>
    [SugarColumn(ColumnName = "sales_return_amount", ColumnDescription = "本期销退额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal SalesReturnAmount { get; set; } = 0m;

    /// <summary>
    /// 本期领料量
    /// </summary>
    [SugarColumn(ColumnName = "issue_qty", ColumnDescription = "本期领料量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal IssueQty { get; set; } = 0m;

    /// <summary>
    /// 本期领料额
    /// </summary>
    [SugarColumn(ColumnName = "issue_amount", ColumnDescription = "本期领料额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal IssueAmount { get; set; } = 0m;

    /// <summary>
    /// 本期退料量
    /// </summary>
    [SugarColumn(ColumnName = "issue_return_qty", ColumnDescription = "本期退料量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal IssueReturnQty { get; set; } = 0m;

    /// <summary>
    /// 本期退料额
    /// </summary>
    [SugarColumn(ColumnName = "issue_return_amount", ColumnDescription = "本期退料额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal IssueReturnAmount { get; set; } = 0m;

    /// <summary>
    /// 本期调拨（入）量
    /// </summary>
    [SugarColumn(ColumnName = "transfer_in_qty", ColumnDescription = "本期调拨入量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal TransferInQty { get; set; } = 0m;

    /// <summary>
    /// 本期调拨（入）额
    /// </summary>
    [SugarColumn(ColumnName = "transfer_in_amount", ColumnDescription = "本期调拨入额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TransferInAmount { get; set; } = 0m;

    /// <summary>
    /// 本期调拨（出）量
    /// </summary>
    [SugarColumn(ColumnName = "transfer_out_qty", ColumnDescription = "本期调拨出量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal TransferOutQty { get; set; } = 0m;

    /// <summary>
    /// 本期调拨（出）额
    /// </summary>
    [SugarColumn(ColumnName = "transfer_out_amount", ColumnDescription = "本期调拨出额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TransferOutAmount { get; set; } = 0m;

    /// <summary>
    /// 本期调整（入）量
    /// </summary>
    [SugarColumn(ColumnName = "adjust_in_qty", ColumnDescription = "本期调整入量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AdjustInQty { get; set; } = 0m;

    /// <summary>
    /// 本期调整（入）额
    /// </summary>
    [SugarColumn(ColumnName = "adjust_in_amount", ColumnDescription = "本期调整入额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal AdjustInAmount { get; set; } = 0m;

    /// <summary>
    /// 本期调整（出）量
    /// </summary>
    [SugarColumn(ColumnName = "adjust_out_qty", ColumnDescription = "本期调整出量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal AdjustOutQty { get; set; } = 0m;

    /// <summary>
    /// 本期调整（出）额
    /// </summary>
    [SugarColumn(ColumnName = "adjust_out_amount", ColumnDescription = "本期调整出额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal AdjustOutAmount { get; set; } = 0m;

    /// <summary>
    /// 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
    /// </summary>
    [SugarColumn(ColumnName = "closing_qty", ColumnDescription = "期末库存量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal ClosingQty { get; set; } = 0m;

    /// <summary>
    /// 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
    /// </summary>
    [SugarColumn(ColumnName = "closing_amount", ColumnDescription = "期末库存额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ClosingAmount { get; set; } = 0m;

    /// <summary>
    /// 本期入库净量（入库相关轧差）
    /// </summary>
    [SugarColumn(ColumnName = "net_inbound_qty", ColumnDescription = "本期入库净量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal NetInboundQty { get; set; } = 0m;

    /// <summary>
    /// 本期入库净额
    /// </summary>
    [SugarColumn(ColumnName = "net_inbound_amount", ColumnDescription = "本期入库净额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal NetInboundAmount { get; set; } = 0m;

    /// <summary>
    /// 本期销货净量（= 本期销货量 − 本期销退量）
    /// </summary>
    [SugarColumn(ColumnName = "net_sales_qty", ColumnDescription = "本期销货净量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal NetSalesQty { get; set; } = 0m;

    /// <summary>
    /// 本期销货净额（= 本期销货额 − 本期销退额）
    /// </summary>
    [SugarColumn(ColumnName = "net_sales_amount", ColumnDescription = "本期销货净额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal NetSalesAmount { get; set; } = 0m;

    /// <summary>
    /// 本期领料净量（= 本期领料量 − 本期退料量）
    /// </summary>
    [SugarColumn(ColumnName = "net_issue_qty", ColumnDescription = "本期领料净量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal NetIssueQty { get; set; } = 0m;

    /// <summary>
    /// 本期领料净额（= 本期领料额 − 本期退料额）
    /// </summary>
    [SugarColumn(ColumnName = "net_issue_amount", ColumnDescription = "本期领料净额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal NetIssueAmount { get; set; } = 0m;

    /// <summary>
    /// 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
    /// </summary>
    [SugarColumn(ColumnName = "net_transfer_qty", ColumnDescription = "本期调拨净量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal NetTransferQty { get; set; } = 0m;

    /// <summary>
    /// 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
    /// </summary>
    [SugarColumn(ColumnName = "net_transfer_amount", ColumnDescription = "本期调拨净额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal NetTransferAmount { get; set; } = 0m;

    /// <summary>
    /// 本期调整净量（= 本期调整入量 − 本期调整出量）
    /// </summary>
    [SugarColumn(ColumnName = "net_adjust_qty", ColumnDescription = "本期调整净量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal NetAdjustQty { get; set; } = 0m;

    /// <summary>
    /// 本期调整净额（= 本期调整入额 − 本期调整出额）
    /// </summary>
    [SugarColumn(ColumnName = "net_adjust_amount", ColumnDescription = "本期调整净额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal NetAdjustAmount { get; set; } = 0m;

    /// <summary>
    /// 本期库存净量（= 期末库存量 − 期初库存量）
    /// </summary>
    [SugarColumn(ColumnName = "net_inventory_qty", ColumnDescription = "本期库存净量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal NetInventoryQty { get; set; } = 0m;

    /// <summary>
    /// 本期库存净额（= 期末库存额 − 期初库存额）
    /// </summary>
    [SugarColumn(ColumnName = "net_inventory_amount", ColumnDescription = "本期库存净额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal NetInventoryAmount { get; set; } = 0m;

    /// <summary>
    /// 本期采购净量
    /// </summary>
    [SugarColumn(ColumnName = "net_purchase_qty", ColumnDescription = "本期采购净量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal NetPurchaseQty { get; set; } = 0m;

    /// <summary>
    /// 本期采购净额
    /// </summary>
    [SugarColumn(ColumnName = "net_purchase_amount", ColumnDescription = "本期采购净额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal NetPurchaseAmount { get; set; } = 0m;

    /// <summary>
    /// 本期采购入库量
    /// </summary>
    [SugarColumn(ColumnName = "purchase_inbound_qty", ColumnDescription = "本期采购入库量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PurchaseInboundQty { get; set; } = 0m;

    /// <summary>
    /// 本期采购入库额
    /// </summary>
    [SugarColumn(ColumnName = "purchase_inbound_amount", ColumnDescription = "本期采购入库额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal PurchaseInboundAmount { get; set; } = 0m;

    /// <summary>
    /// 本期工单入库量
    /// </summary>
    [SugarColumn(ColumnName = "production_inbound_qty", ColumnDescription = "本期工单入库量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal ProductionInboundQty { get; set; } = 0m;

    /// <summary>
    /// 本期工单入库额
    /// </summary>
    [SugarColumn(ColumnName = "production_inbound_amount", ColumnDescription = "本期工单入库额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ProductionInboundAmount { get; set; } = 0m;

    /// <summary>
    /// 本期库存领料量
    /// </summary>
    [SugarColumn(ColumnName = "stock_issue_qty", ColumnDescription = "本期库存领料量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal StockIssueQty { get; set; } = 0m;

    /// <summary>
    /// 本期库存领料额
    /// </summary>
    [SugarColumn(ColumnName = "stock_issue_amount", ColumnDescription = "本期库存领料额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal StockIssueAmount { get; set; } = 0m;

    /// <summary>
    /// 本期工单领料量
    /// </summary>
    [SugarColumn(ColumnName = "production_issue_qty", ColumnDescription = "本期工单领料量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal ProductionIssueQty { get; set; } = 0m;

    /// <summary>
    /// 本期工单领料额
    /// </summary>
    [SugarColumn(ColumnName = "production_issue_amount", ColumnDescription = "本期工单领料额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ProductionIssueAmount { get; set; } = 0m;

    /// <summary>
    /// 采购差异（采购价格/数量成本差异）
    /// </summary>
    [SugarColumn(ColumnName = "purchase_variance", ColumnDescription = "采购差异", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal PurchaseVariance { get; set; } = 0m;

    /// <summary>
    /// 生产差异（工单入库/领用成本差异）
    /// </summary>
    [SugarColumn(ColumnName = "production_variance", ColumnDescription = "生产差异", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ProductionVariance { get; set; } = 0m;

    /// <summary>
    /// 销货差异（销货出库成本差异）
    /// </summary>
    [SugarColumn(ColumnName = "sales_variance", ColumnDescription = "销货差异", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal SalesVariance { get; set; } = 0m;

    /// <summary>
    /// 其他差异
    /// </summary>
    [SugarColumn(ColumnName = "other_variance", ColumnDescription = "其他差异", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal OtherVariance { get; set; } = 0m;

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    [SugarColumn(ColumnName = "currency_code", ColumnDescription = "币种", ColumnDataType = "varchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string CurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 排序号（回填；越小越靠前）
    /// </summary>
    [SugarColumn(ColumnName = "sort_order", ColumnDescription = "排序号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=停用）
    /// </summary>
    [SugarColumn(ColumnName = "psi_status", ColumnDescription = "状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int PsiStatus { get; set; } = 1;
}
