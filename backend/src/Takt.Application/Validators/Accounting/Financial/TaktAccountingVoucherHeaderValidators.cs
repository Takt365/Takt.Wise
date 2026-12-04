// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Accounting.Financial
// 文件名称：TaktAccountingVoucherHeaderValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：AccountingVoucherHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktAccountingVoucherHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Accounting.Financial;

namespace Takt.Application.Validators.Accounting.Financial;

// ========================================
// 创建AccountingVoucherHeader 验证器
// ========================================

/// <summary>
/// 创建AccountingVoucherHeader DTO 验证器
/// </summary>
public class TaktAccountingVoucherHeaderCreateValidator : AbstractValidator<TaktAccountingVoucherHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建AccountingVoucherHeader 校验规则
    /// </summary>
    public TaktAccountingVoucherHeaderCreateValidator()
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
        RuleFor(x => x.AccountingVoucherCode)
            .NotEmpty().WithMessage("凭证编号不能为空")
            .MaximumLength(40).WithMessage("凭证编号长度不能超过40个字符");
        RuleFor(x => x.AccountingVoucherType)
            .NotEmpty().WithMessage("凭证类型不能为空")
            .MaximumLength(20).WithMessage("凭证类型长度不能超过20个字符");
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.VoucherCurrencyCode)
            .NotEmpty().WithMessage("凭证货币不能为空")
            .MaximumLength(3).WithMessage("凭证货币长度不能超过3个字符");
        RuleFor(x => x.ExchangeRateType)
            .NotEmpty().WithMessage("汇率类型不能为空")
            .MaximumLength(1).WithMessage("汇率类型长度不能超过1个字符");
        RuleFor(x => x.BaseCurrencyCode)
            .NotEmpty().WithMessage("本位货币不能为空")
            .MaximumLength(3).WithMessage("本位货币长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新AccountingVoucherHeader 验证器
// ========================================

/// <summary>
/// 更新AccountingVoucherHeader DTO 验证器
/// </summary>
public class TaktAccountingVoucherHeaderUpdateValidator : AbstractValidator<TaktAccountingVoucherHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新AccountingVoucherHeader 校验规则
    /// </summary>
    public TaktAccountingVoucherHeaderUpdateValidator()
    {
        RuleFor(x => x.AccountingVoucherHeaderId)
            .GreaterThan(0).WithMessage("AccountingVoucherHeaderID无效");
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
        RuleFor(x => x.AccountingVoucherCode)
            .NotEmpty().WithMessage("凭证编号不能为空")
            .MaximumLength(40).WithMessage("凭证编号长度不能超过40个字符");
        RuleFor(x => x.AccountingVoucherType)
            .NotEmpty().WithMessage("凭证类型不能为空")
            .MaximumLength(20).WithMessage("凭证类型长度不能超过20个字符");
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.VoucherCurrencyCode)
            .NotEmpty().WithMessage("凭证货币不能为空")
            .MaximumLength(3).WithMessage("凭证货币长度不能超过3个字符");
        RuleFor(x => x.ExchangeRateType)
            .NotEmpty().WithMessage("汇率类型不能为空")
            .MaximumLength(1).WithMessage("汇率类型长度不能超过1个字符");
        RuleFor(x => x.BaseCurrencyCode)
            .NotEmpty().WithMessage("本位货币不能为空")
            .MaximumLength(3).WithMessage("本位货币长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入AccountingVoucherHeader 验证器
// ========================================

/// <summary>
/// 导入AccountingVoucherHeader DTO 验证器
/// </summary>
public class TaktAccountingVoucherHeaderImportValidator : AbstractValidator<TaktAccountingVoucherHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入AccountingVoucherHeader 校验规则
    /// </summary>
    public TaktAccountingVoucherHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.AccountingVoucherCode)
            .NotEmpty().WithMessage("凭证编号不能为空")
            .MaximumLength(40).WithMessage("凭证编号长度不能超过40个字符");
        RuleFor(x => x.AccountingVoucherType)
            .NotEmpty().WithMessage("凭证类型不能为空")
            .MaximumLength(20).WithMessage("凭证类型长度不能超过20个字符");
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.VoucherCurrencyCode)
            .NotEmpty().WithMessage("凭证货币不能为空")
            .MaximumLength(3).WithMessage("凭证货币长度不能超过3个字符");
        RuleFor(x => x.ExchangeRateType)
            .NotEmpty().WithMessage("汇率类型不能为空")
            .MaximumLength(1).WithMessage("汇率类型长度不能超过1个字符");
        RuleFor(x => x.BaseCurrencyCode)
            .NotEmpty().WithMessage("本位货币不能为空")
            .MaximumLength(3).WithMessage("本位货币长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
