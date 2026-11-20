// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Routine.VisitorCenter
// 文件名称：TaktVisitorLineValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：VisitorLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktVisitorLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Routine.VisitorCenter;

namespace Takt.Application.Validators.Routine.VisitorCenter;

// ========================================
// 创建VisitorLine 验证器
// ========================================

/// <summary>
/// 创建VisitorLine DTO 验证器
/// </summary>
public class TaktVisitorLineCreateValidator : AbstractValidator<TaktVisitorLineCreateDto>
{
    /// <summary>
    /// 初始化 创建VisitorLine 校验规则
    /// </summary>
    public TaktVisitorLineCreateValidator()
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
        RuleFor(x => x.VisitorHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来访记录 ID不能为负数");
        RuleFor(x => x.Department)
            .NotEmpty().WithMessage("部门不能为空")
            .MaximumLength(100).WithMessage("部门长度不能超过100个字符");
        RuleFor(x => x.JobTitle)
            .NotEmpty().WithMessage("职称不能为空")
            .MaximumLength(100).WithMessage("职称长度不能超过100个字符");
        RuleFor(x => x.CompanionName)
            .NotEmpty().WithMessage("来访人员姓名不能为空")
            .MaximumLength(50).WithMessage("来访人员姓名长度不能超过50个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新VisitorLine 验证器
// ========================================

/// <summary>
/// 更新VisitorLine DTO 验证器
/// </summary>
public class TaktVisitorLineUpdateValidator : AbstractValidator<TaktVisitorLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新VisitorLine 校验规则
    /// </summary>
    public TaktVisitorLineUpdateValidator()
    {
        RuleFor(x => x.VisitorLineId)
            .GreaterThan(0).WithMessage("VisitorLineID无效");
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
        RuleFor(x => x.VisitorHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来访记录 ID不能为负数");
        RuleFor(x => x.Department)
            .NotEmpty().WithMessage("部门不能为空")
            .MaximumLength(100).WithMessage("部门长度不能超过100个字符");
        RuleFor(x => x.JobTitle)
            .NotEmpty().WithMessage("职称不能为空")
            .MaximumLength(100).WithMessage("职称长度不能超过100个字符");
        RuleFor(x => x.CompanionName)
            .NotEmpty().WithMessage("来访人员姓名不能为空")
            .MaximumLength(50).WithMessage("来访人员姓名长度不能超过50个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入VisitorLine 验证器
// ========================================

/// <summary>
/// 导入VisitorLine DTO 验证器
/// </summary>
public class TaktVisitorLineImportValidator : AbstractValidator<TaktVisitorLineImportDto>
{
    /// <summary>
    /// 初始化 导入VisitorLine 校验规则
    /// </summary>
    public TaktVisitorLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.VisitorHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来访记录 ID不能为负数");
        RuleFor(x => x.Department)
            .NotEmpty().WithMessage("部门不能为空")
            .MaximumLength(100).WithMessage("部门长度不能超过100个字符");
        RuleFor(x => x.JobTitle)
            .NotEmpty().WithMessage("职称不能为空")
            .MaximumLength(100).WithMessage("职称长度不能超过100个字符");
        RuleFor(x => x.CompanionName)
            .NotEmpty().WithMessage("来访人员姓名不能为空")
            .MaximumLength(50).WithMessage("来访人员姓名长度不能超过50个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
