// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsPeriodSchemeValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：MpsPeriodScheme 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktMpsPeriodScheme 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Mps;

namespace Takt.Application.Validators.Logistics.Manufacturing.Mps;

// ========================================
// 创建MpsPeriodScheme 验证器
// ========================================

/// <summary>
/// 创建MpsPeriodScheme DTO 验证器
/// </summary>
public class TaktMpsPeriodSchemeCreateValidator : AbstractValidator<TaktMpsPeriodSchemeCreateDto>
{
    /// <summary>
    /// 初始化 创建MpsPeriodScheme 校验规则
    /// </summary>
    public TaktMpsPeriodSchemeCreateValidator()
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
        RuleFor(x => x.PeriodSchemeCode)
            .NotEmpty().WithMessage("周期方案编码不能为空")
            .MaximumLength(20).WithMessage("周期方案编码长度不能超过20个字符");
        RuleFor(x => x.PeriodSchemeName)
            .NotEmpty().WithMessage("周期方案名称不能为空")
            .MaximumLength(40).WithMessage("周期方案名称长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新MpsPeriodScheme 验证器
// ========================================

/// <summary>
/// 更新MpsPeriodScheme DTO 验证器
/// </summary>
public class TaktMpsPeriodSchemeUpdateValidator : AbstractValidator<TaktMpsPeriodSchemeUpdateDto>
{
    /// <summary>
    /// 初始化 更新MpsPeriodScheme 校验规则
    /// </summary>
    public TaktMpsPeriodSchemeUpdateValidator()
    {
        RuleFor(x => x.MpsPeriodSchemeId)
            .GreaterThan(0).WithMessage("MpsPeriodSchemeID无效");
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
        RuleFor(x => x.PeriodSchemeCode)
            .NotEmpty().WithMessage("周期方案编码不能为空")
            .MaximumLength(20).WithMessage("周期方案编码长度不能超过20个字符");
        RuleFor(x => x.PeriodSchemeName)
            .NotEmpty().WithMessage("周期方案名称不能为空")
            .MaximumLength(40).WithMessage("周期方案名称长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入MpsPeriodScheme 验证器
// ========================================

/// <summary>
/// 导入MpsPeriodScheme DTO 验证器
/// </summary>
public class TaktMpsPeriodSchemeImportValidator : AbstractValidator<TaktMpsPeriodSchemeImportDto>
{
    /// <summary>
    /// 初始化 导入MpsPeriodScheme 校验规则
    /// </summary>
    public TaktMpsPeriodSchemeImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.PeriodSchemeCode)
            .NotEmpty().WithMessage("周期方案编码不能为空")
            .MaximumLength(20).WithMessage("周期方案编码长度不能超过20个字符");
        RuleFor(x => x.PeriodSchemeName)
            .NotEmpty().WithMessage("周期方案名称不能为空")
            .MaximumLength(40).WithMessage("周期方案名称长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
