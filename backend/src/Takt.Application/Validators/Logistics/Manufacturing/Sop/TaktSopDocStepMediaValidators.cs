// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocStepMediaValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SopDocStepMedia 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSopDocStepMedia 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Sop;

namespace Takt.Application.Validators.Logistics.Manufacturing.Sop;

// ========================================
// 创建SopDocStepMedia 验证器
// ========================================

/// <summary>
/// 创建SopDocStepMedia DTO 验证器
/// </summary>
public class TaktSopDocStepMediaCreateValidator : AbstractValidator<TaktSopDocStepMediaCreateDto>
{
    /// <summary>
    /// 初始化 创建SopDocStepMedia 校验规则
    /// </summary>
    public TaktSopDocStepMediaCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.SopDocStepId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.SopDocStepId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.SopDocStepId)
            .GreaterThanOrEqualTo(0).WithMessage("工步 ID不能为负数");
        RuleFor(x => x.FileUrl)
            .NotEmpty().WithMessage("文件 URL不能为空")
            .MaximumLength(500).WithMessage("文件 URL长度不能超过500个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新SopDocStepMedia 验证器
// ========================================

/// <summary>
/// 更新SopDocStepMedia DTO 验证器
/// </summary>
public class TaktSopDocStepMediaUpdateValidator : AbstractValidator<TaktSopDocStepMediaUpdateDto>
{
    /// <summary>
    /// 初始化 更新SopDocStepMedia 校验规则
    /// </summary>
    public TaktSopDocStepMediaUpdateValidator()
    {
        RuleFor(x => x.SopDocStepMediaId)
            .GreaterThan(0).WithMessage("SopDocStepMediaID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.SopDocStepId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.SopDocStepId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.SopDocStepId)
            .GreaterThanOrEqualTo(0).WithMessage("工步 ID不能为负数");
        RuleFor(x => x.FileUrl)
            .NotEmpty().WithMessage("文件 URL不能为空")
            .MaximumLength(500).WithMessage("文件 URL长度不能超过500个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入SopDocStepMedia 验证器
// ========================================

/// <summary>
/// 导入SopDocStepMedia DTO 验证器
/// </summary>
public class TaktSopDocStepMediaImportValidator : AbstractValidator<TaktSopDocStepMediaImportDto>
{
    /// <summary>
    /// 初始化 导入SopDocStepMedia 校验规则
    /// </summary>
    public TaktSopDocStepMediaImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.SopDocStepId)
            .GreaterThanOrEqualTo(0).WithMessage("工步 ID不能为负数");
        RuleFor(x => x.FileUrl)
            .NotEmpty().WithMessage("文件 URL不能为空")
            .MaximumLength(500).WithMessage("文件 URL长度不能超过500个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
