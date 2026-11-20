// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Routine.HelpDesk
// 文件名称：TaktHelpTicketReplyValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：HelpTicketReply 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktHelpTicketReply 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Routine.HelpDesk;

namespace Takt.Application.Validators.Routine.HelpDesk;

// ========================================
// 创建HelpTicketReply 验证器
// ========================================

/// <summary>
/// 创建HelpTicketReply DTO 验证器
/// </summary>
public class TaktHelpTicketReplyCreateValidator : AbstractValidator<TaktHelpTicketReplyCreateDto>
{
    /// <summary>
    /// 初始化 创建HelpTicketReply 校验规则
    /// </summary>
    public TaktHelpTicketReplyCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.AuthorId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.AuthorId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.HelpTicketHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("工单 ID不能为负数");
        RuleFor(x => x.AuthorId)
            .GreaterThanOrEqualTo(0).WithMessage("作者 ID不能为负数");
        RuleFor(x => x.TicketReplyContent)
            .NotEmpty().WithMessage("回复内容不能为空");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新HelpTicketReply 验证器
// ========================================

/// <summary>
/// 更新HelpTicketReply DTO 验证器
/// </summary>
public class TaktHelpTicketReplyUpdateValidator : AbstractValidator<TaktHelpTicketReplyUpdateDto>
{
    /// <summary>
    /// 初始化 更新HelpTicketReply 校验规则
    /// </summary>
    public TaktHelpTicketReplyUpdateValidator()
    {
        RuleFor(x => x.HelpTicketReplyId)
            .GreaterThan(0).WithMessage("HelpTicketReplyID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.AuthorId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.AuthorId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.HelpTicketHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("工单 ID不能为负数");
        RuleFor(x => x.AuthorId)
            .GreaterThanOrEqualTo(0).WithMessage("作者 ID不能为负数");
        RuleFor(x => x.TicketReplyContent)
            .NotEmpty().WithMessage("回复内容不能为空");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}
