// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Accounting.Financial
// 文件名称：TaktGeneralLedgerVoucherHeaderDtos.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：GeneralLedgerVoucherHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktGeneralLedgerVoucherHeader 生成，请按需审阅）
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
// GeneralLedgerVoucherHeader 响应 DTO
// ========================================

/// <summary>
/// 总账凭证主表（含分录明细）
/// 对应前端 TaktGeneralLedgerVoucherHeaderDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktGeneralLedgerVoucherHeaderDto : TaktCompanyDtoBase
{
    /// <summary>
    /// GeneralLedgerVoucherHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long GeneralLedgerVoucherHeaderId { get; set; }

    /// <summary>
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 总账凭证编码规则生成并展示，非手输；单据类型菜单：总账凭证）
    /// </summary>
    public string GeneralLedgerVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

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
    public decimal GeneralLedgerAmount { get; set; }

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string GeneralLedgerCurrencyCode { get; set; } = string.Empty;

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
    public string GeneralLedgerVoucherType { get; set; } = string.Empty;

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
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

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
    /// 税额
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsReversePosting { get; set; } = 0;

    /// <summary>
    /// 总账凭证分录明细列表（主子表关系）
    /// （子表：TaktGeneralLedgerVoucherLine）
    /// </summary>
    public List<TaktGeneralLedgerVoucherLineDto>? GeneralLedgerVoucherLines { get; set; }

}

// ========================================
// GeneralLedgerVoucherHeader 查询 DTO
// ========================================

/// <summary>
/// GeneralLedgerVoucherHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktGeneralLedgerVoucherHeaderQueryDto : TaktPagedQuery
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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 总账凭证编码规则生成并展示，非手输；单据类型菜单：总账凭证）
    /// </summary>
    public string? GeneralLedgerVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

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
    public string? GeneralLedgerVoucherType { get; set; } = string.Empty;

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
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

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
    /// 税额
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsReversePosting { get; set; }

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
// 创建GeneralLedgerVoucherHeader DTO
// ========================================

/// <summary>
/// 创建GeneralLedgerVoucherHeader DTO
/// </summary>
public class TaktGeneralLedgerVoucherHeaderCreateDto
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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 总账凭证编码规则生成并展示，非手输；单据类型菜单：总账凭证）
    /// </summary>
    [Required(ErrorMessage = "凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 总账凭证编码规则生成并展示，非手输；单据类型菜单：总账凭证）不能为空")]
    public string GeneralLedgerVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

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
    public decimal GeneralLedgerAmount { get; set; }

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [Required(ErrorMessage = "总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）不能为空")]
    public string GeneralLedgerCurrencyCode { get; set; } = string.Empty;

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
    public string GeneralLedgerVoucherType { get; set; } = string.Empty;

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
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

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
    /// 税额
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsReversePosting { get; set; } = 0;

    /// <summary>
    /// 总账凭证分录明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktGeneralLedgerVoucherLineCreateDto>? GeneralLedgerVoucherLines { get; set; }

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
// 更新GeneralLedgerVoucherHeader DTO
// ========================================

/// <summary>
/// 更新GeneralLedgerVoucherHeader DTO
/// 继承 TaktGeneralLedgerVoucherHeaderCreateDto，添加 GeneralLedgerVoucherHeaderId 字段
/// </summary>
public class TaktGeneralLedgerVoucherHeaderUpdateDto : TaktGeneralLedgerVoucherHeaderCreateDto
{
    /// <summary>
    /// GeneralLedgerVoucherHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long GeneralLedgerVoucherHeaderId { get; set; }

    /// <summary>
    /// 总账凭证分录明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public new List<TaktGeneralLedgerVoucherLineUpdateDto>? GeneralLedgerVoucherLines { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// GeneralLedgerVoucherHeader 导入模板行 DTO
/// </summary>
public class TaktGeneralLedgerVoucherHeaderTemplateDto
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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 总账凭证编码规则生成并展示，非手输；单据类型菜单：总账凭证）
    /// </summary>
    public string? GeneralLedgerVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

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
    public string? GeneralLedgerVoucherType { get; set; } = string.Empty;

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
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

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
    /// 税额
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsReversePosting { get; set; }

    /// <summary>
    /// 总账凭证分录明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktGeneralLedgerVoucherLineCreateDto>? GeneralLedgerVoucherLines { get; set; }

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
/// GeneralLedgerVoucherHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktGeneralLedgerVoucherHeaderImportDto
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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 总账凭证编码规则生成并展示，非手输；单据类型菜单：总账凭证）
    /// </summary>
    public string? GeneralLedgerVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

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
    public string? GeneralLedgerVoucherType { get; set; } = string.Empty;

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
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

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
    /// 税额
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsReversePosting { get; set; }

    /// <summary>
    /// 总账凭证分录明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktGeneralLedgerVoucherLineCreateDto>? GeneralLedgerVoucherLines { get; set; }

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
/// GeneralLedgerVoucherHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktGeneralLedgerVoucherHeaderExportDto
{
    /// <summary>
    /// GeneralLedgerVoucherHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long GeneralLedgerVoucherHeaderId { get; set; }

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
    /// 凭证编号（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 总账凭证编码规则生成并展示，非手输；单据类型菜单：总账凭证）
    /// </summary>
    public string GeneralLedgerVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 行项目（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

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
    public decimal GeneralLedgerAmount { get; set; }

    /// <summary>
    /// 总帐货币（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string GeneralLedgerCurrencyCode { get; set; } = string.Empty;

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
    public string GeneralLedgerVoucherType { get; set; } = string.Empty;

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
    /// 借贷标识（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方；Length=20）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode；Length=2）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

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
    /// 税额
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 文本
    /// </summary>
    public string? HeaderText { get; set; } = string.Empty;

    /// <summary>
    /// 反记帐（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsReversePosting { get; set; } = 0;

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
