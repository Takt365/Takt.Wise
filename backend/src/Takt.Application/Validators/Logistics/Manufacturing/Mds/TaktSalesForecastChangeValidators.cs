// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastChangeValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesForecastChange 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSalesForecastChange 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Mds;

namespace Takt.Application.Validators.Logistics.Manufacturing.Mds;

// ========================================
// 创建SalesForecastChange 验证器
// ========================================

/// <summary>
/// 创建SalesForecastChange DTO 验证器
/// </summary>
public class TaktSalesForecastChangeCreateValidator : AbstractValidator<TaktSalesForecastChangeCreateDto>
{
    /// <summary>
    /// 初始化 创建SalesForecastChange 校验规则
    /// </summary>
    public TaktSalesForecastChangeCreateValidator()
    {
        RuleFor(x => x.SalesForecastLineId)
            .GreaterThanOrEqualTo(0).WithMessage("销售预测明细 ID不能为负数");
        RuleFor(x => x.PlanVersionCode)
            .NotEmpty().WithMessage("变更后计划版本不能为空")
            .MaximumLength(3).WithMessage("变更后计划版本长度不能超过3个字符");
        RuleFor(x => x.ChangeReason)
            .NotEmpty().WithMessage("变更理由不能为空")
            .MaximumLength(200).WithMessage("变更理由长度不能超过200个字符");
        RuleFor(x => x.ImpactDescription)
            .NotEmpty().WithMessage("可能影响不能为空")
            .MaximumLength(500).WithMessage("可能影响长度不能超过500个字符");
    }
}
