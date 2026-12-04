// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Procurement
// 文件名称：TaktPurchaseOrderLineValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseOrderLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktPurchaseOrderLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Procurement;

namespace Takt.Application.Validators.Logistics.Procurement;

// ========================================
// 创建PurchaseOrderLine 验证器
// ========================================

/// <summary>
/// 创建PurchaseOrderLine DTO 验证器
/// </summary>
public class TaktPurchaseOrderLineCreateValidator : AbstractValidator<TaktPurchaseOrderLineCreateDto>
{
    /// <summary>
    /// 初始化 创建PurchaseOrderLine 校验规则
    /// </summary>
    public TaktPurchaseOrderLineCreateValidator()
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
        RuleFor(x => x.PurchaseOrderHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("采购订单 ID不能为负数");
        RuleFor(x => x.PurchaseOrderCode)
            .NotEmpty().WithMessage("采购订单编码不能为空")
            .MaximumLength(20).WithMessage("采购订单编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.PurchaseUnit)
            .NotEmpty().WithMessage("采购单位不能为空")
            .MaximumLength(20).WithMessage("采购单位长度不能超过20个字符");
        RuleFor(x => x.TaxCode)
            .NotEmpty().WithMessage("税码不能为空")
            .MaximumLength(4).WithMessage("税码长度不能超过4个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新PurchaseOrderLine 验证器
// ========================================

/// <summary>
/// 更新PurchaseOrderLine DTO 验证器
/// </summary>
public class TaktPurchaseOrderLineUpdateValidator : AbstractValidator<TaktPurchaseOrderLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新PurchaseOrderLine 校验规则
    /// </summary>
    public TaktPurchaseOrderLineUpdateValidator()
    {
        RuleFor(x => x.PurchaseOrderLineId)
            .GreaterThan(0).WithMessage("PurchaseOrderLineID无效");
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
        RuleFor(x => x.PurchaseOrderHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("采购订单 ID不能为负数");
        RuleFor(x => x.PurchaseOrderCode)
            .NotEmpty().WithMessage("采购订单编码不能为空")
            .MaximumLength(20).WithMessage("采购订单编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.PurchaseUnit)
            .NotEmpty().WithMessage("采购单位不能为空")
            .MaximumLength(20).WithMessage("采购单位长度不能超过20个字符");
        RuleFor(x => x.TaxCode)
            .NotEmpty().WithMessage("税码不能为空")
            .MaximumLength(4).WithMessage("税码长度不能超过4个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入PurchaseOrderLine 验证器
// ========================================

/// <summary>
/// 导入PurchaseOrderLine DTO 验证器
/// </summary>
public class TaktPurchaseOrderLineImportValidator : AbstractValidator<TaktPurchaseOrderLineImportDto>
{
    /// <summary>
    /// 初始化 导入PurchaseOrderLine 校验规则
    /// </summary>
    public TaktPurchaseOrderLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.PurchaseOrderHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("采购订单 ID不能为负数");
        RuleFor(x => x.PurchaseOrderCode)
            .NotEmpty().WithMessage("采购订单编码不能为空")
            .MaximumLength(20).WithMessage("采购订单编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.PurchaseUnit)
            .NotEmpty().WithMessage("采购单位不能为空")
            .MaximumLength(20).WithMessage("采购单位长度不能超过20个字符");
        RuleFor(x => x.TaxCode)
            .NotEmpty().WithMessage("税码不能为空")
            .MaximumLength(4).WithMessage("税码长度不能超过4个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
