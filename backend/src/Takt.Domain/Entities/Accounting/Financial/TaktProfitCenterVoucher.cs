// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Accounting.Financial
// 文件名称：TaktProfitCenterVoucher.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：利润中心凭证（财务会计；按工厂、会计期间、凭证编号、序号保存客户、物料、利润中心、科目与交易金额）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Accounting.Financial;

/// <summary>
/// 利润中心凭证
/// 一行对应一个工厂、一张凭证的一个序号。名称类字段为冗余快照。
/// </summary>
[SugarTable("takt_accounting_financial_profit_center_voucher", "利润中心凭证表")]
[SugarIndex("ix_profit_center_voucher_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_profit_center_voucher_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_profit_center_voucher_code_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(ProfitCenterVoucherCode), OrderByType.Asc, nameof(LineNumber), OrderByType.Asc, true)]
[SugarIndex("ix_profit_center_voucher_period", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Desc, false)]
[SugarIndex("ix_profit_center_voucher_posting_date", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PostingDate), OrderByType.Desc, false)]
public class TaktProfitCenterVoucher : TaktCompanyEntityBase
{
    /// <summary>
    /// 会计期间（YYYY-MM）
    /// </summary>
    [SugarColumn(ColumnName = "period_code", ColumnDescription = "会计期间", ColumnDataType = "varchar", Length = 7, IsNullable = false)]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    [SugarColumn(ColumnName = "document_date", ColumnDescription = "凭证日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    [SugarColumn(ColumnName = "posting_date", ColumnDescription = "过帐日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime PostingDate { get; set; }

    /// <summary>
    /// 凭证编号（租户+公司+工厂内与序号共同唯一）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_voucher_code", ColumnDescription = "凭证编号", ColumnDataType = "varchar", Length = 40, IsNullable = false)]
    public string ProfitCenterVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 序号（凭证行号）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "序号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; }

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    [SugarColumn(ColumnName = "customer_code", ColumnDescription = "客户编码", ColumnDataType = "nvarchar", Length = 10, IsNullable = true)]
    public string? CustomerCode { get; set; }

    /// <summary>
    /// 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
    /// </summary>
    [SugarColumn(ColumnName = "customer_name1", ColumnDescription = "客户名称", ColumnDataType = "nvarchar", Length = 140, IsNullable = true)]
    public string? CustomerName1 { get; set; }

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
    /// </summary>
    [SugarColumn(ColumnName = "supplier_code", ColumnDescription = "供应商", ColumnDataType = "nvarchar", Length = 10, IsNullable = true)]
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    [SugarColumn(ColumnName = "supplier_name1", ColumnDescription = "供应商名称", ColumnDataType = "nvarchar", Length = 140, IsNullable = true)]
    public string? SupplierName1 { get; set; }

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_code", ColumnDescription = "利润中心", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_name", ColumnDescription = "利润中心描述", ColumnDataType = "nvarchar", Length = 100, IsNullable = false, DefaultValue = "")]
    public string ProfitCenterName { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    [SugarColumn(ColumnName = "model_code", ColumnDescription = "机种编码", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false, DefaultValue = "")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量（基本单位数量）
    /// </summary>
    [SugarColumn(ColumnName = "transaction_quantity", ColumnDescription = "交易数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal TransactionQuantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    [SugarColumn(ColumnName = "base_unit", ColumnDescription = "基本单位", ColumnDataType = "nvarchar", Length = 5, IsNullable = false, DefaultValue = "PC")]
    public string BaseUnit { get; set; } = "PC";

    /// <summary>
    /// 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    [SugarColumn(ColumnName = "transaction_currency_code", ColumnDescription = "交易币种", ColumnDataType = "nvarchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string TransactionCurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 交易金额
    /// </summary>
    [SugarColumn(ColumnName = "transaction_amount", ColumnDescription = "交易金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TransactionAmount { get; set; }

    /// <summary>
    /// 参考凭证
    /// </summary>
    [SugarColumn(ColumnName = "reference_voucher_code", ColumnDescription = "参考凭证", ColumnDataType = "varchar", Length = 40, IsNullable = false, DefaultValue = "")]
    public string ReferenceVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 参考序号
    /// </summary>
    [SugarColumn(ColumnName = "reference_line_number", ColumnDescription = "参考序号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ReferenceLineNumber { get; set; }

    /// <summary>
    /// 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
    /// </summary>
    [SugarColumn(ColumnName = "debit_credit_indicator", ColumnDescription = "借贷方", ColumnDataType = "varchar", Length = 20, IsNullable = false)]
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
    /// </summary>
    [SugarColumn(ColumnName = "account_title_code", ColumnDescription = "科目编码", ColumnDataType = "varchar", Length = 50, IsNullable = false)]
    public string AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "account_title_name", ColumnDescription = "科目描述", ColumnDataType = "nvarchar", Length = 200, IsNullable = false, DefaultValue = "")]
    public string AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_voucher_type", ColumnDescription = "凭证类型", ColumnDataType = "varchar", Length = 20, IsNullable = false)]
    public string ProfitCenterVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_voucher_name", ColumnDescription = "凭证名称", ColumnDataType = "nvarchar", Length = 40, IsNullable = false, DefaultValue = "")]
    public string ProfitCenterVoucherName { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
    /// </summary>
    [SugarColumn(ColumnName = "prod_order_type", ColumnDescription = "生产工单类别", ColumnDataType = "nvarchar", Length = 4, IsNullable = true)]
    public string? ProdOrderType { get; set; }

    /// <summary>
    /// 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
    /// </summary>
    [SugarColumn(ColumnName = "prod_order_code", ColumnDescription = "生产工单", ColumnDataType = "nvarchar", Length = 12, IsNullable = true)]
    public string? ProdOrderCode { get; set; }

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    [SugarColumn(ColumnName = "material_type", ColumnDescription = "物料类型", ColumnDataType = "nvarchar", Length = 4, IsNullable = false, DefaultValue = "ROH")]
    public string MaterialType { get; set; } = "ROH";

    /// <summary>
    /// 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
    /// </summary>
    [SugarColumn(ColumnName = "movement_type", ColumnDescription = "移动类型", ColumnDataType = "nvarchar", Length = 3, IsNullable = true)]
    public string? MovementType { get; set; }

    /// <summary>
    /// 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
    /// </summary>
    [SugarColumn(ColumnName = "purchase_order_code", ColumnDescription = "采购订单", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? PurchaseOrderCode { get; set; }

    /// <summary>
    /// 采购订单序号（对应采购订单行 LineNumber）
    /// </summary>
    [SugarColumn(ColumnName = "purchase_order_line_number", ColumnDescription = "采购订单序号", ColumnDataType = "int", IsNullable = true)]
    public int? PurchaseOrderLineNumber { get; set; }

    /// <summary>
    /// 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
    /// </summary>
    [SugarColumn(ColumnName = "sales_order_code", ColumnDescription = "销售订单", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? SalesOrderCode { get; set; }

    /// <summary>
    /// 销售订单序号（对应销售订单行 LineNumber）
    /// </summary>
    [SugarColumn(ColumnName = "sales_order_line_number", ColumnDescription = "销售订单序号", ColumnDataType = "int", IsNullable = true)]
    public int? SalesOrderLineNumber { get; set; }

    /// <summary>
    /// 过帐人
    /// </summary>
    [SugarColumn(ColumnName = "posted_by", ColumnDescription = "过帐人", ColumnDataType = "nvarchar", Length = 40, IsNullable = false, DefaultValue = "")]
    public string PostedBy { get; set; } = string.Empty;
}
