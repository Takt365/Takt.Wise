// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Quality.Complaint
// 文件名称：TaktCustomerSatisfactionSurveyLineValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：CustomerSatisfactionSurveyLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktCustomerSatisfactionSurveyLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Quality.Complaint;

namespace Takt.Application.Validators.Logistics.Quality.Complaint;

// ========================================
// 创建CustomerSatisfactionSurveyLine 验证器
// ========================================

/// <summary>
/// 创建CustomerSatisfactionSurveyLine DTO 验证器
/// </summary>
public class TaktCustomerSatisfactionSurveyLineCreateValidator : AbstractValidator<TaktCustomerSatisfactionSurveyLineCreateDto>
{
    /// <summary>
    /// 初始化 创建CustomerSatisfactionSurveyLine 校验规则
    /// </summary>
    public TaktCustomerSatisfactionSurveyLineCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.CustomerSatisfactionSurveyHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.CustomerSatisfactionSurveyHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.CustomerSatisfactionSurveyHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("调查表 ID不能为负数");
        RuleFor(x => x.CustomerSatisfactionSurveyCode)
            .NotEmpty().WithMessage("调查表编码不能为空")
            .MaximumLength(20).WithMessage("调查表编码长度不能超过20个字符");
        RuleFor(x => x.ItemName)
            .NotEmpty().WithMessage("调查项目名称不能为空")
            .MaximumLength(200).WithMessage("调查项目名称长度不能超过200个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新CustomerSatisfactionSurveyLine 验证器
// ========================================

/// <summary>
/// 更新CustomerSatisfactionSurveyLine DTO 验证器
/// </summary>
public class TaktCustomerSatisfactionSurveyLineUpdateValidator : AbstractValidator<TaktCustomerSatisfactionSurveyLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新CustomerSatisfactionSurveyLine 校验规则
    /// </summary>
    public TaktCustomerSatisfactionSurveyLineUpdateValidator()
    {
        RuleFor(x => x.CustomerSatisfactionSurveyLineId)
            .GreaterThan(0).WithMessage("CustomerSatisfactionSurveyLineID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.CustomerSatisfactionSurveyHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.CustomerSatisfactionSurveyHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.CustomerSatisfactionSurveyHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("调查表 ID不能为负数");
        RuleFor(x => x.CustomerSatisfactionSurveyCode)
            .NotEmpty().WithMessage("调查表编码不能为空")
            .MaximumLength(20).WithMessage("调查表编码长度不能超过20个字符");
        RuleFor(x => x.ItemName)
            .NotEmpty().WithMessage("调查项目名称不能为空")
            .MaximumLength(200).WithMessage("调查项目名称长度不能超过200个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入CustomerSatisfactionSurveyLine 验证器
// ========================================

/// <summary>
/// 导入CustomerSatisfactionSurveyLine DTO 验证器
/// </summary>
public class TaktCustomerSatisfactionSurveyLineImportValidator : AbstractValidator<TaktCustomerSatisfactionSurveyLineImportDto>
{
    /// <summary>
    /// 初始化 导入CustomerSatisfactionSurveyLine 校验规则
    /// </summary>
    public TaktCustomerSatisfactionSurveyLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.CustomerSatisfactionSurveyHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("调查表 ID不能为负数");
        RuleFor(x => x.CustomerSatisfactionSurveyCode)
            .NotEmpty().WithMessage("调查表编码不能为空")
            .MaximumLength(20).WithMessage("调查表编码长度不能超过20个字符");
        RuleFor(x => x.ItemName)
            .NotEmpty().WithMessage("调查项目名称不能为空")
            .MaximumLength(200).WithMessage("调查项目名称长度不能超过200个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
