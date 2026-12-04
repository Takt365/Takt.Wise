// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Accounting.Financial
// 文件名称：TaktAccountingVoucherLine.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Cursor AI)
// 功能描述：会计凭证分录明细实体（主子表从表，外键 AccountingVoucherHeaderId）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Accounting.Financial;

/// <summary>
/// 会计凭证分录明细（借贷标识与金额）
/// </summary>
[SugarTable("takt_accounting_financial_accounting_voucher_line", "会计凭证明细表")]
[SugarIndex("ix_accounting_voucher_line_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_accounting_voucher_line_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_accounting_voucher_line_line_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(AccountingVoucherHeaderId), OrderByType.Asc, nameof(LineNumber), OrderByType.Asc, true)]
[SugarIndex("ix_accounting_voucher_line_voucher_code", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(AccountingVoucherCode), OrderByType.Asc, false)]
[SugarIndex("ix_accounting_voucher_line_account", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(AccountTitleCode), OrderByType.Asc, false)]
public class TaktAccountingVoucherLine : TaktCompanyEntityBase
{
    /// <summary>
    /// 会计凭证主表 ID（主子表关系）
    /// </summary>
    [SugarColumn(ColumnName = "accounting_voucher_header_id", ColumnDescription = "会计凭证主表ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与会计凭证主表凭证编码一致；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "accounting_voucher_code", ColumnDescription = "凭证编号", ColumnDataType = "varchar", Length = 40, IsNullable = false)]
    public string AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行项目", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    [SugarColumn(ColumnName = "clearing_date", ColumnDescription = "清帐日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清算分录日期（清帐凭证上的分录日期；未清帐为空）
    /// </summary>
    [SugarColumn(ColumnName = "clearing_entry_date", ColumnDescription = "清算分录日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? ClearingEntryDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的会计凭证编码；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "clearing_voucher_code", ColumnDescription = "清帐凭证", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? ClearingVoucherCode { get; set; }

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    [SugarColumn(ColumnName = "debit_credit_indicator", ColumnDescription = "借贷标识", ColumnDataType = "varchar", Length = 20, IsNullable = false)]
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
    /// </summary>
    [SugarColumn(ColumnName = "account_type", ColumnDescription = "账户类型", ColumnDataType = "varchar", Length = 1, IsNullable = false)]
    public string AccountType { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "account_title_code", ColumnDescription = "总账科目", ColumnDataType = "varchar", Length = 40, IsNullable = false)]
    public string AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "account_title_name", ColumnDescription = "总账科目名称", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? AccountTitleName { get; set; }

    /// <summary>
    /// 总帐金额（计入总账的金额）
    /// </summary>
    [SugarColumn(ColumnName = "general_ledger_amount", ColumnDescription = "总帐金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal GeneralLedgerAmount { get; set; } = 0m;

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [SugarColumn(ColumnName = "general_ledger_currency_code", ColumnDescription = "总帐货币", ColumnDataType = "varchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string GeneralLedgerCurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 凭证金额（按凭证抬头币种计）
    /// </summary>
    [SugarColumn(ColumnName = "voucher_amount", ColumnDescription = "凭证金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal VoucherAmount { get; set; } = 0m;

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [SugarColumn(ColumnName = "voucher_currency_code", ColumnDescription = "凭证货币", ColumnDataType = "varchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string VoucherCurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    [SugarColumn(ColumnName = "amount", ColumnDescription = "本币金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal Amount { get; set; } = 0m;

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [SugarColumn(ColumnName = "base_currency_code", ColumnDescription = "本位货币", ColumnDataType = "varchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string BaseCurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 是否BS（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_bs", ColumnDescription = "是否BS", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsBs { get; set; } = 0;

    /// <summary>
    /// 是否PL（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_pl", ColumnDescription = "是否PL", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsPl { get; set; } = 0;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? MaterialCode { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    [SugarColumn(ColumnName = "quantity", ColumnDescription = "数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 3, IsNullable = false, DefaultValue = "0")]
    public decimal Quantity { get; set; } = 0m;

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    [SugarColumn(ColumnName = "base_unit", ColumnDescription = "基本单位", ColumnDataType = "nvarchar", Length = 3, IsNullable = true)]
    public string? BaseUnit { get; set; }

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    [SugarColumn(ColumnName = "customer_code", ColumnDescription = "客户", ColumnDataType = "varchar", Length = 10, IsNullable = true)]
    public string? CustomerCode { get; set; }

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    [SugarColumn(ColumnName = "supplier_code", ColumnDescription = "供应商", ColumnDataType = "varchar", Length = 10, IsNullable = true)]
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "payment_terms", ColumnDescription = "付款条件", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? PaymentTerms { get; set; }

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "payment_method", ColumnDescription = "付款方式", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? PaymentMethod { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    [SugarColumn(ColumnName = "line_text", ColumnDescription = "文本", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? LineText { get; set; }

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "invoice_reference_code", ColumnDescription = "发票参考号", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? InvoiceReferenceCode { get; set; }

    /// <summary>
    /// 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    [SugarColumn(ColumnName = "tax_code", ColumnDescription = "税务代码", ColumnDataType = "varchar", Length = 2, IsNullable = true)]
    public string? TaxCode { get; set; }

    /// <summary>
    /// 净额
    /// </summary>
    [SugarColumn(ColumnName = "net_amount", ColumnDescription = "净额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal NetAmount { get; set; } = 0m;

    /// <summary>
    /// 税金
    /// </summary>
    [SugarColumn(ColumnName = "tax_amount", ColumnDescription = "税金", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TaxAmount { get; set; } = 0m;

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    [SugarColumn(ColumnName = "cost_center_code", ColumnDescription = "成本中心", ColumnDataType = "varchar", Length = 10, IsNullable = true)]
    public string? CostCenterCode { get; set; }

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_code", ColumnDescription = "利润中心", ColumnDataType = "varchar", Length = 10, IsNullable = true)]
    public string? ProfitCenterCode { get; set; }

    /// <summary>
    /// 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
    /// </summary>
    [SugarColumn(ColumnName = "cost_element_code", ColumnDescription = "成本要素", ColumnDataType = "varchar", Length = 20, IsNullable = true)]
    public string? CostElementCode { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    [SugarColumn(ColumnName = "is_obsolete", ColumnDescription = "是否作废", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 会计凭证主表
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(AccountingVoucherHeaderId))]
    public TaktAccountingVoucherHeader? AccountingVoucherHeader { get; set; }
}
