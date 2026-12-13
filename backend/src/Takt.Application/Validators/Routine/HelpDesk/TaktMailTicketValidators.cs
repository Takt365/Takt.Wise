// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Routine.HelpDesk
// 文件名称：TaktMailTicketValidators.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：MailTicket 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktMailTicket 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Routine.HelpDesk;

namespace Takt.Application.Validators.Routine.HelpDesk;

// ========================================
// 创建MailTicket 验证器
// ========================================

/// <summary>
/// 创建MailTicket DTO 验证器
/// </summary>
public class TaktMailTicketCreateValidator : AbstractValidator<TaktMailTicketCreateDto>
{
    /// <summary>
    /// 初始化 创建MailTicket 校验规则
    /// </summary>
    public TaktMailTicketCreateValidator()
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
        RuleFor(x => x.EmailAddr)
            .NotEmpty().WithMessage("邮件地址不能为空")
            .MaximumLength(100).WithMessage("邮件地址长度不能超过100个字符")
            .EmailAddress().WithMessage("邮件地址格式不正确").When(x => !string.IsNullOrWhiteSpace(x.EmailAddr));
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新MailTicket 验证器
// ========================================

/// <summary>
/// 更新MailTicket DTO 验证器
/// </summary>
public class TaktMailTicketUpdateValidator : AbstractValidator<TaktMailTicketUpdateDto>
{
    /// <summary>
    /// 初始化 更新MailTicket 校验规则
    /// </summary>
    public TaktMailTicketUpdateValidator()
    {
        RuleFor(x => x.MailTicketId)
            .GreaterThan(0).WithMessage("MailTicketID无效");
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
        RuleFor(x => x.EmailAddr)
            .NotEmpty().WithMessage("邮件地址不能为空")
            .MaximumLength(100).WithMessage("邮件地址长度不能超过100个字符")
            .EmailAddress().WithMessage("邮件地址格式不正确").When(x => !string.IsNullOrWhiteSpace(x.EmailAddr));
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入MailTicket 验证器
// ========================================

/// <summary>
/// 导入MailTicket DTO 验证器
/// </summary>
public class TaktMailTicketImportValidator : AbstractValidator<TaktMailTicketImportDto>
{
    /// <summary>
    /// 初始化 导入MailTicket 校验规则
    /// </summary>
    public TaktMailTicketImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.EmailAddr)
            .NotEmpty().WithMessage("邮件地址不能为空")
            .MaximumLength(100).WithMessage("邮件地址长度不能超过100个字符")
            .EmailAddress().WithMessage("邮件地址格式不正确").When(x => !string.IsNullOrWhiteSpace(x.EmailAddr));
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
