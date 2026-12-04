// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Serial
// 文件名称：TaktSerialOutboundLineValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SerialOutboundLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSerialOutboundLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Serial;

namespace Takt.Application.Validators.Logistics.Serial;

// ========================================
// 创建SerialOutboundLine 验证器
// ========================================

/// <summary>
/// 创建SerialOutboundLine DTO 验证器
/// </summary>
public class TaktSerialOutboundLineCreateValidator : AbstractValidator<TaktSerialOutboundLineCreateDto>
{
    /// <summary>
    /// 初始化 创建SerialOutboundLine 校验规则
    /// </summary>
    public TaktSerialOutboundLineCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.SerialOutboundHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.SerialOutboundHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.SerialOutboundHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("出库主表 ID不能为负数");
        RuleFor(x => x.OutboundCode)
            .NotEmpty().WithMessage("出库单号不能为空")
            .MaximumLength(10).WithMessage("出库单号长度不能超过10个字符");
        RuleFor(x => x.OutboundSerialCode)
            .NotEmpty().WithMessage("出库序列号不能为空")
            .MaximumLength(100).WithMessage("出库序列号长度不能超过100个字符");
        RuleFor(x => x.ReferenceSerialInboundHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("关联入库主表 ID不能为负数");
        RuleFor(x => x.ReferenceInboundCode)
            .NotEmpty().WithMessage("关联入库单号不能为空")
            .MaximumLength(10).WithMessage("关联入库单号长度不能超过10个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新SerialOutboundLine 验证器
// ========================================

/// <summary>
/// 更新SerialOutboundLine DTO 验证器
/// </summary>
public class TaktSerialOutboundLineUpdateValidator : AbstractValidator<TaktSerialOutboundLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新SerialOutboundLine 校验规则
    /// </summary>
    public TaktSerialOutboundLineUpdateValidator()
    {
        RuleFor(x => x.SerialOutboundLineId)
            .GreaterThan(0).WithMessage("SerialOutboundLineID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.SerialOutboundHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.SerialOutboundHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.SerialOutboundHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("出库主表 ID不能为负数");
        RuleFor(x => x.OutboundCode)
            .NotEmpty().WithMessage("出库单号不能为空")
            .MaximumLength(10).WithMessage("出库单号长度不能超过10个字符");
        RuleFor(x => x.OutboundSerialCode)
            .NotEmpty().WithMessage("出库序列号不能为空")
            .MaximumLength(100).WithMessage("出库序列号长度不能超过100个字符");
        RuleFor(x => x.ReferenceSerialInboundHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("关联入库主表 ID不能为负数");
        RuleFor(x => x.ReferenceInboundCode)
            .NotEmpty().WithMessage("关联入库单号不能为空")
            .MaximumLength(10).WithMessage("关联入库单号长度不能超过10个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入SerialOutboundLine 验证器
// ========================================

/// <summary>
/// 导入SerialOutboundLine DTO 验证器
/// </summary>
public class TaktSerialOutboundLineImportValidator : AbstractValidator<TaktSerialOutboundLineImportDto>
{
    /// <summary>
    /// 初始化 导入SerialOutboundLine 校验规则
    /// </summary>
    public TaktSerialOutboundLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.SerialOutboundHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("出库主表 ID不能为负数");
        RuleFor(x => x.OutboundCode)
            .NotEmpty().WithMessage("出库单号不能为空")
            .MaximumLength(10).WithMessage("出库单号长度不能超过10个字符");
        RuleFor(x => x.OutboundSerialCode)
            .NotEmpty().WithMessage("出库序列号不能为空")
            .MaximumLength(100).WithMessage("出库序列号长度不能超过100个字符");
        RuleFor(x => x.ReferenceSerialInboundHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("关联入库主表 ID不能为负数");
        RuleFor(x => x.ReferenceInboundCode)
            .NotEmpty().WithMessage("关联入库单号不能为空")
            .MaximumLength(10).WithMessage("关联入库单号长度不能超过10个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
