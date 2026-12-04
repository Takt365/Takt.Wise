// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Mrp
// 文件名称：TaktProductionPlanHeaderValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：ProductionPlanHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktProductionPlanHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Mrp;

namespace Takt.Application.Validators.Logistics.Manufacturing.Mrp;

// ========================================
// 创建ProductionPlanHeader 验证器
// ========================================

/// <summary>
/// 创建ProductionPlanHeader DTO 验证器
/// </summary>
public class TaktProductionPlanHeaderCreateValidator : AbstractValidator<TaktProductionPlanHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建ProductionPlanHeader 校验规则
    /// </summary>
    public TaktProductionPlanHeaderCreateValidator()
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
        RuleFor(x => x.ProductionPlanCode)
            .NotEmpty().WithMessage("生产计划编码不能为空")
            .MaximumLength(10).WithMessage("生产计划编码长度不能超过10个字符");
        RuleFor(x => x.MaterialRequirementsPlanningHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源物料需求计划 ID不能为负数");
        RuleFor(x => x.SalesForecastHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源销售预测ID不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新ProductionPlanHeader 验证器
// ========================================

/// <summary>
/// 更新ProductionPlanHeader DTO 验证器
/// </summary>
public class TaktProductionPlanHeaderUpdateValidator : AbstractValidator<TaktProductionPlanHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新ProductionPlanHeader 校验规则
    /// </summary>
    public TaktProductionPlanHeaderUpdateValidator()
    {
        RuleFor(x => x.ProductionPlanHeaderId)
            .GreaterThan(0).WithMessage("ProductionPlanHeaderID无效");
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
        RuleFor(x => x.ProductionPlanCode)
            .NotEmpty().WithMessage("生产计划编码不能为空")
            .MaximumLength(10).WithMessage("生产计划编码长度不能超过10个字符");
        RuleFor(x => x.MaterialRequirementsPlanningHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源物料需求计划 ID不能为负数");
        RuleFor(x => x.SalesForecastHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源销售预测ID不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入ProductionPlanHeader 验证器
// ========================================

/// <summary>
/// 导入ProductionPlanHeader DTO 验证器
/// </summary>
public class TaktProductionPlanHeaderImportValidator : AbstractValidator<TaktProductionPlanHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入ProductionPlanHeader 校验规则
    /// </summary>
    public TaktProductionPlanHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.ProductionPlanCode)
            .NotEmpty().WithMessage("生产计划编码不能为空")
            .MaximumLength(10).WithMessage("生产计划编码长度不能超过10个字符");
        RuleFor(x => x.MaterialRequirementsPlanningHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源物料需求计划 ID不能为负数");
        RuleFor(x => x.SalesForecastHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("来源销售预测ID不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
