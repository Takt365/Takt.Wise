// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Bom
// 文件名称：TaktRoutingLineValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：RoutingLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktRoutingLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Bom;

namespace Takt.Application.Validators.Logistics.Manufacturing.Bom;

// ========================================
// 创建RoutingLine 验证器
// ========================================

/// <summary>
/// 创建RoutingLine DTO 验证器
/// </summary>
public class TaktRoutingLineCreateValidator : AbstractValidator<TaktRoutingLineCreateDto>
{
    /// <summary>
    /// 初始化 创建RoutingLine 校验规则
    /// </summary>
    public TaktRoutingLineCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.RoutingHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.RoutingHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.RoutingHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("工艺路线主表ID不能为负数");
        RuleFor(x => x.RoutingCode)
            .NotEmpty().WithMessage("工艺路线编码不能为空")
            .MaximumLength(8).WithMessage("工艺路线编码长度不能超过8个字符");
        RuleFor(x => x.BaseUnit)
            .NotEmpty().WithMessage("作业/工序计量单位不能为空")
            .MaximumLength(10).WithMessage("作业/工序计量单位长度不能超过10个字符");
        RuleFor(x => x.TimeUnit)
            .NotEmpty().WithMessage("工时单位不能为空")
            .MaximumLength(3).WithMessage("工时单位长度不能超过3个字符");
        RuleFor(x => x.PointsUnit)
            .NotEmpty().WithMessage("点数单位不能为空")
            .MaximumLength(5).WithMessage("点数单位长度不能超过5个字符");
        RuleFor(x => x.PointsToMinutesRate)
            .NotEmpty().WithMessage("点数转分钟汇率不能为空")
            .MaximumLength(10).WithMessage("点数转分钟汇率长度不能超过10个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新RoutingLine 验证器
// ========================================

/// <summary>
/// 更新RoutingLine DTO 验证器
/// </summary>
public class TaktRoutingLineUpdateValidator : AbstractValidator<TaktRoutingLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新RoutingLine 校验规则
    /// </summary>
    public TaktRoutingLineUpdateValidator()
    {
        RuleFor(x => x.RoutingLineId)
            .GreaterThan(0).WithMessage("RoutingLineID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.RoutingHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.RoutingHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.RoutingHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("工艺路线主表ID不能为负数");
        RuleFor(x => x.RoutingCode)
            .NotEmpty().WithMessage("工艺路线编码不能为空")
            .MaximumLength(8).WithMessage("工艺路线编码长度不能超过8个字符");
        RuleFor(x => x.BaseUnit)
            .NotEmpty().WithMessage("作业/工序计量单位不能为空")
            .MaximumLength(10).WithMessage("作业/工序计量单位长度不能超过10个字符");
        RuleFor(x => x.TimeUnit)
            .NotEmpty().WithMessage("工时单位不能为空")
            .MaximumLength(3).WithMessage("工时单位长度不能超过3个字符");
        RuleFor(x => x.PointsUnit)
            .NotEmpty().WithMessage("点数单位不能为空")
            .MaximumLength(5).WithMessage("点数单位长度不能超过5个字符");
        RuleFor(x => x.PointsToMinutesRate)
            .NotEmpty().WithMessage("点数转分钟汇率不能为空")
            .MaximumLength(10).WithMessage("点数转分钟汇率长度不能超过10个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入RoutingLine 验证器
// ========================================

/// <summary>
/// 导入RoutingLine DTO 验证器
/// </summary>
public class TaktRoutingLineImportValidator : AbstractValidator<TaktRoutingLineImportDto>
{
    /// <summary>
    /// 初始化 导入RoutingLine 校验规则
    /// </summary>
    public TaktRoutingLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.RoutingHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("工艺路线主表ID不能为负数");
        RuleFor(x => x.RoutingCode)
            .NotEmpty().WithMessage("工艺路线编码不能为空")
            .MaximumLength(8).WithMessage("工艺路线编码长度不能超过8个字符");
        RuleFor(x => x.BaseUnit)
            .NotEmpty().WithMessage("作业/工序计量单位不能为空")
            .MaximumLength(10).WithMessage("作业/工序计量单位长度不能超过10个字符");
        RuleFor(x => x.TimeUnit)
            .NotEmpty().WithMessage("工时单位不能为空")
            .MaximumLength(3).WithMessage("工时单位长度不能超过3个字符");
        RuleFor(x => x.PointsUnit)
            .NotEmpty().WithMessage("点数单位不能为空")
            .MaximumLength(5).WithMessage("点数单位长度不能超过5个字符");
        RuleFor(x => x.PointsToMinutesRate)
            .NotEmpty().WithMessage("点数转分钟汇率不能为空")
            .MaximumLength(10).WithMessage("点数转分钟汇率长度不能超过10个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
