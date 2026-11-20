// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Accounting.Financial
// 文件名称：TaktGeneralLedgerVoucherHeaderValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：GeneralLedgerVoucherHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktGeneralLedgerVoucherHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Accounting.Financial;

namespace Takt.Application.Validators.Accounting.Financial;

// ========================================
// 创建GeneralLedgerVoucherHeader 验证器
// ========================================

/// <summary>
/// 创建GeneralLedgerVoucherHeader DTO 验证器
/// </summary>
public class TaktGeneralLedgerVoucherHeaderCreateValidator : AbstractValidator<TaktGeneralLedgerVoucherHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建GeneralLedgerVoucherHeader 校验规则
    /// </summary>
    public TaktGeneralLedgerVoucherHeaderCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空")
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空")
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.GeneralLedgerVoucherCode)
            .NotEmpty().WithMessage("凭证编号不能为空")
            .MaximumLength(40).WithMessage("凭证编号长度不能超过40个字符");
        RuleFor(x => x.GeneralLedgerCurrencyCode)
            .NotEmpty().WithMessage("总帐货币不能为空")
            .MaximumLength(3).WithMessage("总帐货币长度不能超过3个字符");
        RuleFor(x => x.GeneralLedgerVoucherType)
            .NotEmpty().WithMessage("凭证类型不能为空")
            .MaximumLength(20).WithMessage("凭证类型长度不能超过20个字符");
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.BaseCurrencyCode)
            .NotEmpty().WithMessage("本位货币不能为空")
            .MaximumLength(3).WithMessage("本位货币长度不能超过3个字符");
        RuleFor(x => x.VoucherCurrencyCode)
            .NotEmpty().WithMessage("凭证货币不能为空")
            .MaximumLength(3).WithMessage("凭证货币长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新GeneralLedgerVoucherHeader 验证器
// ========================================

/// <summary>
/// 更新GeneralLedgerVoucherHeader DTO 验证器
/// </summary>
public class TaktGeneralLedgerVoucherHeaderUpdateValidator : AbstractValidator<TaktGeneralLedgerVoucherHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新GeneralLedgerVoucherHeader 校验规则
    /// </summary>
    public TaktGeneralLedgerVoucherHeaderUpdateValidator()
    {
        RuleFor(x => x.GeneralLedgerVoucherHeaderId)
            .GreaterThan(0).WithMessage("GeneralLedgerVoucherHeaderID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空")
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空")
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.GeneralLedgerVoucherCode)
            .NotEmpty().WithMessage("凭证编号不能为空")
            .MaximumLength(40).WithMessage("凭证编号长度不能超过40个字符");
        RuleFor(x => x.GeneralLedgerCurrencyCode)
            .NotEmpty().WithMessage("总帐货币不能为空")
            .MaximumLength(3).WithMessage("总帐货币长度不能超过3个字符");
        RuleFor(x => x.GeneralLedgerVoucherType)
            .NotEmpty().WithMessage("凭证类型不能为空")
            .MaximumLength(20).WithMessage("凭证类型长度不能超过20个字符");
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.BaseCurrencyCode)
            .NotEmpty().WithMessage("本位货币不能为空")
            .MaximumLength(3).WithMessage("本位货币长度不能超过3个字符");
        RuleFor(x => x.VoucherCurrencyCode)
            .NotEmpty().WithMessage("凭证货币不能为空")
            .MaximumLength(3).WithMessage("凭证货币长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入GeneralLedgerVoucherHeader 验证器
// ========================================

/// <summary>
/// 导入GeneralLedgerVoucherHeader DTO 验证器
/// </summary>
public class TaktGeneralLedgerVoucherHeaderImportValidator : AbstractValidator<TaktGeneralLedgerVoucherHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入GeneralLedgerVoucherHeader 校验规则
    /// </summary>
    public TaktGeneralLedgerVoucherHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.GeneralLedgerVoucherCode)
            .NotEmpty().WithMessage("凭证编号不能为空")
            .MaximumLength(40).WithMessage("凭证编号长度不能超过40个字符");
        RuleFor(x => x.GeneralLedgerCurrencyCode)
            .NotEmpty().WithMessage("总帐货币不能为空")
            .MaximumLength(3).WithMessage("总帐货币长度不能超过3个字符");
        RuleFor(x => x.GeneralLedgerVoucherType)
            .NotEmpty().WithMessage("凭证类型不能为空")
            .MaximumLength(20).WithMessage("凭证类型长度不能超过20个字符");
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.BaseCurrencyCode)
            .NotEmpty().WithMessage("本位货币不能为空")
            .MaximumLength(3).WithMessage("本位货币长度不能超过3个字符");
        RuleFor(x => x.VoucherCurrencyCode)
            .NotEmpty().WithMessage("凭证货币不能为空")
            .MaximumLength(3).WithMessage("凭证货币长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
