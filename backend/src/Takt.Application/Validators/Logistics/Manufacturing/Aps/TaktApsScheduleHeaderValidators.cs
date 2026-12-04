// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleHeaderValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：ApsScheduleHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktApsScheduleHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Aps;

namespace Takt.Application.Validators.Logistics.Manufacturing.Aps;

// ========================================
// 创建ApsScheduleHeader 验证器
// ========================================

/// <summary>
/// 创建ApsScheduleHeader DTO 验证器
/// </summary>
public class TaktApsScheduleHeaderCreateValidator : AbstractValidator<TaktApsScheduleHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建ApsScheduleHeader 校验规则
    /// </summary>
    public TaktApsScheduleHeaderCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.PublishUserId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.PublishUserId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.MaterialRequirementsPlanningHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源 MRP 头表 ID不能为负数");
        RuleFor(x => x.ScheduleCode)
            .NotEmpty().WithMessage("排程编码不能为空")
            .MaximumLength(50).WithMessage("排程编码长度不能超过50个字符");
        RuleFor(x => x.ScheduleName)
            .NotEmpty().WithMessage("排程名称不能为空")
            .MaximumLength(200).WithMessage("排程名称长度不能超过200个字符");
        RuleFor(x => x.PublishUserId)
            .GreaterThanOrEqualTo(0).WithMessage("发布人不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新ApsScheduleHeader 验证器
// ========================================

/// <summary>
/// 更新ApsScheduleHeader DTO 验证器
/// </summary>
public class TaktApsScheduleHeaderUpdateValidator : AbstractValidator<TaktApsScheduleHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新ApsScheduleHeader 校验规则
    /// </summary>
    public TaktApsScheduleHeaderUpdateValidator()
    {
        RuleFor(x => x.ApsScheduleHeaderId)
            .GreaterThan(0).WithMessage("ApsScheduleHeaderID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.PublishUserId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.PublishUserId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.MaterialRequirementsPlanningHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源 MRP 头表 ID不能为负数");
        RuleFor(x => x.ScheduleCode)
            .NotEmpty().WithMessage("排程编码不能为空")
            .MaximumLength(50).WithMessage("排程编码长度不能超过50个字符");
        RuleFor(x => x.ScheduleName)
            .NotEmpty().WithMessage("排程名称不能为空")
            .MaximumLength(200).WithMessage("排程名称长度不能超过200个字符");
        RuleFor(x => x.PublishUserId)
            .GreaterThanOrEqualTo(0).WithMessage("发布人不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入ApsScheduleHeader 验证器
// ========================================

/// <summary>
/// 导入ApsScheduleHeader DTO 验证器
/// </summary>
public class TaktApsScheduleHeaderImportValidator : AbstractValidator<TaktApsScheduleHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入ApsScheduleHeader 校验规则
    /// </summary>
    public TaktApsScheduleHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.MaterialRequirementsPlanningHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源 MRP 头表 ID不能为负数");
        RuleFor(x => x.ScheduleCode)
            .NotEmpty().WithMessage("排程编码不能为空")
            .MaximumLength(50).WithMessage("排程编码长度不能超过50个字符");
        RuleFor(x => x.ScheduleName)
            .NotEmpty().WithMessage("排程名称不能为空")
            .MaximumLength(200).WithMessage("排程名称长度不能超过200个字符");
        RuleFor(x => x.PublishUserId)
            .GreaterThanOrEqualTo(0).WithMessage("发布人不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
