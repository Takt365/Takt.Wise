// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Accounting.Financial
// 文件名称：TaktReceivableVoucherLineDtos.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：ReceivableVoucherLine 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktReceivableVoucherLine 生成，请按需审阅）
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
// ReceivableVoucherLine 响应 DTO
// ========================================

/// <summary>
/// 应收凭证分录明细（借贷标识与金额）
/// 对应前端 TaktReceivableVoucherLineDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktReceivableVoucherLineDto : TaktCompanyDtoBase
{
    /// <summary>
    /// ReceivableVoucherLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ReceivableVoucherLineId { get; set; }

    /// <summary>
    /// 应收凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ReceivableVoucherHeaderId { get; set; }

    /// <summary>
    /// 应收凭证主表 名称（填充字段）
    /// </summary>
    public string? ReceivableVoucherHeaderName { get; set; }

    /// <summary>
    /// 凭证编号（与应收凭证主表凭证编号一致；Length=40）
    /// </summary>
    public string ReceivableVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 分配（Length=40）
    /// </summary>
    public string? Assignment { get; set; } = string.Empty;

    /// <summary>
    /// 参照（外部单号/冲销源等；Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string ReceivableVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 税额
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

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
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考行项目（发票参考号对应的行项目）
    /// </summary>
    public int? InvoiceReferenceLineNumber { get; set; }

    /// <summary>
    /// 开票凭证（Length=40）
    /// </summary>
    public string? BillingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsReversePosting { get; set; } = 0;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 应收凭证主表
    /// （主表：TaktReceivableVoucherHeader）
    /// </summary>
    public TaktReceivableVoucherHeaderDto? ReceivableVoucherHeader { get; set; }

}

// ========================================
// ReceivableVoucherLine 查询 DTO
// ========================================

/// <summary>
/// ReceivableVoucherLine 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktReceivableVoucherLineQueryDto : TaktPagedQuery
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
    /// 应收凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ReceivableVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与应收凭证主表凭证编号一致；Length=40）
    /// </summary>
    public string? ReceivableVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 清帐日期（未清帐为空）（范围查询-开始）
    /// </summary>
    public DateTime? ClearingDateStart { get; set; }

    /// <summary>
    /// 清帐日期（未清帐为空）（范围查询-结束）
    /// </summary>
    public DateTime? ClearingDateEnd { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 分配（Length=40）
    /// </summary>
    public string? Assignment { get; set; } = string.Empty;

    /// <summary>
    /// 参照（外部单号/冲销源等；Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string? ReceivableVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal? VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 税额
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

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
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考行项目（发票参考号对应的行项目）
    /// </summary>
    public int? InvoiceReferenceLineNumber { get; set; }

    /// <summary>
    /// 开票凭证（Length=40）
    /// </summary>
    public string? BillingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsReversePosting { get; set; }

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
// 创建ReceivableVoucherLine DTO
// ========================================

/// <summary>
/// 创建ReceivableVoucherLine DTO
/// </summary>
public class TaktReceivableVoucherLineCreateDto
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
    /// 应收凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ReceivableVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与应收凭证主表凭证编号一致；Length=40）
    /// </summary>
    [Required(ErrorMessage = "凭证编号（与应收凭证主表凭证编号一致；Length=40）不能为空")]
    public string ReceivableVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 分配（Length=40）
    /// </summary>
    public string? Assignment { get; set; } = string.Empty;

    /// <summary>
    /// 参照（外部单号/冲销源等；Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    [Required(ErrorMessage = "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）不能为空")]
    public string ReceivableVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    [Required(ErrorMessage = "借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）不能为空")]
    public string DebitCreditIndicator { get; set; } = string.Empty;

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
    /// 凭证金额
    /// </summary>
    public decimal VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [Required(ErrorMessage = "凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）不能为空")]
    public string VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 税额
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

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
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考行项目（发票参考号对应的行项目）
    /// </summary>
    public int? InvoiceReferenceLineNumber { get; set; }

    /// <summary>
    /// 开票凭证（Length=40）
    /// </summary>
    public string? BillingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsReversePosting { get; set; } = 0;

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
// 更新ReceivableVoucherLine DTO
// ========================================

/// <summary>
/// 更新ReceivableVoucherLine DTO
/// 继承 TaktReceivableVoucherLineCreateDto，添加 ReceivableVoucherLineId 字段
/// </summary>
public class TaktReceivableVoucherLineUpdateDto : TaktReceivableVoucherLineCreateDto
{
    /// <summary>
    /// ReceivableVoucherLineID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ReceivableVoucherLineId { get; set; }

}

// ========================================
// ReceivableVoucherLine 作废 DTO
// ========================================

/// <summary>
/// ReceivableVoucherLine 作废/撤销作废 DTO
/// </summary>
public class TaktReceivableVoucherLineObsoleteDto
{
    /// <summary>
    /// ReceivableVoucherLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ReceivableVoucherLineId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// ReceivableVoucherLine 导入模板行 DTO
/// </summary>
public class TaktReceivableVoucherLineTemplateDto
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
    /// 应收凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ReceivableVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与应收凭证主表凭证编号一致；Length=40）
    /// </summary>
    public string? ReceivableVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 分配（Length=40）
    /// </summary>
    public string? Assignment { get; set; } = string.Empty;

    /// <summary>
    /// 参照（外部单号/冲销源等；Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string? ReceivableVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal? VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 税额
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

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
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考行项目（发票参考号对应的行项目）
    /// </summary>
    public int? InvoiceReferenceLineNumber { get; set; }

    /// <summary>
    /// 开票凭证（Length=40）
    /// </summary>
    public string? BillingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsReversePosting { get; set; }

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
/// ReceivableVoucherLine 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktReceivableVoucherLineImportDto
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
    /// 应收凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ReceivableVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与应收凭证主表凭证编号一致；Length=40）
    /// </summary>
    public string? ReceivableVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 分配（Length=40）
    /// </summary>
    public string? Assignment { get; set; } = string.Empty;

    /// <summary>
    /// 参照（外部单号/冲销源等；Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string? ReceivableVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal? VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 税额
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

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
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考行项目（发票参考号对应的行项目）
    /// </summary>
    public int? InvoiceReferenceLineNumber { get; set; }

    /// <summary>
    /// 开票凭证（Length=40）
    /// </summary>
    public string? BillingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsReversePosting { get; set; }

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
/// ReceivableVoucherLine 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktReceivableVoucherLineExportDto
{
    /// <summary>
    /// ReceivableVoucherLineID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ReceivableVoucherLineId { get; set; }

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
    /// 应收凭证主表 ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ReceivableVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（与应收凭证主表凭证编号一致；Length=40）
    /// </summary>
    public string ReceivableVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 客户（选项 TaktCustomers/options；DictValue=CustomerCode；Length=10）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 清帐日期（未清帐为空）
    /// </summary>
    public DateTime? ClearingDate { get; set; }

    /// <summary>
    /// 清帐凭证（完成清帐的凭证编码；Length=40）
    /// </summary>
    public string? ClearingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 分配（Length=40）
    /// </summary>
    public string? Assignment { get; set; } = string.Empty;

    /// <summary>
    /// 参照（外部单号/冲销源等；Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string ReceivableVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 税额
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? LineText { get; set; } = string.Empty;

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
    /// 付款条件（字典 accounting_payment_terms；DictValue=PREPAYSHIP/COD/NET30 等；Length=40）
    /// </summary>
    public string? PaymentTerms { get; set; } = string.Empty;

    /// <summary>
    /// 付款方式（字典 accounting_payment_method；DictValue=H/U/I/J/K/L/O；H=现金 U=银行转账 I=自动转账 J=自动支票 K=支票 L=电汇香港 O=电汇海外；Length=40）
    /// </summary>
    public string? PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考号（Length=40）
    /// </summary>
    public string? InvoiceReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 发票参考行项目（发票参考号对应的行项目）
    /// </summary>
    public int? InvoiceReferenceLineNumber { get; set; }

    /// <summary>
    /// 开票凭证（Length=40）
    /// </summary>
    public string? BillingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本中心（选项 TaktCostCenters/options；DictValue=CostCenterCode；Length=6）
    /// </summary>
    public string? CostCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；Length=4）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsReversePosting { get; set; } = 0;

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
