// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Accounting.Financial
// 文件名称：TaktReceivableVoucherHeader.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Cursor AI)
// 功能描述：应收凭证主表实体（财务；含分录明细 ReceivableVoucherLines）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Accounting.Financial;

/// <summary>
/// 应收凭证主表（含分录明细）
/// </summary>
[SugarTable("takt_accounting_financial_receivable_voucher_header", "应收凭证表")]
[SugarIndex("ix_receivable_voucher_header_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_receivable_voucher_header_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_receivable_voucher_header_code_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ReceivableVoucherCode), OrderByType.Asc, true)]
[SugarIndex("ix_receivable_voucher_header_period", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Desc, false)]
[SugarIndex("ix_receivable_voucher_header_posting_date", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PostingDate), OrderByType.Desc, false)]
public class TaktReceivableVoucherHeader : TaktCompanyEntityBase
{
    /// <summary>
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 应收凭证编码规则生成并展示，非手输；单据类型菜单：应收凭证）
    /// </summary>
    [SugarColumn(ColumnName = "receivable_voucher_code", ColumnDescription = "凭证编号", ColumnDataType = "varchar", Length = 40, IsNullable = false)]
    public string ReceivableVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行项目", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    [SugarColumn(ColumnName = "customer_code", ColumnDescription = "客户", ColumnDataType = "varchar", Length = 10, IsNullable = true)]
    public string? CustomerCode { get; set; }

    /// <summary>
    /// 参照（外部单号/冲销源等；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "reference_code", ColumnDescription = "参照", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    [SugarColumn(ColumnName = "receivable_voucher_type", ColumnDescription = "凭证类型", ColumnDataType = "varchar", Length = 20, IsNullable = false)]
    public string ReceivableVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
    /// </summary>
    [SugarColumn(ColumnName = "controlling_area_code", ColumnDescription = "控制范围", ColumnDataType = "varchar", Length = 4, IsNullable = true)]
    public string? ControllingAreaCode { get; set; }

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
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
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    [SugarColumn(ColumnName = "debit_credit_indicator", ColumnDescription = "借贷标识", ColumnDataType = "varchar", Length = 20, IsNullable = true)]
    public string? DebitCreditIndicator { get; set; }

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
    /// 凭证金额
    /// </summary>
    [SugarColumn(ColumnName = "voucher_amount", ColumnDescription = "凭证金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal VoucherAmount { get; set; } = 0m;

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [SugarColumn(ColumnName = "voucher_currency_code", ColumnDescription = "凭证货币", ColumnDataType = "varchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string VoucherCurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    [SugarColumn(ColumnName = "tax_code", ColumnDescription = "税码", ColumnDataType = "varchar", Length = 2, IsNullable = true)]
    public string? TaxCode { get; set; }

    /// <summary>
    /// 税额
    /// </summary>
    [SugarColumn(ColumnName = "tax_amount", ColumnDescription = "税额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TaxAmount { get; set; } = 0m;

    /// <summary>
    /// 估价差额
    /// </summary>
    [SugarColumn(ColumnName = "valuation_difference", ColumnDescription = "估价差额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal ValuationDifference { get; set; } = 0m;

    /// <summary>
    /// 文本
    /// </summary>
    [SugarColumn(ColumnName = "header_text", ColumnDescription = "文本", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? HeaderText { get; set; }

    /// <summary>
    /// 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "account_title_code", ColumnDescription = "总账科目", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? AccountTitleCode { get; set; }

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
    /// 发票参考号（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "invoice_reference_code", ColumnDescription = "发票参考号", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? InvoiceReferenceCode { get; set; }

    /// <summary>
    /// 发票参考行项目（发票参考号对应的行项目）
    /// </summary>
    [SugarColumn(ColumnName = "invoice_reference_line_number", ColumnDescription = "行项目", ColumnDataType = "int", IsNullable = true)]
    public int? InvoiceReferenceLineNumber { get; set; }

    /// <summary>
    /// 开票凭证（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "billing_voucher_code", ColumnDescription = "开票凭证", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? BillingVoucherCode { get; set; }

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_reverse_posting", ColumnDescription = "反记帐", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsReversePosting { get; set; } = 0;

    /// <summary>
    /// 分配（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "assignment", ColumnDescription = "分配", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? Assignment { get; set; }

    // ========================================
    // 导航属性区域
    // ========================================

    /// <summary>
    /// 应收凭证分录明细列表（主子表关系）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktReceivableVoucherLine.ReceivableVoucherHeaderId))]
    public List<TaktReceivableVoucherLine>? ReceivableVoucherLines { get; set; }
}
