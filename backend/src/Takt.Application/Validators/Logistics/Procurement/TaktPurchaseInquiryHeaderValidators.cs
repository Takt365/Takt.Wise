// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Procurement
// 文件名称：TaktPurchaseInquiryHeaderValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseInquiryHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktPurchaseInquiryHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Procurement;

namespace Takt.Application.Validators.Logistics.Procurement;

// ========================================
// 创建PurchaseInquiryHeader 验证器
// ========================================

/// <summary>
/// 创建PurchaseInquiryHeader DTO 验证器
/// </summary>
public class TaktPurchaseInquiryHeaderCreateValidator : AbstractValidator<TaktPurchaseInquiryHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建PurchaseInquiryHeader 校验规则
    /// </summary>
    public TaktPurchaseInquiryHeaderCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.InquiryEmployeeId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.InquiryEmployeeId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.PurchaseInquiryCode)
            .NotEmpty().WithMessage("采购询价编码不能为空")
            .MaximumLength(20).WithMessage("采购询价编码长度不能超过20个字符");
        RuleFor(x => x.InquiryEmployeeId)
            .GreaterThanOrEqualTo(0).WithMessage("询价人员工不能为负数");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("询价供应商编码不能为空")
            .MaximumLength(10).WithMessage("询价供应商编码长度不能超过10个字符");
        RuleFor(x => x.SupplierName1)
            .NotEmpty().WithMessage("询价供应商名称1不能为空")
            .MaximumLength(140).WithMessage("询价供应商名称1长度不能超过140个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("结算币种不能为空")
            .MaximumLength(3).WithMessage("结算币种长度不能超过3个字符");
        RuleFor(x => x.TaxCode)
            .NotEmpty().WithMessage("税码不能为空")
            .MaximumLength(4).WithMessage("税码长度不能超过4个字符");
        RuleFor(x => x.PaymentMode)
            .NotEmpty().WithMessage("付款方式不能为空")
            .MaximumLength(40).WithMessage("付款方式长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新PurchaseInquiryHeader 验证器
// ========================================

/// <summary>
/// 更新PurchaseInquiryHeader DTO 验证器
/// </summary>
public class TaktPurchaseInquiryHeaderUpdateValidator : AbstractValidator<TaktPurchaseInquiryHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新PurchaseInquiryHeader 校验规则
    /// </summary>
    public TaktPurchaseInquiryHeaderUpdateValidator()
    {
        RuleFor(x => x.PurchaseInquiryHeaderId)
            .GreaterThan(0).WithMessage("PurchaseInquiryHeaderID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.InquiryEmployeeId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.InquiryEmployeeId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.PurchaseInquiryCode)
            .NotEmpty().WithMessage("采购询价编码不能为空")
            .MaximumLength(20).WithMessage("采购询价编码长度不能超过20个字符");
        RuleFor(x => x.InquiryEmployeeId)
            .GreaterThanOrEqualTo(0).WithMessage("询价人员工不能为负数");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("询价供应商编码不能为空")
            .MaximumLength(10).WithMessage("询价供应商编码长度不能超过10个字符");
        RuleFor(x => x.SupplierName1)
            .NotEmpty().WithMessage("询价供应商名称1不能为空")
            .MaximumLength(140).WithMessage("询价供应商名称1长度不能超过140个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("结算币种不能为空")
            .MaximumLength(3).WithMessage("结算币种长度不能超过3个字符");
        RuleFor(x => x.TaxCode)
            .NotEmpty().WithMessage("税码不能为空")
            .MaximumLength(4).WithMessage("税码长度不能超过4个字符");
        RuleFor(x => x.PaymentMode)
            .NotEmpty().WithMessage("付款方式不能为空")
            .MaximumLength(40).WithMessage("付款方式长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入PurchaseInquiryHeader 验证器
// ========================================

/// <summary>
/// 导入PurchaseInquiryHeader DTO 验证器
/// </summary>
public class TaktPurchaseInquiryHeaderImportValidator : AbstractValidator<TaktPurchaseInquiryHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入PurchaseInquiryHeader 校验规则
    /// </summary>
    public TaktPurchaseInquiryHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.PurchaseInquiryCode)
            .NotEmpty().WithMessage("采购询价编码不能为空")
            .MaximumLength(20).WithMessage("采购询价编码长度不能超过20个字符");
        RuleFor(x => x.InquiryEmployeeId)
            .GreaterThanOrEqualTo(0).WithMessage("询价人员工不能为负数");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("询价供应商编码不能为空")
            .MaximumLength(10).WithMessage("询价供应商编码长度不能超过10个字符");
        RuleFor(x => x.SupplierName1)
            .NotEmpty().WithMessage("询价供应商名称1不能为空")
            .MaximumLength(140).WithMessage("询价供应商名称1长度不能超过140个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("结算币种不能为空")
            .MaximumLength(3).WithMessage("结算币种长度不能超过3个字符");
        RuleFor(x => x.TaxCode)
            .NotEmpty().WithMessage("税码不能为空")
            .MaximumLength(4).WithMessage("税码长度不能超过4个字符");
        RuleFor(x => x.PaymentMode)
            .NotEmpty().WithMessage("付款方式不能为空")
            .MaximumLength(40).WithMessage("付款方式长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
