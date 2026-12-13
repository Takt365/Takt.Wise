// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Accounting.Financial
// 文件名称：TaktAccountingVoucherHeaderDtos.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：AccountingVoucherHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktAccountingVoucherHeader 生成，请按需审阅）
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
// AccountingVoucherHeader 响应 DTO
// ========================================

/// <summary>
/// 会计凭证主表（含分录明细）
/// 对应前端 TaktAccountingVoucherHeaderDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktAccountingVoucherHeaderDto : TaktCompanyDtoBase
{
    /// <summary>
    /// AccountingVoucherHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
    /// </summary>
    public string AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string AccountingVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
    /// </summary>
    public string? ControllingAreaCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime PostingDate { get; set; }

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 汇率（对本位币；本币凭证为 1）
    /// </summary>
    public decimal ExchangeRate { get; set; }

    /// <summary>
    /// 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
    /// </summary>
    public string ExchangeRateType { get; set; } = string.Empty;

    /// <summary>
    /// 参照（Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证抬头文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算税额（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsCalculateTax { get; set; } = 0;

    /// <summary>
    /// 税细目更改（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsTaxDetailChanged { get; set; } = 0;

    /// <summary>
    /// 冲销标记（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsReversal { get; set; } = 0;

    /// <summary>
    /// 冲销原因（Length=2）
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 冲销标识（Length=40）
    /// </summary>
    public string? ReversalIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 冲销关于（Length=40）
    /// </summary>
    public string? ReversalAbout { get; set; } = string.Empty;

    /// <summary>
    /// 参考交易（Length=40）
    /// </summary>
    public string? ReferenceTransaction { get; set; } = string.Empty;

    /// <summary>
    /// 字段参考关键（Length=40）
    /// </summary>
    public string? FieldReferenceKey { get; set; } = string.Empty;

    /// <summary>
    /// TCode（Length=40）
    /// </summary>
    public string? TransactionCode { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（Length=40）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 会计凭证分录明细列表（主子表关系）
    /// （子表：TaktAccountingVoucherLine）
    /// </summary>
    public List<TaktAccountingVoucherLineDto>? AccountingVoucherLines { get; set; }

}

// ========================================
// AccountingVoucherHeader 查询 DTO
// ========================================

/// <summary>
/// AccountingVoucherHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktAccountingVoucherHeaderQueryDto : TaktPagedQuery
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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
    /// </summary>
    public string? AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string? AccountingVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
    /// </summary>
    public string? ControllingAreaCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）（范围查询-开始）
    /// </summary>
    public DateTime? DocumentDateStart { get; set; }

    /// <summary>
    /// 凭证日期（业务制单日）（范围查询-结束）
    /// </summary>
    public DateTime? DocumentDateEnd { get; set; }

    /// <summary>
    /// 过帐日期（范围查询-开始）
    /// </summary>
    public DateTime? PostingDateStart { get; set; }

    /// <summary>
    /// 过帐日期（范围查询-结束）
    /// </summary>
    public DateTime? PostingDateEnd { get; set; }

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal? VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 汇率（对本位币；本币凭证为 1）
    /// </summary>
    public decimal? ExchangeRate { get; set; }

    /// <summary>
    /// 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
    /// </summary>
    public string? ExchangeRateType { get; set; } = string.Empty;

    /// <summary>
    /// 参照（Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证抬头文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算税额（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsCalculateTax { get; set; }

    /// <summary>
    /// 税细目更改（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsTaxDetailChanged { get; set; }

    /// <summary>
    /// 冲销标记（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsReversal { get; set; }

    /// <summary>
    /// 冲销原因（Length=2）
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 冲销标识（Length=40）
    /// </summary>
    public string? ReversalIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 冲销关于（Length=40）
    /// </summary>
    public string? ReversalAbout { get; set; } = string.Empty;

    /// <summary>
    /// 参考交易（Length=40）
    /// </summary>
    public string? ReferenceTransaction { get; set; } = string.Empty;

    /// <summary>
    /// 字段参考关键（Length=40）
    /// </summary>
    public string? FieldReferenceKey { get; set; } = string.Empty;

    /// <summary>
    /// TCode（Length=40）
    /// </summary>
    public string? TransactionCode { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（Length=40）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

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
// 创建AccountingVoucherHeader DTO
// ========================================

/// <summary>
/// 创建AccountingVoucherHeader DTO
/// </summary>
public class TaktAccountingVoucherHeaderCreateDto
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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
    /// </summary>
    [Required(ErrorMessage = "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）不能为空")]
    public string AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    [Required(ErrorMessage = "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）不能为空")]
    public string AccountingVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
    /// </summary>
    public string? ControllingAreaCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    [Required(ErrorMessage = "会计期间（YYYY-MM；Length=7）不能为空")]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime PostingDate { get; set; }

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
    /// 汇率（对本位币；本币凭证为 1）
    /// </summary>
    public decimal ExchangeRate { get; set; }

    /// <summary>
    /// 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
    /// </summary>
    [Required(ErrorMessage = "汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）不能为空")]
    public string ExchangeRateType { get; set; } = string.Empty;

    /// <summary>
    /// 参照（Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证抬头文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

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
    /// 计算税额（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsCalculateTax { get; set; } = 0;

    /// <summary>
    /// 税细目更改（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsTaxDetailChanged { get; set; } = 0;

    /// <summary>
    /// 冲销标记（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsReversal { get; set; } = 0;

    /// <summary>
    /// 冲销原因（Length=2）
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 冲销标识（Length=40）
    /// </summary>
    public string? ReversalIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 冲销关于（Length=40）
    /// </summary>
    public string? ReversalAbout { get; set; } = string.Empty;

    /// <summary>
    /// 参考交易（Length=40）
    /// </summary>
    public string? ReferenceTransaction { get; set; } = string.Empty;

    /// <summary>
    /// 字段参考关键（Length=40）
    /// </summary>
    public string? FieldReferenceKey { get; set; } = string.Empty;

    /// <summary>
    /// TCode（Length=40）
    /// </summary>
    public string? TransactionCode { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（Length=40）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 会计凭证分录明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktAccountingVoucherLineCreateDto>? AccountingVoucherLines { get; set; }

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
// 更新AccountingVoucherHeader DTO
// ========================================

/// <summary>
/// 更新AccountingVoucherHeader DTO
/// 继承 TaktAccountingVoucherHeaderCreateDto，添加 AccountingVoucherHeaderId 字段
/// </summary>
public class TaktAccountingVoucherHeaderUpdateDto : TaktAccountingVoucherHeaderCreateDto
{
    /// <summary>
    /// AccountingVoucherHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherHeaderId { get; set; }

    /// <summary>
    /// 会计凭证分录明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public new List<TaktAccountingVoucherLineUpdateDto>? AccountingVoucherLines { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// AccountingVoucherHeader 导入模板行 DTO
/// </summary>
public class TaktAccountingVoucherHeaderTemplateDto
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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
    /// </summary>
    public string? AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string? AccountingVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
    /// </summary>
    public string? ControllingAreaCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime? DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime? PostingDate { get; set; }

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal? VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 汇率（对本位币；本币凭证为 1）
    /// </summary>
    public decimal? ExchangeRate { get; set; }

    /// <summary>
    /// 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
    /// </summary>
    public string? ExchangeRateType { get; set; } = string.Empty;

    /// <summary>
    /// 参照（Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证抬头文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算税额（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsCalculateTax { get; set; }

    /// <summary>
    /// 税细目更改（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsTaxDetailChanged { get; set; }

    /// <summary>
    /// 冲销标记（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsReversal { get; set; }

    /// <summary>
    /// 冲销原因（Length=2）
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 冲销标识（Length=40）
    /// </summary>
    public string? ReversalIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 冲销关于（Length=40）
    /// </summary>
    public string? ReversalAbout { get; set; } = string.Empty;

    /// <summary>
    /// 参考交易（Length=40）
    /// </summary>
    public string? ReferenceTransaction { get; set; } = string.Empty;

    /// <summary>
    /// 字段参考关键（Length=40）
    /// </summary>
    public string? FieldReferenceKey { get; set; } = string.Empty;

    /// <summary>
    /// TCode（Length=40）
    /// </summary>
    public string? TransactionCode { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（Length=40）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 会计凭证分录明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktAccountingVoucherLineCreateDto>? AccountingVoucherLines { get; set; }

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
/// AccountingVoucherHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktAccountingVoucherHeaderImportDto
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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
    /// </summary>
    public string? AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string? AccountingVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
    /// </summary>
    public string? ControllingAreaCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime? DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime? PostingDate { get; set; }

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal? VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 汇率（对本位币；本币凭证为 1）
    /// </summary>
    public decimal? ExchangeRate { get; set; }

    /// <summary>
    /// 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
    /// </summary>
    public string? ExchangeRateType { get; set; } = string.Empty;

    /// <summary>
    /// 参照（Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证抬头文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算税额（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsCalculateTax { get; set; }

    /// <summary>
    /// 税细目更改（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsTaxDetailChanged { get; set; }

    /// <summary>
    /// 冲销标记（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsReversal { get; set; }

    /// <summary>
    /// 冲销原因（Length=2）
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 冲销标识（Length=40）
    /// </summary>
    public string? ReversalIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 冲销关于（Length=40）
    /// </summary>
    public string? ReversalAbout { get; set; } = string.Empty;

    /// <summary>
    /// 参考交易（Length=40）
    /// </summary>
    public string? ReferenceTransaction { get; set; } = string.Empty;

    /// <summary>
    /// 字段参考关键（Length=40）
    /// </summary>
    public string? FieldReferenceKey { get; set; } = string.Empty;

    /// <summary>
    /// TCode（Length=40）
    /// </summary>
    public string? TransactionCode { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（Length=40）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

    /// <summary>
    /// 会计凭证分录明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktAccountingVoucherLineCreateDto>? AccountingVoucherLines { get; set; }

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
/// AccountingVoucherHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktAccountingVoucherHeaderExportDto
{
    /// <summary>
    /// AccountingVoucherHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long AccountingVoucherHeaderId { get; set; }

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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 会计凭证编码规则生成并展示，非手输；单据类型菜单：会计凭证）
    /// </summary>
    public string AccountingVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ；Length=20）
    /// </summary>
    public string AccountingVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 控制范围（选项 TaktCompanies/options；DictValue=CompanyCode；Length=4）
    /// </summary>
    public string? ControllingAreaCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime PostingDate { get; set; }

    /// <summary>
    /// 凭证金额
    /// </summary>
    public decimal VoucherAmount { get; set; }

    /// <summary>
    /// 凭证货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string VoucherCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 汇率（对本位币；本币凭证为 1）
    /// </summary>
    public decimal ExchangeRate { get; set; }

    /// <summary>
    /// 汇率类型（字典 accounting_financial_exchange_rate_type；M=平均汇率，B=银行买入价，G=历史汇率，P=计划汇率，Z=自定义汇率，E=期末汇率，K=现金余额汇率，X=平均买入价）
    /// </summary>
    public string ExchangeRateType { get; set; } = string.Empty;

    /// <summary>
    /// 参照（Length=40）
    /// </summary>
    public string? ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证抬头文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 本币金额（公司本位币）
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string BaseCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 计算税额（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsCalculateTax { get; set; } = 0;

    /// <summary>
    /// 税细目更改（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsTaxDetailChanged { get; set; } = 0;

    /// <summary>
    /// 冲销标记（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsReversal { get; set; } = 0;

    /// <summary>
    /// 冲销原因（Length=2）
    /// </summary>
    public string? ReversalReason { get; set; } = string.Empty;

    /// <summary>
    /// 冲销标识（Length=40）
    /// </summary>
    public string? ReversalIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 冲销关于（Length=40）
    /// </summary>
    public string? ReversalAbout { get; set; } = string.Empty;

    /// <summary>
    /// 参考交易（Length=40）
    /// </summary>
    public string? ReferenceTransaction { get; set; } = string.Empty;

    /// <summary>
    /// 字段参考关键（Length=40）
    /// </summary>
    public string? FieldReferenceKey { get; set; } = string.Empty;

    /// <summary>
    /// TCode（Length=40）
    /// </summary>
    public string? TransactionCode { get; set; } = string.Empty;

    /// <summary>
    /// 过账人（Length=40）
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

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
