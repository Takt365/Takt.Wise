// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Accounting.Financial
// 文件名称：TaktPurchaseSalesInventoryValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseSalesInventory 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktPurchaseSalesInventory 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Accounting.Financial;

namespace Takt.Application.Validators.Accounting.Financial;

// ========================================
// 创建PurchaseSalesInventory 验证器
// ========================================

/// <summary>
/// 创建PurchaseSalesInventory DTO 验证器
/// </summary>
public class TaktPurchaseSalesInventoryCreateValidator : AbstractValidator<TaktPurchaseSalesInventoryCreateDto>
{
    /// <summary>
    /// 初始化 创建PurchaseSalesInventory 校验规则
    /// </summary>
    public TaktPurchaseSalesInventoryCreateValidator()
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
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("库存地点不能为空")
            .MaximumLength(4).WithMessage("库存地点长度不能超过4个字符");
        RuleFor(x => x.Valuation)
            .NotEmpty().WithMessage("评估类不能为空")
            .MaximumLength(4).WithMessage("评估类长度不能超过4个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("币种不能为空")
            .MaximumLength(3).WithMessage("币种长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新PurchaseSalesInventory 验证器
// ========================================

/// <summary>
/// 更新PurchaseSalesInventory DTO 验证器
/// </summary>
public class TaktPurchaseSalesInventoryUpdateValidator : AbstractValidator<TaktPurchaseSalesInventoryUpdateDto>
{
    /// <summary>
    /// 初始化 更新PurchaseSalesInventory 校验规则
    /// </summary>
    public TaktPurchaseSalesInventoryUpdateValidator()
    {
        RuleFor(x => x.PurchaseSalesInventoryId)
            .GreaterThan(0).WithMessage("PurchaseSalesInventoryID无效");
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
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("库存地点不能为空")
            .MaximumLength(4).WithMessage("库存地点长度不能超过4个字符");
        RuleFor(x => x.Valuation)
            .NotEmpty().WithMessage("评估类不能为空")
            .MaximumLength(4).WithMessage("评估类长度不能超过4个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("币种不能为空")
            .MaximumLength(3).WithMessage("币种长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入PurchaseSalesInventory 验证器
// ========================================

/// <summary>
/// 导入PurchaseSalesInventory DTO 验证器
/// </summary>
public class TaktPurchaseSalesInventoryImportValidator : AbstractValidator<TaktPurchaseSalesInventoryImportDto>
{
    /// <summary>
    /// 初始化 导入PurchaseSalesInventory 校验规则
    /// </summary>
    public TaktPurchaseSalesInventoryImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("库存地点不能为空")
            .MaximumLength(4).WithMessage("库存地点长度不能超过4个字符");
        RuleFor(x => x.Valuation)
            .NotEmpty().WithMessage("评估类不能为空")
            .MaximumLength(4).WithMessage("评估类长度不能超过4个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("币种不能为空")
            .MaximumLength(3).WithMessage("币种长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
