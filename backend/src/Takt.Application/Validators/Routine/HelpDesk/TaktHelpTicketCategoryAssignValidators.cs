// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Routine.HelpDesk
// 文件名称：TaktHelpTicketCategoryAssignValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：HelpTicketCategoryAssign 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktHelpTicketCategoryAssign 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Routine.HelpDesk;

namespace Takt.Application.Validators.Routine.HelpDesk;

// ========================================
// 创建HelpTicketCategoryAssign 验证器
// ========================================

/// <summary>
/// 创建HelpTicketCategoryAssign DTO 验证器
/// </summary>
public class TaktHelpTicketCategoryAssignCreateValidator : AbstractValidator<TaktHelpTicketCategoryAssignCreateDto>
{
    /// <summary>
    /// 初始化 创建HelpTicketCategoryAssign 校验规则
    /// </summary>
    public TaktHelpTicketCategoryAssignCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.AssigneeId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.AssigneeId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.CategoryCode)
            .NotEmpty().WithMessage("分类编码不能为空")
            .MaximumLength(50).WithMessage("分类编码长度不能超过50个字符");
        RuleFor(x => x.AssigneeId)
            .GreaterThanOrEqualTo(0).WithMessage("默认处理人 ID不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新HelpTicketCategoryAssign 验证器
// ========================================

/// <summary>
/// 更新HelpTicketCategoryAssign DTO 验证器
/// </summary>
public class TaktHelpTicketCategoryAssignUpdateValidator : AbstractValidator<TaktHelpTicketCategoryAssignUpdateDto>
{
    /// <summary>
    /// 初始化 更新HelpTicketCategoryAssign 校验规则
    /// </summary>
    public TaktHelpTicketCategoryAssignUpdateValidator()
    {
        RuleFor(x => x.HelpTicketCategoryAssignId)
            .GreaterThan(0).WithMessage("HelpTicketCategoryAssignID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.AssigneeId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.AssigneeId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.CategoryCode)
            .NotEmpty().WithMessage("分类编码不能为空")
            .MaximumLength(50).WithMessage("分类编码长度不能超过50个字符");
        RuleFor(x => x.AssigneeId)
            .GreaterThanOrEqualTo(0).WithMessage("默认处理人 ID不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}
