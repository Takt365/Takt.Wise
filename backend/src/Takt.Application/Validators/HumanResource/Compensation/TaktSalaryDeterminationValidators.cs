// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.HumanResource.Compensation
// 文件名称：TaktSalaryDeterminationValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SalaryDetermination 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSalaryDetermination 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.HumanResource.Compensation;

namespace Takt.Application.Validators.HumanResource.Compensation;

// ========================================
// 创建SalaryDetermination 验证器
// ========================================

/// <summary>
/// 创建SalaryDetermination DTO 验证器
/// </summary>
public class TaktSalaryDeterminationCreateValidator : AbstractValidator<TaktSalaryDeterminationCreateDto>
{
    /// <summary>
    /// 初始化 创建SalaryDetermination 校验规则
    /// </summary>
    public TaktSalaryDeterminationCreateValidator()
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
        RuleFor(x => x.EmployeeHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("员工不能为负数");
        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("员工姓名不能为空")
            .MaximumLength(80).WithMessage("员工姓名长度不能超过80个字符");
        RuleFor(x => x.PayrollId)
            .GreaterThanOrEqualTo(0).WithMessage("薪酬体系不能为负数");
        RuleFor(x => x.PayScaleId)
            .GreaterThanOrEqualTo(0).WithMessage("薪级不能为负数");
        RuleFor(x => x.SalaryItemId)
            .GreaterThanOrEqualTo(0).WithMessage("薪资项目不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新SalaryDetermination 验证器
// ========================================

/// <summary>
/// 更新SalaryDetermination DTO 验证器
/// </summary>
public class TaktSalaryDeterminationUpdateValidator : AbstractValidator<TaktSalaryDeterminationUpdateDto>
{
    /// <summary>
    /// 初始化 更新SalaryDetermination 校验规则
    /// </summary>
    public TaktSalaryDeterminationUpdateValidator()
    {
        RuleFor(x => x.SalaryDeterminationId)
            .GreaterThan(0).WithMessage("SalaryDeterminationID无效");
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
        RuleFor(x => x.EmployeeHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("员工不能为负数");
        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("员工姓名不能为空")
            .MaximumLength(80).WithMessage("员工姓名长度不能超过80个字符");
        RuleFor(x => x.PayrollId)
            .GreaterThanOrEqualTo(0).WithMessage("薪酬体系不能为负数");
        RuleFor(x => x.PayScaleId)
            .GreaterThanOrEqualTo(0).WithMessage("薪级不能为负数");
        RuleFor(x => x.SalaryItemId)
            .GreaterThanOrEqualTo(0).WithMessage("薪资项目不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入SalaryDetermination 验证器
// ========================================

/// <summary>
/// 导入SalaryDetermination DTO 验证器
/// </summary>
public class TaktSalaryDeterminationImportValidator : AbstractValidator<TaktSalaryDeterminationImportDto>
{
    /// <summary>
    /// 初始化 导入SalaryDetermination 校验规则
    /// </summary>
    public TaktSalaryDeterminationImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.EmployeeHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("员工不能为负数");
        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("员工姓名不能为空")
            .MaximumLength(80).WithMessage("员工姓名长度不能超过80个字符");
        RuleFor(x => x.PayrollId)
            .GreaterThanOrEqualTo(0).WithMessage("薪酬体系不能为负数");
        RuleFor(x => x.PayScaleId)
            .GreaterThanOrEqualTo(0).WithMessage("薪级不能为负数");
        RuleFor(x => x.SalaryItemId)
            .GreaterThanOrEqualTo(0).WithMessage("薪资项目不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
