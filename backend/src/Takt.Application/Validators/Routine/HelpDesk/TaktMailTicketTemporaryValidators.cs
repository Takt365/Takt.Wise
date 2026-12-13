// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Routine.HelpDesk
// 文件名称：TaktMailTicketTemporaryValidators.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：MailTicketTemporary 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktMailTicketTemporary 生成，请按需审阅）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Routine.HelpDesk;

namespace Takt.Application.Validators.Routine.HelpDesk;

/// <summary>
/// 创建 MailTicketTemporary DTO 验证器
/// </summary>
public class TaktMailTicketTemporaryCreateValidator : AbstractValidator<TaktMailTicketTemporaryCreateDto>
{
    /// <summary>
    /// 初始化创建 MailTicketTemporary 校验规则
    /// </summary>
    public TaktMailTicketTemporaryCreateValidator()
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
        RuleFor(x => x.MailTicketId)
            .GreaterThan(0).WithMessage("邮件工单ID无效");
        RuleFor(x => x.TokenLookup)
            .NotEmpty().WithMessage("令牌摘要不能为空")
            .MaximumLength(64).WithMessage("令牌摘要长度不能超过64个字符");
        RuleFor(x => x.CipherPassword)
            .NotEmpty().WithMessage("密码密文不能为空")
            .MaximumLength(100).WithMessage("密码密文长度不能超过100个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

/// <summary>
/// 更新 MailTicketTemporary DTO 验证器
/// </summary>
public class TaktMailTicketTemporaryUpdateValidator : AbstractValidator<TaktMailTicketTemporaryUpdateDto>
{
    /// <summary>
    /// 初始化更新 MailTicketTemporary 校验规则
    /// </summary>
    public TaktMailTicketTemporaryUpdateValidator()
    {
        RuleFor(x => x.MailTicketTemporaryId)
            .GreaterThan(0).WithMessage("MailTicketTemporaryID无效");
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
        RuleFor(x => x.MailTicketId)
            .GreaterThan(0).WithMessage("邮件工单ID无效");
        RuleFor(x => x.TokenLookup)
            .NotEmpty().WithMessage("令牌摘要不能为空")
            .MaximumLength(64).WithMessage("令牌摘要长度不能超过64个字符");
        RuleFor(x => x.CipherPassword)
            .NotEmpty().WithMessage("密码密文不能为空")
            .MaximumLength(100).WithMessage("密码密文长度不能超过100个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

/// <summary>
/// 导入 MailTicketTemporary DTO 验证器
/// </summary>
public class TaktMailTicketTemporaryImportValidator : AbstractValidator<TaktMailTicketTemporaryImportDto>
{
    /// <summary>
    /// 初始化导入 MailTicketTemporary 校验规则
    /// </summary>
    public TaktMailTicketTemporaryImportValidator()
    {
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.MailTicketId)
            .GreaterThan(0).WithMessage("邮件工单ID无效").When(x => x.MailTicketId.HasValue);
        RuleFor(x => x.TokenLookup)
            .MaximumLength(64).WithMessage("令牌摘要长度不能超过64个字符");
        RuleFor(x => x.CipherPassword)
            .MaximumLength(100).WithMessage("密码密文长度不能超过100个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}
