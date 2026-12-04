// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Sop
// 文件名称：TaktSopExecArgumentValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SopExecArgument 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSopExecArgument 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Sop;

namespace Takt.Application.Validators.Logistics.Manufacturing.Sop;

// ========================================
// 创建SopExecArgument 验证器
// ========================================

/// <summary>
/// 创建SopExecArgument DTO 验证器
/// </summary>
public class TaktSopExecArgumentCreateValidator : AbstractValidator<TaktSopExecArgumentCreateDto>
{
    /// <summary>
    /// 初始化 创建SopExecArgument 校验规则
    /// </summary>
    public TaktSopExecArgumentCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.SopExecHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.SopExecHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.SopExecHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("执行追溯 ID不能为负数");
        RuleFor(x => x.ExecStepId)
            .GreaterThanOrEqualTo(0).WithMessage("工步执行明细 ID不能为负数");
        RuleFor(x => x.RoutingLineArgumentId)
            .GreaterThanOrEqualTo(0).WithMessage("工序参数定义 ID不能为负数");
        RuleFor(x => x.ParamCode)
            .NotEmpty().WithMessage("参数编码不能为空")
            .MaximumLength(50).WithMessage("参数编码长度不能超过50个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新SopExecArgument 验证器
// ========================================

/// <summary>
/// 更新SopExecArgument DTO 验证器
/// </summary>
public class TaktSopExecArgumentUpdateValidator : AbstractValidator<TaktSopExecArgumentUpdateDto>
{
    /// <summary>
    /// 初始化 更新SopExecArgument 校验规则
    /// </summary>
    public TaktSopExecArgumentUpdateValidator()
    {
        RuleFor(x => x.SopExecArgumentId)
            .GreaterThan(0).WithMessage("SopExecArgumentID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.SopExecHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.SopExecHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.SopExecHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("执行追溯 ID不能为负数");
        RuleFor(x => x.ExecStepId)
            .GreaterThanOrEqualTo(0).WithMessage("工步执行明细 ID不能为负数");
        RuleFor(x => x.RoutingLineArgumentId)
            .GreaterThanOrEqualTo(0).WithMessage("工序参数定义 ID不能为负数");
        RuleFor(x => x.ParamCode)
            .NotEmpty().WithMessage("参数编码不能为空")
            .MaximumLength(50).WithMessage("参数编码长度不能超过50个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入SopExecArgument 验证器
// ========================================

/// <summary>
/// 导入SopExecArgument DTO 验证器
/// </summary>
public class TaktSopExecArgumentImportValidator : AbstractValidator<TaktSopExecArgumentImportDto>
{
    /// <summary>
    /// 初始化 导入SopExecArgument 校验规则
    /// </summary>
    public TaktSopExecArgumentImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.SopExecHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("执行追溯 ID不能为负数");
        RuleFor(x => x.ExecStepId)
            .GreaterThanOrEqualTo(0).WithMessage("工步执行明细 ID不能为负数");
        RuleFor(x => x.RoutingLineArgumentId)
            .GreaterThanOrEqualTo(0).WithMessage("工序参数定义 ID不能为负数");
        RuleFor(x => x.ParamCode)
            .NotEmpty().WithMessage("参数编码不能为空")
            .MaximumLength(50).WithMessage("参数编码长度不能超过50个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
