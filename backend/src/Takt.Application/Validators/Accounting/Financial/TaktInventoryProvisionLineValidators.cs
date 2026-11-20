// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Accounting.Financial
// 文件名称：TaktInventoryProvisionLineValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：InventoryProvisionLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktInventoryProvisionLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Accounting.Financial;

namespace Takt.Application.Validators.Accounting.Financial;

// ========================================
// 创建InventoryProvisionLine 验证器
// ========================================

/// <summary>
/// 创建InventoryProvisionLine DTO 验证器
/// </summary>
public class TaktInventoryProvisionLineCreateValidator : AbstractValidator<TaktInventoryProvisionLineCreateDto>
{
    /// <summary>
    /// 初始化 创建InventoryProvisionLine 校验规则
    /// </summary>
    public TaktInventoryProvisionLineCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.InventoryProvisionHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.InventoryProvisionHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.InventoryProvisionHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("存货跌价准备主表ID不能为负数");
        RuleFor(x => x.InventoryProvisionCode)
            .NotEmpty().WithMessage("跌价准备编码不能为空")
            .MaximumLength(40).WithMessage("跌价准备编码长度不能超过40个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.Valuation)
            .NotEmpty().WithMessage("评估类别不能为空")
            .MaximumLength(4).WithMessage("评估类别长度不能超过4个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新InventoryProvisionLine 验证器
// ========================================

/// <summary>
/// 更新InventoryProvisionLine DTO 验证器
/// </summary>
public class TaktInventoryProvisionLineUpdateValidator : AbstractValidator<TaktInventoryProvisionLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新InventoryProvisionLine 校验规则
    /// </summary>
    public TaktInventoryProvisionLineUpdateValidator()
    {
        RuleFor(x => x.InventoryProvisionLineId)
            .GreaterThan(0).WithMessage("InventoryProvisionLineID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.InventoryProvisionHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.InventoryProvisionHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.InventoryProvisionHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("存货跌价准备主表ID不能为负数");
        RuleFor(x => x.InventoryProvisionCode)
            .NotEmpty().WithMessage("跌价准备编码不能为空")
            .MaximumLength(40).WithMessage("跌价准备编码长度不能超过40个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.Valuation)
            .NotEmpty().WithMessage("评估类别不能为空")
            .MaximumLength(4).WithMessage("评估类别长度不能超过4个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入InventoryProvisionLine 验证器
// ========================================

/// <summary>
/// 导入InventoryProvisionLine DTO 验证器
/// </summary>
public class TaktInventoryProvisionLineImportValidator : AbstractValidator<TaktInventoryProvisionLineImportDto>
{
    /// <summary>
    /// 初始化 导入InventoryProvisionLine 校验规则
    /// </summary>
    public TaktInventoryProvisionLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.InventoryProvisionHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("存货跌价准备主表ID不能为负数");
        RuleFor(x => x.InventoryProvisionCode)
            .NotEmpty().WithMessage("跌价准备编码不能为空")
            .MaximumLength(40).WithMessage("跌价准备编码长度不能超过40个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.Valuation)
            .NotEmpty().WithMessage("评估类别不能为空")
            .MaximumLength(4).WithMessage("评估类别长度不能超过4个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
