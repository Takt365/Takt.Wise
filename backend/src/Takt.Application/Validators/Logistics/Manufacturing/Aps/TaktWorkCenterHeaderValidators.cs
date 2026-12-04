// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Aps
// 文件名称：TaktWorkCenterHeaderValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：WorkCenterHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktWorkCenterHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Aps;

namespace Takt.Application.Validators.Logistics.Manufacturing.Aps;

// ========================================
// 创建WorkCenterHeader 验证器
// ========================================

/// <summary>
/// 创建WorkCenterHeader DTO 验证器
/// </summary>
public class TaktWorkCenterHeaderCreateValidator : AbstractValidator<TaktWorkCenterHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建WorkCenterHeader 校验规则
    /// </summary>
    public TaktWorkCenterHeaderCreateValidator()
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
        RuleFor(x => x.WorkCenterCode)
            .NotEmpty().WithMessage("工作中心编码不能为空")
            .MaximumLength(10).WithMessage("工作中心编码长度不能超过10个字符");
        RuleFor(x => x.WorkCenterDescription)
            .NotEmpty().WithMessage("工作中心描述不能为空")
            .MaximumLength(70).WithMessage("工作中心描述长度不能超过70个字符");
        RuleFor(x => x.WorkCenterCategory)
            .NotEmpty().WithMessage("工作中心类别不能为空")
            .MaximumLength(4).WithMessage("工作中心类别长度不能超过4个字符");
        RuleFor(x => x.UsageCategory)
            .NotEmpty().WithMessage("用途类别不能为空")
            .MaximumLength(3).WithMessage("用途类别长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新WorkCenterHeader 验证器
// ========================================

/// <summary>
/// 更新WorkCenterHeader DTO 验证器
/// </summary>
public class TaktWorkCenterHeaderUpdateValidator : AbstractValidator<TaktWorkCenterHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新WorkCenterHeader 校验规则
    /// </summary>
    public TaktWorkCenterHeaderUpdateValidator()
    {
        RuleFor(x => x.WorkCenterHeaderId)
            .GreaterThan(0).WithMessage("WorkCenterHeaderID无效");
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
        RuleFor(x => x.WorkCenterCode)
            .NotEmpty().WithMessage("工作中心编码不能为空")
            .MaximumLength(10).WithMessage("工作中心编码长度不能超过10个字符");
        RuleFor(x => x.WorkCenterDescription)
            .NotEmpty().WithMessage("工作中心描述不能为空")
            .MaximumLength(70).WithMessage("工作中心描述长度不能超过70个字符");
        RuleFor(x => x.WorkCenterCategory)
            .NotEmpty().WithMessage("工作中心类别不能为空")
            .MaximumLength(4).WithMessage("工作中心类别长度不能超过4个字符");
        RuleFor(x => x.UsageCategory)
            .NotEmpty().WithMessage("用途类别不能为空")
            .MaximumLength(3).WithMessage("用途类别长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入WorkCenterHeader 验证器
// ========================================

/// <summary>
/// 导入WorkCenterHeader DTO 验证器
/// </summary>
public class TaktWorkCenterHeaderImportValidator : AbstractValidator<TaktWorkCenterHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入WorkCenterHeader 校验规则
    /// </summary>
    public TaktWorkCenterHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.WorkCenterCode)
            .NotEmpty().WithMessage("工作中心编码不能为空")
            .MaximumLength(10).WithMessage("工作中心编码长度不能超过10个字符");
        RuleFor(x => x.WorkCenterDescription)
            .NotEmpty().WithMessage("工作中心描述不能为空")
            .MaximumLength(70).WithMessage("工作中心描述长度不能超过70个字符");
        RuleFor(x => x.WorkCenterCategory)
            .NotEmpty().WithMessage("工作中心类别不能为空")
            .MaximumLength(4).WithMessage("工作中心类别长度不能超过4个字符");
        RuleFor(x => x.UsageCategory)
            .NotEmpty().WithMessage("用途类别不能为空")
            .MaximumLength(3).WithMessage("用途类别长度不能超过3个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
