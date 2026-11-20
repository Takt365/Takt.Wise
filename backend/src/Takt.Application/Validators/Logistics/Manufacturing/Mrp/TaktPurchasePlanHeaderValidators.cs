// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Mrp
// 文件名称：TaktPurchasePlanHeaderValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchasePlanHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktPurchasePlanHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Mrp;

namespace Takt.Application.Validators.Logistics.Manufacturing.Mrp;

// ========================================
// 创建PurchasePlanHeader 验证器
// ========================================

/// <summary>
/// 创建PurchasePlanHeader DTO 验证器
/// </summary>
public class TaktPurchasePlanHeaderCreateValidator : AbstractValidator<TaktPurchasePlanHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建PurchasePlanHeader 校验规则
    /// </summary>
    public TaktPurchasePlanHeaderCreateValidator()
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
        RuleFor(x => x.PurchasePlanCode)
            .NotEmpty().WithMessage("采购计划编码不能为空")
            .MaximumLength(10).WithMessage("采购计划编码长度不能超过10个字符");
        RuleFor(x => x.MaterialRequirementsPlanningHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源物料需求计划 ID不能为负数");
        RuleFor(x => x.ProductionPlanHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源生产计划ID不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新PurchasePlanHeader 验证器
// ========================================

/// <summary>
/// 更新PurchasePlanHeader DTO 验证器
/// </summary>
public class TaktPurchasePlanHeaderUpdateValidator : AbstractValidator<TaktPurchasePlanHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新PurchasePlanHeader 校验规则
    /// </summary>
    public TaktPurchasePlanHeaderUpdateValidator()
    {
        RuleFor(x => x.PurchasePlanHeaderId)
            .GreaterThan(0).WithMessage("PurchasePlanHeaderID无效");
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
        RuleFor(x => x.PurchasePlanCode)
            .NotEmpty().WithMessage("采购计划编码不能为空")
            .MaximumLength(10).WithMessage("采购计划编码长度不能超过10个字符");
        RuleFor(x => x.MaterialRequirementsPlanningHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源物料需求计划 ID不能为负数");
        RuleFor(x => x.ProductionPlanHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源生产计划ID不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入PurchasePlanHeader 验证器
// ========================================

/// <summary>
/// 导入PurchasePlanHeader DTO 验证器
/// </summary>
public class TaktPurchasePlanHeaderImportValidator : AbstractValidator<TaktPurchasePlanHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入PurchasePlanHeader 校验规则
    /// </summary>
    public TaktPurchasePlanHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.PurchasePlanCode)
            .NotEmpty().WithMessage("采购计划编码不能为空")
            .MaximumLength(10).WithMessage("采购计划编码长度不能超过10个字符");
        RuleFor(x => x.MaterialRequirementsPlanningHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源物料需求计划 ID不能为负数");
        RuleFor(x => x.ProductionPlanHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源生产计划ID不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
