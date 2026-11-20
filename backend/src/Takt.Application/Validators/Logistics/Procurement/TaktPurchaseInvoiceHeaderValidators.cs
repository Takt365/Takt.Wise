// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Procurement
// 文件名称：TaktPurchaseInvoiceHeaderValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseInvoiceHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktPurchaseInvoiceHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Procurement;

namespace Takt.Application.Validators.Logistics.Procurement;

// ========================================
// 创建PurchaseInvoiceHeader 验证器
// ========================================

/// <summary>
/// 创建PurchaseInvoiceHeader DTO 验证器
/// </summary>
public class TaktPurchaseInvoiceHeaderCreateValidator : AbstractValidator<TaktPurchaseInvoiceHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建PurchaseInvoiceHeader 校验规则
    /// </summary>
    public TaktPurchaseInvoiceHeaderCreateValidator()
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
        RuleFor(x => x.PurchaseInvoiceCode)
            .NotEmpty().WithMessage("发票凭证编号不能为空")
            .MaximumLength(10).WithMessage("发票凭证编号长度不能超过10个字符");
        RuleFor(x => x.FiscalYear)
            .NotEmpty().WithMessage("会计年度不能为空")
            .MaximumLength(4).WithMessage("会计年度长度不能超过4个字符");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("出票方不能为空")
            .MaximumLength(10).WithMessage("出票方长度不能超过10个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("货币不能为空")
            .MaximumLength(3).WithMessage("货币长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新PurchaseInvoiceHeader 验证器
// ========================================

/// <summary>
/// 更新PurchaseInvoiceHeader DTO 验证器
/// </summary>
public class TaktPurchaseInvoiceHeaderUpdateValidator : AbstractValidator<TaktPurchaseInvoiceHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新PurchaseInvoiceHeader 校验规则
    /// </summary>
    public TaktPurchaseInvoiceHeaderUpdateValidator()
    {
        RuleFor(x => x.PurchaseInvoiceHeaderId)
            .GreaterThan(0).WithMessage("PurchaseInvoiceHeaderID无效");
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
        RuleFor(x => x.PurchaseInvoiceCode)
            .NotEmpty().WithMessage("发票凭证编号不能为空")
            .MaximumLength(10).WithMessage("发票凭证编号长度不能超过10个字符");
        RuleFor(x => x.FiscalYear)
            .NotEmpty().WithMessage("会计年度不能为空")
            .MaximumLength(4).WithMessage("会计年度长度不能超过4个字符");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("出票方不能为空")
            .MaximumLength(10).WithMessage("出票方长度不能超过10个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("货币不能为空")
            .MaximumLength(3).WithMessage("货币长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入PurchaseInvoiceHeader 验证器
// ========================================

/// <summary>
/// 导入PurchaseInvoiceHeader DTO 验证器
/// </summary>
public class TaktPurchaseInvoiceHeaderImportValidator : AbstractValidator<TaktPurchaseInvoiceHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入PurchaseInvoiceHeader 校验规则
    /// </summary>
    public TaktPurchaseInvoiceHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.PurchaseInvoiceCode)
            .NotEmpty().WithMessage("发票凭证编号不能为空")
            .MaximumLength(10).WithMessage("发票凭证编号长度不能超过10个字符");
        RuleFor(x => x.FiscalYear)
            .NotEmpty().WithMessage("会计年度不能为空")
            .MaximumLength(4).WithMessage("会计年度长度不能超过4个字符");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("出票方不能为空")
            .MaximumLength(10).WithMessage("出票方长度不能超过10个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("货币不能为空")
            .MaximumLength(3).WithMessage("货币长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
