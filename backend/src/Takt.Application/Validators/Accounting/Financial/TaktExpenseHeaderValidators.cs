// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Accounting.Financial
// 文件名称：TaktExpenseHeaderValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：ExpenseHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktExpenseHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Accounting.Financial;

namespace Takt.Application.Validators.Accounting.Financial;

// ========================================
// 创建ExpenseHeader 验证器
// ========================================

/// <summary>
/// 创建ExpenseHeader DTO 验证器
/// </summary>
public class TaktExpenseHeaderCreateValidator : AbstractValidator<TaktExpenseHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建ExpenseHeader 校验规则
    /// </summary>
    public TaktExpenseHeaderCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.CostBearerDeptId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.CostBearerDeptId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.ExpenseCode)
            .NotEmpty().WithMessage("费用单编码不能为空")
            .MaximumLength(40).WithMessage("费用单编码长度不能超过40个字符");
        RuleFor(x => x.ExpenseTitle)
            .NotEmpty().WithMessage("费用标题不能为空")
            .MaximumLength(200).WithMessage("费用标题长度不能超过200个字符");
        RuleFor(x => x.ApplicationDeptId)
            .GreaterThanOrEqualTo(0).WithMessage("申请部门不能为负数");
        RuleFor(x => x.CostBearerDeptId)
            .GreaterThanOrEqualTo(0).WithMessage("经费负担部门不能为负数");
        RuleFor(x => x.CountersignHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("关联会签单不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新ExpenseHeader 验证器
// ========================================

/// <summary>
/// 更新ExpenseHeader DTO 验证器
/// </summary>
public class TaktExpenseHeaderUpdateValidator : AbstractValidator<TaktExpenseHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新ExpenseHeader 校验规则
    /// </summary>
    public TaktExpenseHeaderUpdateValidator()
    {
        RuleFor(x => x.ExpenseHeaderId)
            .GreaterThan(0).WithMessage("ExpenseHeaderID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.CostBearerDeptId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.CostBearerDeptId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.ExpenseCode)
            .NotEmpty().WithMessage("费用单编码不能为空")
            .MaximumLength(40).WithMessage("费用单编码长度不能超过40个字符");
        RuleFor(x => x.ExpenseTitle)
            .NotEmpty().WithMessage("费用标题不能为空")
            .MaximumLength(200).WithMessage("费用标题长度不能超过200个字符");
        RuleFor(x => x.ApplicationDeptId)
            .GreaterThanOrEqualTo(0).WithMessage("申请部门不能为负数");
        RuleFor(x => x.CostBearerDeptId)
            .GreaterThanOrEqualTo(0).WithMessage("经费负担部门不能为负数");
        RuleFor(x => x.CountersignHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("关联会签单不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入ExpenseHeader 验证器
// ========================================

/// <summary>
/// 导入ExpenseHeader DTO 验证器
/// </summary>
public class TaktExpenseHeaderImportValidator : AbstractValidator<TaktExpenseHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入ExpenseHeader 校验规则
    /// </summary>
    public TaktExpenseHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.ExpenseCode)
            .NotEmpty().WithMessage("费用单编码不能为空")
            .MaximumLength(40).WithMessage("费用单编码长度不能超过40个字符");
        RuleFor(x => x.ExpenseTitle)
            .NotEmpty().WithMessage("费用标题不能为空")
            .MaximumLength(200).WithMessage("费用标题长度不能超过200个字符");
        RuleFor(x => x.ApplicationDeptId)
            .GreaterThanOrEqualTo(0).WithMessage("申请部门不能为负数");
        RuleFor(x => x.CostBearerDeptId)
            .GreaterThanOrEqualTo(0).WithMessage("经费负担部门不能为负数");
        RuleFor(x => x.CountersignHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("关联会签单不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
