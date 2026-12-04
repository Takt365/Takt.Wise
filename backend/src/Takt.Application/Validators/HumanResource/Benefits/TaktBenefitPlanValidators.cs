// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.HumanResource.Benefits
// 文件名称：TaktBenefitPlanValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：BenefitPlan 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktBenefitPlan 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.HumanResource.Benefits;

namespace Takt.Application.Validators.HumanResource.Benefits;

// ========================================
// 创建BenefitPlan 验证器
// ========================================

/// <summary>
/// 创建BenefitPlan DTO 验证器
/// </summary>
public class TaktBenefitPlanCreateValidator : AbstractValidator<TaktBenefitPlanCreateDto>
{
    /// <summary>
    /// 初始化 创建BenefitPlan 校验规则
    /// </summary>
    public TaktBenefitPlanCreateValidator()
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
        RuleFor(x => x.BenefitItemId)
            .GreaterThanOrEqualTo(0).WithMessage("福利项目不能为负数");
        RuleFor(x => x.PlanCode)
            .NotEmpty().WithMessage("方案编码不能为空")
            .MaximumLength(40).WithMessage("方案编码长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新BenefitPlan 验证器
// ========================================

/// <summary>
/// 更新BenefitPlan DTO 验证器
/// </summary>
public class TaktBenefitPlanUpdateValidator : AbstractValidator<TaktBenefitPlanUpdateDto>
{
    /// <summary>
    /// 初始化 更新BenefitPlan 校验规则
    /// </summary>
    public TaktBenefitPlanUpdateValidator()
    {
        RuleFor(x => x.BenefitPlanId)
            .GreaterThan(0).WithMessage("BenefitPlanID无效");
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
        RuleFor(x => x.BenefitItemId)
            .GreaterThanOrEqualTo(0).WithMessage("福利项目不能为负数");
        RuleFor(x => x.PlanCode)
            .NotEmpty().WithMessage("方案编码不能为空")
            .MaximumLength(40).WithMessage("方案编码长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入BenefitPlan 验证器
// ========================================

/// <summary>
/// 导入BenefitPlan DTO 验证器
/// </summary>
public class TaktBenefitPlanImportValidator : AbstractValidator<TaktBenefitPlanImportDto>
{
    /// <summary>
    /// 初始化 导入BenefitPlan 校验规则
    /// </summary>
    public TaktBenefitPlanImportValidator()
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
        RuleFor(x => x.BenefitItemId)
            .GreaterThanOrEqualTo(0).WithMessage("福利项目不能为负数");
        RuleFor(x => x.PlanCode)
            .NotEmpty().WithMessage("方案编码不能为空")
            .MaximumLength(40).WithMessage("方案编码长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
