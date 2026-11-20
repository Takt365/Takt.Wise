// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.HumanResource.Talent
// 文件名称：TaktJobPostingValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：JobPosting 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktJobPosting 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.HumanResource.Talent;

namespace Takt.Application.Validators.HumanResource.Talent;

// ========================================
// 创建JobPosting 验证器
// ========================================

/// <summary>
/// 创建JobPosting DTO 验证器
/// </summary>
public class TaktJobPostingCreateValidator : AbstractValidator<TaktJobPostingCreateDto>
{
    /// <summary>
    /// 初始化 创建JobPosting 校验规则
    /// </summary>
    public TaktJobPostingCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.StaffingRequisitionId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.StaffingRequisitionId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.StaffingRequisitionId)
            .GreaterThanOrEqualTo(0).WithMessage("用人需求不能为负数");
        RuleFor(x => x.PostingCode)
            .NotEmpty().WithMessage("发布编码不能为空")
            .MaximumLength(20).WithMessage("发布编码长度不能超过20个字符");
        RuleFor(x => x.JobPostingTitle)
            .NotEmpty().WithMessage("职位标题不能为空")
            .MaximumLength(100).WithMessage("职位标题长度不能超过100个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新JobPosting 验证器
// ========================================

/// <summary>
/// 更新JobPosting DTO 验证器
/// </summary>
public class TaktJobPostingUpdateValidator : AbstractValidator<TaktJobPostingUpdateDto>
{
    /// <summary>
    /// 初始化 更新JobPosting 校验规则
    /// </summary>
    public TaktJobPostingUpdateValidator()
    {
        RuleFor(x => x.JobPostingId)
            .GreaterThan(0).WithMessage("JobPostingID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.StaffingRequisitionId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.StaffingRequisitionId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.StaffingRequisitionId)
            .GreaterThanOrEqualTo(0).WithMessage("用人需求不能为负数");
        RuleFor(x => x.PostingCode)
            .NotEmpty().WithMessage("发布编码不能为空")
            .MaximumLength(20).WithMessage("发布编码长度不能超过20个字符");
        RuleFor(x => x.JobPostingTitle)
            .NotEmpty().WithMessage("职位标题不能为空")
            .MaximumLength(100).WithMessage("职位标题长度不能超过100个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入JobPosting 验证器
// ========================================

/// <summary>
/// 导入JobPosting DTO 验证器
/// </summary>
public class TaktJobPostingImportValidator : AbstractValidator<TaktJobPostingImportDto>
{
    /// <summary>
    /// 初始化 导入JobPosting 校验规则
    /// </summary>
    public TaktJobPostingImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.StaffingRequisitionId)
            .GreaterThanOrEqualTo(0).WithMessage("用人需求不能为负数");
        RuleFor(x => x.PostingCode)
            .NotEmpty().WithMessage("发布编码不能为空")
            .MaximumLength(20).WithMessage("发布编码长度不能超过20个字符");
        RuleFor(x => x.JobPostingTitle)
            .NotEmpty().WithMessage("职位标题不能为空")
            .MaximumLength(100).WithMessage("职位标题长度不能超过100个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
