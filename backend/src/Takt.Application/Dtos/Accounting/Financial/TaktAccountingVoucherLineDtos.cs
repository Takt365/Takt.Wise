// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Accounting.Financial
// 文件名称：TaktAccountingVoucherLineDtos.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：AccountingVoucherLine 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktAccountingVoucherLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Accounting.Financial;

// ========================================
// AccountingVoucherLine 响应 DTO
// ========================================

/// <summary>
/// 会计凭证分录明细（借贷标识与金额）
/// 对应前端 TaktAccountingVoucherLineDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktAccountingVoucherLineDto : TaktCompanyDtoBase
{
    /// <summary>
    /// AccountingVoucherLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherLineId { get; set; }

    /// <summary>
    /// 会计凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherHeaderId { get; set; }

    /// <summary>
    /// 会计凭证主表 名称（填充字段）
    /// </summary>
    public string? AccountingVoucherHeaderName { get; set; }

    /// <summary>
    /// 凭证编号（与会计凭证主表凭证编码一致；Length=40）
    /// </summary>
    public string AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清算分录日期（清帐凭证上的分录日期；未清帐为空）
    /// </summary>
    public DateTime? ClearingEntryDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的会计凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
    /// </summary>
    public string AccountType { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
    /// </summary>
    public string AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string? AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 总帐金额（计入总账的金额）
    /// </summary>
    public decimal GeneralLedgerAmount { get; set; }

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string GeneralLedgerCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额（按凭证抬头币种计）
    /// </summary>
    public decimal VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否BS（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsBs { get; set; } = 0;

    /// <summary>
    /// 是否PL（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsPl { get; set; } = 0;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 净额
    /// </summary>
    public decimal NetAmount { get; set; }

    /// <summary>
    /// 税金
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
    /// </summary>
    public string? CostElementCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 会计凭证主表
    /// （主表：TaktAccountingVoucherHeader）
    /// </summary>
    public TaktAccountingVoucherHeaderDto? AccountingVoucherHeader { get; set; }

}

// ========================================
// AccountingVoucherLine 查询 DTO
// ========================================

/// <summary>
/// AccountingVoucherLine 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktAccountingVoucherLineQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 租户编码
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? AccountingVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与会计凭证主表凭证编码一致；Length=40）
    /// </summary>
    public string? AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 清帐日期（未清帐为空）（范围查询-开始）
    /// </summary>
    public DateTime? ClearingDateStart { get; set; }

    /// <summary>
    /// 清帐日期（未清帐为空）（范围查询-结束）
    /// </summary>
    public DateTime? ClearingDateEnd { get; set; }

    /// <summary>
    /// 清算分录日期（清帐凭证上的分录日期；未清帐为空）（范围查询-开始）
    /// </summary>
    public DateTime? ClearingEntryDateStart { get; set; }

    /// <summary>
    /// 清算分录日期（清帐凭证上的分录日期；未清帐为空）（范围查询-结束）
    /// </summary>
    public DateTime? ClearingEntryDateEnd { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的会计凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
    /// </summary>
    public string? AccountType { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
    /// </summary>
    public string? AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string? AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 总帐金额（计入总账的金额）
    /// </summary>
    public decimal? GeneralLedgerAmount { get; set; }

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? GeneralLedgerCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额（按凭证抬头币种计）
    /// </summary>
    public decimal? VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否BS（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsBs { get; set; }

    /// <summary>
    /// 是否PL（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsPl { get; set; }

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 净额
    /// </summary>
    public decimal? NetAmount { get; set; }

    /// <summary>
    /// 税金
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
    /// </summary>
    public string? CostElementCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 创建时间（范围查询-开始）
    /// </summary>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间（范围查询-结束）
    /// </summary>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注（模糊查询）
    /// </summary>
    public string? Remark { get; set; }
}

// ========================================
// 创建AccountingVoucherLine DTO
// ========================================

/// <summary>
/// 创建AccountingVoucherLine DTO
/// </summary>
public class TaktAccountingVoucherLineCreateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与会计凭证主表凭证编码一致；Length=40）
    /// </summary>
    [Required(ErrorMessage = "凭证编号（与会计凭证主表凭证编码一致；Length=40）不能为空")]
    public string AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清算分录日期（清帐凭证上的分录日期；未清帐为空）
    /// </summary>
    public DateTime? ClearingEntryDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的会计凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    [Required(ErrorMessage = "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）不能为空")]
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
    /// </summary>
    [Required(ErrorMessage = "账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）不能为空")]
    public string AccountType { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
    /// </summary>
    [Required(ErrorMessage = "总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）不能为空")]
    public string AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string? AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 总帐金额（计入总账的金额）
    /// </summary>
    public decimal GeneralLedgerAmount { get; set; }

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [Required(ErrorMessage = "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）不能为空")]
    public string GeneralLedgerCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额（按凭证抬头币种计）
    /// </summary>
    public decimal VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [Required(ErrorMessage = "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）不能为空")]
    public string VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [Required(ErrorMessage = "本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）不能为空")]
    public string BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否BS（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsBs { get; set; } = 0;

    /// <summary>
    /// 是否PL（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsPl { get; set; } = 0;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 净额
    /// </summary>
    public decimal NetAmount { get; set; }

    /// <summary>
    /// 税金
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
    /// </summary>
    public string? CostElementCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

}

// ========================================
// 更新AccountingVoucherLine DTO
// ========================================

/// <summary>
/// 更新AccountingVoucherLine DTO
/// 继承 TaktAccountingVoucherLineCreateDto，添加 AccountingVoucherLineId 字段
/// </summary>
public class TaktAccountingVoucherLineUpdateDto : TaktAccountingVoucherLineCreateDto
{
    /// <summary>
    /// AccountingVoucherLineID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherLineId { get; set; }

}

// ========================================
// AccountingVoucherLine 作废 DTO
// ========================================

/// <summary>
/// AccountingVoucherLine 作废/撤销作废 DTO
/// </summary>
public class TaktAccountingVoucherLineObsoleteDto
{
    /// <summary>
    /// AccountingVoucherLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherLineId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// AccountingVoucherLine 导入模板行 DTO
/// </summary>
public class TaktAccountingVoucherLineTemplateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? AccountingVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与会计凭证主表凭证编码一致；Length=40）
    /// </summary>
    public string? AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清算分录日期（清帐凭证上的分录日期；未清帐为空）
    /// </summary>
    public DateTime? ClearingEntryDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的会计凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
    /// </summary>
    public string? AccountType { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
    /// </summary>
    public string? AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string? AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 总帐金额（计入总账的金额）
    /// </summary>
    public decimal? GeneralLedgerAmount { get; set; }

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? GeneralLedgerCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额（按凭证抬头币种计）
    /// </summary>
    public decimal? VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否BS（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsBs { get; set; }

    /// <summary>
    /// 是否PL（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsPl { get; set; }

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 净额
    /// </summary>
    public decimal? NetAmount { get; set; }

    /// <summary>
    /// 税金
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
    /// </summary>
    public string? CostElementCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

/// <summary>
/// AccountingVoucherLine 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktAccountingVoucherLineImportDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? AccountingVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与会计凭证主表凭证编码一致；Length=40）
    /// </summary>
    public string? AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清算分录日期（清帐凭证上的分录日期；未清帐为空）
    /// </summary>
    public DateTime? ClearingEntryDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的会计凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
    /// </summary>
    public string? AccountType { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
    /// </summary>
    public string? AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string? AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 总帐金额（计入总账的金额）
    /// </summary>
    public decimal? GeneralLedgerAmount { get; set; }

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? GeneralLedgerCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额（按凭证抬头币种计）
    /// </summary>
    public decimal? VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否BS（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsBs { get; set; }

    /// <summary>
    /// 是否PL（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsPl { get; set; }

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 净额
    /// </summary>
    public decimal? NetAmount { get; set; }

    /// <summary>
    /// 税金
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
    /// </summary>
    public string? CostElementCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

// ========================================
// 导出 DTO
// ========================================

/// <summary>
/// AccountingVoucherLine 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktAccountingVoucherLineExportDto
{
    /// <summary>
    /// AccountingVoucherLineID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherLineId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与会计凭证主表凭证编码一致；Length=40）
    /// </summary>
    public string AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清算分录日期（清帐凭证上的分录日期；未清帐为空）
    /// </summary>
    public DateTime? ClearingEntryDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的会计凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 账户类型（字典 accounting_financial_account_type；DictValue=A/D/K/M/S；A=资产 D=客户 K=供应商 M=物料 S=总分类帐科目；Length=1）
    /// </summary>
    public string AccountType { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；Length=40）
    /// </summary>
    public string AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 总账科目名称（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string? AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 总帐金额（计入总账的金额）
    /// </summary>
    public decimal GeneralLedgerAmount { get; set; }

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string GeneralLedgerCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额（按凭证抬头币种计）
    /// </summary>
    public decimal VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否BS（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsBs { get; set; } = 0;

    /// <summary>
    /// 是否PL（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsPl { get; set; } = 0;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 税务代码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 净额
    /// </summary>
    public decimal NetAmount { get; set; }

    /// <summary>
    /// 税金
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本要素（选项 TaktCostElements/options；DictValue=CostElementCode；Length=4）
    /// </summary>
    public string? CostElementCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
