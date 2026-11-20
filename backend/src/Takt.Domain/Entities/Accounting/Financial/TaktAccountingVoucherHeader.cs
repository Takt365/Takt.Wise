// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Accounting.Financial
// 文件名称：TaktAccountingVoucherHeader.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Cursor AI)
// 功能描述：会计凭证主表实体（财务；含分录明细 AccountingVoucherLines）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Accounting.Financial;

/// <summary>
/// 会计凭证主表（含分录明细）
/// </summary>
[SugarTable("takt_accounting_financial_accounting_voucher_header", "会计凭证表")]
[SugarIndex("ix_accounting_voucher_header_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_accounting_voucher_header_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_accounting_voucher_header_code_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(AccountingVoucherCode), OrderByType.Asc, true)]
[SugarIndex("ix_accounting_voucher_header_period", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Desc, false)]
[SugarIndex("ix_accounting_voucher_header_posting_date", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PostingDate), OrderByType.Desc, false)]
public class TaktAccountingVoucherHeader : TaktCompanyEntityBase
{
    /// <summary>
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
    /// </summary>
    [SugarColumn(ColumnName = "accounting_voucher_code", ColumnDescription = "凭证编号", ColumnDataType = "varchar", Length = 40, IsNullable = false)]
    public string AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    [SugarColumn(ColumnName = "accounting_voucher_type", ColumnDescription = "凭证类型", ColumnDataType = "varchar", Length = 20, IsNullable = false)]
    public string AccountingVoucherType { get; set; } = string.Empty;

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
    /// 汇率（对本位币；本币凭证为 1）
    /// </summary>
    [SugarColumn(ColumnName = "exchange_rate", ColumnDescription = "汇率", ColumnDataType = "decimal", Length = 18, DecimalDigits = 6, IsNullable = false, DefaultValue = "1")]
    public decimal ExchangeRate { get; set; } = 1m;

    /// <summary>
    /// 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
    /// </summary>
    [SugarColumn(ColumnName = "exchange_rate_type", ColumnDescription = "汇率类型", ColumnDataType = "varchar", Length = 1, IsNullable = false, DefaultValue = "M")]
    public string ExchangeRateType { get; set; } = "M";

    /// <summary>
    /// 参照（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "reference_code", ColumnDescription = "参照", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// 凭证抬头文本
    /// </summary>
    [SugarColumn(ColumnName = "header_text", ColumnDescription = "凭证抬头文本", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? HeaderText { get; set; }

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
    /// 计算税额（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_calculate_tax", ColumnDescription = "计算税额", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsCalculateTax { get; set; } = 0;

    /// <summary>
    /// 税细目更改（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_tax_detail_changed", ColumnDescription = "税细目更改", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsTaxDetailChanged { get; set; } = 0;

    /// <summary>
    /// 冲销标记（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_reversal", ColumnDescription = "冲销标记", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsReversal { get; set; } = 0;

    /// <summary>
    /// 冲销原因（Length=2）
    /// </summary>
    [SugarColumn(ColumnName = "reversal_reason", ColumnDescription = "冲销原因", ColumnDataType = "nvarchar", Length = 2, IsNullable = true)]
    public string? ReversalReason { get; set; }

    /// <summary>
    /// 冲销标识（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "reversal_indicator", ColumnDescription = "冲销标识", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? ReversalIndicator { get; set; }

    /// <summary>
    /// 冲销关于（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "reversal_about", ColumnDescription = "冲销关于", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? ReversalAbout { get; set; }

    /// <summary>
    /// 参考交易（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "reference_transaction", ColumnDescription = "参考交易", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? ReferenceTransaction { get; set; }

    /// <summary>
    /// 字段参考关键（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "field_reference_key", ColumnDescription = "字段参考关键", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? FieldReferenceKey { get; set; }

    /// <summary>
    /// TCode（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "transaction_code", ColumnDescription = "TCode", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? TransactionCode { get; set; }

    /// <summary>
    /// 过账人（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "posted_by", ColumnDescription = "过账人", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? PostedBy { get; set; }

    // ========================================
    // 导航属性区域
    // ========================================

    /// <summary>
    /// 会计凭证分录明细列表（主子表关系）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktAccountingVoucherLine.AccountingVoucherHeaderId))]
    public List<TaktAccountingVoucherLine>? AccountingVoucherLines { get; set; }
}
