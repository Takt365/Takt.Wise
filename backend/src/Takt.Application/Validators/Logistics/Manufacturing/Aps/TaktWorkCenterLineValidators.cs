// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Aps
// 文件名称：TaktWorkCenterLineValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：WorkCenterLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktWorkCenterLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Aps;

namespace Takt.Application.Validators.Logistics.Manufacturing.Aps;

// ========================================
// 创建WorkCenterLine 验证器
// ========================================

/// <summary>
/// 创建WorkCenterLine DTO 验证器
/// </summary>
public class TaktWorkCenterLineCreateValidator : AbstractValidator<TaktWorkCenterLineCreateDto>
{
    /// <summary>
    /// 初始化 创建WorkCenterLine 校验规则
    /// </summary>
    public TaktWorkCenterLineCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.WorkCenterHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.WorkCenterHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.WorkCenterHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("工作中心 ID不能为负数");
        RuleFor(x => x.WorkCenterCode)
            .NotEmpty().WithMessage("工作中心编码不能为空")
            .MaximumLength(10).WithMessage("工作中心编码长度不能超过10个字符");
        RuleFor(x => x.ResourceCode)
            .NotEmpty().WithMessage("资源编码不能为空")
            .MaximumLength(40).WithMessage("资源编码长度不能超过40个字符");
        RuleFor(x => x.ResourceName)
            .NotEmpty().WithMessage("资源名称不能为空")
            .MaximumLength(200).WithMessage("资源名称长度不能超过200个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新WorkCenterLine 验证器
// ========================================

/// <summary>
/// 更新WorkCenterLine DTO 验证器
/// </summary>
public class TaktWorkCenterLineUpdateValidator : AbstractValidator<TaktWorkCenterLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新WorkCenterLine 校验规则
    /// </summary>
    public TaktWorkCenterLineUpdateValidator()
    {
        RuleFor(x => x.WorkCenterLineId)
            .GreaterThan(0).WithMessage("WorkCenterLineID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.WorkCenterHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.WorkCenterHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.WorkCenterHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("工作中心 ID不能为负数");
        RuleFor(x => x.WorkCenterCode)
            .NotEmpty().WithMessage("工作中心编码不能为空")
            .MaximumLength(10).WithMessage("工作中心编码长度不能超过10个字符");
        RuleFor(x => x.ResourceCode)
            .NotEmpty().WithMessage("资源编码不能为空")
            .MaximumLength(40).WithMessage("资源编码长度不能超过40个字符");
        RuleFor(x => x.ResourceName)
            .NotEmpty().WithMessage("资源名称不能为空")
            .MaximumLength(200).WithMessage("资源名称长度不能超过200个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入WorkCenterLine 验证器
// ========================================

/// <summary>
/// 导入WorkCenterLine DTO 验证器
/// </summary>
public class TaktWorkCenterLineImportValidator : AbstractValidator<TaktWorkCenterLineImportDto>
{
    /// <summary>
    /// 初始化 导入WorkCenterLine 校验规则
    /// </summary>
    public TaktWorkCenterLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.WorkCenterHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("工作中心 ID不能为负数");
        RuleFor(x => x.WorkCenterCode)
            .NotEmpty().WithMessage("工作中心编码不能为空")
            .MaximumLength(10).WithMessage("工作中心编码长度不能超过10个字符");
        RuleFor(x => x.ResourceCode)
            .NotEmpty().WithMessage("资源编码不能为空")
            .MaximumLength(40).WithMessage("资源编码长度不能超过40个字符");
        RuleFor(x => x.ResourceName)
            .NotEmpty().WithMessage("资源名称不能为空")
            .MaximumLength(200).WithMessage("资源名称长度不能超过200个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
