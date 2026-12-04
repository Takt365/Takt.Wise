// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Foundation
// 文件名称：TaktCultureLineValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：CultureLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktCultureLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Foundation;

namespace Takt.Application.Validators.Foundation;

// ========================================
// 创建CultureLine 验证器
// ========================================

/// <summary>
/// 创建CultureLine DTO 验证器
/// </summary>
public class TaktCultureLineCreateValidator : AbstractValidator<TaktCultureLineCreateDto>
{
    /// <summary>
    /// 初始化 创建CultureLine 校验规则
    /// </summary>
    public TaktCultureLineCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CultureHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("区域文化不能为负数");
        RuleFor(x => x.I18nKey)
            .NotEmpty().WithMessage("翻译键不能为空")
            .MaximumLength(140).WithMessage("翻译键长度不能超过140个字符");
        RuleFor(x => x.CultureLineText)
            .NotEmpty().WithMessage("翻译文本不能为空")
            .MaximumLength(2000).WithMessage("翻译文本长度不能超过2000个字符");
        RuleFor(x => x.ResourceGroup)
            .NotEmpty().WithMessage("资源分组不能为空")
            .MaximumLength(40).WithMessage("资源分组长度不能超过40个字符");
        RuleFor(x => x.ResourceType)
            .NotEmpty().WithMessage("资源类别不能为空")
            .MaximumLength(40).WithMessage("资源类别长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新CultureLine 验证器
// ========================================

/// <summary>
/// 更新CultureLine DTO 验证器
/// </summary>
public class TaktCultureLineUpdateValidator : AbstractValidator<TaktCultureLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新CultureLine 校验规则
    /// </summary>
    public TaktCultureLineUpdateValidator()
    {
        RuleFor(x => x.CultureLineId)
            .GreaterThan(0).WithMessage("CultureLineID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CultureHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("区域文化不能为负数");
        RuleFor(x => x.I18nKey)
            .NotEmpty().WithMessage("翻译键不能为空")
            .MaximumLength(140).WithMessage("翻译键长度不能超过140个字符");
        RuleFor(x => x.CultureLineText)
            .NotEmpty().WithMessage("翻译文本不能为空")
            .MaximumLength(2000).WithMessage("翻译文本长度不能超过2000个字符");
        RuleFor(x => x.ResourceGroup)
            .NotEmpty().WithMessage("资源分组不能为空")
            .MaximumLength(40).WithMessage("资源分组长度不能超过40个字符");
        RuleFor(x => x.ResourceType)
            .NotEmpty().WithMessage("资源类别不能为空")
            .MaximumLength(40).WithMessage("资源类别长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入CultureLine 验证器
// ========================================

/// <summary>
/// 导入CultureLine DTO 验证器
/// </summary>
public class TaktCultureLineImportValidator : AbstractValidator<TaktCultureLineImportDto>
{
    /// <summary>
    /// 初始化 导入CultureLine 校验规则
    /// </summary>
    public TaktCultureLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CultureHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("区域文化不能为负数");
        RuleFor(x => x.I18nKey)
            .NotEmpty().WithMessage("翻译键不能为空")
            .MaximumLength(140).WithMessage("翻译键长度不能超过140个字符");
        RuleFor(x => x.CultureLineText)
            .NotEmpty().WithMessage("翻译文本不能为空")
            .MaximumLength(2000).WithMessage("翻译文本长度不能超过2000个字符");
        RuleFor(x => x.ResourceGroup)
            .NotEmpty().WithMessage("资源分组不能为空")
            .MaximumLength(40).WithMessage("资源分组长度不能超过40个字符");
        RuleFor(x => x.ResourceType)
            .NotEmpty().WithMessage("资源类别不能为空")
            .MaximumLength(40).WithMessage("资源类别长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
