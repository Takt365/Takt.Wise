// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Foundation
// 文件名称：TaktDictLineValidators.cs
// 创建时间：2026-11-06
// 创建人：Takt365(Auto Generated)
// 功能描述：DictLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktDictLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Foundation;

namespace Takt.Application.Validators.Foundation;

// ========================================
// 创建DictLine 验证器
// ========================================

/// <summary>
/// 创建DictLine DTO 验证器
/// </summary>
public class TaktDictLineCreateValidator : AbstractValidator<TaktDictLineCreateDto>
{
    /// <summary>
    /// 初始化 创建DictLine 校验规则
    /// </summary>
    public TaktDictLineCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.DictHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.DictHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("字典类型不能为负数");
        RuleFor(x => x.DictHeaderCode)
            .NotEmpty().WithMessage("字典类型编码不能为空").When(x => x.DictHeaderId <= 0)
            .MaximumLength(140).WithMessage("字典类型编码长度不能超过140个字符");
        RuleFor(x => x.DictLabel)
            .NotEmpty().WithMessage("字典项标签不能为空")
            .MaximumLength(40).WithMessage("字典项标签长度不能超过40个字符");
        RuleFor(x => x.DictValue)
            .NotEmpty().WithMessage("字典项值不能为空")
            .MaximumLength(40).WithMessage("字典项值长度不能超过40个字符");
        RuleFor(x => x.I18nKey)
            .NotEmpty().WithMessage("国际化键不能为空")
            .MaximumLength(140).WithMessage("国际化键长度不能超过140个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新DictLine 验证器
// ========================================

/// <summary>
/// 更新DictLine DTO 验证器
/// </summary>
public class TaktDictLineUpdateValidator : AbstractValidator<TaktDictLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新DictLine 校验规则
    /// </summary>
    public TaktDictLineUpdateValidator()
    {
        RuleFor(x => x.DictLineId)
            .GreaterThan(0).WithMessage("DictLineID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.DictHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.DictHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("字典类型不能为负数");
        RuleFor(x => x.DictHeaderCode)
            .NotEmpty().WithMessage("字典类型编码不能为空").When(x => x.DictHeaderId <= 0)
            .MaximumLength(140).WithMessage("字典类型编码长度不能超过140个字符");
        RuleFor(x => x.DictLabel)
            .NotEmpty().WithMessage("字典项标签不能为空")
            .MaximumLength(40).WithMessage("字典项标签长度不能超过40个字符");
        RuleFor(x => x.DictValue)
            .NotEmpty().WithMessage("字典项值不能为空")
            .MaximumLength(40).WithMessage("字典项值长度不能超过40个字符");
        RuleFor(x => x.I18nKey)
            .NotEmpty().WithMessage("国际化键不能为空")
            .MaximumLength(140).WithMessage("国际化键长度不能超过140个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入DictLine 验证器
// ========================================

/// <summary>
/// 导入DictLine DTO 验证器
/// </summary>
public class TaktDictLineImportValidator : AbstractValidator<TaktDictLineImportDto>
{
    /// <summary>
    /// 初始化 导入DictLine 校验规则
    /// </summary>
    public TaktDictLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.DictHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("字典类型不能为负数");
        RuleFor(x => x.DictHeaderCode)
            .NotEmpty().WithMessage("字典类型编码不能为空")
            .MaximumLength(140).WithMessage("字典类型编码长度不能超过140个字符");
        RuleFor(x => x.DictLabel)
            .NotEmpty().WithMessage("字典项标签不能为空")
            .MaximumLength(40).WithMessage("字典项标签长度不能超过40个字符");
        RuleFor(x => x.DictValue)
            .NotEmpty().WithMessage("字典项值不能为空")
            .MaximumLength(40).WithMessage("字典项值长度不能超过40个字符");
        RuleFor(x => x.I18nKey)
            .NotEmpty().WithMessage("国际化键不能为空")
            .MaximumLength(140).WithMessage("国际化键长度不能超过140个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
