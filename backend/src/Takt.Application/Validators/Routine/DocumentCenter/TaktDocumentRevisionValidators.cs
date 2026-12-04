// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Routine.DocumentCenter
// 文件名称：TaktDocumentRevisionValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：DocumentRevision 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktDocumentRevision 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Routine.DocumentCenter;

namespace Takt.Application.Validators.Routine.DocumentCenter;

// ========================================
// 创建DocumentRevision 验证器
// ========================================

/// <summary>
/// 创建DocumentRevision DTO 验证器
/// </summary>
public class TaktDocumentRevisionCreateValidator : AbstractValidator<TaktDocumentRevisionCreateDto>
{
    /// <summary>
    /// 初始化 创建DocumentRevision 校验规则
    /// </summary>
    public TaktDocumentRevisionCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.DocumentHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.DocumentHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.DocumentHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("文档不能为负数");
        RuleFor(x => x.DocumentVersionId)
            .GreaterThanOrEqualTo(0).WithMessage("关联版本不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新DocumentRevision 验证器
// ========================================

/// <summary>
/// 更新DocumentRevision DTO 验证器
/// </summary>
public class TaktDocumentRevisionUpdateValidator : AbstractValidator<TaktDocumentRevisionUpdateDto>
{
    /// <summary>
    /// 初始化 更新DocumentRevision 校验规则
    /// </summary>
    public TaktDocumentRevisionUpdateValidator()
    {
        RuleFor(x => x.DocumentRevisionId)
            .GreaterThan(0).WithMessage("DocumentRevisionID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.DocumentHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.DocumentHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.DocumentHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("文档不能为负数");
        RuleFor(x => x.DocumentVersionId)
            .GreaterThanOrEqualTo(0).WithMessage("关联版本不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入DocumentRevision 验证器
// ========================================

/// <summary>
/// 导入DocumentRevision DTO 验证器
/// </summary>
public class TaktDocumentRevisionImportValidator : AbstractValidator<TaktDocumentRevisionImportDto>
{
    /// <summary>
    /// 初始化 导入DocumentRevision 校验规则
    /// </summary>
    public TaktDocumentRevisionImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.DocumentHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("文档不能为负数");
        RuleFor(x => x.DocumentVersionId)
            .GreaterThanOrEqualTo(0).WithMessage("关联版本不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
